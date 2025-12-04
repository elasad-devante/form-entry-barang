Public Class Form1
    Private Sub FormEntriBarang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim satuan As String
        Dim namaSatuan() As String = {"liter", "kilogram"}

        For Each satuan In namaSatuan
            SatuanBarang.Items.Add(satuan)
        Next
    End Sub

    Dim DiscVal As Double
    Private Sub Discount_TextChanged(sender As Object, e As EventArgs) Handles Discount.TextChanged
        DiscVal = Val(Discount.Text)

        If DiscVal > 100 Or DiscVal < 0 Then
            MsgBox("Inputan diskon antara 0 sd 100")
            Discount.Text = ""
        End If
    End Sub

    Dim PriceVal As Double
    Private Sub HargaSatuan_TextChanged(sender As Object, e As EventArgs) Handles HargaSatuan.TextChanged
        PriceVal = Val(HargaSatuan.Text)
    End Sub

    Dim QtyVal As Double
    Private Sub Jumlah_TextChanged(sender As Object, e As EventArgs) Handles Jumlah.TextChanged
        QtyVal = Val(Jumlah.Text)
    End Sub

    Private Sub BtnHitung_Click(sender As Object, e As EventArgs) Handles BtnHitung.Click
        Dim Hasil As Double
        Dim discPercent As Double = DiscVal / 100

        Hasil = (PriceVal * QtyVal) - (PriceVal * QtyVal * discPercent)

        TotalHarga.Text = Hasil
    End Sub

    Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
        KodeBarang.Clear()
        NamaBarang.Clear()
        SatuanBarang.SelectedIndex = -1
        HargaSatuan.Clear()
        Jumlah.Clear()
        Discount.Clear()
        TotalHarga.Clear()
        TotalHarga.Clear()
    End Sub

    Private Sub BtnExit_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        End
    End Sub
End Class
