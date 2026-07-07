# İş Takibi Uygulaması (ProjeTakip)

VB.NET ve Windows Forms ile geliştirilmiş tam özellikli iş takibi uygulaması.

## 🎯 Özellikler

- ✅ Kullanıcı Giriş Sistemi (Login)
- ✅ İş Oluşturma, Düzenleme, Silme (CRUD)
- ✅ İş Durumu Takibi (Yeni, Devam Ediyor, Tamamlandı, İptal)
- ✅ İş Önceliklendirme (Düşük, Orta, Yüksek, Acil)
- ✅ Tarih Takibi (Başlama, Bitiş Tarihleri)
- ✅ Raporlama ve İstatistikler
- ✅ SQL Server Veritabanı Desteği

## 🔧 Teknolojiler

- **Dil**: VB.NET
- **UI Framework**: Windows Forms
- **Veritabanı**: SQL Server
- **Bağlantı**: SqlClient

## 📋 Kurulum

### 1. SQL Server Veritabanı Oluştur

`Database/DatabaseScript.sql` dosyasını SQL Server Management Studio'da çalıştırın.

### 2. Visual Studio Projesi

- Yeni bir Windows Forms App (.NET Framework) projesi oluşturun
- Tüm dosyaları ilgili klasörlere kopyalayın
- Projeyi derleyin

### 3. Bağlantı String'i Güncelle

`Database/DatabaseConnection.vb` dosyasında SQL Server adresini güncelleyin.

### 4. Uygulamayı Çalıştır

F5 tuşuna basın veya Debug > Start Debugging seçeneğini kullanın.

## 👤 Test Girişi

- **Kullanıcı Adı**: admin
- **Şifre**: 123456

## 📁 Proje Yapısı

```
projetakip/
├── Database/
│   ├── DatabaseScript.sql
│   └── DatabaseConnection.vb
├── Models/
│   ├── Kullanici.vb
│   └── Is.vb
├── Services/
│   ├── KullaniciService.vb
│   └── IsService.vb
├── Forms/
│   ├── LoginForm.vb
│   ├── MainForm.vb
│   ├── IsEkleGuncelleForm.vb
│   └── RaporlarForm.vb
├── Program.vb
└── README.md
```

## 🎨 Ana Özellikler

### Giriş Ekranı
- Kullanıcı kimlik doğrulaması
- Güvenli oturum açma

### İş Yönetimi
- İş ekleme
- İş düzenleme
- İş silme
- İş durumu ve öncelik takibi

### Raporlama
- İş durumuna göre istatistikler
- Grafik gösterim

## 🔒 Güvenlik

- Kullanıcı kimlik doğrulaması
- Şifre koruması
- SQL Injection koruması

## 📞 Destek

Sorularınız için lütfen GitHub Issues'u kullanın.
