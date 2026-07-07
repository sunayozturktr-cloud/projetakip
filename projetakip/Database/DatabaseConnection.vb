Imports System.Data.SqlClient

Namespace Database
    Public Class DatabaseConnection
        Private connectionString As String = "Server=DESKTOP-F6B9QS1;Database=IsTakibiDB;Integrated Security=True;"
        
        Public Function GetConnection() As SqlConnection
            Return New SqlConnection(connectionString)
        End Function
        
        Public Function ExecuteQuery(query As String) As DataTable
            Try
                Using conn As SqlConnection = GetConnection()
                    conn.Open()
                    Dim adapter As New SqlDataAdapter(query, conn)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    Return dt
                End Using
            Catch ex As Exception
                MessageBox.Show("Veritabanı Hatası: " & ex.Message)
                Return Nothing
            End Try
        End Function
        
        Public Function ExecuteNonQuery(query As String) As Boolean
            Try
                Using conn As SqlConnection = GetConnection()
                    conn.Open()
                    Dim cmd As New SqlCommand(query, conn)
                    cmd.ExecuteNonQuery()
                    Return True
                End Using
            Catch ex As Exception
                MessageBox.Show("Hata: " & ex.Message)
                Return False
            End Try
        End Function
        
        Public Function ExecuteScalar(query As String) As Object
            Try
                Using conn As SqlConnection = GetConnection()
                    conn.Open()
                    Dim cmd As New SqlCommand(query, conn)
                    Return cmd.ExecuteScalar()
                End Using
            Catch ex As Exception
                MessageBox.Show("Hata: " & ex.Message)
                Return Nothing
            End Try
        End Function
    End Class
End Namespace