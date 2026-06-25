Imports CEOSoftware.ADO
Imports CEOSoftware.Util

Imports System.Text
Imports System.Windows.Forms
Imports CEOSoftware.ERP.Cadastros.Dados
Imports System.Data
Imports System.Text.RegularExpressions

Public Class fSalvarConsulta
    Inherits CEOSoftware.ERP.Forms.CSForm

    Private Const csNovo As String = "[Novo]"
    Private woTable As Data.DataTable = Nothing
    Private woParametros As New List(Of ParametroTipo)
    Private woParametrosSelecionados As New List(Of ParametroTipo)

#Region "Propriedades"
    Public Property Alteracao As Boolean
    Public Property Parametros As String
    Public Property CodGrupoConsulta As String
    Public Property NomeGrupoConsulta As String
    Public Property FuncoesLiberadas As String

    Public ReadOnly Property ListaDeParametros As ParametroTipo()
        Get
            Return woParametrosSelecionados.ToArray
        End Get
    End Property

    Public Property NomeConsulta As String
        Get
            Return txNomeConsulta.Text
        End Get
        Set(ByVal value As String)
            txNomeConsulta.Text = value
        End Set
    End Property

    Public Property TipoConsulta As Integer
        Get
            Return cbTipoConsulta.SelectedValue
        End Get
        Set(ByVal value As Integer)
            cbTipoConsulta.ListIndex = value
        End Set
    End Property

    Public Property InstrucaoSQL As String
        Get
            Return txInstrucaoSQL.Text
        End Get
        Set(ByVal value As String)
            If value.ToUpper.Contains("CNS") Then
                Dim wsView As String = value.Substring(value.ToUpper.IndexOf("CNS"), value.Length)
                cbViews.Text = wsView
            End If

            txInstrucaoSQL.Text = value
        End Set
    End Property

#End Region

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

        Me.LookAndFeel.SkinName = woERP.NomeSkin

    End Sub

    Private Sub fSalvarLayout_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.Icon = woERP.Icone

        MFConfiguraCampos()

        txInstrucaoSQL.PermitirAspasSimples = True
    End Sub

#Region "Wizard"
    Private Sub wizSalvarConsulta_FinishClick(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles wizSalvarConsulta.FinishClick
        MFConfiguraParametros(woParametros.ToArray)
        Parametros = MFSalvarParametroXML()

        Me.FuncoesLiberadas = "'" & cbFuncaoPessoal.Text.Replace(", ", "','") & "'"
        Me.NomeGrupoConsulta = txNomeGrupoConsulta.Text
    End Sub

    Private Sub wizSalvarConsulta_SelectedPageChanging(ByVal sender As System.Object, ByVal e As DevExpress.XtraWizard.WizardPageChangingEventArgs) Handles wizSalvarConsulta.SelectedPageChanging
        MFProcessando(True)
        btBuscaConsulta.Enabled = e.Page.Name = pgConfiguracao.Name AndAlso Alteracao
        txNomeConsulta.ReadOnlyCS = e.Page.Name = pgConfiguracao.Name AndAlso Alteracao
        If e.Direction = DevExpress.XtraWizard.Direction.Forward Then
            If e.Page.Name = pgParametros.Name Then
                woParametros.Clear()
                MFIncluirParametros()
                If Not Alteracao Then
                    e.Cancel = Not MFValidaNomeConsulta()
                End If
            End If
        End If
        MFProcessando(False)
    End Sub
#End Region

#Region "Pagina Configuracao"
    Private Sub pgConfiguracao_PageValidating(ByVal sender As System.Object, ByVal e As DevExpress.XtraWizard.WizardPageValidatingEventArgs) Handles pgConfiguracao.PageValidating
        If e.Direction = DevExpress.XtraWizard.Direction.Forward Then
            Dim wsConsulta As String = MFMontarConsulta()

            Try
                Consulta.ValidaConsulta(wsConsulta)

                ''Nesse ponto não é necessario trazer todos os registros da consulta
                If Not wsConsulta.StartsWith("exec ") Then
                    wsConsulta = wsConsulta.Remove(0, "SELECT".Length)
                    wsConsulta = "Select top 1 " & wsConsulta

                    If wsConsulta.ToUpper.Contains("--::WHERE") Then
                        wsConsulta = Regex.Replace(wsConsulta, "--::WHERE", " where 1 = 0 ", RegexOptions.IgnoreCase) ''wsConsulta.ToUpper.Replace("--::WHERE", "WHERE 1 = 0")
                    ElseIf wsConsulta.ToUpper.Contains("--::AND") Then
                        wsConsulta = Regex.Replace(wsConsulta, "--::AND", " and 1 = 0 ", RegexOptions.IgnoreCase) ''wsConsulta.ToUpper.Replace("--::AND", "AND 1 = 0")
                    End If
                End If

                woTable = woERP.dbADO.DataTable(wsConsulta)

                wsConsulta = MFMontarConsulta()
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
                e.Valid = False
            End Try
        End If
    End Sub
#End Region

#Region "Pagina Parametros"
    Private Sub pgParametros_PageValidating(ByVal sender As System.Object, ByVal e As DevExpress.XtraWizard.WizardPageValidatingEventArgs) Handles pgParametros.PageValidating
        Try
            If e.Direction = DevExpress.XtraWizard.Direction.Forward Then
                Dim wbExisteParametroVisivel As Boolean = False
                Dim waIndParametro As New ArrayList, waTabIndex As New ArrayList

                For i As Integer = 0 To woParametros.Count - 1
                    If cklParametros.ItemControl(0, i).Checked Then
                        If woParametros(i).VisivelNaGrid Then
                            wbExisteParametroVisivel = True
                        End If

                        If Not woParametros(i).NaoCompoeFiltro Then
                            If woParametros(i).TabelaFiltrar.Trim.Equals("") Then
                                Throw New CEOSoftware.ERP.Excecao.CEOException("Obrigatório informar a TabelaFiltrar para o campo " & woParametros(i).NomeCampo, Excecao.ErroTipo.etAcessoArquivo)
                            End If

                            If woParametros(i).TabIndex = 0 Then
                                Throw New CEOSoftware.ERP.Excecao.CEOException("Obrigatório informar a TAB Ordem para o campo " & woParametros(i).NomeCampo, Excecao.ErroTipo.etAcessoArquivo)
                            End If

                            If Array.IndexOf(waTabIndex.ToArray, woParametros(i).TabIndex) >= 0 Then
                                Throw New CEOSoftware.ERP.Excecao.CEOException("Propriedade TAB Ordem não pode possuir valores repetidos. Campos: " & vbCrLf & woParametros(i).NomeCampo & " - " & woParametros(waIndParametro(Array.IndexOf(waTabIndex.ToArray, woParametros(i).TabIndex))).NomeCampo, Excecao.ErroTipo.etAcessoArquivo)
                            End If

                            waIndParametro.Add(i)
                            waTabIndex.Add(woParametros(i).TabIndex)
                        End If

                        For Each VariavelAmbiente As MontaConsulta.VariavelAmbiente In woParametros(i).VariavelAmbiente
                            If MFEmpty(VariavelAmbiente.NomeCampo) Then
                                Throw New CEOSoftware.ERP.Excecao.CEOException("Variável de ambiente sem nome do campo para o campo " & woParametros(i).NomeCampo, Excecao.ErroTipo.etAcessoArquivo)
                            End If
                        Next

                        If Array.IndexOf(New Object() {SQL.TipoCampo.csData, SQL.TipoCampo.csDataHora, SQL.TipoCampo.csHora}, woParametros(i).TipoCampo) > -1 Then
                            If woParametros(i).Valor.Trim <> "" AndAlso Not IsDate(woParametros(i).Valor) Then
                                Throw New CEOSoftware.ERP.Excecao.CEOException("O valor informado """ & woParametros(i).Valor & """ para o campo " & woParametros(i).NomeCampo & " não é uma data valida.", Excecao.ErroTipo.etValidacaoTela)
                            End If

                            If Array.IndexOf(New Object() {TipoControle.CheckEdit, TipoControle.ComboBoxEdit, TipoControle.ComboCheckBoxEdit}, woParametros(i).Tipo) > -1 Then
                                Throw New CEOSoftware.ERP.Excecao.CEOException("O Tipo informado """ & woParametros(i).Tipo.ToString & """ para o campo " & woParametros(i).NomeCampo & " não é um tipo valido. Utilize apenas " & TipoControle.Edit.ToString & ".", Excecao.ErroTipo.etValidacaoTela)
                            End If
                        End If

                    End If
                Next

                If Not wbExisteParametroVisivel Then
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Escolha pelo menos um campo para exibir na grid.", Excecao.ErroTipo.etValidacaoTela)
                End If

            End If
            e.Valid = True
        Catch ex As Exception
            e.Valid = False
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
#End Region

    Private Sub cbTipoConsulta_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbTipoConsulta.Click
        If cbTipoConsulta.ToNumeric = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlGrupo Then
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Opção ainda não implementada.", Excecao.ErroTipo.etAlerta)
            cbTipoConsulta.Text = 1
        End If
    End Sub

    Private Sub cbViews_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbViews.Click
        txInstrucaoSQL.Text = ""
        txInstrucaoSQL.ReadOnlyCS = cbViews.SelectedValue.ToString <> "-1"

        If cbViews.SelectedValue.ToString <> "-1" Then
            txInstrucaoSQL.Text = "Select * from " & cbViews.Text
        End If

        LiberaBotaoNext()
    End Sub

    Private Sub txNomeConsulta_EnterPressionado() Handles txNomeConsulta.EnterPressionado
        If txNomeConsulta.Text.Trim = "" Then
            txInstrucaoSQL.Text = ""
        Else
            Dim row As Data.DataRow = woERP.dbADO.DataTable("Select NomeConsulta, InstrucaoSQL, TipoConsulta, Parametros, CodGrupoConsulta from ConsultaSQL Where NomeConsulta = '" & txNomeConsulta.Text & "'").Rows(0)
            txNomeConsulta.Text = row("NomeConsulta")
            txInstrucaoSQL.Text = row("InstrucaoSQL")
            cbTipoConsulta.Text = Consulta.NomeTipoConsulta(row("TipoConsulta"))
            txCodGrupoConsulta.Text = row("CodGrupoConsulta")

            MFCarregarFuncoesLiberadas()

            woParametrosSelecionados = ParametroTipo.XmlParaParametros(row("Parametros"))

            txCodGrupoConsulta_Leave(Nothing, Nothing)
        End If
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

    Private Sub txNomeConsulta_TextAlterado(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txNomeConsulta.TextAlterado, txInstrucaoSQL.TextAlterado
        LiberaBotaoNext()
    End Sub

    Private Sub btBuscaConsulta_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btBuscaConsulta.Click
        txNomeConsulta.AbrirGridBusca()
        If txNomeConsulta.Text.Trim <> "" Then
            txNomeConsulta_EnterPressionado()
        End If
    End Sub

    Private Sub cklParametros_ItemAdd(ByVal LineIndex As System.Int32) Handles cklParametros.ItemAdd
        cklParametros.ItemControl(1, LineIndex).Text = "Editar"
        cklParametros.ItemControl(1, LineIndex).Enabled = False

        ''Adiciona o parametro na lista de parametros
        woParametros.Add(New ParametroTipo)
        woParametros(woParametros.Count - 1).NaoCompoeFiltro = True
        woParametros(woParametros.Count - 1).Titulo = cklParametros.ItemControl(0, LineIndex).Text
        woParametros(woParametros.Count - 1).NomeCampo = cklParametros.ItemControl(0, LineIndex).Text
        woParametros(woParametros.Count - 1).Nome = "cln" & cklParametros.ItemControl(0, LineIndex).Text
        woParametros(woParametros.Count - 1).QtdDecimais = 2
        woParametros(woParametros.Count - 1).TabIndex = LineIndex + 1

        woParametros(woParametros.Count - 1).TipoCampo = ObterTipoCampo(cklParametros.ItemControl(0, LineIndex).Text)

        AtribuirControlePadrao(woParametros(woParametros.Count - 1))

        ''Veriricar se o parametro ja existe e marca-lo como checked
        Dim wbExisteParametro As Boolean = False

        For i As Integer = 0 To woParametrosSelecionados.Count - 1
            If woParametros(woParametros.Count - 1).Nome = woParametrosSelecionados(i).Nome Then
                wbExisteParametro = True
                woParametros(woParametros.Count - 1) = woParametrosSelecionados(i)
            End If
        Next

        cklParametros.ItemControl(0, LineIndex).Checked = wbExisteParametro
    End Sub

    Private Sub cklParametros_ControlChange(ByVal sender As System.Object) Handles cklParametros.ControlChange
        If sender.Coluna = 0 Then
            cklParametros.ItemControl(1, sender.Linha).Enabled = sender.Checked
            pgcPropriedades.SelectedObject = Nothing
            gcPropriedades.Text = ""
        ElseIf sender.Coluna = 1 Then
            If Not woParametros.Count <= sender.Linha Then
                pgcPropriedades.SelectedObject = woParametros(sender.Linha)
                gcPropriedades.Text = cklParametros.ItemControl(0, sender.Linha).Text
            End If
        End If
    End Sub

    ''' <summary>
    ''' Verifica se o nome do layout contém caracteres inválidos, e a consulta já existe ou não foi informada
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Private Function MFValidaNomeConsulta() As Boolean
        Dim wsInvalido As String = "\,/,:,*,?,<,>,|,'"
        Dim waCaracter As ArrayList = MFExplode(",", wsInvalido)

        If MFEmpty(txNomeConsulta.Text) Then
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Nome da consulta não informado.", Excecao.ErroTipo.etValidacaoTela)
            txNomeConsulta.Focus()
            Return False
        End If

        For i As Integer = 0 To waCaracter.Count - 1
            If txNomeConsulta.Text.Contains(waCaracter(i).ToString) Then
                txNomeConsulta.Focus()
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Nome da consulta com caractere inválido. " & vbCrLf & vbCrLf & "Inválidos: " & wsInvalido, Excecao.ErroTipo.etValidacaoTela)
                Return False
            End If
        Next

        If woERP.dbADO.ExisteRegistro(String.Format("Select NomeConsulta from ConsultaSQL where NomeConsulta = '{0}' and CodUsuario = {1}", txNomeConsulta.Text, woERP.Configuracao.Usuario.Codigo)) Then
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Consulta já existe para esse usuário", Excecao.ErroTipo.etValidacaoTela)
            txNomeConsulta.Focus()
            Return False
        End If

        Return True
    End Function

    Private Function MFMontarConsulta() As String
        Dim wsConsulta As String = ""

        If cbViews.SelectedValue.ToString = "-1" Then
            wsConsulta = txInstrucaoSQL.Text
        Else
            wsConsulta = "select * from " & cbViews.SelectedValue
        End If

        Return wsConsulta
    End Function

    Private Function ObterTipoCampo(ByVal pNomeColuna As String) As ADO.SQL.TipoCampo

        Dim wsNomeColuna = woTable.Columns(pNomeColuna).ColumnName
        If woTable.Columns(pNomeColuna).DataType.ToString = "System.DateTime" Or _
            woTable.Columns(pNomeColuna).DataType.ToString = "System.TimeSpan" Or _
            woTable.Columns(pNomeColuna).DataType.ToString = "System.Data.SqlTypes.SqlDateTime" Then

            If InStr(wsNomeColuna, "DataHora") Then
                Return SQL.TipoCampo.csDataHora
                Exit Function
            ElseIf InStr(wsNomeColuna, "Data") Then
                Return SQL.TipoCampo.csData
                Exit Function
            ElseIf InStr(wsNomeColuna, "Hora") Then
                Return SQL.TipoCampo.csHora
                Exit Function
            End If
        End If

        Select Case woTable.Columns(pNomeColuna).DataType.ToString
            Case "System.Boolean", "System.Data.SqlTypes.SqlBoolean", "System.Data.SqlTypes.SqlBinary" : Return SQL.TipoCampo.csBoolean
            Case "System.Char", "System.String", "System.Data.SqlTypes.SqlString", "System.Data.SqlTypes.SqlChars", "System.Data.SqlTypes.SqlXml" : Return SQL.TipoCampo.csString
            Case "System.Byte", "System.Data.SqlTypes.SqlByte" : Return SQL.TipoCampo.csImage
            Case "System.Byte[]", "System.Data.SqlTypes.SqlBytes" : Return SQL.TipoCampo.csImage
            Case "System.DateTime", "System.TimeSpan", "System.Data.SqlTypes.SqlDateTime" : Return SQL.TipoCampo.csDataHora
            Case "System.Decimal", "System.Double", "System.Single" : Return SQL.TipoCampo.csNumerico
            Case "System.Guid", "System.Data.SqlTypes.SqlGuid" : Return SQL.TipoCampo.csComando
            Case "System.Int16", "System.Int32", "System.Int64", "System.UInt16", "System.UInt32", "System.UInt64", _
                 "System.Data.SqlTypes.SqlInt16", "System.Data.SqlTypes.SqlInt32", "System.Data.SqlTypes.SqlInt64", _
                 "System.Data.SqlTypes.SqlMoney", "System.Data.SqlTypes.SqlDecimal", "System.Data.SqlTypes.SqlSingle", _
                 "System.Data.SqlTypes.SqlDouble" : Return SQL.TipoCampo.csNumerico
            Case "System.Object" : Return SQL.TipoCampo.csImage
            Case "System.SByte" : Return SQL.TipoCampo.csImage
            Case Else : Return SQL.TipoCampo.csString
        End Select
    End Function

    Private Function MFSalvarParametroXML() As String
        woParametrosSelecionados.Clear()
        For i As Integer = 0 To woParametros.Count - 1
            If cklParametros.ItemControl(0, i).Checked Then
                woParametrosSelecionados.Add(woParametros(i))
            End If
        Next

        Return ParametroTipo.SalvarParametroXML(woParametrosSelecionados)
    End Function

    Private Sub LiberaBotaoNext()
        If (txInstrucaoSQL.Text.Trim <> "" OrElse cbTipoConsulta.SelectedValue <> "-1") AndAlso txNomeConsulta.Text.Trim <> "" Then
            pgConfiguracao.AllowNext = True
        End If
    End Sub

    Private Sub MFIncluirParametros()
        cklParametros.BeginUpdate()
        cklParametros.Clear()

        Dim waNomeColunas As String() = New String() {}

        For Each Column As Data.DataColumn In woTable.Columns
            Util.AddItemArray(waNomeColunas, Column.ColumnName)
        Next

        Array.Sort(waNomeColunas)

        For Each Column As String In waNomeColunas
            cklParametros.Add(Column)
        Next

        cklParametros.EndUpdate()

        pgcPropriedades.SelectedObject = Nothing
    End Sub

    Private Sub AtribuirControlePadrao(ByVal sender As ParametroTipo)
        Select Case sender.TipoCampo
            Case ADO.SQL.TipoCampo.csBoolean : sender.Tipo = TipoControle.CheckEdit
            Case (ADO.SQL.TipoCampo.csComando) : sender.Tipo = TipoControle.Edit
            Case ADO.SQL.TipoCampo.csDataHora : sender.Tipo = TipoControle.Edit
            Case ADO.SQL.TipoCampo.csImage : sender.Tipo = TipoControle.Edit
            Case ADO.SQL.TipoCampo.csNText : sender.Tipo = TipoControle.Edit
            Case ADO.SQL.TipoCampo.csNumerico : sender.Tipo = TipoControle.Edit
            Case ADO.SQL.TipoCampo.csString : sender.Tipo = TipoControle.Edit
        End Select
    End Sub

    Private Sub MFConfiguraCampos()
        cbTipoConsulta.StringAdd(New String() {"Público", "Particular"})
        cbTipoConsulta.Values = New Object() {"0", "1"}
        cbTipoConsulta.ListIndex = 0

        cbViews.Dados = woERP.dbADO
        cbViews.Refresh()

        cbFuncaoPessoal.Tabela = "FuncaoPessoal"
        cbFuncaoPessoal.CampoMostrar = "NomeFuncao"
        cbFuncaoPessoal.CampoRetorno = "CodFuncao"
        cbFuncaoPessoal.Dados = woERP.dbADO
        cbFuncaoPessoal.Refresh()
        cbFuncaoPessoal.Enabled = False

        If Alteracao Then
            txNomeConsulta.CampoRetorno = "NomeConsulta"
            txNomeConsulta.NomeTabela = "ConsultaSQL"
            txNomeConsulta.FiltroSQL = "(CodUsuario = " & woERP.Configuracao.Usuario.Codigo & " and TipoConsulta = " & CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlParticular & ") or TipoConsulta <> " & CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlParticular
            txNomeConsulta.Dados = woERP.dbADO
        End If

        txCodGrupoConsulta.CampoRetorno = "CodGrupoConsulta"
        txCodGrupoConsulta.NomeTabela = "GrupoConsulta"
        txCodGrupoConsulta.FiltroSQL = "CodGrupoConsulta <> '999'"
        txCodGrupoConsulta.Dados = woERP.dbADO

        Me.CodGrupoConsulta = "999"
    End Sub

    Private Sub MFConfiguraParametros(ByVal pParametros As ParametroTipo())
        Dim wiX As Integer = 10
        Dim wiY As Integer = 30

        For Each param As ParametroTipo In pParametros
            If Not param.TabelaFiltrar.Trim.Equals("") OrElse param.VisivelNoFiltro Then
                wiY = 30
                If param.Operador = Tabelas.PacoteDados.SqlOperador.Entre Then
                    wiY = 15
                    If param.Tamanho.Width = 0 AndAlso param.Tamanho.Height = 0 Then
                        param.Tamanho = New System.Drawing.Size(176, 39)
                    End If
                End If
                If param.Localizacao.X = 0 AndAlso param.Localizacao.Y = 0 Then
                    param.Localizacao = New System.Drawing.Point(wiX, wiY)
                End If
                wiX += param.Tamanho.Width + 10

                param.StringDeConexao = woERP.dbADO.ConnectionString

            End If
        Next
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
            Me.CodGrupoConsulta = "999"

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
End Class