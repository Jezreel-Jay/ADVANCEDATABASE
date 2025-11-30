Imports System.Security.Principal
Imports MySql.Data.MySqlClient
Imports System.Drawing
Imports System.Text
Imports System.Security.Cryptography
Imports System.Text.RegularExpressions

Public Class Form2

    '===== DB CONNECTION =====
    Private connStr As String = System.Configuration.ConfigurationManager.ConnectionStrings("DBConnection").ConnectionString

    '===== USER CONTROL VARIABLE =====
    Private manageUserUC As UserControl1

    '===== PANEL CONTAINER FOR USERCONTROL =====
    Private PanelContainer As Panel = Nothing

    '===== ACCOUNT BUTTON MENU =====
    Private isMenuVisible As Boolean = False
    Private Sub BtnAccount_Click(sender As Object, e As EventArgs) Handles BtnAccount.Click
        If Not isMenuVisible Then
            ContextMenuStrip1.Show(BtnAccount, New Point(0, BtnAccount.Height))
            isMenuVisible = True
        Else
            ContextMenuStrip1.Hide()
            isMenuVisible = False
        End If
    End Sub

    Private Sub SettingsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SettingsToolStripMenuItem.Click
        MessageBox.Show("Settings clicked")
    End Sub

    Private Sub LogoutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogoutToolStripMenuItem.Click
        If MessageBox.Show("Are you sure you want to logout?", "Logout",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim login As New Form1()
            login.Show()
            Me.Close()
        End If
    End Sub

    '==============================
    ' FORM LOAD
    '==============================
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        EnsurePanelContainer()
        Label1_Click(Label1, EventArgs.Empty)

        ' Password TextBoxes show * for security
        TextBox4.UseSystemPasswordChar = True ' New/Change password
        TextBox5.UseSystemPasswordChar = True ' Confirm password

        TextBox10.UseSystemPasswordChar = True ' Student password
        TextBox11.UseSystemPasswordChar = True ' Student confirm password

        ' Initialize course items (for ContextMenuStrip2)
        ContextMenuStrip2.Items.Clear()
        Dim items As String() = {"BS Accountancy", "BS Computer Science", "BS Biology", "BS Information Technology"}
        For Each it In items
            Dim tsi As New ToolStripMenuItem(it)
            AddHandler tsi.Click, Sub(s, ee) DepartmentMenuItem_Click(s, ee)
            ContextMenuStrip2.Items.Add(tsi)
        Next

        ' Make TextBox6 clickable for dropdown
        AddHandler TextBox6.Click, AddressOf TextBox6_Click

        ' Load instructors
        LoadInstructorTab()
        ' Load student list on startup
        ' ========================
        LoadStudentTab()
    End Sub

    '==============================
    ' TextBox6 CLICK TO SHOW DEPARTMENT DROPDOWN
    '==============================
    Private Sub TextBox6_Click(sender As Object, e As EventArgs)
        ContextMenuStrip2.Show(TextBox6, New Point(0, TextBox6.Height))
    End Sub

    '==============================
    ' DEPARTMENT MENU ITEM CLICK
    '==============================
    Private Sub DepartmentMenuItem_Click(sender As Object, e As EventArgs)
        Dim tsi As ToolStripMenuItem = TryCast(sender, ToolStripMenuItem)
        If tsi IsNot Nothing Then TextBox6.Text = tsi.Text
    End Sub

    '==============================
    ' ENSURE PANEL CONTAINER EXISTS
    '==============================
    Private Sub EnsurePanelContainer()
        If Me.Controls.OfType(Of Panel)().Any(Function(p) p.Name = "PanelContainer") Then
            PanelContainer = Me.Controls.OfType(Of Panel)().First(Function(p) p.Name = "PanelContainer")
            Return
        End If

        PanelContainer = New Panel()
        PanelContainer.Name = "PanelContainer"
        If Me.Controls.ContainsKey("Panel1") Then
            Dim topPanel As Control = Me.Controls("Panel1")
            PanelContainer.Top = topPanel.Bottom + 5
            PanelContainer.Left = 0
            PanelContainer.Width = Me.ClientSize.Width
            PanelContainer.Height = Me.ClientSize.Height - PanelContainer.Top
            PanelContainer.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Else
            PanelContainer.Dock = DockStyle.Fill
        End If
        PanelContainer.Visible = False
        Me.Controls.Add(PanelContainer)
        PanelContainer.BringToFront()
    End Sub

    '==============================
    ' RESET LABEL STYLES
    '==============================
    Private Sub ResetLabelStyles()
        Label1.ForeColor = Color.Black
        Label1.Font = New Font(Label1.Font, FontStyle.Regular)
        Label2.ForeColor = Color.Black
        Label2.Font = New Font(Label2.Font, FontStyle.Regular)
    End Sub

    '==============================
    ' DASHBOARD CLICK
    '==============================
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        ResetLabelStyles()
        Label1.ForeColor = Color.Blue
        Label1.Font = New Font(Label1.Font, FontStyle.Bold)

        TabControl1.Visible = True
        DataGridView1.Visible = True

        If PanelContainer IsNot Nothing Then PanelContainer.Visible = False
        If manageUserUC IsNot Nothing Then manageUserUC.Visible = False

        TabControl1.SelectedTab = TabPage1
        LoadDashboard()
    End Sub

    '==============================
    ' MANAGE USERS CLICK
    '==============================
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
        ResetLabelStyles()
        Label2.ForeColor = Color.Blue
        Label2.Font = New Font(Label2.Font, FontStyle.Bold)

        TabControl1.Visible = False
        DataGridView1.Visible = False

        EnsurePanelContainer()
        PanelContainer.Visible = True

        If manageUserUC Is Nothing Then
            manageUserUC = New UserControl1()
            manageUserUC.Dock = DockStyle.Fill
            PanelContainer.Controls.Add(manageUserUC)
        End If

        manageUserUC.Visible = True
        manageUserUC.BringToFront()
    End Sub

    '==============================
    ' LOAD DASHBOARD DATA
    '==============================
    Private Sub LoadDashboard()
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql As String =
                    "SELECT 
                        (SELECT COUNT(*) FROM Users) AS TotalUsers,
                        (SELECT COUNT(*) FROM Instructors) AS TotalTeachers,
                        (SELECT COUNT(*) FROM Students) AS TotalStudents;"
                Dim da As New MySqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                DataGridView1.DataSource = dt
            End Using
            ConfigureGrid(DataGridView1)
        Catch ex As Exception
            MessageBox.Show("Dashboard load error: " & ex.Message)
        End Try
    End Sub

    '==============================
    ' CONFIGURE GRID
    '==============================
    Private Sub ConfigureGrid(dgv As DataGridView)
        With dgv
            .ReadOnly = True
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .RowHeadersVisible = False
        End With
    End Sub

    '==============================
    ' FORM RESIZE
    '==============================
    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If PanelContainer IsNot Nothing AndAlso Me.Controls.Contains(PanelContainer) Then
            If Me.Controls.ContainsKey("Panel1") Then
                Dim topPanel As Control = Me.Controls("Panel1")
                PanelContainer.Top = topPanel.Bottom + 5
                PanelContainer.Left = 0
                PanelContainer.Width = Me.ClientSize.Width
                PanelContainer.Height = Me.ClientSize.Height - PanelContainer.Top
            Else
                PanelContainer.Dock = DockStyle.Fill
            End If
        End If
    End Sub

    '==============================
    ' ADD INSTRUCTOR
    '==============================
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim uname = TextBox1.Text.Trim()
        Dim pwd = TextBox4.Text.Trim()
        Dim confirmPwd = TextBox5.Text.Trim()
        Dim fname = TextBox2.Text.Trim()
        Dim lname = TextBox3.Text.Trim()
        Dim dept = TextBox6.Text.Trim()

        If {uname, pwd, confirmPwd, fname, lname, dept}.Any(Function(x) x = "") Then
            MessageBox.Show("Enter all fields.") : Return
        End If

        If Not ValidateFieldsForIntegrity(uname, fname, lname, dept) Then Return
        If Not IsPasswordValid(pwd) Then Return
        If pwd <> confirmPwd Then
            MessageBox.Show("Passwords do not match.") : Return
        End If

        Using conn As New MySqlConnection(connStr)
            conn.Open()
            Dim trans = conn.BeginTransaction()
            Try
                Dim roleId = GetRoleId("Teacher", conn, trans)

                Dim cmdUser As New MySqlCommand("INSERT INTO Users (username,password_hash,role_id) VALUES (@u,SHA2(@p,256),@r);", conn, trans)
                cmdUser.Parameters.AddWithValue("@u", uname)
                cmdUser.Parameters.AddWithValue("@p", pwd)
                cmdUser.Parameters.AddWithValue("@r", roleId)
                cmdUser.ExecuteNonQuery()

                Dim getId = New MySqlCommand("SELECT user_id FROM Users WHERE username=@u ORDER BY user_id DESC LIMIT 1", conn, trans)
                getId.Parameters.AddWithValue("@u", uname)
                Dim userId = Convert.ToInt32(getId.ExecuteScalar())

                Dim cmdInst As New MySqlCommand("
                    INSERT INTO Instructors (user_id,first_name,last_name,department)
                    VALUES (@id,@f,@l,@d);", conn, trans)
                cmdInst.Parameters.AddWithValue("@id", userId)
                cmdInst.Parameters.AddWithValue("@f", fname)
                cmdInst.Parameters.AddWithValue("@l", lname)
                cmdInst.Parameters.AddWithValue("@d", dept)
                cmdInst.ExecuteNonQuery()

                trans.Commit()
                MessageBox.Show("Instructor added successfully.")
                LoadInstructorTab()
            Catch ex As Exception
                trans.Rollback()
                MessageBox.Show("Error adding instructor: " & ex.Message)
            End Try
        End Using
    End Sub

    '==============================
    ' CHANGE PASSWORD BUTTON (Button3) <<< USING TEXTBOX4 AND TEXTBOX5
    '==============================
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim uname = TextBox1.Text.Trim()
        Dim fname = TextBox2.Text.Trim()
        Dim lname = TextBox3.Text.Trim()
        Dim dept = TextBox6.Text.Trim()
        Dim newPwd = TextBox4.Text.Trim() ' <<< Change password field
        Dim confirmPwd = TextBox5.Text.Trim() ' <<< Confirm password field

        If {uname, fname, lname, dept, newPwd, confirmPwd}.Any(Function(x) x = "") Then
            MessageBox.Show("Enter all fields.") : Return
        End If

        If Not IsPasswordValid(newPwd) Then Return
        If newPwd <> confirmPwd Then
            MessageBox.Show("Passwords do not match.") : Return
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()

                Dim cmdFind As New MySqlCommand("
                    SELECT u.user_id 
                    FROM Users u
                    INNER JOIN Instructors i ON u.user_id = i.user_id
                    WHERE u.username=@uname AND i.first_name=@fname AND i.last_name=@lname AND i.department=@dept
                    LIMIT 1;", conn)
                cmdFind.Parameters.AddWithValue("@uname", uname)
                cmdFind.Parameters.AddWithValue("@fname", fname)
                cmdFind.Parameters.AddWithValue("@lname", lname)
                cmdFind.Parameters.AddWithValue("@dept", dept)

                Dim res = cmdFind.ExecuteScalar()
                If res Is Nothing Then
                    MessageBox.Show("User not found with the provided details.")
                    Return
                End If

                Dim userId = Convert.ToInt32(res)
                Dim cmdUpdate As New MySqlCommand("UPDATE Users SET password_hash=SHA2(@p,256) WHERE user_id=@id;", conn)
                cmdUpdate.Parameters.AddWithValue("@p", newPwd)
                cmdUpdate.Parameters.AddWithValue("@id", userId)
                cmdUpdate.ExecuteNonQuery()

                MessageBox.Show("Password changed successfully.")
            End Using
        Catch ex As Exception
            MessageBox.Show("Error changing password: " & ex.Message)
        End Try
    End Sub

    '==============================
    ' LOAD INSTRUCTOR TAB
    '==============================
    Private Sub LoadInstructorTab()
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql = "SELECT i.instructor_id, u.user_id, u.username, i.first_name AS Firstname, i.last_name AS Lastname, i.department 
                           FROM Instructors i 
                           INNER JOIN Users u ON i.user_id = u.user_id;"
                Dim dt As New DataTable()
                Dim da As New MySqlDataAdapter(sql, conn)
                da.Fill(dt)

                If TabControl1.TabPages.Count > 0 Then
                    Dim dgv As New DataGridView()
                    dgv.Dock = DockStyle.Fill
                    dgv.DataSource = dt
                    ConfigureGrid(dgv)

                    ' Safe headers
                    For Each col As DataGridViewColumn In dgv.Columns
                        Select Case col.Name.ToLower()
                            Case "user_id" : col.HeaderText = "User ID"
                            Case "username" : col.HeaderText = "Username"
                            Case "firstname" : col.HeaderText = "First Name"
                            Case "lastname" : col.HeaderText = "Last Name"
                            Case "department" : col.HeaderText = "Department"
                        End Select
                    Next

                    TabControl1.TabPages(0).Controls.Clear()
                    TabControl1.TabPages(0).Controls.Add(dgv)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading instructors: " & ex.Message)
        End Try
    End Sub

    '==============================
    ' VALIDATION
    '==============================
    Private Function IsInputValid(input As String) As Boolean
        Return Regex.IsMatch(input, "^[a-zA-Z0-9\s]+$")
    End Function

    Private Function ValidateFieldsForIntegrity(ParamArray fields() As String) As Boolean
        For Each f In fields
            If Not IsInputValid(f) Then
                MessageBox.Show("Invalid characters detected. Avoid symbols or punctuation.", "Input Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End If
        Next
        Return True
    End Function

    Private Function IsPasswordValid(pwd As String) As Boolean
        If pwd.Contains("'") OrElse pwd.Contains("""") Then
            MessageBox.Show("Password cannot contain quotes.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Function GetRoleId(roleName As String, conn As MySqlConnection, trans As MySqlTransaction) As Integer
        Dim cmd As New MySqlCommand("SELECT role_id FROM Roles WHERE role_name=@r LIMIT 1", conn, trans)
        cmd.Parameters.AddWithValue("@r", roleName)
        Dim res = cmd.ExecuteScalar()
        If res Is Nothing Then Throw New Exception("Role not found: " & roleName)
        Return Convert.ToInt32(res)
    End Function

    '==============================
    ' STUDENT LOGIC ADDED START
    '==============================

    '==============================
    ' ADD STUDENT (Button3)
    '==============================
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim uname = TextBox7.Text.Trim()
        Dim fname = TextBox8.Text.Trim()
        Dim lname = TextBox9.Text.Trim()
        Dim pwd = TextBox10.Text.Trim()
        Dim confirmPwd = TextBox11.Text.Trim()

        If {uname, fname, lname, pwd, confirmPwd}.Any(Function(x) x = "") Then
            MessageBox.Show("Enter all fields.") : Return
        End If

        If Not ValidateFieldsForIntegrity(uname, fname, lname) Then Return
        If Not IsPasswordValid(pwd) Then Return
        If pwd <> confirmPwd Then
            MessageBox.Show("Passwords do not match.") : Return
        End If

        Using conn As New MySqlConnection(connStr)
            conn.Open()
            Dim trans = conn.BeginTransaction()
            Try
                Dim roleId = GetRoleId("Student", conn, trans)

                Dim cmdUser As New MySqlCommand("INSERT INTO Users (username,password_hash,role_id) VALUES (@u,SHA2(@p,256),@r);", conn, trans)
                cmdUser.Parameters.AddWithValue("@u", uname)
                cmdUser.Parameters.AddWithValue("@p", pwd)
                cmdUser.Parameters.AddWithValue("@r", roleId)
                cmdUser.ExecuteNonQuery()

                Dim getId = New MySqlCommand("SELECT user_id FROM Users WHERE username=@u ORDER BY user_id DESC LIMIT 1", conn, trans)
                getId.Parameters.AddWithValue("@u", uname)
                Dim userId = Convert.ToInt32(getId.ExecuteScalar())

                If studentDOB = Date.MinValue Then
                    studentDOB = DateTimePicker1.Value.Date
                End If


                Dim cmdStudent As New MySqlCommand("INSERT INTO Students (user_id,first_name,last_name, date_of_birth) VALUES (@id,@f,@l,@dob);", conn, trans)
                cmdStudent.Parameters.AddWithValue("@id", userId)
                cmdStudent.Parameters.AddWithValue("@f", fname)
                cmdStudent.Parameters.AddWithValue("@l", lname)
                cmdStudent.Parameters.AddWithValue("@dob", studentDOB)
                cmdStudent.ExecuteNonQuery()

                trans.Commit()
                MessageBox.Show("Student added successfully.")
                LoadStudentTab()
            Catch ex As Exception
                trans.Rollback()
                MessageBox.Show("Error adding student: " & ex.Message)
            End Try
        End Using
    End Sub

    '==============================
    ' CHANGE STUDENT PASSWORD (Button4)
    '==============================
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim uname = TextBox7.Text.Trim()
        Dim fname = TextBox8.Text.Trim()
        Dim lname = TextBox9.Text.Trim()
        Dim newPwd = TextBox10.Text.Trim()
        Dim confirmPwd = TextBox11.Text.Trim()

        If {uname, fname, lname, newPwd, confirmPwd}.Any(Function(x) x = "") Then
            MessageBox.Show("Enter all fields.") : Return
        End If

        If Not IsPasswordValid(newPwd) Then Return
        If newPwd <> confirmPwd Then
            MessageBox.Show("Passwords do not match.") : Return
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim cmdFind As New MySqlCommand("
                SELECT u.user_id 
                FROM Users u
                INNER JOIN Students s ON u.user_id = s.user_id
                WHERE u.username=@uname AND s.first_name=@fname AND s.last_name=@lname
                LIMIT 1;", conn)
                cmdFind.Parameters.AddWithValue("@uname", uname)
                cmdFind.Parameters.AddWithValue("@fname", fname)
                cmdFind.Parameters.AddWithValue("@lname", lname)

                Dim res = cmdFind.ExecuteScalar()
                If res Is Nothing Then
                    MessageBox.Show("Student not found with the provided details.")
                    Return
                End If

                Dim userId = Convert.ToInt32(res)
                Dim cmdUpdate As New MySqlCommand("UPDATE Users SET password_hash=SHA2(@p,256) WHERE user_id=@id;", conn)
                cmdUpdate.Parameters.AddWithValue("@p", newPwd)
                cmdUpdate.Parameters.AddWithValue("@id", userId)
                cmdUpdate.ExecuteNonQuery()

                MessageBox.Show("Password changed successfully.")
                LoadStudentTab()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error changing password: " & ex.Message)
        End Try
    End Sub

    '==============================
    ' LOAD STUDENT TAB
    '==============================
    Private Sub LoadStudentTab()
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql = "SELECT s.student_id, u.user_id, u.username, s.first_name AS Firstname, s.last_name AS Lastname, s.date_of_birth
                       FROM Students s
                       INNER JOIN Users u ON s.user_id = u.user_id;"
                Dim dt As New DataTable()
                Dim da As New MySqlDataAdapter(sql, conn)
                da.Fill(dt)

                If TabControl1.TabPages.Count > 1 Then
                    '=== Student DataGridView ===
                    Dim dgv As New DataGridView()
                    dgv.Dock = DockStyle.Fill
                    dgv.DataSource = dt
                    ConfigureGrid(dgv)

                    ' Safe headers
                    For Each col As DataGridViewColumn In dgv.Columns
                        Select Case col.Name.ToLower()
                            Case "user_id" : col.HeaderText = "User ID"
                            Case "username" : col.HeaderText = "Username"
                            Case "firstname" : col.HeaderText = "First Name"
                            Case "lastname" : col.HeaderText = "Last Name"
                        End Select
                    Next

                    TabControl1.TabPages(1).Controls.Clear()
                    TabControl1.TabPages(1).Controls.Add(dgv)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading students: " & ex.Message)
        End Try
    End Sub

    Private studentDOB As Date
    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged
        ' Store the selected date in the studentDOB variable
        studentDOB = DateTimePicker1.Value
    End Sub



    '==============================
    ' STUDENT LOGIC ADDED END
    '==============================
    '==============================
    ' TABPAGE4: Setup Courses Grid
    '==============================
    Private coursesGrid As New DataGridView()

    Private Sub SetupCoursesGrid()
        If Not TabPage4.Controls.Contains(coursesGrid) Then
            coursesGrid.Dock = DockStyle.Fill
            coursesGrid.AllowUserToAddRows = False
            coursesGrid.AllowUserToDeleteRows = False
            coursesGrid.ReadOnly = True
            coursesGrid.RowHeadersVisible = False
            coursesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            coursesGrid.Columns.Clear()
            coursesGrid.Columns.Add("CourseCode", "Course Code")
            coursesGrid.Columns.Add("CourseName", "Course Name")
            coursesGrid.Columns.Add("InstructorID", "Instructor ID")
            coursesGrid.Columns.Add("Firstname", "First Name")
            coursesGrid.Columns.Add("Lastname", "Last Name")

            TabPage4.Controls.Add(coursesGrid)
        End If
    End Sub

    '==============================
    ' Load courses from database
    '==============================
    Private Sub LoadCoursesTab()
        SetupCoursesGrid()
        coursesGrid.Rows.Clear()

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql As String = "SELECT c.course_code, c.course_name, i.instructor_id, i.first_name, i.last_name
                                 FROM Courses c
                                 INNER JOIN Instructors i ON c.instructor_id = i.instructor_id
                                 ORDER BY c.course_id DESC;"
                Dim da As New MySqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                For Each row As DataRow In dt.Rows
                    coursesGrid.Rows.Add(row("course_code"), row("course_name"), row("instructor_id"), row("first_name"), row("last_name"))
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading courses: " & ex.Message)
        End Try
    End Sub

    '==============================
    ' Add Course (Button5)
    '==============================
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim courseCode As String = TextBox12.Text.Trim()
        Dim courseName As String = TextBox13.Text.Trim()
        Dim instructorInput As String = TextBox14.Text.Trim()

        If courseCode = "" Or courseName = "" Or instructorInput = "" Then
            MessageBox.Show("Enter all fields before adding a course.")
            Return
        End If

        Dim parts() As String = instructorInput.Split(New Char() {" "c}, 3)
        If parts.Length <> 3 Then
            MessageBox.Show("Instructor input must be: ID Firstname Lastname")
            Return
        End If

        Dim inputID As String = parts(0).Trim()
        Dim inputFirstname As String = parts(1).Trim()
        Dim inputLastname As String = parts(2).Trim()

        ' Validate instructor exists in TabPage1
        Dim instructorExists As Boolean = False
        For Each ctrl As Control In TabPage1.Controls
            If TypeOf ctrl Is DataGridView Then
                Dim dgv As DataGridView = CType(ctrl, DataGridView)
                For Each row As DataGridViewRow In dgv.Rows
                    If row.IsNewRow Then Continue For
                    If row.Cells("instructor_id").Value.ToString().Trim() = inputID AndAlso
                   row.Cells("Firstname").Value.ToString().Trim() = inputFirstname AndAlso
                   row.Cells("Lastname").Value.ToString().Trim() = inputLastname Then
                        instructorExists = True
                        Exit For
                    End If
                Next
            End If
            If instructorExists Then Exit For
        Next

        If Not instructorExists Then
            MessageBox.Show("Instructor not found.")
            Return
        End If

        ' Insert into database
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim cmd As New MySqlCommand("INSERT INTO Courses (course_code, course_name, instructor_id) VALUES (@c,@n,@i)", conn)
                cmd.Parameters.AddWithValue("@c", courseCode)
                cmd.Parameters.AddWithValue("@n", courseName)
                cmd.Parameters.AddWithValue("@i", inputID)
                cmd.ExecuteNonQuery()
            End Using

            LoadCoursesTab()
            TextBox12.Clear()
            TextBox13.Clear()
            TextBox14.Clear()
        Catch ex As Exception
            MessageBox.Show("Error adding course: " & ex.Message)
        End Try
    End Sub

    '==============================
    ' TABPAGE3: Setup Enrollment Grid
    '==============================
    Private enrollmentGrid As New DataGridView()

    Private Sub SetupEnrollmentGrid()
        If Not TabPage3.Controls.Contains(enrollmentGrid) Then
            enrollmentGrid.Dock = DockStyle.Fill
            enrollmentGrid.AllowUserToAddRows = False
            enrollmentGrid.AllowUserToDeleteRows = False
            enrollmentGrid.ReadOnly = True
            enrollmentGrid.RowHeadersVisible = False
            enrollmentGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            enrollmentGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            enrollmentGrid.MultiSelect = False

            enrollmentGrid.Columns.Clear()
            enrollmentGrid.Columns.Add("Firstname", "Firstname")
            enrollmentGrid.Columns.Add("Lastname", "Lastname")
            enrollmentGrid.Columns.Add("Course", "Course")
            enrollmentGrid.Columns.Add("EnrollID", "Enrollment ID")
            enrollmentGrid.Columns.Add("Instructor", "Instructor")
            enrollmentGrid.Columns.Add("EnrollDate", "Enrollment Date")

            TabPage3.Controls.Add(enrollmentGrid)
        End If
    End Sub

    '==============================
    ' Load Enrollments from DB
    '==============================
    Private Sub LoadEnrollmentTab()
        SetupEnrollmentGrid()
        enrollmentGrid.Rows.Clear()

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()
                Dim sql As String = "SELECT e.enrollment_id, s.first_name AS sFN, s.last_name AS sLN, c.course_name, 
                                        i.first_name AS iFN, i.last_name AS iLN, e.enrollment_date
                                 FROM Enrollments e
                                 INNER JOIN Students s ON e.student_id = s.student_id
                                 INNER JOIN Courses c ON e.course_id = c.course_id
                                 INNER JOIN Instructors i ON c.instructor_id = i.instructor_id
                                 ORDER BY e.enrollment_id DESC;"
                Dim da As New MySqlDataAdapter(sql, conn)
                Dim dt As New DataTable()
                da.Fill(dt)

                For Each row As DataRow In dt.Rows
                    Dim instructorFull As String = row("iFN") & " " & row("iLN")
                    enrollmentGrid.Rows.Add(row("sFN"), row("sLN"), row("course_name"), row("enrollment_id"), instructorFull, row("enrollment_date"))
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading enrollments: " & ex.Message)
        End Try
    End Sub

    '==============================
    ' Add Enrollment (Button6)
    '==============================
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim sFN = TextBox16.Text.Trim()
        Dim sLN = TextBox17.Text.Trim()
        Dim courseInput = TextBox15.Text.Trim()

        If sFN = "" Or sLN = "" Or courseInput = "" Then
            MessageBox.Show("Enter all fields.")
            Return
        End If

        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()

                ' Get student_id
                Dim cmdStudent As New MySqlCommand("SELECT student_id FROM Students WHERE first_name=@f AND last_name=@l", conn)
                cmdStudent.Parameters.AddWithValue("@f", sFN)
                cmdStudent.Parameters.AddWithValue("@l", sLN)
                Dim studentId = cmdStudent.ExecuteScalar()
                If studentId Is Nothing Then
                    MessageBox.Show("Student not found.")
                    Return
                End If

                ' Get course_id
                Dim cmdCourse As New MySqlCommand("SELECT course_id FROM Courses WHERE course_code=@c OR course_name=@c", conn)
                cmdCourse.Parameters.AddWithValue("@c", courseInput)
                Dim courseId = cmdCourse.ExecuteScalar()
                If courseId Is Nothing Then
                    MessageBox.Show("Course not found.")
                    Return
                End If

                ' Insert enrollment
                Dim cmdEnroll As New MySqlCommand("INSERT INTO Enrollments (student_id, course_id) VALUES (@s,@c)", conn)
                cmdEnroll.Parameters.AddWithValue("@s", studentId)
                cmdEnroll.Parameters.AddWithValue("@c", courseId)
                Try
                    cmdEnroll.ExecuteNonQuery()
                Catch ex As MySqlException
                    If ex.Number = 1062 Then
                        MessageBox.Show("Student already enrolled in this course.")
                        Return
                    Else
                        MessageBox.Show("Error: " & ex.Message)
                        Return
                    End If
                End Try
            End Using

            LoadEnrollmentTab()
            TextBox15.Clear()
            TextBox16.Clear()
            TextBox17.Clear()
        Catch ex As Exception
            MessageBox.Show("Error adding enrollment: " & ex.Message)
        End Try
    End Sub


End Class
