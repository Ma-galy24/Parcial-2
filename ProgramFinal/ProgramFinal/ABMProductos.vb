Imports MySql.Data.MySqlClient

Public Class ABMProductos
    Private prod As New Producto()

    Private idOriginalProducto As Integer

    Private Sub ABMProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarProductos()
    End Sub

    Private Sub CargarProductos()
        Try
            DgvProductos.DataSource = prod.ObtenerTodos()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al cargar los productos: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LimpiarCampos()
        TxtId.Clear()
        TxtNombre.Clear()
        TxtPrecio.Clear()
        TxtCategoria.Clear()
    End Sub

    Private Sub BtnAlta_Click(sender As Object, e As EventArgs) Handles BtnAlta.Click
        If String.IsNullOrWhiteSpace(TxtId.Text) OrElse
           String.IsNullOrWhiteSpace(TxtNombre.Text) OrElse
           String.IsNullOrWhiteSpace(TxtPrecio.Text) OrElse
           String.IsNullOrWhiteSpace(TxtCategoria.Text) Then

            MessageBox.Show("Complete todos los campos antes de agregar un producto.", "Atención",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim precio As Decimal
        If Not Decimal.TryParse(TxtPrecio.Text, precio) Then
            MessageBox.Show("El precio debe ser un número válido.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            Dim pro As New Producto(TxtId.Text, TxtNombre.Text, precio, TxtCategoria.Text)
            pro.Agregar()
            MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarProductos()
        Catch ex As Exception
            MessageBox.Show("Error al agregar producto: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnBaja_Click(sender As Object, e As EventArgs) Handles BtnBaja.Click
        If String.IsNullOrWhiteSpace(TxtId.Text) Then
            MessageBox.Show("Seleccione un producto para eliminar.", "Atención",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Está seguro de eliminar este producto?", "Confirmar",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            Try
                Dim pro As New Producto()
                pro.Id = CInt(TxtId.Text)
                pro.Eliminar()
                MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarProductos()
            Catch ex As Exception
                MessageBox.Show("Error al eliminar producto: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub BtnModificar_Click(sender As Object, e As EventArgs) Handles BtnModificar.Click
        If String.IsNullOrWhiteSpace(TxtId.Text) OrElse
           String.IsNullOrWhiteSpace(TxtNombre.Text) OrElse
           String.IsNullOrWhiteSpace(TxtPrecio.Text) OrElse
           String.IsNullOrWhiteSpace(TxtCategoria.Text) Then

            MessageBox.Show("Complete todos los campos antes de modificar el producto.", "Atención",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim precio As Decimal
        If Not Decimal.TryParse(TxtPrecio.Text, precio) Then
            MessageBox.Show("El precio debe ser un número válido.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            Dim pro As New Producto(CInt(TxtId.Text), TxtNombre.Text, precio, TxtCategoria.Text)
            pro.IdOriginal = idOriginalProducto
            pro.Modificar()
            MessageBox.Show("Producto modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarProductos()
        Catch ex As Exception
            MessageBox.Show("Error al modificar producto: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvProductos.CellClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = DgvProductos.Rows(e.RowIndex)

            TxtId.Text = fila.Cells("Id").Value.ToString()
            TxtNombre.Text = fila.Cells("Producto").Value.ToString()
            TxtPrecio.Text = fila.Cells("Precio").Value.ToString()
            TxtCategoria.Text = fila.Cells("Categoria").Value.ToString()
            idOriginalProducto = CInt(fila.Cells("Id").Value)
        End If
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class