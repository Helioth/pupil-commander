Imports System.ComponentModel
Imports Labrute.Inventory

''' <summary>Computes the points, the pets, the specialities and the weapons that brutes have at a level.</summary>
''' <remarks>Labrute.Inventory.dll, by Titoune, does the calculation: everything depends on the identifier of the brute.
''' It works in shared variables, so that only one calculation can run at a time.</remarks>
Public Class BruteForecast

    ''' <summary>The game has as many different brutes, numbered from 1.</summary>
    Public Const NumberOfIds As Integer = 999999

    ' The library was compiled for this number of threads.
    Private Const ThreadCount As Integer = 8
    ' The library separates the specialities that work all the time, which come first, from the other ones.
    Private Const PermanentCount As Integer = Speciality.Thief

    Private Shared running As BruteForecast
    Private calculation As StoppableCalculation

    ' Rows of the table below. The library only reads the identifier.
    Private Const NameRow As Integer = 0
    Private Const IdRow As Integer = 1
    Private Const ServerRow As Integer = 2
    Private ReadOnly brutes As String(,)

    ' Filled by the library, with one row per brute.
    Private ReadOnly points As Integer(,)
    Private ReadOnly otherSpecialities As Boolean(,)
    Private ReadOnly permanentSpecialities As Boolean(,)
    Private ReadOnly pets As Boolean(,)
    Private ReadOnly weapons As Boolean(,)
    Private ReadOnly totals As Long(,)

    Private Sub New(count As Integer)
        Me.Count = count
        brutes = New String(2, count - 1) {}
        points = New Integer(count - 1, 4) {}
        otherSpecialities = New Boolean(count - 1, 8) {}
        permanentSpecialities = New Boolean(count - 1, PermanentCount - 1) {}
        pets = New Boolean(count - 1, 4) {}
        weapons = New Boolean(count - 1, 27) {}
        totals = New Long(count - 1, 4) {}
    End Sub

    Public Shared Function OfPupils(pupils As IReadOnlyList(Of Pupil)) As BruteForecast
        Dim forecast As New BruteForecast(pupils.Count)
        For index As Integer = 0 To pupils.Count - 1
            forecast.SetBrute(index, pupils(index).Name, pupils(index).Id, If(pupils(index).Server?.Code, ""))
        Next
        Return forecast
    End Function

    ''' <summary>All the brutes that can exist in the game.</summary>
    Public Shared Function OfWholeGame() As BruteForecast
        Dim forecast As New BruteForecast(NumberOfIds)
        For index As Integer = 0 To NumberOfIds - 1
            forecast.SetBrute(index, "no-name", index + 1, "")
        Next
        Return forecast
    End Function

    Public Shared Function OfBrute(id As Long) As BruteForecast
        Dim forecast As New BruteForecast(1)
        forecast.SetBrute(0, "", id, "")
        Return forecast
    End Function

    Private Sub SetBrute(index As Integer, name As String, id As Long, serverCode As String)
        brutes(NameRow, index) = name
        brutes(IdRow, index) = id.ToString(CultureInfo.InvariantCulture)
        brutes(ServerRow, index) = serverCode
    End Sub

    Public ReadOnly Property Count As Integer

    Public Function GetName(brute As Integer) As String
        Return brutes(NameRow, brute)
    End Function

    Public Function GetId(brute As Integer) As String
        Return brutes(IdRow, brute)
    End Function

    Public Function GetServerCode(brute As Integer) As String
        Return brutes(ServerRow, brute)
    End Function

    ''' <summary>Computes everything for a level. The windows stay alive during the calculation.</summary>
    ''' <param name="progress">Called with the percentage of the work done.</param>
    ''' <returns>False when the calculation was stopped, or not started because another one was running.</returns>
    Public Function Compute(level As Integer, Optional progress As Action(Of Integer) = Nothing) As Boolean
        If running IsNot Nothing Then Return False
        If Count = 0 Then Return True
        ParallelInventory.NB_THREAD = ThreadCount
        calculation = New StoppableCalculation(level, brutes, points, otherSpecialities, permanentSpecialities, pets, weapons, totals)
        If progress IsNot Nothing Then
            AddHandler calculation.ProgressChanged, Sub(sender, e) If Not calculation.IsStopped Then progress(e.ProgressPercentage)
        End If
        running = Me
        Try
            calculation.Start()
        Finally
            running = Nothing
        End Try
        Return Not calculation.IsStopped
    End Function

    ''' <summary>Ends the calculation, if it is running, without waiting for its results.</summary>
    Public Sub StopCalculation()
        If running Is Me Then calculation.StopNow()
    End Sub

    Public Function GetPoints(brute As Integer, kind As PointKind) As Integer
        Return points(brute, kind)
    End Function

    Public Function GetTotal(brute As Integer, kind As TotalKind) As Integer
        Return CInt(totals(brute, kind))
    End Function

    Public Function Has(brute As Integer, speciality As Speciality) As Boolean
        If speciality < PermanentCount Then Return permanentSpecialities(brute, speciality)
        Return otherSpecialities(brute, speciality - PermanentCount)
    End Function

    Public Function Has(brute As Integer, weapon As Weapon) As Boolean
        Return weapons(brute, weapon)
    End Function

    ''' <summary>Tells whether a brute has a pet. Any dog counts as the first one, a second one as the second one, and so on.</summary>
    Public Function Has(brute As Integer, pet As Pet) As Boolean
        If pet > Pet.ThirdDog Then Return pets(brute, pet)
        Dim dogs As Integer = 0
        For dog As Integer = Pet.FirstDog To Pet.ThirdDog
            If pets(brute, dog) Then dogs += 1
        Next
        Return dogs > pet
    End Function

    ''' <summary>The calculation of the library, with a way to stop it.</summary>
    Private Class StoppableCalculation
        Inherits ParallelInventory

        Public Sub New(level As Integer, brutes As String(,), points As Integer(,), supers As Boolean(,), permanents As Boolean(,),
                       followers As Boolean(,), weapons As Boolean(,), extra As Long(,))
            MyBase.New(level, brutes, points, supers, permanents, followers, weapons, extra)
        End Sub

        Public Property IsStopped As Boolean

        Public Sub StopNow()
            IsStopped = True
            maxItem = currentItem ' No brute is left for the threads.
        End Sub

    End Class

End Class
