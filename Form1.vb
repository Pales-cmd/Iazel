Public Class Form1
    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click

        Dim course As String = If(cboCourse.SelectedItem IsNot Nothing, cboCourse.SelectedItem.ToString(), "Not Selected")


        Dim selectedHobbies As New List(Of String)
        If cbReading.Checked Then selectedHobbies.Add("Reading")
        If cbSports.Checked Then selectedHobbies.Add("Sports")
        If cbMusic.Checked Then selectedHobbies.Add("Music")

        Dim hobbies As String = If(selectedHobbies.Count > 0, String.Join(", ", selectedHobbies), "None")

        Dim gender As String
        If rbMale.Checked Then
            gender = "Male"
        ElseIf rbFemale.Checked Then
            gender = "Female"
        Else
            gender = "Not Selected"
        End If


        lblCourse.Text = "Course: " & course
        lblHobbies.Text = "Hobbies: " & hobbies
        lblGender.Text = "Gender: " & gender
    End Sub

End Class
