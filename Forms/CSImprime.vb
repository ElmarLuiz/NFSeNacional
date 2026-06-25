Imports System.Drawing
Imports CEOSoftware.ERP.Forms

Public Class CSImprime
    Inherits CSForm

    Protected wiTipoRelatorio As CEOSoftware.ERP.Imprime.ReportTipo
    Dim waParametrosNome As String() = New String() {}
    Dim waParametrosValores As String() = New String() {}

    ''' <summary>
    ''' Para casos onde o sistema utilize master detail. Todos os dados deverão estar nos tables
    ''' </summary>
    ''' <remarks></remarks>
    Protected woDataSet As Data.DataSet = Nothing

    Event AntesImprimir(ByVal Relatio As CEOSoftware.ERP.Imprime.ReportTipo, ByRef pParametrosNome() As String, ByRef pParametrosValores() As String)
    Event DepoisImprimir()

    Private Sub btImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btImprimir.Click
        Try
            ReDim waParametrosNome(0)
            ReDim waParametrosValores(0)
            RaiseEvent AntesImprimir(wiTipoRelatorio, waParametrosNome, waParametrosValores)
            CEOSoftware.ERP.Imprime.Imprimir.ExecutarImpressao(wiTipoRelatorio, CEOSoftware.ERP.Imprime.Base.TipoImpressao.tiVisualizar, woDataSet, "", waParametrosNome, waParametrosValores)
            RaiseEvent DepoisImprimir()
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub mnuExportar_Click(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles mnuPdf.ItemClick, mnuTxt.ItemClick, mnuXls.ItemClick, mnuXRtf.ItemClick, mnuHtml.ItemClick, mnuImagem.ItemClick, mnuVisualizar.ItemClick, mnuImprimir.ItemClick
        CEOSoftware.Util.MFProcessando(True)
        ReDim waParametrosNome(0)
        ReDim waParametrosValores(0)
        RaiseEvent AntesImprimir(wiTipoRelatorio, waParametrosNome, waParametrosValores)

        Try
            Dim wsPath As String = ""

            If e.Item.Tag > 1 Then

                sfdExport.AddExtension = True
                sfdExport.DefaultExt = ""

                Select Case DirectCast(CInt(e.Item.Tag), CEOSoftware.ERP.Imprime.Base.TipoImpressao)
                    Case CEOSoftware.ERP.Imprime.Base.TipoImpressao.tiPDFExport
                        sfdExport.DefaultExt = "*.pdf"
                    Case CEOSoftware.ERP.Imprime.Base.TipoImpressao.tiHtmlExport
                        sfdExport.DefaultExt = "*.htm"
                    Case CEOSoftware.ERP.Imprime.Base.TipoImpressao.tiImageExport
                        sfdExport.DefaultExt = "*.png"
                    Case CEOSoftware.ERP.Imprime.Base.TipoImpressao.tiRtfExport
                        sfdExport.DefaultExt = "*.rtf"
                    Case CEOSoftware.ERP.Imprime.Base.TipoImpressao.tiTextExport
                        sfdExport.DefaultExt = "*.txt"
                    Case CEOSoftware.ERP.Imprime.Base.TipoImpressao.tiXlsExport
                        sfdExport.DefaultExt = "*.xls"
                    Case Else
                        Throw New CEOSoftware.ERP.Excecao.CEOException("Formato de arquivo não tratado ou desconhecido.", Excecao.ErroTipo.etAcessoArquivo)
                End Select

                Dim wiResult As System.Windows.Forms.DialogResult = sfdExport.ShowDialog(Me)

                Select Case wiResult
                    Case System.Windows.Forms.DialogResult.OK, System.Windows.Forms.DialogResult.Yes
                        wsPath = sfdExport.FileName
                    Case Else
                        wsPath = ""
                End Select
            End If

            CEOSoftware.ERP.Imprime.Imprimir.ExecutarImpressao(wiTipoRelatorio, DirectCast(CInt(e.Item.Tag), CEOSoftware.ERP.Imprime.Base.TipoImpressao), woDataSet, wsPath, waParametrosNome, waParametrosValores)

            RaiseEvent DepoisImprimir()
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            CEOSoftware.Util.MFProcessando(False)
        End Try
    End Sub
    Private Sub CSImprime_Resize(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Resize

        ''foi preciso desenvolver a ancora na mão pois o sistema ao herdar os dados saida de posição caso a janela estivesse com tamanho diferente.
        Dim wpLocation As New Point

        wpLocation.X = Me.Width - (btImprimir.Width + 20)
        wpLocation.Y = Me.Height - (btImprimir.Height + 60)

        btImprimir.Location = wpLocation
    End Sub

    Public Sub ModeloBasico()

    End Sub

    Private Sub mnuModeloBasico_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles mnuModeloBasico.ItemClick
        CEOSoftware.Util.MFProcessando(True)
        ReDim waParametrosNome(0)
        ReDim waParametrosValores(0)
        wiTipoRelatorio = CEOSoftware.ERP.Imprime.ReportTipo.rtCodigoBarrasMoldeBasico
        RaiseEvent AntesImprimir(wiTipoRelatorio, waParametrosNome, waParametrosValores)
        Try
            CEOSoftware.ERP.Imprime.Imprimir.ExecutarImpressao(wiTipoRelatorio, CEOSoftware.ERP.Imprime.Base.TipoImpressao.tiVisualizar, woDataSet, "", waParametrosNome, waParametrosValores)
            RaiseEvent DepoisImprimir()
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            CEOSoftware.Util.MFProcessando(False)
        End Try
    End Sub

    Private Sub mnuModeloCompleto_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles mnuModeloCompleto.ItemClick
        CEOSoftware.Util.MFProcessando(True)
        ReDim waParametrosNome(0)
        ReDim waParametrosValores(0)
        wiTipoRelatorio = CEOSoftware.ERP.Imprime.ReportTipo.rtCodigoBarrasMoldeCompleto
        RaiseEvent AntesImprimir(wiTipoRelatorio, waParametrosNome, waParametrosValores)
        Try
            CEOSoftware.ERP.Imprime.Imprimir.ExecutarImpressao(wiTipoRelatorio, CEOSoftware.ERP.Imprime.Base.TipoImpressao.tiVisualizar, woDataSet, "", waParametrosNome, waParametrosValores)
            RaiseEvent DepoisImprimir()
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            CEOSoftware.Util.MFProcessando(False)
        End Try
    End Sub
End Class