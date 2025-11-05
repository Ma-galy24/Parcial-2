Imports MySql.Data.MySqlClient

Public Class RegistrarVentas
    Private listaVentas As New List(Of VentasItems)
    Private totalVenta As Decimal = 0
    Private connectionString As String = "server=localhost;user id=root;password=;database=bd-ventas"

    Private Sub RegistrarVentas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
        CargarProductos()
        LblTotal.Text = "Total: $0.00"
    End Sub

    Private Sub CargarClientes()
        Try
            Using con As New MySqlConnection(connectionString)
                Dim cmd As New MySqlCommand("SELECT Id, Nombre FROM clientes", con)
                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                CmbClientes.DataSource = dt
                CmbClientes.DisplayMember = "Nombre"
                CmbClientes.ValueMember = "Id"
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar clientes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub CargarProductos()
        Try
            Using con As New MySqlConnection(connectionString)
                Dim cmd As New MySqlCommand("SELECT Id, Nombre, Precio FROM productos", con)
                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                CmbProductos.DataSource = dt
                CmbProductos.DisplayMember = "Nombre"
                CmbProductos.ValueMember = "Id"
            End Using
        Catch ex As Exception
            MessageBox.Show("Error al cargar productos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnAgregarProducto_Click(sender As Object, e As EventArgs) Handles BtnAgregarProducto.Click
        If TxtCant.Text = "" Or Not IsNumeric(TxtCant.Text) Then
            MessageBox.Show("Ingrese una cantidad válida.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If CmbProductos.SelectedItem Is Nothing Then
            MessageBox.Show("Seleccione un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim producto As DataRowView = CType(CmbProductos.SelectedItem, DataRowView)
        Dim idProd As Integer = CInt(producto("Id"))
        Dim nombreProd As String = producto("Nombre").ToString()
        Dim precio As Decimal = CDec(producto("Precio"))
        Dim cantidad As Integer = CInt(TxtCant.Text)
        Dim precioTotal As Decimal = precio * cantidad

        listaVentas.Add(New VentasItems With {
            .IdProducto = idProd,
            .Cantidad = cantidad,
            .PrecioUnitario = precio,
            .PrecioTotal = precioTotal
        })

        totalVenta += precioTotal
        LblTotal.Text = "Total: $" & totalVenta.ToString("0.00")
        RefrescarGrilla()
    End Sub

    Private Sub BtnRegistrar_Click(sender As Object, e As EventArgs) Handles BtnRegistrar.Click
        If listaVentas.Count = 0 Then
            MessageBox.Show("Debe agregar al menos un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim v As New Ventas With {
                .IdCliente = CInt(CmbClientes.SelectedValue),
                .Fecha = Date.Now,
                .Total = totalVenta
            }

            v.Registrar(listaVentas)

            MessageBox.Show("Venta registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

            listaVentas.Clear()
            DgvVentasItems.DataSource = Nothing
            totalVenta = 0
            LblTotal.Text = "Total: $0.00"
            TxtCant.Clear()
        Catch ex As Exception
            MessageBox.Show("Error al registrar la venta: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub RefrescarGrilla()
        DgvVentasItems.DataSource = Nothing
        DgvVentasItems.DataSource = listaVentas
        DgvVentasItems.Columns("IdVenta").HeaderText = "ID Venta"
        DgvVentasItems.Columns("IdProducto").HeaderText = "ID Producto"
        DgvVentasItems.Columns("Cantidad").HeaderText = "Cantidad"
        DgvVentasItems.Columns("PrecioUnitario").HeaderText = "Precio Unitario"
        DgvVentasItems.Columns("PrecioTotal").HeaderText = "Subtotal"
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Form1.Show()
        Me.Hide()
    End Sub
End Class
