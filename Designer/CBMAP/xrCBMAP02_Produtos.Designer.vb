<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrCBMAP02_Produtos
    Inherits DevExpress.XtraReports.UI.XtraReport

    'XtraReport overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel8 = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.GroupFooter1 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.line3 = New DevExpress.XtraReports.UI.XRLine()
        Me.panel11 = New DevExpress.XtraReports.UI.XRPanel()
        Me.lbNumeroNotaFiscal2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCarimbo = New DevExpress.XtraReports.UI.XRLabel()
        Me.line2 = New DevExpress.XtraReports.UI.XRLine()
        Me.line1 = New DevExpress.XtraReports.UI.XRLine()
        Me.lbNumero1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDescricaoFatura = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbRecebimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDataRecebimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.panel7 = New DevExpress.XtraReports.UI.XRPanel()
        Me.XrLine5 = New DevExpress.XtraReports.UI.XRLine()
        Me.label19 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label18 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTotalNota = New DevExpress.XtraReports.UI.XRLabel()
        Me.label24 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbOBS = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.panel5 = New DevExpress.XtraReports.UI.XRPanel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.panel6 = New DevExpress.XtraReports.UI.XRPanel()
        Me.lbValor = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel4, Me.XrLabel5, Me.XrLabel6, Me.XrLabel7, Me.XrLabel8})
        Me.Detail.HeightF = 17.16666!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'XrLabel4
        '
        Me.XrLabel4.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel4.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(2.500176!, 0.0!)
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(76.99982!, 15.08333!)
        Me.XrLabel4.StylePriority.UseBorders = False
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.Tag = "CodProduto"
        Me.XrLabel4.Text = "CodProduto"
        '
        'XrLabel5
        '
        Me.XrLabel5.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel5.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(86.49872!, 0.0!)
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(335.3336!, 15.00005!)
        Me.XrLabel5.StylePriority.UseBorders = False
        Me.XrLabel5.StylePriority.UseFont = False
        Me.XrLabel5.Tag = "DescricaoProduto"
        Me.XrLabel5.Text = "DescricaoProduto"
        '
        'XrLabel6
        '
        Me.XrLabel6.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel6.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.XrLabel6.LocationFloat = New DevExpress.Utils.PointFloat(432.8755!, 0.0!)
        Me.XrLabel6.Name = "XrLabel6"
        Me.XrLabel6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel6.SizeF = New System.Drawing.SizeF(83.33316!, 15.00005!)
        Me.XrLabel6.StylePriority.UseBorders = False
        Me.XrLabel6.StylePriority.UseFont = False
        Me.XrLabel6.StylePriority.UseTextAlignment = False
        Me.XrLabel6.Tag = "Quantidade|#,##0.00;(#,##0.00);##"
        Me.XrLabel6.Text = "Quantidade"
        Me.XrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel7
        '
        Me.XrLabel7.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel7.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.XrLabel7.LocationFloat = New DevExpress.Utils.PointFloat(530.7919!, 0.0!)
        Me.XrLabel7.Name = "XrLabel7"
        Me.XrLabel7.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel7.SizeF = New System.Drawing.SizeF(107.208!, 13.0!)
        Me.XrLabel7.StylePriority.UseBorders = False
        Me.XrLabel7.StylePriority.UseFont = False
        Me.XrLabel7.StylePriority.UseTextAlignment = False
        Me.XrLabel7.Tag = "PrecoUnitario|#,##0.00;(#,##0.00);##"
        Me.XrLabel7.Text = "PrecoUnitario"
        Me.XrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel8
        '
        Me.XrLabel8.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel8.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.XrLabel8.LocationFloat = New DevExpress.Utils.PointFloat(668.3751!, 0.0!)
        Me.XrLabel8.Name = "XrLabel8"
        Me.XrLabel8.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel8.SizeF = New System.Drawing.SizeF(108.2917!, 15.00005!)
        Me.XrLabel8.StylePriority.UseBorders = False
        Me.XrLabel8.StylePriority.UseFont = False
        Me.XrLabel8.StylePriority.UseTextAlignment = False
        Me.XrLabel8.Tag = "TotalProduto|#,##0.00;(#,##0.00);##"
        Me.XrLabel8.Text = "TotalProduto"
        Me.XrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 10.0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 22.0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.line3, Me.panel11, Me.panel7})
        Me.GroupFooter1.HeightF = 116.4938!
        Me.GroupFooter1.Name = "GroupFooter1"
        Me.GroupFooter1.PrintAtBottom = True
        Me.GroupFooter1.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        '
        'line3
        '
        Me.line3.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid
        Me.line3.LineStyle = System.Drawing.Drawing2D.DashStyle.Dash
        Me.line3.LocationFloat = New DevExpress.Utils.PointFloat(0.4999399!, 37.53551!)
        Me.line3.Name = "line3"
        Me.line3.SizeF = New System.Drawing.SizeF(789.5001!, 11.45836!)
        Me.line3.StylePriority.UseBorderDashStyle = False
        '
        'panel11
        '
        Me.panel11.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid
        Me.panel11.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.panel11.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbNumeroNotaFiscal2, Me.lbCarimbo, Me.line2, Me.line1, Me.lbNumero1, Me.lbDescricaoFatura, Me.lbRecebimento, Me.lbDataRecebimento})
        Me.panel11.LocationFloat = New DevExpress.Utils.PointFloat(0.5000035!, 48.99387!)
        Me.panel11.Name = "panel11"
        Me.panel11.SizeF = New System.Drawing.SizeF(789.5!, 63.33328!)
        Me.panel11.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.panel11.StylePriority.UseBorderDashStyle = False
        Me.panel11.StylePriority.UseBorders = False
        '
        'lbNumeroNotaFiscal2
        '
        Me.lbNumeroNotaFiscal2.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbNumeroNotaFiscal2.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNumeroNotaFiscal2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbNumeroNotaFiscal2.LocationFloat = New DevExpress.Utils.PointFloat(39.5!, 24.04169!)
        Me.lbNumeroNotaFiscal2.Name = "lbNumeroNotaFiscal2"
        Me.lbNumeroNotaFiscal2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNumeroNotaFiscal2.SizeF = New System.Drawing.SizeF(122.9167!, 12.50001!)
        Me.lbNumeroNotaFiscal2.StylePriority.UseBorders = False
        Me.lbNumeroNotaFiscal2.StylePriority.UseFont = False
        Me.lbNumeroNotaFiscal2.StylePriority.UseForeColor = False
        Me.lbNumeroNotaFiscal2.Tag = "NumeroNota"
        Me.lbNumeroNotaFiscal2.Text = "nu"
        '
        'lbCarimbo
        '
        Me.lbCarimbo.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbCarimbo.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCarimbo.LocationFloat = New DevExpress.Utils.PointFloat(387.124!, 12.58329!)
        Me.lbCarimbo.Name = "lbCarimbo"
        Me.lbCarimbo.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCarimbo.SizeF = New System.Drawing.SizeF(106.6259!, 23.0!)
        Me.lbCarimbo.StylePriority.UseBorders = False
        Me.lbCarimbo.StylePriority.UseFont = False
        Me.lbCarimbo.StylePriority.UseTextAlignment = False
        Me.lbCarimbo.Text = "CARIMBO"
        Me.lbCarimbo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'line2
        '
        Me.line2.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.line2.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.line2.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.line2.LocationFloat = New DevExpress.Utils.PointFloat(385.124!, 0.0!)
        Me.line2.Name = "line2"
        Me.line2.SizeF = New System.Drawing.SizeF(2.0!, 63.33327!)
        Me.line2.StylePriority.UseBorders = False
        '
        'line1
        '
        Me.line1.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.line1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.line1.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.line1.LocationFloat = New DevExpress.Utils.PointFloat(234.3747!, 0.0!)
        Me.line1.Name = "line1"
        Me.line1.SizeF = New System.Drawing.SizeF(2.0!, 63.33327!)
        Me.line1.StylePriority.UseBorders = False
        '
        'lbNumero1
        '
        Me.lbNumero1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbNumero1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNumero1.LocationFloat = New DevExpress.Utils.PointFloat(2.000237!, 24.04169!)
        Me.lbNumero1.Name = "lbNumero1"
        Me.lbNumero1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNumero1.SizeF = New System.Drawing.SizeF(37.5!, 12.50001!)
        Me.lbNumero1.StylePriority.UseBorders = False
        Me.lbNumero1.StylePriority.UseFont = False
        Me.lbNumero1.StylePriority.UseTextAlignment = False
        Me.lbNumero1.Text = "N°:"
        Me.lbNumero1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbDescricaoFatura
        '
        Me.lbDescricaoFatura.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbDescricaoFatura.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDescricaoFatura.LocationFloat = New DevExpress.Utils.PointFloat(1.999997!, 1.041679!)
        Me.lbDescricaoFatura.Name = "lbDescricaoFatura"
        Me.lbDescricaoFatura.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.lbDescricaoFatura.SizeF = New System.Drawing.SizeF(232.3746!, 11.54166!)
        Me.lbDescricaoFatura.StylePriority.UseBorders = False
        Me.lbDescricaoFatura.StylePriority.UseFont = False
        Me.lbDescricaoFatura.StylePriority.UsePadding = False
        Me.lbDescricaoFatura.Text = "FATURA DE LOCAÇÃO DE BENS MÓVEIS"
        '
        'lbRecebimento
        '
        Me.lbRecebimento.Borders = DevExpress.XtraPrinting.BorderSide.Bottom
        Me.lbRecebimento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbRecebimento.LocationFloat = New DevExpress.Utils.PointFloat(387.124!, 1.041634!)
        Me.lbRecebimento.Name = "lbRecebimento"
        Me.lbRecebimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbRecebimento.SizeF = New System.Drawing.SizeF(402.376!, 11.54164!)
        Me.lbRecebimento.StylePriority.UseBorders = False
        Me.lbRecebimento.StylePriority.UseFont = False
        Me.lbRecebimento.StylePriority.UseTextAlignment = False
        Me.lbRecebimento.Tag = "MSGRecibo"
        Me.lbRecebimento.Text = "msg"
        Me.lbRecebimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify
        '
        'lbDataRecebimento
        '
        Me.lbDataRecebimento.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbDataRecebimento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDataRecebimento.LocationFloat = New DevExpress.Utils.PointFloat(236.3747!, 1.04167!)
        Me.lbDataRecebimento.Name = "lbDataRecebimento"
        Me.lbDataRecebimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.lbDataRecebimento.SizeF = New System.Drawing.SizeF(148.7493!, 11.54164!)
        Me.lbDataRecebimento.StylePriority.UseBorders = False
        Me.lbDataRecebimento.StylePriority.UseFont = False
        Me.lbDataRecebimento.StylePriority.UsePadding = False
        Me.lbDataRecebimento.StylePriority.UseTextAlignment = False
        Me.lbDataRecebimento.Text = "DATA DO RECEBIMENTO"
        Me.lbDataRecebimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'panel7
        '
        Me.panel7.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.panel7.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine5, Me.label19, Me.label18, Me.lbTotalNota, Me.label24, Me.lbOBS})
        Me.panel7.LocationFloat = New DevExpress.Utils.PointFloat(0.5000035!, 0.0!)
        Me.panel7.Name = "panel7"
        Me.panel7.SizeF = New System.Drawing.SizeF(789.5!, 37.53551!)
        Me.panel7.StylePriority.UseBorders = False
        '
        'XrLine5
        '
        Me.XrLine5.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.XrLine5.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLine5.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine5.LocationFloat = New DevExpress.Utils.PointFloat(645.4166!, 0.0!)
        Me.XrLine5.Name = "XrLine5"
        Me.XrLine5.SizeF = New System.Drawing.SizeF(2.083313!, 36.0!)
        Me.XrLine5.StylePriority.UseBorders = False
        '
        'label19
        '
        Me.label19.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label19.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.label19.LocationFloat = New DevExpress.Utils.PointFloat(39.5!, 20.73784!)
        Me.label19.Name = "label19"
        Me.label19.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label19.SizeF = New System.Drawing.SizeF(597.9999!, 15.26215!)
        Me.label19.StylePriority.UseBorders = False
        Me.label19.StylePriority.UseFont = False
        Me.label19.StylePriority.UseTextAlignment = False
        Me.label19.Tag = "ObservacaoNF"
        Me.label19.Text = "msg "
        Me.label19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'label18
        '
        Me.label18.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label18.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.label18.LocationFloat = New DevExpress.Utils.PointFloat(39.49998!, 3.464413!)
        Me.label18.Name = "label18"
        Me.label18.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label18.SizeF = New System.Drawing.SizeF(597.9999!, 17.27343!)
        Me.label18.StylePriority.UseBorders = False
        Me.label18.StylePriority.UseFont = False
        Me.label18.StylePriority.UseTextAlignment = False
        Me.label18.Tag = "ECFMsgPadrao"
        Me.label18.Text = "msg padrao"
        Me.label18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbTotalNota
        '
        Me.lbTotalNota.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbTotalNota.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalNota.LocationFloat = New DevExpress.Utils.PointFloat(653.2084!, 3.702291!)
        Me.lbTotalNota.Name = "lbTotalNota"
        Me.lbTotalNota.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbTotalNota.SizeF = New System.Drawing.SizeF(48.00006!, 17.03555!)
        Me.lbTotalNota.StylePriority.UseBorders = False
        Me.lbTotalNota.StylePriority.UseFont = False
        Me.lbTotalNota.Text = "TOTAL"
        '
        'label24
        '
        Me.label24.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label24.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.label24.LocationFloat = New DevExpress.Utils.PointFloat(701.2084!, 3.702291!)
        Me.label24.Name = "label24"
        Me.label24.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label24.SizeF = New System.Drawing.SizeF(79.5!, 17.03555!)
        Me.label24.StylePriority.UseBorders = False
        Me.label24.StylePriority.UseFont = False
        Me.label24.StylePriority.UseTextAlignment = False
        XrSummary1.FormatString = "{0:c2}"
        XrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.Custom
        Me.label24.Summary = XrSummary1
        Me.label24.Tag = "ValorNota|#,##0.00;(#,##0.00);##"
        Me.label24.Text = "ValorNota"
        Me.label24.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'lbOBS
        '
        Me.lbOBS.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbOBS.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOBS.LocationFloat = New DevExpress.Utils.PointFloat(1.999712!, 3.702291!)
        Me.lbOBS.Name = "lbOBS"
        Me.lbOBS.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbOBS.SizeF = New System.Drawing.SizeF(37.5!, 16.79768!)
        Me.lbOBS.StylePriority.UseBorders = False
        Me.lbOBS.StylePriority.UseFont = False
        Me.lbOBS.Text = "OBS:"
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.panel5, Me.panel6})
        Me.GroupHeader1.HeightF = 31.25006!
        Me.GroupHeader1.Name = "GroupHeader1"
        Me.GroupHeader1.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        '
        'panel5
        '
        Me.panel5.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.panel5.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel3, Me.XrLabel2, Me.XrLabel1, Me.label1})
        Me.panel5.LocationFloat = New DevExpress.Utils.PointFloat(0.5000035!, 0.0!)
        Me.panel5.Name = "panel5"
        Me.panel5.SizeF = New System.Drawing.SizeF(647.4999!, 29.16669!)
        Me.panel5.StylePriority.UseBorders = False
        '
        'XrLabel3
        '
        Me.XrLabel3.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel3.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(530.2919!, 3.750006!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(107.2079!, 23.0!)
        Me.XrLabel3.StylePriority.UseBorders = False
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        Me.XrLabel3.Text = "PREÇO UNITÁRIO"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel2
        '
        Me.XrLabel2.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel2.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(432.3755!, 3.749974!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(83.3331!, 23.0!)
        Me.XrLabel2.StylePriority.UseBorders = False
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "QUANTIDADE"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel1
        '
        Me.XrLabel1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(85.99872!, 3.749974!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(335.3336!, 23.0!)
        Me.XrLabel1.StylePriority.UseBorders = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "DESCRIÇÃO"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'label1
        '
        Me.label1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.label1.LocationFloat = New DevExpress.Utils.PointFloat(1.999712!, 3.749974!)
        Me.label1.Name = "label1"
        Me.label1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label1.SizeF = New System.Drawing.SizeF(77.00022!, 23.0!)
        Me.label1.StylePriority.UseBorders = False
        Me.label1.StylePriority.UseFont = False
        Me.label1.StylePriority.UseTextAlignment = False
        Me.label1.Text = "CÓDIGO"
        Me.label1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'panel6
        '
        Me.panel6.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Top Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.panel6.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbValor})
        Me.panel6.LocationFloat = New DevExpress.Utils.PointFloat(647.9998!, 0.0!)
        Me.panel6.Name = "panel6"
        Me.panel6.SizeF = New System.Drawing.SizeF(142.0002!, 29.16672!)
        Me.panel6.StylePriority.UseBorders = False
        '
        'lbValor
        '
        Me.lbValor.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbValor.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lbValor.LocationFloat = New DevExpress.Utils.PointFloat(16.75024!, 3.750006!)
        Me.lbValor.Name = "lbValor"
        Me.lbValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbValor.SizeF = New System.Drawing.SizeF(111.9167!, 23.0!)
        Me.lbValor.StylePriority.UseBorders = False
        Me.lbValor.StylePriority.UseFont = False
        Me.lbValor.StylePriority.UseTextAlignment = False
        Me.lbValor.Text = "VALOR"
        Me.lbValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrCBMAP02_Produtos
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.GroupFooter1, Me.GroupHeader1})
        Me.Margins = New System.Drawing.Printing.Margins(14, 14, 10, 22)
        Me.PageHeight = 205
        Me.PageWidth = 827
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.Version = "14.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents GroupFooter1 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents panel7 As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents XrLine5 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents label19 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label18 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbTotalNota As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label24 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbOBS As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents panel5 As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents label1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents panel6 As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents lbValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel5 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel7 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel8 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents line3 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents panel11 As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents lbNumeroNotaFiscal2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCarimbo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents line2 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents line1 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents lbNumero1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDescricaoFatura As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbRecebimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDataRecebimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
End Class
