Imports CEOSoftware.ADO
Imports CEOSoftware.Util

Imports DevExpress.XtraReports.UI
Imports System.Data

Public Class xrSubRelatorioSecretariaCaixaRecibo
    Inherits XtraReport

    Public Sub New(ByVal dtFormaPgtoMultipla As DataTable)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.DataSource = dtFormaPgtoMultipla

        lbCodCondicao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.CodFormaPagamento")})
        lbDescricao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.NomeFormaPagamento", "{0:n2}")})
        lbValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})

        lbTotalValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})
    End Sub
End Class