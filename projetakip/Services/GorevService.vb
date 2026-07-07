Imports System.Data
Imports projetakip.Database

Namespace Services
    Public Class GorevService
        Private db As New DatabaseConnection()
        
        Public Function GorevEkle(basligi As String, aciklamasi As String, kullaniciID As Integer, oncelik As String) As Boolean
            Dim query As String = String.Format(
                "INSERT INTO Gorevler (GorevBasligi, GorevAciklamasi, KullaniciID, Oncelik, BaslamaTarihi) VALUES ('{0}', '{1}', {2}, '{3}', GETDATE())",
                basligi, aciklamasi, kullaniciID, oncelik)
            Return db.ExecuteNonQuery(query)
        End Function
        
        Public Function GorevGuncelle(gorevID As Integer, basligi As String, aciklamasi As String, durum As String, oncelik As String, bitisTarihi As DateTime?) As Boolean
            Dim bitisTarihiStr As String = If(bitisTarihi.HasValue, "'" & bitisTarihi.Value.ToString("yyyy-MM-dd") & "'", "NULL")
            Dim query As String = String.Format(
                "UPDATE Gorevler SET GorevBasligi = '{0}', GorevAciklamasi = '{1}', Durum = '{2}', Oncelik = '{3}', BitisTarihi = {4}, GuncellenmeTarihi = GETDATE() WHERE GorevID = {5}",
                basligi, aciklamasi, durum, oncelik, bitisTarihiStr, gorevID)
            Return db.ExecuteNonQuery(query)
        End Function
        
        Public Function GorevSil(gorevID As Integer) As Boolean
            Dim query As String = String.Format("DELETE FROM Gorevler WHERE GorevID = {0}", gorevID)
            Return db.ExecuteNonQuery(query)
        End Function
        
        Public Function KullaniciGorevleri(kullaniciID As Integer) As DataTable
            Dim query As String = String.Format(
                "SELECT GorevID, GorevBasligi, Durum, Oncelik, BaslamaTarihi, BitisTarihi FROM Gorevler WHERE KullaniciID = {0} ORDER BY OlusturmaTarihi DESC",
                kullaniciID)
            Return db.ExecuteQuery(query)
        End Function
        
        Public Function TumGorevler() As DataTable
            Dim query As String = "SELECT g.GorevID, g.GorevBasligi, g.Durum, g.Oncelik, g.BaslamaTarihi, g.BitisTarihi, k.AdSoyad FROM Gorevler g INNER JOIN Kullanicilar k ON g.KullaniciID = k.KullaniciID ORDER BY g.OlusturmaTarihi DESC"
            Return db.ExecuteQuery(query)
        End Function
        
        Public Function GorevDetay(gorevID As Integer) As DataTable
            Dim query As String = String.Format(
                "SELECT * FROM Gorevler WHERE GorevID = {0}", gorevID)
            Return db.ExecuteQuery(query)
        End Function
        
        Public Function GorevGrafigiVerileri() As DataTable
            Dim query As String = "SELECT Durum, COUNT(*) as Sayı FROM Gorevler GROUP BY Durum"
            Return db.ExecuteQuery(query)
        End Function
    End Class
End Namespace