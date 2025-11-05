Public Class BuscarClientes
    Private Sub BuscarClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
    End Sub
    Private Sub CargarClientes()
        Dim cli As New Cliente()
        DgvClientes.DataSource = cli.ObtenerTodos()
    End Sub
    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        Dim texto As String = TxtBuscar.Text.Trim()
        Dim cli As New Cliente()
        DgvClientes.DataSource = cli.BuscarClientes(texto)
    End Sub
    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class