''' <summary>Trains the pupils, one training at a time.</summary>
Public Class PupilTrainer

    Private ReadOnly database As Database
    Private ReadOnly view As IWorkView
    Private ReadOnly control As WorkControl
    Private current As TrainingSession
    Private running As Integer

    Public Sub New(database As Database, view As IWorkView, control As WorkControl)
        Me.database = database
        Me.view = view
        Me.control = control
    End Sub

    Public ReadOnly Property IsRunning As Boolean
        Get
            Return Volatile.Read(running) <> 0
        End Get
    End Property

    ''' <summary>Position in the list of pupils, for the messages: "12/340 (3.5%)".</summary>
    Public ReadOnly Property Progress As String
        Get
            Return If(current Is Nothing, "0/0", current.Progress)
        End Get
    End Property

    ''' <summary>Trains all the pupils, on the current thread. Nothing happens when a training is already running.</summary>
    Public Sub Run(settings As FightSettings)
        If Interlocked.Exchange(running, 1) <> 0 Then Return
        Try
            view.ShowTrainingState(WorkState.Running)
            current = New TrainingSession(database, settings, view, control)
            current.Run()
        Catch ex As Exception
            view.Log("Unexpected error during the training: " & ex.ToString())
        Finally
            Volatile.Write(running, 0)
            view.ShowTrainingState(WorkState.Idle)
        End Try
    End Sub

End Class
