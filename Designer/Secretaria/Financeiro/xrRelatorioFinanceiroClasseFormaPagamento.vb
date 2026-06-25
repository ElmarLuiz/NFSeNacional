Imports DevExpress.XtraReports.UI
Imports System.Data

Public Class xrRelatorioFinanceiroClasseFormaPagamento

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>
    ''' Define o DataSource principal (lançamentos do período) e os parâmetros de cabeçalho.
    ''' </summary>
    ''' <param name="dtMovimento">DataTable com os lançamentos do período.
    ''' Campos esperados: CodCliente, NomeCliente, HoraBaixa, JurosPagto, Multa,
    ''' DescPagto, ValorPago, Despesa, MesAno, DataVencimento, Valor, Descricao,
    ''' CodBanco, FormaPagamento, NomeCaixa, NomeUsuario.</param>
    ''' <param name="dtTaxas">DataTable com o resumo por taxa.</param>
    ''' <param name="dtFormaPgtoMultipla">DataTable com o resumo das formas de pagamento múltiplo.</param>
    ''' <param name="dataCaixa">Período (data ou intervalo) do relatório.</param>
    Public Sub CarregarRelatorio(ByVal dtMovimento As DataTable, pDescricao As String, ByVal pFiltro As String)

        ' DataSource principal
        Me.DataSource = dtMovimento
        Me.DataMember = ""

        xrLblSubTitulo.Text = pDescricao
        xrLblFiltro.Text = pFiltro

        ' --- Bindings das colunas do Detail ---
        ' Quinhão
        xrLblCodClasse.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.CodClasse")})
        ' Nome Proprietário
        xrLblNomeClasse.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Descricao")})
        ' Data Pagto
        xrLblFormaPagamento.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.FormaPagamento")})
        ' Juros
        xrLblQuantidade.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Controle", "{0:n0}")})
        ' Desc.
        xrLblTotOriginal.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})
        ' Valor Pago
        xrLblTotalDesconto.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DescPagto", "{0:n2}")})
        ' Mês/Ano
        xrLblTotJuros.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.JurosPagto", "{0:n2}")})
        ' Vencimento
        xrLblTotRecebido.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorPago")})

        ' --- Bindings dos totais (GroupFooter) ---
        xrLblTotalValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Valor", "{0:n2}")})
        xrLblTotalJuros.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.JurosPagto", "{0:n2}")})
        xrLblTotalDesc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DescPagto", "{0:n2}")})
        xrLblTotalValorPago.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorPago", "{0:n2}")})

        GroupHeaderColunas.GroupFields.Add(New GroupField("Descricao", XRColumnSortOrder.Ascending))
        GroupHeaderColunas.GroupFields.Add(New GroupField("FormaPagamento", XRColumnSortOrder.Ascending))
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

    Private Sub xrLblDetHora_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs)
        If IsDate(sender.text) Then
            If sender.text = "01/01/1900" OrElse sender.text = "01 1900" Then
                sender.text = ""
            End If
        End If
    End Sub
End Class
