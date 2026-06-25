<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fSalvarConsulta
    Inherits CEOSoftware.ERP.Forms.CSForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(fSalvarConsulta))
        Dim CustonColumn1 As CSCheckBox.CustonColumn = New CSCheckBox.CustonColumn()
        Dim CustonColumn2 As CSCheckBox.CustonColumn = New CSCheckBox.CustonColumn()
        Me.wizSalvarConsulta = New DevExpress.XtraWizard.WizardControl()
        Me.pgSaudacao = New DevExpress.XtraWizard.WelcomeWizardPage()
        Me.pgConfiguracao = New DevExpress.XtraWizard.WizardPage()
        Me.cbViews = New CSComboBox.CSComboBox()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.btBuscaConsulta = New DevExpress.XtraEditors.SimpleButton()
        Me.txInstrucaoSQL = New CSText.CSMemo(Me.components)
        Me.lbInstrucaoSQL = New DevExpress.XtraEditors.LabelControl()
        Me.lbTipoConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.cbTipoConsulta = New CSComboBox.CSComboBox()
        Me.txNomeConsulta = New CSText.CSTextBox()
        Me.lnNomeConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.pgFinal = New DevExpress.XtraWizard.CompletionWizardPage()
        Me.pgParametros = New DevExpress.XtraWizard.WizardPage()
        Me.SplitContainerControl1 = New DevExpress.XtraEditors.SplitContainerControl()
        Me.cklParametros = New CSCheckBox.CSCheckedListBox()
        Me.gcPropriedades = New DevExpress.XtraEditors.GroupControl()
        Me.pgcPropriedades = New DevExpress.XtraVerticalGrid.PropertyGridControl()
        Me.pgSelecaoGrupo = New DevExpress.XtraWizard.WizardPage()
        Me.lbFuncaoPessoal = New DevExpress.XtraEditors.LabelControl()
        Me.lbCodGrupoConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.cbFuncaoPessoal = New CSComboBox.CSComboCheckBox()
        Me.txNomeGrupoConsulta = New CSText.CSTextBox()
        Me.txCodGrupoConsulta = New CSText.CSTextBox()
        CType(Me.wizSalvarConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.wizSalvarConsulta.SuspendLayout()
        Me.pgConfiguracao.SuspendLayout()
        CType(Me.txInstrucaoSQL.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txNomeConsulta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pgParametros.SuspendLayout()
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainerControl1.SuspendLayout()
        CType(Me.gcPropriedades, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcPropriedades.SuspendLayout()
        CType(Me.pgcPropriedades, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pgSelecaoGrupo.SuspendLayout()
        CType(Me.cbFuncaoPessoal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txNomeGrupoConsulta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txCodGrupoConsulta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'wizSalvarConsulta
        '
        Me.wizSalvarConsulta.CancelText = "Ca&ncelar"
        Me.wizSalvarConsulta.Controls.Add(Me.pgSaudacao)
        Me.wizSalvarConsulta.Controls.Add(Me.pgConfiguracao)
        Me.wizSalvarConsulta.Controls.Add(Me.pgFinal)
        Me.wizSalvarConsulta.Controls.Add(Me.pgParametros)
        Me.wizSalvarConsulta.Controls.Add(Me.pgSelecaoGrupo)
        Me.wizSalvarConsulta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wizSalvarConsulta.FinishText = "&Gravar"
        Me.wizSalvarConsulta.HelpText = "&Ajuda"
        Me.wizSalvarConsulta.Location = New System.Drawing.Point(0, 0)
        Me.wizSalvarConsulta.Name = "wizSalvarConsulta"
        Me.wizSalvarConsulta.NextText = "&Próximo >"
        Me.wizSalvarConsulta.Pages.AddRange(New DevExpress.XtraWizard.BaseWizardPage() {Me.pgSaudacao, Me.pgConfiguracao, Me.pgSelecaoGrupo, Me.pgParametros, Me.pgFinal})
        Me.wizSalvarConsulta.PreviousText = "< &Anterior"
        Me.wizSalvarConsulta.Size = New System.Drawing.Size(546, 345)
        '
        'pgSaudacao
        '
        Me.pgSaudacao.IntroductionText = "Este processo irá auxiliá-lo a criar e salvar uma nova consulta."
        Me.pgSaudacao.Name = "pgSaudacao"
        Me.pgSaudacao.ProceedText = "Para continuar, pressione Próximo"
        Me.pgSaudacao.Size = New System.Drawing.Size(329, 189)
        Me.pgSaudacao.Text = "Criando e Salvando Novas Consultas."
        '
        'pgConfiguracao
        '
        Me.pgConfiguracao.AllowNext = False
        Me.pgConfiguracao.Controls.Add(Me.cbViews)
        Me.pgConfiguracao.Controls.Add(Me.LabelControl1)
        Me.pgConfiguracao.Controls.Add(Me.btBuscaConsulta)
        Me.pgConfiguracao.Controls.Add(Me.txInstrucaoSQL)
        Me.pgConfiguracao.Controls.Add(Me.lbInstrucaoSQL)
        Me.pgConfiguracao.Controls.Add(Me.lbTipoConsulta)
        Me.pgConfiguracao.Controls.Add(Me.cbTipoConsulta)
        Me.pgConfiguracao.Controls.Add(Me.txNomeConsulta)
        Me.pgConfiguracao.Controls.Add(Me.lnNomeConsulta)
        Me.pgConfiguracao.DescriptionText = "Informe as configurações para a consulta"
        Me.pgConfiguracao.Name = "pgConfiguracao"
        Me.pgConfiguracao.Size = New System.Drawing.Size(514, 200)
        Me.pgConfiguracao.Text = "Consulta"
        '
        'cbViews
        '
        Me.cbViews.AddEmpytItem = True
        Me.cbViews.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.cbViews.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.cbViews.CampoMostrar = "NOME"
        Me.cbViews.CampoRetorno = "NOME"
        Me.cbViews.CampoToolTip = ""
        Me.cbViews.Dados = Nothing
        Me.cbViews.DropDownHeight = 106
        Me.cbViews.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbViews.DropDownWidth = 336
        Me.cbViews.EstadoExterior = True
        Me.cbViews.Estados = False
        Me.cbViews.FiltroSQL = "OBJTIPO = 'VIEW'"
        Me.cbViews.HabilitarCodUfIBGE = False
        Me.cbViews.Location = New System.Drawing.Point(12, 75)
        Me.cbViews.Name = "cbViews"
        Me.cbViews.ReadOnlyCS = False
        Me.cbViews.Size = New System.Drawing.Size(336, 21)
        Me.cbViews.Sorted = False
        Me.cbViews.Tabela = "CnsObjects"
        Me.cbViews.TabIndex = 11
        Me.cbViews.TextMostrado = ""
        Me.cbViews.ToolTipErro = ""
        Me.cbViews.ToolTipTexto = ""
        Me.cbViews.ToolTipTitulo = ""
        Me.cbViews.Values = New Object(-1) {}
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(12, 55)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(90, 13)
        Me.LabelControl1.TabIndex = 10
        Me.LabelControl1.Text = "Consulta existente"
        '
        'btBuscaConsulta
        '
        Me.btBuscaConsulta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btBuscaConsulta.Image = CType(resources.GetObject("btBuscaConsulta.Image"), System.Drawing.Image)
        Me.btBuscaConsulta.Location = New System.Drawing.Point(354, 26)
        Me.btBuscaConsulta.Name = "btBuscaConsulta"
        Me.btBuscaConsulta.Size = New System.Drawing.Size(23, 23)
        Me.btBuscaConsulta.TabIndex = 9
        '
        'txInstrucaoSQL
        '
        Me.txInstrucaoSQL.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txInstrucaoSQL.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txInstrucaoSQL.Location = New System.Drawing.Point(12, 120)
        Me.txInstrucaoSQL.Name = "txInstrucaoSQL"
        Me.txInstrucaoSQL.Properties.Appearance.Options.UseTextOptions = True
        Me.txInstrucaoSQL.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txInstrucaoSQL.ReadOnlyCS = False
        Me.txInstrucaoSQL.ReadOnlyMensagem = True
        Me.txInstrucaoSQL.Size = New System.Drawing.Size(487, 77)
        Me.txInstrucaoSQL.TabIndex = 8
        Me.txInstrucaoSQL.ToolTipTitle = "Atenção"
        '
        'lbInstrucaoSQL
        '
        Me.lbInstrucaoSQL.Location = New System.Drawing.Point(12, 101)
        Me.lbInstrucaoSQL.Name = "lbInstrucaoSQL"
        Me.lbInstrucaoSQL.Size = New System.Drawing.Size(68, 13)
        Me.lbInstrucaoSQL.TabIndex = 7
        Me.lbInstrucaoSQL.Text = "Instrução SQL"
        '
        'lbTipoConsulta
        '
        Me.lbTipoConsulta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbTipoConsulta.Location = New System.Drawing.Point(387, 9)
        Me.lbTipoConsulta.Name = "lbTipoConsulta"
        Me.lbTipoConsulta.Size = New System.Drawing.Size(20, 13)
        Me.lbTipoConsulta.TabIndex = 5
        Me.lbTipoConsulta.Text = "Tipo"
        '
        'cbTipoConsulta
        '
        Me.cbTipoConsulta.AddEmpytItem = False
        Me.cbTipoConsulta.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cbTipoConsulta.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.cbTipoConsulta.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.cbTipoConsulta.CampoMostrar = ""
        Me.cbTipoConsulta.CampoRetorno = ""
        Me.cbTipoConsulta.CampoToolTip = ""
        Me.cbTipoConsulta.Dados = Nothing
        Me.cbTipoConsulta.DropDownHeight = 106
        Me.cbTipoConsulta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbTipoConsulta.DropDownWidth = 116
        Me.cbTipoConsulta.EstadoExterior = True
        Me.cbTipoConsulta.Estados = False
        Me.cbTipoConsulta.FiltroSQL = ""
        Me.cbTipoConsulta.HabilitarCodUfIBGE = False
        Me.cbTipoConsulta.Location = New System.Drawing.Point(383, 28)
        Me.cbTipoConsulta.Name = "cbTipoConsulta"
        Me.cbTipoConsulta.Obrigatorio = True
        Me.cbTipoConsulta.ReadOnlyCS = False
        Me.cbTipoConsulta.Size = New System.Drawing.Size(116, 21)
        Me.cbTipoConsulta.Sorted = False
        Me.cbTipoConsulta.Tabela = ""
        Me.cbTipoConsulta.TabIndex = 4
        Me.cbTipoConsulta.TextMostrado = ""
        Me.cbTipoConsulta.ToolTipErro = ""
        Me.cbTipoConsulta.ToolTipTexto = ""
        Me.cbTipoConsulta.ToolTipTitulo = ""
        Me.cbTipoConsulta.Values = New Object(-1) {}
        '
        'txNomeConsulta
        '
        Me.txNomeConsulta.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txNomeConsulta.AutoCompletSource = Nothing
        Me.txNomeConsulta.BuscarValor = Nothing
        Me.txNomeConsulta.Configuracao = Nothing
        Me.txNomeConsulta.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txNomeConsulta.Dados = Nothing
        Me.txNomeConsulta.Decimais = CType(0, Byte)
        Me.txNomeConsulta.EnterMoveNextControl = True
        Me.txNomeConsulta.ExecutarBuscarTextChange = True
        Me.txNomeConsulta.ExibeTouch = True
        Me.txNomeConsulta.ListaModelo = Nothing
        Me.txNomeConsulta.Location = New System.Drawing.Point(12, 28)
        Me.txNomeConsulta.ManterFocu = CType(0, Byte)
        Me.txNomeConsulta.MaxLength = "0"
        Me.txNomeConsulta.MensagemPadrao = "Caracteres inválidos: \ / * : ? | < >"
        Me.txNomeConsulta.Modelo = Nothing
        Me.txNomeConsulta.MostrarDataVazia = False
        Me.txNomeConsulta.Name = "txNomeConsulta"
        Me.txNomeConsulta.Obrigatorio = True
        Me.txNomeConsulta.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txNomeConsulta.Properties.Appearance.ForeColor = System.Drawing.Color.LightGray
        Me.txNomeConsulta.Properties.Appearance.Options.UseForeColor = True
        Me.txNomeConsulta.Properties.Appearance.Options.UseTextOptions = True
        Me.txNomeConsulta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txNomeConsulta.Properties.Mask.ShowPlaceHolders = False
        Me.txNomeConsulta.ReadOnlyMensagem = True
        Me.txNomeConsulta.Size = New System.Drawing.Size(336, 20)
        Me.txNomeConsulta.TabIndex = 3
        Me.txNomeConsulta.Tag = "NomeConsulta"
        Me.txNomeConsulta.TextInvalido = False
        Me.txNomeConsulta.TipoCampo = CSText.CSTextBox.csTipoCampo.Padrao
        Me.txNomeConsulta.ToolTipErro = Nothing
        Me.txNomeConsulta.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txNomeConsulta.ToolTipTitle = "Atenção"
        '
        'lnNomeConsulta
        '
        Me.lnNomeConsulta.Location = New System.Drawing.Point(12, 9)
        Me.lnNomeConsulta.Name = "lnNomeConsulta"
        Me.lnNomeConsulta.Size = New System.Drawing.Size(87, 13)
        Me.lnNomeConsulta.TabIndex = 2
        Me.lnNomeConsulta.Text = "Nome da Consulta"
        '
        'pgFinal
        '
        Me.pgFinal.FinishText = "* Para desistir da gravação, clique em Cancelar"
        Me.pgFinal.Name = "pgFinal"
        Me.pgFinal.ProceedText = "Para efetuar a gravação, clique em Gravar"
        Me.pgFinal.Size = New System.Drawing.Size(329, 212)
        Me.pgFinal.Text = "Configuração completada"
        '
        'pgParametros
        '
        Me.pgParametros.Controls.Add(Me.SplitContainerControl1)
        Me.pgParametros.DescriptionText = "Itens que deverão constar na busca dos registros."
        Me.pgParametros.Name = "pgParametros"
        Me.pgParametros.Size = New System.Drawing.Size(514, 200)
        Me.pgParametros.Text = "Parametros da Consulta"
        '
        'SplitContainerControl1
        '
        Me.SplitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainerControl1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainerControl1.Name = "SplitContainerControl1"
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.cklParametros)
        Me.SplitContainerControl1.Panel1.Text = "Panel1"
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.gcPropriedades)
        Me.SplitContainerControl1.Panel2.Text = "Panel2"
        Me.SplitContainerControl1.Size = New System.Drawing.Size(514, 200)
        Me.SplitContainerControl1.SplitterPosition = 246
        Me.SplitContainerControl1.TabIndex = 10
        Me.SplitContainerControl1.Text = "SplitContainerControl1"
        '
        'cklParametros
        '
        Me.cklParametros.Active = False
        Me.cklParametros.Caption = "Parametros"
        CustonColumn1.ControlType = CSCheckBox.TControlType.ctCheck
        CustonColumn1.EditMask = Nothing
        CustonColumn1.Left = 0
        CustonColumn1.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        CustonColumn1.Visible = True
        CustonColumn1.Width = 170
        CustonColumn2.ControlType = CSCheckBox.TControlType.ctLink
        CustonColumn2.EditMask = Nothing
        CustonColumn2.Left = 180
        CustonColumn2.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        CustonColumn2.Visible = True
        CustonColumn2.Width = 80
        Me.cklParametros.Columns = New CSCheckBox.CustonColumn() {CustonColumn1, CustonColumn2}
        Me.cklParametros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cklParametros.Items = New CSCheckBox.Item(-1) {}
        Me.cklParametros.Location = New System.Drawing.Point(0, 0)
        Me.cklParametros.MinimumSize = New System.Drawing.Size(200, 100)
        Me.cklParametros.Name = "cklParametros"
        Me.cklParametros.ShowButtonApply = False
        Me.cklParametros.ShowCaption = True
        Me.cklParametros.Size = New System.Drawing.Size(246, 200)
        Me.cklParametros.TabIndex = 1
        '
        'gcPropriedades
        '
        Me.gcPropriedades.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gcPropriedades.AppearanceCaption.Options.UseFont = True
        Me.gcPropriedades.AppearanceCaption.Options.UseTextOptions = True
        Me.gcPropriedades.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.gcPropriedades.Controls.Add(Me.pgcPropriedades)
        Me.gcPropriedades.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcPropriedades.Location = New System.Drawing.Point(0, 0)
        Me.gcPropriedades.Name = "gcPropriedades"
        Me.gcPropriedades.Size = New System.Drawing.Size(263, 200)
        Me.gcPropriedades.TabIndex = 2
        '
        'pgcPropriedades
        '
        Me.pgcPropriedades.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pgcPropriedades.Location = New System.Drawing.Point(2, 20)
        Me.pgcPropriedades.Name = "pgcPropriedades"
        Me.pgcPropriedades.OptionsView.ShowRootCategories = False
        Me.pgcPropriedades.Size = New System.Drawing.Size(259, 178)
        Me.pgcPropriedades.TabIndex = 0
        '
        'pgSelecaoGrupo
        '
        Me.pgSelecaoGrupo.Controls.Add(Me.lbFuncaoPessoal)
        Me.pgSelecaoGrupo.Controls.Add(Me.lbCodGrupoConsulta)
        Me.pgSelecaoGrupo.Controls.Add(Me.cbFuncaoPessoal)
        Me.pgSelecaoGrupo.Controls.Add(Me.txNomeGrupoConsulta)
        Me.pgSelecaoGrupo.Controls.Add(Me.txCodGrupoConsulta)
        Me.pgSelecaoGrupo.DescriptionText = "Associar consulta a um grupo de consulta."
        Me.pgSelecaoGrupo.Name = "pgSelecaoGrupo"
        Me.pgSelecaoGrupo.Size = New System.Drawing.Size(514, 200)
        Me.pgSelecaoGrupo.Text = "Permissões de grupo de consulta"
        '
        'lbFuncaoPessoal
        '
        Me.lbFuncaoPessoal.Location = New System.Drawing.Point(3, 64)
        Me.lbFuncaoPessoal.Name = "lbFuncaoPessoal"
        Me.lbFuncaoPessoal.Size = New System.Drawing.Size(74, 13)
        Me.lbFuncaoPessoal.TabIndex = 0
        Me.lbFuncaoPessoal.Text = "Função pessoal"
        '
        'lbCodGrupoConsulta
        '
        Me.lbCodGrupoConsulta.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCodGrupoConsulta.Appearance.ForeColor = System.Drawing.Color.Blue
        Me.lbCodGrupoConsulta.Appearance.Options.UseFont = True
        Me.lbCodGrupoConsulta.Appearance.Options.UseForeColor = True
        Me.lbCodGrupoConsulta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lbCodGrupoConsulta.Location = New System.Drawing.Point(3, 5)
        Me.lbCodGrupoConsulta.Name = "lbCodGrupoConsulta"
        Me.lbCodGrupoConsulta.Size = New System.Drawing.Size(29, 13)
        Me.lbCodGrupoConsulta.TabIndex = 1
        Me.lbCodGrupoConsulta.Text = "Grupo"
        Me.lbCodGrupoConsulta.ToolTip = "Abrir formulário de cadastro de grupos de consulta"
        '
        'cbFuncaoPessoal
        '
        Me.cbFuncaoPessoal.CampoMostrar = ""
        Me.cbFuncaoPessoal.CampoRetorno = ""
        Me.cbFuncaoPessoal.Dados = Nothing
        Me.cbFuncaoPessoal.EditValue = ""
        Me.cbFuncaoPessoal.Enabled = False
        Me.cbFuncaoPessoal.Estados = False
        Me.cbFuncaoPessoal.FiltroSQL = ""
        Me.cbFuncaoPessoal.Location = New System.Drawing.Point(3, 83)
        Me.cbFuncaoPessoal.Name = "cbFuncaoPessoal"
        Me.cbFuncaoPessoal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cbFuncaoPessoal.ReadOnlyCS = False
        Me.cbFuncaoPessoal.Size = New System.Drawing.Size(160, 20)
        Me.cbFuncaoPessoal.Sorted = True
        Me.cbFuncaoPessoal.Tabela = ""
        Me.cbFuncaoPessoal.TabIndex = 4
        Me.cbFuncaoPessoal.TextMostrado = ""
        '
        'txNomeGrupoConsulta
        '
        Me.txNomeGrupoConsulta.AutoCompletSource = Nothing
        Me.txNomeGrupoConsulta.BuscarValor = Nothing
        Me.txNomeGrupoConsulta.Configuracao = Nothing
        Me.txNomeGrupoConsulta.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txNomeGrupoConsulta.Dados = Nothing
        Me.txNomeGrupoConsulta.Decimais = CType(0, Byte)
        Me.txNomeGrupoConsulta.EnterMoveNextControl = True
        Me.txNomeGrupoConsulta.ExecutarBuscarTextChange = True
        Me.txNomeGrupoConsulta.ExibeTouch = True
        Me.txNomeGrupoConsulta.ListaModelo = Nothing
        Me.txNomeGrupoConsulta.Location = New System.Drawing.Point(231, 24)
        Me.txNomeGrupoConsulta.ManterFocu = CType(0, Byte)
        Me.txNomeGrupoConsulta.MaxLength = "0"
        Me.txNomeGrupoConsulta.Modelo = Nothing
        Me.txNomeGrupoConsulta.MostrarDataVazia = False
        Me.txNomeGrupoConsulta.Name = "txNomeGrupoConsulta"
        Me.txNomeGrupoConsulta.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txNomeGrupoConsulta.Properties.Appearance.ForeColor = System.Drawing.Color.LightGray
        Me.txNomeGrupoConsulta.Properties.Appearance.Options.UseForeColor = True
        Me.txNomeGrupoConsulta.Properties.Appearance.Options.UseTextOptions = True
        Me.txNomeGrupoConsulta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txNomeGrupoConsulta.Properties.Mask.ShowPlaceHolders = False
        Me.txNomeGrupoConsulta.Properties.ReadOnly = True
        Me.txNomeGrupoConsulta.ReadOnlyCS = True
        Me.txNomeGrupoConsulta.Size = New System.Drawing.Size(249, 20)
        Me.txNomeGrupoConsulta.TabIndex = 3
        Me.txNomeGrupoConsulta.TabStop = False
        Me.txNomeGrupoConsulta.TextInvalido = False
        Me.txNomeGrupoConsulta.ToolTipErro = Nothing
        Me.txNomeGrupoConsulta.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'txCodGrupoConsulta
        '
        Me.txCodGrupoConsulta.AutoCompletSource = Nothing
        Me.txCodGrupoConsulta.BuscarValor = Nothing
        Me.txCodGrupoConsulta.Configuracao = Nothing
        Me.txCodGrupoConsulta.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txCodGrupoConsulta.Dados = Nothing
        Me.txCodGrupoConsulta.Decimais = CType(0, Byte)
        Me.txCodGrupoConsulta.EnterMoveNextControl = True
        Me.txCodGrupoConsulta.ExecutarBuscarTextChange = True
        Me.txCodGrupoConsulta.ExibeTouch = True
        Me.txCodGrupoConsulta.ListaModelo = Nothing
        Me.txCodGrupoConsulta.Location = New System.Drawing.Point(3, 24)
        Me.txCodGrupoConsulta.ManterFocu = CType(0, Byte)
        Me.txCodGrupoConsulta.MaxLength = "0"
        Me.txCodGrupoConsulta.Modelo = Nothing
        Me.txCodGrupoConsulta.MostrarDataVazia = False
        Me.txCodGrupoConsulta.Name = "txCodGrupoConsulta"
        Me.txCodGrupoConsulta.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txCodGrupoConsulta.Properties.Appearance.ForeColor = System.Drawing.Color.LightGray
        Me.txCodGrupoConsulta.Properties.Appearance.Options.UseForeColor = True
        Me.txCodGrupoConsulta.Properties.Appearance.Options.UseTextOptions = True
        Me.txCodGrupoConsulta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txCodGrupoConsulta.Properties.Mask.ShowPlaceHolders = False
        Me.txCodGrupoConsulta.Size = New System.Drawing.Size(213, 20)
        Me.txCodGrupoConsulta.TabIndex = 2
        Me.txCodGrupoConsulta.TextInvalido = False
        Me.txCodGrupoConsulta.ToolTipErro = Nothing
        Me.txCodGrupoConsulta.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'fSalvarConsulta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(546, 370)
        Me.Controls.Add(Me.wizSalvarConsulta)
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Name = "fSalvarConsulta"
        Me.Text = "Consulta SQL"
        Me.Controls.SetChildIndex(Me.wizSalvarConsulta, 0)
        CType(Me.wizSalvarConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.wizSalvarConsulta.ResumeLayout(False)
        Me.pgConfiguracao.ResumeLayout(False)
        Me.pgConfiguracao.PerformLayout()
        CType(Me.txInstrucaoSQL.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txNomeConsulta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pgParametros.ResumeLayout(False)
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerControl1.ResumeLayout(False)
        CType(Me.gcPropriedades, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcPropriedades.ResumeLayout(False)
        CType(Me.pgcPropriedades, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pgSelecaoGrupo.ResumeLayout(False)
        Me.pgSelecaoGrupo.PerformLayout()
        CType(Me.cbFuncaoPessoal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txNomeGrupoConsulta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txCodGrupoConsulta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents wizSalvarConsulta As DevExpress.XtraWizard.WizardControl
    Friend WithEvents pgSaudacao As DevExpress.XtraWizard.WelcomeWizardPage
    Friend WithEvents pgConfiguracao As DevExpress.XtraWizard.WizardPage
    Friend WithEvents lbTipoConsulta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lnNomeConsulta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents pgFinal As DevExpress.XtraWizard.CompletionWizardPage
    Friend WithEvents lbInstrucaoSQL As DevExpress.XtraEditors.LabelControl
    Friend WithEvents pgParametros As DevExpress.XtraWizard.WizardPage
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SplitContainerControl1 As DevExpress.XtraEditors.SplitContainerControl
    Private WithEvents txNomeConsulta As CSText.CSTextBox
    Private WithEvents btBuscaConsulta As DevExpress.XtraEditors.SimpleButton
    Private WithEvents cbTipoConsulta As CSComboBox.CSComboBox
    Private WithEvents cbViews As CSComboBox.CSComboBox
    Private WithEvents txInstrucaoSQL As CSText.CSMemo
    Private WithEvents cklParametros As CSCheckBox.CSCheckedListBox
    Private WithEvents pgcPropriedades As DevExpress.XtraVerticalGrid.PropertyGridControl
    Friend WithEvents gcPropriedades As DevExpress.XtraEditors.GroupControl
    Friend WithEvents pgSelecaoGrupo As DevExpress.XtraWizard.WizardPage
    Friend WithEvents lbFuncaoPessoal As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbCodGrupoConsulta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cbFuncaoPessoal As CSComboBox.CSComboCheckBox
    Friend WithEvents txNomeGrupoConsulta As CSText.CSTextBox
    Friend WithEvents txCodGrupoConsulta As CSText.CSTextBox
End Class
