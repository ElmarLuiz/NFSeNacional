<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrCBMAP02_FormasPagamento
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
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.txDataVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.txParcela = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCondicaoPagamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.XrLine1 = New DevExpress.XtraReports.UI.XRLine()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.txParcela, Me.txDataVencimento})
        Me.Detail.HeightF = 17.70833!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'txDataVencimento
        '
        Me.txDataVencimento.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.txDataVencimento.Borders = DevExpress.XtraPrinting.BorderSide.Bottom
        Me.txDataVencimento.CanGrow = False
        Me.txDataVencimento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txDataVencimento.LocationFloat = New DevExpress.Utils.PointFloat(57.29167!, 0.0!)
        Me.txDataVencimento.Name = "txDataVencimento"
        Me.txDataVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txDataVencimento.SizeF = New System.Drawing.SizeF(219.7083!, 17.70833!)
        Me.txDataVencimento.StylePriority.UseBorders = False
        Me.txDataVencimento.StylePriority.UseFont = False
        Me.txDataVencimento.StylePriority.UseTextAlignment = False
        Me.txDataVencimento.Tag = "DataVencimento"
        Me.txDataVencimento.Text = "txDataVencimento"
        Me.txDataVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 0.0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 0.0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'txParcela
        '
        Me.txParcela.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.txParcela.Borders = DevExpress.XtraPrinting.BorderSide.Bottom
        Me.txParcela.CanGrow = False
        Me.txParcela.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txParcela.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.txParcela.Name = "txParcela"
        Me.txParcela.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txParcela.SizeF = New System.Drawing.SizeF(57.29167!, 17.70833!)
        Me.txParcela.StylePriority.UseBorders = False
        Me.txParcela.StylePriority.UseFont = False
        Me.txParcela.StylePriority.UseTextAlignment = False
        Me.txParcela.Tag = "Parcela"
        Me.txParcela.Text = "txParcela"
        Me.txParcela.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbCondicaoPagamento
        '
        Me.lbCondicaoPagamento.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbCondicaoPagamento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCondicaoPagamento.LocationFloat = New DevExpress.Utils.PointFloat(57.29167!, 0.0!)
        Me.lbCondicaoPagamento.Multiline = True
        Me.lbCondicaoPagamento.Name = "lbCondicaoPagamento"
        Me.lbCondicaoPagamento.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.lbCondicaoPagamento.SizeF = New System.Drawing.SizeF(219.7083!, 19.87476!)
        Me.lbCondicaoPagamento.StylePriority.UseBorders = False
        Me.lbCondicaoPagamento.StylePriority.UseFont = False
        Me.lbCondicaoPagamento.StylePriority.UsePadding = False
        Me.lbCondicaoPagamento.StylePriority.UseTextAlignment = False
        Me.lbCondicaoPagamento.Text = "Data de vencimento"
        Me.lbCondicaoPagamento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel1
        '
        Me.XrLabel1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.XrLabel1.Multiline = True
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(57.29167!, 19.87476!)
        Me.XrLabel1.StylePriority.UseBorders = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UsePadding = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "Parcela"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine1, Me.lbCondicaoPagamento, Me.XrLabel1})
        Me.GroupHeader1.HeightF = 24.45833!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'XrLine1
        '
        Me.XrLine1.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 19.87476!)
        Me.XrLine1.Name = "XrLine1"
        Me.XrLine1.SizeF = New System.Drawing.SizeF(277.0!, 4.583569!)
        '
        'xrCBMAP02_FormasPagamento
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.GroupHeader1})
        Me.Margins = New System.Drawing.Printing.Margins(0, 2, 0, 0)
        Me.PageHeight = 80
        Me.PageWidth = 279
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.Version = "14.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents txDataVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txParcela As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCondicaoPagamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents XrLine1 As DevExpress.XtraReports.UI.XRLine
End Class
