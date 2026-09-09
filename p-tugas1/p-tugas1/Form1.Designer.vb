<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblRole = New Label()
        lblNama = New Label()
        lblNIM = New Label()
        cbRole = New ComboBox()
        txtNama = New TextBox()
        txtNIM = New TextBox()
        picImage = New PictureBox()
        btnLogin = New Button()
        CType(picImage, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Location = New Point(210, 190)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(70, 25)
        lblRole.TabIndex = 0
        lblRole.Text = "Role    :"
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Location = New Point(210, 240)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(68, 25)
        lblNama.TabIndex = 1
        lblNama.Text = "Nama :"
        ' 
        ' lblNIM
        ' 
        lblNIM.AutoSize = True
        lblNIM.Location = New Point(210, 289)
        lblNIM.Name = "lblNIM"
        lblNIM.Size = New Size(65, 25)
        lblNIM.TabIndex = 2
        lblNIM.Text = "NIM   :"
        ' 
        ' cbRole
        ' 
        cbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cbRole.FormattingEnabled = True
        cbRole.Items.AddRange(New Object() {"Staff", "Manager"})
        cbRole.Location = New Point(286, 190)
        cbRole.Name = "cbRole"
        cbRole.Size = New Size(182, 33)
        cbRole.TabIndex = 3
        ' 
        ' txtNama
        ' 
        txtNama.Location = New Point(286, 240)
        txtNama.Name = "txtNama"
        txtNama.Size = New Size(182, 31)
        txtNama.TabIndex = 4
        ' 
        ' txtNIM
        ' 
        txtNIM.Location = New Point(286, 289)
        txtNIM.Name = "txtNIM"
        txtNIM.Size = New Size(182, 31)
        txtNIM.TabIndex = 5
        ' 
        ' picImage
        ' 
        picImage.Location = New Point(270, 12)
        picImage.Name = "picImage"
        picImage.Size = New Size(160, 160)
        picImage.SizeMode = PictureBoxSizeMode.Zoom
        picImage.TabIndex = 6
        picImage.TabStop = False
        ' 
        ' btnLogin
        ' 
        btnLogin.Location = New Point(288, 370)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(112, 34)
        btnLogin.TabIndex = 7
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnLogin)
        Controls.Add(picImage)
        Controls.Add(txtNIM)
        Controls.Add(txtNama)
        Controls.Add(cbRole)
        Controls.Add(lblNIM)
        Controls.Add(lblNama)
        Controls.Add(lblRole)
        Name = "Form1"
        Text = "Form Login"
        CType(picImage, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblRole As Label
    Friend WithEvents lblNama As Label
    Friend WithEvents lblNIM As Label
    Friend WithEvents cbRole As ComboBox
    Friend WithEvents txtNama As TextBox
    Friend WithEvents txtNIM As TextBox
    Friend WithEvents picImage As PictureBox
    Friend WithEvents btnLogin As Button

End Class
