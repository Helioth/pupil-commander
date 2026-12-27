''' <summary>Shows a number of points as a bar of ten cells: the colour changes every ten points.</summary>
Public Class PointsBar
    Inherits Control

    Private Const CellCount As Integer = 10
    Private Const CellDistance As Integer = 15
    Private Const CellWidth As Integer = 12
    Private Const CellHeight As Integer = 20

    ' For the cells that are still empty, then for the first ten points, the next ten, and so on.
    Private Shared ReadOnly CellColors As Color() = {
        Color.FromArgb(250, 248, 195), Color.FromArgb(204, 204, 0), Color.FromArgb(255, 255, 0),
        Color.FromArgb(255, 153, 0), Color.FromArgb(85, 0, 0), Color.FromArgb(250, 248, 195)
    }
    Private Shared ReadOnly EmptyBorder As Color = Color.FromArgb(225, 205, 151)
    Private Shared ReadOnly FilledBorder As Color = Color.FromArgb(115, 60, 47)

    Private currentPoints As Integer

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.UserPaint, True)
        SetStyle(ControlStyles.Selectable, False)
        TabStop = False
    End Sub

    <System.ComponentModel.DefaultValue(0)>
    Public Property Points As Integer
        Get
            Return currentPoints
        End Get
        Set(value As Integer)
            currentPoints = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        For cell As Integer = 0 To CellCount - 1
            Dim rank As Integer = Math.Min(CellColors.Length - 1, (currentPoints + CellCount - 1 - cell) \ CellCount)
            Dim area As New Rectangle(1 + cell * CellDistance, 1, CellWidth, CellHeight)
            Using background As New SolidBrush(CellColors(rank)), border As New Pen(If(rank = 0, EmptyBorder, FilledBorder), 2)
                e.Graphics.FillRectangle(background, area)
                e.Graphics.DrawRectangle(border, area)
            End Using
        Next
    End Sub

End Class
