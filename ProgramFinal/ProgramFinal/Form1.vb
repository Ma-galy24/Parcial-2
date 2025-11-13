Public Class Form1
    Private Sub BtnABM_Click(sender As Object, e As EventArgs) Handles BtnABM.Click
        Dim opcion As DialogResult = MessageBox.Show("¿Desea administrar CLIENTES? (Si = Clientes / No = Productos)",
                                                    "Seleccionar ABM",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question)
        If opcion = DialogResult.Yes Then
            Dim cli As New ABMClientes()
            cli.ShowDialog()
        ElseIf opcion = DialogResult.No Then
            Dim pro As New ABMProductos()
            pro.ShowDialog()
        End If
    End Sub
    Private Sub BtnBuscardor_Click(sender As Object, e As EventArgs) Handles BtnBuscardor.Click
        Dim opcion As DialogResult = MessageBox.Show("¿Desea buscar CLIENTES? (Si = Clientes / No = Productos)",
                                                    "Seleccionar :",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question)
        If opcion = DialogResult.Yes Then
            Dim cli As New BuscarClientes()
            cli.ShowDialog()
        ElseIf opcion = DialogResult.No Then
            Dim pro As New BuscarProductos()
            pro.ShowDialog()
        End If
    End Sub
    Private Sub BtnRegistrar_Click(sender As Object, e As EventArgs) Handles BtnRegistrar.Click
        RegistrarVentas.Show()
        Me.Hide()
    End Sub
    Private Sub BtnInformar_Click(sender As Object, e As EventArgs) Handles BtnInformar.Click
        InformeXFecha.Show()
        Me.Hide()
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        Application.Exit()
    End Sub
End Class