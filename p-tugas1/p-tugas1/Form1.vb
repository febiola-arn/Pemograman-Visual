Imports System.IO
Imports System.Drawing.Drawing2D
Public Class Form1


    Private staffNama As String = "Heeseung"
    Private staffNIM As String = "241712059"

    Private managerNama As String = "SanHa"
    Private managerNIM As String = "241712011"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cbRole.SelectedIndex = 0
        picImage.SizeMode = PictureBoxSizeMode.Zoom

        Dim path As New GraphicsPath()
        path.AddEllipse(0, 0, picImage.Width, picImage.Height)
        picImage.Region = New Region(path)

    End Sub

    Private Sub cbRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbRole.SelectedIndexChanged

        If cbRole.SelectedItem Is Nothing Then
            Return
        End If

        Dim namaFile As String = ""
        Select Case cbRole.SelectedItem.ToString()

            Case "Staff"
                picImage.Image = Image.FromFile("Assets\Staff.jpg")

            Case "Manager"
                picImage.Image = Image.FromFile("Assets\Manager.jpg")

        End Select

        Dim lokasiFoto As String = Path.Combine(
            Application.StartupPath,
            "Assets",
            namaFile
        )

        If File.Exists(lokasiFoto) Then
            picImage.Image = Image.FromFile(lokasiFoto)
        End If

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If cbRole.SelectedItem Is Nothing Then
            MessageBox.Show("Silakan pilih role terlebih dahulu!")
            Return
        End If

        Dim role As String = cbRole.SelectedItem.ToString()
        Dim nama As String = txtNama.Text.Trim()
        Dim nim As String = txtNIM.Text.Trim()

        If role = "Staff" Then

            If nama.Equals(staffNama, StringComparison.OrdinalIgnoreCase) AndAlso
               nim = staffNIM Then

                Dim form2 As New Form2()
                form2.Show()
                Me.Hide()

            Else

                MessageBox.Show("Masukkan data Staff dengan benar!")

            End If

        ElseIf role = "Manager" Then

            If nama.Equals(managerNama, StringComparison.OrdinalIgnoreCase) AndAlso
               nim = managerNIM Then

                Dim form2 As New Form2()
                form2.Show()
                Me.Hide()

                MessageBox.Show("Login berhasil sebagai Manager!")

            Else

                MessageBox.Show("Masukkan data Manager dengan benar!")

            End If

        End If
    End Sub

    Private Sub txtNama_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNama.KeyPress
        If Not Char.IsLetter(e.KeyChar) AndAlso
      Not Char.IsWhiteSpace(e.KeyChar) AndAlso
      Not Char.IsControl(e.KeyChar) Then

            e.Handled = True

        End If
    End Sub
End Class