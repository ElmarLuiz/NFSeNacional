Public Class fCompraCliente
    Inherits CEOSoftware.ERP.Forms.CSForm

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
        Dim woForm As New fCompraCliente
        Try
            If Not woForm.DesignMode Then
                woForm.ucCompraCliente.AbrirConsulta(pNomeConsulta, pTipoLayout)                
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub ucCompraCliente_ConsultaCustomColumnDisplayText(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs) Handles ucCompraCliente.ConsultaCustomColumnDisplayText
        If e.Value IsNot Nothing Then
            If IsDate(e.Value) Then
                If CDate(e.Value) = CEOSoftware.Util.csDataVazia Then
                    e.DisplayText = ""
                End If
            End If
        End If
    End Sub
End Class