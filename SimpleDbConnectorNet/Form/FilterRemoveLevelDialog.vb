Imports System.Windows.Forms

Public Class FilterRemoveLevelDialog
    Public FilterLevel As Integer = -1
    Public RowIndex As Integer = -1
    Private Sub dgvFilterLevels_CellContentClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvFilterLevels.CellContentClick
        RowIndex = Me.dgvFilterLevels.CurrentRow.Index
        Me.dgvFilterLevels.Rows.RemoveAt(RowIndex)
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class