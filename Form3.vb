Public Class Form3

    Private TeacherID As Integer
    Private TeacherFirst As String
    Private TeacherLast As String

    ' Call this from the Login Form
    Public Sub SetTeacherInfo(id As Integer, fname As String, lname As String)
        TeacherID = id
        TeacherFirst = fname
        TeacherLast = lname
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "Welcome Teacher: " & TeacherFirst & " " & TeacherLast
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim result As DialogResult = MessageBox.Show(
        "Are you sure you want to logout?",
        "Logout Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If result = DialogResult.Yes Then
            Form1.Show()   ' go back to login form
            Me.Close()     ' close current dashboard
        End If
    End Sub

End Class
