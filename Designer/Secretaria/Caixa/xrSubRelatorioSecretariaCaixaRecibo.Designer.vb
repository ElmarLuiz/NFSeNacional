<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrSubRelatorioSecretariaCaixaRecibo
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
        Dim XrSummary1 As DevExpress.XtraReports.UI.XRSummary = New DevExpress.XtraReports.UI.XRSummary()
        Me.pNomeRelatorio = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pNomeConsulta = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pCodNomeEmpresa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.lbCodCondicao = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.pCodNomeUsuario = New DevExpress.XtraReports.Parameters.Parameter()
        Me.bottMargem = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.topMargem = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.pVersao = New DevExpress.XtraReports.Parameters.Parameter()
        Me.ParametroConsultas = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pDataHoraEmissao = New DevExpress.XtraReports.Parameters.Parameter()
        Me.GroupFooter1 = New DevExpress.XtraReports.UI.GroupFooterBand()
        Me.XrLine1 = New DevExpress.XtraReports.UI.XRLine()
        Me.label3 = New DevExpress.XtraReports.UI.XRLabel()
        Me.lbTotalValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.line3 = New DevExpress.XtraReports.UI.XRLine()
        Me.label48 = New DevExpress.XtraReports.UI.XRLabel()
        Me.label46 = New DevExpress.XtraReports.UI.XRLabel()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lbCodCondicao, Me.lbValor, Me.lbDescricao})
        Me.Detail.Dpi = 254.0!
        Me.Detail.HeightF = 42.98431!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 254.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'lbCodCondicao
        '
        Me.lbCodCondicao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.Descricao")})
        Me.lbCodCondicao.Dpi = 254.0!
        Me.lbCodCondicao.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbCodCondicao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.lbCodCondicao.Name = "lbCodCondicao"
        Me.lbCodCondicao.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 10, 0, 0, 254.0!)
        Me.lbCodCondicao.SizeF = New System.Drawing.SizeF(117.1222!, 40.64!)
        Me.lbCodCondicao.StylePriority.UseFont = False
        Me.lbCodCondicao.StylePriority.UsePadding = False
        Me.lbCodCondicao.StylePriority.UseTextAlignment = False
        Me.lbCodCondicao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbValor
        '
        Me.lbValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.ValorEntrada", "{0:n2}")})
        Me.lbValor.Dpi = 254.0!
        Me.lbValor.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbValor.LocationFloat = New DevExpress.Utils.PointFloat(539.7665!, 0!)
        Me.lbValor.Name = "lbValor"
        Me.lbValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbValor.SizeF = New System.Drawing.SizeF(171.4333!, 40.64!)
        Me.lbValor.StylePriority.UseFont = False
        Me.lbValor.StylePriority.UseTextAlignment = False
        Me.lbValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbDescricao
        '
        Me.lbDescricao.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.Descricao")})
        Me.lbDescricao.Dpi = 254.0!
        Me.lbDescricao.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.lbDescricao.LocationFloat = New DevExpress.Utils.PointFloat(117.1222!, 0!)
        Me.lbDescricao.Name = "lbDescricao"
        Me.lbDescricao.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbDescricao.SizeF = New System.Drawing.SizeF(422.6443!, 40.64!)
        Me.lbDescricao.StylePriority.UseFont = False
        Me.lbDescricao.StylePriority.UseTextAlignment = False
        Me.lbDescricao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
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
        Me.bottMargem.HeightF = 16.0!
        Me.bottMargem.Name = "bottMargem"
        '
        'topMargem
        '
        Me.topMargem.Dpi = 254.0!
        Me.topMargem.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.topMargem.HeightF = 12.02779!
        Me.topMargem.Name = "topMargem"
        Me.topMargem.StylePriority.UseFont = False
        '
        'pVersao
        '
        Me.pVersao.Description = "Versão do sistema"
        Me.pVersao.Name = "pVersao"
        Me.pVersao.Visible = False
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
        'GroupFooter1
        '
        Me.GroupFooter1.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLine1, Me.label3, Me.lbTotalValor})
        Me.GroupFooter1.Dpi = 254.0!
        Me.GroupFooter1.HeightF = 55.16165!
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
        'label3
        '
        Me.label3.Dpi = 254.0!
        Me.label3.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.label3.LocationFloat = New DevExpress.Utils.PointFloat(382.4982!, 7.0!)
        Me.label3.Name = "label3"
        Me.label3.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label3.SizeF = New System.Drawing.SizeF(157.2683!, 40.64!)
        Me.label3.StylePriority.UseFont = False
        Me.label3.StylePriority.UseTextAlignment = False
        Me.label3.Text = "Total"
        Me.label3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'lbTotalValor
        '
        Me.lbTotalValor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, "tabela.ValorEntrada")})
        Me.lbTotalValor.Dpi = 254.0!
        Me.lbTotalValor.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lbTotalValor.LocationFloat = New DevExpress.Utils.PointFloat(539.7665!, 7.000009!)
        Me.lbTotalValor.Name = "lbTotalValor"
        Me.lbTotalValor.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.lbTotalValor.SizeF = New System.Drawing.SizeF(171.4335!, 40.64!)
        Me.lbTotalValor.StylePriority.UseFont = False
        Me.lbTotalValor.StylePriority.UseTextAlignment = False
        XrSummary1.FormatString = "{0:n2}"
        XrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Group
        Me.lbTotalValor.Summary = XrSummary1
        Me.lbTotalValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'ReportHeader
        '
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel1, Me.line3, Me.label48, Me.label46})
        Me.ReportHeader.Dpi = 254.0!
        Me.ReportHeader.HeightF = 55.88002!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'XrLabel1
        '
        Me.XrLabel1.Dpi = 254.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 10, 0, 0, 254.0!)
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(117.1222!, 40.64!)
        Me.XrLabel1.StylePriority.UseFont = False
        Me.XrLabel1.StylePriority.UsePadding = False
        Me.XrLabel1.StylePriority.UseTextAlignment = False
        Me.XrLabel1.Text = "Código"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'line3
        '
        Me.line3.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Dash
        Me.line3.Dpi = 254.0!
        Me.line3.LineStyle = System.Drawing.Drawing2D.DashStyle.Dash
        Me.line3.LineWidth = 3
        Me.line3.LocationFloat = New DevExpress.Utils.PointFloat(0!, 50.80002!)
        Me.line3.Name = "line3"
        Me.line3.SizeF = New System.Drawing.SizeF(711.2!, 5.080002!)
        Me.line3.StylePriority.UseBorderDashStyle = False
        '
        'label48
        '
        Me.label48.Dpi = 254.0!
        Me.label48.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label48.LocationFloat = New DevExpress.Utils.PointFloat(539.7665!, 0!)
        Me.label48.Name = "label48"
        Me.label48.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label48.SizeF = New System.Drawing.SizeF(171.4334!, 40.64!)
        Me.label48.StylePriority.UseFont = False
        Me.label48.StylePriority.UseTextAlignment = False
        Me.label48.Text = "Valor"
        Me.label48.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'label46
        '
        Me.label46.Dpi = 254.0!
        Me.label46.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.label46.LocationFloat = New DevExpress.Utils.PointFloat(117.1222!, 0!)
        Me.label46.Name = "label46"
        Me.label46.Padding = New DevExpress.XtraPrinting.PaddingInfo(5, 5, 0, 0, 254.0!)
        Me.label46.SizeF = New System.Drawing.SizeF(147.1083!, 40.64!)
        Me.label46.StylePriority.UseFont = False
        Me.label46.StylePriority.UseTextAlignment = False
        Me.label46.Text = "Descrição"
        Me.label46.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'xrSubRelatorioSecretariaCaixaRecibo
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.topMargem, Me.Detail, Me.bottMargem, Me.GroupFooter1, Me.ReportHeader})
        Me.Dpi = 254.0!
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Landscape = True
        Me.Margins = New System.Drawing.Printing.Margins(31, 34, 12, 16)
        Me.PageHeight = 3241
        Me.PageWidth = 781
        Me.PaperKind = System.Drawing.Printing.PaperKind.Custom
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.pCodNomeUsuario, Me.pCodNomeEmpresa, Me.pVersao, Me.pNomeConsulta, Me.pNomeRelatorio, Me.pDataHoraEmissao, Me.ParametroConsultas})
        Me.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter
        Me.RollPaper = True
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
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
    Public WithEvents bottMargem As DevExpress.XtraReports.UI.BottomMarginBand
    Public WithEvents topMargem As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents pDataHoraEmissao As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents ParametroConsultas As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents GroupFooter1 As DevExpress.XtraReports.UI.GroupFooterBand
    Friend WithEvents label3 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbTotalValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
    Friend WithEvents line3 As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents label48 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents label46 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents lbCodCondicao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLabel1 As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents XrLine1 As DevExpress.XtraReports.UI.XRLine
End Class
