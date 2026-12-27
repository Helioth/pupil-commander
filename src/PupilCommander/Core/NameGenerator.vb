''' <summary>Choices of the user for the names of the new pupils.</summary>
Public Class NameOptions
    Public Property HasPrefix As Boolean
    Public Property Prefix As String = ""
    ''' <summary>Adds a number between <see cref="NumberMinimum"/> and <see cref="NumberMaximum"/> at the end.</summary>
    Public Property HasNumber As Boolean
    Public Property NumberMinimum As Integer
    Public Property NumberMaximum As Integer
    ''' <summary>Adds a sequence of random characters.</summary>
    Public Property HasRandomSequence As Boolean
    Public Property RandomSequenceLength As Integer
    ''' <summary>The random sequence may contain letters and digits.</summary>
    Public Property LettersAndDigits As Boolean
    Public Property DigitsOnly As Boolean
    Public Property LettersOnly As Boolean
    ''' <summary>Adds syllables, so that the name can be pronounced.</summary>
    Public Property IsPronounceable As Boolean
    Public Property SyllablesMinimum As Integer
    Public Property SyllablesMaximum As Integer
End Class

''' <summary>Invents the names of the new pupils.</summary>
Public NotInheritable Class NameGenerator

    Private Const Digits As String = "0123456789"
    Private Const Letters As String = "abcdefghijklmnopqrstuvwxyz"

    ' How often a group of letters is drawn: the plain groups are listed 8 times, "ck:6" is listed 6 times.
    Private Const DefaultWeight As Integer = 8
    Private Const SingleVowels As String = "a e i o u"
    Private Const OtherVowels As String = "ae ai ao au aa ea eo eu ee ia io iu ii oa oe oi ou oo eau y"
    Private Const ConsonantGroups As String =
        "b c d f g h j k l m n p qu r s t v w x y z sc ch gh ph sh th wh:7 ck:6 nk:6 rk:6 sk wk:1 cl:7 fl:7 gl:7 " &
        "kl:7 ll:7 pl:7 sl:7 br:7 cr:7 dr:7 fr:7 gr:7 kr:7 pr:7 sr:7 tr:7 ss:6 st str:7 b c d f g h j k l m n p r " &
        "s t v w b c d f g h j k l m n p r s t v w br:7 dr:7 fr:7 gr:7 kr:7"

    Private Shared ReadOnly Vowels As IReadOnlyList(Of String) =
        BuildList(String.Join(" ", Enumerable.Repeat(SingleVowels, 12)) & " " & OtherVowels)
    Private Shared ReadOnly Consonants As IReadOnlyList(Of String) = BuildList(ConsonantGroups)

    Private Sub New()
    End Sub

    Public Shared Function Generate(options As NameOptions) As String
        Dim name As New StringBuilder
        If options.HasPrefix Then name.Append(options.Prefix)
        If options.HasRandomSequence Then AppendRandomSequence(name, options)
        If options.IsPronounceable Then AppendSyllables(name, options)
        If options.HasNumber Then name.Append(RandomNumbers.Between(options.NumberMinimum, options.NumberMaximum))
        Return name.ToString()
    End Function

    Private Shared Sub AppendRandomSequence(name As StringBuilder, options As NameOptions)
        Dim characters As String = Digits & Letters
        If Not options.LettersAndDigits Then
            If options.DigitsOnly Then
                characters = Digits
            ElseIf options.LettersOnly Then
                characters = Letters
            End If
        End If
        For position As Integer = 1 To options.RandomSequenceLength
            name.Append(RandomNumbers.CharacterOf(characters))
        Next
    End Sub

    Private Shared Sub AppendSyllables(name As StringBuilder, options As NameOptions)
        Dim syllables As Integer = RandomNumbers.Between(options.SyllablesMinimum, options.SyllablesMaximum)
        ' Always 0: the limit is never drawn, so every name starts with a consonant.
        Dim startsWithVowel As Boolean = RandomNumbers.Between(0, 1) = 1
        For syllable As Integer = 1 To syllables
            name.Append(RandomNumbers.ItemOf(If(startsWithVowel, Vowels, Consonants)))
            name.Append(RandomNumbers.ItemOf(If(startsWithVowel, Consonants, Vowels)))
        Next
    End Sub

    ''' <summary>Repeats every group according to its weight and adds an empty place after it.</summary>
    ''' <remarks>The empty places give the names where two consonants or two vowels follow each other.</remarks>
    Private Shared Function BuildList(groups As String) As IReadOnlyList(Of String)
        Dim list As New List(Of String)
        For Each group As String In groups.Split(" "c)
            Dim parts As String() = group.Split(":"c)
            Dim weight As Integer = If(parts.Length > 1, Integer.Parse(parts(1), CultureInfo.InvariantCulture), DefaultWeight)
            list.AddRange(Enumerable.Repeat(parts(0), weight))
            list.Add("")
        Next
        Return list
    End Function

End Class
