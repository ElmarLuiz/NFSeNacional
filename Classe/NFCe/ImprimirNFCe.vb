Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI

Public Class ImprimirNFCe
    Private Danfe As DanfeNFCe

    Public Property Numeros As String() = New String() {}
    Public Property TipoNota As DanfeNFe.TipoNota = DanfeNFe.TipoNota.Indefinido
    Public Property CodEmpresa As Integer
    Public Property GerarPDF As Boolean = False

    Public Sub AdcionarNumero(NovoNumero As String)
        AddItemArray(Numeros, NovoNumero)
    End Sub

    Public Sub Executar(Optional GerarPDF As Boolean = False, Optional pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "")
        If Numeros.Length = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Informe uma nota antes de iniciar a impressão.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If

        If CodEmpresa = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Informe uma empresa antes de iniciar a impressão.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If

        If TipoNota = DanfeNFe.TipoNota.Indefinido Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Tipo de nota não foi definido.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If

        Dim woRelatorio As XtraReport = Nothing

        For i As Integer = 0 To Numeros.Length - 1
            Danfe = New DanfeNFCe

            RemoveHandler Danfe.AntesPreview, AddressOf MFAntesPreview
                AddHandler Danfe.AntesPreview, AddressOf MFAntesPreview

                Danfe.Numero = Numeros(i)
                Danfe.CodEmpresa = CodEmpresa
                Danfe.TipoNotaFiscal = TipoNota

                Danfe.ImprimirDANFE(Numeros(i), CodEmpresa, GerarPDF, False, TipoNota, False)

                If woRelatorio Is Nothing Then
                woRelatorio = Danfe.ModeloDANFENFCe(Danfe.ModeloDanfe, Nothing, Nothing, Nothing)
                woRelatorio.DrawWatermark = False
                    woRelatorio.Watermark.Text = ""
                    woRelatorio.CreateDocument()
                    woRelatorio.Pages.Clear()
                End If

            woRelatorio.Pages.AddRange(Danfe.RelatorioFinal.Pages)
        Next

        woRelatorio.PrintingSystem.ContinuousPageNumbering = False
        woRelatorio.PrintingSystem.ContinuousPageNumbering = True

        Dim woPrintTool As ReportPrintTool

        woPrintTool = New ReportPrintTool(woRelatorio)

        With woPrintTool.PreviewForm.PrintControl
            .Zoom = 2
            .ScrollPageUp()
        End With

        If pImprimir Then
            If Not MFEmpty(pNomeImpressora) Then
                woPrintTool.Print(pNomeImpressora)
            Else
                woPrintTool.Print()
            End If
        Else
            woPrintTool.ShowPreview()
        End If
    End Sub

    Private Sub MFAntesPreview(ByRef AbortPreview As Boolean)
        AbortPreview = True
    End Sub

End Class
