''' <summary>Balls that fall, bounce against the edges of a window and collide.</summary>
''' <remarks>The collisions are inelastic, with a different elasticity for each ball, in a gravitation field and with a drag force
''' that grows with the square of the speed. The balls do not spin, and only collisions between two balls are considered.</remarks>
Friend Class BouncingBalls

    Private Const HeightOfStart As Single = 40
    Private Const MaximumSpeed As Single = 80
    Private Const Gravity As Single = 0.2
    Private Const Drag As Single = 0.0002
    Private Const Restitution As Single = 0.95 ' Steel on steel.

    Private Class Ball
        Public X As Single
        Public Y As Single
        Public SpeedX As Single
        Public SpeedY As Single
        Public Elasticity As Single
    End Class

    Private ReadOnly balls As New List(Of Ball)
    Private ReadOnly diameter As Integer
    Private ReadOnly width As Integer
    Private ReadOnly height As Integer

    Public Sub New(count As Integer, diameter As Integer, width As Integer, height As Integer)
        Me.diameter = diameter
        Me.width = width
        Me.height = height
        Randomize()
        While balls.Count < count
            Dim ball As New Ball With {
                .X = width * Rnd() - diameter, .Y = HeightOfStart * Rnd(), .SpeedX = (-1 + 2 * Rnd()) * 3, .Elasticity = CSng(0.9 + Rnd() / 10)
            }
            If Not balls.Any(Function(other) Touch(ball, other)) Then balls.Add(ball)
        End While
    End Sub

    Public Function LocationOf(index As Integer) As Point
        Return New Point(CInt(balls(index).X), CInt(balls(index).Y))
    End Function

    ''' <summary>Pushes a ball further in its direction, with a random force.</summary>
    Public Sub Kick(index As Integer, force As Single)
        Dim ball As Ball = balls(index)
        ball.SpeedX = Kick(ball.SpeedX, force)
        ball.SpeedY = Kick(ball.SpeedY, force)
    End Sub

    Private Shared Function Kick(speed As Single, force As Single) As Single
        Dim direction As Integer = If(speed < 0, -1, 1)
        Dim newSpeed As Single = (speed + direction) * Rnd() * force
        Return If(Math.Abs(newSpeed) < MaximumSpeed, newSpeed, speed)
    End Function

    Public Sub Move()
        For index As Integer = 0 To balls.Count - 1
            Dim ball As Ball = balls(index)
            For Each other As Ball In balls.Skip(index + 1)
                If Touch(ball, other) Then Collide(ball, other)
            Next
            ball.X += ball.SpeedX
            ball.Y += ball.SpeedY + Gravity / 2
            Bounce(ball)
        Next
        For Each ball As Ball In balls
            ball.SpeedX = CSng(ball.SpeedX * (1 - Drag * ball.SpeedX ^ 2))
            ball.SpeedY = CSng((ball.SpeedY + Gravity) * (1 - Drag * ball.SpeedX ^ 2))
        Next
    End Sub

    Private Function Touch(ball As Ball, other As Ball) As Boolean
        Return Math.Abs(ball.X - other.X) <= diameter AndAlso Math.Abs(ball.Y - other.Y) <= diameter
    End Function

    Private Sub Collide(ball As Ball, other As Ball)
        ' Two balls at the same place: a small distance avoids a division by zero.
        Dim distance As Double = Math.Max(diameter / 500, Math.Sqrt((ball.X - other.X) ^ 2 + (ball.Y - other.Y) ^ 2))
        Dim directionX As Double = (ball.X - other.X) / distance
        Dim directionY As Double = (ball.Y - other.Y) / distance
        If distance < diameter Then
            Dim shift As Double = (diameter - distance) / 2
            ball.X = CSng(ball.X + shift * directionX)
            ball.Y = CSng(ball.Y + shift * directionY)
            other.X = CSng(other.X - shift * directionX)
            other.Y = CSng(other.Y - shift * directionY)
        End If
        Dim impulse As Double = (1 + Restitution) / 2 *
                                ((ball.SpeedX - other.SpeedX) * directionX + (ball.SpeedY - other.SpeedY) * directionY)
        ball.SpeedX = CSng(ball.SpeedX - impulse * directionX)
        ball.SpeedY = CSng(ball.SpeedY - impulse * directionY)
        other.SpeedX = CSng(other.SpeedX + impulse * directionX)
        other.SpeedY = CSng(other.SpeedY + impulse * directionY)
    End Sub

    Private Sub Bounce(ball As Ball)
        If ball.X <= 0 OrElse ball.X + diameter >= width Then
            ball.X = Math.Max(0, Math.Min(width - diameter, ball.X))
            ball.SpeedX = -ball.SpeedX * ball.Elasticity
        End If
        If ball.Y <= 0 OrElse ball.Y + diameter >= height Then
            ball.Y = Math.Max(0, Math.Min(height - diameter, ball.Y))
            ball.SpeedY = -ball.SpeedY * ball.Elasticity
        End If
    End Sub

End Class
