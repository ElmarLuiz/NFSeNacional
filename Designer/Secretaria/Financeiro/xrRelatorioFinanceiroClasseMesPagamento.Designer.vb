Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraReports.Parameters
Imports System.Drawing
Imports System.Drawing.Printing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrRelatorioFinanceiroClasseMesPagamento
    Inherits DevExpress.XtraReports.UI.XtraReport

    'O Designer requer esta variável.
    Private components As System.ComponentModel.IContainer

    'NOTA: o procedimento a seguir é exigido pelo Designer.
    'Pode ser modificado utilizando o Designer.
    'Não o modifique utilizando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrRelatorioFinanceiroClasseMesPagamento))
        Dim XrSummary12 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary13 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary14 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary15 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary16 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary11 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary10 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary9 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary3 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary4 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary5 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary6 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary7 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary8 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.xrLblColVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblMesAtraso2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColNomeProprietario = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColCod = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblFiltro = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblSubTitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.imgLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.prmSaldo = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmControle = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmAbertura = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmEntradas = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmDataCaixa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmNomeCaixa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmHoraAbertura = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmHoraFechamento = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmSaidas = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmFechamento = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmSituacaoCaixa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmResponsavelAceite = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmObservacao = New DevExpress.XtraReports.Parameters.Parameter()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.xrLineRodape = New DevExpress.XtraReports.UI.XRLine()
        Me.xrLblDataImpressao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrPageInfoPagina = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.xrLblVersao = New DevExpress.XtraReports.UI.XRLabel()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.xrLblTotalMes = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalGeral = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalAtraso = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalQtdeMesAtraso = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalCaixaTexto = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalQtdeMesAnterior = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel8 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel9 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel10 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel11 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel12 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel13 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel14 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalAnterior = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalQtdeMes = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalQtdeMesGeral = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblQtdeMesAtraso = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblMesAtraso = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblMesAtual = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblQtdeMesAnterior = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblNomeClasse = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblCodClasse = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblMesAnterior = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblQtdeTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblQtdeMesAtual = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblTotal, Me.xrLblQtdeMesAtraso, Me.xrLblMesAtraso, Me.xrLblMesAtual, Me.xrLblQtdeMesAnterior, Me.xrLblNomeClasse, Me.xrLblCodClasse, Me.xrLblMesAnterior, Me.xrLblQtdeTotal, Me.xrLblQtdeMesAtual})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 14.0!
        Me.Detail.Name = "Detail"
        '
        'TopMargin
        '
        Me.TopMargin.Dpi = 100.0!
        Me.TopMargin.HeightF = 25.0!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.Dpi = 100.0!
        Me.BottomMargin.HeightF = 25.0!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'ReportHeader
        '
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel11, Me.XrLabel10, Me.XrLabel9, Me.XrLabel8, Me.XrLabel7, Me.xrLblColVencimento, Me.xrLblMesAtraso2, Me.xrLblColJuros, Me.xrLblColNomeProprietario, Me.xrLblColCod, Me.xrLblFiltro, Me.xrLblTitulo, Me.xrLblSubTitulo, Me.imgLogo})
        Me.ReportHeader.Dpi = 100.0!
        Me.ReportHeader.HeightF = 108.2084!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'xrLblColVencimento
        '
        Me.xrLblColVencimento.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColVencimento.Dpi = 100.0!
        Me.xrLblColVencimento.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColVencimento.LocationFloat = New DevExpress.Utils.PointFloat(646.125!, 94.20834!)
        Me.xrLblColVencimento.Name = "xrLblColVencimento"
        Me.xrLblColVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColVencimento.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblColVencimento.StylePriority.UseBackColor = False
        Me.xrLblColVencimento.StylePriority.UseFont = False
        Me.xrLblColVencimento.StylePriority.UsePadding = False
        Me.xrLblColVencimento.StylePriority.UseTextAlignment = False
        Me.xrLblColVencimento.Text = "Total"
        Me.xrLblColVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblMesAtraso2
        '
        Me.xrLblMesAtraso2.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblMesAtraso2.Dpi = 100.0!
        Me.xrLblMesAtraso2.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblMesAtraso2.LocationFloat = New DevExpress.Utils.PointFloat(525.25!, 94.20834!)
        Me.xrLblMesAtraso2.Name = "xrLblMesAtraso2"
        Me.xrLblMesAtraso2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblMesAtraso2.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblMesAtraso2.StylePriority.UseBackColor = False
        Me.xrLblMesAtraso2.StylePriority.UseFont = False
        Me.xrLblMesAtraso2.StylePriority.UsePadding = False
        Me.xrLblMesAtraso2.Text = "Atraso"
        Me.xrLblMesAtraso2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColJuros
        '
        Me.xrLblColJuros.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColJuros.Dpi = 100.0!
        Me.xrLblColJuros.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColJuros.LocationFloat = New DevExpress.Utils.PointFloat(283.5!, 94.20834!)
        Me.xrLblColJuros.Name = "xrLblColJuros"
        Me.xrLblColJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColJuros.SizeF = New System.Drawing.SizeF(81.00002!, 14.0!)
        Me.xrLblColJuros.StylePriority.UseBackColor = False
        Me.xrLblColJuros.StylePriority.UseFont = False
        Me.xrLblColJuros.StylePriority.UsePadding = False
        Me.xrLblColJuros.Text = "Mês Anterior"
        Me.xrLblColJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColNomeProprietario
        '
        Me.xrLblColNomeProprietario.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColNomeProprietario.Dpi = 100.0!
        Me.xrLblColNomeProprietario.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColNomeProprietario.LocationFloat = New DevExpress.Utils.PointFloat(62.0!, 94.20834!)
        Me.xrLblColNomeProprietario.Name = "xrLblColNomeProprietario"
        Me.xrLblColNomeProprietario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColNomeProprietario.SizeF = New System.Drawing.SizeF(221.5!, 14.00001!)
        Me.xrLblColNomeProprietario.StylePriority.UseBackColor = False
        Me.xrLblColNomeProprietario.StylePriority.UseFont = False
        Me.xrLblColNomeProprietario.StylePriority.UsePadding = False
        Me.xrLblColNomeProprietario.Text = "Nome"
        '
        'xrLblColCod
        '
        Me.xrLblColCod.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColCod.Dpi = 100.0!
        Me.xrLblColCod.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColCod.LocationFloat = New DevExpress.Utils.PointFloat(5.0!, 94.20833!)
        Me.xrLblColCod.Name = "xrLblColCod"
        Me.xrLblColCod.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColCod.SizeF = New System.Drawing.SizeF(57.0!, 14.0!)
        Me.xrLblColCod.StylePriority.UseBackColor = False
        Me.xrLblColCod.StylePriority.UseFont = False
        Me.xrLblColCod.StylePriority.UsePadding = False
        Me.xrLblColCod.Text = "Código"
        Me.xrLblColCod.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblFiltro
        '
        Me.xrLblFiltro.Dpi = 100.0!
        Me.xrLblFiltro.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xrLblFiltro.LocationFloat = New DevExpress.Utils.PointFloat(125.0!, 52.0!)
        Me.xrLblFiltro.Name = "xrLblFiltro"
        Me.xrLblFiltro.SizeF = New System.Drawing.SizeF(642.0!, 20.0!)
        Me.xrLblFiltro.StylePriority.UseFont = False
        Me.xrLblFiltro.StylePriority.UseTextAlignment = False
        Me.xrLblFiltro.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTitulo
        '
        Me.xrLblTitulo.Dpi = 100.0!
        Me.xrLblTitulo.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTitulo.LocationFloat = New DevExpress.Utils.PointFloat(125.0!, 5.000003!)
        Me.xrLblTitulo.Name = "xrLblTitulo"
        Me.xrLblTitulo.SizeF = New System.Drawing.SizeF(642.0!, 25.0!)
        Me.xrLblTitulo.Text = "Cascatinha Country Club"
        Me.xrLblTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblSubTitulo
        '
        Me.xrLblSubTitulo.Dpi = 100.0!
        Me.xrLblSubTitulo.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblSubTitulo.LocationFloat = New DevExpress.Utils.PointFloat(125.0!, 32.0!)
        Me.xrLblSubTitulo.Name = "xrLblSubTitulo"
        Me.xrLblSubTitulo.SizeF = New System.Drawing.SizeF(642.0!, 20.0!)
        Me.xrLblSubTitulo.Text = "Recebimentos Classe Financeira x Forma Pagamento Período -"
        Me.xrLblSubTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'imgLogo
        '
        Me.imgLogo.Dpi = 100.0!
        Me.imgLogo.Image = CType(resources.GetObject("imgLogo.Image"), System.Drawing.Image)
        Me.imgLogo.LocationFloat = New DevExpress.Utils.PointFloat(5.0!, 0!)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.SizeF = New System.Drawing.SizeF(87.0!, 87.0!)
        Me.imgLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'prmSaldo
        '
        Me.prmSaldo.Description = "Saldo"
        Me.prmSaldo.Name = "prmSaldo"
        Me.prmSaldo.Type = GetType(Decimal)
        Me.prmSaldo.ValueInfo = "0"
        Me.prmSaldo.Visible = False
        '
        'prmControle
        '
        Me.prmControle.Description = "Controle"
        Me.prmControle.Name = "prmControle"
        Me.prmControle.Type = GetType(Integer)
        Me.prmControle.ValueInfo = "0"
        Me.prmControle.Visible = False
        '
        'prmAbertura
        '
        Me.prmAbertura.Description = "Abertura"
        Me.prmAbertura.Name = "prmAbertura"
        Me.prmAbertura.Type = GetType(Decimal)
        Me.prmAbertura.ValueInfo = "0"
        Me.prmAbertura.Visible = False
        '
        'prmEntradas
        '
        Me.prmEntradas.Description = "Total Entrada"
        Me.prmEntradas.Name = "prmEntradas"
        Me.prmEntradas.Type = GetType(Decimal)
        Me.prmEntradas.ValueInfo = "0"
        Me.prmEntradas.Visible = False
        '
        'prmDataCaixa
        '
        Me.prmDataCaixa.Description = "Data Caixa"
        Me.prmDataCaixa.Name = "prmDataCaixa"
        Me.prmDataCaixa.Visible = False
        '
        'prmNomeCaixa
        '
        Me.prmNomeCaixa.Description = "Nome Caixa"
        Me.prmNomeCaixa.Name = "prmNomeCaixa"
        Me.prmNomeCaixa.Visible = False
        '
        'prmHoraAbertura
        '
        Me.prmHoraAbertura.Description = "Hora Abertura"
        Me.prmHoraAbertura.Name = "prmHoraAbertura"
        Me.prmHoraAbertura.Visible = False
        '
        'prmHoraFechamento
        '
        Me.prmHoraFechamento.Description = "Hora Fechamento"
        Me.prmHoraFechamento.Name = "prmHoraFechamento"
        Me.prmHoraFechamento.Visible = False
        '
        'prmSaidas
        '
        Me.prmSaidas.Description = "Total Saída"
        Me.prmSaidas.Name = "prmSaidas"
        Me.prmSaidas.Type = GetType(Decimal)
        Me.prmSaidas.ValueInfo = "0"
        Me.prmSaidas.Visible = False
        '
        'prmFechamento
        '
        Me.prmFechamento.Description = "Fechamento"
        Me.prmFechamento.Name = "prmFechamento"
        Me.prmFechamento.Type = GetType(Decimal)
        Me.prmFechamento.ValueInfo = "0"
        Me.prmFechamento.Visible = False
        '
        'prmSituacaoCaixa
        '
        Me.prmSituacaoCaixa.Description = "Situação Caixa"
        Me.prmSituacaoCaixa.Name = "prmSituacaoCaixa"
        Me.prmSituacaoCaixa.Visible = False
        '
        'prmResponsavelAceite
        '
        Me.prmResponsavelAceite.Description = "Responsável Aceite"
        Me.prmResponsavelAceite.Name = "prmResponsavelAceite"
        Me.prmResponsavelAceite.Visible = False
        '
        'prmObservacao
        '
        Me.prmObservacao.Description = "Observação"
        Me.prmObservacao.Name = "prmObservacao"
        Me.prmObservacao.Visible = False
        '
        'PageHeader
        '
        Me.PageHeader.Dpi = 100.0!
        Me.PageHeader.HeightF = 0!
        Me.PageHeader.Name = "PageHeader"
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLineRodape, Me.xrLblDataImpressao, Me.xrPageInfoPagina, Me.xrLblVersao})
        Me.PageFooter.Dpi = 100.0!
        Me.PageFooter.HeightF = 25.0!
        Me.PageFooter.Name = "PageFooter"
        '
        'xrLineRodape
        '
        Me.xrLineRodape.Dpi = 100.0!
        Me.xrLineRodape.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrLineRodape.Name = "xrLineRodape"
        Me.xrLineRodape.SizeF = New System.Drawing.SizeF(767.0002!, 2.0!)
        '
        'xrLblDataImpressao
        '
        Me.xrLblDataImpressao.Dpi = 100.0!
        Me.xrLblDataImpressao.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDataImpressao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 4.999987!)
        Me.xrLblDataImpressao.Name = "xrLblDataImpressao"
        Me.xrLblDataImpressao.SizeF = New System.Drawing.SizeF(238.5417!, 14.0!)
        Me.xrLblDataImpressao.StylePriority.UseFont = False
        '
        'xrPageInfoPagina
        '
        Me.xrPageInfoPagina.Dpi = 100.0!
        Me.xrPageInfoPagina.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrPageInfoPagina.Format = "Página : {0} / {1}"
        Me.xrPageInfoPagina.LocationFloat = New DevExpress.Utils.PointFloat(238.5417!, 5.0!)
        Me.xrPageInfoPagina.Name = "xrPageInfoPagina"
        Me.xrPageInfoPagina.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        Me.xrPageInfoPagina.StylePriority.UseFont = False
        Me.xrPageInfoPagina.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblVersao
        '
        Me.xrLblVersao.Dpi = 100.0!
        Me.xrLblVersao.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblVersao.LocationFloat = New DevExpress.Utils.PointFloat(627.0002!, 5.0!)
        Me.xrLblVersao.Name = "xrLblVersao"
        Me.xrLblVersao.SizeF = New System.Drawing.SizeF(140.0!, 14.0!)
        Me.xrLblVersao.StylePriority.UseFont = False
        Me.xrLblVersao.Text = "Versão : 26.06.01"
        Me.xrLblVersao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblTotalQtdeMesGeral, Me.xrLblTotalQtdeMes, Me.xrLblTotalAnterior, Me.XrLabel14, Me.XrLabel13, Me.XrLabel12, Me.xrLblTotalMes, Me.xrLblTotalGeral, Me.xrLblTotalAtraso, Me.xrLblTotalQtdeMesAtraso, Me.xrLblTotalCaixaTexto, Me.XrLabel1, Me.XrLabel2, Me.XrLabel3, Me.XrLabel4, Me.XrLabel5, Me.xrLblTotalQtdeMesAnterior})
        Me.ReportFooter.Dpi = 100.0!
        Me.ReportFooter.HeightF = 46.0!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'xrLblTotalMes
        '
        Me.xrLblTotalMes.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalMes.Dpi = 100.0!
        Me.xrLblTotalMes.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalMes.LocationFloat = New DevExpress.Utils.PointFloat(404.375!, 32.0!)
        Me.xrLblTotalMes.Name = "xrLblTotalMes"
        Me.xrLblTotalMes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalMes.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblTotalMes.StylePriority.UseBackColor = False
        Me.xrLblTotalMes.StylePriority.UseFont = False
        Me.xrLblTotalMes.StylePriority.UsePadding = False
        XrSummary12.FormatString = "{0:N2}"
        XrSummary12.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalMes.Summary = XrSummary12
        Me.xrLblTotalMes.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalGeral
        '
        Me.xrLblTotalGeral.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalGeral.Dpi = 100.0!
        Me.xrLblTotalGeral.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalGeral.LocationFloat = New DevExpress.Utils.PointFloat(646.125!, 32.0!)
        Me.xrLblTotalGeral.Name = "xrLblTotalGeral"
        Me.xrLblTotalGeral.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalGeral.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblTotalGeral.StylePriority.UseBackColor = False
        Me.xrLblTotalGeral.StylePriority.UseFont = False
        Me.xrLblTotalGeral.StylePriority.UsePadding = False
        XrSummary13.FormatString = "{0:N2}"
        XrSummary13.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalGeral.Summary = XrSummary13
        Me.xrLblTotalGeral.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalAtraso
        '
        Me.xrLblTotalAtraso.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalAtraso.Dpi = 100.0!
        Me.xrLblTotalAtraso.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalAtraso.LocationFloat = New DevExpress.Utils.PointFloat(525.25!, 32.0!)
        Me.xrLblTotalAtraso.Name = "xrLblTotalAtraso"
        Me.xrLblTotalAtraso.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalAtraso.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblTotalAtraso.StylePriority.UseBackColor = False
        Me.xrLblTotalAtraso.StylePriority.UseFont = False
        Me.xrLblTotalAtraso.StylePriority.UsePadding = False
        XrSummary14.FormatString = "{0:N2}"
        XrSummary14.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalAtraso.Summary = XrSummary14
        Me.xrLblTotalAtraso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalQtdeMesAtraso
        '
        Me.xrLblTotalQtdeMesAtraso.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalQtdeMesAtraso.Dpi = 100.0!
        Me.xrLblTotalQtdeMesAtraso.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalQtdeMesAtraso.LocationFloat = New DevExpress.Utils.PointFloat(606.25!, 32.0!)
        Me.xrLblTotalQtdeMesAtraso.Name = "xrLblTotalQtdeMesAtraso"
        Me.xrLblTotalQtdeMesAtraso.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalQtdeMesAtraso.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.xrLblTotalQtdeMesAtraso.StylePriority.UseBackColor = False
        Me.xrLblTotalQtdeMesAtraso.StylePriority.UseFont = False
        Me.xrLblTotalQtdeMesAtraso.StylePriority.UsePadding = False
        XrSummary15.FormatString = "{0:#,#}"
        XrSummary15.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalQtdeMesAtraso.Summary = XrSummary15
        Me.xrLblTotalQtdeMesAtraso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalCaixaTexto
        '
        Me.xrLblTotalCaixaTexto.Dpi = 100.0!
        Me.xrLblTotalCaixaTexto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalCaixaTexto.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrLblTotalCaixaTexto.Name = "xrLblTotalCaixaTexto"
        Me.xrLblTotalCaixaTexto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalCaixaTexto.SizeF = New System.Drawing.SizeF(767.0!, 18.0!)
        Me.xrLblTotalCaixaTexto.StylePriority.UseFont = False
        Me.xrLblTotalCaixaTexto.StylePriority.UsePadding = False
        Me.xrLblTotalCaixaTexto.Text = "Totais"
        Me.xrLblTotalCaixaTexto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel1
        '
        Me.XrLabel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(404.375!, 18.0!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.XrLabel1.StylePriority.UseBackColor = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UsePadding = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "No mês"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel2
        '
        Me.XrLabel2.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel2.Dpi = 100.0!
        Me.XrLabel2.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(646.125!, 18.0!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.XrLabel2.StylePriority.UseBackColor = False
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UsePadding = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "Total"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel3
        '
        Me.XrLabel3.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel3.Dpi = 100.0!
        Me.XrLabel3.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(525.25!, 18.0!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.XrLabel3.StylePriority.UseBackColor = False
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UsePadding = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        Me.XrLabel3.Text = "Atraso"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel4
        '
        Me.XrLabel4.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel4.Dpi = 100.0!
        Me.XrLabel4.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(606.25!, 18.0!)
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.XrLabel4.StylePriority.UseBackColor = False
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.StylePriority.UsePadding = False
        Me.XrLabel4.StylePriority.UseTextAlignment = False
        Me.XrLabel4.Text = "Qtde"
        Me.XrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel5
        '
        Me.XrLabel5.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel5.Dpi = 100.0!
        Me.XrLabel5.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(364.5!, 18.0!)
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.XrLabel5.StylePriority.UseBackColor = False
        Me.XrLabel5.StylePriority.UseFont = False
        Me.XrLabel5.StylePriority.UsePadding = False
        Me.XrLabel5.StylePriority.UseTextAlignment = False
        Me.XrLabel5.Text = "Qtde"
        Me.XrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'xrLblTotalQtdeMesAnterior
        '
        Me.xrLblTotalQtdeMesAnterior.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalQtdeMesAnterior.Dpi = 100.0!
        Me.xrLblTotalQtdeMesAnterior.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalQtdeMesAnterior.LocationFloat = New DevExpress.Utils.PointFloat(364.5!, 32.0!)
        Me.xrLblTotalQtdeMesAnterior.Name = "xrLblTotalQtdeMesAnterior"
        Me.xrLblTotalQtdeMesAnterior.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalQtdeMesAnterior.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.xrLblTotalQtdeMesAnterior.StylePriority.UseBackColor = False
        Me.xrLblTotalQtdeMesAnterior.StylePriority.UseFont = False
        Me.xrLblTotalQtdeMesAnterior.StylePriority.UsePadding = False
        XrSummary16.FormatString = "{0:#}"
        XrSummary16.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalQtdeMesAnterior.Summary = XrSummary16
        Me.xrLblTotalQtdeMesAnterior.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel7
        '
        Me.XrLabel7.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel7.Dpi = 100.0!
        Me.XrLabel7.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel7.LocationFloat = New DevExpress.Utils.PointFloat(364.5!, 94.20833!)
        Me.XrLabel7.Name = "XrLabel7"
        Me.XrLabel7.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel7.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.XrLabel7.StylePriority.UseBackColor = False
        Me.XrLabel7.StylePriority.UseFont = False
        Me.XrLabel7.StylePriority.UsePadding = False
        Me.XrLabel7.Text = "Qtde"
        Me.XrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel8
        '
        Me.XrLabel8.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel8.Dpi = 100.0!
        Me.XrLabel8.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel8.LocationFloat = New DevExpress.Utils.PointFloat(404.375!, 94.20833!)
        Me.XrLabel8.Name = "XrLabel8"
        Me.XrLabel8.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel8.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.XrLabel8.StylePriority.UseBackColor = False
        Me.XrLabel8.StylePriority.UseFont = False
        Me.XrLabel8.StylePriority.UsePadding = False
        Me.XrLabel8.Text = "No mês"
        Me.XrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel9
        '
        Me.XrLabel9.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel9.Dpi = 100.0!
        Me.XrLabel9.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel9.LocationFloat = New DevExpress.Utils.PointFloat(485.375!, 94.20833!)
        Me.XrLabel9.Name = "XrLabel9"
        Me.XrLabel9.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel9.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.XrLabel9.StylePriority.UseBackColor = False
        Me.XrLabel9.StylePriority.UseFont = False
        Me.XrLabel9.StylePriority.UsePadding = False
        Me.XrLabel9.Text = "Qtde"
        Me.XrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel10
        '
        Me.XrLabel10.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel10.Dpi = 100.0!
        Me.XrLabel10.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel10.LocationFloat = New DevExpress.Utils.PointFloat(606.25!, 94.20834!)
        Me.XrLabel10.Name = "XrLabel10"
        Me.XrLabel10.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel10.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.XrLabel10.StylePriority.UseBackColor = False
        Me.XrLabel10.StylePriority.UseFont = False
        Me.XrLabel10.StylePriority.UsePadding = False
        Me.XrLabel10.Text = "Qtde"
        Me.XrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel11
        '
        Me.XrLabel11.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel11.Dpi = 100.0!
        Me.XrLabel11.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel11.LocationFloat = New DevExpress.Utils.PointFloat(727.125!, 94.20833!)
        Me.XrLabel11.Name = "XrLabel11"
        Me.XrLabel11.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel11.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.XrLabel11.StylePriority.UseBackColor = False
        Me.XrLabel11.StylePriority.UseFont = False
        Me.XrLabel11.StylePriority.UsePadding = False
        Me.XrLabel11.Text = "Qtde"
        Me.XrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel12
        '
        Me.XrLabel12.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel12.Dpi = 100.0!
        Me.XrLabel12.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel12.LocationFloat = New DevExpress.Utils.PointFloat(283.5!, 18.00001!)
        Me.XrLabel12.Name = "XrLabel12"
        Me.XrLabel12.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel12.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.XrLabel12.StylePriority.UseBackColor = False
        Me.XrLabel12.StylePriority.UseFont = False
        Me.XrLabel12.StylePriority.UsePadding = False
        Me.XrLabel12.StylePriority.UseTextAlignment = False
        Me.XrLabel12.Text = "Mês Anterior"
        Me.XrLabel12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel13
        '
        Me.XrLabel13.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel13.Dpi = 100.0!
        Me.XrLabel13.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel13.LocationFloat = New DevExpress.Utils.PointFloat(485.375!, 18.0!)
        Me.XrLabel13.Name = "XrLabel13"
        Me.XrLabel13.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel13.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.XrLabel13.StylePriority.UseBackColor = False
        Me.XrLabel13.StylePriority.UseFont = False
        Me.XrLabel13.StylePriority.UsePadding = False
        Me.XrLabel13.StylePriority.UseTextAlignment = False
        Me.XrLabel13.Text = "Qtde"
        Me.XrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel14
        '
        Me.XrLabel14.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel14.Dpi = 100.0!
        Me.XrLabel14.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel14.LocationFloat = New DevExpress.Utils.PointFloat(727.125!, 18.0!)
        Me.XrLabel14.Name = "XrLabel14"
        Me.XrLabel14.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel14.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.XrLabel14.StylePriority.UseBackColor = False
        Me.XrLabel14.StylePriority.UseFont = False
        Me.XrLabel14.StylePriority.UsePadding = False
        Me.XrLabel14.StylePriority.UseTextAlignment = False
        Me.XrLabel14.Text = "Qtde"
        Me.XrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'xrLblTotalAnterior
        '
        Me.xrLblTotalAnterior.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalAnterior.Dpi = 100.0!
        Me.xrLblTotalAnterior.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalAnterior.LocationFloat = New DevExpress.Utils.PointFloat(283.5!, 32.0!)
        Me.xrLblTotalAnterior.Name = "xrLblTotalAnterior"
        Me.xrLblTotalAnterior.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalAnterior.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblTotalAnterior.StylePriority.UseBackColor = False
        Me.xrLblTotalAnterior.StylePriority.UseFont = False
        Me.xrLblTotalAnterior.StylePriority.UsePadding = False
        XrSummary11.FormatString = "{0:N2}"
        XrSummary11.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalAnterior.Summary = XrSummary11
        Me.xrLblTotalAnterior.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalQtdeMes
        '
        Me.xrLblTotalQtdeMes.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalQtdeMes.Dpi = 100.0!
        Me.xrLblTotalQtdeMes.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalQtdeMes.LocationFloat = New DevExpress.Utils.PointFloat(485.375!, 32.0!)
        Me.xrLblTotalQtdeMes.Name = "xrLblTotalQtdeMes"
        Me.xrLblTotalQtdeMes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalQtdeMes.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.xrLblTotalQtdeMes.StylePriority.UseBackColor = False
        Me.xrLblTotalQtdeMes.StylePriority.UseFont = False
        Me.xrLblTotalQtdeMes.StylePriority.UsePadding = False
        XrSummary10.FormatString = "{0:#}"
        XrSummary10.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalQtdeMes.Summary = XrSummary10
        Me.xrLblTotalQtdeMes.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalQtdeMesGeral
        '
        Me.xrLblTotalQtdeMesGeral.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalQtdeMesGeral.Dpi = 100.0!
        Me.xrLblTotalQtdeMesGeral.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalQtdeMesGeral.LocationFloat = New DevExpress.Utils.PointFloat(727.125!, 32.0!)
        Me.xrLblTotalQtdeMesGeral.Name = "xrLblTotalQtdeMesGeral"
        Me.xrLblTotalQtdeMesGeral.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalQtdeMesGeral.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.xrLblTotalQtdeMesGeral.StylePriority.UseBackColor = False
        Me.xrLblTotalQtdeMesGeral.StylePriority.UseFont = False
        Me.xrLblTotalQtdeMesGeral.StylePriority.UsePadding = False
        XrSummary9.FormatString = "{0:#}"
        XrSummary9.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalQtdeMesGeral.Summary = XrSummary9
        Me.xrLblTotalQtdeMesGeral.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotal
        '
        Me.xrLblTotal.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotal.CanGrow = False
        Me.xrLblTotal.Dpi = 100.0!
        Me.xrLblTotal.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotal.LocationFloat = New DevExpress.Utils.PointFloat(643.6249!, 0!)
        Me.xrLblTotal.Name = "xrLblTotal"
        Me.xrLblTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotal.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblTotal.StylePriority.UseBackColor = False
        Me.xrLblTotal.StylePriority.UseFont = False
        Me.xrLblTotal.StylePriority.UsePadding = False
        Me.xrLblTotal.StylePriority.UseTextAlignment = False
        XrSummary1.FormatString = "{0:n2}"
        Me.xrLblTotal.Summary = XrSummary1
        Me.xrLblTotal.Tag = "DataVencimento"
        Me.xrLblTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblTotal.WordWrap = False
        '
        'xrLblQtdeMesAtraso
        '
        Me.xrLblQtdeMesAtraso.BackColor = System.Drawing.Color.Transparent
        Me.xrLblQtdeMesAtraso.CanGrow = False
        Me.xrLblQtdeMesAtraso.Dpi = 100.0!
        Me.xrLblQtdeMesAtraso.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblQtdeMesAtraso.LocationFloat = New DevExpress.Utils.PointFloat(603.7499!, 0!)
        Me.xrLblQtdeMesAtraso.Name = "xrLblQtdeMesAtraso"
        Me.xrLblQtdeMesAtraso.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblQtdeMesAtraso.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.xrLblQtdeMesAtraso.StylePriority.UseBackColor = False
        Me.xrLblQtdeMesAtraso.StylePriority.UseFont = False
        Me.xrLblQtdeMesAtraso.StylePriority.UsePadding = False
        Me.xrLblQtdeMesAtraso.StylePriority.UseTextAlignment = False
        XrSummary2.FormatString = "{0:n2}"
        XrSummary2.Func = DevExpress.XtraReports.UI.SummaryFunc.Count
        Me.xrLblQtdeMesAtraso.Summary = XrSummary2
        Me.xrLblQtdeMesAtraso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblQtdeMesAtraso.WordWrap = False
        '
        'xrLblMesAtraso
        '
        Me.xrLblMesAtraso.BackColor = System.Drawing.Color.Transparent
        Me.xrLblMesAtraso.CanGrow = False
        Me.xrLblMesAtraso.Dpi = 100.0!
        Me.xrLblMesAtraso.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblMesAtraso.LocationFloat = New DevExpress.Utils.PointFloat(522.7499!, 0!)
        Me.xrLblMesAtraso.Name = "xrLblMesAtraso"
        Me.xrLblMesAtraso.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblMesAtraso.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblMesAtraso.StylePriority.UseBackColor = False
        Me.xrLblMesAtraso.StylePriority.UseFont = False
        Me.xrLblMesAtraso.StylePriority.UsePadding = False
        XrSummary3.FormatString = "{0:n2}"
        Me.xrLblMesAtraso.Summary = XrSummary3
        Me.xrLblMesAtraso.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblMesAtraso.WordWrap = False
        '
        'xrLblMesAtual
        '
        Me.xrLblMesAtual.BackColor = System.Drawing.Color.Transparent
        Me.xrLblMesAtual.CanGrow = False
        Me.xrLblMesAtual.Dpi = 100.0!
        Me.xrLblMesAtual.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblMesAtual.LocationFloat = New DevExpress.Utils.PointFloat(401.8749!, 0!)
        Me.xrLblMesAtual.Name = "xrLblMesAtual"
        Me.xrLblMesAtual.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblMesAtual.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblMesAtual.StylePriority.UseBackColor = False
        Me.xrLblMesAtual.StylePriority.UseFont = False
        Me.xrLblMesAtual.StylePriority.UsePadding = False
        XrSummary4.FormatString = "{0:n2}"
        Me.xrLblMesAtual.Summary = XrSummary4
        Me.xrLblMesAtual.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblMesAtual.WordWrap = False
        '
        'xrLblQtdeMesAnterior
        '
        Me.xrLblQtdeMesAnterior.BackColor = System.Drawing.Color.Transparent
        Me.xrLblQtdeMesAnterior.CanGrow = False
        Me.xrLblQtdeMesAnterior.Dpi = 100.0!
        Me.xrLblQtdeMesAnterior.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblQtdeMesAnterior.LocationFloat = New DevExpress.Utils.PointFloat(361.9999!, 0!)
        Me.xrLblQtdeMesAnterior.Name = "xrLblQtdeMesAnterior"
        Me.xrLblQtdeMesAnterior.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblQtdeMesAnterior.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.xrLblQtdeMesAnterior.StylePriority.UseBackColor = False
        Me.xrLblQtdeMesAnterior.StylePriority.UseFont = False
        Me.xrLblQtdeMesAnterior.StylePriority.UsePadding = False
        XrSummary5.FormatString = "{0:#,#}"
        XrSummary5.Func = DevExpress.XtraReports.UI.SummaryFunc.Count
        Me.xrLblQtdeMesAnterior.Summary = XrSummary5
        Me.xrLblQtdeMesAnterior.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblQtdeMesAnterior.WordWrap = False
        '
        'xrLblNomeClasse
        '
        Me.xrLblNomeClasse.BackColor = System.Drawing.Color.Transparent
        Me.xrLblNomeClasse.CanGrow = False
        Me.xrLblNomeClasse.Dpi = 100.0!
        Me.xrLblNomeClasse.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblNomeClasse.LocationFloat = New DevExpress.Utils.PointFloat(59.49988!, 0!)
        Me.xrLblNomeClasse.Name = "xrLblNomeClasse"
        Me.xrLblNomeClasse.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblNomeClasse.SizeF = New System.Drawing.SizeF(221.5!, 14.0!)
        Me.xrLblNomeClasse.StylePriority.UseBackColor = False
        Me.xrLblNomeClasse.StylePriority.UseFont = False
        Me.xrLblNomeClasse.StylePriority.UsePadding = False
        Me.xrLblNomeClasse.WordWrap = False
        '
        'xrLblCodClasse
        '
        Me.xrLblCodClasse.BackColor = System.Drawing.Color.Transparent
        Me.xrLblCodClasse.CanGrow = False
        Me.xrLblCodClasse.Dpi = 100.0!
        Me.xrLblCodClasse.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblCodClasse.LocationFloat = New DevExpress.Utils.PointFloat(2.499878!, 0!)
        Me.xrLblCodClasse.Name = "xrLblCodClasse"
        Me.xrLblCodClasse.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblCodClasse.SizeF = New System.Drawing.SizeF(57.0!, 14.0!)
        Me.xrLblCodClasse.StylePriority.UseBackColor = False
        Me.xrLblCodClasse.StylePriority.UseFont = False
        Me.xrLblCodClasse.StylePriority.UsePadding = False
        Me.xrLblCodClasse.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.xrLblCodClasse.WordWrap = False
        '
        'xrLblMesAnterior
        '
        Me.xrLblMesAnterior.BackColor = System.Drawing.Color.Transparent
        Me.xrLblMesAnterior.CanGrow = False
        Me.xrLblMesAnterior.Dpi = 100.0!
        Me.xrLblMesAnterior.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblMesAnterior.LocationFloat = New DevExpress.Utils.PointFloat(280.9999!, 0!)
        Me.xrLblMesAnterior.Name = "xrLblMesAnterior"
        Me.xrLblMesAnterior.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblMesAnterior.SizeF = New System.Drawing.SizeF(81.0!, 14.0!)
        Me.xrLblMesAnterior.StylePriority.UseBackColor = False
        Me.xrLblMesAnterior.StylePriority.UseFont = False
        Me.xrLblMesAnterior.StylePriority.UsePadding = False
        XrSummary6.FormatString = "{0:n2}"
        Me.xrLblMesAnterior.Summary = XrSummary6
        Me.xrLblMesAnterior.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblMesAnterior.WordWrap = False
        '
        'xrLblQtdeTotal
        '
        Me.xrLblQtdeTotal.BackColor = System.Drawing.Color.Transparent
        Me.xrLblQtdeTotal.CanGrow = False
        Me.xrLblQtdeTotal.Dpi = 100.0!
        Me.xrLblQtdeTotal.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblQtdeTotal.LocationFloat = New DevExpress.Utils.PointFloat(724.6251!, 0!)
        Me.xrLblQtdeTotal.Name = "xrLblQtdeTotal"
        Me.xrLblQtdeTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblQtdeTotal.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.xrLblQtdeTotal.StylePriority.UseBackColor = False
        Me.xrLblQtdeTotal.StylePriority.UseFont = False
        Me.xrLblQtdeTotal.StylePriority.UsePadding = False
        XrSummary7.FormatString = "{0:#,#}"
        XrSummary7.Func = DevExpress.XtraReports.UI.SummaryFunc.Count
        Me.xrLblQtdeTotal.Summary = XrSummary7
        Me.xrLblQtdeTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblQtdeTotal.WordWrap = False
        '
        'xrLblQtdeMesAtual
        '
        Me.xrLblQtdeMesAtual.BackColor = System.Drawing.Color.Transparent
        Me.xrLblQtdeMesAtual.CanGrow = False
        Me.xrLblQtdeMesAtual.Dpi = 100.0!
        Me.xrLblQtdeMesAtual.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblQtdeMesAtual.LocationFloat = New DevExpress.Utils.PointFloat(482.8749!, 0!)
        Me.xrLblQtdeMesAtual.Name = "xrLblQtdeMesAtual"
        Me.xrLblQtdeMesAtual.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblQtdeMesAtual.SizeF = New System.Drawing.SizeF(39.875!, 14.0!)
        Me.xrLblQtdeMesAtual.StylePriority.UseBackColor = False
        Me.xrLblQtdeMesAtual.StylePriority.UseFont = False
        Me.xrLblQtdeMesAtual.StylePriority.UsePadding = False
        XrSummary8.FormatString = "{0:#,#}"
        XrSummary8.Func = DevExpress.XtraReports.UI.SummaryFunc.Count
        Me.xrLblQtdeMesAtual.Summary = XrSummary8
        Me.xrLblQtdeMesAtual.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblQtdeMesAtual.WordWrap = False
        '
        'xrRelatorioFinanceiroClasseMesPagamento
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.ReportHeader, Me.Detail, Me.ReportFooter, Me.PageFooter, Me.BottomMargin})
        Me.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.Margins = New System.Drawing.Printing.Margins(30, 30, 25, 25)
        Me.PageHeight = 1169
        Me.PageWidth = 827
        Me.PaperKind = System.Drawing.Printing.PaperKind.A4
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.prmDataCaixa, Me.prmNomeCaixa, Me.prmResponsavelAceite, Me.prmHoraAbertura, Me.prmHoraFechamento, Me.prmSituacaoCaixa, Me.prmEntradas, Me.prmSaidas, Me.prmSaldo, Me.prmObservacao, Me.prmAbertura, Me.prmFechamento, Me.prmControle})
        Me.Version = "16.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    ' Bands
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents GroupFooterTotal As DevExpress.XtraReports.UI.GroupFooterBand

    ' ReportHeader
    Friend WithEvents xrLblTitulo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblSubTitulo As DevExpress.XtraReports.UI.XRLabel
    Public WithEvents imgLogo As DevExpress.XtraReports.UI.XRPictureBox

    ' GroupHeaderColunas — cabeçalhos das colunas
    Friend WithEvents xrLblColCod As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColNomeProprietario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblMesAtraso2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColVencimento As DevExpress.XtraReports.UI.XRLabel

    ' GroupFooterTotal — totais
    Friend WithEvents xrLblTotalCaixaTexto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalMes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalQtdeMesAtraso As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalAtraso As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalGeral As DevExpress.XtraReports.UI.XRLabel

    ' PageFooter
    Friend WithEvents xrLblDataImpressao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrPageInfoPagina As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents xrLblVersao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLineRodape As DevExpress.XtraReports.UI.XRLine

    ' Parâmetros
    Friend WithEvents prmDataCaixa As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmNomeCaixa As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmResponsavelAceite As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmHoraAbertura As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmHoraFechamento As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmSituacaoCaixa As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmEntradas As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmSaidas As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmSaldo As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmObservacao As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmAbertura As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmFechamento As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmControle As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents XrLabel5 As XRLabel
    Friend WithEvents XrLabel4 As XRLabel
    Friend WithEvents XrLabel3 As XRLabel
    Friend WithEvents XrLabel2 As XRLabel
    Friend WithEvents XrLabel1 As XRLabel
    Friend WithEvents xrLblTotalQtdeMesAnterior As XRLabel
    Friend WithEvents xrLblFiltro As XRLabel
    Friend WithEvents XrLabel7 As XRLabel
    Friend WithEvents XrLabel11 As XRLabel
    Friend WithEvents XrLabel10 As XRLabel
    Friend WithEvents XrLabel9 As XRLabel
    Friend WithEvents XrLabel8 As XRLabel
    Friend WithEvents XrLabel14 As XRLabel
    Friend WithEvents XrLabel13 As XRLabel
    Friend WithEvents XrLabel12 As XRLabel
    Friend WithEvents xrLblTotalQtdeMesGeral As XRLabel
    Friend WithEvents xrLblTotalQtdeMes As XRLabel
    Friend WithEvents xrLblTotalAnterior As XRLabel
    Friend WithEvents xrLblTotal As XRLabel
    Friend WithEvents xrLblQtdeMesAtraso As XRLabel
    Friend WithEvents xrLblMesAtraso As XRLabel
    Friend WithEvents xrLblMesAtual As XRLabel
    Friend WithEvents xrLblQtdeMesAnterior As XRLabel
    Friend WithEvents xrLblNomeClasse As XRLabel
    Friend WithEvents xrLblCodClasse As XRLabel
    Friend WithEvents xrLblMesAnterior As XRLabel
    Friend WithEvents xrLblQtdeTotal As XRLabel
    Friend WithEvents xrLblQtdeMesAtual As XRLabel
End Class
