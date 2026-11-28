Imports System.Text.RegularExpressions

''' <summary>
''' Subtitles often split one sentence over two or three cues ("I told him that…" / "…he should leave.").
''' Translating the pieces separately breaks word order and grammar, so continuing cues are joined into
''' one sentence for the translation, and the translation is split back over the same cues afterwards.
''' </summary>
Public Module SentenceGroups

    ''' <summary>At most this many cues are joined into one sentence.</summary>
    Public Const MaxCues As Integer = 3
    Private Const MaxChars As Integer = 240
    ''' <summary>Cues further apart than this belong to different sentences.</summary>
    Private Const MaxGapSeconds As Double = 2.0

    Public Class Group
        ''' <summary>Indexes of the cues in this sentence (consecutive).</summary>
        Public Property Cues As New List(Of Integer)
        ''' <summary>Text sent to the translator.</summary>
        Public Property Text As String
    End Class

    ''' <summary>Characters that end a sentence (the closing curly quote is added with ChrW: VB reads it as a string quote).</summary>
    Private ReadOnly SentenceEnd As String = ".!?;:♪""»)]" & ChrW(&H201D)

    Private ReadOnly Ellipsis As New Regex("^(\.\.\.|…)\s*|\s*(\.\.\.|…)$")

    ''' <summary>
    ''' Groups the cues to translate. <paramref name="texts"/> = cue texts (without leading {\an8} tags),
    ''' <paramref name="todo"/> = indexes to translate in order, <paramref name="times"/> = start/end in seconds.
    ''' </summary>
    Public Function Build(texts As IList(Of String), todo As IList(Of Integer), times As IList(Of (Start As Double, [End] As Double)), joinSentences As Boolean) As List(Of Group)
        Dim result As New List(Of Group)
        Dim cur As Group = Nothing
        For Each i In todo
            If cur IsNot Nothing AndAlso joinSentences Then
                Dim last = cur.Cues(cur.Cues.Count - 1)
                If i = last + 1 AndAlso cur.Cues.Count < MaxCues AndAlso
                   cur.Text.Length + texts(i).Length < MaxChars AndAlso
                   times(i).Start - times(last).End <= MaxGapSeconds AndAlso
                   Continues(texts(last), texts(i)) Then
                    cur.Text = JoinText(cur.Text, texts(i))
                    cur.Cues.Add(i)
                    Continue For
                End If
            End If
            cur = New Group With {.Text = texts(i)}
            cur.Cues.Add(i)
            result.Add(cur)
        Next
        Return result
    End Function

    ''' <summary>True when cue <paramref name="b"/> continues the sentence of cue <paramref name="a"/>.</summary>
    Public Function Continues(a As String, b As String) As Boolean
        Dim x = If(a, "").Trim(), y = If(b, "").Trim()
        If x.Length = 0 OrElse y.Length = 0 Then Return False
        ' formatting tags or dialogue ("- Hi." / "- Hello.") are never joined
        If x.Contains("<"c) OrElse y.Contains("<"c) OrElse x.Contains("{"c) OrElse y.Contains("{"c) Then Return False
        If IsDialogue(x) OrElse IsDialogue(y) Then Return False
        Dim nextStartsLower = Char.IsLower(y.TrimStart("."c, "…"c, " "c).FirstOrDefault())
        If x.EndsWith("...") OrElse x.EndsWith("…") Then
            ' "I think..." + "...that's right" / "that's right" continue; "I think..." + "What?" does not
            Return y.StartsWith("...") OrElse y.StartsWith("…") OrElse nextStartsLower
        End If
        Dim lastChar = x(x.Length - 1)
        If SentenceEnd.Contains(lastChar) Then Return False
        Return True ' ends with a letter, comma or dash: the sentence goes on
    End Function

    Private Function IsDialogue(t As String) As Boolean
        Return t.Split(vbLf).Any(Function(l) l.TrimStart().StartsWith("-") OrElse l.TrimStart().StartsWith("–"))
    End Function

    Private Function JoinText(a As String, b As String) As String
        Dim x = a.Replace(vbLf, " ").Trim()
        Dim y = b.Replace(vbLf, " ").Trim()
        If (x.EndsWith("...") OrElse x.EndsWith("…")) AndAlso (y.StartsWith("...") OrElse y.StartsWith("…")) Then
            x = Ellipsis.Replace(x, "").TrimEnd()
            y = Ellipsis.Replace(y, "").TrimStart()
        End If
        Return x & " " & y
    End Function

    ''' <summary>
    ''' Splits a translated sentence back over <paramref name="weights"/>.Count cues, in proportion to the
    ''' original lengths, at spaces – preferably right after punctuation. Nothing when there are too few words.
    ''' </summary>
    Public Function SplitBack(translation As String, weights As IList(Of Integer)) As List(Of String)
        Dim t = If(translation, "").Replace(vbLf, " ").Trim()
        Dim k = weights.Count
        If k <= 1 Then Return New List(Of String) From {t}
        Dim spaces As New List(Of Integer)
        For p = 1 To t.Length - 2
            If t(p) = " "c AndAlso t(p - 1) <> " "c Then spaces.Add(p)
        Next
        If spaces.Count < k - 1 Then Return Nothing
        Dim total = Math.Max(1, weights.Sum())
        Dim cuts As New List(Of Integer)
        Dim acc = 0
        Dim minIdx = 0
        For part = 0 To k - 2
            acc += weights(part)
            Dim target = t.Length * acc / total
            Dim best = -1, bestCost = Double.MaxValue
            ' leave at least one space for every remaining cut
            For si = minIdx To spaces.Count - (k - 1 - part)
                Dim pos = spaces(si)
                Dim cost = Math.Abs(pos - target)
                If ",.;:!?…".Contains(t(pos - 1)) Then cost -= 10 ' a break after punctuation reads naturally
                If cost < bestCost Then bestCost = cost : best = si
            Next
            If best < 0 Then Return Nothing
            cuts.Add(spaces(best))
            minIdx = best + 1
        Next
        Dim parts As New List(Of String)
        Dim startPos = 0
        For Each c In cuts
            parts.Add(t.Substring(startPos, c - startPos).Trim())
            startPos = c + 1
        Next
        parts.Add(t.Substring(startPos).Trim())
        If parts.Any(Function(p) p.Length = 0) Then Return Nothing
        Return parts
    End Function

End Module
