Imports DevExpress.XtraReports.UI

Imports System.Data

Public Class xrSubRelatorioFormaPgtoMultipla
    Inherits XtraReport

    Public Sub New(ByVal dtFormaPgtoMultipla As DataTable)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.DataSource = dtFormaPgtoMultipla

        xrLblDetDescricao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.NomeFormaPagamento")})
        xrLblDetValorPago.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})
        xrLblDetQuantidade.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Quantidade")})

        xrLblTotValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})
        xrLblTotQuantidade.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Quantidade", "{0:n2}")})
    End Sub
End Class