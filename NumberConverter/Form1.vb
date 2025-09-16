Public Class Form1
    Private Sub btnEnter_Click(sender As Object, e As EventArgs) Handles btnEnter.Click
        Try
            Dim num As String = txtNumber.Text
            lblResult.Text = Convert.ToInt32(num)
        Catch ex As FormatException
            lblResult.Text = "Invalid input"
        End Try
    End Sub
End Class
