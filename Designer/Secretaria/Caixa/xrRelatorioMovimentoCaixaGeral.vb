Imports DevExpress.XtraReports.UI
Imports System.Data

Public Class xrRelatorioMovimentoCaixaGeral

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>
    ''' Define o DataSource principal (lançamentos do caixa) e os parâmetros de cabeçalho.
    ''' </summary>
    ''' <param name="dtMovimento">DataTable com os lançamentos do caixa.</param>
    ''' <param name="dtTaxas">DataTable com o resumo por taxa.</param>
    ''' <param name="dtFormaPgtoMultipla">DataTable com o resumo das formas de pagamento múltiplo.</param>
    ''' <param name="dataCaixa">Data do caixa.</param>
    Public Sub CarregarRelatorio(ByVal dtMovimento As DataTable,
                                 ByVal dtTaxas As DataTable,
                                 ByVal dtFormaPgtoMultipla As DataTable,
                                 ByVal dataCaixa As String)

        ' DataSource principal — Movimento do caixa
        Me.DataSource = dtMovimento
        Me.DataMember = ""

        Me.xrLblSubTitulo.Text &= FormatDateTime(dataCaixa, DateFormat.ShortDate)
        Me.xrLblDataImpressao.Text = woERP.dbADO.DataHoraAtualSGBD.ToString("F")

        ' Subreports — Resumos da página 2
        Me.xrSubTaxas.ReportSource = New xrSubRelatorioTaxas(dtTaxas)
        Me.xrSubFormaPgtoMultipla.ReportSource = New xrSubRelatorioFormaPgtoMultipla(dtFormaPgtoMultipla)

        ' Parâmetros do cabeçalho
        Me.Parameters("prmDataCaixa").Value = FormatDateTime(dataCaixa, DateFormat.ShortDate)

        Me.lbDataCaixa.Text = dataCaixa
        Me.lbNomeCaixa.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.NomeUsuario")})
        Me.GroupHeaderColunas.GroupFields.Add(New GroupField("NomeUsuario", XRColumnSortOrder.Ascending))

        xrLblDetDescricao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Descricao")})
        xrLblDetVencimento.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DataVencimento", "{0:dd/MM/yyyy}")})
        xrLblDetValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})
        xrLblDetValorPago.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorPago", "{0:n2}")})
        xrLblDetJuros.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.JurosPagto", "{0:n2}")})
        xrLblDetDesc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DescPagto", "{0:n2}")})
        xrLblDetFormaPgto.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.FormaPagamento")})
        xrLblDetHora.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.HoraBaixa", "{0:HH:mm}")})
        xrLblDetCod.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.CodCliente")})
        xrLblDetNomeProprietario.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.NomeCliente")})

        xrLblTotalValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})
        xrLblTotalJuros.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.JurosPagto", "{0:n2}")})
        xrLblTotalDesc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DescPagto", "{0:n2}")})
        xrLblTotalValorPago.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorPago", "{0:n2}")})

        Detail.SortFields.Add(New GroupField("HoraBaixa", XRColumnSortOrder.Ascending))
    End Sub
    ReadOnly Property ExisteLogo As Boolean
        Get
            Return Me.PageHeader.Controls("imgLogo") IsNot Nothing OrElse Me.Detail.Controls("imgLogo") IsNot Nothing
        End Get
    End Property
    Private Sub imgLogo_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles imgLogo.BeforePrint
        If Not ImagemLogo Is Nothing Then
            imgLogo.Image = ImagemLogo
        End If
    End Sub
End Class