Imports MySql.Data.MySqlClient

Public Class Cliente
    Private _id As Integer
    Private _nombre As String
    Private _telefono As String
    Private _correo As String
    Private _idOriginal As Integer

    Private connectionString As String = "server=localhost;user id=root;password=;database=bd-ventas"

    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            _nombre = value
        End Set
    End Property

    Public Property Telefono As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            _telefono = value
        End Set
    End Property

    Public Property Correo As String
        Get
            Return _correo
        End Get
        Set(value As String)
            _correo = value
        End Set
    End Property

    Public Property IdOriginal As Integer
        Get
            Return _idOriginal
        End Get
        Set(value As Integer)
            _idOriginal = value
        End Set
    End Property

    Public Sub New()
    End Sub

    Public Sub New(id As Integer, nombre As String, telefono As String, correo As String)
        _id = id
        _nombre = nombre
        _telefono = telefono
        _correo = correo
    End Sub

    Public Function ObtenerTodos() As DataTable
        Dim tabla As New DataTable()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim sql As String = "SELECT * FROM clientes"
                Using cmd As New MySqlCommand(sql, con)
                    Using da As New MySqlDataAdapter(cmd)
                        da.Fill(tabla)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al obtener clientes: " & ex.Message)
        End Try
        Return tabla
    End Function

    Public Sub Agregar()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                ' En el alta, no se pasa el ID si es autoincremental
                Dim sql As String = "INSERT INTO clientes (Nombre, Telefono, Correo) VALUES (@Nombre, @Telefono, @Correo)"
                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@Nombre", _nombre)
                    cmd.Parameters.AddWithValue("@Telefono", _telefono)
                    cmd.Parameters.AddWithValue("@Correo", _correo)
                    cmd.ExecuteNonQuery()

                    ' Obtener el ID generado automáticamente
                    cmd.CommandText = "SELECT LAST_INSERT_ID()"
                    _id = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al agregar cliente: " & ex.Message)
        End Try
    End Sub

    Public Sub Modificar()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                Dim sql As String = "UPDATE clientes SET Id=@IdNuevo, Nombre=@Nombre, Telefono=@Telefono, Correo=@Correo WHERE Id=@IdOriginal"

                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@IdNuevo", _id)
                    cmd.Parameters.AddWithValue("@Nombre", _nombre)
                    cmd.Parameters.AddWithValue("@Telefono", _telefono)
                    cmd.Parameters.AddWithValue("@Correo", _correo)
                    cmd.Parameters.AddWithValue("@IdOriginal", _idOriginal)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al modificar cliente: " & ex.Message)
        End Try
    End Sub

    Public Sub Eliminar()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim sql As String = "DELETE FROM clientes WHERE Id=@Id"
                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@Id", _id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al eliminar cliente: " & ex.Message)
        End Try
    End Sub
    Public Function BuscarClientes(filtro As String) As DataTable
        Dim tabla As New DataTable()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim sql As String = "SELECT * FROM clientes " &
                                    "WHERE Nombre LIKE @filtro OR Telefono LIKE @filtro OR Correo LIKE @filtro"
                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@filtro", "%" & filtro & "%")
                    Using da As New MySqlDataAdapter(cmd)
                        da.Fill(tabla)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al buscar clientes: " & ex.Message)
        End Try
        Return tabla
    End Function
End Class