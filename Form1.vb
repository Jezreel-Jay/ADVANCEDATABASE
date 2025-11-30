Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Imports Mysqlx.Notice


Public Class Form1
    ' Connection string
    Private connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("DBConnection").ConnectionString

    ' Panel Paint event (can remain empty or used for design)
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        ' Optional custom panel painting here
    End Sub

    ' TextBoxes changed events (optional)
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        ' Optional code for username input changes
    End Sub

    'Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
    '    ' Optional code for password input changes
    'End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox2.PasswordChar = "•"c   ' Or use "*"c
    End Sub

    ' Button1 = Login
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim username As String = TextBox1.Text.Trim()
        Dim password As String = TextBox2.Text.Trim()

        If username = "" Or password = "" Then
            MessageBox.Show("Please enter both username and password.", "Login Required",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Using conn As New MySqlConnection(connStr)
            conn.Open()

            Dim sql As String = "
                SELECT u.user_id, u.username, r.role_name,
                       s.first_name AS s_fname, s.last_name AS s_lname,
                       i.first_name AS t_fname, i.last_name AS t_lname
                FROM Users u
                INNER JOIN Roles r ON u.role_id = r.role_id
                LEFT JOIN Students s ON u.user_id = s.user_id
                LEFT JOIN Instructors i ON u.user_id = i.user_id
                WHERE u.username=@u AND u.password_hash = SHA2(@p, 256)
                LIMIT 1;"

            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@u", username)
            cmd.Parameters.AddWithValue("@p", password)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                Dim role As String = reader("role_name").ToString()
                Dim userId As Integer = Convert.ToInt32(reader("user_id"))

                Select Case role.ToLower()
                    Case "admin"
                        Dim adminForm As New Form2()
                        adminForm.Show()
                        Me.Hide()

                    Case "teacher"
                        'Dim tDash As New TeacherDashboard()
                        'Dim fname As String = reader("t_fname").ToString()
                        'Dim lname As String = reader("t_lname").ToString()
                        'tDash.SetTeacherInfo(userId, fname, lname)
                        'tDash.Show()
                        'Me.Hide()


                        Dim tDash As New Form3()

                        Dim fname As String = reader("t_fname").ToString()
                        Dim lname As String = reader("t_lname").ToString()

                        tDash.SetTeacherInfo(userId, fname, lname)
                        tDash.Show()
                        Me.Hide()


                    Case "student"
                        'Dim sDash As New StudentDashboard()
                        'Dim fname As String = reader("s_fname").ToString()
                        'Dim lname As String = reader("s_lname").ToString()
                        'sDash.SetStudentInfo(userId, fname, lname)
                        'sDash.Show()
                        'Me.Hide()

                        Dim sDash As New Form4()


                        Dim fname As String = reader("s_fname").ToString()
                        Dim lname As String = reader("s_lname").ToString()

                        sDash.SetStudentInfo(userId, fname, lname)
                        sDash.Show()
                        Me.Hide()

                    Case Else
                        MessageBox.Show("Unknown role. Contact administrator.", "Login Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Select
            Else
                MessageBox.Show("Invalid username or password.", "Access Denied",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Using
    End Sub
End Class

