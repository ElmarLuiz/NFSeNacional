Imports DevExpress.XtraReports.UI
Imports System.Data

Public Class xrSubRelatorioTaxas
    Inherits XtraReport
    Public Sub New(ByVal dtServicos As DataTable)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.DataSource = dtServicos

        xrLblDetDescricao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Descricao")})
        xrLblDetValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})
        xrLblDetValorPago.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorPago", "{0:n2}")})
        xrLblDetJuros.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.JurosPagto", "{0:n2}")})
        xrLblDetDesc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DescPagto", "{0:n2}")})
        xrLblDetQuantidade.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Quantidade")})

        xrLblTotValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})
        xrLblTotValorPago.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorPago", "{0:n2}")})
        xrLblTotJuros.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.JurosPagto", "{0:n2}")})
        xrLblTotDesc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DescPagto", "{0:n2}")})
        xrLblTotQuantidade.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Quantidade")})
    End Sub
End Class