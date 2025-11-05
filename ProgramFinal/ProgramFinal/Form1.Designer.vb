<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.BtnABM = New System.Windows.Forms.Button()
        Me.BtnBuscardor = New System.Windows.Forms.Button()
        Me.BtnRegistrar = New System.Windows.Forms.Button()
        Me.BtnInformar = New System.Windows.Forms.Button()
        Me.BtnSalir = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'BtnABM
        '
        Me.BtnABM.Location = New System.Drawing.Point(73, 53)
        Me.BtnABM.Name = "BtnABM"
        Me.BtnABM.Size = New System.Drawing.Size(200, 45)
        Me.BtnABM.TabIndex = 0
        Me.BtnABM.Text = "ABM de Clientes y Productos"
        Me.BtnABM.UseVisualStyleBackColor = True
        '
        'BtnBuscardor
        '
        Me.BtnBuscardor.Location = New System.Drawing.Point(73, 104)
        Me.BtnBuscardor.Name = "BtnBuscardor"
        Me.BtnBuscardor.Size = New System.Drawing.Size(200, 45)
        Me.BtnBuscardor.TabIndex = 1
        Me.BtnBuscardor.Text = "Buscadores con filtros"
        Me.BtnBuscardor.UseVisualStyleBackColor = True
        '
        'BtnRegistrar
        '
        Me.BtnRegistrar.Location = New System.Drawing.Point(73, 155)
        Me.BtnRegistrar.Name = "BtnRegistrar"
        Me.BtnRegistrar.Size = New System.Drawing.Size(200, 45)
        Me.BtnRegistrar.TabIndex = 2
        Me.BtnRegistrar.Text = "Registro de Ventas"
        Me.BtnRegistrar.UseVisualStyleBackColor = True
        '
        'BtnInformar
        '
        Me.BtnInformar.Location = New System.Drawing.Point(73, 206)
        Me.BtnInformar.Name = "BtnInformar"
        Me.BtnInformar.Size = New System.Drawing.Size(200, 45)
        Me.BtnInformar.TabIndex = 3
        Me.BtnInformar.Text = "Informe de Ventas por fecha"
        Me.BtnInformar.UseVisualStyleBackColor = True
        '
        'BtnSalir
        '
        Me.BtnSalir.Location = New System.Drawing.Point(130, 257)
        Me.BtnSalir.Name = "BtnSalir"
        Me.BtnSalir.Size = New System.Drawing.Size(80, 30)
        Me.BtnSalir.TabIndex = 4
        Me.BtnSalir.Text = "SALIR"
        Me.BtnSalir.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(344, 310)
        Me.ControlBox = False
        Me.Controls.Add(Me.BtnSalir)
        Me.Controls.Add(Me.BtnInformar)
        Me.Controls.Add(Me.BtnRegistrar)
        Me.Controls.Add(Me.BtnBuscardor)
        Me.Controls.Add(Me.BtnABM)
        Me.Name = "Form1"
        Me.Text = "Sistema de Gestión de Ventas"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents BtnABM As Button
    Friend WithEvents BtnBuscardor As Button
    Friend WithEvents BtnRegistrar As Button
    Friend WithEvents BtnInformar As Button
    Friend WithEvents BtnSalir As Button
End Class
