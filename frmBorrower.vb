Imports MySql.Data.MySqlClient

Public Class frmBorrower
    'Create connection variable/object named "MyConnection"
    Dim MyConnection As Common.DbConnection
    'Create a Data Adapter variable/object
    '---A Data Adapter is the go-between for the connection object (MyConnection)
    'and the Dataset (borrowerDA)
    Dim borrowerDA As New MySqlDataAdapter
    'Create a Dataset variable/object
    '---A Data Set is a place holder for the table in your database
    '---There should be one data set for each table in your database
    Dim borrowerDS As New DataSet()
    'Declare the connection string and query variables/objects
    Dim MyConnectionString As String
    Dim borrowerSQLQuery As String
    'We will use this later in the update and delete modules
    Dim row As Integer
    Private Sub dgvBorrower_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBorrower.CellContentClick

    End Sub
    Private Sub frmBorrower_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        MyConnectionString = "datasource=localhost;username=root;password=;database=library"
        borrowerSQLQuery = "SELECT * FROM borrower ORDER BY BorrName"

        MyConnection = New MySqlConnection(MyConnectionString)

        frmMainMenu.Enabled = False
        btnUpdate.Enabled = False
        btnDelete.Enabled = False

        Try
            MyConnection.Open()

            borrowerDA.SelectCommand = New MySqlCommand(borrowerSQLQuery, MyConnection)

            Dim cb1 As New MySqlCommandBuilder(borrowerDA)

            borrowerDA.Fill(borrowerDS, "borrower")

            dgvBorrower.DataSource = borrowerDS
            dgvBorrower.DataMember = "borrower"

            dgvBorrower.AutoResizeColumns()

            dgvBorrower.Columns(0).HeaderText = "BorrNo."
            dgvBorrower.Columns(1).HeaderText = "BorrName"

        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            MyConnection.Close()
        End Try

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblHeader.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtBNo.TextChanged

    End Sub

    Private Sub Label1_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        'declare a data table variable (borrDataTable) that will serve as a virtual table
        'where the tuples of the BORROWER table will be loaded
        Dim borrDataTable As DataTable = borrowerDS.Tables("borrower")
        Dim newRow As DataRow
        Try
            'a new empty row will be created where the data in the textboxes will be stored
            'check the names of your textbox controls
            newRow = borrDataTable.NewRow()
            newRow("BorrNo") = txtBNo.Text
            newRow("BorrName") = txtBName.Text
            'add the new record to the BORROWER table via the borrDataTable (virtual table)
            borrDataTable.Rows.Add(newRow)
            'update the borrower table with the inserted new record
            borrowerDA.Update(borrowerDS, "borrower")
            'output a pop-up message (informative) on screen
            MsgBox("The record was successfully saved.", MsgBoxStyle.Information, "BORROWER INFORMATION")
            'clear the textboxes and the combobox
            txtBNo.Clear()
            txtBName.Clear()
            'set the cursor on the first textbox
            txtBNo.Focus()
        Catch ex As MySqlException
            MsgBox(ex.ToString)
        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        'enable the Main form
        frmMainMenu.Enabled = True
        'close the connection to the database
        MyConnection.Close()
        'close the borrower form (you can also use this on any form)
        Me.Close()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        'clear the textboxes and combobox
        txtBNo.Clear()
        txtBName.Clear()
        'enable (can be clicked) the borrower ID textbox
        txtBNo.Enabled = True
        'place the cursor on the borrower ID
        txtBNo.Focus()
        'enable (can be clicked/used) the Add button
        btnAdd.Enabled = True
        'disable (cannot be clicked) the Delete and Update buttons
        btnDelete.Enabled = False
        btnUpdate.Enabled = False

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles lblBRecords.Click

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        'create a temporary table (dt) that will hold the rows from the borrower table
        Dim dt As DataTable = borrowerDS.Tables("borrower")
        Try
            'delete the record that is indicated by the "row" which was taken note of in dgvBorrower_MouseUp
            dt.Rows(row).Delete()
            'update the employee table with one less tuple
            borrowerDA.Update(borrowerDS, "borrower")
            'output an informational message to the user
            MsgBox("The record was successfully deleted.", MsgBoxStyle.Information, "DEPARTMENT INFORMATION")
            'Blank out the text boxes/combo box for new input/s
            txtBNo.Clear()
            txtBName.Clear()
            'set the cursor on the first textbox
            txtBNo.Focus()
            btnAdd.Enabled = True
            btnDelete.Enabled = False
            btnUpdate.Enabled = False
        Catch ex As MySqlException
            MsgBox(ex.ToString)
        End Try
    End Sub

    Private Sub dgvBorrower_MouseUp(sender As Object, e As MouseEventArgs) Handles dgvBorrower.MouseUp
        'transfer the content of the row that was clicked on the datagridview control to the textboxes
        txtBNo.Text = dgvBorrower.CurrentRow.Cells(0).Value.ToString
        txtBName.Text = dgvBorrower.CurrentRow.Cells(1).Value.ToString
        'the row number/index of the tuple is taken note of (to be used when updating or deleting that tuple)
        row = dgvBorrower.CurrentRow.Index
        'the Add button is disabled and the Update and Delete buttons are enabled
        'the record that was chosen can either be edited or deleted (not added as a new record)
        btnAdd.Enabled = False
        btnDelete.Enabled = True
        btnUpdate.Enabled = True
        txtBNo.Enabled = False

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        'Declare dt as a temporary holder/table for the BORROWER table
        'Take note that we used the variable borrDataTable in the “Add Records” module
        Dim dt As DataTable = borrowerDS.Tables("borrower")
        'try to execute the following codes
        Try
            'Using the row index of "row" from the dgvBorrower_MouseUp event, update the tuple indicated by
            '"row" in the temporary table (dt) with data from the textboxes/combo box
            'The names in red and enclosed in double quotes are your attributes in phpMyAdmin
            'Take note of the spelling of your attributes because the name is case sensitive
            dt.Rows(row)("BorrNo") = txtBNo.Text
            dt.Rows(row)("BorrName") = txtBName.Text
            'save permanently in the department table (in your database)
            borrowerDA.Update(borrowerDS, "borrower")
            'output an informative message to the user
            MsgBox("The changes in the record were successfully saved.", MsgBoxStyle.Information, "BORROWER INFORMATION")
            'Blank out the text boxes/combo box for new input/s
            txtBNo.Clear()
            txtBName.Clear()

            'set the cursor on the first textbox
            txtBNo.Focus()

            'enable the Add button
            btnAdd.Enabled = True
            'disable (cannot be clicked) the Delete and Update buttons
            btnDelete.Enabled = False
            btnUpdate.Enabled = False
            'if an error occurs, output an error message to the user ("catch" the error)
        Catch ex As MySqlException
            MsgBox(ex.ToString)
        End Try

    End Sub
End Class