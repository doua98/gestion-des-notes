Public Class exer3
    Private Sub exer3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim moyenne As Double = InputBox("Entrez votre moyenne", "Saisie du moyenne")
        If moyenne >= 10 Then
            MessageBox.Show("Admis", "Resultat")
        ElseIf 8 <= moyenne OrElse moyenne < 10 Then
            MessageBox.Show("Rattrapage", "Resultat")
        Else
            MessageBox.Show("Ajourné", "Resultat")
        End If
    End Sub
End Class
