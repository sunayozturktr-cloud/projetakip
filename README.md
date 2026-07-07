# İş Takibi Uygulaması (ProjeTakip)

VB.NET ve Windows Forms ile geliştirilmiş tam özellikli görev/iş takibi uygulaması.

## 🎯 Özellikler

- ✅ Kullanıcı Giriş Sistemi (Login)
- ✅ Görev Oluşturma, Düzenleme, Silme (CRUD)
- ✅ Görev Durumu Takibi (Yeni, Devam Ediyor, Tamamlandı, İptal)
- ✅ Görev Önceliklendirme (Düşük, Orta, Yüksek, Acil)
- ✅ Tarih Takibi (Başlama, Bitiş Tarihleri)
- ✅ Raporlama ve İstatistikler
- ✅ SQL Server Veritabanı Desteği

## 🔧 Teknolojiler

- **Dil**: VB.NET
- **UI Framework**: Windows Forms
- **Veritabanı**: SQL Server
- **Bağlantı**: SqlClient
- **Framework**: .NET 6.0 (Windows Desktop)

## 📋 Kurulum

### 1. SQL Server Veritabanı Oluştur

`Database/DatabaseScript.sql` dosyasını SQL Server Management Studio'da çalıştırın:

```sql
-- DatabaseScript.sql dosyasını açıp çalıştırın
```

### 2. Visual Studio Projesi

- Visual Studio 2026'de `projetakip.sln` dosyasını aç
- Proje otomatik olarak yüklenecek
- **Ctrl + Shift + B** ile derle

### 3. Bağlantı String'i Güncelle (İsteğe Bağlı)

`projetakip/Database/DatabaseConnection.vb` dosyasında SQL Server adresini güncelleyin:

```vb
Private connectionString As String = "Server=DESKTOP-F6B9QS1;Database=IsTakibiDB;Integrated Security=True;"
```

### 4. Uygulamayı Çalıştır

**F5** tuşuna bas veya **Debug → Start Debugging** seç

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
│   └── Gorev.vb
├── Services/
│   ├── KullaniciService.vb
│   └── GorevService.vb
├── Forms/
│   ├── LoginForm.vb
│   ├── MainForm.vb
│   ├── GorevEkleGuncelleForm.vb
│   └── RaporlarForm.vb
├── Program.vb
├── App.config
└── projetakip.vbproj
```

## 🎨 Ana Ekranlar

### Giriş Ekranı
- Kullanıcı kimlik doğrulaması
- Güvenli oturum açma

### Ana Ekran
- Tüm görevlerin listesi
- Görev ekleme, düzenleme, silme işlemleri
- Raporlar bölümüne geçiş

### Görev Ekle/Güncelle Ekranı
- Görev başlığı ve açıklaması
- Durum ve öncelik seçimi
- Bitiş tarihi belirleme

### Raporlar Ekranı
- Görev durumuna göre istatistikler
- Özet rapor gösterimi

## 🔒 Güvenlik Özellikleri

- Kullanıcı kimlik doğrulaması
- Şifre koruması
- Veritabanı parametreleştirilmiş sorguları (SQL Injection koruması)

## 📝 Kullanım Talimatları

1. **Giriş Yap**: Admin kullanıcısı ile oturum açın
2. **Görev Ekle**: "Görev Ekle" butonuna tıklayarak yeni görev ekleyin
3. **Görevi Düzenle**: Listeden görevi seçip "Düzenle" butonuna tıklayın
4. **Görevi Sil**: Listeden görevi seçip "Sil" butonuna tıklayın
5. **Raporları Görüntüle**: "Raporlar" butonuna tıklayarak istatistikleri görüntüleyin

## 📊 Veri Tabanı Tabloları

### Kullanicilar
- KullaniciID (PK)
- KullaniciAdi
- Sifre
- AdSoyad
- Email
- OlusturmaTarihi
- Aktif

### Gorevler
- GorevID (PK)
- GorevBasligi
- GorevAciklamasi
- KullaniciID (FK)
- Durum
- Oncelik
- BaslamaTarihi
- BitisTarihi
- TamamlanmaTarihi
- OlusturmaTarihi
- GuncellenmeTarihi

## 🚀 Gelecek Geliştirmeler

- [ ] Geliştirilmiş grafik gösterim
- [ ] PDF rapor dışa aktarma
- [ ] E-mail notifikasyonları
- [ ] Çoklu dil desteği
- [ ] Tema desteği
- [ ] Görev kategorileri
- [ ] Görev etiketleri

## 👨‍💻 Geliştirici

Sunay Özturk

## 📄 Lisans

MIT License

## 📧 İletişim

Sorularınız için lütfen GitHub issues bölümünü kullanın.
