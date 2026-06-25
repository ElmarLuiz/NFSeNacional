Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraReports.Parameters
Imports System.Drawing
Imports System.Drawing.Printing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrRelatorioFinanceiroReceitasPeriodoDetalhada
    Inherits DevExpress.XtraReports.UI.XtraReport

    'O Designer requer esta variável.
    Private components As System.ComponentModel.IContainer

    'NOTA: o procedimento a seguir é exigido pelo Designer.
    'Pode ser modificado utilizando o Designer.
    'Não o modifique utilizando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrRelatorioFinanceiroReceitasPeriodoDetalhada))
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary3 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary4 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary5 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.xrLblDetCod = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetNomeProprietario = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetHora = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetMesAno = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetFormaPgto = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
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
        Me.GroupHeaderColunas = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.xrLblColCod = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColNomeProprietario = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColDataPagto = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColMesAno = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColValorTaxa = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColFormaPgto = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooterTotal = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalCaixaTexto = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblDetCod, Me.xrLblDetNomeProprietario, Me.xrLblDetHora, Me.xrLblDetJuros, Me.xrLblDetDesc, Me.xrLblDetValorPago, Me.xrLblDetMesAno, Me.xrLblDetVencimento, Me.xrLblDetValor, Me.xrLblDetDescricao, Me.xrLblDetFormaPgto, Me.xrLblDetCaixa})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 14.0!
        Me.Detail.Name = "Detail"
        '
        'xrLblDetCod
        '
        Me.xrLblDetCod.CanGrow = False
        Me.xrLblDetCod.Dpi = 100.0!
        Me.xrLblDetCod.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetCod.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrLblDetCod.Name = "xrLblDetCod"
        Me.xrLblDetCod.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetCod.SizeF = New System.Drawing.SizeF(57.0!, 14.0!)
        Me.xrLblDetCod.StylePriority.UseFont = False
        Me.xrLblDetCod.StylePriority.UsePadding = False
        Me.xrLblDetCod.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.xrLblDetCod.WordWrap = False
        '
        'xrLblDetNomeProprietario
        '
        Me.xrLblDetNomeProprietario.CanGrow = False
        Me.xrLblDetNomeProprietario.Dpi = 100.0!
        Me.xrLblDetNomeProprietario.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetNomeProprietario.LocationFloat = New DevExpress.Utils.PointFloat(57.0!, 0!)
        Me.xrLblDetNomeProprietario.Name = "xrLblDetNomeProprietario"
        Me.xrLblDetNomeProprietario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetNomeProprietario.SizeF = New System.Drawing.SizeF(211.0!, 14.0!)
        Me.xrLblDetNomeProprietario.StylePriority.UseFont = False
        Me.xrLblDetNomeProprietario.StylePriority.UsePadding = False
        Me.xrLblDetNomeProprietario.WordWrap = False
        '
        'xrLblDetHora
        '
        Me.xrLblDetHora.CanGrow = False
        Me.xrLblDetHora.Dpi = 100.0!
        Me.xrLblDetHora.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetHora.LocationFloat = New DevExpress.Utils.PointFloat(268.0!, 0!)
        Me.xrLblDetHora.Name = "xrLblDetHora"
        Me.xrLblDetHora.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetHora.Scripts.OnBeforePrint = "xrLblDetHora_BeforePrint"
        Me.xrLblDetHora.SizeF = New System.Drawing.SizeF(75.0!, 14.0!)
        Me.xrLblDetHora.StylePriority.UseFont = False
        Me.xrLblDetHora.StylePriority.UsePadding = False
        Me.xrLblDetHora.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.xrLblDetHora.WordWrap = False
        '
        'xrLblDetJuros
        '
        Me.xrLblDetJuros.CanGrow = False
        Me.xrLblDetJuros.Dpi = 100.0!
        Me.xrLblDetJuros.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetJuros.LocationFloat = New DevExpress.Utils.PointFloat(343.0!, 0!)
        Me.xrLblDetJuros.Name = "xrLblDetJuros"
        Me.xrLblDetJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetJuros.SizeF = New System.Drawing.SizeF(47.0!, 14.0!)
        Me.xrLblDetJuros.StylePriority.UseFont = False
        Me.xrLblDetJuros.StylePriority.UsePadding = False
        Me.xrLblDetJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblDetJuros.WordWrap = False
        '
        'xrLblDetDesc
        '
        Me.xrLblDetDesc.CanGrow = False
        Me.xrLblDetDesc.Dpi = 100.0!
        Me.xrLblDetDesc.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetDesc.LocationFloat = New DevExpress.Utils.PointFloat(390.0!, 0!)
        Me.xrLblDetDesc.Name = "xrLblDetDesc"
        Me.xrLblDetDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetDesc.SizeF = New System.Drawing.SizeF(47.0!, 14.0!)
        Me.xrLblDetDesc.StylePriority.UseFont = False
        Me.xrLblDetDesc.StylePriority.UsePadding = False
        Me.xrLblDetDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblDetDesc.WordWrap = False
        '
        'xrLblDetValorPago
        '
        Me.xrLblDetValorPago.CanGrow = False
        Me.xrLblDetValorPago.Dpi = 100.0!
        Me.xrLblDetValorPago.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetValorPago.LocationFloat = New DevExpress.Utils.PointFloat(437.0!, 0!)
        Me.xrLblDetValorPago.Name = "xrLblDetValorPago"
        Me.xrLblDetValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetValorPago.SizeF = New System.Drawing.SizeF(71.0!, 14.0!)
        Me.xrLblDetValorPago.StylePriority.UseFont = False
        Me.xrLblDetValorPago.StylePriority.UsePadding = False
        Me.xrLblDetValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblDetValorPago.WordWrap = False
        '
        'xrLblDetMesAno
        '
        Me.xrLblDetMesAno.CanGrow = False
        Me.xrLblDetMesAno.Dpi = 100.0!
        Me.xrLblDetMesAno.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetMesAno.LocationFloat = New DevExpress.Utils.PointFloat(508.0!, 0!)
        Me.xrLblDetMesAno.Name = "xrLblDetMesAno"
        Me.xrLblDetMesAno.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetMesAno.SizeF = New System.Drawing.SizeF(57.0!, 14.0!)
        Me.xrLblDetMesAno.StylePriority.UseFont = False
        Me.xrLblDetMesAno.StylePriority.UsePadding = False
        Me.xrLblDetMesAno.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.xrLblDetMesAno.WordWrap = False
        '
        'xrLblDetVencimento
        '
        Me.xrLblDetVencimento.CanGrow = False
        Me.xrLblDetVencimento.Dpi = 100.0!
        Me.xrLblDetVencimento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetVencimento.LocationFloat = New DevExpress.Utils.PointFloat(565.0!, 0!)
        Me.xrLblDetVencimento.Name = "xrLblDetVencimento"
        Me.xrLblDetVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetVencimento.SizeF = New System.Drawing.SizeF(94.0!, 14.0!)
        Me.xrLblDetVencimento.StylePriority.UseFont = False
        Me.xrLblDetVencimento.StylePriority.UsePadding = False
        Me.xrLblDetVencimento.Tag = "DataVencimento"
        Me.xrLblDetVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        Me.xrLblDetVencimento.WordWrap = False
        '
        'xrLblDetValor
        '
        Me.xrLblDetValor.CanGrow = False
        Me.xrLblDetValor.Dpi = 100.0!
        Me.xrLblDetValor.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetValor.LocationFloat = New DevExpress.Utils.PointFloat(659.0!, 0!)
        Me.xrLblDetValor.Name = "xrLblDetValor"
        Me.xrLblDetValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetValor.SizeF = New System.Drawing.SizeF(57.0!, 14.0!)
        Me.xrLblDetValor.StylePriority.UseFont = False
        Me.xrLblDetValor.StylePriority.UsePadding = False
        Me.xrLblDetValor.Tag = "Valor"
        Me.xrLblDetValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.xrLblDetValor.WordWrap = False
        '
        'xrLblDetDescricao
        '
        Me.xrLblDetDescricao.CanGrow = False
        Me.xrLblDetDescricao.Dpi = 100.0!
        Me.xrLblDetDescricao.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetDescricao.LocationFloat = New DevExpress.Utils.PointFloat(716.0!, 0!)
        Me.xrLblDetDescricao.Name = "xrLblDetDescricao"
        Me.xrLblDetDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetDescricao.SizeF = New System.Drawing.SizeF(160.0!, 14.0!)
        Me.xrLblDetDescricao.StylePriority.UseFont = False
        Me.xrLblDetDescricao.StylePriority.UsePadding = False
        Me.xrLblDetDescricao.Tag = "Descricao"
        Me.xrLblDetDescricao.WordWrap = False
        '
        'xrLblDetFormaPgto
        '
        Me.xrLblDetFormaPgto.CanGrow = False
        Me.xrLblDetFormaPgto.Dpi = 100.0!
        Me.xrLblDetFormaPgto.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetFormaPgto.LocationFloat = New DevExpress.Utils.PointFloat(876.0!, 0!)
        Me.xrLblDetFormaPgto.Name = "xrLblDetFormaPgto"
        Me.xrLblDetFormaPgto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetFormaPgto.SizeF = New System.Drawing.SizeF(118.0!, 14.0!)
        Me.xrLblDetFormaPgto.StylePriority.UseFont = False
        Me.xrLblDetFormaPgto.StylePriority.UsePadding = False
        Me.xrLblDetFormaPgto.WordWrap = False
        '
        'xrLblDetCaixa
        '
        Me.xrLblDetCaixa.CanGrow = False
        Me.xrLblDetCaixa.Dpi = 100.0!
        Me.xrLblDetCaixa.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblDetCaixa.LocationFloat = New DevExpress.Utils.PointFloat(994.0!, 0!)
        Me.xrLblDetCaixa.Name = "xrLblDetCaixa"
        Me.xrLblDetCaixa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetCaixa.SizeF = New System.Drawing.SizeF(115.0!, 14.0!)
        Me.xrLblDetCaixa.StylePriority.UseFont = False
        Me.xrLblDetCaixa.StylePriority.UsePadding = False
        Me.xrLblDetCaixa.WordWrap = False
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
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblFiltro, Me.xrLblTitulo, Me.xrLblSubTitulo, Me.imgLogo})
        Me.ReportHeader.Dpi = 100.0!
        Me.ReportHeader.HeightF = 87.0!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'xrLblFiltro
        '
        Me.xrLblFiltro.Dpi = 100.0!
        Me.xrLblFiltro.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.xrLblFiltro.LocationFloat = New DevExpress.Utils.PointFloat(125.0!, 52.0!)
        Me.xrLblFiltro.Name = "xrLblFiltro"
        Me.xrLblFiltro.SizeF = New System.Drawing.SizeF(974.0!, 20.0!)
        Me.xrLblFiltro.StylePriority.UseFont = False
        Me.xrLblFiltro.StylePriority.UseTextAlignment = False
        Me.xrLblFiltro.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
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
        Me.xrLblSubTitulo.Text = "Recebimentos por Período Detalhado - "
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
        Me.xrLblVersao.Text = "Versão : 26.06.01"
        Me.xrLblVersao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'GroupHeaderColunas
        '
        Me.GroupHeaderColunas.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.GroupHeaderColunas.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblColCod, Me.xrLblColNomeProprietario, Me.xrLblColDataPagto, Me.xrLblColJuros, Me.xrLblColDesc, Me.xrLblColValorPago, Me.xrLblColMesAno, Me.xrLblColVencimento, Me.xrLblColValorTaxa, Me.xrLblColFormaPgto, Me.xrLblColCaixa})
        Me.GroupHeaderColunas.Dpi = 100.0!
        Me.GroupHeaderColunas.HeightF = 14.0!
        Me.GroupHeaderColunas.Name = "GroupHeaderColunas"
        Me.GroupHeaderColunas.RepeatEveryPage = True
        '
        'xrLblColCod
        '
        Me.xrLblColCod.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColCod.Dpi = 100.0!
        Me.xrLblColCod.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColCod.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrLblColCod.Name = "xrLblColCod"
        Me.xrLblColCod.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColCod.SizeF = New System.Drawing.SizeF(57.0!, 14.0!)
        Me.xrLblColCod.StylePriority.UseBackColor = False
        Me.xrLblColCod.StylePriority.UseFont = False
        Me.xrLblColCod.StylePriority.UsePadding = False
        Me.xrLblColCod.Text = "Quinhão"
        Me.xrLblColCod.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblColNomeProprietario
        '
        Me.xrLblColNomeProprietario.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColNomeProprietario.Dpi = 100.0!
        Me.xrLblColNomeProprietario.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColNomeProprietario.LocationFloat = New DevExpress.Utils.PointFloat(57.0!, 0!)
        Me.xrLblColNomeProprietario.Name = "xrLblColNomeProprietario"
        Me.xrLblColNomeProprietario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColNomeProprietario.SizeF = New System.Drawing.SizeF(211.0!, 14.0!)
        Me.xrLblColNomeProprietario.StylePriority.UseBackColor = False
        Me.xrLblColNomeProprietario.StylePriority.UseFont = False
        Me.xrLblColNomeProprietario.StylePriority.UsePadding = False
        Me.xrLblColNomeProprietario.Text = "Nome Proprietário"
        '
        'xrLblColDataPagto
        '
        Me.xrLblColDataPagto.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColDataPagto.Dpi = 100.0!
        Me.xrLblColDataPagto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColDataPagto.LocationFloat = New DevExpress.Utils.PointFloat(268.0!, 0!)
        Me.xrLblColDataPagto.Name = "xrLblColDataPagto"
        Me.xrLblColDataPagto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColDataPagto.SizeF = New System.Drawing.SizeF(75.0!, 14.0!)
        Me.xrLblColDataPagto.StylePriority.UseBackColor = False
        Me.xrLblColDataPagto.StylePriority.UseFont = False
        Me.xrLblColDataPagto.StylePriority.UsePadding = False
        Me.xrLblColDataPagto.Text = "Data Pagto"
        Me.xrLblColDataPagto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblColJuros
        '
        Me.xrLblColJuros.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColJuros.Dpi = 100.0!
        Me.xrLblColJuros.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColJuros.LocationFloat = New DevExpress.Utils.PointFloat(343.0!, 0!)
        Me.xrLblColJuros.Name = "xrLblColJuros"
        Me.xrLblColJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColJuros.SizeF = New System.Drawing.SizeF(47.0!, 14.0!)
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
        Me.xrLblColDesc.LocationFloat = New DevExpress.Utils.PointFloat(390.0!, 0!)
        Me.xrLblColDesc.Name = "xrLblColDesc"
        Me.xrLblColDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColDesc.SizeF = New System.Drawing.SizeF(47.0!, 14.0!)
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
        Me.xrLblColValorPago.LocationFloat = New DevExpress.Utils.PointFloat(437.0!, 0!)
        Me.xrLblColValorPago.Name = "xrLblColValorPago"
        Me.xrLblColValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColValorPago.SizeF = New System.Drawing.SizeF(71.0!, 14.0!)
        Me.xrLblColValorPago.StylePriority.UseBackColor = False
        Me.xrLblColValorPago.StylePriority.UseFont = False
        Me.xrLblColValorPago.StylePriority.UsePadding = False
        Me.xrLblColValorPago.Text = "Valor Pago"
        Me.xrLblColValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColMesAno
        '
        Me.xrLblColMesAno.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColMesAno.Dpi = 100.0!
        Me.xrLblColMesAno.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColMesAno.LocationFloat = New DevExpress.Utils.PointFloat(508.0!, 0!)
        Me.xrLblColMesAno.Name = "xrLblColMesAno"
        Me.xrLblColMesAno.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColMesAno.SizeF = New System.Drawing.SizeF(57.0!, 14.0!)
        Me.xrLblColMesAno.StylePriority.UseBackColor = False
        Me.xrLblColMesAno.StylePriority.UseFont = False
        Me.xrLblColMesAno.StylePriority.UsePadding = False
        Me.xrLblColMesAno.Text = "Mês/Ano"
        Me.xrLblColMesAno.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblColVencimento
        '
        Me.xrLblColVencimento.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColVencimento.Dpi = 100.0!
        Me.xrLblColVencimento.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColVencimento.LocationFloat = New DevExpress.Utils.PointFloat(565.0!, 0!)
        Me.xrLblColVencimento.Name = "xrLblColVencimento"
        Me.xrLblColVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColVencimento.SizeF = New System.Drawing.SizeF(94.0!, 14.0!)
        Me.xrLblColVencimento.StylePriority.UseBackColor = False
        Me.xrLblColVencimento.StylePriority.UseFont = False
        Me.xrLblColVencimento.StylePriority.UsePadding = False
        Me.xrLblColVencimento.Text = "Vencimento"
        Me.xrLblColVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrLblColValorTaxa
        '
        Me.xrLblColValorTaxa.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColValorTaxa.Dpi = 100.0!
        Me.xrLblColValorTaxa.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColValorTaxa.LocationFloat = New DevExpress.Utils.PointFloat(659.0!, 0!)
        Me.xrLblColValorTaxa.Name = "xrLblColValorTaxa"
        Me.xrLblColValorTaxa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColValorTaxa.SizeF = New System.Drawing.SizeF(217.0!, 14.0!)
        Me.xrLblColValorTaxa.StylePriority.UseBackColor = False
        Me.xrLblColValorTaxa.StylePriority.UseFont = False
        Me.xrLblColValorTaxa.StylePriority.UsePadding = False
        Me.xrLblColValorTaxa.Text = "Valor Taxa"
        '
        'xrLblColFormaPgto
        '
        Me.xrLblColFormaPgto.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColFormaPgto.Dpi = 100.0!
        Me.xrLblColFormaPgto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColFormaPgto.LocationFloat = New DevExpress.Utils.PointFloat(876.0!, 0!)
        Me.xrLblColFormaPgto.Name = "xrLblColFormaPgto"
        Me.xrLblColFormaPgto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColFormaPgto.SizeF = New System.Drawing.SizeF(118.0!, 14.0!)
        Me.xrLblColFormaPgto.StylePriority.UseBackColor = False
        Me.xrLblColFormaPgto.StylePriority.UseFont = False
        Me.xrLblColFormaPgto.StylePriority.UsePadding = False
        Me.xrLblColFormaPgto.Text = "Forma Pgt"
        '
        'xrLblColCaixa
        '
        Me.xrLblColCaixa.BackColor = System.Drawing.Color.WhiteSmoke
        Me.xrLblColCaixa.Dpi = 100.0!
        Me.xrLblColCaixa.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblColCaixa.LocationFloat = New DevExpress.Utils.PointFloat(994.0!, 0!)
        Me.xrLblColCaixa.Name = "xrLblColCaixa"
        Me.xrLblColCaixa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblColCaixa.SizeF = New System.Drawing.SizeF(115.0!, 14.0!)
        Me.xrLblColCaixa.StylePriority.UseBackColor = False
        Me.xrLblColCaixa.StylePriority.UseFont = False
        Me.xrLblColCaixa.StylePriority.UsePadding = False
        Me.xrLblColCaixa.Text = "Caixa"
        '
        'GroupFooterTotal
        '
        Me.GroupFooterTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.GroupFooterTotal.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel6, Me.XrLabel5, Me.XrLabel4, Me.XrLabel3, Me.XrLabel2, Me.XrLabel1, Me.xrLblTotalCaixaTexto, Me.xrLblTotalJuros, Me.xrLblTotalDesc, Me.xrLblTotalValorPago, Me.xrLblTotalValor})
        Me.GroupFooterTotal.Dpi = 100.0!
        Me.GroupFooterTotal.HeightF = 47.16666!
        Me.GroupFooterTotal.Name = "GroupFooterTotal"
        '
        'XrLabel6
        '
        Me.XrLabel6.BackColor = System.Drawing.Color.Transparent
        Me.XrLabel6.Dpi = 100.0!
        Me.XrLabel6.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel6.LocationFloat = New DevExpress.Utils.PointFloat(533.9999!, 32.0!)
        Me.XrLabel6.Name = "XrLabel6"
        Me.XrLabel6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel6.SizeF = New System.Drawing.SizeF(91.00006!, 14.0!)
        Me.XrLabel6.StylePriority.UseBackColor = False
        Me.XrLabel6.StylePriority.UseFont = False
        Me.XrLabel6.StylePriority.UsePadding = False
        XrSummary1.FormatString = "{0:#}"
        XrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.Count
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.XrLabel6.Summary = XrSummary1
        Me.XrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel5
        '
        Me.XrLabel5.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel5.Dpi = 100.0!
        Me.XrLabel5.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(533.9999!, 18.0!)
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(91.00006!, 14.0!)
        Me.XrLabel5.StylePriority.UseBackColor = False
        Me.XrLabel5.StylePriority.UseFont = False
        Me.XrLabel5.StylePriority.UsePadding = False
        Me.XrLabel5.StylePriority.UseTextAlignment = False
        Me.XrLabel5.Text = "Quantidade"
        Me.XrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel4
        '
        Me.XrLabel4.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel4.Dpi = 100.0!
        Me.XrLabel4.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(624.9999!, 18.0!)
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(91.00006!, 14.0!)
        Me.XrLabel4.StylePriority.UseBackColor = False
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.StylePriority.UsePadding = False
        Me.XrLabel4.StylePriority.UseTextAlignment = False
        Me.XrLabel4.Text = "Juros"
        Me.XrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel3
        '
        Me.XrLabel3.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel3.Dpi = 100.0!
        Me.XrLabel3.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(716.0!, 18.0!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(91.00006!, 14.0!)
        Me.XrLabel3.StylePriority.UseBackColor = False
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UsePadding = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        Me.XrLabel3.Text = "Desconto"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel2
        '
        Me.XrLabel2.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel2.Dpi = 100.0!
        Me.XrLabel2.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(807.0001!, 18.0!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(151.0!, 14.0!)
        Me.XrLabel2.StylePriority.UseBackColor = False
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UsePadding = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "Total pago"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel1
        '
        Me.XrLabel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(958.0!, 18.0!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(151.0!, 14.0!)
        Me.XrLabel1.StylePriority.UseBackColor = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UsePadding = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "Valor Oringinal"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'xrLblTotalCaixaTexto
        '
        Me.xrLblTotalCaixaTexto.Dpi = 100.0!
        Me.xrLblTotalCaixaTexto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalCaixaTexto.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrLblTotalCaixaTexto.Name = "xrLblTotalCaixaTexto"
        Me.xrLblTotalCaixaTexto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalCaixaTexto.SizeF = New System.Drawing.SizeF(1109.0!, 18.0!)
        Me.xrLblTotalCaixaTexto.StylePriority.UseFont = False
        Me.xrLblTotalCaixaTexto.StylePriority.UsePadding = False
        Me.xrLblTotalCaixaTexto.Text = "Totais"
        Me.xrLblTotalCaixaTexto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalJuros
        '
        Me.xrLblTotalJuros.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalJuros.Dpi = 100.0!
        Me.xrLblTotalJuros.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalJuros.LocationFloat = New DevExpress.Utils.PointFloat(624.9999!, 32.0!)
        Me.xrLblTotalJuros.Name = "xrLblTotalJuros"
        Me.xrLblTotalJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalJuros.SizeF = New System.Drawing.SizeF(91.00006!, 14.0!)
        Me.xrLblTotalJuros.StylePriority.UseBackColor = False
        Me.xrLblTotalJuros.StylePriority.UseFont = False
        Me.xrLblTotalJuros.StylePriority.UsePadding = False
        XrSummary2.FormatString = "{0:N2}"
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalJuros.Summary = XrSummary2
        Me.xrLblTotalJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalDesc
        '
        Me.xrLblTotalDesc.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalDesc.Dpi = 100.0!
        Me.xrLblTotalDesc.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalDesc.LocationFloat = New DevExpress.Utils.PointFloat(716.0!, 32.0!)
        Me.xrLblTotalDesc.Name = "xrLblTotalDesc"
        Me.xrLblTotalDesc.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalDesc.SizeF = New System.Drawing.SizeF(91.00006!, 14.0!)
        Me.xrLblTotalDesc.StylePriority.UseBackColor = False
        Me.xrLblTotalDesc.StylePriority.UseFont = False
        Me.xrLblTotalDesc.StylePriority.UsePadding = False
        XrSummary3.FormatString = "{0:N2}"
        XrSummary3.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalDesc.Summary = XrSummary3
        Me.xrLblTotalDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalValorPago
        '
        Me.xrLblTotalValorPago.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalValorPago.Dpi = 100.0!
        Me.xrLblTotalValorPago.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalValorPago.LocationFloat = New DevExpress.Utils.PointFloat(807.0001!, 32.0!)
        Me.xrLblTotalValorPago.Name = "xrLblTotalValorPago"
        Me.xrLblTotalValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalValorPago.SizeF = New System.Drawing.SizeF(150.9999!, 14.0!)
        Me.xrLblTotalValorPago.StylePriority.UseBackColor = False
        Me.xrLblTotalValorPago.StylePriority.UseFont = False
        Me.xrLblTotalValorPago.StylePriority.UsePadding = False
        XrSummary4.FormatString = "{0:N2}"
        XrSummary4.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalValorPago.Summary = XrSummary4
        Me.xrLblTotalValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalValor
        '
        Me.xrLblTotalValor.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTotalValor.Dpi = 100.0!
        Me.xrLblTotalValor.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrLblTotalValor.LocationFloat = New DevExpress.Utils.PointFloat(958.0!, 32.0!)
        Me.xrLblTotalValor.Name = "xrLblTotalValor"
        Me.xrLblTotalValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblTotalValor.SizeF = New System.Drawing.SizeF(151.0!, 14.0!)
        Me.xrLblTotalValor.StylePriority.UseBackColor = False
        Me.xrLblTotalValor.StylePriority.UseFont = False
        Me.xrLblTotalValor.StylePriority.UsePadding = False
        XrSummary5.FormatString = "{0:N2}"
        XrSummary5.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.xrLblTotalValor.Summary = XrSummary5
        Me.xrLblTotalValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'ReportFooter
        '
        Me.ReportFooter.Dpi = 100.0!
        Me.ReportFooter.HeightF = 0!
        Me.ReportFooter.Name = "ReportFooter"
        Me.ReportFooter.PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand
        '
        'xrRelatorioFinanceiroReceitasPeriodoDetalhada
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

    ' ReportHeader
    Friend WithEvents xrLblTitulo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblSubTitulo As DevExpress.XtraReports.UI.XRLabel
    Public WithEvents imgLogo As DevExpress.XtraReports.UI.XRPictureBox

    ' GroupHeaderColunas — cabeçalhos das colunas
    Friend WithEvents xrLblColCod As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColNomeProprietario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColDataPagto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColMesAno As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColValorTaxa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColFormaPgto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColCaixa As DevExpress.XtraReports.UI.XRLabel

    ' Detail — dados por linha
    Friend WithEvents xrLblDetCod As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetNomeProprietario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetHora As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetMesAno As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetFormaPgto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetCaixa As DevExpress.XtraReports.UI.XRLabel

    ' GroupFooterTotal — totais
    Friend WithEvents xrLblTotalCaixaTexto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalValorPago As DevExpress.XtraReports.UI.XRLabel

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
    Friend WithEvents XrLabel6 As XRLabel
    Friend WithEvents xrLblFiltro As XRLabel
End Class
