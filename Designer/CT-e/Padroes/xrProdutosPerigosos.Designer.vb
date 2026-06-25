<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Public Class xrProdutosPerigosos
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
        Me.dtProdutosPerigosos = New DevExpress.XtraReports.UI.DetailBand()
        Me.XrPanel1 = New DevExpress.XtraReports.UI.XRPanel()
        Me.txtValNomeApropriado = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtValGrupoEmbalagem = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtValQtdTotProduto = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtValClasseRisco = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtValNroOnu = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.ghProdutosPerigosos = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.XrPanel2 = New DevExpress.XtraReports.UI.XRPanel()
        Me.txtClasseRisco = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtNroOnu = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtQtdTotProduto = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtGrupoEmbalagem = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtNomeApropriado = New DevExpress.XtraReports.UI.XRLabel()
        Me.txtProdutosPerigosos = New DevExpress.XtraReports.UI.XRLabel()
        Me.gfProdutosPerigosos = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLine1 = New DevExpress.XtraReports.UI.XRLine()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'dtProdutosPerigosos
        '
        Me.dtProdutosPerigosos.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrPanel1})
        Me.dtProdutosPerigosos.HeightF = 11.0!
        Me.dtProdutosPerigosos.Name = "dtProdutosPerigosos"
        Me.dtProdutosPerigosos.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.dtProdutosPerigosos.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'XrPanel1
        '
        Me.XrPanel1.Borders = CType((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right), DevExpress.XtraPrinting.BorderSide)
        Me.XrPanel1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.txtValNomeApropriado, Me.txtValGrupoEmbalagem, Me.txtValQtdTotProduto, Me.txtValClasseRisco, Me.txtValNroOnu})
        Me.XrPanel1.LocationFloat = New DevExpress.Utils.PointFloat(25.0!, 0.0!)
        Me.XrPanel1.Name = "XrPanel1"
        Me.XrPanel1.SizeF = New System.Drawing.SizeF(809.0!, 11.0!)
        Me.XrPanel1.StylePriority.UseBorders = False
        '
        'txtValNomeApropriado
        '
        Me.txtValNomeApropriado.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.txtValNomeApropriado.Borders = DevExpress.XtraPrinting.BorderSide.Bottom
        Me.txtValNomeApropriado.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtValNomeApropriado.LocationFloat = New DevExpress.Utils.PointFloat(85.41666!, 1.0!)
        Me.txtValNomeApropriado.Name = "txtValNomeApropriado"
        Me.txtValNomeApropriado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtValNomeApropriado.SizeF = New System.Drawing.SizeF(331.25!, 10.00001!)
        Me.txtValNomeApropriado.StylePriority.UseBorderDashStyle = False
        Me.txtValNomeApropriado.StylePriority.UseBorders = False
        Me.txtValNomeApropriado.StylePriority.UseFont = False
        Me.txtValNomeApropriado.Text = "99999999999999999999999999999999999999999999999999999999999999999999999999"
        '
        'txtValGrupoEmbalagem
        '
        Me.txtValGrupoEmbalagem.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.txtValGrupoEmbalagem.Borders = DevExpress.XtraPrinting.BorderSide.Bottom
        Me.txtValGrupoEmbalagem.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtValGrupoEmbalagem.LocationFloat = New DevExpress.Utils.PointFloat(599.0001!, 1.0!)
        Me.txtValGrupoEmbalagem.Name = "txtValGrupoEmbalagem"
        Me.txtValGrupoEmbalagem.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtValGrupoEmbalagem.SizeF = New System.Drawing.SizeF(109.9999!, 10.00001!)
        Me.txtValGrupoEmbalagem.StylePriority.UseBorderDashStyle = False
        Me.txtValGrupoEmbalagem.StylePriority.UseBorders = False
        Me.txtValGrupoEmbalagem.StylePriority.UseFont = False
        Me.txtValGrupoEmbalagem.Text = "999999999999"
        '
        'txtValQtdTotProduto
        '
        Me.txtValQtdTotProduto.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.txtValQtdTotProduto.Borders = DevExpress.XtraPrinting.BorderSide.Bottom
        Me.txtValQtdTotProduto.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtValQtdTotProduto.LocationFloat = New DevExpress.Utils.PointFloat(709.0!, 1.000023!)
        Me.txtValQtdTotProduto.Name = "txtValQtdTotProduto"
        Me.txtValQtdTotProduto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtValQtdTotProduto.SizeF = New System.Drawing.SizeF(98.0!, 10.00001!)
        Me.txtValQtdTotProduto.StylePriority.UseBorderDashStyle = False
        Me.txtValQtdTotProduto.StylePriority.UseBorders = False
        Me.txtValQtdTotProduto.StylePriority.UseFont = False
        Me.txtValQtdTotProduto.Text = "9999999999999999"
        '
        'txtValClasseRisco
        '
        Me.txtValClasseRisco.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.txtValClasseRisco.Borders = DevExpress.XtraPrinting.BorderSide.Bottom
        Me.txtValClasseRisco.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtValClasseRisco.LocationFloat = New DevExpress.Utils.PointFloat(416.6667!, 1.0!)
        Me.txtValClasseRisco.Name = "txtValClasseRisco"
        Me.txtValClasseRisco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtValClasseRisco.SizeF = New System.Drawing.SizeF(182.3334!, 10.00001!)
        Me.txtValClasseRisco.StylePriority.UseBorderDashStyle = False
        Me.txtValClasseRisco.StylePriority.UseBorders = False
        Me.txtValClasseRisco.StylePriority.UseFont = False
        Me.txtValClasseRisco.Text = "99999999999999999999999999999999999"
        '
        'txtValNroOnu
        '
        Me.txtValNroOnu.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.txtValNroOnu.Borders = DevExpress.XtraPrinting.BorderSide.Bottom
        Me.txtValNroOnu.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtValNroOnu.LocationFloat = New DevExpress.Utils.PointFloat(2.0!, 1.0!)
        Me.txtValNroOnu.Name = "txtValNroOnu"
        Me.txtValNroOnu.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtValNroOnu.SizeF = New System.Drawing.SizeF(82.0!, 10.00001!)
        Me.txtValNroOnu.StylePriority.UseBorderDashStyle = False
        Me.txtValNroOnu.StylePriority.UseBorders = False
        Me.txtValNroOnu.StylePriority.UseFont = False
        Me.txtValNroOnu.Text = "999999"
        '
        'TopMargin
        '
        Me.TopMargin.HeightF = 19.0!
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
        'ghProdutosPerigosos
        '
        Me.ghProdutosPerigosos.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrPanel2})
        Me.ghProdutosPerigosos.HeightF = 21.875!
        Me.ghProdutosPerigosos.Name = "ghProdutosPerigosos"
        '
        'XrPanel2
        '
        Me.XrPanel2.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.txtClasseRisco, Me.txtNroOnu, Me.txtQtdTotProduto, Me.txtGrupoEmbalagem, Me.txtNomeApropriado, Me.txtProdutosPerigosos})
        Me.XrPanel2.LocationFloat = New DevExpress.Utils.PointFloat(25.0!, 0.0!)
        Me.XrPanel2.Name = "XrPanel2"
        Me.XrPanel2.SizeF = New System.Drawing.SizeF(809.0!, 21.875!)
        '
        'txtClasseRisco
        '
        Me.txtClasseRisco.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.txtClasseRisco.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtClasseRisco.LocationFloat = New DevExpress.Utils.PointFloat(416.6667!, 10.00001!)
        Me.txtClasseRisco.Name = "txtClasseRisco"
        Me.txtClasseRisco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtClasseRisco.SizeF = New System.Drawing.SizeF(182.3334!, 10.00001!)
        Me.txtClasseRisco.StylePriority.UseBorders = False
        Me.txtClasseRisco.StylePriority.UseFont = False
        Me.txtClasseRisco.Text = "CLASSE/SUBCLASSE E RISCO SUBSIDIÁRIO"
        '
        'txtNroOnu
        '
        Me.txtNroOnu.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.txtNroOnu.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtNroOnu.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 10.00001!)
        Me.txtNroOnu.Name = "txtNroOnu"
        Me.txtNroOnu.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNroOnu.SizeF = New System.Drawing.SizeF(85.41666!, 10.00001!)
        Me.txtNroOnu.StylePriority.UseBorders = False
        Me.txtNroOnu.StylePriority.UseFont = False
        Me.txtNroOnu.Text = "NRO. ONU"
        '
        'txtQtdTotProduto
        '
        Me.txtQtdTotProduto.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.txtQtdTotProduto.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtQtdTotProduto.LocationFloat = New DevExpress.Utils.PointFloat(709.0!, 10.00001!)
        Me.txtQtdTotProduto.Name = "txtQtdTotProduto"
        Me.txtQtdTotProduto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtQtdTotProduto.SizeF = New System.Drawing.SizeF(100.0!, 10.00001!)
        Me.txtQtdTotProduto.StylePriority.UseBorders = False
        Me.txtQtdTotProduto.StylePriority.UseFont = False
        Me.txtQtdTotProduto.Text = "QTD. TOT. PRODUTO"
        '
        'txtGrupoEmbalagem
        '
        Me.txtGrupoEmbalagem.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.txtGrupoEmbalagem.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtGrupoEmbalagem.LocationFloat = New DevExpress.Utils.PointFloat(599.0001!, 10.00001!)
        Me.txtGrupoEmbalagem.Name = "txtGrupoEmbalagem"
        Me.txtGrupoEmbalagem.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtGrupoEmbalagem.SizeF = New System.Drawing.SizeF(109.9999!, 10.00001!)
        Me.txtGrupoEmbalagem.StylePriority.UseBorders = False
        Me.txtGrupoEmbalagem.StylePriority.UseFont = False
        Me.txtGrupoEmbalagem.Text = "GRUPO DE EMBALAGEM"
        '
        'txtNomeApropriado
        '
        Me.txtNomeApropriado.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.txtNomeApropriado.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtNomeApropriado.LocationFloat = New DevExpress.Utils.PointFloat(85.41666!, 10.00001!)
        Me.txtNomeApropriado.Name = "txtNomeApropriado"
        Me.txtNomeApropriado.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtNomeApropriado.SizeF = New System.Drawing.SizeF(331.25!, 10.00001!)
        Me.txtNomeApropriado.StylePriority.UseBorders = False
        Me.txtNomeApropriado.StylePriority.UseFont = False
        Me.txtNomeApropriado.Text = "NOME APROPRIADO"
        '
        'txtProdutosPerigosos
        '
        Me.txtProdutosPerigosos.Borders = CType(((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.txtProdutosPerigosos.Font = New System.Drawing.Font("Times New Roman", 6.0!)
        Me.txtProdutosPerigosos.LocationFloat = New DevExpress.Utils.PointFloat(0.0!, 0.0!)
        Me.txtProdutosPerigosos.Name = "txtProdutosPerigosos"
        Me.txtProdutosPerigosos.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.txtProdutosPerigosos.SizeF = New System.Drawing.SizeF(809.0!, 10.00001!)
        Me.txtProdutosPerigosos.StylePriority.UseBorders = False
        Me.txtProdutosPerigosos.StylePriority.UseFont = False
        Me.txtProdutosPerigosos.StylePriority.UseTextAlignment = False
        Me.txtProdutosPerigosos.Text = "INFORMAÇÕES SOBRE OS PRODUTOS PERIGOSOS"
        Me.txtProdutosPerigosos.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'gfProdutosPerigosos
        '
        Me.gfProdutosPerigosos.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine1})
        Me.gfProdutosPerigosos.HeightF = 4.25!
        Me.gfProdutosPerigosos.Name = "gfProdutosPerigosos"
        '
        'XrLine1
        '
        Me.XrLine1.LocationFloat = New DevExpress.Utils.PointFloat(25.0!, 0.0!)
        Me.XrLine1.Name = "XrLine1"
        Me.XrLine1.SizeF = New System.Drawing.SizeF(809.0!, 4.25!)
        '
        'xrProdutosPerigosos
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.dtProdutosPerigosos, Me.TopMargin, Me.BottomMargin, Me.ghProdutosPerigosos, Me.gfProdutosPerigosos})
        Me.Margins = New System.Drawing.Printing.Margins(0, 0, 19, 0)
        Me.Version = "10.2"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents dtProdutosPerigosos As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents XrPanel1 As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents ghProdutosPerigosos As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents XrPanel2 As DevExpress.XtraReports.UI.XRPanel
    Friend WithEvents txtClasseRisco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtNroOnu As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtQtdTotProduto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtGrupoEmbalagem As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtNomeApropriado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtProdutosPerigosos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtValNomeApropriado As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtValGrupoEmbalagem As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtValQtdTotProduto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtValClasseRisco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents txtValNroOnu As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents gfProdutosPerigosos As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents XrLine1 As DevExpress.XtraReports.UI.XRLine
End Class
