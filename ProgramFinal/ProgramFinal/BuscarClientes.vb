Public Class BuscarClientes
    Private cli As New Cliente
    Private Sub BuscarClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
    End Sub
    Private Sub CargarClientes()
        DgvClientes.DataSource = cli.ObtenerTodos()
    End Sub
    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        Dim texto As String = TxtBuscar.Text.Trim()
        DgvClientes.DataSource = cli.BuscarClientes(texto)
    End Sub
    Private Sub BtnActualizar_Click(sender As Object, e As EventArgs) Handles BtnActualizar.Click
        Try
            TxtBuscar.Clear()
            DgvClientes.DataSource = cli.Actualizar()
            MessageBox.Show("Lista de clientes actualizada correctamente.", "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error al actualizar la lista: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class