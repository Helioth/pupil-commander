''' <summary>A brute of the plot.</summary>
Public Structure PlottedBrute
    Public Name As String
    Public Id As String
    ''' <summary>Strength, agility and speed.</summary>
    Public Points As Integer
    Public PetsAndSpecialities As Integer
End Structure

''' <summary>Shows brutes as dots: their points from left to right, their pets and specialities from bottom to top.</summary>
Public Class ScatterPlotForm

    Private Const Border As Single = 60 ' Between the axes and the edges of the window.
    Private Const MaximumTicks As Integer = 20
    Private Const TickLength As Single = 6
    Private Const LegendHeight As Single = 10
    Private Const MaximumListed As Integer = 30

    Private ReadOnly brutes As IReadOnlyList(Of PlottedBrute)
    Private ReadOnly dotSize As Single
    Private ReadOnly selected As New List(Of PointF)

    ' Scale of the horizontal axis: first value, value of a tick, number of ticks.
    Private lowestPoints As Integer
    Private pointsByTick As Integer = 1
    Private tickCount As Integer = 1
    ' Scale of the vertical axis, with one tick for each value.
    Private lowestCount As Integer
    Private highestCount As Integer

    Private ReadOnly axisPen As New Pen(Color.Maroon, 4) With {.EndCap = Drawing2D.LineCap.ArrowAnchor}
    Private ReadOnly gridPen As New Pen(Color.Maroon, 1) With {.DashPattern = {2, 2, 5, 2}}
    Private ReadOnly legendFont As New Font("Arial", LegendHeight, FontStyle.Bold)
    Private ReadOnly titleFont As New Font("Arial", 14, FontStyle.Bold)

    ''' <param name="level">Level of the brutes: at the low levels there are fewer different values, and the dots are larger.</param>
    Public Sub New(brutes As IReadOnlyList(Of PlottedBrute), level As Integer)
        InitializeComponent()
        Me.brutes = brutes
        Select Case level
            Case Is > 300 : dotSize = 8
            Case Is > 150 : dotSize = 9
            Case Is >= 70 : dotSize = 10
            Case Else : dotSize = 11
        End Select
    End Sub

    Private Sub ScatterPlotForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lowestPoints = brutes.Min(Function(brute) brute.Points)
        Dim highestPoints As Integer = brutes.Max(Function(brute) brute.Points)
        pointsByTick = (highestPoints - lowestPoints) \ MaximumTicks + 1
        tickCount = Math.Max(1, CInt(Math.Ceiling((highestPoints - lowestPoints) / pointsByTick)))
        lowestCount = brutes.Min(Function(brute) brute.PetsAndSpecialities)
        highestCount = brutes.Max(Function(brute) brute.PetsAndSpecialities)
        Focus()
    End Sub

    Private Function ToX(points As Integer) As Single
        Return Border + (Width - 2 * Border) * (points - lowestPoints) / (tickCount * pointsByTick)
    End Function

    Private Function ToY(count As Integer) As Single
        ' When all the brutes have the same count, they are on the horizontal axis.
        Return Height - Border - (Height - 2 * Border) * (count - lowestCount) / Math.Max(1, highestCount - lowestCount)
    End Function

    Private Function CenterOf(brute As PlottedBrute) As PointF
        Return New PointF(ToX(brute.Points), ToY(brute.PetsAndSpecialities))
    End Function

    Private Sub PlotPanel_Paint(sender As Object, e As PaintEventArgs) Handles PlotPanel.Paint
        DrawAxes(e.Graphics)
        For Each center As PointF In brutes.Select(AddressOf CenterOf).Distinct()
            If Not selected.Contains(center) Then DrawDot(e.Graphics, Brushes.Green, center)
        Next
        For Each center As PointF In selected
            DrawDot(e.Graphics, Brushes.Red, center)
        Next
    End Sub

    Private Sub DrawAxes(graphics As Graphics)
        Dim bottom As Single = Height - Border
        Dim right As Single = Width - Border
        graphics.DrawLine(axisPen, Border, bottom, right, bottom)
        graphics.DrawLine(axisPen, Border, bottom, Border, Border)
        For tick As Integer = 0 To tickCount
            Dim points As Integer = lowestPoints + tick * pointsByTick
            Dim x As Single = ToX(points)
            graphics.DrawLine(Pens.Maroon, x, bottom + TickLength, x, bottom - TickLength)
            graphics.DrawLine(gridPen, x, bottom + TickLength, x, Border)
            graphics.DrawString(points.ToString(), legendFont, Brushes.Maroon, x - LegendHeight, bottom + TickLength)
        Next
        For count As Integer = lowestCount To highestCount
            Dim y As Single = ToY(count)
            graphics.DrawLine(Pens.Maroon, Border - TickLength, y, Border + TickLength, y)
            graphics.DrawLine(gridPen, Border - TickLength, y, right, y)
            graphics.DrawString(count.ToString(), legendFont, Brushes.Maroon, 5, y - LegendHeight)
        Next
        graphics.DrawString("Strength + Agility + Speed", legendFont, Brushes.Maroon, Width - 250, bottom - 2 * LegendHeight)
        graphics.DrawString("# specialities" & vbCrLf & "+ # pets", legendFont, Brushes.Maroon, 1, 1)
        graphics.DrawString("Each brute is represented by a dot", titleFont, Brushes.Maroon, CSng(Width / 4), 1)
    End Sub

    Private Sub DrawDot(graphics As Graphics, brush As Brush, center As PointF)
        graphics.FillEllipse(brush, center.X - dotSize / 2, center.Y - dotSize / 2, dotSize, dotSize)
    End Sub

    ''' <summary>Gives the names of the brutes under the mouse.</summary>
    Private Sub PlotPanel_MouseClick(sender As Object, e As MouseEventArgs) Handles PlotPanel.MouseClick
        Dim clicked As List(Of PlottedBrute) = brutes.Where(Function(brute) IsUnder(e.Location, CenterOf(brute))).ToList()
        If clicked.Count = 0 Then Return
        selected.AddRange(clicked.Select(AddressOf CenterOf).Distinct())
        PlotPanel.Refresh()
        Dim title As String = "You have clicked on the following brute"
        If clicked.Count > 1 Then title &= "s"
        If clicked.Count > MaximumListed Then title &= " (only first " & MaximumListed & " out of " & clicked.Count & " shown)"
        Dim names As IEnumerable(Of String) = clicked.Take(MaximumListed).Select(
            Function(brute, index) (index + 1) & ") Name:  " & brute.Name & "  ID: " & brute.Id & vbCrLf)
        Inform(title & ":" & vbCrLf & String.Concat(names), "Selected brutes")
        selected.Clear()
        PlotPanel.Refresh()
    End Sub

    Private Function IsUnder(mouse As Point, center As PointF) As Boolean
        Return Math.Sqrt((center.X - mouse.X) ^ 2 + (center.Y - mouse.Y) ^ 2) <= dotSize / 2
    End Function

    Private Sub ScatterPlotForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        axisPen.Dispose()
        gridPen.Dispose()
        legendFont.Dispose()
        titleFont.Dispose()
    End Sub

End Class
