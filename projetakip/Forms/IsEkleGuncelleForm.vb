Imports System.Data
Imports projetakip.Services

Namespace Forms
    Public Class IsEkleGuncelleForm
        Private isService As New IsService()
        Private kullaniciID As Integer
        Private isID As Integer
        Private parentForm As MainForm
        Private isGuncelleme As Boolean
        Private WithEvents cbxDurum As ComboBox
        Private WithEvents cbxOncelik As ComboBox
        Private WithEvents dtpBitir As DateTimePicker
        Private WithEvents txtBasligi As TextBox
        Private WithEvents txtAciklama As TextBox
        Private WithEvents btnKaydet As Button
        Private WithEvents btnIptal As Button
        
        Public Sub New(kulID As Integer, iID As Integer, parent As MainForm)
            Me.kullaniciID = kulID
            Me.isID = iID
            Me.parentForm = parent
            Me.isGuncelleme = (iID > 0)
        End Sub
        
        Private Sub IsEkleGuncelleForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Me.Text = If(isGuncelleme, "İş Güncelle", "İş Ekle")
            Me.StartPosition = FormStartPosition.CenterParent
            Me.Size = New System.Drawing.Size(450, 420)
            OlusturKontroller()
            DoldurComboBoxlar()
            If isGuncelleme Then
                IsiBilgileriniYukle()
            End If
        End Sub
        
        Private Sub OlusturKontroller()
            Dim lblBaslik As New Label() With {.Text = "İş Başlığı:", .Location = New Point(20, 20)}
            txtBasligi = New TextBox() With {.Location = New Point(20, 40), .Size = New Size(400, 25)}
            Dim lblAciklama As New Label() With {.Text = "Açıklama:", .Location = New Point(20, 75)}
            txtAciklama = New TextBox() With {.Location = New Point(20, 95), .Size = New Size(400, 100), .Multiline = True}
            Dim lblDurum As New Label() With {.Text = "Durum:", .Location = New Point(20, 210)}
            cbxDurum = New ComboBox() With {.Location = New Point(20, 230), .Size = New Size(180, 25), .DropDownStyle = ComboBoxStyle.DropDownList}
            Dim lblOncelik As New Label() With {.Text = "Öncelik:", .Location = New Point(220, 210)}
            cbxOncelik = New ComboBox() With {.Location = New Point(220, 230), .Size = New Size(180, 25), .DropDownStyle = ComboBoxStyle.DropDownList}
            Dim lblBitir As New Label() With {.Text = "Bitiş Tarihi:", .Location = New Point(20, 270)}
            dtpBitir = New DateTimePicker() With {.Location = New Point(20, 290), .Size = New Size(180, 25)}
            btnKaydet = New Button() With {.Text = "Kaydet", .Location = New Point(160, 350), .Size = New Size(100, 35)}
            btnIptal = New Button() With {.Text = "İptal", .Location = New Point(280, 350), .Size = New Size(100, 35)}
            
            Me.Controls.Add(lblBaslik)
            Me.Controls.Add(txtBasligi)
            Me.Controls.Add(lblAciklama)
            Me.Controls.Add(txtAciklama)
            Me.Controls.Add(lblDurum)
            Me.Controls.Add(cbxDurum)
            Me.Controls.Add(lblOncelik)
            Me.Controls.Add(cbxOncelik)
            Me.Controls.Add(lblBitir)
            Me.Controls.Add(dtpBitir)
            Me.Controls.Add(btnKaydet)
            Me.Controls.Add(btnIptal)
        End Sub
        
        Private Sub DoldurComboBoxlar()
            cbxDurum.Items.AddRange(New String() {"Yeni", "Devam Ediyor", "Tamamlandı", "İptal"})
            cbxDurum.SelectedIndex = 0
            cbxOncelik.Items.AddRange(New String() {"Düşük", "Orta", "Yüksek", "Acil"})
            cbxOncelik.SelectedIndex = 1
        End Sub
        
        Private Sub IsiBilgileriniYukle()
            Dim dt As DataTable = isService.IsDetay(isID)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                txtBasligi.Text = row("IsBasligi").ToString()
                txtAciklama.Text = row("IsAciklamasi").ToString()
                cbxDurum.SelectedItem = row("Durum").ToString()
                cbxOncelik.SelectedItem = row("Oncelik").ToString()
                If Not IsDBNull(row("BitisTarihi")) Then
                    dtpBitir.Value = CDate(row("BitisTarihi"))
                End If
            End If
        End Sub
        
        Private Sub btnKaydet_Click(sender As Object, e As EventArgs) Handles btnKaydet.Click
            If String.IsNullOrWhiteSpace(txtBasligi.Text) Then
                MessageBox.Show("Lütfen iş başlığı girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim basarili As Boolean
            If isGuncelleme Then
                basarili = isService.IsGuncelle(isID, txtBasligi.Text, txtAciklama.Text, cbxDurum.SelectedItem.ToString(), cbxOncelik.SelectedItem.ToString(), dtpBitir.Value)
            Else
                basarili = isService.IsEkle(txtBasligi.Text, txtAciklama.Text, kullaniciID, cbxOncelik.SelectedItem.ToString())
            End If
            If basarili Then
                MessageBox.Show(If(isGuncelleme, "İş başarılı şekilde güncellendi!", "İş başarılı şekilde eklendi!"), "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Else
                MessageBox.Show("Bir hata oluştu!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub
        
        Private Sub btnIptal_Click(sender As Object, e As EventArgs) Handles btnIptal.Click
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End Sub
    End Class
End Namespace