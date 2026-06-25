<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrRelatorioSecretariaCaixaRecibo
    Inherits DevExpress.XtraReports.UI.XtraReport

    'XtraReport overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrRelatorioSecretariaCaixaRecibo))
        Me.pNomeRelatorio = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pNomeConsulta = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pCodNomeEmpresa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.lbDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.txDataVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.label31 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label30 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label32 = New DevExpress.XtraReports.UI.XRLabel()
        Me.pCodNomeUsuario = New DevExpress.XtraReports.Parameters.Parameter()
        Me.bottMargem = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.topMargem = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.pVersao = New DevExpress.XtraReports.Parameters.Parameter()
        Me.PageHeader = New DevExpress.XtraReports.UI.PageHeaderBand()
        Me.line1 = New DevExpress.XtraReports.UI.XRLine()
        Me.label34 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbData = New DevExpress.XtraReports.UI.XRLabel()
        Me.label36 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbUsuario = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbHora = New DevExpress.XtraReports.UI.XRLabel()
        Me.label39 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label12 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label13 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label33 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbRecibo = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbControleMCB = New DevExpress.XtraReports.UI.XRLabel()
        Me.imgLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.ParametroConsultas = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pDataHoraEmissao = New DevExpress.XtraReports.Parameters.Parameter()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.label46 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDataVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.label48 = New DevExpress.XtraReports.UI.XRLabel()
        Me.line3 = New DevExpress.XtraReports.UI.XRLine()
        Me.label40 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label41 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label42 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label43 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCodQuinhao = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNomeCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter1 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLine1 = New DevExpress.XtraReports.UI.XRLine()
        Me.xrSubPagamento = New DevExpress.XtraReports.UI.XRSubreport()
        Me.XrLine2 = New DevExpress.XtraReports.UI.XRLine()
        Me.line4 = New DevExpress.XtraReports.UI.XRLine()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'pNomeRelatorio
        '
        Me.pNomeRelatorio.Description = "Nome do relatório"
        Me.pNomeRelatorio.Name = "pNomeRelatorio"
        Me.pNomeRelatorio.Visible = False
        '
        'pNomeConsulta
        '
        Me.pNomeConsulta.Description = "Nome da consulta"
        Me.pNomeConsulta.Name = "pNomeConsulta"
        Me.pNomeConsulta.Visible = False
        '
        'pCodNomeEmpresa
        '
        Me.pCodNomeEmpresa.Description = "Código + NomeFantasia da Empresa"
        Me.pCodNomeEmpresa.Name = "pCodNomeEmpresa"
        Me.pCodNomeEmpresa.Visible = False
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbDescricao, Me.txDataVencimento, Me.lbValorPago})
        Me.Detail.Dpi = 254.0!
        Me.Detail.HeightF = 46.58287!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbDescricao
        '
        Me.lbDescricao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.Descricao")})
        Me.lbDescricao.Dpi = 254.0!
        Me.lbDescricao.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbDescricao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lbDescricao.Name = "lbDescricao"
        Me.lbDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbDescricao.SizeF = New System.Drawing.SizeF(432.4706!, 40.64!)
        Me.lbDescricao.StylePriority.UseFont = False
        Me.lbDescricao.StylePriority.UseTextAlignment = False
        Me.lbDescricao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'txDataVencimento
        '
        Me.txDataVencimento.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.DataBaixa", "{0:dd/MM/yyyy}")})
        Me.txDataVencimento.Dpi = 254.0!
        Me.txDataVencimento.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.txDataVencimento.LocationFloat = New DevExpress.Utils.PointFloat(432.4706!, 0!)
        Me.txDataVencimento.Name = "txDataVencimento"
        Me.txDataVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.txDataVencimento.SizeF = New System.Drawing.SizeF(159.8083!, 40.64!)
        Me.txDataVencimento.StylePriority.UseFont = False
        Me.txDataVencimento.StylePriority.UseTextAlignment = False
        Me.txDataVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbValorPago
        '
        Me.lbValorPago.Dpi = 254.0!
        Me.lbValorPago.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbValorPago.LocationFloat = New DevExpress.Utils.PointFloat(592.2789!, 0!)
        Me.lbValorPago.Name = "lbValorPago"
        Me.lbValorPago.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbValorPago.SizeF = New System.Drawing.SizeF(121.3211!, 40.64!)
        Me.lbValorPago.StylePriority.UseFont = False
        Me.lbValorPago.StylePriority.UseTextAlignment = False
        Me.lbValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.line4, Me.label31, Me.label30, Me.label32})
        Me.PageFooter.Dpi = 254.0!
        Me.PageFooter.HeightF = 150.9537!
        Me.PageFooter.Name = "PageFooter"
        Me.PageFooter.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.PageFooter.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'label31
        '
        Me.label31.Dpi = 254.0!
        Me.label31.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label31.LocationFloat = New DevExpress.Utils.PointFloat(2.399994!, 95.79683!)
        Me.label31.Name = "label31"
        Me.label31.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label31.SizeF = New System.Drawing.SizeF(711.2!, 40.64!)
        Me.label31.StylePriority.UseFont = False
        Me.label31.StylePriority.UseTextAlignment = False
        Me.label31.Text = "Telefone: (32) 3229-4100"
        Me.label31.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label30
        '
        Me.label30.Dpi = 254.0!
        Me.label30.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label30.LocationFloat = New DevExpress.Utils.PointFloat(2.399994!, 14.51683!)
        Me.label30.Name = "label30"
        Me.label30.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label30.SizeF = New System.Drawing.SizeF(711.2!, 40.64!)
        Me.label30.StylePriority.UseFont = False
        Me.label30.StylePriority.UseTextAlignment = False
        Me.label30.Text = "RUA MIGUEL JOSE MANSUR 380 - CASCATINHA"
        Me.label30.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label32
        '
        Me.label32.Dpi = 254.0!
        Me.label32.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label32.LocationFloat = New DevExpress.Utils.PointFloat(2.399994!, 55.15683!)
        Me.label32.Name = "label32"
        Me.label32.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label32.SizeF = New System.Drawing.SizeF(711.2!, 40.64!)
        Me.label32.StylePriority.UseFont = False
        Me.label32.StylePriority.UseTextAlignment = False
        Me.label32.Text = "JUIZ DE FORA Cep 36033250"
        Me.label32.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'pCodNomeUsuario
        '
        Me.pCodNomeUsuario.Description = "Código + Nome Usuario "
        Me.pCodNomeUsuario.Name = "pCodNomeUsuario"
        Me.pCodNomeUsuario.Visible = False
        '
        'bottMargem
        '
        Me.bottMargem.Dpi = 254.0!
        Me.bottMargem.HeightF = 16.2316!
        Me.bottMargem.Name = "bottMargem"
        '
        'topMargem
        '
        Me.topMargem.Dpi = 254.0!
        Me.topMargem.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.topMargem.HeightF = 21.5638!
        Me.topMargem.Name = "topMargem"
        Me.topMargem.StylePriority.UseFont = False
        '
        'pVersao
        '
        Me.pVersao.Description = "Versão do sistema"
        Me.pVersao.Name = "pVersao"
        Me.pVersao.Visible = False
        '
        'PageHeader
        '
        Me.PageHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.line1, Me.label34, Me.lbData, Me.label36, Me.lbUsuario, Me.lbHora, Me.label39, Me.label12, Me.label13, Me.label33, Me.lbRecibo, Me.lbControleMCB, Me.imgLogo})
        Me.PageHeader.Dpi = 254.0!
        Me.PageHeader.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.PageHeader.HeightF = 372.0625!
        Me.PageHeader.Name = "PageHeader"
        Me.PageHeader.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.PageHeader.StylePriority.UseFont = False
        Me.PageHeader.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'line1
        '
        Me.line1.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.line1.Dpi = 254.0!
        Me.line1.LineStyle = System.Drawing.Drawing2D.DashStyle.Dash
        Me.line1.LineWidth = 3
        Me.line1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 358.1515!)
        Me.line1.Name = "line1"
        Me.line1.SizeF = New System.Drawing.SizeF(711.2!, 5.080002!)
        Me.line1.StylePriority.UseBorderDashStyle = False
        '
        'label34
        '
        Me.label34.Dpi = 254.0!
        Me.label34.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label34.LocationFloat = New DevExpress.Utils.PointFloat(0!, 261.6314!)
        Me.label34.Name = "label34"
        Me.label34.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label34.SizeF = New System.Drawing.SizeF(88.9!, 40.64!)
        Me.label34.StylePriority.UseFont = False
        Me.label34.StylePriority.UseTextAlignment = False
        Me.label34.Text = "Data"
        Me.label34.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbData
        '
        Me.lbData.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.DataBaixa", "{0:dd/MM/yyyy}")})
        Me.lbData.Dpi = 254.0!
        Me.lbData.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbData.LocationFloat = New DevExpress.Utils.PointFloat(111.5483!, 261.6314!)
        Me.lbData.Name = "lbData"
        Me.lbData.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbData.SizeF = New System.Drawing.SizeF(194.0817!, 40.64!)
        Me.lbData.StylePriority.UseFont = False
        Me.lbData.StylePriority.UseTextAlignment = False
        Me.lbData.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label36
        '
        Me.label36.Dpi = 254.0!
        Me.label36.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label36.LocationFloat = New DevExpress.Utils.PointFloat(0!, 302.2714!)
        Me.label36.Name = "label36"
        Me.label36.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label36.SizeF = New System.Drawing.SizeF(88.9!, 40.64!)
        Me.label36.StylePriority.UseFont = False
        Me.label36.StylePriority.UseTextAlignment = False
        Me.label36.Text = "Caixa"
        Me.label36.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbUsuario
        '
        Me.lbUsuario.CanGrow = False
        Me.lbUsuario.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.NomeUsuario")})
        Me.lbUsuario.Dpi = 254.0!
        Me.lbUsuario.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbUsuario.LocationFloat = New DevExpress.Utils.PointFloat(111.5483!, 302.2717!)
        Me.lbUsuario.Name = "lbUsuario"
        Me.lbUsuario.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbUsuario.SizeF = New System.Drawing.SizeF(599.6516!, 40.64!)
        Me.lbUsuario.StylePriority.UseFont = False
        Me.lbUsuario.StylePriority.UseTextAlignment = False
        Me.lbUsuario.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lbUsuario.WordWrap = False
        '
        'lbHora
        '
        Me.lbHora.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.HoraBaixa", "{0:HH:mm:ss}")})
        Me.lbHora.Dpi = 254.0!
        Me.lbHora.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbHora.LocationFloat = New DevExpress.Utils.PointFloat(570.0349!, 261.6314!)
        Me.lbHora.Name = "lbHora"
        Me.lbHora.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbHora.SizeF = New System.Drawing.SizeF(141.165!, 40.64!)
        Me.lbHora.StylePriority.UseFont = False
        Me.lbHora.StylePriority.UseTextAlignment = False
        Me.lbHora.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label39
        '
        Me.label39.Dpi = 254.0!
        Me.label39.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label39.LocationFloat = New DevExpress.Utils.PointFloat(422.9268!, 261.6314!)
        Me.label39.Name = "label39"
        Me.label39.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label39.SizeF = New System.Drawing.SizeF(147.1083!, 40.64!)
        Me.label39.StylePriority.UseFont = False
        Me.label39.StylePriority.UseTextAlignment = False
        Me.label39.Text = "Hora:"
        Me.label39.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'label12
        '
        Me.label12.Dpi = 254.0!
        Me.label12.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label12.LocationFloat = New DevExpress.Utils.PointFloat(88.90001!, 261.6314!)
        Me.label12.Name = "label12"
        Me.label12.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label12.SizeF = New System.Drawing.SizeF(22.64831!, 40.64!)
        Me.label12.StylePriority.UseFont = False
        Me.label12.StylePriority.UseTextAlignment = False
        Me.label12.Text = ":"
        Me.label12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'label13
        '
        Me.label13.Dpi = 254.0!
        Me.label13.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label13.LocationFloat = New DevExpress.Utils.PointFloat(88.90001!, 302.2714!)
        Me.label13.Name = "label13"
        Me.label13.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label13.SizeF = New System.Drawing.SizeF(22.64831!, 40.64!)
        Me.label13.StylePriority.UseFont = False
        Me.label13.StylePriority.UseTextAlignment = False
        Me.label13.Text = ":"
        Me.label13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'label33
        '
        Me.label33.Dpi = 254.0!
        Me.label33.Font = New System.Drawing.Font("Arial", 12.0!)
        Me.label33.LocationFloat = New DevExpress.Utils.PointFloat(0!, 181.9745!)
        Me.label33.Name = "label33"
        Me.label33.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label33.SizeF = New System.Drawing.SizeF(711.1997!, 58.42004!)
        Me.label33.StylePriority.UseFont = False
        Me.label33.StylePriority.UseTextAlignment = False
        Me.label33.Text = "Cascatinha Coutry Clube"
        Me.label33.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbRecibo
        '
        Me.lbRecibo.Dpi = 254.0!
        Me.lbRecibo.Font = New System.Drawing.Font("Arial", 12.0!)
        Me.lbRecibo.LocationFloat = New DevExpress.Utils.PointFloat(16.26959!, 25.00001!)
        Me.lbRecibo.Name = "lbRecibo"
        Me.lbRecibo.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbRecibo.SizeF = New System.Drawing.SizeF(694.9301!, 58.42006!)
        Me.lbRecibo.StylePriority.UseFont = False
        Me.lbRecibo.StylePriority.UseTextAlignment = False
        Me.lbRecibo.Text = "Recibo"
        Me.lbRecibo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbControleMCB
        '
        Me.lbControleMCB.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.ControleMCB")})
        Me.lbControleMCB.Dpi = 254.0!
        Me.lbControleMCB.Font = New System.Drawing.Font("Arial", 12.0!)
        Me.lbControleMCB.LocationFloat = New DevExpress.Utils.PointFloat(16.2696!, 83.42001!)
        Me.lbControleMCB.Name = "lbControleMCB"
        Me.lbControleMCB.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbControleMCB.SizeF = New System.Drawing.SizeF(697.3304!, 58.42006!)
        Me.lbControleMCB.StylePriority.UseFont = False
        Me.lbControleMCB.StylePriority.UseTextAlignment = False
        Me.lbControleMCB.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'imgLogo
        '
        Me.imgLogo.Dpi = 254.0!
        Me.imgLogo.Image = CType(resources.GetObject("imgLogo.Image"), System.Drawing.Image)
        Me.imgLogo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.SizeF = New System.Drawing.SizeF(140.48!, 168.75!)
        Me.imgLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'ParametroConsultas
        '
        Me.ParametroConsultas.Name = "ParametroConsultas"
        Me.ParametroConsultas.Visible = False
        '
        'pDataHoraEmissao
        '
        Me.pDataHoraEmissao.Description = "Data de Impressão"
        Me.pDataHoraEmissao.Name = "pDataHoraEmissao"
        Me.pDataHoraEmissao.Type = GetType(Date)
        Me.pDataHoraEmissao.Visible = False
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine2, Me.label46, Me.lbDataVencimento, Me.label48, Me.line3, Me.label40, Me.label41, Me.label42, Me.label43, Me.lbCodQuinhao, Me.lbNomeCliente})
        Me.GroupHeader1.Dpi = 254.0!
        Me.GroupHeader1.HeightF = 161.3959!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'label46
        '
        Me.label46.Dpi = 254.0!
        Me.label46.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label46.LocationFloat = New DevExpress.Utils.PointFloat(2.399994!, 99.06!)
        Me.label46.Name = "label46"
        Me.label46.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label46.SizeF = New System.Drawing.SizeF(147.1083!, 40.64!)
        Me.label46.StylePriority.UseFont = False
        Me.label46.StylePriority.UseTextAlignment = False
        Me.label46.Text = "Descrição"
        Me.label46.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbDataVencimento
        '
        Me.lbDataVencimento.Dpi = 254.0!
        Me.lbDataVencimento.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbDataVencimento.LocationFloat = New DevExpress.Utils.PointFloat(432.4706!, 99.06!)
        Me.lbDataVencimento.Name = "lbDataVencimento"
        Me.lbDataVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbDataVencimento.SizeF = New System.Drawing.SizeF(159.8083!, 40.64!)
        Me.lbDataVencimento.StylePriority.UseFont = False
        Me.lbDataVencimento.StylePriority.UseTextAlignment = False
        Me.lbDataVencimento.Text = "Vencimento"
        Me.lbDataVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label48
        '
        Me.label48.Dpi = 254.0!
        Me.label48.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label48.LocationFloat = New DevExpress.Utils.PointFloat(592.2789!, 99.05997!)
        Me.label48.Name = "label48"
        Me.label48.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label48.SizeF = New System.Drawing.SizeF(121.3211!, 40.63999!)
        Me.label48.StylePriority.UseFont = False
        Me.label48.StylePriority.UseTextAlignment = False
        Me.label48.Text = "Valor"
        Me.label48.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'line3
        '
        Me.line3.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.line3.Dpi = 254.0!
        Me.line3.LineStyle = System.Drawing.Drawing2D.DashStyle.Dash
        Me.line3.LineWidth = 3
        Me.line3.LocationFloat = New DevExpress.Utils.PointFloat(2.399994!, 149.86!)
        Me.line3.Name = "line3"
        Me.line3.SizeF = New System.Drawing.SizeF(711.2!, 5.080002!)
        Me.line3.StylePriority.UseBorderDashStyle = False
        '
        'label40
        '
        Me.label40.Dpi = 254.0!
        Me.label40.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label40.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.label40.Name = "label40"
        Me.label40.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label40.SizeF = New System.Drawing.SizeF(121.7083!, 40.64!)
        Me.label40.StylePriority.UseFont = False
        Me.label40.StylePriority.UseTextAlignment = False
        Me.label40.Text = "Quinhão"
        Me.label40.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label41
        '
        Me.label41.Dpi = 254.0!
        Me.label41.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label41.LocationFloat = New DevExpress.Utils.PointFloat(0!, 40.64001!)
        Me.label41.Name = "label41"
        Me.label41.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label41.SizeF = New System.Drawing.SizeF(124.46!, 40.64!)
        Me.label41.StylePriority.UseFont = False
        Me.label41.StylePriority.UseTextAlignment = False
        Me.label41.Text = "Titular"
        Me.label41.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'label42
        '
        Me.label42.Dpi = 254.0!
        Me.label42.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label42.LocationFloat = New DevExpress.Utils.PointFloat(124.46!, 0!)
        Me.label42.Name = "label42"
        Me.label42.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label42.SizeF = New System.Drawing.SizeF(22.64831!, 40.64!)
        Me.label42.StylePriority.UseFont = False
        Me.label42.StylePriority.UseTextAlignment = False
        Me.label42.Text = ":"
        Me.label42.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'label43
        '
        Me.label43.Dpi = 254.0!
        Me.label43.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label43.LocationFloat = New DevExpress.Utils.PointFloat(124.46!, 40.64001!)
        Me.label43.Name = "label43"
        Me.label43.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label43.SizeF = New System.Drawing.SizeF(22.64831!, 40.64!)
        Me.label43.StylePriority.UseFont = False
        Me.label43.StylePriority.UseTextAlignment = False
        Me.label43.Text = ":"
        Me.label43.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbCodQuinhao
        '
        Me.lbCodQuinhao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.CodQuinhao")})
        Me.lbCodQuinhao.Dpi = 254.0!
        Me.lbCodQuinhao.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbCodQuinhao.LocationFloat = New DevExpress.Utils.PointFloat(147.1084!, 0!)
        Me.lbCodQuinhao.Name = "lbCodQuinhao"
        Me.lbCodQuinhao.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbCodQuinhao.SizeF = New System.Drawing.SizeF(564.0913!, 40.64!)
        Me.lbCodQuinhao.StylePriority.UseFont = False
        Me.lbCodQuinhao.StylePriority.UseTextAlignment = False
        Me.lbCodQuinhao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbNomeCliente
        '
        Me.lbNomeCliente.CanGrow = False
        Me.lbNomeCliente.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.NomeCliente")})
        Me.lbNomeCliente.Dpi = 254.0!
        Me.lbNomeCliente.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbNomeCliente.LocationFloat = New DevExpress.Utils.PointFloat(147.1083!, 40.64001!)
        Me.lbNomeCliente.Name = "lbNomeCliente"
        Me.lbNomeCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbNomeCliente.SizeF = New System.Drawing.SizeF(564.0916!, 40.64!)
        Me.lbNomeCliente.StylePriority.UseFont = False
        Me.lbNomeCliente.StylePriority.UseTextAlignment = False
        Me.lbNomeCliente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lbNomeCliente.WordWrap = False
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine1, Me.xrSubPagamento})
        Me.GroupFooter1.Dpi = 254.0!
        Me.GroupFooter1.HeightF = 48.21304!
        Me.GroupFooter1.Name = "GroupFooter1"
        '
        'XrLine1
        '
        Me.XrLine1.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLine1.Dpi = 254.0!
        Me.XrLine1.LineStyle = System.Drawing.Drawing2D.DashStyle.Dash
        Me.XrLine1.LineWidth = 3
        Me.XrLine1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLine1.Name = "XrLine1"
        Me.XrLine1.SizeF = New System.Drawing.SizeF(711.2!, 5.080002!)
        Me.XrLine1.StylePriority.UseBorderDashStyle = False
        '
        'xrSubPagamento
        '
        Me.xrSubPagamento.Dpi = 254.0!
        Me.xrSubPagamento.LocationFloat = New DevExpress.Utils.PointFloat(0!, 10.0!)
        Me.xrSubPagamento.Name = "xrSubPagamento"
        Me.xrSubPagamento.SizeF = New System.Drawing.SizeF(711.2!, 33.93282!)
        '
        'XrLine2
        '
        Me.XrLine2.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLine2.Dpi = 254.0!
        Me.XrLine2.LineStyle = System.Drawing.Drawing2D.DashStyle.Dash
        Me.XrLine2.LineWidth = 3
        Me.XrLine2.LocationFloat = New DevExpress.Utils.PointFloat(0!, 87.97997!)
        Me.XrLine2.Name = "XrLine2"
        Me.XrLine2.SizeF = New System.Drawing.SizeF(711.2!, 5.080002!)
        Me.XrLine2.StylePriority.UseBorderDashStyle = False
        '
        'line4
        '
        Me.line4.Dpi = 254.0!
        Me.line4.LineStyle = System.Drawing.Drawing2D.DashStyle.Dash
        Me.line4.LineWidth = 3
        Me.line4.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.line4.Name = "line4"
        Me.line4.SizeF = New System.Drawing.SizeF(711.2!, 5.080002!)
        '
        'xrRelatorioSecretariaCaixaRecibo
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.PageHeader, Me.topMargem, Me.Detail, Me.PageFooter, Me.bottMargem, Me.GroupHeader1, Me.GroupFooter1})
        Me.Dpi = 254.0!
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margins = New System.Drawing.Printing.Margins(31, 34, 22, 16)
        Me.PageHeight = 900
        Me.PageWidth = 781
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.pCodNomeUsuario, Me.pCodNomeEmpresa, Me.pVersao, Me.pNomeConsulta, Me.pNomeRelatorio, Me.pDataHoraEmissao, Me.ParametroConsultas})
        Me.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter
        Me.RollPaper = True
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.ShowPreviewMarginLines = False
        Me.ShowPrintMarginsWarning = False
        Me.ShowPrintStatusDialog = False
        Me.SnapGridSize = 10.58333!
        Me.Version = "16.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents pNomeRelatorio As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pNomeConsulta As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pCodNomeEmpresa As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pCodNomeUsuario As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents pVersao As DevExpress.XtraReports.Parameters.Parameter
    Public WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Public WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Public WithEvents bottMargem As DevExpress.XtraReports.UI.BottomMarginBand
    Public WithEvents topMargem As DevExpress.XtraReports.UI.TopMarginBand
    Public WithEvents PageHeader As DevExpress.XtraReports.UI.PageHeaderBand
    Public WithEvents imgLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents pDataHoraEmissao As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents ParametroConsultas As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents label33 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbRecibo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbControleMCB As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents line1 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents label34 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbData As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label36 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbUsuario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbHora As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label39 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label12 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label13 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txDataVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents label46 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDataVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label48 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents line3 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents label40 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label41 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label42 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label43 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCodQuinhao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNomeCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter1 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents label31 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label30 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label32 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrSubPagamento As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents XrLine1 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine2 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents line4 As DevExpress.XtraReports.UI.XRLine
End Class
