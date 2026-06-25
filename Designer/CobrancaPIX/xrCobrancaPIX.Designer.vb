<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrCobrancaPIX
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
        Dim QrCodeGenerator1 As DevExpress.XtraPrinting.BarCode.QRCodeGenerator = New DevExpress.XtraPrinting.BarCode.QRCodeGenerator()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label10 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbEnderecoCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.label9 = New DevExpress.XtraReports.UI.XRLabel()
        Me.panelInfo = New DevExpress.XtraReports.UI.XRPanel()
        Me.XrLabel7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNumeroAreceber = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbEmissao = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDesconto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbMulta = New DevExpress.XtraReports.UI.XRLabel()
        Me.line2 = New DevExpress.XtraReports.UI.XRLine()
        Me.lbObservacao = New DevExpress.XtraReports.UI.XRLabel()
        Me.imgLogoBanco = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.label7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.barCode1 = New DevExpress.XtraReports.UI.XRBarCode()
        Me.lbEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbEnderecoEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.label4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label3 = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel4, Me.label10, Me.lbEnderecoCliente, Me.label9, Me.panelInfo, Me.line2, Me.lbObservacao, Me.imgLogoBanco, Me.label7, Me.label6, Me.barCode1, Me.lbEmpresa, Me.lbEnderecoEmpresa})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 547.3331!
        Me.Detail.KeepTogether = True
        Me.Detail.MultiColumn.Mode = DevExpress.XtraReports.UI.MultiColumnMode.UseColumnCount
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'XrLabel4
        '
        Me.XrLabel4.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel4.Dpi = 100.0!
        Me.XrLabel4.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(50.5!, 360.6458!)
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(71.875!, 16.24994!)
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.Text = "Observação:"
        '
        'label10
        '
        Me.label10.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.NomeCliente")})
        Me.label10.Dpi = 100.0!
        Me.label10.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label10.LocationFloat = New DevExpress.Utils.PointFloat(116.125!, 501.3331!)
        Me.label10.Name = "label10"
        Me.label10.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label10.SizeF = New System.Drawing.SizeF(660.375!, 23.00006!)
        Me.label10.StylePriority.UseFont = False
        '
        'lbEnderecoCliente
        '
        Me.lbEnderecoCliente.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.EnderecoCliente")})
        Me.lbEnderecoCliente.Dpi = 100.0!
        Me.lbEnderecoCliente.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbEnderecoCliente.LocationFloat = New DevExpress.Utils.PointFloat(50.5!, 524.3331!)
        Me.lbEnderecoCliente.Name = "lbEnderecoCliente"
        Me.lbEnderecoCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbEnderecoCliente.Scripts.OnBeforePrint = "lbEnderecoCliente_BeforePrint"
        Me.lbEnderecoCliente.SizeF = New System.Drawing.SizeF(726.0!, 23.0!)
        Me.lbEnderecoCliente.StylePriority.UseFont = False
        '
        'label9
        '
        Me.label9.Dpi = 100.0!
        Me.label9.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label9.LocationFloat = New DevExpress.Utils.PointFloat(50.5!, 501.3331!)
        Me.label9.Name = "label9"
        Me.label9.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label9.SizeF = New System.Drawing.SizeF(65.625!, 23.0!)
        Me.label9.StylePriority.UseFont = False
        Me.label9.Text = "Pagador:"
        '
        'panelInfo
        '
        Me.panelInfo.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.panelInfo.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.label4, Me.label3, Me.XrLabel7, Me.XrLabel6, Me.XrLabel5, Me.XrLabel3, Me.lbNumeroAreceber, Me.XrLabel2, Me.XrLabel1, Me.lbEmissao, Me.lbVencimento, Me.lbDesconto, Me.lbJuros, Me.lbMulta})
        Me.panelInfo.Dpi = 100.0!
        Me.panelInfo.LocationFloat = New DevExpress.Utils.PointFloat(50.5!, 243.9375!)
        Me.panelInfo.Name = "panelInfo"
        Me.panelInfo.SizeF = New System.Drawing.SizeF(725.9999!, 87.70831!)
        '
        'XrLabel7
        '
        Me.XrLabel7.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel7.Dpi = 100.0!
        Me.XrLabel7.Font = New System.Drawing.Font("Arial", 11.0!)
        Me.XrLabel7.LocationFloat = New DevExpress.Utils.PointFloat(362.4585!, 54.70835!)
        Me.XrLabel7.Name = "XrLabel7"
        Me.XrLabel7.SizeF = New System.Drawing.SizeF(84.375!, 22.99998!)
        Me.XrLabel7.Text = "Multa:"
        Me.XrLabel7.Visible = False
        '
        'XrLabel6
        '
        Me.XrLabel6.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel6.Dpi = 100.0!
        Me.XrLabel6.Font = New System.Drawing.Font("Arial", 11.0!)
        Me.XrLabel6.LocationFloat = New DevExpress.Utils.PointFloat(362.4585!, 31.70846!)
        Me.XrLabel6.Name = "XrLabel6"
        Me.XrLabel6.SizeF = New System.Drawing.SizeF(84.375!, 23.00002!)
        Me.XrLabel6.Text = "Juros:"
        Me.XrLabel6.Visible = False
        '
        'XrLabel5
        '
        Me.XrLabel5.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel5.Dpi = 100.0!
        Me.XrLabel5.Font = New System.Drawing.Font("Arial", 11.0!)
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(362.4585!, 8.708477!)
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(84.375!, 22.99999!)
        Me.XrLabel5.Text = "Desconto:"
        Me.XrLabel5.Visible = False
        '
        'XrLabel3
        '
        Me.XrLabel3.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel3.Dpi = 100.0!
        Me.XrLabel3.Font = New System.Drawing.Font("Arial", 11.0!)
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(10.00002!, 56.00007!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(103.125!, 22.99998!)
        Me.XrLabel3.Text = "Número:"
        '
        'lbNumeroAreceber
        '
        Me.lbNumeroAreceber.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbNumeroAreceber.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.NumeroAReceber", "{0:dd/MM/yyyy}")})
        Me.lbNumeroAreceber.Dpi = 100.0!
        Me.lbNumeroAreceber.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbNumeroAreceber.LocationFloat = New DevExpress.Utils.PointFloat(113.125!, 56.00001!)
        Me.lbNumeroAreceber.Name = "lbNumeroAreceber"
        Me.lbNumeroAreceber.SizeF = New System.Drawing.SizeF(153.125!, 23.00002!)
        Me.lbNumeroAreceber.StylePriority.UseFont = False
        '
        'XrLabel2
        '
        Me.XrLabel2.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel2.Dpi = 100.0!
        Me.XrLabel2.Font = New System.Drawing.Font("Arial", 11.0!)
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(10.00002!, 33.00006!)
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(103.125!, 22.99998!)
        Me.XrLabel2.Text = "Vencimento:"
        '
        'XrLabel1
        '
        Me.XrLabel1.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 11.0!)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(10.00001!, 9.999974!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(103.125!, 22.99998!)
        Me.XrLabel1.Text = "Emissão:"
        '
        'lbEmissao
        '
        Me.lbEmissao.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbEmissao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.DataEmissao", "{0:dd/MM/yyyy}")})
        Me.lbEmissao.Dpi = 100.0!
        Me.lbEmissao.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbEmissao.LocationFloat = New DevExpress.Utils.PointFloat(113.125!, 10.00004!)
        Me.lbEmissao.Name = "lbEmissao"
        Me.lbEmissao.SizeF = New System.Drawing.SizeF(103.125!, 22.99998!)
        Me.lbEmissao.StylePriority.UseFont = False
        '
        'lbVencimento
        '
        Me.lbVencimento.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbVencimento.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.DataVencimento", "{0:dd/MM/yyyy}")})
        Me.lbVencimento.Dpi = 100.0!
        Me.lbVencimento.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lbVencimento.LocationFloat = New DevExpress.Utils.PointFloat(113.125!, 33.00002!)
        Me.lbVencimento.Name = "lbVencimento"
        Me.lbVencimento.SizeF = New System.Drawing.SizeF(153.125!, 23.00002!)
        Me.lbVencimento.StylePriority.UseFont = False
        '
        'lbDesconto
        '
        Me.lbDesconto.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbDesconto.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.Desconto", "{0:c2}")})
        Me.lbDesconto.Dpi = 100.0!
        Me.lbDesconto.Font = New System.Drawing.Font("Arial", 11.0!)
        Me.lbDesconto.LocationFloat = New DevExpress.Utils.PointFloat(446.8335!, 8.708382!)
        Me.lbDesconto.Name = "lbDesconto"
        Me.lbDesconto.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100.0!)
        Me.lbDesconto.SizeF = New System.Drawing.SizeF(103.1249!, 23.00008!)
        Me.lbDesconto.StylePriority.UsePadding = False
        Me.lbDesconto.StylePriority.UseTextAlignment = False
        Me.lbDesconto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.lbDesconto.Visible = False
        '
        'lbJuros
        '
        Me.lbJuros.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbJuros.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.Juros", "{0:c2}")})
        Me.lbJuros.Dpi = 100.0!
        Me.lbJuros.Font = New System.Drawing.Font("Arial", 11.0!)
        Me.lbJuros.LocationFloat = New DevExpress.Utils.PointFloat(446.8335!, 31.70846!)
        Me.lbJuros.Name = "lbJuros"
        Me.lbJuros.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100.0!)
        Me.lbJuros.SizeF = New System.Drawing.SizeF(103.1249!, 23.00002!)
        Me.lbJuros.StylePriority.UsePadding = False
        Me.lbJuros.StylePriority.UseTextAlignment = False
        Me.lbJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.lbJuros.Visible = False
        '
        'lbMulta
        '
        Me.lbMulta.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbMulta.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.Multa", "{0:c2}")})
        Me.lbMulta.Dpi = 100.0!
        Me.lbMulta.Font = New System.Drawing.Font("Arial", 11.0!)
        Me.lbMulta.LocationFloat = New DevExpress.Utils.PointFloat(446.8335!, 54.70842!)
        Me.lbMulta.Name = "lbMulta"
        Me.lbMulta.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100.0!)
        Me.lbMulta.SizeF = New System.Drawing.SizeF(103.1249!, 22.99992!)
        Me.lbMulta.StylePriority.UsePadding = False
        Me.lbMulta.StylePriority.UseTextAlignment = False
        Me.lbMulta.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        Me.lbMulta.Visible = False
        '
        'line2
        '
        Me.line2.Dpi = 100.0!
        Me.line2.LineStyle = System.Drawing.Drawing2D.DashStyle.Dash
        Me.line2.LocationFloat = New DevExpress.Utils.PointFloat(50.5!, 495.2498!)
        Me.line2.Name = "line2"
        Me.line2.SizeF = New System.Drawing.SizeF(726.0!, 4.083313!)
        '
        'lbObservacao
        '
        Me.lbObservacao.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lbObservacao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.Observacao")})
        Me.lbObservacao.Dpi = 100.0!
        Me.lbObservacao.LocationFloat = New DevExpress.Utils.PointFloat(50.49998!, 376.8957!)
        Me.lbObservacao.Multiline = True
        Me.lbObservacao.Name = "lbObservacao"
        Me.lbObservacao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbObservacao.SizeF = New System.Drawing.SizeF(726.0!, 77.99994!)
        Me.lbObservacao.StylePriority.UseBorders = False
        '
        'imgLogoBanco
        '
        Me.imgLogoBanco.Dpi = 100.0!
        Me.imgLogoBanco.LocationFloat = New DevExpress.Utils.PointFloat(50.5!, 22.99998!)
        Me.imgLogoBanco.Name = "imgLogoBanco"
        Me.imgLogoBanco.Scripts.OnBeforePrint = "imgLogoBanco_BeforePrint"
        Me.imgLogoBanco.SizeF = New System.Drawing.SizeF(205.2083!, 52.08333!)
        '
        'label7
        '
        Me.label7.Dpi = 100.0!
        Me.label7.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label7.LocationFloat = New DevExpress.Utils.PointFloat(50.50004!, 170.9583!)
        Me.label7.Name = "label7"
        Me.label7.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label7.SizeF = New System.Drawing.SizeF(283.3333!, 23.0!)
        Me.label7.StylePriority.UseFont = False
        Me.label7.Text = "Pix copia e cola"
        '
        'label6
        '
        Me.label6.CanGrow = False
        Me.label6.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.qrCodeConteudo")})
        Me.label6.Dpi = 100.0!
        Me.label6.Font = New System.Drawing.Font("Times New Roman", 6.8!)
        Me.label6.LocationFloat = New DevExpress.Utils.PointFloat(50.50004!, 193.9583!)
        Me.label6.Name = "label6"
        Me.label6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label6.SizeF = New System.Drawing.SizeF(725.9999!, 32.72917!)
        Me.label6.StylePriority.UseFont = False
        Me.label6.StylePriority.UseTextAlignment = False
        Me.label6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'barCode1
        '
        Me.barCode1.AutoModule = True
        Me.barCode1.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.qrCodeConteudo")})
        Me.barCode1.Dpi = 100.0!
        Me.barCode1.LocationFloat = New DevExpress.Utils.PointFloat(627.5417!, 52.08332!)
        Me.barCode1.Name = "barCode1"
        Me.barCode1.Padding = New DevExpress.XtraPrinting.PaddingInfo(10, 10, 0, 0, 100.0!)
        Me.barCode1.ShowText = False
        Me.barCode1.SizeF = New System.Drawing.SizeF(148.9583!, 141.875!)
        QrCodeGenerator1.CompactionMode = DevExpress.XtraPrinting.BarCode.QRCodeCompactionMode.[Byte]
        Me.barCode1.Symbology = QrCodeGenerator1
        '
        'lbEmpresa
        '
        Me.lbEmpresa.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.RazaoSocial")})
        Me.lbEmpresa.Dpi = 100.0!
        Me.lbEmpresa.Font = New System.Drawing.Font("Arial", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(50.5!, 75.08331!)
        Me.lbEmpresa.Name = "lbEmpresa"
        Me.lbEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbEmpresa.SizeF = New System.Drawing.SizeF(577.0416!, 22.99999!)
        Me.lbEmpresa.StylePriority.UseFont = False
        '
        'lbEnderecoEmpresa
        '
        Me.lbEnderecoEmpresa.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.EnderecoEmpresa")})
        Me.lbEnderecoEmpresa.Dpi = 100.0!
        Me.lbEnderecoEmpresa.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbEnderecoEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(50.5!, 98.08333!)
        Me.lbEnderecoEmpresa.Name = "lbEnderecoEmpresa"
        Me.lbEnderecoEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbEnderecoEmpresa.Scripts.OnBeforePrint = "label2_BeforePrint"
        Me.lbEnderecoEmpresa.SizeF = New System.Drawing.SizeF(577.0417!, 23.0!)
        Me.lbEnderecoEmpresa.StylePriority.UseFont = False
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
        'PageHeader
        '
        Me.PageHeader.Dpi = 100.0!
        Me.PageHeader.HeightF = 0!
        Me.PageHeader.Name = "PageHeader"
        '
        'label4
        '
        Me.label4.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label4.Dpi = 100.0!
        Me.label4.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label4.LocationFloat = New DevExpress.Utils.PointFloat(577.0416!, 0.000007629395!)
        Me.label4.Name = "label4"
        Me.label4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label4.SizeF = New System.Drawing.SizeF(148.9583!, 30.52084!)
        Me.label4.StylePriority.UseBorders = False
        Me.label4.StylePriority.UseFont = False
        Me.label4.StylePriority.UseTextAlignment = False
        Me.label4.Text = "Valor"
        Me.label4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'label3
        '
        Me.label3.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.label3.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.Valor", "{0:c2}")})
        Me.label3.Dpi = 100.0!
        Me.label3.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label3.LocationFloat = New DevExpress.Utils.PointFloat(577.0416!, 45.0!)
        Me.label3.Name = "label3"
        Me.label3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.label3.SizeF = New System.Drawing.SizeF(148.9583!, 42.70831!)
        Me.label3.StylePriority.UseBorders = False
        Me.label3.StylePriority.UseFont = False
        Me.label3.StylePriority.UseTextAlignment = False
        Me.label3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrCobrancaPIX
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.PageHeader})
        Me.DesignerOptions.ShowDesignerHints = False
        Me.DesignerOptions.ShowExportWarnings = False
        Me.DesignerOptions.ShowPrintingWarnings = False
        Me.Margins = New System.Drawing.Printing.Margins(0, 0, 0, 0)
        Me.PageHeight = 640
        Me.PageWidth = 827
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.ShowPreviewMarginLines = False
        Me.ShowPrintMarginsWarning = False
        Me.ShowPrintStatusDialog = False
        Me.Version = "16.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Friend WithEvents line2 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents lbObservacao As DevExpress.XtraReports.UI.XRLabel
    Public WithEvents imgLogoBanco As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents label7 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents barCode1 As DevExpress.XtraReports.UI.XRBarCode
    Friend WithEvents lbEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbEnderecoEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents panelInfo As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents lbEmissao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDesconto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbMulta As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label10 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbEnderecoCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label9 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNumeroAreceber As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel7 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel5 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label3 As DevExpress.XtraReports.UI.XRLabel
End Class
