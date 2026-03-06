<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmTransactions
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblTransBorr = New System.Windows.Forms.Label()
        Me.lblTransNo = New System.Windows.Forms.Label()
        Me.txtTransNo = New System.Windows.Forms.TextBox()
        Me.lblTransBorrDate = New System.Windows.Forms.Label()
        Me.dtpTransBorrDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpTransReturnDate = New System.Windows.Forms.DateTimePicker()
        Me.lblTransReturnDate = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvBorrList = New System.Windows.Forms.DataGridView()
        Me.dgvBookList = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dgvTransList = New System.Windows.Forms.DataGridView()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.gbBook = New System.Windows.Forms.GroupBox()
        Me.txtBookTitle = New System.Windows.Forms.TextBox()
        Me.lblBookTitle = New System.Windows.Forms.Label()
        Me.txtBookNo = New System.Windows.Forms.TextBox()
        Me.lblBookNo = New System.Windows.Forms.Label()
        Me.gbBorrower = New System.Windows.Forms.GroupBox()
        Me.txtBorrName = New System.Windows.Forms.TextBox()
        Me.txtBorrNo = New System.Windows.Forms.TextBox()
        Me.lblBorrName = New System.Windows.Forms.Label()
        Me.lblBorrNo = New System.Windows.Forms.Label()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.btnTransAdd = New System.Windows.Forms.Button()
        Me.btnTransClear = New System.Windows.Forms.Button()
        Me.btnTransClose = New System.Windows.Forms.Button()
        CType(Me.dgvBorrList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvBookList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvTransList, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbBook.SuspendLayout()
        Me.gbBorrower.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblTransBorr
        '
        Me.lblTransBorr.AutoSize = True
        Me.lblTransBorr.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTransBorr.Location = New System.Drawing.Point(305, 9)
        Me.lblTransBorr.Name = "lblTransBorr"
        Me.lblTransBorr.Size = New System.Drawing.Size(173, 20)
        Me.lblTransBorr.TabIndex = 0
        Me.lblTransBorr.Text = "Borrow Transactions"
        Me.lblTransBorr.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblTransNo
        '
        Me.lblTransNo.AutoSize = True
        Me.lblTransNo.Location = New System.Drawing.Point(9, 72)
        Me.lblTransNo.Name = "lblTransNo"
        Me.lblTransNo.Size = New System.Drawing.Size(86, 13)
        Me.lblTransNo.TabIndex = 6
        Me.lblTransNo.Text = "Transaction No.:"
        '
        'txtTransNo
        '
        Me.txtTransNo.Location = New System.Drawing.Point(101, 65)
        Me.txtTransNo.Name = "txtTransNo"
        Me.txtTransNo.Size = New System.Drawing.Size(79, 20)
        Me.txtTransNo.TabIndex = 7
        '
        'lblTransBorrDate
        '
        Me.lblTransBorrDate.AutoSize = True
        Me.lblTransBorrDate.Location = New System.Drawing.Point(14, 414)
        Me.lblTransBorrDate.Name = "lblTransBorrDate"
        Me.lblTransBorrDate.Size = New System.Drawing.Size(81, 13)
        Me.lblTransBorrDate.TabIndex = 8
        Me.lblTransBorrDate.Text = "Date Borrowed:"
        '
        'dtpTransBorrDate
        '
        Me.dtpTransBorrDate.Location = New System.Drawing.Point(100, 408)
        Me.dtpTransBorrDate.Name = "dtpTransBorrDate"
        Me.dtpTransBorrDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpTransBorrDate.TabIndex = 9
        '
        'dtpTransReturnDate
        '
        Me.dtpTransReturnDate.Location = New System.Drawing.Point(100, 433)
        Me.dtpTransReturnDate.Name = "dtpTransReturnDate"
        Me.dtpTransReturnDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpTransReturnDate.TabIndex = 11
        '
        'lblTransReturnDate
        '
        Me.lblTransReturnDate.AutoSize = True
        Me.lblTransReturnDate.Location = New System.Drawing.Point(14, 440)
        Me.lblTransReturnDate.Name = "lblTransReturnDate"
        Me.lblTransReturnDate.Size = New System.Drawing.Size(80, 13)
        Me.lblTransReturnDate.TabIndex = 10
        Me.lblTransReturnDate.Text = "Date Returned:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(410, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(68, 13)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Borrower List"
        '
        'dgvBorrList
        '
        Me.dgvBorrList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBorrList.Location = New System.Drawing.Point(413, 72)
        Me.dgvBorrList.Name = "dgvBorrList"
        Me.dgvBorrList.Size = New System.Drawing.Size(375, 150)
        Me.dgvBorrList.TabIndex = 13
        '
        'dgvBookList
        '
        Me.dgvBookList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvBookList.Location = New System.Drawing.Point(413, 252)
        Me.dgvBookList.Name = "dgvBookList"
        Me.dgvBookList.Size = New System.Drawing.Size(375, 150)
        Me.dgvBookList.TabIndex = 15
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(410, 236)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 13)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Book List"
        '
        'dgvTransList
        '
        Me.dgvTransList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransList.Location = New System.Drawing.Point(413, 430)
        Me.dgvTransList.Name = "dgvTransList"
        Me.dgvTransList.Size = New System.Drawing.Size(375, 150)
        Me.dgvTransList.TabIndex = 17
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(410, 414)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(82, 13)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "Transaction List"
        '
        'gbBook
        '
        Me.gbBook.Controls.Add(Me.txtBookTitle)
        Me.gbBook.Controls.Add(Me.lblBookTitle)
        Me.gbBook.Controls.Add(Me.txtBookNo)
        Me.gbBook.Controls.Add(Me.lblBookNo)
        Me.gbBook.Enabled = False
        Me.gbBook.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbBook.Location = New System.Drawing.Point(12, 247)
        Me.gbBook.Name = "gbBook"
        Me.gbBook.Size = New System.Drawing.Size(326, 150)
        Me.gbBook.TabIndex = 18
        Me.gbBook.TabStop = False
        Me.gbBook.Text = "Book"
        '
        'txtBookTitle
        '
        Me.txtBookTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBookTitle.Location = New System.Drawing.Point(40, 45)
        Me.txtBookTitle.Name = "txtBookTitle"
        Me.txtBookTitle.Size = New System.Drawing.Size(100, 20)
        Me.txtBookTitle.TabIndex = 7
        '
        'lblBookTitle
        '
        Me.lblBookTitle.AutoSize = True
        Me.lblBookTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBookTitle.Location = New System.Drawing.Point(7, 52)
        Me.lblBookTitle.Name = "lblBookTitle"
        Me.lblBookTitle.Size = New System.Drawing.Size(27, 13)
        Me.lblBookTitle.TabIndex = 6
        Me.lblBookTitle.Text = "Title"
        '
        'txtBookNo
        '
        Me.txtBookNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBookNo.Location = New System.Drawing.Point(40, 19)
        Me.txtBookNo.Name = "txtBookNo"
        Me.txtBookNo.Size = New System.Drawing.Size(100, 20)
        Me.txtBookNo.TabIndex = 5
        '
        'lblBookNo
        '
        Me.lblBookNo.AutoSize = True
        Me.lblBookNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBookNo.Location = New System.Drawing.Point(7, 26)
        Me.lblBookNo.Name = "lblBookNo"
        Me.lblBookNo.Size = New System.Drawing.Size(27, 13)
        Me.lblBookNo.TabIndex = 4
        Me.lblBookNo.Text = "No.:"
        '
        'gbBorrower
        '
        Me.gbBorrower.Controls.Add(Me.txtBorrName)
        Me.gbBorrower.Controls.Add(Me.txtBorrNo)
        Me.gbBorrower.Controls.Add(Me.lblBorrName)
        Me.gbBorrower.Controls.Add(Me.lblBorrNo)
        Me.gbBorrower.Enabled = False
        Me.gbBorrower.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbBorrower.Location = New System.Drawing.Point(12, 91)
        Me.gbBorrower.Name = "gbBorrower"
        Me.gbBorrower.Size = New System.Drawing.Size(326, 150)
        Me.gbBorrower.TabIndex = 19
        Me.gbBorrower.TabStop = False
        Me.gbBorrower.Text = "Borrower"
        '
        'txtBorrName
        '
        Me.txtBorrName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBorrName.Location = New System.Drawing.Point(51, 44)
        Me.txtBorrName.Name = "txtBorrName"
        Me.txtBorrName.Size = New System.Drawing.Size(100, 20)
        Me.txtBorrName.TabIndex = 3
        '
        'txtBorrNo
        '
        Me.txtBorrNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBorrNo.Location = New System.Drawing.Point(40, 19)
        Me.txtBorrNo.Name = "txtBorrNo"
        Me.txtBorrNo.Size = New System.Drawing.Size(100, 20)
        Me.txtBorrNo.TabIndex = 2
        '
        'lblBorrName
        '
        Me.lblBorrName.AutoSize = True
        Me.lblBorrName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBorrName.Location = New System.Drawing.Point(7, 51)
        Me.lblBorrName.Name = "lblBorrName"
        Me.lblBorrName.Size = New System.Drawing.Size(38, 13)
        Me.lblBorrName.TabIndex = 1
        Me.lblBorrName.Text = "Name:"
        '
        'lblBorrNo
        '
        Me.lblBorrNo.AutoSize = True
        Me.lblBorrNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBorrNo.Location = New System.Drawing.Point(7, 26)
        Me.lblBorrNo.Name = "lblBorrNo"
        Me.lblBorrNo.Size = New System.Drawing.Size(27, 13)
        Me.lblBorrNo.TabIndex = 0
        Me.lblBorrNo.Text = "No.:"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'btnTransAdd
        '
        Me.btnTransAdd.Location = New System.Drawing.Point(17, 540)
        Me.btnTransAdd.Name = "btnTransAdd"
        Me.btnTransAdd.Size = New System.Drawing.Size(75, 23)
        Me.btnTransAdd.TabIndex = 21
        Me.btnTransAdd.Text = "Add"
        Me.btnTransAdd.UseVisualStyleBackColor = True
        '
        'btnTransClear
        '
        Me.btnTransClear.Location = New System.Drawing.Point(98, 540)
        Me.btnTransClear.Name = "btnTransClear"
        Me.btnTransClear.Size = New System.Drawing.Size(75, 23)
        Me.btnTransClear.TabIndex = 22
        Me.btnTransClear.Text = "Clear"
        Me.btnTransClear.UseVisualStyleBackColor = True
        '
        'btnTransClose
        '
        Me.btnTransClose.Location = New System.Drawing.Point(179, 540)
        Me.btnTransClose.Name = "btnTransClose"
        Me.btnTransClose.Size = New System.Drawing.Size(75, 23)
        Me.btnTransClose.TabIndex = 23
        Me.btnTransClose.Text = "Close"
        Me.btnTransClose.UseVisualStyleBackColor = True
        '
        'frmTransBorr
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(815, 593)
        Me.Controls.Add(Me.btnTransClose)
        Me.Controls.Add(Me.btnTransClear)
        Me.Controls.Add(Me.btnTransAdd)
        Me.Controls.Add(Me.gbBook)
        Me.Controls.Add(Me.gbBorrower)
        Me.Controls.Add(Me.dgvTransList)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.dgvBookList)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.dgvBorrList)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dtpTransReturnDate)
        Me.Controls.Add(Me.lblTransReturnDate)
        Me.Controls.Add(Me.dtpTransBorrDate)
        Me.Controls.Add(Me.lblTransBorrDate)
        Me.Controls.Add(Me.txtTransNo)
        Me.Controls.Add(Me.lblTransNo)
        Me.Controls.Add(Me.lblTransBorr)
        Me.Name = "frmTransBorr"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Transaction Maintenance"
        CType(Me.dgvBorrList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvBookList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvTransList, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbBook.ResumeLayout(False)
        Me.gbBook.PerformLayout()
        Me.gbBorrower.ResumeLayout(False)
        Me.gbBorrower.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTransBorr As Label
    Friend WithEvents lblTransNo As Label
    Friend WithEvents txtTransNo As TextBox
    Friend WithEvents lblTransBorrDate As Label
    Friend WithEvents dtpTransBorrDate As DateTimePicker
    Friend WithEvents dtpTransReturnDate As DateTimePicker
    Friend WithEvents lblTransReturnDate As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvBorrList As DataGridView
    Friend WithEvents dgvBookList As DataGridView
    Friend WithEvents Label2 As Label
    Friend WithEvents dgvTransList As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents gbBook As GroupBox
    Friend WithEvents gbBorrower As GroupBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents txtBorrName As TextBox
    Friend WithEvents txtBorrNo As TextBox
    Friend WithEvents lblBorrName As Label
    Friend WithEvents lblBorrNo As Label
    Friend WithEvents txtBookTitle As TextBox
    Friend WithEvents lblBookTitle As Label
    Friend WithEvents txtBookNo As TextBox
    Friend WithEvents lblBookNo As Label
    Friend WithEvents btnTransAdd As Button
    Friend WithEvents btnTransClear As Button
    Friend WithEvents btnTransClose As Button
End Class
