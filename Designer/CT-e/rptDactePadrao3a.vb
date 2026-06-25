Imports CEOSoftware.ADO
Imports WSComunication
Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports CEOSoftware.ERP.CSCT_e.DLL
Imports CEOSoftware.ERP.NFe.Util
Imports System.Drawing
Imports System.Data

Public Class rptDactePadrao3a

    Private wsChaveAcessoCte As String
    Private woCte As New clsCTe
    Private woConfig As New clsConfiguracoes
    Private woDataDocOriginario As DataTable ''controla os registros dos documentos originários
    Private wiDocType As Short = -1
    Private wiRowPos As Integer = -1
    Private woCaractAdicional As New clsCadCaracteristicaAdicional
    Private TipoAmbiente As Integer = 0
    Private wiCodEmpresa As Integer = 0

    Private Shared Function InstanciaRel(ByVal pChaveAcessoCte As String, ByVal pCodEmpresa As Integer) As rptDactePadrao3a
        Dim woReport As New rptDactePadrao3a
        woReport.wsChaveAcessoCte = pChaveAcessoCte
        woReport.wiCodEmpresa = pCodEmpresa
        woReport.TipoAmbiente = woReport.MFTipoAmbienteSerieCTe(pChaveAcessoCte)
        woReport.MFLoadData()
        Return woReport
    End Function
    Public Shared Sub StartReport(ByVal pChaveAcessoCte As String, ByVal pCodEmpresa As Integer)
        Dim woReport As rptDactePadrao3a = InstanciaRel(pChaveAcessoCte, pCodEmpresa)
        woReport.ShowPreview()
        woReport.SalvarPDF(woReport)
    End Sub
    Public Shared Sub StartReport(ByVal paChavesAcessoCTe As String())
        Dim woReport As rptDactePadrao3a
        Dim woReportMerge As New DevExpress.XtraReports.UI.XtraReport
        Dim wiTotal As Integer = paChavesAcessoCTe.Length - 1

        For i As Integer = 0 To wiTotal
            woReport = InstanciaRel(paChavesAcessoCTe(i), woERP.Configuracao.Empresa.Codigo)
            woReport.CreateDocument()

            If i = 0 Then
                woReportMerge = woReport
            Else
                woReportMerge.Pages.AddRange(woReport.Pages)
            End If
        Next

        woReportMerge.PrintingSystem.ContinuousPageNumbering = False
        woReportMerge.ShowPreview()
    End Sub

    ''' <summary>
    ''' Obtém o tipo de ambiente associado à série do CT-e
    ''' </summary>
    ''' <param name="psChaveAcessoCTe">Valor do campo "ChaveAcessoCTe" da tabela "CTeIdentificacao"</param>
    ''' <returns>1 caso o ambiente seja de produção, 2 caso o ambiente seja de homologação.</returns>
    ''' <remarks></remarks>
    Private Function MFTipoAmbienteSerieCTe(ByVal psChaveAcessoCTe As String) As Integer
        Dim woSQL As New SQL

        woSQL.TabelaPrincipal("CTeIdentificacao")
        woSQL.CampoRetorno("CTeSerie.TipoAmbiente")
        woSQL.Relacionar("CTeIdentificacao", "SerieCte", "CTeSerie", "Serie")
        woSQL.SelecionarCampo(SQL.TipoCampo.csString, "ChaveAcessoCTe", psChaveAcessoCTe, "=")

        Return woERP.dbADO.ValorCampoNumerico(woSQL.SQLSelecao)
    End Function
    Private Sub MFLoadDataPageHead()
        Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
        Dim Mask As New DevExpress.XtraEditors.Mask.MaskBox

        Mask.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        imgLogo.ImageUrl = woConfig.ArquivoLogoCTe

        If imgLogo.Image Is Nothing Then
            imgLogo.Image = My.Resources.logo_ceosoftware
        End If

        FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPEmitente")
        txtNomeEmpresa.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialEmitente")
        txtLogradouroEmitente.Text = String.Format("{0} {1}, {2}, {3}, {4}", woCte.CTeIdentificacao.CampoPorNome("LogradouroEmitente"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndEmitente"), woCte.CTeIdentificacao.CampoPorNome("BairroEmitente"), FindEndereco.Cidade, FindEndereco.Estado)
        txtCnpjEmitente.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjEmitente"))
        txtTelefoneCep.Text = String.Format("{0}, {1}", woCte.CTeIdentificacao.CampoPorNome("TelefoneEmitente"), woCte.CTeIdentificacao.CampoPorNome("CEPEmitente"))
        If MFEmpty(woCte.CTeIdentificacao.CampoPorNome("QRcode")) Then
            If woCte.CTeIdentificacao.CampoPorNome("DataEmissao") >= "07/10/2019" Then
                Using woQRCode As New CEOSoftware.ERP.CSCT_e.DLL.clsInfoSuplementar
                    woQRCode.Estado = woERP.Configuracao.Empresa.Endereco.Estado
                    woQRCode.TipoAmbiente = TipoAmbiente
                    woQRCode.FormaEmissao = MFVal(woCte.CTeIdentificacao.CampoPorNome("FormaEmissao"))
                    woQRCode.ChaveAcesso = woCte.CTeIdentificacao.CampoPorNome("NumeroChaveAcessoCTe")
                    woQRCode.NomeCertificado = woConfig.ArquivoCertificadoCTe
                    txtqrCode.Text = woQRCode.GerarQRCode
                End Using
            End If
        Else
            txtqrCode.Text = woCte.CTeIdentificacao.CampoPorNome("QRcode")
        End If

        If woCte.CTeIdentificacao.CampoPorNome("GlobalizadoSN") Then
            ckGlobalizadoSim.Checked = woCte.CTeIdentificacao.CampoPorNome("GlobalizadoSN")
        Else
            ckGlobalizadoNao.Checked = True
        End If

        If woCte.CTeIdentificacao.CampoPorNome("TipoCte") = CInt(clsCTe.CTeTipo.Anulacao).ToString Then
            txtTipoCte.Text = "ANULAÇÃO"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("TipoCte") = CInt(clsCTe.CTeTipo.Complementado).ToString Then
            txtTipoCte.Text = "COMPLEMENTAR"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("TipoCte") = CInt(clsCTe.CTeTipo.Normal).ToString Then
            txtTipoCte.Text = "NORMAL"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("TipoCte") = CInt(clsCTe.CTeTipo.Substituicao).ToString Then
            txtTipoCte.Text = "SUBSTITUIÇÃO"
        End If

        If woCte.CTeIdentificacao.CampoPorNome("TipoServicoCte") = TipoServicoNormal Then
            txtTipoCervico.Text = "NORMAL"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("TipoServicoCte") = TipoServicoRedespacho Then
            txtTipoCervico.Text = "REDESPACHO"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("TipoServicoCte") = TipoServicoRedespachoIntermediario Then
            txtTipoCervico.Text = "REDESPACHO INTERMEDIÁRIO"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("TipoServicoCte") = TipoServicoSubcontratação Then
            txtTipoCervico.Text = "SUBCONTRATAÇÃO"
        End If

        If woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalAereo Then
            txtModal.Text = "AEREO"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalAquaviario Then
            txtModal.Text = "AQUAVIÁRIO"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalDutoviario Then
            txtModal.Text = "DUTOVIÁRIO"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalFerroviario Then
            txtModal.Text = "FERROVIÁRIO"
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalRodoviario Then
            txtModal.Text = "RODOVIÁRIO"
        End If

        txtSerie.Text = woCte.CTeIdentificacao.CampoPorNome("SerieCte")
        txtNumero.Text = woCte.CTeIdentificacao.CampoPorNome("NumeroCte")
        txtDataHoraEmissao.Text = Format(CDate(woCte.CTeIdentificacao.CampoPorNome("DataEmissao")), "dd/MM/yyyy") & " - " & Format(CDate(woCte.CTeIdentificacao.CampoPorNome("HoraEmissao")), "HH:mm")
        txtCodeChaveAcesso.Text = woCte.GerarNumeroChaveAcessoCTe

        If woCte.CTeIdentificacao.CampoPorNome("FormaEmissao") = "5" Then 'Contingência FSDA
            txtCodeChaveAcessoAux.Visible = True
            txtConsultaSEFAZ.Visible = False

            txtChaveAcesso.Text = "Chave de acesso para consulta de autorização no site www.cte.fazenda.gov.br ou da Sefaz Autorizadora"
            txtTextoProtocolo.Text = "Dados do CT-e"
            txtCodeChaveAcessoAux.Text = woCte.GerarCodigoAdicional()
            txtCodeChaveAcessoAux.SizeF = New SizeF(302, 31)
            txtCodeChaveAcessoAux.LocationF = New PointF(352, 171)

            Mask.Mask.EditMask = "[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}"
            Mask.EditText = woCte.GerarCodigoAdicional()
            txtNumeroProtocolo.Text = Mask.EditText
        Else
            txtConsultaSEFAZ.Visible = True
            txtNumeroProtocolo.Text = woCte.CTeIdentificacao.CampoPorNome("NumProtocoloCTe") & " " & woCte.CTeIdentificacao.CampoPorNome("DataAutorizacao") & " " & woCte.CTeIdentificacao.CampoPorNome("HoraAutorizacao")
        End If

        Mask.Mask.EditMask = "[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}\.[0-9]{4}"
        Mask.EditText = woCte.GerarNumeroChaveAcessoCTe
        txtChaveAcessoFormat.Text = Mask.EditText
        txtSuframa.Text = woCte.CTeIdentificacao.CampoPorNome("SUFRAMA")
        txtVlrCubagem.Text = ""
        txtValQtdVol.Text = ""

        For Each Row As DataRow In woCte.CTeInfoCarga.Rows
            txtVlrCubagem.Text = (MFVal(txtVlrCubagem.Text) + IIf(Row("CodUndMedida") = "00", MFVal(Row("QtdTotalCarga")), 0)).ToString()
            txtValQtdVol.Text = (MFVal(txtValQtdVol.Text) + MFVal(Row("Volumes"))).ToString()
        Next
    End Sub
    Private Sub MFLoadDataRemetente()
        txtRemetente.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialRemetente")
        txtEnderecoRemetente.Text = String.Format("{0}, {1} {2}", woCte.CTeIdentificacao.CampoPorNome("LogradouroRemetente"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndRemetente"), woCte.CTeIdentificacao.CampoPorNome("ComplEndEmitente"))
        Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
        FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPRemetente")
        txtCEPRemetente.Text = woCte.CTeIdentificacao.CampoPorNome("CEPRemetente")
        txtMunicipioRemetente.Text = FindEndereco.Cidade
        txtUFRemetente.Text = FindEndereco.Estado
        txtCNPJRementente.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjCpfRemetente"))
        txtInscEstRemetente.Text = woCte.CTeIdentificacao.CampoPorNome("InscEstadualRemetente")
        txtPaisRementente.Text = CEOSoftware.ERP.Tabelas.FindEndereco.Pais(woCte.CTeIdentificacao.CampoPorNome("CodPaisBacenRemetente"))
        txtFoneRemetente.Text = woCte.CTeIdentificacao.CampoPorNome("TelefoneRemetente")
    End Sub
    Private Sub MFLoadDataExpedidor()
        txtExpedidor.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialExpedidor")
        txtEnderecoExpedidor.Text = String.Format("{0}, {1} {2}", woCte.CTeIdentificacao.CampoPorNome("LogradouroExpedidor"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndExpedidor"), woCte.CTeIdentificacao.CampoPorNome("ComplEndExpedidor"))
        Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
        FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPExpedidor")
        txtCepExpedidor.Text = woCte.CTeIdentificacao.CampoPorNome("CEPExpedidor")
        txtMunicipioExpedidor.Text = FindEndereco.Cidade
        txtUFExpedidor.Text = FindEndereco.Estado
        txtCnpjExpedidor.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjCpfExpedidor"))
        txtInscEstExpedidor.Text = woCte.CTeIdentificacao.CampoPorNome("InscEstadualExpedidor")
        txtPaisExpedidor.Text = CEOSoftware.ERP.Tabelas.FindEndereco.Pais(woCte.CTeIdentificacao.CampoPorNome("CodPaisBacenExpedidor"))
        txtFoneExpedidor.Text = woCte.CTeIdentificacao.CampoPorNome("TelefoneExpedidor")
    End Sub
    Private Sub MFLoadDataDestinatario()
        txtDestinatario.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialDestinatario")
        txtEnderecoDestinatario.Text = String.Format("{0}, {1} {2}", woCte.CTeIdentificacao.CampoPorNome("LogradouroDestinatario"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndDestinatario"), woCte.CTeIdentificacao.CampoPorNome("ComplEndDestinatario"))
        Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
        FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPDestinatario")
        txtCEPDestinatario.Text = woCte.CTeIdentificacao.CampoPorNome("CEPDestinatario")
        txtMunicipioDestinatario.Text = FindEndereco.Cidade
        txtUFDestinatario.Text = FindEndereco.Estado
        txtCNPJDestinatario.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjCpfDestinatario"))
        txtInscEstDestinatario.Text = woCte.CTeIdentificacao.CampoPorNome("InscEstadualDestinatario")
        txtPaisDestinatario.Text = CEOSoftware.ERP.Tabelas.FindEndereco.Pais(woCte.CTeIdentificacao.CampoPorNome("CodPaisBacenDestinatario"))
        txtFoneDestinatario.Text = woCte.CTeIdentificacao.CampoPorNome("TelefoneDestinatario")
    End Sub
    Private Sub MFLoadDataRecebedor()
        txtRecebedor.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialRecebedor")
        txtEnderecoRecebedor.Text = String.Format("{0}, {1} {2}", woCte.CTeIdentificacao.CampoPorNome("LogradouroRecebedor"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndRecebedor"), woCte.CTeIdentificacao.CampoPorNome("ComplEndRecebedor"))
        Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
        FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPRecebedor")
        txtCepRecebedor.Text = woCte.CTeIdentificacao.CampoPorNome("CEPRecebedor")
        txtMunicipioRecebedor.Text = FindEndereco.Cidade
        txtUFRecebedor.Text = FindEndereco.Estado
        txtCnpjRecebedor.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjCpfRecebedor"))
        txtInscEstRecebedor.Text = woCte.CTeIdentificacao.CampoPorNome("InscEstadualRecebedor")
        txtPaisRecebedor.Text = CEOSoftware.ERP.Tabelas.FindEndereco.Pais(woCte.CTeIdentificacao.CampoPorNome("CodPaisBacenRecebedor"))
        txtFoneRecebedor.Text = woCte.CTeIdentificacao.CampoPorNome("TelefoneRecebedor")
    End Sub
    Private Sub MFLoadDataTomador()
        Select Case woCte.CTeIdentificacao.CampoPorNome("TipoTomadorCte")
            Case "0" ''Remetente
                txtTomadorNome.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialRemetente")
                txtEnderecoTomador.Text = String.Format("{0}, {1} {2}", woCte.CTeIdentificacao.CampoPorNome("LogradouroRecebedor"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndRecebedor"), woCte.CTeIdentificacao.CampoPorNome("ComplEndRecebedor"))
                Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
                FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPRemetente")
                txtCepTomador.Text = FindEndereco.CEP
                txtMunicipioTomador.Text = FindEndereco.Cidade
                txtUFTomador.Text = FindEndereco.Estado
                txtCnpjTomador.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjCpfRemetente"))
                txtInscEstTomador.Text = woCte.CTeIdentificacao.CampoPorNome("InscEstadualRemetente")
                txtPaisTomador.Text = CEOSoftware.ERP.Tabelas.FindEndereco.Pais(woCte.CTeIdentificacao.CampoPorNome("CodPaisBacenRemetente"))
                txtFoneTomador.Text = woCte.CTeIdentificacao.CampoPorNome("TelefoneRemetente")
            Case "1" ''Expedidor
                txtTomadorNome.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialExpedidor")
                txtEnderecoTomador.Text = String.Format("{0}, {1} {2}", woCte.CTeIdentificacao.CampoPorNome("LogradouroExpedidor"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndExpedidor"), woCte.CTeIdentificacao.CampoPorNome("ComplEndExpedidor"))
                Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
                FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPExpedidor")
                txtCepTomador.Text = FindEndereco.CEP
                txtMunicipioTomador.Text = FindEndereco.Cidade
                txtUFTomador.Text = FindEndereco.Estado
                txtCnpjTomador.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjCpfExpedidor"))
                txtInscEstTomador.Text = woCte.CTeIdentificacao.CampoPorNome("InscEstadualExpedidor")
                txtPaisTomador.Text = CEOSoftware.ERP.Tabelas.FindEndereco.Pais(woCte.CTeIdentificacao.CampoPorNome("CodPaisBacenExpedidor"))
                txtFoneTomador.Text = woCte.CTeIdentificacao.CampoPorNome("TelefoneExpedidor")
            Case "2" ''Recebedor
                txtTomadorNome.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialRecebedor")
                txtEnderecoTomador.Text = String.Format("{0}, {1} {2}", woCte.CTeIdentificacao.CampoPorNome("LogradouroRecebedor"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndRecebedor"), woCte.CTeIdentificacao.CampoPorNome("ComplEndRecebedor"))
                Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
                FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPRecebedor")
                txtCepTomador.Text = FindEndereco.CEP
                txtMunicipioTomador.Text = FindEndereco.Cidade
                txtUFTomador.Text = FindEndereco.Estado
                txtCnpjTomador.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjCpfRecebedor"))
                txtInscEstTomador.Text = woCte.CTeIdentificacao.CampoPorNome("InscEstadualRecebedor")
                txtPaisTomador.Text = CEOSoftware.ERP.Tabelas.FindEndereco.Pais(woCte.CTeIdentificacao.CampoPorNome("CodPaisBacenRecebedor"))
                txtFoneTomador.Text = woCte.CTeIdentificacao.CampoPorNome("TelefoneRecebedor")
            Case "3" ''Destinatário
                txtTomadorNome.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialDestinatario")
                txtEnderecoTomador.Text = String.Format("{0}, {1} {2}", woCte.CTeIdentificacao.CampoPorNome("LogradouroDestinatario"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndDestinatario"), woCte.CTeIdentificacao.CampoPorNome("ComplEndDestinatario"))
                Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
                FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPDestinatario")
                txtCepTomador.Text = FindEndereco.CEP
                txtMunicipioTomador.Text = FindEndereco.Cidade
                txtUFTomador.Text = FindEndereco.Estado
                txtCnpjTomador.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjCpfDestinatario"))
                txtInscEstTomador.Text = woCte.CTeIdentificacao.CampoPorNome("InscEstadualDestinatario")
                txtPaisTomador.Text = CEOSoftware.ERP.Tabelas.FindEndereco.Pais(woCte.CTeIdentificacao.CampoPorNome("CodPaisBacenDestinatario"))
                txtFoneTomador.Text = woCte.CTeIdentificacao.CampoPorNome("TelefoneDestinatario")
            Case "4" ''Outros
                txtTomadorNome.Text = woCte.CTeIdentificacao.CampoPorNome("RazaoSocialTomador")
                txtEnderecoTomador.Text = String.Format("{0}, {1} {2}", woCte.CTeIdentificacao.CampoPorNome("LogradouroTomador"), woCte.CTeIdentificacao.CampoPorNome("NumeroEndTomador"), woCte.CTeIdentificacao.CampoPorNome("ComplEndTomador"))
                Dim FindEndereco As New CEOSoftware.ERP.Tabelas.FindEndereco
                FindEndereco.CEP = woCte.CTeIdentificacao.CampoPorNome("CEPTomador")
                txtCepTomador.Text = FindEndereco.CEP
                txtMunicipioTomador.Text = FindEndereco.Cidade
                txtUFTomador.Text = FindEndereco.Estado
                txtCnpjTomador.Text = MFFormatarCPFCNPJ(woCte.CTeIdentificacao.CampoPorNome("CnpjTomador"))
                txtInscEstTomador.Text = woCte.CTeIdentificacao.CampoPorNome("InscEstadualTomador")
                txtPaisTomador.Text = CEOSoftware.ERP.Tabelas.FindEndereco.Pais(woCte.CTeIdentificacao.CampoPorNome("CodPaisBacenTomador"))
                txtFoneTomador.Text = woCte.CTeIdentificacao.CampoPorNome("TelefoneTomador")
        End Select
    End Sub
    Private Sub MFLoadDataGeral()
        txtCFOP.Text = woCte.CTeIdentificacao.CampoPorNome("CodCfop") & " - " & woCte.CTeIdentificacao.CampoPorNome("NatOperacao")

        Dim Retorno As String() = New String() {}
        Retorno = CEOSoftware.ERP.Tabelas.FindEndereco.FindMunicipio(woCte.CTeIdentificacao.CampoPorNome("CodCidadeInicioPrestacao"))
        txtOrigemPrestacao.Text = Retorno(0)
        txtUFOrigemPrest.Text = Retorno(1)
        txtSiglaPaisOrigem.Text = "BRA"

        Retorno = CEOSoftware.ERP.Tabelas.FindEndereco.FindMunicipio(woCte.CTeIdentificacao.CampoPorNome("CodCidadeTerminoPrestacao"))
        txtDestinoPrestacao.Text = Retorno(0)
        txtUFDestinoPrestacao.Text = Retorno(1)
        txtSiglaPaisDestino.Text = "BRA"

        MFLoadDataRemetente()
        MFLoadDataRecebedor()
        MFLoadDataExpedidor()
        MFLoadDataDestinatario()
        MFLoadDataTomador()

        txtProdutoPredominante.Text = woCte.CTeIdentificacao.CampoPorNome("DescProdutoPredominante")

        If IsNumeric(woCte.CTeIdentificacao.CampoPorNome("CodCaractAdicionalCarga")) Then
            woCaractAdicional.Abrir(CInt(woCte.CTeIdentificacao.CampoPorNome("CodCaractAdicionalCarga")))
            txtOutrasCaractCarga.Text = woCaractAdicional.CTeCaracteristicasAdicionais.CampoPorNome("DescricaoCaracteristicaAdicional")
        End If

        txtValorMercadoria.Text = Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorTotalCarga")), "#,##0.00")


    End Sub
    Private Sub MFLoadDataUnidMedida()
        For i As Integer = 1 To 3
            Dim woControleVlrTipoMedida As DevExpress.XtraReports.UI.XRLabel
            Dim woControleVlrQtdUnd As DevExpress.XtraReports.UI.XRLabel
            Dim DescUndMed As String = ""

            woControleVlrTipoMedida = FindControl("txtVlrTipoMedida" & i.ToString, True)
            woControleVlrQtdUnd = FindControl("txtQtdUnidMed" & i.ToString, True)

            If i <= woCte.CTeInfoCarga.Rows.Count Then
                If IsNumeric(woCte.CTeInfoCarga.Rows(i - 1)("CodCaractAdicionalTpMedida")) Then
                    woCaractAdicional.Abrir(CInt(woCte.CTeInfoCarga.Rows(i - 1)("CodCaractAdicionalTpMedida")))
                End If

                If woCte.CTeInfoCarga.Rows(i - 1)("CodUndMedida") = M3 Then
                    DescUndMed = "M3"
                ElseIf woCte.CTeInfoCarga.Rows(i - 1)("CodUndMedida") = Ton Then
                    DescUndMed = "Ton"
                ElseIf woCte.CTeInfoCarga.Rows(i - 1)("CodUndMedida") = Unidade Then
                    DescUndMed = "Unidade"
                ElseIf woCte.CTeInfoCarga.Rows(i - 1)("CodUndMedida") = Kg Then
                    DescUndMed = "Kg"
                ElseIf woCte.CTeInfoCarga.Rows(i - 1)("CodUndMedida") = Litros Then
                    DescUndMed = "Litros"
                End If

                woControleVlrTipoMedida.Text = woCaractAdicional.CTeCaracteristicasAdicionais.CampoPorNome("DescricaoCaracteristicaAdicional")
                woControleVlrQtdUnd.Text = Format(woCte.CTeInfoCarga.Rows(i - 1)("QtdTotalCarga"), "#,##0.00") & "/" & DescUndMed
            Else
                woControleVlrTipoMedida.Text = ""
                woControleVlrQtdUnd.Text = ""
            End If
        Next
    End Sub
    Private Sub MFLoadDataSeguradora()
        If woCte.CTeInfoSeguroCarga.Rows.Count > 0 Then
            txtNomeSeguradora.Text = woCte.CTeInfoSeguroCarga.Rows(0)("NomeSeguradora")

            If woCte.CTeInfoSeguroCarga.Rows(0)("CodResponsavel") = RespDestinatario Then
                txtResponsavelSeguro.Text = "DESTINATÁRIO"
            ElseIf woCte.CTeInfoSeguroCarga.Rows(0)("CodResponsavel") = RespEmitenteCTe Then
                txtResponsavelSeguro.Text = "EMITENTE DO CT-E"
            ElseIf woCte.CTeInfoSeguroCarga.Rows(0)("CodResponsavel") = RespExpedidor Then
                txtResponsavelSeguro.Text = "EXPEDIDOR"
            ElseIf woCte.CTeInfoSeguroCarga.Rows(0)("CodResponsavel") = RespRecebedor Then
                txtResponsavelSeguro.Text = "RECEBEDOR"
            ElseIf woCte.CTeInfoSeguroCarga.Rows(0)("CodResponsavel") = RespRemetente Then
                txtResponsavelSeguro.Text = "REMETENTE"
            ElseIf woCte.CTeInfoSeguroCarga.Rows(0)("CodResponsavel") = RespTomadorServico Then
                txtResponsavelSeguro.Text = "TOMADOR DO SERVIÇO"
            End If

            txtNumeroApolice.Text = woCte.CTeInfoSeguroCarga.Rows(0)("NumeroApolice")
            txtNumeroAverbacao.Text = woCte.CTeInfoSeguroCarga.Rows(0)("NumeroAverbacao")
        Else
            txtResponsavelSeguro.Text = ""
            txtNumeroApolice.Text = ""
            txtNumeroAverbacao.Text = ""
        End If
    End Sub
    Private Sub MFLoadDataValores()
        For i As Integer = 1 To 16
            Dim ObjTitulo As DevExpress.XtraReports.UI.XRLabel
            Dim ObjValor As DevExpress.XtraReports.UI.XRLabel

            ObjTitulo = FindControl("txtNomeComp" & i.ToString, True)
            ObjValor = FindControl("txtValorComp" & i.ToString, True)

            If i <= woCte.CTeComponentesValorServico.Rows.Count Then
                If IsNumeric(woCte.CTeComponentesValorServico.CampoPorNome("CodCaracteristicaAdicional")) Then
                    woCaractAdicional.Abrir(CInt(woCte.CTeComponentesValorServico.CampoPorNome("CodCaracteristicaAdicional")))
                    ObjTitulo.Text = woCaractAdicional.CTeCaracteristicasAdicionais.CampoPorNome("DescricaoCaracteristicaAdicional")
                End If

                ObjValor.Text = Format(MFVal(woCte.CTeComponentesValorServico.CampoPorNome("ValorComponente")), "#,#00.00")
            Else
                ObjTitulo.Text = ""
                ObjValor.Text = ""
            End If
        Next
        txtValorTotalServico.Text = Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorTotalServico")), "#,##0.00")
        txtValorReceber.Text = Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorTotalaReceber")), "#,##0.00")
        Dim CST As String = woCte.CTeIdentificacao.CampoPorNome("CodClassificacaoTributaria")
        txtSituacaoTributaria.Text = CST & " - " & GetNatOperacao(CST)
        txtBaseCalculo.Text = Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorBaseCalculoICMS")), "#,##0.00")
        txtAliquotaICMS.Text = Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("AliquotaICMS")), "#0.00") & "%"
        txtRedBC.Text = Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ReducaoICMS")), "#0.00") & "%"

        If woCte.CTeIdentificacao.CampoPorNome("CodClassificacaoTributaria") = "60" Then
            txtValorICMS.Text = Format(0, "#,##0.00")
            txtICMSST.Text = Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorICMS")), "#,##0.00")
        Else
            txtValorICMS.Text = Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorICMS")), "#,##0.00")
            txtICMSST.Text = Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorICMSPresumido")), "#,##0.00")
        End If

    End Sub
    Private Sub MFLoadDataFooter()
        txtObs.Text = woCte.CTeIdentificacao.CampoPorNome("Observacoes")

        If woCte.CTeIdentificacao.CampoPorNome("FormaEmissao") = "5" Then
            txtDacteContingencia.Visible = True
        End If

        If MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorTotalTributos")) > 0 AndAlso woERP.dbADO.ValorCampoBoolean("Select CompoeVenda From NaturezaOperacao Where CodFiscal = '" & woCte.CTeIdentificacao.CampoPorNome("CodCfop") & "'") Then
            lbInfoEmissor.Text = "O VALOR APROXIMADO DE TRIBUTOS INCIDENTES SOBRE O PREÇO DESTE SERVIÇO É DE " & Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorTotalTributos")), "c") & ". "
        End If

        If MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorICMSPartilhaUFTermino")) > 0 Then
            lbInfoEmissor.Text &= "VALOR ICMS UF FIM: " & Format(MFVal(woCte.CTeIdentificacao.CampoPorNome("ValorICMSPartilhaUFTermino")), "c") & "."
        End If
    End Sub
    Private Sub MFLoadData()
        woCte.Abrir(wsChaveAcessoCte, wiCodEmpresa)

        woConfig.Abrir()
        If woCte.CTeIdentificacao.CampoPorNome("CodTipoDocOriginario") = DocTipoNF Then
            Me.DataSource = woCte.AbrirNotasCTe(False)
        ElseIf woCte.CTeIdentificacao.CampoPorNome("CodTipoDocOriginario") = DocTipoNFe Then
            Me.DataSource = woCte.AbrirNotasCTe(True,
                                                "NotaSaidaCTe.ChaveAcessoCTe = '" & woCte.CTeIdentificacao.CampoPorNome("ChaveAcessoCTe") & "' And NotaSaidaCTe.CodEmpresa = " & woCte.CTeIdentificacao.CampoPorNome("CodEmpresa"),
                                                "Join NotaSaidaCTe On NotaSaida.Numero = NotaSaidaCTe.Numero And NotaSaida.CodEmpresa = NotaSaidaCTe.CodEmpresaNotaSaida")
        ElseIf woCte.CTeIdentificacao.CampoPorNome("CodTipoDocOriginario") = DocTipoDocAdic Then
            Me.DataSource = woCte.CTeDocumentoAdicional.Tables
        End If

        MFLoadDataPageHead()
        MFLoadDataGeral()
        MFLoadDataUnidMedida()
        MFLoadDataSeguradora()
        MFLoadDataValores()
        MFLoadDataFooter()
        MFLoadDataDetail()
        MFLoadDataModal()

        If woCte.CTeProdutosPerigosos.Rows.Count > 0 Then
            gfProdutosPerigosos.Visible = True
            srProdutosPerigosos.ReportSource = New xrProdutosPerigosos(woCte.CTeProdutosPerigosos.CampoPorNome("ChaveAcessoCte"), CType(woCte.CTeProdutosPerigosos.CampoPorNome("CodEmpresa"), Integer))
        End If

        MFConfigReport()
    End Sub
    Private Sub MFLoadDataDetail()
        Dim wiCount As Integer = -1 'quantidade de linhas adicionais a serem geradas, para preencher o espaço da detailband
        Dim wiDiferenca As Integer = 0
        Dim wiQtdLinhasPorPagina As Integer = 0 'quantidade máxima de linhas que cabem em uma nova página da detailband
        Dim woDataSetDetail As New DataTable ''controla somente o número de linhas a ser impresso

        'Define o tipo de documento
        If woCte.CTeIdentificacao.CampoPorNome("CodTipoDocOriginario") = DocTipoDocAdic Then
            woDataDocOriginario = woCte.CTeDocumentoAdicional.Tables
            wiDocType = 0
        ElseIf woCte.CTeIdentificacao.CampoPorNome("CodTipoDocOriginario") = DocTipoNF Then
            woDataDocOriginario = woCte.AbrirNotasCTe(False)
            wiDocType = 1
        ElseIf woCte.CTeIdentificacao.CampoPorNome("CodTipoDocOriginario") = DocTipoNFe Then
            woDataDocOriginario = woCte.AbrirNotasCTe(True,
                                                "NotaSaidaCTe.ChaveAcessoCTe = '" & woCte.CTeIdentificacao.CampoPorNome("ChaveAcessoCTe") & "' And NotaSaidaCTe.CodEmpresa = " & woCte.CTeIdentificacao.CampoPorNome("CodEmpresa"),
                                                "Join NotaSaidaCTe On NotaSaida.Numero = NotaSaidaCTe.Numero And NotaSaida.CodEmpresa = NotaSaidaCTe.CodEmpresaNotaSaida")
            wiDocType = 2
        End If

        'Define o número de linhas a serem inseridas para preencher o espaço da DetailBand
        If woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalAereo Then
            wiCount = 10
            wiDiferenca = 2
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalAquaviario Then
            wiCount = 15
            wiDiferenca = -3
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalDutoviario Then
            wiCount = 24
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalFerroviario Then
            wiCount = 24
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalRodoviario Then
            If woCte.CTeModalRodoviario.CampoPorNome("IndicadorLotacao") = True Then
                wiCount = 5
                wiDiferenca = 0
                wiQtdLinhasPorPagina = 47
            Else
                wiCount = (woDataDocOriginario.Rows.Count \ 2) + (woDataDocOriginario.Rows.Count Mod 2)
            End If
        End If

        wiCount -= wiDiferenca

        For i As Integer = 1 To wiCount
            woDataSetDetail.Rows.Add()
        Next

        DataSource = woDataSetDetail
    End Sub
    Private Sub MFLoadDataModal()
        Dim rptModal As New xrModais
        Dim rptModal1 As New xrModais
        rptModal.LoadDataModal(woCte)
        rptModal1.LoadDataModal(woCte)
        If woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalAereo Then
            gfModal = rptModal.gfModalAereo
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalAquaviario Then
            gfModal = rptModal.gfModalAquaviario
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalRodoviario Then
            If woCte.CTeModalRodoviario.CampoPorNome("IndicadorLotacao") = True Then
                gfModal = rptModal.gfModalRodoviarioLotacao
            Else
                gfModal = rptModal.gfModalRodoviarioFracionada
            End If
            txtNumDocCTe3.Text = woCte.CTeIdentificacao.CampoPorNome("NumeroCte")
            txtSerieCTe3.Text = woCte.CTeIdentificacao.CampoPorNome("SerieCte")
        End If
        gfModal.Parent = Me
    End Sub
    Private Sub MFConfigReport()
        ''ghDetailHead.Level = 0
        ''ghCtePadrao.Level = 1
        ''ghHeadDetail.Level = 2

        ''ghCtePadrao.Visible = True
        ''pnlComponentesValor.Parent = ghCtePadrao
        ''pnlComponentesValor.Location = New Point(22, 65)
        ''gfModal.Visible = True

        lblTitulo1A.Text = "TP DOC"
        lblTitulo3A.Text = "SÉRIE/NRO DOCUMENTO"
        lblTitulo1B.Text = "TP DOC"
        lblTitulo3B.Text = "SÉRIE/NRO DOCUMENTO"
        lblTitulo1A.Size = New Size(83, 12)
        lblTitulo1B.Size = New Size(83, 12)
        txtTipoDoc1.Size = New Size(83, 12)
        txtTipoDoc2.Size = New Size(83, 12)
        lblTitulo0.Text = "DOCUMENTOS ORIGINÁRIOS"
        lblTituloComponentes.Text = "COMPONENTES DO VALOR DA PRESTAÇÃO DO SERVIÇO"
        ''ghCtePadrao.Visible = True

        ''gfObservacoes.Level = 1
        ''gfProdutosPerigosos.Level = 2
        ''gfModal.Level = 3
        ''gfCTe.Level = 4
        ''gfCanhoto.Level = 5
        Select Case TipoAmbiente
            Case enTipoAmbiente.Producao
                Me.Watermark.Text = ""
                Me.Watermark.TextDirection = DevExpress.XtraPrinting.Drawing.DirectionMode.ForwardDiagonal
                Me.Watermark.TextTransparency = 255
            Case enTipoAmbiente.Homolog
                Me.Watermark.Text = "SEM VALOR FISCAL"
                Me.Watermark.TextDirection = DevExpress.XtraPrinting.Drawing.DirectionMode.ForwardDiagonal
                Me.Watermark.TextTransparency = 130
        End Select
    End Sub
    Private Sub dtDocumentos_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles dtDocumentos.BeforePrint
        Select Case wiDocType
            Case 0
                wiRowPos += 1
                If MFEmpty(MFGetValuePos(wiRowPos, "ChaveAcesso")) Then
                    txtTipoDoc1.Text = MFGetValuePos(wiRowPos, "TipoDocumento")
                    txtCnpjDoc1.Text = IIf(txtTipoDoc1.Text <> "", MFFormatarCPFCNPJ(MFGetValuePos(wiRowPos, "CGC_CPF")), "") 'Necessário para evitar o preenchimento do campo nas linhas vazias
                    txtSerieDoc1.Text = IIf(txtTipoDoc1.Text <> "", MFGetValuePos(wiRowPos, "Serie") & "/" & MFGetValuePos(wiRowPos, "NumeroDoc"), "")
                Else
                    Dim woNFe As New CEOSoftware.ERP.NFe.Util.ChaveAcesso(MFGetValuePos(wiRowPos, "ChaveAcesso"))
                    txtTipoDoc1.Text = "NF-e"
                    txtCnpjDoc1.Text = IIf(txtTipoDoc1.Text <> "", woNFe.Chave, "") 'Necessário para evitar o preenchimento do campo nas linhas vazias
                    txtSerieDoc1.Text = IIf(txtTipoDoc2.Text <> "", MFStrZero(woNFe.Serie, 3) & "/" & MFVal(MFSomenteNumero(woNFe.Numero)), "")
                End If

                wiRowPos += 1
                If MFEmpty(MFGetValuePos(wiRowPos, "ChaveAcesso")) Then
                    txtTipoDoc2.Text = MFGetValuePos(wiRowPos, "TipoDocumento")
                    txtCnpjDoc2.Text = IIf(txtTipoDoc2.Text <> "", MFFormatarCPFCNPJ(MFGetValuePos(wiRowPos, "CGC_CPF")), "")
                    txtSerieDoc2.Text = IIf(txtTipoDoc2.Text <> "", MFGetValuePos(wiRowPos, "Serie") & "/" & MFGetValuePos(wiRowPos, "NumeroDoc"), "")
                Else
                    Dim woNFe As New CEOSoftware.ERP.NFe.Util.ChaveAcesso(MFGetValuePos(wiRowPos, "ChaveAcesso"))
                    txtTipoDoc2.Text = "NF-e"
                    txtCnpjDoc2.Text = IIf(txtTipoDoc2.Text <> "", woNFe.Chave, "")
                    txtSerieDoc2.Text = IIf(txtTipoDoc2.Text <> "", MFStrZero(woNFe.Serie, 3) & "/" & MFVal(MFSomenteNumero(woNFe.Numero)), "")
                End If
            Case 1
                wiRowPos += 1
                If woDataDocOriginario.Rows.Count > wiRowPos Then
                    txtTipoDoc1.Text = MFGetValuePos(wiRowPos, "NF")
                    txtCnpjDoc1.Text = MFFormatarCPFCNPJ(MFGetValuePos(wiRowPos, "CGC_CPF"))
                    txtSerieDoc1.Text = MFGetValuePos(wiRowPos, "docNF")
                Else
                    txtTipoDoc1.Text = ""
                    txtCnpjDoc1.Text = ""
                    txtSerieDoc1.Text = ""
                End If

                wiRowPos += 1

                If woDataDocOriginario.Rows.Count > wiRowPos Then
                    txtTipoDoc2.Text = MFGetValuePos(wiRowPos, "NF")
                    txtCnpjDoc2.Text = MFFormatarCPFCNPJ(MFGetValuePos(wiRowPos, "CGC_CPF"))
                    txtSerieDoc2.Text = MFGetValuePos(wiRowPos, "docNF")
                Else
                    txtTipoDoc2.Text = ""
                    txtCnpjDoc2.Text = ""
                    txtSerieDoc2.Text = ""
                End If
            Case 2
                wiRowPos += 1
                If woDataDocOriginario.Rows.Count > wiRowPos Then
                    txtTipoDoc1.Text = "NF-E"

                    ''If MFGetValuePos(wiRowPos, "NFeChaveAcesso").Trim <> "" Then
                    ''txtCnpjDoc1.SizeF = New SizeF(290, 12)
                    txtCnpjDoc1.Text = MFGetValuePos(wiRowPos, "NFeChaveAcesso")
                    txtSerieDoc1.Text = MFGetValuePos(wiRowPos, "docNF")
                    txtSerieDoc1.Visible = True
                    ''Else
                    ''    txtCnpjDoc1.Text = MFFormatarCPFCNPJ(MFGetValuePos(wiRowPos, "CGC_CPF"))
                    ''    txtSerieDoc1.Text = MFGetValuePos(wiRowPos, "docNF")
                    ''    txtSerieDoc1.Visible = True
                    ''End If
                Else
                    txtTipoDoc1.Text = ""
                    txtCnpjDoc1.Text = ""
                    txtSerieDoc1.Text = ""
                    txtSerieDoc1.Visible = False
                End If

                wiRowPos += 1

                If woDataDocOriginario.Rows.Count > wiRowPos Then
                    txtTipoDoc2.Text = "NF-E"

                    ''If MFGetValuePos(wiRowPos, "NFeChaveAcesso").Trim <> "" Then
                    ''txtCnpjDoc2.SizeF = New SizeF(290, 12)
                    txtCnpjDoc2.Text = MFGetValuePos(wiRowPos, "NFeChaveAcesso")
                    txtSerieDoc2.Text = MFGetValuePos(wiRowPos, "docNF")
                    txtSerieDoc2.Visible = True
                    'Else
                    '    txtCnpjDoc2.Text = MFFormatarCPFCNPJ(MFGetValuePos(wiRowPos, "CGC_CPF"))
                    '    txtSerieDoc2.Text = MFGetValuePos(wiRowPos, "docNF")
                    '    txtSerieDoc2.Visible = True
                    'End If
                Else
                    txtTipoDoc2.Text = ""
                    txtCnpjDoc2.Text = ""
                    txtSerieDoc2.Text = ""
                    txtSerieDoc2.Visible = False
                End If
            Case 3
                wiRowPos += 1
                txtCnpjDoc1.Visible = False
                txtCnpjDoc2.Visible = False
                If woDataDocOriginario.Rows.Count > wiRowPos Then
                    txtTipoDoc1.Text = MFGetValuePos(wiRowPos, "ChaveCTeComplementoValores")
                    txtSerieDoc1.Text = MFGetValuePos(wiRowPos, "ValorTotalServico")
                Else
                    txtTipoDoc1.Text = ""
                    txtSerieDoc1.Text = ""
                End If

                wiRowPos += 1
                If woDataDocOriginario.Rows.Count > wiRowPos Then
                    txtTipoDoc2.Text = MFGetValuePos(wiRowPos, "ChaveCTeComplementoValores")
                    txtSerieDoc2.Text = MFGetValuePos(wiRowPos, "ValorTotalServico")
                Else
                    txtTipoDoc2.Text = ""
                    txtSerieDoc2.Text = ""
                End If
        End Select

    End Sub
    Private Function MFGetValuePos(ByVal Pos As Integer, ByVal Field As String) As String
        Dim Resultado As String = ""

        If woDataDocOriginario.Rows.Count > Pos Then
            Select Case Field
                Case "docNF"
                    Resultado = MFStrZero(woDataDocOriginario.Rows(Pos)("SerieFiscal"), 3) & "/" & MFVal(MFSomenteNumero(woDataDocOriginario.Rows(Pos)("Numero")))

                Case "TipoDocumento"
                    Resultado = IIf(woDataDocOriginario.Rows(Pos)(Field) = "00", "DECLARAÇÃO", "OUTROS")

                Case "NF"
                    Select Case woDataDocOriginario.Rows(Pos)("CodOficialModeloDF")
                        Case "01", "1A", "1B"
                            Resultado = "NF01"
                        Case "04"
                            Resultado = "NF04"
                    End Select

                Case Else
                    Resultado = woDataDocOriginario.Rows(Pos)(Field)
            End Select
        End If

        Return Resultado
    End Function
    Private Sub SalvarPDF(ByRef pDanfe As rptDactePadrao3a)
        Dim wsNomeArquivo As String = $"{woCte.CTeIdentificacao.CampoPorNome("NumeroChaveAcessoCTe")}-cte.pdf"
        UtilNFe.CNPJEmpresa = woCte.CTeIdentificacao.CampoPorNome("CnpjEmitente")
        UtilNFe.Serie = MFVal(woCte.CTeIdentificacao.CampoPorNome("SerieCte"))
        UtilNFe.Modelo = "57"
        UtilNFe.DataEmissao = woCte.CTeIdentificacao.CampoPorNome("DataEmissao")

        Dim wsDiretorioArquivoXML As String = woConfig.DiretorioArquivosCTe.ToString
        wsDiretorioArquivoXML = System.IO.Path.Combine(wsDiretorioArquivoXML, UtilNFe.DiretorioEspecifico())
        If Not MFExisteDiretorio(wsDiretorioArquivoXML) Then
            MFCriarDiretorio(wsDiretorioArquivoXML)
        End If
        wsNomeArquivo = System.IO.Path.Combine(wsDiretorioArquivoXML, wsNomeArquivo)
        If MFExisteArquivo(wsNomeArquivo) Then
            MFExcluirArquivo(wsNomeArquivo)
        End If
        pDanfe.ExportToPdf(wsNomeArquivo)
    End Sub
End Class