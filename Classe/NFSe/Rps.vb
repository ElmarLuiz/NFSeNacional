Imports CEOSoftware.Util
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CEOSoftware.ERP.NFe.Util
Imports CEOSoftware.ERP.NFe.NFSe

Imports System.IO
Imports System.Data
Imports System.Xml
Imports System.Web
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraPrinting
Imports System.Drawing
Imports Gma.QrCodeNet.Encoding
Imports System.Net

Public Class Rps
    Private Const CNT_MSG_CANCELADO As String = "CANCELADA"
    Private Const CNT_MSG_HOMOLOGACAO As String = "NFS-e GERADA EM AMBIENTE DE TESTE. NÃO TEM VALOR JURÍDICO NEM FISCAL."
    Private Const CNT_TITULO_RODAPE_JF As String = "Prefeitura de Juiz de Fora - Secretaria da fazenda - Subsecretaria de receita"
    Private Const CNT_TEXTO_RODAPE_JF As String = "Av. Brasil, 2001, 2º andar - Centro - CEP 36060-010 - Juiz de fora - MG " & vbCrLf & "Telefone (32) 3690-7563 / 3690-7074 - Atendimento de 14:00 às 18:00"
    Private Const CNT_TITULO_RODAPE_BH As String = "Prefeitura de Belo Horizonte - Secretaria Municipal de Finanças"
    Private Const CNT_TEXTO_RODAPE_BH As String = "Rua Espírito Santo, 605 - 2º andar - Centro - Belo Horizonte - MG - CEP: 30160-919" & vbCrLf & "Telefone (32) 3690-7563 / 3690-7074 - Atendimento de 14:00 às 18:00"

#Region "Variavel/Propriedade"
    Private woFaturas As Object = Faturas.ListaFatura

    Private woNFSe As CEOSoftware.ERP.NFe.NFSe = Nothing
    Private wbQRCodeURLCurtaSN As Boolean = False

    Public Property CidadeNFSe As tpCidade = tpCidade.JuizDeFora
    Public Property CaminhoQRCode As String = String.Empty
    Public Property URLQRCode As String = String.Empty
    Public Property NFSeChaveAcesso As String = String.Empty
    Public Property DataEmissao As Date
    Public Property HoraEmissao As DateTime
    Public Property DataCompetencia As Date
    Public Property DataLiquidacao As Date
    Public Property CodigoVerificacao As String = String.Empty
    Public Property NFSeCodigoVerificacao As String = String.Empty
    Public Property OptanteSimplesNacional As String = String.Empty
    Public Property IncentivadorCultural As String = String.Empty
    Public Property RegimeEspecialTributacao As String = String.Empty
    Public Property LogoPrestador As String = String.Empty
    Public Property RazaoSocialPrestador As String = String.Empty
    Public Property CnpjPrestador As String = String.Empty
    Public Property InscricaoMunicipalPrestador As String = String.Empty
    Public Property EnderecoPrestador As String = String.Empty
    Public Property NumEnderecoPrestador As String = String.Empty
    Public Property ComplementoPrestador As String = String.Empty
    Public Property CEPPrestador As String = String.Empty
    Public Property BairroPrestador As String = String.Empty
    Public Property CidadePrestador As String = String.Empty
    Public Property CidadePrestacaoServico As String = String.Empty
    Public Property EstadoPrestador As String = String.Empty
    Public Property TelefonePrestador As String = String.Empty
    Public Property EmailPrestador As String = String.Empty
    Public Property NFEnviarEmail As Boolean = False
    Public Property InscricaoEstadualPrestador As String = String.Empty
    Public Property UsuarioSMTP As String = String.Empty
    Public Property CpfCnpjTomador As String = String.Empty
    Public Property InscricaoMunicipalTomador As String = String.Empty
    Public Property RazaoSocialTomador As String = String.Empty
    Public Property EnderecoTomador As String = String.Empty
    Public Property NumEnderecoTomador As String = String.Empty
    Public Property ComplementoTomador As String = String.Empty
    Public Property CEPTomador As String = String.Empty
    Public Property BairroTomador As String = String.Empty
    Public Property CidadeTomador As String = String.Empty
    Public Property EstadoTomador As String = String.Empty
    Public Property TelefoneTomador As String = String.Empty
    Public Property EmailTomador As String = String.Empty
    Public Property InscricaoEstadualTomador As String = String.Empty
    Public Property EmailNFeTransportador As String = String.Empty
    Public Property DiscriminacaoServicos As String = String.Empty
    Public Property TributacaoMunicipio As String = String.Empty
    Public Property ItemListaServico As String = String.Empty
    Public Property NomeItemListaServico As String = String.Empty
    Public Property CodMunicipioISSQN As String = String.Empty
    Public Property NomeMunicipioISSQN As String = String.Empty
    Public Property NaturezaOperacao As String = String.Empty
    Public Property CodMunicipioTomador As String = String.Empty
    Public Property ValorServicos As Double = 0
    Public Property ValorDeducoes As Double = 0
    Public Property DescontoCondicionado As Double = 0
    Public Property DescontoIncondicionado As Double = 0
    Public Property BaseCalculo As Double = 0
    Public Property Aliquota As Double = 0
    Public Property ValorIss As Double = 0
    Public Property ValorIssRetido As Double = 0
    Public Property ValorPis As Double = 0
    Public Property ValorCofins As Double = 0
    Public Property ValorIr As Double = 0
    Public Property ValorCsll As Double = 0
    Public Property ValorInss As Double = 0
    Public Property OutrasRetencoes As Double = 0
    Public Property AliquotaPis As Double = 0
    Public Property AliquotaCofins As Double = 0
    Public Property AliquotaCSLL As Double = 0
    Public Property AliquotaIRRF As Double = 0
    Public Property AliquotaINSS As Double = 0
    Public Property ValorLiquidopetropolis As Double = 0
    Public Property TomadorQRCode As String = String.Empty
    Public Property NFSeLeopoldina_Declaracao As String = String.Empty
    Public Property NFSeLeopoldina_RegimeTributario As String = String.Empty
    Public Property NFSeLeopoldina_ImuneIsento As String = String.Empty
    Public Property Acrescimo As Double = 0
    Public Property NotaCanceladaNS As Boolean = False
    Public Property LogoPrefeitura As String = String.Empty
    Public Property TituloRodape As String = String.Empty
    Public Property TextoRodape As String = String.Empty
    Private Property OutrasInformacoes As String = String.Empty
    Private Property CodCNAE As Integer

    Private Property TotalQuantidade As Integer
    Private Property ValorUnitario As Decimal

    Private Property Exigibilidade As String = String.Empty

    Private Property ImpostoRetido As String = "Não"

    Private Property DescricaoCNAE As String = String.Empty

    Public Property CanhotoNFSe As String = String.Empty

    Private dtCodCNAE As New DataTable

    Public Property ObsNf As String = String.Empty

    'Valores de faturas impresso no DANFE da NFS-e de tres rios
    Private Property NumeroFatura1 As String = String.Empty
    Private Property DataVencimentoFatura1 As String = String.Empty
    Public Property ValorFatura1 As Double = 0

    Dim wObsNota As String = String.Empty
    Dim wsMsgPadrao As String = String.Empty

    ''' <summary>
    ''' Dados de RPS NFS-e Leopoldina
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property DescricaoRPS As String = String.Empty
    ''' <summary>
    ''' DescontoCondicionado + DescontoIncondicionado
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private ReadOnly Property ValorTotalDescontos As Double
        Get
            Return (Me.DescontoCondicionado + Me.DescontoIncondicionado)
        End Get
    End Property
    ''' <summary>
    ''' Pis + Cofins + IR + CSLL + INSS + Outras retenções
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private ReadOnly Property ValorRetencoesFederais As Double
        Get
            Return (Me.ValorPis + Me.ValorCofins + Me.ValorIr + Me.ValorCsll + Me.ValorInss + Me.OutrasRetencoes)
        End Get
    End Property
    ''' <summary>
    ''' Valor serviços - Valor total desconto - Retenções federais - ISS retido na fonte
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private ReadOnly Property ValorLiquido As Double
        Get
            Return (Me.ValorServicos - Me.ValorTotalDescontos - Me.ValorRetencoesFederais - Me.ValorIssRetido)
        End Get
    End Property
    ''' <summary>
    ''' AliquotaPis + AliquotaCofins + AliquotaIRRF + AliquotaCSLL + AliquotaINSS + Aliquota
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private ReadOnly Property ValorTotalTributaçãoAliquota As Double
        Get
            Return (Me.AliquotaPis + Me.AliquotaCofins + Me.AliquotaIRRF + Me.AliquotaCSLL + Me.AliquotaINSS + Aliquota)
        End Get
    End Property
    ''' <summary>
    ''' Pis + Cofins + IR + CSLL + INSS + Outras retenções + Aliquota
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private ReadOnly Property ValorTotalTributação As Double
        Get
            Return (Me.ValorPis + Me.ValorCofins + Me.ValorIr + Me.ValorCsll + Me.ValorInss + Me.OutrasRetencoes + Me.ValorIss)
        End Get
    End Property
    Private ReadOnly Property TotalRetencoes
        Get
            Return ValorRetencoesFederais + ValorIssRetido
        End Get
    End Property
#End Region
#Region "XML"
    ''' <summary>
    ''' Função é utilizada pelo WebService da NFS-e. Não incluir leitura do banco de dados.
    ''' </summary>
    ''' <param name="psXML"></param>
    ''' <param name="pAmbiente"></param>
    ''' <param name="pbCancelada"></param>
    ''' <param name="psDiretorioPDF"></param>
    ''' <param name="psLogoPrefeitura"></param>
    ''' <param name="psLogoPrestador"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Function ExportarPDF_XML(ByVal psXML As String, ByVal pAmbiente As NFe.EFD.tpTipoAmbiente, ByVal pbCancelada As Boolean, ByVal psDiretorioPDF As String, ByVal psLogoPrefeitura As String, ByVal psLogoPrestador As String) As String
        Dim woXml As New XmlDocument

        Dim woTomador As XmlElement
        Dim woPrestador As XmlElement
        Dim woServico As XmlElement
        Dim woInfoNFSe As XmlElement
        Dim woInfDeclaracaoServico As XmlElement

        Dim wsEndereco As String = ""

        Try
            If psDiretorioPDF.Trim.Length = 0 Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("Caminho de exportação do PDF da NFSe não informado", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
            If Not MFExisteDiretorio(psDiretorioPDF) Then
                MFCriarDiretorio(psDiretorioPDF)
            End If

            Me.LogoPrestador = psLogoPrestador
            Me.NotaCanceladaNS = pbCancelada
            Me.LogoPrefeitura = psLogoPrefeitura

            Me.TelefonePrestador = ""
            Me.EmailPrestador = ""
            Me.InscricaoEstadualPrestador = ""
            Me.UsuarioSMTP = ""

            Me.TelefoneTomador = ""
            Me.EmailTomador = ""
            Me.InscricaoEstadualTomador = ""

            woXml.LoadXml(psXML)

            woInfoNFSe = woXml.Item("Nfse").Item("InfNfse")
            woPrestador = woInfoNFSe.Item("PrestadorServico")
            woInfDeclaracaoServico = woInfoNFSe.Item("DeclaracaoPrestacaoServico").Item("InfDeclaracaoPrestacaoServico")
            woTomador = woInfDeclaracaoServico.Item("Tomador")
            woServico = woInfDeclaracaoServico.Item("Servico")

            Me.NaturezaOperacao = LerItemXML(woInfoNFSe, "NaturezaOperacao")
            Me.NFSeChaveAcesso = LerItemXML(woInfoNFSe, "Numero")
            Me.DataEmissao = LerItemXML(woInfoNFSe, "DataEmissao")

            Me.DataCompetencia = LerItemXML(woInfDeclaracaoServico, "Competencia")
            Me.OptanteSimplesNacional = LerItemXML(woInfDeclaracaoServico, "OptanteSimplesNacional")
            Me.IncentivadorCultural = LerItemXML(woInfDeclaracaoServico, "IncentivoFiscal")
            Me.RegimeEspecialTributacao = LerItemXML(woInfDeclaracaoServico, "RegimeEspecialTributacao")

            Me.NFSeCodigoVerificacao = LerItemXML(woInfoNFSe, "CodigoVerificacao")
            Me.CodigoVerificacao = LerItemXML(woInfoNFSe, "CodigoVerificacao")

            'Dados Prestador
            Me.RazaoSocialPrestador = LerItemXML(woPrestador, "RazaoSocial")
            Me.CnpjPrestador = LerItemXML(woPrestador.Item("IdentificacaoPrestador").Item("CpfCnpj"), "Cnpj")
            Me.InscricaoMunicipalPrestador = LerItemXML(woPrestador.Item("IdentificacaoPrestador"), "InscricaoMunicipal")
            Me.EstadoPrestador = LerItemXML(woInfoNFSe.Item("OrgaoGerador"), "Uf")
            Me.CodMunicipioISSQN = LerItemXML(woInfoNFSe.Item("OrgaoGerador"), "CodigoMunicipio")

            'Dados Tomador
            If LerItemXML(woTomador, "IdentificacaoTomador").Trim.Length > 0 Then
                If LerItemXML(woTomador.Item("IdentificacaoTomador"), "CpfCnpj").Trim.Length > 0 Then
                    Me.CpfCnpjTomador = LerItemXML(woTomador.Item("IdentificacaoTomador").Item("CpfCnpj"), "Cpf")
                    If Me.CpfCnpjTomador.Trim.Length = 0 Then
                        Me.CpfCnpjTomador = LerItemXML(woTomador.Item("IdentificacaoTomador").Item("CpfCnpj"), "Cnpj")
                    End If
                End If
                Me.InscricaoMunicipalTomador = LerItemXML(woTomador.Item("IdentificacaoTomador"), "InscricaoMunicipal")
            End If

            Me.RazaoSocialTomador = LerItemXML(woTomador, "RazaoSocial")
            Me.EstadoTomador = LerItemXML(woTomador.Item("Endereco"), "Uf")

            'Dados Serviço
            Me.DiscriminacaoServicos = LerItemXML(woServico, "Discriminacao")
            Me.TributacaoMunicipio = LerItemXML(woServico, "CodigoTributacaoMunicipio")
            Me.ItemListaServico = LerItemXML(woServico, "ItemListaServico")
            Me.NomeItemListaServico = MFNomeItemListaServico(Me.ItemListaServico)

            'Dados Valores
            If MFVal(LerItemXML(woServico, "IssRetido")) = 1 Then
                Me.ValorIssRetido = MFVal(LerItemXML(woServico.Item("Valores"), "ValorIss"))
            End If
            Me.ValorServicos = MFVal(LerItemXML(woServico.Item("Valores"), "ValorServicos"))
            Me.BaseCalculo = MFVal(LerItemXML(woInfoNFSe.Item("ValoresNfse"), "BaseCalculo"))
            Me.ValorDeducoes = MFVal(LerItemXML(woServico.Item("Valores"), "ValorDeducoes"))
            Me.DescontoCondicionado = MFVal(LerItemXML(woServico.Item("Valores"), "DescontoCondicionado"))
            Me.DescontoIncondicionado = MFVal(LerItemXML(woServico.Item("Valores"), "DescontoIncondicionado"))
            Me.Aliquota = MFVal(LerItemXML(woServico.Item("Valores"), "Aliquota")) * 100
            Me.ValorIss = MFVal(LerItemXML(woServico.Item("Valores"), "ValorIss"))
            Me.ValorPis = MFVal(LerItemXML(woServico.Item("Valores"), "ValorPis"))
            Me.ValorCofins = MFVal(LerItemXML(woServico.Item("Valores"), "ValorCofins"))
            Me.ValorIr = MFVal(LerItemXML(woServico.Item("Valores"), "ValorIr"))
            Me.ValorCsll = MFVal(LerItemXML(woServico.Item("Valores"), "ValorCsll"))
            Me.ValorInss = MFVal(LerItemXML(woServico.Item("Valores"), "ValorInss"))
            Me.OutrasRetencoes = MFVal(LerItemXML(woServico.Item("Valores"), "OutrasRetencoes"))
            Select Case Me.CodMunicipioISSQN
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_JF : woNFSe = New CEOSoftware.ERP.NFe.NFSeJF()
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_RJ : woNFSe = New CEOSoftware.ERP.NFe.NFSeRJ()
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_BH : woNFSe = New CEOSoftware.ERP.NFe.NFSeBH()
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_NF : woNFSe = New CEOSoftware.ERP.NFe.NFSeNFriburgo()
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_Leopoldina : woNFSe = New CEOSoftware.ERP.NFe.NFSe_Leopoldina()
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_RJ_TresRios : woNFSe = New CEOSoftware.ERP.NFe.NFSeTresRios()
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_Fortaleza : woNFSe = New CEOSoftware.ERP.NFe.NFSeFortaleza()
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_Cataguases : woNFSe = New CEOSoftware.ERP.NFe.NFSe_Cataguases()
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_MatiasBarbosa : woNFSe = New CEOSoftware.ERP.NFe.NFSe_MatiasBarbosa()
                Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_Baependi : woNFSe = New CEOSoftware.ERP.NFe.NFSe_Baependi()
                    ''Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_RJ_Petropolis : woNFSe = New CEOSoftware.ERP.NFe.NFSePetropolis()
                Case Else : Throw New Exception("Código do IBGE inválido. Ainda não foi implementado nota fiscal de serviço para esta cidade.")
            End Select

            If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
                wsEndereco = LerItemXML(woTomador.Item("Endereco"), "Endereco") & ", " & LerItemXML(woTomador.Item("Endereco"), "Numero")
                Me.EnderecoTomador = wsEndereco
                Me.NumEnderecoTomador = LerItemXML(woTomador.Item("Endereco"), "Numero")
                Me.CEPTomador = LerItemXML(woTomador.Item("Endereco"), "Cep")
                Me.BairroTomador = LerItemXML(woTomador.Item("Endereco"), "Bairro")
                Me.ComplementoTomador = LerItemXML(woTomador.Item("Endereco"), "Complemento")
            Else 
                wsEndereco = LerItemXML(woTomador.Item("Endereco"), "Endereco") & ", " & LerItemXML(woTomador.Item("Endereco"), "Numero")
                If LerItemXML(woTomador.Item("Endereco"), "Complemento").ToString.Trim <> "" Then
                    wsEndereco &= ", " & LerItemXML(woTomador.Item("Endereco"), "Complemento")
                End If
                wsEndereco &= " - " & LerItemXML(woTomador.Item("Endereco"), "Bairro")
                If LerItemXML(woTomador.Item("Endereco"), "Cep").ToString.Trim <> "" Then
                    wsEndereco &= " - Cep: " & LerItemXML(woTomador.Item("Endereco"), "Cep")
                End If
                Me.EnderecoTomador = wsEndereco
            End If

            woNFSe.TipoAmbienteNFSe = pAmbiente

            If woNFSe.TipoAmbienteNFSe = CEOSoftware.ERP.NFe.EFD.tpTipoAmbiente.Homologação Then
                Me.OutrasInformacoes = CNT_MSG_HOMOLOGACAO & vbCrLf & LerItemXML(woInfoNFSe, "OutrasInformacoes")
            Else
                Me.OutrasInformacoes = LerItemXML(woInfoNFSe, "OutrasInformacoes") & vbCrLf
                Me.OutrasInformacoes &= "- Esta NFS-e foi emitida com respaldo na Lei nº 5.098 de 15/10/2009 e no Decreto nº 32.250 de 11/05/2010" & vbCrLf
                Me.OutrasInformacoes &= "- Data de vencimento do ISS desta NFS-e: " & "10" & Format(Me.DataEmissao.AddMonths(1), "MM/yyyy") & "." & vbCrLf
            End If

            Select Case woNFSe.CidadeNFSe
                Case NFe.EFD.tpCidade.JuizDeFora
                    Me.TituloRodape = CNT_TITULO_RODAPE_JF
                    Me.TextoRodape = CNT_TEXTO_RODAPE_JF
                Case NFe.EFD.tpCidade.BeloHorizonte
                    Me.TituloRodape = CNT_TITULO_RODAPE_BH
                    Me.TextoRodape = CNT_TEXTO_RODAPE_BH
            End Select

            Me.NotaCanceladaNS = pbCancelada

            woNFSe.DiretorioXML = psDiretorioPDF

            Me.CidadePrestador = NFe.NFSe.NomeCidadeNFSe(woNFSe.CidadeNFSe)
            Me.NomeMunicipioISSQN = Me.CidadePrestador
            If Me.CodMunicipioISSQN = CEOSoftware.Util.LerItemXML(woTomador.Item("Endereco"), "CodigoMunicipio") Then
                Me.CidadeTomador = Me.CidadePrestador
            End If

            Select Case woNFSe.CidadeNFSe
                Case NFe.EFD.tpCidade.JuizDeFora
                    If MFImprimirRPSJuizDeFora(True, False, LerItemXML(woInfoNFSe, "Numero"), True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.RioDeJaneiro
                    If MFImprimirRPSRJ(True, False, True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.BeloHorizonte
                    If MFImprimirRPSJF_BH(True, False, True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.NovaFriburgo
                    If MFImprimirRPSNF(True, False, True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.TresRios
                    If MFImprimirRPSTR(True, False, True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.Petropolis
                    If MFImprimirRPSPetropolis(True, False, True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.Leopoldina
                    If MFImprimirRPSLeopoldina(True, False, LerItemXML(woInfoNFSe, "Numero"), True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.Cataguases
                    If MFImprimirRPSCataguases(True, False, True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.Fortaleza
                    If MFImprimirRPSFortaleza(True, False, LerItemXML(woInfoNFSe, "Numero"), True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.MatiasBarbosa
                    If MFImprimirRPSMatiasBarbosa(True, False, LerItemXML(woInfoNFSe, "Numero"), True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case NFe.EFD.tpCidade.Baependi
                    If MFImprimirRPSBaependi(True, False, LerItemXML(woInfoNFSe, "Numero"), True) Then
                        Return MFNomeArquivoPDF()
                    End If
                Case Else
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Não implementado danfe desta cidade.", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End Select

        Catch ex As Exception
            Throw New CEOSoftware.ERP.Excecao.CEOException(ex)
        End Try

        Return ""
    End Function
    Private Function MFNomeItemListaServico(ByVal psItemLista As String) As String
        If psItemLista.Trim.Length = 0 Then Return ""
        If Not woERP Is Nothing Then
            Return woERP.dbADO.ValorCampoString("Select DescricaoServicoNFe from ServicosNFe WITH (NOLOCK) where CodServicoNFe = '" & psItemLista & "'")
        End If
        Select Case psItemLista
            Case "14.10" ''Para os casos onde a função é chamada pelo WebService da NFSe
                Return "Tinturaria e lavanderia"
            Case Else
                Return ""
        End Select
    End Function
    Private Function MFDescricaoCAE(ByVal pCodTributacaoMunicipio As String) As String
        If pCodTributacaoMunicipio.Trim.Length = 0 Then Return ""
        If Not woERP Is Nothing Then
            Return woERP.dbADO.ValorCampoString(String.Format("SELECT DescricaoCAE FROM CAE WITH (NOLOCK) WHERE CodCAE='{0}'", pCodTributacaoMunicipio))
        Else
            Return ""
        End If
    End Function
    Public Function MFDescricaoCNAE(ByVal pCNAE As String, ByVal pQuebraLinha As Boolean) As String
        Dim woDescricaoCNAE As String = ""
        Dim woSQLBuilder As New System.Text.StringBuilder


        If MFEmpty(pCNAE) Then Exit Function


        If pCNAE.ToString = 0 Then
            woSQLBuilder.Clear()
            woSQLBuilder.AppendLine("Select ")
            woSQLBuilder.AppendLine("CNAE.SubClasse,")
            woSQLBuilder.AppendLine("CNAE.DescricaoCNAE")
            woSQLBuilder.AppendLine("FROM CNPJCNAE With (nolock)  ")
            woSQLBuilder.AppendLine("INNER JOIN CNAE With (nolock) On CNAE.CodCNAE = CNPJCNAE.CodCNAE")
            woSQLBuilder.AppendLine("WHERE CNAEPrincipalSN= 1 ")

            dtCodCNAE = woERP.dbADO.DataTable(woSQLBuilder.ToString)

            If dtCodCNAE.Rows.Count = 0 Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("Nenhum CNAE foi vinculado a empresa.", Excecao.ErroTipo.etAlerta)
            End If

            If pQuebraLinha Then
                woDescricaoCNAE = dtCodCNAE.Rows(0).Item("Subclasse").ToString & vbCrLf
                woDescricaoCNAE &= dtCodCNAE.Rows(0).Item("DescricaoCNAE").ToString & vbCrLf
            Else
                woDescricaoCNAE = dtCodCNAE.Rows(0).Item("Subclasse").ToString & "- "
                woDescricaoCNAE &= dtCodCNAE.Rows(0).Item("DescricaoCNAE").ToString
            End If

            Return woDescricaoCNAE
        Else

            woSQLBuilder.Clear()
            woSQLBuilder.AppendLine("Select ")
            woSQLBuilder.AppendLine("CNAE.SubClasse,")
            woSQLBuilder.AppendLine("CNAE.DescricaoCNAE")
            woSQLBuilder.AppendLine("FROM MovimentoEstoqueAdicionais With (nolock)  ")
            woSQLBuilder.AppendLine("INNER JOIN CNAE With (nolock) On CNAE.CodCNAE = MovimentoEstoqueAdicionais.CodCNAE")
            woSQLBuilder.AppendLine("WHERE MovimentoEstoqueAdicionais.CodCNAE = " & pCNAE & " ")

            dtCodCNAE = woERP.dbADO.DataTable(woSQLBuilder.ToString)
            If pQuebraLinha Then
                woDescricaoCNAE = dtCodCNAE.Rows(0).Item("Subclasse").ToString & vbCrLf
                woDescricaoCNAE &= dtCodCNAE.Rows(0).Item("DescricaoCNAE").ToString & vbCrLf
            Else
                woDescricaoCNAE = dtCodCNAE.Rows(0).Item("Subclasse").ToString & "- "
                woDescricaoCNAE &= dtCodCNAE.Rows(0).Item("DescricaoCNAE").ToString
            End If

            Return woDescricaoCNAE
        End If
        Return ""
    End Function
#End Region

    ''' <summary>
    ''' Imprime as notas informadas
    ''' </summary>
    ''' <param name="pNumero">Número do lote</param>
    ''' <param name="pCodEmpresa">Código da empresa</param>
    ''' <returns>"True" caso a operação tenha sido bem sucedida, do contrário, "False"</returns>
    ''' <remarks></remarks>
    Public Function ImprimirLoteRPS(ByVal pNumero As String(), ByVal pCodEmpresa As Integer, ByVal pExportarPDF As Boolean, ByVal pExibirReport As Boolean, ByVal pCaminhoArquivoXML As String, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Try
            Dim woRPSLote As New XtraReport
            fProcessandoDev.Caption(fProcessandoDev.CNT_EMPRESA)
            fProcessandoDev.Descricao(String.Format("Aguarde... Montando o DANFE de Lote."))
            fProcessandoDev.ShowForm()
            For i = 0 To pNumero.Length - 1
                fProcessandoDev.Descricao(String.Format("Aguarde... Montando o DANFE da NFSe: {0}.", pNumero(i)))
                If Not MFImprimirRPS(pNumero(i), pCodEmpresa, pExportarPDF, pExibirReport, pCaminhoArquivoXML, woRPSLote, pImprimir) Then
                    Forms.fMensagens.AddMensagem(Forms.msgTipo.msgErro, "Erro inesperado ao gerar PDF para a nota '" & pNumero(i) & "'.")
                End If
            Next

            woRPSLote.PrintingSystem.ContinuousPageNumbering = False

            If woRPSLote.Pages.Count > 0 Then
                'CodEmpresa - Número da Primeira nota do lote - Número da ultima nota do lote - Lote
                Dim wsNomeArquivoPDFLote As String = pCodEmpresa & "-" & pNumero(0) & "-" & pNumero(pNumero.Length - 1) & "-" & "Lote"
                MFExportarParaPDF(woRPSLote, wsNomeArquivoPDFLote)
                If pImprimir Then
                    If Not MFEmpty(pNomeImpressora) Then
                        woRPSLote.Print(pNomeImpressora)
                    Else
                        woRPSLote.Print()
                    End If
                ElseIf pExibirReport Then
                    fProcessandoDev.Descricao(String.Format("O PDF do Lote será exibido em alguns segundos. Aguarde..."))
                    Process.Start(ConcatFilePath(wsNomeArquivoPDFLote & ".pdf", woNFSe.DiretorioXML))
                End If
            End If

            Return Forms.fMensagens.MsgCountErro = 0 AndAlso woRPSLote.Pages.Count > 0
        Catch ex As Exception
            Forms.fMensagens.AddMensagem(Forms.msgTipo.msgErro, ex.Message)
        Finally
            fProcessandoDev.CloseForm()
        End Try
        Return True
    End Function
    Public Function ImprimirRPS(ByVal pNumero As String, ByVal pCodEmpresa As Integer, ByVal pExportarPDF As Boolean, ByVal pPreVisualizar As Boolean, ByVal pCaminhoArquivoXML As String, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Return MFImprimirRPS(pNumero, pCodEmpresa, pExportarPDF, pPreVisualizar, pCaminhoArquivoXML, Nothing, pImprimir, pNomeImpressora)
    End Function
    Public Function ExportarRPSParaPDF(ByVal pNumero As String, ByVal pCodEmpresa As Integer) As Boolean
        Return MFImprimirRPS(pNumero, pCodEmpresa, True, False, "", Nothing)
    End Function
    Private Function MFImprimirRPS(ByVal pNumero As String, ByVal pCodEmpresa As Integer, ByVal pExportarPDF As Boolean, ByVal pExibirReport As Boolean, ByVal pCaminhoArquivoXML As String, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim wiCodIBGE As Integer = -1
        Dim wsCaminhoAnexo1 As String = String.Empty
        Dim wsCaminhoAnexo2 As String = String.Empty
        Dim wsModeloNota As String = String.Empty
        Dim woEmailEnviar As New EmailEnviar
        Dim wsCidade As String = String.Empty
        Me.wObsNota = String.Empty
        Me.ObsNf = String.Empty

        wiCodIBGE = CInt(woERP.dbADO.ValorCampoNumerico("SELECT IBGE_Cidade FROM Empresas WITH (NOLOCK) INNER JOIN CEPLogradouros WITH (NOLOCK) on (Empresas.Cep = CEPLogradouros.CEP) INNER JOIN CEPCidades ON (CEPLogradouros.CodCidade = CEPCidades.CodCidade) WHERE CodEmpresa = " & woERP.Configuracao.Empresa.Codigo & ""))
        Select Case wiCodIBGE
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_JF : woNFSe = New CEOSoftware.ERP.NFe.NFSeJF()
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_RJ : woNFSe = New CEOSoftware.ERP.NFe.NFSeRJ()
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_BH : woNFSe = New CEOSoftware.ERP.NFe.NFSeBH()
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_NF : woNFSe = New CEOSoftware.ERP.NFe.NFSeNFriburgo()
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_Leopoldina : woNFSe = New CEOSoftware.ERP.NFe.NFSe_Leopoldina()
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_RJ_TresRios : woNFSe = New CEOSoftware.ERP.NFe.NFSeTresRios()
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_Cataguases : woNFSe = New CEOSoftware.ERP.NFe.NFSe_Cataguases()
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_Fortaleza : woNFSe = New CEOSoftware.ERP.NFe.NFSeFortaleza()
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_MatiasBarbosa : woNFSe = New CEOSoftware.ERP.NFe.NFSe_MatiasBarbosa()
            Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_Baependi : woNFSe = New CEOSoftware.ERP.NFe.NFSe_Baependi()
                ''Case CEOSoftware.ERP.NFe.NFSe.CNT_COD_IBGE_RJ_Petropolis : woNFSe = New CEOSoftware.ERP.NFe.NFSePetropolis()
            Case Else : Throw New Exception("Código do IBGE inválido. Ainda não foi implementado nota fiscal de serviço para esta cidade.")
        End Select

        Me.CidadeNFSe = woNFSe.MFCidadeNFSe(woNFSe.DadosNFSe(pNumero, pCodEmpresa, True).Tables(CNT_TB_EMPRESAS).Rows(0)("IBGE_Cidade").ToString())

        wsModeloNota = MFSerieNotaFiscal(pNumero, pCodEmpresa)

        'Verifica se o modelo da Impressão corresponde ao modelo da cidade
        Select Case wsModeloNota <> ""
            Case wsModeloNota = "NFS-e JuizForana 1.0" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e BH 1.0" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.BeloHorizonte
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e Nova Friburgo 1.0" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.NovaFriburgo
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e Carioca 1.0" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.RioDeJaneiro
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e Três Rios 1.0" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.TresRios
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e Imperial 2.0" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.Petropolis
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e Leopoldina 2.01" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e Cataguases 2.02" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.Cataguases
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e Fortaleza 1.0" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e Matias Barbosa 1.0" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.MatiasBarbosa
                MFLerNFSe(pNumero, pCodEmpresa)
            Case wsModeloNota = "NFS-e Baependi 1.0" AndAlso Me.CidadeNFSe = NFe.EFD.tpCidade.Baependi
                MFLerNFSe(pNumero, pCodEmpresa)
            Case Else
                wsCidade = NFe.NFSe.NomeCidadeNFSe(Me.CidadeNFSe)
                Throw New CEOSoftware.ERP.Excecao.CEOException("Verifique se o modelo de impressão para a NFS-e esta configurado corretamente para o municipio de " & wsCidade & ".", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End Select

        Select Case woNFSe.CidadeNFSe
            Case NFe.EFD.tpCidade.JuizDeFora
                MFImprimirRPSJuizDeFora(pExportarPDF, pExibirReport, pNumero, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.RioDeJaneiro
                MFImprimirRPSRJ(pExportarPDF, pExibirReport, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.BeloHorizonte
                MFImprimirRPSJF_BH(pExportarPDF, pExibirReport, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.NovaFriburgo
                MFImprimirRPSNF(pExportarPDF, pExibirReport, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.TresRios
                MFImprimirRPSTR(pExportarPDF, pExibirReport, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.Petropolis
                MFImprimirRPSPetropolis(pExportarPDF, pExibirReport, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.Leopoldina
                MFImprimirRPSLeopoldina(pExportarPDF, pExibirReport, pNumero, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.Cataguases
                MFImprimirRPSCataguases(pExportarPDF, pExibirReport, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.Fortaleza
                MFImprimirRPSFortaleza(pExportarPDF, pExibirReport, pNumero, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.MatiasBarbosa
                MFImprimirRPSMatiasBarbosa(pExportarPDF, pExibirReport, pNumero, False, pRelatorios, pImprimir, pNomeImpressora)
            Case NFe.EFD.tpCidade.Baependi
                MFImprimirRPSBaependi(pExportarPDF, pExibirReport, pNumero, False, pRelatorios, pImprimir, pNomeImpressora)
            Case Else
                Throw New CEOSoftware.ERP.Excecao.CEOException("Não implementado danfe esta cidade.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End Select

        If Me.NFEnviarEmail Then

            If Not woERP.dbADO.ExisteRegistro(String.Format("Select NumRegistro from EmailEnviar WITH (NOLOCK) where ChvReferencia = '{0}-{1}' and Cast(Destinatario as nvarchar(max)) = '{2}'", pNumero, pCodEmpresa, Me.EmailTomador)) Then
                If Not MFEmpty(MFNomeArquivoXML(pCaminhoArquivoXML, pNumero, pCodEmpresa, woNFSe.CidadeNFSe)) Then
                    If Me.NotaCanceladaNS Then
                        wsCaminhoAnexo1 = If(MFEmpty(Trim(pCaminhoArquivoXML)), System.IO.Path.Combine(woNFSe.DiretorioXML, pNumero & "-cancelamento-retorno-nfse.xml"), Trim(pCaminhoArquivoXML))
                    Else
                        wsCaminhoAnexo1 = Trim(pCaminhoArquivoXML)
                    End If
                    wsCaminhoAnexo2 = Trim(MFNomeArquivoPDF())

                    If Me.UsuarioSMTP <> String.Empty Then
                        If Trim(Me.EmailTomador) <> String.Empty Or Trim(Me.EmailNFeTransportador) <> String.Empty Then
                            If wsCaminhoAnexo1 <> String.Empty Or wsCaminhoAnexo2 <> String.Empty Then
                                woEmailEnviar.GravarEmail("Rps.vb", pNumero & "-" & pCodEmpresa, Me.UsuarioSMTP, Me.EmailTomador, New ArrayList(New String() {Me.EmailNFeTransportador}), Me.RazaoSocialPrestador & " - Envio de Nota Fiscal de Serviços Eletrônica", MFCorpoEmailNFS(pNumero, pCodEmpresa), Util.MFNomeArquivo(wsCaminhoAnexo1), wsCaminhoAnexo1, Util.MFNomeArquivo(wsCaminhoAnexo2), wsCaminhoAnexo2)
                            End If
                        End If
                    End If
                End If
            End If

        End If

        Return True
    End Function
    Private Function MFCorpoEmailNFS(ByVal psNumero As String, ByVal piCodEmpresa As Integer) As String
        Dim wsQuery As String

        wsQuery = "<font size=""2"" face=""Arial"">Mensagem automática referente ao envio da Nota Fiscal de Serviços Eletrônica emitida para:<br /><br />"
        wsQuery &= "<b>CGC/CPF:</b> " & MFFormatarCPFCNPJ(Me.CpfCnpjTomador) & "<br />"
        wsQuery &= "<b>Razão social:</b> " & Me.RazaoSocialTomador & "<br />"
        wsQuery &= "<b>Chave de acesso:</b> " & Me.NFSeChaveAcesso & "<br />"
        wsQuery &= "<b>Cód. de verificação:</b> " & Me.NFSeCodigoVerificacao & "<br /><br />"
        wsQuery &= "Enviado por <a color=""Blue"" target=""_blank"" href=""http://www.ceosoftware.com.br"">CEOSoftware Sistemas de Informática</a><br /><br /></font>"

        Return wsQuery
    End Function
    Private Function MFPreencherControle(pControles As DevExpress.XtraReports.UI.XRControlCollection, pCampos As List(Of String), pValores As List(Of String), Optional ByVal pConcatenarValores As Boolean = False)
        Dim wiIndexCampo As Integer = -1
        For Each woControle As DevExpress.XtraReports.UI.XRControl In pControles
            If woControle.GetType().FullName = GetType(DevExpress.XtraReports.UI.XRPanel).FullName Then
                MFPreencherControle(woControle.Controls, pCampos, pValores)
            ElseIf woControle.Tag IsNot Nothing Then
                wiIndexCampo = pCampos.IndexOf(woControle.Tag.ToString)
                If wiIndexCampo > -1 Then
                    If woControle.GetType().FullName = GetType(DevExpress.XtraReports.UI.XRPictureBox).FullName Then
                        If pValores(wiIndexCampo).Trim <> "" AndAlso System.IO.File.Exists(pValores(wiIndexCampo)) Then
                            CType(woControle, DevExpress.XtraReports.UI.XRPictureBox).Image = System.Drawing.Image.FromFile(pValores(wiIndexCampo))
                        End If
                    Else
                        If pConcatenarValores Then
                            woControle.Text &= pValores(wiIndexCampo)
                        Else
                            woControle.Text = pValores(wiIndexCampo)
                        End If
                    End If
                End If
            End If
        Next

        Return True
    End Function
    Private Function MFGetControles() As List(Of String)
        Dim waControles As New List(Of String)
        waControles.Add("NFSeChaveAcesso")
        waControles.Add("DataEmissao")
        waControles.Add("HoraEmissao")
        waControles.Add("DataCompetencia")
        waControles.Add("DataLiquidacao")
        waControles.Add("CodigoVerificacao")
        waControles.Add("NFSeCodigoVerificacao")

        waControles.Add("LogoPrestador")
        waControles.Add("RazaoSocialPrestador")
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            waControles.Add("RegimeEspecialTributacao")
        End If
        waControles.Add("CnpjPrestador")
        waControles.Add("InscricaoMunicipalPrestador")
        waControles.Add("EnderecoPrestador")
        waControles.Add("NumEnderecoPrestador")
        waControles.Add("CEPPrestador")
        waControles.Add("BairroPrestador")
        waControles.Add("ComplementoPrestador")
        waControles.Add("CidadePrestador")
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            waControles.Add("CidadePrestacaoServico")
        End If
        waControles.Add("EstadoPrestador")
        waControles.Add("TelefonePrestador")
        waControles.Add("EmailPrestador")
        waControles.Add("InscricaoEstadualPrestador")
        waControles.Add("UsuarioSMTP")
        waControles.Add("OptanteSimplesNacional")
        waControles.Add("IncentivadorCultural")
        waControles.Add("NFSeLeopoldina_Declaracao")
        waControles.Add("NFSeLeopoldina_RegimeTributario")
        waControles.Add("NFSeLeopoldina_ImuneIsento")

        waControles.Add("CpfCnpjTomador")
        waControles.Add("InscricaoMunicipalTomador")
        waControles.Add("RazaoSocialTomador")
        waControles.Add("EnderecoTomador")
        waControles.Add("NumEnderecoTomador")
        waControles.Add("CEPTomador")
        waControles.Add("BairroTomador")
        waControles.Add("ComplementoTomador")
        waControles.Add("CidadeTomador")
        waControles.Add("EstadoTomador")
        waControles.Add("TelefoneTomador")
        waControles.Add("EmailTomador")
        waControles.Add("InscricaoEstadualTomador")
        waControles.Add("EmailNFeTransportador")

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            waControles.Add("DescricaoCNAE")
            waControles.Add("CanhotoNFSe")
            waControles.Add("Exigibilidade")
            waControles.Add("TotalQuantidade")
            waControles.Add("ValorUnitario")
        End If
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Baependi Then
            waControles.Add("DescricaoCNAE")
        End If
        waControles.Add("ValorUnitario")
        waControles.Add("DiscriminacaoServicos")
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            waControles.Add("ObsNf")
        End If
        waControles.Add("TributacaoMunicipio")
        waControles.Add("ItemListaServico")

        waControles.Add("CodMunicipioISSQN")
        waControles.Add("NomeMunicipioISSQN")
        waControles.Add("NaturezaOperacao")

        waControles.Add("ValorServicos")
        waControles.Add("ValorDeducoes")
        waControles.Add("DescontoIncondicionado")
        waControles.Add("DescontoCondicionado")
        waControles.Add("BaseCalculo")
        waControles.Add("Aliquota")
        waControles.Add("ValorIss")
        waControles.Add("ValorIssRetido")
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            waControles.Add("ImpostoRetido")
        End If
        waControles.Add("ValorTotalDescontos")
        waControles.Add("ValorRetencoesFederais")
        waControles.Add("ValorLiquido")
        waControles.Add("ValorPis")
        waControles.Add("AliquotaPis")
        waControles.Add("ValorCofins")
        waControles.Add("AliquotaCofins")
        waControles.Add("ValorIr")
        waControles.Add("AliquotaIRRF")
        waControles.Add("ValorCsll")
        waControles.Add("AliquotaCSLL")
        waControles.Add("ValorInss")
        waControles.Add("AliquotaINSS")

        waControles.Add("OutrasRetencoes")
        waControles.Add("TotalRetencoes")
        waControles.Add("ValorTotalTributaçãoAliquota")
        waControles.Add("ValorTotalTributação")
        waControles.Add("Acrescimo")

        waControles.Add("OutrasInformacoes")
        waControles.Add("CodigoVerificacao")
        If woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.RioDeJaneiro AndAlso woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.RioDeJaneiro Then
            waControles.Add("CaminhoQRCode")
            waControles.Add("URLQRCode")
        End If


        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
            For index = 0 To woFaturas.Count - 1
                waControles.Add("NumeroFatura" & index)
                waControles.Add("DataVencimentoFatura" & index)
                waControles.Add("ValorFatura" & index)
            Next
        End If
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina Then
            waControles.Add("CodigoCnae")
            waControles.Add("DescricaoCAE")
            waControles.Add("CodMunicipioTomador")
            waControles.Add("CodItemServico")
        End If

        Return waControles
    End Function
    Private Function MFGetValores() As List(Of String)
        Dim waValores As New List(Of String)

        waValores.Add(MFNumeroNFSe())

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.NovaFriburgo Or woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Or woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Petropolis Then
            waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy ÀS " & Format(Me.HoraEmissao, "HH:mm:ss")))
        Else
            waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy"))
        End If
        waValores.Add(Format(Me.HoraEmissao, "HH:mm:ss"))

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
            waValores.Add(Format(Me.DataCompetencia, "MM/yyyy"))
        Else
            waValores.Add(Format(Me.DataCompetencia, "dd/MM/yyyy"))
        End If

        waValores.Add(Format(Me.DataLiquidacao, "dd/MM/yyyy"))

        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(Me.NFSeCodigoVerificacao)
        'Dados Prestador
        waValores.Add(Me.LogoPrestador)
        waValores.Add(Me.RazaoSocialPrestador)
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            waValores.Add(Me.RegimeEspecialTributacao)
        End If

        waValores.Add(CEOSoftware.Util.MFFormatarCPFCNPJ(Me.CnpjPrestador))
        waValores.Add(Me.InscricaoMunicipalPrestador)
        waValores.Add(Me.EnderecoPrestador)
        waValores.Add(Me.NumEnderecoPrestador)
        waValores.Add(Me.CEPPrestador)
        waValores.Add(Me.BairroPrestador)
        waValores.Add(Me.ComplementoPrestador)
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.NovaFriburgo OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Petropolis Then
            waValores.Add(MFCidadeEstadoPrestadorNFSe())
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza Then
            waValores.Add(Me.CidadePrestador & " - " & Me.EstadoPrestador)
        Else
            waValores.Add(Me.CidadePrestador)
        End If
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            waValores.Add(Me.CidadePrestacaoServico)
        End If
        waValores.Add(Me.EstadoPrestador)
        waValores.Add(Me.TelefonePrestador)
        waValores.Add(Me.EmailPrestador)
        waValores.Add(Me.InscricaoEstadualPrestador)
        waValores.Add(Me.UsuarioSMTP)
        waValores.Add(Me.OptanteSimplesNacional)
        waValores.Add(Me.IncentivadorCultural)

        waValores.Add(Me.NFSeLeopoldina_Declaracao)
        waValores.Add(Me.NFSeLeopoldina_RegimeTributario)
        waValores.Add(Me.NFSeLeopoldina_ImuneIsento)


        'Dados Tomador
        waValores.Add(CEOSoftware.Util.MFFormatarCPFCNPJ(Me.CpfCnpjTomador))
        waValores.Add(Me.InscricaoMunicipalTomador)
        waValores.Add(Me.RazaoSocialTomador)
        waValores.Add(Me.EnderecoTomador)
        waValores.Add(Me.NumEnderecoTomador)
        waValores.Add(Me.CEPTomador)
        waValores.Add(Me.BairroTomador)
        waValores.Add(Me.ComplementoTomador)
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.NovaFriburgo OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Petropolis OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina Then
            waValores.Add(MFCidadeEstadoTomadorNFSe())
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza Then
            waValores.Add(Me.CidadeTomador & " - " & Me.EstadoTomador)
        Else
            waValores.Add(Me.CidadeTomador)
        End If
        waValores.Add(Me.EstadoTomador)
        waValores.Add(Me.TelefoneTomador)
        waValores.Add(Me.EmailTomador.Split(";")(0))
        waValores.Add(Me.InscricaoEstadualTomador)
        waValores.Add(Me.EmailNFeTransportador)

        'Dados Serviço
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            If Not MFEmpty(Me.DescricaoCNAE) Then
                If Me.DescricaoCNAE.Length > 135 Then
                    waValores.Add(Left(Me.DescricaoCNAE, 130) & "(...)")
                Else
                    waValores.Add(Me.DescricaoCNAE)
                End If
            Else
                waValores.Add(" ")
            End If
            waValores.Add(Me.CanhotoNFSe)
            waValores.Add(Me.Exigibilidade)
            waValores.Add(Me.TotalQuantidade)
            waValores.Add(Me.ValorUnitario)
        End If
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Baependi Then
            If Not MFEmpty(Me.DescricaoCNAE) Then
                If Me.DescricaoCNAE.Length > 135 Then
                    waValores.Add(Left(Me.DescricaoCNAE, 130) & "(...)")
                Else
                    waValores.Add(Me.DescricaoCNAE)
                End If
            Else
                waValores.Add(" ")
            End If
        End If
        waValores.Add(Me.ValorUnitario)
        waValores.Add(Me.DiscriminacaoServicos)

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            If Me.DiscriminacaoServicos.Contains("SERVIÇO NÃO CONCLUÍDO") Then
                waValores.Add("")
            Else
                waValores.Add(Me.ObsNf)
            End If
        End If

        waValores.Add(Me.TributacaoMunicipio)
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
            waValores.Add(Me.ItemListaServico & " / " & Left(Me.NomeItemListaServico, 33) & "(...)")
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            If NomeItemListaServico.Length > 135 Then
                waValores.Add(Me.ItemListaServico & " / " & Left(Me.NomeItemListaServico, 130) & "(...)")
            Else
                waValores.Add(Me.ItemListaServico & " / " & Me.NomeItemListaServico)
            End If
        Else
            waValores.Add(Me.ItemListaServico & " / " & Me.NomeItemListaServico)
        End If

        waValores.Add(Me.CodMunicipioISSQN)
        waValores.Add(Me.NomeMunicipioISSQN)
        waValores.Add(CEOSoftware.ERP.NFe.NFSe.NomeNaturezaOperacao(MFVal(Me.NaturezaOperacao)))

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then

            If woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.JuizDeFora Then
                waValores.Add(MFFormatarMoeda(Me.ValorServicos, 2))
                waValores.Add(MFFormatarMoeda(Me.ValorDeducoes, 2))
                waValores.Add(MFFormatarMoeda(Me.DescontoIncondicionado, 2))
                waValores.Add(MFFormatarMoeda(Me.DescontoCondicionado, 2))
                waValores.Add(MFFormatarMoeda(Me.BaseCalculo, 2))
                waValores.Add(MFFormatarMoeda(Me.Aliquota, 2) & "%")
                waValores.Add(MFFormatarMoeda(Me.ValorIss, 2))
                waValores.Add(MFFormatarMoeda(Me.ValorIssRetido, 2))
                If MFVal(Me.ValorIssRetido) > 0 Then
                    Me.ImpostoRetido = "1 - Sim"
                Else
                    Me.ImpostoRetido = "2 - Não"
                End If
                waValores.Add(Me.ImpostoRetido)
                waValores.Add(MFFormatarMoeda(Me.ValorTotalDescontos, 2))
                waValores.Add(MFFormatarMoeda(Me.ValorRetencoesFederais, 2))
                waValores.Add(MFFormatarMoeda(Me.ValorLiquido, 2))
            Else
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorServicos, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorDeducoes, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.DescontoIncondicionado, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.DescontoCondicionado, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.BaseCalculo, 2))
                waValores.Add(MFFormatarMoeda(Me.Aliquota, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorIss, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorIssRetido, 2))
                If MFVal(Me.ValorIssRetido) > 0 Then
                    Me.ImpostoRetido = "Sim"
                Else
                    Me.ImpostoRetido = "Não"
                End If
                waValores.Add(Me.ImpostoRetido)
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorTotalDescontos, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorRetencoesFederais, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorLiquido, 2))
            End If

            If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora Then
                If Me.ValorPis > 0 Then

                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorPis, 2))
                    waValores.Add(Me.AliquotaPis & "%")
                Else
                    waValores.Add("R$ " & "0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorCofins > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorCofins, 2))
                    waValores.Add(Me.AliquotaCofins & "%")
                Else
                    waValores.Add("R$ " & "0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorIr > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorIr, 2))
                    waValores.Add(Me.AliquotaIRRF & "%")
                Else
                    waValores.Add("R$ " & "0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorCsll > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorCsll, 2))
                    waValores.Add(Me.AliquotaCSLL & "%")
                Else
                    waValores.Add("R$ " & "0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorInss > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorInss, 2))
                    waValores.Add(Me.AliquotaINSS & "%")
                Else
                    waValores.Add("R$ " & "0,00")
                    waValores.Add(" ")
                End If
            Else
                If Me.ValorPis > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorPis, 2))
                    waValores.Add(Me.AliquotaPis & "%")
                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorCofins > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorCofins, 2))
                    waValores.Add(Me.AliquotaCofins & "%")
                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorIr > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorIr, 2))
                    waValores.Add(Me.AliquotaIRRF & "%")
                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorCsll > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorCsll, 2))
                    waValores.Add(Me.AliquotaCSLL & "%")
                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorInss > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorInss, 2))
                    waValores.Add(Me.AliquotaINSS & "%")

                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

            End If
            If OutrasRetencoes > 0 Then
                waValores.Add(MFFormatarMoeda(Me.OutrasRetencoes, 2))
            Else
                waValores.Add("0,00")
            End If

            If TotalRetencoes > 0 Then
                waValores.Add(MFFormatarMoeda(Me.TotalRetencoes, 2))
            Else
                waValores.Add("0,00")
            End If

            waValores.Add(MFFormatarMoeda(Me.ValorTotalTributaçãoAliquota, 2))
            waValores.Add(MFFormatarMoeda(Me.ValorTotalTributação, 2))
        Else

            If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.RioDeJaneiro Then
                waValores.Add("VALOR DA NOTA = R$ " & MFFormatarMoeda(Me.ValorServicos, 2))
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Petropolis Then
                waValores.Add("VALOR TOTAL DA NOTA = R$ " & MFFormatarMoeda(Me.ValorServicos, 2))
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza Then
                waValores.Add(MFFormatarMoeda(Me.ValorServicos, 2))
            Else
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorServicos, 2))
            End If

            If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.RioDeJaneiro Then
                waValores.Add(MFFormatarMoeda(Me.ValorDeducoes, 2))
                waValores.Add(MFFormatarMoeda(Me.DescontoIncondicionado, 2))
                waValores.Add(MFFormatarMoeda(Me.DescontoCondicionado, 2))
                waValores.Add(MFFormatarMoeda(Me.BaseCalculo, 2))
                If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.RioDeJaneiro Then
                    waValores.Add(Me.Aliquota & "%")
                Else
                    waValores.Add(Me.Aliquota)
                End If
                waValores.Add(MFFormatarMoeda(Me.ValorIss, 2))
                waValores.Add(MFFormatarMoeda(Me.ValorIssRetido, 2))
                waValores.Add(MFFormatarMoeda(Me.ValorTotalDescontos, 2))
                waValores.Add(MFFormatarMoeda(Me.ValorRetencoesFederais, 2))
            Else
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorDeducoes, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.DescontoIncondicionado, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.DescontoCondicionado, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.BaseCalculo, 2))
                waValores.Add(Me.Aliquota & "%")
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorIss, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorIssRetido, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorTotalDescontos, 2))
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorRetencoesFederais, 2))
            End If

            If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Petropolis Then
                ValorLiquidopetropolis = Me.ValorLiquido - Me.ValorIss
                waValores.Add("VALOR LIQUIDO = R$ " & MFFormatarMoeda(ValorLiquidopetropolis, 2))
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza Then
                waValores.Add(MFFormatarMoeda(Me.ValorLiquido, 2))
            Else
                waValores.Add("R$ " & MFFormatarMoeda(Me.ValorLiquido, 2))
            End If

            If woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.Fortaleza Then
                If Me.ValorPis > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorPis, 2))
                    waValores.Add(Me.AliquotaPis & "%")
                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorCofins > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorCofins, 2))
                    waValores.Add(Me.AliquotaCofins & "%")
                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorIr > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorIr, 2))
                    waValores.Add(Me.AliquotaIRRF & "%")
                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorCsll > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorCsll, 2))
                    waValores.Add(Me.AliquotaCSLL & "%")
                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

                If Me.ValorInss > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorInss, 2))
                    waValores.Add(Me.AliquotaINSS & "%")
                Else
                    waValores.Add("0,00")
                    waValores.Add(" ")
                End If

                If OutrasRetencoes > 0 Then
                    waValores.Add("R$ " & MFFormatarMoeda(Me.OutrasRetencoes, 2))
                Else
                    waValores.Add("0,00")
                End If

                If TotalRetencoes > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.TotalRetencoes, 2))
                Else
                    waValores.Add("0,00")
                End If

                If woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.RioDeJaneiro Then
                    waValores.Add(Me.ValorTotalTributaçãoAliquota & "%")
                    waValores.Add("R$ " & MFFormatarMoeda(Me.ValorTotalTributação, 2))
                End If
            Else
                If Me.ValorPis > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorPis, 2))
                    waValores.Add(Me.AliquotaPis)
                Else
                    waValores.Add(" ")
                    waValores.Add(" ")
                End If

                If Me.ValorCofins > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorCofins, 2))
                    waValores.Add(Me.AliquotaCofins)
                Else
                    waValores.Add(" ")
                    waValores.Add(" ")
                End If

                If Me.ValorIr > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorIr, 2))
                    waValores.Add(Me.AliquotaIRRF)
                Else
                    waValores.Add(" ")
                    waValores.Add(" ")
                End If

                If Me.ValorCsll > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorCsll, 2))
                    waValores.Add(Me.AliquotaCSLL)
                Else
                    waValores.Add(" ")
                    waValores.Add(" ")
                End If

                If Me.ValorInss > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.ValorInss, 2))
                    waValores.Add(Me.AliquotaINSS)
                Else
                    waValores.Add(" ")
                    waValores.Add(" ")
                End If

                If OutrasRetencoes > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.OutrasRetencoes, 2))
                Else
                    waValores.Add("0,00")
                End If

                If TotalRetencoes > 0 Then
                    waValores.Add(MFFormatarMoeda(Me.TotalRetencoes, 2))
                Else
                    waValores.Add("0,00")
                End If
                waValores.Add(Me.ValorTotalTributaçãoAliquota)
                waValores.Add(MFFormatarMoeda(Me.ValorTotalTributação, 2))
            End If
            'waValores.Add(Me.ValorTotalTributaçãoAliquota & "%")
            'waValores.Add("R$ " & MFFormatarMoeda(Me.ValorTotalTributação, 2))
        End If

        waValores.Add(MFFormatarMoeda(Me.Acrescimo, 2))
        waValores.Add(Me.OutrasInformacoes)
        waValores.Add(Me.CodigoVerificacao)
        If woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.RioDeJaneiro Then
            waValores.Add(Me.CaminhoQRCode)
            waValores.Add(Me.URLQRCode)
        End If


        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
            For index = 0 To woFaturas.Count - 1
                waValores.Add(woFaturas(index).Numero)
                waValores.Add(woFaturas(index).DataVencimento)
                waValores.Add(MFFormatarMoeda(woFaturas(index).Valor, 2))
            Next
        End If
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina Then
            waValores.Add(woERP.dbADO.ValorCampoString($"Select dbo.csfSomenteNumeros(SubClasse) From Cnae WITH (NOLOCK) where CodCNAE={Me.CodCNAE}"))
            waValores.Add(MFDescricaoCAE(Me.TributacaoMunicipio).ToString())
            waValores.Add(Me.CodMunicipioTomador)
            waValores.Add(Me.ItemListaServico)
        End If

        Return waValores
    End Function
    Private Function MFLerNFSe(pNumero As String, pCodEmpresa As Integer) As Boolean

        Dim wsEndereco As String = String.Empty
        Dim wsMensagensProduto = String.Empty
        Dim woDS As DataSet = woNFSe.DadosNFSe(pNumero, pCodEmpresa, True)
        Dim woRowConfig As DataRow = woDS.Tables(CEOSoftware.ERP.NFe.NFSe.CNT_TB_EMPRESAS_CONFIGURACAO_VARIAVEL).Rows(0)
        Dim woRowEmpresa As DataRow = woDS.Tables(CEOSoftware.ERP.NFe.NFSe.CNT_TB_EMPRESAS).Rows(0)
        Dim woRowNF As DataRow = woDS.Tables(CEOSoftware.ERP.NFe.NFSe.CNT_TB_NOTA_SAIDA).Rows(0)
        Dim woRowME As DataRow = If(woDS.Tables(CEOSoftware.ERP.NFe.NFSe.CNT_TB_MOVIMENTO_ESTOQUE).Rows.Count > 0, woDS.Tables(CEOSoftware.ERP.NFe.NFSe.CNT_TB_MOVIMENTO_ESTOQUE).Rows(0), Nothing)
        Dim woRowMEA As DataRow = If(woDS.Tables(CEOSoftware.ERP.NFe.NFSe.CNT_TB_MOVIMENTO_ESTOQUE_ADICIONAIS).Rows.Count > 0, woDS.Tables(CEOSoftware.ERP.NFe.NFSe.CNT_TB_MOVIMENTO_ESTOQUE_ADICIONAIS).Rows(0), Nothing)
        Dim wsCodigoMunicipio As String = String.Empty
        Dim wsNomeMunicipio As String = String.Empty
        Dim wsCodTributacaoMunicipio As String, wsItemListaServico As String


        Me.NFSeChaveAcesso = woRowNF("NFeChaveAcesso").ToString
        Me.DataEmissao = CDate(woRowNF("DataEmissao").ToString)
        Me.HoraEmissao = CDate(woRowNF("HoraEmissao").ToString)
        Me.DataCompetencia = If(CDate(woRowNF("DataCompetencia").ToString) = csDataVazia, Me.DataEmissao, CDate(woRowNF("DataCompetencia").ToString))
        Me.DataLiquidacao = CDate(woRowNF("DataLiquidacao").ToString)
        Me.CodigoVerificacao = woRowNF("NFeRecibo").ToString
        Me.NFSeCodigoVerificacao = woRowNF("NFeProtocolo").ToString

        Me.NFSeLeopoldina_Declaracao = woRowConfig("NFSeLeopoldina_Declaracao").ToString
        Me.NFSeLeopoldina_RegimeTributario = woRowConfig("NFSeLeopoldina_RegimeTributario").ToString
        Me.NFSeLeopoldina_ImuneIsento = woRowConfig("NFSeLeopoldina_ImuneIsento").ToString

        Me.TotalQuantidade = MFFormatarMoeda(woRowNF("TotalQuantidade").ToString, 2)
        Me.ValorUnitario = MFFormatarMoeda(MFDividir(MFVal(woRowNF("ValorNota").ToString), MFVal(woRowNF("TotalQuantidade").ToString)), 2)


        'Dados Prestador
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
            wsEndereco = woRowEmpresa("Endereco").ToString & ", " & woRowEmpresa("NumeroEnd").ToString
            Me.EnderecoPrestador = wsEndereco
        Else
            wsEndereco = woRowEmpresa("Endereco").ToString & ", " & woRowEmpresa("NumeroEnd").ToString
            If woRowEmpresa("Complemento").ToString.Trim <> "" Then
                wsEndereco &= ", " & woRowEmpresa("Complemento").ToString.Trim
            End If
            wsEndereco &= " - " & woRowEmpresa("Bairro").ToString.Trim
            If woRowEmpresa("Cep").ToString.Trim <> "" Then
                If woNFSe.CidadeNFSe = tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = tpCidade.Baependi Then
                    wsEndereco &= " - " & woRowEmpresa("Cep").ToString.Trim
                Else
                    wsEndereco &= " - Cep: " & woRowEmpresa("Cep").ToString.Trim
                End If
            End If
            Me.EnderecoPrestador = wsEndereco
            If woNFSe.CidadeNFSe = tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = tpCidade.Cataguases OrElse woNFSe.CidadeNFSe = tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = tpCidade.Baependi Then
                Me.EnderecoPrestador &= String.Format(" - {0} - {1}", woRowEmpresa("Cidade").ToString, woRowEmpresa("Estado").ToString)
            End If
            If woNFSe.CidadeNFSe = tpCidade.Leopoldina Then
                Me.EnderecoPrestador = woRowEmpresa("Endereco").ToString
                Me.CidadePrestador = $"{woRowEmpresa("Cidade").ToString}-{woRowEmpresa("Estado").ToString}"
                Me.CidadePrestacaoServico = $"{woRowEmpresa("Cidade").ToString}"
            End If
            If woNFSe.CidadeNFSe = tpCidade.Cataguases Then
                Me.CidadePrestacaoServico = $"{woRowEmpresa("Cidade").ToString}"
            End If
        End If

        Me.RazaoSocialPrestador = woRowEmpresa("RazaoSocial").ToString
        Me.CnpjPrestador = woRowEmpresa("CNPJ").ToString
        Me.InscricaoMunicipalPrestador = woRowEmpresa("InscricaoMunicipal").ToString
        Me.NumEnderecoPrestador = woRowEmpresa("NumeroEnd").ToString
        Me.CEPPrestador = woRowEmpresa("Cep").ToString
        Me.BairroPrestador = woRowEmpresa("Bairro").ToString
        Me.ComplementoPrestador = woRowEmpresa("Complemento").ToString
        If woNFSe.CidadeNFSe <> tpCidade.Leopoldina Then
            Me.CidadePrestador = woRowEmpresa("Cidade").ToString
            Me.EstadoPrestador = woRowEmpresa("Estado").ToString
        End If
        Me.TelefonePrestador = woRowEmpresa("Telefone1").ToString
        Me.EmailPrestador = woRowEmpresa("EMail").ToString
        Me.LogoPrestador = woRowConfig("NFSe_LogotipoPrestadorNFSe").ToString
        Me.InscricaoEstadualPrestador = woRowEmpresa("InscricaoEstadual").ToString
        Me.UsuarioSMTP = woRowEmpresa("UsuarioSMTP").ToString
        Me.OptanteSimplesNacional = MFSimNao(CInt(woRowEmpresa("OptanteSimplesNacional").ToString.Trim))
        Me.IncentivadorCultural = MFBooleanToSimNao(CBool(woRowConfig("IncentivadorCultural").ToString.Trim))
        Me.RegimeEspecialTributacao = MFRegimeEspecialTributacao(MFVal(woRowEmpresa("RegimeEspecialTributacao").ToString.Trim))
        Me.CodCNAE = If(woRowMEA IsNot Nothing, woRowMEA("CodCNAE").ToString, 0)


        'Dados Tomador
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
            wsEndereco = woRowNF("Endereco").ToString & ", " & woRowNF("NumeroEnd").ToString
            Me.EnderecoTomador = wsEndereco
        Else
            wsEndereco = String.Empty
            wsEndereco = woRowNF("Endereco").ToString & ", " & woRowNF("NumeroEnd").ToString
            If woRowNF("Complemento").ToString.Trim <> "" Then
                wsEndereco &= ", " & woRowNF("Complemento").ToString.Trim
            End If
            wsEndereco &= " - " & woRowNF("Bairro").ToString.Trim
            If woRowNF("Cep").ToString.Trim <> "" Then
                If woNFSe.CidadeNFSe = tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = tpCidade.Baependi Then
                    wsEndereco &= " - " & woRowNF("Cep").ToString.Trim
                Else
                    wsEndereco &= " - Cep: " & woRowNF("Cep").ToString.Trim
                End If
            End If
            Me.EnderecoTomador = wsEndereco
            If woNFSe.CidadeNFSe = tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = tpCidade.Cataguases OrElse woNFSe.CidadeNFSe = tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = tpCidade.Baependi Then
                Me.EnderecoTomador &= String.Format(" - {0} - {1}", woRowNF("Cidade").ToString, woRowNF("Estado").ToString)
            End If
            If woNFSe.CidadeNFSe = tpCidade.Leopoldina Then
                Me.EnderecoTomador = woRowNF("Endereco").ToString & ", " & woRowNF("NumeroEnd").ToString
            End If
        End If

        Me.EmailNFeTransportador = woRowNF("EmailTransp").ToString

        Me.CpfCnpjTomador = woRowNF("CGC_CPF").ToString
        Me.InscricaoMunicipalTomador = woRowNF("InscricaoMunicipal").ToString
        Me.RazaoSocialTomador = woRowNF("NomeCliente").ToString
        Me.NumEnderecoTomador = woRowNF("NumeroEnd").ToString
        Me.CEPTomador = woRowNF("Cep").ToString
        Me.BairroTomador = woRowNF("Bairro").ToString
        Me.ComplementoTomador = woRowNF("Complemento").ToString
        Me.CidadeTomador = woRowNF("Cidade").ToString
        Me.EstadoTomador = woRowNF("Estado").ToString
        Me.TelefoneTomador = woRowNF("Telefone1").ToString
        Me.EmailTomador = woRowNF("EmailNFe").ToString
        Me.NFEnviarEmail = woRowNF("NFEEnviarXML")
        If Me.CpfCnpjTomador.Trim.Length = 14 Then 'Se for PJ, preenche a inscrição estadual
            Me.InscricaoEstadualTomador = woRowNF("Inscricao_RG").ToString
        End If

        wsCodTributacaoMunicipio = woRowNF("CodTributacaoMunicipio").ToString

        If wsCodTributacaoMunicipio.ToString.Length = 0 Then
            wsCodTributacaoMunicipio = woNFSe.CodTributacaoMunicipio(woRowNF("ItemListaServico").ToString)
            wsItemListaServico = woRowNF("ItemListaServico").ToString
        Else
            If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
                wsItemListaServico = wsCodTributacaoMunicipio.Substring(0, 2) & "." & If(wsCodTributacaoMunicipio.Length > 4, wsCodTributacaoMunicipio.Substring(3, 2), wsCodTributacaoMunicipio.Substring(2, 2))
            Else
                wsItemListaServico = woRowNF("ItemListaServico").ToString
            End If
        End If


        Me.TributacaoMunicipio = wsCodTributacaoMunicipio
        Me.ItemListaServico = wsItemListaServico
        Me.NomeItemListaServico = MFNomeItemListaServico(wsItemListaServico)
        Me.NaturezaOperacao = woRowNF("NaturezadaOperacao").ToString

        If woNFSe.CidadeNFSe = tpCidade.JuizDeFora Then
            Dim wsLocalRecolhimento As String = woERP.dbADO.ValorCampoString($"Select LocalRecolhimento from ServicosNFe WITH (Nolock) where CodServicoNFE='{wsItemListaServico}'")
            If wsLocalRecolhimento.ToUpper <> "P" Then
                wsCodigoMunicipio = If(MFEmpty(woRowNF("CodMunicipioPrestacaoServico").ToString), woRowNF("CodigoMunicipio").ToString, woRowNF("CodMunicipioPrestacaoServico").ToString)
                wsNomeMunicipio = woERP.dbADO.ValorCampoString($"Select dbo.csfNomeMunicipio('{wsCodigoMunicipio}',{woRowNF("CodCidadePrestacaoServico")},'{woRowNF("Estado")}')")
            Else
                wsCodigoMunicipio = woRowEmpresa("IBGE_Cidade").ToString
                wsNomeMunicipio = woRowEmpresa("Cidade").ToString
            End If
        Else
            If MFEmpty(woRowNF("CodMunicipioPrestacaoServico").ToString) Then
                If woRowNF("NaturezadaOperacao").ToString = "2" Then
                    wsCodigoMunicipio = woRowNF("CodigoMunicipio").ToString
                    wsNomeMunicipio = woRowNF("Cidade").ToString
                Else
                    wsCodigoMunicipio = woRowEmpresa("IBGE_Cidade").ToString
                    wsNomeMunicipio = woRowEmpresa("Cidade").ToString
                End If
            Else
                If woRowNF("CodMunicipioPrestacaoServico").ToString <> woRowEmpresa("IBGE_Cidade").ToString Then
                    wsCodigoMunicipio = woRowNF("CodMunicipioPrestacaoServico").ToString
                    If wsCodigoMunicipio <> woRowNF("CodigoMunicipio").ToString Then
                        wsNomeMunicipio = woERP.dbADO.ValorCampoString($"Select dbo.csfNomeMunicipio('{wsCodigoMunicipio}',{woRowNF("CodCidadePrestacaoServico")},'{woRowNF("Estado")}')")
                    Else
                        wsNomeMunicipio = woERP.dbADO.ValorCampoString($"Select dbo.csfNomeMunicipio('{woRowNF("CodigoMunicipio")}',{woRowNF("CodCidadePrestacaoServico")},'{woRowNF("Estado")}')")
                    End If
                    If woRowNF("NaturezadaOperacao").ToString = "2" Then
                        wsCodigoMunicipio = woRowNF("CodigoMunicipio").ToString
                        wsNomeMunicipio = woRowNF("Cidade").ToString
                    Else
                        wsCodigoMunicipio = woRowEmpresa("IBGE_Cidade").ToString
                        wsNomeMunicipio = woRowEmpresa("Cidade").ToString
                    End If
                Else
                    wsCodigoMunicipio = woRowEmpresa("IBGE_Cidade").ToString
                    wsNomeMunicipio = woRowEmpresa("Cidade").ToString
                End If
                If woNFSe.CidadeNFSe = tpCidade.Leopoldina OrElse woNFSe.CidadeNFSe = tpCidade.Cataguases Then
                    Me.CidadePrestacaoServico = wsNomeMunicipio
                End If
            End If
        End If


        Me.CodMunicipioISSQN = wsCodigoMunicipio
        Me.NomeMunicipioISSQN = wsNomeMunicipio
        Me.NaturezaOperacao = woRowNF("NaturezadaOperacao").ToString
        Me.Exigibilidade = MFExigibilidade(Me.NaturezaOperacao)

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Baependi Then
            Me.DescricaoCNAE = MFDescricaoCNAE(If(woRowMEA IsNot Nothing, woRowMEA("CodCNAE"), ""), False)
            Me.CanhotoNFSe = "Confirmamos a execução do(s) serviço(s) pelo " & RazaoSocialPrestador & " discriminado(s) na NFS-e indicada ao lado"
            If woRowME IsNot Nothing AndAlso woERP.dbADO.ValorCampoBoolean("Select Conteudo from EmpresasConfiguracaoVariavel WITH (NOLOCK) where NomeVariavel = 'NFSe_ImprimirObsCampoProprio'", False) AndAlso Not MFEmpty(woRowNF("ObservacaoNF").ToString) Then
                Dim wsDescricaoProduto = woERP.dbADO.ValorCampoString($"Select top 1 DescricaoProduto from MovimentoEstoque WITH (NOLOCK) where numero='{woRowNF("Numero")}' and CodEmpresa={woRowNF("CodEmpresa")}")
                Me.DiscriminacaoServicos = wsDescricaoProduto
            Else
                Me.DiscriminacaoServicos = If(woRowME IsNot Nothing, woRowME("DescricaoProduto").ToString.Trim, "SERVIÇO NÃO CONCLUÍDO - " + CDate(woRowNF("DataHoraNFeProtocoloCancelamento")).ToString("dd/MM/yyyy"))
            End If
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza Then
            Me.DescricaoCNAE = MFDescricaoCNAE(If(woRowMEA IsNot Nothing, woRowMEA("CodCNAE"), ""), False)
            Me.DiscriminacaoServicos = If(woRowME IsNot Nothing, MFDiscriminacaoServicos(woRowME("DescricaoProduto").ToString, woRowNF, woRowMEA("CodCNAE").ToString), "SERVIÇO NÃO CONCLUÍDO - " + CDate(woRowNF("DataHoraNFeProtocoloCancelamento")).ToString("dd/MM/yyyy"))
        Else
            Me.DiscriminacaoServicos = If(woRowME IsNot Nothing, MFDiscriminacaoServicos(woRowME("DescricaoProduto").ToString, woRowNF, woRowMEA("CodCNAE").ToString), "SERVIÇO NÃO CONCLUÍDO - " + CDate(woRowNF("DataHoraNFeProtocoloCancelamento")).ToString("dd/MM/yyyy"))
        End If
        Me.ValorServicos = MFVal(woRowNF("ValorNota").ToString)
        Me.BaseCalculo = MFVal(woRowNF("Base_ISS").ToString)
        Me.Aliquota = MFVal(woRowNF("Aliquota").ToString)
        Me.ValorIss = MFVal(woRowNF("Valor_ISS").ToString)
        Me.ValorIssRetido = MFVal(woRowNF("ValorISSRetido").ToString)
        Me.ValorDeducoes = MFVal(woRowNF("ValorOutasRetencoes").ToString)

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Baependi Then
            Me.DescontoCondicionado = MFVal(woRowNF("ValorDescontoCondicionado").ToString) + MFVal(woRowNF("DescontoIncondicionado").ToString)
        Else
            Me.DescontoIncondicionado = MFVal(woRowNF("DescontoIncondicionado").ToString)
            Me.DescontoCondicionado = MFVal(woRowNF("ValorDescontoCondicionado").ToString)
        End If

        Me.Acrescimo = MFVal(woRowNF("ValorAcrescimo").ToString)

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = tpCidade.Cataguases Then
            If MFVal(ValorIssRetido) > 0 Then
                Me.ValorIss = 0
            End If
        End If

        If MFVal(woRowNF("ValorPIS").ToString) > 0 Then
            Me.ValorPis = MFVal(woRowNF("ValorPIS").ToString)
            ''RDM 730225-Emmnauel. Comentado por erro com merge da RDM 1060282
            ''Me.AliquotaPis = MFVal(woRowNF("AliquotaPis").ToString)
        Else
            Me.ValorPis = 0
            Me.AliquotaPis = 0
        End If

        If MFVal(woRowNF("ValorCOFINS").ToString) > 0 Then
            Me.ValorCofins = MFVal(woRowNF("ValorCOFINS").ToString)
            ''RDM 730225-Emmnauel. Comentado por erro com merge da RDM 1060282
            ''Me.AliquotaCofins = MFVal(woRowNF("AliquotaCofins").ToString)
        Else
            Me.ValorCofins = 0
            Me.AliquotaCofins = 0
        End If

        If MFVal(woRowNF("ValorIRRF").ToString) > 0 Then
            Me.ValorIr = MFVal(woRowNF("ValorIRRF").ToString)
            ''RDM 730225-Emmnauel. Comentado por erro com merge da RDM 1060282
            ''Me.AliquotaIRRF = MFVal(woRowNF("AliquotaIRRF").ToString)
        Else
            Me.ValorIr = 0
            Me.AliquotaIRRF = 0
        End If

        If MFVal(woRowNF("ValorCsll").ToString) > 0 Then
            Me.ValorCsll = MFVal(woRowNF("ValorCsll").ToString)
            ''RDM 730225-Emmnauel. Comentado por erro com merge da RDM 1060282
            ''Me.AliquotaCSLL = MFVal(woRowNF("AliquotaCSLL").ToString)
        Else
            Me.ValorCsll = 0
            Me.AliquotaCSLL = 0
        End If

        If MFVal(woRowNF("ValorInss").ToString) > 0 Then
            Me.ValorInss = MFVal(woRowNF("ValorInss").ToString)
            ''RDM 730225-Emmnauel. Comentado por erro com merge da RDM 1060282
            ''Me.AliquotaINSS = MFVal(woRowNF("AliquotaINSS").ToString)
        Else
            Me.ValorInss = 0
            Me.AliquotaINSS = 0
        End If

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
            Dim wiIndice As Integer = 0
            woFaturas = Faturas.ListaFatura

            For Each woRow In woDS.Tables(CNT_TB_A_RECEBER).Rows
                If wiIndice > 5 Then Exit For
                woFaturas(wiIndice).Numero = woRow("Numero")
                woFaturas(wiIndice).DataVencimento = FormatDateTime(woRow("DataVencimento"), DateFormat.ShortDate)
                woFaturas(wiIndice).Valor = MFFormatarMoeda(woRow("Valor"), 2)
                wiIndice += 1
            Next
        End If

        If Not MFEmpty(woRowNF("MsgPadrao").ToString()) Then
            wsMsgPadrao = woRowNF("MsgPadrao").ToString()
        End If

        Dim wbCodVendedor As Boolean = woERP.dbADO.ValorCampoBoolean("Select Conteudo from EmpresasConfiguracaoVariavel WITH (NOLOCK) where NomeVariavel = 'NFSe_ImprimirCodVendedorObs'", False)
        Dim wbNomeVendedor As Boolean = woERP.dbADO.ValorCampoBoolean("Select Conteudo from EmpresasConfiguracaoVariavel WITH (NOLOCK) where NomeVariavel = 'NFSe_ImprimirNomeVendedorObs'", False)
        Dim wbImprimirParcela As Boolean = woERP.dbADO.ValorCampoBoolean("Select Conteudo from EmpresasConfiguracaoVariavel WITH (NOLOCK) where NomeVariavel = 'NFSe_ImprimirDescricaoParcelas'", False)
        Dim wsObsDescricaoParcela As String = woERP.dbADO.ValorCampoString($"Select dbo.csfNotaSaidaDescricaoParcelas('{woRowNF("Numero")}',{pCodEmpresa})")

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = tpCidade.Cataguases Then
            If wbCodVendedor Then
                If wbNomeVendedor Then
                    Me.ObsNf = $"Vendedor: {woRowNF("Codvendedor")}- {woRowNF("NomeVendedor")}{vbCrLf}"
                Else
                    Me.ObsNf = $"Código vendedor: {woRowNF("Codvendedor")}{vbCrLf}"
                End If
            End If
            If wbImprimirParcela Then
                If Not MFEmpty(wsObsDescricaoParcela) Then
                    Me.ObsNf &= wsObsDescricaoParcela & vbCrLf & vbCrLf
                End If
            End If
            If woERP.dbADO.ValorCampoBoolean("Select Conteudo from EmpresasConfiguracaoVariavel WITH (NOLOCK) where NomeVariavel = 'NFSe_ImprimirObsCampoProprio'", False) AndAlso Not MFEmpty(woRowNF("ObservacaoNF").ToString) Then
                wObsNota &= woRowNF("ObservacaoNF").ToString & vbCrLf & vbCrLf
                wObsNota &= wsMsgPadrao & vbCrLf & vbCrLf
                Me.ObsNf &= wObsNota
            Else
                If Not MFEmpty(wsMsgPadrao) Then
                    Me.ObsNf = wsMsgPadrao & vbCrLf & vbCrLf
                ElseIf Not wbCodVendedor AndAlso Not wbImprimirParcela Then
                    Me.ObsNf = String.Empty
                End If
            End If
        Else
            If wbCodVendedor Then
                If wbNomeVendedor Then
                    wObsNota = $"Vendedor: {woRowNF("Codvendedor")}- {woRowNF("NomeVendedor")}{vbCrLf}"
                Else
                    wObsNota = $"Código vendedor: {woRowNF("Codvendedor")}{vbCrLf}"
                End If
            End If
            If woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.TresRios Then
                If wbImprimirParcela Then
                    If Not MFEmpty(wsObsDescricaoParcela) Then
                        wObsNota &= wsObsDescricaoParcela & vbCrLf & vbCrLf
                    End If
                End If
            End If
            If woERP.dbADO.ValorCampoBoolean("Select Conteudo from EmpresasConfiguracaoVariavel WITH (NOLOCK) where NomeVariavel = 'NFSe_ImprimirObsCampoProprio'", False) AndAlso Not MFEmpty(woRowNF("ObservacaoNF").ToString) Then
                wObsNota &= woRowNF("ObservacaoNF").ToString()
            End If
        End If

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = tpCidade.Cataguases Then
            Me.DescricaoRPS = "Nº " & woRowNF("NumeroRPS").ToString & ", emitido em " & Me.DataEmissao
        End If
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza OrElse woNFSe.CidadeNFSe = tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = tpCidade.Baependi Then
            Me.DescricaoRPS = woRowNF("NumeroRPS").ToString
        End If

        Me.OutrasRetencoes = MFVal(woRowNF("ValorOutasRetencoes").ToString)
        Me.OutrasInformacoes = ""

        wsMensagensProduto = woERP.dbADO.ValorCampoString($"Exec dbo.CsspMensagensProduto '{pNumero}', {pCodEmpresa}, '{woRowNF("CodCliente").ToString}', 'S'")
        If woNFSe.TipoAmbienteNFSe = CEOSoftware.ERP.NFe.EFD.tpTipoAmbiente.Homologação Then
            If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.RioDeJaneiro Then
                Me.OutrasInformacoes &= "-Esta NFS-e foi emitida com respaldo na Lei nº 5.098 de 15/10/2009 e no Decreto nº 32.250 de 11/05/2010" & vbCrLf
                Me.OutrasInformacoes &= wsMsgPadrao & vbCrLf
                Me.OutrasInformacoes &= "-Data de vencimento do ISS desta NFS-e: " & "10" & Format(Me.DataEmissao.AddMonths(1), "MM/yyyy") & "." & vbCrLf
                Me.OutrasInformacoes &= "-Esta NFS-e não gera crédito para abatimento no IPTU" & vbCrLf
                Me.OutrasInformacoes &= CNT_MSG_HOMOLOGACAO & vbCrLf
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.NovaFriburgo Then
                Me.OutrasInformacoes &= "Tributos Aprox.R$ " & MFFormatarMoeda(MFVal(woRowNF("TotalImpostoDestacado").ToString)) & " (" & MFFormatarMoeda(MFDividir((MFVal(woRowNF("TotalImpostoDestacado").ToString) * 100), MFVal(woRowNF("ValorNota").ToString))) & "%)" & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= wsMsgPadrao & vbCrLf
                Me.OutrasInformacoes &= CNT_MSG_HOMOLOGACAO & vbCrLf
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora Then
                Me.OutrasInformacoes &= "Esta NFS-e foi emitida com fundamento no Decreto Municipal nº 6.157/2012" & vbCrLf
                Me.OutrasInformacoes &= CNT_MSG_HOMOLOGACAO & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= " NFS-e emitida com base na Lei de Transparência Fiscal nº 12.471/2012. Valor aproximado dos tributos: R$ " & MFFormatarMoeda(MFVal(woRowNF("TotalImpostoDestacado").ToString)) & " (" & MFFormatarMoeda(MFDividir((MFVal(woRowNF("TotalImpostoDestacado").ToString) * 100), MFVal(woRowNF("ValorNota").ToString))) & "%). Fonte: IBPT." & vbCrLf
                If Not MFEmpty(woRowNF("CodMunicipioPrestacaoServico").ToString) Then
                    Me.OutrasInformacoes &= $"Município da prestação do serviço: {MFCidadeEstadoPrestadorNFSe(False, woRowNF)}" & vbCrLf
                End If
                Me.OutrasInformacoes &= "Consulte a autenticidade desta nota fiscal no portal da NFS-e de Prefeitura de Juiz de Fora (http://nfse.pjf.mg.gov.br/VerificarAutenticidade) Nota Fiscal emitida via: Web Service."
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina Then
                Me.OutrasInformacoes &= "ATENÇÃO!" & vbCrLf
                Me.OutrasInformacoes &= CNT_MSG_HOMOLOGACAO & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= wsMsgPadrao & vbCrLf
                Me.OutrasInformacoes &= wObsNota & vbCrLf
                Me.OutrasInformacoes &= "Valor aproximado dos tributos: R$ " & MFFormatarMoeda(MFVal(woRowNF("TotalImpostoDestacado").ToString)) & " (" & MFFormatarMoeda(MFDividir((MFVal(woRowNF("TotalImpostoDestacado").ToString) * 100), MFVal(woRowNF("ValorNota").ToString))) & "%). Valor aproximado correspondente à totalidade dos tributos federais, estaduais e munícipais com base na Lei nº 12.741/2012. Fonte IBPT." & vbCrLf
                Me.OutrasInformacoes &= "Esta NFS-e foi emitida com respaldo na Lei nº 3.135"
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
                Me.OutrasInformacoes = $"NFS-e {pNumero}" & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= CNT_MSG_HOMOLOGACAO & vbCrLf
                Me.OutrasInformacoes &= wsMsgPadrao & vbCrLf
                Me.OutrasInformacoes &= wObsNota & vbCrLf
                If Not MFEmpty(woRowNF("CodMunicipioPrestacaoServico").ToString) Then
                    Me.OutrasInformacoes &= $"ISSQN DEVIDO NO MUNICÍPIO DE {MFCidadeEstadoPrestadorNFSe(True)}" & vbCrLf
                Else
                    Me.OutrasInformacoes &= "ISSQN DEVIDO NO MUNICÍPIO DE TRÊS RIOS / RJ" & vbCrLf
                End If
                Me.OutrasInformacoes &= "NOTA FISCAL ELETRÔNICA DE SERVIÇOS PADRONIZADA CONFORME LEI MUNICIPAL N/3.461 DE 22 DE NOVEMBRO DE 2.010." & vbCrLf & vbCrLf
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
                Me.OutrasInformacoes = $"ISS Retido: {If(ValorIssRetido > 0, "SIM(X) NÂO()", "SIM() NÂO(X)")}" & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= "Valor aproximado dos tributos: R$ " & MFFormatarMoeda(MFVal(woRowNF("TotalImpostoDestacado").ToString)) & " (" & MFFormatarMoeda(MFDividir((MFVal(woRowNF("TotalImpostoDestacado").ToString) * 100), MFVal(woRowNF("ValorNota").ToString))) & "%). Valor aproximado correspondente à totalidade dos tributos federais, estaduais e munícipais com base na Lei nº 12.741/2012. Fonte IBPT." & vbCrLf
                Me.OutrasInformacoes &= "Esta NFS-e foi emitida com respaldo na Lei nº 4.888 de 30 de setembro de 2022 e no Decreto nº 5.714/2022 de 27 de dezembro de 2022" & vbCrLf
                Me.OutrasInformacoes &= "O recolhimento do imposto ISSQN de contribuintes enquadrados como Simples Nacional/MEI deverá ser efetivado através dos canais competentes." & vbCrLf
            Else
                Me.OutrasInformacoes = CNT_MSG_HOMOLOGACAO & vbCrLf
            End If
            If Not (Trim(wsMensagensProduto) = "") Then
                Me.OutrasInformacoes &= wsMensagensProduto
            End If
        Else
            If Not (Trim(wsMensagensProduto) = "") Then
                Me.OutrasInformacoes &= wsMensagensProduto
            End If
            If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.RioDeJaneiro Then
                Me.OutrasInformacoes &= "-Esta NFS-e foi emitida com respaldo na Lei nº 5.098 de 15/10/2009 e no Decreto nº 32.250 de 11/05/2010" & vbCrLf
                Me.OutrasInformacoes &= wsMsgPadrao & vbCrLf
                Me.OutrasInformacoes &= "-Data de vencimento do ISS desta NFS-e: " & "10" & Format(Me.DataEmissao.AddMonths(1), "MM/yyyy") & "." & vbCrLf
                Me.OutrasInformacoes &= "-Esta NFS-e não gera crédito para abatimento no IPTU" & vbCrLf
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.NovaFriburgo Then
                Me.OutrasInformacoes &= "Tributos Aprox.R$ " & MFFormatarMoeda(MFVal(woRowNF("TotalImpostoDestacado").ToString)) & " (" & MFFormatarMoeda(MFDividir((MFVal(woRowNF("TotalImpostoDestacado").ToString) * 100), MFVal(woRowNF("ValorNota").ToString))) & "%)"
                Me.OutrasInformacoes &= "- Esta NFS-e foi emitida com respaldo na Lei Complementar Federal nº 101, de 04/05/2000 e no DECRETO Nº 59, de 04 de março de 2010" & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= wsMsgPadrao & vbCrLf
                Me.OutrasInformacoes &= "- Data de vencimento do ISS desta NFS-e: " & "10" & Format(Me.DataEmissao.AddMonths(1), "MM/yyyy") & "." & vbCrLf
                Me.OutrasInformacoes &= "- Esta NFS-e substitui o RPS Nº " & woRowNF("NumeroRPS").ToString & " Série " & woRowConfig("NFSe_SerieNFSe").ToString & ", emitido em " & Format(Me.DataEmissao, "dd/MM/yyyy") & "."
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Petropolis Then
                Me.OutrasInformacoes &= "- Esta NFS-e foi emitida com respaldo na Lei nº 6.307, de 02 de Dezembro de 2005 e no DECRETO Nº 064, de 30 de Abril de 2013;" & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= wsMsgPadrao & vbCrLf
                Me.OutrasInformacoes &= "- As Retenções de Tributos e contribuições federais deverão ser efetuados na forma da Lei 10.833/2003 e Lei 8.212/1991, e alterações posteriores." & vbCrLf
                Me.OutrasInformacoes &= "- Serviço de Defesa ao Consumidor = PROCON - Petrópolis - Rua da Imperatriz 242 - Centro" & vbCrLf
                Me.OutrasInformacoes &= " TELEFONE - (24) 2246-8469, 2246-8471, 2246-8474, 2246-8475, 2246-8476, 2246-8477" & vbCrLf
                Me.OutrasInformacoes &= " Email: Procon@petropolis.rj.gov.br"
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina Then
                Me.OutrasInformacoes &= "Valor aproximado dos tributos: R$ " & MFFormatarMoeda(MFVal(woRowNF("TotalImpostoDestacado").ToString)) & " (" & MFFormatarMoeda(MFDividir((MFVal(woRowNF("TotalImpostoDestacado").ToString) * 100), MFVal(woRowNF("ValorNota").ToString))) & "%). Valor aproximado correspondente à totalidade dos tributos federais, estaduais e munícipais com base na Lei nº 12.741/2012. Fonte IBPT." & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= wsMsgPadrao & vbCrLf
                Me.OutrasInformacoes &= wObsNota & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= "Esta NFS-e foi emitida com respaldo na Lei nº 3.135"
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora Then
                Me.OutrasInformacoes &= "Esta NFS-e foi emitida com fundamento no Decreto Municipal nº 6.157/2012" & vbCrLf
                Me.OutrasInformacoes &= " NFS-e emitida com base na Lei de Transparência Fiscal nº 12.471/2012. Valor aproximado dos tributos: R$ " & MFFormatarMoeda(MFVal(woRowNF("TotalImpostoDestacado").ToString)) & " (" & MFFormatarMoeda(MFDividir((MFVal(woRowNF("TotalImpostoDestacado").ToString) * 100), MFVal(woRowNF("ValorNota").ToString))) & "%). Fonte: IBPT." & vbCrLf
                If Not MFEmpty(woRowNF("CodMunicipioPrestacaoServico").ToString) Then
                    Me.OutrasInformacoes &= $"Município da prestação do serviço: {MFCidadeEstadoPrestadorNFSe(False, woRowNF)}" & vbCrLf
                End If
                Me.OutrasInformacoes &= "Consulte a autenticidade desta nota fiscal no portal da NFS-e de Prefeitura de Juiz de Fora (http://nfse.pjf.mg.gov.br/VerificarAutenticidade) Nota Fiscal emitida via: Web Service."
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
                Me.OutrasInformacoes = $"ISS Retido {If(ValorIssRetido > 0, "SIM(X) NÂO()", "SIM() NÂO(X)")}" & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= "Valor aproximado dos tributos: R$ " & MFFormatarMoeda(MFVal(woRowNF("TotalImpostoDestacado").ToString)) & " (" & MFFormatarMoeda(MFDividir((MFVal(woRowNF("TotalImpostoDestacado").ToString) * 100), MFVal(woRowNF("ValorNota").ToString))) & "%). Valor aproximado correspondente à totalidade dos tributos federais, estaduais e munícipais com base na Lei nº 12.741/2012. Fonte IBPT." & vbCrLf
                Me.OutrasInformacoes &= "Esta NFS-e foi emitida com respaldo na Lei nº 4.888 de 30 de setembro de 2022 e no Decreto nº 5.714/2022 de 27 de dezembro de 2022" & vbCrLf
                Me.OutrasInformacoes &= "O recolhimento do imposto ISSQN de contribuintes enquadrados como Simples Nacional/MEI deverá ser efetivado através dos canais competentes." & vbCrLf
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
                Me.OutrasInformacoes = $"NFS-e {pNumero}" & vbCrLf & vbCrLf
                If Not MFEmpty(woRowNF("CodMunicipioPrestacaoServico").ToString) Then
                    Me.OutrasInformacoes &= $"ISSQN DEVIDO NO MUNICÍPIO DE {MFCidadeEstadoPrestadorNFSe(True)}" & vbCrLf
                Else
                    Me.OutrasInformacoes &= "ISSQN DEVIDO NO MUNICÍPIO DE TRÊS RIOS / RJ" & vbCrLf
                End If
                Me.OutrasInformacoes &= wsMsgPadrao & vbCrLf
                Me.OutrasInformacoes &= wObsNota & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= " NOTA FISCAL ELETRÔNICA DE SERVIÇOS PADRONIZADA CONFORME LEI MUNICIPAL N/3.461 DE 22 DE NOVEMBRO DE 2.010." & vbCrLf & vbCrLf
                Me.OutrasInformacoes &= " *Para verificação da autenticidade desta NFS-e acesse:  www1.primaxonline.com.br/issqn/nfea/" & vbCrLf
            End If
        End If

        Me.NotaCanceladaNS = CBool(If(woRowNF("Situacao").ToString = "C", True, False))

        Select Case woNFSe.CidadeNFSe
            Case NFe.EFD.tpCidade.BeloHorizonte
                Me.LogoPrefeitura = woRowConfig("NFSe_LogotipoPrefeituraNFSe").ToString
                Me.TituloRodape = If(woRowConfig("NFSe_TituloRodapeNFSe").ToString.Trim = "", "Prefeitura de Belo Horizonte - Secretaria Municipal de Finanças", woRowConfig("NFSe_TituloRodapeNFSe").ToString.Trim)
                Me.TextoRodape = If(woRowConfig("NFSe_TextoRodapeNFSe").ToString.Trim = "", "Rua Espírito Santo, 605 - 2º andar - Centro - Belo Horizonte - MG - CEP: 30160-919" & vbCrLf & "Telefone (32) 3690-7563 / 3690-7074 - Atendimento de 14:00 às 18:00", woRowConfig("NFSe_TextoRodapeNFSe").ToString.Trim)
            Case NFe.EFD.tpCidade.Leopoldina
                Me.TextoRodape = $"RECEBI(EMOS) DE {Me.RazaoSocialPrestador} O SERVIÇO CONSTANTE DA NFS-e DE NÚMERO {woRowNF("Numero")} E CÓDIGO DE VERIFICAÇÃO {CodigoVerificacao}." & vbCrLf
            Case NFe.EFD.tpCidade.Cataguases
                Me.TextoRodape = $"{woRowConfig("NFSe_TextoRodapeNFSe").ToString.Trim}{vbCrLf}Consulte a autenticidade das informações desta NFS-e no site http://nfse.cataguases.mg.gov.br ou por meio de aparelho com aplicativo para código QR."
            Case tpCidade.TresRios
                Me.LogoPrefeitura = woRowConfig("NFSe_LogotipoPrefeituraNFSe").ToString
        End Select

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora OrElse woNFSe.CidadeNFSe = tpCidade.Cataguases Then
            Me.TomadorQRCode = woRowNF("CGC_CPF").ToString
        Else
            Me.TomadorQRCode = woRowNF("CGC_CPF").ToString & " - " & woRowNF("NomeCliente").ToString
        End If
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Baependi Then
            Me.URLQRCode = woRowNF("QRCode")
        End If
        If woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.Fortaleza AndAlso woNFSe.CidadeNFSe <> tpCidade.RioDeJaneiro AndAlso woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.MatiasBarbosa AndAlso woNFSe.CidadeNFSe <> NFe.EFD.tpCidade.Baependi Then
            Me.CaminhoQRCode = MFQRCode(woRowNF("Numero"),
                                    woRowNF("DataEmissao").ToString,
                                    woRowNF("NFeRecibo").ToString,
                                    woRowEmpresa("Cnpj").ToString,
                                    woRowEmpresa("Cnpj").ToString,
                                    Me.TomadorQRCode,
                                    woRowNF("ValorNota"),
                                    woRowNF("Valor_ISS"),
                                    woRowNF("NFeProtocolo"),
                                    woRowNF("NFeChaveAcesso"))
        End If

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina Then
            Me.CodMunicipioTomador = woRowNF("CodigoMunicipio")
        End If

        Return True
    End Function
    Private Function MFDiscriminacaoServicos(ByVal psDescricaoServico As String, ByVal poNota As DataRow, ByVal psCodCNAE As Integer) As String
        Dim wsDescricao As String = ""
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.NovaFriburgo Then
            wsDescricao = psDescricaoServico & vbCrLf & vbCrLf
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina Then
            wsDescricao = psDescricaoServico
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            Dim wsDescricaoCNAE As String
            wsDescricaoCNAE = MFDescricaoCNAE(If(poNota IsNot Nothing, psCodCNAE, ""), True)
            wsDescricao = $"Código CNAE: {wsDescricaoCNAE}Código do Serviço: {ItemListaServico}{vbCrLf}{Me.NomeItemListaServico}{vbCrLf}{vbCrLf}{poNota("ObservacaoNF").ToString}"
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.RioDeJaneiro Then
            wsDescricao = psDescricaoServico
        Else
            wsDescricao = psDescricaoServico & vbCrLf & vbCrLf
            wsDescricao &= "Tributos Aprox.R$ " & MFFormatarMoeda(MFVal(poNota("TotalImpostoDestacado").ToString))
            If MFVal(poNota("TotalImpostoDestacado").ToString) > 0 Then
                wsDescricao &= " (" & MFFormatarMoeda(MFDividir((MFVal(poNota("TotalImpostoDestacado").ToString) * 100), MFVal(poNota("ValorNota").ToString))) & "%)"
                If poNota("FonteIBPT") Then
                    wsDescricao &= " Fonte: IBPT"
                End If
            End If
        End If
        Return wsDescricao
    End Function
    Private Function MFNumeroNFSe(Optional psNumero As String = "", Optional pDate As Date = csDataVazia) As String
        Dim wsNumero As String = String.Empty
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.BeloHorizonte Then
            Dim wsAno = Microsoft.VisualBasic.Left(Me.NFSeChaveAcesso, 4)
            Dim wsChave = Me.NFSeChaveAcesso.Replace(wsAno, "")
            wsNumero = "Nº: " & wsAno & "/" & CInt(wsChave).ToString
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.RioDeJaneiro Then
            If Not MFEmpty(NFSeChaveAcesso) Then
                wsNumero = Format(CInt(Me.NFSeChaveAcesso), "0000000")
            End If
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.NovaFriburgo Then
            wsNumero = Me.NFSeChaveAcesso
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
            wsNumero = MFStrZero(Me.NFSeChaveAcesso, 8)
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Petropolis Then
            wsNumero = MFSomenteNumero(Me.NFSeChaveAcesso) & "/NFE"
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina Then
            wsNumero = MFSomenteNumero(Me.NFSeChaveAcesso)
        ElseIf woNFSe.CidadeNFSe = tpCidade.Cataguases Then

        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora Then
            If Not MFEmpty(NFSeChaveAcesso) Then
                If Not MFEmpty(psNumero) Then
                    Dim wddata As Date = Date.Parse(pDate)
                    Dim wiAno As Integer = wddata.Year
                    Dim wsAnoChaveAcesso As String = Me.NFSeChaveAcesso.Substring(2, 2)
                    Dim wsAnoNumeroNota As String = psNumero.Substring(0, 2)
                    If wsAnoNumeroNota = wsAnoChaveAcesso Then
                        wsNumero = MFVal(Me.NFSeChaveAcesso)
                    Else
                        Dim wsNumeroChaveAcesso As String = Me.NFSeChaveAcesso.Substring(4, 11)
                        wsNumero = $"{wiAno.ToString.Substring(0, 2)}{wsAnoNumeroNota}{wsNumeroChaveAcesso}"
                    End If
                Else
                    wsNumero = Me.NFSeChaveAcesso
                End If
            Else
                wsNumero = psNumero
            End If
        ElseIf woNFSe.CidadeNFSe = tpCidade.Fortaleza Then
            wsNumero = Me.NFSeChaveAcesso
        ElseIf woNFSe.CidadeNFSe = tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = tpCidade.Baependi Then
            If Not MFEmpty(Me.NFSeChaveAcesso) Then
                Dim wsAno As String = Me.NFSeChaveAcesso.Substring(0, 4)
                Dim wsMes As Integer = CInt(Me.NFSeChaveAcesso.Substring(Me.NFSeChaveAcesso.Length - 2))
                wsNumero = $"{wsMes}/{wsAno}"
            Else
                wsNumero = psNumero
            End If
        End If
        Return wsNumero
    End Function
    Private Function MFFormatarDataCompetencia(ByVal pDate As Date) As String
        Dim wddata As Date = Date.Parse(pDate)
        Dim wiMes As Integer = wddata.Month
        Dim wiAno As Integer = wddata.Year
        Dim wsResultado As String = $"{wiMes}/{wiAno}"
        Return wsResultado
    End Function
    Private Function MFCidadeEstadoPrestadorNFSe(Optional pDanfe As Boolean = False, Optional pwdRow As DataRow = Nothing) As String
        Dim wsCidadeEstado As String = String.Empty

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora Then
            If pwdRow Is Nothing Then
                If pDanfe Then
                    wsCidadeEstado = Me.CidadePrestador & " / " & Me.EstadoPrestador
                Else
                    wsCidadeEstado = Me.CidadePrestador & " - " & Me.EstadoPrestador
                End If
            Else
                If pwdRow("CodMunicipioPrestacaoServico").ToString = pwdRow("CodigoMunicipio").ToString Then
                    wsCidadeEstado = Me.CidadeTomador & " - " & Me.EstadoTomador
                Else
                    wsCidadeEstado = Me.CidadePrestador & " - " & Me.EstadoPrestador
                End If
            End If
        Else
            If pDanfe Then
                wsCidadeEstado = Me.CidadePrestador & " / " & Me.EstadoPrestador
            Else
                wsCidadeEstado = Me.CidadePrestador & " - " & Me.EstadoPrestador
            End If
        End If
        Return wsCidadeEstado
    End Function
    Private Function MFCidadeEstadoTomadorNFSe() As String
        Dim wsCidadeEstado As String = String.Empty
        wsCidadeEstado = Me.CidadeTomador & " - " & Me.EstadoTomador
        Return wsCidadeEstado
    End Function
    'modelo de impressão JF/BH
    Private Function MFImprimirRPSJF_BH(pExportarPDF As Boolean, pExibirReport As Boolean, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        Dim woXrRps As New xrRPSJF

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora Then
            woXrRps.gfJuizDeFora.Visible = True
            Me.MFPreencherControle(woXrRps.gfJuizDeFora.Controls, waCampos, waValores)
        ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.BeloHorizonte Then
            woXrRps.gfBeloHorizonte.Visible = True
            Me.MFPreencherControle(woXrRps.gfBeloHorizonte.Controls, waCampos, waValores)
        End If

        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        Else
            If pImprimir Then
                If Not MFEmpty(pNomeImpressora) Then
                    woXrRps.Print(pNomeImpressora)
                Else
                    woXrRps.Print()
                End If
            ElseIf Not pbSomenteExportar Then
                woXrRps.ShowPreview()
            End If
        End If

        Return True
    End Function
    'Modelo de impressão RJ
    Private Function MFImprimirRPSRJ(pExportarPDF As Boolean, pExibirReport As Boolean, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("DataEmissao")
        waCampos.Add("CodigoVerificacao")

        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        waValores.Add(MFNumeroNFSe())
        waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy"))
        waValores.Add(Me.CodigoVerificacao)

        Dim woXrRps As New xrRPSRJ
        woXrRps.ghRioDeJaneiro.Visible = True
        Me.MFPreencherControle(woXrRps.ghRioDeJaneiro.Controls, waCampos, waValores)
        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        Else
            If pImprimir Then
                If Not MFEmpty(pNomeImpressora) Then
                    woXrRps.Print(pNomeImpressora)
                Else
                    woXrRps.Print()
                End If
            ElseIf Not pbSomenteExportar Then
                woXrRps.ShowPreview()
            End If
        End If

        Return True
    End Function
    'Modelo de impressão Nova Friburgo
    Private Function MFImprimirRPSNF(pExportarPDF As Boolean, pExibirReport As Boolean, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("DataEmissao")
        waCampos.Add("CodigoVerificacao")
        waCampos.Add("NaturezaOperacao")
        waCampos.Add("DataCompetencia")
        waCampos.Add("DataLiquidacao")
        waCampos.Add("CidadePrestador")
        waCampos.Add("RegimeEspecialTributacao")

        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        waValores.Add(MFNumeroNFSe())
        waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy ÀS " & Format(Me.HoraEmissao, "HH:mm")))
        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(MFNaturezaOperacao(Me.NaturezaOperacao))
        waValores.Add(Format(Me.DataCompetencia, "MM/yyyy"))
        waValores.Add(Format(Me.DataLiquidacao, "dd/MM/yyyy"))
        waValores.Add(MFCidadeEstadoPrestadorNFSe())
        waValores.Add(MFRegimeEspecialTributacao(CInt(Me.RegimeEspecialTributacao)))


        Dim woXrRps As New xrRPSNF
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.NovaFriburgo Then
            woXrRps.ghNovaFriburgo.Visible = True
            Me.MFPreencherControle(woXrRps.ghNovaFriburgo.Controls, waCampos, waValores)
        End If

        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        Else
            If pImprimir Then
                If Not MFEmpty(pNomeImpressora) Then
                    woXrRps.Print(pNomeImpressora)
                Else
                    woXrRps.Print()
                End If
            ElseIf Not pbSomenteExportar Then
                woXrRps.ShowPreview()
            End If
        End If

        Return True
    End Function
    'Modelo de impressão Três Rios
    Private Function MFImprimirRPSTR(pExportarPDF As Boolean, pExibirReport As Boolean, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waCampos.Add("NumeroNFSe")
        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("CodigoVerificacao")
        waCampos.Add("RazaoSocialTomador")
        waCampos.Add("DataCompetencia")
        waCampos.Add("DataLiquidacao")

        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        waValores.Add("N/" & MFNumeroNFSe())
        waValores.Add(MFNumeroNFSe())
        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(Me.RazaoSocialTomador)
        waValores.Add(Format(Me.DataCompetencia, "MM/yyyy"))
        waValores.Add(Format(Me.DataLiquidacao, "dd/MM/yyyy"))

        Dim woXrRps As New xrRPSTR
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then

            If Not MFEmpty(Me.LogoPrestador) AndAlso MFExisteArquivo(Me.LogoPrestador) Then
                woXrRps.xrLogoPrestador.Image = System.Drawing.Image.FromFile(Me.LogoPrestador)
            End If

            woXrRps.gfTresRios.Visible = True
            Me.MFPreencherControle(woXrRps.gfTresRios.Controls, waCampos, waValores)
        End If

        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        Else
            If pImprimir Then
                If Not MFEmpty(pNomeImpressora) Then
                    woXrRps.Print(pNomeImpressora)
                Else
                    woXrRps.Print()
                End If
            ElseIf Not pbSomenteExportar Then
                woXrRps.ShowPreview()
            End If
        End If

        Return True
    End Function
    'Modelo de impressão Petropolis
    Private Function MFImprimirRPSPetropolis(pExportarPDF As Boolean, pExibirReport As Boolean, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)
        Dim woXrRps As New xrRPSPetropolis

        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("DataEmissao")
        waCampos.Add("CodigoVerificacao")

        waValores.Add(MFNumeroNFSe())
        waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy ÀS " & Format(Me.HoraEmissao, "HH:mm")))
        waValores.Add(Me.CodigoVerificacao)

        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Petropolis Then
            woXrRps.ghPetropolis.Visible = True
            Me.MFPreencherControle(woXrRps.ghPetropolis.Controls, waCampos, waValores)
        End If

        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        Else
            If pImprimir Then
                If Not MFEmpty(pNomeImpressora) Then
                    woXrRps.Print(pNomeImpressora)
                Else
                    woXrRps.Print()
                End If
            ElseIf Not pbSomenteExportar Then
                woXrRps.ShowPreview()
            End If
        End If

        Return True
    End Function
    'modelo de impressão Cataguases
    Private Function MFImprimirRPSCataguases(pExportarPDF As Boolean, pExibirReport As Boolean, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("DataEmissao")
        waCampos.Add("CodigoVerificacao")
        waCampos.Add("NaturezaOperacao")
        waCampos.Add("DataCompetencia")
        waCampos.Add("DataLiquidacao")
        waCampos.Add("CidadePrestador")
        waCampos.Add("CidadePrestacaoServico")
        waCampos.Add("RegimeEspecialTributacao")
        waCampos.Add("DescricaoRPS")
        waCampos.Add("CaminhoQRCode")
        waCampos.Add("URLQRCode")

        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        waValores.Add(MFNumeroNFSe())
        waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy - " & Format(Me.HoraEmissao, "HH:mm")) & " hs")
        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(MFNaturezaOperacao(Me.NaturezaOperacao))
        waValores.Add(Format(Me.DataCompetencia, "MM/yyyy"))
        waValores.Add(Format(Me.DataLiquidacao, "dd/MM/yyyy"))
        waValores.Add(MFCidadeEstadoPrestadorNFSe())
        waValores.Add(Me.CidadePrestacaoServico)
        waValores.Add(Me.RegimeEspecialTributacao)
        waValores.Add(Me.DescricaoRPS)
        waValores.Add(Me.CaminhoQRCode)
        waValores.Add(Me.URLQRCode)

        Dim woXrRps As New xrRPSCataguases
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases Then
            woXrRps.ghCataguases.Visible = True
            Me.MFPreencherControle(woXrRps.ghCataguases.Controls, waCampos, waValores)

            woXrRps.rfCataguases.Visible = True
            Me.MFPreencherControle(woXrRps.rfCataguases.Controls, waCampos, waValores)
        End If

        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        ElseIf pImprimir Then
            If Not MFEmpty(pNomeImpressora) Then
                woXrRps.Print(pNomeImpressora)
            Else
                woXrRps.Print()
            End If
        ElseIf Not pbSomenteExportar Then
            woXrRps.ShowPreview()
        End If

        Return True
    End Function
    'modelo de impressão Leopoldina
    Private Function MFImprimirRPSLeopoldina(pExportarPDF As Boolean, pExibirReport As Boolean, ByVal pNumero As String, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("DataEmissao")
        waCampos.Add("CodigoVerificacao")
        waCampos.Add("NaturezaOperacao")
        waCampos.Add("DataCompetencia")
        waCampos.Add("DataLiquidacao")
        waCampos.Add("NomeMunicipioISSQN")
        waCampos.Add("CidadePrestador")
        waCampos.Add("CidadePrestacaoServico")
        waCampos.Add("RegimeEspecialTributacao")
        waCampos.Add("DescricaoRPS")
        waCampos.Add("CaminhoQRCode")
        waCampos.Add("URLQRCode")
        waCampos.Add("IncentivadorCultural")
        waCampos.Add("OptanteSimplesNacional")
        waCampos.Add("CEPTomador")
        waCampos.Add("CpfCnpjTomador")
        waCampos.Add("NFSeCodigoVerificacao")
        waCampos.Add("CodigoVerificacao")
        waCampos.Add("SerieFiscal")
        waCampos.Add("Autenticidade")


        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        waValores.Add(MFNumeroNFSe())
        waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy"))
        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(MFNaturezaOperacao(Me.NaturezaOperacao))
        waValores.Add(Format(Me.DataCompetencia, "dd/MM/yyyy"))
        waValores.Add(Format(Me.DataLiquidacao, "dd/MM/yyyy"))
        waValores.Add(Me.NomeMunicipioISSQN)
        waValores.Add(Me.CidadePrestador)
        waValores.Add(Me.CidadePrestacaoServico)
        waValores.Add(Me.RegimeEspecialTributacao)
        waValores.Add(Me.DescricaoRPS)
        waValores.Add(Me.CaminhoQRCode)
        waValores.Add(Me.URLQRCode)
        waValores.Add(Me.IncentivadorCultural)
        waValores.Add(Me.OptanteSimplesNacional)
        waValores.Add(Me.CEPTomador)
        waValores.Add(Me.CpfCnpjTomador)
        waValores.Add(Me.NFSeCodigoVerificacao)
        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(MFSeriefiscal(pNumero, woERP.Configuracao.Empresa.Codigo))

        Dim wsAutenticidade As String = "Para a certificação da autenticidade acesse https://leopoldina2-web.sigmix.net:443/issweb , menu consultas e informe os dados desta NFS-e"
        waValores.Add(wsAutenticidade)



        Dim woXrRps As New xrRPSLeopoldina2
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina Then
            woXrRps.ghLeopoldina.Visible = True
            Me.MFPreencherControle(woXrRps.ghLeopoldina.Controls, waCampos, waValores)

            woXrRps.rfLeopoldina.Visible = True
            Me.MFPreencherControle(woXrRps.rfLeopoldina.Controls, waCampos, waValores)
        End If

        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        ElseIf pImprimir Then
            If Not MFEmpty(pNomeImpressora) Then
                woXrRps.Print(pNomeImpressora)
            Else
                woXrRps.Print()
            End If
        ElseIf Not pbSomenteExportar Then
            woXrRps.ShowPreview()
        End If

        Return True
    End Function
    'modelo de impressão Matias barbosa
    Private Function MFImprimirRPSMatiasBarbosa(pExportarPDF As Boolean, pExibirReport As Boolean, ByVal pNumero As String, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("DataEmissao")
        waCampos.Add("CodigoVerificacao")
        waCampos.Add("NaturezaOperacao")
        waCampos.Add("DataCompetencia")
        waCampos.Add("DataLiquidacao")
        waCampos.Add("NomeMunicipioISSQN")
        waCampos.Add("CidadePrestador")
        waCampos.Add("CidadePrestacaoServico")
        waCampos.Add("RegimeEspecialTributacao")
        waCampos.Add("DescricaoRPS")
        waCampos.Add("CaminhoQRCode")
        waCampos.Add("URLQRCode")
        waCampos.Add("IncentivadorCultural")
        waCampos.Add("OptanteSimplesNacional")
        waCampos.Add("CEPTomador")
        waCampos.Add("CpfCnpjTomador")
        waCampos.Add("NFSeCodigoVerificacao")
        waCampos.Add("CodigoVerificacao")
        '  waCampos.Add("SerieFiscal")
        waCampos.Add("Autenticidade")


        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        waValores.Add(MFNumeroNFSe(pNumero))
        waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy"))
        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(MFNaturezaOperacao(Me.NaturezaOperacao))
        waValores.Add(MFFormatarDataCompetencia(Format(Me.DataCompetencia, "dd/MM/yyyy")))
        waValores.Add(Format(Me.DataLiquidacao, "dd/MM/yyyy"))
        waValores.Add(Me.NomeMunicipioISSQN)
        waValores.Add(Me.CidadePrestador)
        waValores.Add(Me.CidadePrestacaoServico)
        waValores.Add(Me.RegimeEspecialTributacao)
        waValores.Add(Me.DescricaoRPS)
        waValores.Add(Me.CaminhoQRCode)
        waValores.Add(Me.URLQRCode)
        waValores.Add(Me.IncentivadorCultural)
        waValores.Add(Me.OptanteSimplesNacional)
        waValores.Add(Me.CEPTomador)
        waValores.Add(Me.CpfCnpjTomador)
        waValores.Add(Me.NFSeCodigoVerificacao)
        waValores.Add(Me.CodigoVerificacao)
        ' waValores.Add(MFSeriefiscal(pNumero, woERP.Configuracao.Empresa.Codigo))

        Dim wsAutenticidade As String = "Verificação de Autenticidade: https://matiasbarbosamg.futurize-nfse.com.br/consultanfe.php"
        waValores.Add(wsAutenticidade)



        Dim woXrRps As New xrRPSMatiasBarbosa
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.MatiasBarbosa Then
            woXrRps.ghMatiasBarbosa.Visible = True
            Me.MFPreencherControle(woXrRps.ghMatiasBarbosa.Controls, waCampos, waValores)

            woXrRps.rfMatiasBarbosa.Visible = True
            Me.MFPreencherControle(woXrRps.rfMatiasBarbosa.Controls, waCampos, waValores)
        End If

        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        ElseIf pImprimir Then
            If Not MFEmpty(pNomeImpressora) Then
                woXrRps.Print(pNomeImpressora)
            Else
                woXrRps.Print()
            End If
        ElseIf Not pbSomenteExportar Then
            woXrRps.ShowPreview()
        End If

        Return True
    End Function
    'Novo modelo de impressão Juiz de Fora
    Private Function MFImprimirRPSJuizDeFora(pExportarPDF As Boolean, pExibirReport As Boolean, pNumero As String, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("DataEmissao")
        waCampos.Add("CodigoVerificacao")
        waCampos.Add("NaturezaOperacao")
        waCampos.Add("DataCompetencia")
        waCampos.Add("DataLiquidacao")
        waCampos.Add("CidadePrestador")
        waCampos.Add("RegimeEspecialTributacao")
        waCampos.Add("DescricaoRPS")
        waCampos.Add("CaminhoQRCode")
        waCampos.Add("URLQRCode")
        waCampos.Add("CanhotoNFSe")
        waCampos.Add("ObsNf")

        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        waValores.Add(MFNumeroNFSe(pNumero, Format(Me.DataCompetencia, "dd/MM/yyyy")))
        waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy - " & Format(Me.HoraEmissao, "HH:mm")) & " hs")
        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(MFNaturezaOperacao(MFVal(Me.NaturezaOperacao)))
        waValores.Add(Format(Me.DataCompetencia, "MM/yyyy"))
        waValores.Add(Format(Me.DataLiquidacao, "dd/MM/yyyy"))
        waValores.Add(MFCidadeEstadoPrestadorNFSe())
        waValores.Add(Me.RegimeEspecialTributacao)
        waValores.Add(Me.DescricaoRPS)
        waValores.Add(Me.CaminhoQRCode)
        waValores.Add(Me.URLQRCode)
        waValores.Add(Me.CanhotoNFSe)
        waValores.Add(Me.ObsNf)

        Me.NFSeChaveAcesso = MFNumeroNFSe(pNumero, Format(Me.DataCompetencia, "dd/MM/yyyy"))

        Dim woXrRps As New xrRPSJuizDeFora
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora Then
            woXrRps.ghJuizDeFora.Visible = True
            Me.MFPreencherControle(woXrRps.ghJuizDeFora.Controls, waCampos, waValores)

            woXrRps.rfJuizDeFora.Visible = True
            Me.MFPreencherControle(woXrRps.rfJuizDeFora.Controls, waCampos, waValores)

            If Not MFEmpty(Me.LogoPrestador) AndAlso MFExisteArquivo(Me.LogoPrestador) Then
                woXrRps.xrLogoPrestador.Image = System.Drawing.Image.FromFile(Me.LogoPrestador)
            Else
            End If
            Me.MFDataLiquidacao(woXrRps)
        End If

        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        Else
            If pImprimir Then
                If Not MFEmpty(pNomeImpressora) Then
                    woXrRps.Print(pNomeImpressora)
                Else
                    woXrRps.Print()
                End If
            ElseIf pExibirReport Then
                Process.Start(MFNomeArquivoPDF())
            End If
        End If

        Return True
    End Function
    Private Function MFImprimirRPSFortaleza(pExportarPDF As Boolean, pExibirReport As Boolean, ByVal pNumero As String, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("DataEmissao")
        waCampos.Add("CodigoVerificacao")
        waCampos.Add("NaturezaOperacao")
        waCampos.Add("DataCompetencia")
        waCampos.Add("DataLiquidacao")
        waCampos.Add("CidadePrestador")
        waCampos.Add("DescricaoRPS")
        waCampos.Add("URLQRCode")
        waCampos.Add("CanhotoNFSe")

        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        waValores.Add(MFNumeroNFSe())
        waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy - " & Format(Me.HoraEmissao, "HH:mm:ss")))
        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(MFNaturezaOperacao(MFVal(Me.NaturezaOperacao)))
        waValores.Add(Format(Me.DataCompetencia, "MM/yyyy"))
        waValores.Add(Format(Me.DataLiquidacao, "dd/MM/yyyy"))
        waValores.Add(MFCidadeEstadoPrestadorNFSe())
        waValores.Add(Me.DescricaoRPS)
        waValores.Add(Me.URLQRCode)
        waValores.Add(Me.CanhotoNFSe)
        Me.NFSeChaveAcesso = MFNumeroNFSe()
        waValores.Add(Me.NFSeChaveAcesso)

        Dim woXrRps As New xrRPSFortaleza
        If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Fortaleza Then
            woXrRps.ghFortaleza.Visible = True
            Me.MFPreencherControle(woXrRps.ghFortaleza.Controls, waCampos, waValores)

            woXrRps.rfFortaleza.Visible = True
            Me.MFPreencherControle(woXrRps.rfFortaleza.Controls, waCampos, waValores)
        End If

        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        ElseIf pImprimir Then
            If Not MFEmpty(pNomeImpressora) Then
                woXrRps.Print(pNomeImpressora)
            Else
                woXrRps.Print()
            End If
        ElseIf Not pbSomenteExportar Then
            woXrRps.ShowPreview()
        End If

        Return True
    End Function
    'modelo de impressão Baependi
    Private Function MFImprimirRPSBaependi(pExportarPDF As Boolean, pExibirReport As Boolean, ByVal pNumero As String, Optional pbSomenteExportar As Boolean = False, Optional ByRef pRelatorios As XtraReport = Nothing, Optional ByVal pImprimir As Boolean = False, Optional ByVal pNomeImpressora As String = "") As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("NFSe_LogotipoPrefeituraNFSe")
        waCampos.Add("NFSe_TituloRodapeNFSe")
        waCampos.Add("NFSe_TextoRodapeNFSe")

        waCampos.Add("NFSeChaveAcesso")
        waCampos.Add("DataEmissao")
        waCampos.Add("CodigoVerificacao")
        waCampos.Add("NaturezaOperacao")
        waCampos.Add("DataCompetencia")
        waCampos.Add("DataLiquidacao")
        waCampos.Add("NomeMunicipioISSQN")
        waCampos.Add("CidadePrestador")
        waCampos.Add("CidadePrestacaoServico")
        waCampos.Add("RegimeEspecialTributacao")
        waCampos.Add("DescricaoRPS")
        waCampos.Add("CaminhoQRCode")
        waCampos.Add("URLQRCode")
        waCampos.Add("IncentivadorCultural")
        waCampos.Add("OptanteSimplesNacional")
        waCampos.Add("CEPTomador")
        waCampos.Add("CpfCnpjTomador")
        waCampos.Add("NFSeCodigoVerificacao")
        waCampos.Add("CodigoVerificacao")
        '  waCampos.Add("SerieFiscal")
        waCampos.Add("Autenticidade")


        waValores.Add(Me.LogoPrefeitura)
        waValores.Add(Me.TituloRodape)
        waValores.Add(Me.TextoRodape)

        waValores.Add(MFNumeroNFSe(pNumero))
        waValores.Add(Format(Me.DataEmissao, "dd/MM/yyyy"))
        waValores.Add(Me.CodigoVerificacao)
        waValores.Add(MFNaturezaOperacao(Me.NaturezaOperacao))
        waValores.Add(MFFormatarDataCompetencia(Format(Me.DataCompetencia, "dd/MM/yyyy")))
        waValores.Add(Format(Me.DataLiquidacao, "dd/MM/yyyy"))
        waValores.Add(Me.NomeMunicipioISSQN)
        waValores.Add(Me.CidadePrestador)
        waValores.Add(Me.CidadePrestacaoServico)
        waValores.Add(Me.RegimeEspecialTributacao)
        waValores.Add(Me.DescricaoRPS)
        waValores.Add(Me.CaminhoQRCode)
        waValores.Add(Me.URLQRCode)
        waValores.Add(Me.IncentivadorCultural)
        waValores.Add(Me.OptanteSimplesNacional)
        waValores.Add(Me.CEPTomador)
        waValores.Add(Me.CpfCnpjTomador)
        waValores.Add(Me.NFSeCodigoVerificacao)
        waValores.Add(Me.CodigoVerificacao)
        ' waValores.Add(MFSeriefiscal(pNumero, woERP.Configuracao.Empresa.Codigo))

        Dim wsAutenticidade As String = "Verificação de Autenticidade: https://Baependimg.futurize-nfse.com.br/consultanfe.php"
        waValores.Add(wsAutenticidade)



        Dim woXrRps As New xrRPSBaependi
        woXrRps.ghBaependi.Visible = True
        Me.MFPreencherControle(woXrRps.ghBaependi.Controls, waCampos, waValores)
        woXrRps.rfBaependi.Visible = True
        Me.MFPreencherControle(woXrRps.rfBaependi.Controls, waCampos, waValores)


        Me.MFPreencherControle(woXrRps.Detail.Controls, Me.MFGetControles(), Me.MFGetValores())
        MFPropriedadesPadraoRPS(woXrRps)

        If pExportarPDF Then
            MFExportarParaPDF(woXrRps)
        End If

        If pRelatorios IsNot Nothing Then
            pRelatorios.Pages.AddRange(woXrRps.Pages)
        ElseIf pImprimir Then
            If Not MFEmpty(pNomeImpressora) Then
                woXrRps.Print(pNomeImpressora)
            Else
                woXrRps.Print()
            End If
        ElseIf Not pbSomenteExportar Then
            woXrRps.ShowPreview()
        End If

        Return True
    End Function
    Private Function MFPropriedadesPadraoRPS(pReport As DevExpress.XtraReports.UI.XtraReport) As Boolean
        pReport.ExportOptions.PrintPreview.ShowOptionsBeforeExport = False
        pReport.ExportOptions.PrintPreview.DefaultFileName = "NFSe_" & Me.NFSeChaveAcesso

        If Me.NotaCanceladaNS Then
            pReport.Watermark.TextTransparency = 150
            pReport.Watermark.ForeColor = Color.Red
            pReport.Watermark.Font = New System.Drawing.Font(pReport.Watermark.Font.Name, 100)
            pReport.Watermark.ShowBehind = False
            pReport.Watermark.Text = CNT_MSG_CANCELADO
        Else
            pReport.Watermark.Text = ""
        End If

        If woNFSe.TipoAmbienteNFSe = CEOSoftware.ERP.NFe.EFD.tpTipoAmbiente.Homologação Then
            If Me.NotaCanceladaNS Then
                pReport.Watermark.TextTransparency = 150
                pReport.Watermark.ForeColor = Color.Red
                pReport.Watermark.Font = New System.Drawing.Font(pReport.Watermark.Font.Name, 100)
                pReport.Watermark.ShowBehind = False
               pReport.Watermark.Text = CNT_MSG_CANCELADO
            Else
                    Select Case CidadeNFSe
                    Case NFe.EFD.tpCidade.RioDeJaneiro
                        pReport.Watermark.TextTransparency = 150
                        pReport.Watermark.ForeColor = Color.Black
                        pReport.Watermark.Font = New System.Drawing.Font(pReport.Watermark.Font.Name, 20)
                        pReport.Watermark.ShowBehind = False
                        pReport.Watermark.Text = CNT_MSG_HOMOLOGACAO

                    Case NFe.EFD.tpCidade.NovaFriburgo
                        pReport.Watermark.TextTransparency = 150
                        pReport.Watermark.ForeColor = Color.Black
                        pReport.Watermark.Font = New System.Drawing.Font(pReport.Watermark.Font.Name, 20)
                        pReport.Watermark.ShowBehind = False
                        pReport.Watermark.Text = CNT_MSG_HOMOLOGACAO

                    Case NFe.EFD.tpCidade.TresRios
                        pReport.Watermark.TextTransparency = 150
                        pReport.Watermark.ForeColor = Color.Black
                        pReport.Watermark.Font = New System.Drawing.Font(pReport.Watermark.Font.Name, 20)
                        pReport.Watermark.ShowBehind = False
                        pReport.Watermark.Text = CNT_MSG_HOMOLOGACAO

                    Case NFe.EFD.tpCidade.Petropolis
                        pReport.Watermark.TextTransparency = 150
                        pReport.Watermark.ForeColor = Color.Black
                        pReport.Watermark.Font = New System.Drawing.Font(pReport.Watermark.Font.Name, 20)
                        pReport.Watermark.ShowBehind = False
                        pReport.Watermark.Text = CNT_MSG_HOMOLOGACAO
                    Case NFe.EFD.tpCidade.Cataguases
                        pReport.Watermark.TextTransparency = 150
                        pReport.Watermark.ForeColor = Color.Black
                        pReport.Watermark.Font = New System.Drawing.Font(pReport.Watermark.Font.Name, 20)
                        pReport.Watermark.ShowBehind = False
                        pReport.Watermark.Text = CNT_MSG_HOMOLOGACAO
                    Case NFe.EFD.tpCidade.Fortaleza
                        pReport.Watermark.TextTransparency = 150
                        pReport.Watermark.ForeColor = Color.Black
                        pReport.Watermark.Font = New System.Drawing.Font(pReport.Watermark.Font.Name, 20)
                        pReport.Watermark.ShowBehind = False
                        pReport.Watermark.Text = CNT_MSG_HOMOLOGACAO
                End Select
            End If
        End If

        Return True
    End Function
    Private Function MFNomeArquivoPDF(Optional ByVal pNomeArquivo As String = "") As String
        Return System.IO.Path.Combine(woNFSe.DiretorioXML, If(Not MFEmpty(pNomeArquivo.Trim), pNomeArquivo, Me.NFSeChaveAcesso) & ".pdf")
    End Function
    Private Function MFNomeArquivoXML(ByRef pArquivo As String, ByVal pNumero As String, ByVal pCodEmpresa As Integer, ByVal pCidade As NFe.EFD.tpCidade) As String
        If pCidade = tpCidade.TresRios Then
            pArquivo = $"{woNFSe.DiretorioXML}\{woERP.Configuracao.Empresa.Codigo}-{pNumero}-Envio-Autorizado.xml"
        ElseIf pCidade = tpCidade.Leopoldina Then
            Dim wdDataEmissao As DateTime = DateTime.Parse(woERP.dbADO.ValorCampoString($"Select DataEmissao From NotaSaida WITH (NOLOCK) where Numero='{pNumero}' and CodEmpresa={pCodEmpresa}"))

            If wdDataEmissao.Year = DateTime.Now.Year Then
                pArquivo = $"{woNFSe.DiretorioXML}\{woERP.Configuracao.Empresa.Codigo}-{MFStrZero(Me.NFSeChaveAcesso, 6)}-{VerNumeroSerie(pNumero, csTipoRetorno.Serie, "", False)}.xml"
            Else
                pArquivo = $"{woNFSe.DiretorioXML}\{woERP.Configuracao.Empresa.Codigo}-{NFSeChaveAcesso}-{VerNumeroSerie(pNumero, csTipoRetorno.Serie, "", False)}.xml"
            End If
        Else
            pArquivo = $"{woNFSe.DiretorioXML}\{woERP.Configuracao.Empresa.Codigo}-{NFSeChaveAcesso}-{VerNumeroSerie(pNumero, csTipoRetorno.Serie, "", False)}.xml"
        End If
        If MFExisteArquivo(pArquivo) Then
            Return pArquivo
        End If
        Return ""
    End Function
    Private Function MFExportarParaPDF(pReport As DevExpress.XtraReports.UI.XtraReport, Optional ByVal pNomeArquivo As String = "") As Boolean
        Dim wsArquivo As String = MFNomeArquivoPDF(pNomeArquivo)
        If MFExisteArquivo(wsArquivo) Then
            MFExcluirArquivo(wsArquivo)
        End If
        pReport.ExportToPdf(wsArquivo)
        Return True
    End Function
    Private Function MFQRCode(ByVal psNumeroNota As String, ByVal psEmissao As String, psCodVerificador As String, psPrestador As String, psContribuinte As String, psTomador As String, psValorNFEs As Double, psValorISS As Double, ByVal pProtocolo As String, ByVal pChaveAcesso As String) As String
        Dim woQRCode As New QrCodeControl
        Dim woBitmap As Bitmap
        Dim wsCaminho As String = String.Empty
        Dim wsAux As String = String.Empty
        Dim wsHash As String = String.Empty
        Dim wsConteudo As String = String.Empty
        Dim wsURL As String = String.Empty
        Dim wsURLCurta As String = String.Empty

        Try
            If woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Leopoldina OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Cataguases OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.MatiasBarbosa OrElse woNFSe.CidadeNFSe = NFe.EFD.tpCidade.Baependi Then
                wsConteudo = MFUrlQRCode() _
                        & pProtocolo
                Me.URLQRCode = wsConteudo
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.JuizDeFora Then
                wsConteudo = MFUrlQRCode() _
                    & "h=" & psCodVerificador _
                    & "&tomador=" & psTomador _
                    & "&prestador=" & psPrestador _
                    & "&data=" & FormatDateTime(psEmissao, DateFormat.GeneralDate).Replace("/", "") _
                    & "&numero=" & pChaveAcesso

                Me.URLQRCode = wsConteudo
            ElseIf woNFSe.CidadeNFSe = NFe.EFD.tpCidade.TresRios Then
                wsConteudo = "CNPJ Prefeitura: " & "29.138.377/0001-93" & vbCrLf
                wsConteudo += "N. Fiscal N/: " & MFStrZero(VerNumeroSerie(psNumeroNota, csTipoRetorno.Numero), 8) & vbCrLf
                wsConteudo += "CNPJ/CPF Emitente: " & MFFormatarCPFCNPJ(psPrestador, False, False) & vbCrLf
                wsConteudo += "CNPJ/CPF Destinatario: " & MFFormatarCPFCNPJ(psContribuinte, False, False) & vbCrLf
                wsConteudo += "Data Emissao: " & FormatDateTime(psEmissao, DateFormat.GeneralDate) & vbCrLf
                wsConteudo += "Valor da Nota: " & MFFormatarMoeda(psValorNFEs, 2)
                Me.URLQRCode = wsConteudo
            Else
                woQRCode.AutoSize = True

                wsAux = "Nota=" & psNumeroNota
                wsAux += "Emissao=" & psEmissao
                wsAux += "CodVerificacao=" & psCodVerificador
                wsAux += "Prestador=" & psPrestador
                wsAux += "Contribuinte=" & psContribuinte
                wsAux += "Tomador=" & psTomador
                wsAux += "valorNFEs=" & psValorNFEs.ToString("#.00", New Globalization.CultureInfo("en-US"))
                wsAux += "ValorISS=" & psValorISS.ToString("#.00", New Globalization.CultureInfo("en-US"))

                wsHash = UCase(Util.getSHA1Hash(wsAux))

                wsConteudo = wsURL & "?"
                wsConteudo += wsAux
                wsConteudo += "&cHashQRCode=" & wsHash

                wsURLCurta = Util.URLEncurtar(wsConteudo)

                If wsURLCurta.Trim = String.Empty Then
                    wbQRCodeURLCurtaSN = False
                Else
                    wbQRCodeURLCurtaSN = True
                    wsConteudo = wsURLCurta
                End If

                woQRCode.Text = wsConteudo

                woBitmap = New Bitmap(woQRCode.Size.Width, woQRCode.Size.Height)

                woQRCode.DrawToBitmap(woBitmap, New Rectangle(New Point(0, 0), woBitmap.Size))

                wsCaminho = System.IO.Path.GetTempPath & "QRCode_chNFe" & psNumeroNota & ".png"
                woBitmap.Save(wsCaminho, System.Drawing.Imaging.ImageFormat.Png)
            End If

            MFGravarQRCode(wsConteudo, woERP.Configuracao.Empresa.Codigo, psNumeroNota)

        Catch ex As Exception
            wsCaminho = String.Empty
            Throw New CEOSoftware.ERP.Excecao.CEOException("Erro na geração do QRCode: " & vbCrLf & vbCrLf & ex.Message, Excecao.ErroTipo.etValidacaoRegraNegocio)
        End Try
        Return wsCaminho
    End Function
    Private Sub MFGravarQRCode(ByVal pURLQRCode As String, ByVal pCodEmpresa As Integer, ByVal pNumero As String)

        Dim woSQL As New CEOSoftware.ADO.SQL

        If Not MFEmpty(pURLQRCode) Then
            woSQL.TabelaPrincipal("NotaSaida")
            woSQL.GravarCampo(ADO.SQL.TipoCampo.csString, "QRCode", pURLQRCode)
        End If
        woERP.dbADO.ExecutaSQL(woSQL.SQLAlteracao(String.Format(" Numero = '{0}' and CodEmpresa = {1}", pNumero, pCodEmpresa)))
    End Sub
    ''' <summary>
    ''' Retorna sim ou não
    ''' </summary>
    ''' <param name="pValor"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function MFBooleanToSimNao(ByVal pValor As Boolean) As String
        If CidadeNFSe <> tpCidade.Leopoldina Then
            If pValor Then
                Return "Sim"
            Else
                Return "Não"
            End If
        Else
            If pValor Then
                Return " 1 - Sim"
            Else
                Return " 2 - Não"
            End If

        End If
    End Function
    Private Function MFSimNao(ByVal pValor As Integer) As String
        If woNFSe.CidadeNFSe <> tpCidade.Leopoldina Then
            If pValor = 1 Then
                Return "Sim"
            Else
                Return "Não"
            End If
        Else
            If pValor = 1 Then
                Return "1 - Sim"
            Else
                Return "2 - Não"
            End If
        End If
    End Function
    Private Function MFRegimeEspecialTributacao(ByVal pRegime As Integer) As String
        Select Case pRegime
            Case 1 : Return ""
            Case Else
                If woNFSe.CidadeNFSe <> tpCidade.Leopoldina Then
                    Return "Nenhum"
                Else
                    Return "Não Possui"
                End If
        End Select
    End Function
    Private Function MFNaturezaOperacao(ByVal pNaturezaOperacao As Integer) As String
        Select Case NaturezaOperacao
            Case 1
                If woNFSe.CidadeNFSe = tpCidade.Fortaleza Then
                    Return " 1-Tributação no município"
                Else
                    Return "Tributação no município"
                End If
            Case 2
                If woNFSe.CidadeNFSe = tpCidade.Fortaleza Then
                    Return "2-Tributação fora do município"
                Else
                    Return "Tributação fora do município"
                End If
            Case 3 : Return "Isenção"
            Case 4 : Return "Imune"
            Case 5 : Return "Exigibilidade suspensa por decisão judicial"
            Case 6 : Return "Exigibilidade suspensa por procedimento administrativo"
            Case Else : Return "Nenhum"
        End Select
    End Function
    Private Function MFExigibilidade(ByVal pNaturezaOperacao As Integer) As String
        Select Case NaturezaOperacao
            Case 1 : Return "Exigível"
            Case 2 : Return "Não incidente"
            Case 3 : Return "Isenção"
            Case 4 : Return "Imunidade"
            Case 5 : Return "Exigibilidade suspensa por decisão judicial"
            Case 6 : Return "Exigibilidade suspensa por processo"
            Case Else : Return "Nenhum"
        End Select
    End Function
    Private Function MFSerieNotaFiscal(ByVal pNumero As String, ByVal pCodEmpresa As Integer) As String
        Dim woSQL As New CEOSoftware.ADO.SQL
        Dim wsSerieFiscal As String = String.Empty

        woSQL.TabelaPrincipal("notasaida")
        woSQL.CampoRetorno("serie")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "Numero", pNumero, "=")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CodEmpresa", pCodEmpresa, "=")
        wsSerieFiscal = woERP.dbADO.ValorCampoString(woSQL.SQLSelecao)

        woSQL.TabelaPrincipal("SerieNotaFiscal")
        woSQL.CampoRetorno("ModeloNota")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CodEmpresa", pCodEmpresa, "=")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "Serie", wsSerieFiscal, "=")

        Return woERP.dbADO.ValorCampoString(woSQL.SQLSelecao)
    End Function
    Private Function MFSeriefiscal(ByVal pNumero As String, ByVal pCodEmpresa As Integer) As String
        Dim woSQL As New CEOSoftware.ADO.SQL
        Dim wsSerieFiscal As String = String.Empty

        wsSerieFiscal = VerNumeroSerie(pNumero, csTipoRetorno.Serie, "", False)

        woSQL.TabelaPrincipal("SerieNotaFiscal")
        woSQL.CampoRetorno("SerieFiscal")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csNumerico, "CodEmpresa", pCodEmpresa, "=")
        woSQL.SelecionarCampo(ADO.SQL.TipoCampo.csString, "Serie", wsSerieFiscal, "=")

        Return woERP.dbADO.ValorCampoString(woSQL.SQLSelecao)
    End Function
    Private Function MFUrlQRCode() As String
        If Me.CidadeNFSe = tpCidade.JuizDeFora Then
            Select Case woNFSe.TipoAmbienteNFSe
                Case tpTipoAmbiente.Homologação : Return "http://nfse.homologacao.pjf.mg.gov.br/Exportar/NotaPrestado?tp=0&"
                Case tpTipoAmbiente.Produção : Return "http://nfse.pjf.mg.gov.br/Exportar/NotaPrestado?tp=0&"
            End Select
        ElseIf Me.CidadeNFSe = tpCidade.Leopoldina Then
            Select Case woNFSe.TipoAmbienteNFSe
                Case tpTipoAmbiente.Homologação : Return "https://leopoldina2-web.sigmix.net/issweb/consultarautenticidade.jsf?hash="
                Case tpTipoAmbiente.Produção : Return "https://leopoldina2-web.sigmix.net/issweb/consultarautenticidade.jsf?hash="
            End Select
        ElseIf Me.CidadeNFSe = tpCidade.Cataguases Then
            Select Case woNFSe.TipoAmbienteNFSe
                Case tpTipoAmbiente.Homologação : Return "http://homologacaocataguases.agilistecnologia.com.br/site/imprimirnotas.php?cod="
                Case tpTipoAmbiente.Produção : Return "https://nfse.cataguases.mg.gov.br/site/imprimirnotas.php?cod="
            End Select
        End If
        Return ""
    End Function
    Private Sub MFDataLiquidacao(ByRef pRPSJuizDeFora As xrRPSJuizDeFora)
        If Me.DataLiquidacao > csDataVazia Then
            pRPSJuizDeFora.XrLabel7.Visible = True
            pRPSJuizDeFora.txDataLiquidacao.Visible = True
        End If
    End Sub
End Class
Public Class Faturas
    Public Property Numero As String
    Public Property DataVencimento As String
    Public Property Valor As Decimal
    Public Sub New(ByVal pNumero As String, pDataVencimento As String, ByVal pValor As Decimal)
        Numero = pNumero
        DataVencimento = pDataVencimento
        Valor = pValor
    End Sub
    Public Shared Function ListaFatura() As List(Of Faturas)
        Dim woST As New List(Of Faturas)
        woST.Add(New Faturas(String.Empty, String.Empty, 0))
        woST.Add(New Faturas(String.Empty, String.Empty, 0))
        woST.Add(New Faturas(String.Empty, String.Empty, 0))
        woST.Add(New Faturas(String.Empty, String.Empty, 0))
        woST.Add(New Faturas(String.Empty, String.Empty, 0))
        woST.Add(New Faturas(String.Empty, String.Empty, 0))
        Return woST
    End Function
End Class