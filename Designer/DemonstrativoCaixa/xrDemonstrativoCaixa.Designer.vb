<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrDemonstrativoCaixa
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrDemonstrativoCaixa))
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.lbNomeRelatorio = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDescricaoRelatorio = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel19 = New DevExpress.XtraReports.UI.XRLabel()
        Me.imgLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.GroupFooter1 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.lbObservacao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrResumoCaixa = New DevExpress.XtraReports.UI.XRSubreport()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrCaixaBanco = New DevExpress.XtraReports.UI.XRSubreport()
        Me.lbVendas = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrOutrasEntradas = New DevExpress.XtraReports.UI.XRSubreport()
        Me.xrVendas = New DevExpress.XtraReports.UI.XRSubreport()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.HeightF = 0.0!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 39.0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 39.0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbNomeRelatorio, Me.lbDescricaoRelatorio, Me.lbEmpresa, Me.XrLabel19, Me.imgLogo})
        Me.PageHeader.HeightF = 87.66675!
        Me.PageHeader.Name = "PageHeader"
        '
        'lbNomeRelatorio
        '
        Me.lbNomeRelatorio.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbNomeRelatorio.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lbNomeRelatorio.LocationFloat = New DevExpress.Utils.PointFloat(293.9168!, 13.0!)
        Me.lbNomeRelatorio.Name = "lbNomeRelatorio"
        Me.lbNomeRelatorio.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNomeRelatorio.SizeF = New System.Drawing.SizeF(499.0832!, 13.0!)
        Me.lbNomeRelatorio.StylePriority.UseBorders = False
        Me.lbNomeRelatorio.StylePriority.UseFont = False
        Me.lbNomeRelatorio.StylePriority.UseTextAlignment = False
        Me.lbNomeRelatorio.Text = "NomeRelatorio"
        Me.lbNomeRelatorio.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'lbDescricaoRelatorio
        '
        Me.lbDescricaoRelatorio.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbDescricaoRelatorio.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lbDescricaoRelatorio.LocationFloat = New DevExpress.Utils.PointFloat(86.99998!, 62.16666!)
        Me.lbDescricaoRelatorio.Multiline = True
        Me.lbDescricaoRelatorio.Name = "lbDescricaoRelatorio"
        Me.lbDescricaoRelatorio.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.lbDescricaoRelatorio.SizeF = New System.Drawing.SizeF(706.0!, 24.83335!)
        Me.lbDescricaoRelatorio.StylePriority.UseBorders = False
        Me.lbDescricaoRelatorio.StylePriority.UseFont = False
        Me.lbDescricaoRelatorio.StylePriority.UsePadding = False
        Me.lbDescricaoRelatorio.StylePriority.UseTextAlignment = False
        Me.lbDescricaoRelatorio.Text = "DescricaoRelatorio"
        Me.lbDescricaoRelatorio.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbEmpresa
        '
        Me.lbEmpresa.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbEmpresa.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lbEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(293.9168!, 0.0!)
        Me.lbEmpresa.Name = "lbEmpresa"
        Me.lbEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbEmpresa.SizeF = New System.Drawing.SizeF(499.0832!, 13.0!)
        Me.lbEmpresa.StylePriority.UseBorders = False
        Me.lbEmpresa.StylePriority.UseFont = False
        Me.lbEmpresa.StylePriority.UseTextAlignment = False
        Me.lbEmpresa.Text = "Valor"
        Me.lbEmpresa.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'XrLabel19
        '
        Me.XrLabel19.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel19.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.XrLabel19.LocationFloat = New DevExpress.Utils.PointFloat(693.9169!, 26.0!)
        Me.XrLabel19.Name = "XrLabel19"
        Me.XrLabel19.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel19.SizeF = New System.Drawing.SizeF(99.0831!, 13.0!)
        Me.XrLabel19.StylePriority.UseBorders = False
        Me.XrLabel19.StylePriority.UseFont = False
        Me.XrLabel19.StylePriority.UseTextAlignment = False
        Me.XrLabel19.Text = "V 1.0"
        Me.XrLabel19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'imgLogo
        '
        Me.imgLogo.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.imgLogo.Image = CType(resources.GetObject("imgLogo.Image"), System.Drawing.Image)
        Me.imgLogo.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.SizeF = New System.Drawing.SizeF(87.0!, 87.0!)
        Me.imgLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        Me.imgLogo.StylePriority.UseBorders = False
        Me.imgLogo.Tag = "LogoEmpresa"
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbObservacao, Me.xrResumoCaixa, Me.XrLabel1, Me.xrCaixaBanco, Me.lbVendas, Me.xrOutrasEntradas, Me.xrVendas})
        Me.GroupFooter1.HeightF = 646.0!
        Me.GroupFooter1.Name = "GroupFooter1"
        '
        'lbObservacao
        '
        Me.lbObservacao.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lbObservacao.Font = New System.Drawing.Font("Arial", 8.25!)
        Me.lbObservacao.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 143.0416!)
        Me.lbObservacao.Multiline = True
        Me.lbObservacao.Name = "lbObservacao"
        Me.lbObservacao.Padding = New DevExpress.XtraPrinting.PaddingInfo(6, 6, 6, 6, 100.0!)
        Me.lbObservacao.SizeF = New System.Drawing.SizeF(792.9999!, 24.83336!)
        Me.lbObservacao.StylePriority.UseBorders = False
        Me.lbObservacao.StylePriority.UseFont = False
        Me.lbObservacao.StylePriority.UsePadding = False
        Me.lbObservacao.StylePriority.UseTextAlignment = False
        Me.lbObservacao.Text = "Observações"
        Me.lbObservacao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'xrResumoCaixa
        '
        Me.xrResumoCaixa.LocationFloat = New DevExpress.Utils.PointFloat(0.0001033147!, 120.0417!)
        Me.xrResumoCaixa.Name = "xrResumoCaixa"
        Me.xrResumoCaixa.SizeF = New System.Drawing.SizeF(792.9998!, 22.99992!)
        '
        'XrLabel1
        '
        Me.XrLabel1.BackColor = System.Drawing.Color.LightGray
        Me.XrLabel1.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 97.0417!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(792.9999!, 23.0!)
        Me.XrLabel1.StylePriority.UseBackColor = False
        Me.XrLabel1.StylePriority.UseBorders = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UsePadding = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "RESUMO CAIXA"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrCaixaBanco
        '
        Me.xrCaixaBanco.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 73.08337!)
        Me.xrCaixaBanco.Name = "xrCaixaBanco"
        Me.xrCaixaBanco.SizeF = New System.Drawing.SizeF(792.9999!, 23.95834!)
        '
        'lbVendas
        '
        Me.lbVendas.BackColor = System.Drawing.Color.LightGray
        Me.lbVendas.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lbVendas.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lbVendas.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 50.08335!)
        Me.lbVendas.Name = "lbVendas"
        Me.lbVendas.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.lbVendas.SizeF = New System.Drawing.SizeF(792.9999!, 23.0!)
        Me.lbVendas.StylePriority.UseBackColor = False
        Me.lbVendas.StylePriority.UseBorders = False
        Me.lbVendas.StylePriority.UseFont = False
        Me.lbVendas.StylePriority.UsePadding = False
        Me.lbVendas.StylePriority.UseTextAlignment = False
        Me.lbVendas.Text = "DESPESAS"
        Me.lbVendas.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrOutrasEntradas
        '
        Me.xrOutrasEntradas.LocationFloat = New DevExpress.Utils.PointFloat(0.00003178914!, 23.00002!)
        Me.xrOutrasEntradas.Name = "xrOutrasEntradas"
        Me.xrOutrasEntradas.SizeF = New System.Drawing.SizeF(792.9999!, 27.08333!)
        '
        'xrVendas
        '
        Me.xrVendas.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.xrVendas.Name = "xrVendas"
        Me.xrVendas.SizeF = New System.Drawing.SizeF(793.0!, 23.0!)
        '
        'xrDemonstrativoCaixa
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.PageHeader, Me.GroupFooter1})
        Me.DesignerOptions.ShowDesignerHints = False
        Me.DesignerOptions.ShowExportWarnings = False
        Me.DesignerOptions.ShowPrintingWarnings = False
        Me.Margins = New System.Drawing.Printing.Margins(20, 14, 39, 39)
        Me.PageHeight = 1169
        Me.PageWidth = 827
        Me.PaperKind = System.Drawing.Printing.PaperKind.A4
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.ShowPreviewMarginLines = False
        Me.ShowPrintMarginsWarning = False
        Me.ShowPrintStatusDialog = False
        Me.Version = "14.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents imgLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents GroupFooter1 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents xrVendas As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents xrOutrasEntradas As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents lbObservacao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrResumoCaixa As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrCaixaBanco As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents lbVendas As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel19 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDescricaoRelatorio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNomeRelatorio As DevExpress.XtraReports.UI.XRLabel
End Class
