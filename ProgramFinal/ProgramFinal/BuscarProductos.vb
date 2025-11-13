Public Class BuscarProductos
    Private pro As New Producto()
    Private Sub BuscarProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarProductos()
    End Sub
    Private Sub CargarProductos()
        DgvProductos.DataSource = pro.ObtenerTodos()
    End Sub
    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        Dim texto As String = TxtBuscar.Text.Trim()
        DgvProductos.DataSource = pro.BuscarProductos(texto)
    End Sub
    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        Try
            TxtBuscar.Clear()
            DgvProductos.DataSource = pro.Actualizar()
            MessageBox.Show("Lista de productos actualizada correctamente.", "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error al actualizar la lista: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class