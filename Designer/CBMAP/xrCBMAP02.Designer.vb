<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrCBMAP02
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrCBMAP02))
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.xrFormaPagamento = New DevExpress.XtraReports.UI.XRSubreport()
        Me.panel3 = New DevExpress.XtraReports.UI.XRPanel()
        Me.XrLine7 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine6 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine2 = New DevExpress.XtraReports.UI.XRLine()
        Me.label16 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label15 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label14 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label13 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label12 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txNomeCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbInscricaoMunicipal = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCNPJ_CPF = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbInscricaoEstadual = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCEP_CID_UF = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbEndereco = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.panel1 = New DevExpress.XtraReports.UI.XRPanel()
        Me.XrLine1 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbInscri = New DevExpress.XtraReports.UI.XRLabel()
        Me.label7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCNPJ = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbFax = New DevExpress.XtraReports.UI.XRLabel()
        Me.label4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTel = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCNPJ_CPF_Empresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbEmail = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTele = New DevExpress.XtraReports.UI.XRLabel()
        Me.imgLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbVia = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDescricaoBensMoveis = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDataEmissaoNota = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNumeroNota = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbData = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNumero = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter1 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLine5 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine4 = New DevExpress.XtraReports.UI.XRLine()
        Me.xrProdutos = New DevExpress.XtraReports.UI.XRSubreport()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.HeightF = 0.0!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        Me.Detail.Visible = False
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 10.0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 20.0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrFormaPagamento, Me.panel3, Me.panel1})
        Me.PageHeader.HeightF = 183.7477!
        Me.PageHeader.Name = "PageHeader"
        Me.PageHeader.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        '
        'xrFormaPagamento
        '
        Me.xrFormaPagamento.LocationFloat = New DevExpress.Utils.PointFloat(508.1667!, 98.95608!)
        Me.xrFormaPagamento.Name = "xrFormaPagamento"
        Me.xrFormaPagamento.SizeF = New System.Drawing.SizeF(283.8333!, 82.70841!)
        '
        'panel3
        '
        Me.panel3.Borders = DevExpress.XtraPrinting.BorderSide.Right
        Me.panel3.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine7, Me.XrLine6, Me.XrLine2, Me.label16, Me.label15, Me.label14, Me.label13, Me.label12, Me.txNomeCliente, Me.lbInscricaoMunicipal, Me.lbCNPJ_CPF, Me.lbInscricaoEstadual, Me.lbCEP_CID_UF, Me.lbEndereco, Me.lbCliente})
        Me.panel3.LocationFloat = New DevExpress.Utils.PointFloat(1.999983!, 98.95607!)
        Me.panel3.Name = "panel3"
        Me.panel3.SizeF = New System.Drawing.SizeF(793.1425!, 84.79161!)
        Me.panel3.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.panel3.StylePriority.UseBorders = False
        '
        'XrLine7
        '
        Me.XrLine7.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.XrLine7.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLine7.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine7.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.XrLine7.Name = "XrLine7"
        Me.XrLine7.SizeF = New System.Drawing.SizeF(2.083345!, 113.9584!)
        Me.XrLine7.StylePriority.UseBorders = False
        '
        'XrLine6
        '
        Me.XrLine6.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.XrLine6.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLine6.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine6.LocationFloat = New DevExpress.Utils.PointFloat(789.9164!, 0.0!)
        Me.XrLine6.Name = "XrLine6"
        Me.XrLine6.SizeF = New System.Drawing.SizeF(2.083374!, 113.9583!)
        Me.XrLine6.StylePriority.UseBorders = False
        '
        'XrLine2
        '
        Me.XrLine2.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.XrLine2.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLine2.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine2.LocationFloat = New DevExpress.Utils.PointFloat(502.1666!, 0.0!)
        Me.XrLine2.Name = "XrLine2"
        Me.XrLine2.SizeF = New System.Drawing.SizeF(2.083344!, 111.5415!)
        Me.XrLine2.StylePriority.UseBorders = False
        '
        'label16
        '
        Me.label16.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label16.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label16.LocationFloat = New DevExpress.Utils.PointFloat(348.9583!, 51.2916!)
        Me.label16.Name = "label16"
        Me.label16.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label16.SizeF = New System.Drawing.SizeF(144.7913!, 15.70839!)
        Me.label16.StylePriority.UseBorders = False
        Me.label16.StylePriority.UseFont = False
        Me.label16.StylePriority.UseTextAlignment = False
        Me.label16.Tag = "InscricaoMunicipal"
        Me.label16.Text = "insc muni"
        Me.label16.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label15
        '
        Me.label15.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label15.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label15.LocationFloat = New DevExpress.Utils.PointFloat(103.0416!, 66.99997!)
        Me.label15.Name = "label15"
        Me.label15.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label15.SizeF = New System.Drawing.SizeF(101.0417!, 15.70839!)
        Me.label15.StylePriority.UseBorders = False
        Me.label15.StylePriority.UseFont = False
        Me.label15.StylePriority.UseTextAlignment = False
        Me.label15.Tag = "CGC_CPF"
        Me.label15.Text = "cnpj"
        Me.label15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label14
        '
        Me.label14.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label14.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label14.LocationFloat = New DevExpress.Utils.PointFloat(104.1665!, 51.29156!)
        Me.label14.Name = "label14"
        Me.label14.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label14.SizeF = New System.Drawing.SizeF(101.0417!, 15.7084!)
        Me.label14.StylePriority.UseBorders = False
        Me.label14.StylePriority.UseFont = False
        Me.label14.StylePriority.UseTextAlignment = False
        Me.label14.Tag = "Inscricao_RG"
        Me.label14.Text = "insc est"
        Me.label14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label13
        '
        Me.label13.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label13.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label13.LocationFloat = New DevExpress.Utils.PointFloat(103.0413!, 35.58318!)
        Me.label13.Name = "label13"
        Me.label13.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label13.SizeF = New System.Drawing.SizeF(390.7083!, 15.7084!)
        Me.label13.StylePriority.UseBorders = False
        Me.label13.StylePriority.UseFont = False
        Me.label13.StylePriority.UseTextAlignment = False
        Me.label13.Tag = "CepCidEstCliente"
        Me.label13.Text = "cidade"
        Me.label13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label12
        '
        Me.label12.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label12.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label12.LocationFloat = New DevExpress.Utils.PointFloat(103.0416!, 19.87476!)
        Me.label12.Name = "label12"
        Me.label12.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label12.SizeF = New System.Drawing.SizeF(390.7083!, 15.70841!)
        Me.label12.StylePriority.UseBorders = False
        Me.label12.StylePriority.UseFont = False
        Me.label12.StylePriority.UseTextAlignment = False
        Me.label12.Tag = "EnderecoCliente"
        Me.label12.Text = "endereco"
        Me.label12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'txNomeCliente
        '
        Me.txNomeCliente.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.txNomeCliente.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txNomeCliente.LocationFloat = New DevExpress.Utils.PointFloat(103.0416!, 0.0!)
        Me.txNomeCliente.Name = "txNomeCliente"
        Me.txNomeCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txNomeCliente.SizeF = New System.Drawing.SizeF(390.7083!, 19.87476!)
        Me.txNomeCliente.StylePriority.UseBorders = False
        Me.txNomeCliente.StylePriority.UseFont = False
        Me.txNomeCliente.StylePriority.UseTextAlignment = False
        Me.txNomeCliente.Tag = "NomeCliente"
        Me.txNomeCliente.Text = "NomeCliente"
        Me.txNomeCliente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbInscricaoMunicipal
        '
        Me.lbInscricaoMunicipal.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbInscricaoMunicipal.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbInscricaoMunicipal.LocationFloat = New DevExpress.Utils.PointFloat(244.7918!, 51.29156!)
        Me.lbInscricaoMunicipal.Name = "lbInscricaoMunicipal"
        Me.lbInscricaoMunicipal.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbInscricaoMunicipal.SizeF = New System.Drawing.SizeF(104.1665!, 15.70836!)
        Me.lbInscricaoMunicipal.StylePriority.UseBorders = False
        Me.lbInscricaoMunicipal.StylePriority.UseFont = False
        Me.lbInscricaoMunicipal.StylePriority.UseTextAlignment = False
        Me.lbInscricaoMunicipal.Text = "INSC. MUNICIPAL"
        Me.lbInscricaoMunicipal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbCNPJ_CPF
        '
        Me.lbCNPJ_CPF.Borders = DevExpress.XtraPrinting.BorderSide.Right
        Me.lbCNPJ_CPF.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCNPJ_CPF.LocationFloat = New DevExpress.Utils.PointFloat(1.999982!, 66.99995!)
        Me.lbCNPJ_CPF.Name = "lbCNPJ_CPF"
        Me.lbCNPJ_CPF.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCNPJ_CPF.SizeF = New System.Drawing.SizeF(101.0415!, 15.70837!)
        Me.lbCNPJ_CPF.StylePriority.UseBorders = False
        Me.lbCNPJ_CPF.StylePriority.UseFont = False
        Me.lbCNPJ_CPF.StylePriority.UseTextAlignment = False
        Me.lbCNPJ_CPF.Text = "CNPJ/CPF"
        Me.lbCNPJ_CPF.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbInscricaoEstadual
        '
        Me.lbInscricaoEstadual.Borders = DevExpress.XtraPrinting.BorderSide.Right
        Me.lbInscricaoEstadual.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbInscricaoEstadual.LocationFloat = New DevExpress.Utils.PointFloat(1.999982!, 51.29156!)
        Me.lbInscricaoEstadual.Name = "lbInscricaoEstadual"
        Me.lbInscricaoEstadual.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbInscricaoEstadual.SizeF = New System.Drawing.SizeF(101.0415!, 15.70839!)
        Me.lbInscricaoEstadual.StylePriority.UseBorders = False
        Me.lbInscricaoEstadual.StylePriority.UseFont = False
        Me.lbInscricaoEstadual.StylePriority.UseTextAlignment = False
        Me.lbInscricaoEstadual.Text = "INSCR. EST."
        Me.lbInscricaoEstadual.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbCEP_CID_UF
        '
        Me.lbCEP_CID_UF.Borders = DevExpress.XtraPrinting.BorderSide.Right
        Me.lbCEP_CID_UF.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCEP_CID_UF.LocationFloat = New DevExpress.Utils.PointFloat(1.999728!, 35.58316!)
        Me.lbCEP_CID_UF.Name = "lbCEP_CID_UF"
        Me.lbCEP_CID_UF.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCEP_CID_UF.SizeF = New System.Drawing.SizeF(101.0416!, 15.7084!)
        Me.lbCEP_CID_UF.StylePriority.UseBorders = False
        Me.lbCEP_CID_UF.StylePriority.UseFont = False
        Me.lbCEP_CID_UF.StylePriority.UseTextAlignment = False
        Me.lbCEP_CID_UF.Text = "CEP/CID/UF"
        Me.lbCEP_CID_UF.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbEndereco
        '
        Me.lbEndereco.Borders = DevExpress.XtraPrinting.BorderSide.Right
        Me.lbEndereco.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbEndereco.LocationFloat = New DevExpress.Utils.PointFloat(1.999728!, 19.87476!)
        Me.lbEndereco.Name = "lbEndereco"
        Me.lbEndereco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbEndereco.SizeF = New System.Drawing.SizeF(101.0416!, 15.70839!)
        Me.lbEndereco.StylePriority.UseBorders = False
        Me.lbEndereco.StylePriority.UseFont = False
        Me.lbEndereco.StylePriority.UseTextAlignment = False
        Me.lbEndereco.Text = "ENDEREÇO"
        Me.lbEndereco.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbCliente
        '
        Me.lbCliente.Borders = DevExpress.XtraPrinting.BorderSide.Right
        Me.lbCliente.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCliente.LocationFloat = New DevExpress.Utils.PointFloat(1.999712!, 0.0!)
        Me.lbCliente.Name = "lbCliente"
        Me.lbCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCliente.SizeF = New System.Drawing.SizeF(101.0416!, 19.87476!)
        Me.lbCliente.StylePriority.UseBorders = False
        Me.lbCliente.StylePriority.UseFont = False
        Me.lbCliente.StylePriority.UseTextAlignment = False
        Me.lbCliente.Text = "CLIENTE"
        Me.lbCliente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'panel1
        '
        Me.panel1.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid
        Me.panel1.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.panel1.BorderWidth = 1.0!
        Me.panel1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine1, Me.XrLabel3, Me.XrLabel2, Me.lbInscri, Me.label7, Me.lbCNPJ, Me.lbFax, Me.label4, Me.lbTel, Me.lbCNPJ_CPF_Empresa, Me.lbEmail, Me.lbTele, Me.imgLogo, Me.XrLabel1, Me.lbVia, Me.lbDescricaoBensMoveis, Me.lbDataEmissaoNota, Me.lbNumeroNota, Me.lbData, Me.lbNumero})
        Me.panel1.LocationFloat = New DevExpress.Utils.PointFloat(1.999983!, 7.289343!)
        Me.panel1.Name = "panel1"
        Me.panel1.SizeF = New System.Drawing.SizeF(793.1425!, 91.66673!)
        Me.panel1.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 2, 2, 100.0!)
        Me.panel1.StylePriority.UseBorderDashStyle = False
        Me.panel1.StylePriority.UseBorders = False
        Me.panel1.StylePriority.UseBorderWidth = False
        '
        'XrLine1
        '
        Me.XrLine1.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.XrLine1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLine1.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine1.LocationFloat = New DevExpress.Utils.PointFloat(502.1666!, 0.0!)
        Me.XrLine1.Name = "XrLine1"
        Me.XrLine1.SizeF = New System.Drawing.SizeF(2.083344!, 89.66681!)
        Me.XrLine1.StylePriority.UseBorders = False
        '
        'XrLabel3
        '
        Me.XrLabel3.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel3.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(156.7083!, 27.16667!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(337.0419!, 12.58334!)
        Me.XrLabel3.StylePriority.UseBorders = False
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        Me.XrLabel3.Tag = "CepCidEstEmpresa"
        Me.XrLabel3.Text = "CepCidEstEmpresa"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'XrLabel2
        '
        Me.XrLabel2.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel2.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(156.7083!, 14.58333!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(337.0419!, 12.58334!)
        Me.XrLabel2.StylePriority.UseBorders = False
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Tag = "EnderecoEmpresa"
        Me.XrLabel2.Text = "EnderecoEmpresa"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbInscri
        '
        Me.lbInscri.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbInscri.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbInscri.LocationFloat = New DevExpress.Utils.PointFloat(375.5827!, 71.0!)
        Me.lbInscri.Name = "lbInscri"
        Me.lbInscri.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbInscri.SizeF = New System.Drawing.SizeF(118.1675!, 15.70833!)
        Me.lbInscri.StylePriority.UseBorders = False
        Me.lbInscri.StylePriority.UseFont = False
        Me.lbInscri.StylePriority.UseTextAlignment = False
        Me.lbInscri.Tag = "InscricaoMunicipalEmpresa"
        Me.lbInscri.Text = "lbInscri"
        Me.lbInscri.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'label7
        '
        Me.label7.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label7.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label7.LocationFloat = New DevExpress.Utils.PointFloat(317.7087!, 71.0!)
        Me.label7.Name = "label7"
        Me.label7.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label7.SizeF = New System.Drawing.SizeF(57.87396!, 15.70833!)
        Me.label7.StylePriority.UseBorders = False
        Me.label7.StylePriority.UseFont = False
        Me.label7.StylePriority.UseTextAlignment = False
        Me.label7.Text = " -  CMC.:"
        Me.label7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbCNPJ
        '
        Me.lbCNPJ.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbCNPJ.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCNPJ.LocationFloat = New DevExpress.Utils.PointFloat(205.2084!, 71.0!)
        Me.lbCNPJ.Name = "lbCNPJ"
        Me.lbCNPJ.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCNPJ.SizeF = New System.Drawing.SizeF(112.5003!, 15.70833!)
        Me.lbCNPJ.StylePriority.UseBorders = False
        Me.lbCNPJ.StylePriority.UseFont = False
        Me.lbCNPJ.StylePriority.UseTextAlignment = False
        Me.lbCNPJ.Tag = "CNPJEmpresa"
        Me.lbCNPJ.Text = "lbCNPJ"
        Me.lbCNPJ.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbFax
        '
        Me.lbFax.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbFax.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbFax.LocationFloat = New DevExpress.Utils.PointFloat(333.3335!, 39.75!)
        Me.lbFax.Name = "lbFax"
        Me.lbFax.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbFax.SizeF = New System.Drawing.SizeF(114.0002!, 15.70834!)
        Me.lbFax.StylePriority.UseBorders = False
        Me.lbFax.StylePriority.UseFont = False
        Me.lbFax.StylePriority.UseTextAlignment = False
        Me.lbFax.Tag = "FaxEmpresa"
        Me.lbFax.Text = "lbFax"
        Me.lbFax.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'label4
        '
        Me.label4.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label4.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label4.LocationFloat = New DevExpress.Utils.PointFloat(320.8335!, 39.75!)
        Me.label4.Name = "label4"
        Me.label4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label4.SizeF = New System.Drawing.SizeF(12.50003!, 15.70834!)
        Me.label4.StylePriority.UseBorders = False
        Me.label4.StylePriority.UseFont = False
        Me.label4.StylePriority.UseTextAlignment = False
        Me.label4.Text = "/"
        Me.label4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbTel
        '
        Me.lbTel.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbTel.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTel.LocationFloat = New DevExpress.Utils.PointFloat(222.8334!, 39.75!)
        Me.lbTel.Name = "lbTel"
        Me.lbTel.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbTel.SizeF = New System.Drawing.SizeF(98.00009!, 15.70834!)
        Me.lbTel.StylePriority.UseBorders = False
        Me.lbTel.StylePriority.UseFont = False
        Me.lbTel.StylePriority.UseTextAlignment = False
        Me.lbTel.Tag = "TelEmpresa"
        Me.lbTel.Text = "lbTel"
        Me.lbTel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbCNPJ_CPF_Empresa
        '
        Me.lbCNPJ_CPF_Empresa.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbCNPJ_CPF_Empresa.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCNPJ_CPF_Empresa.LocationFloat = New DevExpress.Utils.PointFloat(156.7083!, 71.0!)
        Me.lbCNPJ_CPF_Empresa.Name = "lbCNPJ_CPF_Empresa"
        Me.lbCNPJ_CPF_Empresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbCNPJ_CPF_Empresa.SizeF = New System.Drawing.SizeF(48.50014!, 15.70834!)
        Me.lbCNPJ_CPF_Empresa.StylePriority.UseBorders = False
        Me.lbCNPJ_CPF_Empresa.StylePriority.UseFont = False
        Me.lbCNPJ_CPF_Empresa.StylePriority.UseTextAlignment = False
        Me.lbCNPJ_CPF_Empresa.Text = "CNPJ:"
        Me.lbCNPJ_CPF_Empresa.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbEmail
        '
        Me.lbEmail.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbEmail.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbEmail.LocationFloat = New DevExpress.Utils.PointFloat(156.7083!, 55.45834!)
        Me.lbEmail.Name = "lbEmail"
        Me.lbEmail.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbEmail.SizeF = New System.Drawing.SizeF(337.0419!, 15.54166!)
        Me.lbEmail.StylePriority.UseBorders = False
        Me.lbEmail.StylePriority.UseFont = False
        Me.lbEmail.StylePriority.UseTextAlignment = False
        Me.lbEmail.Tag = "EmailEmpresa"
        Me.lbEmail.Text = "lbEmail"
        Me.lbEmail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbTele
        '
        Me.lbTele.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbTele.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTele.LocationFloat = New DevExpress.Utils.PointFloat(183.25!, 39.75!)
        Me.lbTele.Name = "lbTele"
        Me.lbTele.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbTele.SizeF = New System.Drawing.SizeF(39.58337!, 15.70834!)
        Me.lbTele.StylePriority.UseBorders = False
        Me.lbTele.StylePriority.UseFont = False
        Me.lbTele.StylePriority.UseTextAlignment = False
        Me.lbTele.Text = "TEL.:"
        Me.lbTele.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'imgLogo
        '
        Me.imgLogo.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.imgLogo.Image = CType(resources.GetObject("imgLogo.Image"), System.Drawing.Image)
        Me.imgLogo.LocationFloat = New DevExpress.Utils.PointFloat(1.999997!, 1.999986!)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.SizeF = New System.Drawing.SizeF(143.75!, 87.66675!)
        Me.imgLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        Me.imgLogo.StylePriority.UseBorders = False
        Me.imgLogo.Tag = "LogoEmpresa"
        '
        'XrLabel1
        '
        Me.XrLabel1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(156.7083!, 1.999998!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(337.0419!, 12.58333!)
        Me.XrLabel1.StylePriority.UseBorders = False
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Tag = "NomeEmpresa"
        Me.XrLabel1.Text = "NomeEmpresa"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbVia
        '
        Me.lbVia.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbVia.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbVia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbVia.LocationFloat = New DevExpress.Utils.PointFloat(638.8334!, 27.16669!)
        Me.lbVia.Name = "lbVia"
        Me.lbVia.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbVia.SizeF = New System.Drawing.SizeF(151.1666!, 10.41667!)
        Me.lbVia.StylePriority.UseBorders = False
        Me.lbVia.StylePriority.UseFont = False
        Me.lbVia.StylePriority.UseForeColor = False
        Me.lbVia.Text = "1ª Via - Cliente"
        '
        'lbDescricaoBensMoveis
        '
        Me.lbDescricaoBensMoveis.BorderWidth = 0.0!
        Me.lbDescricaoBensMoveis.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDescricaoBensMoveis.LocationFloat = New DevExpress.Utils.PointFloat(506.1666!, 1.999998!)
        Me.lbDescricaoBensMoveis.Name = "lbDescricaoBensMoveis"
        Me.lbDescricaoBensMoveis.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbDescricaoBensMoveis.SizeF = New System.Drawing.SizeF(283.8334!, 12.58333!)
        Me.lbDescricaoBensMoveis.StylePriority.UseBorderWidth = False
        Me.lbDescricaoBensMoveis.StylePriority.UseFont = False
        Me.lbDescricaoBensMoveis.StylePriority.UseTextAlignment = False
        Me.lbDescricaoBensMoveis.Text = "FATURA DE LOCAÇÃO DE BENS MÓVEIS"
        Me.lbDescricaoBensMoveis.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbDataEmissaoNota
        '
        Me.lbDataEmissaoNota.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbDataEmissaoNota.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDataEmissaoNota.LocationFloat = New DevExpress.Utils.PointFloat(566.5836!, 55.45834!)
        Me.lbDataEmissaoNota.Name = "lbDataEmissaoNota"
        Me.lbDataEmissaoNota.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbDataEmissaoNota.SizeF = New System.Drawing.SizeF(117.0421!, 15.54166!)
        Me.lbDataEmissaoNota.StylePriority.UseBorders = False
        Me.lbDataEmissaoNota.StylePriority.UseFont = False
        Me.lbDataEmissaoNota.Tag = "DataEmissaoNota|dd/MM/yyyy"
        Me.lbDataEmissaoNota.Text = "data"
        Me.lbDataEmissaoNota.WordWrap = False
        '
        'lbNumeroNota
        '
        Me.lbNumeroNota.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbNumeroNota.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNumeroNota.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lbNumeroNota.LocationFloat = New DevExpress.Utils.PointFloat(536.3752!, 27.16669!)
        Me.lbNumeroNota.Name = "lbNumeroNota"
        Me.lbNumeroNota.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNumeroNota.SizeF = New System.Drawing.SizeF(84.37506!, 10.41667!)
        Me.lbNumeroNota.StylePriority.UseBorders = False
        Me.lbNumeroNota.StylePriority.UseFont = False
        Me.lbNumeroNota.StylePriority.UseForeColor = False
        Me.lbNumeroNota.Tag = "NumeroNota"
        Me.lbNumeroNota.Text = "NumeroNota"
        '
        'lbData
        '
        Me.lbData.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbData.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbData.LocationFloat = New DevExpress.Utils.PointFloat(506.1668!, 55.45834!)
        Me.lbData.Name = "lbData"
        Me.lbData.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbData.SizeF = New System.Drawing.SizeF(60.41681!, 15.54165!)
        Me.lbData.StylePriority.UseBorders = False
        Me.lbData.StylePriority.UseFont = False
        Me.lbData.Text = "Emissão:"
        '
        'lbNumero
        '
        Me.lbNumero.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbNumero.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNumero.LocationFloat = New DevExpress.Utils.PointFloat(506.1668!, 27.16667!)
        Me.lbNumero.Name = "lbNumero"
        Me.lbNumero.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNumero.SizeF = New System.Drawing.SizeF(30.20834!, 10.41667!)
        Me.lbNumero.StylePriority.UseBorders = False
        Me.lbNumero.StylePriority.UseFont = False
        Me.lbNumero.Text = "Nº:"
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine5, Me.XrLine4, Me.xrProdutos})
        Me.GroupFooter1.HeightF = 892.5066!
        Me.GroupFooter1.Name = "GroupFooter1"
        Me.GroupFooter1.SnapLinePadding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        '
        'XrLine5
        '
        Me.XrLine5.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.XrLine5.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLine5.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine5.LocationFloat = New DevExpress.Utils.PointFloat(793.0591!, 0.0!)
        Me.XrLine5.Name = "XrLine5"
        Me.XrLine5.SizeF = New System.Drawing.SizeF(2.083344!, 892.5066!)
        Me.XrLine5.StylePriority.UseBorders = False
        '
        'XrLine4
        '
        Me.XrLine4.AnchorVertical = CType((DevExpress.XtraReports.UI.VerticalAnchorStyles.Top Or DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom), DevExpress.XtraReports.UI.VerticalAnchorStyles)
        Me.XrLine4.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLine4.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine4.LocationFloat = New DevExpress.Utils.PointFloat(1.999983!, 0.0!)
        Me.XrLine4.Name = "XrLine4"
        Me.XrLine4.SizeF = New System.Drawing.SizeF(2.083344!, 892.5066!)
        Me.XrLine4.StylePriority.UseBorders = False
        '
        'xrProdutos
        '
        Me.xrProdutos.LocationFloat = New DevExpress.Utils.PointFloat(4.083327!, 0.0!)
        Me.xrProdutos.Name = "xrProdutos"
        Me.xrProdutos.SizeF = New System.Drawing.SizeF(789.9167!, 23.0!)
        '
        'xrCBMAP02
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.PageHeader, Me.GroupFooter1})
        Me.Margins = New System.Drawing.Printing.Margins(14, 14, 10, 20)
        Me.PageHeight = 1169
        Me.PageWidth = 827
        Me.PaperKind = System.Drawing.Printing.PaperKind.A4
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.Version = "14.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents panel3 As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents label16 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label15 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label14 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label13 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label12 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txNomeCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbInscricaoMunicipal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCNPJ_CPF As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbInscricaoEstadual As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCEP_CID_UF As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbEndereco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents panel1 As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents lbInscri As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label7 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCNPJ As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbFax As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbTel As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCNPJ_CPF_Empresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbEmail As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbTele As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents imgLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents lbNumeroNota As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDataEmissaoNota As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbVia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbData As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNumero As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDescricaoBensMoveis As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter1 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine2 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine1 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents xrFormaPagamento As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents XrLine7 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine6 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine5 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine4 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents xrProdutos As DevExpress.XtraReports.UI.XRSubreport
End Class
