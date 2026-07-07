Imports System.Data
Imports projetakip.Database

Namespace Services
    Public Class IsService
        Private db As New DatabaseConnection()
        
        Public Function IsEkle(basligi As String, aciklamasi As String, kullaniciID As Integer, oncelik As String) As Boolean
            Dim query As String = String.Format(
                "INSERT INTO Isler (IsBasligi, IsAciklamasi, KullaniciID, Oncelik, BaslamaTarihi) VALUES ('{0}', '{1}', {2}, '{3}', GETDATE())",
                basligi, aciklamasi, kullaniciID, oncelik)
            Return db.ExecuteNonQuery(query)
        End Function
        
        Public Function IsGuncelle(isID As Integer, basligi As String, aciklamasi As String, durum As String, oncelik As String, bitisTarihi As DateTime?) As Boolean
            Dim bitisTarihiStr As String = If(bitisTarihi.HasValue, "'" & bitisTarihi.Value.ToString("yyyy-MM-dd") & "'", "NULL")
            Dim query As String = String.Format(
                "UPDATE Isler SET IsBasligi = '{0}', IsAciklamasi = '{1}', Durum = '{2}', Oncelik = '{3}', BitisTarihi = {4}, GuncellenmeTarihi = GETDATE() WHERE IsID = {5}",
                basligi, aciklamasi, durum, oncelik, bitisTarihiStr, isID)
            Return db.ExecuteNonQuery(query)
        End Function
        
        Public Function IsSil(isID As Integer) As Boolean
            Dim query As String = String.Format("DELETE FROM Isler WHERE IsID = {0}", isID)
            Return db.ExecuteNonQuery(query)
        End Function
        
        Public Function KullaniciIsleri(kullaniciID As Integer) As DataTable
            Dim query As String = String.Format(
                "SELECT IsID, IsBasligi, Durum, Oncelik, BaslamaTarihi, BitisTarihi FROM Isler WHERE KullaniciID = {0} ORDER BY OlusturmaTarihi DESC",
                kullaniciID)
            Return db.ExecuteQuery(query)
        End Function
        
        Public Function TumIsler() As DataTable
            Dim query As String = "SELECT i.IsID, i.IsBasligi, i.Durum, i.Oncelik, i.BaslamaTarihi, i.BitisTarihi, k.AdSoyad FROM Isler i INNER JOIN Kullanicilar k ON i.KullaniciID = k.KullaniciID ORDER BY i.OlusturmaTarihi DESC"
            Return db.ExecuteQuery(query)
        End Function
        
        Public Function IsDetay(isID As Integer) As DataTable
            Dim query As String = String.Format(
                "SELECT * FROM Isler WHERE IsID = {0}", isID)
            Return db.ExecuteQuery(query)
        End Function
        
        Public Function IsGrafigiVerileri() As DataTable
            Dim query As String = "SELECT Durum, COUNT(*) as Sayı FROM Isler GROUP BY Durum"
            Return db.ExecuteQuery(query)
        End Function
    End Class
End Namespace