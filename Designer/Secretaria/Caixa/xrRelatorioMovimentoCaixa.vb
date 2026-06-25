Imports DevExpress.XtraReports.UI
Imports System.Data

Public Class xrRelatorioMovimentoCaixa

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
    ''' <param name="nomeCaixa">Nome do operador do caixa.</param>
    ''' <param name="responsavelAceiteCaixa">Responsável pelo aceite.</param>
    ''' <param name="horaAbertura">Hora de abertura.</param>
    ''' <param name="horaFechamento">Hora de fechamento.</param>
    ''' <param name="situacaoCaixa">Situação do caixa (Aberto/Fechado).</param>
    ''' <param name="totalCredito">Total de crédito.</param>
    ''' <param name="totalDebito">Total de débito.</param>
    ''' <param name="saldo">Saldo do caixa.</param>
    ''' <param name="observacao">Observação do caixa.</param>
    Public Sub CarregarRelatorio(ByVal dtMovimento As DataTable,
                                 ByVal dtTaxas As DataTable,
                                 ByVal dtFormaPgtoMultipla As DataTable,
                                 ByVal controle As Integer,
                                 ByVal dataCaixa As String,
                                 ByVal nomeCaixa As String,
                                 ByVal horaAbertura As String,
                                 ByVal horaFechamento As String,
                                 ByVal situacaoCaixa As String,
                                 ByVal totalAbertura As Decimal,
                                 ByVal totalFechamento As Decimal,
                                 ByVal totalCredito As Decimal,
                                 ByVal totalDebito As Decimal,
                                 ByVal saldo As Decimal)

        ' DataSource principal — Movimento do caixa
        Me.DataSource = dtMovimento
        Me.DataMember = ""

        Me.xrLblDataImpressao.Text = woERP.dbADO.DataHoraAtualSGBD.ToString("F")

        ' Subreports — Resumos da página 2
        Me.xrSubTaxas.ReportSource = New xrSubRelatorioTaxas(dtTaxas)
        Me.xrSubFormaPgtoMultipla.ReportSource = New xrSubRelatorioFormaPgtoMultipla(dtFormaPgtoMultipla)

        ' Parâmetros do cabeçalho
        Me.Parameters("prmControle").Value = controle
        Me.Parameters("prmDataCaixa").Value = FormatDateTime(dataCaixa, DateFormat.ShortDate)
        Me.Parameters("prmNomeCaixa").Value = nomeCaixa
        Me.Parameters("prmHoraAbertura").Value = FormatDateTime(horaAbertura, DateFormat.ShortTime)
        Me.Parameters("prmHoraFechamento").Value = FormatDateTime(horaFechamento, DateFormat.ShortTime)
        Me.Parameters("prmSituacaoCaixa").Value = situacaoCaixa
        Me.Parameters("prmAbertura").Value = totalAbertura
        Me.Parameters("prmFechamento").Value = totalFechamento
        Me.Parameters("prmEntradas").Value = totalCredito
        Me.Parameters("prmSaidas").Value = totalDebito
        Me.Parameters("prmSaldo").Value = saldo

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