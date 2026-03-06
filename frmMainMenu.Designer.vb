<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMainMenu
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
        Me.btnTransactionMaintenance = New System.Windows.Forms.Button()
        Me.btnBorrowerMaintenance = New System.Windows.Forms.Button()
        Me.btnBookMaintenance = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnTransactionMaintenance
        '
        Me.btnTransactionMaintenance.Location = New System.Drawing.Point(458, 221)
        Me.btnTransactionMaintenance.Name = "btnTransactionMaintenance"
        Me.btnTransactionMaintenance.Size = New System.Drawing.Size(138, 23)
        Me.btnTransactionMaintenance.TabIndex = 0
        Me.btnTransactionMaintenance.Text = "Manage Transactions"
        Me.btnTransactionMaintenance.UseVisualStyleBackColor = True
        '
        'btnBorrowerMaintenance
        '
        Me.btnBorrowerMaintenance.Location = New System.Drawing.Point(145, 221)
        Me.btnBorrowerMaintenance.Name = "btnBorrowerMaintenance"
        Me.btnBorrowerMaintenance.Size = New System.Drawing.Size(138, 23)
        Me.btnBorrowerMaintenance.TabIndex = 1
        Me.btnBorrowerMaintenance.Text = "Borrower Maintenance"
        Me.btnBorrowerMaintenance.UseVisualStyleBackColor = True
        '
        'btnBookMaintenance
        '
        Me.btnBookMaintenance.Location = New System.Drawing.Point(300, 221)
        Me.btnBookMaintenance.Name = "btnBookMaintenance"
        Me.btnBookMaintenance.Size = New System.Drawing.Size(138, 23)
        Me.btnBookMaintenance.TabIndex = 2
        Me.btnBookMaintenance.Text = "Book Maintenance"
        Me.btnBookMaintenance.UseVisualStyleBackColor = True
        '
        'frmMainMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnBookMaintenance)
        Me.Controls.Add(Me.btnBorrowerMaintenance)
        Me.Controls.Add(Me.btnTransactionMaintenance)
        Me.Name = "frmMainMenu"
        Me.Text = "Main Menu"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnTransactionMaintenance As Button
    Friend WithEvents btnBorrowerMaintenance As Button
    Friend WithEvents btnBookMaintenance As Button
End Class
