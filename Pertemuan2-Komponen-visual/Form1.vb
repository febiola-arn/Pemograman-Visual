Public Class Form1
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblNama.Click

    End Sub

    Private Sub txtNim_Click(sender As Object, e As EventArgs) Handles lblNim.Click

    End Sub



    Private Sub txtHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        txtNama.Clear()
        txtKom.Clear()
        txtNim.Clear()
    End Sub

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        MessageBox.Show("Halo Dunia!" & vbCrLf &
                        "Nama   : " & txtNama.Text & vbCrLf &
                        "Nim    : " & txtNim.Text & vbCrLf &
                        "Kom    : " & txtKom.Text
        )
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Me.Close()
    End Sub
End Class
