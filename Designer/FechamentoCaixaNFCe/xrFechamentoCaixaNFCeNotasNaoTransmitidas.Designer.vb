<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrFechamentoCaixaNFCeNotasNaoTransmitidas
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
        Dim XrSummary3 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.lbNumeroDocumentos = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValorNota = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.FormattingRule1 = New DevExpress.XtraReports.UI.FormattingRule()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.label6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.label13 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label14 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter1 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.lbValorTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbQuantidadeNota = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbNumeroDocumentos, Me.lbValorNota})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 18.0!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbNumeroDocumentos
        '
        Me.lbNumeroDocumentos.Dpi = 100.0!
        Me.lbNumeroDocumentos.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbNumeroDocumentos.LocationFloat = New DevExpress.Utils.PointFloat(0.5032275!, 0!)
        Me.lbNumeroDocumentos.Name = "lbNumeroDocumentos"
        Me.lbNumeroDocumentos.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNumeroDocumentos.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.lbNumeroDocumentos.SizeF = New System.Drawing.SizeF(131.4249!, 17.79134!)
        Me.lbNumeroDocumentos.StylePriority.UseFont = False
        Me.lbNumeroDocumentos.StylePriority.UseTextAlignment = False
        Me.lbNumeroDocumentos.Tag = "NotasEmitidas"
        Me.lbNumeroDocumentos.Text = "lbNumeroDocumentos"
        Me.lbNumeroDocumentos.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbValorNota
        '
        Me.lbValorNota.Dpi = 100.0!
        Me.lbValorNota.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbValorNota.LocationFloat = New DevExpress.Utils.PointFloat(144.3485!, 0!)
        Me.lbValorNota.Name = "lbValorNota"
        Me.lbValorNota.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbValorNota.SizeF = New System.Drawing.SizeF(135.6076!, 17.79133!)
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
        Me.label6.Text = "Notas NÃO transmitidas"
        Me.label6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.label13, Me.label14})
        Me.GroupHeader1.Dpi = 100.0!
        Me.GroupHeader1.HeightF = 25.0!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'label13
        '
        Me.label13.Dpi = 100.0!
        Me.label13.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.label13.LocationFloat = New DevExpress.Utils.PointFloat(0.459626!, 1.000004!)
        Me.label13.Name = "label13"
        Me.label13.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label13.SizeF = New System.Drawing.SizeF(132.0155!, 22.99999!)
        Me.label13.StylePriority.UseFont = False
        Me.label13.StylePriority.UseTextAlignment = False
        Me.label13.Text = "Número documentos"
        Me.label13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label14
        '
        Me.label14.Dpi = 100.0!
        Me.label14.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.label14.LocationFloat = New DevExpress.Utils.PointFloat(144.3485!, 1.000013!)
        Me.label14.Name = "label14"
        Me.label14.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label14.SizeF = New System.Drawing.SizeF(135.6515!, 22.99999!)
        Me.label14.StylePriority.UseFont = False
        Me.label14.StylePriority.UseTextAlignment = False
        Me.label14.Text = "Valor"
        Me.label14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel1, Me.XrLabel2, Me.lbValorTotal, Me.lbQuantidadeNota})
        Me.GroupFooter1.Dpi = 100.0!
        Me.GroupFooter1.HeightF = 51.79134!
        Me.GroupFooter1.Name = "GroupFooter1"
        '
        'lbValorTotal
        '
        Me.lbValorTotal.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.ValorEntrada")})
        Me.lbValorTotal.Dpi = 100.0!
        Me.lbValorTotal.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbValorTotal.LocationFloat = New DevExpress.Utils.PointFloat(144.3485!, 34.0!)
        Me.lbValorTotal.Name = "lbValorTotal"
        Me.lbValorTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbValorTotal.SizeF = New System.Drawing.SizeF(135.6076!, 17.79133!)
        Me.lbValorTotal.StylePriority.UseFont = False
        Me.lbValorTotal.StylePriority.UseTextAlignment = False
        XrSummary2.FormatString = "{0:n2}"
        XrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.lbValorTotal.Summary = XrSummary2
        Me.lbValorTotal.Tag = "ValorEntrada|#,##0.00;(#,##0.00);##"
        Me.lbValorTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbQuantidadeNota
        '
        Me.lbQuantidadeNota.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.Numero")})
        Me.lbQuantidadeNota.Dpi = 100.0!
        Me.lbQuantidadeNota.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.lbQuantidadeNota.LocationFloat = New DevExpress.Utils.PointFloat(0!, 34.0!)
        Me.lbQuantidadeNota.Name = "lbQuantidadeNota"
        Me.lbQuantidadeNota.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbQuantidadeNota.Scripts.OnBeforePrint = "lbQtdNotaEmitida_BeforePrint"
        Me.lbQuantidadeNota.SizeF = New System.Drawing.SizeF(131.9281!, 17.79134!)
        Me.lbQuantidadeNota.StylePriority.UseFont = False
        Me.lbQuantidadeNota.StylePriority.UseTextAlignment = False
        XrSummary3.FormatString = "{0:#}"
        XrSummary3.Func = DevExpress.XtraReports.UI.SummaryFunc.Count
        XrSummary3.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.lbQuantidadeNota.Summary = XrSummary3
        Me.lbQuantidadeNota.Tag = "NotasEmitidas"
        Me.lbQuantidadeNota.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel1
        '
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0.2298117!, 0!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(148.6822!, 22.99999!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "Qtd. notas não emitidas"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel2
        '
        Me.XrLabel2.Dpi = 100.0!
        Me.XrLabel2.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(171.202!, 0!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(108.5682!, 22.99999!)
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "Valor Total"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrFechamentoCaixaNFCeNotasNaoTransmitidas
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.PageHeader, Me.GroupHeader1, Me.GroupFooter1})
        Me.Font = New System.Drawing.Font("Lucida Sans Unicode", 8.0!)
        Me.FormattingRuleSheet.AddRange(New DevExpress.XtraReports.UI.FormattingRule() {Me.FormattingRule1})
        Me.Margins = New System.Drawing.Printing.Margins(0, 0, 0, 0)
        Me.PageHeight = 94
        Me.PageWidth = 280
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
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
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents label13 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label14 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNumeroDocumentos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValorNota As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter1 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents lbValorTotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbQuantidadeNota As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
End Class
