Public Class Form1
    Private playlist As New List(Of String)() ' Store selected files
    Private currentIndex As Integer = -1      ' Keep track of which file is playing

    Private Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Media Files|*.mp3;*.wav;*.mp4;*.avi|All Files|*.*"
            ofd.Multiselect = True ' allow multiple files
            If ofd.ShowDialog() = DialogResult.OK Then
                playlist.Clear()
                playlist.AddRange(ofd.FileNames)
                currentIndex = 0
                PlayFile(currentIndex)
            End If
        End Using
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If playlist.Count > 0 AndAlso currentIndex < playlist.Count - 1 Then
            currentIndex += 1
            PlayFile(currentIndex)
        End If
    End Sub

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        If playlist.Count > 0 AndAlso currentIndex > 0 Then
            currentIndex -= 1
            PlayFile(currentIndex)
        End If
    End Sub

    Private Sub PlayFile(index As Integer)
        AxWindowsMediaPlayer1.URL = playlist(index)
        AxWindowsMediaPlayer1.Ctlcontrols.play()
    End Sub

End Class
