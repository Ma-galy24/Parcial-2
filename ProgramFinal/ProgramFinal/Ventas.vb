Imports MySql.Data.MySqlClient

Public Class Ventas
    Public Property NombreCliente As String
    Public Property Fecha As Date
    Public Property Total As Decimal

    Private connectionString As String = "server=localhost;user id=root;password=;database=bd-ventas"

    Public Sub Registrar(listaItems As List(Of VentasItems))
        Using con As New MySqlConnection(connectionString)
            con.Open()
            Dim trans As MySqlTransaction = con.BeginTransaction()

            Try
                Dim queryVenta As String =
                    "INSERT INTO ventas (Cliente, Fecha, Total) " &
                    "VALUES (@Cliente, @Fecha, @Total); SELECT LAST_INSERT_ID();"

                Dim cmdVenta As New MySqlCommand(queryVenta, con, trans)
                cmdVenta.Parameters.AddWithValue("@Cliente", NombreCliente)
                cmdVenta.Parameters.AddWithValue("@Fecha", Fecha)
                cmdVenta.Parameters.AddWithValue("@Total", Total)

                Dim idVenta As Integer = Convert.ToInt32(cmdVenta.ExecuteScalar())

                For Each item As VentasItems In listaItems
                    Dim queryDetalle As String =
                        "INSERT INTO ventasitems (Producto, Cantidad, PrecioUnitario, PrecioTotal) " &
                        "VALUES (@Producto, @Cantidad, @PrecioUnitario, @PrecioTotal)"

                    Dim cmdDet As New MySqlCommand(queryDetalle, con, trans)
                    cmdDet.Parameters.AddWithValue("@Producto", item.NombreProducto)
                    cmdDet.Parameters.AddWithValue("@Cantidad", item.Cantidad)
                    cmdDet.Parameters.AddWithValue("@PrecioUnitario", item.PrecioUnitario)
                    cmdDet.Parameters.AddWithValue("@PrecioTotal", item.PrecioTotal)
                    cmdDet.ExecuteNonQuery()
                Next

                trans.Commit()

            Catch ex As Exception
                trans.Rollback()
                Throw New Exception("Error al registrar la venta: " & ex.Message)
            End Try
        End Using
    End Sub

    Public Function ObtenerPorFechas(fechaInicio As Date, fechaFin As Date) As DataTable
        Dim dt As New DataTable()

        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                Dim query As String =
                "SELECT v.Id, c.Cliente AS NombreCliente, v.Fecha, v.Total " &
                "FROM ventas v " &
                "INNER JOIN clientes c ON v.Cliente = c.Id " &
                "WHERE v.Fecha BETWEEN @Inicio AND @Fin " &
                "ORDER BY v.Fecha ASC"

                Dim cmd As New MySqlCommand(query, con)
                cmd.Parameters.AddWithValue("@Inicio", fechaInicio)
                cmd.Parameters.AddWithValue("@Fin", fechaFin)

                Dim da As New MySqlDataAdapter(cmd)
                da.Fill(dt)
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al obtener ventas: " & ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return dt
    End Function

End Class

