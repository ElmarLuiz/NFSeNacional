Imports System.Data
Imports System.Drawing
Imports CEOSoftware.ERP.Cadastros.Dados

Public Class xrNFCeDANFEFormasPagamento
    Private ValorTotalTroco As Decimal = 0

    Public Sub New(ByRef poDataSource As DataTable)
        ' This call is required by the designer.
        InitializeComponent()

        Util.BindDataSourceToReport(Me, poDataSource)

        MFTamanhoFonte()
    End Sub
    Private Sub Detail_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles Detail.BeforePrint
        ValorTotalTroco += GetCurrentRow().Row("ValorTroco")
    End Sub
    Private Sub XrLabel2_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel2.BeforePrint
        XrLabel2.Text = If(ValorTotalTroco > 0, String.Format("{0:N2}", ValorTotalTroco), "( " & String.Format("{0:N2}", ValorTotalTroco) & " )")
    End Sub
    Private Sub GroupFooter1_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles GroupFooter1.BeforePrint
        GroupFooter1.Visible = If(ValorTotalTroco > 0, True, False)
    End Sub
    Public Sub MFTamanhoFonte()
        Dim wiFonteDanfeNfce As Integer = EmpresasConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Empresa.Codigo, "TamanhoFonteDanfeNfc-e", 0)
        If wiFonteDanfeNfce = 1 Then
            XrLabel53.Font = New Font(XrLabel53.Font.FontFamily, 8)
            XrLabel55.Font = New Font(XrLabel55.Font.FontFamily, 8)
            XrLabel54.Font = New Font(XrLabel54.Font.FontFamily, 8)
            XrLabel56.Font = New Font(XrLabel56.Font.FontFamily, 8)
            XrLabel1.Font = New Font(XrLabel1.Font.FontFamily, 8)
            XrLabel2.Font = New Font(XrLabel2.Font.FontFamily, 8)
        End If
    End Sub


End Class