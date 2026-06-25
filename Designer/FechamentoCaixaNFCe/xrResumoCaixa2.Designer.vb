<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrResumoCaixa2
    Inherits DevExpress.XtraReports.UI.XtraReport

    'XtraReport overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Designer
    'It can be modified using the Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrResumoCaixa2))
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary3 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary4 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.imgLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.label14 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNumeroCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbUsuario = New DevExpress.XtraReports.UI.XRLabel()
        Me.line1 = New DevExpress.XtraReports.UI.XRLine()
        Me.label7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.line2 = New DevExpress.XtraReports.UI.XRLine()
        Me.lbData = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCodEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbResumo = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeader2 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.label2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.FormattingRule1 = New DevExpress.XtraReports.UI.FormattingRule()
        Me.label8 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.lbTipoMovimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter2 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.label9 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label10 = New DevExpress.XtraReports.UI.XRLabel()
        Me.line3 = New DevExpress.XtraReports.UI.XRLine()
        Me.line4 = New DevExpress.XtraReports.UI.XRLine()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.label12 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label13 = New DevExpress.XtraReports.UI.XRLabel()
        Me.line6 = New DevExpress.XtraReports.UI.XRLine()
        Me.label11 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbSaldoTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbSaldoCaixa = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine1 = New DevExpress.XtraReports.UI.XRLine()
        Me.line5 = New DevExpress.XtraReports.UI.XRLine()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.lbUsuario2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrPageInfo2 = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.VerificaTipoMovimento = New DevExpress.XtraReports.UI.CalculatedField()
        Me.VerificaValores = New DevExpress.XtraReports.UI.CalculatedField()
        Me.VerificaTotais = New DevExpress.XtraReports.UI.CalculatedField()
        Me.VerificaTotal = New DevExpress.XtraReports.UI.CalculatedField()
        Me.SaldoTotal = New DevExpress.XtraReports.UI.CalculatedField()
        Me.MostraFormaPagamento = New DevExpress.XtraReports.UI.CalculatedField()
        Me.MostrarSaldoDinheiro = New DevExpress.XtraReports.UI.CalculatedField()
        Me.lbLGPT = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 1.113016!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'TopMargin
        '
        Me.TopMargin.Dpi = 100.0!
        Me.TopMargin.HeightF = 0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.Dpi = 100.0!
        Me.BottomMargin.HeightF = 0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.imgLogo, Me.label14, Me.lbNumeroCaixa, Me.XrLabel6, Me.XrLabel1, Me.label3, Me.label6, Me.label5, Me.label4, Me.lbUsuario, Me.line1, Me.label7, Me.line2, Me.lbData, Me.lbValor, Me.XrLabel5, Me.lbCodEmpresa, Me.lbResumo})
        Me.PageHeader.Dpi = 100.0!
        Me.PageHeader.HeightF = 167.0521!
        Me.PageHeader.Name = "PageHeader"
        '
        'imgLogo
        '
        Me.imgLogo.Dpi = 100.0!
        Me.imgLogo.Image = CType(resources.GetObject("imgLogo.Image"), System.Drawing.Image)
        Me.imgLogo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.SizeF = New System.Drawing.SizeF(46.91721!, 55.33332!)
        Me.imgLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'label14
        '
        Me.label14.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.NumeroCaixa")})
        Me.label14.Dpi = 100.0!
        Me.label14.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label14.LocationFloat = New DevExpress.Utils.PointFloat(71.99998!, 123.4344!)
        Me.label14.Name = "label14"
        Me.label14.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label14.SizeF = New System.Drawing.SizeF(32.41658!, 13.82999!)
        Me.label14.StylePriority.UseFont = False
        '
        'lbNumeroCaixa
        '
        Me.lbNumeroCaixa.Dpi = 100.0!
        Me.lbNumeroCaixa.Font = New System.Drawing.Font("Arial", 9.75!)
        Me.lbNumeroCaixa.LocationFloat = New DevExpress.Utils.PointFloat(2.000007!, 123.4344!)
        Me.lbNumeroCaixa.Name = "lbNumeroCaixa"
        Me.lbNumeroCaixa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNumeroCaixa.SizeF = New System.Drawing.SizeF(69.99997!, 13.83331!)
        Me.lbNumeroCaixa.StylePriority.UseFont = False
        Me.lbNumeroCaixa.Text = "Caixa:"
        '
        'XrLabel6
        '
        Me.XrLabel6.Dpi = 100.0!
        Me.XrLabel6.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel6.LocationFloat = New DevExpress.Utils.PointFloat(57.83331!, 13.83333!)
        Me.XrLabel6.Name = "XrLabel6"
        Me.XrLabel6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel6.SizeF = New System.Drawing.SizeF(194.625!, 13.83333!)
        Me.XrLabel6.StylePriority.UseFont = False
        Me.XrLabel6.StylePriority.UseTextAlignment = False
        Me.XrLabel6.Text = "Relatório Caixa Reduzido"
        Me.XrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel1
        '
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(252.4583!, 13.83333!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(28.54172!, 13.83333!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "v 1.0"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'label3
        '
        Me.label3.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.DataAbertura")})
        Me.label3.Dpi = 100.0!
        Me.label3.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.label3.LocationFloat = New DevExpress.Utils.PointFloat(157.4584!, 103.0178!)
        Me.label3.Name = "label3"
        Me.label3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label3.SizeF = New System.Drawing.SizeF(123.0416!, 13.83!)
        Me.label3.StylePriority.UseFont = False
        Me.label3.StylePriority.UseTextAlignment = False
        Me.label3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'label6
        '
        Me.label6.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "observacao")})
        Me.label6.Dpi = 100.0!
        Me.label6.Font = New System.Drawing.Font("Arial", 9.75!)
        Me.label6.LocationFloat = New DevExpress.Utils.PointFloat(90.66667!, 143.1845!)
        Me.label6.Name = "label6"
        Me.label6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label6.SizeF = New System.Drawing.SizeF(189.3333!, 13.83002!)
        Me.label6.StylePriority.UseFont = False
        Me.label6.Text = "label6"
        '
        'label5
        '
        Me.label5.Dpi = 100.0!
        Me.label5.Font = New System.Drawing.Font("Arial", 9.75!)
        Me.label5.LocationFloat = New DevExpress.Utils.PointFloat(2.000006!, 143.1812!)
        Me.label5.Name = "label5"
        Me.label5.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label5.SizeF = New System.Drawing.SizeF(88.66666!, 13.83331!)
        Me.label5.StylePriority.UseFont = False
        Me.label5.Text = "Observação:"
        '
        'label4
        '
        Me.label4.Dpi = 100.0!
        Me.label4.Font = New System.Drawing.Font("Arial", 9.75!)
        Me.label4.LocationFloat = New DevExpress.Utils.PointFloat(2.000006!, 103.0178!)
        Me.label4.Name = "label4"
        Me.label4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label4.SizeF = New System.Drawing.SizeF(125.7084!, 13.83334!)
        Me.label4.StylePriority.UseFont = False
        Me.label4.Text = "Data de abertura:"
        '
        'lbUsuario
        '
        Me.lbUsuario.Dpi = 100.0!
        Me.lbUsuario.Font = New System.Drawing.Font("Arial", 9.75!)
        Me.lbUsuario.LocationFloat = New DevExpress.Utils.PointFloat(1.999982!, 83.01776!)
        Me.lbUsuario.Name = "lbUsuario"
        Me.lbUsuario.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbUsuario.SizeF = New System.Drawing.SizeF(146.5417!, 13.83333!)
        Me.lbUsuario.StylePriority.UseFont = False
        Me.lbUsuario.Text = "Caixa aberto por:"
        '
        'line1
        '
        Me.line1.Dpi = 100.0!
        Me.line1.LocationFloat = New DevExpress.Utils.PointFloat(2.000006!, 80.22607!)
        Me.line1.Name = "line1"
        Me.line1.SizeF = New System.Drawing.SizeF(280.0!, 2.0!)
        '
        'label7
        '
        Me.label7.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "Usuario")})
        Me.label7.Dpi = 100.0!
        Me.label7.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label7.LocationFloat = New DevExpress.Utils.PointFloat(158.4167!, 83.01776!)
        Me.label7.Name = "label7"
        Me.label7.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label7.SizeF = New System.Drawing.SizeF(122.5833!, 13.83!)
        Me.label7.StylePriority.UseFont = False
        Me.label7.StylePriority.UseTextAlignment = False
        Me.label7.Text = "label7"
        Me.label7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'line2
        '
        Me.line2.Dpi = 100.0!
        Me.line2.LocationFloat = New DevExpress.Utils.PointFloat(1.000021!, 163.0178!)
        Me.line2.Name = "line2"
        Me.line2.SizeF = New System.Drawing.SizeF(280.0!, 2.0!)
        '
        'lbData
        '
        Me.lbData.Dpi = 100.0!
        Me.lbData.Font = New System.Drawing.Font("Arial", 9.75!)
        Me.lbData.LocationFloat = New DevExpress.Utils.PointFloat(57.83331!, 41.49999!)
        Me.lbData.Name = "lbData"
        Me.lbData.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbData.SizeF = New System.Drawing.SizeF(225.1667!, 13.83333!)
        Me.lbData.StylePriority.UseFont = False
        Me.lbData.StylePriority.UseTextAlignment = False
        Me.lbData.Text = "lbData"
        Me.lbData.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'lbValor
        '
        Me.lbValor.Dpi = 100.0!
        Me.lbValor.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lbValor.LocationFloat = New DevExpress.Utils.PointFloat(225.7082!, 63.54167!)
        Me.lbValor.Name = "lbValor"
        Me.lbValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbValor.SizeF = New System.Drawing.SizeF(54.79178!, 13.83333!)
        Me.lbValor.StylePriority.UseFont = False
        Me.lbValor.StylePriority.UseTextAlignment = False
        Me.lbValor.Text = "Valor"
        Me.lbValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel5
        '
        Me.XrLabel5.Dpi = 100.0!
        Me.XrLabel5.Font = New System.Drawing.Font("Arial", 9.75!)
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(57.83331!, 27.66666!)
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(224.1667!, 13.83333!)
        Me.XrLabel5.StylePriority.UseFont = False
        Me.XrLabel5.StylePriority.UseTextAlignment = False
        Me.XrLabel5.Text = "Módulos integrados v3.0 rev 0.29"
        Me.XrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'lbCodEmpresa
        '
        Me.lbCodEmpresa.Dpi = 100.0!
        Me.lbCodEmpresa.Font = New System.Drawing.Font("Arial", 6.0!, System.Drawing.FontStyle.Bold)
        Me.lbCodEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(57.83331!, 0!)
        Me.lbCodEmpresa.Name = "lbCodEmpresa"
        Me.lbCodEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCodEmpresa.SizeF = New System.Drawing.SizeF(223.1667!, 13.83333!)
        Me.lbCodEmpresa.StylePriority.UseFont = False
        Me.lbCodEmpresa.StylePriority.UseTextAlignment = False
        Me.lbCodEmpresa.Text = "lbCodEmpresa"
        Me.lbCodEmpresa.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.lbCodEmpresa.WordWrap = False
        '
        'lbResumo
        '
        Me.lbResumo.Dpi = 100.0!
        Me.lbResumo.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lbResumo.LocationFloat = New DevExpress.Utils.PointFloat(1.999982!, 63.54167!)
        Me.lbResumo.Name = "lbResumo"
        Me.lbResumo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbResumo.SizeF = New System.Drawing.SizeF(70.0!, 13.83333!)
        Me.lbResumo.StylePriority.UseFont = False
        Me.lbResumo.StylePriority.UseTextAlignment = False
        Me.lbResumo.Text = "Resumo"
        Me.lbResumo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'GroupHeader2
        '
        Me.GroupHeader2.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.label2, Me.label8})
        Me.GroupHeader2.Dpi = 100.0!
        Me.GroupHeader2.HeightF = 17.1661!
        Me.GroupHeader2.Name = "GroupHeader2"
        '
        'label2
        '
        Me.label2.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "NomeFormaPagamento")})
        Me.label2.Dpi = 100.0!
        Me.label2.Font = New System.Drawing.Font("Arial", 6.0!)
        Me.label2.FormattingRules.Add(Me.FormattingRule1)
        Me.label2.LocationFloat = New DevExpress.Utils.PointFloat(2.000061!, 0!)
        Me.label2.Name = "label2"
        Me.label2.SizeF = New System.Drawing.SizeF(125.7083!, 13.83333!)
        Me.label2.StylePriority.UseFont = False
        Me.label2.Text = "NomeFormaPagamento"
        '
        'FormattingRule1
        '
        Me.FormattingRule1.Condition = "[TipoMovimento]  ==  'C'"
        '
        '
        '
        Me.FormattingRule1.Formatting.ForeColor = System.Drawing.Color.Blue
        Me.FormattingRule1.Name = "FormattingRule1"
        '
        'label8
        '
        Me.label8.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "VerificaValores")})
        Me.label8.Dpi = 100.0!
        Me.label8.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label8.FormattingRules.Add(Me.FormattingRule1)
        Me.label8.LocationFloat = New DevExpress.Utils.PointFloat(158.4167!, 0!)
        Me.label8.Name = "label8"
        Me.label8.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label8.SizeF = New System.Drawing.SizeF(122.0833!, 13.83333!)
        Me.label8.StylePriority.UseFont = False
        Me.label8.StylePriority.UseTextAlignment = False
        XrSummary1.FormatString = "{0:c2}"
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.label8.Summary = XrSummary1
        Me.label8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbTipoMovimento})
        Me.GroupHeader1.Dpi = 100.0!
        Me.GroupHeader1.HeightF = 11.45835!
        Me.GroupHeader1.Level = 1
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'lbTipoMovimento
        '
        Me.lbTipoMovimento.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "VerificaTipoMovimento")})
        Me.lbTipoMovimento.Dpi = 100.0!
        Me.lbTipoMovimento.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lbTipoMovimento.LocationFloat = New DevExpress.Utils.PointFloat(2.000061!, 0!)
        Me.lbTipoMovimento.Name = "lbTipoMovimento"
        Me.lbTipoMovimento.SizeF = New System.Drawing.SizeF(277.9999!, 11.45835!)
        Me.lbTipoMovimento.StylePriority.UseFont = False
        Me.lbTipoMovimento.StylePriority.UseTextAlignment = False
        Me.lbTipoMovimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'GroupFooter2
        '
        Me.GroupFooter2.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.label9, Me.label10, Me.line3, Me.line4})
        Me.GroupFooter2.Dpi = 100.0!
        Me.GroupFooter2.Expanded = False
        Me.GroupFooter2.HeightF = 31.93493!
        Me.GroupFooter2.Level = 1
        Me.GroupFooter2.Name = "GroupFooter2"
        '
        'label9
        '
        Me.label9.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.VerificaTotal")})
        Me.label9.Dpi = 100.0!
        Me.label9.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.label9.LocationFloat = New DevExpress.Utils.PointFloat(0!, 4.500071!)
        Me.label9.Name = "label9"
        Me.label9.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label9.SizeF = New System.Drawing.SizeF(148.5417!, 17.43486!)
        Me.label9.StylePriority.UseFont = False
        '
        'label10
        '
        Me.label10.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "VerificaValores")})
        Me.label10.Dpi = 100.0!
        Me.label10.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label10.LocationFloat = New DevExpress.Utils.PointFloat(168.75!, 4.500046!)
        Me.label10.Name = "label10"
        Me.label10.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label10.SizeF = New System.Drawing.SizeF(113.75!, 10.0!)
        Me.label10.StylePriority.UseFont = False
        Me.label10.StylePriority.UseTextAlignment = False
        XrSummary2.FormatString = "{0:c2}"
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.label10.Summary = XrSummary2
        Me.label10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'line3
        '
        Me.line3.Dpi = 100.0!
        Me.line3.LocationFloat = New DevExpress.Utils.PointFloat(0.5!, 2.5!)
        Me.line3.Name = "line3"
        Me.line3.SizeF = New System.Drawing.SizeF(280.0!, 2.0!)
        '
        'line4
        '
        Me.line4.Dpi = 100.0!
        Me.line4.LocationFloat = New DevExpress.Utils.PointFloat(0.5!, 27.5!)
        Me.line4.Name = "line4"
        Me.line4.SizeF = New System.Drawing.SizeF(280.0!, 2.0!)
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.label12, Me.label13, Me.line6, Me.label11, Me.lbSaldoTotal, Me.lbSaldoCaixa, Me.XrLine1})
        Me.ReportFooter.Dpi = 100.0!
        Me.ReportFooter.HeightF = 64.64207!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'label12
        '
        Me.label12.Dpi = 100.0!
        Me.label12.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label12.LocationFloat = New DevExpress.Utils.PointFloat(0!, 20.74999!)
        Me.label12.Name = "label12"
        Me.label12.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label12.SizeF = New System.Drawing.SizeF(92.29172!, 13.83333!)
        Me.label12.StylePriority.UseFont = False
        Me.label12.Text = "Apenas dinheiro:"
        '
        'label13
        '
        Me.label13.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "MostrarSaldoDinheiro")})
        Me.label13.Dpi = 100.0!
        Me.label13.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label13.LocationFloat = New DevExpress.Utils.PointFloat(151.4167!, 20.74998!)
        Me.label13.Name = "label13"
        Me.label13.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label13.SizeF = New System.Drawing.SizeF(129.0833!, 13.83333!)
        Me.label13.StylePriority.UseFont = False
        Me.label13.StylePriority.UseTextAlignment = False
        XrSummary3.FormatString = "{0:c2}"
        XrSummary3.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.label13.Summary = XrSummary3
        Me.label13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'line6
        '
        Me.line6.Dpi = 100.0!
        Me.line6.LocationFloat = New DevExpress.Utils.PointFloat(1.5!, 40.87502!)
        Me.line6.Name = "line6"
        Me.line6.SizeF = New System.Drawing.SizeF(280.0!, 2.0!)
        '
        'label11
        '
        Me.label11.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.SaldoTotal")})
        Me.label11.Dpi = 100.0!
        Me.label11.Font = New System.Drawing.Font("Arial", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label11.LocationFloat = New DevExpress.Utils.PointFloat(156.4584!, 44.875!)
        Me.label11.Name = "label11"
        Me.label11.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label11.SizeF = New System.Drawing.SizeF(126.0416!, 13.83333!)
        Me.label11.StylePriority.UseFont = False
        Me.label11.StylePriority.UseTextAlignment = False
        XrSummary4.FormatString = "{0:c2}"
        XrSummary4.Running = DevExpress.XtraReports.UI.SummaryRunning.Report
        Me.label11.Summary = XrSummary4
        Me.label11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'lbSaldoTotal
        '
        Me.lbSaldoTotal.Dpi = 100.0!
        Me.lbSaldoTotal.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbSaldoTotal.LocationFloat = New DevExpress.Utils.PointFloat(1.999982!, 44.87501!)
        Me.lbSaldoTotal.Name = "lbSaldoTotal"
        Me.lbSaldoTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbSaldoTotal.SizeF = New System.Drawing.SizeF(102.2917!, 13.83333!)
        Me.lbSaldoTotal.StylePriority.UseFont = False
        Me.lbSaldoTotal.Text = "Saldo total:"
        '
        'lbSaldoCaixa
        '
        Me.lbSaldoCaixa.Dpi = 100.0!
        Me.lbSaldoCaixa.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbSaldoCaixa.LocationFloat = New DevExpress.Utils.PointFloat(2.000061!, 0!)
        Me.lbSaldoCaixa.Name = "lbSaldoCaixa"
        Me.lbSaldoCaixa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbSaldoCaixa.SizeF = New System.Drawing.SizeF(245.0!, 15.20833!)
        Me.lbSaldoCaixa.StylePriority.UseFont = False
        Me.lbSaldoCaixa.Text = "(=) Saldo do caixa"
        '
        'XrLine1
        '
        Me.XrLine1.Dpi = 100.0!
        Me.XrLine1.LocationFloat = New DevExpress.Utils.PointFloat(3.000008!, 62.64207!)
        Me.XrLine1.Name = "XrLine1"
        Me.XrLine1.SizeF = New System.Drawing.SizeF(280.0!, 2.0!)
        '
        'line5
        '
        Me.line5.Dpi = 100.0!
        Me.line5.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.line5.Name = "line5"
        Me.line5.SizeF = New System.Drawing.SizeF(280.0!, 2.0!)
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbLGPT, Me.lbUsuario2, Me.XrPageInfo2, Me.line5})
        Me.PageFooter.Dpi = 100.0!
        Me.PageFooter.HeightF = 70.83!
        Me.PageFooter.Name = "PageFooter"
        '
        'lbUsuario2
        '
        Me.lbUsuario2.Dpi = 100.0!
        Me.lbUsuario2.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.lbUsuario2.LocationFloat = New DevExpress.Utils.PointFloat(186.5833!, 3.0!)
        Me.lbUsuario2.Name = "lbUsuario2"
        Me.lbUsuario2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbUsuario2.SizeF = New System.Drawing.SizeF(95.41675!, 17.0!)
        Me.lbUsuario2.StylePriority.UseFont = False
        Me.lbUsuario2.StylePriority.UseTextAlignment = False
        Me.lbUsuario2.Text = "lbUsuario2"
        '
        'XrPageInfo2
        '
        Me.XrPageInfo2.Dpi = 100.0!
        Me.XrPageInfo2.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.XrPageInfo2.Format = "{0:dddd, dd - MMMM - yyyy  -  HH:mm}"
        Me.XrPageInfo2.LocationFloat = New DevExpress.Utils.PointFloat(0.9999695!, 3.0!)
        Me.XrPageInfo2.Name = "XrPageInfo2"
        Me.XrPageInfo2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrPageInfo2.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime
        Me.XrPageInfo2.SizeF = New System.Drawing.SizeF(177.5833!, 17.0!)
        Me.XrPageInfo2.StylePriority.UseFont = False
        '
        'VerificaTipoMovimento
        '
        Me.VerificaTipoMovimento.Expression = "Iif([TipoMovimento]  ==  'A', '(+) Saldo inicial' , Iif([TipoMovimento]  ==  'E' " &
    ",'(+) Todos as entradas'  ,[TipoMovimento]='C','(+) Todos os creditos', '(-) Tod" &
    "as as saídas'))"
        Me.VerificaTipoMovimento.Name = "VerificaTipoMovimento"
        '
        'VerificaValores
        '
        Me.VerificaValores.Expression = "Iif([TipoMovimento]  ==  'A'  Or [TipoMovimento]  ==  'E'  Or [TipoMovimento]  ==" &
    "  'C' , [ValorEntrada] , [ValorSaida] )"
        Me.VerificaValores.Name = "VerificaValores"
        '
        'VerificaTotais
        '
        Me.VerificaTotais.Expression = "Iif([TipoMovimento]  ==  'A', 'Total da abertura de caixa:' , Iif([TipoMovimento]" &
    "  ==  'E','Total de entrada:',[TipoMovimento]  ==  'C','Total de  crédito:' , 'T" &
    "otal de saída' ) )"
        Me.VerificaTotais.Name = "VerificaTotais"
        '
        'VerificaTotal
        '
        Me.VerificaTotal.Expression = "Iif([TipoMovimento] == 'A', 'Total de abertura de caixa:' , " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Iif([TipoMovimento]" &
    " == 'E' ,'Total de entrada:' ," & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Iif([TipoMovimento] == 'C' ,'Total de crédito:' " &
    ",'Total de saída:' )))"
        Me.VerificaTotal.Name = "VerificaTotal"
        '
        'SaldoTotal
        '
        Me.SaldoTotal.Expression = "Iif([TipoMovimento] == 'A'  Or [TipoMovimento] == 'E'  Or [TipoMovimento] == 'C' " &
    " Or [TipoMovimento] == 'S' , [ValorEntrada]  - [ValorSaida] , 0 )"
        Me.SaldoTotal.Name = "SaldoTotal"
        '
        'MostraFormaPagamento
        '
        Me.MostraFormaPagamento.Expression = resources.GetString("MostraFormaPagamento.Expression")
        Me.MostraFormaPagamento.Name = "MostraFormaPagamento"
        '
        'MostrarSaldoDinheiro
        '
        Me.MostrarSaldoDinheiro.Expression = resources.GetString("MostrarSaldoDinheiro.Expression")
        Me.MostrarSaldoDinheiro.Name = "MostrarSaldoDinheiro"
        '
        'lbLGPT
        '
        Me.lbLGPT.Dpi = 100.0!
        Me.lbLGPT.Font = New System.Drawing.Font("Arial", 6.0!, System.Drawing.FontStyle.Italic)
        Me.lbLGPT.LocationFloat = New DevExpress.Utils.PointFloat(0.4999998!, 21.99999!)
        Me.lbLGPT.Name = "lbLGPT"
        Me.lbLGPT.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbLGPT.SizeF = New System.Drawing.SizeF(279.5!, 48.83!)
        Me.lbLGPT.StylePriority.UseFont = False
        Me.lbLGPT.StylePriority.UseTextAlignment = False
        Me.lbLGPT.Text = resources.GetString("lbLGPT.Text")
        Me.lbLGPT.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'xrResumoCaixa2
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.PageHeader, Me.GroupHeader2, Me.GroupHeader1, Me.GroupFooter2, Me.ReportFooter, Me.PageFooter})
        Me.CalculatedFields.AddRange(New DevExpress.XtraReports.UI.CalculatedField() {Me.VerificaTipoMovimento, Me.VerificaValores, Me.VerificaTotais, Me.VerificaTotal, Me.SaldoTotal, Me.MostraFormaPagamento, Me.MostrarSaldoDinheiro})
        Me.FormattingRuleSheet.AddRange(New DevExpress.XtraReports.UI.FormattingRule() {Me.FormattingRule1})
        Me.Margins = New System.Drawing.Printing.Margins(0, 0, 0, 0)
        Me.PageHeight = 1655
        Me.PageWidth = 283
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.PaperName = "80 x 420mm"
        Me.RollPaper = True
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.Version = "16.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents lbData As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel5 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCodEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbResumo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label5 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbUsuario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents line1 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents label7 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents line2 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents GroupHeader2 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents label2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label8 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents lbTipoMovimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label9 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label10 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents line3 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents line4 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents label12 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label13 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents line6 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents label11 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbSaldoTotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents line5 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents lbSaldoCaixa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents XrLine1 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents lbUsuario2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPageInfo2 As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents XrLabel6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents VerificaTipoMovimento As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents VerificaValores As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents VerificaTotais As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents VerificaTotal As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents SaldoTotal As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents MostraFormaPagamento As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents MostrarSaldoDinheiro As DevExpress.XtraReports.UI.CalculatedField
    Friend WithEvents GroupFooter2 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents lbNumeroCaixa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label14 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents imgLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents FormattingRule1 As DevExpress.XtraReports.UI.FormattingRule
    Friend WithEvents lbLGPT As DevExpress.XtraReports.UI.XRLabel
End Class
