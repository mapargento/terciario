Partial Class AlumnosBajas
    Inherits BasePage

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        If Session("ID_EMPLEADO") = "0" Then
            RedirectTo("/Default.aspx", True)
        End If

        Dim cantidades = ExecuteScalar("SELECT COUNT(id) FROM idetel.datos_principales_migra WHERE inscripto = @inscripto", 
            New Dictionary(Of String, Object) From {{@"inscripto", "5"}})
        If cantidades IsNot Nothing AndAlso Not IsDBNull(cantidades) Then
            Label1.Text = CInt(cantidades) & " alumnos dados de baja"
        End If
    End Sub

    Protected Sub GridView5_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView5.SelectedIndexChanged
        Session("dni") = GridView5.Rows(GridView5.SelectedIndex).Cells(0).Text
        Session("alumno") = GridView5.Rows(GridView5.SelectedIndex).Cells(2).Text & " " & GridView5.Rows(GridView5.SelectedIndex).Cells(1).Text
        Session("paso") = "0"
        Session("ver_notas") = "SI"
        RedirectTo("/FichaAlumnoRegular.aspx", True)
    End Sub

    Protected Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ExportGridViewToExcel(GridView5, "bajas.xlsx")
    End Sub
End Class

