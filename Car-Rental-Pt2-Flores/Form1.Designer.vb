<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.components = New System.ComponentModel.Container()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblCarModel = New System.Windows.Forms.Label()
        Me.lblRenterName = New System.Windows.Forms.Label()
        Me.StartDate = New System.Windows.Forms.Label()
        Me.lblEndDate = New System.Windows.Forms.Label()
        Me.txtCarModel = New System.Windows.Forms.TextBox()
        Me.txtRenterName = New System.Windows.Forms.TextBox()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.cmbCarModel = New System.Windows.Forms.ComboBox()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnViewAll = New System.Windows.Forms.Button()
        Me.tooltipCarModel = New System.Windows.Forms.ToolTip(Me.components)
        Me.pnlButtons = New System.Windows.Forms.Panel()
        Me.pnlInputs = New System.Windows.Forms.Panel()
        Me.dgvRentalTransactions = New System.Windows.Forms.DataGridView()
        Me.dtpStartDate = New System.Windows.Forms.DateTimePicker()
        Me.dtpEndDate = New System.Windows.Forms.DateTimePicker()
        CType(Me.dgvRentalTransactions, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(570, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(21, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ID:"
        '
        'lblCarModel
        '
        Me.lblCarModel.AutoSize = True
        Me.lblCarModel.Location = New System.Drawing.Point(570, 83)
        Me.lblCarModel.Name = "lblCarModel"
        Me.lblCarModel.Size = New System.Drawing.Size(58, 13)
        Me.lblCarModel.TabIndex = 1
        Me.lblCarModel.Text = "Car Model:"
        '
        'lblRenterName
        '
        Me.lblRenterName.AutoSize = True
        Me.lblRenterName.Location = New System.Drawing.Point(570, 132)
        Me.lblRenterName.Name = "lblRenterName"
        Me.lblRenterName.Size = New System.Drawing.Size(73, 13)
        Me.lblRenterName.TabIndex = 2
        Me.lblRenterName.Text = "Renter Name:"
        '
        'StartDate
        '
        Me.StartDate.AutoSize = True
        Me.StartDate.Location = New System.Drawing.Point(570, 181)
        Me.StartDate.Name = "StartDate"
        Me.StartDate.Size = New System.Drawing.Size(58, 13)
        Me.StartDate.TabIndex = 3
        Me.StartDate.Text = "Start Date:"
        '
        'lblEndDate
        '
        Me.lblEndDate.AutoSize = True
        Me.lblEndDate.Location = New System.Drawing.Point(570, 227)
        Me.lblEndDate.Name = "lblEndDate"
        Me.lblEndDate.Size = New System.Drawing.Size(55, 13)
        Me.lblEndDate.TabIndex = 4
        Me.lblEndDate.Text = "End Date:"
        '
        'txtCarModel
        '
        Me.txtCarModel.Location = New System.Drawing.Point(12, 12)
        Me.txtCarModel.Multiline = True
        Me.txtCarModel.Name = "txtCarModel"
        Me.txtCarModel.Size = New System.Drawing.Size(185, 38)
        Me.txtCarModel.TabIndex = 5
        '
        'txtRenterName
        '
        Me.txtRenterName.Location = New System.Drawing.Point(12, 71)
        Me.txtRenterName.Multiline = True
        Me.txtRenterName.Name = "txtRenterName"
        Me.txtRenterName.Size = New System.Drawing.Size(185, 38)
        Me.txtRenterName.TabIndex = 6
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(12, 129)
        Me.txtID.Multiline = True
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(185, 36)
        Me.txtID.TabIndex = 7
        '
        'cmbCarModel
        '
        Me.cmbCarModel.FormattingEnabled = True
        Me.cmbCarModel.Location = New System.Drawing.Point(310, 97)
        Me.cmbCarModel.Name = "cmbCarModel"
        Me.cmbCarModel.Size = New System.Drawing.Size(144, 21)
        Me.cmbCarModel.TabIndex = 8
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(12, 191)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(129, 32)
        Me.btnAdd.TabIndex = 9
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(159, 191)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(124, 32)
        Me.btnUpdate.TabIndex = 10
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(12, 229)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(129, 30)
        Me.btnDelete.TabIndex = 11
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnViewAll
        '
        Me.btnViewAll.Location = New System.Drawing.Point(159, 229)
        Me.btnViewAll.Name = "btnViewAll"
        Me.btnViewAll.Size = New System.Drawing.Size(124, 30)
        Me.btnViewAll.TabIndex = 12
        Me.btnViewAll.Text = "View All"
        Me.btnViewAll.UseVisualStyleBackColor = True
        '
        'pnlButtons
        '
        Me.pnlButtons.Location = New System.Drawing.Point(310, 338)
        Me.pnlButtons.Name = "pnlButtons"
        Me.pnlButtons.Size = New System.Drawing.Size(200, 100)
        Me.pnlButtons.TabIndex = 13
        '
        'pnlInputs
        '
        Me.pnlInputs.Location = New System.Drawing.Point(310, 206)
        Me.pnlInputs.Name = "pnlInputs"
        Me.pnlInputs.Size = New System.Drawing.Size(200, 100)
        Me.pnlInputs.TabIndex = 0
        '
        'dgvRentalTransactions
        '
        Me.dgvRentalTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRentalTransactions.Location = New System.Drawing.Point(12, 288)
        Me.dgvRentalTransactions.Name = "dgvRentalTransactions"
        Me.dgvRentalTransactions.Size = New System.Drawing.Size(240, 150)
        Me.dgvRentalTransactions.TabIndex = 0
        '
        'dtpStartDate
        '
        Me.dtpStartDate.Location = New System.Drawing.Point(254, 12)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpStartDate.TabIndex = 14
        '
        'dtpEndDate
        '
        Me.dtpEndDate.Location = New System.Drawing.Point(254, 50)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.Size = New System.Drawing.Size(200, 20)
        Me.dtpEndDate.TabIndex = 15
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.dtpEndDate)
        Me.Controls.Add(Me.dtpStartDate)
        Me.Controls.Add(Me.dgvRentalTransactions)
        Me.Controls.Add(Me.pnlInputs)
        Me.Controls.Add(Me.pnlButtons)
        Me.Controls.Add(Me.btnViewAll)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnAdd)
        Me.Controls.Add(Me.cmbCarModel)
        Me.Controls.Add(Me.txtID)
        Me.Controls.Add(Me.txtRenterName)
        Me.Controls.Add(Me.txtCarModel)
        Me.Controls.Add(Me.lblEndDate)
        Me.Controls.Add(Me.StartDate)
        Me.Controls.Add(Me.lblRenterName)
        Me.Controls.Add(Me.lblCarModel)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvRentalTransactions, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblCarModel As Label
    Friend WithEvents lblRenterName As Label
    Friend WithEvents StartDate As Label
    Friend WithEvents lblEndDate As Label
    Friend WithEvents txtCarModel As TextBox
    Friend WithEvents txtRenterName As TextBox
    Friend WithEvents txtID As TextBox
    Friend WithEvents cmbCarModel As ComboBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnViewAll As Button
    Friend WithEvents tooltipCarModel As ToolTip
    Friend WithEvents pnlButtons As Panel
    Friend WithEvents pnlInputs As Panel
    Friend WithEvents dgvRentalTransactions As DataGridView
    Friend WithEvents dtpStartDate As DateTimePicker
    Friend WithEvents dtpEndDate As DateTimePicker
End Class
