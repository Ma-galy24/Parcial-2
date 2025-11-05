<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class RegistrarVentas
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.CmbClientes = New System.Windows.Forms.ComboBox()
        Me.DgvVentasItems = New System.Windows.Forms.DataGridView()
        Me.CmbProductos = New System.Windows.Forms.ComboBox()
        Me.BtnRegistrar = New System.Windows.Forms.Button()
        Me.TxtCant = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BtnVolver = New System.Windows.Forms.Button()
        Me.BtnAgregarProducto = New System.Windows.Forms.Button()
        Me.LblTotal = New System.Windows.Forms.Label()
        CType(Me.DgvVentasItems, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CmbClientes
        '
        Me.CmbClientes.FormattingEnabled = True
        Me.CmbClientes.Location = New System.Drawing.Point(28, 69)
        Me.CmbClientes.Name = "CmbClientes"
        Me.CmbClientes.Size = New System.Drawing.Size(244, 21)
        Me.CmbClientes.TabIndex = 0
        '
        'DgvVentasItems
        '
        Me.DgvVentasItems.BackgroundColor = System.Drawing.Color.White
        Me.DgvVentasItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvVentasItems.Location = New System.Drawing.Point(296, 12)
        Me.DgvVentasItems.Name = "DgvVentasItems"
        Me.DgvVentasItems.Size = New System.Drawing.Size(484, 172)
        Me.DgvVentasItems.TabIndex = 1
        '
        'CmbProductos
        '
        Me.CmbProductos.FormattingEnabled = True
        Me.CmbProductos.Location = New System.Drawing.Point(28, 116)
        Me.CmbProductos.Name = "CmbProductos"
        Me.CmbProductos.Size = New System.Drawing.Size(244, 21)
        Me.CmbProductos.TabIndex = 2
        '
        'BtnRegistrar
        '
        Me.BtnRegistrar.Location = New System.Drawing.Point(491, 202)
        Me.BtnRegistrar.Name = "BtnRegistrar"
        Me.BtnRegistrar.Size = New System.Drawing.Size(111, 34)
        Me.BtnRegistrar.TabIndex = 3
        Me.BtnRegistrar.Text = "Registrar Venta"
        Me.BtnRegistrar.UseVisualStyleBackColor = True
        '
        'TxtCant
        '
        Me.TxtCant.Location = New System.Drawing.Point(207, 158)
        Me.TxtCant.Multiline = True
        Me.TxtCant.Name = "TxtCant"
        Me.TxtCant.Size = New System.Drawing.Size(65, 23)
        Me.TxtCant.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(146, 161)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Cantidad :"
        '
        'BtnVolver
        '
        Me.BtnVolver.Location = New System.Drawing.Point(12, 12)
        Me.BtnVolver.Name = "BtnVolver"
        Me.BtnVolver.Size = New System.Drawing.Size(69, 31)
        Me.BtnVolver.TabIndex = 6
        Me.BtnVolver.Text = "Volver"
        Me.BtnVolver.UseVisualStyleBackColor = True
        '
        'BtnAgregarProducto
        '
        Me.BtnAgregarProducto.Location = New System.Drawing.Point(28, 153)
        Me.BtnAgregarProducto.Name = "BtnAgregarProducto"
        Me.BtnAgregarProducto.Size = New System.Drawing.Size(112, 29)
        Me.BtnAgregarProducto.TabIndex = 7
        Me.BtnAgregarProducto.Text = "Agregar Producto"
        Me.BtnAgregarProducto.UseVisualStyleBackColor = True
        '
        'LblTotal
        '
        Me.LblTotal.AutoSize = True
        Me.LblTotal.Location = New System.Drawing.Point(62, 213)
        Me.LblTotal.Name = "LblTotal"
        Me.LblTotal.Size = New System.Drawing.Size(37, 13)
        Me.LblTotal.TabIndex = 8
        Me.LblTotal.Text = "Total :"
        '
        'RegistrarVentas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(792, 259)
        Me.ControlBox = False
        Me.Controls.Add(Me.LblTotal)
        Me.Controls.Add(Me.BtnAgregarProducto)
        Me.Controls.Add(Me.BtnVolver)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtCant)
        Me.Controls.Add(Me.BtnRegistrar)
        Me.Controls.Add(Me.CmbProductos)
        Me.Controls.Add(Me.DgvVentasItems)
        Me.Controls.Add(Me.CmbClientes)
        Me.Name = "RegistrarVentas"
        Me.Text = "Registro de Ventas"
        CType(Me.DgvVentasItems, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CmbClientes As ComboBox
    Friend WithEvents DgvVentasItems As DataGridView
    Friend WithEvents CmbProductos As ComboBox
    Friend WithEvents BtnRegistrar As Button
    Friend WithEvents TxtCant As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnVolver As Button
    Friend WithEvents BtnAgregarProducto As Button
    Friend WithEvents LblTotal As Label
End Class
