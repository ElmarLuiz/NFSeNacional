Imports System.Data
Imports CEOSoftware.ADO
Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Security.Permissions

Public Class xrModeloCBMAP02
    Private dtTabelaNotaSaida As New DataTable
    Private dtTabelaAreceber As New DataTable
    Private woFormaPagamento As New xrCBMAP02_FormasPagamento
    Private woProdutos As New xrCBMAP02_Produtos
    Private woReportSub1 As New xrCBMAP02
    Private woReportSub2 As New xrCBMAP02
    Private woReportSub3 As New xrCBMAP02

    Public Sub Imprimir(ByVal pNumero As String, ByVal pCodEmpresa As Integer)
        Dim woSQL As New SQL
        'Nota
        woSQL.TabelaPrincipal("NotaSaida")
        'Empresa
        woSQL.CampoRetorno("Empresas.NomeLogoTipo as LogoEmpresa")
        woSQL.CampoRetorno("Empresas.NomeEmpresa as NomeEmpresa", "Empresas.RazaoSocial as RazaoSocialEmpresa")
        woSQL.CampoRetorno("Empresas.Endereco + ' - ' + Empresas.NumeroEnd + CASE WHEN Empresas.Complemento = '' THEN '' ELSE + ' - ' + Empresas.Complemento END + ' - ' + Empresas.Bairro AS EnderecoEmpresa")
        woSQL.CampoRetorno("Empresas.Cep + ' - ' + Empresas.Cidade + ' - ' + Empresas.Estado AS CepCidEstEmpresa")
        woSQL.CampoRetorno("Empresas.Telefone1 AS TelEmpresa", "Empresas.Fax AS FaxEmpresa", "Empresas.EMail AS EmailEmpresa")
        woSQL.CampoRetorno("Empresas.CNPJ as CNPJEmpresa", "Empresas.InscricaoEstadual as InscricaoEstadualEmpresa", "Empresas.InscricaoMunicipal as InscricaoMunicipalEmpresa")
        woSQL.CampoRetorno("'Recebi(emos) de ' + Empresas.NomeEmpresa + ', os serviços constantes desta fatura de locação de bens móveis indicada ao lado.' as MSGRecibo")
        'Cliente
        woSQL.CampoRetorno("Clientes.NomeCliente", "Clientes.CGC_CPF")
        woSQL.CampoRetorno("Clientes.Inscricao_RG", "Clientes.InscricaoMunicipal")
        woSQL.CampoRetorno("Clientes.Endereco + ' - ' + Clientes.NumeroEnd + CASE WHEN Clientes.Complemento = '' THEN '' ELSE + ' - ' + Clientes.Complemento END + ' - ' + Clientes.Bairro AS EnderecoCliente")
        woSQL.CampoRetorno("Clientes.Cep + ' - ' + Clientes.Cidade + ' - ' + Clientes.Estado AS CepCidEstCliente")
        'Nota
        woSQL.CampoRetorno("NotaSaida.Numero as NumeroNota", "NotaSaida.DataEmissao as DataEmissaoNota", "NotaSaida.ValorNota as ValorNota")
        woSQL.CampoRetorno("NotaSaidaAdicionais.ObservacaoNF", "SerieNotaFiscal.ECFMsgPadrao")
        'MovimentoEstoque
        woSQL.CampoRetorno("MovimentoEstoque.CodProduto", "MovimentoEstoque.DescricaoProduto")
        woSQL.CampoRetorno("MovimentoEstoque.PrecoUnitario", "MovimentoEstoque.TotalProduto", "MovimentoEstoque.Quantidade")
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

        woSQL.SelecionarCampo(SQL.TipoCampo.csNumerico, "NotaSaida.CodEmpresa", pCodEmpresa, "=")
        woSQL.SelecionarCampo(SQL.TipoCampo.csString, "NotaSaida.Numero", pNumero, "=")

        dtTabelaNotaSaida = woERP.dbADO.DataTable(woSQL.SQLSelecao)

        ''Areceber
        woSQL.TabelaPrincipal("aReceber")
        woSQL.CampoRetorno("CONVERT(varchar(3), ROW_NUMBER() OVER (ORDER BY DataVencimento ASC)) + ' º' AS Parcela, DataVencimento")
        woSQL.SelecionarCampo(SQL.TipoCampo.csNumerico, "aReceber.CodEmpresa", pCodEmpresa, "=")
        woSQL.SelecionarCampo(SQL.TipoCampo.csString, "aReceber.NumeroNFOrigem", pNumero, "=")

        dtTabelaAreceber = woERP.dbADO.DataTable(woSQL.SQLSelecao)

        If dtTabelaNotaSaida.DataSet.Tables.Count = 0 AndAlso dtTabelaNotaSaida.DataSet.Tables(0).Rows.Count = 0 Then
            MFMsgAviso("Não foi possivel imprimir a nota. Registro não encontrado.")
            MFProcessando(False)
            Exit Sub
        End If

        'FormaPagamento
        woFormaPagamento.DataSource = dtTabelaAreceber

        'Produtos
        woProdutos.DataSource = dtTabelaNotaSaida

        '1° Via - Cliente
        woReportSub1.DataSource = dtTabelaNotaSaida
        woReportSub1.xrFormaPagamento.ReportSource = woFormaPagamento
        woReportSub1.xrProdutos.ReportSource = woProdutos
        woReportSub1.lbVia.Text = "1ª Via - Cliente"
        ''verifica se o caminho existe e pega a imagem.
        If IO.File.Exists(dtTabelaNotaSaida.Rows(0)("LogoEmpresa")) Then
            DirectCast(woReportSub1.Report.FindControl("imgLogo", True), XRPictureBox).Image = System.Drawing.Image.FromFile(dtTabelaNotaSaida.Rows(0)("LogoEmpresa"))
        End If
        Me.xrsCBMAPCliente.ReportSource = woReportSub1

        '2° Via - Contabilidade
        woReportSub2.DataSource = dtTabelaNotaSaida
        woReportSub2.xrFormaPagamento.ReportSource = woFormaPagamento
        woReportSub2.xrProdutos.ReportSource = woProdutos
        woReportSub2.lbVia.Text = "2ª Via - Contabilidade"
        If IO.File.Exists(dtTabelaNotaSaida.Rows(0)("LogoEmpresa")) Then
            DirectCast(woReportSub2.Report.FindControl("imgLogo", True), XRPictureBox).Image = System.Drawing.Image.FromFile(dtTabelaNotaSaida.Rows(0)("LogoEmpresa"))
        End If
        Me.xrsCBMAPContabilidade.ReportSource = woReportSub2

        '3° Via - Arquivo
        woReportSub3.DataSource = dtTabelaNotaSaida
        woReportSub3.xrFormaPagamento.ReportSource = woFormaPagamento
        woReportSub3.xrProdutos.ReportSource = woProdutos
        woReportSub3.lbVia.Text = "3ª Via - Arquivo"
        If IO.File.Exists(dtTabelaNotaSaida.Rows(0)("LogoEmpresa")) Then
            DirectCast(woReportSub3.Report.FindControl("imgLogo", True), XRPictureBox).Image = System.Drawing.Image.FromFile(dtTabelaNotaSaida.Rows(0)("LogoEmpresa"))
        End If
        Me.xrsCBMAPArquivo.ReportSource = woReportSub3

        Me.ShowPreview()
    End Sub

End Class