Imports System.Data
Imports System.Text
Imports System.Windows.Forms
Imports System.Drawing
Imports System.ComponentModel

Imports CEOSoftware
Imports CEOSoftware.ADO
Imports CEOSoftware.ERP
Imports CEOSoftware.ERP.Tabelas.PacoteDados
Imports CEOSoftware.Util
Imports CEOSoftware.ERP.Imprime.Base.mdlImprimeBase
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CSText
Imports CEOSoftware.ERP.Tabelas.Tabelas
Imports CEOSoftware.ERP.Forms
Imports CEOSoftware.ERP.Tabelas

Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars
Imports DevExpress.XtraPrinting
Imports System.Linq

Public Class ucConsultas

#Region "Variáveis e Constantes"
    Private wbLendoXML As Boolean = False
    Private wbNotMount As Boolean = False
    Private wbIniciando As Boolean = False

    Private wsCaption As String = Me.Text
    Private wsNomeRelatorio As String = ""

    ''' <summary>
    ''' Utilizado para abrir o layout da consulta
    ''' Caso nenhum linha esteja selecionada é aberto o layout desta linha
    ''' </summary>
    ''' <remarks></remarks>
    Private woRowSelecionada As DataRow = Nothing
    Private woParametros As ParametroTipo() = New ParametroTipo() {}
    Private woLabels As DevExpress.XtraEditors.LabelControl() = New DevExpress.XtraEditors.LabelControl() {}

    Private woAllControls As New ArrayList

    Private woConsulta As MontaConsulta = Nothing
    Private waNomeParametro As String() = New String() {}
    Private wsWhere As String = ""
    Private wiPainelConfigLayoutOldValue As Integer = 236
    Private wbPainelVisivel As Boolean = True

    Private wbExibirPainelFiltro As Boolean = True
    Private wbExibirRodapeGrid As Boolean = True
    Private wbExibirPainelAgrupamento As Boolean = True
    Private wbAlterouCampoFiltro As Boolean = False

    Private Const CNT_ATUALIZAR_FILTRO_CLIQUE = "CSConsultaAtualizarFiltroAoClicar"
    Private Const CNT_CONSULTA_VAZIA = "1=-1"
    Private Const CNT_NOME_ULTIMO_FILTRO = "CSConsultaNomeUltimoFiltro"
    Private Const CNT_NOME_ULTIM0_LAYOUT = "CSConsultaNomeUltimoLayout"
    Private wbExibirTituloGrid As Boolean = True

    Private FuncPessoal As FuncaoPessoal

    Private wsComandoSQL As String
#End Region

#Region "Propriedades e Enum"
    Public Enum eExportarPara
        CSV
        XLS
        XLSX
        PDF
        TXT
        RTF
        HTML
    End Enum

    Public WriteOnly Property SetLayout As String
        Set(ByVal value As String)
            If Not gvLayouts Is Nothing AndAlso gvLayouts.DataSource IsNot Nothing AndAlso CType(gvLayouts.DataSource, DataView).Count > 0 Then
                Try
                    Dim wiRowHandle As Integer = gvLayouts.LocateByValue("NOMELAYOUT", value)
                    If gvLayouts.IsValidRowHandle(wiRowHandle) Then
                        gvLayouts.FocusedRowHandle = wiRowHandle
                    End If
                Catch ex As Exception
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Não foi possível selecionar o layout padrão [" & value & "] na grid de Layout." & vbCrLf & ex.Message, Excecao.ErroTipo.etValidacaoRegraNegocio)
                End Try
            End If
        End Set
    End Property
    Public WriteOnly Property SetFiltro As String
        Set(ByVal value As String)
            If Not gvFiltro Is Nothing AndAlso gvFiltro.DataSource IsNot Nothing AndAlso CType(gvFiltro.DataSource, DataView).Count > 0 Then
                Try
                    Dim wiRowHandle As Integer = gvFiltro.LocateByValue("NOMELAYOUT", value)
                    If gvFiltro.IsValidRowHandle(wiRowHandle) Then
                        gvFiltro.FocusedRowHandle = wiRowHandle
                    End If
                Catch ex As Exception
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Não foi possível selecionar o filtro padrão [" & value & "] na grid de Filtros." & vbCrLf & ex.Message, Excecao.ErroTipo.etValidacaoRegraNegocio)
                End Try
            End If
        End Set
    End Property

    Event AntesExecutarComandoSQL(ByRef pComandoSQL As Object)

    Private Property HabilitaMenuRelatorio As Boolean = True
    Private Property DiretorioLayoutDockPanel As String = My.Application.Info.DirectoryPath & "\ConsultasDockPanel.xml"
    Private Property CodUsuario As Integer
    <Category("CEOsoftware")>
    Public Property Tipo As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout
    <Category("CEOsoftware")>
    Public Property GroupHeadPageBreak As Boolean
    <Description("Permite ou não alterar uma consulta."), _
     Category("CEOsoftware"), _
     DefaultValue(True)>
    Public Property PermiterAlterarConsulta As Boolean = True
    <Category("CEOsoftware"), DisplayName("Altura do painel de configuração")>
    Public Property PainelHeight As Integer
        Get
            Return dpConfiguracoes.Size.Height
        End Get
        Set(ByVal value As Integer)
            dpConfiguracoes.Size = New System.Drawing.Size(dpConfiguracoes.Size.Width, value)
        End Set
    End Property
    <Category("CEOsoftware"), DefaultValue(True)>
    Public Property PainelVisivel As Boolean
        Get
            Return wbPainelVisivel
        End Get
        Set(value As Boolean)
            wbPainelVisivel = value
            MFAtribuirVisibilidadePainelFiltro(value)
        End Set
    End Property
    <Category("CEOsoftware")>
    Public Property Parametros As ParametroTipo()
        Get
            Return woParametros
        End Get
        Set(ByVal value As ParametroTipo())
            woParametros = value
            MFMontarListaControles()
        End Set
    End Property
    <Category("CEOsoftware"), DefaultValue(True)>
    Public Property MenuVisible As Boolean
        Get
            Return Bar2.Visible
        End Get
        Set(ByVal value As Boolean)
            sbBarraStatus.Visible = value
            sbBarraStatus.Visible = value
        End Set
    End Property
    <Description("Retorna o filtro feito no SQL."), _
    Category("CEOsoftware")>
    Public ReadOnly Property Where As String
        Get
            Return wsWhere
        End Get
    End Property
    <Category("CEOsoftware")>
    Public ReadOnly Property NomeLayout As String
        Get
            Dim wsNomeLayout As String = ""
            If gvLayouts.FocusedRowHandle > -1 Then
                wsNomeLayout = gvLayouts.FocusedValue
            End If
            Return wsNomeLayout
        End Get
    End Property
    <Category("CEOsoftware")>
    Public ReadOnly Property NomeFiltro As String
        Get
            Dim wsNomeFiltro As String = ""
            If gvFiltro.FocusedRowHandle > -1 Then
                wsNomeFiltro = gvFiltro.FocusedValue
            End If
            Return wsNomeFiltro
        End Get
    End Property
    <Category("CEOsoftware")>
    Public ReadOnly Property DataSource As DataTable
        Get
            Return xgPrincipal.DataSource
        End Get
    End Property
    Public ReadOnly Property Grid As DevExpress.XtraGrid.Views.Grid.GridView
        Get
            Return gvPrincipal
        End Get
    End Property
    <Category("CEOsoftware"), DefaultValue(True)>
    Public Property PainelConfigLayoutVisivel As Boolean = True
    <Category("CEOsoftware"), DefaultValue(True)>
    Public Property PainelConfigRelatorioVisivel As Boolean = True
    <Category("CEOsoftware")>
    Public ReadOnly Property ParametroItem(ByVal ParamName As String) As ParametroTipo
        Get
            If Not woParametros Is Nothing Then
                For Each Paramentro As ParametroTipo In woParametros
                    If Not Paramentro.Nome Is Nothing AndAlso Paramentro.Nome.ToUpper = ParamName.ToUpper Then
                        Return Paramentro
                    End If
                Next
            End If
            Return Nothing
        End Get
    End Property
    Public ReadOnly Property ParametroItem(ByVal pNomeCampo As String, ByVal pNomeTabela As String) As ParametroTipo
        Get
            If Not woParametros Is Nothing Then
                For Each param As ParametroTipo In woParametros
                    If param.TabelaFiltrar <> "" AndAlso param.NomeCampo <> "" AndAlso param.TabelaFiltrar.ToUpper = pNomeTabela.ToUpper AndAlso param.NomeCampo.ToUpper = pNomeCampo.ToUpper Then
                        Return param
                    End If
                Next
            End If
            Return Nothing
        End Get
    End Property
    Public ReadOnly Property ParametroItemLabel(ByVal pNomeLabel As String) As DevExpress.XtraEditors.LabelControl
        Get
            If Not woLabels Is Nothing Then
                For Each woLabel As DevExpress.XtraEditors.LabelControl In woLabels
                    If woLabel.Name.ToUpper = pNomeLabel.ToUpper Then
                        Return woLabel
                    End If
                Next
            End If
            Return Nothing
        End Get
    End Property
    <Category("CEOsoftware")>
    Public ReadOnly Property NomeConsulta As String
        Get
            If woConsulta Is Nothing Then
                Return ""
            Else
                Return woConsulta.NomeConsulta
            End If
        End Get
    End Property
    <Category("CEOsoftware")>
    Public ReadOnly Property MontaConsulta As MontaConsulta
        Get
            Return woConsulta
        End Get
    End Property
    <Category("CEOsoftware"), DefaultValue(True)>
    Public Property FecharVisivel As Boolean
        Get
            Return btSair.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
        End Get
        Set(ByVal value As Boolean)
            btSair.Visibility = IIf(value, DevExpress.XtraBars.BarItemVisibility.Always, DevExpress.XtraBars.BarItemVisibility.Never)
        End Set
    End Property
    <Category("CEOsoftware"), DefaultValue(True), DisplayName("Exibir painel de filtro")>
    Public Property ExibirPainelFiltro As Boolean
        Get
            Return wbExibirPainelFiltro
        End Get
        Set(ByVal value As Boolean)
            wbExibirPainelFiltro = value
            If value Then
                gvPrincipal.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways
            Else
                gvPrincipal.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never
            End If
        End Set
    End Property
    <Category("CEOsoftware"), DefaultValue(True), DisplayName("Exibir rodapé da grid")>
    Public Property ExibirRodapeGrid As Boolean
        Get
            Return wbExibirRodapeGrid
        End Get
        Set(ByVal value As Boolean)
            wbExibirRodapeGrid = value
            gvPrincipal.OptionsView.ShowFooter = value
        End Set
    End Property
    <Category("CEOsoftware"), DefaultValue(True), DisplayName("Exibir painel de agrupamento")>
    Public Property ExibirPainelAgrupamento As Boolean
        Get
            Return wbExibirPainelAgrupamento
        End Get
        Set(ByVal value As Boolean)
            wbExibirPainelAgrupamento = value
            gvPrincipal.OptionsView.ShowGroupPanel = value
        End Set
    End Property
    <Category("CEOsoftware"), DefaultValue(True), DisplayName("Exibir titulo da grid")>
    Public Property ExibirTituloGrid As Boolean
        Get
            Return wbExibirTituloGrid
        End Get
        Set(ByVal value As Boolean)
            wbExibirTituloGrid = value
            gvPrincipal.OptionsView.ShowViewCaption = value
        End Set
    End Property
    Public Property ExecutaConsultaF5 As Boolean

    Public ReadOnly Property BotaoNovo As BarButtonItem
        Get
            Return btNovo
        End Get
    End Property
    Public ReadOnly Property BotaoAlterar As BarButtonItem
        Get
            Return btAlterar
        End Get
    End Property
    Public ReadOnly Property BotaoImportar As BarButtonItem
        Get
            Return btImportar
        End Get
    End Property
    Public ReadOnly Property BotaoExportar As BarButtonItem
        Get
            Return btExportar
        End Get
    End Property
    Public ReadOnly Property BotaoExcluir As BarButtonItem
        Get
            Return btExcluir
        End Get
    End Property
    Public ReadOnly Property BotaoGravar As BarButtonItem
        Get
            Return btGravar
        End Get
    End Property

#End Region

    Private Sub ucConsultas_Disposed(sender As Object, e As System.EventArgs) Handles Me.Disposed
        If Not Me.DesignMode AndAlso woERP IsNot Nothing Then
            woRowSelecionada = Nothing
            For Each woParametro As ParametroTipo In woParametros
                woParametro.Dispose()
            Next
            For Each woLabel As DevExpress.XtraEditors.LabelControl In woLabels
                woLabel.Dispose()
            Next
            woAllControls.Clear()
            woAllControls = Nothing
            waNomeParametro = Nothing
            woConsulta.Dispose()
        End If
    End Sub

#Region "Funções e Métodos"
#Region "Public"
    Public Sub ResetControls()
        If Not woParametros Is Nothing Then
            For Each woCtrl As Object In woAllControls
                woCtrl.Visible = False
                If Not woCtrl.Parent Is Nothing Then
                    Try
                        ''ao removover o parent de checkbox tem ocasionado erro e não termina de criar a consulta
                        ''incluido o try catch par ase ocorrer erro a consulta termina de ser criada
                        woCtrl.Parent.Controls.Remove(woCtrl)
                    Catch
                    End Try
                End If
                woCtrl.Tag = Nothing
                woCtrl = Nothing
            Next
            woAllControls.Clear()

            For Each woLabel In woLabels
                woLabel.Parent = Nothing
            Next
            Array.Clear(woLabels, 0, woLabels.Length)
            woLabels = Nothing
            woLabels = New DevExpress.XtraEditors.LabelControl() {}
            btExecutarFiltro.TabIndex = 99
        End If
    End Sub
    Public Sub AbrirConsultaSemForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As TipoLayout)
        If DesignMode Then Return

        If Not woERP Is Nothing Then
            Me.FuncPessoal = New FuncaoPessoal

            MFAbrirConsulta(pNomeConsulta, pTipoLayout)

            Dim wsNomeLayout As String = UsuarioConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_NOME_ULTIM0_LAYOUT & "_" & pNomeConsulta, "")
            Dim wsNomeFiltro As String = UsuarioConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_NOME_ULTIMO_FILTRO & "_" & pNomeConsulta, "")

            MFLoad(wsNomeFiltro, wsNomeLayout)
        End If
    End Sub
    Public Sub AbrirConsulta(ByVal pNomeConsulta As String, ByVal pTipoLayout As TipoLayout, Optional ByVal pDialog As Boolean = False)
        If DesignMode Then Return

        If Not woERP Is Nothing Then
            Try
                Dim woForm As Form = Me.Parent

                MFAbrirConsulta(pNomeConsulta, pTipoLayout)

                Dim wsNomeLayout As String = UsuarioConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_NOME_ULTIM0_LAYOUT & "_" & pNomeConsulta, "")
                Dim wsNomeFiltro As String = UsuarioConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_NOME_ULTIMO_FILTRO & "_" & pNomeConsulta, "")

                MFLoad(wsNomeFiltro, wsNomeLayout)

                If Not woForm Is Nothing AndAlso Not woForm.Visible Then
                    If pDialog Then
                        woForm.ShowDialog(woERP.FormPrincipal)
                    Else
                        woForm.Show(woERP.FormPrincipal)
                    End If
                End If
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            End Try
        End If
    End Sub
    Public Sub AtualizarGrid()
        btExecutarFiltro_Click(Nothing, Nothing)
    End Sub
    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        If Not DesignMode Then
            woConsulta = New MontaConsulta
            FuncPessoal = New FuncaoPessoal
        End If

    End Sub
    Public Sub RefreshData()
        btExecutarFiltro_Click(Nothing, Nothing)
    End Sub
    Public Sub AddParametro(ByVal Parametro As ParametroTipo)
        Util.AddItemArray(Parametros, Parametro)
    End Sub
    Public Sub PreVisualizar(ByVal pNomeRelatorio As String, ByVal pParametrosNome As String(), ByVal pParametrosValor As String(), Optional pModal As Boolean = False, Optional pFecharAposAbertura As Boolean = False)
        Try
            MFValidarAcessoRelatorio("rpt" & pNomeRelatorio)

            MFProcessando(True)

            MFMontarGrid()

            If pParametrosNome IsNot Nothing AndAlso pParametrosValor IsNot Nothing Then
                waParametrosNome = pParametrosNome
                waParametrosValor = pParametrosValor
            End If

            RemoveHandler woConsulta.AdicionaParametros, AddressOf MFAdicionaParametros
            AddHandler woConsulta.AdicionaParametros, AddressOf MFAdicionaParametros

            RemoveHandler woConsulta.ValidarAntesPreview, AddressOf MFAntesImprimir
            AddHandler woConsulta.ValidarAntesPreview, AddressOf MFAntesImprimir

            woConsulta.PreVisualizar(gvPrincipal.ActiveFilterString, pNomeRelatorio, xgPrincipal.DataSource, pModal,, pFecharAposAbertura)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Public Sub Imprimir(ByVal pNomeRelatorio As String, ByVal pParametrosNome As String(), ByVal pParametrosValor As String(), pImpressora As String)
        Try
            MFValidarAcessoRelatorio("rpt" & pNomeRelatorio)

            MFProcessando(True)

            MFMontarGrid()

            If pParametrosNome IsNot Nothing AndAlso pParametrosValor IsNot Nothing Then
                waParametrosNome = pParametrosNome
                waParametrosValor = pParametrosValor
            End If

            RemoveHandler woConsulta.AdicionaParametros, AddressOf MFAdicionaParametros
            AddHandler woConsulta.AdicionaParametros, AddressOf MFAdicionaParametros

            RemoveHandler woConsulta.ValidarAntesPreview, AddressOf MFAntesImprimir
            AddHandler woConsulta.ValidarAntesPreview, AddressOf MFAntesImprimir

            woConsulta.Imprimir(gvPrincipal.ActiveFilterString, pNomeRelatorio, xgPrincipal.DataSource, pImpressora)
        Finally
            MFProcessando(False)
        End Try
    End Sub

    ''' <summary>
    ''' Exportação do relatório
    ''' </summary>
    ''' <remarks></remarks>
    Public Function Exportar(ByVal pNomeRelatorio As String, ByVal pFiltro As String, ByVal pPasta As String, Optional ByVal pFormato As MontaConsulta.csFormatoExportacao = MontaConsulta.csFormatoExportacao.Pdf, Optional ByVal pNomeArquivo As String = "") As String

        Dim wsRet As String = ""

        Try
            MFProcessando(True)

            MFMontarGrid()

            wsRet = woConsulta.Exportar(pFiltro, pNomeRelatorio, xgPrincipal.DataSource, pPasta, pFormato, pNomeArquivo)
        Finally
            MFProcessando(False)
        End Try

        Return wsRet

    End Function

    ''' <summary>
    ''' Utilizada para exportar as consultas para Excel, Word, Html e Pdf sem precisar abrir a tela.
    ''' </summary>
    ''' <param name="pExportarPara"></param>
    ''' <param name="pNomeLayout">Nome do layout a ser exportado. Caso esteja em branco sera exportado o layout padrão</param>
    ''' <remarks></remarks>
    Public Sub ExportarConsulta(ByVal pExportarPara As eExportarPara, Optional ByVal pNomeLayout As String = "")
        Try
            MFProcessando(True)

            MFExecutarAberturaLayout()

            If gvPrincipal.DataSource Is Nothing OrElse gvPrincipal.RowCount <= 0 Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("Nenhum registro encontrado para exportação.", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
            If pNomeLayout = "" Then
                pNomeLayout = woConsulta.NomeConsulta
            End If

            If woConsulta.NomeConsulta <> pNomeLayout Then
                For i As Integer = 0 To gvLayouts.RowCount - 1
                    If Not gvLayouts.GetDataRow(i) Is Nothing Then
                        If gvLayouts.GetDataRow(i)("NomeLayout") = pNomeLayout Then
                            gvLayouts.FocusedRowHandle = i
                            Exit For
                        End If
                    End If
                Next
            End If

            MFExportar(pExportarPara)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Public Sub ExecutarFiltro()
        If woConsulta.ConsultaSQL.Rows.Count = 0 AndAlso woConsulta.ConsultaLayout.Rows.Count = 0 AndAlso woConsulta.ConsultaRelatorio.Rows.Count = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Nenhuma consulta foi selecionada", Excecao.ErroTipo.etValidacaoRegraNegocio)
        Else
            wsWhere = ""
            MFMontarGrid()
        End If
    End Sub
    Public Sub SelecionarLayout(ByVal pNomeLayout As String)
        Try
            For i As Integer = 0 To woConsulta.ConsultaLayout.Rows.Count - 1
                If woConsulta.ConsultaLayout.Rows(i)("NomeLayout").ToString.ToUpper = pNomeLayout.ToUpper Then
                    gvLayouts.FocusedRowHandle = i
                End If
            Next
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Public Sub SelecionarFiltro(ByVal pNomeFiltro As String)
        Try
            For i As Integer = 0 To woConsulta.ConsultaFiltro.Rows.Count - 1
                If woConsulta.ConsultaFiltro.Rows(i)("NomeFiltro").ToString.ToUpper = pNomeFiltro.ToUpper Then
                    gvFiltro.FocusedRowHandle = i
                End If
            Next
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Public Sub LimparGrid()
        xgPrincipal.DataSource = Nothing
    End Sub
#End Region
#Region "Private"
    Private Sub MFAbrirConsulta(ByVal pNomeConsulta As String, ByVal pTipoLayout As TipoLayout)
        If pNomeConsulta Is Nothing Then pNomeConsulta = ""
        If pNomeConsulta.Trim = "" Then
            woConsulta.AbrirConsulta(CNT_CONSULTA_VAZIA)
        Else
            MFValidarAcessoConsulta("cns" & RetiraCaracteresEspeciais(pNomeConsulta))

            woConsulta.AbrirConsulta(pNomeConsulta)
            Dim woListaParametros As List(Of ParametroTipo) = ParametroTipo.XmlParaParametros(woConsulta.ConsultaSQL.CampoPorNome("Parametros"))
            If woListaParametros.Count > 0 Then
                Me.Parametros = woListaParametros.ToArray
            End If
        End If

        If pTipoLayout <> CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta Then
            If woConsulta.ConsultaSQL.Rows.Count = 0 Then
                Throw New CEOSoftware.ERP.Excecao.CEOException(String.Format("Consulta '{0}' não encontrada na base de dados.", pNomeConsulta), Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
        End If

        Me.Tipo = pTipoLayout
        Me.CodUsuario = woERP.Configuracao.Usuario.Codigo
    End Sub
    Private Sub MFValidarAcessoConsulta(ByVal psNomeConsulta As String)
        If Not FuncPessoal.ValidarAcessoRotina(psNomeConsulta, FuncPessoal.ObterAcessoConsultas(woERP.Configuracao.Usuario.Codigo)) Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Usuário logado não possui acesso a esta consulta.", Excecao.ErroTipo.etValidacaoUsuario)
        End If
    End Sub
    Private Sub MFValidarAcessoRelatorio(ByVal psNomeRelatorio As String)
        If Not FuncPessoal.ValidarAcessoRotina(psNomeRelatorio, FuncPessoal.ObterAcessoRelatorio(woERP.Configuracao.Usuario.Codigo)) Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Usuário logado não possui acesso a este relatório.", Excecao.ErroTipo.etValidacaoUsuario)
        End If
    End Sub
    Private Sub MFLoad(Optional pNomeFiltro As String = "", Optional pNomeLayout As String = "")
        MFProcessando(True)

        MFConfigurarCampos()

        MFExecutarAberturaLayout(pNomeLayout, pNomeFiltro)

        MFProcessando(False)
    End Sub
    Private Sub MFConfigurarCampos()
        cbTipoRelatorio.Items.Clear()
        cbTipoLayout.Items.Clear()
        For Each row As DataRow In ERP.Cadastros.Dados.Consulta.TiposConsulta.Rows
            cbTipoRelatorio.Items.Add(row("TipoConsulta"))
            cbTipoLayout.Items.Add(row("TipoConsulta"))
        Next

        If MFEmpty(UsuarioConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_ATUALIZAR_FILTRO_CLIQUE, "")) Then
            chkAtualizarClicar.Checked = True
        Else
            chkAtualizarClicar.Checked = IIf(MFVal(UsuarioConfiguracaoVariavel.LerConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_ATUALIZAR_FILTRO_CLIQUE)) > 0, True, False)
        End If
    End Sub
    Private Sub MFMontarListaControles()
        Dim wsFiltroSQL As String = ""

        If Not wbNotMount Then
            ResetControls()
            If woParametros.Length > 0 Then
                For i As Integer = 0 To UBound(woParametros)

                    wsFiltroSQL = ""

                    If woParametros(i).VariavelAmbiente.Count > 0 Then
                        wsFiltroSQL = MFFiltroAmbiente(MontaConsulta.csTipoVariavelAbiente.Controle, woParametros(i).VariavelAmbiente)
                    End If

                    If Not woParametros(i).TabelaFiltrar.Trim.Equals("") OrElse (woParametros(i).NaoCompoeFiltro AndAlso woParametros(i).VisivelNoFiltro) Then
                        If Not woParametros(i) Is Nothing Then

                            If Not MFEmpty(woParametros(i).FiltroSQL.ToString) Then
                                wsFiltroSQL &= IIf(MFEmpty(wsFiltroSQL), "", " and ")
                                wsFiltroSQL &= woParametros(i).FiltroSQL.ToString
                            End If

                            If woParametros(i).Operador = SqlOperador.Entre Then
                                woParametros(i).Controle = New ucBetween
                                CType(woParametros(i).Controle, Windows.Forms.Control).Name = woParametros(i).TabelaFiltrar.ToString & "_" & woParametros(i).NomeCampo.ToString
                            Else
                                woParametros(i).Controle = MFGetNewControl(woParametros(i).Tipo)
                                CType(woParametros(i).Controle, Windows.Forms.Control).Name = woParametros(i).TabelaFiltrar.ToString & "_" & woParametros(i).NomeCampo.ToString
                            End If

                            Dim NewSize As Size = woParametros(i).Tamanho
                            Dim NewLocation As Point = woParametros(i).Localizacao

                            woParametros(i).Controle.Parent = pnlFiltros
                            woParametros(i).Controle.Location = Nothing
                            woParametros(i).Controle.Location = NewLocation
                            woParametros(i).Controle.Size = Nothing
                            woParametros(i).Controle.Size = NewSize
                            If woParametros(i).TabIndex > 0 Then
                                woParametros(i).Controle.TabIndex = woParametros(i).TabIndex - 1
                            End If

                            woAllControls.Add(woParametros(i).Controle)

                            Select Case woParametros(i).Tipo
                                Case TipoControle.CheckEdit
                                    woParametros(i).Controle.AutoSize = True
                                    woParametros(i).Controle.Checked = CBool(IIf(woParametros(i).Valor.ToString.Trim = "", False.ToString, woParametros(i).Valor.ToString))
                                    woParametros(i).Controle.Enabled = True
                                    woParametros(i).Controle.Tag = woParametros(i).TabelaFiltrar.ToString & "." & woParametros(i).NomeCampo.ToString
                                    woParametros(i).Controle.Texto = woParametros(i).Titulo.ToString

                                    AddHandler CType(woParametros(i).Controle, CSCheckBox.CSCheckBox).CheckedChanged, AddressOf MFParametroChekedChanged
                                Case TipoControle.ComboBoxEdit

                                    If Not Me.DesignMode AndAlso Not woERP Is Nothing Then
                                        If Not woParametros(i).Itens Is Nothing AndAlso woParametros(i).Itens.Length > 0 Then
                                            CType(woParametros(i).Controle, CSComboBox.CSComboBox).StringAdd(woParametros(i).Itens)
                                            woParametros(i).Controle.Values = woParametros(i).Valores
                                        Else
                                            CType(woParametros(i).Controle, CSComboBox.CSComboBox).AddEmpytItem = True
                                            CType(woParametros(i).Controle, CSComboBox.CSComboBox).CampoRetorno = woParametros(i).CampoRetorno.ToString
                                            CType(woParametros(i).Controle, CSComboBox.CSComboBox).CampoMostrar = woParametros(i).CampoMostrar.ToString
                                            CType(woParametros(i).Controle, CSComboBox.CSComboBox).FiltroSQL = wsFiltroSQL
                                            CType(woParametros(i).Controle, CSComboBox.CSComboBox).Tabela = woParametros(i).Tabela.ToString
                                            CType(woParametros(i).Controle, CSComboBox.CSComboBox).Dados = woERP.dbADO
                                            CType(woParametros(i).Controle, CSComboBox.CSComboBox).Refresh()
                                        End If
                                        CType(woParametros(i).Controle, CSComboBox.CSComboBox).ListIndex = 0
                                        If Not woParametros(i).Valores Is Nothing Then
                                            CType(woParametros(i).Controle, CSComboBox.CSComboBox).ListIndex = Array.IndexOf(woParametros(i).Valores, woParametros(i).Valor)
                                        End If
                                        CType(woParametros(i).Controle, CSComboBox.CSComboBox).TextMostrado = woParametros(i).Valor.ToString
                                    End If
                                    CType(woParametros(i).Controle, CSComboBox.CSComboBox).Obrigatorio = woParametros(i).Obrigatorio
                                    CType(woParametros(i).Controle, CSComboBox.CSComboBox).Enabled = True
                                    CType(woParametros(i).Controle, CSComboBox.CSComboBox).ReadOnlyCS = False
                                    CType(woParametros(i).Controle, CSComboBox.CSComboBox).Tag = woParametros(i).TabelaFiltrar.ToString & "." & woParametros(i).NomeCampo.ToString
                                    CType(woParametros(i).Controle, CSComboBox.CSComboBox).Sorted = False

                                    Dim woLabel As DevExpress.XtraEditors.LabelControl = MFObterLabel(woParametros(i).Titulo, woParametros(i).Localizacao)
                                    woLabel.Name = "lb" & woParametros(i).Nome
                                    woLabel.Parent = pnlFiltros
                                    woLabel.Tag = woParametros(i).Controle.Name.ToString

                                    Util.AddItemArray(woLabels, woLabel)

                                    AddHandler CType(woParametros(i).Controle, CSComboBox.CSComboBox).Click, AddressOf MFParametroChange
                                Case TipoControle.ComboCheckBoxEdit

                                    If Not Me.DesignMode AndAlso Not woERP Is Nothing Then
                                        If Not woParametros(i).Itens Is Nothing AndAlso woParametros(i).Itens.Length > 0 Then
                                            For j As Integer = 0 To woParametros(i).Valores.Length - 1
                                                CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).Properties.Items.Add(woParametros(i).Valores(j), woParametros(i).Itens(j))
                                            Next
                                        Else
                                            CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).CampoRetorno = woParametros(i).CampoRetorno.ToString
                                            CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).CampoMostrar = woParametros(i).CampoMostrar.ToString
                                            CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).FiltroSQL = wsFiltroSQL
                                            CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).Tabela = woParametros(i).Tabela.ToString
                                            CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).Dados = woERP.dbADO
                                            CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).Refresh()
                                        End If
                                    End If

                                    CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).Obrigatorio = woParametros(i).Obrigatorio
                                    CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).Enabled = True
                                    CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).Tag = woParametros(i).TabelaFiltrar.ToString & "." & woParametros(i).NomeCampo.ToString

                                    Dim woLabel As DevExpress.XtraEditors.LabelControl = MFObterLabel(woParametros(i).Titulo, woParametros(i).Localizacao)
                                    woLabel.Name = "lb" & woParametros(i).Nome
                                    woLabel.Parent = pnlFiltros
                                    woLabel.Tag = woParametros(i).Controle.Name.ToString

                                    Util.AddItemArray(woLabels, woLabel)

                                    AddHandler CType(woParametros(i).Controle, CSComboBox.CSComboCheckBox).Click, AddressOf MFParametroChange
                                Case TipoControle.TextListBox
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).Obrigatorio = woParametros(i).Obrigatorio
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).CampoRetorno = Split(woParametros(i).CampoMostrar.Replace(" ", ""), ",")
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).BuscarCampos = New BuscarCampo
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).BuscarCampos.Name = woParametros(i).CampoRetorno.ToString()
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).BuscarCampos.TipoCampo = woParametros(i).TipoCampo
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).BuscarCampos.UtilizarOperador = Operador.Igual
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).Dados = woERP.dbADO
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).FiltroSQL = wsFiltroSQL
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).NomeTabela = woParametros(i).Tabela.ToString
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).Enabled = True
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).ReadOnly = False
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).Tag = woParametros(i).TabelaFiltrar.ToString & "." & woParametros(i).NomeCampo.ToString
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).Values = woParametros(i).Valor.ToString
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).Caption = woParametros(i).Titulo
                                    CType(woParametros(i).Controle, CSText.CSTextListBox).BuscarValor.ExibirMensagemRetorno = woParametros(i).ExibirMensagemRetorno
                                Case TipoControle.Edit
                                    woParametros(i).Controle.Obrigatorio = woParametros(i).Obrigatorio
                                    If Not TypeOf woParametros(i).Controle Is ucBetween Then
                                        woParametros(i).Controle.Decimais = CByte(woParametros(i).QtdDecimais)
                                    End If

                                    If woParametros(i).Operador = SqlOperador.Entre Then
                                        woParametros(i).Controle.Enabled = True
                                        woParametros(i).Controle.Tag = woParametros(i).TabelaFiltrar.ToString & "." & woParametros(i).NomeCampo.ToString
                                        woParametros(i).Controle.Caption = woParametros(i).Titulo
                                        Select Case woParametros(i).TipoCampo
                                            Case SQL.TipoCampo.csData : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.Data
                                            Case SQL.TipoCampo.csDataHora : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.DataHora
                                            Case SQL.TipoCampo.csHora : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.Hora
                                            Case SQL.TipoCampo.csNumerico : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.Numero
                                        End Select
                                    Else
                                        If Not Me.DesignMode AndAlso Not woERP Is Nothing Then
                                            woParametros(i).Controle.CampoRetorno = woParametros(i).CampoRetorno.ToString
                                            woParametros(i).Controle.Dados = woERP.dbADO
                                            woParametros(i).Controle.FiltroSQL = wsFiltroSQL
                                            woParametros(i).Controle.NomeTabela = woParametros(i).Tabela.ToString
                                            woParametros(i).Controle.ExecutarBuscarTextChange = False

                                            If woParametros(i).Controle.CampoRetorno.Trim <> "" AndAlso woParametros(i).Controle.NomeTabela.Trim <> "" Then
                                                woParametros(i).Controle.BuscarValor = New BuscarTabela
                                                woParametros(i).Controle.BuscarValor.Dados = woERP.dbADO
                                                woParametros(i).Controle.BuscarValor.BuscarControles = False
                                                woParametros(i).Controle.BuscarValor.NuncaMostrarMensagem = True
                                                woParametros(i).Controle.BuscarValor.CampoRetorno = New String() {woParametros(i).CampoRetorno.ToString}
                                                woParametros(i).Controle.BuscarValor.FiltroSQL = wsFiltroSQL
                                                woParametros(i).Controle.BuscarValor.Tabela = woParametros(i).Tabela.ToString
                                                woParametros(i).Controle.BuscarValor.ExibirMensagemRetorno = woParametros(i).ExibirMensagemRetorno

                                                woParametros(i).Controle.BuscarValor.BuscarCampos = New BuscarCampo() {New BuscarCampo}
                                                woParametros(i).Controle.BuscarValor.BuscarCampos(0).Name = woParametros(i).CampoRetorno.ToString()
                                                woParametros(i).Controle.BuscarValor.BuscarCampos(0).TipoCampo = woParametros(i).TipoCampo
                                                woParametros(i).Controle.BuscarValor.BuscarCampos(0).UtilizarOperador = woParametros(i).Operador
                                            End If
                                        End If

                                        woParametros(i).Controle.Enabled = True
                                        CType(woParametros(i).Controle, CSText.CSTextBox).ReadOnlyCS = False
                                        woParametros(i).Controle.Tag = woParametros(i).TabelaFiltrar.ToString & "." & woParametros(i).NomeCampo.ToString
                                        woParametros(i).Controle.Text = woParametros(i).Valor.ToString

                                        Select Case woParametros(i).TipoCampo
                                            Case SQL.TipoCampo.csData, SQL.TipoCampo.csDataHora : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.Data
                                            Case SQL.TipoCampo.csHora : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.Hora
                                            Case SQL.TipoCampo.csDataHora : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.DataHora
                                            Case SQL.TipoCampo.csNumerico : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.Numero
                                            Case SQL.TipoCampo.csString : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.Nenhum
                                            Case Else : woParametros(i).Controle.TipoCampo = CSText.CSTextBox.csTipoCampo.Nenhum
                                        End Select

                                        Dim woLabel As DevExpress.XtraEditors.LabelControl = MFObterLabel(woParametros(i).Titulo, woParametros(i).Localizacao)
                                        woLabel.Name = "lb" & woParametros(i).Nome
                                        woLabel.Parent = pnlFiltros
                                        woLabel.Tag = woParametros(i).Controle.Name.ToString

                                        Util.AddItemArray(woLabels, woLabel)

                                        AddHandler CType(woParametros(i).Controle, CSText.CSTextBox).TextChanged, AddressOf MFParametroChange
                                    End If
                            End Select
                        End If
                    End If

                    RaiseEvent ItemAdd(i)
                Next
            End If
        End If

    End Sub
    Private Function MFGetNewControl(ByVal ControlType As TipoControle) As Object
        Dim woControl As Object = Nothing

        Select Case ControlType
            Case TipoControle.CheckEdit : woControl = New CSCheckBox.CSCheckBox
            Case TipoControle.ComboBoxEdit : woControl = New CSComboBox.CSComboBox
            Case TipoControle.ComboCheckBoxEdit : woControl = New CSComboBox.CSComboCheckBox
            Case TipoControle.Edit : woControl = New CSText.CSTextBox
            Case TipoControle.TextListBox : woControl = New CSText.CSTextListBox
        End Select

        Return woControl
    End Function
    Private Function MFObterLabel(ByVal pCaption As String, ByVal pLocation As Point) As DevExpress.XtraEditors.LabelControl

        Dim woLabel As New DevExpress.XtraEditors.LabelControl

        Dim woLocation As New Point

        woLocation.X = pLocation.X
        woLocation.Y = pLocation.Y - 15

        woLabel.Location = woLocation
        woLabel.Text = pCaption

        Return woLabel

    End Function
    Private Sub MFPreparEventos()
        RemoveHandler woConsulta.Relatorio.PageHeader.AfterPrint, AddressOf MFPageHeaderAfterPrint
        RemoveHandler woConsulta.Relatorio.PageHeader.BeforePrint, AddressOf MFPageHeaderBeforePrint
        RemoveHandler woConsulta.Relatorio.Detail.AfterPrint, AddressOf MFDetailAfterPrint
        RemoveHandler woConsulta.Relatorio.Detail.BeforePrint, AddressOf MFDetailBeforePrint
        RemoveHandler woConsulta.Relatorio.topMargem.AfterPrint, AddressOf MFtopMargemAfterPrint
        RemoveHandler woConsulta.Relatorio.topMargem.BeforePrint, AddressOf MFtopMargem_BeforePrint
        RemoveHandler woConsulta.Relatorio.PageFooter.AfterPrint, AddressOf MFPageFooterAfterPrint
        RemoveHandler woConsulta.Relatorio.PageFooter.BeforePrint, AddressOf MFPageFooterBeforePrint
        RemoveHandler woConsulta.Relatorio.bottMargem.AfterPrint, AddressOf MFbottMargemAfterPrint
        RemoveHandler woConsulta.Relatorio.bottMargem.BeforePrint, AddressOf MFbottMargemBeforePrint

        AddHandler woConsulta.Relatorio.PageHeader.AfterPrint, AddressOf MFPageHeaderAfterPrint
        AddHandler woConsulta.Relatorio.PageHeader.BeforePrint, AddressOf MFPageHeaderBeforePrint
        AddHandler woConsulta.Relatorio.Detail.AfterPrint, AddressOf MFDetailAfterPrint
        AddHandler woConsulta.Relatorio.Detail.BeforePrint, AddressOf MFDetailBeforePrint
        AddHandler woConsulta.Relatorio.topMargem.AfterPrint, AddressOf MFtopMargemAfterPrint
        AddHandler woConsulta.Relatorio.topMargem.BeforePrint, AddressOf MFtopMargem_BeforePrint
        AddHandler woConsulta.Relatorio.PageFooter.AfterPrint, AddressOf MFPageFooterAfterPrint
        AddHandler woConsulta.Relatorio.PageFooter.BeforePrint, AddressOf MFPageFooterBeforePrint
        AddHandler woConsulta.Relatorio.bottMargem.AfterPrint, AddressOf MFbottMargemAfterPrint
        AddHandler woConsulta.Relatorio.bottMargem.BeforePrint, AddressOf MFbottMargemBeforePrint
    End Sub
    Private Sub MFConfiguraMenu(Optional ByVal pAba As AbaExibicao = AbaExibicao.aeLayouts)

        If CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta = Me.Tipo Then
            btNovo.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
            btAlterar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
            btImportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
            btExportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
            btExcluir.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
            btGravar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
            btEditarPainelFiltro.Visibility = BarItemVisibility.Always
            btSQLMontada.Visible = True
            HabilitaMenuRelatorio = True
        Else
            btNovo.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            btAlterar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            btImportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            btExportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            btExcluir.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            btEditarPainelFiltro.Visibility = BarItemVisibility.Never
            btSQLMontada.Visible = False
            HabilitaMenuRelatorio = False
        End If

        If Me.PermiterAlterarConsulta Then
            btGravar.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
        Else
            btGravar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        End If

        If pAba = AbaExibicao.aeRelatorios Then
            btEmail.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
        Else
            btEmail.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        End If

    End Sub
    Private Sub MFProcessamentoSQl(ByRef ComandoSQL As String)
        RaiseEvent ProcessamentoSQL(ComandoSQL)
    End Sub
    Private Sub MFMontarGrid()
        If woERP IsNot Nothing OrElse (woERP IsNot Nothing AndAlso xgPrincipal.DataSource Is Nothing) Then
            Try
                RaiseEvent AntesAbrirConsulta(woConsulta, woConsulta.NomeConsulta, Tipo)

                If xgPrincipal.DataSource IsNot Nothing Then
                    MFValidarControleObrigatorio()
                End If

                RemoveHandler woConsulta.ProcessarSQL, AddressOf MFProcessamentoSQl
                AddHandler woConsulta.ProcessarSQL, AddressOf MFProcessamentoSQl

                MFProcessando(True)

                woConsulta.Tipo = Tipo

                xgPrincipal.DataSource = Nothing
                MFMontaFiltro()
                If woConsulta.ObterConsulta(Where).Trim <> "" Then
                    wsComandoSQL = woConsulta.ObterConsulta(Where)

                    wsComandoSQL = MFParametrosAdicionais(wsComandoSQL)

                    If wbIniciando Then
                        wsComandoSQL = MFStrTran(wsComandoSQL, "--::AND", "")
                        wsComandoSQL = MFStrTran(wsComandoSQL, "--::WHERE", "")

                        If wsComandoSQL.ToUpper.Contains("ORDER BY") Then
                            Dim wiIndex As Integer = wsComandoSQL.LastIndexOf("ORDER BY", StringComparison.OrdinalIgnoreCase)
                            If wiIndex > 0 AndAlso Not wsComandoSQL.Substring(0, wiIndex).Contains("OVER (") Then
                                wsComandoSQL = wsComandoSQL.Substring(0, wiIndex)
                            End If
                        End If


                        wsComandoSQL = $"SELECT * FROM ({wsComandoSQL}) AS tab WHERE 1=2"
                    End If

                    RaiseEvent AntesExecutarComandoSQL(wsComandoSQL)

                    Dim woTabela As DataTable = woERP.dbADO.DataTable(wsComandoSQL)
                    xgPrincipal.DataSource = woTabela

                    'Se existir muita linha, o sistema trava até ajustar todas as colunas.
                    'Por isso foi limitado para fazer o ajuste com base em no máximo 15 linhas
                    'Somente para consulta nova
                    If gvPrincipal.ViewCaption.Trim.Length = 0 Then
                        gvPrincipal.BestFitMaxRowCount = 15
                        gvPrincipal.BestFitColumns()
                    End If

                    gvPrincipal.OptionsView.GroupFooterShowMode = GroupFooterShowMode.Hidden
                    gvPrincipal.OptionsView.ShowFooter = False

                    Dim woCamposVisiveis As New List(Of String)

                    Try
                        For Each parametro As ParametroTipo In Me.Parametros
                            If parametro.VisivelNaGrid Then
                                woCamposVisiveis.Add(parametro.NomeCampo)
                            End If
                            If parametro.NomeCampo <> "" Then
                                If Not gvPrincipal.Columns(parametro.NomeCampo) Is Nothing Then
                                    gvPrincipal.Columns(parametro.NomeCampo).Caption = parametro.Titulo

                                    If parametro.TipoCampo = SQL.TipoCampo.csNText Then
                                        gvPrincipal.Columns(parametro.NomeCampo).ColumnEdit = rteRepository
                                    End If
                                End If

                                If parametro.PreviewSN Then
                                    gvPrincipal.PreviewFieldName = parametro.NomeCampo
                                End If

                                If parametro.TotalizarNoGrupo <> TipoTotalizacao.NaoTotalizar Then
                                    Dim item As GridGroupSummaryItem = New GridGroupSummaryItem()

                                    item.FieldName = parametro.NomeCampo

                                    Select Case parametro.TotalizarNoGrupo
                                        Case TipoTotalizacao.Contar
                                            If gvPrincipal.Columns(parametro.NomeCampo).Summary.ActiveCount = 0 Then
                                                gvPrincipal.Columns(parametro.NomeCampo).Summary.Add(DevExpress.Data.SummaryItemType.Count, parametro.NomeCampo, "{0:#,##0;;##}")
                                            End If

                                            item.SummaryType = DevExpress.Data.SummaryItemType.Count
                                            item.DisplayFormat = "{0:#,##0;;##}"
                                        Case TipoTotalizacao.Somar
                                            Dim wsMascara As String = "{0:#,###0." & MFReplicate("0", parametro.QtdDecimais) & ";(#,###0." & MFReplicate("0", parametro.QtdDecimais) & ");#}"

                                            If gvPrincipal.Columns(parametro.NomeCampo).Summary.ActiveCount = 0 Then
                                                gvPrincipal.Columns(parametro.NomeCampo).Summary.Add(DevExpress.Data.SummaryItemType.Sum, parametro.NomeCampo, wsMascara)
                                            End If

                                            item.SummaryType = DevExpress.Data.SummaryItemType.Sum
                                            item.DisplayFormat = wsMascara
                                    End Select

                                    item.ShowInGroupColumnFooter = gvPrincipal.Columns(parametro.NomeCampo)

                                    gvPrincipal.GroupSummary.Add(item)

                                    If gvPrincipal.OptionsView.GroupFooterShowMode <> GroupFooterShowMode.VisibleAlways Then
                                        gvPrincipal.OptionsView.GroupFooterShowMode = GroupFooterShowMode.VisibleAlways
                                    End If

                                    If Not gvPrincipal.OptionsView.ShowFooter Then gvPrincipal.OptionsView.ShowFooter = True
                                End If

                                Select Case parametro.TipoCampo
                                    Case SQL.TipoCampo.csData
                                        If Not gvPrincipal.Columns(parametro.Nome.Replace("cln", "")) Is Nothing Then
                                            gvPrincipal.Columns(parametro.Nome.Replace("cln", "")).DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                                            gvPrincipal.Columns(parametro.Nome.Replace("cln", "")).DisplayFormat.FormatString = "dd/MM/yyyy"
                                        End If
                                    Case SQL.TipoCampo.csDataHora
                                        If Not gvPrincipal.Columns(parametro.Nome.Replace("cln", "")) Is Nothing Then
                                            gvPrincipal.Columns(parametro.Nome.Replace("cln", "")).DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                                            gvPrincipal.Columns(parametro.Nome.Replace("cln", "")).DisplayFormat.FormatString = "dd/MM/yyyy HH:mm:ss"
                                        End If
                                    Case SQL.TipoCampo.csHora
                                        If Not gvPrincipal.Columns(parametro.Nome.Replace("cln", "")) Is Nothing Then
                                            gvPrincipal.Columns(parametro.Nome.Replace("cln", "")).DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                                            gvPrincipal.Columns(parametro.Nome.Replace("cln", "")).DisplayFormat.FormatString = "HH:mm:ss"
                                        End If
                                End Select
                            End If
                        Next

                        For Each coluna As DevExpress.XtraGrid.Columns.GridColumn In gvPrincipal.Columns
                            If Not woCamposVisiveis.Contains(coluna.FieldName) Then
                                coluna.Visible = False
                            End If
                            Select Case coluna.ColumnType.Name.ToUpper
                                Case "DECIMAL", "DOUBLE"
                                    coluna.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
                                    coluna.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                                    Dim QtdDecimais As Integer = 3
                                    If Not ParametroItem("cln" & coluna.FieldName) Is Nothing AndAlso ParametroItem("cln" & coluna.FieldName).QtdDecimais > 0 Then
                                        QtdDecimais = ParametroItem("cln" & coluna.FieldName).QtdDecimais
                                    End If
                                    coluna.DisplayFormat.FormatString = "#,###0." & MFReplicate("0", QtdDecimais) & ";(#,###0." & MFReplicate("0", QtdDecimais) & ");#"

                            End Select
                        Next
                    Finally
                        woCamposVisiveis.Clear()
                        woCamposVisiveis = Nothing
                    End Try

                End If

                MFProcessando(False)
                RaiseEvent DepoisAbrirConsulta(woConsulta, xgPrincipal.DataSource, woConsulta.NomeConsulta, Tipo)
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            End Try
        End If
    End Sub
    Private Sub MFPreviewReport()
        RemoveHandler woConsulta.AntesPreview, AddressOf MFPreparEventos
        AddHandler woConsulta.AntesPreview, AddressOf MFPreparEventos

        RemoveHandler woConsulta.AdicionaParametros, AddressOf MFAdicionaParametros
        AddHandler woConsulta.AdicionaParametros, AddressOf MFAdicionaParametros
    End Sub
    Private Sub MFEmail()

        Dim woEnviarEmail As New fEnviarEmail

        MFProcessando(True)

        woEnviarEmail.Grid = gvRelatorios

        woEnviarEmail.ShowDialog()

        MFProcessando(False)

    End Sub
    Private Sub MFExecutarAberturaLayout(Optional pNomeLayout As String = "", Optional pNomeFiltro As String = "")
        wsCaption = Me.Text
        MFConfiguraMenu()
        xgLayouts.DataSource = Nothing
        If woConsulta.ConsultaLayout IsNot Nothing Then
            xgLayouts.DataSource = woConsulta.ConsultaLayout.Tables
        End If
        xgFiltro.DataSource = Nothing
        If woConsulta.ConsultaLayout IsNot Nothing Then
            xgFiltro.DataSource = woConsulta.ConsultaFiltro.Tables
        End If
        xgRelatorios.DataSource = Nothing
        If woConsulta.ConsultaRelatorio IsNot Nothing Then
            xgRelatorios.DataSource = woConsulta.ConsultaRelatorio.Tables
        End If

        If pNomeFiltro = "" Then
            Dim woRowFiltro As DataRow = gvFiltro.GetDataRow(gvFiltro.FocusedRowHandle)

            gvFiltro.SelectRow(gvFiltro.GetRowHandle(0))
            gvFiltro_FocusedRowChanged(Nothing, Nothing)

            If Not woRowFiltro Is Nothing Then
                MFLerFiltro(woRowFiltro("NomeFiltro"))
            End If
            woRowFiltro = Nothing
        Else
            For i As Integer = 0 To gvFiltro.RowCount
                If gvFiltro.IsValidRowHandle(gvFiltro.GetRowHandle(i)) Then
                    Dim woRowFiltro As DataRow = gvFiltro.GetDataRow(gvFiltro.GetRowHandle(i))

                    If woRowFiltro IsNot Nothing AndAlso woRowFiltro("NomeFiltro").ToString.ToUpper = pNomeFiltro.ToUpper Then
                        gvFiltro.FocusedRowHandle = gvFiltro.GetRowHandle(i)
                    End If
                End If
            Next
            MFLerFiltro(pNomeFiltro)
        End If

        If woConsulta.NomeConsulta <> CNT_CONSULTA_VAZIA AndAlso (xgLayouts.DataSource IsNot Nothing OrElse xgRelatorios.DataSource IsNot Nothing) Then
            MFMontarGrid()
        End If

        If pNomeLayout = "" Then
            gvLayouts.SelectRow(gvLayouts.GetRowHandle(0))
            gvLayouts_FocusedRowChanged(Nothing, Nothing)

            Dim woRowLayout As DataRow = gvLayouts.GetDataRow(gvLayouts.FocusedRowHandle)

            If Not woRowLayout Is Nothing Then
                MFLerLayout(woRowLayout("NomeLayout"))
            End If
            woRowLayout = Nothing
        Else
            For i As Integer = 0 To gvLayouts.RowCount
                If gvLayouts.IsValidRowHandle(gvLayouts.GetRowHandle(i)) Then
                    Dim woRowLayout As DataRow = gvLayouts.GetDataRow(gvLayouts.GetRowHandle(i))

                    If woRowLayout IsNot Nothing AndAlso woRowLayout("NomeLayout").ToString.ToUpper = pNomeLayout.ToUpper Then
                        gvLayouts.FocusedRowHandle = gvLayouts.GetRowHandle(i)
                        Exit For
                    End If
                End If
            Next
            MFLerLayout(pNomeLayout)
        End If

        If woConsulta.NomeConsulta <> CNT_CONSULTA_VAZIA AndAlso (xgLayouts.DataSource IsNot Nothing OrElse xgRelatorios.DataSource IsNot Nothing) Then
            If (pNomeFiltro = "" AndAlso pNomeLayout = "") Then
                If gvLayouts.RowCount > 0 Then
                    gvLayouts.FocusedRowHandle = 0
                End If
                If xgFiltro.DataSource IsNot Nothing Then
                    If gvFiltro.RowCount > 0 Then
                        gvFiltro.FocusedRowHandle = 0
                    End If
                End If
            End If
        End If
    End Sub
    Private Sub MFLerLayout(ByVal pNomeLayout As String)

        If xgPrincipal.DataSource Is Nothing Then Exit Sub

        wbLendoXML = True

        Dim wsNovoLayout As String = pNomeLayout
        woConsulta.ConfigurarLayoutGrid(gvPrincipal, pNomeLayout)
        gvPrincipal.ViewCaption = pNomeLayout
        wbLendoXML = False
        MFAtribuirVisibilidadePainelFiltro(PainelVisivel)

    End Sub
    Private Sub MFLerFiltro(pNomeFiltro As String)
        Dim wsNovoLayout As String = pNomeFiltro

        woConsulta.ConfigurarFiltro(pnlFiltros, pNomeFiltro)
    End Sub
    Private Function MFConcatenaListaSelecao(pValor As String, pTipoCampo As SQL.TipoCampo) As String
        If pTipoCampo = SQL.TipoCampo.csString Then
            pValor = ("'" & pValor.Replace(",", "', '") & "'").Replace("' ", "'")
        ElseIf pTipoCampo = SQL.TipoCampo.csNumerico Then
            If pValor.Trim = "" Then
                pValor = -1
            End If
        End If

        Return pValor
    End Function
    Private Sub MFMontaFiltro()

        If woERP Is Nothing Then
            Exit Sub
        End If

        Dim woSQL As New SQL
        Dim woPacoteDados As CEOSoftware.ERP.Tabelas.PacoteDados = Nothing
        Dim woTabela As New CEOSoftware.ERP.Tabelas.Tabelas
        Dim wbPainelAux As Boolean = False
        Dim wbExecutarFiltro As Boolean = False

        Try
            wsWhere = ""
            woPacoteDados = New CEOSoftware.ERP.Tabelas.PacoteDados("Tabela")
            woSQL.TabelaPrincipal("Tabela")

            RaiseEvent AntesMontarWhere(woParametros)

            For Each woControl In woParametros
                If woControl.Controle IsNot Nothing AndAlso Not woControl.NaoCompoeFiltro AndAlso woControl.NomeCampo <> "" AndAlso woControl.TabelaFiltrar <> "" Then

                    If woControl.TipoCampo = SQL.TipoCampo.csString Then
                        Dim wsValor As String = woTabela.PegarValorControle(woControl.Controle)
                        If wsValor <> "" Then
                            If woControl.TamanhoCampo > 0 AndAlso woControl.TamanhoCampo > wsValor.Length AndAlso woControl.Controle.GetType.Name.ToUpper = GetType(CSText.CSTextBox).Name.ToUpper Then
                                Dim wiQtdZeros As Integer = woControl.TamanhoCampo - wsValor.Length
                                Dim wsValorAux As String = ""
                                For i As Integer = 0 To wiQtdZeros - 1
                                    wsValorAux &= "0"
                                Next
                                wsValor = wsValorAux & wsValor
                                woTabela.AtribuirValorControle(woControl.Controle, wsValor)
                                CType(woControl.Controle, CSText.CSTextBox).ReadOnlyCS = False
                            End If
                        End If
                    End If

                    If woControl.Operador = SqlOperador.Entre Then
                        Dim woTipoCampo As ADO.SQL.TipoCampo = woControl.TipoCampo
                        Dim wsValorInicial As String = CType(woControl.Controle, ucBetween).Values(0)
                        Dim wsValorFinal As String = CType(woControl.Controle, ucBetween).Values(1)
                        If wsValorInicial <> "" OrElse wsValorFinal <> "" Then
                            If woControl.TipoCampo = SQL.TipoCampo.csData OrElse woControl.TipoCampo = SQL.TipoCampo.csDataHora Then
                                If wsValorInicial.Trim <> "" Then
                                    wsValorInicial += " " & csHoraVazia
                                End If

                                If wsValorFinal.Trim <> "" Then
                                    wsValorFinal += " " & csHoraMax
                                End If

                                woTipoCampo = SQL.TipoCampo.csDataHora
                            End If
                            woSQL.SelecionarIntervalo(woTipoCampo, woControl.TabelaFiltrar & "." & woControl.NomeCampo, wsValorInicial, wsValorFinal)
                        End If
                    ElseIf woControl.Operador = SqlOperador.Em Then
                        Dim wsValores As String = woTabela.PegarValorControle(woControl.Controle)
                        If wsValores <> "-1" AndAlso wsValores.Trim <> "" Then
                            wsValores = MFConcatenaListaSelecao(wsValores, woControl.TipoCampo)
                            woSQL.SelecionarStringSQL(woControl.TabelaFiltrar & "." & woControl.NomeCampo & " in (" & wsValores & ")")
                        End If
                    Else
                        If (woControl.TipoCampo = SQL.TipoCampo.csDataHora OrElse woControl.TipoCampo = SQL.TipoCampo.csData) Then
                            If woTabela.PegarValorControle(woControl.Controle) <> Format(CDate(csDataVazia), "dd/MM/yyyy") Then
                                If woControl.Operador = SqlOperador.MenorOuIgual Then
                                    woSQL.SelecionarCampo(SQL.TipoCampo.csDataHora, woControl.TabelaFiltrar & "." & woControl.NomeCampo, (woTabela.PegarValorControle(woControl.Controle) & " " & csHoraMax), Tabelas.PacoteDados.SqlOperadorToString(woControl.Operador))
                                ElseIf woControl.Operador = SqlOperador.MaiorOuIgual Then
                                    woSQL.SelecionarCampo(SQL.TipoCampo.csDataHora, woControl.TabelaFiltrar & "." & woControl.NomeCampo, (woTabela.PegarValorControle(woControl.Controle) & " " & csHoraVazia), Tabelas.PacoteDados.SqlOperadorToString(woControl.Operador))
                                Else
                                    woSQL.SelecionarCampo(woControl.TipoCampo, woControl.TabelaFiltrar & "." & woControl.NomeCampo, (woTabela.PegarValorControle(woControl.Controle)), Tabelas.PacoteDados.SqlOperadorToString(woControl.Operador))
                                End If
                            End If
                        ElseIf woControl.TipoCampo = SQL.TipoCampo.csBoolean Then
                            woSQL.SelecionarCampo(woControl.TipoCampo, woControl.TabelaFiltrar & "." & woControl.NomeCampo, CBool(woTabela.PegarValorControle(woControl.Controle)), Tabelas.PacoteDados.SqlOperadorToString(woControl.Operador))
                        ElseIf woControl.TipoCampo = SQL.TipoCampo.csComando Then
                            ''Para o tipo comando o certo seria não incluir o nome da tabela antes, ou seja, nao ficar na estrutura Tabela.NomeCampo
                            ''Com isso foi necessario utilizar o SelecionarStringSQL
                            If woTabela.PegarValorControle(woControl.Controle).ToString.Trim <> "" Then
                                woSQL.SelecionarStringSQL(woControl.NomeCampo & " " & Tabelas.PacoteDados.SqlOperadorToString(woControl.Operador) & " " & woTabela.PegarValorControle(woControl.Controle))
                            End If
                        Else
                            If woTabela.PegarValorControle(woControl.Controle).ToString.Trim <> "" AndAlso woTabela.PegarValorControle(woControl.Controle).ToString.Trim <> "-1" Then
                                Dim wsValor As String = woTabela.PegarValorControle(woControl.Controle)
                                If woControl.Operador = SqlOperador.TerminandoCom Then
                                    wsValor = "%" & wsValor
                                    woSQL.NaoUsarPorcentagemNoLike = True
                                ElseIf woControl.Operador = SqlOperador.ComecandoCom Then
                                    wsValor = wsValor & "%"
                                    woSQL.NaoUsarPorcentagemNoLike = True
                                Else
                                    woSQL.NaoUsarPorcentagemNoLike = False
                                End If

                                woSQL.SelecionarCampo(woControl.TipoCampo, woControl.TabelaFiltrar & "." & woControl.NomeCampo, wsValor, Tabelas.PacoteDados.SqlOperadorToString(woControl.Operador))
                                If woTabela.PegarValorControle(woControl.Controle).ToString <> "" AndAlso Trim(woControl.FiltroSQL) <> "" AndAlso woControl.IncluirFiltroGrid Then
                                    woSQL.SelecionarStringSQL(woControl.FiltroSQL)
                                End If
                            End If
                        End If
                    End If
                End If

                If woControl.VariavelAmbiente.Count > 0 Then
                    woSQL.SelecionarStringSQL(MFFiltroAmbiente(MontaConsulta.csTipoVariavelAbiente.Consulta, woControl.VariavelAmbiente))
                End If

                If woControl.VisivelNaGrid Then
                    wbPainelAux = True
                End If
            Next
            wsWhere = woSQL.Where
            MFAtribuirVisibilidadePainelFiltro(wbPainelAux)
            MFPreencherParametrosRelatorio()
            RaiseEvent DepoisMontarWhere(wsWhere)
        Finally
            woTabela.Dispose()
            woPacoteDados.Dispose()
            woSQL.Dispose()
        End Try
    End Sub
    Private Function MFFiltroAmbiente(poTipo As MontaConsulta.csTipoVariavelAbiente, poVariavelAmbiente As List(Of MontaConsulta.VariavelAmbiente)) As String
        Dim woSQL As New SQL

        woSQL.TabelaPrincipal("Tabela")

        For Each VariavelAmbiente As MontaConsulta.VariavelAmbiente In poVariavelAmbiente
            If VariavelAmbiente.Tipo = poTipo Then
                Select Case VariavelAmbiente.Variavel
                    Case MontaConsulta.csVariavelAmbiente.CodEmpresa
                        woSQL.SelecionarCampo(SQL.TipoCampo.csNumerico, VariavelAmbiente.NomeCampo, woERP.Configuracao.Empresa.Codigo, "=")
                    Case MontaConsulta.csVariavelAmbiente.CodUsuario
                        woSQL.SelecionarCampo(SQL.TipoCampo.csNumerico, VariavelAmbiente.NomeCampo, woERP.Configuracao.Usuario.Codigo, "=")
                End Select
                If VariavelAmbiente.Tipo = Imprime.MontaConsulta.csTipoVariavelAbiente.Controle Then
                    Select Case VariavelAmbiente.Variavel
                        Case MontaConsulta.csVariavelAmbiente.DataAtual
                            woSQL.SelecionarCampo(SQL.TipoCampo.csData, VariavelAmbiente.NomeCampo, woERP.dbADO.DataAtualSGBD, "=")
                        Case MontaConsulta.csVariavelAmbiente.Customizada_CodEmpresa
                            woSQL.SelecionarCampo(SQL.TipoCampo.csNumerico, VariavelAmbiente.NomeCampo, woERP.Configuracao.Empresa.Codigo, "=")
                        Case MontaConsulta.csVariavelAmbiente.Customizada_CodUsuario
                            woSQL.SelecionarCampo(SQL.TipoCampo.csNumerico, VariavelAmbiente.NomeCampo, woERP.Configuracao.Usuario.Codigo, "=")
                        Case MontaConsulta.csVariavelAmbiente.Customizada_EmpresasAutorizadas
                            woSQL.SelecionarCampo(SQL.TipoCampo.csNumerico, VariavelAmbiente.NomeCampo, woERP.Configuracao.Usuario.EmpresasAutorizado, "in")
                    End Select
                End If
            End If
        Next

        Return woSQL.Where
    End Function
    ''' <summary>
    ''' Utilizado para mudança de valor em combos e edits
    ''' </summary>
    ''' <param name="sender">Controle sendo modificado</param>
    Private Sub MFParametroChange(ByVal sender As Object, ByVal e As System.EventArgs)
        RaiseEvent ControlChange(sender)
        RaiseEvent ControlChange2(sender, e)
    End Sub
    ''' <summary>
    ''' Utilizado principalmente para mudança de valor em checkbox
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MFParametroChekedChanged()
        RaiseEvent ControlChange(Me.ActiveControl)
    End Sub
    Private Sub MFAtribuirVisibilidadePainelFiltro(value As Boolean)

        If value AndAlso PainelVisivel Then
            dpConfiguracoes.Show()
            Try
                dpFiltro.Visibility = Docking.DockVisibility.AutoHide
            Catch

            End Try
        Else
            If dpConfiguracoes.Visibility <> DevExpress.XtraBars.Docking.DockVisibility.Hidden Then
                dpConfiguracoes.Close()
                Try
                    dpFiltro.Close()
                Catch ex As Exception
                    ''Somente nos aplicativos de exemplo gera erro ao fazer este close por este motivo tive de colocar este tratamento somente para este ponto
                End Try
            End If
        End If

        gvPrincipal.OptionsView.ShowViewCaption = ExibirTituloGrid
        gvPrincipal.OptionsView.ShowGroupPanel = ExibirPainelAgrupamento
        gvPrincipal.OptionsView.ShowFooter = ExibirRodapeGrid
        btSair.Visibility = IIf(FecharVisivel, DevExpress.XtraBars.BarItemVisibility.Always, DevExpress.XtraBars.BarItemVisibility.Never)
        If ExibirPainelFiltro Then
            gvPrincipal.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways
        Else
            gvPrincipal.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never
        End If

        If gvPrincipal.PreviewFieldName.Trim <> "" Then
            gvPrincipal.OptionsView.ShowPreview = True
        End If

        gvPrincipal.OptionsView.RowAutoHeight = True
    End Sub
    Private waParametrosNome As String() = Nothing
    Private waParametrosValor As String() = Nothing
    Private Sub MFAdicionaParametros()
        If Not waParametrosNome Is Nothing AndAlso Not waParametrosValor Is Nothing Then
            For i As Integer = 0 To waParametrosNome.Length - 1
                If Not woConsulta.Relatorio.Parameters(waParametrosNome(i)) Is Nothing Then
                    woConsulta.Relatorio.Parameters(waParametrosNome(i)).Value = waParametrosValor(i)
                End If
            Next
        End If
    End Sub
    Private Sub MFAntesImprimir(sender As Object, ByRef AbortAction As Boolean)
        RemoveHandler DirectCast(sender, xrNovoRelatorio).PageHeader.AfterPrint, AddressOf MFPageHeaderAfterPrint
        RemoveHandler DirectCast(sender, xrNovoRelatorio).PageHeader.BeforePrint, AddressOf MFPageHeaderBeforePrint
        RemoveHandler DirectCast(sender, xrNovoRelatorio).Detail.AfterPrint, AddressOf MFDetailAfterPrint
        RemoveHandler DirectCast(sender, xrNovoRelatorio).Detail.BeforePrint, AddressOf MFDetailBeforePrint
        RemoveHandler DirectCast(sender, xrNovoRelatorio).topMargem.AfterPrint, AddressOf MFtopMargemAfterPrint
        RemoveHandler DirectCast(sender, xrNovoRelatorio).topMargem.BeforePrint, AddressOf MFtopMargem_BeforePrint
        RemoveHandler DirectCast(sender, xrNovoRelatorio).PageFooter.AfterPrint, AddressOf MFPageFooterAfterPrint
        RemoveHandler DirectCast(sender, xrNovoRelatorio).PageFooter.BeforePrint, AddressOf MFPageFooterBeforePrint
        RemoveHandler DirectCast(sender, xrNovoRelatorio).bottMargem.AfterPrint, AddressOf MFbottMargemAfterPrint
        RemoveHandler DirectCast(sender, xrNovoRelatorio).bottMargem.BeforePrint, AddressOf MFbottMargemBeforePrint

        AddHandler DirectCast(sender, xrNovoRelatorio).PageHeader.AfterPrint, AddressOf MFPageHeaderAfterPrint
        AddHandler DirectCast(sender, xrNovoRelatorio).PageHeader.BeforePrint, AddressOf MFPageHeaderBeforePrint
        AddHandler DirectCast(sender, xrNovoRelatorio).Detail.AfterPrint, AddressOf MFDetailAfterPrint
        AddHandler DirectCast(sender, xrNovoRelatorio).Detail.BeforePrint, AddressOf MFDetailBeforePrint
        AddHandler DirectCast(sender, xrNovoRelatorio).topMargem.AfterPrint, AddressOf MFtopMargemAfterPrint
        AddHandler DirectCast(sender, xrNovoRelatorio).topMargem.BeforePrint, AddressOf MFtopMargem_BeforePrint
        AddHandler DirectCast(sender, xrNovoRelatorio).PageFooter.AfterPrint, AddressOf MFPageFooterAfterPrint
        AddHandler DirectCast(sender, xrNovoRelatorio).PageFooter.BeforePrint, AddressOf MFPageFooterBeforePrint
        AddHandler DirectCast(sender, xrNovoRelatorio).bottMargem.AfterPrint, AddressOf MFbottMargemAfterPrint
        AddHandler DirectCast(sender, xrNovoRelatorio).bottMargem.BeforePrint, AddressOf MFbottMargemBeforePrint


        RaiseEvent AntesImprimir(sender, AbortAction)

    End Sub
    Private Sub MFPreencherParametrosRelatorio()
        Using woTabela As New CEOSoftware.ERP.Tabelas.Tabelas
            Dim waParametros As New StringBuilder
            waParametrosNome = New String() {}
            waParametrosValor = New String() {}

            For Each parametro As ParametroTipo In Me.Parametros
                If Not parametro.NaoCompoeFiltro OrElse (parametro.NaoCompoeFiltro AndAlso parametro.VisivelNoFiltro) Then
                    If parametro.NomeCampo <> "" Then
                        If Not MFEmpty(woTabela.PegarValorControle(parametro.Controle)) AndAlso woTabela.PegarValorControle(parametro.Controle) <> "01/01/1900" AndAlso woTabela.PegarValorControle(parametro.Controle) <> "1/1/1900" Then
                            waParametros.AppendLine(String.Format("{0}: {1}", parametro.Titulo, woTabela.PegarValorControle(parametro.Controle)))
                        End If
                        Util.AddItemArray(waParametrosNome, parametro.NomeCampo)
                        Util.AddItemArray(waParametrosValor, woTabela.PegarValorControle(parametro.Controle))
                    End If
                End If
            Next

            If Not MFEmpty(waParametros.ToString) Then
                Util.AddItemArray(waParametrosNome, "ParametroConsultas")
                Util.AddItemArray(waParametrosValor, waParametros.ToString)
            End If

            RaiseEvent ParametrosAdicionais(gvRelatorios.FocusedValue, waParametrosNome, waParametrosValor)

            If waParametrosNome.Length = 0 Then
                waParametrosNome = Nothing
                waParametrosValor = Nothing
            End If
        End Using
    End Sub
    ''' <summary>
    ''' Valida se os controles possuem a propriedade "Obrigatorio"
    ''' Se sim, valida se o controle foi preenchido e exibe mensagem de erro.
    ''' </summary>
    ''' <remarks></remarks>
    Private Sub MFValidarControleObrigatorio()
        For Each woControl As ParametroTipo In woParametros
            If woControl.Controle IsNot Nothing Then
                If Not woControl.Controle.GetType().GetProperty("Obrigatorio") Is Nothing Then
                    If woControl.Controle.GetType().GetProperty("Obrigatorio").GetValue(woControl.Controle, Nothing) Then
                        If woControl.Controle.GetType().GetProperty("Text").GetValue(woControl.Controle, Nothing).ToString.Trim = "" Then
                            woControl.Controle.Focus()
                            Throw New CEOSoftware.ERP.Excecao.CEOException("O campo """ & woControl.Titulo & """ é obrigatório.", Excecao.ErroTipo.etValidacaoTela)
                        End If

                    End If
                End If
            End If
        Next
    End Sub
    Private Sub MFAtriburDataSourceGridLayout()
        xgLayouts.DataSource = Nothing
        xgLayouts.DataSource = woConsulta.ConsultaLayout.Tables
    End Sub
    Private Sub MFAtriburDataSourceGridFiltro()
        xgFiltro.DataSource = Nothing
        xgFiltro.DataSource = woConsulta.ConsultaFiltro.Tables
    End Sub
    Private Sub MFAtribuirDataSourceGridRelatorio()
        xgRelatorios.DataSource = Nothing
        xgRelatorios.DataSource = woConsulta.ConsultaRelatorio.Tables
    End Sub
    Private Sub MFLimparLayoutGrid(ByVal pGrid As DevExpress.XtraGrid.Views.Grid.GridView)
        pGrid.ClearColumnErrors()
        pGrid.ClearColumnsFilter()
        pGrid.ClearGrouping()
        pGrid.ClearSelection()
        pGrid.ClearSorting()
    End Sub
#End Region
#End Region

#Region "Eventos"
    Public Event ControlChange(ByVal sender As Object)
    Public Event ControlChange2(ByVal sender As Object, ByVal e As System.EventArgs)
    Public Event ItemAdd(ByVal LineIndex As Integer)
    Public Event ConsultaColumnChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Public Event ConsultaColumnFilterChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Public Event ConsultaColumnWidthChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.ColumnEventArgs)
    Public Event ConsultaCustomDrawCell(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs)
    Public Event ConsultaCustomSummaryExists(ByVal sender As System.Object, ByVal e As DevExpress.Data.CustomSummaryExistEventArgs)
    Public Event ConsultaCustomFilterDisplayText(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs)
    Public Event ConsultaDoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Public Event ConsultaRowClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs)
    Public Event ConsultaSelectionChanged(ByVal sender As System.Object, ByVal e As DevExpress.Data.SelectionChangedEventArgs)
    Public Event ConsultaCustomColumnDisplayText(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs)
    Public Event ConsultaFocusedRowChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs)
    Public Event ConsultaRowStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs)
    Public Event AntesMontarWhere(ByRef pParametros As ParametroTipo())
    Public Event DepoisMontarWhere(ByRef pWhere As String)
    Public Event AntesAbrirConsulta(ByRef sender As Object, ByVal NomeConsulta As String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
    Public Event AntesAbrirRelatorio(ByRef sender As Object, ByVal NomeRelatorio As String, ByRef DataSource As Object)
    Public Event DepoisAbrirRelatorio(ByRef sender As Object, ByVal NomeRelatorio As String, ByRef DataSource As Object)
    Public Event ProcessamentoSQL(ByRef ComandoSQL As String)
    Public Event DepoisAbrirConsulta(ByVal sender As Object, ByRef DataTable As DataTable, ByVal NomeConsulta As String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)

    Public Event LayoutChange(ByVal sender As Object, ByVal e As System.EventArgs)
    Public Event GridLayoutChange(ByVal psNomeLayout As String)
    Public Event GridFiltroChange(ByVal psNomeFiltro As Object)
    Public Event GridLostFocus(ByVal sender As Object, ByVal e As System.EventArgs)

    Public Event PageHeaderAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Public Event PageHeaderBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
    Public Event DetailAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Public Event DetailBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
    Public Event topMargemAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Public Event topMargem_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
    Public Event PageFooterAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Public Event PageFooterBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
    Public Event bottMargemAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
    Public Event bottMargemBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)

    Public Event ParametrosAdicionais(ByVal pNomeRelatorio As String, ByRef pParametrosNome As String(), ByRef pParametrosValor As String())

    Public Event AntesImprimir(sender As Object, ByRef AbortAction As Boolean)

#Region "Manipuladores para a grid de consulta 'Eventos externos'"
    Private Sub gvPrincipal_ColumnChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gvPrincipal.ColumnChanged
        RaiseEvent ConsultaColumnChanged(sender, e)
    End Sub
    Private Sub gvPrincipal_ColumnFilterChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gvPrincipal.ColumnFilterChanged
        RaiseEvent ConsultaColumnFilterChanged(sender, e)
    End Sub
    Private Sub gvPrincipal_ColumnWidthChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.ColumnEventArgs) Handles gvPrincipal.ColumnWidthChanged
        RaiseEvent ConsultaColumnWidthChanged(sender, e)
    End Sub
    Private Sub gvPrincipal_CustomDrawCell(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs) Handles gvPrincipal.CustomDrawCell
        RaiseEvent ConsultaCustomDrawCell(sender, e)
    End Sub
    Private Sub gvPrincipal_CustomSummaryExists(ByVal sender As System.Object, ByVal e As DevExpress.Data.CustomSummaryExistEventArgs) Handles gvPrincipal.CustomSummaryExists
        RaiseEvent ConsultaCustomSummaryExists(sender, e)
    End Sub
    Private Sub gvPrincipal_CustomFilterDisplayText(ByVal sender As System.Object, ByVal e As DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs) Handles gvPrincipal.CustomFilterDisplayText
        RaiseEvent ConsultaCustomFilterDisplayText(sender, e)
    End Sub
    Private Sub gvPrincipal_DoubleClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gvPrincipal.DoubleClick
        RaiseEvent ConsultaDoubleClick(sender, e)
    End Sub
    Private Sub gvPrincipal_RowClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs) Handles gvPrincipal.RowClick
        RaiseEvent ConsultaRowClick(sender, e)
    End Sub
    Private Sub gvPrincipal_SelectionChanged(ByVal sender As System.Object, ByVal e As DevExpress.Data.SelectionChangedEventArgs) Handles gvPrincipal.SelectionChanged
        RaiseEvent ConsultaSelectionChanged(sender, e)
    End Sub
    Private Sub gvPrincipal_CustomColumnDisplayText(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs) Handles gvPrincipal.CustomColumnDisplayText
        ''validando se é data vazia
        If e.Value IsNot Nothing AndAlso IsDate(e.Value) Then
            If CDate(e.Value) = CDate(csDataVazia & " " & csHoraVazia) Then
                e.DisplayText = ""
            End If
        End If
        RaiseEvent ConsultaCustomColumnDisplayText(sender, e)
    End Sub
    Private Sub gvPrincipal_FocusedRowChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvPrincipal.FocusedRowChanged
        RaiseEvent ConsultaFocusedRowChanged(sender, e)
    End Sub
    Private Sub gvPrincipal_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvPrincipal.LostFocus
        RaiseEvent GridLostFocus(sender, e)
    End Sub
    Private Sub gvPrincipal_Layout(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvPrincipal.Layout
        RaiseEvent LayoutChange(sender, e)
    End Sub
    Private Sub gvPrincipal_RowStyle(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs) Handles gvPrincipal.RowStyle
        RaiseEvent ConsultaRowStyle(sender, e)
    End Sub
#End Region

#Region "Manipuladore para o relatório 'Eventos externos'"
    Private Sub MFPageHeaderAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
        RaiseEvent PageHeaderAfterPrint(sender, e)
    End Sub
    Private Sub MFPageHeaderBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
        Dim woPageHeader As DevExpress.XtraReports.UI.PageHeaderBand = sender

        RaiseEvent PageHeaderBeforePrint(sender, e)

        For Each Band As DevExpress.XtraReports.UI.Band In woPageHeader.RootReport.Bands
            If TypeName(Band) = "GroupHeaderBand" Then
                If GroupHeadPageBreak Then
                    CType(Band, DevExpress.XtraReports.UI.GroupHeaderBand).PageBreak = DevExpress.XtraReports.UI.PageBreak.BeforeBand
                Else
                    CType(Band, DevExpress.XtraReports.UI.GroupHeaderBand).PageBreak = DevExpress.XtraReports.UI.PageBreak.None
                End If
            End If
        Next
    End Sub
    Private Sub MFDetailAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
        RaiseEvent DetailAfterPrint(sender, e)
    End Sub
    Private Sub MFDetailBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
        RaiseEvent DetailBeforePrint(sender, e)
    End Sub
    Private Sub MFtopMargemAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
        RaiseEvent topMargemAfterPrint(sender, e)
    End Sub
    Private Sub MFtopMargem_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
        RaiseEvent topMargem_BeforePrint(sender, e)
    End Sub
    Private Sub MFPageFooterAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
        RaiseEvent PageFooterAfterPrint(sender, e)
    End Sub
    Private Sub MFPageFooterBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
        RaiseEvent PageFooterBeforePrint(sender, e)
    End Sub
    Private Sub MFbottMargemAfterPrint(ByVal sender As System.Object, ByVal e As System.EventArgs)
        RaiseEvent bottMargemAfterPrint(sender, e)
    End Sub
    Private Sub MFbottMargemBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
        RaiseEvent bottMargemBeforePrint(sender, e)
    End Sub
#End Region

#End Region

    Private Sub btExecutarFiltro_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btExecutarFiltro.Click
        Try
            If gvLayouts.IsValidRowHandle(gvLayouts.FocusedRowHandle) AndAlso gvFiltro.IsValidRowHandle(gvFiltro.FocusedRowHandle) Then
                UsuarioConfiguracaoVariavel.GravarConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_NOME_ULTIMO_FILTRO & "_" & NomeConsulta, gvFiltro.GetRow(gvFiltro.FocusedRowHandle)("NomeFiltro"), "Verifica qual foi o ultimo filtro usado pelo usuário.")
            End If

            Me.ExecutarFiltro()
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

#Region "Botões Padrão"
    Private Sub btNovo_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btNovo.ItemClick
        If Not woERP Is Nothing Then
            MFProcessando(True)
            Dim woFormInclusao As New fSalvarConsulta
            Try

                If woFormInclusao.ShowDialog(Me) = DialogResult.OK Then

                    woConsulta.AbrirConsulta(woFormInclusao.NomeConsulta)

                    woConsulta.InserirNovoRegistro()

                    ''Adicionando Consulta
                    Dim rowConsulta As DataRow = woConsulta.ConsultaSQL.Tables.NewRow
                    rowConsulta("idConsulta") = woConsulta.ConsultaSQL.CampoPorNome("idConsulta")
                    rowConsulta("NomeConsulta") = woFormInclusao.NomeConsulta
                    rowConsulta("CodUsuario") = woERP.Configuracao.Usuario.Codigo
                    rowConsulta("TipoConsulta") = woFormInclusao.TipoConsulta
                    rowConsulta("GrupoUsuarioAutorizado") = ""
                    rowConsulta("InstrucaoSQL") = woFormInclusao.InstrucaoSQL
                    rowConsulta("Parametros") = woFormInclusao.Parametros
                    rowConsulta("CodGrupoConsulta") = woFormInclusao.CodGrupoConsulta
                    woConsulta.ConsultaSQL.Rows.Add(rowConsulta)

                    ''Adicionando Layout Padrão
                    Dim rowLayout As DataRow = woConsulta.ConsultaLayout.Tables.NewRow
                    rowLayout("idConsulta") = -1
                    rowLayout("NomeConsulta") = woFormInclusao.NomeConsulta
                    rowLayout("NomeLayout") = woFormInclusao.NomeConsulta
                    rowLayout("LayoutXML") = woConsulta.ObterLayoutGrid(gvPrincipal, woFormInclusao.NomeConsulta)
                    rowLayout("CodUsuario") = woERP.Configuracao.Usuario.Codigo
                    rowLayout("TipoConsulta") = woFormInclusao.TipoConsulta
                    rowLayout("GrupoUsuarioAutorizado") = ""
                    woConsulta.ConsultaLayout.Tables.Rows.Add(rowLayout)

                    ''Adicionando Filtro Padrão
                    Dim rowFiltro As DataRow = woConsulta.ConsultaFiltro.Tables.NewRow
                    rowFiltro("idConsulta") = -1
                    rowFiltro("NomeConsulta") = woFormInclusao.NomeConsulta
                    rowFiltro("NomeFiltro") = woFormInclusao.NomeConsulta
                    rowFiltro("FiltroConfiguracao") = woConsulta.ObterFiltro(pnlFiltros, woFormInclusao.NomeConsulta)
                    rowFiltro("CodUsuario") = woERP.Configuracao.Usuario.Codigo
                    rowFiltro("TipoConsulta") = woFormInclusao.TipoConsulta
                    woConsulta.ConsultaFiltro.Tables.Rows.Add(rowFiltro)

                    MFDefinirPermissoes(woFormInclusao)

                    woConsulta.SalvarAsTabelas(New String() {woConsulta.TabelaPrincipal, woConsulta.ConsultaLayout.NomeTabela, woConsulta.ConsultaFiltro.NomeTabela})

                    woConsulta.AbrirConsulta(woFormInclusao.NomeConsulta)

                    ResetControls()
                    If woFormInclusao.Parametros.Trim <> "" Then
                        Me.Parametros = woFormInclusao.ListaDeParametros
                    End If

                    MFExecutarAberturaLayout()
                    wbAlterouCampoFiltro = False
                End If
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            Finally
                woFormInclusao.Dispose()
                MFProcessando(False)
            End Try
        End If
    End Sub
    Private Sub btAlterar_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btAlterar.ItemClick
        If Not woERP Is Nothing Then
            Try
                Dim wsParametrosAux As String = ""
                Dim wsInstrucaoSQL As String = ""

                wbIniciando = True

                MFProcessando(True)
                Dim woFormInclusao As New fSalvarConsulta

                woFormInclusao.Alteracao = True

                If woFormInclusao.ShowDialog(Me) = DialogResult.OK Then
                    woConsulta.AbrirConsulta(woFormInclusao.NomeConsulta)

                    If woConsulta.ConsultaSQL.CampoPorNome("CodUsuario") <> woERP.Configuracao.Usuario.Codigo.ToString AndAlso woConsulta.ConsultaSQL.CampoPorNome("TipoConsulta") <> CEOSoftware.ERP.Imprime.Base.TipoLayout.tlPublico Then
                        If woConsulta.InstrucaoSQL <> woFormInclusao.InstrucaoSQL OrElse woConsulta.ConsultaSQL.CampoPorNome("TipoConsulta") <> woFormInclusao.TipoConsulta OrElse woConsulta.ConsultaSQL.CampoPorNome("Parametros") <> woFormInclusao.Parametros Then
                            Throw New CEOSoftware.ERP.Excecao.CEOException("A consulta selecionada foi criada por outro usuário e não poderá ser alterada.", Excecao.ErroTipo.etValidacaoRegraNegocio)
                        End If
                    End If

                    wsParametrosAux = woConsulta.ConsultaSQL.CampoPorNome("Parametros")
                    wsInstrucaoSQL = woConsulta.ConsultaSQL.CampoPorNome("InstrucaoSQL")

                    woConsulta.ConsultaSQL.Editar()
                    woConsulta.ConsultaSQL.CampoPorNome("InstrucaoSQL") = woFormInclusao.InstrucaoSQL
                    woConsulta.ConsultaSQL.CampoPorNome("TipoConsulta") = woFormInclusao.TipoConsulta
                    woConsulta.ConsultaSQL.CampoPorNome("Parametros") = woFormInclusao.Parametros
                    woConsulta.ConsultaSQL.CampoPorNome("CodGrupoConsulta") = woFormInclusao.CodGrupoConsulta

                    MFDefinirPermissoes(woFormInclusao)

                    ''Necessario reabrir o layout antes de salvar para pegar o novo layout padrão
                    If woFormInclusao.Parametros.Trim <> "" Then
                        Me.Parametros = woFormInclusao.ListaDeParametros
                    End If

                    woConsulta.SalvarAsTabelas(New String() {woConsulta.TabelaPrincipal, woConsulta.ConsultaLayout.NomeTabela, woConsulta.ConsultaFiltro.NomeTabela})

                    MFGerarOcorrencias(wsParametrosAux, wsInstrucaoSQL)

                    MFExecutarAberturaLayout()

                    wbAlterouCampoFiltro = False
                End If
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            Finally
                wbIniciando = False
                MFProcessando(False)
            End Try
        End If
    End Sub
    Private Sub MFGerarOcorrencias(ByVal psParametrosOld As String, psInstrucaoSQLOld As String)
        If psParametrosOld <> woConsulta.ConsultaSQL.CampoPorNome("Parametros") Then
            Ocorrencias.NovaOcorrencia(woERP, Ocorrencias.toUpdate, "", "ConsultaSQL", NomeConsulta, "Alterado valor do campo Parametros.")
        End If

        If psInstrucaoSQLOld <> woConsulta.ConsultaSQL.CampoPorNome("InstrucaoSQL") Then
            Ocorrencias.NovaOcorrencia(woERP, Ocorrencias.toUpdate, "", "ConsultaSQL", NomeConsulta, "Alterado valor do campo InstrucaoSQL.")
        End If
    End Sub
    Private Sub MFDefinirPermissoes(ByVal poFormInclusao As fSalvarConsulta)
        If poFormInclusao.FuncoesLiberadas.Trim <> "" Then
            Dim wdtFuncoes As DataTable = woERP.dbADO.DataTable("Select CodFuncao, NomeFuncao From FuncaoPessoal")
            Dim woRowsFuncoesLiberadas As DataRow() = wdtFuncoes.Select("NomeFuncao In (" & poFormInclusao.FuncoesLiberadas & ")")
            Dim woRowsFuncoesBloqueadas As DataRow() = wdtFuncoes.Select("NomeFuncao Not In (" & poFormInclusao.FuncoesLiberadas & ")")
            Dim wiTotalLiberadas As Integer = woRowsFuncoesLiberadas.Length - 1
            Dim wiTotalBloqueadas As Integer = woRowsFuncoesBloqueadas.Length - 1
            Dim waNomeRotina As String() = New String() {"grp" & poFormInclusao.CodGrupoConsulta, "cns" & poFormInclusao.NomeConsulta}
            Dim waDescricaoRotina As String() = New String() {poFormInclusao.NomeGrupoConsulta, poFormInclusao.NomeConsulta}

            MFGravarPermissoes(wiTotalLiberadas, True, waNomeRotina, waDescricaoRotina, woRowsFuncoesLiberadas)
            MFGravarPermissoes(wiTotalBloqueadas, False, waNomeRotina, waDescricaoRotina, woRowsFuncoesBloqueadas)
        End If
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

            If wbNovoRegistro AndAlso wbLiberadoSNAux Then
                wsMsgOcorrencia &= "Incluída permissão de acesso à consulta para a função '" & paFuncoes(i)("NomeFuncao") & "'. "
            ElseIf Not wbNovoRegistro AndAlso wbLiberadoSNAux <> pbLiberadoSN Then
                wsMsgOcorrencia &= IIf(pbLiberadoSN, "Incluída", "Removida") & " permissão de acesso à consulta para a função '" & paFuncoes(i)("NomeFuncao") & "'. "
            End If
        Next

        If wsMsgOcorrencia.Trim <> "" Then
            Ocorrencias.NovaOcorrencia(woERP, Ocorrencias.toUpdate, "", "ConsultaSQL", NomeConsulta, wsMsgOcorrencia)
        End If
    End Sub
    Private Sub btExportar_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btExportar.ItemClick
        Try
            MFProcessando(True)
            If woConsulta.ConsultaSQL.Rows.Count > 0 Then
                Dim woForm As fExportarConsulta = New fExportarConsulta
                woForm.Consulta = woConsulta
                woForm.ShowDialog(Me)
            Else
                Throw New CEOSoftware.ERP.Excecao.CEOException("Selecione um registro para exportar.", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try

    End Sub
    Private Sub btImporta_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btImportar.ItemClick
        Try
            wbIniciando = True

            MFProcessando(True)
            Dim woForm As fImportaConsultas = New fImportaConsultas

            If woForm.ShowDialog(Me) = DialogResult.OK Then
                woConsulta = woForm.Consulta
                woConsulta.SalvarAsTabelas(New String() {woConsulta.TabelaPrincipal, woConsulta.ConsultaLayout.NomeTabela, woConsulta.ConsultaRelatorio.NomeTabela, woConsulta.ConsultaFiltro.NomeTabela})
                woConsulta.AbrirConsulta(woForm.NomeConsulta)

                If woForm.ListaDeParametros.Count > 0 Then
                    ResetControls()
                    Me.Parametros = woForm.ListaDeParametros.ToArray
                End If

                MFExecutarAberturaLayout()
                MFLerLayout(woConsulta.NomeConsulta)
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            wbIniciando = False
            MFProcessando(False)
        End Try
    End Sub
    Private Sub btEmail_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btEmail.ItemClick

        'MFEmail()

    End Sub
    Private Sub btGravar_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btGravar.ItemClick
        Dim wiHandleLayout As Integer = gvLayouts.FocusedRowHandle
        Dim wiHancleFiltro As Integer = gvFiltro.FocusedRowHandle
        Try
            If Not woERP Is Nothing Then
                Try
                    If gvLayouts.FocusedValue Is Nothing Then
                        MFMsgAlerta("Não foi carregada nenhuma consulta.")
                        Exit Sub
                    End If

                    MFProcessando(True)
                    CEOSoftware.ERP.Forms.fMensagens.Clear()
                    'Salvando um layout caso ele tenha sido modificado
                    If gvLayouts.FocusedRowHandle > -1 OrElse gvLayouts.RowCount = 0 Then
                        Dim woRows As DataRow() = woConsulta.ConsultaLayout.Tables.Select("NomeLayout = '" & gvLayouts.FocusedValue & "'")
                        Dim woRowLayout As DataRow

                        If woRows.Length = 0 Then
                            bbiNovoLayout_ItemClick(Nothing, Nothing)
                        End If

                        If woRows.Length > 0 Then
                            woRowLayout = woRows(0)
                            Dim wsLayoutXML As String = woConsulta.ObterLayoutGrid(gvPrincipal, gvLayouts.FocusedValue)

                            If Me.Tipo <> CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta AndAlso CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico Then
                                If woRowLayout("CodUsuario") <> woERP.Configuracao.Usuario.Codigo.ToString Then
                                    If woRowLayout("LayoutXML") <> wsLayoutXML Then
                                        CEOSoftware.ERP.Forms.fMensagens.AddMensagem(Forms.msgTipo.msgErro, "O layout '" & gvLayouts.FocusedValue & "' foi criado por outro usuário e não pode ser modificado.")
                                    ElseIf woRowLayout("TipoConsulta") = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlParticular Then
                                        CEOSoftware.ERP.Forms.fMensagens.AddMensagem(Forms.msgTipo.msgErro, "O layout '" & gvLayouts.FocusedValue & "' foi criado por outro usuário e não pode ser modificado.")
                                    End If
                                End If
                            End If

                            If CEOSoftware.ERP.Forms.fMensagens.MsgCountErro = 0 Then
                                woConsulta.ConsultaLayout.Editar()
                                woRowLayout("LayoutXML") = wsLayoutXML
                                CEOSoftware.ERP.Forms.fMensagens.AddMensagem(Forms.msgTipo.msgInformacao, "Layout modificado gravado com sucesso.")
                            End If
                        End If
                    End If

                    If gvFiltro.FocusedRowHandle > -1 OrElse gvFiltro.RowCount = 0 Then
                        Dim woRows As DataRow() = woConsulta.ConsultaFiltro.Tables.Select("NomeFiltro = '" & gvFiltro.FocusedValue & "'")
                        Dim woRowFiltro As DataRow

                        If woRows.Length = 0 Then
                            MFNovoFiltro()
                        End If

                        If woRows.Length > 0 Then
                            woRowFiltro = woRows(0)
                            Dim wsFiltroConfiguracao As String = woConsulta.ObterFiltro(pnlFiltros, gvFiltro.FocusedValue)
                            Dim wbErro As Boolean = False

                            If Me.Tipo <> CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta AndAlso CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico Then
                                If woRowFiltro("CodUsuario") <> woERP.Configuracao.Usuario.Codigo.ToString Then
                                    If woRowFiltro("FiltroConfiguracao") <> wsFiltroConfiguracao Then
                                        CEOSoftware.ERP.Forms.fMensagens.AddMensagem(Forms.msgTipo.msgErro, "O filtro '" & gvFiltro.FocusedValue & "' foi definido por outro usuário e não pode ser modificado.")
                                        wbErro = True
                                    ElseIf woRowFiltro("TipoConsulta") = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlParticular Then
                                        CEOSoftware.ERP.Forms.fMensagens.AddMensagem(Forms.msgTipo.msgErro, "O filtro '" & gvFiltro.FocusedValue & "' foi definido por outro usuário e não pode ser modificado.")
                                        wbErro = True
                                    End If
                                End If
                            End If

                            If Not wbErro Then
                                woConsulta.ConsultaFiltro.Editar()
                                woRowFiltro("FiltroConfiguracao") = wsFiltroConfiguracao
                                CEOSoftware.ERP.Forms.fMensagens.AddMensagem(Forms.msgTipo.msgInformacao, "Filtro modificado gravado com sucesso.")
                            End If
                        End If
                    End If

                    If wbAlterouCampoFiltro Then
                        If woConsulta.SalvarPosicaoControle(woParametros) Then
                            CEOSoftware.ERP.Forms.fMensagens.AddMensagem(Forms.msgTipo.msgInformacao, "Disposição e tamanho dos campos filtro gravado com sucesso.")
                        End If
                    End If

                    woConsulta.SalvarAsTabelas(New String() {woConsulta.TabelaPrincipal, woConsulta.ConsultaLayout.NomeTabela, woConsulta.ConsultaFiltro.NomeTabela, woConsulta.ConsultaRelatorio.NomeTabela, woConsulta.ConsultaRelatorioEmail.NomeTabela, woConsulta.ConsultaRelatorioEmailLog.NomeTabela})
                    woConsulta.AbrirConsulta(woConsulta.NomeConsulta)
                    CEOSoftware.ERP.Forms.fMensagens.NuncaMostrarConfirmar = True

                    If CEOSoftware.ERP.Forms.fMensagens.MsgCount > 0 Then
                        CEOSoftware.ERP.Forms.fMensagens.ShowForm()
                    End If

                    MFMontarListaControles()
                Catch ex As Exception
                    CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
                Finally
                    MFProcessando(False)
                End Try
            End If
        Finally
            gvLayouts.FocusedRowHandle = wiHandleLayout
            gvFiltro.FocusedRowHandle = wiHancleFiltro

            Dim woRowHandleLayout As DataRow = gvLayouts.GetDataRow(gvLayouts.FocusedRowHandle)
            Dim woRowHandleFiltro As DataRow = gvFiltro.GetDataRow(gvFiltro.FocusedRowHandle)

            If Not woRowHandleLayout Is Nothing Then
                MFLerLayout(woRowHandleLayout("NomeLayout"))
            End If

            If Not woRowHandleFiltro Is Nothing Then
                MFLerFiltro(woRowHandleFiltro("NomeFiltro"))
            End If
        End Try
    End Sub
    Private Sub btExcluir_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btExcluir.ItemClick
        If Not woERP Is Nothing Then
            Try
                MFProcessando(True)
                If woConsulta.ConsultaSQL.Rows.Count > 0 Then
                    If woConsulta.ConsultaSQL.CampoPorNome("CodUsuario") <> woERP.Configuracao.Usuario.Codigo Then
                        Throw New CEOSoftware.ERP.Excecao.CEOException("A consulta selecionada foi criada por outro usuário e não poderá ser excluída.", Excecao.ErroTipo.etValidacaoRegraNegocio)
                    End If

                    woConsulta.ExcluirRegistro()

                    MFLimparLayoutGrid(gvPrincipal)
                    gvPrincipal.Columns.Clear()
                    xgPrincipal.DataSource = Nothing
                    xgLayouts.DataSource = Nothing
                    xgRelatorios.DataSource = Nothing

                    ResetControls()

                    ''Mantenho o pacote de dados aberto porem zerado
                    woConsulta.AbrirConsulta("##")
                Else
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Selecione um registro para excluir.", Excecao.ErroTipo.etValidacaoRegraNegocio)
                End If
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            Finally
                MFProcessando(False)
            End Try
        End If
    End Sub
    Private Sub btSair_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btSair.ItemClick
        Me.ParentForm.Close()
    End Sub
#End Region

#Region "Layouts e Filtro"
    ''' <summary>
    ''' Cria um novo layout com base no layout informado
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub bbiNovoLayout_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNovoLayout.ItemClick
        If Not woERP Is Nothing Then
            Try
                MFProcessando(True)

                woConsulta.EditarRegistroSelecionado()
                woConsulta.ConsultaLayout.Editar()

                Dim woRowFocada As DataRow = gvLayouts.GetFocusedDataRow
                Dim row As DataRow = woConsulta.ConsultaLayout.Tables.NewRow
                row("idConsulta") = "-1" 'Auto incremente gerenciado automaticamente pela classe
                row("NomeConsulta") = woRowFocada("NomeConsulta")
                row("NomeLayout") = $"{woERP.Configuracao.Usuario.Nome}_{MFNomeArquivo(System.IO.Path.GetTempFileName).Replace(".tmp", "")}"
                If woConsulta.ConsultaLayout.Rows.Count <= 0 Then
                    row("LayoutXML") = woConsulta.ObterLayoutGrid(gvPrincipal, woConsulta.NomeConsulta)
                Else
                    row("LayoutXML") = woRowFocada("LayoutXML")
                End If
                row("CodUsuario") = woERP.Configuracao.Usuario.Codigo
                row("TipoConsulta") = TipoLayout.tlParticular
                row("GrupoUsuarioAutorizado") = ""
                woConsulta.ConsultaLayout.Tables.Rows.Add(row)

                MFRenomear(row("NomeLayout"), "NOMELAYOUT", woConsulta.ConsultaLayout, True)
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            Finally
                MFProcessando(False)
            End Try
        End If
    End Sub
    ''' <summary>
    ''' Cria um novo filtro com base no filtro selecionado
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub bbiNovoFiltro_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNovoFiltro.ItemClick
        If Not woERP Is Nothing Then
            Try
                MFProcessando(True)

                woConsulta.EditarRegistroSelecionado()
                woConsulta.ConsultaFiltro.Editar()

                Dim woRowFocada As DataRow = gvFiltro.GetFocusedDataRow
                Dim row As DataRow = woConsulta.ConsultaFiltro.Tables.NewRow
                row("idConsulta") = "-1" 'Auto incremente gerenciado automaticamente pela classe
                row("NomeConsulta") = woConsulta.NomeConsulta

                row("NomeFiltro") = $"{woERP.Configuracao.Usuario.Nome}_{MFNomeArquivo(System.IO.Path.GetTempFileName).Replace(".tmp", "")}"

                If woConsulta.ConsultaFiltro.Rows.Count <= 0 Then
                    row("FiltroConfiguracao") = woConsulta.ObterFiltro(pnlFiltros, woConsulta.NomeConsulta)
                Else
                    row("FiltroConfiguracao") = woConsulta.ConsultaFiltro.Rows(0)("FiltroConfiguracao")
                End If

                row("CodUsuario") = woERP.Configuracao.Usuario.Codigo
                row("TipoConsulta") = TipoLayout.tlParticular

                woConsulta.ConsultaFiltro.Tables.Rows.Add(row)

                MFRenomear(row("NomeFiltro"), "NOMEFILTRO", woConsulta.ConsultaFiltro, True)
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            Finally
                MFProcessando(False)
            End Try
        End If
    End Sub
    Private Sub bbiExcluirLayout_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExcluirLayout.ItemClick
        Try
            MFProcessando(True)
            If gvLayouts.FocusedRowHandle > -1 Then
                Dim Row As DataRow = gvLayouts.GetDataRow(gvLayouts.FocusedRowHandle)

                If Row("NomeLayout") = woConsulta.NomeConsulta Then
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Não é possivel excluir o layout padrão da consulta.", Excecao.ErroTipo.etValidacaoRegraNegocio)
                End If

                Dim rowRemover As DataRow = Nothing
                For Each rowLayout In woConsulta.ConsultaLayout.Rows
                    If rowLayout("NomeLayout") = Row("NomeLayout") Then
                        rowRemover = rowLayout
                    End If
                Next

                If Not rowRemover Is Nothing Then
                    woConsulta.ConsultaLayout.DeleteRow(rowRemover)
                    MFAtriburDataSourceGridLayout()
                End If
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub bbiExcluirFiltro_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExcluirFiltro.ItemClick
        Try
            MFProcessando(True)
            If gvFiltro.FocusedRowHandle > -1 Then
                Dim Row As DataRow = gvFiltro.GetDataRow(gvFiltro.FocusedRowHandle)

                If Row("NomeFiltro") = woConsulta.NomeConsulta Then
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Não é possivel excluir o filtro padrão da consulta.", Excecao.ErroTipo.etValidacaoRegraNegocio)
                End If

                Dim rowRemover As DataRow = Nothing
                For Each rowFiltro In woConsulta.ConsultaFiltro.Rows
                    If rowFiltro("NomeFiltro") = Row("NomeFiltro") Then
                        rowRemover = rowFiltro
                    End If
                Next

                If Not rowRemover Is Nothing Then
                    woConsulta.ConsultaFiltro.DeleteRow(rowRemover)
                    MFAtriburDataSourceGridFiltro()
                End If
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub bbiRenomearLayout_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRenomearLayout.ItemClick
        Try
            If gvLayouts.GetRow(gvLayouts.FocusedRowHandle)("CodUsuario") = woERP.Configuracao.Usuario.Codigo Then
                MFRenomear(gvLayouts.GetRow(gvLayouts.FocusedRowHandle)("NOMELAYOUT").ToString, "NOMELAYOUT", woConsulta.ConsultaLayout, False)
            Else
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Este Layout foi definido por outro usuário e não pode ser modificado.", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
        Catch ex As Exception
            Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    ''' <summary>
    ''' Renomea um layout/filtro
    ''' </summary>
    ''' <param name="pValorAtualCampo">Valor atual do campo a ser modificado</param>
    ''' <param name="pNomeCampoAlterar">Nome do campo a ser modificado</param>
    ''' <param name="pPacoteDados">Pacote de dados que possui o campo a ser modificado</param>
    ''' <param name="pNovo">Se "True", indica que o usuário está criando um novo layout/filtro. Se "False" indica que o usuário está renomeando em layout/filtro</param>
    ''' <remarks></remarks>
    Private Sub MFRenomear(ByVal pValorAtualCampo As String, ByVal pNomeCampoAlterar As String, ByRef pPacoteDados As PacoteDados, ByVal pNovo As Boolean)
        MFAbreFormularioRenomear(pValorAtualCampo, pNomeCampoAlterar, pPacoteDados, pNovo)

        Try
            MFProcessando(True)
            If pPacoteDados.Tables.Select(pNomeCampoAlterar & " = '" & pValorAtualCampo & "'").Length > 1 Then
                pPacoteDados.DeleteRow(pPacoteDados.Tables.Rows(pPacoteDados.Tables.Rows.Count - 1)) ''A última linha inserida é a linha cujo nome do layout/filtro foi duplicado no evento de clique do botão de novo layout/filtro. Caso existam dois layouts/filtros iguais, então o usuário fechou a tela de nomeação do novo layout/filtro, cancelando a operação
            End If

            If pPacoteDados.NomeTabela = "CONSULTALAYOUT" Then
                xgLayouts.DataSource = pPacoteDados.Tables
            Else ''CONSULTAFILTRO
                xgFiltro.DataSource = pPacoteDados.Tables
            End If
        Catch ex As Exception
            Throw ex
        Finally
            MFProcessando(False)
        End Try
    End Sub
    ''' <summary>
    ''' Abre o formulário para renomear um layout/filtro
    ''' </summary>
    ''' <param name="pValorAtualCampo">Valor atual do campo a ser modificado</param>
    ''' <param name="pNomeCampoAlterar">Nome do campo a ser modificado</param>
    ''' <param name="pPacoteDados">Pacote de dados que possui o campo a ser modificado</param>
    ''' <param name="pNovo">Se "True", indica que o usuário está criando um novo layout/filtro. Se "False" indica que o usuário está renomeando em layout/filtro</param>
    ''' <remarks></remarks>
    Private Sub MFAbreFormularioRenomear(ByVal pValorAtualCampo As String, ByVal pNomeCampoAlterar As String, ByRef pPacoteDados As PacoteDados, ByVal pNovo As Boolean)
        Dim woFormRenomear As New fRenomear
        woFormRenomear.ValorAntigo = pValorAtualCampo
        woFormRenomear.CampoRenomear = pNomeCampoAlterar
        woFormRenomear.Novo = pNovo
        woFormRenomear.PacoteDados = pPacoteDados
        woFormRenomear.ConsultaRelatorioEmail = woConsulta.ConsultaRelatorioEmail
        woFormRenomear.ConsultaRelatorioEmailLog = woConsulta.ConsultaRelatorioEmailLog

        woFormRenomear.ShowDialog(Me.ParentForm)

        pPacoteDados = woFormRenomear.PacoteDados
    End Sub
    Private Sub bbiRenomearFiltro_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRenomearFiltro.ItemClick
        Try
            If gvFiltro.GetRow(gvFiltro.FocusedRowHandle)("CodUsuario") = woERP.Configuracao.Usuario.Codigo Then
                MFAbreFormularioRenomear(gvFiltro.GetRow(gvFiltro.FocusedRowHandle)("NOMEFILTRO").ToString, "NOMEFILTRO", woConsulta.ConsultaFiltro, False)
                xgFiltro.DataSource = woConsulta.ConsultaFiltro.Tables
            Else
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Este filtro foi definido por outro usuário e não pode ser modificado.", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
        Catch ex As Exception
            Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub bbiExportarExcel_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExportarExcel.ItemClick
        Try
            MFProcessando(True)

            MFExportar(eExportarPara.XLS)
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub bbiExportarPDF_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExportarPDF.ItemClick
        Try
            MFProcessando(True)
            MFExportar(eExportarPara.PDF)
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub bbiExportarWord_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExportarWord.ItemClick
        Try
            MFProcessando(True)

            MFExportar(eExportarPara.TXT)

        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub bbiExportarHTML_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExportarHTML.ItemClick
        Try
            MFProcessando(True)

            MFExportar(eExportarPara.HTML)

        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub gvLayouts_CustomColumnDisplayText(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs) Handles gvLayouts.CustomColumnDisplayText, gvRelatorios.CustomColumnDisplayText, gvFiltro.CustomColumnDisplayText
        If Not woERP Is Nothing Then
            If e.Column.FieldName.ToUpper = "TIPOCONSULTA" OrElse e.Column.FieldName.ToUpper = "TIPORELATORIO" Then
                Select Case DirectCast(CInt(MFVal(e.Value.ToString)), CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
                    Case CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlGrupo : e.DisplayText = "Grupo"
                    Case CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta : e.DisplayText = "Em Inclusão"
                    Case CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlParticular : e.DisplayText = woERP.Configuracao.Usuario.Nome
                    Case CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico : e.DisplayText = "Público"
                    Case Else : e.DisplayText = "Outros"
                End Select
            End If
        End If
    End Sub
    Private Sub gvLayouts_FocusedRowChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvLayouts.FocusedRowChanged
        Try
            If Not DesignMode Then
                If wbLendoXML = True Then
                    Exit Sub
                End If
                If Not e Is Nothing AndAlso e.FocusedRowHandle > -1 Then
                    RaiseEvent GridLayoutChange(gvLayouts.FocusedValue)

                    MFLerLayout(gvLayouts.FocusedValue)

                    If gvLayouts.FocusedRowHandle > -1 Then
                        UsuarioConfiguracaoVariavel.GravarConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_NOME_ULTIM0_LAYOUT & "_" & NomeConsulta, gvLayouts.GetRow(gvLayouts.FocusedRowHandle)("NomeLayout"), "Verifica qual foi o ultimo layout usado pelo usuário.")
                    End If

                    If Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta Then
                        bbiRenomearLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                    End If
                End If
                If gvLayouts.OptionsBehavior.Editable Then
                    MFRenomearLayout(True)
                    gvLayouts.OptionsBehavior.Editable = False
                End If
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub gvFiltro_FocusedRowChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvFiltro.FocusedRowChanged
        Try
            If Not DesignMode Then
                If wbLendoXML = True Then
                    Exit Sub
                End If
                If Not e Is Nothing AndAlso e.FocusedRowHandle > -1 Then
                    RaiseEvent GridFiltroChange(gvFiltro.FocusedValue)

                    MFLerFiltro(gvFiltro.FocusedValue)
                    If Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta Then
                        bbiRenomearLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                    End If

                    If gvFiltro.FocusedRowHandle > -1 Then
                        UsuarioConfiguracaoVariavel.GravarConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_NOME_ULTIMO_FILTRO & "_" & NomeConsulta, gvFiltro.GetRow(gvFiltro.FocusedRowHandle)("NomeFiltro"), "Verifica qual foi o ultimo filtro usado pelo usuário.")
                    End If

                    If chkAtualizarClicar.Checked Then
                        btExecutarFiltro_Click(Nothing, Nothing)
                    End If
                End If
                If gvFiltro.OptionsBehavior.Editable Then
                    MFRenomearFiltro(True)
                    gvFiltro.OptionsBehavior.Editable = False
                End If
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub gvLayouts_PopupMenuShowing(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs) Handles gvLayouts.PopupMenuShowing
        If Not e.HitInfo.RowHandle < 0 Then
            bbiNovoLayout.Enabled = False
            bbiExcluirLayout.Enabled = False
            bbiRenomearLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            bbiRenomearLayout.Enabled = False
            bsiTipoLayout.Enabled = False
            bsiExportar.Enabled = False

            Dim woRow As DataRow = Nothing
            If e.HitInfo.InRow AndAlso e.HitInfo.RowHandle >= 0 Then
                woRow = sender.GetRow(e.HitInfo.RowHandle).Row
            End If

            If gvPrincipal.RowCount > 0 Then
                bsiExportar.Enabled = True
            End If

            If woConsulta.ConsultaSQL.Rows.Count > 0 Then
                bbiNovoLayout.Enabled = True
                If e.HitInfo.InRow AndAlso e.HitInfo.RowHandle > -1 Then
                    beiTipoLayout.EditValue = ERP.Cadastros.Dados.Consulta.NomeTipoConsulta(woRow("TipoConsulta"))
                    bsiTipoLayout.Enabled = True
                End If
            End If

            If Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta Then
                If woConsulta.ConsultaSQL.Rows.Count > 0 Then
                    If e.HitInfo.InRow AndAlso e.HitInfo.RowHandle > -1 Then
                        If woRow("NomeLayout") <> woConsulta.NomeConsulta Then
                            bbiRenomearLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                            bbiExcluirLayout.Enabled = True
                            bbiRenomearLayout.Enabled = True
                        End If
                    End If
                End If
            Else
                If Not woERP Is Nothing Then
                    If e.HitInfo.InRow Then
                        If woRow("NomeLayout") <> woConsulta.NomeConsulta Then
                            bbiRenomearLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                            If woRow("CodUsuario") = woERP.Configuracao.Usuario.Codigo Then
                                bbiRenomearLayout.Enabled = True
                            End If

                            If (Me.Tipo = TipoLayout.tlParticular AndAlso woRow("CodUsuario") = woERP.Configuracao.Usuario.Codigo) OrElse (Me.Tipo = TipoLayout.tlPublico) Then
                                bbiExcluirLayout.Enabled = True
                            End If

                        End If
                    End If
                End If
            End If

            If Not PermiterAlterarConsulta Then
                bbiNovoLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                bbiExcluirLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                bbiRenomearLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                bsiTipoLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            End If

            pmLayout.ShowPopup(Control.MousePosition)
        End If
    End Sub
    Private Sub gvFiltro_PopupMenuShowing(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs) Handles gvFiltro.PopupMenuShowing

        If Not e.HitInfo.RowHandle < 0 Then
            bbiNovoFiltro.Enabled = False
            bbiExcluirFiltro.Enabled = False
            bbiRenomearFiltro.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            bbiRenomearFiltro.Enabled = False
            bsiTipoFiltro.Enabled = False

            Dim woRow As DataRow = Nothing
            If e.HitInfo.InRow AndAlso e.HitInfo.RowHandle >= 0 Then
                woRow = sender.GetRow(e.HitInfo.RowHandle).Row
            End If

            If woConsulta.ConsultaSQL.Rows.Count > 0 Then
                bbiNovoFiltro.Enabled = True
                If e.HitInfo.InRow AndAlso e.HitInfo.RowHandle > -1 Then
                    beiTipoFiltro.EditValue = ERP.Cadastros.Dados.Consulta.NomeTipoConsulta(woRow("TipoConsulta"))
                    bsiTipoFiltro.Enabled = True
                End If
            End If

            If Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta Then
                If woConsulta.ConsultaSQL.Rows.Count > 0 Then
                    If e.HitInfo.InRow AndAlso e.HitInfo.RowHandle > -1 Then
                        If woRow("NomeFiltro") <> woConsulta.NomeConsulta Then
                            bbiRenomearFiltro.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                            bbiExcluirFiltro.Enabled = True
                            bbiRenomearFiltro.Enabled = True
                        End If
                    End If
                End If
            Else
                If Not woERP Is Nothing Then
                    If e.HitInfo.InRow Then
                        If woRow("NomeFiltro") <> woConsulta.NomeConsulta Then
                            bbiRenomearFiltro.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                            If woRow("CodUsuario") = woERP.Configuracao.Usuario.Codigo Then
                                bbiRenomearFiltro.Enabled = True
                            End If

                            If (Me.Tipo = TipoLayout.tlParticular AndAlso woRow("CodUsuario") = woERP.Configuracao.Usuario.Codigo) OrElse (Me.Tipo = TipoLayout.tlPublico) Then
                                bbiExcluirFiltro.Enabled = True
                            End If

                        End If
                    End If
                End If
            End If

            If Not PermiterAlterarConsulta Then
                bbiNovoFiltro.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                bbiExcluirFiltro.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                bbiRenomearFiltro.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                bsiTipoFiltro.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            End If

            pmFiltro.ShowPopup(Control.MousePosition)
        End If
    End Sub
    Private Sub gvLayouts_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles gvLayouts.KeyDown
        If e.KeyCode = Keys.Enter Then
            If gvLayouts.OptionsBehavior.Editable Then
                MFRenomearLayout(True)
                gvLayouts.OptionsBehavior.Editable = False
            End If
        ElseIf e.KeyCode = Keys.Escape Then
            If gvLayouts.OptionsBehavior.Editable Then
                MFRenomearLayout(False)
                gvLayouts.OptionsBehavior.Editable = False
            End If
        ElseIf e.KeyCode = Keys.F2 Then
            If PermiterAlterarConsulta Then
                Dim woRow As DataRow = Nothing
                If gvLayouts.FocusedRowHandle > -1 AndAlso gvLayouts.FocusedValue <> woConsulta.NomeConsulta Then
                    woRow = gvLayouts.GetDataRow(gvLayouts.FocusedRowHandle)
                    If Not woERP Is Nothing Then
                        If Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta OrElse woRow("CodUsuario") = woERP.Configuracao.Usuario.Codigo Then
                            gvLayouts.OptionsBehavior.Editable = True
                            ''Habilita editar uma celula por uma tecla se a grid for editavel
                            gvLayouts.ShowEditorByKey(e)
                            ''seleciona o texto da celula a ser editada
                            gvLayouts.ActiveEditor.SelectAll()
                        End If
                    End If
                End If
            End If
        End If
    End Sub
    Private Sub gvFiltro_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles gvFiltro.KeyDown
        If e.KeyCode = Keys.Enter Then
            If gvFiltro.OptionsBehavior.Editable Then
                MFRenomearFiltro(True)
                gvFiltro.OptionsBehavior.Editable = False
            End If
        ElseIf e.KeyCode = Keys.Escape Then
            If gvFiltro.OptionsBehavior.Editable Then
                MFRenomearFiltro(False)
                gvFiltro.OptionsBehavior.Editable = False
            End If
        ElseIf e.KeyCode = Keys.F2 Then
            If PermiterAlterarConsulta Then
                Dim woRow As DataRow = Nothing
                If gvFiltro.FocusedRowHandle > -1 AndAlso gvFiltro.FocusedValue <> woConsulta.NomeConsulta Then
                    woRow = gvFiltro.GetDataRow(gvFiltro.FocusedRowHandle)
                    If Not woERP Is Nothing Then
                        If Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta OrElse woRow("CodUsuario") = woERP.Configuracao.Usuario.Codigo Then
                            gvFiltro.OptionsBehavior.Editable = True
                            ''Habilita editar uma celula por uma tecla se a grid for editavel
                            gvFiltro.ShowEditorByKey(e)
                            ''seleciona o texto da celula a ser editada
                            gvFiltro.ActiveEditor.SelectAll()
                        End If
                    End If
                End If
            End If
        End If
    End Sub
    Private Sub gvLayouts_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gvLayouts.LostFocus
        If gvLayouts.OptionsBehavior.Editable Then
            MFRenomearLayout(True)
            gvLayouts.OptionsBehavior.Editable = False
        End If
    End Sub
    Private Sub gvFiltro_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gvFiltro.LostFocus
        If gvFiltro.OptionsBehavior.Editable Then
            MFRenomearFiltro(True)
            gvFiltro.OptionsBehavior.Editable = False
        End If
    End Sub
    Private Sub beiTipoLayout_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles beiTipoLayout.EditValueChanged
        Try
            MFProcessando(True)
            Dim woRow As DataRow = gvLayouts.GetRow(gvLayouts.FocusedRowHandle).Row

            woRow("TipoConsulta") = CEOSoftware.ERP.Cadastros.Dados.Consulta.TipoConsulta(beiTipoLayout.EditValue)
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub beiTipoFiltro_EditValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles beiTipoFiltro.EditValueChanged
        Try
            MFProcessando(True)
            Dim woRow As DataRow = gvFiltro.GetRow(gvFiltro.FocusedRowHandle).Row

            woRow("TipoConsulta") = CEOSoftware.ERP.Cadastros.Dados.Consulta.TipoConsulta(beiTipoFiltro.EditValue)
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub MFRenomearLayout(ByVal pRenomear As Boolean)
        Dim wsNomeLayout As String = ""
        If Not gvLayouts.ActiveEditor Is Nothing Then
            If pRenomear Then
                wsNomeLayout = gvLayouts.ActiveEditor.EditValue.ToString
            Else
                wsNomeLayout = gvLayouts.ActiveEditor.OldEditValue.ToString
            End If
        End If

        If wsNomeLayout.Trim <> "" Then
            woConsulta.ConsultaLayout.Editar()
            woConsulta.ConsultaLayout.Rows(gvLayouts.FocusedRowHandle)("NomeLayout") = wsNomeLayout.Trim
            MFAtriburDataSourceGridLayout()
        End If
    End Sub
    Private Sub MFRenomearFiltro(pRenomear As Boolean)
        Dim wsNomeFiltro As String = ""
        If Not gvFiltro.ActiveEditor Is Nothing Then
            If pRenomear Then
                wsNomeFiltro = gvFiltro.ActiveEditor.EditValue.ToString
            Else
                wsNomeFiltro = gvFiltro.ActiveEditor.OldEditValue.ToString
            End If
        End If

        If wsNomeFiltro.Trim <> "" Then
            woConsulta.ConsultaFiltro.Editar()
            woConsulta.ConsultaFiltro.Rows(gvFiltro.FocusedRowHandle)("NomeFiltro") = wsNomeFiltro.Trim
            MFAtriburDataSourceGridFiltro()
        End If
    End Sub
    Private Sub MFExportar(ByVal pExportarPara As eExportarPara)
        Dim wbArquivoExportado As Boolean = False
        sdSaveFile.InitialDirectory = My.Settings.LocalGravacao

        gvPrincipal.OptionsView.ShowViewCaption = False
        gvPrincipal.OptionsPrint.ExpandAllDetails = True
        gvPrincipal.OptionsPrint.AutoWidth = True

        Select Case pExportarPara
            Case eExportarPara.CSV
                sdSaveFile.Filter = "Planilha de Dados CSV|*.csv"
                sdSaveFile.FileName = woConsulta.NomeConsulta & ".csv"
                If sdSaveFile.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    gvPrincipal.ExportToCsv(sdSaveFile.FileName)
                    wbArquivoExportado = True
                End If
            Case eExportarPara.XLS
                sdSaveFile.Filter = "Planilha de Dados xls|*.xls"
                sdSaveFile.FileName = woConsulta.NomeConsulta & ".xls"
                If sdSaveFile.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    gvPrincipal.ExportToXls(sdSaveFile.FileName)
                    wbArquivoExportado = True
                End If
            Case eExportarPara.XLSX
                sdSaveFile.Filter = "Planilha de Dados XLSX|*.xlsx"
                sdSaveFile.FileName = woConsulta.NomeConsulta & ".xlsx"
                If sdSaveFile.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    gvPrincipal.ExportToXlsx(sdSaveFile.FileName)
                    wbArquivoExportado = True
                End If
            Case eExportarPara.PDF
                sdSaveFile.Filter = "Arquivos PDF|*.pdf"
                sdSaveFile.FileName = woConsulta.NomeConsulta & ".pdf"
                If sdSaveFile.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    gvPrincipal.ExportToPdf(sdSaveFile.FileName)
                    wbArquivoExportado = True
                End If
            Case eExportarPara.RTF
                sdSaveFile.Filter = "Arquivos RTF|*.rtf"
                sdSaveFile.FileName = woConsulta.NomeConsulta & ".rtf"
                If sdSaveFile.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    gvPrincipal.ExportToRtf(sdSaveFile.FileName)
                    wbArquivoExportado = True
                End If
            Case eExportarPara.TXT
                sdSaveFile.Filter = "Arquivos txt|*.txt"
                sdSaveFile.FileName = woConsulta.NomeConsulta & ".txt"
                If sdSaveFile.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    gvPrincipal.ExportToText(sdSaveFile.FileName)
                    wbArquivoExportado = True
                End If
            Case eExportarPara.HTML
                sdSaveFile.Filter = "Arquivos HTML|*.html"
                sdSaveFile.FileName = woConsulta.NomeConsulta & ".html"
                If sdSaveFile.ShowDialog = System.Windows.Forms.DialogResult.OK Then
                    gvPrincipal.ExportToHtml(sdSaveFile.FileName)
                    wbArquivoExportado = True
                End If
            Case Else
                Throw New CEOSoftware.ERP.Excecao.CEOException("Tipo não suportado.", Excecao.ErroTipo.etValidacaoRegraNegocio)
        End Select

        gvPrincipal.OptionsView.ShowViewCaption = True

        If wbArquivoExportado Then
            If MFPerguntaSimNao("Exportação concluída. Deseja abrir o arquivo?") = MsgBoxResult.Yes Then
                ''Abre o arquivo salvo
                Call Shell("explorer /open," & sdSaveFile.FileName, AppWinStyle.NormalFocus)
            End If
            My.Settings.LocalGravacao = sdSaveFile.FileName.Replace(MFNomeArquivo(sdSaveFile.FileName), "")
            My.Settings.Save()
            sdSaveFile.FileName = ""
        End If
    End Sub
    Private Sub chkAtualizarClicar_CheckedChanged(sender As Object, e As EventArgs) Handles chkAtualizarClicar.CheckedChanged
        UsuarioConfiguracaoVariavel.GravarConfiguracao(woERP.Configuracao.Usuario.Codigo, CNT_ATUALIZAR_FILTRO_CLIQUE, IIf(chkAtualizarClicar.Checked, "1", "0"), "Atualiza ou não automaticamente a consulta ao selecionar um filtro")
    End Sub
#End Region

#Region "Relatório"
    Private Sub bbiNovoRelatorio_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNovoRelatorio.ItemClick
        Try
            MFProcessando(True)
            woConsulta.NovoRelatorio(gvPrincipal, wsNomeRelatorio, gvPrincipal.ActiveFilterString)
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub bbiAlterarRelatorio_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAlterarRelatorio.ItemClick
        Try
            MFProcessando(True)
            If gvRelatorios.FocusedRowHandle > -1 Then
                woConsulta.AlterarRelatorio(gvRelatorios.FocusedValue, "", xgPrincipal.DataSource)
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub bbiExcluirRelatorio_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExcluirRelatorio.ItemClick
        Try
            MFProcessando(True)
            If gvRelatorios.FocusedRowHandle > -1 Then
                MFExcluirRelatorioPacoteDados(woConsulta.ConsultaRelatorio)
                MFExcluirRelatorioPacoteDados(woConsulta.ConsultaRelatorioEmail)
                MFExcluirRelatorioPacoteDados(woConsulta.ConsultaRelatorioEmailLog)

                MFAtribuirDataSourceGridRelatorio()
                btGravar.PerformClick()
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(True)
        End Try
    End Sub
    Private Sub MFExcluirRelatorioPacoteDados(ByRef pPacoteDados As PacoteDados)
        Dim Row As DataRow = gvRelatorios.GetDataRow(gvRelatorios.FocusedRowHandle)

        Dim rowRemover As DataRow = Nothing
        For Each rowLayout In pPacoteDados.Rows
            If rowLayout("NomeRelatorio") = Row("NomeRelatorio") Then
                rowRemover = rowLayout
            End If
        Next

        If Not rowRemover Is Nothing Then
            pPacoteDados.DeleteRow(rowRemover)
        End If
    End Sub
    Private Sub bbiPreVisualizarRel_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPreVisualizarRel.ItemClick
        Try
            If xgPrincipal.DataSource.Rows.Count > 0 Then
                MFProcessando(True)
                If gvRelatorios.FocusedRowHandle > -1 Then
                    RaiseEvent AntesAbrirRelatorio(Me, gvRelatorios.FocusedValue, xgPrincipal.DataSource)
                    MFPreviewReport()
                    woConsulta.PreVisualizar(If(gvPrincipal.ActiveFilterEnabled, gvPrincipal.ActiveFilterString, ""), gvRelatorios.FocusedValue, xgPrincipal.DataSource)
                Else
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Selecione um relatório para Pré Visualizar.", Excecao.ErroTipo.etValidacaoTela)
                End If
            Else
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Consulta vazia.", Excecao.ErroTipo.etValidacaoTela)
            End If
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
            RaiseEvent DepoisAbrirRelatorio(Me, gvRelatorios.FocusedValue, xgPrincipal.DataSource)
        End Try
    End Sub
    Private Sub bbiImportarRelatorio_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiImportarRelatorio.ItemClick
        Try
            MFProcessando(True)
            Dim woForm As fImportaArquivos = New fImportaArquivos

            If woConsulta.NomeConsulta.Trim = "" Then
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Primeiro selecione a consulta que está sendo modificada.", Excecao.ErroTipo.etValidacaoTela)
                Exit Sub
            End If

            woForm.NomeConsulta = woConsulta.NomeConsulta
            woForm.ShowDialog()

            For Each relatorio As String In woForm.Relatorios
                Dim woLayoutRel As System.IO.StreamReader = System.IO.File.OpenText(relatorio)

                Dim wsNomeRelatorio As String = MFNomeArquivo(relatorio).Replace(".repx", "")

                woConsulta.ConsultaRelatorio.Editar()

                Dim rows As DataRow() = woConsulta.ConsultaRelatorio.Tables.Select("NomeRelatorio = '" & wsNomeRelatorio & "'")

                Dim row As DataRow
                If rows.Length > 0 Then
                    row = rows(0)
                    row("LayoutXML") = woLayoutRel.ReadToEnd
                Else
                    row = woConsulta.ConsultaRelatorio.Tables.NewRow
                    row("idRelatorio") = "-1" 'Auto incremente gerenciado automaticamente pela classe
                    row("NomeConsulta") = woConsulta.NomeConsulta
                    row("NomeRelatorio") = wsNomeRelatorio
                    row("LayoutXML") = woLayoutRel.ReadToEnd
                    row("CodUsuario") = woERP.Configuracao.Usuario.Codigo
                    row("TipoRelatorio") = 0
                    woConsulta.ConsultaRelatorio.Tables.Rows.Add(row)
                End If
            Next

            xgRelatorios.DataSource = Nothing
            xgRelatorios.DataSource = woConsulta.ConsultaRelatorio.Tables
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try
    End Sub
    Private Sub bbiRenomearRelatorio_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiRenomearRelatorio.ItemClick
        Try
            If gvRelatorios.GetRow(gvRelatorios.FocusedRowHandle)("CodUsuario") = woERP.Configuracao.Usuario.Codigo Then
                MFAbreFormularioRenomear(gvRelatorios.GetRow(gvRelatorios.FocusedRowHandle)("NOMERELATORIO").ToString, "NOMERELATORIO", woConsulta.ConsultaRelatorio, False)
                xgRelatorios.DataSource = woConsulta.ConsultaRelatorio.Tables
                btGravar.PerformClick()
            Else
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Este Relatório foi definido por outro usuário e não pode ser modificado.", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
        Catch ex As Exception
            Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub gvRelatorios_PopupMenuShowing(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs) Handles gvRelatorios.PopupMenuShowing
        Try
            ''
            Dim woRow As DataRow = Nothing

            If Not e.HitInfo.RowHandle < 0 Then
                woRow = sender.GetRow(e.HitInfo.RowHandle).Row
            Else
                woRow = Nothing
            End If

            If HabilitaMenuRelatorio Then
                If gvRelatorios.FocusedRowHandle > -1 AndAlso Not FuncPessoal.ValidarAcessoRotina("rpt" & gvRelatorios.GetRowCellValue(gvRelatorios.FocusedRowHandle, "NOMERELATORIO"), FuncPessoal.ObterAcessoRelatorio(CodUsuario)) Then
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Usuário logado não possui acesso à este relatório.", ERP.Excecao.ErroTipo.etValidacaoUsuario)
                End If

                bbiNovoRelatorio.Enabled = False
                bbiAlterarRelatorio.Enabled = False
                bbiExcluirRelatorio.Enabled = False
                bbiPreVisualizarRel.Enabled = False
                bbiImportarRelatorio.Enabled = False
                bbiRenomearRelatorio.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                bsiTipoRelatorio.Enabled = False
                btDefinirImpressora.Enabled = woConsulta.ConsultaRelatorio.Rows.Count > 0
                If Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta OrElse Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico Then
                    If woConsulta.ConsultaSQL.Rows.Count > 0 Then
                        If e.HitInfo.InRow AndAlso e.HitInfo.RowHandle > -1 Then
                            bbiAlterarRelatorio.Enabled = True
                            bbiExcluirRelatorio.Enabled = True
                            bbiPreVisualizarRel.Enabled = True
                            bbiRenomearRelatorio.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                            beiTipoRelatorio.EditValue = ERP.Cadastros.Dados.Consulta.NomeTipoConsulta(woRow("TipoRelatorio"))
                            bsiTipoRelatorio.Enabled = True
                        Else
                            bbiNovoRelatorio.Enabled = True
                            bbiImportarRelatorio.Enabled = True
                        End If
                    End If
                Else
                    If e.HitInfo.InRow Then
                        bbiPreVisualizarRel.Enabled = True
                        If woRow("CodUsuario") = woERP.Configuracao.Usuario.Codigo Then
                            bbiRenomearRelatorio.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
                        End If
                    End If
                End If

                If Not PermiterAlterarConsulta Then
                    bbiNovoRelatorio.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                    bbiAlterarRelatorio.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                    bbiExcluirRelatorio.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                    bbiImportarRelatorio.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                    bbiRenomearRelatorio.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                    bsiTipoRelatorio.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
                End If
                pmRelatorio.ShowPopup(Control.MousePosition)
                ''End If
            End If
        Catch ex As Exception
            Excecao.CEOException.ShowDialog(ex)
        End Try

    End Sub
    Private Sub gvRelatorios_FocusedRowChanged(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvRelatorios.FocusedRowChanged
        If Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta Then
            bbiRenomearLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
            If gvRelatorios.OptionsBehavior.Editable Then
                MFRenomearRelatorio(True)
                gvRelatorios.OptionsBehavior.Editable = False
            End If
        End If
    End Sub
    Private Sub gvRelatorios_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles gvRelatorios.KeyDown
        If e.KeyCode = Keys.Enter Then
            If gvRelatorios.OptionsBehavior.Editable Then
                MFRenomearRelatorio(True)
                gvRelatorios.OptionsBehavior.Editable = False
            End If
        ElseIf e.KeyCode = Keys.Escape Then
            If gvRelatorios.OptionsBehavior.Editable Then
                MFRenomearRelatorio(False)
                gvRelatorios.OptionsBehavior.Editable = False
            End If
        ElseIf e.KeyCode = Keys.F2 Then
            If Me.PermiterAlterarConsulta Then
                If gvRelatorios.FocusedRowHandle > -1 Then
                    If Me.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlNovaConsulta OrElse woConsulta.ConsultaRelatorio.Rows(gvRelatorios.FocusedRowHandle)("CodUsuario") = woERP.Configuracao.Usuario.Codigo Then
                        gvRelatorios.OptionsBehavior.Editable = True
                        ''Habilita editar uma celula por uma tecla se a grid for editavel
                        gvRelatorios.ShowEditorByKey(e)
                        ''seleciona o texto da celular a ser editada
                        gvRelatorios.ActiveEditor.SelectAll()
                    End If
                End If
            End If
        End If
    End Sub
    Private Sub gvRelatorios_LostFocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles gvRelatorios.LostFocus
        If gvRelatorios.OptionsBehavior.Editable Then
            MFRenomearRelatorio(True)
            gvRelatorios.OptionsBehavior.Editable = False
        End If
    End Sub
    Private Sub gvRelatorios_RowClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs) Handles gvRelatorios.RowClick
        If e.Clicks = 2 AndAlso gvRelatorios.FocusedRowHandle > -1 Then
            Try
                If Not FuncPessoal.ValidarAcessoRotina("rpt" & gvRelatorios.GetRowCellValue(gvRelatorios.FocusedRowHandle, "NOMERELATORIO"), FuncPessoal.ObterAcessoRelatorio(CodUsuario)) Then
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Usuário logado não possui acesso à este relatório.", ERP.Excecao.ErroTipo.etValidacaoUsuario)
                End If

                bbiPreVisualizarRel_ItemClick(Nothing, Nothing)
            Catch ex As Exception
                Excecao.CEOException.ShowDialog(ex)
            End Try
        End If
    End Sub
    Private Sub MFRenomearRelatorio(ByVal pRenomear As Boolean)
        Dim wsNomeRelatorio As String = ""
        If Not gvRelatorios.ActiveEditor Is Nothing Then
            If pRenomear Then
                wsNomeRelatorio = gvRelatorios.ActiveEditor.EditValue.ToString
            Else
                wsNomeRelatorio = gvRelatorios.ActiveEditor.OldEditValue.ToString
            End If
        End If

        If wsNomeRelatorio.Trim <> "" Then
            woConsulta.ConsultaRelatorio.Editar()
            woConsulta.ConsultaRelatorio.Rows(gvRelatorios.FocusedRowHandle)("NomeRelatorio") = wsNomeRelatorio.Trim
            MFAtribuirDataSourceGridRelatorio()
        End If
    End Sub
#End Region

#Region "DockPanel"
    Private Sub DockManager_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DockManager.Load
        If Not DesignMode Then
            For i As Integer = 0 To DockManager.Panels.Count - 1
                If DockManager.Panels(i).Name = dpConsultas.Name Then
                    If Not Me.PainelConfigLayoutVisivel Then
                        DockManager.Panels(i).Visibility = DevExpress.XtraBars.Docking.DockVisibility.Hidden
                    End If
                ElseIf DockManager.Panels(i).Name = dpRelatorios.Name Then
                    If Not Me.PainelConfigRelatorioVisivel Then
                        DockManager.Panels(i).Visibility = DevExpress.XtraBars.Docking.DockVisibility.Hidden
                    End If
                ElseIf DockManager.Panels(i).Name = dpConfiguracoes.Name Then
                    If Not Me.PainelVisivel Then
                        DockManager.Panels(i).Visibility = DevExpress.XtraBars.Docking.DockVisibility.Hidden
                        Try
                            dpFiltro.Visibility = DevExpress.XtraBars.Docking.DockVisibility.Hidden
                        Catch

                        End Try
                    End If
                ElseIf DockManager.Panels(i).Name = dpFiltro.Name Then
                    If Not Me.PainelVisivel Then
                        DockManager.Panels(i).Visibility = DevExpress.XtraBars.Docking.DockVisibility.Hidden
                    End If
                End If
            Next
        End If
    End Sub
#End Region

    Private Sub btEditarGrid_ItemClick(ByVal sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btEditarGrid.ItemClick
        fConfigGridConsultas.ShowConfig(gvPrincipal, Me)
    End Sub
    Private Sub gvPrincipal_CalcPreviewText(ByVal sender As System.Object, e As DevExpress.XtraGrid.Views.Grid.CalcPreviewTextEventArgs) Handles gvPrincipal.CalcPreviewText
        If Not DesignMode AndAlso woERP IsNot Nothing Then
            If gvPrincipal.PreviewFieldName.Trim <> "" Then
                Dim woParametro As ParametroTipo = Me.ParametroItem("cln" & gvPrincipal.PreviewFieldName)
                If woParametro IsNot Nothing Then
                    If woParametro.TipoCampo = SQL.TipoCampo.csNText Then
                        e.PreviewText = MFRtfToString(e.PreviewText)
                    End If
                End If
            End If
        End If
    End Sub
    Private Sub ucConsultas_KeyDown(sender As System.Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        If Not Me.DesignMode AndAlso woERP IsNot Nothing Then
            If ExecutaConsultaF5 Then
                If e.KeyCode = Keys.F5 Then
                    ExecutarFiltro()
                End If
            End If
        End If
    End Sub
    Private Sub bbiEditarPainelFiltro_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btEditarPainelFiltro.ItemClick
        Dim woFormControles As New fPosicionarControle

        If Not woERP Is Nothing Then
            Try
                If woConsulta.ConsultaSQL.Rows.Count > 0 AndAlso pnlFiltros.Controls.Count > 0 Then
                    woFormControles.Controles = pnlFiltros.Controls

                    If woFormControles.Show(pnlFiltros.Controls(0).FindForm) Then
                        For Each Control As Windows.Forms.Control In woFormControles.Controls
                            If Me.pnlFiltros.Controls.Find(Control.Name, True) IsNot Nothing AndAlso Me.pnlFiltros.Controls.Find(Control.Name, True).Length > 0 Then
                                If Me.pnlFiltros.Controls.Find(Control.Name, True)(0).Location <> Control.Location OrElse Me.pnlFiltros.Controls.Find(Control.Name, True)(0).Size <> Control.Size Then
                                    wbAlterouCampoFiltro = True
                                    Me.pnlFiltros.Controls.Find(Control.Name, True)(0).Location = Control.Location
                                    Me.pnlFiltros.Controls.Find(Control.Name, True)(0).Size = Control.Size
                                End If
                            End If
                        Next
                    End If
                Else
                    Throw New CEOSoftware.ERP.Excecao.CEOException("Selecione uma consulta com campos de filtro.", Excecao.ErroTipo.etValidacaoRegraNegocio)
                End If
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            Finally
                woFormControles = Nothing
            End Try
        End If
    End Sub
    Private Sub gvFiltro_RowClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs) Handles gvFiltro.RowClick
        If e.Clicks = 1 AndAlso gvFiltro.FocusedRowHandle > -1 Then
            MFLerFiltro(gvFiltro.FocusedValue)
        End If
    End Sub
    Private Sub gvLayouts_RowClick(sender As Object, e As DevExpress.XtraGrid.Views.Grid.RowClickEventArgs) Handles gvLayouts.RowClick
        If e.Clicks = 1 AndAlso gvLayouts.FocusedRowHandle > -1 Then
            MFLerLayout(gvLayouts.FocusedValue)
        End If
    End Sub
    Private Sub btOcorrencia_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btOcorrencia.ItemClick
        If NomeConsulta.Trim <> "" AndAlso NomeConsulta.Trim <> "1=-1" Then
            Try
                Dim woForm As New fCnsOcorrencia
                woForm.NomeRotina = ""
                woForm.NomeTabela = "ConsultaSQL"
                woForm.FiltroSQL = "NumeroChave = '" & Me.NomeConsulta & "'"
                woForm.OrdenarPor = "RegInclusao Desc, DataOcorrencia Desc, HoraOcorrencia Desc"
                fCnsOcorrencia.ShowFormDialog(woForm, woERP, Me)
            Catch ex As Exception
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            End Try
        End If
    End Sub
    Private Sub bbiNovoRelatorioPaisagem_ItemClick(sender As Object, e As ItemClickEventArgs) Handles bbiNovoRelatorioPaisagem.ItemClick

        Try
            MFProcessando(True)
            woConsulta.NovoRelatorio(gvPrincipal, wsNomeRelatorio, gvPrincipal.ActiveFilterString, True)
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        Finally
            MFProcessando(False)
        End Try

    End Sub
    Private Sub btSQLMontada_Click(sender As Object, e As EventArgs) Handles btSQLMontada.Click

        If MFEmpty(wsComandoSQL) Then
            MFMsgAlerta("Não há SQL a ser copiada.")
        Else
            System.Windows.Forms.Clipboard.SetText(wsComandoSQL)
            If Not MFEmpty(System.Windows.Forms.Clipboard.GetText()) Then
                MFMsgAviso("SQL copiada para clipboard.")
            End If
        End If
    End Sub
    Private Sub MFNovoFiltro()
        ''Adicionando Filtro Padrão
        woConsulta.ConsultaFiltro.Incluir()
        Dim rowFiltro As DataRow = woConsulta.ConsultaFiltro.Tables.NewRow
        rowFiltro("idConsulta") = -1
        rowFiltro("NomeConsulta") = woConsulta.NomeConsulta
        rowFiltro("NomeFiltro") = woConsulta.NomeConsulta
        rowFiltro("FiltroConfiguracao") = woConsulta.ObterFiltro(pnlFiltros, woConsulta.NomeConsulta)
        rowFiltro("CodUsuario") = woERP.Configuracao.Usuario.Codigo
        rowFiltro("TipoConsulta") = woConsulta.Tipo
        woConsulta.ConsultaFiltro.Tables.Rows.Add(rowFiltro)
    End Sub
    Private Sub btDefinirImpressora_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btDefinirImpressora.ItemClick
        Dim woForm As New fDefinirImpressora
        If woConsulta.ConsultaRelatorio.State = StateMode.smBrowse Then
            woConsulta.ConsultaRelatorio.Editar()
        End If
        woForm.Relatorios = woConsulta.ConsultaRelatorio.Tables
        woForm.ShowDialog()
    End Sub
    Private Function MFParametrosAdicionais(pComandoSQL As String) As String
        Dim ComandoSQL As String = pComandoSQL

        For Each woControl In woParametros
            For Each VariavelAmbiente As MontaConsulta.VariavelAmbiente In woControl.VariavelAmbiente
                If VariavelAmbiente.Tipo = MontaConsulta.csTipoVariavelAbiente.Consulta Then
                    Select Case VariavelAmbiente.Variavel
                        Case MontaConsulta.csVariavelAmbiente.CodEmpresa
                            ''não implementar nada neste local
                        Case MontaConsulta.csVariavelAmbiente.CodUsuario
                            ''não implementar nada neste local
                        Case MontaConsulta.csVariavelAmbiente.DataAtual
                            ComandoSQL = ComandoSQL.Replace(VariavelAmbiente.NomeCampo, "'" & Now.ToString("dd/MM/yyyy") & "'")
                        Case MontaConsulta.csVariavelAmbiente.Customizada
                            Dim wsValor As String = Tabelas.Tabelas.PegaValorControle(woControl.Controle, , True).ToString
                            Select Case woControl.TipoCampo
                                Case SQL.TipoCampo.csNumerico
                                    If woControl.Operador = SqlOperador.Em_String Then
                                        If Not MFEmpty(wsValor) Then
                                            wsValor = $"'{MFConcatenaListaSelecao(wsValor, woControl.TipoCampo)}'"
                                        Else
                                            wsValor = "''"
                                        End If
                                    Else
                                        If TypeName(woControl.Controle).ToLower <> "CSTextListBox".ToLower Then
                                            wsValor = MFVal(wsValor).ToString.Replace(",", ".")
                                        End If
                                    End If
                                Case Else
                                    If woControl.Operador = SqlOperador.Em Then
                                        wsValor = MFConcatenaListaSelecao(wsValor, woControl.TipoCampo)
                                    Else
                                        wsValor = "'" & wsValor & "'"
                                    End If
                            End Select
                            If wsValor.ToString.Trim.Length() > 0 Then ComandoSQL = ComandoSQL.Replace(VariavelAmbiente.NomeCampo, wsValor)
                        Case Imprime.MontaConsulta.csVariavelAmbiente.Customizada_CodEmpresa
                            ComandoSQL = ComandoSQL.Replace(VariavelAmbiente.NomeCampo, woERP.Configuracao.Empresa.Codigo)
                        Case Imprime.MontaConsulta.csVariavelAmbiente.Customizada_CodUsuario
                            ComandoSQL = ComandoSQL.Replace(VariavelAmbiente.NomeCampo, woERP.Configuracao.Usuario.Codigo)
                        Case Imprime.MontaConsulta.csVariavelAmbiente.Customizada_EmpresasAutorizadas
                            ComandoSQL = "(" & ComandoSQL.Replace(VariavelAmbiente.NomeCampo, woERP.Configuracao.Usuario.EmpresasAutorizado) & vbCrLf & ")"
                    End Select
                End If
            Next
        Next
        Return ComandoSQL
    End Function

#Region "Exportação da grid"
    ''' <summary>
    ''' Exportação CSV
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnExportarCSV_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExportarCSV.ItemClick
        If xgPrincipal.DataSource IsNot Nothing AndAlso gvPrincipal.RowCount > 0 Then
            MFExportar(eExportarPara.CSV)
        Else
            MFMsgAlerta("Não foram encontrados registros na grid.")
        End If
    End Sub
    ''' <summary>
    ''' Exportação XLS
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnExportarXSL_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExportarXLS.ItemClick
        If xgPrincipal.DataSource IsNot Nothing AndAlso gvPrincipal.RowCount > 0 Then
            MFExportar(eExportarPara.XLS)
        Else
            MFMsgAlerta("Não foram encontrados registros na grid.")
        End If
    End Sub
    ''' <summary>
    ''' Exportação XLSX
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnExportarXLSX_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExportarXLSX.ItemClick
        If xgPrincipal.DataSource IsNot Nothing AndAlso gvPrincipal.RowCount > 0 Then
            MFExportar(eExportarPara.XLSX)
        Else
            MFMsgAlerta("Não foram encontrados registros na grid.")
        End If
    End Sub
    ''' <summary>
    ''' Exportação PDF
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnExportarPDF_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExportarPDF.ItemClick
        If xgPrincipal.DataSource IsNot Nothing AndAlso gvPrincipal.RowCount > 0 Then
            MFExportar(eExportarPara.PDF)
        Else
            MFMsgAlerta("Não foram encontrados registros na grid.")
        End If
    End Sub
    ''' <summary>
    ''' Exportação DOC
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnExportarDOC_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExportarTXT.ItemClick
        If xgPrincipal.DataSource IsNot Nothing AndAlso gvPrincipal.RowCount > 0 Then
            MFExportar(eExportarPara.TXT)
        Else
            MFMsgAlerta("Não foram encontrados registros na grid.")
        End If
    End Sub
    ''' <summary>
    ''' Exportação RTF
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btnExportarRTF_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExportarRTF.ItemClick
        If xgPrincipal.DataSource IsNot Nothing AndAlso gvPrincipal.RowCount > 0 Then
            MFExportar(eExportarPara.RTF)
        Else
            MFMsgAlerta("Não foram encontrados registros na grid.")
        End If
    End Sub
#End Region


End Class