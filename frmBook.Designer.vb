<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBook
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblBRecords = New System.Windows.Forms.Label()
        Me.dgvBorrower = New System.Windows.Forms.DataGridView()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.txtBName = New System.Windows.Forms.TextBox()
        Me.lblBName = New System.Windows.Forms.Label()
        Me.txtBNo = New System.Windows.Forms.TextBox()
        Me.lblBNo = New System.Windows.Forms.Label()
        Me.lblHeader = New System.Windows.Forms.Label()
        CType(Me.dgvBorrower, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblBRecords
        '
        Me.lblBRecords.AutoSize = True
        Me.lblBRecords.Location = New System.Drawing.Point(536, 46)
        Me.lblBRecords.Name = "lblBRecords"
        Me.lblBRecords.Size = New System.Drawing.Size(92, 13)
        Me.lblBRecords.TabIndex = 26
        Me.lblBRecords.Text = "Borrower Records"
        '
        'dgvBorrower
        '
        Me.dgvBorrower.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBorrower.Location = New System.Drawing.Point(539, 65)
        Me.dgvBorrower.Name = "dgvBorrower"
        Me.dgvBorrower.Size = New System.Drawing.Size(240, 121)
        Me.dgvBorrower.TabIndex = 25
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(258, 204)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 24
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.Location = New System.Drawing.Point(339, 204)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 23)
        Me.btnClose.TabIndex = 23
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(177, 204)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 23)
        Me.btnDelete.TabIndex = 22
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(96, 204)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(75, 23)
        Me.btnUpdate.TabIndex = 21
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(15, 204)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 23)
        Me.btnAdd.TabIndex = 20
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'txtBName
        '
        Me.txtBName.Location = New System.Drawing.Point(101, 65)
        Me.txtBName.Name = "txtBName"
        Me.txtBName.Size = New System.Drawing.Size(100, 20)
        Me.txtBName.TabIndex = 19
        '
        'lblBName
        '
        Me.lblBName.AutoSize = True
        Me.lblBName.Location = New System.Drawing.Point(12, 72)
        Me.lblBName.Name = "lblBName"
        Me.lblBName.Size = New System.Drawing.Size(83, 13)
        Me.lblBName.TabIndex = 18
        Me.lblBName.Text = "Borrower Name:"
        '
        'txtBNo
        '
        Me.txtBNo.Location = New System.Drawing.Point(91, 39)
        Me.txtBNo.Name = "txtBNo"
        Me.txtBNo.Size = New System.Drawing.Size(100, 20)
        Me.txtBNo.TabIndex = 17
        '
        'lblBNo
        '
        Me.lblBNo.AutoSize = True
        Me.lblBNo.Location = New System.Drawing.Point(12, 46)
        Me.lblBNo.Name = "lblBNo"
        Me.lblBNo.Size = New System.Drawing.Size(72, 13)
        Me.lblBNo.TabIndex = 16
        Me.lblBNo.Text = "Borrower No.:"
        '
        'lblHeader
        '
        Me.lblHeader.AccessibleName = "lblHeader"
        Me.lblHeader.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeader.Location = New System.Drawing.Point(254, 9)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(283, 23)
        Me.lblHeader.TabIndex = 15
        Me.lblHeader.Text = "Maintenance of Borrower Records"
        '
        'frmBook
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblBRecords)
        Me.Controls.Add(Me.dgvBorrower)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.txtBName)
        Me.Controls.Add(Me.lblBName)
        Me.Controls.Add(Me.txtBNo)
        Me.Controls.Add(Me.lblBNo)
        Me.Controls.Add(Me.lblHeader)
        Me.Name = "frmBook"
        Me.Text = "Book Maintenance"
        CType(Me.dgvBorrower, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblBRecords As Label
    Friend WithEvents dgvBorrower As DataGridView
    Friend WithEvents btnClear As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents txtBName As TextBox
    Friend WithEvents lblBName As Label
    Friend WithEvents txtBNo As TextBox
    Friend WithEvents lblBNo As Label
    Friend WithEvents lblHeader As Label
End Class
