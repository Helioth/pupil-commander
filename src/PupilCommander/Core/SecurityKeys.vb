''' <summary>Computes the keys that the game asks for with every creation and every fight.</summary>
Public NotInheritable Class SecurityKeys

    Private Shared ReadOnly RoundConstants As UInteger() = {&H5A827999UI, &H6ED9EBA1UI, &H8F1BBCDCUI, &HCA62C1D6UI}

    Private Sub New()
    End Sub

    ''' <summary>Key of a fight.</summary>
    ''' <param name="brute">Name of the brute that attacks.</param>
    ''' <param name="opponent">Name of its opponent.</param>
    ''' <param name="experience">Experience of the brute, as given by the page that announces the fight.</param>
    Public Shared Function FightKey(brute As String, opponent As String, experience As String) As String
        Const Salt As String = "53q'F?,n' ~+5cD"""
        Return Digest(brute & Salt & experience & Salt & opponent).Substring(22, 12)
    End Function

    ''' <summary>Value of the X-Http-Magic header that goes with the creation of a pupil.</summary>
    ''' <param name="pupil">Name of the pupil.</param>
    ''' <param name="graphicCode">Graphic code of the pupil.</param>
    ''' <param name="randomKey">Key made by <see cref="NewRandomKey"/>.</param>
    ''' <param name="masterKey">Number read in the page of the master.</param>
    ''' <param name="master">Name of the master.</param>
    Public Shared Function CreationMagic(pupil As String, graphicCode As String, randomKey As String, masterKey As String, master As String) As String
        Return Digest(pupil & ">?&td8q*67VJE7bM" & graphicCode & "ai^f;~o'hC2n" & randomKey & "?" & masterKey & "!" & master).Substring(15, 12)
    End Function

    ''' <summary>Key that proves the name and the graphic code of a new pupil.</summary>
    Public Shared Function CreationKey(pupil As String, graphicCode As String) As String
        Using hash As MD5 = MD5.Create()
            Dim bytes As Byte() = hash.ComputeHash(Encoding.ASCII.GetBytes(graphicCode & "MuAtIc2swo" & pupil))
            Return String.Concat(bytes.Take(6).Select(Function(value) value.ToString("x2")))
        End Using
    End Function

    ''' <summary>Makes the 32 random characters sent with the creation of a pupil.</summary>
    Public Shared Function NewRandomKey() As String
        Dim key(31) As Char
        For position As Integer = 0 To key.Length - 1
            key(position) = ChrW(RandomNumbers.Between(55, 116)) ' The game used these 62 characters.
        Next
        Return New String(key)
    End Function

    ''' <summary>The digest of the game: SHA-1 reduced to ten rounds, with other constants, another order and
    ''' another alphabet for the digits.</summary>
    Private Shared Function Digest(text As String) As String
        Const WordsPerBlock As Integer = 16
        Const Rounds As Integer = 10
        Dim words As UInteger() = ToWords(text)
        Dim a As UInteger = &H23016745UI
        Dim b As UInteger = &HEFCDAB89UI
        Dim c As UInteger = &H98BADCFEUI
        Dim d As UInteger = &H10325476UI
        Dim e As UInteger = &HC3D2E1F0UI
        For block As Integer = 0 To words.Length - 1 Step WordsPerBlock
            Dim previousA As UInteger = a
            Dim previousB As UInteger = b
            Dim previousC As UInteger = c
            Dim previousD As UInteger = d
            Dim previousE As UInteger = e
            For round As Integer = 0 To Rounds - 1
                Dim stage As Integer = Math.Min(round \ 2, 3)
                Dim rotated As UInteger = Add(RotateLeft(a, 5), Mix(stage, b, c, d), e, words(block + round), RoundConstants(stage))
                e = d
                d = c
                c = RotateLeft(b, 27)
                b = a
                a = rotated
            Next
            ' The game really exchanges b and d here.
            a = Add(a, previousA)
            b = Add(b, previousD)
            c = Add(c, previousC)
            d = Add(d, previousB)
            e = Add(e, previousE)
        Next
        Return ToDigits(a) & ToDigits(e) & ToDigits(c) & ToDigits(d) & ToDigits(b)
    End Function

    Private Shared Function Mix(stage As Integer, b As UInteger, c As UInteger, d As UInteger) As UInteger
        Select Case stage
            Case 0 : Return (b And c) Or ((Not b) And d)
            Case 2 : Return (b And c) Or (b And d) Or (c And d)
            Case Else : Return b Xor c Xor d
        End Select
    End Function

    ''' <summary>Cuts a text into 32-bit words, with the usual SHA-1 padding.</summary>
    Private Shared Function ToWords(text As String) As UInteger()
        Dim blocks As Integer = ((text.Length + 8) >> 6) + 1
        Dim words(blocks * 16 - 1) As UInteger
        For position As Integer = 0 To text.Length - 1
            words(position >> 2) = words(position >> 2) Or (CUInt(Asc(text(position))) << ShiftOf(position))
        Next
        words(text.Length >> 2) = words(text.Length >> 2) Or (128UI << ShiftOf(text.Length))
        words(words.Length - 1) = CUInt(text.Length * 8)
        Return words
    End Function

    Private Shared Function ShiftOf(position As Integer) As Integer
        Return 24 - (position Mod 4) * 8
    End Function

    Private Shared Function RotateLeft(value As UInteger, count As Integer) As UInteger
        Return (value << count) Or (value >> (32 - count))
    End Function

    Private Shared Function Add(ParamArray values As UInteger()) As UInteger
        Dim sum As ULong = 0
        For Each value As UInteger In values
            sum += value
        Next
        Return CUInt(sum And UInteger.MaxValue)
    End Function

    Private Shared Function ToDigits(value As UInteger) As String
        Const Alphabet As String = "abcdfe0123456798"
        Dim digits(7) As Char
        For position As Integer = 0 To digits.Length - 1
            digits(position) = Alphabet(CInt((value >> (28 - position * 4)) And 15UI))
        Next
        Return New String(digits)
    End Function

End Class
