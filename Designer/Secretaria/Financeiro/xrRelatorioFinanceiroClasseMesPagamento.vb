Imports DevExpress.XtraReports.UI
Imports System.Data

Public Class xrRelatorioFinanceiroClasseMesPagamento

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
        xrLblCodClasse.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.CodClasse")})
        xrLblNomeClasse.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Descricao")})
        xrLblMesAnterior.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorMesAnterior", "{0:n2}")})
        xrLblQtdeMesAnterior.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.QtdeAnterior", "{0:n0}")})
        xrLblMesAtual.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorMes", "{0:n2}")})
        xrLblQtdeMesAtual.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.QtdeMes", "{0:n0}")})
        xrLblMesAtraso.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorMesAtraso", "{0:n2}")})
        xrLblQtdeMesAtraso.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.QtdeAtraso", "{0:n0}")})
        xrLblTotal.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Total", "{0:n2}")})
        xrLblQtdeTotal.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.QtdeTotal", "{0:n0}")})

        ' --- Bindings dos totais (GroupFooter) ---
        xrLblTotalAnterior.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorMesAnterior", "{0:n2}")})
        xrLblTotalQtdeMesAnterior.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.QtdeAnterior")})
        xrLblTotalMes.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorMes", "{0:n2}")})
        xrLblTotalQtdeMes.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.QtdeMes")})
        xrLblTotalAtraso.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorMesAtraso", "{0:n2}")})
        xrLblTotalQtdeMesAtraso.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.QtdeAtraso")})
        xrLblTotalGeral.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Total", "{0:n2}")})
        xrLblTotalQtdeMesGeral.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.QtdeTotal")})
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
