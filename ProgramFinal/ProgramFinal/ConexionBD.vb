Imports System.Configuration
Imports MySql.Data.MySqlClient

Public Class ConexionBD
    Private ReadOnly ConnectionString As String

    Public Sub New()
        Try
            ConnectionString = ConfigurationManager.ConnectionStrings("ConexVentas").ConnectionString
        Catch ex As Exception
            MessageBox.Show("Error al leer la configuración: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnectionString)
    End Function
End Class
