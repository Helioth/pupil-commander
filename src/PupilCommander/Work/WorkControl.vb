''' <summary>Lets a window stop or pause the work that runs in the background.</summary>
Public Class WorkControl

    Private Const CheckInterval As Integer = 100

    Private stopRequested As Integer
    Private pauseRequested As Integer

    ''' <summary>True once the work must end as soon as it can.</summary>
    Public ReadOnly Property MustStop As Boolean
        Get
            Return Volatile.Read(stopRequested) <> 0
        End Get
    End Property

    Public Property IsPaused As Boolean
        Get
            Return Volatile.Read(pauseRequested) <> 0
        End Get
        Set(value As Boolean)
            Volatile.Write(pauseRequested, If(value, 1, 0))
        End Set
    End Property

    ''' <summary>Asks the work to end.</summary>
    Public Sub RequestStop()
        Volatile.Write(stopRequested, 1)
    End Sub

    ''' <summary>Forgets the previous requests, before a new work.</summary>
    Public Sub Reset()
        Volatile.Write(stopRequested, 0)
        IsPaused = False
    End Sub

    ''' <summary>Waits as long as the work is paused.</summary>
    Public Sub WaitWhilePaused()
        While IsPaused AndAlso Not MustStop
            Thread.Sleep(CheckInterval)
        End While
    End Sub

    ''' <summary>Waits for some seconds, or until the work must end.</summary>
    Public Sub WaitSeconds(seconds As Integer)
        Dim clock As Stopwatch = Stopwatch.StartNew()
        While clock.ElapsedMilliseconds < seconds * 1000L AndAlso Not MustStop
            Thread.Sleep(CheckInterval)
        End While
    End Sub

End Class
