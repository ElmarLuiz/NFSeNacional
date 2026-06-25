Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI

Public Class ImprimirDanfes
    Private Danfe As DanfeNFe

    Public Property CodEmpresa As Integer
    Public Property Numeros As String() = New String() {}
    Public Property TipoNota As DanfeNFe.TipoNota = DanfeNFe.TipoNota.Indefinido

    Public Sub AdcionarNumero(NovoNumero As String)
        AddItemArray(Numeros, NovoNumero)
    End Sub

    Public Sub Executar(Optional GerarPDF As Boolean = False, Optional pImprimir As Boolean = False)
        If Numeros.Length = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Informe uma nota antes de iniciar a impressão.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If

        If CodEmpresa = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Informe uma empresa antes de iniciar a impressão.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If

        If TipoNota = DanfeNFe.TipoNota.Indefinido Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Tipo de nota não foi definido.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If

        Dim woRelatorio As xrNovoRelatorio = Nothing

        For i As Integer = 0 To Numeros.Length - 1
            Try
                Danfe = New DanfeNFe

                RemoveHandler Danfe.AntesPreview, AddressOf MFAntesPreview
                AddHandler Danfe.AntesPreview, AddressOf MFAntesPreview

                Danfe.ImprimirDANFE(Numeros(i), CodEmpresa, TipoNota, GerarPDF, False, True, False)

                If woRelatorio Is Nothing Then
                    woRelatorio = New xrNovoRelatorio
                    woRelatorio.LoadLayout(New System.IO.MemoryStream(My.Resources.Danfe))
                    woRelatorio.CreateDocument()
                    woRelatorio.Pages.Clear()
                End If

                If Danfe.RptGeral.Pages.Count = 0 Then
                    Danfe.RptGeral.CreateDocument()
                End If
                woRelatorio.Pages.AddRange(Danfe.RptGeral.Pages)
            Finally
                Danfe.Dispose()
            End Try
        Next

        woRelatorio.PrintingSystem.ContinuousPageNumbering = False
        woRelatorio.PrintingSystem.ContinuousPageNumbering = True

        If pImprimir Then
            woRelatorio.Print()
        Else
            woRelatorio.ShowPreview()
        End If
    End Sub

    Private Sub MFAntesPreview(ByRef AbortPreview As Boolean)
        AbortPreview = True
    End Sub

End Class
