Imports System.Data

Public Class xrNFCeDANFE
    Public Sub New(ByRef poDataSource As DataSet, ByVal psNomeTabelaDANFE As String, ByVal psNomeTabelaFormasPagamento As String)
        ' This call is required by the designer.
        InitializeComponent()

        Util.BindDataSourceToReport(Me, poDataSource.Tables(psNomeTabelaDANFE))
        Util.BindDataSourceToReport(xrSubRepFormasPagamento, poDataSource.Tables(psNomeTabelaFormasPagamento))

        Me.Bands("GroupFooter2").Visible = (Me.DataSource.Rows(0)("TipoAmbiente") = CEOSoftware.ERP.NFe.EFD.tpTipoAmbiente.Homologação)
        Me.Bands("GroupFooter4").Visible = (Me.DataSource.Rows(0)("ClienteNaoIdentificadoSN") = False)
        Me.Bands("GroupFooter5").Visible = (Me.DataSource.Rows(0)("ClienteNaoIdentificadoSN") = True)
    End Sub
End Class