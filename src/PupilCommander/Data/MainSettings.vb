''' <summary>One of the masters of the main window: there are two for each server.</summary>
Public Class MasterAccount

    ''' <summary>Name of the columns and of the fields of this master, for example com1.</summary>
    Public ReadOnly Property Key As String
    Public ReadOnly Property Server As GameServer
    ''' <summary>True when the new pupils must be created for this master.</summary>
    Public Property IsEnabled As Boolean
    Public Property Name As String = ""
    ''' <summary>Password given to the pupils of this master.</summary>
    Public Property Password As String = ""

    Public Sub New(server As GameServer, position As Integer)
        Me.Server = server
        Key = server.Code.ToLowerInvariant() & position
    End Sub

End Class

''' <summary>The settings of the main window.</summary>
Public Class MainSettings

    Public ReadOnly Property Masters As IReadOnlyList(Of MasterAccount) = CreateMasters()
    ''' <summary>Address of a page that shows the internet address of its visitors.</summary>
    Public Property IpGetter As String = ""
    ''' <summary>Program that changes the internet address, in the folder of Pupil Commander.</summary>
    Public Property IpResetter As String = ""
    ''' <summary>Seconds to wait after the start of <see cref="IpResetter"/>.</summary>
    Public Property Delay As Integer
    Public Property WarnBeforeFights As Boolean
    ''' <summary>Trains the pupils after each creation.</summary>
    Public Property TrainWhileCreating As Boolean
    ''' <summary>Erases the pupils that no longer exist without asking.</summary>
    Public Property EraseWithoutAsking As Boolean

    Public ReadOnly Property HasEnabledMaster As Boolean
        Get
            Return Masters.Any(Function(master) master.IsEnabled)
        End Get
    End Property

    Public Shared Function CreateMasters() As IReadOnlyList(Of MasterAccount)
        Return GameServer.All.SelectMany(Function(server) {New MasterAccount(server, 1), New MasterAccount(server, 2)}).ToList()
    End Function

    Public Shared Function Load(database As Database) As MainSettings
        Return database.Query("SELECT * FROM config", AddressOf ReadRow).First()
    End Function

    Private Shared Function ReadRow(row As IDataRecord) As MainSettings
        Dim settings As New MainSettings With {
            .IpGetter = row.Text("ipgetter"),
            .IpResetter = row.Text("ipresetter"),
            .Delay = row.SmallNumber("delay"),
            .WarnBeforeFights = row.Flag("warningfights"),
            .TrainWhileCreating = row.Flag("traincreate"),
            .EraseWithoutAsking = row.Flag("autodelete")
        }
        For Each master As MasterAccount In settings.Masters
            master.Name = row.Text(master.Key)
            master.Password = row.Text("pwd" & master.Key)
            master.IsEnabled = row.Flag("on" & master.Key)
        Next
        Return settings
    End Function

    ''' <summary>True when both hold the same values: the user has nothing to save.</summary>
    Public Function IsSameAs(other As MainSettings) As Boolean
        Return ToColumns().Values.SequenceEqual(other.ToColumns().Values)
    End Function

    Public Sub Save(database As Database)
        database.UpdateSingleRow("config", ToColumns())
    End Sub

    Private Function ToColumns() As Dictionary(Of String, Object)
        Dim columns As New Dictionary(Of String, Object) From {
            {"ipgetter", IpGetter},
            {"ipresetter", IpResetter},
            {"delay", Delay},
            {"warningfights", WarnBeforeFights},
            {"traincreate", TrainWhileCreating},
            {"autodelete", EraseWithoutAsking}
        }
        For Each master As MasterAccount In Masters
            columns.Add(master.Key, master.Name)
            columns.Add("pwd" & master.Key, master.Password)
            columns.Add("on" & master.Key, master.IsEnabled)
        Next
        Return columns
    End Function

End Class
