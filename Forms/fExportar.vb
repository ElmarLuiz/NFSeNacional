Imports CEOSoftware.Util

Imports System.Text

Public Class fExportar

#Region "Variáveis"
    Dim _Diretorio, _NomeArquivo As String

    Dim _Layout As DevExpress.XtraGrid.Views.Grid.GridView
    Dim _Relatorio As DevExpress.XtraReports.UI.XtraReport

    Dim wcsFormato As csFormato

#End Region

#Region "Propriedades e Enum"
    Enum csFormato
        [PDF]
        [HTML]
        [Excel]
        [Word]
    End Enum

    Property Relatorio() As DevExpress.XtraReports.UI.XtraReport
        Get
            Return _Relatorio
        End Get
        Set(ByVal value As DevExpress.XtraReports.UI.XtraReport)
            _Relatorio = value
        End Set
    End Property
#End Region

#Region "Exportar Relatórios"
    Private Sub btSair_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btSair.Click

        Me.Close()

    End Sub

    Private Sub btExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btExportar.Click

        If MFEmpty(txArquivo.Text.Trim) Then
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Informe um diretório para a gravação do arquivo.", Excecao.ErroTipo.etAviso)
            txArquivo.Focus()
        Else
            If MFExportar() Then
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Relatório exportado com sucesso." & vbCrLf & vbCrLf & txArquivo.Text, Excecao.ErroTipo.etAviso)
            Else
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Não foi possivel exportar o relatório: " & vbCrLf & vbCrLf & txArquivo.Text, Excecao.ErroTipo.etAcessoArquivo)
            End If

            Me.Close()
        End If

    End Sub

    Private Sub txDiretorio_EnterPressionado() Handles txArquivo.EnterPressionado

        MFProcessando(True)

        woSalvarArquivo.InitialDirectory = DirRelatorio

        Select Case DirectCast(opFormato.SelectedIndex, csFormato)
            Case csFormato.PDF : woSalvarArquivo.Filter = " Arquivo PDF (*.PDF)|*.PDF"
            Case csFormato.HTML : woSalvarArquivo.Filter = " Arquivo HTML (*.HTML)|*.HTML"
            Case csFormato.Excel : woSalvarArquivo.Filter = " Arquivo XLS (*.XLS)|*.XLS" ''|Arquivo XLSX (*.XLSX)|*.XLSX"
            Case csFormato.Word : woSalvarArquivo.Filter = " Arquivo DOC (*.DOC)|*.DOC" ''|Arquivo DOCX (*.DOCX)|*.DOCX"
        End Select

        If woSalvarArquivo.ShowDialog = Windows.Forms.DialogResult.OK Then txArquivo.Text = woSalvarArquivo.FileName

        MFProcessando(False)
    End Sub

    Public Function MFExportar() As Boolean

        MFProcessando(True)

        Try
            Select Case DirectCast(opFormato.SelectedIndex, csFormato)
                Case csFormato.PDF : Relatorio.ExportToPdf(txArquivo.Text)
                Case csFormato.HTML : Relatorio.ExportToHtml(txArquivo.Text)
                Case csFormato.Excel : Relatorio.ExportToXls(txArquivo.Text)
                Case csFormato.Word : Relatorio.ExportToRtf(txArquivo.Text)
            End Select
        Catch ex As Exception
            Return False
        End Try

        Return True

        MFProcessando(False)

    End Function

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        Relatorio = New DevExpress.XtraReports.UI.XtraReport

        Me.LookAndFeel.SkinName = woERP.NomeSkin
    End Sub
#End Region

End Class