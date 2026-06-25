<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fImportaConsultas
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(fImportaConsultas))
        Me.wizImportacaoConsulta = New DevExpress.XtraWizard.WizardControl()
        Me.wpInicio = New DevExpress.XtraWizard.WelcomeWizardPage()
        Me.wpConfiguracao = New DevExpress.XtraWizard.WizardPage()
        Me.pnlArquivosFiltro = New DevExpress.XtraEditors.GroupControl()
        Me.lbcFiltros = New DevExpress.XtraEditors.ImageListBoxControl()
        Me.imgLista = New System.Windows.Forms.ImageList(Me.components)
        Me.lbFileName = New DevExpress.XtraEditors.LabelControl()
        Me.lbNomeConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.pnlArquivosRelatorio = New DevExpress.XtraEditors.GroupControl()
        Me.lbcRelatorios = New DevExpress.XtraEditors.ImageListBoxControl()
        Me.pnlArquivosLayout = New DevExpress.XtraEditors.GroupControl()
        Me.lbcLayouts = New DevExpress.XtraEditors.ImageListBoxControl()
        Me.txFileName = New CSText.CSTextBox()
        Me.btAbrirArquivo = New DevExpress.XtraEditors.SimpleButton()
        Me.wpFinal = New DevExpress.XtraWizard.CompletionWizardPage()
        Me.wpExisteConsulta = New DevExpress.XtraWizard.WizardPage()
        Me.txNovoNomeConsulta = New CSText.CSTextBox()
        Me.lbNovoNomeConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.cbExisteConsulta = New CSComboBox.CSComboBox()
        Me.lbExisteConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.pgSelecaoGrupo = New DevExpress.XtraWizard.WizardPage()
        Me.lbFuncaoPessoal = New DevExpress.XtraEditors.LabelControl()
        Me.lbCodGrupoConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.cbFuncaoPessoal = New CSComboBox.CSComboCheckBox()
        Me.txNomeGrupoConsulta = New CSText.CSTextBox()
        Me.txCodGrupoConsulta = New CSText.CSTextBox()
        Me.opdLayout = New System.Windows.Forms.OpenFileDialog()
        Me.fbdLocalArquivos = New System.Windows.Forms.FolderBrowserDialog()
        CType(Me.wizImportacaoConsulta, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.wizImportacaoConsulta.SuspendLayout()
        Me.wpConfiguracao.SuspendLayout()
        CType(Me.pnlArquivosFiltro, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlArquivosFiltro.SuspendLayout()
        CType(Me.lbcFiltros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pnlArquivosRelatorio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlArquivosRelatorio.SuspendLayout()
        CType(Me.lbcRelatorios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pnlArquivosLayout, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlArquivosLayout.SuspendLayout()
        CType(Me.lbcLayouts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txFileName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.wpExisteConsulta.SuspendLayout()
        CType(Me.txNovoNomeConsulta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pgSelecaoGrupo.SuspendLayout()
        CType(Me.cbFuncaoPessoal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txNomeGrupoConsulta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txCodGrupoConsulta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'wizImportacaoConsulta
        '
        Me.wizImportacaoConsulta.CancelText = "Ca&ncelar"
        Me.wizImportacaoConsulta.Controls.Add(Me.wpInicio)
        Me.wizImportacaoConsulta.Controls.Add(Me.wpConfiguracao)
        Me.wizImportacaoConsulta.Controls.Add(Me.wpFinal)
        Me.wizImportacaoConsulta.Controls.Add(Me.wpExisteConsulta)
        Me.wizImportacaoConsulta.Controls.Add(Me.pgSelecaoGrupo)
        Me.wizImportacaoConsulta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wizImportacaoConsulta.FinishText = "&Gravar"
        Me.wizImportacaoConsulta.HelpText = "&Ajuda"
        Me.wizImportacaoConsulta.Location = New System.Drawing.Point(0, 0)
        Me.wizImportacaoConsulta.Name = "wizImportacaoConsulta"
        Me.wizImportacaoConsulta.NextText = "&Próximo >"
        Me.wizImportacaoConsulta.Pages.AddRange(New DevExpress.XtraWizard.BaseWizardPage() {Me.wpInicio, Me.wpConfiguracao, Me.wpExisteConsulta, Me.pgSelecaoGrupo, Me.wpFinal})
        Me.wizImportacaoConsulta.PreviousText = "< An&terior"
        Me.wizImportacaoConsulta.Size = New System.Drawing.Size(563, 378)
        Me.wizImportacaoConsulta.Text = "Salvar Consultas"
        '
        'wpInicio
        '
        Me.wpInicio.IntroductionText = "Este processo irá auxiliá-lo na importação de novas consultas."
        Me.wpInicio.Name = "wpInicio"
        Me.wpInicio.ProceedText = "Para continuar, clique em Próximo."
        Me.wpInicio.Size = New System.Drawing.Size(346, 222)
        Me.wpInicio.Text = "Importação de consultas a partir de arquivos"
        '
        'wpConfiguracao
        '
        Me.wpConfiguracao.Controls.Add(Me.pnlArquivosFiltro)
        Me.wpConfiguracao.Controls.Add(Me.lbFileName)
        Me.wpConfiguracao.Controls.Add(Me.lbNomeConsulta)
        Me.wpConfiguracao.Controls.Add(Me.LabelControl1)
        Me.wpConfiguracao.Controls.Add(Me.pnlArquivosRelatorio)
        Me.wpConfiguracao.Controls.Add(Me.pnlArquivosLayout)
        Me.wpConfiguracao.Controls.Add(Me.txFileName)
        Me.wpConfiguracao.Controls.Add(Me.btAbrirArquivo)
        Me.wpConfiguracao.DescriptionText = "Informe as configurações necessárias."
        Me.wpConfiguracao.Name = "wpConfiguracao"
        Me.wpConfiguracao.Size = New System.Drawing.Size(531, 233)
        Me.wpConfiguracao.Text = "Importação de consultas"
        '
        'pnlArquivosFiltro
        '
        Me.pnlArquivosFiltro.Controls.Add(Me.lbcFiltros)
        Me.pnlArquivosFiltro.Location = New System.Drawing.Point(178, 68)
        Me.pnlArquivosFiltro.Name = "pnlArquivosFiltro"
        Me.pnlArquivosFiltro.Size = New System.Drawing.Size(175, 165)
        Me.pnlArquivosFiltro.TabIndex = 9
        Me.pnlArquivosFiltro.Text = "Arquivos de Filtro"
        '
        'lbcFiltros
        '
        Me.lbcFiltros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbcFiltros.ImageList = Me.imgLista
        Me.lbcFiltros.Location = New System.Drawing.Point(2, 20)
        Me.lbcFiltros.Name = "lbcFiltros"
        Me.lbcFiltros.Size = New System.Drawing.Size(171, 143)
        Me.lbcFiltros.TabIndex = 3
        '
        'imgLista
        '
        Me.imgLista.ImageStream = CType(resources.GetObject("imgLista.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imgLista.TransparentColor = System.Drawing.Color.Transparent
        Me.imgLista.Images.SetKeyName(0, "imgReportFile.png")
        Me.imgLista.Images.SetKeyName(1, "imgXMLFile.png")
        '
        'lbFileName
        '
        Me.lbFileName.Location = New System.Drawing.Point(3, 3)
        Me.lbFileName.Name = "lbFileName"
        Me.lbFileName.Size = New System.Drawing.Size(89, 13)
        Me.lbFileName.TabIndex = 8
        Me.lbFileName.Text = "Local dos Arquivos"
        '
        'lbNomeConsulta
        '
        Me.lbNomeConsulta.Location = New System.Drawing.Point(95, 49)
        Me.lbNomeConsulta.Name = "lbNomeConsulta"
        Me.lbNomeConsulta.Size = New System.Drawing.Size(12, 13)
        Me.lbNomeConsulta.TabIndex = 7
        Me.lbNomeConsulta.Text = "..."
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(3, 49)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(86, 13)
        Me.LabelControl1.TabIndex = 6
        Me.LabelControl1.Text = "Nome consulta:"
        '
        'pnlArquivosRelatorio
        '
        Me.pnlArquivosRelatorio.Controls.Add(Me.lbcRelatorios)
        Me.pnlArquivosRelatorio.Location = New System.Drawing.Point(359, 68)
        Me.pnlArquivosRelatorio.Name = "pnlArquivosRelatorio"
        Me.pnlArquivosRelatorio.Size = New System.Drawing.Size(169, 165)
        Me.pnlArquivosRelatorio.TabIndex = 5
        Me.pnlArquivosRelatorio.Text = "Arquivos de Relatório"
        '
        'lbcRelatorios
        '
        Me.lbcRelatorios.Cursor = System.Windows.Forms.Cursors.Default
        Me.lbcRelatorios.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbcRelatorios.ImageList = Me.imgLista
        Me.lbcRelatorios.Location = New System.Drawing.Point(2, 20)
        Me.lbcRelatorios.Name = "lbcRelatorios"
        Me.lbcRelatorios.Size = New System.Drawing.Size(165, 143)
        Me.lbcRelatorios.TabIndex = 6
        '
        'pnlArquivosLayout
        '
        Me.pnlArquivosLayout.Controls.Add(Me.lbcLayouts)
        Me.pnlArquivosLayout.Location = New System.Drawing.Point(3, 68)
        Me.pnlArquivosLayout.Name = "pnlArquivosLayout"
        Me.pnlArquivosLayout.Size = New System.Drawing.Size(169, 165)
        Me.pnlArquivosLayout.TabIndex = 4
        Me.pnlArquivosLayout.Text = "Arquivos de Layout"
        '
        'lbcLayouts
        '
        Me.lbcLayouts.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbcLayouts.ImageList = Me.imgLista
        Me.lbcLayouts.Location = New System.Drawing.Point(2, 20)
        Me.lbcLayouts.Name = "lbcLayouts"
        Me.lbcLayouts.Size = New System.Drawing.Size(165, 143)
        Me.lbcLayouts.TabIndex = 3
        '
        'txFileName
        '
        Me.txFileName.AutoCompletSource = Nothing
        Me.txFileName.BuscarValor = Nothing
        Me.txFileName.Configuracao = Nothing
        Me.txFileName.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txFileName.Dados = Nothing
        Me.txFileName.Decimais = CType(0, Byte)
        Me.txFileName.EnterMoveNextControl = True
        Me.txFileName.ExecutarBuscarTextChange = True
        Me.txFileName.ExibeTouch = True
        Me.txFileName.ListaModelo = Nothing
        Me.txFileName.Location = New System.Drawing.Point(3, 22)
        Me.txFileName.ManterFocu = CType(0, Byte)
        Me.txFileName.MaxLength = "0"
        Me.txFileName.Modelo = Nothing
        Me.txFileName.MostrarDataVazia = False
        Me.txFileName.Name = "txFileName"
        Me.txFileName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txFileName.Properties.Appearance.ForeColor = System.Drawing.Color.LightGray
        Me.txFileName.Properties.Appearance.Options.UseForeColor = True
        Me.txFileName.Properties.Appearance.Options.UseTextOptions = True
        Me.txFileName.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txFileName.Properties.Mask.ShowPlaceHolders = False
        Me.txFileName.Properties.ReadOnly = True
        Me.txFileName.ReadOnlyCS = True
        Me.txFileName.Size = New System.Drawing.Size(496, 20)
        Me.txFileName.TabIndex = 2
        Me.txFileName.TabStop = False
        Me.txFileName.TextInvalido = False
        Me.txFileName.ToolTipErro = Nothing
        Me.txFileName.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txFileName.ToolTipTitle = "Atenção"
        '
        'btAbrirArquivo
        '
        Me.btAbrirArquivo.Image = CType(resources.GetObject("btAbrirArquivo.Image"), System.Drawing.Image)
        Me.btAbrirArquivo.Location = New System.Drawing.Point(505, 20)
        Me.btAbrirArquivo.Name = "btAbrirArquivo"
        Me.btAbrirArquivo.Size = New System.Drawing.Size(23, 23)
        Me.btAbrirArquivo.TabIndex = 1
        '
        'wpFinal
        '
        Me.wpFinal.FinishText = "Para desistir da gravação, clique em Cancelar."
        Me.wpFinal.Name = "wpFinal"
        Me.wpFinal.ProceedText = "Para finalizar a gravação, clique em Gravar."
        Me.wpFinal.Size = New System.Drawing.Size(346, 245)
        Me.wpFinal.Text = "Configuração completada"
        '
        'wpExisteConsulta
        '
        Me.wpExisteConsulta.Controls.Add(Me.txNovoNomeConsulta)
        Me.wpExisteConsulta.Controls.Add(Me.lbNovoNomeConsulta)
        Me.wpExisteConsulta.Controls.Add(Me.cbExisteConsulta)
        Me.wpExisteConsulta.Controls.Add(Me.lbExisteConsulta)
        Me.wpExisteConsulta.DescriptionText = "A consulta informada ja existe no banco de dados"
        Me.wpExisteConsulta.Name = "wpExisteConsulta"
        Me.wpExisteConsulta.Size = New System.Drawing.Size(531, 233)
        Me.wpExisteConsulta.Text = "Importação de consultas"
        '
        'txNovoNomeConsulta
        '
        Me.txNovoNomeConsulta.AutoCompletSource = Nothing
        Me.txNovoNomeConsulta.BuscarValor = Nothing
        Me.txNovoNomeConsulta.Configuracao = Nothing
        Me.txNovoNomeConsulta.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txNovoNomeConsulta.Dados = Nothing
        Me.txNovoNomeConsulta.Decimais = CType(0, Byte)
        Me.txNovoNomeConsulta.EnterMoveNextControl = True
        Me.txNovoNomeConsulta.ExecutarBuscarTextChange = True
        Me.txNovoNomeConsulta.ExibeTouch = True
        Me.txNovoNomeConsulta.ListaModelo = Nothing
        Me.txNovoNomeConsulta.Location = New System.Drawing.Point(4, 71)
        Me.txNovoNomeConsulta.ManterFocu = CType(0, Byte)
        Me.txNovoNomeConsulta.MaxLength = "0"
        Me.txNovoNomeConsulta.Modelo = Nothing
        Me.txNovoNomeConsulta.MostrarDataVazia = False
        Me.txNovoNomeConsulta.Name = "txNovoNomeConsulta"
        Me.txNovoNomeConsulta.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txNovoNomeConsulta.Properties.Appearance.ForeColor = System.Drawing.Color.LightGray
        Me.txNovoNomeConsulta.Properties.Appearance.Options.UseForeColor = True
        Me.txNovoNomeConsulta.Properties.Appearance.Options.UseTextOptions = True
        Me.txNovoNomeConsulta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txNovoNomeConsulta.Properties.Mask.ShowPlaceHolders = False
        Me.txNovoNomeConsulta.ReadOnlyMensagem = True
        Me.txNovoNomeConsulta.Size = New System.Drawing.Size(251, 20)
        Me.txNovoNomeConsulta.TabIndex = 3
        Me.txNovoNomeConsulta.TextInvalido = False
        Me.txNovoNomeConsulta.ToolTipErro = Nothing
        Me.txNovoNomeConsulta.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txNovoNomeConsulta.ToolTipTitle = "Atenção"
        '
        'lbNovoNomeConsulta
        '
        Me.lbNovoNomeConsulta.Location = New System.Drawing.Point(4, 51)
        Me.lbNovoNomeConsulta.Name = "lbNovoNomeConsulta"
        Me.lbNovoNomeConsulta.Size = New System.Drawing.Size(112, 13)
        Me.lbNovoNomeConsulta.TabIndex = 2
        Me.lbNovoNomeConsulta.Text = "Novo nome da consulta"
        '
        'cbExisteConsulta
        '
        Me.cbExisteConsulta.AddEmpytItem = False
        Me.cbExisteConsulta.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.cbExisteConsulta.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.cbExisteConsulta.CampoMostrar = ""
        Me.cbExisteConsulta.CampoRetorno = ""
        Me.cbExisteConsulta.CampoToolTip = ""
        Me.cbExisteConsulta.Dados = Nothing
        Me.cbExisteConsulta.DropDownHeight = 106
        Me.cbExisteConsulta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbExisteConsulta.DropDownWidth = 251
        Me.cbExisteConsulta.EstadoExterior = True
        Me.cbExisteConsulta.Estados = False
        Me.cbExisteConsulta.FiltroSQL = ""
        Me.cbExisteConsulta.HabilitarCodUfIBGE = False
        Me.cbExisteConsulta.Location = New System.Drawing.Point(4, 24)
        Me.cbExisteConsulta.Name = "cbExisteConsulta"
        Me.cbExisteConsulta.ReadOnlyCS = False
        Me.cbExisteConsulta.Size = New System.Drawing.Size(251, 21)
        Me.cbExisteConsulta.Sorted = False
        Me.cbExisteConsulta.Tabela = ""
        Me.cbExisteConsulta.TabIndex = 1
        Me.cbExisteConsulta.TextMostrado = ""
        Me.cbExisteConsulta.ToolTipErro = ""
        Me.cbExisteConsulta.ToolTipTexto = ""
        Me.cbExisteConsulta.ToolTipTitulo = ""
        Me.cbExisteConsulta.Values = New Object(-1) {}
        '
        'lbExisteConsulta
        '
        Me.lbExisteConsulta.Location = New System.Drawing.Point(4, 4)
        Me.lbExisteConsulta.Name = "lbExisteConsulta"
        Me.lbExisteConsulta.Size = New System.Drawing.Size(337, 13)
        Me.lbExisteConsulta.TabIndex = 0
        Me.lbExisteConsulta.Text = "A consulta escolhida ja existe no banco de dados, o que deseja fazer?"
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
        Me.pgSelecaoGrupo.Size = New System.Drawing.Size(531, 233)
        Me.pgSelecaoGrupo.Text = "Permissões de grupo de consulta"
        '
        'lbFuncaoPessoal
        '
        Me.lbFuncaoPessoal.Location = New System.Drawing.Point(3, 56)
        Me.lbFuncaoPessoal.Name = "lbFuncaoPessoal"
        Me.lbFuncaoPessoal.Size = New System.Drawing.Size(74, 13)
        Me.lbFuncaoPessoal.TabIndex = 5
        Me.lbFuncaoPessoal.Text = "Função pessoal"
        '
        'lbCodGrupoConsulta
        '
        Me.lbCodGrupoConsulta.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbCodGrupoConsulta.Appearance.ForeColor = System.Drawing.Color.Blue
        Me.lbCodGrupoConsulta.Appearance.Options.UseFont = True
        Me.lbCodGrupoConsulta.Appearance.Options.UseForeColor = True
        Me.lbCodGrupoConsulta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lbCodGrupoConsulta.Location = New System.Drawing.Point(3, 3)
        Me.lbCodGrupoConsulta.Name = "lbCodGrupoConsulta"
        Me.lbCodGrupoConsulta.Size = New System.Drawing.Size(29, 13)
        Me.lbCodGrupoConsulta.TabIndex = 6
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
        Me.cbFuncaoPessoal.Location = New System.Drawing.Point(3, 75)
        Me.cbFuncaoPessoal.Name = "cbFuncaoPessoal"
        Me.cbFuncaoPessoal.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cbFuncaoPessoal.ReadOnlyCS = False
        Me.cbFuncaoPessoal.Size = New System.Drawing.Size(160, 20)
        Me.cbFuncaoPessoal.Sorted = True
        Me.cbFuncaoPessoal.Tabela = ""
        Me.cbFuncaoPessoal.TabIndex = 9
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
        Me.txNomeGrupoConsulta.Location = New System.Drawing.Point(231, 22)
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
        Me.txNomeGrupoConsulta.TabIndex = 8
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
        Me.txCodGrupoConsulta.Location = New System.Drawing.Point(3, 22)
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
        Me.txCodGrupoConsulta.TabIndex = 7
        Me.txCodGrupoConsulta.TextInvalido = False
        Me.txCodGrupoConsulta.ToolTipErro = Nothing
        Me.txCodGrupoConsulta.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'opdLayout
        '
        Me.opdLayout.AddExtension = False
        Me.opdLayout.Filter = "Arquivos SQL|*.sql"
        Me.opdLayout.RestoreDirectory = True
        Me.opdLayout.Title = "Abertura de aquivos de Layout"
        '
        'fImportaConsultas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(563, 378)
        Me.Controls.Add(Me.wizImportacaoConsulta)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(579, 417)
        Me.MinimumSize = New System.Drawing.Size(571, 405)
        Me.Name = "fImportaConsultas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Importação de Consultas"
        CType(Me.wizImportacaoConsulta, System.ComponentModel.ISupportInitialize).EndInit()
        Me.wizImportacaoConsulta.ResumeLayout(False)
        Me.wpConfiguracao.ResumeLayout(False)
        Me.wpConfiguracao.PerformLayout()
        CType(Me.pnlArquivosFiltro, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlArquivosFiltro.ResumeLayout(False)
        CType(Me.lbcFiltros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pnlArquivosRelatorio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlArquivosRelatorio.ResumeLayout(False)
        CType(Me.lbcRelatorios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pnlArquivosLayout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlArquivosLayout.ResumeLayout(False)
        CType(Me.lbcLayouts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txFileName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.wpExisteConsulta.ResumeLayout(False)
        Me.wpExisteConsulta.PerformLayout()
        CType(Me.txNovoNomeConsulta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pgSelecaoGrupo.ResumeLayout(False)
        Me.pgSelecaoGrupo.PerformLayout()
        CType(Me.cbFuncaoPessoal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txNomeGrupoConsulta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txCodGrupoConsulta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents wizImportacaoConsulta As DevExpress.XtraWizard.WizardControl
    Friend WithEvents wpInicio As DevExpress.XtraWizard.WelcomeWizardPage
    Friend WithEvents wpConfiguracao As DevExpress.XtraWizard.WizardPage
    Friend WithEvents wpFinal As DevExpress.XtraWizard.CompletionWizardPage
    Friend WithEvents imgLista As System.Windows.Forms.ImageList
    Friend WithEvents opdLayout As System.Windows.Forms.OpenFileDialog
    Friend WithEvents fbdLocalArquivos As System.Windows.Forms.FolderBrowserDialog
    Private WithEvents btAbrirArquivo As DevExpress.XtraEditors.SimpleButton
    Private WithEvents pnlArquivosRelatorio As DevExpress.XtraEditors.GroupControl
    Private WithEvents lbcRelatorios As DevExpress.XtraEditors.ImageListBoxControl
    Private WithEvents pnlArquivosLayout As DevExpress.XtraEditors.GroupControl
    Private WithEvents lbcLayouts As DevExpress.XtraEditors.ImageListBoxControl
    Private WithEvents txFileName As CSText.CSTextBox
    Private WithEvents lbNomeConsulta As DevExpress.XtraEditors.LabelControl
    Private WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Private WithEvents lbFileName As DevExpress.XtraEditors.LabelControl
    Friend WithEvents wpExisteConsulta As DevExpress.XtraWizard.WizardPage
    Friend WithEvents lbExisteConsulta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cbExisteConsulta As CSComboBox.CSComboBox
    Friend WithEvents lbNovoNomeConsulta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents txNovoNomeConsulta As CSText.CSTextBox
    Private WithEvents pnlArquivosFiltro As DevExpress.XtraEditors.GroupControl
    Private WithEvents lbcFiltros As DevExpress.XtraEditors.ImageListBoxControl
    Friend WithEvents pgSelecaoGrupo As DevExpress.XtraWizard.WizardPage
    Friend WithEvents lbFuncaoPessoal As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbCodGrupoConsulta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cbFuncaoPessoal As CSComboBox.CSComboCheckBox
    Friend WithEvents txNomeGrupoConsulta As CSText.CSTextBox
    Friend WithEvents txCodGrupoConsulta As CSText.CSTextBox
End Class
