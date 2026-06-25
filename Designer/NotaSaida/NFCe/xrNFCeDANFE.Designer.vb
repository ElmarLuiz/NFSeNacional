<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrNFCeDANFE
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
        Dim QrCodeGenerator1 As DevExpress.XtraPrinting.BarCode.QRCodeGenerator = New DevExpress.XtraPrinting.BarCode.QRCodeGenerator()
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Dim XrSummary2 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.XrPanel1 = New DevExpress.XtraReports.UI.XRPanel()
        Me.xrDescontoSobreItem = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrDe = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrPrecocunitario = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrPor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrPrecoFinal = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrDescontoItem = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbOrdemItem = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDescricaoProduto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCodDigitado = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbQuantidade = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbUnidadeSaida = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbPrecoUnitario = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTotalProduto = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine2 = New DevExpress.XtraReports.UI.XRLine()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.XrLine6 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLabel47 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel46 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel45 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel48 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter1 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel8 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel7 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbSubTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbOutrasDespesas = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbACRESCIMOS = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDESCONTOS = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTotalDesconto = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValorNota = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTotalItens = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbQTDTOTALDEITENS = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbVALORAPAGAR = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLine1 = New DevExpress.XtraReports.UI.XRLine()
        Me.GroupFooter2 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel23 = New DevExpress.XtraReports.UI.XRLabel()
        Me.FormattingRule1 = New DevExpress.XtraReports.UI.FormattingRule()
        Me.GroupFooter3 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLine4 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLabel32 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel33 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel35 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter4 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel6 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel5 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel36 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCpf = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel39 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter5 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel13 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter6 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLine3 = New DevExpress.XtraReports.UI.XRLine()
        Me.xrSubRepFormasPagamento = New DevExpress.XtraReports.UI.XRSubreport()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.XrLine5 = New DevExpress.XtraReports.UI.XRLine()
        Me.XrLabel3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel4 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel12 = New DevExpress.XtraReports.UI.XRLabel()
        Me.pbLogoPrestador = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.XrLabel9 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel11 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel10 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel14 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel2 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbitem = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbVlTotal = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbVlUnit = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbUn = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbQtde = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbCodigo = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter7 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrBarCode1 = New DevExpress.XtraReports.UI.XRBarCode()
        Me.GroupFooter8 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel53 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter9 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel40 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter10 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel25 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel26 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel28 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel27 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel29 = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrVia = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel30 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel44 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel42 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel41 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter11 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel50 = New DevExpress.XtraReports.UI.XRLabel()
        Me.XrLabel43 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeader1 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.GroupHeader2 = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.XrLabel31 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter12 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLabel24 = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter13 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.LocalizaCEP1 = New CEOSoftware.web.ceosoftware.LocalizaCEP()
        Me.GroupFooter14 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.lbVersaoSistema = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbPropaganda = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupFooter15 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.xrSubRepComprovanteTEF = New DevExpress.XtraReports.UI.XRSubreport()
        Me.CadConsultaCadastro21 = New CEOSoftware.ERP.NFe.NFeConsultaCadastro.CadConsultaCadastro2()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrPanel1, Me.lbOrdemItem, Me.lbDescricaoProduto, Me.lbCodDigitado, Me.lbQuantidade, Me.lbUnidadeSaida, Me.lbPrecoUnitario, Me.lbTotalProduto})
        Me.Detail.Dpi = 254.0!
        Me.Detail.HeightF = 102.1832!
        Me.Detail.KeepTogether = True
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'XrPanel1
        '
        Me.XrPanel1.CanShrink = True
        Me.XrPanel1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrDescontoSobreItem, Me.xrDe, Me.xrPrecocunitario, Me.xrPor, Me.xrPrecoFinal, Me.xrDescontoItem})
        Me.XrPanel1.Dpi = 254.0!
        Me.XrPanel1.LocationFloat = New DevExpress.Utils.PointFloat(0.0007266998!, 61.97485!)
        Me.XrPanel1.Name = "XrPanel1"
        Me.XrPanel1.SizeF = New System.Drawing.SizeF(683.9997!, 35.73631!)
        '
        'xrDescontoSobreItem
        '
        Me.xrDescontoSobreItem.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.xrDescontoSobreItem.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrDescontoSobreItem.CanGrow = False
        Me.xrDescontoSobreItem.Dpi = 254.0!
        Me.xrDescontoSobreItem.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrDescontoSobreItem.LocationFloat = New DevExpress.Utils.PointFloat(276.8898!, 2.284902!)
        Me.xrDescontoSobreItem.Name = "xrDescontoSobreItem"
        Me.xrDescontoSobreItem.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.xrDescontoSobreItem.SizeF = New System.Drawing.SizeF(279.3236!, 29.84502!)
        Me.xrDescontoSobreItem.StylePriority.UseBorderDashStyle = False
        Me.xrDescontoSobreItem.StylePriority.UseBorders = False
        Me.xrDescontoSobreItem.StylePriority.UseFont = False
        Me.xrDescontoSobreItem.StylePriority.UsePadding = False
        Me.xrDescontoSobreItem.StylePriority.UseTextAlignment = False
        Me.xrDescontoSobreItem.Text = "Desconto sobre o item"
        Me.xrDescontoSobreItem.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        Me.xrDescontoSobreItem.WordWrap = False
        '
        'xrDe
        '
        Me.xrDe.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.xrDe.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrDe.CanGrow = False
        Me.xrDe.Dpi = 254.0!
        Me.xrDe.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrDe.LocationFloat = New DevExpress.Utils.PointFloat(0!, 2.284871!)
        Me.xrDe.Name = "xrDe"
        Me.xrDe.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.xrDe.SizeF = New System.Drawing.SizeF(40.5564!, 29.84497!)
        Me.xrDe.StylePriority.UseBorderDashStyle = False
        Me.xrDe.StylePriority.UseBorders = False
        Me.xrDe.StylePriority.UseFont = False
        Me.xrDe.StylePriority.UsePadding = False
        Me.xrDe.StylePriority.UseTextAlignment = False
        Me.xrDe.Text = "De"
        Me.xrDe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        Me.xrDe.WordWrap = False
        '
        'xrPrecocunitario
        '
        Me.xrPrecocunitario.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.xrPrecocunitario.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrPrecocunitario.CanGrow = False
        Me.xrPrecocunitario.Dpi = 254.0!
        Me.xrPrecocunitario.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrPrecocunitario.LocationFloat = New DevExpress.Utils.PointFloat(40.55639!, 2.284801!)
        Me.xrPrecocunitario.Name = "xrPrecocunitario"
        Me.xrPrecocunitario.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.xrPrecocunitario.SizeF = New System.Drawing.SizeF(96.94286!, 29.84504!)
        Me.xrPrecocunitario.StylePriority.UseBorderDashStyle = False
        Me.xrPrecocunitario.StylePriority.UseBorders = False
        Me.xrPrecocunitario.StylePriority.UseFont = False
        Me.xrPrecocunitario.StylePriority.UsePadding = False
        Me.xrPrecocunitario.StylePriority.UseTextAlignment = False
        Me.xrPrecocunitario.Tag = "PrecoUnitario|###,##0.00"
        Me.xrPrecocunitario.Text = "PrecoUnitario"
        Me.xrPrecocunitario.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'xrPor
        '
        Me.xrPor.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.xrPor.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrPor.CanGrow = False
        Me.xrPor.Dpi = 254.0!
        Me.xrPor.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrPor.LocationFloat = New DevExpress.Utils.PointFloat(137.4993!, 2.284839!)
        Me.xrPor.Name = "xrPor"
        Me.xrPor.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.xrPor.SizeF = New System.Drawing.SizeF(47.08029!, 29.84507!)
        Me.xrPor.StylePriority.UseBorderDashStyle = False
        Me.xrPor.StylePriority.UseBorders = False
        Me.xrPor.StylePriority.UseFont = False
        Me.xrPor.StylePriority.UsePadding = False
        Me.xrPor.StylePriority.UseTextAlignment = False
        Me.xrPor.Text = "por"
        Me.xrPor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        Me.xrPor.WordWrap = False
        '
        'xrPrecoFinal
        '
        Me.xrPrecoFinal.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.xrPrecoFinal.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrPrecoFinal.CanGrow = False
        Me.xrPrecoFinal.Dpi = 254.0!
        Me.xrPrecoFinal.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrPrecoFinal.LocationFloat = New DevExpress.Utils.PointFloat(188.3539!, 2.284859!)
        Me.xrPrecoFinal.Name = "xrPrecoFinal"
        Me.xrPrecoFinal.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.xrPrecoFinal.SizeF = New System.Drawing.SizeF(86.49731!, 29.84504!)
        Me.xrPrecoFinal.StylePriority.UseBorderDashStyle = False
        Me.xrPrecoFinal.StylePriority.UseBorders = False
        Me.xrPrecoFinal.StylePriority.UseFont = False
        Me.xrPrecoFinal.StylePriority.UsePadding = False
        Me.xrPrecoFinal.StylePriority.UseTextAlignment = False
        Me.xrPrecoFinal.Tag = "PrecoFinal|###,##0.00"
        Me.xrPrecoFinal.Text = "PrecoFinal"
        Me.xrPrecoFinal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'xrDescontoItem
        '
        Me.xrDescontoItem.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.xrDescontoItem.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrDescontoItem.CanGrow = False
        Me.xrDescontoItem.Dpi = 254.0!
        Me.xrDescontoItem.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrDescontoItem.LocationFloat = New DevExpress.Utils.PointFloat(556.2134!, 2.284859!)
        Me.xrDescontoItem.Name = "xrDescontoItem"
        Me.xrDescontoItem.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.xrDescontoItem.SizeF = New System.Drawing.SizeF(127.7857!, 29.84503!)
        Me.xrDescontoItem.StylePriority.UseBorderDashStyle = False
        Me.xrDescontoItem.StylePriority.UseBorders = False
        Me.xrDescontoItem.StylePriority.UseFont = False
        Me.xrDescontoItem.StylePriority.UsePadding = False
        Me.xrDescontoItem.StylePriority.UseTextAlignment = False
        Me.xrDescontoItem.Tag = "TotalDescontoItem|###,##0.00"
        Me.xrDescontoItem.Text = "Desconto"
        Me.xrDescontoItem.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'lbOrdemItem
        '
        Me.lbOrdemItem.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbOrdemItem.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbOrdemItem.CanGrow = False
        Me.lbOrdemItem.Dpi = 254.0!
        Me.lbOrdemItem.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOrdemItem.LocationFloat = New DevExpress.Utils.PointFloat(0.0002542209!, 7.97378!)
        Me.lbOrdemItem.Name = "lbOrdemItem"
        Me.lbOrdemItem.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbOrdemItem.SizeF = New System.Drawing.SizeF(54.29535!, 24.15605!)
        Me.lbOrdemItem.StylePriority.UseBorderDashStyle = False
        Me.lbOrdemItem.StylePriority.UseBorders = False
        Me.lbOrdemItem.StylePriority.UseFont = False
        Me.lbOrdemItem.StylePriority.UsePadding = False
        Me.lbOrdemItem.StylePriority.UseTextAlignment = False
        Me.lbOrdemItem.Tag = "OrdemItem"
        Me.lbOrdemItem.Text = "Item"
        Me.lbOrdemItem.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbDescricaoProduto
        '
        Me.lbDescricaoProduto.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbDescricaoProduto.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbDescricaoProduto.Dpi = 254.0!
        Me.lbDescricaoProduto.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDescricaoProduto.LocationFloat = New DevExpress.Utils.PointFloat(54.29562!, 0!)
        Me.lbDescricaoProduto.Name = "lbDescricaoProduto"
        Me.lbDescricaoProduto.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbDescricaoProduto.SizeF = New System.Drawing.SizeF(640.0241!, 32.12983!)
        Me.lbDescricaoProduto.StylePriority.UseBorderDashStyle = False
        Me.lbDescricaoProduto.StylePriority.UseBorders = False
        Me.lbDescricaoProduto.StylePriority.UseFont = False
        Me.lbDescricaoProduto.StylePriority.UsePadding = False
        Me.lbDescricaoProduto.StylePriority.UseTextAlignment = False
        Me.lbDescricaoProduto.Tag = "DescricaoProduto"
        Me.lbDescricaoProduto.Text = "DescricaoProduto"
        Me.lbDescricaoProduto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbCodDigitado
        '
        Me.lbCodDigitado.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbCodDigitado.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbCodDigitado.CanGrow = False
        Me.lbCodDigitado.Dpi = 254.0!
        Me.lbCodDigitado.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCodDigitado.LocationFloat = New DevExpress.Utils.PointFloat(0.0007453331!, 32.12982!)
        Me.lbCodDigitado.Name = "lbCodDigitado"
        Me.lbCodDigitado.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbCodDigitado.SizeF = New System.Drawing.SizeF(179.1029!, 29.84502!)
        Me.lbCodDigitado.StylePriority.UseBorderDashStyle = False
        Me.lbCodDigitado.StylePriority.UseBorders = False
        Me.lbCodDigitado.StylePriority.UseFont = False
        Me.lbCodDigitado.StylePriority.UsePadding = False
        Me.lbCodDigitado.StylePriority.UseTextAlignment = False
        Me.lbCodDigitado.Tag = "CodDigitado"
        Me.lbCodDigitado.Text = "CodDigitado"
        Me.lbCodDigitado.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbQuantidade
        '
        Me.lbQuantidade.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbQuantidade.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbQuantidade.CanGrow = False
        Me.lbQuantidade.Dpi = 254.0!
        Me.lbQuantidade.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbQuantidade.LocationFloat = New DevExpress.Utils.PointFloat(179.1037!, 32.12981!)
        Me.lbQuantidade.Name = "lbQuantidade"
        Me.lbQuantidade.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbQuantidade.SizeF = New System.Drawing.SizeF(133.3963!, 29.84504!)
        Me.lbQuantidade.StylePriority.UseBorderDashStyle = False
        Me.lbQuantidade.StylePriority.UseBorders = False
        Me.lbQuantidade.StylePriority.UseFont = False
        Me.lbQuantidade.StylePriority.UsePadding = False
        Me.lbQuantidade.StylePriority.UseTextAlignment = False
        Me.lbQuantidade.Tag = "Quantidade|###,###.###"
        Me.lbQuantidade.Text = "Quantidade"
        Me.lbQuantidade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbUnidadeSaida
        '
        Me.lbUnidadeSaida.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbUnidadeSaida.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbUnidadeSaida.CanGrow = False
        Me.lbUnidadeSaida.Dpi = 254.0!
        Me.lbUnidadeSaida.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbUnidadeSaida.LocationFloat = New DevExpress.Utils.PointFloat(312.5!, 32.12981!)
        Me.lbUnidadeSaida.Name = "lbUnidadeSaida"
        Me.lbUnidadeSaida.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbUnidadeSaida.SizeF = New System.Drawing.SizeF(79.17099!, 29.84504!)
        Me.lbUnidadeSaida.StylePriority.UseBorderDashStyle = False
        Me.lbUnidadeSaida.StylePriority.UseBorders = False
        Me.lbUnidadeSaida.StylePriority.UseFont = False
        Me.lbUnidadeSaida.StylePriority.UsePadding = False
        Me.lbUnidadeSaida.StylePriority.UseTextAlignment = False
        Me.lbUnidadeSaida.Tag = "UnidadeSaida"
        Me.lbUnidadeSaida.Text = "UnidadeSaida"
        Me.lbUnidadeSaida.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbPrecoUnitario
        '
        Me.lbPrecoUnitario.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbPrecoUnitario.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbPrecoUnitario.CanGrow = False
        Me.lbPrecoUnitario.Dpi = 254.0!
        Me.lbPrecoUnitario.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbPrecoUnitario.LocationFloat = New DevExpress.Utils.PointFloat(405.5!, 32.12981!)
        Me.lbPrecoUnitario.Name = "lbPrecoUnitario"
        Me.lbPrecoUnitario.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbPrecoUnitario.SizeF = New System.Drawing.SizeF(123.1251!, 29.84504!)
        Me.lbPrecoUnitario.StylePriority.UseBorderDashStyle = False
        Me.lbPrecoUnitario.StylePriority.UseBorders = False
        Me.lbPrecoUnitario.StylePriority.UseFont = False
        Me.lbPrecoUnitario.StylePriority.UsePadding = False
        Me.lbPrecoUnitario.StylePriority.UseTextAlignment = False
        Me.lbPrecoUnitario.Tag = "PrecoUnitario|###,##0.00"
        Me.lbPrecoUnitario.Text = "PrecoUnitario"
        Me.lbPrecoUnitario.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbTotalProduto
        '
        Me.lbTotalProduto.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbTotalProduto.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbTotalProduto.CanGrow = False
        Me.lbTotalProduto.Dpi = 254.0!
        Me.lbTotalProduto.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalProduto.LocationFloat = New DevExpress.Utils.PointFloat(528.6252!, 32.12983!)
        Me.lbTotalProduto.Name = "lbTotalProduto"
        Me.lbTotalProduto.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbTotalProduto.SizeF = New System.Drawing.SizeF(155.3749!, 29.84504!)
        Me.lbTotalProduto.StylePriority.UseBorderDashStyle = False
        Me.lbTotalProduto.StylePriority.UseBorders = False
        Me.lbTotalProduto.StylePriority.UseFont = False
        Me.lbTotalProduto.StylePriority.UsePadding = False
        Me.lbTotalProduto.StylePriority.UseTextAlignment = False
        Me.lbTotalProduto.Tag = "TotalProduto|###,##0.00"
        Me.lbTotalProduto.Text = "TotalProduto"
        Me.lbTotalProduto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLine2
        '
        Me.XrLine2.Dpi = 254.0!
        Me.XrLine2.LineWidth = 3
        Me.XrLine2.LocationFloat = New DevExpress.Utils.PointFloat(0!, 119.9751!)
        Me.XrLine2.Name = "XrLine2"
        Me.XrLine2.SizeF = New System.Drawing.SizeF(699.9994!, 5.0!)
        '
        'TopMargin
        '
        Me.TopMargin.Dpi = 254.0!
        Me.TopMargin.HeightF = 17.0!
        Me.TopMargin.Name = "TopMargin"
        Me.TopMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'BottomMargin
        '
        Me.BottomMargin.Dpi = 254.0!
        Me.BottomMargin.HeightF = 0!
        Me.BottomMargin.Name = "BottomMargin"
        Me.BottomMargin.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine6, Me.XrLabel47, Me.XrLabel46, Me.XrLabel45, Me.XrLabel48})
        Me.ReportFooter.Dpi = 254.0!
        Me.ReportFooter.HeightF = 47.47418!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'XrLine6
        '
        Me.XrLine6.Dpi = 254.0!
        Me.XrLine6.LineWidth = 3
        Me.XrLine6.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLine6.Name = "XrLine6"
        Me.XrLine6.SizeF = New System.Drawing.SizeF(713.8291!, 17.86417!)
        '
        'XrLabel47
        '
        Me.XrLabel47.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel47.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel47.CanGrow = False
        Me.XrLabel47.Dpi = 254.0!
        Me.XrLabel47.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel47.LocationFloat = New DevExpress.Utils.PointFloat(487.8891!, 17.86398!)
        Me.XrLabel47.Name = "XrLabel47"
        Me.XrLabel47.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel47.SizeF = New System.Drawing.SizeF(140.9866!, 29.6102!)
        Me.XrLabel47.StylePriority.UseBorderDashStyle = False
        Me.XrLabel47.StylePriority.UseBorders = False
        Me.XrLabel47.StylePriority.UseFont = False
        Me.XrLabel47.StylePriority.UsePadding = False
        Me.XrLabel47.StylePriority.UseTextAlignment = False
        Me.XrLabel47.Text = "Versão XML:  "
        Me.XrLabel47.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrLabel47.WordWrap = False
        '
        'XrLabel46
        '
        Me.XrLabel46.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel46.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel46.CanGrow = False
        Me.XrLabel46.Dpi = 254.0!
        Me.XrLabel46.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel46.LocationFloat = New DevExpress.Utils.PointFloat(148.8927!, 17.8641!)
        Me.XrLabel46.Name = "XrLabel46"
        Me.XrLabel46.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel46.SizeF = New System.Drawing.SizeF(189.0216!, 29.61008!)
        Me.XrLabel46.StylePriority.UseBorderDashStyle = False
        Me.XrLabel46.StylePriority.UseBorders = False
        Me.XrLabel46.StylePriority.UseFont = False
        Me.XrLabel46.StylePriority.UsePadding = False
        Me.XrLabel46.StylePriority.UseTextAlignment = False
        Me.XrLabel46.Tag = "TipoAmbienteDescricao"
        Me.XrLabel46.Text = "Homologação"
        Me.XrLabel46.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel46.WordWrap = False
        '
        'XrLabel45
        '
        Me.XrLabel45.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel45.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel45.CanGrow = False
        Me.XrLabel45.Dpi = 254.0!
        Me.XrLabel45.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel45.LocationFloat = New DevExpress.Utils.PointFloat(0!, 17.86417!)
        Me.XrLabel45.Name = "XrLabel45"
        Me.XrLabel45.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel45.SizeF = New System.Drawing.SizeF(141.8927!, 29.61001!)
        Me.XrLabel45.StylePriority.UseBorderDashStyle = False
        Me.XrLabel45.StylePriority.UseBorders = False
        Me.XrLabel45.StylePriority.UseFont = False
        Me.XrLabel45.StylePriority.UsePadding = False
        Me.XrLabel45.StylePriority.UseTextAlignment = False
        Me.XrLabel45.Text = "Ambiente de"
        Me.XrLabel45.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel45.WordWrap = False
        '
        'XrLabel48
        '
        Me.XrLabel48.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel48.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel48.CanGrow = False
        Me.XrLabel48.Dpi = 254.0!
        Me.XrLabel48.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel48.LocationFloat = New DevExpress.Utils.PointFloat(633.0518!, 17.86398!)
        Me.XrLabel48.Name = "XrLabel48"
        Me.XrLabel48.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel48.SizeF = New System.Drawing.SizeF(61.26788!, 29.6101!)
        Me.XrLabel48.StylePriority.UseBorderDashStyle = False
        Me.XrLabel48.StylePriority.UseBorders = False
        Me.XrLabel48.StylePriority.UseFont = False
        Me.XrLabel48.StylePriority.UsePadding = False
        Me.XrLabel48.StylePriority.UseTextAlignment = False
        Me.XrLabel48.Tag = "VersaoXML"
        Me.XrLabel48.Text = "3.10"
        Me.XrLabel48.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrLabel48.WordWrap = False
        '
        'GroupFooter1
        '
        Me.GroupFooter1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel8, Me.XrLabel7, Me.lbSubTotal, Me.lbOutrasDespesas, Me.lbValor, Me.lbACRESCIMOS, Me.lbDESCONTOS, Me.lbTotalDesconto, Me.lbValorNota, Me.lbTotalItens, Me.lbQTDTOTALDEITENS, Me.lbVALORAPAGAR, Me.XrLine1})
        Me.GroupFooter1.Dpi = 254.0!
        Me.GroupFooter1.HeightF = 184.1!
        Me.GroupFooter1.KeepTogether = True
        Me.GroupFooter1.Name = "GroupFooter1"
        '
        'XrLabel8
        '
        Me.XrLabel8.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel8.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel8.CanGrow = False
        Me.XrLabel8.Dpi = 254.0!
        Me.XrLabel8.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel8.LocationFloat = New DevExpress.Utils.PointFloat(541.1586!, 124.4!)
        Me.XrLabel8.Name = "XrLabel8"
        Me.XrLabel8.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel8.SizeF = New System.Drawing.SizeF(142.8419!, 29.84998!)
        Me.XrLabel8.StylePriority.UseBorderDashStyle = False
        Me.XrLabel8.StylePriority.UseBorders = False
        Me.XrLabel8.StylePriority.UseFont = False
        Me.XrLabel8.StylePriority.UsePadding = False
        Me.XrLabel8.StylePriority.UseTextAlignment = False
        Me.XrLabel8.Tag = "ValorFrete|###,##0.00"
        Me.XrLabel8.Text = "ValorFrete"
        Me.XrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'XrLabel7
        '
        Me.XrLabel7.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel7.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel7.CanGrow = False
        Me.XrLabel7.Dpi = 254.0!
        Me.XrLabel7.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel7.LocationFloat = New DevExpress.Utils.PointFloat(0!, 124.4!)
        Me.XrLabel7.Name = "XrLabel7"
        Me.XrLabel7.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel7.SizeF = New System.Drawing.SizeF(262.9209!, 29.85001!)
        Me.XrLabel7.StylePriority.UseBorderDashStyle = False
        Me.XrLabel7.StylePriority.UseBorders = False
        Me.XrLabel7.StylePriority.UseFont = False
        Me.XrLabel7.StylePriority.UsePadding = False
        Me.XrLabel7.StylePriority.UseTextAlignment = False
        Me.XrLabel7.Text = "FRETE R$"
        Me.XrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbSubTotal
        '
        Me.lbSubTotal.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbSubTotal.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbSubTotal.CanGrow = False
        Me.lbSubTotal.Dpi = 254.0!
        Me.lbSubTotal.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbSubTotal.LocationFloat = New DevExpress.Utils.PointFloat(541.158!, 34.85!)
        Me.lbSubTotal.Name = "lbSubTotal"
        Me.lbSubTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbSubTotal.SizeF = New System.Drawing.SizeF(142.8421!, 29.84999!)
        Me.lbSubTotal.StylePriority.UseBorderDashStyle = False
        Me.lbSubTotal.StylePriority.UseBorders = False
        Me.lbSubTotal.StylePriority.UseFont = False
        Me.lbSubTotal.StylePriority.UsePadding = False
        Me.lbSubTotal.StylePriority.UseTextAlignment = False
        Me.lbSubTotal.Tag = "Subtotal|###,##0.00"
        Me.lbSubTotal.Text = "Subtotal"
        Me.lbSubTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbOutrasDespesas
        '
        Me.lbOutrasDespesas.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbOutrasDespesas.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbOutrasDespesas.CanGrow = False
        Me.lbOutrasDespesas.Dpi = 254.0!
        Me.lbOutrasDespesas.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbOutrasDespesas.LocationFloat = New DevExpress.Utils.PointFloat(541.158!, 64.69999!)
        Me.lbOutrasDespesas.Name = "lbOutrasDespesas"
        Me.lbOutrasDespesas.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbOutrasDespesas.SizeF = New System.Drawing.SizeF(142.8419!, 29.84999!)
        Me.lbOutrasDespesas.StylePriority.UseBorderDashStyle = False
        Me.lbOutrasDespesas.StylePriority.UseBorders = False
        Me.lbOutrasDespesas.StylePriority.UseFont = False
        Me.lbOutrasDespesas.StylePriority.UsePadding = False
        Me.lbOutrasDespesas.StylePriority.UseTextAlignment = False
        Me.lbOutrasDespesas.Tag = "ValorAcrescimo|###,##0.00"
        Me.lbOutrasDespesas.Text = "TotalAcréscimo"
        Me.lbOutrasDespesas.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbValor
        '
        Me.lbValor.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbValor.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbValor.CanGrow = False
        Me.lbValor.Dpi = 254.0!
        Me.lbValor.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbValor.LocationFloat = New DevExpress.Utils.PointFloat(0.00025177!, 34.84997!)
        Me.lbValor.Name = "lbValor"
        Me.lbValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbValor.SizeF = New System.Drawing.SizeF(262.9209!, 29.85001!)
        Me.lbValor.StylePriority.UseBorderDashStyle = False
        Me.lbValor.StylePriority.UseBorders = False
        Me.lbValor.StylePriority.UseFont = False
        Me.lbValor.StylePriority.UsePadding = False
        Me.lbValor.StylePriority.UseTextAlignment = False
        Me.lbValor.Text = "VALOR TOTAL R$"
        Me.lbValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbACRESCIMOS
        '
        Me.lbACRESCIMOS.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbACRESCIMOS.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbACRESCIMOS.CanGrow = False
        Me.lbACRESCIMOS.Dpi = 254.0!
        Me.lbACRESCIMOS.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbACRESCIMOS.LocationFloat = New DevExpress.Utils.PointFloat(0.00025177!, 64.69997!)
        Me.lbACRESCIMOS.Name = "lbACRESCIMOS"
        Me.lbACRESCIMOS.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbACRESCIMOS.SizeF = New System.Drawing.SizeF(262.9209!, 29.85001!)
        Me.lbACRESCIMOS.StylePriority.UseBorderDashStyle = False
        Me.lbACRESCIMOS.StylePriority.UseBorders = False
        Me.lbACRESCIMOS.StylePriority.UseFont = False
        Me.lbACRESCIMOS.StylePriority.UsePadding = False
        Me.lbACRESCIMOS.StylePriority.UseTextAlignment = False
        Me.lbACRESCIMOS.Text = "ACRÉSCIMOS R$"
        Me.lbACRESCIMOS.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbDESCONTOS
        '
        Me.lbDESCONTOS.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbDESCONTOS.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbDESCONTOS.CanGrow = False
        Me.lbDESCONTOS.Dpi = 254.0!
        Me.lbDESCONTOS.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDESCONTOS.LocationFloat = New DevExpress.Utils.PointFloat(0.00025177!, 94.54998!)
        Me.lbDESCONTOS.Name = "lbDESCONTOS"
        Me.lbDESCONTOS.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbDESCONTOS.SizeF = New System.Drawing.SizeF(262.9209!, 29.85001!)
        Me.lbDESCONTOS.StylePriority.UseBorderDashStyle = False
        Me.lbDESCONTOS.StylePriority.UseBorders = False
        Me.lbDESCONTOS.StylePriority.UseFont = False
        Me.lbDESCONTOS.StylePriority.UsePadding = False
        Me.lbDESCONTOS.StylePriority.UseTextAlignment = False
        Me.lbDESCONTOS.Text = "DESCONTOS R$"
        Me.lbDESCONTOS.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbTotalDesconto
        '
        Me.lbTotalDesconto.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbTotalDesconto.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbTotalDesconto.CanGrow = False
        Me.lbTotalDesconto.Dpi = 254.0!
        Me.lbTotalDesconto.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalDesconto.LocationFloat = New DevExpress.Utils.PointFloat(541.158!, 94.54998!)
        Me.lbTotalDesconto.Name = "lbTotalDesconto"
        Me.lbTotalDesconto.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbTotalDesconto.SizeF = New System.Drawing.SizeF(142.8419!, 29.84998!)
        Me.lbTotalDesconto.StylePriority.UseBorderDashStyle = False
        Me.lbTotalDesconto.StylePriority.UseBorders = False
        Me.lbTotalDesconto.StylePriority.UseFont = False
        Me.lbTotalDesconto.StylePriority.UsePadding = False
        Me.lbTotalDesconto.StylePriority.UseTextAlignment = False
        Me.lbTotalDesconto.Tag = "TotalDesconto|###,##0.00"
        Me.lbTotalDesconto.Text = "TotalDesconto"
        Me.lbTotalDesconto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbValorNota
        '
        Me.lbValorNota.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbValorNota.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbValorNota.CanGrow = False
        Me.lbValorNota.Dpi = 254.0!
        Me.lbValorNota.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbValorNota.LocationFloat = New DevExpress.Utils.PointFloat(457.6336!, 154.25!)
        Me.lbValorNota.Name = "lbValorNota"
        Me.lbValorNota.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbValorNota.SizeF = New System.Drawing.SizeF(226.3661!, 29.85002!)
        Me.lbValorNota.StylePriority.UseBorderDashStyle = False
        Me.lbValorNota.StylePriority.UseBorders = False
        Me.lbValorNota.StylePriority.UseFont = False
        Me.lbValorNota.StylePriority.UsePadding = False
        Me.lbValorNota.StylePriority.UseTextAlignment = False
        Me.lbValorNota.Tag = "ValorNota|###,##0.00"
        Me.lbValorNota.Text = "ValorNota"
        Me.lbValorNota.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbTotalItens
        '
        Me.lbTotalItens.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbTotalItens.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbTotalItens.CanGrow = False
        Me.lbTotalItens.Dpi = 254.0!
        Me.lbTotalItens.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbTotalItens.LocationFloat = New DevExpress.Utils.PointFloat(541.1584!, 5.00001!)
        Me.lbTotalItens.Name = "lbTotalItens"
        Me.lbTotalItens.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbTotalItens.SizeF = New System.Drawing.SizeF(142.8419!, 29.84997!)
        Me.lbTotalItens.StylePriority.UseBorderDashStyle = False
        Me.lbTotalItens.StylePriority.UseBorders = False
        Me.lbTotalItens.StylePriority.UseFont = False
        Me.lbTotalItens.StylePriority.UsePadding = False
        Me.lbTotalItens.StylePriority.UseTextAlignment = False
        Me.lbTotalItens.Tag = "TotalItens"
        Me.lbTotalItens.Text = "TotalItens"
        Me.lbTotalItens.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbQTDTOTALDEITENS
        '
        Me.lbQTDTOTALDEITENS.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbQTDTOTALDEITENS.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbQTDTOTALDEITENS.CanGrow = False
        Me.lbQTDTOTALDEITENS.Dpi = 254.0!
        Me.lbQTDTOTALDEITENS.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbQTDTOTALDEITENS.LocationFloat = New DevExpress.Utils.PointFloat(0.0002369673!, 5.00001!)
        Me.lbQTDTOTALDEITENS.Name = "lbQTDTOTALDEITENS"
        Me.lbQTDTOTALDEITENS.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbQTDTOTALDEITENS.SizeF = New System.Drawing.SizeF(316.6726!, 29.85!)
        Me.lbQTDTOTALDEITENS.StylePriority.UseBorderDashStyle = False
        Me.lbQTDTOTALDEITENS.StylePriority.UseBorders = False
        Me.lbQTDTOTALDEITENS.StylePriority.UseFont = False
        Me.lbQTDTOTALDEITENS.StylePriority.UsePadding = False
        Me.lbQTDTOTALDEITENS.StylePriority.UseTextAlignment = False
        Me.lbQTDTOTALDEITENS.Text = "QTD. TOTAL DE ITENS"
        Me.lbQTDTOTALDEITENS.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'lbVALORAPAGAR
        '
        Me.lbVALORAPAGAR.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbVALORAPAGAR.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbVALORAPAGAR.CanGrow = False
        Me.lbVALORAPAGAR.Dpi = 254.0!
        Me.lbVALORAPAGAR.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbVALORAPAGAR.LocationFloat = New DevExpress.Utils.PointFloat(0.0002369673!, 154.25!)
        Me.lbVALORAPAGAR.Name = "lbVALORAPAGAR"
        Me.lbVALORAPAGAR.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbVALORAPAGAR.SizeF = New System.Drawing.SizeF(287.4998!, 29.85002!)
        Me.lbVALORAPAGAR.StylePriority.UseBorderDashStyle = False
        Me.lbVALORAPAGAR.StylePriority.UseBorders = False
        Me.lbVALORAPAGAR.StylePriority.UseFont = False
        Me.lbVALORAPAGAR.StylePriority.UsePadding = False
        Me.lbVALORAPAGAR.StylePriority.UseTextAlignment = False
        Me.lbVALORAPAGAR.Text = "VALOR A PAGAR R$"
        Me.lbVALORAPAGAR.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLine1
        '
        Me.XrLine1.Dpi = 254.0!
        Me.XrLine1.LineWidth = 3
        Me.XrLine1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLine1.Name = "XrLine1"
        Me.XrLine1.SizeF = New System.Drawing.SizeF(700.0!, 5.0!)
        '
        'GroupFooter2
        '
        Me.GroupFooter2.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel23})
        Me.GroupFooter2.Dpi = 254.0!
        Me.GroupFooter2.HeightF = 29.61001!
        Me.GroupFooter2.Level = 2
        Me.GroupFooter2.Name = "GroupFooter2"
        '
        'XrLabel23
        '
        Me.XrLabel23.CanGrow = False
        Me.XrLabel23.Dpi = 254.0!
        Me.XrLabel23.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel23.LocationFloat = New DevExpress.Utils.PointFloat(0.0004404241!, 0!)
        Me.XrLabel23.Name = "XrLabel23"
        Me.XrLabel23.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel23.SizeF = New System.Drawing.SizeF(699.9996!, 29.61001!)
        Me.XrLabel23.StylePriority.UseFont = False
        Me.XrLabel23.StylePriority.UsePadding = False
        Me.XrLabel23.StylePriority.UseTextAlignment = False
        Me.XrLabel23.Text = "EMITIDA EM AMBIENTE DE HOMOLOGAÇÃO - SEM VALOR FISCAL"
        Me.XrLabel23.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel23.WordWrap = False
        '
        'FormattingRule1
        '
        Me.FormattingRule1.Name = "FormattingRule1"
        '
        'GroupFooter3
        '
        Me.GroupFooter3.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine4, Me.XrLabel32, Me.XrLabel33, Me.XrLabel35})
        Me.GroupFooter3.Dpi = 254.0!
        Me.GroupFooter3.HeightF = 98.39044!
        Me.GroupFooter3.KeepTogether = True
        Me.GroupFooter3.Level = 3
        Me.GroupFooter3.Name = "GroupFooter3"
        '
        'XrLine4
        '
        Me.XrLine4.Dpi = 254.0!
        Me.XrLine4.LineWidth = 3
        Me.XrLine4.LocationFloat = New DevExpress.Utils.PointFloat(0.0007344307!, 88.83017!)
        Me.XrLine4.Name = "XrLine4"
        Me.XrLine4.SizeF = New System.Drawing.SizeF(699.9994!, 5.0!)
        '
        'XrLabel32
        '
        Me.XrLabel32.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel32.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel32.CanGrow = False
        Me.XrLabel32.Dpi = 254.0!
        Me.XrLabel32.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel32.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel32.Name = "XrLabel32"
        Me.XrLabel32.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel32.SizeF = New System.Drawing.SizeF(694.3196!, 29.61001!)
        Me.XrLabel32.StylePriority.UseBorderDashStyle = False
        Me.XrLabel32.StylePriority.UseBorders = False
        Me.XrLabel32.StylePriority.UseFont = False
        Me.XrLabel32.StylePriority.UsePadding = False
        Me.XrLabel32.StylePriority.UseTextAlignment = False
        Me.XrLabel32.Text = "Consulte pela Chave de Acesso em:"
        Me.XrLabel32.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel32.WordWrap = False
        '
        'XrLabel33
        '
        Me.XrLabel33.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel33.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel33.CanGrow = False
        Me.XrLabel33.Dpi = 254.0!
        Me.XrLabel33.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel33.LocationFloat = New DevExpress.Utils.PointFloat(0!, 29.60995!)
        Me.XrLabel33.Name = "XrLabel33"
        Me.XrLabel33.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel33.SizeF = New System.Drawing.SizeF(683.9999!, 29.61014!)
        Me.XrLabel33.StylePriority.UseBorderDashStyle = False
        Me.XrLabel33.StylePriority.UseBorders = False
        Me.XrLabel33.StylePriority.UseFont = False
        Me.XrLabel33.StylePriority.UsePadding = False
        Me.XrLabel33.StylePriority.UseTextAlignment = False
        Me.XrLabel33.Tag = "URLConsulta"
        Me.XrLabel33.Text = "http://nfce.fazenda.rj.gov.br/consulta"
        Me.XrLabel33.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel33.WordWrap = False
        '
        'XrLabel35
        '
        Me.XrLabel35.CanGrow = False
        Me.XrLabel35.Dpi = 254.0!
        Me.XrLabel35.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel35.LocationFloat = New DevExpress.Utils.PointFloat(0.0007304458!, 59.2202!)
        Me.XrLabel35.Name = "XrLabel35"
        Me.XrLabel35.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel35.SizeF = New System.Drawing.SizeF(683.9991!, 29.60995!)
        Me.XrLabel35.StylePriority.UseFont = False
        Me.XrLabel35.StylePriority.UsePadding = False
        Me.XrLabel35.StylePriority.UseTextAlignment = False
        Me.XrLabel35.Tag = "ChaveAcessoFormatada"
        Me.XrLabel35.Text = "ChaveAcessoFormatada"
        Me.XrLabel35.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel35.WordWrap = False
        '
        'GroupFooter4
        '
        Me.GroupFooter4.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel6, Me.XrLabel5, Me.XrLabel36, Me.lbCpf, Me.XrLabel39})
        Me.GroupFooter4.Dpi = 254.0!
        Me.GroupFooter4.HeightF = 103.773!
        Me.GroupFooter4.KeepTogether = True
        Me.GroupFooter4.Level = 5
        Me.GroupFooter4.Name = "GroupFooter4"
        '
        'XrLabel6
        '
        Me.XrLabel6.CanGrow = False
        Me.XrLabel6.Dpi = 254.0!
        Me.XrLabel6.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel6.LocationFloat = New DevExpress.Utils.PointFloat(294.937!, 36.80996!)
        Me.XrLabel6.Name = "XrLabel6"
        Me.XrLabel6.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel6.SizeF = New System.Drawing.SizeF(55.06299!, 36.80996!)
        Me.XrLabel6.StylePriority.UseFont = False
        Me.XrLabel6.StylePriority.UsePadding = False
        Me.XrLabel6.StylePriority.UseTextAlignment = False
        Me.XrLabel6.Text = "IE:"
        Me.XrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel6.Visible = False
        Me.XrLabel6.WordWrap = False
        '
        'XrLabel5
        '
        Me.XrLabel5.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel5.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel5.CanGrow = False
        Me.XrLabel5.Dpi = 254.0!
        Me.XrLabel5.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel5.LocationFloat = New DevExpress.Utils.PointFloat(350.0!, 36.80996!)
        Me.XrLabel5.Name = "XrLabel5"
        Me.XrLabel5.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel5.SizeF = New System.Drawing.SizeF(236.6262!, 36.80996!)
        Me.XrLabel5.StylePriority.UseBorderDashStyle = False
        Me.XrLabel5.StylePriority.UseBorders = False
        Me.XrLabel5.StylePriority.UseFont = False
        Me.XrLabel5.StylePriority.UsePadding = False
        Me.XrLabel5.StylePriority.UseTextAlignment = False
        Me.XrLabel5.Tag = "Inscricao_RGCliente"
        Me.XrLabel5.Text = "23456778901234"
        Me.XrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel5.Visible = False
        Me.XrLabel5.WordWrap = False
        '
        'XrLabel36
        '
        Me.XrLabel36.CanGrow = False
        Me.XrLabel36.Dpi = 254.0!
        Me.XrLabel36.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel36.LocationFloat = New DevExpress.Utils.PointFloat(105.4673!, 0!)
        Me.XrLabel36.Name = "XrLabel36"
        Me.XrLabel36.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel36.SizeF = New System.Drawing.SizeF(169.3847!, 36.80995!)
        Me.XrLabel36.StylePriority.UseFont = False
        Me.XrLabel36.StylePriority.UsePadding = False
        Me.XrLabel36.StylePriority.UseTextAlignment = False
        Me.XrLabel36.Text = "CONSUMIDOR"
        Me.XrLabel36.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel36.WordWrap = False
        '
        'lbCpf
        '
        Me.lbCpf.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbCpf.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbCpf.CanGrow = False
        Me.lbCpf.Dpi = 254.0!
        Me.lbCpf.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCpf.LocationFloat = New DevExpress.Utils.PointFloat(274.852!, 0!)
        Me.lbCpf.Name = "lbCpf"
        Me.lbCpf.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbCpf.SizeF = New System.Drawing.SizeF(311.7742!, 36.80995!)
        Me.lbCpf.StylePriority.UseBorderDashStyle = False
        Me.lbCpf.StylePriority.UseBorders = False
        Me.lbCpf.StylePriority.UseFont = False
        Me.lbCpf.StylePriority.UsePadding = False
        Me.lbCpf.StylePriority.UseTextAlignment = False
        Me.lbCpf.Tag = "CaptionCPF"
        Me.lbCpf.Text = "CNPJ: 123456778901234"
        Me.lbCpf.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.lbCpf.WordWrap = False
        '
        'XrLabel39
        '
        Me.XrLabel39.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel39.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel39.Dpi = 254.0!
        Me.XrLabel39.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel39.LocationFloat = New DevExpress.Utils.PointFloat(0!, 74.16295!)
        Me.XrLabel39.Name = "XrLabel39"
        Me.XrLabel39.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel39.SizeF = New System.Drawing.SizeF(694.3196!, 29.61002!)
        Me.XrLabel39.StylePriority.UseBorderDashStyle = False
        Me.XrLabel39.StylePriority.UseBorders = False
        Me.XrLabel39.StylePriority.UseFont = False
        Me.XrLabel39.StylePriority.UsePadding = False
        Me.XrLabel39.StylePriority.UseTextAlignment = False
        Me.XrLabel39.Tag = "NomeCliente"
        Me.XrLabel39.Text = "RAZÃO SOCIAL"
        Me.XrLabel39.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'GroupFooter5
        '
        Me.GroupFooter5.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel13})
        Me.GroupFooter5.Dpi = 254.0!
        Me.GroupFooter5.HeightF = 37.00002!
        Me.GroupFooter5.KeepTogether = True
        Me.GroupFooter5.Level = 4
        Me.GroupFooter5.Name = "GroupFooter5"
        '
        'XrLabel13
        '
        Me.XrLabel13.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel13.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel13.CanGrow = False
        Me.XrLabel13.Dpi = 254.0!
        Me.XrLabel13.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel13.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel13.Name = "XrLabel13"
        Me.XrLabel13.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel13.SizeF = New System.Drawing.SizeF(700.0!, 36.80995!)
        Me.XrLabel13.StylePriority.UseBorderDashStyle = False
        Me.XrLabel13.StylePriority.UseBorders = False
        Me.XrLabel13.StylePriority.UseFont = False
        Me.XrLabel13.StylePriority.UsePadding = False
        Me.XrLabel13.StylePriority.UseTextAlignment = False
        Me.XrLabel13.Text = "CONSUMIDOR NÃO IDENTIFICADO"
        Me.XrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel13.WordWrap = False
        '
        'GroupFooter6
        '
        Me.GroupFooter6.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine3, Me.xrSubRepFormasPagamento})
        Me.GroupFooter6.Dpi = 254.0!
        Me.GroupFooter6.HeightF = 40.69322!
        Me.GroupFooter6.KeepTogether = True
        Me.GroupFooter6.Level = 1
        Me.GroupFooter6.Name = "GroupFooter6"
        '
        'XrLine3
        '
        Me.XrLine3.Dpi = 254.0!
        Me.XrLine3.LineWidth = 3
        Me.XrLine3.LocationFloat = New DevExpress.Utils.PointFloat(0!, 34.93282!)
        Me.XrLine3.Name = "XrLine3"
        Me.XrLine3.SizeF = New System.Drawing.SizeF(700.0!, 5.0!)
        '
        'xrSubRepFormasPagamento
        '
        Me.xrSubRepFormasPagamento.Dpi = 254.0!
        Me.xrSubRepFormasPagamento.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrSubRepFormasPagamento.Name = "xrSubRepFormasPagamento"
        Me.xrSubRepFormasPagamento.SizeF = New System.Drawing.SizeF(700.0!, 33.93282!)
        '
        'ReportHeader
        '
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine5, Me.XrLabel3, Me.XrLabel4, Me.XrLabel1, Me.XrLabel12, Me.pbLogoPrestador, Me.XrLabel9, Me.XrLabel11, Me.XrLabel10, Me.XrLabel14})
        Me.ReportHeader.Dpi = 254.0!
        Me.ReportHeader.HeightF = 215.0975!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'XrLine5
        '
        Me.XrLine5.Dpi = 254.0!
        Me.XrLine5.LineWidth = 3
        Me.XrLine5.LocationFloat = New DevExpress.Utils.PointFloat(0!, 168.0124!)
        Me.XrLine5.Name = "XrLine5"
        Me.XrLine5.SizeF = New System.Drawing.SizeF(699.9994!, 17.46582!)
        '
        'XrLabel3
        '
        Me.XrLabel3.CanGrow = False
        Me.XrLabel3.Dpi = 254.0!
        Me.XrLabel3.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel3.LocationFloat = New DevExpress.Utils.PointFloat(140.4765!, 142.877!)
        Me.XrLabel3.Name = "XrLabel3"
        Me.XrLabel3.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel3.SizeF = New System.Drawing.SizeF(109.5235!, 25.13542!)
        Me.XrLabel3.StylePriority.UseFont = False
        Me.XrLabel3.StylePriority.UsePadding = False
        Me.XrLabel3.StylePriority.UseTextAlignment = False
        Me.XrLabel3.Text = "Telefone:"
        Me.XrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel4
        '
        Me.XrLabel4.CanGrow = False
        Me.XrLabel4.Dpi = 254.0!
        Me.XrLabel4.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel4.LocationFloat = New DevExpress.Utils.PointFloat(250.0!, 142.8769!)
        Me.XrLabel4.Name = "XrLabel4"
        Me.XrLabel4.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel4.SizeF = New System.Drawing.SizeF(444.3195!, 25.13546!)
        Me.XrLabel4.StylePriority.UseFont = False
        Me.XrLabel4.StylePriority.UsePadding = False
        Me.XrLabel4.StylePriority.UseTextAlignment = False
        Me.XrLabel4.Tag = "TelefoneEmpresa"
        Me.XrLabel4.Text = "(32) 3214-3214"
        Me.XrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel1
        '
        Me.XrLabel1.CanGrow = False
        Me.XrLabel1.Dpi = 254.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.3!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0.0007382807!, 185.4782!)
        Me.XrLabel1.Multiline = True
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(694.319!, 29.61931!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UsePadding = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "Documento Auxiliar de Nota Fiscal de Consumidor Eletrônica"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel12
        '
        Me.XrLabel12.CanGrow = False
        Me.XrLabel12.Dpi = 254.0!
        Me.XrLabel12.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel12.LocationFloat = New DevExpress.Utils.PointFloat(140.4765!, 51.79156!)
        Me.XrLabel12.Name = "XrLabel12"
        Me.XrLabel12.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel12.SizeF = New System.Drawing.SizeF(553.8432!, 25.13541!)
        Me.XrLabel12.StylePriority.UseFont = False
        Me.XrLabel12.StylePriority.UsePadding = False
        Me.XrLabel12.StylePriority.UseTextAlignment = False
        Me.XrLabel12.Tag = "CaptionInscricaoEstadualEmpresa"
        Me.XrLabel12.Text = "Inscrição Estadual:  xxxxxxx"
        Me.XrLabel12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'pbLogoPrestador
        '
        Me.pbLogoPrestador.Dpi = 254.0!
        Me.pbLogoPrestador.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.pbLogoPrestador.Name = "pbLogoPrestador"
        Me.pbLogoPrestador.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.pbLogoPrestador.SizeF = New System.Drawing.SizeF(140.4758!, 168.0124!)
        Me.pbLogoPrestador.Sizing = DevExpress.XtraPrinting.ImageSizeMode.Squeeze
        Me.pbLogoPrestador.StylePriority.UsePadding = False
        Me.pbLogoPrestador.Tag = "NomeLogotipoDANFE"
        '
        'XrLabel9
        '
        Me.XrLabel9.CanGrow = False
        Me.XrLabel9.Dpi = 254.0!
        Me.XrLabel9.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel9.LocationFloat = New DevExpress.Utils.PointFloat(140.4765!, 0!)
        Me.XrLabel9.Name = "XrLabel9"
        Me.XrLabel9.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel9.SizeF = New System.Drawing.SizeF(553.843!, 26.65616!)
        Me.XrLabel9.StylePriority.UseFont = False
        Me.XrLabel9.StylePriority.UsePadding = False
        Me.XrLabel9.StylePriority.UseTextAlignment = False
        Me.XrLabel9.Tag = "RazaoSocialEmpresa"
        Me.XrLabel9.Text = "CEOsoftware sistemas de informática LTDA"
        Me.XrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'XrLabel11
        '
        Me.XrLabel11.CanGrow = False
        Me.XrLabel11.Dpi = 254.0!
        Me.XrLabel11.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel11.LocationFloat = New DevExpress.Utils.PointFloat(212.8058!, 26.65615!)
        Me.XrLabel11.Name = "XrLabel11"
        Me.XrLabel11.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel11.SizeF = New System.Drawing.SizeF(481.5139!, 25.13546!)
        Me.XrLabel11.StylePriority.UseFont = False
        Me.XrLabel11.StylePriority.UsePadding = False
        Me.XrLabel11.StylePriority.UseTextAlignment = False
        Me.XrLabel11.Tag = "CNPJEmpresa"
        Me.XrLabel11.Text = "31.572.717/0001-31"
        Me.XrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel10
        '
        Me.XrLabel10.CanGrow = False
        Me.XrLabel10.Dpi = 254.0!
        Me.XrLabel10.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel10.LocationFloat = New DevExpress.Utils.PointFloat(140.4765!, 26.65615!)
        Me.XrLabel10.Name = "XrLabel10"
        Me.XrLabel10.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel10.SizeF = New System.Drawing.SizeF(60.22995!, 25.13542!)
        Me.XrLabel10.StylePriority.UseFont = False
        Me.XrLabel10.StylePriority.UsePadding = False
        Me.XrLabel10.StylePriority.UseTextAlignment = False
        Me.XrLabel10.Text = "CNPJ:"
        Me.XrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'XrLabel14
        '
        Me.XrLabel14.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel14.CanGrow = False
        Me.XrLabel14.Dpi = 254.0!
        Me.XrLabel14.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel14.LocationFloat = New DevExpress.Utils.PointFloat(140.4758!, 76.92697!)
        Me.XrLabel14.Name = "XrLabel14"
        Me.XrLabel14.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel14.SizeF = New System.Drawing.SizeF(553.8439!, 65.95!)
        Me.XrLabel14.StylePriority.UseBorders = False
        Me.XrLabel14.StylePriority.UseFont = False
        Me.XrLabel14.StylePriority.UsePadding = False
        Me.XrLabel14.StylePriority.UseTextAlignment = False
        Me.XrLabel14.Tag = "EnderecoCompletoEmpresa"
        Me.XrLabel14.Text = "ENDERECO EMPRESA ENDERECO EMPRESA ENDERECO EMPRESA ENDERECO EMPRESA "
        Me.XrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'XrLabel2
        '
        Me.XrLabel2.CanGrow = False
        Me.XrLabel2.Dpi = 254.0!
        Me.XrLabel2.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!)
        Me.XrLabel2.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel2.Multiline = True
        Me.XrLabel2.Name = "XrLabel2"
        Me.XrLabel2.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel2.SizeF = New System.Drawing.SizeF(694.3196!, 29.61931!)
        Me.XrLabel2.StylePriority.UseFont = False
        Me.XrLabel2.StylePriority.UsePadding = False
        Me.XrLabel2.StylePriority.UseTextAlignment = False
        Me.XrLabel2.Text = "NFC-e não permite aproveitamento de crédito de ICMS"
        Me.XrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lbitem
        '
        Me.lbitem.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbitem.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbitem.CanGrow = False
        Me.lbitem.Dpi = 254.0!
        Me.lbitem.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbitem.LocationFloat = New DevExpress.Utils.PointFloat(0.0001421804!, 55.71538!)
        Me.lbitem.Name = "lbitem"
        Me.lbitem.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbitem.SizeF = New System.Drawing.SizeF(67.79985!, 32.12984!)
        Me.lbitem.StylePriority.UseBorderDashStyle = False
        Me.lbitem.StylePriority.UseBorders = False
        Me.lbitem.StylePriority.UseFont = False
        Me.lbitem.StylePriority.UsePadding = False
        Me.lbitem.StylePriority.UseTextAlignment = False
        Me.lbitem.Text = "Item"
        Me.lbitem.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lbitem.WordWrap = False
        '
        'lbVlTotal
        '
        Me.lbVlTotal.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbVlTotal.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbVlTotal.CanGrow = False
        Me.lbVlTotal.Dpi = 254.0!
        Me.lbVlTotal.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbVlTotal.LocationFloat = New DevExpress.Utils.PointFloat(541.1582!, 87.84531!)
        Me.lbVlTotal.Name = "lbVlTotal"
        Me.lbVlTotal.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbVlTotal.SizeF = New System.Drawing.SizeF(142.8419!, 32.12988!)
        Me.lbVlTotal.StylePriority.UseBorderDashStyle = False
        Me.lbVlTotal.StylePriority.UseBorders = False
        Me.lbVlTotal.StylePriority.UseFont = False
        Me.lbVlTotal.StylePriority.UsePadding = False
        Me.lbVlTotal.StylePriority.UseTextAlignment = False
        Me.lbVlTotal.Text = "Vl. Total"
        Me.lbVlTotal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lbVlTotal.WordWrap = False
        '
        'lbVlUnit
        '
        Me.lbVlUnit.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbVlUnit.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbVlUnit.CanGrow = False
        Me.lbVlUnit.Dpi = 254.0!
        Me.lbVlUnit.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbVlUnit.LocationFloat = New DevExpress.Utils.PointFloat(405.5002!, 87.84532!)
        Me.lbVlUnit.Name = "lbVlUnit"
        Me.lbVlUnit.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbVlUnit.SizeF = New System.Drawing.SizeF(135.658!, 32.12983!)
        Me.lbVlUnit.StylePriority.UseBorderDashStyle = False
        Me.lbVlUnit.StylePriority.UseBorders = False
        Me.lbVlUnit.StylePriority.UseFont = False
        Me.lbVlUnit.StylePriority.UsePadding = False
        Me.lbVlUnit.StylePriority.UseTextAlignment = False
        Me.lbVlUnit.Text = "Vl. Unit."
        Me.lbVlUnit.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.lbVlUnit.WordWrap = False
        '
        'lbUn
        '
        Me.lbUn.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbUn.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbUn.CanGrow = False
        Me.lbUn.Dpi = 254.0!
        Me.lbUn.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbUn.LocationFloat = New DevExpress.Utils.PointFloat(312.5!, 87.84525!)
        Me.lbUn.Name = "lbUn"
        Me.lbUn.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbUn.SizeF = New System.Drawing.SizeF(79.17099!, 32.12987!)
        Me.lbUn.StylePriority.UseBorderDashStyle = False
        Me.lbUn.StylePriority.UseBorders = False
        Me.lbUn.StylePriority.UseFont = False
        Me.lbUn.StylePriority.UsePadding = False
        Me.lbUn.StylePriority.UseTextAlignment = False
        Me.lbUn.Text = "Un"
        Me.lbUn.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lbUn.WordWrap = False
        '
        'lbQtde
        '
        Me.lbQtde.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbQtde.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbQtde.CanGrow = False
        Me.lbQtde.Dpi = 254.0!
        Me.lbQtde.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbQtde.LocationFloat = New DevExpress.Utils.PointFloat(188.3547!, 87.84535!)
        Me.lbQtde.Name = "lbQtde"
        Me.lbQtde.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbQtde.SizeF = New System.Drawing.SizeF(99.14532!, 32.12985!)
        Me.lbQtde.StylePriority.UseBorderDashStyle = False
        Me.lbQtde.StylePriority.UseBorders = False
        Me.lbQtde.StylePriority.UseFont = False
        Me.lbQtde.StylePriority.UsePadding = False
        Me.lbQtde.StylePriority.UseTextAlignment = False
        Me.lbQtde.Text = "Qtde"
        Me.lbQtde.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lbQtde.WordWrap = False
        '
        'lbDescricao
        '
        Me.lbDescricao.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbDescricao.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbDescricao.CanGrow = False
        Me.lbDescricao.Dpi = 254.0!
        Me.lbDescricao.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbDescricao.LocationFloat = New DevExpress.Utils.PointFloat(76.86661!, 55.71538!)
        Me.lbDescricao.Name = "lbDescricao"
        Me.lbDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbDescricao.SizeF = New System.Drawing.SizeF(140.7945!, 32.12988!)
        Me.lbDescricao.StylePriority.UseBorderDashStyle = False
        Me.lbDescricao.StylePriority.UseBorders = False
        Me.lbDescricao.StylePriority.UseFont = False
        Me.lbDescricao.StylePriority.UsePadding = False
        Me.lbDescricao.StylePriority.UseTextAlignment = False
        Me.lbDescricao.Text = "Descrição"
        Me.lbDescricao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lbDescricao.WordWrap = False
        '
        'lbCodigo
        '
        Me.lbCodigo.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.lbCodigo.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbCodigo.CanGrow = False
        Me.lbCodigo.Dpi = 254.0!
        Me.lbCodigo.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCodigo.LocationFloat = New DevExpress.Utils.PointFloat(0.0007345987!, 87.84525!)
        Me.lbCodigo.Name = "lbCodigo"
        Me.lbCodigo.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbCodigo.SizeF = New System.Drawing.SizeF(129.567!, 32.12988!)
        Me.lbCodigo.StylePriority.UseBorderDashStyle = False
        Me.lbCodigo.StylePriority.UseBorders = False
        Me.lbCodigo.StylePriority.UseFont = False
        Me.lbCodigo.StylePriority.UsePadding = False
        Me.lbCodigo.StylePriority.UseTextAlignment = False
        Me.lbCodigo.Text = "Código"
        Me.lbCodigo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.lbCodigo.WordWrap = False
        '
        'GroupFooter7
        '
        Me.GroupFooter7.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrBarCode1})
        Me.GroupFooter7.Dpi = 254.0!
        Me.GroupFooter7.HeightF = 295.7185!
        Me.GroupFooter7.Level = 10
        Me.GroupFooter7.Name = "GroupFooter7"
        '
        'XrBarCode1
        '
        Me.XrBarCode1.AutoModule = True
        Me.XrBarCode1.Dpi = 254.0!
        Me.XrBarCode1.LocationFloat = New DevExpress.Utils.PointFloat(202.4185!, 0!)
        Me.XrBarCode1.Module = 19.0!
        Me.XrBarCode1.Name = "XrBarCode1"
        Me.XrBarCode1.Padding = New DevExpress.XtraPrinting.PaddingInfo(25, 25, 0, 0, 254.0!)
        Me.XrBarCode1.ShowText = False
        Me.XrBarCode1.SizeF = New System.Drawing.SizeF(346.7232!, 293.0727!)
        Me.XrBarCode1.StylePriority.UseTextAlignment = False
        QrCodeGenerator1.CompactionMode = DevExpress.XtraPrinting.BarCode.QRCodeCompactionMode.[Byte]
        QrCodeGenerator1.Version = DevExpress.XtraPrinting.BarCode.QRCodeVersion.Version5
        Me.XrBarCode1.Symbology = QrCodeGenerator1
        Me.XrBarCode1.Tag = "URLQRCode"
        Me.XrBarCode1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'GroupFooter8
        '
        Me.GroupFooter8.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel53})
        Me.GroupFooter8.Dpi = 254.0!
        Me.GroupFooter8.HeightF = 30.98933!
        Me.GroupFooter8.Level = 11
        Me.GroupFooter8.Name = "GroupFooter8"
        '
        'XrLabel53
        '
        Me.XrLabel53.AutoWidth = True
        Me.XrLabel53.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel53.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel53.Dpi = 254.0!
        Me.XrLabel53.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!)
        Me.XrLabel53.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel53.Multiline = True
        Me.XrLabel53.Name = "XrLabel53"
        Me.XrLabel53.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel53.SizeF = New System.Drawing.SizeF(700.0!, 30.98933!)
        Me.XrLabel53.StylePriority.UseBorderDashStyle = False
        Me.XrLabel53.StylePriority.UseBorders = False
        Me.XrLabel53.StylePriority.UseFont = False
        Me.XrLabel53.StylePriority.UsePadding = False
        Me.XrLabel53.StylePriority.UseTextAlignment = False
        Me.XrLabel53.Tag = "InfComplementares"
        Me.XrLabel53.Text = "InfComplementares"
        Me.XrLabel53.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'GroupFooter9
        '
        Me.GroupFooter9.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel40})
        Me.GroupFooter9.Dpi = 254.0!
        Me.GroupFooter9.HeightF = 83.33362!
        Me.GroupFooter9.Level = 6
        Me.GroupFooter9.Name = "GroupFooter9"
        '
        'XrLabel40
        '
        Me.XrLabel40.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel40.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel40.Dpi = 254.0!
        Me.XrLabel40.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel40.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel40.Name = "XrLabel40"
        Me.XrLabel40.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel40.SizeF = New System.Drawing.SizeF(700.0!, 83.33362!)
        Me.XrLabel40.StylePriority.UseBorderDashStyle = False
        Me.XrLabel40.StylePriority.UseBorders = False
        Me.XrLabel40.StylePriority.UseFont = False
        Me.XrLabel40.StylePriority.UsePadding = False
        Me.XrLabel40.StylePriority.UseTextAlignment = False
        Me.XrLabel40.Tag = "EnderecoCompletoCliente"
        Me.XrLabel40.Text = "ENDEREÇO ENDEREÇO ENDEREÇO ENDEREÇO ENDEREÇO ENDEREÇO ENDEREÇO ENDEREÇO ENDEREÇO"
        Me.XrLabel40.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'GroupFooter10
        '
        Me.GroupFooter10.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel25, Me.XrLabel26, Me.XrLabel28, Me.XrLabel27, Me.XrLabel29, Me.xrVia})
        Me.GroupFooter10.Dpi = 254.0!
        Me.GroupFooter10.HeightF = 65.39269!
        Me.GroupFooter10.KeepTogether = True
        Me.GroupFooter10.Level = 7
        Me.GroupFooter10.Name = "GroupFooter10"
        '
        'XrLabel25
        '
        Me.XrLabel25.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel25.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel25.CanGrow = False
        Me.XrLabel25.Dpi = 254.0!
        Me.XrLabel25.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel25.LocationFloat = New DevExpress.Utils.PointFloat(25.0!, 12.5!)
        Me.XrLabel25.Name = "XrLabel25"
        Me.XrLabel25.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel25.SizeF = New System.Drawing.SizeF(112.5!, 25.0!)
        Me.XrLabel25.StylePriority.UseBorderDashStyle = False
        Me.XrLabel25.StylePriority.UseBorders = False
        Me.XrLabel25.StylePriority.UseFont = False
        Me.XrLabel25.StylePriority.UsePadding = False
        Me.XrLabel25.StylePriority.UseTextAlignment = False
        Me.XrLabel25.Text = "NFC-e nº"
        Me.XrLabel25.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel25.WordWrap = False
        '
        'XrLabel26
        '
        Me.XrLabel26.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel26.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel26.CanGrow = False
        Me.XrLabel26.Dpi = 254.0!
        Me.XrLabel26.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel26.LocationFloat = New DevExpress.Utils.PointFloat(137.5!, 12.5!)
        Me.XrLabel26.Name = "XrLabel26"
        Me.XrLabel26.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel26.SizeF = New System.Drawing.SizeF(150.0!, 25.0!)
        Me.XrLabel26.StylePriority.UseBorderDashStyle = False
        Me.XrLabel26.StylePriority.UseBorders = False
        Me.XrLabel26.StylePriority.UseFont = False
        Me.XrLabel26.StylePriority.UsePadding = False
        Me.XrLabel26.StylePriority.UseTextAlignment = False
        XrSummary1.FormatString = "{0:#########}"
        Me.XrLabel26.Summary = XrSummary1
        Me.XrLabel26.Tag = "NumeroSemSerie"
        Me.XrLabel26.Text = "999999"
        Me.XrLabel26.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel26.WordWrap = False
        '
        'XrLabel28
        '
        Me.XrLabel28.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel28.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel28.CanGrow = False
        Me.XrLabel28.Dpi = 254.0!
        Me.XrLabel28.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel28.LocationFloat = New DevExpress.Utils.PointFloat(287.5!, 12.5!)
        Me.XrLabel28.Name = "XrLabel28"
        Me.XrLabel28.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel28.SizeF = New System.Drawing.SizeF(62.5!, 25.0!)
        Me.XrLabel28.StylePriority.UseBorderDashStyle = False
        Me.XrLabel28.StylePriority.UseBorders = False
        Me.XrLabel28.StylePriority.UseFont = False
        Me.XrLabel28.StylePriority.UsePadding = False
        Me.XrLabel28.StylePriority.UseTextAlignment = False
        Me.XrLabel28.Text = "Série:"
        Me.XrLabel28.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel28.WordWrap = False
        '
        'XrLabel27
        '
        Me.XrLabel27.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel27.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel27.CanGrow = False
        Me.XrLabel27.Dpi = 254.0!
        Me.XrLabel27.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel27.LocationFloat = New DevExpress.Utils.PointFloat(350.0!, 12.5!)
        Me.XrLabel27.Name = "XrLabel27"
        Me.XrLabel27.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel27.SizeF = New System.Drawing.SizeF(62.5!, 25.0!)
        Me.XrLabel27.StylePriority.UseBorderDashStyle = False
        Me.XrLabel27.StylePriority.UseBorders = False
        Me.XrLabel27.StylePriority.UseFont = False
        Me.XrLabel27.StylePriority.UsePadding = False
        Me.XrLabel27.StylePriority.UseTextAlignment = False
        XrSummary2.FormatString = "{0:###}"
        XrSummary2.Func = DevExpress.XtraReports.UI.SummaryFunc.Custom
        Me.XrLabel27.Summary = XrSummary2
        Me.XrLabel27.Tag = "SerieFiscal"
        Me.XrLabel27.Text = "999"
        Me.XrLabel27.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel27.WordWrap = False
        '
        'XrLabel29
        '
        Me.XrLabel29.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel29.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel29.CanGrow = False
        Me.XrLabel29.Dpi = 254.0!
        Me.XrLabel29.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel29.LocationFloat = New DevExpress.Utils.PointFloat(419.0002!, 12.50004!)
        Me.XrLabel29.Name = "XrLabel29"
        Me.XrLabel29.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel29.SizeF = New System.Drawing.SizeF(280.9999!, 25.0!)
        Me.XrLabel29.StylePriority.UseBorderDashStyle = False
        Me.XrLabel29.StylePriority.UseBorders = False
        Me.XrLabel29.StylePriority.UseFont = False
        Me.XrLabel29.StylePriority.UsePadding = False
        Me.XrLabel29.StylePriority.UseTextAlignment = False
        Me.XrLabel29.Tag = "DataHoraEmissao"
        Me.XrLabel29.Text = "01/01/1900 00:00:00"
        Me.XrLabel29.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel29.WordWrap = False
        '
        'xrVia
        '
        Me.xrVia.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.xrVia.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.xrVia.CanGrow = False
        Me.xrVia.Dpi = 254.0!
        Me.xrVia.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.xrVia.LocationFloat = New DevExpress.Utils.PointFloat(250.0!, 37.5!)
        Me.xrVia.Name = "xrVia"
        Me.xrVia.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.xrVia.SizeF = New System.Drawing.SizeF(250.0!, 25.0!)
        Me.xrVia.StylePriority.UseBorderDashStyle = False
        Me.xrVia.StylePriority.UseBorders = False
        Me.xrVia.StylePriority.UseFont = False
        Me.xrVia.StylePriority.UsePadding = False
        Me.xrVia.StylePriority.UseTextAlignment = False
        Me.xrVia.Text = "Via Consumidor"
        Me.xrVia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel30
        '
        Me.XrLabel30.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel30.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel30.CanGrow = False
        Me.XrLabel30.Dpi = 254.0!
        Me.XrLabel30.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel30.LocationFloat = New DevExpress.Utils.PointFloat(117.4673!, 29.61008!)
        Me.XrLabel30.Name = "XrLabel30"
        Me.XrLabel30.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel30.SizeF = New System.Drawing.SizeF(249.8763!, 29.61018!)
        Me.XrLabel30.StylePriority.UseBorderDashStyle = False
        Me.XrLabel30.StylePriority.UseBorders = False
        Me.XrLabel30.StylePriority.UseFont = False
        Me.XrLabel30.StylePriority.UsePadding = False
        Me.XrLabel30.StylePriority.UseTextAlignment = False
        Me.XrLabel30.Text = "Data de Autorização: "
        Me.XrLabel30.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel30.WordWrap = False
        '
        'XrLabel44
        '
        Me.XrLabel44.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel44.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel44.CanGrow = False
        Me.XrLabel44.Dpi = 254.0!
        Me.XrLabel44.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel44.LocationFloat = New DevExpress.Utils.PointFloat(367.3436!, 29.61011!)
        Me.XrLabel44.Name = "XrLabel44"
        Me.XrLabel44.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel44.SizeF = New System.Drawing.SizeF(308.3291!, 29.61005!)
        Me.XrLabel44.StylePriority.UseBorderDashStyle = False
        Me.XrLabel44.StylePriority.UseBorders = False
        Me.XrLabel44.StylePriority.UseFont = False
        Me.XrLabel44.StylePriority.UsePadding = False
        Me.XrLabel44.StylePriority.UseTextAlignment = False
        Me.XrLabel44.Tag = "DataHoraNFeProtocolo"
        Me.XrLabel44.Text = "01/01/1900 00:00:00"
        Me.XrLabel44.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel44.WordWrap = False
        '
        'XrLabel42
        '
        Me.XrLabel42.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel42.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel42.CanGrow = False
        Me.XrLabel42.Dpi = 254.0!
        Me.XrLabel42.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel42.LocationFloat = New DevExpress.Utils.PointFloat(405.5!, 0!)
        Me.XrLabel42.Name = "XrLabel42"
        Me.XrLabel42.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel42.SizeF = New System.Drawing.SizeF(308.3291!, 29.61005!)
        Me.XrLabel42.StylePriority.UseBorderDashStyle = False
        Me.XrLabel42.StylePriority.UseBorders = False
        Me.XrLabel42.StylePriority.UseFont = False
        Me.XrLabel42.StylePriority.UsePadding = False
        Me.XrLabel42.StylePriority.UseTextAlignment = False
        Me.XrLabel42.Tag = "NfeProtocolo"
        Me.XrLabel42.Text = "999999999999999"
        Me.XrLabel42.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.XrLabel42.WordWrap = False
        '
        'XrLabel41
        '
        Me.XrLabel41.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel41.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel41.CanGrow = False
        Me.XrLabel41.Dpi = 254.0!
        Me.XrLabel41.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel41.LocationFloat = New DevExpress.Utils.PointFloat(97.86661!, 0!)
        Me.XrLabel41.Name = "XrLabel41"
        Me.XrLabel41.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel41.SizeF = New System.Drawing.SizeF(307.6334!, 29.61016!)
        Me.XrLabel41.StylePriority.UseBorderDashStyle = False
        Me.XrLabel41.StylePriority.UseBorders = False
        Me.XrLabel41.StylePriority.UseFont = False
        Me.XrLabel41.StylePriority.UsePadding = False
        Me.XrLabel41.StylePriority.UseTextAlignment = False
        Me.XrLabel41.Text = "Protocolo de Autorização: "
        Me.XrLabel41.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.XrLabel41.WordWrap = False
        '
        'GroupFooter11
        '
        Me.GroupFooter11.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel50, Me.XrLabel43})
        Me.GroupFooter11.Dpi = 254.0!
        Me.GroupFooter11.HeightF = 60.59948!
        Me.GroupFooter11.Level = 12
        Me.GroupFooter11.Name = "GroupFooter11"
        '
        'XrLabel50
        '
        Me.XrLabel50.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel50.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel50.Dpi = 254.0!
        Me.XrLabel50.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel50.LocationFloat = New DevExpress.Utils.PointFloat(0!, 29.61016!)
        Me.XrLabel50.Multiline = True
        Me.XrLabel50.Name = "XrLabel50"
        Me.XrLabel50.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 0, 0, 0, 254.0!)
        Me.XrLabel50.SizeF = New System.Drawing.SizeF(700.0!, 30.98933!)
        Me.XrLabel50.StylePriority.UseBorderDashStyle = False
        Me.XrLabel50.StylePriority.UseBorders = False
        Me.XrLabel50.StylePriority.UseFont = False
        Me.XrLabel50.StylePriority.UsePadding = False
        Me.XrLabel50.StylePriority.UseTextAlignment = False
        Me.XrLabel50.Tag = "InformacoesComplementaresNFCe"
        Me.XrLabel50.Text = "InformacoesComplementaresNFCe"
        Me.XrLabel50.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'XrLabel43
        '
        Me.XrLabel43.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.XrLabel43.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel43.Dpi = 254.0!
        Me.XrLabel43.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold)
        Me.XrLabel43.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel43.Multiline = True
        Me.XrLabel43.Name = "XrLabel43"
        Me.XrLabel43.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel43.SizeF = New System.Drawing.SizeF(700.0!, 29.61002!)
        Me.XrLabel43.StylePriority.UseBorderDashStyle = False
        Me.XrLabel43.StylePriority.UseBorders = False
        Me.XrLabel43.StylePriority.UseFont = False
        Me.XrLabel43.StylePriority.UsePadding = False
        Me.XrLabel43.StylePriority.UseTextAlignment = False
        Me.XrLabel43.Text = "Informações complementares"
        Me.XrLabel43.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        Me.XrLabel43.WordWrap = False
        '
        'GroupHeader1
        '
        Me.GroupHeader1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbVlTotal, Me.lbitem, Me.lbDescricao, Me.XrLabel2, Me.lbCodigo, Me.lbQtde, Me.lbUn, Me.lbVlUnit, Me.XrLine2})
        Me.GroupHeader1.Dpi = 254.0!
        Me.GroupHeader1.HeightF = 127.7057!
        Me.GroupHeader1.Name = "GroupHeader1"
        '
        'GroupHeader2
        '
        Me.GroupHeader2.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel31})
        Me.GroupHeader2.Dpi = 254.0!
        Me.GroupHeader2.HeightF = 75.16495!
        Me.GroupHeader2.Level = 1
        Me.GroupHeader2.Name = "GroupHeader2"
        '
        'XrLabel31
        '
        Me.XrLabel31.AutoWidth = True
        Me.XrLabel31.BackColor = System.Drawing.Color.White
        Me.XrLabel31.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel31.CanGrow = False
        Me.XrLabel31.Dpi = 254.0!
        Me.XrLabel31.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel31.LocationFloat = New DevExpress.Utils.PointFloat(15.00074!, 0!)
        Me.XrLabel31.Multiline = True
        Me.XrLabel31.Name = "XrLabel31"
        Me.XrLabel31.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel31.SizeF = New System.Drawing.SizeF(684.9994!, 75.16495!)
        Me.XrLabel31.StylePriority.UseBackColor = False
        Me.XrLabel31.StylePriority.UseBorders = False
        Me.XrLabel31.StylePriority.UseFont = False
        Me.XrLabel31.StylePriority.UsePadding = False
        Me.XrLabel31.StylePriority.UseTextAlignment = False
        Me.XrLabel31.Tag = "FormaEnvioDescricao"
        Me.XrLabel31.Text = "EMITIDA EM CONTINGÊNCIA" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Pendente  de  autorização"
        Me.XrLabel31.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'GroupFooter12
        '
        Me.GroupFooter12.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel24})
        Me.GroupFooter12.Dpi = 254.0!
        Me.GroupFooter12.HeightF = 88.57417!
        Me.GroupFooter12.Level = 9
        Me.GroupFooter12.Name = "GroupFooter12"
        '
        'XrLabel24
        '
        Me.XrLabel24.AutoWidth = True
        Me.XrLabel24.BackColor = System.Drawing.Color.White
        Me.XrLabel24.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.XrLabel24.CanGrow = False
        Me.XrLabel24.Dpi = 254.0!
        Me.XrLabel24.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.XrLabel24.LocationFloat = New DevExpress.Utils.PointFloat(13.82971!, 0!)
        Me.XrLabel24.Multiline = True
        Me.XrLabel24.Name = "XrLabel24"
        Me.XrLabel24.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.XrLabel24.SizeF = New System.Drawing.SizeF(699.9994!, 82.92181!)
        Me.XrLabel24.StylePriority.UseBackColor = False
        Me.XrLabel24.StylePriority.UseBorders = False
        Me.XrLabel24.StylePriority.UseFont = False
        Me.XrLabel24.StylePriority.UsePadding = False
        Me.XrLabel24.StylePriority.UseTextAlignment = False
        Me.XrLabel24.Tag = "FormaEnvioDescricao"
        Me.XrLabel24.Text = "EMITIDA EM CONTINGÊNCIA" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Pendente  de  autorização"
        Me.XrLabel24.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'GroupFooter13
        '
        Me.GroupFooter13.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel30, Me.XrLabel42, Me.XrLabel44, Me.XrLabel41})
        Me.GroupFooter13.Dpi = 254.0!
        Me.GroupFooter13.HeightF = 59.22026!
        Me.GroupFooter13.Level = 8
        Me.GroupFooter13.Name = "GroupFooter13"
        '
        'LocalizaCEP1
        '
        Me.LocalizaCEP1.Credentials = Nothing
        Me.LocalizaCEP1.Url = "http://www.ceosoftware.net/ws/cep/LocalizaCEP.asmx"
        Me.LocalizaCEP1.UseDefaultCredentials = False
        '
        'GroupFooter14
        '
        Me.GroupFooter14.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbVersaoSistema, Me.lbPropaganda})
        Me.GroupFooter14.Dpi = 254.0!
        Me.GroupFooter14.HeightF = 120.1386!
        Me.GroupFooter14.Level = 13
        Me.GroupFooter14.Name = "GroupFooter14"
        '
        'lbVersaoSistema
        '
        Me.lbVersaoSistema.AutoWidth = True
        Me.lbVersaoSistema.BackColor = System.Drawing.Color.White
        Me.lbVersaoSistema.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbVersaoSistema.CanGrow = False
        Me.lbVersaoSistema.Dpi = 254.0!
        Me.lbVersaoSistema.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbVersaoSistema.LocationFloat = New DevExpress.Utils.PointFloat(0.0007361991!, 84.55479!)
        Me.lbVersaoSistema.Multiline = True
        Me.lbVersaoSistema.Name = "lbVersaoSistema"
        Me.lbVersaoSistema.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbVersaoSistema.SizeF = New System.Drawing.SizeF(699.9987!, 29.35831!)
        Me.lbVersaoSistema.StylePriority.UseBackColor = False
        Me.lbVersaoSistema.StylePriority.UseBorders = False
        Me.lbVersaoSistema.StylePriority.UseFont = False
        Me.lbVersaoSistema.StylePriority.UsePadding = False
        Me.lbVersaoSistema.StylePriority.UseTextAlignment = False
        Me.lbVersaoSistema.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lbPropaganda
        '
        Me.lbPropaganda.AutoWidth = True
        Me.lbPropaganda.BackColor = System.Drawing.Color.White
        Me.lbPropaganda.Borders = DevExpress.XtraPrinting.BorderSide.None
        Me.lbPropaganda.CanGrow = False
        Me.lbPropaganda.Dpi = 254.0!
        Me.lbPropaganda.Font = New System.Drawing.Font("Lucida Sans Unicode", 6.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbPropaganda.LocationFloat = New DevExpress.Utils.PointFloat(0.000724325!, 0!)
        Me.lbPropaganda.Multiline = True
        Me.lbPropaganda.Name = "lbPropaganda"
        Me.lbPropaganda.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.lbPropaganda.SizeF = New System.Drawing.SizeF(699.9994!, 84.55479!)
        Me.lbPropaganda.StylePriority.UseBackColor = False
        Me.lbPropaganda.StylePriority.UseBorders = False
        Me.lbPropaganda.StylePriority.UseFont = False
        Me.lbPropaganda.StylePriority.UsePadding = False
        Me.lbPropaganda.StylePriority.UseTextAlignment = False
        Me.lbPropaganda.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'GroupFooter15
        '
        Me.GroupFooter15.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrSubRepComprovanteTEF})
        Me.GroupFooter15.Dpi = 254.0!
        Me.GroupFooter15.HeightF = 33.93282!
        Me.GroupFooter15.Level = 14
        Me.GroupFooter15.Name = "GroupFooter15"
        Me.GroupFooter15.Visible = False
        '
        'xrSubRepComprovanteTEF
        '
        Me.xrSubRepComprovanteTEF.Dpi = 254.0!
        Me.xrSubRepComprovanteTEF.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrSubRepComprovanteTEF.Name = "xrSubRepComprovanteTEF"
        Me.xrSubRepComprovanteTEF.SizeF = New System.Drawing.SizeF(700.0!, 33.93282!)
        '
        'CadConsultaCadastro21
        '
        Me.CadConsultaCadastro21.Credentials = Nothing
        Me.CadConsultaCadastro21.nfeCabecMsgValue = Nothing
        Me.CadConsultaCadastro21.SoapVersion = System.Web.Services.Protocols.SoapProtocolVersion.Soap12
        Me.CadConsultaCadastro21.Url = "https://nfe.fazenda.sp.gov.br/ws/cadconsultacadastro2.asmx"
        Me.CadConsultaCadastro21.UseDefaultCredentials = False
        '
        'xrNFCeDANFE
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.Detail, Me.TopMargin, Me.BottomMargin, Me.ReportFooter, Me.GroupFooter1, Me.GroupFooter2, Me.GroupFooter3, Me.GroupFooter4, Me.GroupFooter5, Me.GroupFooter6, Me.ReportHeader, Me.GroupFooter7, Me.GroupFooter8, Me.GroupFooter9, Me.GroupFooter10, Me.GroupFooter11, Me.GroupHeader1, Me.GroupHeader2, Me.GroupFooter12, Me.GroupFooter13, Me.GroupFooter14, Me.GroupFooter15})
        Me.Dpi = 254.0!
        Me.Font = New System.Drawing.Font("Times New Roman", 6.75!)
        Me.FormattingRuleSheet.AddRange(New DevExpress.XtraReports.UI.FormattingRule() {Me.FormattingRule1})
        Me.Margins = New System.Drawing.Printing.Margins(1, 0, 17, 0)
        Me.PageHeight = 960
        Me.PageWidth = 716
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter
        Me.RollPaper = True
        Me.ShowPreviewMarginLines = False
        Me.ShowPrintMarginsWarning = False
        Me.ShowPrintStatusDialog = False
        Me.SnapGridSize = 25.0!
        Me.Version = "16.1"
        Me.Watermark.Font = New System.Drawing.Font("Verdana", 42.0!)
        Me.Watermark.Text = "CANCELADA"
        Me.Watermark.TextTransparency = 156
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents lbDescricaoProduto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCodDigitado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbQuantidade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbUnidadeSaida As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbPrecoUnitario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbTotalProduto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents XrLabel47 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel46 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel45 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel48 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter1 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents lbQTDTOTALDEITENS As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbVALORAPAGAR As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter2 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents lbOrdemItem As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbTotalItens As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValorNota As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel23 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents FormattingRule1 As DevExpress.XtraReports.UI.FormattingRule
    Friend WithEvents GroupFooter3 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLabel32 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel33 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel35 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter4 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLabel36 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCpf As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel39 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter5 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLabel13 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter6 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents xrSubRepFormasPagamento As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
    Friend WithEvents pbLogoPrestador As DevExpress.XtraReports.UI.XRPictureBox
    Friend WithEvents XrLabel9 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel11 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel10 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel14 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbitem As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbVlTotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbVlUnit As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbUn As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbQtde As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCodigo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDESCONTOS As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbTotalDesconto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter7 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents GroupFooter8 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents GroupFooter9 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLabel40 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter10 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLabel44 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel42 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel41 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents CadConsultaCadastro21 As CEOSoftware.ERP.NFe.NFeConsultaCadastro.CadConsultaCadastro2
    Friend WithEvents XrLabel53 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrBarCode1 As DevExpress.XtraReports.UI.XRBarCode
    Friend WithEvents GroupFooter11 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLabel43 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel50 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbSubTotal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbOutrasDespesas As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbACRESCIMOS As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel12 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel2 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel30 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel25 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel26 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel28 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel27 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel29 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupHeader1 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents GroupHeader2 As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents GroupFooter12 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents GroupFooter13 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLine2 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine4 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine3 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLine1 As DevExpress.XtraReports.UI.XRLine
    Public WithEvents xrVia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel31 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel24 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrPrecoFinal As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrPor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrPrecocunitario As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrDe As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrDescontoItem As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrPanel1 As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents xrDescontoSobreItem As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents LocalizaCEP1 As web.ceosoftware.LocalizaCEP
    Friend WithEvents GroupFooter14 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents lbPropaganda As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbVersaoSistema As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel4 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine5 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents GroupFooter15 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents xrSubRepComprovanteTEF As DevExpress.XtraReports.UI.XRSubreport
    Friend WithEvents XrLine6 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents XrLabel5 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel6 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel8 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel7 As DevExpress.XtraReports.UI.XRLabel
End Class
