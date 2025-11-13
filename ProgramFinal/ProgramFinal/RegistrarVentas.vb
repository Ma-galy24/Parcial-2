Imports MySql.Data.MySqlClient

Public Class RegistrarVentas
    Private listaVentas As New List(Of VentasItems)
    Private totalVenta As Decimal = 0D
    Private connectionString As String = "server=localhost;user id=root;password=;database=bd-ventas"

    Private Sub RegistrarVentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ActualizarTotal()
    End Sub

    Private Function ObtenerDatosCliente(nombreCliente As String) As Integer
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim cmd As New MySqlCommand("SELECT id, cliente FROM clientes WHERE Cliente = @nombre", con)
                cmd.Parameters.AddWithValue("@nombre", nombreCliente)
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    Return Convert.ToInt32(result)
                Else
                    MessageBox.Show("Cliente no encontrado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return -1
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al buscar cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return -1
        End Try
    End Function

    Private Function ObtenerDatosProducto(nombreProducto As String) As DataRow
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim cmd As New MySqlCommand("SELECT Id, Producto, Precio FROM productos WHERE Producto = @nombre", con)
                cmd.Parameters.AddWithValue("@nombre", nombreProducto)
                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)
                If dt.Rows.Count > 0 Then
                    Return dt.Rows(0)
                Else
                    MessageBox.Show("Producto no encontrado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return Nothing
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al buscar producto: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Private Sub BtnAgregarProducto_Click(sender As Object, e As EventArgs) Handles BtnAgregarProducto.Click
        If TxtProducto.Text.Trim() = "" Then
            MessageBox.Show("Ingrese el nombre del producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If TxtCant.Text = "" Or Not IsNumeric(TxtCant.Text) Then
            MessageBox.Show("Ingrese una cantidad válida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim productoDatos As DataRow = ObtenerDatosProducto(TxtProducto.Text.Trim())
        If productoDatos Is Nothing Then Exit Sub

        Dim nombre As String = productoDatos("Producto").ToString()
        Dim precio As Decimal = CDec(productoDatos("Precio"))
        Dim cantidad As Integer = CInt(TxtCant.Text)
        Dim precioTotal As Decimal = precio * cantidad

        listaVentas.Add(New VentasItems With {
            .NombreProducto = nombre,
            .Cantidad = cantidad,
            .PrecioUnitario = precio,
            .PrecioTotal = precioTotal
        })

        totalVenta += precioTotal

        DgvVentasItems.DataSource = Nothing
        DgvVentasItems.DataSource = listaVentas

        TxtProducto.Clear()
        TxtCant.Clear()
        ActualizarTotal()
    End Sub

    Private Sub ActualizarTotal()
        LblTotal.Text = "TOTAL: $" & totalVenta.ToString("N2")
    End Sub

    Private Sub BtnRegistrar_Click(sender As Object, e As EventArgs) Handles BtnRegistrar.Click
        If listaVentas.Count = 0 Then
            MessageBox.Show("Debe agregar al menos un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If TxtCliente.Text.Trim() = "" Then
            MessageBox.Show("Ingrese el nombre del cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim nombreCliente As String = ObtenerDatosCliente(TxtCliente.Text.Trim())
        If String.IsNullOrEmpty(nombreCliente) Then Exit Sub


        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Using trans As MySqlTransaction = con.BeginTransaction()
                    Try
                        Dim cmdVenta As New MySqlCommand("
                            INSERT INTO ventas (Cliente, Fecha, Total)
                            VALUES (@cliente, @fecha, @total);", con, trans)

                        cmdVenta.Parameters.AddWithValue("@cliente", nombreCliente)
                        cmdVenta.Parameters.AddWithValue("@fecha", Date.Now)
                        cmdVenta.Parameters.AddWithValue("@total", totalVenta)
                        cmdVenta.ExecuteNonQuery()

                        Dim cmdId As New MySqlCommand("SELECT LAST_INSERT_ID()", con, trans)
                        Dim idVentaGenerado As Integer = Convert.ToInt32(cmdId.ExecuteScalar())

                        For Each item In listaVentas
                            Dim cmdItem As New MySqlCommand("
                                INSERT INTO ventasitems (Producto, PrecioUnitario, Cantidad, PrecioTotal)
                                VALUES (@producto, @preciounitario, @cantidad, @preciototal);", con, trans)

                            cmdItem.Parameters.AddWithValue("@idventa", idVentaGenerado)
                            cmdItem.Parameters.AddWithValue("@producto", item.NombreProducto)
                            cmdItem.Parameters.AddWithValue("@preciounitario", item.PrecioUnitario)
                            cmdItem.Parameters.AddWithValue("@cantidad", item.Cantidad)
                            cmdItem.Parameters.AddWithValue("@preciototal", item.PrecioTotal)
                            cmdItem.ExecuteNonQuery()
                        Next

                        trans.Commit()
                        MessageBox.Show("Venta registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        listaVentas.Clear()
                        DgvVentasItems.DataSource = Nothing
                        totalVenta = 0
                        TxtCliente.Clear()
                        TxtProducto.Clear()
                        TxtCant.Clear()
                        ActualizarTotal()

                    Catch ex As Exception
                        trans.Rollback()
                        MessageBox.Show("Error al registrar la venta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error general: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Form1.Show()
        Me.Hide()
    End Sub
End Class

