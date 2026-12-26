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
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.grpCustomer = New System.Windows.Forms.GroupBox()
        Me.txtCustomer = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New System.Windows.Forms.Label()
        Me.grpProduct = New System.Windows.Forms.GroupBox()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.txtProduct = New System.Windows.Forms.TextBox()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.lblProduct = New System.Windows.Forms.Label()
        Me.grpItems = New System.Windows.Forms.GroupBox()
        Me.lstItems = New System.Windows.Forms.ListBox()
        Me.grpPayment = New System.Windows.Forms.GroupBox()
        Me.txtPayable = New System.Windows.Forms.TextBox()
        Me.txtDiscount = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.lblAmount = New System.Windows.Forms.Label()
        Me.lblDiscount = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.grpCustomer.SuspendLayout()
        Me.grpProduct.SuspendLayout()
        Me.grpItems.SuspendLayout()
        Me.grpPayment.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.btnAdd.Location = New System.Drawing.Point(94, 221)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(103, 47)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "Add Items"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'btnCalculate
        '
        Me.btnCalculate.BackColor = System.Drawing.Color.LimeGreen
        Me.btnCalculate.Location = New System.Drawing.Point(186, 704)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(119, 47)
        Me.btnCalculate.TabIndex = 1
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Red
        Me.btnClear.Location = New System.Drawing.Point(400, 704)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(135, 47)
        Me.btnClear.TabIndex = 2
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnExit
        '
        Me.btnExit.BackColor = System.Drawing.Color.LightYellow
        Me.btnExit.Location = New System.Drawing.Point(615, 698)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(124, 53)
        Me.btnExit.TabIndex = 3
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = False
        '
        'grpCustomer
        '
        Me.grpCustomer.BackColor = System.Drawing.SystemColors.ControlDark
        Me.grpCustomer.Controls.Add(Me.txtCustomer)
        Me.grpCustomer.Controls.Add(Me.lblCustomer)
        Me.grpCustomer.Location = New System.Drawing.Point(12, 31)
        Me.grpCustomer.Name = "grpCustomer"
        Me.grpCustomer.Size = New System.Drawing.Size(262, 175)
        Me.grpCustomer.TabIndex = 4
        Me.grpCustomer.TabStop = False
        Me.grpCustomer.Text = "Customer"
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New System.Drawing.Point(135, 38)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(100, 22)
        Me.txtCustomer.TabIndex = 1
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = True
        Me.lblCustomer.Location = New System.Drawing.Point(10, 39)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(104, 16)
        Me.lblCustomer.TabIndex = 0
        Me.lblCustomer.Text = "Customer Name"
        '
        'grpProduct
        '
        Me.grpProduct.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.grpProduct.Controls.Add(Me.txtPrice)
        Me.grpProduct.Controls.Add(Me.txtProduct)
        Me.grpProduct.Controls.Add(Me.lblPrice)
        Me.grpProduct.Controls.Add(Me.lblProduct)
        Me.grpProduct.Controls.Add(Me.btnAdd)
        Me.grpProduct.Location = New System.Drawing.Point(12, 290)
        Me.grpProduct.Name = "grpProduct"
        Me.grpProduct.Size = New System.Drawing.Size(317, 284)
        Me.grpProduct.TabIndex = 5
        Me.grpProduct.TabStop = False
        Me.grpProduct.Text = "Product Details"
        '
        'txtPrice
        '
        Me.txtPrice.Location = New System.Drawing.Point(174, 95)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(137, 22)
        Me.txtPrice.TabIndex = 4
        '
        'txtProduct
        '
        Me.txtProduct.Location = New System.Drawing.Point(174, 46)
        Me.txtProduct.Name = "txtProduct"
        Me.txtProduct.Size = New System.Drawing.Size(129, 22)
        Me.txtProduct.TabIndex = 3
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.Location = New System.Drawing.Point(29, 85)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(38, 16)
        Me.lblPrice.TabIndex = 2
        Me.lblPrice.Text = "Price"
        '
        'lblProduct
        '
        Me.lblProduct.AutoSize = True
        Me.lblProduct.Location = New System.Drawing.Point(26, 46)
        Me.lblProduct.Name = "lblProduct"
        Me.lblProduct.Size = New System.Drawing.Size(93, 16)
        Me.lblProduct.TabIndex = 1
        Me.lblProduct.Text = "Product Name"
        '
        'grpItems
        '
        Me.grpItems.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.grpItems.Controls.Add(Me.lstItems)
        Me.grpItems.Location = New System.Drawing.Point(505, 35)
        Me.grpItems.Name = "grpItems"
        Me.grpItems.Size = New System.Drawing.Size(504, 274)
        Me.grpItems.TabIndex = 6
        Me.grpItems.TabStop = False
        Me.grpItems.Text = "Purchased Items"
        '
        'lstItems
        '
        Me.lstItems.FormattingEnabled = True
        Me.lstItems.ItemHeight = 16
        Me.lstItems.Location = New System.Drawing.Point(148, 8)
        Me.lstItems.Name = "lstItems"
        Me.lstItems.Size = New System.Drawing.Size(487, 260)
        Me.lstItems.TabIndex = 0
        '
        'grpPayment
        '
        Me.grpPayment.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.grpPayment.Controls.Add(Me.txtPayable)
        Me.grpPayment.Controls.Add(Me.txtDiscount)
        Me.grpPayment.Controls.Add(Me.txtTotal)
        Me.grpPayment.Controls.Add(Me.lblAmount)
        Me.grpPayment.Controls.Add(Me.lblDiscount)
        Me.grpPayment.Controls.Add(Me.lblTotal)
        Me.grpPayment.Location = New System.Drawing.Point(633, 350)
        Me.grpPayment.Name = "grpPayment"
        Me.grpPayment.Size = New System.Drawing.Size(328, 241)
        Me.grpPayment.TabIndex = 7
        Me.grpPayment.TabStop = False
        Me.grpPayment.Text = "Payment Details"
        '
        'txtPayable
        '
        Me.txtPayable.Location = New System.Drawing.Point(185, 118)
        Me.txtPayable.Name = "txtPayable"
        Me.txtPayable.ReadOnly = True
        Me.txtPayable.Size = New System.Drawing.Size(100, 22)
        Me.txtPayable.TabIndex = 5
        '
        'txtDiscount
        '
        Me.txtDiscount.Location = New System.Drawing.Point(177, 70)
        Me.txtDiscount.Name = "txtDiscount"
        Me.txtDiscount.ReadOnly = True
        Me.txtDiscount.Size = New System.Drawing.Size(100, 22)
        Me.txtDiscount.TabIndex = 4
        '
        'txtTotal
        '
        Me.txtTotal.Location = New System.Drawing.Point(158, 25)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(100, 22)
        Me.txtTotal.TabIndex = 3
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.Location = New System.Drawing.Point(17, 115)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(106, 16)
        Me.lblAmount.TabIndex = 2
        Me.lblAmount.Text = "Amount Payable"
        '
        'lblDiscount
        '
        Me.lblDiscount.AutoSize = True
        Me.lblDiscount.Location = New System.Drawing.Point(18, 73)
        Me.lblDiscount.Name = "lblDiscount"
        Me.lblDiscount.Size = New System.Drawing.Size(59, 16)
        Me.lblDiscount.TabIndex = 1
        Me.lblDiscount.Text = "Discount"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Location = New System.Drawing.Point(17, 25)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(86, 16)
        Me.lblTotal.TabIndex = 0
        Me.lblTotal.Text = "Total Amount"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1263, 763)
        Me.Controls.Add(Me.grpPayment)
        Me.Controls.Add(Me.grpItems)
        Me.Controls.Add(Me.grpProduct)
        Me.Controls.Add(Me.grpCustomer)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnCalculate)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MinimizeBox = False
        Me.Name = "Form1"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "POS System"
        Me.grpCustomer.ResumeLayout(False)
        Me.grpCustomer.PerformLayout()
        Me.grpProduct.ResumeLayout(False)
        Me.grpProduct.PerformLayout()
        Me.grpItems.ResumeLayout(False)
        Me.grpPayment.ResumeLayout(False)
        Me.grpPayment.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnAdd As Button
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents grpCustomer As GroupBox
    Friend WithEvents grpProduct As GroupBox
    Friend WithEvents grpItems As GroupBox
    Friend WithEvents grpPayment As GroupBox
    Friend WithEvents lstItems As ListBox
    Friend WithEvents txtCustomer As TextBox
    Friend WithEvents lblCustomer As Label
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtProduct As TextBox
    Friend WithEvents lblPrice As Label
    Friend WithEvents lblProduct As Label
    Friend WithEvents txtPayable As TextBox
    Friend WithEvents txtDiscount As TextBox
    Friend WithEvents txtTotal As TextBox
    Friend WithEvents lblAmount As Label
    Friend WithEvents lblDiscount As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents ToolTip1 As ToolTip
End Class
