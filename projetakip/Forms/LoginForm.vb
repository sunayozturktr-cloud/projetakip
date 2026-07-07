Imports System.Data
Imports projetakip.Models
Imports projetakip.Services

Namespace Forms
    Public Class LoginForm
        Private kullaniciService As New KullaniciService()
        Public oturumuAcmisKullanici As Kullanici
        
        Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Me.Text = "İş Takibi - Giriş"
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.FormBorderStyle = FormBorderStyle.FixedSingle
            Me.MaximizeBox = False
            Me.Size = New System.Drawing.Size(450, 350)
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
        
        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            
            Dim lblBaslik As New Label() With {.Text = "İş Takibi Giriş", .Font = New Font("Arial", 18, FontStyle.Bold), .Location = New Point(75, 30), .Size = New Size(300, 40)}
            Dim lblKullaniciAdi As New Label() With {.Text = "Kullanıcı Adı:", .Location = New Point(50, 100)}
            txtKullaniciAdi = New TextBox() With {.Location = New Point(50, 120), .Size = New Size(350, 30)}
            Dim lblSifre As New Label() With {.Text = "Şifre:", .Location = New Point(50, 160)}
            txtSifre = New TextBox() With {.Location = New Point(50, 180), .Size = New Size(350, 30), .PasswordChar = "*"c}
            btnGiris = New Button() With {.Text = "Giriş Yap", .Location = New Point(150, 250), .Size = New Size(100, 40)}
            btnIptal = New Button() With {.Text = "İptal", .Location = New Point(280, 250), .Size = New Size(100, 40)}
            
            Me.Controls.Add(lblBaslik)
            Me.Controls.Add(lblKullaniciAdi)
            Me.Controls.Add(txtKullaniciAdi)
            Me.Controls.Add(lblSifre)
            Me.Controls.Add(txtSifre)
            Me.Controls.Add(btnGiris)
            Me.Controls.Add(btnIptal)
        End Sub
        
        Private WithEvents txtKullaniciAdi As TextBox
        Private WithEvents txtSifre As TextBox
        Private WithEvents btnGiris As Button
        Private WithEvents btnIptal As Button
    End Class
End Namespace