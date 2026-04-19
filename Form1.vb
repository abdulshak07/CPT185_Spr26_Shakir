Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'CookiesDataSet1.Sales' table. You can move, or remove it, as needed.
        Me.SalesTableAdapter.Fill(Me.CookiesDataSet1.Sales)

    End Sub
End Class
