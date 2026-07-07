Imports System.Data
Imports projetakip.Models
Imports projetakip.Services

Namespace Forms
    Public Class MainForm
        Private oturumuAcmisKullanici As Kullanici
        Private isService As New IsService()
        Private WithEvents dgvIsler As DataGridView
        Private WithEvents btnIsEkle As Button
        Private WithEvents btnDuzenle As Button
        Private WithEvents btnSil As Button
        Private WithEvents btnRaporlar As Button
        Private WithEvents btnCikis As Button
        Private lblKullaniciAdi As Label
        
        Public Sub New(kullanici As Kullanici)
            Me.oturumuAcmisKullanici = kullanici
        End Sub
        
        Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Me.Text = "İş Takibi - Hoş Geldiniz " & oturumuAcmisKullanici.AdSoyad
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.WindowState = FormWindowState.Maximized
            
            OlusturKontroller()
            lblKullaniciAdi.Text = "Kullanıcı: " & oturumuAcmisKullanici.AdSoyad
            VerileriYukle()
        End Sub
        
        Private Sub OlusturKontroller()
            dgvIsler = New DataGridView() With {.Location = New Point(12, 80), .Size = New Size(Me.ClientSize.Width - 24, Me.ClientSize.Height - 120), .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right}
            btnIsEkle = New Button() With {.Text = "İş Ekle", .Location = New Point(12, 50), .Size = New Size(100, 24)}
            btnDuzenle = New Button() With {.Text = "Düzenle", .Location = New Point(118, 50), .Size = New Size(100, 24)}
            btnSil = New Button() With {.Text = "Sil", .Location = New Point(224, 50), .Size = New Size(100, 24)}
            btnRaporlar = New Button() With {.Text = "Raporlar", .Location = New Point(330, 50), .Size = New Size(100, 24)}
            btnCikis = New Button() With {.Text = "Çıkış", .Location = New Point(Me.ClientSize.Width - 112, 50), .Size = New Size(100, 24), .Anchor = AnchorStyles.Top Or AnchorStyles.Right}
            lblKullaniciAdi = New Label() With {.Text = "Kullanıcı:", .Font = New Font("Arial", 10, FontStyle.Bold), .Location = New Point(12, 9), .Size = New Size(300, 20)}
            
            Me.Controls.Add(lblKullaniciAdi)
            Me.Controls.Add(btnIsEkle)
            Me.Controls.Add(btnDuzenle)
            Me.Controls.Add(btnSil)
            Me.Controls.Add(btnRaporlar)
            Me.Controls.Add(btnCikis)
            Me.Controls.Add(dgvIsler)
        End Sub
        
        Private Sub VerileriYukle()
            dgvIsler.DataSource = isService.KullaniciIsleri(oturumuAcmisKullanici.KullaniciID)
        End Sub
        
        Private Sub btnIsEkle_Click(sender As Object, e As EventArgs) Handles btnIsEkle.Click
            Dim frm As New IsEkleGuncelleForm(oturumuAcmisKullanici.KullaniciID, 0, Me)
            frm.ShowDialog()
            VerileriYukle()
        End Sub
        
        Private Sub btnDuzenle_Click(sender As Object, e As EventArgs) Handles btnDuzenle.Click
            If dgvIsler.SelectedRows.Count = 0 Then
                MessageBox.Show("Lütfen bir iş seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim isID As Integer = CInt(dgvIsler.SelectedRows(0).Cells(0).Value)
            Dim frm As New IsEkleGuncelleForm(oturumuAcmisKullanici.KullaniciID, isID, Me)
            frm.ShowDialog()
            VerileriYukle()
        End Sub
        
        Private Sub btnSil_Click(sender As Object, e As EventArgs) Handles btnSil.Click
            If dgvIsler.SelectedRows.Count = 0 Then
                MessageBox.Show("Lütfen bir iş seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim isID As Integer = CInt(dgvIsler.SelectedRows(0).Cells(0).Value)
            If MessageBox.Show("Bu işi silmek istediğinizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                If isService.IsSil(isID) Then
                    MessageBox.Show("İş başarılı şekilde silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    VerileriYukle()
                End If
            End If
        End Sub
        
        Private Sub btnRaporlar_Click(sender As Object, e As EventArgs) Handles btnRaporlar.Click
            Dim frm As New RaporlarForm()
            frm.ShowDialog()
        End Sub
        
        Private Sub btnCikis_Click(sender As Object, e As EventArgs) Handles btnCikis.Click
            If MessageBox.Show("Çıkış yapmak istediğinizden emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                Application.Exit()
            End If
        End Sub
    End Class
End Namespace