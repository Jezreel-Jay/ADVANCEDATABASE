Public Class Form4

    Private StudentID As Integer
    Private StudentFirst As String
    Private StudentLast As String

    ' Call this from the Login Form
    Public Sub SetStudentInfo(id As Integer, fname As String, lname As String)
        StudentID = id
        StudentFirst = fname
        StudentLast = lname
    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = "Welcome Student: " & StudentFirst & " " & StudentLast
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim result As DialogResult = MessageBox.Show(
            "Are you sure you want to logout?",
            "Logout Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If result = DialogResult.Yes Then
            Form1.Show()   ' Return to login form
            Me.Close()     ' Close student dashboard
        End If
    End Sub

End Class
