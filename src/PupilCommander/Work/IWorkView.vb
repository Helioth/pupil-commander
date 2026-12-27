''' <summary>State of the creation or of the training, for the buttons of the main window.</summary>
Public Enum WorkState
    Idle
    Running
    Paused
End Enum

''' <summary>What the work in the background shows in the main window. Every member can be called from any thread.</summary>
Public Interface IWorkView

    ''' <summary>Adds a message to the log.</summary>
    Sub Log(message As String)

    ''' <summary>Shows a message that the next one replaces.</summary>
    Sub LogProgress(message As String)

    ''' <summary>Shows the number of pupils by server and by master.</summary>
    Sub ShowStatistics()

    Sub ShowCreationState(state As WorkState)
    Sub ShowTrainingState(state As WorkState)

    ''' <summary>Warns the user before the fights, unless this warning is switched off.</summary>
    ''' <returns>False when the user gives the fights up.</returns>
    Function ConfirmFights() As Boolean

    ''' <summary>Asks whether these pupils, which no longer exist, may be erased from the database.</summary>
    Function ConfirmRemoval(pupils As IReadOnlyList(Of Pupil)) As Boolean

End Interface
