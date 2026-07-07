Public Class LoginForm
    Private kullaniciService As New KullaniciService()
    Public oturumuAcmisKullanici As Kullanici
    Private WithEvents txtKullaniciAdi As TextBox
    Private WithEvents txtSifre As TextBox
    Private WithEvents btnGiris As Button
    Private WithEvents btnIptal As Button
    
    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "İş Takibi - Giriş"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        InitializeComponent()
    End Sub
    
    Private Sub btnGiris_Click(sender As Object, e As EventArgs) Handles btnGiris.Click
        Dim kullaniciAdi As String = txtKullaniciAdi.Text.Trim()
        Dim sifre As String = txtSifre.Text
        
        If String.IsNullOrEmpty(kullaniciAdi) Or String.IsNullOrEmpty(sifre) Then
            MessageBox.Show("Lütfen kullanıcı adı ve şifre girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        oturumuAcmisKullanici = kullaniciService.GirisBilgisiKontrol(kullaniciAdi, sifre)
        
        If oturumuAcmisKullanici IsNot Nothing Then
            MessageBox.Show("Hoşgeldiniz, " & oturumuAcmisKullanici.AdSoyad, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            MessageBox.Show("Geçersiz kullanıcı adı veya şifre!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtSifre.Clear()
            txtKullaniciAdi.Focus()
        End If
    End Sub
    
    Private Sub btnIptal_Click(sender As Object, e As EventArgs) Handles btnIptal.Click
        Application.Exit()
    End Sub
    
    Private Sub InitializeComponent()
        Dim lblBaslik As New Label()
        Dim lblKullaniciAdi As New Label()
        Dim lblSifre As New Label()
        Dim btnIptal As New Button()
        Dim btnGiris As New Button()
        
        Me.txtKullaniciAdi = New TextBox()
        Me.txtSifre = New TextBox()
        Me.btnGiris = btnGiris
        Me.btnIptal = btnIptal
        Me.SuspendLayout()
        
        lblBaslik.AutoSize = True
        lblBaslik.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        lblBaslik.Location = New System.Drawing.Point(120, 20)
        lblBaslik.Name = "lblBaslik"
        lblBaslik.Size = New System.Drawing.Size(160, 31)
        lblBaslik.TabIndex = 0
        lblBaslik.Text = "İş Takibi Giriş"
        
        lblKullaniciAdi.AutoSize = True
        lblKullaniciAdi.Location = New System.Drawing.Point(50, 80)
        lblKullaniciAdi.Name = "lblKullaniciAdi"
        lblKullaniciAdi.Size = New System.Drawing.Size(76, 13)
        lblKullaniciAdi.TabIndex = 1
        lblKullaniciAdi.Text = "Kullanıcı Adı:"
        
        Me.txtKullaniciAdi.Location = New System.Drawing.Point(50, 96)
        Me.txtKullaniciAdi.Name = "txtKullaniciAdi"
        Me.txtKullaniciAdi.Size = New System.Drawing.Size(300, 20)
        Me.txtKullaniciAdi.TabIndex = 2
        
        lblSifre.AutoSize = True
        lblSifre.Location = New System.Drawing.Point(50, 130)
        lblSifre.Name = "lblSifre"
        lblSifre.Size = New System.Drawing.Size(40, 13)
        lblSifre.TabIndex = 3
        lblSifre.Text = "Şifre:"
        
        Me.txtSifre.Location = New System.Drawing.Point(50, 146)
        Me.txtSifre.Name = "txtSifre"
        Me.txtSifre.PasswordChar = "*"c
        Me.txtSifre.Size = New System.Drawing.Size(300, 20)
        Me.txtSifre.TabIndex = 4
        
        Me.btnGiris.Location = New System.Drawing.Point(150, 200)
        Me.btnGiris.Name = "btnGiris"
        Me.btnGiris.Size = New System.Drawing.Size(100, 30)
        Me.btnGiris.TabIndex = 5
        Me.btnGiris.Text = "Giriş Yap"
        Me.btnGiris.UseVisualStyleBackColor = True
        
        Me.btnIptal.Location = New System.Drawing.Point(250, 200)
        Me.btnIptal.Name = "btnIptal"
        Me.btnIptal.Size = New System.Drawing.Size(100, 30)
        Me.btnIptal.TabIndex = 6
        Me.btnIptal.Text = "İptal"
        Me.btnIptal.UseVisualStyleBackColor = True
        
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(400, 270)
        Me.Controls.Add(Me.btnIptal)
        Me.Controls.Add(Me.btnGiris)
        Me.Controls.Add(Me.txtSifre)
        Me.Controls.Add(lblSifre)
        Me.Controls.Add(Me.txtKullaniciAdi)
        Me.Controls.Add(lblKullaniciAdi)
        Me.Controls.Add(lblBaslik)
        Me.Name = "LoginForm"
        Me.Text = "LoginForm"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class