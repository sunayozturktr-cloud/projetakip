Imports System.Data
Imports projetakip.Services

Namespace Forms
    Public Class RaporlarForm
        Private gorevService As New GorevService()
        
        Private Sub RaporlarForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Me.Text = "Raporlar"
            Me.StartPosition = FormStartPosition.CenterParent
            Me.Size = New System.Drawing.Size(800, 600)
            GoruntuleRaporlar()
        End Sub
        
        Private Sub GoruntuleRaporlar()
            Dim dt As DataTable = gorevService.GorevGrafigiVerileri()
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim mesaj As String = "Görev Durumu Raporu:" & vbCrLf & vbCrLf
                For Each row As DataRow In dt.Rows
                    mesaj &= row("Durum").ToString() & ": " & row("Sayı").ToString() & vbCrLf
                Next
                MessageBox.Show(mesaj, "Rapor", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Henüz görev kaydı yok.", "Rapor", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Sub
    End Class
End Namespace