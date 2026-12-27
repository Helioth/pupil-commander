''' <summary>Handles the items of a list on several threads at the same time.</summary>
''' <remarks>It has its own threads, so that the number chosen by the user always applies: the threads of the system
''' pool cannot be limited below the number of processors.</remarks>
Public Class ParallelWork(Of T)

    Private ReadOnly items As IReadOnlyList(Of T)
    Private ReadOnly handle As Action(Of T)
    Private ReadOnly control As WorkControl
    Private ReadOnly onError As Action(Of T, Exception)
    Private ReadOnly finished As New ManualResetEventSlim
    Private nextIndex As Integer = -1
    Private finishedItems As Integer
    Private runningThreads As Integer
    Private cancelled As Integer

    ''' <param name="handle">Handles an item. It runs on several threads at once.</param>
    ''' <param name="control">Pauses and stops the work between two items.</param>
    ''' <param name="onError">Receives the exceptions of <paramref name="handle"/>.</param>
    Public Sub New(items As IReadOnlyList(Of T), handle As Action(Of T), control As WorkControl, onError As Action(Of T, Exception))
        Me.items = items
        Me.handle = handle
        Me.control = control
        Me.onError = onError
    End Sub

    Public ReadOnly Property FinishedCount As Integer
        Get
            Return Volatile.Read(finishedItems)
        End Get
    End Property

    Public Sub Start(threadCount As Integer)
        runningThreads = Math.Max(threadCount, 1)
        For number As Integer = 1 To runningThreads
            Dim worker As New Thread(AddressOf Run) With {.IsBackground = True, .Name = "Worker " & number}
            worker.Start()
        Next
    End Sub

    ''' <summary>Leaves out the items that are not started yet.</summary>
    Public Sub Cancel()
        Volatile.Write(cancelled, 1)
    End Sub

    ''' <summary>Waits for the end of the work.</summary>
    ''' <returns>False when the work is not over after this time.</returns>
    Public Function Wait(milliseconds As Integer) As Boolean
        Return finished.Wait(milliseconds)
    End Function

    Private Sub Run()
        Do
            control.WaitWhilePaused()
            If control.MustStop OrElse Volatile.Read(cancelled) <> 0 Then Exit Do
            Dim index As Integer = Interlocked.Increment(nextIndex)
            If index >= items.Count Then Exit Do
            Try
                handle(items(index))
            Catch ex As Exception
                onError(items(index), ex)
            End Try
            Interlocked.Increment(finishedItems)
        Loop
        If Interlocked.Decrement(runningThreads) = 0 Then finished.Set()
    End Sub

End Class
