Imports System

Namespace projetakip
    Friend NotInheritable Class Program
        <STAThread()>
        Public Shared Sub Main()
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Dim loginForm As New LoginForm()
            If loginForm.ShowDialog() = DialogResult.OK Then
                Application.Run(New MainForm(loginForm.oturumuAcmisKullanici))
            End If
        End Sub
    End Class
End Namespace