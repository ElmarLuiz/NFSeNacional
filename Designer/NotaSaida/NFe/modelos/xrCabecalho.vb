Imports System.Data
Imports CEOSoftware.Util

Public Class xrCabecalho

    Public Property Danfe As Danfe

    Public Function PreencherCabecalhoNota() As Boolean
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)
        Dim wsEndereco As String = ""
        
        wsEndereco = Danfe.Empresa("Endereco").ToString & ", " & Danfe.Empresa("NumeroEnd").ToString
        wsEndereco &= IIf(Danfe.Empresa("Complemento").ToString.Trim = "", vbCrLf, " - " & Danfe.Empresa("Complemento").ToString & vbCrLf).ToString
        wsEndereco &= Danfe.Empresa("Bairro").ToString & " - " & Danfe.Empresa("CEP").ToString & vbCrLf
        wsEndereco &= Danfe.Empresa("Cidade").ToString & "/" & Danfe.Empresa("Estado").ToString & vbCrLf
        wsEndereco &= CEOSoftware.Util.MFFormatarTelefone(Danfe.Empresa("Telefone1").ToString)

        waCampos.Add("RazaoSocialEmitente")
        waCampos.Add("EnderecoEmitente")
        waCampos.Add("NFeChaveAcesso")
        waCampos.Add("NFeChaveAcessoCB")
        waCampos.Add("NaturezaOperacao")
        waCampos.Add("ProtocoloAutorizacao")
        waCampos.Add("InscricaoEstadual")
        waCampos.Add("InscricaoEstadualST")
        waCampos.Add("CNPJ")
        waCampos.Add("TipoNota")
        waCampos.Add("Numero")
        waCampos.Add("SerieNFe")

        waValores.Add(Danfe.Empresa("RazaoSocial").ToString)
        waValores.Add(wsEndereco)
        waValores.Add(Danfe.FormatarChaveAcessoNFe(Danfe.NotaSaida("NFeChaveAcesso").ToString))
        waValores.Add(Danfe.NotaSaida("NFeChaveAcesso").ToString)
        waValores.Add(Danfe.NotaSaida("NomeNatureza").ToString)
        waValores.Add(Danfe.NotaSaida("NFeProtocolo").ToString & "      " & Format(CDate(Danfe.NotaSaida("DataHoraNFeProtocolo").ToString), "dd/MM/yyyy  HH:mm:ss"))
        waValores.Add(Danfe.Empresa("InscricaoEstadual").ToString)
        If Danfe.EmpresasInscricaoEstado IsNot Nothing Then
            waValores.Add(Danfe.EmpresasInscricaoEstado("InscricaoSubTributario").ToString)
        Else
            waValores.Add("")
        End If
        waValores.Add(CEOSoftware.Util.MFFormatarCPFCNPJ(Danfe.Empresa("CNPJ").ToString, False))
        waValores.Add(CInt(Danfe.TipoDeNota).ToString)
        waValores.Add(Danfe.NumeroNFe)
        waValores.Add(Danfe.SerieNFe)

        Danfe.PreencherControle(ghCabecalhoNota.Controls, waCampos, waValores)

        Try
            If Not MFEmpty(Danfe.LogoDANFE) AndAlso MFExisteArquivo(Danfe.LogoDANFE) Then
                pbLogoDanfe.Image = System.Drawing.Image.FromFile(Danfe.LogoDANFE)
            End If
        Catch ex As Exception
            Throw New CEOSoftware.ERP.Excecao.CEOException("Erro ao carregar logo do DANFE " & Danfe.LogoDANFE & vbCrLf & ex.Message, Excecao.ErroTipo.etAcessoArquivo)
        End Try

        Return True
    End Function
    Public Function PreencherDestinatario()
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("RazaoSocial")
        waCampos.Add("CPFCNPJ")
        waCampos.Add("Endereco")
        waCampos.Add("Bairro")
        waCampos.Add("CEP")
        waCampos.Add("Cidade")
        waCampos.Add("Estado")
        waCampos.Add("Telefone1")
        waCampos.Add("InscricaoEstadual")
        waCampos.Add("DataEmissao")
        waCampos.Add("DataEntradaSaida")
        waCampos.Add("HoraEntradaSaida")

        If Danfe.TipoAmbienteNFe = Imprime.Danfe.TipoAmbiente.Homologacao Then
            waValores.Add(Danfe.CNT_RAZAO_SOCIAL_HOMOLOGACAO)
        Else
            waValores.Add(Danfe.NotaSaida("NomeCliente").ToString)
        End If
        waValores.Add(MFFormatarCPFCNPJ(Danfe.NotaSaida("CGC_CPF").ToString))
        waValores.Add(Danfe.NotaSaida("Endereco").ToString & ", " & Danfe.NotaSaida("NumeroEnd").ToString)
        waValores.Add(Danfe.NotaSaida("Bairro").ToString)
        waValores.Add(Danfe.NotaSaida("Cep").ToString)
        waValores.Add(Danfe.NotaSaida("Cidade").ToString)
        waValores.Add(Danfe.NotaSaida("Estado").ToString)
        waValores.Add(MFFormatarTelefone(Danfe.NotaSaida("Telefone1").ToString))
        waValores.Add(Danfe.NotaSaida("Inscricao_RG").ToString)
        If MFFormatarData(CDate(Danfe.NotaSaida("DataEmissao").ToString)) = MFFormatarData(csDataVazia) Then
            waValores.Add("")
        Else
            waValores.Add(MFFormatarData(CDate(Danfe.NotaSaida("DataEmissao").ToString)))
        End If
        If MFFormatarData(CDate(Danfe.NotaSaida("DataEntradaSaida").ToString)) = MFFormatarData(csDataVazia) Then
            waValores.Add("")
        Else
            waValores.Add(MFFormatarData(CDate(Danfe.NotaSaida("DataEntradaSaida").ToString)))
        End If
        waValores.Add(Format(CDate(Danfe.NotaSaida("HoraEntradaSaida").ToString), "HH:mm"))


        Danfe.PreencherControle(ghDestinatarioRemetente.Controls, waCampos, waValores)

        Return True
    End Function
    Public Function PreencherFaturaDuplicata()
        Const CNT_TEXTO_FATURA = "Nº: @Numero Venc: @Data R$ @Valor         " 'Não retirar o espaço
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)
        Dim wsFaturas As New System.Text.StringBuilder
        Dim wiIndex As Integer = 0

        waCampos.Add("FaturaDuplicata")

        For Each woRow As DataRow In Danfe.AReceber.Rows
            wsFaturas.Append(CNT_TEXTO_FATURA.Replace("@Numero", woRow("Numero").ToString).Replace("@Data", MFFormatarData(CDate(woRow("DataVencimento").ToString))).Replace("@Valor", MFFormatarMoeda(MFVal(woRow("Valor").ToString), 2)))
            wiIndex += 1
            If wiIndex = 4 Then
                wiIndex = 0
                wsFaturas.AppendLine("")
            End If
        Next

        waValores.Add(wsFaturas.ToString)

        Danfe.PreencherControle(ghFaturaDuplicata.Controls, waCampos, waValores)

        If txFaturas.Text.Length >= 100 Then
            txFaturas.Font = New System.Drawing.Font(txFaturas.Font.FontFamily, 7, txFaturas.Font.Style)
        End If

        Return True
    End Function
    Public Function PreencherValorImposto()
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("Base_ICM")
        waCampos.Add("Valor_ICM")
        waCampos.Add("Base_Substituicao")
        waCampos.Add("Valor_Substituicao")
        waCampos.Add("ValorFrete")
        waCampos.Add("ValorSeguro")
        waCampos.Add("TotalDesconto")
        waCampos.Add("OutrasDespesas")
        waCampos.Add("Valor_IPI")
        waCampos.Add("ValorProdutos")
        waCampos.Add("ValorNota")

        waValores.Add(IIf(MFVal(Danfe.NotaSaida("Base_ICM").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("Base_ICM").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("Valor_ICM").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("Valor_ICM").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("Base_Substituicao").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("Base_Substituicao").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("Valor_Substituicao").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("Valor_Substituicao").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("ValorFrete").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("ValorFrete").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("ValorSeguro").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("ValorSeguro").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("TotalDesconto").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("TotalDesconto").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("OutrasDespesas").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("OutrasDespesas").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("Valor_IPI").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("Valor_IPI").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("ValorProdutos").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("ValorProdutos").ToString), 2)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("ValorNota").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("ValorNota").ToString), 2)).ToString)

        Danfe.PreencherControle(Me.ghCalculoImposto.Controls, waCampos, waValores)

        Return True
    End Function
    Public Function PreencherTransportador()
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)

        waCampos.Add("PlacaTransportador")
        waCampos.Add("FretePorConta")
        waCampos.Add("Volumes")
        waCampos.Add("Especie")
        waCampos.Add("NumeroEspecie")
        waCampos.Add("PesoLiquido")
        waCampos.Add("PesoBruto")
        waCampos.Add("NomeTransportador")
        waCampos.Add("EstadoVeiculo")
        waCampos.Add("CGC_CPF")
        waCampos.Add("Endereco")
        waCampos.Add("Cidade")
        waCampos.Add("EstadoTransportador")
        waCampos.Add("Inscricao_RG")
        waCampos.Add("Marca")

        waValores.Add(Danfe.NotaSaida("PlacaTransportador").ToString)
        waValores.Add(Danfe.NomeTipoFrete(CInt(Danfe.NotaSaida("FretePorConta").ToString)))
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("Volumes").ToString) = 0, "", MFVal(Danfe.NotaSaida("Volumes").ToString)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("Volumes").ToString) = 0, "", MFVal(Danfe.NotaSaida("Especie").ToString.Trim)).ToString) 'Se tem volume, preenche a Especie
        waValores.Add(Danfe.NotaSaida("NumeroEspecie").ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("PesoLiquido").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("PesoLiquido").ToString), 3)).ToString)
        waValores.Add(IIf(MFVal(Danfe.NotaSaida("PesoBruto").ToString) = 0, "", MFFormatarMoeda(MFVal(Danfe.NotaSaida("PesoBruto").ToString), 3)).ToString)
        waValores.Add(Danfe.NotaSaida("NomeTransportador").ToString)
        waValores.Add(Danfe.NotaSaida("EstadoVeiculo").ToString)
        waValores.Add(Danfe.NotaSaida("CGC_CPFTransportador").ToString)
        waValores.Add(Danfe.NotaSaida("EnderecoTransportador").ToString)
        waValores.Add(Danfe.NotaSaida("CidadeTransportador").ToString)
        waValores.Add(Danfe.NotaSaida("EstadoTransportador").ToString)
        waValores.Add(Danfe.NotaSaida("Inscricao_RGTransportador").ToString)
        waValores.Add("")

        Danfe.PreencherControle(ghTransportador.Controls, waCampos, waValores)

        Return True
    End Function
End Class