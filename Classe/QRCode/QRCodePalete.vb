Imports System.Data
Imports DevExpress.XtraReports.UI
Imports CEOSoftware.ERP.Imprime.Base.mdlImprimeBase
Imports Gma.QrCodeNet.Encoding
Imports System.Drawing

Public Class QRCodePalete
    Implements IDisposable

    Private Const CNT_NOME_CONSULTA_QRCODE As String = "QRCodePalete"
    Private Const CNT_NOME_RELATORIO_QRCODE As String = "rptQRCodePalete"

    Private Property Numero As String
    Private Property CodPalete As Integer
    Private Property CodEmpresa As Integer
    Private Property InformacoesPalete As DataTable
    Private Property Consulta As New ucConsultas
    Private Property Relatorio As xrNovoRelatorio

    Public Sub New(ByVal psNumero As String, ByVal piCodPalete As Integer)
        Numero = psNumero
        CodPalete = piCodPalete
    End Sub

    Public Sub AbrirQRCode()
        InformacoesPalete = MFObterDadosPalete()

        RemoveHandler Consulta.DepoisAbrirConsulta, AddressOf DepoisAbrirConsulta
        AddHandler Consulta.DepoisAbrirConsulta, AddressOf DepoisAbrirConsulta

        Consulta.AbrirConsulta(CNT_NOME_CONSULTA_QRCODE, TipoLayout.tlPublico)
    End Sub

    Private Function MFObterDadosPalete() As DataTable
        Dim woSQL As New ADO.SQL

        woSQL.TabelaPrincipal("Paletes")

        woSQL.CampoRetorno("Paletes.CodPalete")
        woSQL.CampoRetorno("Paletes.CodReferencia")
        woSQL.CampoRetorno("'C' AS Paletizador")
        woSQL.CampoRetorno("Paletes.DataCriacao")
        woSQL.CampoRetorno("Clientes.CodCliente")
        woSQL.CampoRetorno("Clientes.RazaoSocial")

        woSQL.Relacionar("Paletes", "CodPalete", "CnsPaletesProdutos", "CodPalete")
        woSQL.Relacionar("Paletes", "CodEmpresa", "CnsPaletesProdutos", "CodEmpresa")

        woSQL.Relacionar("CnsPaletesProdutos", "Numero", "MovimentoEstoque", "Numero")
        woSQL.Relacionar("CnsPaletesProdutos", "CodProduto", "MovimentoEstoque", "CodProduto")
        woSQL.Relacionar("CnsPaletesProdutos", "CodEmpresa", "MovimentoEstoque", "CodEmpresa")

        woSQL.Relacionar("MovimentoEstoque", "CodCliente", "Clientes", "CodCliente")

        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "CnsPaletesProdutos.Numero", Numero, "=")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CnsPaletesProdutos.CodPalete", CodPalete, "=")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CnsPaletesProdutos.CodEmpresa", woERP.Configuracao.Empresa.Codigo, "=")

        woSQL.AgruparPor("Paletes.CodPalete", "Paletes.DataCriacao", "Clientes.CodCliente", "Clientes.RazaoSocial, Paletes.CodReferencia")

        Return woERP.dbADO.DataTable(woSQL.SQLSelecao)
    End Function

    Public Sub DepoisAbrirConsulta(ByVal sender As Object, ByRef DataTable As DataTable, ByVal NomeConsulta As String, ByVal TipoLayout As TipoLayout)
        DataTable = InformacoesPalete
    End Sub

    Public Sub VisualizarQRCode()
        Dim waParametros As ParametroTipo() = New ParametroTipo() {}
        Dim waParamValor As String() = New String() {}
        Dim wsNomeArquivo As String = String.Empty

        RemoveHandler Consulta.AntesImprimir, AddressOf MFAntesImprimir
        AddHandler Consulta.AntesImprimir, AddressOf MFAntesImprimir

        If woERP Is Nothing Then
            CEOSoftware.ERP.Tabelas.woERP = New CEOSoftware.ERP.Padrao()
            woERP.Localizer()
        End If

        Consulta.PreVisualizar(CNT_NOME_RELATORIO_QRCODE, New String() {}, New String() {})

        Relatorio.ShowPreview()
    End Sub

    Private Sub MFAntesImprimir(sender As Object, ByRef AbortAction As Boolean)
        Dim woQRCode As New QrCodeControl
        Dim woBitmap As Bitmap

        AbortAction = True
        Relatorio = sender

        woQRCode.AutoSize = True

        woQRCode.Text = InformacoesPalete.Rows(0)("Paletizador") & "," & CodPalete & "," & InformacoesPalete.Rows(0)("CodCliente")

        woBitmap = New Bitmap(woQRCode.Size.Width, woQRCode.Size.Height)

        woQRCode.DrawToBitmap(woBitmap, New Rectangle(New Point(0, 0), woBitmap.Size))

        DirectCast(Relatorio.Report.FindControl("pbQRCode", True), XRPictureBox).Sizing = DevExpress.XtraPrinting.ImageSizeMode.AutoSize
        DirectCast(Relatorio.Report.FindControl("pbQRCode", True), XRPictureBox).Image = woBitmap

        Relatorio.CreateDocument()
    End Sub

#Region "IDisposable Support"
    Private disposedValue As Boolean ' To detect redundant calls

    ' IDisposable
    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: dispose managed state (managed objects).
                InformacoesPalete.Dispose()
                Consulta.Dispose()
            End If

            ' TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
            ' TODO: set large fields to null.
        End If
        Me.disposedValue = True
    End Sub

    ' TODO: override Finalize() only if Dispose(ByVal disposing As Boolean) above has code to free unmanaged resources.
    'Protected Overrides Sub Finalize()
    '    ' Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
    '    Dispose(False)
    '    MyBase.Finalize()
    'End Sub

    ' This code added by Visual Basic to correctly implement the disposable pattern.
    Public Sub Dispose() Implements IDisposable.Dispose
        ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

End Class
