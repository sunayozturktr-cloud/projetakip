Public Class MainForm
    Private oturumuAcmisKullanici As Kullanici
    Private isService As New IsService()
    Private kullaniciService As New KullaniciService()
    Private WithEvents dgvIsler As DataGridView
    Private WithEvents btnIsEkle As Button
    Private WithEvents btnDuzenle As Button
    Private WithEvents btnSil As Button
    Private WithEvents btnRaporlar As Button
    Private WithEvents btnCikis As Button
    Private lblKullaniciAdi As Label
    
    Public Sub New(kullanici As Kullanici)
        InitializeComponent()
        Me.oturumuAcmisKullanici = kullanici
    End Sub
    
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "İş Takibi - Hoş Geldiniz " & oturumuAcmisKullanici.AdSoyad
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.WindowState = FormWindowState.Maximized
        
        lblKullaniciAdi.Text = "Kullanıcı: " & oturumuAcmisKullanici.AdSoyad
        
        VerileriYukle()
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
        
        Dim isID As Integer = CInt(dgvIsler.SelectedRows(0).Cells("IsID").Value)
        Dim frm As New IsEkleGuncelleForm(oturumuAcmisKullanici.KullaniciID, isID, Me)
        frm.ShowDialog()
        VerileriYukle()
    End Sub
    
    Private Sub btnSil_Click(sender As Object, e As EventArgs) Handles btnSil.Click
        If dgvIsler.SelectedRows.Count = 0 Then
            MessageBox.Show("Lütfen bir iş seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        
        Dim isID As Integer = CInt(dgvIsler.SelectedRows(0).Cells("IsID").Value)
        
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
    
    Private Sub InitializeComponent()
        Me.dgvIsler = New DataGridView()
        Me.btnIsEkle = New Button()
        Me.btnDuzenle = New Button()
        Me.btnSil = New Button()
        Me.btnRaporlar = New Button()
        Me.btnCikis = New Button()
        Me.lblKullaniciAdi = New Label()
        CType(Me.dgvIsler, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        
        Me.dgvIsler.AllowUserToAddRows = False
        Me.dgvIsler.AllowUserToDeleteRows = False
        Me.dgvIsler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvIsler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvIsler.Location = New System.Drawing.Point(12, 80)
        Me.dgvIsler.Name = "dgvIsler"
        Me.dgvIsler.ReadOnly = True
        Me.dgvIsler.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dgvIsler.Size = New System.Drawing.Size(776, 350)
        Me.dgvIsler.TabIndex = 0
        
        Me.btnIsEkle.Location = New System.Drawing.Point(12, 50)
        Me.btnIsEkle.Name = "btnIsEkle"
        Me.btnIsEkle.Size = New System.Drawing.Size(100, 24)
        Me.btnIsEkle.TabIndex = 1
        Me.btnIsEkle.Text = "İş Ekle"
        Me.btnIsEkle.UseVisualStyleBackColor = True
        
        Me.btnDuzenle.Location = New System.Drawing.Point(118, 50)
        Me.btnDuzenle.Name = "btnDuzenle"
        Me.btnDuzenle.Size = New System.Drawing.Size(100, 24)
        Me.btnDuzenle.TabIndex = 2
        Me.btnDuzenle.Text = "Düzenle"
        Me.btnDuzenle.UseVisualStyleBackColor = True
        
        Me.btnSil.Location = New System.Drawing.Point(224, 50)
        Me.btnSil.Name = "btnSil"
        Me.btnSil.Size = New System.Drawing.Size(100, 24)
        Me.btnSil.TabIndex = 3
        Me.btnSil.Text = "Sil"
        Me.btnSil.UseVisualStyleBackColor = True
        
        Me.btnRaporlar.Location = New System.Drawing.Point(330, 50)
        Me.btnRaporlar.Name = "btnRaporlar"
        Me.btnRaporlar.Size = New System.Drawing.Size(100, 24)
        Me.btnRaporlar.TabIndex = 4
        Me.btnRaporlar.Text = "Raporlar"
        Me.btnRaporlar.UseVisualStyleBackColor = True
        
        Me.btnCikis.Location = New System.Drawing.Point(688, 50)
        Me.btnCikis.Name = "btnCikis"
        Me.btnCikis.Size = New System.Drawing.Size(100, 24)
        Me.btnCikis.TabIndex = 5
        Me.btnCikis.Text = "Çıkış"
        Me.btnCikis.UseVisualStyleBackColor = True
        
        Me.lblKullaniciAdi.AutoSize = True
        Me.lblKullaniciAdi.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblKullaniciAdi.Location = New System.Drawing.Point(12, 9)
        Me.lblKullaniciAdi.Name = "lblKullaniciAdi"
        Me.lblKullaniciAdi.Size = New System.Drawing.Size(64, 17)
        Me.lblKullaniciAdi.TabIndex = 6
        Me.lblKullaniciAdi.Text = "Kullanıcı:"
        
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 600)
        Me.Controls.Add(Me.lblKullaniciAdi)
        Me.Controls.Add(Me.btnCikis)
        Me.Controls.Add(Me.btnRaporlar)
        Me.Controls.Add(Me.btnSil)
        Me.Controls.Add(Me.btnDuzenle)
        Me.Controls.Add(Me.btnIsEkle)
        Me.Controls.Add(Me.dgvIsler)
        Me.Name = "MainForm"
        Me.Text = "İş Takibi"
        CType(Me.dgvIsler, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class