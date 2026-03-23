Imports MySql.Data.MySqlClient

Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim dao As New UserDao()

        Dim newId As Integer = IdTextBox.Text
        Dim N As String = NameTextBox.Text
        Dim newEmail As String = EmailTextBox.Text
        Dim newPwd As String = PwdTextBox.Text

        Try
            Dim users As List(Of String) = dao.GetUserNames(newId, N, newEmail, newPwd)
            TextBox1.Clear()

            For Each userName In users
                TextBox1.AppendText(userName & vbCrLf)
            Next
        Catch ex As Exception
            MessageBox.Show("エラー：" & ex.Message)
        End Try
    End Sub
End Class

