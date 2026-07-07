Imports System.Data
Imports projetakip.Database
Imports projetakip.Models

Namespace Services
    Public Class KullaniciService
        Private db As New DatabaseConnection()
        
        Public Function GirisBilgisiKontrol(kullaniciAdi As String, sifre As String) As Kullanici
            Dim query As String = String.Format(
                "SELECT * FROM Kullanicilar WHERE KullaniciAdi = '{0}' AND Sifre = '{1}' AND Aktif = 1",
                kullaniciAdi, sifre)
            
            Dim dt As DataTable = db.ExecuteQuery(query)
            
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim row = dt.Rows(0)
                Return New Kullanici With {
                    .KullaniciID = CInt(row("KullaniciID")),
                    .KullaniciAdi = row("KullaniciAdi").ToString(),
                    .AdSoyad = row("AdSoyad").ToString(),
                    .Email = row("Email").ToString()
                }
            End If
            Return Nothing
        End Function
        
        Public Function KullaniciEkle(kullaniciAdi As String, sifre As String, adSoyad As String, email As String) As Boolean
            Dim query As String = String.Format(
                "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, AdSoyad, Email) VALUES ('{0}', '{1}', '{2}', '{3}')",
                kullaniciAdi, sifre, adSoyad, email)
            Return db.ExecuteNonQuery(query)
        End Function
        
        Public Function TumKullanicilar() As DataTable
            Return db.ExecuteQuery("SELECT KullaniciID, KullaniciAdi, AdSoyad, Email FROM Kullanicilar WHERE Aktif = 1")
        End Function
    End Class
End Namespace