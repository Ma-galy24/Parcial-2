Imports MySql.Data.MySqlClient

Public Class Producto
    Private _id As Integer
    Private _nombre As String
    Private _precio As Decimal
    Private _categoria As String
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

    Public Property Precio As Decimal
        Get
            Return _precio
        End Get
        Set(value As Decimal)
            _precio = value
        End Set
    End Property

    Public Property Categoria As String
        Get
            Return _categoria
        End Get
        Set(value As String)
            _categoria = value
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

    Public Sub New(id As Integer, nombre As String, precio As Decimal, categoria As String)
        _id = id
        _nombre = nombre
        _precio = precio
        _categoria = categoria
    End Sub

    Public Function ObtenerTodos() As DataTable
        Dim tabla As New DataTable()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim sql As String = "SELECT Id, Producto, Precio, Categoria FROM productos"
                Using cmd As New MySqlCommand(sql, con)
                    Using da As New MySqlDataAdapter(cmd)
                        da.Fill(tabla)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al obtener productos: " & ex.Message)
        End Try
        Return tabla
    End Function

    Public Sub Agregar()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim sql As String = "INSERT INTO productos (Id, Producto, Precio, Categoria) VALUES (@Id, @Producto, @Precio, @Categoria)"
                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@Id", _id)
                    cmd.Parameters.AddWithValue("@Producto", _nombre)
                    cmd.Parameters.AddWithValue("@Precio", _precio)
                    cmd.Parameters.AddWithValue("@Categoria", _categoria)
                    cmd.ExecuteNonQuery()

                    cmd.CommandText = "SELECT LAST_INSERT_ID()"
                    _id = Convert.ToInt32(cmd.ExecuteScalar())
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al agregar producto: " & ex.Message)
        End Try
    End Sub

    Public Sub Modificar()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                Dim sql As String = "UPDATE productos SET Id=@IdNuevo, Producto=@Producto, Precio=@Precio, Categoria=@Categoria WHERE Id=@IdOriginal"

                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@IdNuevo", _id)
                    cmd.Parameters.AddWithValue("@Producto", _nombre)
                    cmd.Parameters.AddWithValue("@Precio", _precio)
                    cmd.Parameters.AddWithValue("@Categoria", _categoria)
                    cmd.Parameters.AddWithValue("@IdOriginal", _idOriginal)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al modificar producto: " & ex.Message)
        End Try
    End Sub

    Public Sub Eliminar()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim sql As String = "DELETE FROM productos WHERE Id=@Id"
                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@Id", _id)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al eliminar producto: " & ex.Message)
        End Try
    End Sub

    Public Function BuscarProductos(filtro As String) As DataTable
        Dim tabla As New DataTable()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim sql As String = "SELECT * FROM productos " &
                                    "WHERE Categoria LIKE @filtro"
                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@filtro", "%" & filtro & "%")
                    Using da As New MySqlDataAdapter(cmd)
                        da.Fill(tabla)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error al buscar productos: " & ex.Message)
        End Try
        Return tabla
    End Function

    Public Function Actualizar() As DataTable
        Return ObtenerTodos()
    End Function
End Class