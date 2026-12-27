''' <summary>Creates the database and brings the ones of older versions up to date.</summary>
Public NotInheritable Class DatabaseSchema

    Private Shared ReadOnly Tables As String() = {
        "CREATE TABLE pupils(idsql INTEGER PRIMARY KEY AUTOINCREMENT, name TEXT, id INTEGER, master TEXT, server TEXT, " &
        "password TEXT, level INTEGER, timestamp INTEGER)",
        "CREATE TABLE config(idsql INTEGER PRIMARY KEY AUTOINCREMENT, com1 TEXT, com2 TEXT, fr1 TEXT, fr2 TEXT, " &
        "es1 TEXT, es2 TEXT, de1 TEXT, de2 TEXT, pwdcom1 TEXT, pwdcom2 TEXT, pwdfr1 TEXT, pwdfr2 TEXT, pwdes1 TEXT, " &
        "pwdes2 TEXT, pwdde1 TEXT, pwdde2 TEXT, oncom1 INTEGER, oncom2 INTEGER, onfr1 INTEGER, onfr2 INTEGER, " &
        "ones1 INTEGER, ones2 INTEGER, onde1 INTEGER, onde2 INTEGER, ipgetter TEXT, ipresetter TEXT, delay INTEGER, " &
        "warningfights INTEGER, traincreate INTEGER, autodelete INTEGER)",
        "CREATE TABLE gfx(idsql INTEGER PRIMARY KEY AUTOINCREMENT, code TEXT, enabled INTEGER)",
        "CREATE TABLE gfxnameconfig(idsql INTEGER PRIMARY KEY AUTOINCREMENT, prefix INTEGER, prefixtext TEXT, " &
        "number INTEGER, numbermin INTEGER, numbermax INTEGER, randomonly INTEGER, randomonlylen INTEGER, " &
        "numchar INTEGER, numonly INTEGER, charonly INTEGER, pron INTEGER, pronmin INTEGER, pronmax INTEGER, " &
        "randomgfx INTEGER, samegfx INTEGER, samegfxcode TEXT, listgfx INTEGER)",
        "CREATE TABLE opponents(idsql INTEGER PRIMARY KEY AUTOINCREMENT, name TEXT, level INTEGER, server TEXT)",
        "CREATE TABLE fightsconfig(idsql INTEGER PRIMARY KEY AUTOINCREMENT, nthread INTEGER, skip INTEGER, " &
        "hours INTEGER, com INTEGER, fr INTEGER, es INTEGER, de INTEGER, serverorderenabled INTEGER, serverorder TEXT, " &
        "skipipban INTEGER, descending INTEGER, erasenotexist INTEGER, exitfights INTEGER, scheduler1 INTEGER, " &
        "scheduler2 INTEGER, h1 INTEGER, h2 INTEGER, h3 INTEGER, h4 INTEGER, m1 INTEGER, m2 INTEGER, m3 INTEGER, " &
        "m4 INTEGER)",
        "CREATE TABLE ips(idsql INTEGER, ip TEXT, server TEXT, master TEXT, xp INTEGER, PRIMARY KEY (ip, server, " &
        "master) ON CONFLICT IGNORE)"
    }

    Private Shared ReadOnly DefaultSettings As String() = {
        "INSERT INTO config (com1, com2, fr1, fr2, es1, es2, de1, de2, pwdcom1, pwdcom2, pwdfr1, pwdfr2, pwdes1, " &
        "pwdes2, pwdde1, pwdde2, oncom1, oncom2, onfr1, onfr2, ones1, ones2, onde1, onde2, ipgetter, ipresetter, " &
        "delay, warningfights, traincreate, autodelete) VALUES ('', '', '', '', '', '', '', '', '', '', '', '', '', " &
        "'', '', '', 1, 1, 0, 0, 0, 0, 1, 0, 'http://ipcheck.org/', 'PupilCommander-IPResetter.bat', 30, 1, 0, 0)",
        "INSERT INTO gfxnameconfig (prefix, prefixtext, number, numbermin, numbermax, randomonly, randomonlylen, " &
        "numchar, numonly, charonly, pron, pronmin, pronmax, randomgfx, samegfx, samegfxcode, listgfx) VALUES (1, " &
        "'sioc-', 0, 0, 999, 0, 6, 0, 0, 0, 1, 3, 5, 0, 0, '1;0;3;6;1;1;1;5;0;0;0;0;1;13;6;11', 1)",
        "INSERT INTO gfx (code, enabled) VALUES ('1;0;3;6;1;1;1;5;0;0;0;0;1;13;6;11', 0)",
        "INSERT INTO gfx (code, enabled) VALUES ('0;1;4;6;2;1;1;3;0;0;0;2;1;16;10;15', 1)",
        "INSERT INTO gfx (code, enabled) VALUES ('0;0;7;5;5;1;1;6;0;0;0;0;7;14;14;13', 1)",
        "INSERT INTO gfx (code, enabled) VALUES ('1;1;4;5;0;1;1;0;0;0;0;4;7;12;15;0', 1)",
        "INSERT INTO gfx (code, enabled) VALUES ('0;1;3;10;2;1;1;0;0;0;0;2;8;14;5;10', 0)",
        "INSERT INTO gfx (code, enabled) VALUES ('0;0;2;3;0;0;0;2;0;0;0;1;1;10;16;1', 0)",
        "INSERT INTO gfx (code, enabled) VALUES ('1;1;2;0;2;0;0;4;0;0;0;4;7;9;17;18', 1)",
        "INSERT INTO fightsconfig (nthread, skip, hours, com, fr, es, de, serverorderenabled, serverorder, skipipban, " &
        "descending, erasenotexist, exitfights, scheduler1, scheduler2, h1, h2, h3, h4, m1, m2, m3, m4) VALUES (8, 1, " &
        "8, 1, 1, 1, 1, 0, 'DE->ES->COM->FR', 1, 0, 0, 1, 0, 0, 7, 8, 18, 22, 0, 0, 0, 0)"
    }

    ''' <summary>A change of the tables. It is needed when a column that it brings is missing.</summary>
    Private Class Upgrade
        Public ReadOnly Table As String
        Public ReadOnly Column As String
        Public ReadOnly Requests As String()

        Public Sub New(table As String, column As String, ParamArray requests As String())
            Me.Table = table
            Me.Column = column
            Me.Requests = requests
        End Sub
    End Class

    ' The version that brought each change, and the change.
    Private Shared ReadOnly Upgrades As Upgrade() = {
        New Upgrade("pupils", "timestamp", ' 1.1.0
                    "ALTER TABLE pupils ADD timestamp INTEGER DEFAULT 1",
                    "ALTER TABLE fightsconfig ADD skip INTEGER",
                    "ALTER TABLE fightsconfig ADD hours INTEGER",
                    "UPDATE fightsconfig SET skip = 1, hours = 4"),
        New Upgrade("fightsconfig", "serverorderenabled", ' 1.1.2
                    "ALTER TABLE fightsconfig ADD serverorderenabled INTEGER",
                    "ALTER TABLE fightsconfig ADD serverorder TEXT",
                    "UPDATE fightsconfig SET serverorderenabled = 0, serverorder = 'DE->ES->COM->FR'"),
        New Upgrade("config", "warningfights", ' 1.1.4
                    "ALTER TABLE config ADD warningfights INTEGER",
                    "ALTER TABLE fightsconfig ADD skipipban INTEGER",
                    "UPDATE config SET warningfights = 1",
                    "UPDATE fightsconfig SET skipipban = 1"),
        New Upgrade("fightsconfig", "erasenotexist", ' 1.1.5
                    "ALTER TABLE fightsconfig ADD descending INTEGER",
                    "ALTER TABLE fightsconfig ADD erasenotexist INTEGER",
                    "UPDATE fightsconfig SET descending = 0",
                    "UPDATE fightsconfig SET erasenotexist = 0"),
        New Upgrade("config", "traincreate", ' 1.2.0
                    "ALTER TABLE config ADD traincreate INTEGER",
                    "ALTER TABLE config ADD autodelete INTEGER",
                    "ALTER TABLE ips ADD xp INTEGER",
                    "UPDATE config SET traincreate = 0",
                    "UPDATE config SET autodelete = 0",
                    "UPDATE config SET warningfights = 1",
                    "UPDATE ips set xp = -1"),
        New Upgrade("fightsconfig", "exitfights", ' 1.2.6
                    "ALTER TABLE fightsconfig ADD exitfights INTEGER",
                    "UPDATE fightsconfig SET exitfights = 1"),
        New Upgrade("fightsconfig", "scheduler1", ' 1.2.10
                    "ALTER TABLE fightsconfig ADD scheduler1 INTEGER",
                    "ALTER TABLE fightsconfig ADD scheduler2 INTEGER",
                    "ALTER TABLE fightsconfig ADD h1 INTEGER",
                    "ALTER TABLE fightsconfig ADD h2 INTEGER",
                    "ALTER TABLE fightsconfig ADD h3 INTEGER",
                    "ALTER TABLE fightsconfig ADD h4 INTEGER",
                    "ALTER TABLE fightsconfig ADD m1 INTEGER",
                    "ALTER TABLE fightsconfig ADD m2 INTEGER",
                    "ALTER TABLE fightsconfig ADD m3 INTEGER",
                    "ALTER TABLE fightsconfig ADD m4 INTEGER",
                    "UPDATE fightsconfig SET scheduler1 = 0",
                    "UPDATE fightsconfig SET scheduler2 = 0",
                    "UPDATE fightsconfig SET h1 = 7",
                    "UPDATE fightsconfig SET h2 = 8",
                    "UPDATE fightsconfig SET h3 = 18",
                    "UPDATE fightsconfig SET h4 = 22",
                    "UPDATE fightsconfig SET m1 = 0",
                    "UPDATE fightsconfig SET m2 = 0",
                    "UPDATE fightsconfig SET m3 = 0",
                    "UPDATE fightsconfig SET m4 = 0")
    }

    Private Sub New()
    End Sub

    ''' <summary>Opens the database, after creating it or updating it when needed.</summary>
    Public Shared Function Open(fileName As String) As Database
        Dim database As New Database(fileName)
        If Not File.Exists(fileName) Then
            database.ExecuteAll(Tables.Concat(DefaultSettings))
            Dim opponents As New OpponentStore(database)
            opponents.Add(ReadBuiltInOpponents())
        Else
            For Each upgrade As Upgrade In Upgrades
                If Not HasColumn(database, upgrade.Table, upgrade.Column) Then database.ExecuteAll(upgrade.Requests)
            Next
        End If
        Return database
    End Function

    Private Shared Function HasColumn(database As Database, table As String, column As String) As Boolean
        Return database.Query("PRAGMA table_info(" & table & ")", Function(row) row.Text("name")).Contains(column)
    End Function

    ''' <summary>Reads the opponents delivered with the program, one "server;level;name" per line.</summary>
    Private Shared Function ReadBuiltInOpponents() As List(Of Opponent)
        Dim opponents As New List(Of Opponent)
        Using stream As Stream = GetType(DatabaseSchema).Assembly.GetManifestResourceStream("PupilCommander.BuiltInOpponents.txt"),
              reader As New StreamReader(stream)
            While Not reader.EndOfStream
                Dim parts As String() = reader.ReadLine().Split(";"c)
                opponents.Add(New Opponent With {
                    .ServerCode = parts(0), .Level = Integer.Parse(parts(1), CultureInfo.InvariantCulture), .Name = parts(2)})
            End While
        End Using
        Return opponents
    End Function

End Class
