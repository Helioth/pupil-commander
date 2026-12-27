Imports System.Data.SQLite

''' <summary>Runs the requests on the SQLite file. The values always travel as parameters, written @1, @2... in the
''' request. Safe to call from any thread.</summary>
Public Class Database

    Private Const RowsPerTransaction As Integer = 1000

    Private ReadOnly connectionText As String
    Private ReadOnly writeLock As New Object

    Public ReadOnly Property FileName As String

    Public Sub New(fileName As String)
        Me.FileName = fileName
        connectionText = New SQLiteConnectionStringBuilder With {.DataSource = fileName}.ToString()
    End Sub

    ''' <summary>Runs a request that changes the database.</summary>
    Public Sub Execute(request As String, ParamArray values As Object())
        SyncLock writeLock
            Using connection As SQLiteConnection = Open(), command As SQLiteCommand = CreateCommand(connection, request, values)
                command.ExecuteNonQuery()
            End Using
        End SyncLock
    End Sub

    ''' <summary>Runs several requests: either all of them succeed or nothing changes.</summary>
    Public Sub ExecuteAll(requests As IEnumerable(Of String))
        SyncLock writeLock
            Using connection As SQLiteConnection = Open(), transaction As SQLiteTransaction = connection.BeginTransaction()
                For Each request As String In requests
                    Using command As SQLiteCommand = CreateCommand(connection, request, {})
                        command.ExecuteNonQuery()
                    End Using
                Next
                transaction.Commit()
            End Using
        End SyncLock
    End Sub

    ''' <summary>Runs the same request for every item, in transactions of 1,000 items.</summary>
    ''' <param name="valuesOf">Gives the values of the request for an item.</param>
    ''' <param name="progress">Called before each transaction with the number of items done at its end.</param>
    Public Sub ExecuteForEach(Of T)(request As String, items As IReadOnlyList(Of T), valuesOf As Func(Of T, Object()), Optional progress As Action(Of Integer) = Nothing)
        For start As Integer = 0 To items.Count - 1 Step RowsPerTransaction
            Dim batch As List(Of T) = items.Skip(start).Take(RowsPerTransaction).ToList()
            If progress IsNot Nothing Then progress(start + batch.Count)
            SyncLock writeLock
                Using connection As SQLiteConnection = Open(), transaction As SQLiteTransaction = connection.BeginTransaction()
                    For Each item As T In batch
                        Using command As SQLiteCommand = CreateCommand(connection, request, valuesOf(item))
                            command.ExecuteNonQuery()
                        End Using
                    Next
                    transaction.Commit()
                End Using
            End SyncLock
        Next
    End Sub

    ''' <summary>Writes some columns of a table that has a single row, as the tables of settings.</summary>
    Public Sub UpdateSingleRow(table As String, columns As IReadOnlyDictionary(Of String, Object))
        Dim assignments As IEnumerable(Of String) = columns.Keys.Select(Function(column, index) column & " = @" & (index + 1))
        Execute("UPDATE " & table & " SET " & String.Join(", ", assignments), columns.Values.ToArray())
    End Sub

    ''' <summary>Reads all the rows that a request returns.</summary>
    ''' <param name="read">Turns a row into an object.</param>
    Public Function Query(Of T)(request As String, read As Func(Of IDataRecord, T), ParamArray values As Object()) As List(Of T)
        Dim rows As New List(Of T)
        Using connection As SQLiteConnection = Open(), command As SQLiteCommand = CreateCommand(connection, request, values),
              reader As SQLiteDataReader = command.ExecuteReader()
            While reader.Read()
                rows.Add(read(reader))
            End While
        End Using
        Return rows
    End Function

    ''' <summary>Reads a request that returns a single number. A missing value counts as 0.</summary>
    Public Function QueryNumber(request As String, ParamArray values As Object()) As Long
        Using connection As SQLiteConnection = Open(), command As SQLiteCommand = CreateCommand(connection, request, values)
            Dim value As Object = command.ExecuteScalar()
            Return If(value Is Nothing OrElse value Is DBNull.Value, 0, Convert.ToInt64(value, CultureInfo.InvariantCulture))
        End Using
    End Function

    ''' <summary>Gives the space of the deleted rows back to the disk.</summary>
    Public Sub Compact()
        Execute("VACUUM")
    End Sub

    Private Function Open() As SQLiteConnection
        Dim connection As New SQLiteConnection(connectionText)
        connection.Open()
        Return connection
    End Function

    Private Shared Function CreateCommand(connection As SQLiteConnection, request As String, values As Object()) As SQLiteCommand
        Dim command As New SQLiteCommand(request, connection)
        For index As Integer = 0 To values.Length - 1
            Dim value As Object = values(index)
            ' The database stores the answers yes and no as 1 and 0.
            If TypeOf value Is Boolean Then value = If(CBool(value), 1, 0)
            command.Parameters.AddWithValue("@" & (index + 1), value)
        Next
        Return command
    End Function

End Class

''' <summary>Reads the columns of a row. An empty column gives an empty text, 0 or no.</summary>
Friend Module RowReading

    <Extension>
    Public Function Text(row As IDataRecord, column As String) As String
        Dim value As Object = row(column)
        Return If(value Is DBNull.Value, "", Convert.ToString(value, CultureInfo.InvariantCulture))
    End Function

    <Extension>
    Public Function Number(row As IDataRecord, column As String) As Long
        Dim value As Object = row(column)
        Return If(value Is DBNull.Value, 0, Convert.ToInt64(value, CultureInfo.InvariantCulture))
    End Function

    <Extension>
    Public Function SmallNumber(row As IDataRecord, column As String) As Integer
        Return CInt(row.Number(column))
    End Function

    <Extension>
    Public Function Flag(row As IDataRecord, column As String) As Boolean
        Return row.Number(column) <> 0
    End Function

End Module
