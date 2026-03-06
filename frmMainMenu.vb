Public Class frmMainMenu
    Private Sub btnTransactions_Click(sender As Object, e As EventArgs) Handles btnTransactionMaintenance.Click
        frmTransactions.Show()
    End Sub

    Private Sub btnBorrow_Click(sender As Object, e As EventArgs) Handles btnBorrowerMaintenance.Click
        frmBorrower.Show()
    End Sub

    Private Sub btnBookMaintenance_Click(sender As Object, e As EventArgs) Handles btnBookMaintenance.Click
        frmBook.Show()
    End Sub
End Class