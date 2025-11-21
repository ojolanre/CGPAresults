Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Age As Integer
        Dim CGPA As Double

        Integer.TryParse(TextBox1.Text, Age)
        Double.TryParse(TextBox2.Text, CGPA)

        If CGPA < 0 Or CGPA > 5.0 Then
            MessageBox.Show("Not eligible.")
        ElseIf (Age < 18) Then
            MessageBox.Show("Not eligible.")
        Else
            MessageBox.Show("You are eligible.")
        End If


    End Sub
End Class
