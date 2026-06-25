Imports System.Drawing

Imports DevExpress.XtraReports.UI

Public Class xrPedidos
    Inherits CEOSoftware.ERP.Imprime.xrNovoRelatorio

    Private Shared Property ImgLogoAnterior As System.Drawing.Image

    Private Const CNT_QUERY As String = _
    "select " & vbCrLf & _
    "    E.RazaoSocial," & vbCrLf & _
    "    E.CNPJ," & vbCrLf & _
    "    N.NomeCliente," & vbCrLf & _
    "    N.CGC_CPF," & vbCrLf & _
    "    N.Numero," & vbCrLf & _
    "    N.ValorNota," & vbCrLf & _
    "    N.FretePorConta," & vbCrLf & _
    "    P.CodOriginal," & vbCrLf & _
    "    p.RegistroMS," & vbCrLf & _
    "    ME.CodProduto," & vbCrLf & _
    "    ME.DescricaoProduto," & vbCrLf & _
    "    ME.Unidade," & vbCrLf & _
    "    ME.Quantidade," & vbCrLf & _
    "    ME.PrecoUnitario," & vbCrLf & _
    "    ME.PercentualDesconto," & vbCrLf & _
    "    cast(V.CodVendedor as varchar) + ' - ' + cast(V.NomeVendedor as varchar) as Vendedor," & vbCrLf & _
    "    cast(CP.CodCondicao as varchar) + ' - ' + cast(CP.NomeCondicao as varchar) as CondicaoPagamento," & vbCrLf & _
    "    N.DataEmissao," & vbCrLf & _
    "    Clientes.TipoTelefone1," & vbCrLf & _
    "    Clientes.Telefone1," & vbCrLf & _
    "    Clientes.TipoTelefone2," & vbCrLf & _
    "    Clientes.Telefone2," & vbCrLf & _
    "    Clientes.TipoTelefone3," & vbCrLf & _
    "    Clientes.Telefone3," & vbCrLf & _
    "    Clientes.TipoTelefone4," & vbCrLf & _
    "    Clientes.Telefone4," & vbCrLf & _
    "    Clientes.Contato," & vbCrLf & _
    "    Clientes.Email," & vbCrLf & _
    "    ISNULL(Cirurgias.idCirurgia, '') as idCirurgia," & vbCrLf & _
    "    ISNULL(Cirurgias.NomePaciente, '') as NomePaciente," & vbCrLf & _
    "    ISNULL(Cirurgias.NumProntuario, '') as NumProntuario," & vbCrLf & _
    "    ISNULL(ClienteConvenio.RazaoSocial, '') as NomeConvenio," & vbCrLf & _
    "    ISNULL(ClienteMedico.RazaoSocial, '') as NomeMedico," & vbCrLf & _
    "    ISNULL(ProcedimentoCirurgico.NomeProcedimentoCirurgico, '') as NomeProcedimentoCirurgico," & vbCrLf & _
    "    (Select Conteudo from EmpresasConfiguracaoVariavel Where NomeVariavel = 'CodAnvisa' And CodEmpresa = 1) as CodAnvisa," & vbCrLf & _
    "	(Select Conteudo from EmpresasConfiguracaoVariavel Where NomeVariavel = 'DataValidadeAnvisa' And CodEmpresa = 1) as DataValidadeAnvisa" & vbCrLf & _
    "from" & vbCrLf & _
    "    MovimentoEstoque ME" & vbCrLf & _
    "    join NotaSaida N on (N.CodEmpresa = ME.CodEmpresa and N.Numero = ME.Numero)" & vbCrLf & _
    "    join Produtos P on (P.CodProduto = ME.CodProduto)" & vbCrLf & _
    "    join Empresas E on (E.CodEmpresa = ME.CodEmpresa)" & vbCrLf & _
    "    join Vendedores V on (V.CodVendedor = N.CodVendedor)" & vbCrLf & _
    "    join CondicaoPagamento CP on (CP.CodCondicao = N.CodCondicao)" & vbCrLf & _
    "    join Clientes on (Clientes.CodCliente = N.CodCliente)" & vbCrLf & _
    "    left join NotaSaidaAdicionais on (N.Numero = NotaSaidaAdicionais.Numero and N.CodEmpresa = NotaSaidaAdicionais.CodEmpresa)" & vbCrLf & _
    "    left join Cirurgias on (NotaSaidaAdicionais.idCirurgia = Cirurgias.idCirurgia)" & vbCrLf & _
    "    left join Clientes as ClienteConvenio on (Cirurgias.CodClienteConvenio = ClienteConvenio.CodCliente)" & vbCrLf & _
    "    left join Clientes as ClienteMedico on (Cirurgias.CodClienteConvenio = ClienteMedico.CodCliente)" & vbCrLf & _
    "    left join ProcedimentoCirurgico on (Cirurgias.CodProcedimentoCirurgico = ProcedimentoCirurgico.CodProcedimentoCirurgico)" & vbCrLf & _
    "where" & vbCrLf & _
    "    E.CodEmpresa = @CodEmpresa" & vbCrLf & _
    "    and N.Numero = '@Numero'" & vbCrLf & _
    "Order By ME.OrdemItem"

    Public Shared Sub ExibirRelatorio(ByVal CodEmpresa As Integer, ByVal Numero As String)
        Dim woRelatorio As New xrPedidos
        woRelatorio.tblPedido = woERP.dbADO.DataTable(CNT_QUERY.Replace("@CodEmpresa", CodEmpresa).Replace("@Numero", Numero))
        woRelatorio.DataSource = woRelatorio.tblPedido

        woRelatorio.Parameters("pCodNomeEmpresa").Value = woERP.Configuracao.Empresa.Codigo & " - " & woERP.Configuracao.Empresa.NomeFantasia ''Empresa
        woRelatorio.Parameters("pCodNomeUsuario").Value = woERP.Configuracao.Usuario.Codigo & " - " & woERP.Configuracao.Usuario.Nome ''Usuario
        woRelatorio.Parameters("pVersao").Value = woERP.SistemaVersao
        woRelatorio.Parameters("pNomeRelatorio").Value = "Orçamento de Pedido"
        woRelatorio.Parameters("pLogradouro").Value = woERP.Configuracao.Empresa.Endereco.Logradouro
        woRelatorio.Parameters("pNumEnd").Value = woERP.Configuracao.Empresa.Endereco.NumeroEnd
        woRelatorio.Parameters("pComplemento").Value = woERP.Configuracao.Empresa.Endereco.Complemento
        woRelatorio.Parameters("pBairro").Value = woERP.Configuracao.Empresa.Endereco.Bairro
        woRelatorio.Parameters("pCidade").Value = woERP.Configuracao.Empresa.Endereco.Cidade
        woRelatorio.Parameters("pEstado").Value = woERP.Configuracao.Empresa.Endereco.Estado
        woRelatorio.Parameters("pCep").Value = woERP.Configuracao.Empresa.Endereco.Cep
        woRelatorio.Parameters("pTelefone1").Value = woERP.Configuracao.Empresa.Telefone1
        woRelatorio.Parameters("pFax").Value = woERP.Configuracao.Empresa.Fax
        woRelatorio.Parameters("pCNPJ").Value = woERP.Configuracao.Empresa.CNPJ
        woRelatorio.Parameters("pInscEstadual").Value = woERP.Configuracao.Empresa.InscricaoEstadual
        woRelatorio.Parameters("pEmail").Value = woERP.Configuracao.Empresa.Email.Empresa

        If woERP.Configuracao.Empresa.NomeLogoTipo.Trim <> "" AndAlso System.IO.File.Exists(woERP.Configuracao.Empresa.NomeLogoTipo) Then
            ImgLogoAnterior = CEOSoftware.ERP.Imprime.ImagemLogo

            ''Logo abradi
            Dim wiUltimoIdexBarra As Integer = woERP.Configuracao.Empresa.NomeLogoTipo.LastIndexOf("\")
            Dim wsLogoAbrad As String = woERP.Configuracao.Empresa.NomeLogoTipo.Substring(0, wiUltimoIdexBarra + 1)
            woRelatorio.imgAbraidi.Image = Image.FromFile(CEOSoftware.Util.ConcatFilePath("Abraidi.jpg", wsLogoAbrad))
        End If

        woRelatorio.ShowPreview()
    End Sub

    Private Sub xrPedidos_AfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.AfterPrint

    End Sub
End Class
