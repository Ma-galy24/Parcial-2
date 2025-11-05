Public Class BuscarProductos

    Private Sub BuscarProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarProductos()
    End Sub
    Private Sub CargarProductos()
        Dim pro As New Producto()
        DgvProductos.DataSource = pro.ObtenerTodos()
    End Sub
    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        Dim texto As String = TxtBuscar.Text.Trim()
        Dim pro As New Producto()
        DgvProductos.DataSource = pro.BuscarProductos(texto)
    End Sub
    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub

End Class