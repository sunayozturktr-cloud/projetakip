-- Veritabanı Oluştur
CREATE DATABASE IsTakibiDB;
GO

USE IsTakibiDB;
GO

-- Kullanıcılar Tablosu
CREATE TABLE Kullanicilar (
    KullaniciID INT PRIMARY KEY IDENTITY(1,1),
    KullaniciAdi NVARCHAR(50) NOT NULL UNIQUE,
    Sifre NVARCHAR(100) NOT NULL,
    AdSoyad NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    OlusturmaTarihi DATETIME DEFAULT GETDATE(),
    Aktif BIT DEFAULT 1
);
GO

-- Görevler Tablosu
CREATE TABLE Gorevler (
    GorevID INT PRIMARY KEY IDENTITY(1,1),
    GorevBasligi NVARCHAR(200) NOT NULL,
    GorevAciklamasi NVARCHAR(MAX),
    KullaniciID INT NOT NULL,
    Durum NVARCHAR(50) DEFAULT 'Yeni',
    Oncelik NVARCHAR(50) DEFAULT 'Orta',
    BaslamaTarihi DATETIME,
    BitisTarihi DATETIME,
    TamamlanmaTarihi DATETIME,
    OlusturmaTarihi DATETIME DEFAULT GETDATE(),
    GuncellenmeTarihi DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(KullaniciID)
);
GO

-- Test Verisi
INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Email) 
VALUES ('admin', '123456', 'Administrator', 'admin@example.com');
GO