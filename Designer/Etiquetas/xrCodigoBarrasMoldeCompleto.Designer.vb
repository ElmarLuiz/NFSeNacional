<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrCodigoBarrasMoldeCompleto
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
        Dim EaN13Generator1 As DevExpress.XtraPrinting.BarCode.EAN13Generator = New DevExpress.XtraPrinting.BarCode.EAN13Generator()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.lblCodigodeBarra1 = New DevExpress.XtraReports.UI.XRBarCode()
        Me.lbSerie1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbLote1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.pTelefone = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pRazaoSocial = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pSite = New DevExpress.XtraReports.Parameters.Parameter()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.DataSet1 = New System.Data.DataSet()
        Me.pRespTecnico = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pCRFNumero = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pRamal = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pLocalImagem = New DevExpress.XtraReports.Parameters.Parameter()
        CType(Me.DataSet1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblCodigodeBarra1, Me.lbSerie1, Me.lbLote1})
        Me.Detail.Dpi = 254.0!
        Me.Detail.HeightF = 100.7135!
        Me.Detail.MultiColumn.ColumnCount = 2
        Me.Detail.MultiColumn.Layout = DevExpress.XtraPrinting.ColumnLayout.AcrossThenDown
        Me.Detail.MultiColumn.Mode = DevExpress.XtraReports.UI.MultiColumnMode.UseColumnCount
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lblCodigodeBarra1
        '
        Me.lblCodigodeBarra1.Alignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblCodigodeBarra1.AutoModule = True
        Me.lblCodigodeBarra1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lblCodigodeBarra1.Dpi = 254.0!
        Me.lblCodigodeBarra1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodigodeBarra1.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.lblCodigodeBarra1.Module = 5.08!
        Me.lblCodigodeBarra1.Name = "lblCodigodeBarra1"
        Me.lblCodigodeBarra1.Padding = New DevExpress.XtraPrinting.PaddingInfo(25, 25, 0, 0, 254.0!)
        Me.lblCodigodeBarra1.ShowText = False
        Me.lblCodigodeBarra1.SizeF = New System.Drawing.SizeF(318.396!, 56.23349!)
        Me.lblCodigodeBarra1.StylePriority.UseFont = False
        Me.lblCodigodeBarra1.Symbology = EaN13Generator1
        Me.lblCodigodeBarra1.Text = "100036521583"
        Me.lblCodigodeBarra1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbSerie1
        '
        Me.lbSerie1.Dpi = 254.0!
        Me.lbSerie1.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbSerie1.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 56.23349!)
        Me.lbSerie1.Name = "lbSerie1"
        Me.lbSerie1.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbSerie1.SizeF = New System.Drawing.SizeF(177.2711!, 30.48001!)
        Me.lbSerie1.StylePriority.UseFont = False
        Me.lbSerie1.StylePriority.UseTextAlignment = False
        Me.lbSerie1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbSerie1.WordWrap = False
        '
        'lbLote1
        '
        Me.lbLote1.Dpi = 254.0!
        Me.lbLote1.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbLote1.LocationFloat = New DevExpress.Utils.PointFloat(177.2711!, 56.23349!)
        Me.lbLote1.Name = "lbLote1"
        Me.lbLote1.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbLote1.SizeF = New System.Drawing.SizeF(141.125!, 30.47997!)
        Me.lbLote1.StylePriority.UseFont = False
        Me.lbLote1.StylePriority.UseTextAlignment = False
        Me.lbLote1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbLote1.WordWrap = False
        '
        'pTelefone
        '
        Me.pTelefone.Name = "pTelefone"
        Me.pTelefone.Value = ""
        Me.pTelefone.Visible = False
        '
        'pRazaoSocial
        '
        Me.pRazaoSocial.Name = "pRazaoSocial"
        Me.pRazaoSocial.Value = ""
        Me.pRazaoSocial.Visible = False
        '
        'pSite
        '
        Me.pSite.Name = "pSite"
        Me.pSite.Value = ""
        Me.pSite.Visible = False
        '
        'TopMargin
        '
        Me.TopMargin.Dpi = 254.0!
        Me.TopMargin.HeightF = 0.0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.Dpi = 254.0!
        Me.BottomMargin.HeightF = 5.0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'DataSet1
        '
        Me.DataSet1.DataSetName = "NewDataSet"
        '
        'pRespTecnico
        '
        Me.pRespTecnico.Name = "pRespTecnico"
        Me.pRespTecnico.Value = ""
        Me.pRespTecnico.Visible = False
        '
        'pCRFNumero
        '
        Me.pCRFNumero.Name = "pCRFNumero"
        Me.pCRFNumero.Value = ""
        Me.pCRFNumero.Visible = False
        '
        'pRamal
        '
        Me.pRamal.Name = "pRamal"
        Me.pRamal.Value = ""
        Me.pRamal.Visible = False
        '
        'pLocalImagem
        '
        Me.pLocalImagem.Name = "pLocalImagem"
        Me.pLocalImagem.Value = ""
        Me.pLocalImagem.Visible = False
        '
        'xrCodigoBarrasMoldeCompleto
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin})
        Me.DataSource = Me.DataSet1
        Me.Dpi = 254.0!
        Me.Margins = New System.Drawing.Printing.Margins(246, 0, 0, 5)
        Me.PageHeight = 410
        Me.PageWidth = 1016
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.pRazaoSocial, Me.pTelefone, Me.pRespTecnico, Me.pCRFNumero, Me.pRamal, Me.pSite, Me.pLocalImagem})
        Me.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.SnapGridSize = 31.75!
        Me.Version = "10.2"
        CType(Me.DataSet1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents DataSet1 As System.Data.DataSet
    Friend WithEvents pRazaoSocial As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pTelefone As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pSite As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pRespTecnico As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pCRFNumero As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pRamal As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pLocalImagem As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents lbLote1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbSerie1 As DevExpress.XtraReports.UI.XRLabel
    Public WithEvents lblCodigodeBarra1 As DevExpress.XtraReports.UI.XRBarCode
End Class
