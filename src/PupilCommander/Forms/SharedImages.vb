Imports System.ComponentModel

''' <summary>The pictures of the buttons that appear in several windows. Each list holds the normal picture, then the one
''' to show under the mouse.</summary>
Friend NotInheritable Class SharedImages

    Private Shared ReadOnly Resources As New ComponentResourceManager(GetType(SharedImages))

    Public Shared ReadOnly Folder As ImageList = Load("Folder")
    Public Shared ReadOnly Download As ImageList = Load("Download")
    Public Shared ReadOnly Refresh As ImageList = Load("Refresh")
    Public Shared ReadOnly Graphics As ImageList = Load("Graphics")
    Public Shared ReadOnly Help As ImageList = Load("Help")
    Public Shared ReadOnly Fights As ImageList = Load("Fights")
    ''' <summary>In this list, the picture under the mouse comes first.</summary>
    Public Shared ReadOnly BruteManager As ImageList = Load("BruteManager")
    Public Shared ReadOnly Add As ImageList = Load("Add")
    Public Shared ReadOnly Remove As ImageList = Load("Remove")
    Public Shared ReadOnly Chart As ImageList = Load("Chart")

    ''' <summary>For each speciality, the grey and the coloured picture; then the crossed out pictures of all of them.</summary>
    Public Shared ReadOnly Specialities As ImageList = Load("Specialities")
    ''' <summary>For each pet, the grey, the coloured and the crossed out picture.</summary>
    Public Shared ReadOnly Pets As IReadOnlyList(Of ImageList) =
        [Enum].GetNames(GetType(Pet)).Select(AddressOf Load).ToList()
    ''' <summary>The arms rack with all the weapons, behind the boxes of the search engine and of the predictor.</summary>
    Public Shared ReadOnly Board As Image = DirectCast(Resources.GetObject("Board"), Image)

    Private Sub New()
    End Sub

    Private Shared Function Load(name As String) As ImageList
        Return New ImageList With {
            .ImageStream = DirectCast(Resources.GetObject(name), ImageListStreamer),
            .TransparentColor = Color.Transparent
        }
    End Function

End Class
