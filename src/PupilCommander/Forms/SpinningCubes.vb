''' <summary>Coloured cubes that spin and fly around a point.</summary>
Friend Class SpinningCubes

    Private Const CubeCount As Integer = 41
    Private Const FieldOfView As Double = 256
    Private Const Radian As Double = Math.PI / 180

    Private Structure Corner
        Public X As Double
        Public Y As Double
        Public Z As Double
    End Structure

    Private Class Cube
        Public Angle As Integer
        Public AngleSpeed As Integer
        ' The position follows a sine curve in each direction.
        Public PhaseX As Integer
        Public PhaseY As Integer
        Public PhaseZ As Integer
        Public PhaseSpeedX As Integer
        Public PhaseSpeedY As Integer
        Public PhaseSpeedZ As Integer
        Public RangeX As Integer
        Public RangeY As Integer
        Public RangeZ As Integer
        Public X As Double
        Public Y As Double
        Public Distance As Double
    End Class

    ' The eight corners and, for each face, its four corners and its colour.
    Private Shared ReadOnly Corners As Corner() = {
        CreateCorner(-1, 1, -1), CreateCorner(1, 1, -1), CreateCorner(1, -1, -1), CreateCorner(-1, -1, -1),
        CreateCorner(-1, 1, 1), CreateCorner(1, 1, 1), CreateCorner(1, -1, 1), CreateCorner(-1, -1, 1)
    }
    Private Shared ReadOnly Faces As Integer()() = {({0, 1, 2, 3}), ({1, 5, 6, 2}), ({5, 4, 7, 6}), ({4, 0, 3, 7}), ({0, 4, 5, 1}), ({3, 2, 6, 7})}
    Private Shared ReadOnly FaceBrushes As Brush() = {
        Brushes.BlueViolet, Brushes.Cyan, Brushes.Green, Brushes.Yellow, Brushes.Violet, Brushes.LightSkyBlue
    }

    Private ReadOnly cubes As New List(Of Cube)

    Public Sub New()
        For index As Integer = 1 To CubeCount
            cubes.Add(New Cube With {
                .AngleSpeed = RandomNumbers.Between(1, 6),
                .PhaseX = RandomNumbers.Between(0, 180), .PhaseY = RandomNumbers.Between(0, 180), .PhaseZ = RandomNumbers.Between(0, 180),
                .PhaseSpeedX = RandomNumbers.Between(1, 3), .PhaseSpeedY = RandomNumbers.Between(1, 3), .PhaseSpeedZ = RandomNumbers.Between(1, 3),
                .RangeX = RandomNumbers.Between(10, 80), .RangeY = RandomNumbers.Between(10, 120), .RangeZ = RandomNumbers.Between(20, 25)
            })
        Next
    End Sub

    Private Shared Function CreateCorner(x As Double, y As Double, z As Double) As Corner
        Return New Corner With {.X = x, .Y = y, .Z = z}
    End Function

    ''' <summary>Moves the cubes and draws them.</summary>
    ''' <param name="center">The point around which they fly.</param>
    Public Sub Draw(graphics As Graphics, center As PointF)
        For Each cube As Cube In cubes
            Move(cube)
        Next
        For Each cube As Cube In cubes.OrderBy(Function(item) item.Distance)
            Draw(graphics, center, cube)
        Next
    End Sub

    Private Shared Sub Move(cube As Cube)
        cube.Angle += 2 * cube.AngleSpeed
        cube.PhaseX += 2 * cube.PhaseSpeedX
        cube.PhaseY += 2 * cube.PhaseSpeedY
        cube.PhaseZ += 2 * cube.PhaseSpeedZ
        ' The cubes tremble a little.
        cube.X = cube.RangeX * Math.Sin((cube.PhaseX + RandomNumbers.Between(-1, 1)) * Radian)
        cube.Y = cube.RangeY * Math.Cos((cube.PhaseY + RandomNumbers.Between(-1, 2)) * Radian)
        cube.Distance = cube.RangeZ * (1 + Math.Sin(cube.PhaseZ * Radian) ^ 2)
    End Sub

    Private Shared Sub Draw(graphics As Graphics, center As PointF, cube As Cube)
        Dim turned As Corner() = Corners.Select(Function(corner) Turn(corner, cube.Angle * Radian)).ToArray()
        ' The furthest faces first: the visible ones cover the other ones.
        Dim order As IEnumerable(Of Integer) = Enumerable.Range(0, Faces.Length).
            OrderByDescending(Function(face) Faces(face).Average(Function(corner) turned(corner).Z))
        For Each face As Integer In order
            Dim outline As Point() = Faces(face).Select(
                Function(corner)
                    Dim zoom As Double = FieldOfView / (cube.Distance + turned(corner).Z)
                    Return New Point(CInt(center.X + cube.X + turned(corner).X * zoom), CInt(center.Y + cube.Y + turned(corner).Y * zoom))
                End Function).ToArray()
            graphics.FillPolygon(FaceBrushes(face), outline)
        Next
    End Sub

    ''' <summary>Turns a corner by the same angle around the three axes, one after the other.</summary>
    Private Shared Function Turn(corner As Corner, angle As Double) As Corner
        Dim cosine As Double = Math.Cos(angle)
        Dim sine As Double = Math.Sin(angle)
        Dim aroundX As Corner = CreateCorner(corner.X, corner.Y * cosine - corner.Z * sine, corner.Y * sine + corner.Z * cosine)
        Dim aroundY As Corner = CreateCorner(aroundX.Z * sine + aroundX.X * cosine, aroundX.Y, aroundX.Z * cosine - aroundX.X * sine)
        Return CreateCorner(aroundY.X * cosine - aroundY.Y * sine, aroundY.X * sine + aroundY.Y * cosine, aroundY.Z)
    End Function

End Class
