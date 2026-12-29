''' <summary>Choices of the user for the names of the new pupils.</summary>
Public Class NameOptions

    Public Const MaximumPrefixLength As Integer = 5
    ''' <summary>With the longest prefix, it still leaves room for one syllable.</summary>
    Public Const MaximumNumberLength As Integer = 9

    Private keptPrefix As String = ""

    Public Property HasPrefix As Boolean
    ''' <summary>First characters of every name. The game did not always distinguish two names with the same first
    ''' characters, so only <see cref="MaximumPrefixLength"/> of them are kept.</summary>
    Public Property Prefix As String
        Get
            Return keptPrefix
        End Get
        Set(value As String)
            keptPrefix = Left(value, MaximumPrefixLength)
        End Set
    End Property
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

''' <summary>Invents the names of the new pupils, with at most <see cref="BruteName.MaximumLength"/> characters.</summary>
Public NotInheritable Class NameGenerator

    Private Const Digits As String = "0123456789"
    Private Const Letters As String = "abcdefghijklmnopqrstuvwxyz"
    ''' <summary>Length of the shortest syllable: one consonant and one vowel.</summary>
    Private Const ShortestSyllable As Integer = 2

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
        Dim prefix As String = If(options.HasPrefix, options.Prefix, "")
        Dim number As String = If(options.HasNumber, CStr(RandomNumbers.Between(options.NumberMinimum, options.NumberMaximum)), "")
        Dim room As Integer = BruteName.MaximumLength - prefix.Length - number.Length
        Dim middle As New StringBuilder
        If options.HasRandomSequence Then AppendRandomSequence(middle, options, room)
        If options.IsPronounceable Then AppendSyllables(middle, options, room - middle.Length)
        Return prefix & middle.ToString() & number
    End Function

    ''' <param name="room">Number of characters that the name can still receive.</param>
    Private Shared Sub AppendRandomSequence(name As StringBuilder, options As NameOptions, room As Integer)
        Dim characters As String = Digits & Letters
        If Not options.LettersAndDigits Then
            If options.DigitsOnly Then
                characters = Digits
            ElseIf options.LettersOnly Then
                characters = Letters
            End If
        End If
        For position As Integer = 1 To Math.Min(options.RandomSequenceLength, room)
            name.Append(RandomNumbers.CharacterOf(characters))
        Next
    End Sub

    ''' <param name="room">Number of characters that the name can still receive.</param>
    Private Shared Sub AppendSyllables(name As StringBuilder, options As NameOptions, room As Integer)
        Dim count As Integer = Math.Min(RandomNumbers.Between(options.SyllablesMinimum, options.SyllablesMaximum), room \ ShortestSyllable)
        Dim startsWithVowel As Boolean = RandomNumbers.Between(0, 1) = 1
        For following As Integer = count - 1 To 0 Step -1
            Dim syllable As String
            Do
                syllable = RandomNumbers.ItemOf(If(startsWithVowel, Vowels, Consonants)) &
                           RandomNumbers.ItemOf(If(startsWithVowel, Consonants, Vowels))
            Loop While syllable.Length > room - following * ShortestSyllable ' The following ones need their room too.
            name.Append(syllable)
            room -= syllable.Length
        Next
    End Sub

    ''' <summary>Repeats every group according to its weight.</summary>
    Private Shared Function BuildList(groups As String) As IReadOnlyList(Of String)
        Dim list As New List(Of String)
        For Each group As String In groups.Split(" "c)
            Dim parts As String() = group.Split(":"c)
            Dim weight As Integer = If(parts.Length > 1, Integer.Parse(parts(1), CultureInfo.InvariantCulture), DefaultWeight)
            list.AddRange(Enumerable.Repeat(parts(0), weight))
        Next
        Return list
    End Function

End Class
