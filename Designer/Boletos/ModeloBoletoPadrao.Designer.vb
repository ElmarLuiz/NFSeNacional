<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class ModeloBoletoPadrao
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ModeloBoletoPadrao))
        Dim Interleaved2of5Generator1 As DevExpress.XtraPrinting.BarCode.Interleaved2of5Generator = New DevExpress.XtraPrinting.BarCode.Interleaved2of5Generator()
        Me.dInfoBoleto = New DevExpress.XtraReports.UI.DetailBand()
        Me.txtValorServicos = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtDescricaoServico = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.lbSacado = New DevExpress.XtraReports.UI.XRLabel()
        Me.txNomeCliente1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMsgConfirmacao = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine1 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLabel6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txNumero1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel8 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtNotaFiscal1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel10 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtDataVencimento1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel12 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtValorDocumento1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtNomeEmpresa1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.ghComprovanteRecebimento = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.txtNomeEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.ghInfoEmpresa = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.imgLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.txtEnderecoEmpresa = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbRecibodoSacadoEsquerda = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine2 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLabel13 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel15 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel16 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtNomeCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtNumero = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel19 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtDataVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtInstrucoes = New DevExpress.XtraReports.UI.XRLabel()
        Me.ghInfoBoleto = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.lblServicos = New DevExpress.XtraReports.UI.XRLabel()
        Me.ghServicos = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.gfBoleto = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.lblMsgFichaCompensacao = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblMsgAutenticacao = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblCodigodeBarra = New DevExpress.XtraReports.UI.XRBarCode()
        Me.XrLabel76 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtCNPJ_Inscricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine22 = New DevExpress.XtraReports.UI.XRLine()
        Me.lblSacadorAvalista = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtCliente = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel72 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel71 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine21 = New DevExpress.XtraReports.UI.XRLine()
        Me.lbMensagemEmissao = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtAPInstrucoes = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblObservacao = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine20 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine19 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine18 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine17 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine16 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine15 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine14 = New DevExpress.XtraReports.UI.XRLine()
        Me.txtValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtQuantidade = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtEspecieMoeda = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtUsoBanco = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel63 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel62 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel61 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtCarteira = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel59 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel58 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine13 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine12 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine10 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine11 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine9 = New DevExpress.XtraReports.UI.XRLine()
        Me.txtDataUsoBanco = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel56 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtAceite = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel54 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtEspecieDocumento = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel52 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtNumeroDocumento = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel50 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtDataEmissao = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel48 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine8 = New DevExpress.XtraReports.UI.XRLine()
        Me.txtNomeCedente = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel46 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine7 = New DevExpress.XtraReports.UI.XRLine()
        Me.txtAPDataVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtAPLocalPagamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel42 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblLinhaDigital = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine6 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine5 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine4 = New DevExpress.XtraReports.UI.XRLine()
        Me.txtCodBanco = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblNomeBanco = New DevExpress.XtraReports.UI.XRLabel()
        Me.imgLogo2 = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.XrLine3 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLabel38 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel37 = New DevExpress.XtraReports.UI.XRLabel()
        Me.Field2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtCodigoCedente = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel34 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtEspecieDOC = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel32 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtValorDocumento = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel30 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel29 = New DevExpress.XtraReports.UI.XRLabel()
        Me.Field3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel27 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtNossoNumero = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel25 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine23 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine24 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLine25 = New DevExpress.XtraReports.UI.XRLine()
        Me.lbAgenciaCedente2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtAPCodigoCedente = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbNossoNumero = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtAPNossoNumero = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValorDocumento = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtAPValorDocumento = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDesconto = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtAPValorDesconto = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine26 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLabel87 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbOutrasDeducoes = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine27 = New DevExpress.XtraReports.UI.XRLine()
        Me.lbMoraMulta = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel90 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine28 = New DevExpress.XtraReports.UI.XRLine()
        Me.lbOutrosAcrescimos = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtOutrosAcrescimos = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine29 = New DevExpress.XtraReports.UI.XRLine()
        Me.lbValorCobrado = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel94 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel9 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel11 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel14 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel17 = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'dInfoBoleto
        '
        Me.dInfoBoleto.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.txtValorServicos, Me.txtDescricaoServico})
        Me.dInfoBoleto.HeightF = 13.25!
        Me.dInfoBoleto.Name = "dInfoBoleto"
        Me.dInfoBoleto.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.dInfoBoleto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'txtValorServicos
        '
        Me.txtValorServicos.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtValorServicos.LocationFloat = New DevExpress.Utils.PointFloat(261.1667!, 0.0!)
        Me.txtValorServicos.Multiline = True
        Me.txtValorServicos.Name = "txtValorServicos"
        Me.txtValorServicos.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtValorServicos.SizeF = New System.Drawing.SizeF(152.0833!, 13.25!)
        Me.txtValorServicos.StylePriority.UseFont = False
        Me.txtValorServicos.Text = "ValorServico"
        '
        'txtDescricaoServico
        '
        Me.txtDescricaoServico.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescricaoServico.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.txtDescricaoServico.Multiline = True
        Me.txtDescricaoServico.Name = "txtDescricaoServico"
        Me.txtDescricaoServico.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtDescricaoServico.SizeF = New System.Drawing.SizeF(247.625!, 13.25!)
        Me.txtDescricaoServico.StylePriority.UseFont = False
        Me.txtDescricaoServico.Text = "DescricaoServico"
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 20.0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.HeightF = 17.0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbSacado
        '
        Me.lbSacado.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbSacado.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 6.25!)
        Me.lbSacado.Multiline = True
        Me.lbSacado.Name = "lbSacado"
        Me.lbSacado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbSacado.SizeF = New System.Drawing.SizeF(47.625!, 13.25!)
        Me.lbSacado.StylePriority.UseFont = False
        Me.lbSacado.Text = "Sacado"
        '
        'txNomeCliente1
        '
        Me.txNomeCliente1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txNomeCliente1.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 20.49999!)
        Me.txNomeCliente1.Multiline = True
        Me.txNomeCliente1.Name = "txNomeCliente1"
        Me.txNomeCliente1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txNomeCliente1.SizeF = New System.Drawing.SizeF(399.7083!, 15.25!)
        Me.txNomeCliente1.StylePriority.UseFont = False
        Me.txNomeCliente1.Text = "NomeCliente"
        '
        'lblMsgConfirmacao
        '
        Me.lblMsgConfirmacao.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsgConfirmacao.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 45.83333!)
        Me.lblMsgConfirmacao.Multiline = True
        Me.lblMsgConfirmacao.Name = "lblMsgConfirmacao"
        Me.lblMsgConfirmacao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMsgConfirmacao.SizeF = New System.Drawing.SizeF(399.7083!, 16.25!)
        Me.lblMsgConfirmacao.StylePriority.UseFont = False
        Me.lblMsgConfirmacao.Text = "Confirmo o recebimento do Boleto"
        '
        'XrLabel2
        '
        Me.XrLabel2.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 81.25!)
        Me.XrLabel2.Multiline = True
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(413.25!, 13.25001!)
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.Text = "_______________________________________________________________"
        '
        'XrLabel3
        '
        Me.XrLabel3.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 94.5!)
        Me.XrLabel3.Multiline = True
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(399.7083!, 16.25!)
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        Me.XrLabel3.Text = "(Assinatura)"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel3.WordWrap = False
        '
        'XrLabel4
        '
        Me.XrLabel4.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 118.75!)
        Me.XrLabel4.Multiline = True
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(399.7083!, 17.25001!)
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.StylePriority.UseTextAlignment = False
        Me.XrLabel4.Text = "Data: ______/_______/____________"
        Me.XrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel5
        '
        Me.XrLabel5.Font = New System.Drawing.Font("Arial", 6.0!)
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 159.375!)
        Me.XrLabel5.Multiline = True
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(75.75!, 10.25!)
        Me.XrLabel5.StylePriority.UseFont = False
        Me.XrLabel5.Text = "Corte aqui"
        '
        'XrLine1
        '
        Me.XrLine1.LineStyle = System.Drawing.Drawing2D.DashStyle.Dot
        Me.XrLine1.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 169.625!)
        Me.XrLine1.Name = "XrLine1"
        Me.XrLine1.SizeF = New System.Drawing.SizeF(810.0!, 12.0!)
        '
        'XrLabel6
        '
        Me.XrLabel6.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel6.LocationFloat = New DevExpress.Utils.PointFloat(697.7917!, 6.25!)
        Me.XrLabel6.Multiline = True
        Me.XrLabel6.Name = "XrLabel6"
        Me.XrLabel6.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel6.SizeF = New System.Drawing.SizeF(112.2083!, 13.25!)
        Me.XrLabel6.StylePriority.UseFont = False
        Me.XrLabel6.StylePriority.UseTextAlignment = False
        Me.XrLabel6.Text = "Nº Documento:"
        Me.XrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txNumero1
        '
        Me.txNumero1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txNumero1.LocationFloat = New DevExpress.Utils.PointFloat(697.7916!, 22.32143!)
        Me.txNumero1.Multiline = True
        Me.txNumero1.Name = "txNumero1"
        Me.txNumero1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txNumero1.SizeF = New System.Drawing.SizeF(112.2083!, 13.42858!)
        Me.txNumero1.StylePriority.UseFont = False
        Me.txNumero1.StylePriority.UseTextAlignment = False
        Me.txNumero1.Text = "Numero"
        Me.txNumero1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel8
        '
        Me.XrLabel8.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel8.LocationFloat = New DevExpress.Utils.PointFloat(697.7916!, 38.39286!)
        Me.XrLabel8.Multiline = True
        Me.XrLabel8.Name = "XrLabel8"
        Me.XrLabel8.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel8.SizeF = New System.Drawing.SizeF(112.2083!, 13.25!)
        Me.XrLabel8.StylePriority.UseFont = False
        Me.XrLabel8.StylePriority.UseTextAlignment = False
        Me.XrLabel8.Text = "N/Fiscal:"
        Me.XrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtNotaFiscal1
        '
        Me.txtNotaFiscal1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNotaFiscal1.LocationFloat = New DevExpress.Utils.PointFloat(697.7916!, 54.46428!)
        Me.txtNotaFiscal1.Multiline = True
        Me.txtNotaFiscal1.Name = "txtNotaFiscal1"
        Me.txtNotaFiscal1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNotaFiscal1.SizeF = New System.Drawing.SizeF(112.2083!, 13.25!)
        Me.txtNotaFiscal1.StylePriority.UseFont = False
        Me.txtNotaFiscal1.StylePriority.UseTextAlignment = False
        Me.txtNotaFiscal1.Text = "Numero"
        Me.txtNotaFiscal1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel10
        '
        Me.XrLabel10.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel10.LocationFloat = New DevExpress.Utils.PointFloat(697.7916!, 70.53572!)
        Me.XrLabel10.Multiline = True
        Me.XrLabel10.Name = "XrLabel10"
        Me.XrLabel10.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel10.SizeF = New System.Drawing.SizeF(112.2083!, 13.25002!)
        Me.XrLabel10.StylePriority.UseFont = False
        Me.XrLabel10.StylePriority.UseTextAlignment = False
        Me.XrLabel10.Text = "Vencimento:"
        Me.XrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtDataVencimento1
        '
        Me.txtDataVencimento1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDataVencimento1.LocationFloat = New DevExpress.Utils.PointFloat(697.7916!, 86.60714!)
        Me.txtDataVencimento1.Multiline = True
        Me.txtDataVencimento1.Name = "txtDataVencimento1"
        Me.txtDataVencimento1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtDataVencimento1.SizeF = New System.Drawing.SizeF(112.2082!, 13.25!)
        Me.txtDataVencimento1.StylePriority.UseFont = False
        Me.txtDataVencimento1.StylePriority.UseTextAlignment = False
        Me.txtDataVencimento1.Text = "Vencimento"
        Me.txtDataVencimento1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel12
        '
        Me.XrLabel12.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel12.LocationFloat = New DevExpress.Utils.PointFloat(697.7917!, 102.6786!)
        Me.XrLabel12.Multiline = True
        Me.XrLabel12.Name = "XrLabel12"
        Me.XrLabel12.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel12.SizeF = New System.Drawing.SizeF(112.2083!, 13.25001!)
        Me.XrLabel12.StylePriority.UseFont = False
        Me.XrLabel12.StylePriority.UseTextAlignment = False
        Me.XrLabel12.Text = "Valor:"
        Me.XrLabel12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtValorDocumento1
        '
        Me.txtValorDocumento1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtValorDocumento1.LocationFloat = New DevExpress.Utils.PointFloat(697.7917!, 118.75!)
        Me.txtValorDocumento1.Multiline = True
        Me.txtValorDocumento1.Name = "txtValorDocumento1"
        Me.txtValorDocumento1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtValorDocumento1.SizeF = New System.Drawing.SizeF(112.2081!, 13.25!)
        Me.txtValorDocumento1.StylePriority.UseFont = False
        Me.txtValorDocumento1.StylePriority.UseTextAlignment = False
        Me.txtValorDocumento1.Text = "ValorDocumento"
        Me.txtValorDocumento1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtNomeEmpresa1
        '
        Me.txtNomeEmpresa1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNomeEmpresa1.LocationFloat = New DevExpress.Utils.PointFloat(158.0001!, 145.8333!)
        Me.txtNomeEmpresa1.Multiline = True
        Me.txtNomeEmpresa1.Name = "txtNomeEmpresa1"
        Me.txtNomeEmpresa1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNomeEmpresa1.SizeF = New System.Drawing.SizeF(651.9999!, 13.25!)
        Me.txtNomeEmpresa1.StylePriority.UseFont = False
        Me.txtNomeEmpresa1.StylePriority.UseTextAlignment = False
        Me.txtNomeEmpresa1.Text = "NomeEmpresa"
        Me.txtNomeEmpresa1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'ghComprovanteRecebimento
        '
        Me.ghComprovanteRecebimento.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.txNomeCliente1, Me.lbSacado, Me.lblMsgConfirmacao, Me.XrLabel2, Me.XrLabel3, Me.XrLabel4, Me.XrLabel5, Me.XrLine1, Me.XrLabel6, Me.txNumero1, Me.XrLabel8, Me.txtNotaFiscal1, Me.XrLabel10, Me.txtDataVencimento1, Me.XrLabel12, Me.txtValorDocumento1, Me.txtNomeEmpresa1})
        Me.ghComprovanteRecebimento.HeightF = 181.625!
        Me.ghComprovanteRecebimento.Level = 3
        Me.ghComprovanteRecebimento.Name = "ghComprovanteRecebimento"
        '
        'txtNomeEmpresa
        '
        Me.txtNomeEmpresa.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNomeEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.txtNomeEmpresa.Multiline = True
        Me.txtNomeEmpresa.Name = "txtNomeEmpresa"
        Me.txtNomeEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNomeEmpresa.SizeF = New System.Drawing.SizeF(576.7916!, 15.25!)
        Me.txtNomeEmpresa.StylePriority.UseFont = False
        Me.txtNomeEmpresa.Text = "NomeEmpresa"
        '
        'ghInfoEmpresa
        '
        Me.ghInfoEmpresa.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.imgLogo, Me.txtEnderecoEmpresa, Me.txtNomeEmpresa})
        Me.ghInfoEmpresa.Level = 2
        Me.ghInfoEmpresa.Name = "ghInfoEmpresa"
        '
        'imgLogo
        '
        Me.imgLogo.Image = CType(resources.GetObject("imgLogo.Image"), System.Drawing.Image)
        Me.imgLogo.LocationFloat = New DevExpress.Utils.PointFloat(633.3751!, 0.0!)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.SizeF = New System.Drawing.SizeF(175.625!, 100.0!)
        Me.imgLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'txtEnderecoEmpresa
        '
        Me.txtEnderecoEmpresa.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEnderecoEmpresa.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 15.25002!)
        Me.txtEnderecoEmpresa.Multiline = True
        Me.txtEnderecoEmpresa.Name = "txtEnderecoEmpresa"
        Me.txtEnderecoEmpresa.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtEnderecoEmpresa.SizeF = New System.Drawing.SizeF(576.7916!, 84.74998!)
        Me.txtEnderecoEmpresa.StylePriority.UseFont = False
        Me.txtEnderecoEmpresa.Text = "EnderecoEmpresa"
        '
        'lbRecibodoSacadoEsquerda
        '
        Me.lbRecibodoSacadoEsquerda.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbRecibodoSacadoEsquerda.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.lbRecibodoSacadoEsquerda.Multiline = True
        Me.lbRecibodoSacadoEsquerda.Name = "lbRecibodoSacadoEsquerda"
        Me.lbRecibodoSacadoEsquerda.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbRecibodoSacadoEsquerda.SizeF = New System.Drawing.SizeF(218.4583!, 18.70834!)
        Me.lbRecibodoSacadoEsquerda.StylePriority.UseFont = False
        Me.lbRecibodoSacadoEsquerda.StylePriority.UseTextAlignment = False
        Me.lbRecibodoSacadoEsquerda.Text = "Recibo do Sacado"
        Me.lbRecibodoSacadoEsquerda.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLine2
        '
        Me.XrLine2.BorderWidth = 1
        Me.XrLine2.LineWidth = 2
        Me.XrLine2.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 18.70836!)
        Me.XrLine2.Name = "XrLine2"
        Me.XrLine2.SizeF = New System.Drawing.SizeF(809.9999!, 7.000002!)
        Me.XrLine2.StylePriority.UseBorderWidth = False
        '
        'XrLabel13
        '
        Me.XrLabel13.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel13.LocationFloat = New DevExpress.Utils.PointFloat(591.5417!, 0.0!)
        Me.XrLabel13.Multiline = True
        Me.XrLabel13.Name = "XrLabel13"
        Me.XrLabel13.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel13.SizeF = New System.Drawing.SizeF(218.4583!, 18.70834!)
        Me.XrLabel13.StylePriority.UseFont = False
        Me.XrLabel13.StylePriority.UseTextAlignment = False
        Me.XrLabel13.Text = "Recibo do Sacado"
        Me.XrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel15
        '
        Me.XrLabel15.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel15.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 25.70839!)
        Me.XrLabel15.Multiline = True
        Me.XrLabel15.Name = "XrLabel15"
        Me.XrLabel15.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel15.SizeF = New System.Drawing.SizeF(47.625!, 13.25!)
        Me.XrLabel15.StylePriority.UseFont = False
        Me.XrLabel15.Text = "Sacado"
        '
        'XrLabel16
        '
        Me.XrLabel16.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel16.LocationFloat = New DevExpress.Utils.PointFloat(363.7084!, 25.70839!)
        Me.XrLabel16.Multiline = True
        Me.XrLabel16.Name = "XrLabel16"
        Me.XrLabel16.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel16.SizeF = New System.Drawing.SizeF(88.25!, 13.25!)
        Me.XrLabel16.StylePriority.UseFont = False
        Me.XrLabel16.Text = "Nº Documento"
        '
        'txtNomeCliente
        '
        Me.txtNomeCliente.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNomeCliente.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 38.95836!)
        Me.txtNomeCliente.Multiline = True
        Me.txtNomeCliente.Name = "txtNomeCliente"
        Me.txtNomeCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNomeCliente.SizeF = New System.Drawing.SizeF(349.7083!, 13.25!)
        Me.txtNomeCliente.StylePriority.UseFont = False
        Me.txtNomeCliente.Text = "NomeCliente"
        '
        'txtNumero
        '
        Me.txtNumero.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNumero.LocationFloat = New DevExpress.Utils.PointFloat(363.7084!, 38.95842!)
        Me.txtNumero.Multiline = True
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNumero.SizeF = New System.Drawing.SizeF(186.0834!, 13.25!)
        Me.txtNumero.StylePriority.UseFont = False
        Me.txtNumero.Text = "Sacado"
        '
        'XrLabel19
        '
        Me.XrLabel19.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel19.LocationFloat = New DevExpress.Utils.PointFloat(721.75!, 25.70839!)
        Me.XrLabel19.Multiline = True
        Me.XrLabel19.Name = "XrLabel19"
        Me.XrLabel19.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel19.SizeF = New System.Drawing.SizeF(88.25!, 13.25!)
        Me.XrLabel19.StylePriority.UseFont = False
        Me.XrLabel19.Text = "Vencimento"
        '
        'txtDataVencimento
        '
        Me.txtDataVencimento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDataVencimento.LocationFloat = New DevExpress.Utils.PointFloat(721.75!, 38.95842!)
        Me.txtDataVencimento.Multiline = True
        Me.txtDataVencimento.Name = "txtDataVencimento"
        Me.txtDataVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtDataVencimento.SizeF = New System.Drawing.SizeF(88.24988!, 13.25!)
        Me.txtDataVencimento.StylePriority.UseFont = False
        Me.txtDataVencimento.StylePriority.UseTextAlignment = False
        Me.txtDataVencimento.Text = "00/00/0000"
        Me.txtDataVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtInstrucoes
        '
        Me.txtInstrucoes.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInstrucoes.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 62.5!)
        Me.txtInstrucoes.Multiline = True
        Me.txtInstrucoes.Name = "txtInstrucoes"
        Me.txtInstrucoes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtInstrucoes.SizeF = New System.Drawing.SizeF(810.0!, 32.50002!)
        Me.txtInstrucoes.StylePriority.UseFont = False
        Me.txtInstrucoes.Text = "Instrucoes"
        '
        'ghInfoBoleto
        '
        Me.ghInfoBoleto.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbRecibodoSacadoEsquerda, Me.XrLine2, Me.XrLabel13, Me.XrLabel15, Me.XrLabel16, Me.txtNomeCliente, Me.txtNumero, Me.XrLabel19, Me.txtDataVencimento, Me.txtInstrucoes})
        Me.ghInfoBoleto.HeightF = 95.00002!
        Me.ghInfoBoleto.Level = 1
        Me.ghInfoBoleto.Name = "ghInfoBoleto"
        '
        'lblServicos
        '
        Me.lblServicos.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblServicos.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.lblServicos.Multiline = True
        Me.lblServicos.Name = "lblServicos"
        Me.lblServicos.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblServicos.SizeF = New System.Drawing.SizeF(109.0833!, 13.25!)
        Me.lblServicos.StylePriority.UseFont = False
        Me.lblServicos.Text = "Serviço(s)"
        '
        'ghServicos
        '
        Me.ghServicos.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblServicos})
        Me.ghServicos.HeightF = 13.25!
        Me.ghServicos.Name = "ghServicos"
        '
        'gfBoleto
        '
        Me.gfBoleto.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel17, Me.XrLabel14, Me.XrLabel11, Me.XrLabel9, Me.XrLabel7, Me.XrLabel1, Me.XrLabel94, Me.lbValorCobrado, Me.XrLine29, Me.txtOutrosAcrescimos, Me.lbOutrosAcrescimos, Me.XrLine28, Me.XrLabel90, Me.lbMoraMulta, Me.XrLine27, Me.lbOutrasDeducoes, Me.XrLabel87, Me.XrLine26, Me.txtAPValorDesconto, Me.lbDesconto, Me.txtAPValorDocumento, Me.lbValorDocumento, Me.txtAPNossoNumero, Me.lbNossoNumero, Me.txtAPCodigoCedente, Me.lbAgenciaCedente2, Me.XrLine25, Me.XrLine24, Me.XrLine23, Me.lblMsgFichaCompensacao, Me.lblMsgAutenticacao, Me.lblCodigodeBarra, Me.XrLabel76, Me.txtCNPJ_Inscricao, Me.XrLine22, Me.lblSacadorAvalista, Me.txtCliente, Me.XrLabel72, Me.XrLabel71, Me.XrLine21, Me.lbMensagemEmissao, Me.txtAPInstrucoes, Me.lblObservacao, Me.XrLine20, Me.XrLine19, Me.XrLine18, Me.XrLine17, Me.XrLine16, Me.XrLine15, Me.XrLine14, Me.txtValor, Me.txtQuantidade, Me.txtEspecieMoeda, Me.txtUsoBanco, Me.XrLabel63, Me.XrLabel62, Me.XrLabel61, Me.txtCarteira, Me.XrLabel59, Me.XrLabel58, Me.XrLine13, Me.XrLine12, Me.XrLine10, Me.XrLine11, Me.XrLine9, Me.txtDataUsoBanco, Me.XrLabel56, Me.txtAceite, Me.XrLabel54, Me.txtEspecieDocumento, Me.XrLabel52, Me.txtNumeroDocumento, Me.XrLabel50, Me.txtDataEmissao, Me.XrLabel48, Me.XrLine8, Me.txtNomeCedente, Me.XrLabel46, Me.XrLine7, Me.txtAPDataVencimento, Me.lbVencimento, Me.txtAPLocalPagamento, Me.XrLabel42, Me.lblLinhaDigital, Me.XrLine6, Me.XrLine5, Me.XrLine4, Me.txtCodBanco, Me.lblNomeBanco, Me.imgLogo2, Me.XrLine3, Me.XrLabel38, Me.XrLabel37, Me.Field2, Me.txtCodigoCedente, Me.XrLabel34, Me.txtEspecieDOC, Me.XrLabel32, Me.txtValorDocumento, Me.XrLabel30, Me.XrLabel29, Me.Field3, Me.XrLabel27, Me.txtNossoNumero, Me.XrLabel25})
        Me.gfBoleto.HeightF = 589.0001!
        Me.gfBoleto.Name = "gfBoleto"
        '
        'lblMsgFichaCompensacao
        '
        Me.lblMsgFichaCompensacao.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsgFichaCompensacao.LocationFloat = New DevExpress.Utils.PointFloat(648.9583!, 533.4167!)
        Me.lblMsgFichaCompensacao.Multiline = True
        Me.lblMsgFichaCompensacao.Name = "lblMsgFichaCompensacao"
        Me.lblMsgFichaCompensacao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMsgFichaCompensacao.SizeF = New System.Drawing.SizeF(151.0417!, 15.54163!)
        Me.lblMsgFichaCompensacao.StylePriority.UseFont = False
        Me.lblMsgFichaCompensacao.Text = "Ficha de Compensasão"
        '
        'lblMsgAutenticacao
        '
        Me.lblMsgAutenticacao.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsgAutenticacao.LocationFloat = New DevExpress.Utils.PointFloat(537.4583!, 536.4167!)
        Me.lblMsgAutenticacao.Multiline = True
        Me.lblMsgAutenticacao.Name = "lblMsgAutenticacao"
        Me.lblMsgAutenticacao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblMsgAutenticacao.SizeF = New System.Drawing.SizeF(109.4999!, 10.41669!)
        Me.lblMsgAutenticacao.StylePriority.UseFont = False
        Me.lblMsgAutenticacao.Text = "Autenticação Mecanica - "
        '
        'lblCodigodeBarra
        '
        Me.lblCodigodeBarra.Alignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lblCodigodeBarra.AutoModule = True
        Me.lblCodigodeBarra.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lblCodigodeBarra.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodigodeBarra.LocationFloat = New DevExpress.Utils.PointFloat(2.750031!, 526.0834!)
        Me.lblCodigodeBarra.Name = "lblCodigodeBarra"
        Me.lblCodigodeBarra.Padding = New DevExpress.XtraPrinting.PaddingInfo(10, 10, 0, 0, 100.0!)
        Me.lblCodigodeBarra.ShowText = False
        Me.lblCodigodeBarra.SizeF = New System.Drawing.SizeF(484.4583!, 62.91669!)
        Me.lblCodigodeBarra.StylePriority.UseFont = False
        Interleaved2of5Generator1.WideNarrowRatio = 3.0!
        Me.lblCodigodeBarra.Symbology = Interleaved2of5Generator1
        Me.lblCodigodeBarra.Text = "104910070226900000006000000000343264500000001000"
        Me.lblCodigodeBarra.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel76
        '
        Me.XrLabel76.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel76.LocationFloat = New DevExpress.Utils.PointFloat(623.9583!, 510.6667!)
        Me.XrLabel76.Multiline = True
        Me.XrLabel76.Name = "XrLabel76"
        Me.XrLabel76.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel76.SizeF = New System.Drawing.SizeF(176.0417!, 10.25003!)
        Me.XrLabel76.StylePriority.UseFont = False
        Me.XrLabel76.StylePriority.UseTextAlignment = False
        Me.XrLabel76.Text = "Código de Baixa"
        Me.XrLabel76.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'txtCNPJ_Inscricao
        '
        Me.txtCNPJ_Inscricao.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCNPJ_Inscricao.LocationFloat = New DevExpress.Utils.PointFloat(623.9583!, 467.1249!)
        Me.txtCNPJ_Inscricao.Multiline = True
        Me.txtCNPJ_Inscricao.Name = "txtCNPJ_Inscricao"
        Me.txtCNPJ_Inscricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtCNPJ_Inscricao.SizeF = New System.Drawing.SizeF(176.0417!, 40.33334!)
        Me.txtCNPJ_Inscricao.StylePriority.UseFont = False
        Me.txtCNPJ_Inscricao.Text = "CNPJ_Inscricao"
        '
        'XrLine22
        '
        Me.XrLine22.LineWidth = 2
        Me.XrLine22.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 522.0834!)
        Me.XrLine22.Name = "XrLine22"
        Me.XrLine22.SizeF = New System.Drawing.SizeF(809.9997!, 2.0!)
        '
        'lblSacadorAvalista
        '
        Me.lblSacadorAvalista.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSacadorAvalista.LocationFloat = New DevExpress.Utils.PointFloat(120.375!, 507.8333!)
        Me.lblSacadorAvalista.Multiline = True
        Me.lblSacadorAvalista.Name = "lblSacadorAvalista"
        Me.lblSacadorAvalista.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblSacadorAvalista.SizeF = New System.Drawing.SizeF(492.2083!, 13.25003!)
        Me.lblSacadorAvalista.StylePriority.UseFont = False
        Me.lblSacadorAvalista.Text = "Sacador/Avalista"
        '
        'txtCliente
        '
        Me.txtCliente.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCliente.LocationFloat = New DevExpress.Utils.PointFloat(120.375!, 467.1249!)
        Me.txtCliente.Multiline = True
        Me.txtCliente.Name = "txtCliente"
        Me.txtCliente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtCliente.SizeF = New System.Drawing.SizeF(492.2084!, 40.33334!)
        Me.txtCliente.StylePriority.UseFont = False
        Me.txtCliente.Text = "Cliente"
        '
        'XrLabel72
        '
        Me.XrLabel72.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel72.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 510.6667!)
        Me.XrLabel72.Multiline = True
        Me.XrLabel72.Name = "XrLabel72"
        Me.XrLabel72.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel72.SizeF = New System.Drawing.SizeF(100.1667!, 10.41672!)
        Me.XrLabel72.StylePriority.UseFont = False
        Me.XrLabel72.Text = "Sacado / Avalista"
        '
        'XrLabel71
        '
        Me.XrLabel71.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel71.LocationFloat = New DevExpress.Utils.PointFloat(0.00006357829!, 467.1249!)
        Me.XrLabel71.Multiline = True
        Me.XrLabel71.Name = "XrLabel71"
        Me.XrLabel71.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel71.SizeF = New System.Drawing.SizeF(75.74995!, 10.41669!)
        Me.XrLabel71.StylePriority.UseFont = False
        Me.XrLabel71.Text = "Sacado"
        '
        'XrLine21
        '
        Me.XrLine21.LineWidth = 2
        Me.XrLine21.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 464.1249!)
        Me.XrLine21.Name = "XrLine21"
        Me.XrLine21.SizeF = New System.Drawing.SizeF(809.9997!, 2.0!)
        '
        'lbMensagemEmissao
        '
        Me.lbMensagemEmissao.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbMensagemEmissao.LocationFloat = New DevExpress.Utils.PointFloat(0.00003178914!, 438.4165!)
        Me.lbMensagemEmissao.Multiline = True
        Me.lbMensagemEmissao.Name = "lbMensagemEmissao"
        Me.lbMensagemEmissao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbMensagemEmissao.SizeF = New System.Drawing.SizeF(636.6668!, 24.70834!)
        Me.lbMensagemEmissao.StylePriority.UseFont = False
        Me.lbMensagemEmissao.Text = "EMITIDO PELA COOPERATIVA CONTRATANTE SEM RESPONSABILIDADE DO BANCOOB"
        '
        'txtAPInstrucoes
        '
        Me.txtAPInstrucoes.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAPInstrucoes.LocationFloat = New DevExpress.Utils.PointFloat(0.00003178914!, 315.9998!)
        Me.txtAPInstrucoes.Multiline = True
        Me.txtAPInstrucoes.Name = "txtAPInstrucoes"
        Me.txtAPInstrucoes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtAPInstrucoes.SizeF = New System.Drawing.SizeF(636.6668!, 117.4167!)
        Me.txtAPInstrucoes.StylePriority.UseFont = False
        Me.txtAPInstrucoes.Text = "Apos Vencimento Cobrar Juros Mora/Dia de" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "R$                           255.32    " & _
            "           ao dia." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Valores expressos em Real (R$)." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Protestar 3 (três) dias apó" & _
            "s o vencimento."
        '
        'lblObservacao
        '
        Me.lblObservacao.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblObservacao.LocationFloat = New DevExpress.Utils.PointFloat(0.00003178914!, 302.5832!)
        Me.lblObservacao.Multiline = True
        Me.lblObservacao.Name = "lblObservacao"
        Me.lblObservacao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblObservacao.SizeF = New System.Drawing.SizeF(636.6668!, 13.41666!)
        Me.lblObservacao.StylePriority.UseFont = False
        Me.lblObservacao.Text = "Instruções           - Texto de Responsabilidade do Cedente -"
        '
        'XrLine20
        '
        Me.XrLine20.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine20.LineWidth = 2
        Me.XrLine20.LocationFloat = New DevExpress.Utils.PointFloat(642.9583!, 270.75!)
        Me.XrLine20.Name = "XrLine20"
        Me.XrLine20.SizeF = New System.Drawing.SizeF(2.0!, 25.83331!)
        '
        'XrLine19
        '
        Me.XrLine19.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine19.LineWidth = 2
        Me.XrLine19.LocationFloat = New DevExpress.Utils.PointFloat(642.9583!, 240.5832!)
        Me.XrLine19.Name = "XrLine19"
        Me.XrLine19.SizeF = New System.Drawing.SizeF(2.0!, 24.8333!)
        '
        'XrLine18
        '
        Me.XrLine18.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine18.LineWidth = 2
        Me.XrLine18.LocationFloat = New DevExpress.Utils.PointFloat(525.4583!, 270.75!)
        Me.XrLine18.Name = "XrLine18"
        Me.XrLine18.SizeF = New System.Drawing.SizeF(2.0!, 25.83331!)
        '
        'XrLine17
        '
        Me.XrLine17.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine17.LineWidth = 2
        Me.XrLine17.LocationFloat = New DevExpress.Utils.PointFloat(428.125!, 270.75!)
        Me.XrLine17.Name = "XrLine17"
        Me.XrLine17.SizeF = New System.Drawing.SizeF(2.0!, 25.83331!)
        '
        'XrLine16
        '
        Me.XrLine16.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine16.LineWidth = 2
        Me.XrLine16.LocationFloat = New DevExpress.Utils.PointFloat(298.0833!, 270.7499!)
        Me.XrLine16.Name = "XrLine16"
        Me.XrLine16.SizeF = New System.Drawing.SizeF(2.0!, 25.83331!)
        '
        'XrLine15
        '
        Me.XrLine15.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine15.LineWidth = 2
        Me.XrLine15.LocationFloat = New DevExpress.Utils.PointFloat(158.0001!, 270.7499!)
        Me.XrLine15.Name = "XrLine15"
        Me.XrLine15.SizeF = New System.Drawing.SizeF(2.0!, 25.83331!)
        '
        'XrLine14
        '
        Me.XrLine14.LineWidth = 2
        Me.XrLine14.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 296.5832!)
        Me.XrLine14.Name = "XrLine14"
        Me.XrLine14.SizeF = New System.Drawing.SizeF(809.9997!, 2.0!)
        '
        'txtValor
        '
        Me.txtValor.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtValor.LocationFloat = New DevExpress.Utils.PointFloat(536.4583!, 282.3332!)
        Me.txtValor.Multiline = True
        Me.txtValor.Name = "txtValor"
        Me.txtValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtValor.SizeF = New System.Drawing.SizeF(100.2086!, 13.25!)
        Me.txtValor.StylePriority.UseFont = False
        Me.txtValor.StylePriority.UseTextAlignment = False
        Me.txtValor.Text = "Valor"
        Me.txtValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtQuantidade
        '
        Me.txtQuantidade.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQuantidade.LocationFloat = New DevExpress.Utils.PointFloat(440.7083!, 282.3333!)
        Me.txtQuantidade.Multiline = True
        Me.txtQuantidade.Name = "txtQuantidade"
        Me.txtQuantidade.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtQuantidade.SizeF = New System.Drawing.SizeF(76.12497!, 13.25!)
        Me.txtQuantidade.StylePriority.UseFont = False
        Me.txtQuantidade.StylePriority.UseTextAlignment = False
        Me.txtQuantidade.Text = "Quantidade"
        Me.txtQuantidade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtEspecieMoeda
        '
        Me.txtEspecieMoeda.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEspecieMoeda.LocationFloat = New DevExpress.Utils.PointFloat(309.0!, 282.3333!)
        Me.txtEspecieMoeda.Multiline = True
        Me.txtEspecieMoeda.Name = "txtEspecieMoeda"
        Me.txtEspecieMoeda.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtEspecieMoeda.SizeF = New System.Drawing.SizeF(108.1667!, 13.25!)
        Me.txtEspecieMoeda.StylePriority.UseFont = False
        Me.txtEspecieMoeda.StylePriority.UseTextAlignment = False
        Me.txtEspecieMoeda.Text = "9 - R$"
        Me.txtEspecieMoeda.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtUsoBanco
        '
        Me.txtUsoBanco.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsoBanco.LocationFloat = New DevExpress.Utils.PointFloat(0.00003178914!, 282.3333!)
        Me.txtUsoBanco.Multiline = True
        Me.txtUsoBanco.Name = "txtUsoBanco"
        Me.txtUsoBanco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtUsoBanco.SizeF = New System.Drawing.SizeF(142.875!, 13.25!)
        Me.txtUsoBanco.StylePriority.UseFont = False
        Me.txtUsoBanco.Text = "UsoBanco"
        '
        'XrLabel63
        '
        Me.XrLabel63.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel63.LocationFloat = New DevExpress.Utils.PointFloat(536.4586!, 268.0832!)
        Me.XrLabel63.Multiline = True
        Me.XrLabel63.Name = "XrLabel63"
        Me.XrLabel63.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel63.SizeF = New System.Drawing.SizeF(76.12476!, 13.25!)
        Me.XrLabel63.StylePriority.UseFont = False
        Me.XrLabel63.Text = "Valor"
        '
        'XrLabel62
        '
        Me.XrLabel62.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel62.LocationFloat = New DevExpress.Utils.PointFloat(440.7086!, 269.0833!)
        Me.XrLabel62.Multiline = True
        Me.XrLabel62.Name = "XrLabel62"
        Me.XrLabel62.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel62.SizeF = New System.Drawing.SizeF(76.12476!, 13.25!)
        Me.XrLabel62.StylePriority.UseFont = False
        Me.XrLabel62.Text = "Quantidade"
        '
        'XrLabel61
        '
        Me.XrLabel61.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel61.LocationFloat = New DevExpress.Utils.PointFloat(308.0833!, 269.0833!)
        Me.XrLabel61.Multiline = True
        Me.XrLabel61.Name = "XrLabel61"
        Me.XrLabel61.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel61.SizeF = New System.Drawing.SizeF(109.0833!, 13.25!)
        Me.XrLabel61.StylePriority.UseFont = False
        Me.XrLabel61.Text = "Espécie"
        '
        'txtCarteira
        '
        Me.txtCarteira.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCarteira.LocationFloat = New DevExpress.Utils.PointFloat(201.0417!, 282.3332!)
        Me.txtCarteira.Multiline = True
        Me.txtCarteira.Name = "txtCarteira"
        Me.txtCarteira.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtCarteira.SizeF = New System.Drawing.SizeF(90.70836!, 13.25!)
        Me.txtCarteira.StylePriority.UseFont = False
        Me.txtCarteira.StylePriority.UseTextAlignment = False
        Me.txtCarteira.Text = "CNR"
        Me.txtCarteira.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel59
        '
        Me.XrLabel59.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel59.LocationFloat = New DevExpress.Utils.PointFloat(168.75!, 269.0832!)
        Me.XrLabel59.Multiline = True
        Me.XrLabel59.Name = "XrLabel59"
        Me.XrLabel59.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel59.SizeF = New System.Drawing.SizeF(109.0833!, 13.25!)
        Me.XrLabel59.StylePriority.UseFont = False
        Me.XrLabel59.Text = "Carteira"
        '
        'XrLabel58
        '
        Me.XrLabel58.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel58.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 269.0833!)
        Me.XrLabel58.Multiline = True
        Me.XrLabel58.Name = "XrLabel58"
        Me.XrLabel58.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel58.SizeF = New System.Drawing.SizeF(109.0833!, 13.25!)
        Me.XrLabel58.StylePriority.UseFont = False
        Me.XrLabel58.Text = "Uso do Banco"
        '
        'XrLine13
        '
        Me.XrLine13.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine13.LineWidth = 2
        Me.XrLine13.LocationFloat = New DevExpress.Utils.PointFloat(525.4583!, 240.5832!)
        Me.XrLine13.Name = "XrLine13"
        Me.XrLine13.SizeF = New System.Drawing.SizeF(2.0!, 24.8333!)
        '
        'XrLine12
        '
        Me.XrLine12.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine12.LineWidth = 2
        Me.XrLine12.LocationFloat = New DevExpress.Utils.PointFloat(428.125!, 240.5832!)
        Me.XrLine12.Name = "XrLine12"
        Me.XrLine12.SizeF = New System.Drawing.SizeF(2.0!, 24.8333!)
        '
        'XrLine10
        '
        Me.XrLine10.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine10.LineWidth = 2
        Me.XrLine10.LocationFloat = New DevExpress.Utils.PointFloat(298.0833!, 240.25!)
        Me.XrLine10.Name = "XrLine10"
        Me.XrLine10.SizeF = New System.Drawing.SizeF(2.0!, 24.8333!)
        '
        'XrLine11
        '
        Me.XrLine11.LineWidth = 2
        Me.XrLine11.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 266.0832!)
        Me.XrLine11.Name = "XrLine11"
        Me.XrLine11.SizeF = New System.Drawing.SizeF(809.9997!, 2.0!)
        '
        'XrLine9
        '
        Me.XrLine9.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine9.LineWidth = 2
        Me.XrLine9.LocationFloat = New DevExpress.Utils.PointFloat(158.0001!, 240.5832!)
        Me.XrLine9.Name = "XrLine9"
        Me.XrLine9.SizeF = New System.Drawing.SizeF(2.0!, 24.8333!)
        '
        'txtDataUsoBanco
        '
        Me.txtDataUsoBanco.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDataUsoBanco.LocationFloat = New DevExpress.Utils.PointFloat(536.4583!, 251.8332!)
        Me.txtDataUsoBanco.Multiline = True
        Me.txtDataUsoBanco.Name = "txtDataUsoBanco"
        Me.txtDataUsoBanco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtDataUsoBanco.SizeF = New System.Drawing.SizeF(76.125!, 13.25!)
        Me.txtDataUsoBanco.StylePriority.UseFont = False
        Me.txtDataUsoBanco.StylePriority.UseTextAlignment = False
        Me.txtDataUsoBanco.Text = "00/00/0000"
        Me.txtDataUsoBanco.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel56
        '
        Me.XrLabel56.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel56.LocationFloat = New DevExpress.Utils.PointFloat(536.4583!, 238.5832!)
        Me.XrLabel56.Multiline = True
        Me.XrLabel56.Name = "XrLabel56"
        Me.XrLabel56.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel56.SizeF = New System.Drawing.SizeF(76.12497!, 13.25!)
        Me.XrLabel56.StylePriority.UseFont = False
        Me.XrLabel56.Text = "Data do Proc."
        '
        'txtAceite
        '
        Me.txtAceite.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAceite.LocationFloat = New DevExpress.Utils.PointFloat(485.7499!, 251.8332!)
        Me.txtAceite.Multiline = True
        Me.txtAceite.Name = "txtAceite"
        Me.txtAceite.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtAceite.SizeF = New System.Drawing.SizeF(31.08337!, 13.25!)
        Me.txtAceite.StylePriority.UseFont = False
        Me.txtAceite.StylePriority.UseTextAlignment = False
        Me.txtAceite.Text = "N"
        Me.txtAceite.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel54
        '
        Me.XrLabel54.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel54.LocationFloat = New DevExpress.Utils.PointFloat(440.7083!, 238.5832!)
        Me.XrLabel54.Multiline = True
        Me.XrLabel54.Name = "XrLabel54"
        Me.XrLabel54.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel54.SizeF = New System.Drawing.SizeF(76.12497!, 13.25!)
        Me.XrLabel54.StylePriority.UseFont = False
        Me.XrLabel54.Text = "Aceite"
        '
        'txtEspecieDocumento
        '
        Me.txtEspecieDocumento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEspecieDocumento.LocationFloat = New DevExpress.Utils.PointFloat(309.0!, 251.8332!)
        Me.txtEspecieDocumento.Multiline = True
        Me.txtEspecieDocumento.Name = "txtEspecieDocumento"
        Me.txtEspecieDocumento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtEspecieDocumento.SizeF = New System.Drawing.SizeF(108.1666!, 13.25!)
        Me.txtEspecieDocumento.StylePriority.UseFont = False
        Me.txtEspecieDocumento.StylePriority.UseTextAlignment = False
        Me.txtEspecieDocumento.Text = "DUP"
        Me.txtEspecieDocumento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel52
        '
        Me.XrLabel52.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel52.LocationFloat = New DevExpress.Utils.PointFloat(308.0833!, 238.5832!)
        Me.XrLabel52.Multiline = True
        Me.XrLabel52.Name = "XrLabel52"
        Me.XrLabel52.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel52.SizeF = New System.Drawing.SizeF(109.0833!, 13.25!)
        Me.XrLabel52.StylePriority.UseFont = False
        Me.XrLabel52.Text = "Espécie Doc."
        '
        'txtNumeroDocumento
        '
        Me.txtNumeroDocumento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNumeroDocumento.LocationFloat = New DevExpress.Utils.PointFloat(168.75!, 251.8332!)
        Me.txtNumeroDocumento.Multiline = True
        Me.txtNumeroDocumento.Name = "txtNumeroDocumento"
        Me.txtNumeroDocumento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNumeroDocumento.SizeF = New System.Drawing.SizeF(123.0!, 13.25!)
        Me.txtNumeroDocumento.StylePriority.UseFont = False
        Me.txtNumeroDocumento.StylePriority.UseTextAlignment = False
        Me.txtNumeroDocumento.Text = "NumeroDocumento"
        Me.txtNumeroDocumento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel50
        '
        Me.XrLabel50.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel50.LocationFloat = New DevExpress.Utils.PointFloat(168.75!, 238.5832!)
        Me.XrLabel50.Multiline = True
        Me.XrLabel50.Name = "XrLabel50"
        Me.XrLabel50.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel50.SizeF = New System.Drawing.SizeF(123.0001!, 13.25!)
        Me.XrLabel50.StylePriority.UseFont = False
        Me.XrLabel50.Text = "Número do Documento"
        '
        'txtDataEmissao
        '
        Me.txtDataEmissao.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDataEmissao.LocationFloat = New DevExpress.Utils.PointFloat(0.00003178914!, 251.8332!)
        Me.txtDataEmissao.Multiline = True
        Me.txtDataEmissao.Name = "txtDataEmissao"
        Me.txtDataEmissao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtDataEmissao.SizeF = New System.Drawing.SizeF(142.875!, 13.25!)
        Me.txtDataEmissao.StylePriority.UseFont = False
        Me.txtDataEmissao.Text = "APLocalPagamento"
        '
        'XrLabel48
        '
        Me.XrLabel48.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel48.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 238.5832!)
        Me.XrLabel48.Multiline = True
        Me.XrLabel48.Name = "XrLabel48"
        Me.XrLabel48.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel48.SizeF = New System.Drawing.SizeF(109.0833!, 13.25!)
        Me.XrLabel48.StylePriority.UseFont = False
        Me.XrLabel48.Text = "Data de emissão"
        '
        'XrLine8
        '
        Me.XrLine8.LineWidth = 2
        Me.XrLine8.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 236.5832!)
        Me.XrLine8.Name = "XrLine8"
        Me.XrLine8.SizeF = New System.Drawing.SizeF(809.9997!, 2.0!)
        '
        'txtNomeCedente
        '
        Me.txtNomeCedente.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNomeCedente.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 222.3332!)
        Me.txtNomeCedente.Multiline = True
        Me.txtNomeCedente.Name = "txtNomeCedente"
        Me.txtNomeCedente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNomeCedente.SizeF = New System.Drawing.SizeF(532.4583!, 13.25!)
        Me.txtNomeCedente.StylePriority.UseFont = False
        Me.txtNomeCedente.Text = "NomeCedente"
        '
        'XrLabel46
        '
        Me.XrLabel46.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel46.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 209.0832!)
        Me.XrLabel46.Multiline = True
        Me.XrLabel46.Name = "XrLabel46"
        Me.XrLabel46.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel46.SizeF = New System.Drawing.SizeF(109.0833!, 13.25!)
        Me.XrLabel46.StylePriority.UseFont = False
        Me.XrLabel46.Text = "Cedente"
        '
        'XrLine7
        '
        Me.XrLine7.LineWidth = 2
        Me.XrLine7.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 207.0833!)
        Me.XrLine7.Name = "XrLine7"
        Me.XrLine7.SizeF = New System.Drawing.SizeF(809.9997!, 2.0!)
        '
        'txtAPDataVencimento
        '
        Me.txtAPDataVencimento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAPDataVencimento.LocationFloat = New DevExpress.Utils.PointFloat(709.8328!, 192.8333!)
        Me.txtAPDataVencimento.Multiline = True
        Me.txtAPDataVencimento.Name = "txtAPDataVencimento"
        Me.txtAPDataVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtAPDataVencimento.SizeF = New System.Drawing.SizeF(100.1672!, 13.25!)
        Me.txtAPDataVencimento.StylePriority.UseFont = False
        Me.txtAPDataVencimento.StylePriority.UseTextAlignment = False
        Me.txtAPDataVencimento.Text = "APDataVencimto"
        Me.txtAPDataVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbVencimento
        '
        Me.lbVencimento.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbVencimento.LocationFloat = New DevExpress.Utils.PointFloat(709.8329!, 179.4166!)
        Me.lbVencimento.Multiline = True
        Me.lbVencimento.Name = "lbVencimento"
        Me.lbVencimento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbVencimento.SizeF = New System.Drawing.SizeF(100.1667!, 13.41666!)
        Me.lbVencimento.StylePriority.UseFont = False
        Me.lbVencimento.StylePriority.UseTextAlignment = False
        Me.lbVencimento.Text = "Vencimento"
        Me.lbVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtAPLocalPagamento
        '
        Me.txtAPLocalPagamento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAPLocalPagamento.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 192.8333!)
        Me.txtAPLocalPagamento.Multiline = True
        Me.txtAPLocalPagamento.Name = "txtAPLocalPagamento"
        Me.txtAPLocalPagamento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtAPLocalPagamento.SizeF = New System.Drawing.SizeF(338.7083!, 13.25!)
        Me.txtAPLocalPagamento.StylePriority.UseFont = False
        Me.txtAPLocalPagamento.Text = "APLocalPagamento"
        '
        'XrLabel42
        '
        Me.XrLabel42.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel42.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 179.4166!)
        Me.XrLabel42.Multiline = True
        Me.XrLabel42.Name = "XrLabel42"
        Me.XrLabel42.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel42.SizeF = New System.Drawing.SizeF(100.1667!, 13.41666!)
        Me.XrLabel42.StylePriority.UseFont = False
        Me.XrLabel42.Text = "Local de pagamento"
        '
        'lblLinhaDigital
        '
        Me.lblLinhaDigital.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLinhaDigital.LocationFloat = New DevExpress.Utils.PointFloat(308.0833!, 155.5833!)
        Me.lblLinhaDigital.Multiline = True
        Me.lblLinhaDigital.Name = "lblLinhaDigital"
        Me.lblLinhaDigital.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblLinhaDigital.SizeF = New System.Drawing.SizeF(501.9164!, 16.99995!)
        Me.lblLinhaDigital.StylePriority.UseFont = False
        Me.lblLinhaDigital.StylePriority.UseTextAlignment = False
        Me.lblLinhaDigital.Text = "00000.00000 00000.000000 00000.000000 0 00000000000000"
        Me.lblLinhaDigital.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLine6
        '
        Me.XrLine6.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine6.LineWidth = 2
        Me.XrLine6.LocationFloat = New DevExpress.Utils.PointFloat(298.0833!, 155.5833!)
        Me.XrLine6.Name = "XrLine6"
        Me.XrLine6.SizeF = New System.Drawing.SizeF(2.0!, 20.83331!)
        '
        'XrLine5
        '
        Me.XrLine5.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine5.LineWidth = 2
        Me.XrLine5.LocationFloat = New DevExpress.Utils.PointFloat(229.625!, 155.5833!)
        Me.XrLine5.Name = "XrLine5"
        Me.XrLine5.SizeF = New System.Drawing.SizeF(2.0!, 20.83331!)
        '
        'XrLine4
        '
        Me.XrLine4.LineWidth = 2
        Me.XrLine4.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 177.4166!)
        Me.XrLine4.Name = "XrLine4"
        Me.XrLine4.SizeF = New System.Drawing.SizeF(809.9997!, 2.0!)
        '
        'txtCodBanco
        '
        Me.txtCodBanco.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodBanco.LocationFloat = New DevExpress.Utils.PointFloat(238.5417!, 156.4167!)
        Me.txtCodBanco.Multiline = True
        Me.txtCodBanco.Name = "txtCodBanco"
        Me.txtCodBanco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtCodBanco.SizeF = New System.Drawing.SizeF(53.20834!, 16.99995!)
        Me.txtCodBanco.StylePriority.UseFont = False
        Me.txtCodBanco.Text = "399-9"
        '
        'lblNomeBanco
        '
        Me.lblNomeBanco.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNomeBanco.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 156.4167!)
        Me.lblNomeBanco.Multiline = True
        Me.lblNomeBanco.Name = "lblNomeBanco"
        Me.lblNomeBanco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lblNomeBanco.SizeF = New System.Drawing.SizeF(223.4583!, 16.99995!)
        Me.lblNomeBanco.StylePriority.UseFont = False
        Me.lblNomeBanco.Text = "Nome do Banco"
        '
        'imgLogo2
        '
        Me.imgLogo2.Image = CType(resources.GetObject("imgLogo2.Image"), System.Drawing.Image)
        Me.imgLogo2.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 147.4167!)
        Me.imgLogo2.Name = "imgLogo2"
        Me.imgLogo2.SizeF = New System.Drawing.SizeF(125.0!, 26.0!)
        Me.imgLogo2.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        Me.imgLogo2.Visible = False
        '
        'XrLine3
        '
        Me.XrLine3.LineStyle = System.Drawing.Drawing2D.DashStyle.Dot
        Me.XrLine3.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 135.4167!)
        Me.XrLine3.Name = "XrLine3"
        Me.XrLine3.SizeF = New System.Drawing.SizeF(810.0!, 12.0!)
        '
        'XrLabel38
        '
        Me.XrLabel38.Font = New System.Drawing.Font("Arial", 6.0!)
        Me.XrLabel38.LocationFloat = New DevExpress.Utils.PointFloat(0.00002384186!, 122.9167!)
        Me.XrLabel38.Multiline = True
        Me.XrLabel38.Name = "XrLabel38"
        Me.XrLabel38.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel38.SizeF = New System.Drawing.SizeF(75.75!, 10.25!)
        Me.XrLabel38.StylePriority.UseFont = False
        Me.XrLabel38.Text = "Corte aqui"
        '
        'XrLabel37
        '
        Me.XrLabel37.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel37.LocationFloat = New DevExpress.Utils.PointFloat(609.375!, 30.50009!)
        Me.XrLabel37.Multiline = True
        Me.XrLabel37.Name = "XrLabel37"
        Me.XrLabel37.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel37.SizeF = New System.Drawing.SizeF(105.9583!, 13.25001!)
        Me.XrLabel37.StylePriority.UseFont = False
        Me.XrLabel37.StylePriority.UseTextAlignment = False
        Me.XrLabel37.Text = "Autenticação Mecânica"
        Me.XrLabel37.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'Field2
        '
        Me.Field2.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Field2.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 30.50009!)
        Me.Field2.Multiline = True
        Me.Field2.Name = "Field2"
        Me.Field2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.Field2.SizeF = New System.Drawing.SizeF(487.2083!, 13.25!)
        Me.Field2.StylePriority.UseFont = False
        Me.Field2.Text = "Sacador / Avalista"
        '
        'txtCodigoCedente
        '
        Me.txtCodigoCedente.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodigoCedente.LocationFloat = New DevExpress.Utils.PointFloat(648.9583!, 13.25003!)
        Me.txtCodigoCedente.Multiline = True
        Me.txtCodigoCedente.Name = "txtCodigoCedente"
        Me.txtCodigoCedente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtCodigoCedente.SizeF = New System.Drawing.SizeF(161.0414!, 13.25!)
        Me.txtCodigoCedente.StylePriority.UseFont = False
        Me.txtCodigoCedente.StylePriority.UseTextAlignment = False
        Me.txtCodigoCedente.Text = "XXXXXXXXXXXXXXX"
        Me.txtCodigoCedente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel34
        '
        Me.XrLabel34.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel34.LocationFloat = New DevExpress.Utils.PointFloat(648.9583!, 0.0!)
        Me.XrLabel34.Multiline = True
        Me.XrLabel34.Name = "XrLabel34"
        Me.XrLabel34.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel34.SizeF = New System.Drawing.SizeF(161.0416!, 13.25!)
        Me.XrLabel34.StylePriority.UseFont = False
        Me.XrLabel34.StylePriority.UseTextAlignment = False
        Me.XrLabel34.Text = "Agência / Código Cedente"
        Me.XrLabel34.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'txtEspecieDOC
        '
        Me.txtEspecieDOC.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEspecieDOC.LocationFloat = New DevExpress.Utils.PointFloat(561.2501!, 13.25003!)
        Me.txtEspecieDOC.Multiline = True
        Me.txtEspecieDOC.Name = "txtEspecieDOC"
        Me.txtEspecieDOC.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtEspecieDOC.SizeF = New System.Drawing.SizeF(75.41681!, 13.25!)
        Me.txtEspecieDOC.StylePriority.UseFont = False
        Me.txtEspecieDOC.StylePriority.UseTextAlignment = False
        Me.txtEspecieDOC.Text = "DUP"
        Me.txtEspecieDOC.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel32
        '
        Me.XrLabel32.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel32.LocationFloat = New DevExpress.Utils.PointFloat(561.2501!, 0.0!)
        Me.XrLabel32.Multiline = True
        Me.XrLabel32.Name = "XrLabel32"
        Me.XrLabel32.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel32.SizeF = New System.Drawing.SizeF(75.41681!, 13.25!)
        Me.XrLabel32.StylePriority.UseFont = False
        Me.XrLabel32.StylePriority.UseTextAlignment = False
        Me.XrLabel32.Text = "Espécie DOC"
        Me.XrLabel32.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'txtValorDocumento
        '
        Me.txtValorDocumento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtValorDocumento.LocationFloat = New DevExpress.Utils.PointFloat(350.0!, 13.25003!)
        Me.txtValorDocumento.Multiline = True
        Me.txtValorDocumento.Name = "txtValorDocumento"
        Me.txtValorDocumento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtValorDocumento.SizeF = New System.Drawing.SizeF(199.7917!, 13.25!)
        Me.txtValorDocumento.StylePriority.UseFont = False
        Me.txtValorDocumento.StylePriority.UseTextAlignment = False
        Me.txtValorDocumento.Text = "ValorDocumento"
        Me.txtValorDocumento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel30
        '
        Me.XrLabel30.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel30.LocationFloat = New DevExpress.Utils.PointFloat(350.0!, 0.0!)
        Me.XrLabel30.Multiline = True
        Me.XrLabel30.Name = "XrLabel30"
        Me.XrLabel30.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel30.SizeF = New System.Drawing.SizeF(199.7918!, 13.25!)
        Me.XrLabel30.StylePriority.UseFont = False
        Me.XrLabel30.StylePriority.UseTextAlignment = False
        Me.XrLabel30.Text = "Valor do Documento"
        Me.XrLabel30.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel29
        '
        Me.XrLabel29.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel29.LocationFloat = New DevExpress.Utils.PointFloat(273.0833!, 0.0!)
        Me.XrLabel29.Multiline = True
        Me.XrLabel29.Name = "XrLabel29"
        Me.XrLabel29.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel29.SizeF = New System.Drawing.SizeF(65.62503!, 13.25!)
        Me.XrLabel29.StylePriority.UseFont = False
        Me.XrLabel29.Text = "Quantidade"
        '
        'Field3
        '
        Me.Field3.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Field3.LocationFloat = New DevExpress.Utils.PointFloat(213.5417!, 13.25003!)
        Me.Field3.Multiline = True
        Me.Field3.Name = "Field3"
        Me.Field3.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.Field3.SizeF = New System.Drawing.SizeF(49.70836!, 13.25!)
        Me.Field3.StylePriority.UseFont = False
        Me.Field3.StylePriority.UseTextAlignment = False
        Me.Field3.Text = "R$"
        Me.Field3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel27
        '
        Me.XrLabel27.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel27.LocationFloat = New DevExpress.Utils.PointFloat(213.5417!, 0.0!)
        Me.XrLabel27.Multiline = True
        Me.XrLabel27.Name = "XrLabel27"
        Me.XrLabel27.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel27.SizeF = New System.Drawing.SizeF(49.70833!, 13.25!)
        Me.XrLabel27.StylePriority.UseFont = False
        Me.XrLabel27.Text = "Espécie"
        '
        'txtNossoNumero
        '
        Me.txtNossoNumero.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNossoNumero.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 13.25003!)
        Me.txtNossoNumero.Multiline = True
        Me.txtNossoNumero.Name = "txtNossoNumero"
        Me.txtNossoNumero.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNossoNumero.SizeF = New System.Drawing.SizeF(199.7083!, 13.25!)
        Me.txtNossoNumero.StylePriority.UseFont = False
        Me.txtNossoNumero.Text = "NossoNumero"
        '
        'XrLabel25
        '
        Me.XrLabel25.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel25.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.XrLabel25.Multiline = True
        Me.XrLabel25.Name = "XrLabel25"
        Me.XrLabel25.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel25.SizeF = New System.Drawing.SizeF(109.0833!, 13.25!)
        Me.XrLabel25.StylePriority.UseFont = False
        Me.XrLabel25.Text = "Nosso Número"
        '
        'XrLine23
        '
        Me.XrLine23.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine23.LineWidth = 2
        Me.XrLine23.LocationFloat = New DevExpress.Utils.PointFloat(642.9583!, 211.0833!)
        Me.XrLine23.Name = "XrLine23"
        Me.XrLine23.SizeF = New System.Drawing.SizeF(2.0!, 24.8333!)
        '
        'XrLine24
        '
        Me.XrLine24.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine24.LineWidth = 2
        Me.XrLine24.LocationFloat = New DevExpress.Utils.PointFloat(642.9583!, 181.4166!)
        Me.XrLine24.Name = "XrLine24"
        Me.XrLine24.SizeF = New System.Drawing.SizeF(2.0!, 24.8333!)
        '
        'XrLine25
        '
        Me.XrLine25.LineDirection = DevExpress.XtraReports.UI.LineDirection.Vertical
        Me.XrLine25.LineWidth = 2
        Me.XrLine25.LocationFloat = New DevExpress.Utils.PointFloat(642.9583!, 301.0417!)
        Me.XrLine25.Name = "XrLine25"
        Me.XrLine25.SizeF = New System.Drawing.SizeF(2.0!, 162.8333!)
        '
        'lbAgenciaCedente2
        '
        Me.lbAgenciaCedente2.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbAgenciaCedente2.LocationFloat = New DevExpress.Utils.PointFloat(661.9161!, 209.0833!)
        Me.lbAgenciaCedente2.Multiline = True
        Me.lbAgenciaCedente2.Name = "lbAgenciaCedente2"
        Me.lbAgenciaCedente2.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbAgenciaCedente2.SizeF = New System.Drawing.SizeF(148.0834!, 13.41666!)
        Me.lbAgenciaCedente2.StylePriority.UseFont = False
        Me.lbAgenciaCedente2.StylePriority.UseTextAlignment = False
        Me.lbAgenciaCedente2.Text = "Agência / Código Cedente"
        Me.lbAgenciaCedente2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtAPCodigoCedente
        '
        Me.txtAPCodigoCedente.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAPCodigoCedente.LocationFloat = New DevExpress.Utils.PointFloat(661.9161!, 223.3332!)
        Me.txtAPCodigoCedente.Multiline = True
        Me.txtAPCodigoCedente.Name = "txtAPCodigoCedente"
        Me.txtAPCodigoCedente.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtAPCodigoCedente.SizeF = New System.Drawing.SizeF(148.0835!, 13.25!)
        Me.txtAPCodigoCedente.StylePriority.UseFont = False
        Me.txtAPCodigoCedente.StylePriority.UseTextAlignment = False
        Me.txtAPCodigoCedente.Text = "APCodigoCedente"
        Me.txtAPCodigoCedente.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbNossoNumero
        '
        Me.lbNossoNumero.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNossoNumero.LocationFloat = New DevExpress.Utils.PointFloat(663.0412!, 239.4165!)
        Me.lbNossoNumero.Multiline = True
        Me.lbNossoNumero.Name = "lbNossoNumero"
        Me.lbNossoNumero.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbNossoNumero.SizeF = New System.Drawing.SizeF(146.9583!, 13.41666!)
        Me.lbNossoNumero.StylePriority.UseFont = False
        Me.lbNossoNumero.StylePriority.UseTextAlignment = False
        Me.lbNossoNumero.Text = "Nosso Número"
        Me.lbNossoNumero.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtAPNossoNumero
        '
        Me.txtAPNossoNumero.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAPNossoNumero.LocationFloat = New DevExpress.Utils.PointFloat(661.9161!, 252.8332!)
        Me.txtAPNossoNumero.Multiline = True
        Me.txtAPNossoNumero.Name = "txtAPNossoNumero"
        Me.txtAPNossoNumero.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtAPNossoNumero.SizeF = New System.Drawing.SizeF(148.0834!, 13.25002!)
        Me.txtAPNossoNumero.StylePriority.UseFont = False
        Me.txtAPNossoNumero.StylePriority.UseTextAlignment = False
        Me.txtAPNossoNumero.Text = "APNossoNumero"
        Me.txtAPNossoNumero.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbValorDocumento
        '
        Me.lbValorDocumento.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbValorDocumento.LocationFloat = New DevExpress.Utils.PointFloat(684.8328!, 268.9166!)
        Me.lbValorDocumento.Multiline = True
        Me.lbValorDocumento.Name = "lbValorDocumento"
        Me.lbValorDocumento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbValorDocumento.SizeF = New System.Drawing.SizeF(125.1667!, 13.41666!)
        Me.lbValorDocumento.StylePriority.UseFont = False
        Me.lbValorDocumento.StylePriority.UseTextAlignment = False
        Me.lbValorDocumento.Text = "Valor do Documento"
        Me.lbValorDocumento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtAPValorDocumento
        '
        Me.txtAPValorDocumento.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAPValorDocumento.LocationFloat = New DevExpress.Utils.PointFloat(663.0412!, 282.3333!)
        Me.txtAPValorDocumento.Multiline = True
        Me.txtAPValorDocumento.Name = "txtAPValorDocumento"
        Me.txtAPValorDocumento.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtAPValorDocumento.SizeF = New System.Drawing.SizeF(146.9583!, 13.25!)
        Me.txtAPValorDocumento.StylePriority.UseFont = False
        Me.txtAPValorDocumento.StylePriority.UseTextAlignment = False
        Me.txtAPValorDocumento.Text = "APValorDocumento"
        Me.txtAPValorDocumento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbDesconto
        '
        Me.lbDesconto.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDesconto.LocationFloat = New DevExpress.Utils.PointFloat(684.8328!, 300.0417!)
        Me.lbDesconto.Multiline = True
        Me.lbDesconto.Name = "lbDesconto"
        Me.lbDesconto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbDesconto.SizeF = New System.Drawing.SizeF(125.1666!, 13.41666!)
        Me.lbDesconto.StylePriority.UseFont = False
        Me.lbDesconto.StylePriority.UseTextAlignment = False
        Me.lbDesconto.Text = "Desconto / Abatimento"
        Me.lbDesconto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtAPValorDesconto
        '
        Me.txtAPValorDesconto.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAPValorDesconto.LocationFloat = New DevExpress.Utils.PointFloat(663.0412!, 313.4583!)
        Me.txtAPValorDesconto.Multiline = True
        Me.txtAPValorDesconto.Name = "txtAPValorDesconto"
        Me.txtAPValorDesconto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtAPValorDesconto.SizeF = New System.Drawing.SizeF(146.9583!, 13.25!)
        Me.txtAPValorDesconto.StylePriority.UseFont = False
        Me.txtAPValorDesconto.StylePriority.UseTextAlignment = False
        Me.txtAPValorDesconto.Text = "APValorDesconto"
        Me.txtAPValorDesconto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLine26
        '
        Me.XrLine26.LineWidth = 2
        Me.XrLine26.LocationFloat = New DevExpress.Utils.PointFloat(644.9583!, 329.125!)
        Me.XrLine26.Name = "XrLine26"
        Me.XrLine26.SizeF = New System.Drawing.SizeF(164.9997!, 2.0!)
        '
        'XrLabel87
        '
        Me.XrLabel87.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel87.LocationFloat = New DevExpress.Utils.PointFloat(663.0412!, 346.5417!)
        Me.XrLabel87.Multiline = True
        Me.XrLabel87.Name = "XrLabel87"
        Me.XrLabel87.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel87.SizeF = New System.Drawing.SizeF(146.9583!, 13.25!)
        Me.XrLabel87.StylePriority.UseFont = False
        Me.XrLabel87.StylePriority.UseTextAlignment = False
        Me.XrLabel87.Text = "0,00"
        Me.XrLabel87.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbOutrasDeducoes
        '
        Me.lbOutrasDeducoes.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOutrasDeducoes.LocationFloat = New DevExpress.Utils.PointFloat(684.8328!, 333.1251!)
        Me.lbOutrasDeducoes.Multiline = True
        Me.lbOutrasDeducoes.Name = "lbOutrasDeducoes"
        Me.lbOutrasDeducoes.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbOutrasDeducoes.SizeF = New System.Drawing.SizeF(125.1666!, 13.41666!)
        Me.lbOutrasDeducoes.StylePriority.UseFont = False
        Me.lbOutrasDeducoes.StylePriority.UseTextAlignment = False
        Me.lbOutrasDeducoes.Text = "Outras Deduções"
        Me.lbOutrasDeducoes.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLine27
        '
        Me.XrLine27.LineWidth = 2
        Me.XrLine27.LocationFloat = New DevExpress.Utils.PointFloat(644.9583!, 360.7917!)
        Me.XrLine27.Name = "XrLine27"
        Me.XrLine27.SizeF = New System.Drawing.SizeF(164.9997!, 2.0!)
        '
        'lbMoraMulta
        '
        Me.lbMoraMulta.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbMoraMulta.LocationFloat = New DevExpress.Utils.PointFloat(684.8329!, 366.2917!)
        Me.lbMoraMulta.Multiline = True
        Me.lbMoraMulta.Name = "lbMoraMulta"
        Me.lbMoraMulta.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbMoraMulta.SizeF = New System.Drawing.SizeF(125.1666!, 13.41666!)
        Me.lbMoraMulta.StylePriority.UseFont = False
        Me.lbMoraMulta.StylePriority.UseTextAlignment = False
        Me.lbMoraMulta.Text = "Mora / Multa"
        Me.lbMoraMulta.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel90
        '
        Me.XrLabel90.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel90.LocationFloat = New DevExpress.Utils.PointFloat(663.0412!, 379.7083!)
        Me.XrLabel90.Multiline = True
        Me.XrLabel90.Name = "XrLabel90"
        Me.XrLabel90.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel90.SizeF = New System.Drawing.SizeF(146.9583!, 13.25!)
        Me.XrLabel90.StylePriority.UseFont = False
        Me.XrLabel90.StylePriority.UseTextAlignment = False
        Me.XrLabel90.Text = "0,00"
        Me.XrLabel90.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLine28
        '
        Me.XrLine28.LineWidth = 2
        Me.XrLine28.LocationFloat = New DevExpress.Utils.PointFloat(644.9583!, 394.9583!)
        Me.XrLine28.Name = "XrLine28"
        Me.XrLine28.SizeF = New System.Drawing.SizeF(164.9997!, 2.0!)
        '
        'lbOutrosAcrescimos
        '
        Me.lbOutrosAcrescimos.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOutrosAcrescimos.LocationFloat = New DevExpress.Utils.PointFloat(684.8329!, 399.9582!)
        Me.lbOutrosAcrescimos.Multiline = True
        Me.lbOutrosAcrescimos.Name = "lbOutrosAcrescimos"
        Me.lbOutrosAcrescimos.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbOutrosAcrescimos.SizeF = New System.Drawing.SizeF(125.1666!, 13.41666!)
        Me.lbOutrosAcrescimos.StylePriority.UseFont = False
        Me.lbOutrosAcrescimos.StylePriority.UseTextAlignment = False
        Me.lbOutrosAcrescimos.Text = "Outros Acrécimos"
        Me.lbOutrosAcrescimos.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'txtOutrosAcrescimos
        '
        Me.txtOutrosAcrescimos.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOutrosAcrescimos.LocationFloat = New DevExpress.Utils.PointFloat(663.0412!, 413.3748!)
        Me.txtOutrosAcrescimos.Multiline = True
        Me.txtOutrosAcrescimos.Name = "txtOutrosAcrescimos"
        Me.txtOutrosAcrescimos.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtOutrosAcrescimos.SizeF = New System.Drawing.SizeF(146.9583!, 13.25!)
        Me.txtOutrosAcrescimos.StylePriority.UseFont = False
        Me.txtOutrosAcrescimos.StylePriority.UseTextAlignment = False
        Me.txtOutrosAcrescimos.Text = "OutrosAcrescimos"
        Me.txtOutrosAcrescimos.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLine29
        '
        Me.XrLine29.LineWidth = 2
        Me.XrLine29.LocationFloat = New DevExpress.Utils.PointFloat(644.9583!, 429.6248!)
        Me.XrLine29.Name = "XrLine29"
        Me.XrLine29.SizeF = New System.Drawing.SizeF(164.9997!, 2.0!)
        '
        'lbValorCobrado
        '
        Me.lbValorCobrado.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbValorCobrado.LocationFloat = New DevExpress.Utils.PointFloat(684.8328!, 432.4165!)
        Me.lbValorCobrado.Multiline = True
        Me.lbValorCobrado.Name = "lbValorCobrado"
        Me.lbValorCobrado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.lbValorCobrado.SizeF = New System.Drawing.SizeF(125.1667!, 13.41669!)
        Me.lbValorCobrado.StylePriority.UseFont = False
        Me.lbValorCobrado.StylePriority.UseTextAlignment = False
        Me.lbValorCobrado.Text = "Valor Cobrado"
        Me.lbValorCobrado.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel94
        '
        Me.XrLabel94.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel94.LocationFloat = New DevExpress.Utils.PointFloat(663.0412!, 446.208!)
        Me.XrLabel94.Multiline = True
        Me.XrLabel94.Name = "XrLabel94"
        Me.XrLabel94.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel94.SizeF = New System.Drawing.SizeF(146.9583!, 13.25!)
        Me.XrLabel94.StylePriority.UseFont = False
        Me.XrLabel94.StylePriority.UseTextAlignment = False
        Me.XrLabel94.Text = "0,00"
        Me.XrLabel94.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel1
        '
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(660.9161!, 268.0833!)
        Me.XrLabel1.Multiline = True
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(22.91663!, 13.41666!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "( = )"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel7
        '
        Me.XrLabel7.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel7.LocationFloat = New DevExpress.Utils.PointFloat(660.9161!, 300.0417!)
        Me.XrLabel7.Multiline = True
        Me.XrLabel7.Name = "XrLabel7"
        Me.XrLabel7.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel7.SizeF = New System.Drawing.SizeF(22.91663!, 13.41666!)
        Me.XrLabel7.StylePriority.UseFont = False
        Me.XrLabel7.StylePriority.UseTextAlignment = False
        Me.XrLabel7.Text = "( - )"
        Me.XrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel9
        '
        Me.XrLabel9.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel9.LocationFloat = New DevExpress.Utils.PointFloat(660.9161!, 333.1251!)
        Me.XrLabel9.Multiline = True
        Me.XrLabel9.Name = "XrLabel9"
        Me.XrLabel9.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel9.SizeF = New System.Drawing.SizeF(22.91663!, 13.41666!)
        Me.XrLabel9.StylePriority.UseFont = False
        Me.XrLabel9.StylePriority.UseTextAlignment = False
        Me.XrLabel9.Text = "( - )"
        Me.XrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel11
        '
        Me.XrLabel11.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel11.LocationFloat = New DevExpress.Utils.PointFloat(660.916!, 366.2917!)
        Me.XrLabel11.Multiline = True
        Me.XrLabel11.Name = "XrLabel11"
        Me.XrLabel11.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel11.SizeF = New System.Drawing.SizeF(22.91663!, 13.41666!)
        Me.XrLabel11.StylePriority.UseFont = False
        Me.XrLabel11.StylePriority.UseTextAlignment = False
        Me.XrLabel11.Text = "( + )"
        Me.XrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel14
        '
        Me.XrLabel14.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel14.LocationFloat = New DevExpress.Utils.PointFloat(660.916!, 399.9582!)
        Me.XrLabel14.Multiline = True
        Me.XrLabel14.Name = "XrLabel14"
        Me.XrLabel14.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel14.SizeF = New System.Drawing.SizeF(22.91663!, 13.41666!)
        Me.XrLabel14.StylePriority.UseFont = False
        Me.XrLabel14.StylePriority.UseTextAlignment = False
        Me.XrLabel14.Text = "( + )"
        Me.XrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel17
        '
        Me.XrLabel17.Font = New System.Drawing.Font("Arial", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel17.LocationFloat = New DevExpress.Utils.PointFloat(660.916!, 432.4165!)
        Me.XrLabel17.Multiline = True
        Me.XrLabel17.Name = "XrLabel17"
        Me.XrLabel17.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.XrLabel17.SizeF = New System.Drawing.SizeF(22.91663!, 13.41666!)
        Me.XrLabel17.StylePriority.UseFont = False
        Me.XrLabel17.StylePriority.UseTextAlignment = False
        Me.XrLabel17.Text = "( = )"
        Me.XrLabel17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'ModeloBoletoPadrao
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.dInfoBoleto, Me.TopMargin, Me.BottomMargin, Me.ghComprovanteRecebimento, Me.ghInfoEmpresa, Me.ghInfoBoleto, Me.ghServicos, Me.gfBoleto})
        Me.Margins = New System.Drawing.Printing.Margins(20, 20, 20, 17)
        Me.PageColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Version = "10.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents dInfoBoleto As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents lbSacado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtNomeEmpresa1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtValorDocumento1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel12 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtDataVencimento1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel10 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtNotaFiscal1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel8 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txNumero1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine1 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLabel5 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblMsgConfirmacao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txNomeCliente1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtNomeEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ghComprovanteRecebimento As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ghInfoEmpresa As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents imgLogo As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents txtEnderecoEmpresa As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtNomeCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel16 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel15 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel13 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine2 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents lbRecibodoSacadoEsquerda As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtValorServicos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtDescricaoServico As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtNumero As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel19 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtDataVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtInstrucoes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ghInfoBoleto As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents lblServicos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ghServicos As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents gfBoleto As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents lblLinhaDigital As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine6 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine5 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine4 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents txtCodBanco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblNomeBanco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents imgLogo2 As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents XrLine3 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLabel38 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel37 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents Field2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtCodigoCedente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel34 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtEspecieDOC As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel32 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtValorDocumento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel30 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel29 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents Field3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel27 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtNossoNumero As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel25 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine13 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine12 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine10 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine11 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine9 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents txtDataUsoBanco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel56 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtAceite As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel54 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtEspecieDocumento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel52 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtNumeroDocumento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel50 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtDataEmissao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel48 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine8 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents txtNomeCedente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel46 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine7 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents txtAPDataVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtAPLocalPagamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel42 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine20 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine19 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine18 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine17 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine16 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine15 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine14 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents txtValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtQuantidade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtEspecieMoeda As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtUsoBanco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel63 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel62 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel61 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtCarteira As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel59 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel58 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbMensagemEmissao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtAPInstrucoes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblObservacao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lblSacadorAvalista As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtCliente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel72 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel71 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine21 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLabel76 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtCNPJ_Inscricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine22 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents lblMsgAutenticacao As DevExpress.XtraReports.UI.XRLabel
    Private WithEvents lblCodigodeBarra As DevExpress.XtraReports.UI.XRBarCode
    Friend WithEvents lblMsgFichaCompensacao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine25 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine24 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine23 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine26 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents txtAPValorDesconto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDesconto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtAPValorDocumento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValorDocumento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtAPNossoNumero As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbNossoNumero As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtAPCodigoCedente As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbAgenciaCedente2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine28 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLabel90 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbMoraMulta As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine27 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents lbOutrasDeducoes As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel87 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel94 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValorCobrado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine29 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents txtOutrosAcrescimos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbOutrosAcrescimos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel7 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel9 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel11 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel14 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel17 As DevExpress.XtraReports.UI.XRLabel
End Class
