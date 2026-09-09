Imports System.Globalization

Public Class Form2

    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click

        Dim Nominal As Decimal
        Dim pajak As Decimal
        Dim formatIndonesia As CultureInfo = New CultureInfo("id-ID")

        ' Membaca input pendapatan
        If Not Decimal.TryParse(txtNominal.Text, NumberStyles.Number, formatIndonesia, Nominal) Then
            MessageBox.Show("Masukkan pendapatan dengan format yang benar!")
            Return
        End If

        ' Menentukan pajak
        If Nominal > 100000000D Then
            pajak = Nominal * 30D / 100D

        ElseIf Nominal > 30000000D Then
            pajak = Nominal * 20D / 100D

        ElseIf Nominal >= 5000000D Then
            pajak = Nominal * 10D / 100D

        Else
            pajak = 0D
        End If

        ' Menampilkan hasil
        MessageBox.Show(
            "Pendapatan : Rp. " & Nominal.ToString("#,##0.00", formatIndonesia) &
            vbCrLf &
            "Pajak yang harus dibayar : Rp. " & pajak.ToString("#,##0.00", formatIndonesia),
            "Hasil Perhitungan"
        )

    End Sub

    Private Sub txtNominal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNominal.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Form1.Show()
        Me.Close()

    End Sub

    Private Sub txtNominal_TextChanged(sender As Object, e As EventArgs) Handles txtNominal.TextChanged

    End Sub
End Class