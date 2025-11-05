Imports MySql.Data.MySqlClient

Public Class Ventas
    Public Property IdVenta As Integer
    Public Property IdCliente As Integer
    Public Property Fecha As Date
    Public Property Total As Decimal

    Private connectionString As String = "server=localhost;user id=root;password=;database=bd-ventas"

    Public Sub Registrar(listaItems As List(Of VentasItems))
        Using con As New MySqlConnection(connectionString)
            con.Open()
            Dim trans As MySqlTransaction = con.BeginTransaction()

            Try
                Dim cmdVenta As New MySqlCommand("INSERT INTO ventas (Id_Cliente, Fecha, Total) VALUES (@idCliente, @fecha, @total); SELECT LAST_INSERT_ID();", con, trans)
                cmdVenta.Parameters.AddWithValue("@idCliente", IdCliente)
                cmdVenta.Parameters.AddWithValue("@fecha", Fecha)
                cmdVenta.Parameters.AddWithValue("@total", Total)

                Dim idVenta As Integer = Convert.ToInt32(cmdVenta.ExecuteScalar())

                For Each item As VentasItems In listaItems
                    Dim cmdDet As New MySqlCommand("INSERT INTO ventasitems (IDVenta, IDProducto, Cantidad, PrecioUnitario, PrecioTotal) VALUES (@idVenta, @idProducto, @cantidad, @precioUnitario, @precioTotal)", con, trans)
                    cmdDet.Parameters.AddWithValue("@idVenta", idVenta)
                    cmdDet.Parameters.AddWithValue("@idProducto", item.IdProducto)
                    cmdDet.Parameters.AddWithValue("@cantidad", item.Cantidad)
                    cmdDet.Parameters.AddWithValue("@precioUnitario", item.PrecioUnitario)
                    cmdDet.Parameters.AddWithValue("@precioTotal", item.PrecioTotal)
                    cmdDet.ExecuteNonQuery()
                Next

                trans.Commit()
            Catch ex As Exception
                trans.Rollback()
                Throw New Exception("Error al registrar venta: " & ex.Message)
            End Try
        End Using
    End Sub
End Class
