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
        InitializeComponent()
        Me.kullaniciID = kulID
        Me.isID = iID
        Me.parentForm = parent
        Me.isGuncelleme = (iID > 0)
    End Sub
    
    Private Sub IsEkleGuncelleForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = If(isGuncelleme, "İş Güncelle", "İş Ekle")
        Me.StartPosition = FormStartPosition.CenterParent
        DoldurComboBoxlar()
        If isGuncelleme Then
            IsiBilgileriniYukle()
        End If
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
    
    Private Sub InitializeComponent()
        Dim lblBaslik As New Label()
        Dim lblAciklama As New Label()
        Dim lblDurum As New Label()
        Dim lblOncelik As New Label()
        Dim lblBitirme As New Label()
        Me.txtBasligi = New TextBox()
        Me.txtAciklama = New TextBox()
        Me.cbxDurum = New ComboBox()
        Me.cbxOncelik = New ComboBox()
        Me.dtpBitir = New DateTimePicker()
        Me.btnKaydet = New Button()
        Me.btnIptal = New Button()
        Me.SuspendLayout()
        lblBaslik.AutoSize = True
        lblBaslik.Location = New System.Drawing.Point(20, 20)
        lblBaslik.Name = "lblBaslik"
        lblBaslik.Text = "İş Başlığı:"
        Me.txtBasligi.Location = New System.Drawing.Point(20, 36)
        Me.txtBasligi.Name = "txtBasligi"
        Me.txtBasligi.Size = New System.Drawing.Size(340, 20)
        Me.txtBasligi.TabIndex = 1
        lblAciklama.AutoSize = True
        lblAciklama.Location = New System.Drawing.Point(20, 65)
        lblAciklama.Name = "lblAciklama"
        lblAciklama.Text = "Açıklama:"
        Me.txtAciklama.Location = New System.Drawing.Point(20, 81)
        Me.txtAciklama.Multiline = True
        Me.txtAciklama.Name = "txtAciklama"
        Me.txtAciklama.Size = New System.Drawing.Size(340, 100)
        Me.txtAciklama.TabIndex = 3
        lblDurum.AutoSize = True
        lblDurum.Location = New System.Drawing.Point(20, 190)
        lblDurum.Name = "lblDurum"
        lblDurum.Text = "Durum:"
        Me.cbxDurum.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cbxDurum.Location = New System.Drawing.Point(20, 206)
        Me.cbxDurum.Name = "cbxDurum"
        Me.cbxDurum.Size = New System.Drawing.Size(160, 21)
        Me.cbxDurum.TabIndex = 5
        lblOncelik.AutoSize = True
        lblOncelik.Location = New System.Drawing.Point(200, 190)
        lblOncelik.Name = "lblOncelik"
        lblOncelik.Text = "Öncelik:"
        Me.cbxOncelik.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cbxOncelik.Location = New System.Drawing.Point(200, 206)
        Me.cbxOncelik.Name = "cbxOncelik"
        Me.cbxOncelik.Size = New System.Drawing.Size(160, 21)
        Me.cbxOncelik.TabIndex = 7
        lblBitirme.AutoSize = True
        lblBitirme.Location = New System.Drawing.Point(20, 240)
        lblBitirme.Name = "lblBitirme"
        lblBitirme.Text = "Bitiş Tarihi:"
        Me.dtpBitir.Location = New System.Drawing.Point(20, 256)
        Me.dtpBitir.Name = "dtpBitir"
        Me.dtpBitir.Size = New System.Drawing.Size(200, 20)
        Me.dtpBitir.TabIndex = 9
        Me.btnKaydet.Location = New System.Drawing.Point(160, 300)
        Me.btnKaydet.Name = "btnKaydet"
        Me.btnKaydet.Size = New System.Drawing.Size(100, 30)
        Me.btnKaydet.Text = "Kaydet"
        Me.btnKaydet.UseVisualStyleBackColor = True
        Me.btnIptal.Location = New System.Drawing.Point(260, 300)
        Me.btnIptal.Name = "btnIptal"
        Me.btnIptal.Size = New System.Drawing.Size(100, 30)
        Me.btnIptal.Text = "İptal"
        Me.btnIptal.UseVisualStyleBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(380, 350)
        Me.Controls.Add(Me.btnIptal)
        Me.Controls.Add(Me.btnKaydet)
        Me.Controls.Add(Me.dtpBitir)
        Me.Controls.Add(lblBitirme)
        Me.Controls.Add(Me.cbxOncelik)
        Me.Controls.Add(lblOncelik)
        Me.Controls.Add(Me.cbxDurum)
        Me.Controls.Add(lblDurum)
        Me.Controls.Add(Me.txtAciklama)
        Me.Controls.Add(lblAciklama)
        Me.Controls.Add(Me.txtBasligi)
        Me.Controls.Add(lblBaslik)
        Me.Name = "IsEkleGuncelleForm"
        Me.Text = "İş Ekle / Güncelle"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub
End Class