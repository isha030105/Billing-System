```vb
Imports System.Drawing.Printing

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Setup DataGridView Columns
        If DataGridView1.Columns.Count = 0 Then
            DataGridView1.Columns.Add("Product", "Product")
            DataGridView1.Columns.Add("Price", "Price")
            DataGridView1.Columns.Add("Qty", "Qty")
            DataGridView1.Columns.Add("Total", "Total")
        End If

    End Sub

    ' Add Item Button
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim price As Double
        Dim qty As Integer

        If txtProduct.Text = "" Then
            MessageBox.Show("Enter Product Name")
            txtProduct.Focus()
            Exit Sub
        End If

        If Double.TryParse(txtPrice.Text, price) AndAlso Integer.TryParse(txtQty.Text, qty) Then

            Dim total As Double = price * qty

            DataGridView1.Rows.Add(
                txtProduct.Text,
                price.ToString("0.00"),
                qty,
                total.ToString("0.00")
            )

            txtProduct.Clear()
            txtPrice.Clear()
            txtQty.Clear()
            txtProduct.Focus()

        Else
            MessageBox.Show("Please enter valid Price and Quantity.")
        End If

    End Sub

    ' Refresh Button
    Private Sub BtnRefresh_Click(sender As Object, e As EventArgs) Handles BtnRefresh.Click

        txtProduct.Clear()
        txtPrice.Clear()
        txtQty.Clear()

        DataGridView1.Rows.Clear()

        txtProduct.Focus()

    End Sub

    ' Print Button
    Private Sub BtnPrint_Click(sender As Object, e As EventArgs) Handles BtnPrint.Click

        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()

    End Sub

    ' Print Receipt
    Private Sub PrintDocument1_PrintPage(sender As Object,
                                         e As PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Dim titleFont As New Font("Arial", 16, FontStyle.Bold)
        Dim bodyFont As New Font("Arial", 12)

        Dim y As Integer = 50
        Dim grandTotal As Double = 0

        e.Graphics.DrawString("BILL RECEIPT",
                              titleFont,
                              Brushes.Black,
                              250,
                              y)

        y += 50

        e.Graphics.DrawString("Product",
                              bodyFont,
                              Brushes.Black,
                              50,
                              y)

        e.Graphics.DrawString("Amount",
                              bodyFont,
                              Brushes.Black,
                              300,
                              y)

        y += 30

        e.Graphics.DrawLine(Pens.Black, 50, y, 450, y)

        y += 20

        For Each row As DataGridViewRow In DataGridView1.Rows

            If Not row.IsNewRow Then

                Dim product As String = row.Cells(0).Value.ToString()
                Dim amount As Double = Convert.ToDouble(row.Cells(3).Value)

                grandTotal += amount

                e.Graphics.DrawString(product,
                                      bodyFont,
                                      Brushes.Black,
                                      50,
                                      y)

                e.Graphics.DrawString("Rs. " & amount.ToString("0.00"),
                                      bodyFont,
                                      Brushes.Black,
                                      300,
                                      y)

                y += 25

            End If

        Next

        y += 20

        e.Graphics.DrawLine(Pens.Black, 50, y, 450, y)

        y += 30

        e.Graphics.DrawString("Grand Total : Rs. " & grandTotal.ToString("0.00"),
                              New Font("Arial", 14, FontStyle.Bold),
                              Brushes.Black,
                              50,
                              y)

        y += 50

        e.Graphics.DrawString("Thank You!",
                              bodyFont,
                              Brushes.Black,
                              50,
                              y)

    End Sub

End Class
```

