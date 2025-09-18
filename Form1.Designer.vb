<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblCourse = New Label()
        lblHobbies = New Label()
        lblGender = New Label()
        cbReading = New CheckBox()
        cbSports = New CheckBox()
        cbMusic = New CheckBox()
        cboCourse = New ComboBox()
        gbGender = New GroupBox()
        rbFemale = New RadioButton()
        rbMale = New RadioButton()
        btnShow = New Button()
        gbGender.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblCourse
        ' 
        lblCourse.AutoSize = True
        lblCourse.Location = New Point(586, 57)
        lblCourse.Name = "lblCourse"
        lblCourse.Size = New Size(57, 20)
        lblCourse.TabIndex = 0
        lblCourse.Text = "Course:"
        ' 
        ' lblHobbies
        ' 
        lblHobbies.AutoSize = True
        lblHobbies.Location = New Point(586, 189)
        lblHobbies.Name = "lblHobbies"
        lblHobbies.Size = New Size(68, 20)
        lblHobbies.TabIndex = 1
        lblHobbies.Text = "Hobbies:"
        ' 
        ' lblGender
        ' 
        lblGender.AutoSize = True
        lblGender.Location = New Point(586, 126)
        lblGender.Name = "lblGender"
        lblGender.Size = New Size(60, 20)
        lblGender.TabIndex = 2
        lblGender.Text = "Gender:"
        ' 
        ' cbReading
        ' 
        cbReading.AutoSize = True
        cbReading.Location = New Point(167, 70)
        cbReading.Name = "cbReading"
        cbReading.Size = New Size(86, 24)
        cbReading.TabIndex = 3
        cbReading.Text = "Reading"
        cbReading.UseVisualStyleBackColor = True
        ' 
        ' cbSports
        ' 
        cbSports.AutoSize = True
        cbSports.Location = New Point(167, 189)
        cbSports.Name = "cbSports"
        cbSports.Size = New Size(73, 24)
        cbSports.TabIndex = 4
        cbSports.Text = "Sports"
        cbSports.UseVisualStyleBackColor = True
        ' 
        ' cbMusic
        ' 
        cbMusic.AutoSize = True
        cbMusic.Location = New Point(167, 126)
        cbMusic.Name = "cbMusic"
        cbMusic.Size = New Size(69, 24)
        cbMusic.TabIndex = 5
        cbMusic.Text = "Music"
        cbMusic.UseVisualStyleBackColor = True
        ' 
        ' cboCourse
        ' 
        cboCourse.DropDownStyle = ComboBoxStyle.DropDownList
        cboCourse.FormattingEnabled = True
        cboCourse.Items.AddRange(New Object() {"BSIT", "BSHRM", "BSA", "BEED", "BSED", "BSBA", "BSMT", "BSCE"})
        cboCourse.Location = New Point(301, 54)
        cboCourse.Name = "cboCourse"
        cboCourse.Size = New Size(246, 28)
        cboCourse.TabIndex = 6
        ' 
        ' gbGender
        ' 
        gbGender.Controls.Add(rbFemale)
        gbGender.Controls.Add(rbMale)
        gbGender.Location = New Point(301, 136)
        gbGender.Name = "gbGender"
        gbGender.Size = New Size(250, 125)
        gbGender.TabIndex = 7
        gbGender.TabStop = False
        gbGender.Text = "Gender"
        ' 
        ' rbFemale
        ' 
        rbFemale.AutoSize = True
        rbFemale.Location = New Point(92, 61)
        rbFemale.Name = "rbFemale"
        rbFemale.Size = New Size(78, 24)
        rbFemale.TabIndex = 1
        rbFemale.TabStop = True
        rbFemale.Text = "Female"
        rbFemale.UseVisualStyleBackColor = True
        ' 
        ' rbMale
        ' 
        rbMale.AutoSize = True
        rbMale.Location = New Point(92, 31)
        rbMale.Name = "rbMale"
        rbMale.Size = New Size(63, 24)
        rbMale.TabIndex = 0
        rbMale.TabStop = True
        rbMale.Text = "Male"
        rbMale.UseVisualStyleBackColor = True
        ' 
        ' btnShow
        ' 
        btnShow.BackColor = SystemColors.ButtonFace
        btnShow.Location = New Point(364, 297)
        btnShow.Name = "btnShow"
        btnShow.Size = New Size(121, 29)
        btnShow.TabIndex = 8
        btnShow.Text = "Show Result"
        btnShow.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnShow)
        Controls.Add(gbGender)
        Controls.Add(cboCourse)
        Controls.Add(cbMusic)
        Controls.Add(cbSports)
        Controls.Add(cbReading)
        Controls.Add(lblGender)
        Controls.Add(lblHobbies)
        Controls.Add(lblCourse)
        Name = "Form1"
        Text = "Form1"
        gbGender.ResumeLayout(False)
        gbGender.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblCourse As Label
    Friend WithEvents lblHobbies As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents cbReading As CheckBox
    Friend WithEvents cbSports As CheckBox
    Friend WithEvents cbMusic As CheckBox
    Friend WithEvents cboCourse As ComboBox
    Friend WithEvents gbGender As GroupBox
    Friend WithEvents rbFemale As RadioButton
    Friend WithEvents rbMale As RadioButton
    Friend WithEvents btnShow As Button

End Class
