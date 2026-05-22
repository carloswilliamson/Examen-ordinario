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
        Me.Precio_objeto = New System.Windows.Forms.TextBox()
        Me.Cantidad_objetos = New System.Windows.Forms.TextBox()
        Me.Subtotal = New System.Windows.Forms.Label()
        Me.IVA = New System.Windows.Forms.Label()
        Me.Total = New System.Windows.Forms.Label()
        Me.Button_sub = New System.Windows.Forms.Button()
        Me.Button_IVA = New System.Windows.Forms.Button()
        Me.Button_total = New System.Windows.Forms.Button()
        Me.Suma = New System.Windows.Forms.Button()
        Me.Resta = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Precio_objeto
        '
        Me.Precio_objeto.Location = New System.Drawing.Point(118, 45)
        Me.Precio_objeto.Name = "Precio_objeto"
        Me.Precio_objeto.Size = New System.Drawing.Size(100, 20)
        Me.Precio_objeto.TabIndex = 0
        Me.Precio_objeto.Text = "0"
        '
        'Cantidad_objetos
        '
        Me.Cantidad_objetos.Location = New System.Drawing.Point(166, 105)
        Me.Cantidad_objetos.Name = "Cantidad_objetos"
        Me.Cantidad_objetos.Size = New System.Drawing.Size(100, 20)
        Me.Cantidad_objetos.TabIndex = 1
        Me.Cantidad_objetos.Text = "0"
        Me.Cantidad_objetos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Subtotal
        '
        Me.Subtotal.AutoSize = True
        Me.Subtotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Subtotal.Location = New System.Drawing.Point(248, 186)
        Me.Subtotal.Name = "Subtotal"
        Me.Subtotal.Size = New System.Drawing.Size(31, 20)
        Me.Subtotal.TabIndex = 2
        Me.Subtotal.Text = "$ 0"
        '
        'IVA
        '
        Me.IVA.AutoSize = True
        Me.IVA.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.IVA.Location = New System.Drawing.Point(248, 247)
        Me.IVA.Name = "IVA"
        Me.IVA.Size = New System.Drawing.Size(31, 20)
        Me.IVA.TabIndex = 3
        Me.IVA.Text = "$ 0"
        '
        'Total
        '
        Me.Total.AutoSize = True
        Me.Total.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Total.Location = New System.Drawing.Point(248, 358)
        Me.Total.Name = "Total"
        Me.Total.Size = New System.Drawing.Size(31, 20)
        Me.Total.TabIndex = 4
        Me.Total.Text = "$ 0"
        '
        'Button_sub
        '
        Me.Button_sub.Location = New System.Drawing.Point(26, 186)
        Me.Button_sub.Name = "Button_sub"
        Me.Button_sub.Size = New System.Drawing.Size(106, 23)
        Me.Button_sub.TabIndex = 5
        Me.Button_sub.Text = "Calcular subtotal"
        Me.Button_sub.UseVisualStyleBackColor = True
        '
        'Button_IVA
        '
        Me.Button_IVA.Location = New System.Drawing.Point(27, 247)
        Me.Button_IVA.Name = "Button_IVA"
        Me.Button_IVA.Size = New System.Drawing.Size(105, 23)
        Me.Button_IVA.TabIndex = 6
        Me.Button_IVA.Text = "Calcular IVA"
        Me.Button_IVA.UseVisualStyleBackColor = True
        '
        'Button_total
        '
        Me.Button_total.Location = New System.Drawing.Point(27, 358)
        Me.Button_total.Name = "Button_total"
        Me.Button_total.Size = New System.Drawing.Size(105, 23)
        Me.Button_total.TabIndex = 7
        Me.Button_total.Text = "Calcular total"
        Me.Button_total.UseVisualStyleBackColor = True
        '
        'Suma
        '
        Me.Suma.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Suma.Location = New System.Drawing.Point(272, 94)
        Me.Suma.Name = "Suma"
        Me.Suma.Size = New System.Drawing.Size(42, 38)
        Me.Suma.TabIndex = 8
        Me.Suma.Text = "+1"
        Me.Suma.UseVisualStyleBackColor = True
        '
        'Resta
        '
        Me.Resta.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Resta.Location = New System.Drawing.Point(118, 94)
        Me.Resta.Name = "Resta"
        Me.Resta.Size = New System.Drawing.Size(42, 38)
        Me.Resta.TabIndex = 9
        Me.Resta.Text = "-1"
        Me.Resta.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(22, 41)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 24)
        Me.Label1.TabIndex = 10
        Me.Label1.Text = "Precio:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(88, 41)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(24, 25)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "$"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(23, 100)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 24)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Cantidad:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(162, 186)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(73, 20)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Subtotal:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(162, 247)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(40, 20)
        Me.Label5.TabIndex = 14
        Me.Label5.Text = "IVA:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(162, 358)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 20)
        Me.Label6.TabIndex = 15
        Me.Label6.Text = "Total:"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Resta)
        Me.Controls.Add(Me.Suma)
        Me.Controls.Add(Me.Button_total)
        Me.Controls.Add(Me.Button_IVA)
        Me.Controls.Add(Me.Button_sub)
        Me.Controls.Add(Me.Total)
        Me.Controls.Add(Me.IVA)
        Me.Controls.Add(Me.Subtotal)
        Me.Controls.Add(Me.Cantidad_objetos)
        Me.Controls.Add(Me.Precio_objeto)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Precio_objeto As TextBox
    Friend WithEvents Cantidad_objetos As TextBox
    Friend WithEvents Subtotal As Label
    Friend WithEvents IVA As Label
    Friend WithEvents Total As Label
    Friend WithEvents Button_sub As Button
    Friend WithEvents Button_IVA As Button
    Friend WithEvents Button_total As Button
    Friend WithEvents Suma As Button
    Friend WithEvents Resta As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
End Class
