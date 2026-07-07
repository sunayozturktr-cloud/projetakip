Module Program
    <STAThread()>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        
        Dim loginForm As New LoginForm()
        
        If loginForm.ShowDialog() = DialogResult.OK Then
            Application.Run(New MainForm(loginForm.oturumuAcmisKullanici))
        End If
    End Sub
End Module