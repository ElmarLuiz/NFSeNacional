<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrFechamentoCaixaNFCeFormasPagamentosAbertura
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
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.lbRows = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNomeFormaPagamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValorTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.FormattingRule1 = New DevExpress.XtraReports.UI.FormattingRule()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.label6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbRows, Me.lbNomeFormaPagamento, Me.lbValorTotal})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 18.0!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbRows
        '
        Me.lbRows.Dpi = 100.0!
        Me.lbRows.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbRows.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lbRows.Name = "lbRows"
        Me.lbRows.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbRows.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.lbRows.SizeF = New System.Drawing.SizeF(37.67492!, 17.79168!)
        Me.lbRows.StylePriority.UseFont = False
        Me.lbRows.StylePriority.UseTextAlignment = False
        Me.lbRows.Text = "lbRows"
        Me.lbRows.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbNomeFormaPagamento
        '
        Me.lbNomeFormaPagamento.Dpi = 100.0!
        Me.lbNomeFormaPagamento.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbNomeFormaPagamento.LocationFloat = New DevExpress.Utils.PointFloat(37.67492!, 0!)
        Me.lbNomeFormaPagamento.Multiline = True
        Me.lbNomeFormaPagamento.Name = "lbNomeFormaPagamento"
        Me.lbNomeFormaPagamento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNomeFormaPagamento.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.lbNomeFormaPagamento.SizeF = New System.Drawing.SizeF(150.1749!, 17.79168!)
        Me.lbNomeFormaPagamento.StylePriority.UseFont = False
        Me.lbNomeFormaPagamento.StylePriority.UseTextAlignment = False
        Me.lbNomeFormaPagamento.Tag = "NomeFormaPagamento"
        Me.lbNomeFormaPagamento.Text = "lbNomeFormaPagamento"
        Me.lbNomeFormaPagamento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbValorTotal
        '
        Me.lbValorTotal.Dpi = 100.0!
        Me.lbValorTotal.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbValorTotal.LocationFloat = New DevExpress.Utils.PointFloat(193.854!, 0!)
        Me.lbValorTotal.Name = "lbValorTotal"
        Me.lbValorTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbValorTotal.SizeF = New System.Drawing.SizeF(86.14598!, 17.79168!)
        Me.lbValorTotal.StylePriority.UseFont = False
        Me.lbValorTotal.StylePriority.UseTextAlignment = False
        XrSummary1.FormatString = "{0:c2}"
        Me.lbValorTotal.Summary = XrSummary1
        Me.lbValorTotal.Tag = "ValorTotal|#,##0.00;(#,##0.00);##"
        Me.lbValorTotal.Text = "ValorTotal"
        Me.lbValorTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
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
        'FormattingRule1
        '
        Me.FormattingRule1.Name = "FormattingRule1"
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.label6})
        Me.PageHeader.Dpi = 100.0!
        Me.PageHeader.HeightF = 23.0!
        Me.PageHeader.Name = "PageHeader"
        '
        'label6
        '
        Me.label6.Dpi = 100.0!
        Me.label6.Font = New System.Drawing.Font("Lucida Sans Unicode", 10.0!, System.Drawing.FontStyle.Bold)
        Me.label6.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.label6.Name = "label6"
        Me.label6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label6.SizeF = New System.Drawing.SizeF(280.0!, 22.99999!)
        Me.label6.StylePriority.UseFont = False
        Me.label6.StylePriority.UseTextAlignment = False
        Me.label6.Text = "Formas de pagamentos da abertura"
        Me.label6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel1, Me.XrLabel2, Me.XrLabel3})
        Me.GroupHeader1.Dpi = 100.0!
        Me.GroupHeader1.HeightF = 23.00002!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'XrLabel1
        '
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(37.67492!, 23.00002!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "Nº"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel2
        '
        Me.XrLabel2.Dpi = 100.0!
        Me.XrLabel2.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(37.67492!, 0!)
        Me.XrLabel2.Multiline = True
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(150.1749!, 23.00002!)
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "Meio de pagamento"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel3
        '
        Me.XrLabel3.Dpi = 100.0!
        Me.XrLabel3.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(193.854!, 0!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(86.14598!, 23.00002!)
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        XrSummary2.FormatString = "{0:c2}"
        Me.XrLabel3.Summary = XrSummary2
        Me.XrLabel3.Text = "(R$)"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrFechamentoCaixaNFCeFormasPagamentosAbertura
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.PageHeader, Me.GroupHeader1})
        Me.FormattingRuleSheet.AddRange(New DevExpress.XtraReports.UI.FormattingRule() {Me.FormattingRule1})
        Me.Margins = New System.Drawing.Printing.Margins(0, 0, 0, 0)
        Me.PageHeight = 94
        Me.PageWidth = 280
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.PaperName = "80 x 420mm"
        Me.RollPaper = True
        Me.Version = "16.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents FormattingRule1 As DevExpress.XtraReports.UI.FormattingRule
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents label6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbRows As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNomeFormaPagamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValorTotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
End Class
