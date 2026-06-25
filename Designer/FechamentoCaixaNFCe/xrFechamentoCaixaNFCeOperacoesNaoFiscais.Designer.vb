<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrFechamentoCaixaNFCeOperacoesNaoFiscais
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
        Me.lbFormaPagamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTipoMovimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValorTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.FormattingRule1 = New DevExpress.XtraReports.UI.FormattingRule()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label13 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label14 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDataEmissao = New DevExpress.XtraReports.UI.XRLabel()
        Me.label6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbFormaPagamento, Me.lbTipoMovimento, Me.lbValorTotal})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 18.0!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbFormaPagamento
        '
        Me.lbFormaPagamento.Dpi = 100.0!
        Me.lbFormaPagamento.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbFormaPagamento.LocationFloat = New DevExpress.Utils.PointFloat(76.67158!, 0!)
        Me.lbFormaPagamento.Name = "lbFormaPagamento"
        Me.lbFormaPagamento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbFormaPagamento.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.lbFormaPagamento.SizeF = New System.Drawing.SizeF(112.3634!, 17.79134!)
        Me.lbFormaPagamento.StylePriority.UseFont = False
        Me.lbFormaPagamento.StylePriority.UseTextAlignment = False
        Me.lbFormaPagamento.Tag = "NotasEmitidas"
        Me.lbFormaPagamento.Text = "lbTipoMovimento"
        Me.lbFormaPagamento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbTipoMovimento
        '
        Me.lbTipoMovimento.Dpi = 100.0!
        Me.lbTipoMovimento.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbTipoMovimento.LocationFloat = New DevExpress.Utils.PointFloat(1.006458!, 0!)
        Me.lbTipoMovimento.Name = "lbTipoMovimento"
        Me.lbTipoMovimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbTipoMovimento.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.lbTipoMovimento.SizeF = New System.Drawing.SizeF(70.76315!, 17.79134!)
        Me.lbTipoMovimento.StylePriority.UseFont = False
        Me.lbTipoMovimento.StylePriority.UseTextAlignment = False
        Me.lbTipoMovimento.Tag = "NotasEmitidas"
        Me.lbTipoMovimento.Text = "lbTipoMovimento"
        Me.lbTipoMovimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbValorTotal
        '
        Me.lbValorTotal.Dpi = 100.0!
        Me.lbValorTotal.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbValorTotal.LocationFloat = New DevExpress.Utils.PointFloat(193.3243!, 0!)
        Me.lbValorTotal.Name = "lbValorTotal"
        Me.lbValorTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbValorTotal.SizeF = New System.Drawing.SizeF(86.67574!, 17.79134!)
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
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel2, Me.label13, Me.label14, Me.lbDataEmissao})
        Me.GroupHeader1.Dpi = 100.0!
        Me.GroupHeader1.HeightF = 48.0!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'XrLabel2
        '
        Me.XrLabel2.Dpi = 100.0!
        Me.XrLabel2.Font = New System.Drawing.Font("Lucida Sans Unicode", 7.5!, System.Drawing.FontStyle.Bold)
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(76.67158!, 23.0!)
        Me.XrLabel2.Multiline = True
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(112.3634!, 23.00002!)
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "Meio de pagamento"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label13
        '
        Me.label13.Dpi = 100.0!
        Me.label13.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.label13.LocationFloat = New DevExpress.Utils.PointFloat(0.4158347!, 23.0!)
        Me.label13.Name = "label13"
        Me.label13.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label13.SizeF = New System.Drawing.SizeF(71.35378!, 22.99999!)
        Me.label13.StylePriority.UseFont = False
        Me.label13.StylePriority.UseTextAlignment = False
        Me.label13.Text = "Operação"
        Me.label13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label14
        '
        Me.label14.Dpi = 100.0!
        Me.label14.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.label14.LocationFloat = New DevExpress.Utils.PointFloat(193.3243!, 22.99998!)
        Me.label14.Name = "label14"
        Me.label14.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label14.SizeF = New System.Drawing.SizeF(86.67574!, 22.99999!)
        Me.label14.StylePriority.UseFont = False
        Me.label14.StylePriority.UseTextAlignment = False
        Me.label14.Text = "Valor"
        Me.label14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbDataEmissao
        '
        Me.lbDataEmissao.Dpi = 100.0!
        Me.lbDataEmissao.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lbDataEmissao.LocationFloat = New DevExpress.Utils.PointFloat(0.459568!, 0!)
        Me.lbDataEmissao.Name = "lbDataEmissao"
        Me.lbDataEmissao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbDataEmissao.SizeF = New System.Drawing.SizeF(279.5404!, 23.0!)
        Me.lbDataEmissao.StylePriority.UseFont = False
        Me.lbDataEmissao.StylePriority.UseTextAlignment = False
        Me.lbDataEmissao.Tag = "DataEmissao"
        Me.lbDataEmissao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'label6
        '
        Me.label6.Dpi = 100.0!
        Me.label6.Font = New System.Drawing.Font("Lucida Sans Unicode", 10.0!, System.Drawing.FontStyle.Bold)
        Me.label6.LocationFloat = New DevExpress.Utils.PointFloat(0.919136!, 0!)
        Me.label6.Name = "label6"
        Me.label6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label6.SizeF = New System.Drawing.SizeF(279.0809!, 22.99999!)
        Me.label6.StylePriority.UseFont = False
        Me.label6.StylePriority.UseTextAlignment = False
        Me.label6.Text = "Totalizadores não fiscais"
        Me.label6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.label6})
        Me.PageHeader.Dpi = 100.0!
        Me.PageHeader.HeightF = 26.0!
        Me.PageHeader.Name = "PageHeader"
        '
        'xrFechamentoCaixaNFCeOperacoesNaoFiscais
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.GroupHeader1, Me.PageHeader})
        Me.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.FormattingRuleSheet.AddRange(New DevExpress.XtraReports.UI.FormattingRule() {Me.FormattingRule1})
        Me.Margins = New System.Drawing.Printing.Margins(0, 0, 0, 0)
        Me.PageHeight = 94
        Me.PageWidth = 280
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.PaperName = "80 x 420mm"
        Me.RollPaper = True
        Me.Scripts.OnBeforePrint = "xrFechamentoCaixaNFCeNotasEmitidas_BeforePrint"
        Me.ScriptsSource = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.Version = "16.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents FormattingRule1 As DevExpress.XtraReports.UI.FormattingRule
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents lbTipoMovimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValorTotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label13 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label14 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDataEmissao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents lbFormaPagamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
End Class
