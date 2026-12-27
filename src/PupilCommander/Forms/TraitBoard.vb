''' <summary>Shows a pet or a speciality, in the colour of its condition.</summary>
Friend Class TraitPicture

    Private ReadOnly box As PictureBox
    Private ReadOnly images As ImageList
    Private ReadOnly positions As Integer()
    Private currentCondition As TraitCondition

    ''' <param name="positions">Places in the list of the pictures for each <see cref="TraitCondition"/>.</param>
    Public Sub New(box As PictureBox, images As ImageList, ParamArray positions As Integer())
        Me.box = box
        Me.images = images
        Me.positions = positions
        ShowCondition(TraitCondition.Ignored)
    End Sub

    Public Property Condition As TraitCondition
        Get
            Return currentCondition
        End Get
        Set(value As TraitCondition)
            currentCondition = value
            ShowCondition(value)
        End Set
    End Property

    ''' <summary>Lets the user click on the picture.</summary>
    Public Sub React(onClick As Action)
        AddHandler box.Click, Sub() onClick()
        AddHandler box.MouseEnter, Sub() If Condition = TraitCondition.Ignored Then ShowCondition(TraitCondition.Wanted)
        AddHandler box.MouseLeave, Sub() ShowCondition(Condition)
    End Sub

    ''' <summary>Goes to the next condition: wanted, then refused, then ignored again.</summary>
    Public Sub MoveToNextCondition()
        Condition = CType((Condition + 1) Mod 3, TraitCondition)
    End Sub

    Private Sub ShowCondition(shown As TraitCondition)
        box.Image = images.Images(positions(shown))
    End Sub

End Class

''' <summary>The pets, the specialities and the weapons, laid out in the same way in the search engine and in the offline
''' predictor.</summary>
Friend Class TraitBoard

    Public ReadOnly Property Specialities As New Dictionary(Of Speciality, TraitPicture)
    Public ReadOnly Property Pets As New Dictionary(Of Pet, TraitPicture)
    Public ReadOnly Property Weapons As New Dictionary(Of Weapon, CheckBox)

    ''' <summary>Finds the controls of a window by the names of what they show.</summary>
    Public Sub New(window As Form)
        window.Find(Of PictureBox)("BoardPicture").Image = SharedImages.Board
        For Each speciality As Speciality In [Enum].GetValues(GetType(Speciality))
            ' The list holds two pictures for each speciality, then all the crossed out ones.
            Specialities.Add(speciality, New TraitPicture(window.Find(Of PictureBox)(speciality.ToString() & "Picture"),
                                                          SharedImages.Specialities, 2 * speciality, 2 * speciality + 1, 56 + speciality))
        Next
        For Each pet As Pet In [Enum].GetValues(GetType(Pet))
            Pets.Add(pet, New TraitPicture(window.Find(Of PictureBox)(pet.ToString() & "Picture"), SharedImages.Pets(pet), 0, 1, 2))
        Next
        For Each weapon As Weapon In [Enum].GetValues(GetType(Weapon))
            Weapons.Add(weapon, window.Find(Of CheckBox)(weapon.ToString() & "Box"))
        Next
    End Sub

    Public Shared Sub ColorWeapon(box As CheckBox)
        box.BackColor = If(box.Checked, Color.Lime, Color.FromArgb(250, 250, 100))
    End Sub

End Class
