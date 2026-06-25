Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraReports.Parameters
Imports System.Drawing
Imports System.Drawing.Printing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrRelatorioMovimentoCaixaGeral
    Inherits DevExpress.XtraReports.UI.XtraReport

    'O Designer requer esta variável.
    Private components As System.ComponentModel.IContainer

    'NOTA: o procedimento a seguir é exigido pelo Designer.
    'Pode ser modificado utilizando o Designer.  
    'Não o modifique utilizando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrRelatorioMovimentoCaixaGeral))
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary3 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary4 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary5 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.xrLblDetDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetFormaPgto = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetHora = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetCod = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetNomeProprietario = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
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
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.XrLine1 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrPictureBox2 = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.XrLabel7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel8 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrSubFormaPgtoMultipla = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrSubTaxas = New DevExpress.XtraReports.UI.XRSubreport()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.xrLineRodape = New DevExpress.XtraReports.UI.XRLine()
        Me.xrLblDataImpressao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrPageInfoPagina = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.xrLblVersao = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeaderColunas = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.lbDataCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNomeCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColFormaPgto = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColHora = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColCod = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColNomeProprietario = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooterTotal = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalCaixaTexto = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmResponsavelAceite = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prmObservacao = New DevExpress.XtraReports.Parameters.Parameter()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblDetDescricao, Me.xrLblDetVencimento, Me.xrLblDetValor, Me.xrLblDetJuros, Me.xrLblDetDesc, Me.xrLblDetValorPago, Me.xrLblDetFormaPgto, Me.xrLblDetHora, Me.xrLblDetCod, Me.xrLblDetNomeProprietario})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 14.0!
        Me.Detail.Name = "Detail"
        '
        'xrLblDetDescricao
        '
        Me.xrLblDetDescricao.Dpi = 100.0!
        Me.xrLblDetDescricao.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetDescricao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrLblDetDescricao.Name = "xrLblDetDescricao"
        Me.xrLblDetDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetDescricao.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        Me.xrLblDetDescricao.StylePriority.UseFont = False
        Me.xrLblDetDescricao.StylePriority.UsePadding = False
        Me.xrLblDetDescricao.Tag = "Descricao"
        '
        'xrLblDetVencimento
        '
        Me.xrLblDetVencimento.Dpi = 100.0!
        Me.xrLblDetVencimento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetVencimento.LocationFloat = New DevExpress.Utils.PointFloat(300.0!, 0!)
        Me.xrLblDetVencimento.Name = "xrLblDetVencimento"
        Me.xrLblDetVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetVencimento.SizeF = New System.Drawing.SizeF(81.45834!, 14.0!)
        Me.xrLblDetVencimento.StylePriority.UseFont = False
        Me.xrLblDetVencimento.StylePriority.UsePadding = False
        Me.xrLblDetVencimento.StylePriority.UseTextAlignment = False
        Me.xrLblDetVencimento.Tag = "DataVencimento"
        Me.xrLblDetVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrLblDetValor
        '
        Me.xrLblDetValor.Dpi = 100.0!
        Me.xrLblDetValor.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetValor.LocationFloat = New DevExpress.Utils.PointFloat(381.4583!, 0!)
        Me.xrLblDetValor.Name = "xrLblDetValor"
        Me.xrLblDetValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetValor.SizeF = New System.Drawing.SizeF(78.54166!, 14.0!)
        Me.xrLblDetValor.StylePriority.UseFont = False
        Me.xrLblDetValor.StylePriority.UsePadding = False
        Me.xrLblDetValor.Tag = "Valor"
        Me.xrLblDetValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetJuros
        '
        Me.xrLblDetJuros.Dpi = 100.0!
        Me.xrLblDetJuros.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetJuros.LocationFloat = New DevExpress.Utils.PointFloat(460.0!, 0!)
        Me.xrLblDetJuros.Name = "xrLblDetJuros"
        Me.xrLblDetJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetJuros.SizeF = New System.Drawing.SizeF(56.04163!, 14.0!)
        Me.xrLblDetJuros.StylePriority.UseFont = False
        Me.xrLblDetJuros.StylePriority.UsePadding = False
        Me.xrLblDetJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetDesc
        '
        Me.xrLblDetDesc.Dpi = 100.0!
        Me.xrLblDetDesc.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetDesc.LocationFloat = New DevExpress.Utils.PointFloat(516.0416!, 0!)
        Me.xrLblDetDesc.Name = "xrLblDetDesc"
        Me.xrLblDetDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetDesc.SizeF = New System.Drawing.SizeF(55.625!, 14.0!)
        Me.xrLblDetDesc.StylePriority.UseFont = False
        Me.xrLblDetDesc.StylePriority.UsePadding = False
        Me.xrLblDetDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetValorPago
        '
        Me.xrLblDetValorPago.Dpi = 100.0!
        Me.xrLblDetValorPago.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetValorPago.LocationFloat = New DevExpress.Utils.PointFloat(571.6666!, 0!)
        Me.xrLblDetValorPago.Name = "xrLblDetValorPago"
        Me.xrLblDetValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetValorPago.SizeF = New System.Drawing.SizeF(93.33337!, 14.0!)
        Me.xrLblDetValorPago.StylePriority.UseFont = False
        Me.xrLblDetValorPago.StylePriority.UsePadding = False
        Me.xrLblDetValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetFormaPgto
        '
        Me.xrLblDetFormaPgto.Dpi = 100.0!
        Me.xrLblDetFormaPgto.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetFormaPgto.LocationFloat = New DevExpress.Utils.PointFloat(665.0!, 0!)
        Me.xrLblDetFormaPgto.Name = "xrLblDetFormaPgto"
        Me.xrLblDetFormaPgto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetFormaPgto.SizeF = New System.Drawing.SizeF(125.0!, 14.0!)
        Me.xrLblDetFormaPgto.StylePriority.UseFont = False
        Me.xrLblDetFormaPgto.StylePriority.UsePadding = False
        '
        'xrLblDetHora
        '
        Me.xrLblDetHora.Dpi = 100.0!
        Me.xrLblDetHora.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetHora.LocationFloat = New DevExpress.Utils.PointFloat(790.0!, 0!)
        Me.xrLblDetHora.Name = "xrLblDetHora"
        Me.xrLblDetHora.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetHora.SizeF = New System.Drawing.SizeF(40.0!, 14.0!)
        Me.xrLblDetHora.StylePriority.UseFont = False
        Me.xrLblDetHora.StylePriority.UsePadding = False
        Me.xrLblDetHora.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblDetCod
        '
        Me.xrLblDetCod.Dpi = 100.0!
        Me.xrLblDetCod.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetCod.LocationFloat = New DevExpress.Utils.PointFloat(830.0!, 0!)
        Me.xrLblDetCod.Name = "xrLblDetCod"
        Me.xrLblDetCod.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetCod.SizeF = New System.Drawing.SizeF(51.66669!, 14.0!)
        Me.xrLblDetCod.StylePriority.UseFont = False
        Me.xrLblDetCod.StylePriority.UsePadding = False
        Me.xrLblDetCod.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblDetNomeProprietario
        '
        Me.xrLblDetNomeProprietario.Dpi = 100.0!
        Me.xrLblDetNomeProprietario.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetNomeProprietario.LocationFloat = New DevExpress.Utils.PointFloat(881.6667!, 0!)
        Me.xrLblDetNomeProprietario.Name = "xrLblDetNomeProprietario"
        Me.xrLblDetNomeProprietario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetNomeProprietario.SizeF = New System.Drawing.SizeF(217.3333!, 14.0!)
        Me.xrLblDetNomeProprietario.StylePriority.UseFont = False
        Me.xrLblDetNomeProprietario.StylePriority.UsePadding = False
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
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblTitulo, Me.xrLblSubTitulo, Me.imgLogo})
        Me.ReportHeader.Dpi = 100.0!
        Me.ReportHeader.HeightF = 90.0!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'xrLblTitulo
        '
        Me.xrLblTitulo.Dpi = 100.0!
        Me.xrLblTitulo.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTitulo.LocationFloat = New DevExpress.Utils.PointFloat(125.0!, 5.0!)
        Me.xrLblTitulo.Name = "xrLblTitulo"
        Me.xrLblTitulo.SizeF = New System.Drawing.SizeF(974.0!, 25.0!)
        Me.xrLblTitulo.Text = "Cascatinha Country Club"
        Me.xrLblTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblSubTitulo
        '
        Me.xrLblSubTitulo.Dpi = 100.0!
        Me.xrLblSubTitulo.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblSubTitulo.LocationFloat = New DevExpress.Utils.PointFloat(125.0!, 32.0!)
        Me.xrLblSubTitulo.Name = "xrLblSubTitulo"
        Me.xrLblSubTitulo.SizeF = New System.Drawing.SizeF(974.0!, 20.0!)
        Me.xrLblSubTitulo.Text = "Fechamento dos Caixas do dia "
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
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine1, Me.XrPictureBox2, Me.XrLabel7, Me.XrLabel8, Me.xrSubFormaPgtoMultipla, Me.xrSubTaxas})
        Me.ReportFooter.Dpi = 100.0!
        Me.ReportFooter.HeightF = 142.2187!
        Me.ReportFooter.Name = "ReportFooter"
        Me.ReportFooter.PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand
        '
        'XrLine1
        '
        Me.XrLine1.Dpi = 100.0!
        Me.XrLine1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 90.0!)
        Me.XrLine1.Name = "XrLine1"
        Me.XrLine1.SizeF = New System.Drawing.SizeF(1099.0!, 2.0!)
        '
        'XrPictureBox2
        '
        Me.XrPictureBox2.Dpi = 100.0!
        Me.XrPictureBox2.Image = CType(resources.GetObject("XrPictureBox2.Image"), System.Drawing.Image)
        Me.XrPictureBox2.LocationFloat = New DevExpress.Utils.PointFloat(5.000003!, 0!)
        Me.XrPictureBox2.Name = "XrPictureBox2"
        Me.XrPictureBox2.SizeF = New System.Drawing.SizeF(87.0!, 87.0!)
        Me.XrPictureBox2.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'XrLabel7
        '
        Me.XrLabel7.Dpi = 100.0!
        Me.XrLabel7.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel7.LocationFloat = New DevExpress.Utils.PointFloat(130.0!, 1.900997!)
        Me.XrLabel7.Name = "XrLabel7"
        Me.XrLabel7.SizeF = New System.Drawing.SizeF(974.0!, 25.0!)
        Me.XrLabel7.Text = "Cascatinha Country Club"
        Me.XrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel8
        '
        Me.XrLabel8.Dpi = 100.0!
        Me.XrLabel8.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel8.LocationFloat = New DevExpress.Utils.PointFloat(130.0!, 28.901!)
        Me.XrLabel8.Name = "XrLabel8"
        Me.XrLabel8.SizeF = New System.Drawing.SizeF(974.0!, 20.0!)
        Me.XrLabel8.Text = "Relação de Caixa"
        Me.XrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrSubFormaPgtoMultipla
        '
        Me.xrSubFormaPgtoMultipla.Dpi = 100.0!
        Me.xrSubFormaPgtoMultipla.LocationFloat = New DevExpress.Utils.PointFloat(0!, 118.526!)
        Me.xrSubFormaPgtoMultipla.Name = "xrSubFormaPgtoMultipla"
        Me.xrSubFormaPgtoMultipla.SizeF = New System.Drawing.SizeF(1099.0!, 13.35938!)
        '
        'xrSubTaxas
        '
        Me.xrSubTaxas.Dpi = 100.0!
        Me.xrSubTaxas.LocationFloat = New DevExpress.Utils.PointFloat(0!, 95.0!)
        Me.xrSubTaxas.Name = "xrSubTaxas"
        Me.xrSubTaxas.SizeF = New System.Drawing.SizeF(1099.0!, 13.35938!)
        '
        'PageHeader
        '
        Me.PageHeader.Dpi = 100.0!
        Me.PageHeader.HeightF = 100.0!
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
        Me.xrLineRodape.SizeF = New System.Drawing.SizeF(1109.0!, 2.0!)
        '
        'xrLblDataImpressao
        '
        Me.xrLblDataImpressao.Dpi = 100.0!
        Me.xrLblDataImpressao.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDataImpressao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 5.0!)
        Me.xrLblDataImpressao.Name = "xrLblDataImpressao"
        Me.xrLblDataImpressao.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        Me.xrLblDataImpressao.StylePriority.UseFont = False
        '
        'xrPageInfoPagina
        '
        Me.xrPageInfoPagina.Dpi = 100.0!
        Me.xrPageInfoPagina.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrPageInfoPagina.Format = "Página : {0} / {1}"
        Me.xrPageInfoPagina.LocationFloat = New DevExpress.Utils.PointFloat(400.0!, 5.0!)
        Me.xrPageInfoPagina.Name = "xrPageInfoPagina"
        Me.xrPageInfoPagina.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        Me.xrPageInfoPagina.StylePriority.UseFont = False
        Me.xrPageInfoPagina.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblVersao
        '
        Me.xrLblVersao.Dpi = 100.0!
        Me.xrLblVersao.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblVersao.LocationFloat = New DevExpress.Utils.PointFloat(900.0!, 5.0!)
        Me.xrLblVersao.Name = "xrLblVersao"
        Me.xrLblVersao.SizeF = New System.Drawing.SizeF(140.0!, 14.0!)
        Me.xrLblVersao.StylePriority.UseFont = False
        Me.xrLblVersao.Text = "Versão : 26.04.01"
        Me.xrLblVersao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'GroupHeaderColunas
        '
        Me.GroupHeaderColunas.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.GroupHeaderColunas.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbDataCaixa, Me.lbNomeCaixa, Me.XrLabel1, Me.xrLblColDescricao, Me.xrLblColVencimento, Me.xrLblColValor, Me.xrLblColJuros, Me.xrLblColDesc, Me.xrLblColValorPago, Me.xrLblColFormaPgto, Me.xrLblColHora, Me.xrLblColCod, Me.xrLblColNomeProprietario})
        Me.GroupHeaderColunas.Dpi = 100.0!
        Me.GroupHeaderColunas.HeightF = 28.00002!
        Me.GroupHeaderColunas.Name = "GroupHeaderColunas"
        Me.GroupHeaderColunas.RepeatEveryPage = True
        '
        'lbDataCaixa
        '
        Me.lbDataCaixa.BackColor = System.Drawing.Color.WhiteSmoke
        Me.lbDataCaixa.Dpi = 100.0!
        Me.lbDataCaixa.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDataCaixa.LocationFloat = New DevExpress.Utils.PointFloat(37.95833!, 0!)
        Me.lbDataCaixa.Name = "lbDataCaixa"
        Me.lbDataCaixa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbDataCaixa.SizeF = New System.Drawing.SizeF(81.45834!, 14.0!)
        Me.lbDataCaixa.StylePriority.UseBackColor = False
        Me.lbDataCaixa.StylePriority.UseFont = False
        Me.lbDataCaixa.StylePriority.UsePadding = False
        Me.lbDataCaixa.StylePriority.UseTextAlignment = False
        Me.lbDataCaixa.Text = "Data"
        Me.lbDataCaixa.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbNomeCaixa
        '
        Me.lbNomeCaixa.BackColor = System.Drawing.Color.WhiteSmoke
        Me.lbNomeCaixa.Dpi = 100.0!
        Me.lbNomeCaixa.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNomeCaixa.LocationFloat = New DevExpress.Utils.PointFloat(119.4167!, 0!)
        Me.lbNomeCaixa.Name = "lbNomeCaixa"
        Me.lbNomeCaixa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNomeCaixa.SizeF = New System.Drawing.SizeF(984.5833!, 14.0!)
        Me.lbNomeCaixa.StylePriority.UseBackColor = False
        Me.lbNomeCaixa.StylePriority.UseFont = False
        Me.lbNomeCaixa.StylePriority.UsePadding = False
        Me.lbNomeCaixa.Text = "Caixa"
        '
        'XrLabel1
        '
        Me.XrLabel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(37.95833!, 14.0!)
        Me.XrLabel1.StylePriority.UseBackColor = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UsePadding = False
        Me.XrLabel1.Text = "Caixa"
        '
        'xrLblColDescricao
        '
        Me.xrLblColDescricao.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColDescricao.Dpi = 100.0!
        Me.xrLblColDescricao.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColDescricao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 14.0!)
        Me.xrLblColDescricao.Name = "xrLblColDescricao"
        Me.xrLblColDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColDescricao.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        Me.xrLblColDescricao.StylePriority.UseBackColor = False
        Me.xrLblColDescricao.StylePriority.UseFont = False
        Me.xrLblColDescricao.StylePriority.UsePadding = False
        Me.xrLblColDescricao.Text = "Descrição"
        '
        'xrLblColVencimento
        '
        Me.xrLblColVencimento.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColVencimento.Dpi = 100.0!
        Me.xrLblColVencimento.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColVencimento.LocationFloat = New DevExpress.Utils.PointFloat(300.0!, 14.00002!)
        Me.xrLblColVencimento.Name = "xrLblColVencimento"
        Me.xrLblColVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColVencimento.SizeF = New System.Drawing.SizeF(81.45834!, 14.0!)
        Me.xrLblColVencimento.StylePriority.UseBackColor = False
        Me.xrLblColVencimento.StylePriority.UseFont = False
        Me.xrLblColVencimento.StylePriority.UsePadding = False
        Me.xrLblColVencimento.StylePriority.UseTextAlignment = False
        Me.xrLblColVencimento.Text = "Vencimento"
        Me.xrLblColVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrLblColValor
        '
        Me.xrLblColValor.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColValor.Dpi = 100.0!
        Me.xrLblColValor.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColValor.LocationFloat = New DevExpress.Utils.PointFloat(381.4583!, 14.0!)
        Me.xrLblColValor.Name = "xrLblColValor"
        Me.xrLblColValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColValor.SizeF = New System.Drawing.SizeF(78.54166!, 14.0!)
        Me.xrLblColValor.StylePriority.UseBackColor = False
        Me.xrLblColValor.StylePriority.UseFont = False
        Me.xrLblColValor.StylePriority.UsePadding = False
        Me.xrLblColValor.Text = "Valor"
        Me.xrLblColValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColJuros
        '
        Me.xrLblColJuros.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColJuros.Dpi = 100.0!
        Me.xrLblColJuros.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColJuros.LocationFloat = New DevExpress.Utils.PointFloat(460.0!, 14.0!)
        Me.xrLblColJuros.Name = "xrLblColJuros"
        Me.xrLblColJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColJuros.SizeF = New System.Drawing.SizeF(56.0416!, 14.0!)
        Me.xrLblColJuros.StylePriority.UseBackColor = False
        Me.xrLblColJuros.StylePriority.UseFont = False
        Me.xrLblColJuros.StylePriority.UsePadding = False
        Me.xrLblColJuros.Text = "Juros"
        Me.xrLblColJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColDesc
        '
        Me.xrLblColDesc.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColDesc.Dpi = 100.0!
        Me.xrLblColDesc.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColDesc.LocationFloat = New DevExpress.Utils.PointFloat(516.0416!, 14.0!)
        Me.xrLblColDesc.Name = "xrLblColDesc"
        Me.xrLblColDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColDesc.SizeF = New System.Drawing.SizeF(55.625!, 14.0!)
        Me.xrLblColDesc.StylePriority.UseBackColor = False
        Me.xrLblColDesc.StylePriority.UseFont = False
        Me.xrLblColDesc.StylePriority.UsePadding = False
        Me.xrLblColDesc.Text = "Desc."
        Me.xrLblColDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColValorPago
        '
        Me.xrLblColValorPago.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColValorPago.Dpi = 100.0!
        Me.xrLblColValorPago.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColValorPago.LocationFloat = New DevExpress.Utils.PointFloat(571.6666!, 14.0!)
        Me.xrLblColValorPago.Name = "xrLblColValorPago"
        Me.xrLblColValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColValorPago.SizeF = New System.Drawing.SizeF(93.33337!, 14.0!)
        Me.xrLblColValorPago.StylePriority.UseBackColor = False
        Me.xrLblColValorPago.StylePriority.UseFont = False
        Me.xrLblColValorPago.StylePriority.UsePadding = False
        Me.xrLblColValorPago.Text = "Total"
        Me.xrLblColValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColFormaPgto
        '
        Me.xrLblColFormaPgto.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColFormaPgto.Dpi = 100.0!
        Me.xrLblColFormaPgto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColFormaPgto.LocationFloat = New DevExpress.Utils.PointFloat(665.0!, 14.00002!)
        Me.xrLblColFormaPgto.Name = "xrLblColFormaPgto"
        Me.xrLblColFormaPgto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColFormaPgto.SizeF = New System.Drawing.SizeF(125.0!, 14.0!)
        Me.xrLblColFormaPgto.StylePriority.UseBackColor = False
        Me.xrLblColFormaPgto.StylePriority.UseFont = False
        Me.xrLblColFormaPgto.StylePriority.UsePadding = False
        Me.xrLblColFormaPgto.Text = "Forma Pgto"
        '
        'xrLblColHora
        '
        Me.xrLblColHora.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColHora.Dpi = 100.0!
        Me.xrLblColHora.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColHora.LocationFloat = New DevExpress.Utils.PointFloat(790.0!, 14.00002!)
        Me.xrLblColHora.Name = "xrLblColHora"
        Me.xrLblColHora.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColHora.SizeF = New System.Drawing.SizeF(40.0!, 14.0!)
        Me.xrLblColHora.StylePriority.UseBackColor = False
        Me.xrLblColHora.StylePriority.UseFont = False
        Me.xrLblColHora.StylePriority.UsePadding = False
        Me.xrLblColHora.Text = "Hora"
        Me.xrLblColHora.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblColCod
        '
        Me.xrLblColCod.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColCod.Dpi = 100.0!
        Me.xrLblColCod.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColCod.LocationFloat = New DevExpress.Utils.PointFloat(830.0!, 14.0!)
        Me.xrLblColCod.Name = "xrLblColCod"
        Me.xrLblColCod.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColCod.SizeF = New System.Drawing.SizeF(51.66669!, 14.0!)
        Me.xrLblColCod.StylePriority.UseBackColor = False
        Me.xrLblColCod.StylePriority.UseFont = False
        Me.xrLblColCod.StylePriority.UsePadding = False
        Me.xrLblColCod.Text = "Cód"
        Me.xrLblColCod.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblColNomeProprietario
        '
        Me.xrLblColNomeProprietario.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColNomeProprietario.Dpi = 100.0!
        Me.xrLblColNomeProprietario.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColNomeProprietario.LocationFloat = New DevExpress.Utils.PointFloat(881.6667!, 14.0!)
        Me.xrLblColNomeProprietario.Name = "xrLblColNomeProprietario"
        Me.xrLblColNomeProprietario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColNomeProprietario.SizeF = New System.Drawing.SizeF(222.3333!, 14.0!)
        Me.xrLblColNomeProprietario.StylePriority.UseBackColor = False
        Me.xrLblColNomeProprietario.StylePriority.UseFont = False
        Me.xrLblColNomeProprietario.StylePriority.UsePadding = False
        Me.xrLblColNomeProprietario.Text = "Nome Proprietário"
        '
        'GroupFooterTotal
        '
        Me.GroupFooterTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.GroupFooterTotal.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel2, Me.xrLblTotalCaixaTexto, Me.xrLblTotalValor, Me.xrLblTotalJuros, Me.xrLblTotalDesc, Me.xrLblTotalValorPago})
        Me.GroupFooterTotal.Dpi = 100.0!
        Me.GroupFooterTotal.HeightF = 18.0!
        Me.GroupFooterTotal.Name = "GroupFooterTotal"
        Me.GroupFooterTotal.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand
        '
        'XrLabel2
        '
        Me.XrLabel2.Dpi = 100.0!
        Me.XrLabel2.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(665.0!, 0!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(422.125!, 14.0!)
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UsePadding = False
        XrSummary1.FormatString = "{0:#}"
        XrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.Count
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.XrLabel2.Summary = XrSummary1
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalCaixaTexto
        '
        Me.xrLblTotalCaixaTexto.Dpi = 100.0!
        Me.xrLblTotalCaixaTexto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalCaixaTexto.LocationFloat = New DevExpress.Utils.PointFloat(300.0!, 2.0!)
        Me.xrLblTotalCaixaTexto.Name = "xrLblTotalCaixaTexto"
        Me.xrLblTotalCaixaTexto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalCaixaTexto.SizeF = New System.Drawing.SizeF(81.45834!, 14.0!)
        Me.xrLblTotalCaixaTexto.StylePriority.UseFont = False
        Me.xrLblTotalCaixaTexto.StylePriority.UsePadding = False
        Me.xrLblTotalCaixaTexto.Text = "Total Caixa"
        Me.xrLblTotalCaixaTexto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalValor
        '
        Me.xrLblTotalValor.Dpi = 100.0!
        Me.xrLblTotalValor.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalValor.LocationFloat = New DevExpress.Utils.PointFloat(381.4583!, 2.0!)
        Me.xrLblTotalValor.Name = "xrLblTotalValor"
        Me.xrLblTotalValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalValor.SizeF = New System.Drawing.SizeF(78.54166!, 14.0!)
        Me.xrLblTotalValor.StylePriority.UseFont = False
        Me.xrLblTotalValor.StylePriority.UsePadding = False
        XrSummary2.FormatString = "{0:N2}"
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.xrLblTotalValor.Summary = XrSummary2
        Me.xrLblTotalValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalJuros
        '
        Me.xrLblTotalJuros.Dpi = 100.0!
        Me.xrLblTotalJuros.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalJuros.LocationFloat = New DevExpress.Utils.PointFloat(460.0!, 2.0!)
        Me.xrLblTotalJuros.Name = "xrLblTotalJuros"
        Me.xrLblTotalJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalJuros.SizeF = New System.Drawing.SizeF(56.04163!, 14.0!)
        Me.xrLblTotalJuros.StylePriority.UseFont = False
        Me.xrLblTotalJuros.StylePriority.UsePadding = False
        XrSummary3.FormatString = "{0:N2}"
        XrSummary3.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.xrLblTotalJuros.Summary = XrSummary3
        Me.xrLblTotalJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalDesc
        '
        Me.xrLblTotalDesc.Dpi = 100.0!
        Me.xrLblTotalDesc.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalDesc.LocationFloat = New DevExpress.Utils.PointFloat(516.0416!, 2.0!)
        Me.xrLblTotalDesc.Name = "xrLblTotalDesc"
        Me.xrLblTotalDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalDesc.SizeF = New System.Drawing.SizeF(55.625!, 14.0!)
        Me.xrLblTotalDesc.StylePriority.UseFont = False
        Me.xrLblTotalDesc.StylePriority.UsePadding = False
        XrSummary4.FormatString = "{0:N2}"
        XrSummary4.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.xrLblTotalDesc.Summary = XrSummary4
        Me.xrLblTotalDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalValorPago
        '
        Me.xrLblTotalValorPago.Dpi = 100.0!
        Me.xrLblTotalValorPago.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalValorPago.LocationFloat = New DevExpress.Utils.PointFloat(571.6666!, 2.0!)
        Me.xrLblTotalValorPago.Name = "xrLblTotalValorPago"
        Me.xrLblTotalValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalValorPago.SizeF = New System.Drawing.SizeF(93.33337!, 14.0!)
        Me.xrLblTotalValorPago.StylePriority.UseFont = False
        Me.xrLblTotalValorPago.StylePriority.UsePadding = False
        XrSummary5.FormatString = "{0:N2}"
        XrSummary5.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.xrLblTotalValorPago.Summary = XrSummary5
        Me.xrLblTotalValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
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
        'xrRelatorioMovimentoCaixaGeral
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.ReportHeader, Me.GroupHeaderColunas, Me.Detail, Me.GroupFooterTotal, Me.ReportFooter, Me.PageFooter, Me.BottomMargin})
        Me.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.Landscape = True
        Me.Margins = New System.Drawing.Printing.Margins(30, 30, 25, 25)
        Me.PageHeight = 827
        Me.PageWidth = 1169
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
    Friend WithEvents GroupHeaderColunas As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents GroupFooterTotal As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents xrLblTitulo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblSubTitulo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColFormaPgto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColHora As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColCod As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColNomeProprietario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetFormaPgto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetHora As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetCod As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetNomeProprietario As DevExpress.XtraReports.UI.XRLabel

    ' GroupFooter
    Friend WithEvents xrLblTotalCaixaTexto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalValorPago As DevExpress.XtraReports.UI.XRLabel

    ' Rodapé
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
    Friend WithEvents xrSubTaxas As XRSubreport
    Friend WithEvents xrSubFormaPgtoMultipla As XRSubreport
    Friend WithEvents prmAbertura As Parameter
    Friend WithEvents prmFechamento As Parameter
    Friend WithEvents prmControle As Parameter
    Friend WithEvents XrLabel7 As XRLabel
    Friend WithEvents XrLabel8 As XRLabel
    Public WithEvents imgLogo As XRPictureBox
    Public WithEvents XrPictureBox2 As XRPictureBox
    Friend WithEvents XrLine1 As XRLine
    Friend WithEvents lbDataCaixa As XRLabel
    Friend WithEvents lbNomeCaixa As XRLabel
    Friend WithEvents XrLabel1 As XRLabel
    Friend WithEvents XrLabel2 As XRLabel
End Class