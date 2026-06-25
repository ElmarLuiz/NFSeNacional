Imports CEOSoftware.ADO
Imports CEOSoftware.Util

Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors.Repository
Imports System.Text
Imports System.Windows.Forms
Imports System.IO
Imports System.Data
Imports CEOSoftware.ERP.Imprime.Base.mdlImprimeBase
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CEOSoftware.ERP.Tabelas.Tabelas
Imports CEOSoftware.ERP.Tabelas

Public Class fImportaConsultas
    Inherits DevExpress.XtraEditors.XtraForm

    Public Property Consulta As New MontaConsulta

    Public ReadOnly Property NomeConsulta
        Get
            Return wsNomeConsulta
        End Get
    End Property
    Public Property ListaDeParametros As New List(Of ParametroTipo)

    Private wsNomeConsulta As String = ""

    Private Property ExisteConsulta As Boolean
    Private Property InstrucaoSQL As String
    Private Property Parametros As String
    Private Property CodGrupoConsulta As String
    Private Property NomeGrupoConsulta As String
    Private Property FuncoesLiberadas As String
    Private Property ListaLayout As New List(Of stLayout)
    Private Property ListaFiltros As New List(Of stFiltros)
    Private Property ListaRelatorio As New List(Of stRelatorio)

    Private Const CODGRUPOCONSULTAPADRAO As String = "999"
    Private Const NOMEGRUPOCONSULTAPADRAO As String = "Não Definido"
    Private Const NOVACONSULTA As String = "Nova consulta"
    Private Const SUBSTITUIRCONSULTA As String = "Substituir consulta"

    Private Sub fImportaConsultas_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        MFValidarBotaoNext()

        cbExisteConsulta.StringAdd(New String() {SUBSTITUIRCONSULTA, NOVACONSULTA})
        cbExisteConsulta.Values = New String() {SUBSTITUIRCONSULTA, NOVACONSULTA}
        cbExisteConsulta.ListIndex = 0
        txNovoNomeConsulta.Enabled = False

        cbFuncaoPessoal.Tabela = "FuncaoPessoal"
        cbFuncaoPessoal.CampoMostrar = "NomeFuncao"
        cbFuncaoPessoal.CampoRetorno = "CodFuncao"
        cbFuncaoPessoal.Dados = woERP.dbADO
        cbFuncaoPessoal.Refresh()
        cbFuncaoPessoal.Enabled = False

        txCodGrupoConsulta.CampoRetorno = "CodGrupoConsulta"
        txCodGrupoConsulta.NomeTabela = "GrupoConsulta"
        txCodGrupoConsulta.FiltroSQL = "CodGrupoConsulta <> '" & CODGRUPOCONSULTAPADRAO & "'"
        txCodGrupoConsulta.Dados = woERP.dbADO

        Me.CodGrupoConsulta = CODGRUPOCONSULTAPADRAO
        Me.NomeGrupoConsulta = NOMEGRUPOCONSULTAPADRAO
    End Sub

    Private Sub btAbrirArquivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btAbrirArquivo.Click
        Try
            MFProcessando(True)

            opdLayout.InitialDirectory = My.Settings.LocalGravacao
            If opdLayout.ShowDialog = Windows.Forms.DialogResult.OK Then
                wsNomeConsulta = opdLayout.SafeFileName.Replace(".sql", "")
                Dim wsFullPath As String = opdLayout.FileName.Replace(opdLayout.SafeFileName, "")
                Dim wsLocalLayoutRelatorio As String = wsFullPath & wsNomeConsulta

                My.Settings.LocalGravacao = wsFullPath
                My.Settings.Save()

                txFileName.Text = wsFullPath
                lbNomeConsulta.Text = wsNomeConsulta

                MFExisteConsulta()

                ''Arquivo SQL e Parametros
                Dim woSRConsulta As StreamReader
                InstrucaoSQL = ""
                Parametros = ""

                If MFExisteArquivo(wsFullPath & "\" & wsNomeConsulta & ".sql") Then
                    woSRConsulta = File.OpenText(wsFullPath & "\" & wsNomeConsulta & ".sql")
                    InstrucaoSQL = woSRConsulta.ReadToEnd
                    woSRConsulta.Close()
                    woSRConsulta.Dispose()

                    If InstrucaoSQL.Trim = "" Then
                        Throw New CEOSoftware.ERP.Excecao.CEOException("Consulta informada está em branco.", Excecao.ErroTipo.etValidacaoRegraNegocio)
                    End If
                Else
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Nenhum arquivo de consulta encontrado.", Excecao.ErroTipo.etValidacaoRegraNegocio)
                End If

                CEOSoftware.ERP.Cadastros.Dados.Consulta.ValidaConsulta(InstrucaoSQL)

                If MFExisteArquivo(wsFullPath & "\" & wsNomeConsulta & ".xml") Then
                    woSRConsulta = File.OpenText(wsFullPath & "\" & wsNomeConsulta & ".xml")
                    Parametros = woSRConsulta.ReadToEnd
                    woSRConsulta.Close()
                    woSRConsulta.Dispose()
                End If

                If Parametros.Trim <> "" Then
                    ListaDeParametros = ParametroTipo.XmlParaParametros(Parametros)
                Else
                    If MFPerguntaSimNao("A consulta não possui os parâmetros configurados, deseja importar?") = MsgBoxResult.No Then
                        ''Neste ponto não é possivel importar a consulta e a exceção abaixo não é exibida ao usuário para evitar mais um clique na tela.
                        wpConfiguracao.AllowNext = False
                        Throw New CEOSoftware.ERP.Excecao.CEOException("Operação cancelada pelo usuário.", Excecao.ErroTipo.etExcecaoSilenciosa)
                    End If
                End If

                If Not MFExisteDiretorio(wsLocalLayoutRelatorio) Then
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Diretórios dos arquivos de Layout/Relatórios não encontrado.", Excecao.ErroTipo.etValidacaoRegraNegocio)
                End If

                ''Arquivos Layout/Relatorio
                ListaLayout.Clear()
                ListaRelatorio.Clear()
                ListaFiltros.Clear()
                Dim waArquivos As String() = Directory.GetFiles(wsLocalLayoutRelatorio)
                For Each wsArquivo As String In waArquivos
                    If wsArquivo.ToUpper.EndsWith(".XML") Then
                        woSRConsulta = File.OpenText(wsArquivo)

                        Dim woLayout As New stLayout
                        woLayout.NomeLayout = wsArquivo.Substring(wsArquivo.LastIndexOf("\") + 1, wsArquivo.Length - (wsArquivo.LastIndexOf("\") + 1)).Replace(".xml", "")
                        woLayout.LayoutXML = woSRConsulta.ReadToEnd()
                        ListaLayout.Add(woLayout)

                        woSRConsulta.Close()
                        woSRConsulta.Dispose()
                    ElseIf wsArquivo.ToUpper.EndsWith(".REPX") Then
                        woSRConsulta = File.OpenText(wsArquivo)

                        Dim woRelatorio As New stRelatorio
                        woRelatorio.NomeRelatorio = wsArquivo.Substring(wsArquivo.LastIndexOf("\") + 1, wsArquivo.Length - (wsArquivo.LastIndexOf("\") + 1)).Replace(".repx", "")
                        woRelatorio.LayoutXML = woSRConsulta.ReadToEnd()
                        ListaRelatorio.Add(woRelatorio)

                        woSRConsulta.Close()
                        woSRConsulta.Dispose()
                    ElseIf wsArquivo.ToUpper.EndsWith(".FTR") Then
                        woSRConsulta = File.OpenText(wsArquivo)

                        Dim woFiltro As New stFiltros
                        woFiltro.NomeFiltro = wsArquivo.Substring(wsArquivo.LastIndexOf("\") + 1, wsArquivo.Length - (wsArquivo.LastIndexOf("\") + 1)).Replace(".ftr", "")
                        woFiltro.FiltroConfiguracao = woSRConsulta.ReadToEnd()
                        ListaFiltros.Add(woFiltro)

                        woSRConsulta.Close()
                        woSRConsulta.Dispose()
                    End If
                Next

                MFPreecherListBox()

                MFValidarBotaoNext()

            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub

    Private Sub cbExisteConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbExisteConsulta.Click
        If cbExisteConsulta.SelectedValue = SUBSTITUIRCONSULTA Then
            txNovoNomeConsulta.Enabled = False
        ElseIf cbExisteConsulta.SelectedValue = NOVACONSULTA Then
            txNovoNomeConsulta.Enabled = True
        End If
    End Sub

    Private Sub MFCriarConsulta(ByVal pNomeConsulta As String, ByVal pInstrucaoSQL As String, ByVal pParametros As String)
        Consulta.InserirNovoRegistro()

        Dim rowConsulta As DataRow
        If Consulta.ConsultaSQL.Tables.Rows.Count = 0 Then
            rowConsulta = Consulta.ConsultaSQL.Tables.NewRow()
        Else
            rowConsulta = Consulta.ConsultaSQL.Tables.Rows(0)
        End If

        rowConsulta("idConsulta") = Consulta.ConsultaSQL.CampoPorNome("idConsulta")
        rowConsulta("NomeConsulta") = pNomeConsulta
        rowConsulta("CodUsuario") = woERP.Configuracao.Usuario.Codigo
        rowConsulta("GrupoUsuarioAutorizado") = ""
        rowConsulta("InstrucaoSQL") = pInstrucaoSQL
        rowConsulta("Parametros") = pParametros
        rowConsulta("CodGrupoConsulta") = Me.CodGrupoConsulta

        MFDefinirPermissoes()

        Dim wsArquivo As String = txFileName.Text & NomeConsulta & "\" & NomeConsulta & ".ini"
        Using woArquivo As New CEOSoftware.ArquivoINI(wsArquivo)
            rowConsulta("TipoConsulta") = woArquivo.LerInteger("Consulta", "TipoConsulta", CInt(Imprime.Base.TipoLayout.tlPublico))
        End Using

        Consulta.ConsultaSQL.Rows.Add(rowConsulta)
    End Sub
    Private Sub MFGerarOcorrencias(ByVal psParametrosOld As String, psInstrucaoSQLOld As String)
        If psParametrosOld <> Consulta.ConsultaSQL.CampoPorNome("Parametros") Then
            Ocorrencias.NovaOcorrencia(woERP, Ocorrencias.toUpdate, "", "ConsultaSQL", NomeConsulta, "Alterado valor do campo Parametros.")
        End If

        If psInstrucaoSQLOld <> Consulta.ConsultaSQL.CampoPorNome("InstrucaoSQL") Then
            Ocorrencias.NovaOcorrencia(woERP, Ocorrencias.toUpdate, "", "ConsultaSQL", NomeConsulta, "Alterado valor do campo InstrucaoSQL.")
        End If
    End Sub
    Private Sub MFDefinirPermissoes()
        Me.FuncoesLiberadas = "'" & cbFuncaoPessoal.Text.Replace(", ", "','") & "'"

        Dim wdtFuncoes As DataTable = woERP.dbADO.DataTable("Select CodFuncao, NomeFuncao From FuncaoPessoal")
        Dim woRowsFuncoesLiberadas As DataRow() = wdtFuncoes.Select("NomeFuncao In (" & Me.FuncoesLiberadas & ")")
        Dim woRowsFuncoesBloqueadas As DataRow() = wdtFuncoes.Select("NomeFuncao Not In (" & Me.FuncoesLiberadas & ")")
        Dim wiTotalLiberadas As Integer = woRowsFuncoesLiberadas.Length - 1
        Dim wiTotalBloqueadas As Integer = woRowsFuncoesBloqueadas.Length - 1
        Dim waNomeRotina As String() = New String() {"grp" & Me.CodGrupoConsulta, "cns" & Me.NomeConsulta}
        Dim waDescricaoRotina As String() = New String() {Me.NomeGrupoConsulta, Me.NomeConsulta}

        MFGravarPermissoes(wiTotalLiberadas, True, waNomeRotina, waDescricaoRotina, woRowsFuncoesLiberadas)
        MFGravarPermissoes(wiTotalBloqueadas, False, waNomeRotina, waDescricaoRotina, woRowsFuncoesBloqueadas)
    End Sub

    Private Sub MFGravarPermissoes(ByVal piTotal As Integer, ByVal pbLiberadoSN As Boolean, ByVal paNomeRotina As String(), ByVal paDescricaoRotina As String(), ByVal paFuncoes As DataRow())
        Dim woRow As DataRow
        Dim wbNovaLinha As Boolean = False
        Dim wsNomeSistema As String = My.Application.Info.ProductName
        Dim woFuncaoPessoal As FuncaoPessoal
        Dim wbLiberadoSNAux As Boolean
        Dim wbNovoRegistro As Boolean
        Dim wsMsgOcorrencia As String = ""

        For i As Integer = 0 To piTotal
            woFuncaoPessoal = New FuncaoPessoal
            woFuncaoPessoal.Abrir(New ParametroBusca("CodFuncao", paFuncoes(i)("CodFuncao"), Tabelas.PacoteDados.SqlOperador.Igual))

            For j As Integer = 0 To 1 'Grava as permissões da consulta e do grupo associado à mesma.
                woFuncaoPessoal.MenuEstrutura.AtribuirParametro("NomeSistema", wsNomeSistema, Tabelas.PacoteDados.SqlOperador.Igual)
                woFuncaoPessoal.MenuEstrutura.AtribuirParametro("NomeRotina", paNomeRotina(j), Tabelas.PacoteDados.SqlOperador.Igual)

                woFuncaoPessoal.MenuEstrutura.Abrir()

                If woFuncaoPessoal.MenuEstrutura.Tables.Rows.Count = 0 Then
                    wbNovaLinha = True
                    woFuncaoPessoal.MenuEstrutura.Incluir()
                    woRow = woFuncaoPessoal.MenuEstrutura.Tables.NewRow
                Else
                    woFuncaoPessoal.MenuEstrutura.Editar()
                    woRow = woFuncaoPessoal.MenuEstrutura.Rows(0)
                End If

                If Not IsDBNull(woRow("LiberadoSN")) Then
                    wbLiberadoSNAux = woRow("LiberadoSN")
                End If

                woRow.BeginEdit()
                woRow("NomeSistema") = wsNomeSistema
                woRow("NomeRotina") = paNomeRotina(j)
                woRow("CODFUNCAO") = paFuncoes(i)("CodFuncao")
                woRow("DescricaoRotina") = paDescricaoRotina(j)
                woRow("LiberadoSN") = pbLiberadoSN
                woRow.EndEdit()

                wbNovoRegistro = False

                If wbNovaLinha Then
                    woFuncaoPessoal.MenuEstrutura.Rows.Add(woRow)
                    wbNovaLinha = False
                    wbNovoRegistro = True
                End If

                woFuncaoPessoal.SalvarAsTabelas(New String() {woFuncaoPessoal.MenuEstrutura.NomeTabela})
            Next

            If wbNovoRegistro OrElse wbLiberadoSNAux <> pbLiberadoSN Then
                wsMsgOcorrencia &= IIf(pbLiberadoSN, "Incluída", "Removida") & " permissão de acesso à consulta para a função '" & paFuncoes(i)("NomeFuncao") & "'. "
            End If
        Next

        If wsMsgOcorrencia.Trim <> "" Then
            Ocorrencias.NovaOcorrencia(woERP, Ocorrencias.toUpdate, "", "ConsultaSQL", NomeConsulta, wsMsgOcorrencia)
        End If
    End Sub

    Private Sub MFAdicionarLayout(ByVal pNomeLayout As String, ByVal pLayoutXML As String)
        If Consulta.Estado <> Tabelas.StateMode.smInsert Then
            Consulta.ConsultaLayout.Editar()
        End If

        Dim rows As DataRow() = Consulta.ConsultaLayout.Tables.Select("NomeLayout = '" & pNomeLayout & "'")

        Dim row As DataRow
        If rows.Length > 0 Then
            row = rows(0)
            row("LayoutXML") = pLayoutXML
            row("TipoConsulta") = 0
        Else
            row = Consulta.ConsultaLayout.Tables.NewRow
            row("NomeConsulta") = Consulta.NomeConsulta
            row("idConsulta") = "-1"
            row("NomeLayout") = pNomeLayout
            row("LayoutXML") = pLayoutXML
            row("CodUsuario") = woERP.Configuracao.Usuario.Codigo
            row("TipoConsulta") = 0
            row("GrupoUsuarioAutorizado") = ""
            Consulta.ConsultaLayout.Tables.Rows.Add(row)
        End If
    End Sub
    Private Sub MFAdicionarFiltro(ByVal pNomeFiltro As String, ByVal pFiltroConfiguracao As String)
        If Consulta.Estado <> Tabelas.StateMode.smInsert Then
            Consulta.ConsultaFiltro.Editar()
        End If

        Dim rows As DataRow() = Consulta.ConsultaFiltro.Tables.Select("NomeFiltro = '" & pNomeFiltro & "'")

        Dim row As DataRow
        If rows.Length > 0 Then
            row = rows(0)
            row("FiltroConfiguracao") = pFiltroConfiguracao
            row("TipoConsulta") = TipoLayout.tlPublico
        Else
            row = Consulta.ConsultaFiltro.Tables.NewRow
            row("NomeConsulta") = Consulta.NomeConsulta
            row("idConsulta") = "-1"
            row("NomeFiltro") = pNomeFiltro
            row("FiltroConfiguracao") = pFiltroConfiguracao
            row("CodUsuario") = woERP.Configuracao.Usuario.Codigo
            row("TipoConsulta") = TipoLayout.tlPublico
            Consulta.ConsultaFiltro.Tables.Rows.Add(row)
        End If
    End Sub
    Private Sub MFAdicionarRelatorio(ByVal pNomeRelatorio As String, ByVal pLayoutXML As String)
        If Consulta.Estado <> Tabelas.StateMode.smInsert Then
            Consulta.ConsultaRelatorio.Editar()
        End If

        Dim rows As DataRow() = Consulta.ConsultaRelatorio.Tables.Select("NomeRelatorio = '" & pNomeRelatorio & "'")

        Dim row As DataRow
        If rows.Length > 0 Then
            row = rows(0)
            row("LayoutXML") = pLayoutXML
            row("TipoRelatorio") = 0
        Else
            row = Consulta.ConsultaRelatorio.Tables.NewRow
            row("NomeConsulta") = Consulta.NomeConsulta
            row("idRelatorio") = "-1"
            row("NomeRelatorio") = pNomeRelatorio
            row("LayoutXML") = pLayoutXML
            row("CodUsuario") = woERP.Configuracao.Usuario.Codigo
            row("TipoRelatorio") = 0
            Consulta.ConsultaRelatorio.Tables.Rows.Add(row)
        End If
    End Sub
    Private Sub MFPreecherListBox()
        lbcLayouts.DisplayMember = "NomeLayout"
        lbcLayouts.ImageIndexMember = 1
        lbcLayouts.DataSource = ListaLayout

        lbcFiltros.DisplayMember = "NomeFiltro"
        lbcFiltros.ImageIndexMember = 1
        lbcFiltros.DataSource = ListaFiltros

        lbcRelatorios.DisplayMember = "NomeRelatorio"
        lbcRelatorios.ImageIndexMember = 0
        lbcRelatorios.DataSource = ListaRelatorio
    End Sub
    Private Sub MFValidarBotaoNext()
        If lbcLayouts.ItemCount = 0 AndAlso lbcRelatorios.ItemCount = 0 Then
            wpConfiguracao.AllowNext = False
        Else
            wpConfiguracao.AllowNext = True
        End If
    End Sub
    Private Sub MFExisteConsulta()
        Consulta.AbrirConsulta(lbNomeConsulta.Text)
        If Consulta.ConsultaSQL.Rows.Count > 0 Then
            ExisteConsulta = True
            wpExisteConsulta.Visible = True
        Else
            ExisteConsulta = False
            wpExisteConsulta.Visible = False
        End If
    End Sub
    Private Sub MFLerINIConsulta()

    End Sub

#Region "Pagina ExisteConsulta"
    Private Sub wpExisteConsulta_PageValidating(ByVal sender As System.Object, ByVal e As DevExpress.XtraWizard.WizardPageValidatingEventArgs) Handles wpExisteConsulta.PageValidating
        Try
            If cbExisteConsulta.SelectedValue = NOVACONSULTA Then
                ERP.Cadastros.Dados.Consulta.ValidarNomeConsulta(txNovoNomeConsulta.Text)
            End If
            e.Valid = True
        Catch ex As Exception
            e.Valid = False
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub wpExisteConsulta_PageCommit(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles wpExisteConsulta.PageCommit
        Try
            If cbExisteConsulta.SelectedValue = NOVACONSULTA Then
                wsNomeConsulta = txNovoNomeConsulta.Text
            End If

            If cbExisteConsulta.SelectedValue = NOVACONSULTA Then
                Consulta.AbrirConsulta(txNovoNomeConsulta.Text)
                MFCriarConsulta(txNovoNomeConsulta.Text, InstrucaoSQL, Parametros)

                For Each woLayout As stLayout In ListaLayout
                    If woLayout.NomeLayout = NomeConsulta Then
                        woLayout.NomeLayout = txNovoNomeConsulta.Text
                    End If
                    MFAdicionarLayout(woLayout.NomeLayout, woLayout.LayoutXML)
                Next

                For Each woFiltro As stFiltros In ListaFiltros
                    If woFiltro.NomeFiltro = NomeConsulta Then
                        woFiltro.NomeFiltro = txNovoNomeConsulta.Text
                    End If
                    MFAdicionarFiltro(woFiltro.NomeFiltro, woFiltro.FiltroConfiguracao)
                Next

                For Each woRelatorio As stRelatorio In ListaRelatorio
                    MFAdicionarRelatorio(woRelatorio.NomeRelatorio, woRelatorio.LayoutXML)
                Next
            Else
                Dim wsParametrosAux As String = Consulta.ConsultaSQL.CampoPorNome("Parametros")
                Dim wsInstrucaoSQL As String = Consulta.ConsultaSQL.CampoPorNome("InstrucaoSQL")

                Consulta.ConsultaSQL.Editar()
                Consulta.ConsultaSQL.CampoPorNome("InstrucaoSQL") = InstrucaoSQL
                Consulta.ConsultaSQL.CampoPorNome("TipoConsulta") = 0
                Consulta.ConsultaSQL.CampoPorNome("Parametros") = Parametros

                txCodGrupoConsulta.Text = Consulta.ConsultaSQL.CampoPorNome("CodGrupoConsulta")
                txCodGrupoConsulta_Leave(Nothing, Nothing)

                MFCarregarFuncoesLiberadas()
                MFGerarOcorrencias(wsParametrosAux, wsInstrucaoSQL)

                For Each woLayout As stLayout In ListaLayout
                    If woLayout.NomeLayout = NomeConsulta AndAlso cbExisteConsulta.SelectedValue <> cbExisteConsulta.Values(0) Then
                        woLayout.NomeLayout = txNovoNomeConsulta.Text
                    End If
                    MFAdicionarLayout(woLayout.NomeLayout, woLayout.LayoutXML)
                Next

                For Each woFiltro As stFiltros In ListaFiltros
                    If woFiltro.NomeFiltro = NomeConsulta AndAlso cbExisteConsulta.SelectedValue <> cbExisteConsulta.Values(0) Then
                        woFiltro.NomeFiltro = txNovoNomeConsulta.Text
                    End If
                    MFAdicionarFiltro(woFiltro.NomeFiltro, woFiltro.FiltroConfiguracao)
                Next

                For Each woRelatorio As stRelatorio In ListaRelatorio
                    MFAdicionarRelatorio(woRelatorio.NomeRelatorio, woRelatorio.LayoutXML)
                Next
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
#End Region

#Region "Structure"
    Private Structure stLayout
        Public Property NomeLayout As String
        Public Property LayoutXML As String
    End Structure
    Private Structure stFiltros
        Public Property NomeFiltro As String
        Public Property FiltroConfiguracao As String
    End Structure
    Private Structure stRelatorio
        Public Property NomeRelatorio As String
        Public Property LayoutXML As String
    End Structure
#End Region

    Private Sub wizImportacaoConsulta_FinishClick(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles wizImportacaoConsulta.FinishClick
        Try
            If Not ExisteConsulta AndAlso Consulta.ConsultaSQL.Rows.Count = 0 Then
                Consulta.AbrirConsulta(wsNomeConsulta)
                MFCriarConsulta(wsNomeConsulta, InstrucaoSQL, Parametros)

                For Each woLayout As stLayout In ListaLayout
                    MFAdicionarLayout(woLayout.NomeLayout, woLayout.LayoutXML)
                Next

                For Each woFiltro As stFiltros In ListaFiltros
                    MFAdicionarFiltro(woFiltro.NomeFiltro, woFiltro.FiltroConfiguracao)
                Next

                For Each woRelatorio As stRelatorio In ListaRelatorio
                    MFAdicionarRelatorio(woRelatorio.NomeRelatorio, woRelatorio.LayoutXML)
                Next
            Else
                Consulta.ConsultaSQL.CampoPorNome("CodGrupoConsulta") = Me.CodGrupoConsulta
                MFDefinirPermissoes()
                End If
        Catch ex As Exception
            e.Cancel = True
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub lbCodGrupoConsulta_Click(sender As System.Object, e As System.EventArgs) Handles lbCodGrupoConsulta.Click
        'O valor "btCadastrarGrupoConsulta" é uma referência ao nome do botão de cadastro de grupos de consulta, no componente "ucLista".
        Dim woFuncaoPessoal As New FuncaoPessoal

        If woFuncaoPessoal.ValidarAcessoRotina("btCadastrarGrupoConsulta", woFuncaoPessoal.ObterAcessoBotao(woERP.Configuracao.Usuario.Codigo)) Then
            Try
                Dim wsCaminhoDLL As String = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) & "\CEOSoftware.ERP.Cadastros.dll"
                Forms.CSForm.ShowForm(Util.CriarObjeto(wsCaminhoDLL, "CEOSoftware.ERP.Cadastros.fGrupoConsulta"), woERP, Me)
            Catch ex As Exception
                Throw New CEOSoftware.ERP.Excecao.CEOException("Não foi possível criar formulário de Grupo de Consulta." & vbCrLf & ex.Message, Excecao.ErroTipo.etValidacaoRegraNegocio)
            End Try
        Else
            Throw New CEOSoftware.ERP.Excecao.CEOException("Usuário logado não possui acesso à esta rotina.", ERP.Excecao.ErroTipo.etValidacaoUsuario)
        End If
    End Sub

    Private Sub txCodGrupoConsulta_Leave(sender As System.Object, e As System.EventArgs) Handles txCodGrupoConsulta.Leave
        Try
            Me.CodGrupoConsulta = CODGRUPOCONSULTAPADRAO
            Me.NomeGrupoConsulta = NOMEGRUPOCONSULTAPADRAO

            If txCodGrupoConsulta.Text.Trim <> "" Then
                Dim wsNomeGrupoConsulta As String = woERP.dbADO.ValorCampoString("Select NomeGrupoConsulta From GrupoConsulta Where CodGrupoConsulta = '" & txCodGrupoConsulta.Text & "'")

                If wsNomeGrupoConsulta.Trim <> "" Then
                    txNomeGrupoConsulta.Text = wsNomeGrupoConsulta
                    Me.CodGrupoConsulta = txCodGrupoConsulta.Text
                    cbFuncaoPessoal.Enabled = True
                Else
                    MFLimparCamposGrupoConsulta()
                    txCodGrupoConsulta.Focus()
                    Throw New Excecao.CEOException("Grupo não encontrado.", Excecao.ErroTipo.etValidacaoTela)
                End If
            Else
                MFLimparCamposGrupoConsulta()
            End If
        Catch ex As Exception
            Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub MFLimparCamposGrupoConsulta()
        Dim wiTotal As Integer = cbFuncaoPessoal.Properties.GetItems.Count - 1

        txCodGrupoConsulta.Text = ""
        txNomeGrupoConsulta.Text = ""

        For i As Integer = 0 To wiTotal
            cbFuncaoPessoal.Properties.GetItems.Item(i).CheckState = CheckState.Unchecked
        Next

        cbFuncaoPessoal.Enabled = False
    End Sub

    Private Sub MFCarregarFuncoesLiberadas()
        Dim wdtFuncoes As DataTable = woERP.dbADO.DataTable("Select NomeFuncao" & _
                                                              " From FuncaoPessoal" & _
                                                             " Where CodFuncao In (Select CodFuncao" & _
                                                                                    " From MenuEstruturaFuncaoPessoal" & _
                                                                                   " Where LiberadoSN = 1 And NomeRotina = 'cns" & NomeConsulta & "')")
        Dim wiTotalCombo As Integer = cbFuncaoPessoal.Properties.GetItems.Count - 1
        Dim wiTotalDataTable As Integer = wdtFuncoes.Rows.Count - 1

        For i As Integer = 0 To wiTotalCombo
            For j As Integer = 0 To wiTotalDataTable
                If cbFuncaoPessoal.Properties.GetItems(i).Description.Trim = wdtFuncoes.Rows(j)("NomeFuncao") Then
                    cbFuncaoPessoal.Properties.GetItems(i).CheckState = CheckState.Checked
                End If
            Next
        Next
    End Sub
End Class