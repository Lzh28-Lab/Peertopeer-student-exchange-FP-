Public Class frmMain
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim paleBlue = Color.FromArgb(235, 244, 252)

        For Each tp As TabPage In tabMain.TabPages
            tp.UseVisualStyleBackColor = False
            tp.BackColor = paleBlue
            tp.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        Next

        MakeCardPanel(pnlBanner, 12)
        MakeCardPanel(pnlTotalRequests, 12)
        MakeCardPanel(pnlTotalSkills, 12)
        MakeCardPanel(pnlRecentActivity, 12)

        lblRequestCount.Text = "14"
        lblSkillCount.Text = "8"
    End Sub

    Private Sub pnlTotalSkills_Paint(sender As Object, e As PaintEventArgs) Handles pnlTotalSkills.Paint

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

    End Sub

    Private Sub lblSkillCountFooter_Click(sender As Object, e As EventArgs) Handles lblSkillCountFooter.Click

    End Sub

    Private Sub Label12_Click(sender As Object, e As EventArgs) Handles Label12.Click

    End Sub

    Private Sub txtSearchSkill_TextChanged(sender As Object, e As EventArgs) Handles txtSearchSkill.TextChanged

    End Sub

    Private Sub dgvRequests_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvRequests.CellContentClick

    End Sub

    Private Sub btnAccept_Click(sender As Object, e As EventArgs) Handles btnAccept.Click

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

    End Sub

    Private Sub btnReject_Click(sender As Object, e As EventArgs) Handles btnReject.Click

    End Sub

    Private Sub txtStudentID_TextChanged(sender As Object, e As EventArgs) Handles txtStudentID.TextChanged

    End Sub
End Class