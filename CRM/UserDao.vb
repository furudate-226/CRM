Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class UserDao

    Public Function Authenticate(username As String, password As String) As Boolean
        Dim connstr As String = "Server=localhost;Database=CRM;Uid=root;Pwd=Aiki0226"

        Using conn As New MySqlConnection(connstr)
            conn.Open()

            'ユーザー名とパスワードが一致するかの確認処理
            Dim sql As String = "SELECT * FROM"
        End Using
    End Function
    Public Function GetUserNames(id As Integer, username As String, email As String, password As String) As List(Of String)

        Dim connstr As String = "Server=localhost;Database=CRM;Uid=root;Pwd=Aiki0226"
        Dim userList As New List(Of String)

        Try
            Using conn As New MySqlConnection(connstr)
                conn.Open()
                MsgBox("接続成功！！")


                Dim cmd1 As New MySqlCommand("INSERT INTO users (id, username, email, password) VALUES (@id, @username, @email, @password)", conn)

                Dim newId As Integer = id
                Dim newname As String = username
                Dim newEmail As String = email
                Dim newPwd As String = password


                cmd1.Parameters.AddWithValue("@id", newId)
                cmd1.Parameters.AddWithValue("@username", newname)
                cmd1.Parameters.AddWithValue("@email", newEmail)
                cmd1.Parameters.AddWithValue("@password", newPwd)

                cmd1.ExecuteNonQuery()


                Dim cmd2 As New MySqlCommand("SELECT * FROM users", conn)
                Dim reader As MySqlDataReader = cmd2.ExecuteReader()

                While reader.Read()
                    userList.Add(reader("username").ToString())
                End While

            End Using
        Catch ex As Exception
            Throw ' フォーム側にエラーを投げる
        End Try
        Return userList
    End Function


End Class
