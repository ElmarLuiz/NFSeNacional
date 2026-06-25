Imports CEOSoftware.Util

Imports System.IO
Imports System.Data
Imports System.ComponentModel

Imports DevExpress.XtraReports.UI
Imports System.Linq

Public Class MontaConsulta
    Inherits CEOSoftware.ERP.Cadastros.Dados.Consulta

    Private wiCopias As Int16

    Public Event AdicionaParametros()
    Public Event AntesPreview()
    Public Event ValidarAntesPreview(ByVal sender As Object, ByRef AbortAction As Boolean)
    Public Event AntesImprimir()
    Public Event ValidarAntesImprimir(ByVal sender As Object, ByRef AbortAction As Boolean)

    Public Enum RelatorioEstado
        reNovo = 1
        reAlterar = 2
        reVisualizar = 3
        reImprimir = 4
    End Enum
    Public Enum csVariavelAmbiente
        CodEmpresa = 1
        CodUsuario = 2
        DataAtual = 3
        Customizada = 4
        Customizada_CodEmpresa = 5
        Customizada_CodUsuario = 6
        Customizada_EmpresasAutorizadas = 7
    End Enum
    Public Enum csTipoVariavelAbiente
        Controle = 1
        Consulta = 2
    End Enum

    Public Enum csFormatoExportacao
        Csv
        Html
        Image
        Mht
        Pdf
        Rtf
        Text
        Xls
        Xlsx
    End Enum

    Public Structure VariavelAmbiente
        Property Variavel As csVariavelAmbiente
        Property Tipo As csTipoVariavelAbiente
        Property NomeCampo As String

        Public Sub New(poVariavel As csVariavelAmbiente, poTipo As csTipoVariavelAbiente, psNomeCampo As String)
            Variavel = poVariavel
            Tipo = poTipo
            NomeCampo = psNomeCampo
        End Sub
    End Structure

    Private weEstadoRelatorio As RelatorioEstado
    Private woRelatorio As New xrNovoRelatorio
    Public Shared waParametrosRel As String() = New String() {"pCodNomeUsuario", "pCodNomeEmpresa", "pVersao", "pNomeConsulta", "pNomeRelatorio", "pLogradouro", "pNumeroEnd", "pComplemento", "pBairro", "pCidade", "pEstado", "pCep", "pTelefone1", "pFax", "pCNPJ", "pInscricaoEstadual", "pEmail"}

    Public ReadOnly Property ArquivoXML(ByVal pFileName As String) As String
        Get
            Return DirLayout & If(":,".IndexOf(DirLayout(DirLayout.Length - 1)) < 0, "\", "") & pFileName & ".xml"
        End Get
    End Property
    Public ReadOnly Property ArquivoRepx(ByVal pFileName As String) As String
        Get
            Dim swTexto As IO.StreamWriter
            Dim wsArquivo As String = DirRelatorio & pFileName & ".repx"
            Dim wsXMLRelatorio As String = ""

            If Not ConsultaRelatorio Is Nothing Then
                Dim woRows As Data.DataRow() = ConsultaRelatorio.Tables.Select("NomeRelatorio = '" & pFileName & "'")
                wsXMLRelatorio = woRows(0)("LayoutXML").ToString
                woRows = Nothing
            End If

            If MFExisteArquivo(wsArquivo) Then
                MFExcluirArquivo(wsArquivo)
            End If

            swTexto = New IO.StreamWriter(wsArquivo)
            swTexto.Write(wsXMLRelatorio)
            swTexto.Flush()
            swTexto.Close()

            Return wsArquivo
        End Get
    End Property
    Public ReadOnly Property Relatorio As xrNovoRelatorio
        Get
            Return woRelatorio
        End Get
    End Property

    Public Sub New(Optional ByVal pDirLayout As String = "", Optional ByVal pDirRelatorio As String = "")
        mdlImprime.DirLayout = pDirLayout & If(Not MFEmpty(pDirLayout) AndAlso Not "\/".Contains(pDirLayout.Substring(pDirLayout.Length - 1)), "/", "")
        mdlImprime.DirRelatorio = pDirRelatorio & If(Not MFEmpty(pDirRelatorio) AndAlso Not "\/".Contains(pDirRelatorio.Substring(pDirRelatorio.Length - 1)), "/", "")
    End Sub
    Public Function SalvarPosicaoControle(paControles() As ParametroTipo) As Boolean
        Dim woLista As New List(Of ParametroTipo)(paControles)
        Me.ConsultaSQL.CampoPorNome("Parametros") = ParametroTipo.SalvarParametroXML(woLista)
        Return True
    End Function
    Public Function ObterLayoutGrid(ByVal pGrid As DevExpress.XtraGrid.Views.Grid.GridView, ByVal pNomeLayout As String) As String

        Dim wsLayoutXML As String = ""

        If Not pNomeLayout.Trim.Equals("") AndAlso Not pGrid Is Nothing Then
            wsLayoutXML = MFObterLayoutGrid(pGrid, pNomeLayout)
        End If

        Return wsLayoutXML
    End Function
    Public Function ObterFiltro(ByVal pPainel As DevExpress.XtraEditors.XtraScrollableControl, ByVal pNomeLayout As String) As String
        Dim wsFiltroConfiguracao As String = ""

        If Not pNomeLayout.Trim.Equals("") AndAlso Not pPainel Is Nothing Then
            wsFiltroConfiguracao = MFObterFiltro(pPainel, pNomeLayout)
        End If

        Return wsFiltroConfiguracao
    End Function
    Public Sub ConfigurarLayoutGrid(ByVal pGrid As DevExpress.XtraGrid.Views.Grid.GridView, ByVal pNomeLayout As String, Optional ByVal psTipoConsulta As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlParticular)
        If MFEmpty(pNomeLayout) Then
            Throw New Excecao.CEOException("Não foi informado o nome do Layout a ser gravado.", Excecao.ErroTipo.etProcessameto)
        End If

        Dim xmlDOC As New Xml.XmlDocument
        Dim wsArquivo As String = DirLayout & pNomeLayout & ".xml"
        Dim wsDirConsulta As String = ""

        wsDirConsulta = MFNomeDiretorio(ArquivoXML(pNomeLayout))

        If Not MFExisteDiretorio(wsDirConsulta) Then
            MFCriarDiretorio(wsDirConsulta)
        End If

        Dim Rows As Data.DataRow() = ConsultaLayout.Tables.Select("NomeLayout = '" & pNomeLayout & "'")
        Try
            Dim wsLayout As String = ""
            If Rows.Length > 0 AndAlso Rows(0)("LayoutXML").ToString.Trim <> "" Then
                wsLayout = Rows(0)("LayoutXML").ToString.Trim
            Else
                wsLayout = MFObterLayoutGrid(pGrid, pNomeLayout)
            End If

            xmlDOC.LoadXml(wsLayout)
            xmlDOC.Save(wsArquivo)
        Finally
            Rows = Nothing
        End Try

        pGrid.RestoreLayoutFromXml(wsArquivo)

        MFExcluirArquivo(wsArquivo)
    End Sub
    Public Sub ConfigurarFiltro(ByVal pPainel As DevExpress.XtraEditors.XtraScrollableControl, ByVal pNomeFiltro As String, Optional ByVal psTipoConsulta As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlParticular)
        If MFEmpty(pNomeFiltro) Then
            Throw New Excecao.CEOException("Não foi informado o nome do Filtro a ser gravado.", Excecao.ErroTipo.etProcessameto)
        End If

        Dim Rows As Data.DataRow() = ConsultaFiltro.Tables.Select("NomeFiltro = '" & pNomeFiltro & "'")
        Dim wsFiltro As String = ""
        Dim wlConfiguracao As String() = New String() {}
        Try
            If Rows.Length > 0 AndAlso Rows(0)("FiltroConfiguracao").ToString.Trim <> "" Then
                wsFiltro = Rows(0)("FiltroConfiguracao").ToString.Trim
            Else
                wsFiltro = MFObterFiltro(pPainel, pNomeFiltro)
            End If

            Me.EditarRegistroSelecionado()

            For Each Control As Windows.Forms.Control In pPainel.Controls
                Me.AtribuirValorControle(Control, "")
            Next

            If wsFiltro <> "" Then
                wlConfiguracao = Split(wsFiltro, vbCrLf)

                For Each Item As String In wlConfiguracao
                    Dim waNomeValor As String() = Split(Item, "|")
                    Dim waTabelaCampo As String() = Split(waNomeValor(0), ".")
                    Dim woControle As Windows.Forms.Control = Nothing

                    If pPainel.Controls.Find(waTabelaCampo(0) & "_" & waTabelaCampo(1), True) IsNot Nothing AndAlso pPainel.Controls.Find(waTabelaCampo(0) & "_" & waTabelaCampo(1), True).Length > 0 Then
                        woControle = pPainel.Controls.Find(waTabelaCampo(0) & "_" & waTabelaCampo(1), True)(0)
                    End If
                    Me.AtribuirValorControle(woControle, waNomeValor(1))
                Next
            End If
        Finally
            Rows = Nothing
        End Try
    End Sub
    Public Function ArquivoLayoutXML(ByVal pNomeRelatorio As String) As String
        Dim wsLocalArquivo As String = DirRelatorio & pNomeRelatorio & ".repx"
        Dim rows As DataRow() = ConsultaRelatorio.Tables.Select("NomeRelatorio = '" & pNomeRelatorio & "'")

        Try
            If rows Is Nothing OrElse rows.Length = 0 Then
                Throw New CEOSoftware.ERP.Excecao.CEOException(String.Format("Relatório {0} não encontrado na base de dados.", pNomeRelatorio), Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If

            If MFExisteArquivo(wsLocalArquivo) Then
                MFExcluirArquivo(wsLocalArquivo)
            End If
            Try
                If Not MFExisteDiretorio(MFNomeDiretorio(wsLocalArquivo)) Then
                    MFCriarDiretorio(MFNomeDiretorio(wsLocalArquivo))
                End If
                System.IO.File.WriteAllText(wsLocalArquivo, rows(0)("LayoutXML"))
            Catch ex As Exception
                wsLocalArquivo = ConcatFilePath(pNomeRelatorio & ".repx", My.Application.Info.DirectoryPath)
                System.IO.File.WriteAllText(wsLocalArquivo, rows(0)("LayoutXML"))
            End Try
        Finally
            rows = Nothing
        End Try

        Return wsLocalArquivo
    End Function
    Private Function MFObterRelatorio(ByVal Filter As String, ByVal pNomeRelatorio As String, ByVal pDataSource As Data.DataTable) As xrNovoRelatorio
        Dim woRpt As xrNovoRelatorio = ObterRelatorio(pDataSource, pNomeRelatorio, Filter)

        RaiseEvent AdicionaParametros()
        If weEstadoRelatorio = RelatorioEstado.reImprimir Then
            RaiseEvent AntesImprimir()
        Else
            RaiseEvent AntesPreview()
        End If

        MFAjustaImagemRel(woRpt)

        Dim AbortAction As Boolean = False
        If weEstadoRelatorio = RelatorioEstado.reImprimir Then
            RaiseEvent ValidarAntesImprimir(woRpt, AbortAction)
        Else
            RaiseEvent ValidarAntesPreview(woRpt, AbortAction)
        End If

        If Not AbortAction Then
            woRpt.PrinterName = ImpressoraRelatorio(pNomeRelatorio)
            Return woRpt
        Else
            Return Nothing
        End If
    End Function
    Public Sub PreVisualizar(ByVal Filter As String, ByVal pNomeRelatorio As String, ByVal pDataSource As Data.DataTable, Optional pModal As Boolean = False, Optional pSegundaVia As Boolean = False, Optional pFecharAposAbertura As Boolean = False)
        Try
            weEstadoRelatorio = RelatorioEstado.reVisualizar
            Dim woRpt As XtraReport = MFObterRelatorio(Filter, pNomeRelatorio, pDataSource)
            If woRpt Is Nothing Then Exit Sub

            If pSegundaVia Then
                Dim woRelatorioFinal As New xrNovoRelatorio
                woRelatorioFinal.PrintingSystem.ContinuousPageNumbering = True

                Dim woRpt2 As XtraReport = MFObterRelatorio(Filter, pNomeRelatorio, pDataSource)
                If woRpt2 Is Nothing Then Exit Sub

                woRpt.CreateDocument()
                woRelatorioFinal.Pages.AddRange(woRpt.Pages)
                woRpt2.Parameters("pViaDocumento").Value = "2° Via"
                woRpt2.CreateDocument()
                woRelatorioFinal.Pages.AddRange(woRpt2.Pages)

                If pModal Then
                    woRelatorioFinal.ShowPreviewDialog()
                Else
                    woRelatorioFinal.ShowPreview()
                End If
            Else
                If pModal Then
                    woRpt.ShowPreviewDialog()
                Else
                    woRpt.ShowPreview()
                    woRpt.PaperKind = Drawing.Printing.PaperKind.Custom
                    woRpt.PageHeight = 1
                    woRpt.PageWidth = 1
                    If pFecharAposAbertura Then
                        System.Threading.Thread.Sleep(300)
                        woRpt.ClosePreview
                    End If
                End If
            End If
        Catch ex As Exception
            Throw New CEOSoftware.ERP.Excecao.CEOException(ex)
        End Try
    End Sub
    Public Sub Imprimir(ByVal Filter As String, ByVal pNomeRelatorio As String, ByVal pDataSource As Data.DataTable, psNomeImpressora As String, Optional pSegundaVia As Boolean = False, Optional ByVal pNumeroCopias As Int16 = 0)
        Try
            wiCopias = 0
            weEstadoRelatorio = RelatorioEstado.reImprimir
            Dim woRpt As XtraReport = MFObterRelatorio(Filter, pNomeRelatorio, pDataSource)
            If woRpt Is Nothing Then Exit Sub

            If pSegundaVia Then
                Dim woRelatorioFinal As New XtraReport
                woRelatorioFinal.PrintingSystem.ContinuousPageNumbering = True

                Dim woRpt2 As XtraReport = MFObterRelatorio(Filter, pNomeRelatorio, pDataSource)
                If woRpt2 Is Nothing Then Exit Sub

                woRpt.CreateDocument()
                woRelatorioFinal.Pages.AddRange(woRpt.Pages)
                woRpt2.Parameters("pViaDocumento").Value = "2° Via"
                woRpt2.CreateDocument()
                woRelatorioFinal.Pages.AddRange(woRpt2.Pages)

                woRelatorioFinal.Print(psNomeImpressora)
            Else
                AddHandler woRpt.PrintingSystem.StartPrint, AddressOf MFCopias
                wiCopias = pNumeroCopias
                woRpt.Print(psNomeImpressora)
            End If
        Catch ex As Exception
            Throw New CEOSoftware.ERP.Excecao.CEOException(ex)
        End Try
    End Sub
    Private Sub MFCopias(ByVal sender As Object, e As DevExpress.XtraPrinting.PrintDocumentEventArgs)
        e.PrintDocument.PrinterSettings.Copies = wiCopias
    End Sub
    Private Function MFCriarArquivo(ByVal pNomeRelatorio As String, ByVal pPasta As String, Optional ByVal pNomeArquivo As String = "", Optional ByVal pFormato As csFormatoExportacao = csFormatoExportacao.Pdf) As String
        Dim wsArquivo As String = ""

        If MFEmpty(pPasta) Then
            Throw New Excecao.CEOException("Pasta para exportação deve ser informada !", Excecao.ErroTipo.etProcessameto)
        ElseIf Not MFExisteDiretorio(pPasta) Then
            Throw New Excecao.CEOException("Pasta '" & pPasta & "' não foi localizada !", Excecao.ErroTipo.etProcessameto)
        End If

        If MFEmpty(pNomeArquivo) Then
            pNomeArquivo = pNomeRelatorio.ToString
        End If

        pNomeArquivo = MFAjustaExtensao(pNomeArquivo.Trim, pFormato.ToString.ToLower)

        wsArquivo = pPasta & "\" & pNomeArquivo

        If MFExisteArquivo(wsArquivo) AndAlso Not MFExcluirArquivo(wsArquivo) Then
            Throw New Excecao.CEOException("Não foi possível excluir '" & wsArquivo & "' para exportação do relatório !", Excecao.ErroTipo.etProcessameto)
        End If

        Return wsArquivo
    End Function
    Private Sub MFGerarRelatorio(ByVal pFiltro As String,
                                 ByVal pNomeRelatorio As String,
                                 ByVal pDataSource As DataTable,
                                 ByVal pArquivo As String,
                                 Optional ByVal pFormato As csFormatoExportacao = csFormatoExportacao.Pdf,
                                 Optional ByVal pRawDataMode As Boolean = False)
        Dim woRpt As XtraReport = ObterRelatorio(pDataSource, pNomeRelatorio, pFiltro)
        MFAjustaImagemRel(woRpt)

        Select Case pFormato
            Case csFormatoExportacao.Csv
                woRpt.ExportToCsv(pArquivo)
            Case csFormatoExportacao.Html
                woRpt.ExportToHtml(pArquivo)
            Case csFormatoExportacao.Image
                woRpt.ExportToImage(pArquivo)
            Case csFormatoExportacao.Mht
                woRpt.ExportToMht(pArquivo)
            Case csFormatoExportacao.Pdf
                woRpt.ExportToPdf(pArquivo)
            Case csFormatoExportacao.Rtf
                woRpt.ExportToRtf(pArquivo)
            Case csFormatoExportacao.Text
                woRpt.ExportToText(pArquivo)
            Case csFormatoExportacao.Xls
                ''Dados exportados para Excel apresentam problemas de duplicação de linhas devido à maneira como a exportação foi implementada pela DevExpress
                ''Para contornar este problema, a DevExpress criou uma propriedade para contornar este problema, chamada "RawDataMode", onde os dados serão exportados em sua forma bruta, sem definições de estilos
                ''Para maiores detalhes, acesse o link abaixo:
                ''https://www.devexpress.com/Support/Center/Question/Details/AS12392/export-to-xlsx-add-an-option-to-export-only-actual-data-without-any-styling-applied-and

                woRpt.ExportOptions.Xls.RawDataMode = pRawDataMode
                woRpt.ExportToXls(pArquivo)
            Case csFormatoExportacao.Xlsx
                ''Dados exportados para Excel apresentam problemas de duplicação de linhas devido à maneira como a exportação foi implementada pela DevExpress
                ''Para contornar este problema, a DevExpress criou uma propriedade para contornar este problema, chamada "RawDataMode", onde os dados serão exportados em sua forma bruta, sem definições de estilos
                ''Para maiores detalhes, acesse o link abaixo:
                ''https://www.devexpress.com/Support/Center/Question/Details/AS12392/export-to-xlsx-add-an-option-to-export-only-actual-data-without-any-styling-applied-and

                woRpt.ExportOptions.Xlsx.RawDataMode = pRawDataMode
                woRpt.ExportToXlsx(pArquivo)
        End Select
    End Sub

    Public Function Exportar(ByVal pFiltro As String,
                             ByVal pNomeRelatorio As String,
                             ByVal pDataSource As DataTable,
                             ByVal pPasta As String,
                             Optional ByVal pFormato As csFormatoExportacao = csFormatoExportacao.Pdf,
                             Optional ByVal pNomeArquivo As String = "",
                             Optional ByVal pRawDataMode As Boolean = False) As String

        weEstadoRelatorio = RelatorioEstado.reImprimir
        Dim wsArquivo As String = MFCriarArquivo(pNomeRelatorio, pPasta, pNomeArquivo, pFormato)
        MFGerarRelatorio(pFiltro, pNomeRelatorio, pDataSource, wsArquivo, pFormato, pRawDataMode)

        If MFExisteArquivo(wsArquivo) Then
            Return wsArquivo
        Else
            Throw New Excecao.CEOException("Relatório foi exportado mas o arquivo '" & wsArquivo & "' não foi encontrado!", Excecao.ErroTipo.etProcessameto)
        End If
    End Function

    Public Function GerarArquivo(ByVal pFiltro As String,
                                 ByVal pNomeRelatorio As String,
                                 ByVal pDataSource As Data.DataTable,
                                 ByVal pPasta As String,
                                 Optional ByVal pFormato As csFormatoExportacao = csFormatoExportacao.Pdf,
                                 Optional ByVal pNomeArquivo As String = "",
                                 Optional ByVal pRawDataMode As Boolean = False) As Stream

        weEstadoRelatorio = RelatorioEstado.reImprimir
        Dim wsArquivo As String = MFCriarArquivo(pNomeRelatorio, pPasta, pNomeArquivo, pFormato)
        MFGerarRelatorio(pFiltro, pNomeRelatorio, pDataSource, wsArquivo, pFormato, pRawDataMode)

        If MFExisteArquivo(wsArquivo) Then
            Return File.OpenRead(wsArquivo)
        Else
            Throw New Excecao.CEOException("Arquivo '" & wsArquivo & "' não foi encontrado!", Excecao.ErroTipo.etProcessameto)
        End If
    End Function

    Private Function MFAjustaExtensao(ByVal pArquivo As String, ByVal pExtensao As String) As String

        If pArquivo.Length > 4 AndAlso pArquivo.ToLower.Substring(pArquivo.Length - 4, 4) = "." & pExtensao.ToLower Then
            Return pArquivo
        End If

        Return pArquivo & "." & pExtensao

    End Function

    Public Function ObterRelatorio(ByVal pDataSource As Object, ByVal pNomeRelatorio As String, ByVal pFiltro As String) As XtraReport
        woRelatorio = Nothing
        woRelatorio = New xrNovoRelatorio
        woRelatorio.LoadLayout(ArquivoLayoutXML(pNomeRelatorio))

        MFDefineParametros(pNomeRelatorio)

        ''Verificando se o relatorio possui grafico
        MFAtribuirDataSourceGrafico(pDataSource)
        woRelatorio.DataSource = Nothing
        woRelatorio.DataSource = pDataSource
        woRelatorio.FilterString = pFiltro

        MFMensagemLGPD()

        Return woRelatorio
    End Function
    ''' <summary>
    ''' Retorna o nome da impressora associada ao relatório
    ''' </summary>
    ''' <param name="pNomeRelatorio"></param>
    ''' <returns></returns>
    Public Function ImpressoraRelatorio(ByVal pNomeRelatorio) As String
        Dim rows As DataRow() = ConsultaRelatorio.Tables.Select("NomeRelatorio = '" & pNomeRelatorio & "'")
        If rows Is Nothing OrElse rows.Length = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException(String.Format("Relatório {0} não encontrado na base de dados.", pNomeRelatorio), Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If

        Return rows(0)("NomeImpressora") & ""
    End Function

    Public Function ObterLayout(ByVal pNomeLayout As String) As Data.DataRow
        Dim woRows As Data.DataRow() = ConsultaLayout.Tables.Select("NomeLayout = '" & pNomeLayout & "'")

        If woRows.Length > 0 Then
            Return woRows(0)
        Else
            Return Nothing
        End If
    End Function
    Public Sub NovoRelatorio(ByVal pgvGrid As DevExpress.XtraGrid.Views.Grid.GridView, ByVal pNomeRelatorio As String, Optional ByVal pFiltro As String = "", Optional ByVal pPaisagem As Boolean = False)
        weEstadoRelatorio = RelatorioEstado.reNovo

        woRelatorio = Nothing
        woRelatorio = New xrNovoRelatorio(pgvGrid.DataSource, pgvGrid, pPaisagem)
        MFDefineParametros(pNomeRelatorio)
        woRelatorio.DataSource = pgvGrid.DataSource
        woRelatorio.FilterString = pFiltro

        woRelatorio.ShowDesigner()
    End Sub
    Public Sub AlterarRelatorio(ByVal pNomeRelatorio As String, ByVal pFiltro As String, ByVal pDataSource As Data.DataTable)
        weEstadoRelatorio = RelatorioEstado.reAlterar
        If MFEmpty(pNomeRelatorio) Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Selecione o relatório a ser impresso.", Excecao.ErroTipo.etValidacaoTela)
        End If

        Dim woRelatorio As XtraReport = ObterRelatorio(pDataSource, pNomeRelatorio, pFiltro)

        woRelatorio.DisplayName = pNomeRelatorio

        woRelatorio.ShowDesigner()
    End Sub

    Private Function MFObterLayoutGrid(ByVal pGrid As DevExpress.XtraGrid.Views.Grid.GridView, ByVal pNomeLayout As String) As String

        Dim wsXml As String = ""

        Try
            pGrid.SaveLayoutToXml(ArquivoXML(pNomeLayout), DevExpress.Utils.OptionsLayoutBase.FullLayout)

            Using woLayout As TextReader = File.OpenText(ArquivoXML(pNomeLayout))
                wsXml = woLayout.ReadToEnd

                woLayout.Close()
                woLayout.Dispose()
            End Using

            MFExcluirArquivo(ArquivoXML(pNomeLayout))
        Catch ex As Exception
            'Dim wsErro As String = ex.Message.ToString
        End Try

        Return wsXml.ToString

    End Function
    Private Function MFObterFiltro(pPainel As DevExpress.XtraEditors.XtraScrollableControl, pNomeLayout As String) As String
        Dim wsResultado As String = ""

        For Each Control As Windows.Forms.Control In pPainel.Controls
            If Control.Tag IsNot Nothing AndAlso Control.Tag.ToString <> "" AndAlso (Not TypeOf Control Is DevExpress.XtraEditors.LabelControl AndAlso Not TypeOf Control Is Windows.Forms.Label) Then
                wsResultado &= IIf(wsResultado = "", "", vbCrLf) & Control.Tag.ToString & "|" & Me.PegarValorControle(Control)
            End If
        Next

        Return wsResultado
    End Function
    Private Function MFAbrirArquivoXML(ByVal psCaminho As String) As String

        Dim wsLayout As String = ""

        Try
            Using trRelatorio As TextReader = File.OpenText(psCaminho)
                While trRelatorio.Peek() <> -1
                    wsLayout &= trRelatorio.ReadLine & vbCrLf
                End While
                trRelatorio.Close()
            End Using

        Catch ex As Exception
            Return ""
        End Try

        Return wsLayout.ToString

    End Function

    Private Sub MFDefineParametros(ByVal pNomeRelatorio As String)
        If woRelatorio.Parameters("pCodNomeUsuario") Is Nothing Then
            If weEstadoRelatorio = RelatorioEstado.reVisualizar Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("O parâmetro pCodNomeUsuario não foi configurado no relatório.", Excecao.ErroTipo.etProcessameto)
            End If
        Else
            woRelatorio.Parameters("pCodNomeUsuario").Value = woERP.Configuracao.Usuario.Codigo & " - " & woERP.Configuracao.Usuario.Nome
        End If

        If woRelatorio.Parameters("pCodNomeEmpresa") Is Nothing Then
            If weEstadoRelatorio = RelatorioEstado.reVisualizar Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("O parâmetro pCodNomeEmpresa não foi configurado no relatório.", Excecao.ErroTipo.etProcessameto)
            End If
        Else
            woRelatorio.Parameters("pCodNomeEmpresa").Value = woERP.Configuracao.Empresa.Codigo & " - " & woERP.Configuracao.Empresa.NomeFantasia
        End If

        If woRelatorio.Parameters("pVersao") Is Nothing Then
            If weEstadoRelatorio = RelatorioEstado.reVisualizar Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("O parâmetro pVersao não foi configurado no relatório.", Excecao.ErroTipo.etProcessameto)
            End If
        Else
            woRelatorio.Parameters("pVersao").Value = woERP.SistemaVersao
        End If

        If woRelatorio.Parameters("pNomeConsulta") Is Nothing Then
            If weEstadoRelatorio = RelatorioEstado.reVisualizar Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("O parâmetro pNomeConsulta não foi configurado no relatório.", Excecao.ErroTipo.etProcessameto)
            End If
        Else
            woRelatorio.Parameters("pNomeConsulta").Value = NomeConsulta
        End If

        If woRelatorio.Parameters("pNomeRelatorio") Is Nothing Then
            If weEstadoRelatorio = RelatorioEstado.reVisualizar Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("O parâmetro pNomeRelatorio não foi configurado no relatório.", Excecao.ErroTipo.etProcessameto)
            End If
        Else
            woRelatorio.Parameters("pNomeRelatorio").Value = pNomeRelatorio
        End If

        ''Parametros não obrigatorios
        If Not woRelatorio.Parameters("pLogradouro") Is Nothing Then
            woRelatorio.Parameters("pLogradouro").Value = woERP.Configuracao.Empresa.Endereco.Logradouro
        End If
        If Not woRelatorio.Parameters("pNumeroEnd") Is Nothing Then
            woRelatorio.Parameters("pNumeroEnd").Value = woERP.Configuracao.Empresa.Endereco.NumeroEnd
        End If
        If Not woRelatorio.Parameters("pComplemento") Is Nothing Then
            woRelatorio.Parameters("pComplemento").Value = woERP.Configuracao.Empresa.Endereco.Complemento
        End If
        If Not woRelatorio.Parameters("pBairro") Is Nothing Then
            woRelatorio.Parameters("pBairro").Value = woERP.Configuracao.Empresa.Endereco.Bairro
        End If
        If Not woRelatorio.Parameters("pCidade") Is Nothing Then
            woRelatorio.Parameters("pCidade").Value = woERP.Configuracao.Empresa.Endereco.Cidade
        End If
        If Not woRelatorio.Parameters("pEstado") Is Nothing Then
            woRelatorio.Parameters("pEstado").Value = woERP.Configuracao.Empresa.Endereco.Estado
        End If
        If Not woRelatorio.Parameters("pCep") Is Nothing Then
            woRelatorio.Parameters("pCep").Value = woERP.Configuracao.Empresa.Endereco.Cep
        End If
        If Not woRelatorio.Parameters("pTelefone1") Is Nothing Then
            woRelatorio.Parameters("pTelefone1").Value = woERP.Configuracao.Empresa.Telefone1
        End If
        If Not woRelatorio.Parameters("pFax") Is Nothing Then
            woRelatorio.Parameters("pFax").Value = woERP.Configuracao.Empresa.Fax
        End If
        If Not woRelatorio.Parameters("pCNPJ") Is Nothing Then
            woRelatorio.Parameters("pCNPJ").Value = woERP.Configuracao.Empresa.CNPJ
        End If
        If Not woRelatorio.Parameters("pInscricaoEstadual") Is Nothing Then
            woRelatorio.Parameters("pInscricaoEstadual").Value = woERP.Configuracao.Empresa.InscricaoEstadual
        End If
        If Not woRelatorio.Parameters("pEmail") Is Nothing Then
            woRelatorio.Parameters("pEmail").Value = woERP.Configuracao.Empresa.Email.Empresa
        End If
        If Not woRelatorio.Parameters("pDataHoraEmissao") Is Nothing Then
            woRelatorio.Parameters("pDataHoraEmissao").Value = woERP.dbADO.DataHoraAtualSGBD
        End If
    End Sub
    ''' <summary>
    ''' Cria label com mensagem da LGPD de forma automática
    ''' </summary>
    Private Sub MFMensagemLGPD()
        Dim reportFooter As PageFooterBand = woRelatorio.Bands.GetBandByType(GetType(PageFooterBand))
        If reportFooter IsNot Nothing Then
            If reportFooter.FindControl("lbLGPT", True) Is Nothing Then
                If MFRelatorioComParametros Then
                    Dim label As New XRLabel()
                    label.Name = "lbLGPT"
                    label.Font = New Drawing.Font("Arial", 7, Drawing.FontStyle.Italic)
                    label.Text = "Este relatório contém dados pessoais protegidos pela Lei n.º 13.709/18, cuja captação se deu de modo expressamente consentido, portanto, o acesso de qualquer pessoa sem autorização a este documento configurará violação legal, sujeitando o autor do fato à responsabilização civil e penal."
                    label.Size = New Drawing.Size(woRelatorio.PageWidth - 80, 23)
                    label.Padding = New DevExpress.XtraPrinting.PaddingInfo(10, 0, 0, 0)
                    label.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
                    label.Location = New Drawing.Point(0, 20)

                    reportFooter.HeightF = 43
                    reportFooter.Controls.Add(label)
                End If
            End If
        End If
    End Sub
    ''' <summary>
    ''' Procura a existência dos parâmetros de cabeçalho do relatório padrão.
    ''' </summary>
    ''' <returns></returns>
    Private Function MFRelatorioComParametros() As Boolean
        Dim wiCount = 0
        Dim pageHeaderband As PageHeaderBand = woRelatorio.Bands.GetBandByType(GetType(PageHeaderBand))
        If pageHeaderband IsNot Nothing Then
            For Each woControle In pageHeaderband.Controls
                If TypeOf (woControle) Is XRLabel Then
                    If DirectCast(woControle, XRLabel).Visible AndAlso DirectCast(woControle, XRLabel).DataBindings.Count > 0 Then
                        For Each woBind In DirectCast(woControle, XRLabel).DataBindings
                            If woBind.ToString.StartsWith("[Parameters.") Then
                                wiCount += 1
                            End If
                        Next
                    End If
                End If
            Next
            Return wiCount >= 2
        Else
            Return False
        End If
    End Function

    ''' <summary>
    ''' Atribui o datasource do relatorio para os graficos existentes no relatorio
    ''' </summary>
    ''' <param name="pDataSource"></param>
    ''' <remarks></remarks>
    Private Sub MFAtribuirDataSourceGrafico(ByVal pDataSource As Object)
        For Each band As DevExpress.XtraReports.UI.Band In woRelatorio.Bands
            For Each control As DevExpress.XtraReports.UI.XRControl In band.Controls
                If control.GetType.FullName.ToUpper = "DEVEXPRESS.XTRAREPORTS.UI.XRCHART" Then
                    ''Ocorre erro nos graficos pois ele não encontra tabela.NomeDoCampo
                    ''Necessario remover o tabela. e deixar somente o NomeDoCampo
                    For Each serie As DevExpress.XtraCharts.Series In CType(control, DevExpress.XtraReports.UI.XRChart).Series
                        For i As Integer = 0 To serie.ValueDataMembers.Count - 1
                            serie.ValueDataMembers(i) = serie.ValueDataMembers(i).Substring(serie.ValueDataMembers(i).IndexOf(".") + 1, serie.ValueDataMembers(i).Length - serie.ValueDataMembers(i).IndexOf(".") - 1)
                        Next
                        serie.ArgumentDataMember = serie.ArgumentDataMember.Substring(serie.ArgumentDataMember.IndexOf(".") + 1, serie.ArgumentDataMember.Length - serie.ArgumentDataMember.IndexOf(".") - 1)
                    Next
                    ''Não é possivel deixar o DataMember preenchido pois ele não encontra no datasource
                    ''Necessario zerar o DataMember para funcionar corretamente
                    CType(control, DevExpress.XtraReports.UI.XRChart).DataMember = ""
                    CType(control, DevExpress.XtraReports.UI.XRChart).DataSource = pDataSource
                End If
            Next
        Next
    End Sub

    Private Sub MFAjustaImagemRel(ByVal pRpt As XtraReport)
        If DirectCast(pRpt, xrNovoRelatorio).ExisteLogo AndAlso Not ImagemLogo Is Nothing Then
            CType(pRpt, xrNovoRelatorio).imgLogo.Image = ImagemLogo
            CType(pRpt, xrNovoRelatorio).imgLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        End If
    End Sub

    Public Overloads Sub AbrirConsulta(pNomeConsulta As String)
        MyBase.AbrirConsulta(pNomeConsulta)
    End Sub

    Public Overloads Function ObterConsulta(pWhere As Object) As String
        Return MyBase.ObterConsulta(pWhere)
    End Function
End Class

Public Enum TipoControle
    Edit
    ComboBoxEdit
    ComboCheckBoxEdit
    CheckEdit
    TextListBox
End Enum

Public Enum TipoTotalizacao
    NaoTotalizar
    Somar
    Contar
End Enum

Public Class ParametroTipo
    Implements IDisposable

    Private woTipo As TipoControle

    Private wbExibirMensagemRetorno As Boolean

    <DisplayName("Campo Retorno Busca"), Description("Informa qual campo será retornado da tela de busca.")>
    Public Property CampoRetorno As String = ""
    <DisplayName("Campo Mostrar Busca"), Description("Informa qual campo será exibido no controle.")>
    Public Property CampoMostrar As String = ""
    <DisplayName("Título"), Description("Título do campo na grid.")>
    Public Property Titulo As String = ""
    <Browsable(False)>
    Public Property StringDeConexao As String = ""
    <DisplayName("Filtro SQL"), Description("Filtro SQL para abrir a tela de busca ao pressionar enter.")>
    Public Property FiltroSQL As String = ""
    <DisplayName("Nome do campo"), Description("Nome do campo no banco de dados.")>
    Public Property NomeCampo As String = ""
    <DisplayName("Tabela buscar"), Description("Tabela que será buscada ao pressionar enter.")>
    Public Property Tabela As String = ""
    <DisplayName("Tabela Filtrar"), Description("Tabela que será feito a busca da consulta.")>
    Public Property TabelaFiltrar As String = ""
    <DisplayName("Valor"), Description("Valor a ser exibido no controle.")>
    Public Property Valor As String = ""
    <DisplayName("Localização"), Description("Localização do controle na tela.")>
    Public Property Localizacao As System.Drawing.Point
    <Description("Tamanho do controle na tela.")>
    Public Property Tamanho As System.Drawing.Size = New System.Drawing.Size(100, 23)
    <DisplayName("Tipo do controle"), Description("Tipo do controle.")>
    Public Property Tipo As TipoControle
        Get
            Return woTipo
        End Get
        Set(value As TipoControle)
            woTipo = value

            If woTipo <> TipoControle.Edit AndAlso woTipo <> TipoControle.TextListBox Then
                wbExibirMensagemRetorno = False
            End If
        End Set
    End Property
    <DisplayName("Tipo do campo"), Description("Tipo do campo.")>
    Public Property TipoCampo As CEOSoftware.ADO.SQL.TipoCampo
    <Description("Operador de busca da consulta.")>
    Public Property Operador As CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador
    <DisplayName("Obrigatório"), Description("Informar se é obrigatório para o filtro da consulta.")>
    Public Property Obrigatorio As Boolean = False
    <Browsable(False)>
    Public Property Controle As Object
    Public Property Propriedades As Object
    <DisplayName("Não compõe filtro"), Description("Informar se este campo será utilizado com filtro da busca.")>
    Public Property NaoCompoeFiltro As Boolean
    <Browsable(False)>
    Public Property Nome As String
    <Description("Itens a serem exibido em uma combobox.")>
    Public Property Itens As String()
    <Description("Valores a serem retornados da combobox.")>
    Public Property Valores As String()
    <DisplayName("Visível na grid"), Description("Informa se o campo será visível na grid.")>
    Public Property VisivelNaGrid As Boolean = True
    <DisplayName("Visível no filtro"), Description("Informa se o campo será visível no filtro da consulta.")>
    Public Property VisivelNoFiltro As Boolean = False
    <DisplayName("Qtd. decimais"), Description("Casas decimais do campo.")>
    Public Property QtdDecimais As Integer = 3
    <DisplayName("Tamanho do campo"), Description("Tamanho que o campo deverá ter para o filtro da consulta.")>
    Public Property TamanhoCampo As Integer = 0
    <DisplayName("Exibir como Preview"), Description("Exibe como preview.")>
    Public Property PreviewSN As Boolean = False
    <DisplayName("TAB Ordem"), Description("Ordem do controle para seleção via tecla TAB")>
    Public Property TabIndex As Integer = 0
    <DisplayName("Variável de Ambiente"), Description("Variáveis disponíveis em tempo de execução")>
    Public Property VariavelAmbiente As New List(Of CEOSoftware.ERP.Imprime.MontaConsulta.VariavelAmbiente)
    <DisplayName("Incluir filtro na grid"), Description("Define se o filtro do componente será utilizado no filtro da grid de consultas.")>
    Public Property IncluirFiltroGrid As Boolean = False
    <DisplayName("Totalizar no grupo"), Description("Define que o campo deve ser totalizado ao grupar.")>
    Public Property TotalizarNoGrupo As TipoTotalizacao
    <DisplayName("Exibir mensagem de retorno"), Description("Exibe mensagem de erro caso o registro não seja encontrado.")>
    Public Property ExibirMensagemRetorno As Boolean
        Get
            Return wbExibirMensagemRetorno
        End Get
        Set(value As Boolean)
            If (Tipo = TipoControle.Edit OrElse Tipo = TipoControle.TextListBox) Then
                wbExibirMensagemRetorno = value
            Else
                wbExibirMensagemRetorno = False
            End If
        End Set
    End Property

    Public Sub New()
        CampoRetorno = ""
        CampoMostrar = ""
        Titulo = ""
        StringDeConexao = ""
        FiltroSQL = ""
        NomeCampo = ""
        Tabela = ""
        Valor = ""
    End Sub
    Public Function ToXml()
        Dim wsConnectionStrin As String = StringDeConexao
        StringDeConexao = ""
        Dim woXml As New CSXMLWrite

        woXml.Separator = "|"
        woXml.WriteStartElement("Name")
        woXml.WriteAttributeString("id", Nome)

        If Controle Is Nothing Then
            Controle = ""
        Else
            Controle = Controle.ToString
        End If

        woXml.WriteElementStringArray("CampoRetorno" & woXml.Separator & CampoRetorno,
                                      "CampoMostrar" & woXml.Separator & CampoMostrar,
                                      "Caption" & woXml.Separator & Titulo,
                                      "ConnectionString" & woXml.Separator & StringDeConexao,
                                      "FiltroSQL" & woXml.Separator & FiltroSQL,
                                      "NomeCampo" & woXml.Separator & NomeCampo,
                                      "Tabela" & woXml.Separator & Tabela,
                                      "TabelaFiltrar" & woXml.Separator & TabelaFiltrar,
                                      "Valor" & woXml.Separator & Valor,
                                      "Tipo" & woXml.Separator & Tipo,
                                      "TipoCampo" & woXml.Separator & TipoCampo,
                                      "Operador" & woXml.Separator & Operador,
                                      "Controle" & woXml.Separator & Controle,
                                      "Propriedades" & woXml.Separator & Propriedades,
                                      "NaoCompoeWhere" & woXml.Separator & NaoCompoeFiltro,
                                      "VisivelNaGrid" & woXml.Separator & VisivelNaGrid,
                                      "Obrigatorio" & woXml.Separator & Obrigatorio,
                                      "VisivelNoFiltro" & woXml.Separator & VisivelNoFiltro,
                                      "QtdDecimais" & woXml.Separator & QtdDecimais,
                                      "TamanhoCampo" & woXml.Separator & TamanhoCampo.ToString,
                                      "PreviewSN" & woXml.Separator & PreviewSN.ToString,
                                      "TabIndex" & woXml.Separator & TabIndex.ToString,
                                      "ExibirMensagemRetorno" & woXml.Separator & ExibirMensagemRetorno.ToString,
                                      "TotalizarNoGrupo" & woXml.Separator & TotalizarNoGrupo)
        woXml.WriteStartElement("Location")
        woXml.WriteElementStringArray("X" & woXml.Separator & Localizacao.X.ToString, "Y" & woXml.Separator & Localizacao.Y.ToString)
        woXml.WriteEndElement()

        woXml.WriteStartElement("Size")
        woXml.WriteElementStringArray("Height" & woXml.Separator & Tamanho.Height.ToString, "Width" & woXml.Separator & Tamanho.Width.ToString)
        woXml.WriteEndElement()

        woXml.WriteStartElement("VariavelAmbiente")
        For i As Short = 0 To VariavelAmbiente.Count - 1
            woXml.WriteStartElement("Ambiente")
            woXml.WriteAttributeString("id", i + 1)
            woXml.WriteElementStringArray("Variavel" & woXml.Separator & CInt(VariavelAmbiente(i).Variavel), "Tipo" & woXml.Separator & CInt(VariavelAmbiente(i).Tipo), "NomeCampo" & woXml.Separator & VariavelAmbiente(i).NomeCampo)
            woXml.WriteEndElement()
        Next
        woXml.WriteEndElement()

        woXml.WriteStartElement("Items")
        If Not Itens Is Nothing Then
            For Each Item As String In Itens
                woXml.WriteElementString("Item", Item)
            Next
        End If
        woXml.WriteEndElement()

        woXml.WriteStartElement("Values")
        If Not Valores Is Nothing Then
            For Each Value As String In Valores
                woXml.WriteElementString("Value", Value)
            Next
        End If
        woXml.WriteEndElement()

        woXml.WriteEndElement()

        StringDeConexao = wsConnectionStrin
        wsConnectionStrin = ""

        Return woXml.XMLText
    End Function
    Public Shared Function XmlParaParametros(ByVal pXml As String) As List(Of ParametroTipo)
        Dim waParametros As New List(Of ParametroTipo)
        If pXml.Trim <> "" Then
            Dim woXml As New Xml.XmlDocument
            woXml.LoadXml(pXml)

            If woXml.HasChildNodes Then
                Dim woNodes As Xml.XmlNodeList = woXml.GetElementsByTagName("Name")
                For i As Integer = 0 To woNodes.Count - 1
                    If woNodes(i).HasChildNodes Then
                        Dim woParametro As New ParametroTipo
                        For j As Integer = 0 To woNodes(i).ChildNodes.Count - 1
                            Select Case woNodes(i).ChildNodes(j).Name
                                Case "CampoRetorno"
                                    woParametro.CampoRetorno = woNodes(i).ChildNodes(j).InnerText
                                Case "CampoMostrar"
                                    woParametro.CampoMostrar = woNodes(i).ChildNodes(j).InnerText
                                Case "Caption"
                                    woParametro.Titulo = woNodes(i).ChildNodes(j).InnerText
                                Case "ConnectionString"
                                    woParametro.StringDeConexao = woNodes(i).ChildNodes(j).InnerText
                                Case "FiltroSQL"
                                    woParametro.FiltroSQL = DecodeString(woNodes(i).ChildNodes(j).InnerText)
                                Case "NomeCampo"
                                    woParametro.NomeCampo = woNodes(i).ChildNodes(j).InnerText
                                Case "Tabela"
                                    woParametro.Tabela = woNodes(i).ChildNodes(j).InnerText
                                Case "TabelaFiltrar"
                                    woParametro.TabelaFiltrar = woNodes(i).ChildNodes(j).InnerText
                                Case "Valor"
                                    woParametro.Valor = woNodes(i).ChildNodes(j).InnerText
                                Case "Tipo"
                                    woParametro.Tipo = woNodes(i).ChildNodes(j).InnerText
                                Case "TipoCampo"
                                    woParametro.TipoCampo = woNodes(i).ChildNodes(j).InnerText
                                Case "Operador"
                                    woParametro.Operador = woNodes(i).ChildNodes(j).InnerText
                                Case "Controle"
                                    woParametro.Controle = IIf(woNodes(i).ChildNodes(j).InnerText.Trim = "", Nothing, woNodes(i).ChildNodes(j).InnerText)
                                Case "Propriedades"
                                    woParametro.Propriedades = woNodes(i).ChildNodes(j).InnerText
                                Case "NaoCompoeWhere"
                                    woParametro.NaoCompoeFiltro = woNodes(i).ChildNodes(j).InnerText
                                    If Not woParametro.NaoCompoeFiltro Then
                                        woParametro.StringDeConexao = woERP.dbADO.ConnectionString
                                    End If
                                Case "TamanhoCampo"
                                    woParametro.TamanhoCampo = CInt(woNodes(i).ChildNodes(j).InnerText)
                                Case "Location"
                                    If woNodes(i).ChildNodes(j).HasChildNodes Then
                                        Dim wiX As Integer = woNodes(i).ChildNodes(j).ChildNodes(0).InnerText
                                        Dim wiY As Integer = woNodes(i).ChildNodes(j).ChildNodes(1).InnerText
                                        woParametro.Localizacao = New System.Drawing.Point(wiX, wiY)
                                    End If
                                Case "Size"
                                    If woNodes(i).ChildNodes(j).HasChildNodes Then
                                        Dim wiHeight As Integer = woNodes(i).ChildNodes(j).ChildNodes(0).InnerText
                                        Dim wiWidht As Integer = woNodes(i).ChildNodes(j).ChildNodes(1).InnerText
                                        woParametro.Tamanho = New System.Drawing.Size(wiWidht, wiHeight)
                                    End If
                                Case "VariavelAmbiente"
                                    woParametro.VariavelAmbiente = New List(Of CEOSoftware.ERP.Imprime.MontaConsulta.VariavelAmbiente)
                                    If woNodes(i).ChildNodes(j).HasChildNodes Then
                                        For k As Integer = 0 To woNodes(i).ChildNodes(j).ChildNodes.Count - 1
                                            Dim Variavel As CEOSoftware.ERP.Imprime.MontaConsulta.csVariavelAmbiente = MFVal(woNodes(i).ChildNodes(j).ChildNodes(k).ChildNodes(0).InnerText)
                                            Dim Tipo As CEOSoftware.ERP.Imprime.MontaConsulta.csTipoVariavelAbiente = MFVal(woNodes(i).ChildNodes(j).ChildNodes(k).ChildNodes(1).InnerText)
                                            Dim NomeCampo As String = woNodes(i).ChildNodes(j).ChildNodes(k).ChildNodes(2).InnerText
                                            woParametro.VariavelAmbiente.Add(New CEOSoftware.ERP.Imprime.MontaConsulta.VariavelAmbiente(Variavel, Tipo, NomeCampo))
                                        Next
                                    End If
                                Case "Items"
                                    woParametro.Itens = New String() {}
                                    If woNodes(i).ChildNodes(j).HasChildNodes Then
                                        For k As Integer = 0 To woNodes(i).ChildNodes(j).ChildNodes.Count - 1
                                            ReDim Preserve woParametro.Itens(woParametro.Itens.GetUpperBound(0) + 1)
                                            woParametro.Itens(woParametro.Itens.GetUpperBound(0)) = woNodes(i).ChildNodes(j).ChildNodes(k).InnerText
                                        Next
                                    End If
                                Case "Values"
                                    woParametro.Valores = New String() {}
                                    If woNodes(i).ChildNodes(j).HasChildNodes Then
                                        For k As Integer = 0 To woNodes(i).ChildNodes(j).ChildNodes.Count - 1
                                            ReDim Preserve woParametro.Valores(woParametro.Valores.GetUpperBound(0) + 1)
                                            woParametro.Valores(woParametro.Valores.GetUpperBound(0)) = woNodes(i).ChildNodes(j).ChildNodes(k).InnerText
                                        Next
                                    End If
                                Case "VisivelNaGrid"
                                    woParametro.VisivelNaGrid = woNodes(i).ChildNodes(j).InnerText
                                Case "Obrigatorio"
                                    woParametro.Obrigatorio = woNodes(i).ChildNodes(j).InnerText
                                Case "VisivelNoFiltro"
                                    woParametro.VisivelNoFiltro = woNodes(i).ChildNodes(j).InnerText
                                Case "QtdDecimais"
                                    woParametro.QtdDecimais = woNodes(i).ChildNodes(j).InnerText
                                Case "PreviewSN"
                                    woParametro.PreviewSN = woNodes(i).ChildNodes(j).InnerText
                                Case "TabIndex"
                                    woParametro.TabIndex = woNodes(i).ChildNodes(j).InnerText
                                Case "ExibirMensagemRetorno"
                                    woParametro.ExibirMensagemRetorno = woNodes(i).ChildNodes(j).InnerText
                                Case "TotalizarNoGrupo"
                                    woParametro.TotalizarNoGrupo = CInt(woNodes(i).ChildNodes(j).InnerText)
                            End Select
                        Next
                        woParametro.Nome = woNodes(i).Attributes.GetNamedItem("id").Value
                        waParametros.Add(woParametro)
                    End If
                Next
            End If
        End If

        Return waParametros
    End Function
    Public Shared Function SalvarParametroXML(paParametros As List(Of ParametroTipo)) As String
        Dim woXml As New CSXMLWrite

        woXml.WriteStartDocument()
        woXml.WriteStartElement("Parametros")

        For Each woParametro As ParametroTipo In paParametros
            If TypeOf woParametro.Controle Is Windows.Forms.Control Then
                woParametro.Localizacao = woParametro.Controle.Location
                woParametro.Tamanho = woParametro.Controle.Size
            End If
            woXml.WriteString(woParametro.ToXml)
        Next

        woXml.WriteEndElement()
        woXml.WriteEndDocument()

        If paParametros IsNot Nothing AndAlso paParametros.Count > 0 Then
            Return woXml.XMLText.Replace("&lt;", "<").Replace("&gt;", ">")
        Else
            Return ""
        End If
    End Function

#Region "IDisposable Support"
    Private disposedValue As Boolean ' To detect redundant calls

    ' IDisposable
    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: dispose managed state (managed objects).
                StringDeConexao = Nothing
                Valor = Nothing
                Localizacao = Nothing
                Tamanho = Nothing
                If Controle IsNot Nothing AndAlso Controle.GetType.FullName <> GetType(String).FullName Then
                    Controle.Dispose()
                Else
                    Controle = Nothing
                End If

                Propriedades = Nothing
                Valores = Nothing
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
        ' Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

End Class