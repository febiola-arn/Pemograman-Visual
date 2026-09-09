<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        lblPajak1 = New Label()
        lblPajak2 = New Label()
        lblPajak3 = New Label()
        lblPendapatan = New Label()
        lblRp = New Label()
        txtNominal = New TextBox()
        btnHitung = New Button()
        btnKeluar = New Button()
        SuspendLayout()
        ' 
        ' lblPajak1
        ' 
        lblPajak1.AutoSize = True
        lblPajak1.Location = New Point(197, 73)
        lblPajak1.Name = "lblPajak1"
        lblPajak1.Size = New Size(321, 25)
        lblPajak1.TabIndex = 0
        lblPajak1.Text = "Pendapatan lebih dari 5 juta, 10% Pajak"
        ' 
        ' lblPajak2
        ' 
        lblPajak2.AutoSize = True
        lblPajak2.Location = New Point(188, 113)
        lblPajak2.Name = "lblPajak2"
        lblPajak2.Size = New Size(331, 25)
        lblPajak2.TabIndex = 1
        lblPajak2.Text = "Pendapatan lebih dari 30 juta, 20% Pajak"
        ' 
        ' lblPajak3
        ' 
        lblPajak3.AutoSize = True
        lblPajak3.Location = New Point(182, 156)
        lblPajak3.Name = "lblPajak3"
        lblPajak3.Size = New Size(341, 25)
        lblPajak3.TabIndex = 2
        lblPajak3.Text = "Pendapatan lebih dari 100 juta, 30% Pajak"
        ' 
        ' lblPendapatan
        ' 
        lblPendapatan.AutoSize = True
        lblPendapatan.Location = New Point(253, 233)
        lblPendapatan.Name = "lblPendapatan"
        lblPendapatan.Size = New Size(190, 25)
        lblPendapatan.TabIndex = 3
        lblPendapatan.Text = "Masukkan Pendapatan"
        ' 
        ' lblRp
        ' 
        lblRp.AutoSize = True
        lblRp.Location = New Point(217, 272)
        lblRp.Name = "lblRp"
        lblRp.Size = New Size(38, 25)
        lblRp.TabIndex = 4
        lblRp.Text = "Rp."
        ' 
        ' txtNominal
        ' 
        txtNominal.Location = New Point(261, 272)
        txtNominal.Name = "txtNominal"
        txtNominal.Size = New Size(161, 31)
        txtNominal.TabIndex = 5
        ' 
        ' btnHitung
        ' 
        btnHitung.Location = New Point(284, 323)
        btnHitung.Name = "btnHitung"
        btnHitung.Size = New Size(112, 34)
        btnHitung.TabIndex = 6
        btnHitung.Text = "Hitung"
        btnHitung.UseVisualStyleBackColor = True
        ' 
        ' btnKeluar
        ' 
        btnKeluar.Location = New Point(278, 377)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(112, 34)
        btnKeluar.TabIndex = 7
        btnKeluar.Text = "Keluar"
        btnKeluar.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnKeluar)
        Controls.Add(btnHitung)
        Controls.Add(txtNominal)
        Controls.Add(lblRp)
        Controls.Add(lblPendapatan)
        Controls.Add(lblPajak3)
        Controls.Add(lblPajak2)
        Controls.Add(lblPajak1)
        Name = "Form2"
        Text = "Form Pajak"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblPajak1 As Label
    Friend WithEvents lblPajak2 As Label
    Friend WithEvents lblPajak3 As Label
    Friend WithEvents lblPendapatan As Label
    Friend WithEvents lblRp As Label
    Friend WithEvents txtNominal As TextBox
    Friend WithEvents btnHitung As Button
    Friend WithEvents btnKeluar As Button
End Class
