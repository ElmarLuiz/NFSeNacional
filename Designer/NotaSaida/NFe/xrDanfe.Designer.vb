<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrDanfe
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
        Me.dtItens = New DevExpress.XtraReports.UI.DetailBand()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.ghFatura = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.ghCorpo = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.ghCabecalho = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.ghCanhoto = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.gfRodape = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.gfCanhotoRodape = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.ghTransportador = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.ghImposto = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.ghItens = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.DetailReport = New DevExpress.XtraReports.UI.DetailReportBand()
        Me.dtTeste = New DevExpress.XtraReports.UI.DetailBand()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'dtItens
        '
        Me.dtItens.Name = "dtItens"
        Me.dtItens.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.dtItens.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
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
        'ghFatura
        '
        Me.ghFatura.Level = 3
        Me.ghFatura.Name = "ghFatura"
        '
        'ghCorpo
        '
        Me.ghCorpo.Level = 4
        Me.ghCorpo.Name = "ghCorpo"
        '
        'ghCabecalho
        '
        Me.ghCabecalho.HeightF = 104.1667!
        Me.ghCabecalho.Level = 5
        Me.ghCabecalho.Name = "ghCabecalho"
        '
        'ghCanhoto
        '
        Me.ghCanhoto.Level = 6
        Me.ghCanhoto.Name = "ghCanhoto"
        '
        'gfRodape
        '
        Me.gfRodape.Level = 3
        Me.gfRodape.Name = "gfRodape"
        '
        'gfCanhotoRodape
        '
        Me.gfCanhotoRodape.Level = 4
        Me.gfCanhotoRodape.Name = "gfCanhotoRodape"
        '
        'ghTransportador
        '
        Me.ghTransportador.Level = 1
        Me.ghTransportador.Name = "ghTransportador"
        '
        'ghImposto
        '
        Me.ghImposto.Level = 2
        Me.ghImposto.Name = "ghImposto"
        '
        'ghItens
        '
        Me.ghItens.Name = "ghItens"
        '
        'DetailReport
        '
        Me.DetailReport.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.dtTeste})
        Me.DetailReport.DetailPrintCount = 6
        Me.DetailReport.Level = 0
        Me.DetailReport.Name = "DetailReport"
        '
        'dtTeste
        '
        Me.dtTeste.KeepTogether = True
        Me.dtTeste.Name = "dtTeste"
        '
        'xrDanfe
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.dtItens, Me.TopMargin, Me.BottomMargin, Me.ghFatura, Me.ghCorpo, Me.ghCabecalho, Me.ghCanhoto, Me.gfRodape, Me.gfCanhotoRodape, Me.ghTransportador, Me.ghImposto, Me.ghItens, Me.DetailReport})
        Me.Margins = New System.Drawing.Printing.Margins(2, 2, 0, 0)
        Me.Version = "10.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents dtItens As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents ghFatura As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ghCorpo As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ghCabecalho As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ghCanhoto As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents gfRodape As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents gfCanhotoRodape As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents ghTransportador As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ghImposto As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ghItens As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents DetailReport As DevExpress.XtraReports.UI.DetailReportBand
    Friend WithEvents dtTeste As DevExpress.XtraReports.UI.DetailBand
End Class
