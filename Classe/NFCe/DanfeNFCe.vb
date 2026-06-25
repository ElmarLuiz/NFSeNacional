Imports CEOSoftware.Util
Imports CEOSoftware.ERP.NFe.Util
Imports CEOSoftware.ERP.Cadastros.Dados

Imports System.Data

Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraPrinting
Imports System.Drawing
Imports Gma.QrCodeNet.Encoding

Public Class DanfeNFCe
    Implements IDisposable

    Public Property Numero As String = ""
    Public Property CodEmpresa As Integer
    Public Property TipoNotaFiscal As DanfeNFe.TipoNota = DanfeNFe.TipoNota.Indefinido
    Public Property GerarPDF As Boolean = False
    Public Property ModeloDanfe As Integer = 0

    Private Property UsuarioSMTP As String = String.Empty
    Private Property RazaoSocialPrestador As String = String.Empty
    Private Property EstadoPrestador As String = String.Empty
    Private Property NomeDiretorioArquivos As String = String.Empty

    Public RelatorioFinal As New XtraReport

    Const wiMargensImpPadrao As Short = 25

    Dim woQRCode As NFe.Util.QRcode
    Dim wbDanfeNFCeImpPadraoSN As Boolean

#Region "Eventos"
    Event AntesPreview(ByRef AbortPreview As Boolean)
    Public Event Descricao(ByVal pDescricao As String)
#End Region
    Public Function ImprimirDANFE(ByVal pNumero As String, ByVal pCodEmpresa As Integer, ByVal pExportarPDF As Boolean, ByVal pPreVisualizar As Boolean, piTipoNota As CEOSoftware.ERP.NFe.EFD.TipoNota, ByVal pbEnviarEmailSN As Boolean, Optional ByVal pNomeImpressora As String = "", Optional ByVal pModeloEcologico As Boolean = False, Optional pImprimir As Boolean = True) As Boolean
        Dim wbOK As Boolean

        Dim woDS As New DataSet

        Dim woTbDANFE As DataTable
        Dim woTbDANFEFormasPagamento As DataTable

        RaiseEvent Descricao("Aguarde - imprimindo.")

        UtilNFe.ValidarCampo(pNumero, "Número da nota fiscal")
        UtilNFe.ValidarCampo(pCodEmpresa, "Código da empresa")

        Numero = pNumero
        CodEmpresa = pCodEmpresa
        TipoNotaFiscal = piTipoNota

        wbOK = True
        If pModeloEcologico Then
            pbEnviarEmailSN = True
        End If

        If Not pExportarPDF Then
            pExportarPDF = pbEnviarEmailSN
        End If

        Me.RazaoSocialPrestador = woERP.Configuracao.Empresa.RazaoSocial
        Me.UsuarioSMTP = woERP.Configuracao.UsuarioFTP
        Me.EstadoPrestador = woERP.Configuracao.Empresa.Endereco.Estado

        RelatorioFinal.CreateDocument()
        RelatorioFinal.PrintingSystem.ContinuousPageNumbering = True

        wbDanfeNFCeImpPadraoSN = (woERP.dbADO.ValorCampoNumerico("SELECT Conteudo FROM ConfiguracaoVariavel WITH (NOLOCK) WHERE NomeVariavel = 'DanfeNFCeImpPadrao_' + HOST_NAME()") > 0)

        NFe.DadosNFe.CarregaConfiguracao(pCodEmpresa, VerNumeroSerie(pNumero, csTipoRetorno.Serie, "", True))

        woTbDANFE = New DataTable
        woTbDANFEFormasPagamento = New DataTable

        woDS = New DataSet

        MFLerNFCe(woDS, pNumero, pCodEmpresa, woTbDANFE, woTbDANFEFormasPagamento)
        NFe.DadosNFe.ConfereValoresTabelas(woDS, pCodEmpresa)
        If woDS IsNot Nothing AndAlso woDS.Tables.Count > 0 AndAlso woDS.Tables(0).Rows.Count > 0 Then
            UtilNFe.DataEmissao = woDS.Tables(0).Rows(0)("DataEmissao")
        End If
        Me.NomeDiretorioArquivos = System.IO.Path.Combine(CEOSoftware.ERP.NFe.NFe.Configuracao.DiretorioArquivosXML, UtilNFe.DiretorioEspecifico())

        Select Case Me.EstadoPrestador
            Case "RJ", "AC", "BA", "MG"
                wbOK = MFMontarDANFENota(RelatorioFinal, pbEnviarEmailSN, woTbDANFE, woTbDANFEFormasPagamento, pExportarPDF, pPreVisualizar, pNomeImpressora, pModeloEcologico, pImprimir)
            Case Else
                Throw New CEOSoftware.ERP.Excecao.CEOException("Não implementado DANFE para o estado " & Me.EstadoPrestador & ".", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End Select

        If Not wbOK Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Erro ao imprimir o DANFE.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If

        woDS.Dispose()

        fProcessandoDev.CloseForm()

        Return wbOK
    End Function
    Public Function ModeloDANFENFCe(ByVal pModelo As Integer, ByRef poDataSource As DataSet, ByVal psNomeTabelaDANFE As String, ByVal psNomeTabelaFormasPagamento As String) As XtraReport
        If pModelo = 0 Then
            Return New xrNFCeDANFE(poDataSource, psNomeTabelaDANFE, psNomeTabelaFormasPagamento)
        ElseIf pModelo = 1 Then
            Return New xrNFCeDANFE2(poDataSource, psNomeTabelaDANFE, psNomeTabelaFormasPagamento)
        Else
            Return New xrNFCeDANFE3(poDataSource, psNomeTabelaDANFE, psNomeTabelaFormasPagamento)
        End If
    End Function
    Private Function MFLerNFCe(ByRef poDS As DataSet, pNumero As String, pCodEmpresa As Integer, ByRef poTbDANFE As DataTable, ByRef poTbDANFEFormasPagamento As DataTable) As Boolean

        If Me.NomeDiretorioArquivos.Trim = String.Empty Then
            Me.NomeDiretorioArquivos = System.IO.Path.Combine(CEOSoftware.ERP.NFe.NFe.Configuracao.DiretorioArquivosXML, UtilNFe.DiretorioEspecifico())
        End If

        poTbDANFE = MFDataTableDANFE(pNumero, pCodEmpresa)
        If poTbDANFE Is Nothing Then Return False

        If poTbDANFE IsNot Nothing AndAlso poTbDANFE.Rows.Count > 0 Then
            poTbDANFEFormasPagamento = NFe.DadosNFe.TabelaFormasPagamento(pNumero, pCodEmpresa, poTbDANFE.Rows(0)("CodCondicao"), poTbDANFE.Rows(0)("NomeCondicao"), poTbDANFE.Rows(0)("ValorNota"), False)
        End If

        If poTbDANFE.Rows(0)("Situacao") = "C" Then
            poTbDANFEFormasPagamento.Rows.Clear()
        End If

        poDS.Tables.Add(poTbDANFE.Copy)
        poDS.Tables.Add(poTbDANFEFormasPagamento.Copy)

        Return True
    End Function
    Private Function MFDataTableDANFE(ByVal pNumero As String, ByVal pCodEmpresa As Integer) As DataTable
        Dim woTbAux As DataTable

        Dim woRow As DataRow

        Dim wsURLConsulta As String
        Dim wsChaveAcessoFormatada As String, wsVersaoXML As String
        Dim wsInscricaoEstadual As String, wsCaptionIDCliente As String
        Dim wsIDCliente As String, wsInscricaoMunicipal As String

        Dim woidDestinatarioTipo As UtilNFe.tpTipoIDDestinatario

        Dim wiTipoAmbiente As NFe.EFD.tpTipoAmbiente

        Dim wsProtocoloOffLine As String = NFe.DadosNFe.ContingenciaOfflineProtocoloAutorizacao


        If Cadastros.Dados.ConfiguracaoVariavel.LerConfiguracao("ImprimirProdutosNfceCanceladaSN", "0") = 1 AndAlso woERP.dbADO.ValorCampoString($"Select Situacao From CnsNotasaida WITH (NOLOCK) where numero='{Numero}' and CodEmpresa={pCodEmpresa}") = "C" Then
            woTbAux = NFe.DadosNFe.TabelaDANFEcancelado(pNumero, pCodEmpresa)
        Else
            woTbAux = NFe.DadosNFe.TabelaDANFE(pNumero, pCodEmpresa)
        End If

        If woTbAux.Rows.Count = 0 Then Return Nothing
        woRow = woTbAux.Rows(0)

        wsURLConsulta = NFe.Util.QRcode.URLQRCode2(woRow("EstadoEmpresa"), woRow("TipoAmbiente"), True)

        If MFEmpty(wsURLConsulta.Trim) Then
            fProcessandoDev.CloseForm()
            Throw New CEOSoftware.ERP.Excecao.CEOException("URL da consulta da chave de acesso não foi definida para o estado " & woRow("EstadoEmpresa") & ".", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End If

        woTbAux.Columns.Add("NumeroSemSerie", Type.GetType("System.String"))
        woTbAux.Columns.Add("ChaveAcessoFormatada", Type.GetType("System.String"))
        woTbAux.Columns.Add("TipoAmbienteDescricao", Type.GetType("System.String"))
        woTbAux.Columns.Add("VersaoXML", Type.GetType("System.String"))
        woTbAux.Columns.Add("CaptionInscricaoEstadualEmpresa", Type.GetType("System.String"))
        woTbAux.Columns.Add("CaptionInscricaoMunicipalEmpresa", Type.GetType("System.String"))
        woTbAux.Columns.Add("FormaEnvioDescricao", Type.GetType("System.String"))
        woTbAux.Columns.Add("ClienteNaoIdentificadoSN", Type.GetType("System.Boolean"))
        woTbAux.Columns.Add("URLConsulta", Type.GetType("System.String"))
        woTbAux.Columns.Add("CaptionCPF", Type.GetType("System.String"))
        woTbAux.Columns.Add("URLQRCode", Type.GetType("System.String"))

        wsChaveAcessoFormatada = Util.InserirSubstring(woRow("NFeChaveAcesso"), 4, 10, 54, " ").Trim
        wsVersaoXML = NFe.XML.VersaoAutorizacao
        wsInscricaoEstadual = IIf(MFEmpty(woRow("InscEstadualEmpresa").Trim), "", "Inscrição Estadual: " & woRow("InscEstadualEmpresa").Trim)
        wsInscricaoMunicipal = IIf(MFEmpty(woRow("InscMunicipalEmpresa").Trim), "", "Inscrição Municipal: " & woRow("InscMunicipalEmpresa").Trim)
        wsIDCliente = UtilNFe.ObtemIDDestinatario("65", woRow("CGC_CPFCliente").ToString.Trim, woRow("IDEstrangeiro").ToString.Trim, woRow("EstadoCliente").trim, woidDestinatarioTipo).Trim

        Select Case woidDestinatarioTipo
            Case UtilNFe.tpTipoIDDestinatario.IDEstrangeiro
                wsCaptionIDCliente = "ID Estrangeiro:"
            Case UtilNFe.tpTipoIDDestinatario.CNPJ
                wsCaptionIDCliente = "CNPJ:"
            Case Else
                wsCaptionIDCliente = "CPF:"
                woRow("Inscricao_RGCliente") = woRow("Identidade_RG")
        End Select

        wsCaptionIDCliente += " " & IIf(MFEmpty(wsIDCliente.Trim), "não definido no cadastro", wsIDCliente)

        woQRCode = New NFe.Util.QRcode
        woQRCode.GerarURL2(IIf(woRow("FormaEnvio").ToString = "8", True, False),
                               woRow("EstadoEmpresa").ToString,
                               woRow("NFeChaveAcesso").ToString,
                               woRow("TipoAmbiente"),
                               woRow("IdCSC").ToString,
                               woRow("CodigoCSC").ToString,
                               woRow("DigestValue").ToString,
                               UtilNFe.StringDateToDateTimeOffset(CDate(woRow("DataHoraEmissao")) & woRow("FusoHorario").ToString).ToString(UtilNFe.CNT_FORMATO_DATA_PADRAO),
                           woRow("ValorNota"))

        wiTipoAmbiente = MFVal(woRow("TipoAmbiente"))
        For Each woRow In woTbAux.Rows
            woRow.BeginEdit()
            woRow("InfComplementares") = woRow("InfComplementares").ToString.Replace("Tributos aproximados:", "Tributos totais incidentes (Lei Federal 12.741/2012):")

            If Not MFEmpty(woRow("ObservacaoNF").ToString) Then
                woRow("InformacoesComplementaresNFCe") = woRow("ObservacaoNF").ToString
            End If

            If Not MFEmpty(woRow("NumOrcamentoAgrupado").ToString) Then
                If woRow("NumOrcamentoAgrupado").ToString.Contains(",") Then
                    woRow("InformacoesComplementaresNFCe") &= If(MFEmpty(woRow("InformacoesComplementaresNFCe")), "DAVs agrupados: " & woRow("NumOrcamentoAgrupado").ToString, vbCrLf & "DAVs agrupados: " & woRow("NumOrcamentoAgrupado").ToString)
                Else
                    woRow("InformacoesComplementaresNFCe") &= If(MFEmpty(woRow("InformacoesComplementaresNFCe")), "DAV: " & woRow("NumOrcamentoAgrupado").ToString, vbCrLf & "DAV: " & woRow("NumOrcamentoAgrupado").ToString)
                End If
            End If

            If Cadastros.Dados.ConfiguracaoVariavel.LerConfiguracao("MostrarCashBackDanfeNFCe", "0") = 1 AndAlso MFVal(woRow("ValorCashBack") & "") > 0 Then
                If MFEmpty(woRow("InformacoesComplementaresNFCe").ToString) Then
                    woRow("InformacoesComplementaresNFCe") &= $"Cashback utilizado: R$ {MFFormatarMoeda(woRow("ValorCashBack"))}"
                Else
                    woRow("InformacoesComplementaresNFCe") &= $"{vbCrLf}Cashback utilizado: R$ {MFFormatarMoeda(woRow("ValorCashBack"))}"
                End If
            End If

            If MFVal(woRow("NumComanda") & "") > 0 Then
                If MFEmpty(woRow("InformacoesComplementaresNFCe")) Then
                    woRow("InformacoesComplementaresNFCe") &= "Caixa: " & woRow("NumeroCaixaNFCe").ToString & " - " & If(Not MFEmpty(woRow("DataHoraConferencia").ToString), "CONFERÊNCIA DE MESA", "SEM EMISSÃO DE CONFERÊNCIA DE CONTA")
                Else
                    woRow("InformacoesComplementaresNFCe") &= vbCrLf & "Caixa: " & woRow("NumeroCaixaNFCe").ToString & " - " & If(Not MFEmpty(woRow("DataHoraConferencia").ToString), "CONFERÊNCIA DE MESA", "SEM EMISSÃO DE CONFERÊNCIA DE CONTA")
                End If

                woRow("InformacoesComplementaresNFCe") &= IIf(MFEmpty(woRow("InformacoesComplementaresNFCe")), "Conta: " & woRow("NumComanda").ToString, vbCrLf & "Conta: " & woRow("NumComanda").ToString)
                woRow("InformacoesComplementaresNFCe") &= IIf(MFEmpty(woRow("InformacoesComplementaresNFCe")), "Mesa: " & woRow("CodMesa").ToString, vbCrLf & "Mesa: " & woRow("CodMesa").ToString)
            End If

            If woRow("ECFCondicaoPagamento") Then
                Dim wsPagamento As String = ""
                wsPagamento = "Cond. Pagto: " & woRow("NOMECONDICAO").ToString
                woRow("InfComplementares") &= vbCrLf & wsPagamento
            End If

            Dim wsVendedor As String = ""

            If woRow("ECFCodVendedorSN") Then
                If Not MFEmpty(woRow("CODVENDEDOR")) Then
                    wsVendedor = "Vendedor: " & woRow("CODVENDEDOR").ToString
                End If
            End If

            If woRow("ECFVendedorSN") Then
                If Not MFEmpty(woRow("NOMEVENDEDOR")) Then
                    wsVendedor &= If(MFEmpty(wsVendedor), "Vendedor: ", " - ") & woRow("NOMEVENDEDOR").ToString
                End If
            End If
            If Not MFEmpty(wsVendedor) Then
                woRow("InfComplementares") &= vbCrLf & wsVendedor
            End If

            If Not MFEmpty(woRow("ECFMsgPadrao") & "") Then
                woRow("InfComplementares") &= vbCrLf & woRow("ECFMsgPadrao")
            End If

            woRow("NumeroSemSerie") = MFStrZero(VerNumeroSerie(woRow("Numero"), csTipoRetorno.Numero, "", True), 9)
            woRow("ChaveAcessoFormatada") = wsChaveAcessoFormatada
            woRow("TipoAmbienteDescricao") = wiTipoAmbiente.ToString
            woRow("VersaoXML") = wsVersaoXML
            woRow("CaptionInscricaoEstadualEmpresa") = wsInscricaoEstadual
            woRow("CaptionInscricaoMunicipalEmpresa") = wsInscricaoMunicipal

            If MFEmpty(woRow("NFeProtocolo")) AndAlso woRow("TipoAmbiente") = 2 Then
                woRow("FormaEnvioDescricao") = String.Format("SEM VALOR FISCAL{0}Pendente  de  transmissão", vbCrLf)
            ElseIf MFEmpty(woRow("NFeProtocolo")) AndAlso woRow("TipoAmbiente") = 1 Then
                woRow("FormaEnvioDescricao") = String.Format("Pendente  de  transmissão")
            ElseIf woRow("NFeProtocolo") = wsProtocoloOffLine Then
                woRow("FormaEnvioDescricao") = String.Format("EMITIDA EM CONTINGÊNCIA{0}Pendente  de  autorização", vbCrLf)
            Else
                woRow("FormaEnvioDescricao") = "EMISSÃO NORMAL"
            End If

            Select Case woRow("FormaEnvio")
                Case NFe.EFD.tpTipoEmissao.ContingenciaOffline, NFe.EFD.tpTipoEmissao.ContingenciaFSDA
                    ''Se o documento possui o protocolo de autorização fictício usado para contingência offline, significa que ainda não está transmitido.
                    If woRow("NfeProtocolo") = wsProtocoloOffLine Then
                        woRow("NfeProtocolo") = ""
                    End If
            End Select

            woRow("ClienteNaoIdentificadoSN") = MFEmpty(wsIDCliente.Trim)
            woRow("URLConsulta") = wsURLConsulta
            woRow("URLQRCode") = woQRCode.URL
            woRow("CaptionCPF") = wsCaptionIDCliente
            woRow.EndEdit()
        Next

        Return woTbAux
    End Function
    Private Function MFMontarDANFENota(ByRef poRelatorioFinal As XtraReport, ByVal pbEnviarEmailSN As Boolean, ByRef poTbDANFE As DataTable, ByRef poTbDANFEFormasPagamento As DataTable, pExportarPDF As Boolean, pPreVisualizar As Boolean, Optional ByVal pNomeImpressora As String = "", Optional ByVal pModeloEcologico As Boolean = False, Optional pImprimir As Boolean = False) As Boolean
        Dim woDS As New DataSet
        ModeloDanfe = EmpresasConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Empresa.Codigo, "ImprimirModeloDanfeNfc-e", 0)
        Dim woDANFE As Object

        Dim woDANFEEstabelecimento As Object

        woDS.Tables.Add(poTbDANFE.Copy)
        woDS.Tables.Add(poTbDANFEFormasPagamento.Copy)

        woDANFE = ModeloDANFENFCe(ModeloDanfe, woDS, poTbDANFE.TableName, poTbDANFEFormasPagamento.TableName)
        woDANFEEstabelecimento = ModeloDANFENFCe(ModeloDanfe, woDS, poTbDANFE.TableName, poTbDANFEFormasPagamento.TableName)

        If wbDanfeNFCeImpPadraoSN Or MFVal(poTbDANFE.Rows(0)("FormaEnvio")) = NFe.EFD.tpTipoEmissao.ContingenciaFSDA Then
            woDANFE.DefaultPrinterSettingsUsing.UsePaperKind = True
            woDANFE.Margins = New System.Drawing.Printing.Margins(wiMargensImpPadrao, wiMargensImpPadrao, wiMargensImpPadrao, wiMargensImpPadrao)
        End If

        If MFVal(poTbDANFE.Rows(0)("FormaEnvio")) = NFe.EFD.tpTipoEmissao.ContingenciaOffline Then
            'Não foi encontrada maneira de copiar o relatório do consumidor em runtime.
            'Foi necessário instanciar um relatório novo a partir dos mesmos dados.
            woDANFEEstabelecimento = New xrNFCeDANFE(woDS, poTbDANFE.TableName, poTbDANFEFormasPagamento.TableName)
            woDANFEEstabelecimento.Name = "Via estabelecimento"

            If wbDanfeNFCeImpPadraoSN Then
                woDANFEEstabelecimento.DefaultPrinterSettingsUsing.UsePaperKind = True
                woDANFEEstabelecimento.Margins = New System.Drawing.Printing.Margins(wiMargensImpPadrao, wiMargensImpPadrao, wiMargensImpPadrao, wiMargensImpPadrao)
            End If

            woDANFEEstabelecimento.xrVia.Text = "Via estabelecimento"
            woDANFEEstabelecimento.CreateDocument()

            poRelatorioFinal.Pages.AddRange(woDANFEEstabelecimento.Pages)
        End If

        If MFEmpty(poTbDANFE.Rows(0)("NFeProtocolo")) Then
            pModeloEcologico = False
        End If

        woDANFE.xrVia.Text = "Via consumidor"
        woDANFE.CreateDocument()

        poRelatorioFinal.Pages.AddRange(woDANFE.Pages)

        If pExportarPDF Then
            RaiseEvent Descricao("Aguarde - exportando PDF.")
            MFExportarParaPDF(woDANFE, poTbDANFE.Rows(0), pPreVisualizar, pModeloEcologico, pImprimir, pNomeImpressora)
        Else
            MFImprimirDANFELote(poRelatorioFinal, pPreVisualizar, pExportarPDF, pNomeImpressora)
        End If

        If pbEnviarEmailSN AndAlso Not MFEmpty(poTbDANFE.Rows(0)("NFeProtocolo")) Then
            RaiseEvent Descricao("Aguarde - enviando e-mail.")
            UtilNFe.GravarEmail(poTbDANFE.Rows(0)("Numero").ToString,
                                    poTbDANFE.Rows(0)("NFeChaveAcesso").ToString,
                                    poTbDANFE.Rows(0)("EmailNFe").ToString,
                                    poTbDANFE.Rows(0)("CodEmpresa").ToString,
                                    pExportarPDF,
                                    Me.RazaoSocialPrestador,
                                    poTbDANFE.Rows(0)("CGC_CPF").ToString,
                                    poTbDANFE.Rows(0)("NFeProtocolo").ToString,
                                    Me.NomeDiretorioArquivos,
                                    If(poTbDANFE.Rows(0)("TipoNota").ToString = "1", "S", "E"))
        End If

        Return True
    End Function
    Private Function MFImprimirDANFELote(ByRef poRelatorioFinal As XtraReport, pExibirReport As Boolean, pbSomenteExportar As Boolean, Optional ByVal pNomeImpressora As String = "") As Boolean
        poRelatorioFinal.ShowPreviewMarginLines = False

        MFPropriedadesPadraoDANFE(poRelatorioFinal)

        Dim AbortPreview As Boolean = False
        RaiseEvent AntesPreview(AbortPreview)

        If Not AbortPreview AndAlso Not pbSomenteExportar Then
            Dim woPrintTool As ReportPrintTool

            woPrintTool = New ReportPrintTool(poRelatorioFinal)

            With woPrintTool.PreviewForm.PrintControl
                .Zoom = 2
                .ScrollPageUp()
            End With

            woPrintTool.PrintingSystem.ShowPrintStatusDialog = False
            woPrintTool.PrintingSystem.ShowMarginsWarning = False

            fProcessandoDev.CloseForm()
            If pExibirReport Then
                woPrintTool.ShowPreview()
            Else
                If Not MFEmpty(pNomeImpressora) Then
                    woPrintTool.Print(pNomeImpressora)
                Else
                    woPrintTool.Print()
                End If
            End If
        End If

        Return True
    End Function
    Private Function MFPropriedadesPadraoDANFE(pReport As DevExpress.XtraReports.UI.XtraReport) As Boolean
        pReport.ExportOptions.PrintPreview.ShowOptionsBeforeExport = False
        pReport.ExportOptions.PrintPreview.DefaultFileName = "LoteNFCe_" & Util.MFDataComputador.Replace("/", "-").Replace(":", "-").Replace(" ", "_")

        Return True
    End Function
    Private Function MFExportarParaPDF(pReport As XtraReport, ByVal pRowNota As DataRow, pPrevisualizar As Boolean, Optional ByVal pModeloEcologico As Boolean = False, Optional pImprimir As Boolean = True, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim wsArquivo As String = UtilNFe.NomeArquivoPDF(pRowNota("Numero"),
                                                         pRowNota("CodEmpresa"),
                                                         pRowNota("NFeChaveAcesso"),
                                                         If(MFVal(pRowNota("TipoNota")) = 1, "S", "N"),
                                                         False,
                                                         Me.NomeDiretorioArquivos)

        If MFEmpty(pRowNota("NFeChaveAcesso").ToString) Then
            If pPrevisualizar Then
                pReport.ShowPreview()
            Else
                MFImprimir(pReport, pNomeImpressora)
            End If
            Return False
        End If

        If MFExisteArquivo(wsArquivo) Then
            MFExcluirArquivo(wsArquivo)
        End If

        If Not MFExisteDiretorio(MFNomeDiretorio(wsArquivo)) Then
            MFCriarDiretorio(MFNomeDiretorio(wsArquivo))
        End If

        pReport.ExportToPdf(wsArquivo)

        If Not pModeloEcologico Then
            If pPrevisualizar AndAlso MFExisteArquivo(wsArquivo) Then
                OpenArquivo(wsArquivo)
            ElseIf pImprimir Then
                MFImprimir(pReport, pNomeImpressora)
            End If
        End If
        Return True
    End Function
    Private Sub MFImprimir(pReport As XtraReport, Optional ByVal pNomeImpressora As String = "")
        Dim woPrintTool As ReportPrintTool

        woPrintTool = New ReportPrintTool(pReport)

        With woPrintTool.PreviewForm.PrintControl
            .Zoom = 2
            .ScrollPageUp()
        End With
        fProcessandoDev.CloseForm()

        If Not MFEmpty(pNomeImpressora) Then
            woPrintTool.Print(pNomeImpressora)
        Else
            woPrintTool.Print()
        End If
    End Sub
#Region "IDisposable Support"
    Private disposedValue As Boolean ' To detect redundant calls
    ' IDisposable
    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                RelatorioFinal.Dispose()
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
