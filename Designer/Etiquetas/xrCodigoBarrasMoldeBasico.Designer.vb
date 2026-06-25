<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrCodigoBarrasMoldeBasico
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
        Dim EaN13Generator2 As DevExpress.XtraPrinting.BarCode.EAN13Generator = New DevExpress.XtraPrinting.BarCode.EAN13Generator()
        Dim EaN13Generator3 As DevExpress.XtraPrinting.BarCode.EAN13Generator = New DevExpress.XtraPrinting.BarCode.EAN13Generator()
        Dim EaN13Generator4 As DevExpress.XtraPrinting.BarCode.EAN13Generator = New DevExpress.XtraPrinting.BarCode.EAN13Generator()
        Dim EaN13Generator5 As DevExpress.XtraPrinting.BarCode.EAN13Generator = New DevExpress.XtraPrinting.BarCode.EAN13Generator()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.XrPanel1 = New DevExpress.XtraReports.UI.XRPanel()
        Me.lblCodigodeBarra4 = New DevExpress.XtraReports.UI.XRBarCode()
        Me.lbSerie4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbLote4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbLote3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbSerie3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCodigodeBarra3 = New DevExpress.XtraReports.UI.XRBarCode()
        Me.lblCodigodeBarra2 = New DevExpress.XtraReports.UI.XRBarCode()
        Me.lbSerie2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbLote2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbLote1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbSerie1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCodigodeBarra1 = New DevExpress.XtraReports.UI.XRBarCode()
        Me.pnlEtiqueta = New DevExpress.XtraReports.UI.XRPanel()
        Me.lbDataValidade = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCRF = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbLote = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbSerie = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbRespTecnico = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrPictureBox1 = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.lbSite = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCodigodeBarra = New DevExpress.XtraReports.UI.XRBarCode()
        Me.lblNumCodigoBarra = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTelefone = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbRamal = New DevExpress.XtraReports.UI.XRLabel()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrPanel1, Me.pnlEtiqueta})
        Me.Detail.Dpi = 254.0!
        Me.Detail.HeightF = 405.2243!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'XrPanel1
        '
        Me.XrPanel1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblCodigodeBarra4, Me.lbSerie4, Me.lbLote4, Me.lbLote3, Me.lbSerie3, Me.lblCodigodeBarra3, Me.lblCodigodeBarra2, Me.lbSerie2, Me.lbLote2, Me.lbLote1, Me.lbSerie1, Me.lblCodigodeBarra1})
        Me.XrPanel1.Dpi = 254.0!
        Me.XrPanel1.LocationFloat = New DevExpress.Utils.PointFloat(600.619!, 10.0!)
        Me.XrPanel1.Name = "XrPanel1"
        Me.XrPanel1.SizeF = New System.Drawing.SizeF(364.4941!, 391.9951!)
        '
        'lblCodigodeBarra4
        '
        Me.lblCodigodeBarra4.Alignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblCodigodeBarra4.AutoModule = True
        Me.lblCodigodeBarra4.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lblCodigodeBarra4.Dpi = 254.0!
        Me.lblCodigodeBarra4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodigodeBarra4.LocationFloat = New DevExpress.Utils.PointFloat(0.0001831055!, 311.46!)
        Me.lblCodigodeBarra4.Module = 5.08!
        Me.lblCodigodeBarra4.Name = "lblCodigodeBarra4"
        Me.lblCodigodeBarra4.Padding = New DevExpress.XtraPrinting.PaddingInfo(25, 25, 0, 0, 254.0!)
        Me.lblCodigodeBarra4.ShowText = False
        Me.lblCodigodeBarra4.SizeF = New System.Drawing.SizeF(364.4939!, 49.53!)
        Me.lblCodigodeBarra4.StylePriority.UseFont = False
        Me.lblCodigodeBarra4.Symbology = EaN13Generator1
        Me.lblCodigodeBarra4.Text = "100036521583"
        Me.lblCodigodeBarra4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbSerie4
        '
        Me.lbSerie4.Dpi = 254.0!
        Me.lbSerie4.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbSerie4.LocationFloat = New DevExpress.Utils.PointFloat(0.0001831055!, 360.99!)
        Me.lbSerie4.Name = "lbSerie4"
        Me.lbSerie4.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbSerie4.SizeF = New System.Drawing.SizeF(215.4315!, 30.48001!)
        Me.lbSerie4.StylePriority.UseFont = False
        Me.lbSerie4.StylePriority.UseTextAlignment = False
        Me.lbSerie4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbSerie4.WordWrap = False
        '
        'lbLote4
        '
        Me.lbLote4.Dpi = 254.0!
        Me.lbLote4.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbLote4.LocationFloat = New DevExpress.Utils.PointFloat(215.432!, 360.99!)
        Me.lbLote4.Name = "lbLote4"
        Me.lbLote4.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbLote4.SizeF = New System.Drawing.SizeF(149.0621!, 30.47995!)
        Me.lbLote4.StylePriority.UseFont = False
        Me.lbLote4.StylePriority.UseTextAlignment = False
        Me.lbLote4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbLote4.WordWrap = False
        '
        'lbLote3
        '
        Me.lbLote3.Dpi = 254.0!
        Me.lbLote3.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbLote3.LocationFloat = New DevExpress.Utils.PointFloat(215.4319!, 264.9799!)
        Me.lbLote3.Name = "lbLote3"
        Me.lbLote3.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbLote3.SizeF = New System.Drawing.SizeF(149.0622!, 30.47995!)
        Me.lbLote3.StylePriority.UseFont = False
        Me.lbLote3.StylePriority.UseTextAlignment = False
        Me.lbLote3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbLote3.WordWrap = False
        '
        'lbSerie3
        '
        Me.lbSerie3.Dpi = 254.0!
        Me.lbSerie3.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbSerie3.LocationFloat = New DevExpress.Utils.PointFloat(0.0001831055!, 264.9798!)
        Me.lbSerie3.Name = "lbSerie3"
        Me.lbSerie3.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbSerie3.SizeF = New System.Drawing.SizeF(215.4316!, 30.48001!)
        Me.lbSerie3.StylePriority.UseFont = False
        Me.lbSerie3.StylePriority.UseTextAlignment = False
        Me.lbSerie3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbSerie3.WordWrap = False
        '
        'lblCodigodeBarra3
        '
        Me.lblCodigodeBarra3.Alignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblCodigodeBarra3.AutoModule = True
        Me.lblCodigodeBarra3.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lblCodigodeBarra3.Dpi = 254.0!
        Me.lblCodigodeBarra3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodigodeBarra3.LocationFloat = New DevExpress.Utils.PointFloat(0.0001831055!, 215.45!)
        Me.lblCodigodeBarra3.Module = 5.08!
        Me.lblCodigodeBarra3.Name = "lblCodigodeBarra3"
        Me.lblCodigodeBarra3.Padding = New DevExpress.XtraPrinting.PaddingInfo(25, 25, 0, 0, 254.0!)
        Me.lblCodigodeBarra3.ShowText = False
        Me.lblCodigodeBarra3.SizeF = New System.Drawing.SizeF(364.4939!, 49.53!)
        Me.lblCodigodeBarra3.StylePriority.UseFont = False
        Me.lblCodigodeBarra3.Symbology = EaN13Generator2
        Me.lblCodigodeBarra3.Text = "100036521583"
        Me.lblCodigodeBarra3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblCodigodeBarra2
        '
        Me.lblCodigodeBarra2.Alignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblCodigodeBarra2.AutoModule = True
        Me.lblCodigodeBarra2.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lblCodigodeBarra2.Dpi = 254.0!
        Me.lblCodigodeBarra2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodigodeBarra2.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 119.44!)
        Me.lblCodigodeBarra2.Module = 5.08!
        Me.lblCodigodeBarra2.Name = "lblCodigodeBarra2"
        Me.lblCodigodeBarra2.Padding = New DevExpress.XtraPrinting.PaddingInfo(25, 25, 0, 0, 254.0!)
        Me.lblCodigodeBarra2.ShowText = False
        Me.lblCodigodeBarra2.SizeF = New System.Drawing.SizeF(364.4941!, 49.53!)
        Me.lblCodigodeBarra2.StylePriority.UseFont = False
        Me.lblCodigodeBarra2.Symbology = EaN13Generator3
        Me.lblCodigodeBarra2.Text = "100036521583"
        Me.lblCodigodeBarra2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbSerie2
        '
        Me.lbSerie2.Dpi = 254.0!
        Me.lbSerie2.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbSerie2.LocationFloat = New DevExpress.Utils.PointFloat(0.0001831055!, 168.97!)
        Me.lbSerie2.Name = "lbSerie2"
        Me.lbSerie2.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbSerie2.SizeF = New System.Drawing.SizeF(215.4316!, 30.48001!)
        Me.lbSerie2.StylePriority.UseFont = False
        Me.lbSerie2.StylePriority.UseTextAlignment = False
        Me.lbSerie2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbSerie2.WordWrap = False
        '
        'lbLote2
        '
        Me.lbLote2.Dpi = 254.0!
        Me.lbLote2.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbLote2.LocationFloat = New DevExpress.Utils.PointFloat(215.4318!, 168.97!)
        Me.lbLote2.Name = "lbLote2"
        Me.lbLote2.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbLote2.SizeF = New System.Drawing.SizeF(149.0623!, 30.47998!)
        Me.lbLote2.StylePriority.UseFont = False
        Me.lbLote2.StylePriority.UseTextAlignment = False
        Me.lbLote2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbLote2.WordWrap = False
        '
        'lbLote1
        '
        Me.lbLote1.Dpi = 254.0!
        Me.lbLote1.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbLote1.LocationFloat = New DevExpress.Utils.PointFloat(214.4318!, 73.95999!)
        Me.lbLote1.Name = "lbLote1"
        Me.lbLote1.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbLote1.SizeF = New System.Drawing.SizeF(150.0623!, 30.47995!)
        Me.lbLote1.StylePriority.UseFont = False
        Me.lbLote1.StylePriority.UseTextAlignment = False
        Me.lbLote1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbLote1.WordWrap = False
        '
        'lbSerie1
        '
        Me.lbSerie1.Dpi = 254.0!
        Me.lbSerie1.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbSerie1.LocationFloat = New DevExpress.Utils.PointFloat(0.0001831055!, 73.95999!)
        Me.lbSerie1.Name = "lbSerie1"
        Me.lbSerie1.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbSerie1.SizeF = New System.Drawing.SizeF(214.4316!, 30.48001!)
        Me.lbSerie1.StylePriority.UseFont = False
        Me.lbSerie1.StylePriority.UseTextAlignment = False
        Me.lbSerie1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbSerie1.WordWrap = False
        '
        'lblCodigodeBarra1
        '
        Me.lblCodigodeBarra1.Alignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblCodigodeBarra1.AutoModule = True
        Me.lblCodigodeBarra1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lblCodigodeBarra1.Dpi = 254.0!
        Me.lblCodigodeBarra1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodigodeBarra1.LocationFloat = New DevExpress.Utils.PointFloat(0.0001831055!, 24.42999!)
        Me.lblCodigodeBarra1.Module = 5.08!
        Me.lblCodigodeBarra1.Name = "lblCodigodeBarra1"
        Me.lblCodigodeBarra1.Padding = New DevExpress.XtraPrinting.PaddingInfo(25, 25, 0, 0, 254.0!)
        Me.lblCodigodeBarra1.ShowText = False
        Me.lblCodigodeBarra1.SizeF = New System.Drawing.SizeF(364.4939!, 49.52999!)
        Me.lblCodigodeBarra1.StylePriority.UseFont = False
        Me.lblCodigodeBarra1.Symbology = EaN13Generator4
        Me.lblCodigodeBarra1.Text = "100036521583"
        Me.lblCodigodeBarra1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'pnlEtiqueta
        '
        Me.pnlEtiqueta.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbDataValidade, Me.lbCRF, Me.lbLote, Me.lbSerie, Me.lbRespTecnico, Me.XrPictureBox1, Me.lbSite, Me.lblCodigodeBarra, Me.lblNumCodigoBarra, Me.lbTelefone, Me.lbRamal})
        Me.pnlEtiqueta.Dpi = 254.0!
        Me.pnlEtiqueta.LocationFloat = New DevExpress.Utils.PointFloat(236.125!, 9.999995!)
        Me.pnlEtiqueta.Name = "pnlEtiqueta"
        Me.pnlEtiqueta.SizeF = New System.Drawing.SizeF(364.4941!, 391.9951!)
        '
        'lbDataValidade
        '
        Me.lbDataValidade.Dpi = 254.0!
        Me.lbDataValidade.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbDataValidade.LocationFloat = New DevExpress.Utils.PointFloat(221.3688!, 267.55!)
        Me.lbDataValidade.Name = "lbDataValidade"
        Me.lbDataValidade.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbDataValidade.SizeF = New System.Drawing.SizeF(129.6462!, 30.48001!)
        Me.lbDataValidade.StylePriority.UseFont = False
        Me.lbDataValidade.StylePriority.UseTextAlignment = False
        Me.lbDataValidade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbDataValidade.WordWrap = False
        '
        'lbCRF
        '
        Me.lbCRF.Dpi = 254.0!
        Me.lbCRF.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbCRF.LocationFloat = New DevExpress.Utils.PointFloat(20.28546!, 100.44!)
        Me.lbCRF.Name = "lbCRF"
        Me.lbCRF.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbCRF.SizeF = New System.Drawing.SizeF(330.7296!, 31.62915!)
        Me.lbCRF.StylePriority.UseFont = False
        Me.lbCRF.StylePriority.UseTextAlignment = False
        Me.lbCRF.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbCRF.WordWrap = False
        '
        'lbLote
        '
        Me.lbLote.Dpi = 254.0!
        Me.lbLote.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbLote.LocationFloat = New DevExpress.Utils.PointFloat(20.28531!, 267.55!)
        Me.lbLote.Name = "lbLote"
        Me.lbLote.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbLote.SizeF = New System.Drawing.SizeF(201.0835!, 30.48001!)
        Me.lbLote.StylePriority.UseFont = False
        Me.lbLote.StylePriority.UseTextAlignment = False
        Me.lbLote.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbLote.WordWrap = False
        '
        'lbSerie
        '
        Me.lbSerie.Dpi = 254.0!
        Me.lbSerie.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbSerie.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 236.0701!)
        Me.lbSerie.Name = "lbSerie"
        Me.lbSerie.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbSerie.SizeF = New System.Drawing.SizeF(364.494!, 30.48006!)
        Me.lbSerie.StylePriority.UseFont = False
        Me.lbSerie.StylePriority.UseTextAlignment = False
        Me.lbSerie.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbSerie.WordWrap = False
        '
        'lbRespTecnico
        '
        Me.lbRespTecnico.Dpi = 254.0!
        Me.lbRespTecnico.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbRespTecnico.LocationFloat = New DevExpress.Utils.PointFloat(20.28531!, 71.34081!)
        Me.lbRespTecnico.Name = "lbRespTecnico"
        Me.lbRespTecnico.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbRespTecnico.SizeF = New System.Drawing.SizeF(330.7295!, 29.0992!)
        Me.lbRespTecnico.StylePriority.UseFont = False
        Me.lbRespTecnico.StylePriority.UseTextAlignment = False
        Me.lbRespTecnico.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbRespTecnico.WordWrap = False
        '
        'XrPictureBox1
        '
        Me.XrPictureBox1.Dpi = 254.0!
        Me.XrPictureBox1.LocationFloat = New DevExpress.Utils.PointFloat(20.28531!, 0.0!)
        Me.XrPictureBox1.Name = "XrPictureBox1"
        Me.XrPictureBox1.SizeF = New System.Drawing.SizeF(330.7294!, 70.40086!)
        Me.XrPictureBox1.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'lbSite
        '
        Me.lbSite.Dpi = 254.0!
        Me.lbSite.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbSite.LocationFloat = New DevExpress.Utils.PointFloat(20.28534!, 358.99!)
        Me.lbSite.Name = "lbSite"
        Me.lbSite.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbSite.SizeF = New System.Drawing.SizeF(330.7293!, 30.48004!)
        Me.lbSite.StylePriority.UseFont = False
        Me.lbSite.StylePriority.UseTextAlignment = False
        Me.lbSite.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbSite.WordWrap = False
        '
        'lblCodigodeBarra
        '
        Me.lblCodigodeBarra.Alignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblCodigodeBarra.AutoModule = True
        Me.lblCodigodeBarra.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lblCodigodeBarra.Dpi = 254.0!
        Me.lblCodigodeBarra.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodigodeBarra.LocationFloat = New DevExpress.Utils.PointFloat(20.28534!, 132.0692!)
        Me.lblCodigodeBarra.Module = 5.08!
        Me.lblCodigodeBarra.Name = "lblCodigodeBarra"
        Me.lblCodigodeBarra.Padding = New DevExpress.XtraPrinting.PaddingInfo(25, 25, 0, 0, 254.0!)
        Me.lblCodigodeBarra.ShowText = False
        Me.lblCodigodeBarra.SizeF = New System.Drawing.SizeF(330.7295!, 72.4959!)
        Me.lblCodigodeBarra.StylePriority.UseFont = False
        Me.lblCodigodeBarra.Symbology = EaN13Generator5
        Me.lblCodigodeBarra.Text = "100036521583"
        Me.lblCodigodeBarra.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblNumCodigoBarra
        '
        Me.lblNumCodigoBarra.Dpi = 254.0!
        Me.lblNumCodigoBarra.LocationFloat = New DevExpress.Utils.PointFloat(20.28531!, 205.486!)
        Me.lblNumCodigoBarra.Name = "lblNumCodigoBarra"
        Me.lblNumCodigoBarra.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lblNumCodigoBarra.SizeF = New System.Drawing.SizeF(330.7294!, 30.48003!)
        Me.lblNumCodigoBarra.StylePriority.UseTextAlignment = False
        Me.lblNumCodigoBarra.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblNumCodigoBarra.WordWrap = False
        '
        'lbTelefone
        '
        Me.lbTelefone.Dpi = 254.0!
        Me.lbTelefone.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbTelefone.LocationFloat = New DevExpress.Utils.PointFloat(20.28534!, 298.0299!)
        Me.lbTelefone.Name = "lbTelefone"
        Me.lbTelefone.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbTelefone.SizeF = New System.Drawing.SizeF(330.7293!, 30.47989!)
        Me.lbTelefone.StylePriority.UseFont = False
        Me.lbTelefone.StylePriority.UseTextAlignment = False
        Me.lbTelefone.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbTelefone.WordWrap = False
        '
        'lbRamal
        '
        Me.lbRamal.Dpi = 254.0!
        Me.lbRamal.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.lbRamal.LocationFloat = New DevExpress.Utils.PointFloat(20.28534!, 328.51!)
        Me.lbRamal.Name = "lbRamal"
        Me.lbRamal.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbRamal.SizeF = New System.Drawing.SizeF(330.7293!, 30.47998!)
        Me.lbRamal.StylePriority.UseFont = False
        Me.lbRamal.StylePriority.UseTextAlignment = False
        Me.lbRamal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbRamal.WordWrap = False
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
        Me.BottomMargin.HeightF = 1.301439!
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
        'xrCodigoBarrasMoldeBasico
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin})
        Me.DataSource = Me.DataSet1
        Me.Dpi = 254.0!
        Me.Margins = New System.Drawing.Printing.Margins(0, 0, 0, 1)
        Me.PageHeight = 480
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
    Public WithEvents pnlEtiqueta As DevExpress.XtraReports.UI.XRPanel
    Public WithEvents lblCodigodeBarra As DevExpress.XtraReports.UI.XRBarCode
    Public WithEvents lblNumCodigoBarra As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents DataSet1 As System.Data.DataSet
    Friend WithEvents pRazaoSocial As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pTelefone As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents lbTelefone As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbSite As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents pSite As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pRespTecnico As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pCRFNumero As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pRamal As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents XrPictureBox1 As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents pLocalImagem As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents lbRamal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbRespTecnico As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbLote As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbSerie As DevExpress.XtraReports.UI.XRLabel
    Public WithEvents XrPanel1 As DevExpress.XtraReports.UI.XRPanel
    Public WithEvents lblCodigodeBarra4 As DevExpress.XtraReports.UI.XRBarCode
    Friend WithEvents lbSerie4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbLote4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbLote3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbSerie3 As DevExpress.XtraReports.UI.XRLabel
    Public WithEvents lblCodigodeBarra3 As DevExpress.XtraReports.UI.XRBarCode
    Public WithEvents lblCodigodeBarra2 As DevExpress.XtraReports.UI.XRBarCode
    Friend WithEvents lbSerie2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbLote2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbLote1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbSerie1 As DevExpress.XtraReports.UI.XRLabel
    Public WithEvents lblCodigodeBarra1 As DevExpress.XtraReports.UI.XRBarCode
    Friend WithEvents lbCRF As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDataValidade As DevExpress.XtraReports.UI.XRLabel
End Class
