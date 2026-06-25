Imports System.Data
Imports CEOSoftware.ADO
Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Security.Permissions

Public Class xrModeloEMPILHATEC
    Private dtTabelaNotaSaida As New DataTable
    Private woProdutos As New xrEMPILHATEC_Produtos
    Private woReportSub1 As New xrEMPILHATEC
    Private woReportSub2 As New xrEMPILHATEC
    Private woReportSub3 As New xrEMPILHATEC

    Public Sub Imprimir(ByVal pNumero As String, ByVal pCodEmpresa As Integer)
        Dim woSQL As New SQL
        'Nota
        woSQL.TabelaPrincipal("NotaSaida")
        'Empresa
        woSQL.CampoRetorno("('Recebi(emos) de ' +  UPPER(Empresas.RazaoSocial) + ' a locação constantes desta FATURA') as Recebemos")
        woSQL.CampoRetorno(String.Format("(select isnull(Conteudo,'')  from EmpresasConfiguracaoVariavel where  CodEmpresa = {0} and NomeVariavel = 'CMCMunicipio') AS CMCMunicipio", pCodEmpresa))
        woSQL.CampoRetorno("Empresas.NomeLogoTipo as LogoEmpresa")
        woSQL.CampoRetorno("Empresas.NomeEmpresa as NomeEmpresa", "Empresas.RazaoSocial as RazaoSocialEmpresa")
        woSQL.CampoRetorno("Empresas.Endereco + ' - ' + Empresas.NumeroEnd + CASE WHEN Empresas.Complemento = '' THEN '' ELSE + ' - ' + Empresas.Complemento END AS EnderecoEmpresa", "Empresas.Bairro AS BairroEmpresa")
        woSQL.CampoRetorno("Empresas.Cep + ' - ' + Empresas.Cidade + ' - ' + Empresas.Estado AS CepCidEstEmpresa")
        woSQL.CampoRetorno("Empresas.Telefone1 AS TelEmpresa", "Empresas.Fax AS FaxEmpresa", "Empresas.EMail AS EmailEmpresa")
        woSQL.CampoRetorno("Empresas.CNPJ as CNPJEmpresa", "Empresas.InscricaoEstadual as InscricaoEstadualEmpresa", "Empresas.InscricaoMunicipal as InscricaoMunicipalEmpresa")
        'Cliente
        woSQL.CampoRetorno("Clientes.RazaoSocial", "Clientes.CGC_CPF")
        woSQL.CampoRetorno("Clientes.Inscricao_RG", "Clientes.InscricaoMunicipal")
        woSQL.CampoRetorno("Clientes.Endereco + ' - ' + Clientes.NumeroEnd + CASE WHEN Clientes.Complemento = '' THEN '' ELSE + ' - ' + Clientes.Complemento END AS EnderecoCliente", "Clientes.Bairro")
        woSQL.CampoRetorno("Clientes.Cep ", " Clientes.Cidade ", " Clientes.Estado")
        'Nota
        woSQL.CampoRetorno("NotaSaida.Numero as NumeroNota", "NotaSaida.DataEmissao as DataEmissaoNota", "NotaSaida.ValorNota as ValorNota")
        woSQL.CampoRetorno("NotaSaidaAdicionais.ObservacaoNF", "SerieNotaFiscal.ECFMsgPadrao")
        'MovimentoEstoque
        woSQL.CampoRetorno("MovimentoEstoque.CodProduto", "MovimentoEstoque.DescricaoProduto")
        woSQL.CampoRetorno("MovimentoEstoque.PrecoUnitario", "MovimentoEstoque.TotalProduto", "MovimentoEstoque.Quantidade", "MovimentoEstoque.UnidadeSaida")
        'NaturezaOperacao
        woSQL.CampoRetorno("NaturezaOperacao.NomeNatureza")
        'NotaSaidaTransportador
        woSQL.CampoRetorno("NotaSaidaTransportador.NomeTransportador")

        'Relacionamento MovimentoEstoque
        woSQL.Relacionar("NotaSaida", "Numero", "MovimentoEstoque", "Numero")
        woSQL.Relacionar("NotaSaida", "CodEmpresa", "MovimentoEstoque", "CodEmpresa")
        woSQL.Relacionar("NotaSaida", "Serie", "MovimentoEstoque", "SerieOrigem")
        'Relacionamento SerieNotaFiscal
        woSQL.Relacionar("NotaSaida", "Serie", "SerieNotaFiscal", "Serie")
        'Relacionamento Empresas
        woSQL.Relacionar("NotaSaida", "CodEmpresa", "Empresas", "CodEmpresa")
        'Relacionamento Clientes
        woSQL.Relacionar("NotaSaida", "CodCliente", "Clientes", "CodCliente")
        'Relacionamento NotaSaidaAdicionais
        woSQL.Relacionar("NotaSaida", "Numero", "NotaSaidaAdicionais", "Numero")
        woSQL.Relacionar("NotaSaida", "CodEmpresa", "NotaSaidaAdicionais", "CodEmpresa")
        'Relacionamento NaturezaOperacao
        woSQL.Relacionar("NotaSaida", "CodFiscal", "NaturezaOperacao", "CodFiscal")
        'Relacionamento NotaSaidaTransportador
        woSQL.Relacionar("+NotaSaida", "CodEmpresa", "NotaSaidaTransportador", "CodEmpresa")
        woSQL.Relacionar("+NotaSaida", "Numero", "NotaSaidaTransportador", "Numero")

        woSQL.SelecionarCampo(SQL.TipoCampo.csNumerico, "NotaSaida.CodEmpresa", pCodEmpresa, "=")
        woSQL.SelecionarCampo(SQL.TipoCampo.csString, "NotaSaida.Numero", pNumero, "=")

        dtTabelaNotaSaida = woERP.dbADO.DataTable(woSQL.SQLSelecao)

        For Each woRow In dtTabelaNotaSaida.Rows
            If Not MFEmpty(woRow("ObservacaoNF")) Then
                Dim drRow As DataRow
                drRow = dtTabelaNotaSaida.NewRow()
                drRow("DescricaoProduto") = woRow("ObservacaoNF")
                dtTabelaNotaSaida.Rows.Add(drRow)
                Exit For
            End If
        Next

        'Produtos
        woProdutos.DataSource = dtTabelaNotaSaida

        '1° Via - Cliente
        woReportSub1.DataSource = dtTabelaNotaSaida
        woReportSub1.xrProdutos.ReportSource = woProdutos
        woReportSub1.lbVia.Text = "1ª Via - Destinatário"
        ''verifica se o caminho existe e pega a imagem.
        If IO.File.Exists(dtTabelaNotaSaida.Rows(0)("LogoEmpresa")) Then
            DirectCast(woReportSub1.Report.FindControl("imgLogo", True), XRPictureBox).Image = System.Drawing.Image.FromFile(dtTabelaNotaSaida.Rows(0)("LogoEmpresa"))
        End If
        Me.xrsEMPILHATECDestinatario.ReportSource = woReportSub1

        '2° Via - Contabilidade
        woReportSub2.DataSource = dtTabelaNotaSaida
        woReportSub2.xrProdutos.ReportSource = woProdutos
        woReportSub2.lbVia.Text = "2ª Via - Emitente"
        If IO.File.Exists(dtTabelaNotaSaida.Rows(0)("LogoEmpresa")) Then
            DirectCast(woReportSub2.Report.FindControl("imgLogo", True), XRPictureBox).Image = System.Drawing.Image.FromFile(dtTabelaNotaSaida.Rows(0)("LogoEmpresa"))
        End If
        Me.xrsEMPILHATECEmitente.ReportSource = woReportSub2

        '3° Via - Arquivo
        woReportSub3.DataSource = dtTabelaNotaSaida
        woReportSub3.xrProdutos.ReportSource = woProdutos
        woReportSub3.lbVia.Text = "3ª Via - Contabilidade"
        If IO.File.Exists(dtTabelaNotaSaida.Rows(0)("LogoEmpresa")) Then
            DirectCast(woReportSub3.Report.FindControl("imgLogo", True), XRPictureBox).Image = System.Drawing.Image.FromFile(dtTabelaNotaSaida.Rows(0)("LogoEmpresa"))
        End If
        Me.xrsEMPILHATECContabilidade.ReportSource = woReportSub3

        Me.ShowPreview()
    End Sub

End Class