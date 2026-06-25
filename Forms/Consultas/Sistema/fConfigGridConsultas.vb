Public Class fConfigGridConsultas
    Inherits CEOSoftware.ERP.Forms.CSCadastro

    Private Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.FormApoio = True
        Me.btNovo.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        Me.btCancelar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        Me.btAlterar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        Me.btExcluir.Visibility = DevExpress.XtraBars.BarItemVisibility.Never

        RemoveHandler btGravar.ItemClick, AddressOf btGravar_ItemClick

    End Sub

    Private woParametrosItem As New List(Of Object)

    Private Sub cklParametros_ItemAdd(ByVal LineIndex As System.Int32) Handles cklParametros.ItemAdd
        cklParametros.ItemControl(1, LineIndex).Text = "Editar"
        cklParametros.ItemControl(1, LineIndex).Enabled = True
    End Sub
    Public Shared Sub ShowConfig(ByRef pGrid As DevExpress.XtraGrid.Views.Grid.GridView, pFormPrincipal As Object)
        Using woForm As New fConfigGridConsultas
            woForm.cklParametros.Add("Propriedades da Grid")
            woForm.woParametrosItem.Add(pGrid)

            For Each Coluna As DevExpress.XtraGrid.Columns.GridColumn In pGrid.Columns
                woForm.cklParametros.Add(Coluna.Caption)
                woForm.woParametrosItem.Add(Coluna)
            Next

            fConfigGridConsultas.ShowFormDialog(woForm, woERP, pFormPrincipal)
        End Using
    End Sub
    Private Sub cklParametros_ControlChange(ByVal sender As System.Object) Handles cklParametros.ControlChange
        pgcPropriedades.Rows.Clear()
        If sender.Coluna = 0 Then
            pgcPropriedades.SelectedObject = Nothing
            gcPropriedades.Text = ""
        ElseIf sender.Coluna = 1 Then
            If Not woParametrosItem.Count <= sender.Linha Then
                pgcPropriedades.SelectedObject = Nothing
                pgcPropriedades.SelectedObject = woParametrosItem(sender.Linha)
                gcPropriedades.Text = cklParametros.ItemControl(0, sender.Linha).Text
            End If
        End If
    End Sub
    Private Sub btGravar_ItemClick_1(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs)

    End Sub
End Class