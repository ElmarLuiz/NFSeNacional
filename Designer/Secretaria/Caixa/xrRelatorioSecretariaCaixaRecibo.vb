Imports CEOSoftware.ADO
Imports CEOSoftware.Util

Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraReports.UI

Imports System.Drawing
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.Data
Imports System.Data

Public Class xrRelatorioSecretariaCaixaRecibo
    Inherits XtraReport

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>
    ''' Define o DataSource principal (lançamentos do caixa) e os parâmetros de cabeçalho.
    ''' </summary>
    ''' <param name="dtMovimento">DataTable com os lançamentos do caixa.</param>
    ''' <param name="dtPagamentos">DataTable com o resumo das formas de pagamento múltiplo.</param>
    Public Sub CarregarRelatorio(ByVal dtMovimento As DataTable,
                                 ByVal dtPagamentos As DataTable)

        ' DataSource principal — Movimento do caixa
        Me.DataSource = dtMovimento
        Me.DataMember = ""

        ' Subreports — Resumos da página 2
        Me.xrSubPagamento.ReportSource = New xrSubRelatorioSecretariaCaixaRecibo(dtPagamentos)

        lbControleMCB.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ControleMCB")})
        lbData.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DataBaixa", "{0:dd/MM/yyyy}")})
        lbHora.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.HoraBaixa", "{0:HH:mm:ss}")})
        lbUsuario.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.NomeUsuario")})

        lbCodQuinhao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.CodQuinhao")})
        lbNomeCliente.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.NomeCliente")})
        lbDescricao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Descricao")})
        txDataVencimento.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DataVencimento", "{0:dd/MM/yyyy}")})
        lbValorPago.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorPago", "{0:n2}")})

        Detail.SortFields.Add(New GroupField("Descricao", XRColumnSortOrder.Ascending))
    End Sub
    ''' <summary>
    ''' Define o DataSource principal (lançamentos do caixa) e os parâmetros de cabeçalho.
    ''' </summary>
    ''' <param name="drMovimento">DataRow com o lançamentos do caixa para turma.</param>
    Public Sub CarregarRelatorio(ByVal drMovimento As DataTable, ByVal pSegundaVia As Boolean)

        GroupFooter1.Visible = False

        ' DataSource principal — Movimento do caixa
        Me.DataSource = drMovimento
        Me.DataMember = ""

        If pSegundaVia Then
            lbRecibo.Text = "Recibo 2º Via"
        Else
            lbDataVencimento.Visible = False
            txDataVencimento.Visible = False
            lbRecibo.Text = "Recibo Individual"
            lbDescricao.SizeF = New SizeF(lbDescricao.SizeF.Width + txDataVencimento.SizeF.Width, lbDescricao.SizeF.Height)
        End If

        lbControleMCB.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ControleMCB")})
        lbData.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DataBaixa", "{0:dd/MM/yyyy}")})
        lbHora.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.HoraBaixa", "{0:HH:mm:ss}")})
        lbUsuario.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.NomeUsuario")})

        lbCodQuinhao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.CodQuinhao")})
        lbNomeCliente.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.NomeCliente")})
        lbDescricao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.Descricao")})
        txDataVencimento.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.DataVencimento", "{0:dd/MM/yyyy}")})
        lbValorPago.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Tabela.ValorPago", "{0:n2}")})

        Detail.SortFields.Add(New GroupField("Descricao", XRColumnSortOrder.Ascending))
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
    Private Sub lbDescricao_BeforePrint(sender As Object, e As System.Drawing.Printing.PrintEventArgs) Handles lbDescricao.BeforePrint

    End Sub
End Class