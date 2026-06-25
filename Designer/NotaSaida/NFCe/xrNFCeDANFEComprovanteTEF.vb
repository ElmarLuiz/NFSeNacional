Imports System.Data
Imports System.Drawing
Imports CEOSoftware.ERP.Cadastros.Dados

Public Class xrNFCeDANFEComprovanteTEF
    Private ValorTotalTroco As Decimal = 0

    Public Sub New(ByRef poDataSource As DataTable)
        ' This call is required by the designer.
        InitializeComponent()

        Util.BindDataSourceToReport(Me, poDataSource)

        MFTamanhoFonte()
    End Sub

    'Private Sub Detail_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles Detail.BeforePrint
    '    ValorTotalTroco += GetCurrentRow().Row("ValorTroco")
    'End Sub

    Public Sub MFTamanhoFonte()
        Dim wiFonteDanfeNfce As Integer = EmpresasConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Empresa.Codigo, "TamanhoFonteDanfeNfc-e", 0)
        If wiFonteDanfeNfce = 1 Then
            XrLabel54.Font = New Font(XrLabel54.Font.FontFamily, 8)
        End If
    End Sub
End Class