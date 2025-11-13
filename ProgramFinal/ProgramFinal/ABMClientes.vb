Imports MySql.Data.MySqlClient

Public Class ABMClientes
    Private clie As New Cliente()
    Private idOriginalCliente As Integer

    Private Sub ABMClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarClientes()
    End Sub

    Private Sub CargarClientes()
        Try
            DgvClientes.DataSource = clie.ObtenerTodos()
            LimpiarCampos()
        Catch ex As Exception
            MessageBox.Show("Error al cargar los clientes: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LimpiarCampos()
        TxtId.Clear()
        TxtNombre.Clear()
        TxtTelefono.Clear()
        TxtCorreo.Clear()
    End Sub

    Private Sub BtnAlta_Click(sender As Object, e As EventArgs) Handles BtnAlta.Click
        If String.IsNullOrWhiteSpace(TxtId.Text) OrElse
           String.IsNullOrWhiteSpace(TxtNombre.Text) OrElse
           String.IsNullOrWhiteSpace(TxtTelefono.Text) OrElse
           String.IsNullOrWhiteSpace(TxtCorreo.Text) Then

            MessageBox.Show("Complete todos los campos antes de agregar un cliente.", "Atención",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim cli As New Cliente(TxtId.Text, TxtNombre.Text, TxtTelefono.Text, TxtCorreo.Text)
            cli.Agregar()
            MessageBox.Show("Cliente agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarClientes()
        Catch ex As Exception
            MessageBox.Show("Error al agregar cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnBaja_Click(sender As Object, e As EventArgs) Handles BtnBaja.Click
        If String.IsNullOrWhiteSpace(TxtId.Text) Then
            MessageBox.Show("Seleccione un cliente para eliminar.", "Atención",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("¿Está seguro de eliminar este cliente?", "Confirmar",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then

            Try
                Dim cli As New Cliente()
                cli.Id = CInt(TxtId.Text)
                cli.Eliminar()
                MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CargarClientes()
            Catch ex As Exception
                MessageBox.Show("Error al eliminar cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub BtnModificar_Click(sender As Object, e As EventArgs) Handles BtnModificar.Click
        If String.IsNullOrWhiteSpace(TxtId.Text) OrElse
           String.IsNullOrWhiteSpace(TxtNombre.Text) OrElse
           String.IsNullOrWhiteSpace(TxtTelefono.Text) OrElse
           String.IsNullOrWhiteSpace(TxtCorreo.Text) Then

            MessageBox.Show("Complete todos los campos antes de modificar el cliente.", "Atención",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim cli As New Cliente(CInt(TxtId.Text), TxtNombre.Text, TxtTelefono.Text, TxtCorreo.Text)
            cli.IdOriginal = idOriginalCliente
            cli.Modificar()
            MessageBox.Show("Cliente modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CargarClientes()
        Catch ex As Exception
            MessageBox.Show("Error al modificar cliente: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DgvClientes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvClientes.CellClick
        If e.RowIndex >= 0 Then
            Dim fila As DataGridViewRow = DgvClientes.Rows(e.RowIndex)

            TxtId.Text = fila.Cells("Id").Value.ToString()
            TxtNombre.Text = fila.Cells("Cliente").Value.ToString()
            TxtTelefono.Text = fila.Cells("Telefono").Value.ToString()
            TxtCorreo.Text = fila.Cells("Correo").Value.ToString()

            idOriginalCliente = CInt(fila.Cells("Id").Value)
        End If
    End Sub

    Private Sub BtnVolver_Click(sender As Object, e As EventArgs) Handles BtnVolver.Click
        Me.Close()
    End Sub
End Class