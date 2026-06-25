Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraReports.Parameters
Imports System.Drawing
Imports System.Drawing.Printing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrRelatorioMovimentoCaixa
    Inherits DevExpress.XtraReports.UI.XtraReport

    'O Designer requer esta variável.
    Private components As System.ComponentModel.IContainer

    'NOTA: o procedimento a seguir é exigido pelo Designer.
    'Pode ser modificado utilizando o Designer.  
    'Não o modifique utilizando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrRelatorioMovimentoCaixa))
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary3 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary4 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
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
        Me.XrLabel9 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel10 = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmSaldo = New DevExpress.XtraReports.Parameters.Parameter()
        Me.XrLabel6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmControle = New DevExpress.XtraReports.Parameters.Parameter()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmAbertura = New DevExpress.XtraReports.Parameters.Parameter()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmEntradas = New DevExpress.XtraReports.Parameters.Parameter()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblSubTitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLineCabecalho = New DevExpress.XtraReports.UI.XRLine()
        Me.xrLblLblDataCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblLblNomeCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblLblHoraAbertura = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblLblHoraFechamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblLblTotalCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblLblTotalDebito = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDataCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmDataCaixa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.xrLblNomeCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmNomeCaixa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.xrLblHoraAbertura = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmHoraAbertura = New DevExpress.XtraReports.Parameters.Parameter()
        Me.xrLblHoraFechamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmHoraFechamento = New DevExpress.XtraReports.Parameters.Parameter()
        Me.xrLblTotalCredito = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmSaidas = New DevExpress.XtraReports.Parameters.Parameter()
        Me.xrLblTotalDebito = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmFechamento = New DevExpress.XtraReports.Parameters.Parameter()
        Me.xrLblLblResponsavel = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblResponsavel = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblLblCaixaFechado = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblSituacaoCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.prmSituacaoCaixa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.imgLogo = New DevExpress.XtraReports.UI.XRPictureBox()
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
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel9, Me.XrLabel10, Me.XrLabel6, Me.XrLabel5, Me.XrLabel3, Me.XrLabel4, Me.XrLabel1, Me.XrLabel2, Me.xrLblTitulo, Me.xrLblSubTitulo, Me.xrLineCabecalho, Me.xrLblLblDataCaixa, Me.xrLblLblNomeCaixa, Me.xrLblLblHoraAbertura, Me.xrLblLblHoraFechamento, Me.xrLblLblTotalCredito, Me.xrLblLblTotalDebito, Me.xrLblDataCaixa, Me.xrLblNomeCaixa, Me.xrLblHoraAbertura, Me.xrLblHoraFechamento, Me.xrLblTotalCredito, Me.xrLblTotalDebito, Me.xrLblLblResponsavel, Me.xrLblResponsavel, Me.xrLblLblCaixaFechado, Me.xrLblSituacaoCaixa, Me.imgLogo})
        Me.ReportHeader.Dpi = 100.0!
        Me.ReportHeader.HeightF = 161.6667!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'XrLabel9
        '
        Me.XrLabel9.Dpi = 100.0!
        Me.XrLabel9.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel9.LocationFloat = New DevExpress.Utils.PointFloat(998.33!, 128.2917!)
        Me.XrLabel9.Name = "XrLabel9"
        Me.XrLabel9.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel9.SizeF = New System.Drawing.SizeF(89.00653!, 14.0!)
        Me.XrLabel9.StylePriority.UseFont = False
        Me.XrLabel9.StylePriority.UsePadding = False
        Me.XrLabel9.Text = "Saldo"
        Me.XrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel10
        '
        Me.XrLabel10.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmSaldo, "Text", "{0:n2}")})
        Me.XrLabel10.Dpi = 100.0!
        Me.XrLabel10.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel10.LocationFloat = New DevExpress.Utils.PointFloat(976.6666!, 142.2917!)
        Me.XrLabel10.Name = "XrLabel10"
        Me.XrLabel10.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel10.SizeF = New System.Drawing.SizeF(110.67!, 14.0!)
        Me.XrLabel10.StylePriority.UseFont = False
        Me.XrLabel10.StylePriority.UsePadding = False
        Me.XrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'prmSaldo
        '
        Me.prmSaldo.Description = "Saldo"
        Me.prmSaldo.Name = "prmSaldo"
        Me.prmSaldo.Type = GetType(Decimal)
        Me.prmSaldo.ValueInfo = "0"
        Me.prmSaldo.Visible = False
        '
        'XrLabel6
        '
        Me.XrLabel6.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmControle, "Text", "")})
        Me.XrLabel6.Dpi = 100.0!
        Me.XrLabel6.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel6.LocationFloat = New DevExpress.Utils.PointFloat(10.0!, 110.2917!)
        Me.XrLabel6.Name = "XrLabel6"
        Me.XrLabel6.SizeF = New System.Drawing.SizeF(70.0!, 14.0!)
        Me.XrLabel6.StylePriority.UseFont = False
        '
        'prmControle
        '
        Me.prmControle.Description = "Controle"
        Me.prmControle.Name = "prmControle"
        Me.prmControle.Type = GetType(Integer)
        Me.prmControle.ValueInfo = "0"
        Me.prmControle.Visible = False
        '
        'XrLabel5
        '
        Me.XrLabel5.Dpi = 100.0!
        Me.XrLabel5.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(10.0!, 96.29169!)
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(70.0!, 14.0!)
        Me.XrLabel5.StylePriority.UseFont = False
        Me.XrLabel5.Text = "Controle"
        '
        'XrLabel3
        '
        Me.XrLabel3.Dpi = 100.0!
        Me.XrLabel3.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(736.9967!, 94.29168!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(110.6666!, 14.0!)
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UsePadding = False
        Me.XrLabel3.Text = "Abertura"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel4
        '
        Me.XrLabel4.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmAbertura, "Text", "{0:n2}")})
        Me.XrLabel4.Dpi = 100.0!
        Me.XrLabel4.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(736.9967!, 108.2917!)
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(110.6666!, 14.0!)
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.StylePriority.UsePadding = False
        Me.XrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'prmAbertura
        '
        Me.prmAbertura.Description = "Abertura"
        Me.prmAbertura.Name = "prmAbertura"
        Me.prmAbertura.Type = GetType(Decimal)
        Me.prmAbertura.ValueInfo = "0"
        Me.prmAbertura.Visible = False
        '
        'XrLabel1
        '
        Me.XrLabel1.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmEntradas, "Text", "{0:n2}")})
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(736.9933!, 139.2917!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(110.67!, 14.0!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UsePadding = False
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'prmEntradas
        '
        Me.prmEntradas.Description = "Total Entrada"
        Me.prmEntradas.Name = "prmEntradas"
        Me.prmEntradas.Type = GetType(Decimal)
        Me.prmEntradas.ValueInfo = "0"
        Me.prmEntradas.Visible = False
        '
        'XrLabel2
        '
        Me.XrLabel2.Dpi = 100.0!
        Me.XrLabel2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(736.9933!, 125.2917!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(110.67!, 14.0!)
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UsePadding = False
        Me.XrLabel2.Text = "Entradas"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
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
        Me.xrLblSubTitulo.Text = "Relação de Caixa"
        Me.xrLblSubTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLineCabecalho
        '
        Me.xrLineCabecalho.Dpi = 100.0!
        Me.xrLineCabecalho.LocationFloat = New DevExpress.Utils.PointFloat(0!, 88.0!)
        Me.xrLineCabecalho.Name = "xrLineCabecalho"
        Me.xrLineCabecalho.SizeF = New System.Drawing.SizeF(1099.0!, 2.0!)
        '
        'xrLblLblDataCaixa
        '
        Me.xrLblLblDataCaixa.Dpi = 100.0!
        Me.xrLblLblDataCaixa.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblLblDataCaixa.LocationFloat = New DevExpress.Utils.PointFloat(81.99998!, 96.29169!)
        Me.xrLblLblDataCaixa.Name = "xrLblLblDataCaixa"
        Me.xrLblLblDataCaixa.SizeF = New System.Drawing.SizeF(70.0!, 14.0!)
        Me.xrLblLblDataCaixa.StylePriority.UseFont = False
        Me.xrLblLblDataCaixa.Text = "Data Caixa"
        '
        'xrLblLblNomeCaixa
        '
        Me.xrLblLblNomeCaixa.Dpi = 100.0!
        Me.xrLblLblNomeCaixa.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblLblNomeCaixa.LocationFloat = New DevExpress.Utils.PointFloat(157.0!, 96.29169!)
        Me.xrLblLblNomeCaixa.Name = "xrLblLblNomeCaixa"
        Me.xrLblLblNomeCaixa.SizeF = New System.Drawing.SizeF(303.0!, 14.0!)
        Me.xrLblLblNomeCaixa.StylePriority.UseFont = False
        Me.xrLblLblNomeCaixa.Text = "Nome do Caixa"
        '
        'xrLblLblHoraAbertura
        '
        Me.xrLblLblHoraAbertura.Dpi = 100.0!
        Me.xrLblLblHoraAbertura.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblLblHoraAbertura.LocationFloat = New DevExpress.Utils.PointFloat(511.0!, 96.29169!)
        Me.xrLblLblHoraAbertura.Name = "xrLblLblHoraAbertura"
        Me.xrLblLblHoraAbertura.SizeF = New System.Drawing.SizeF(80.0!, 14.0!)
        Me.xrLblLblHoraAbertura.StylePriority.UseFont = False
        Me.xrLblLblHoraAbertura.Text = "Hora Abertura"
        Me.xrLblLblHoraAbertura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblLblHoraFechamento
        '
        Me.xrLblLblHoraFechamento.Dpi = 100.0!
        Me.xrLblLblHoraFechamento.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblLblHoraFechamento.LocationFloat = New DevExpress.Utils.PointFloat(596.0!, 96.29169!)
        Me.xrLblLblHoraFechamento.Name = "xrLblLblHoraFechamento"
        Me.xrLblLblHoraFechamento.SizeF = New System.Drawing.SizeF(95.0!, 14.0!)
        Me.xrLblLblHoraFechamento.StylePriority.UseFont = False
        Me.xrLblLblHoraFechamento.Text = "Hora Fechamento"
        Me.xrLblLblHoraFechamento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblLblTotalCredito
        '
        Me.xrLblLblTotalCredito.Dpi = 100.0!
        Me.xrLblLblTotalCredito.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblLblTotalCredito.LocationFloat = New DevExpress.Utils.PointFloat(865.9966!, 128.2917!)
        Me.xrLblLblTotalCredito.Name = "xrLblLblTotalCredito"
        Me.xrLblLblTotalCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblLblTotalCredito.SizeF = New System.Drawing.SizeF(110.67!, 14.0!)
        Me.xrLblLblTotalCredito.StylePriority.UseFont = False
        Me.xrLblLblTotalCredito.StylePriority.UsePadding = False
        Me.xrLblLblTotalCredito.Text = "Saídas"
        Me.xrLblLblTotalCredito.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblLblTotalDebito
        '
        Me.xrLblLblTotalDebito.Dpi = 100.0!
        Me.xrLblLblTotalDebito.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblLblTotalDebito.LocationFloat = New DevExpress.Utils.PointFloat(865.9966!, 94.29169!)
        Me.xrLblLblTotalDebito.Name = "xrLblLblTotalDebito"
        Me.xrLblLblTotalDebito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblLblTotalDebito.SizeF = New System.Drawing.SizeF(110.67!, 14.0!)
        Me.xrLblLblTotalDebito.StylePriority.UseFont = False
        Me.xrLblLblTotalDebito.StylePriority.UsePadding = False
        Me.xrLblLblTotalDebito.Text = "Fechamento"
        Me.xrLblLblTotalDebito.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDataCaixa
        '
        Me.xrLblDataCaixa.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmDataCaixa, "Text", "{0:dd/MM/yyyy}")})
        Me.xrLblDataCaixa.Dpi = 100.0!
        Me.xrLblDataCaixa.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDataCaixa.LocationFloat = New DevExpress.Utils.PointFloat(81.99998!, 110.2917!)
        Me.xrLblDataCaixa.Name = "xrLblDataCaixa"
        Me.xrLblDataCaixa.SizeF = New System.Drawing.SizeF(70.0!, 14.0!)
        Me.xrLblDataCaixa.StylePriority.UseFont = False
        '
        'prmDataCaixa
        '
        Me.prmDataCaixa.Description = "Data Caixa"
        Me.prmDataCaixa.Name = "prmDataCaixa"
        Me.prmDataCaixa.Visible = False
        '
        'xrLblNomeCaixa
        '
        Me.xrLblNomeCaixa.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmNomeCaixa, "Text", "")})
        Me.xrLblNomeCaixa.Dpi = 100.0!
        Me.xrLblNomeCaixa.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblNomeCaixa.LocationFloat = New DevExpress.Utils.PointFloat(157.0!, 110.2917!)
        Me.xrLblNomeCaixa.Name = "xrLblNomeCaixa"
        Me.xrLblNomeCaixa.SizeF = New System.Drawing.SizeF(303.0!, 14.00001!)
        Me.xrLblNomeCaixa.StylePriority.UseFont = False
        '
        'prmNomeCaixa
        '
        Me.prmNomeCaixa.Description = "Nome Caixa"
        Me.prmNomeCaixa.Name = "prmNomeCaixa"
        Me.prmNomeCaixa.Visible = False
        '
        'xrLblHoraAbertura
        '
        Me.xrLblHoraAbertura.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmHoraAbertura, "Text", "{0:HH:mm}")})
        Me.xrLblHoraAbertura.Dpi = 100.0!
        Me.xrLblHoraAbertura.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblHoraAbertura.LocationFloat = New DevExpress.Utils.PointFloat(511.0!, 110.2917!)
        Me.xrLblHoraAbertura.Name = "xrLblHoraAbertura"
        Me.xrLblHoraAbertura.SizeF = New System.Drawing.SizeF(80.0!, 14.0!)
        Me.xrLblHoraAbertura.StylePriority.UseFont = False
        Me.xrLblHoraAbertura.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'prmHoraAbertura
        '
        Me.prmHoraAbertura.Description = "Hora Abertura"
        Me.prmHoraAbertura.Name = "prmHoraAbertura"
        Me.prmHoraAbertura.Visible = False
        '
        'xrLblHoraFechamento
        '
        Me.xrLblHoraFechamento.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmHoraFechamento, "Text", "{0:HH:mm}")})
        Me.xrLblHoraFechamento.Dpi = 100.0!
        Me.xrLblHoraFechamento.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblHoraFechamento.LocationFloat = New DevExpress.Utils.PointFloat(596.0!, 110.2917!)
        Me.xrLblHoraFechamento.Name = "xrLblHoraFechamento"
        Me.xrLblHoraFechamento.SizeF = New System.Drawing.SizeF(95.0!, 14.0!)
        Me.xrLblHoraFechamento.StylePriority.UseFont = False
        Me.xrLblHoraFechamento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'prmHoraFechamento
        '
        Me.prmHoraFechamento.Description = "Hora Fechamento"
        Me.prmHoraFechamento.Name = "prmHoraFechamento"
        Me.prmHoraFechamento.Visible = False
        '
        'xrLblTotalCredito
        '
        Me.xrLblTotalCredito.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmSaidas, "Text", "{0:n2}")})
        Me.xrLblTotalCredito.Dpi = 100.0!
        Me.xrLblTotalCredito.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalCredito.LocationFloat = New DevExpress.Utils.PointFloat(865.9966!, 142.2917!)
        Me.xrLblTotalCredito.Name = "xrLblTotalCredito"
        Me.xrLblTotalCredito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalCredito.SizeF = New System.Drawing.SizeF(110.67!, 14.0!)
        Me.xrLblTotalCredito.StylePriority.UseFont = False
        Me.xrLblTotalCredito.StylePriority.UsePadding = False
        Me.xrLblTotalCredito.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'prmSaidas
        '
        Me.prmSaidas.Description = "Total Saída"
        Me.prmSaidas.Name = "prmSaidas"
        Me.prmSaidas.Type = GetType(Decimal)
        Me.prmSaidas.ValueInfo = "0"
        Me.prmSaidas.Visible = False
        '
        'xrLblTotalDebito
        '
        Me.xrLblTotalDebito.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmFechamento, "Text", "{0:n2}")})
        Me.xrLblTotalDebito.Dpi = 100.0!
        Me.xrLblTotalDebito.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalDebito.LocationFloat = New DevExpress.Utils.PointFloat(869.2466!, 108.2917!)
        Me.xrLblTotalDebito.Name = "xrLblTotalDebito"
        Me.xrLblTotalDebito.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalDebito.SizeF = New System.Drawing.SizeF(110.67!, 14.0!)
        Me.xrLblTotalDebito.StylePriority.UseFont = False
        Me.xrLblTotalDebito.StylePriority.UsePadding = False
        Me.xrLblTotalDebito.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'prmFechamento
        '
        Me.prmFechamento.Description = "Fechamento"
        Me.prmFechamento.Name = "prmFechamento"
        Me.prmFechamento.Type = GetType(Decimal)
        Me.prmFechamento.ValueInfo = "0"
        Me.prmFechamento.Visible = False
        '
        'xrLblLblResponsavel
        '
        Me.xrLblLblResponsavel.Dpi = 100.0!
        Me.xrLblLblResponsavel.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblLblResponsavel.LocationFloat = New DevExpress.Utils.PointFloat(157.0!, 124.2917!)
        Me.xrLblLblResponsavel.Name = "xrLblLblResponsavel"
        Me.xrLblLblResponsavel.SizeF = New System.Drawing.SizeF(181.25!, 13.99999!)
        Me.xrLblLblResponsavel.StylePriority.UseFont = False
        Me.xrLblLblResponsavel.Text = "Responsável Aceite Caixa"
        '
        'xrLblResponsavel
        '
        Me.xrLblResponsavel.Dpi = 100.0!
        Me.xrLblResponsavel.Font = New System.Drawing.Font("Arial", 7.5!, System.Drawing.FontStyle.Bold)
        Me.xrLblResponsavel.LocationFloat = New DevExpress.Utils.PointFloat(341.25!, 124.2917!)
        Me.xrLblResponsavel.Name = "xrLblResponsavel"
        Me.xrLblResponsavel.SizeF = New System.Drawing.SizeF(118.75!, 13.99999!)
        '
        'xrLblLblCaixaFechado
        '
        Me.xrLblLblCaixaFechado.Dpi = 100.0!
        Me.xrLblLblCaixaFechado.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblLblCaixaFechado.LocationFloat = New DevExpress.Utils.PointFloat(511.0!, 125.2917!)
        Me.xrLblLblCaixaFechado.Name = "xrLblLblCaixaFechado"
        Me.xrLblLblCaixaFechado.SizeF = New System.Drawing.SizeF(180.0!, 14.0!)
        Me.xrLblLblCaixaFechado.StylePriority.UseFont = False
        Me.xrLblLblCaixaFechado.Text = "Situação"
        Me.xrLblLblCaixaFechado.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblSituacaoCaixa
        '
        Me.xrLblSituacaoCaixa.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmSituacaoCaixa, "Text", "")})
        Me.xrLblSituacaoCaixa.Dpi = 100.0!
        Me.xrLblSituacaoCaixa.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblSituacaoCaixa.LocationFloat = New DevExpress.Utils.PointFloat(511.0!, 139.2917!)
        Me.xrLblSituacaoCaixa.Name = "xrLblSituacaoCaixa"
        Me.xrLblSituacaoCaixa.SizeF = New System.Drawing.SizeF(180.0!, 14.0!)
        Me.xrLblSituacaoCaixa.StylePriority.UseFont = False
        Me.xrLblSituacaoCaixa.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'prmSituacaoCaixa
        '
        Me.prmSituacaoCaixa.Description = "Situação Caixa"
        Me.prmSituacaoCaixa.Name = "prmSituacaoCaixa"
        Me.prmSituacaoCaixa.Visible = False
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
        Me.GroupHeaderColunas.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblColDescricao, Me.xrLblColVencimento, Me.xrLblColValor, Me.xrLblColJuros, Me.xrLblColDesc, Me.xrLblColValorPago, Me.xrLblColFormaPgto, Me.xrLblColHora, Me.xrLblColCod, Me.xrLblColNomeProprietario})
        Me.GroupHeaderColunas.Dpi = 100.0!
        Me.GroupHeaderColunas.HeightF = 18.0!
        Me.GroupHeaderColunas.Name = "GroupHeaderColunas"
        Me.GroupHeaderColunas.RepeatEveryPage = True
        '
        'xrLblColDescricao
        '
        Me.xrLblColDescricao.Dpi = 100.0!
        Me.xrLblColDescricao.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColDescricao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 1.999982!)
        Me.xrLblColDescricao.Name = "xrLblColDescricao"
        Me.xrLblColDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColDescricao.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        Me.xrLblColDescricao.StylePriority.UseFont = False
        Me.xrLblColDescricao.StylePriority.UsePadding = False
        Me.xrLblColDescricao.Text = "Descrição"
        '
        'xrLblColVencimento
        '
        Me.xrLblColVencimento.Dpi = 100.0!
        Me.xrLblColVencimento.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColVencimento.LocationFloat = New DevExpress.Utils.PointFloat(300.0!, 2.0!)
        Me.xrLblColVencimento.Name = "xrLblColVencimento"
        Me.xrLblColVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColVencimento.SizeF = New System.Drawing.SizeF(81.45834!, 14.0!)
        Me.xrLblColVencimento.StylePriority.UseFont = False
        Me.xrLblColVencimento.StylePriority.UsePadding = False
        Me.xrLblColVencimento.StylePriority.UseTextAlignment = False
        Me.xrLblColVencimento.Text = "Vencimento"
        Me.xrLblColVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrLblColValor
        '
        Me.xrLblColValor.Dpi = 100.0!
        Me.xrLblColValor.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColValor.LocationFloat = New DevExpress.Utils.PointFloat(381.4583!, 1.999982!)
        Me.xrLblColValor.Name = "xrLblColValor"
        Me.xrLblColValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColValor.SizeF = New System.Drawing.SizeF(78.54166!, 14.0!)
        Me.xrLblColValor.StylePriority.UseFont = False
        Me.xrLblColValor.StylePriority.UsePadding = False
        Me.xrLblColValor.Text = "Valor"
        Me.xrLblColValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColJuros
        '
        Me.xrLblColJuros.Dpi = 100.0!
        Me.xrLblColJuros.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColJuros.LocationFloat = New DevExpress.Utils.PointFloat(460.0!, 1.999982!)
        Me.xrLblColJuros.Name = "xrLblColJuros"
        Me.xrLblColJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColJuros.SizeF = New System.Drawing.SizeF(56.0416!, 14.0!)
        Me.xrLblColJuros.StylePriority.UseFont = False
        Me.xrLblColJuros.StylePriority.UsePadding = False
        Me.xrLblColJuros.Text = "Juros"
        Me.xrLblColJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColDesc
        '
        Me.xrLblColDesc.Dpi = 100.0!
        Me.xrLblColDesc.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColDesc.LocationFloat = New DevExpress.Utils.PointFloat(516.0416!, 1.999982!)
        Me.xrLblColDesc.Name = "xrLblColDesc"
        Me.xrLblColDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColDesc.SizeF = New System.Drawing.SizeF(55.625!, 14.0!)
        Me.xrLblColDesc.StylePriority.UseFont = False
        Me.xrLblColDesc.StylePriority.UsePadding = False
        Me.xrLblColDesc.Text = "Desc."
        Me.xrLblColDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColValorPago
        '
        Me.xrLblColValorPago.Dpi = 100.0!
        Me.xrLblColValorPago.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColValorPago.LocationFloat = New DevExpress.Utils.PointFloat(571.6666!, 1.999982!)
        Me.xrLblColValorPago.Name = "xrLblColValorPago"
        Me.xrLblColValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColValorPago.SizeF = New System.Drawing.SizeF(93.33337!, 14.0!)
        Me.xrLblColValorPago.StylePriority.UseFont = False
        Me.xrLblColValorPago.StylePriority.UsePadding = False
        Me.xrLblColValorPago.Text = "Total"
        Me.xrLblColValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColFormaPgto
        '
        Me.xrLblColFormaPgto.Dpi = 100.0!
        Me.xrLblColFormaPgto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColFormaPgto.LocationFloat = New DevExpress.Utils.PointFloat(665.0!, 2.0!)
        Me.xrLblColFormaPgto.Name = "xrLblColFormaPgto"
        Me.xrLblColFormaPgto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColFormaPgto.SizeF = New System.Drawing.SizeF(125.0!, 14.0!)
        Me.xrLblColFormaPgto.StylePriority.UseFont = False
        Me.xrLblColFormaPgto.StylePriority.UsePadding = False
        Me.xrLblColFormaPgto.Text = "Forma Pgto"
        '
        'xrLblColHora
        '
        Me.xrLblColHora.Dpi = 100.0!
        Me.xrLblColHora.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColHora.LocationFloat = New DevExpress.Utils.PointFloat(790.0!, 2.0!)
        Me.xrLblColHora.Name = "xrLblColHora"
        Me.xrLblColHora.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColHora.SizeF = New System.Drawing.SizeF(40.0!, 14.0!)
        Me.xrLblColHora.StylePriority.UseFont = False
        Me.xrLblColHora.StylePriority.UsePadding = False
        Me.xrLblColHora.Text = "Hora"
        Me.xrLblColHora.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblColCod
        '
        Me.xrLblColCod.Dpi = 100.0!
        Me.xrLblColCod.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColCod.LocationFloat = New DevExpress.Utils.PointFloat(830.0!, 1.999982!)
        Me.xrLblColCod.Name = "xrLblColCod"
        Me.xrLblColCod.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColCod.SizeF = New System.Drawing.SizeF(51.66669!, 14.0!)
        Me.xrLblColCod.StylePriority.UseFont = False
        Me.xrLblColCod.StylePriority.UsePadding = False
        Me.xrLblColCod.Text = "Cód"
        Me.xrLblColCod.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblColNomeProprietario
        '
        Me.xrLblColNomeProprietario.Dpi = 100.0!
        Me.xrLblColNomeProprietario.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColNomeProprietario.LocationFloat = New DevExpress.Utils.PointFloat(881.6667!, 1.999982!)
        Me.xrLblColNomeProprietario.Name = "xrLblColNomeProprietario"
        Me.xrLblColNomeProprietario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColNomeProprietario.SizeF = New System.Drawing.SizeF(217.3333!, 14.0!)
        Me.xrLblColNomeProprietario.StylePriority.UseFont = False
        Me.xrLblColNomeProprietario.StylePriority.UsePadding = False
        Me.xrLblColNomeProprietario.Text = "Nome Proprietário"
        '
        'GroupFooterTotal
        '
        Me.GroupFooterTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.GroupFooterTotal.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblTotalCaixaTexto, Me.xrLblTotalValor, Me.xrLblTotalJuros, Me.xrLblTotalDesc, Me.xrLblTotalValorPago})
        Me.GroupFooterTotal.Dpi = 100.0!
        Me.GroupFooterTotal.HeightF = 18.0!
        Me.GroupFooterTotal.Name = "GroupFooterTotal"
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
        XrSummary1.FormatString = "{0:N2}"
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalValor.Summary = XrSummary1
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
        XrSummary2.FormatString = "{0:N2}"
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalJuros.Summary = XrSummary2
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
        XrSummary3.FormatString = "{0:N2}"
        XrSummary3.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalDesc.Summary = XrSummary3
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
        XrSummary4.FormatString = "{0:N2}"
        XrSummary4.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalValorPago.Summary = XrSummary4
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
        'xrRelatorioMovimentoCaixa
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
    Friend WithEvents xrLblLblDataCaixa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblLblNomeCaixa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblLblHoraAbertura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblLblHoraFechamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblLblTotalCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblLblTotalDebito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDataCaixa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblNomeCaixa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblHoraAbertura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblHoraFechamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalCredito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalDebito As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblLblResponsavel As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblResponsavel As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblLblCaixaFechado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblSituacaoCaixa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLineCabecalho As DevExpress.XtraReports.UI.XRLine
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
    Friend WithEvents XrLabel3 As XRLabel
    Friend WithEvents XrLabel4 As XRLabel
    Friend WithEvents XrLabel1 As XRLabel
    Friend WithEvents XrLabel2 As XRLabel
    Friend WithEvents prmAbertura As Parameter
    Friend WithEvents prmFechamento As Parameter
    Friend WithEvents XrLabel6 As XRLabel
    Friend WithEvents XrLabel5 As XRLabel
    Friend WithEvents prmControle As Parameter
    Friend WithEvents XrLabel7 As XRLabel
    Friend WithEvents XrLabel8 As XRLabel
    Public WithEvents imgLogo As XRPictureBox
    Public WithEvents XrPictureBox2 As XRPictureBox
    Friend WithEvents XrLabel10 As XRLabel
    Friend WithEvents XrLine1 As XRLine
    Friend WithEvents XrLabel9 As XRLabel
End Class