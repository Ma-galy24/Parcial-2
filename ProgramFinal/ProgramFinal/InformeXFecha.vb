Public Class InformeXFecha
    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        Dim ventas As New Ventas()

        Dim tabla As DataTable = ventas.ObtenerPorFechas(DtpInicio.Value.Date, DtpFin.Value.Date)

        DgvVentas.DataSource = tabla
    End Sub
    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Form1.Show()
        Me.Hide()
    End Sub
End Class