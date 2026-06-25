<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrFechamentoCaixaNFCeNotasCanceladas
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
        Me.lbQtdNotaCancelada = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValorNota = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.FormattingRule1 = New DevExpress.XtraReports.UI.FormattingRule()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.label6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.lbDataEmissao = New DevExpress.XtraReports.UI.XRLabel()
        Me.label13 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label14 = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbQtdNotaCancelada, Me.lbValorNota})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 18.0!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbQtdNotaCancelada
        '
        Me.lbQtdNotaCancelada.Dpi = 100.0!
        Me.lbQtdNotaCancelada.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbQtdNotaCancelada.LocationFloat = New DevExpress.Utils.PointFloat(0.5032275!, 0!)
        Me.lbQtdNotaCancelada.Name = "lbQtdNotaCancelada"
        Me.lbQtdNotaCancelada.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbQtdNotaCancelada.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.lbQtdNotaCancelada.SizeF = New System.Drawing.SizeF(131.4249!, 17.79134!)
        Me.lbQtdNotaCancelada.StylePriority.UseFont = False
        Me.lbQtdNotaCancelada.StylePriority.UseTextAlignment = False
        Me.lbQtdNotaCancelada.Tag = "NotasEmitidas"
        Me.lbQtdNotaCancelada.Text = "lbQtdNotaCancelada"
        Me.lbQtdNotaCancelada.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbValorNota
        '
        Me.lbValorNota.Dpi = 100.0!
        Me.lbValorNota.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbValorNota.LocationFloat = New DevExpress.Utils.PointFloat(144.3925!, 0!)
        Me.lbValorNota.Name = "lbValorNota"
        Me.lbValorNota.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbValorNota.SizeF = New System.Drawing.SizeF(135.6075!, 17.79134!)
        Me.lbValorNota.StylePriority.UseFont = False
        Me.lbValorNota.StylePriority.UseTextAlignment = False
        XrSummary1.FormatString = "{0:c2}"
        Me.lbValorNota.Summary = XrSummary1
        Me.lbValorNota.Tag = "ValorEntrada|#,##0.00;(#,##0.00);##"
        Me.lbValorNota.Text = "ValorNota"
        Me.lbValorNota.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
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
        Me.label6.Text = "Notas canceladas"
        Me.label6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbDataEmissao, Me.label13, Me.label14})
        Me.GroupHeader1.Dpi = 100.0!
        Me.GroupHeader1.HeightF = 46.0!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'lbDataEmissao
        '
        Me.lbDataEmissao.Dpi = 100.0!
        Me.lbDataEmissao.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lbDataEmissao.LocationFloat = New DevExpress.Utils.PointFloat(0.4814301!, 0!)
        Me.lbDataEmissao.Name = "lbDataEmissao"
        Me.lbDataEmissao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbDataEmissao.SizeF = New System.Drawing.SizeF(279.5186!, 23.0!)
        Me.lbDataEmissao.StylePriority.UseFont = False
        Me.lbDataEmissao.StylePriority.UseTextAlignment = False
        Me.lbDataEmissao.Tag = "DataEmissao"
        Me.lbDataEmissao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'label13
        '
        Me.label13.Dpi = 100.0!
        Me.label13.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.label13.LocationFloat = New DevExpress.Utils.PointFloat(0.4376988!, 23.0!)
        Me.label13.Name = "label13"
        Me.label13.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label13.SizeF = New System.Drawing.SizeF(132.0155!, 22.99999!)
        Me.label13.StylePriority.UseFont = False
        Me.label13.StylePriority.UseTextAlignment = False
        Me.label13.Text = "Qtd. notas emitidas"
        Me.label13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label14
        '
        Me.label14.Dpi = 100.0!
        Me.label14.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.label14.LocationFloat = New DevExpress.Utils.PointFloat(144.3265!, 22.99999!)
        Me.label14.Name = "label14"
        Me.label14.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label14.SizeF = New System.Drawing.SizeF(135.6735!, 23.0!)
        Me.label14.StylePriority.UseFont = False
        Me.label14.StylePriority.UseTextAlignment = False
        Me.label14.Text = "Valor"
        Me.label14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrFechamentoCaixaNFCeNotasCanceladas
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.PageHeader, Me.GroupHeader1})
        Me.FormattingRuleSheet.AddRange(New DevExpress.XtraReports.UI.FormattingRule() {Me.FormattingRule1})
        Me.Margins = New System.Drawing.Printing.Margins(0, 0, 0, 0)
        Me.PageHeight = 94
        Me.PageWidth = 280
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.PaperName = "80 x 420mm"
        Me.RollPaper = True
        Me.Scripts.OnBeforePrint = "xrFechamentoCaixaNFCeNotasCanceladas_BeforePrint"
        Me.Version = "16.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents FormattingRule1 As DevExpress.XtraReports.UI.FormattingRule
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents label6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents lbDataEmissao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label13 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label14 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbQtdNotaCancelada As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValorNota As DevExpress.XtraReports.UI.XRLabel
End Class
