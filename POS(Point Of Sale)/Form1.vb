Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Dim Price As Double
    Dim Total As Double = 0
    Dim Discount As Double = 0
    Dim Payable As Double = 0
    Dim Rate As Double

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ToolTip1.SetToolTip(txtCustomer, "Enter customer name")

        ToolTip1.SetToolTip(txtProduct, "Enter product name")

        ToolTip1.SetToolTip(txtPrice, "Enter product price")

        ToolTip1.SetToolTip(btnAdd, "Add item")

        ToolTip1.SetToolTip(btnCalculate, "Calculate payment")

        txtCustomer.Focus()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If txtProduct.Text = "" Then
            MessageBox.Show("Enter Product Name.", "Missing Data")
            txtProduct.Focus()
            Exit Sub
        End If

        If txtPrice.Text = "" Then
            MessageBox.Show("Enter Product Price.", "Missing Data")
            txtPrice.Focus()
            Exit Sub
        End If

        If Not IsNumeric(txtPrice.Text) Then
            MessageBox.Show("Price must be numeric.", "Invalid Input")
            txtPrice.Clear()
            txtPrice.Focus()
            Exit Sub
        End If

        Price = CDbl(txtPrice.Text)

        lstItems.Items.Add(txtProduct.Text & "      KSh " & Price.ToString("N2"))

        Total += Price

        txtProduct.Clear()
        txtPrice.Clear()

        txtProduct.Focus()

    End Sub


    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        If txtCustomer.Text = "" Then
            MessageBox.Show("Enter Customer Name.", "Missing Data")
            txtCustomer.Focus()
            Exit Sub
        End If

        If lstItems.Items.Count = 0 Then
            MessageBox.Show("No items have been added.", "Missing Data")
            Exit Sub
        End If

        txtTotal.Text = Total.ToString("N2")

        'Discount Rates
        If Total < 1000 Then

            Rate = 0

        ElseIf Total >= 1000 And Total <= 5000 Then

            Rate = 0.05

        ElseIf Total >= 5001 And Total <= 10000 Then

            Rate = 0.1

        Else

            Rate = 0.15

        End If

        Discount = Total * Rate

        txtDiscount.Text = Discount.ToString("N2")


        Payable = Total - Discount

        txtPayable.Text = Payable.ToString("N2")

        MessageBox.Show("Calculation Completed Successfully.", "Success")

    End Sub


    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        If MessageBox.Show("Clear all data?", "Confirm",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Question) = DialogResult.Yes Then

            txtCustomer.Clear()
            txtProduct.Clear()
            txtPrice.Clear()

            txtTotal.Clear()
            txtDiscount.Clear()
            txtPayable.Clear()

            lstItems.Items.Clear()

            Total = 0
            Discount = 0
            Payable = 0
            Rate = 0
            Price = 0

            txtCustomer.Focus()

        End If

    End Sub


    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        If MessageBox.Show("Are you sure you want to Exit?",
                           "Exit",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Question) = DialogResult.Yes Then

            Me.Close()

        End If

    End Sub
End Class

