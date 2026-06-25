<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrSubRelatorioFormaPgto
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
        Me.pNomeRelatorio = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pNomeConsulta = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pCodNomeEmpresa = New DevExpress.XtraReports.Parameters.Parameter()
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.pCodNomeUsuario = New DevExpress.XtraReports.Parameters.Parameter()
        Me.bottMargem = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.topMargem = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.pVersao = New DevExpress.XtraReports.Parameters.Parameter()
        Me.ParametroConsultas = New DevExpress.XtraReports.Parameters.Parameter()
        Me.pDataHoraEmissao = New DevExpress.XtraReports.Parameters.Parameter()
        Me.xrLblDetDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetMulta = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColJuros = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColMulta = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColDesc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblColValorPago = New DevExpress.XtraReports.UI.XRLabel()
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
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblDetValor, Me.xrLblDetJuros, Me.xrLblDetMulta, Me.xrLblDetDesc, Me.xrLblDetValorPago, Me.xrLblDetDescricao})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 16.75002!
        Me.Detail.Name = "Detail"
        Me.Detail.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100.0!)
        Me.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft
        '
        'pCodNomeUsuario
        '
        Me.pCodNomeUsuario.Description = "Código + Nome Usuario "
        Me.pCodNomeUsuario.Name = "pCodNomeUsuario"
        Me.pCodNomeUsuario.Visible = False
        '
        'bottMargem
        '
        Me.bottMargem.Dpi = 100.0!
        Me.bottMargem.HeightF = 13.54163!
        Me.bottMargem.Name = "bottMargem"
        '
        'topMargem
        '
        Me.topMargem.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblColDescricao, Me.xrLblColValor, Me.xrLblColJuros, Me.xrLblColMulta, Me.xrLblColDesc, Me.xrLblColValorPago})
        Me.topMargem.Dpi = 100.0!
        Me.topMargem.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.topMargem.HeightF = 28.54168!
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
        'xrLblDetDescricao
        '
        Me.xrLblDetDescricao.Dpi = 100.0!
        Me.xrLblDetDescricao.Font = New System.Drawing.Font("Arial", 7.5!)
        Me.xrLblDetDescricao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 1.37501!)
        Me.xrLblDetDescricao.Name = "xrLblDetDescricao"
        Me.xrLblDetDescricao.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        '
        'xrLblDetValor
        '
        Me.xrLblDetValor.Dpi = 100.0!
        Me.xrLblDetValor.Font = New System.Drawing.Font("Arial", 7.5!)
        Me.xrLblDetValor.LocationFloat = New DevExpress.Utils.PointFloat(434.5!, 1.37501!)
        Me.xrLblDetValor.Name = "xrLblDetValor"
        Me.xrLblDetValor.SizeF = New System.Drawing.SizeF(50.0!, 14.0!)
        Me.xrLblDetValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetJuros
        '
        Me.xrLblDetJuros.Dpi = 100.0!
        Me.xrLblDetJuros.Font = New System.Drawing.Font("Arial", 7.5!)
        Me.xrLblDetJuros.LocationFloat = New DevExpress.Utils.PointFloat(484.5!, 1.37501!)
        Me.xrLblDetJuros.Name = "xrLblDetJuros"
        Me.xrLblDetJuros.SizeF = New System.Drawing.SizeF(40.0!, 14.0!)
        Me.xrLblDetJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetMulta
        '
        Me.xrLblDetMulta.Dpi = 100.0!
        Me.xrLblDetMulta.Font = New System.Drawing.Font("Arial", 7.5!)
        Me.xrLblDetMulta.LocationFloat = New DevExpress.Utils.PointFloat(524.5!, 1.37501!)
        Me.xrLblDetMulta.Name = "xrLblDetMulta"
        Me.xrLblDetMulta.SizeF = New System.Drawing.SizeF(40.0!, 14.0!)
        Me.xrLblDetMulta.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetDesc
        '
        Me.xrLblDetDesc.Dpi = 100.0!
        Me.xrLblDetDesc.Font = New System.Drawing.Font("Arial", 7.5!)
        Me.xrLblDetDesc.LocationFloat = New DevExpress.Utils.PointFloat(564.5!, 1.37501!)
        Me.xrLblDetDesc.Name = "xrLblDetDesc"
        Me.xrLblDetDesc.SizeF = New System.Drawing.SizeF(40.0!, 14.0!)
        Me.xrLblDetDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetValorPago
        '
        Me.xrLblDetValorPago.Dpi = 100.0!
        Me.xrLblDetValorPago.Font = New System.Drawing.Font("Arial", 7.5!)
        Me.xrLblDetValorPago.LocationFloat = New DevExpress.Utils.PointFloat(604.5!, 1.37501!)
        Me.xrLblDetValorPago.Name = "xrLblDetValorPago"
        Me.xrLblDetValorPago.SizeF = New System.Drawing.SizeF(60.0!, 14.0!)
        Me.xrLblDetValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColDescricao
        '
        Me.xrLblColDescricao.Dpi = 100.0!
        Me.xrLblColDescricao.Font = New System.Drawing.Font("Arial", 7.5!, System.Drawing.FontStyle.Bold)
        Me.xrLblColDescricao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 14.54166!)
        Me.xrLblColDescricao.Name = "xrLblColDescricao"
        Me.xrLblColDescricao.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        Me.xrLblColDescricao.Text = "Descrição"
        '
        'xrLblColValor
        '
        Me.xrLblColValor.Dpi = 100.0!
        Me.xrLblColValor.Font = New System.Drawing.Font("Arial", 7.5!, System.Drawing.FontStyle.Bold)
        Me.xrLblColValor.LocationFloat = New DevExpress.Utils.PointFloat(434.5!, 14.54168!)
        Me.xrLblColValor.Name = "xrLblColValor"
        Me.xrLblColValor.SizeF = New System.Drawing.SizeF(50.0!, 14.0!)
        Me.xrLblColValor.Text = "Valor"
        Me.xrLblColValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColJuros
        '
        Me.xrLblColJuros.Dpi = 100.0!
        Me.xrLblColJuros.Font = New System.Drawing.Font("Arial", 7.5!, System.Drawing.FontStyle.Bold)
        Me.xrLblColJuros.LocationFloat = New DevExpress.Utils.PointFloat(484.5!, 14.54168!)
        Me.xrLblColJuros.Name = "xrLblColJuros"
        Me.xrLblColJuros.SizeF = New System.Drawing.SizeF(40.0!, 14.0!)
        Me.xrLblColJuros.Text = "Juros"
        Me.xrLblColJuros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColMulta
        '
        Me.xrLblColMulta.Dpi = 100.0!
        Me.xrLblColMulta.Font = New System.Drawing.Font("Arial", 7.5!, System.Drawing.FontStyle.Bold)
        Me.xrLblColMulta.LocationFloat = New DevExpress.Utils.PointFloat(524.5!, 14.54168!)
        Me.xrLblColMulta.Name = "xrLblColMulta"
        Me.xrLblColMulta.SizeF = New System.Drawing.SizeF(40.0!, 14.0!)
        Me.xrLblColMulta.Text = "Multa"
        Me.xrLblColMulta.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColDesc
        '
        Me.xrLblColDesc.Dpi = 100.0!
        Me.xrLblColDesc.Font = New System.Drawing.Font("Arial", 7.5!, System.Drawing.FontStyle.Bold)
        Me.xrLblColDesc.LocationFloat = New DevExpress.Utils.PointFloat(564.5!, 14.54168!)
        Me.xrLblColDesc.Name = "xrLblColDesc"
        Me.xrLblColDesc.SizeF = New System.Drawing.SizeF(40.0!, 14.0!)
        Me.xrLblColDesc.Text = "Desc."
        Me.xrLblColDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblColValorPago
        '
        Me.xrLblColValorPago.Dpi = 100.0!
        Me.xrLblColValorPago.Font = New System.Drawing.Font("Arial", 7.5!, System.Drawing.FontStyle.Bold)
        Me.xrLblColValorPago.LocationFloat = New DevExpress.Utils.PointFloat(604.5!, 14.54168!)
        Me.xrLblColValorPago.Name = "xrLblColValorPago"
        Me.xrLblColValorPago.SizeF = New System.Drawing.SizeF(60.0!, 14.0!)
        Me.xrLblColValorPago.Text = "Valor Pago"
        Me.xrLblColValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrSubRelatorioTaxas
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.topMargem, Me.Detail, Me.bottMargem})
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Landscape = True
        Me.Margins = New System.Drawing.Printing.Margins(40, 30, 29, 14)
        Me.PageHeight = 827
        Me.PageWidth = 1169
        Me.PaperKind = System.Drawing.Printing.PaperKind.A4
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.pCodNomeUsuario, Me.pCodNomeEmpresa, Me.pVersao, Me.pNomeConsulta, Me.pNomeRelatorio, Me.pDataHoraEmissao, Me.ParametroConsultas})
        Me.ScriptLanguage = DevExpress.XtraReports.ScriptLanguage.VisualBasic
        Me.SnapGridSize = 4.166667!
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
    Friend WithEvents xrLblDetDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetMulta As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColDescricao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColValor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColJuros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColMulta As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColDesc As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblColValorPago As DevExpress.XtraReports.UI.XRLabel
End Class
