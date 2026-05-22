Public Class Form1
    Dim subtota As Integer
    Dim Impuesto As Integer
    Dim num As Integer

    Private Sub Button_sub_Click(sender As Object, e As EventArgs) Handles Button_sub.Click
        Subtotal.Text = Precio_objeto.Text * Cantidad_objetos.Text
    End Sub

    Private Sub Suma_Click(sender As Object, e As EventArgs) Handles Suma.Click
        Cantidad_objetos.Text += 1
    End Sub

    Private Sub Resta_Click(sender As Object, e As EventArgs) Handles Resta.Click

        num = Cantidad_objetos.Text

        If num = 0 Then
            Cantidad_objetos.Text = 0
        Else num = 1
            Cantidad_objetos.Text -= 1

        End If
    End Sub

    Private Sub Button_IVA_Click(sender As Object, e As EventArgs) Handles Button_IVA.Click
        IVA.Text = Subtotal.Text * 0.16
    End Sub

    Private Sub Button_total_Click(sender As Object, e As EventArgs) Handles Button_total.Click
        subtota = Subtotal.Text
        Impuesto = IVA.Text

        Total.Text = subtota + Impuesto
    End Sub
End Class
