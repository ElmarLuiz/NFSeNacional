<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fSalvarLayout
    Inherits DevExpress.XtraEditors.XtraForm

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(fSalvarLayout))
        Me.wizSalvarLayout = New DevExpress.XtraWizard.WizardControl()
        Me.pgSaudacao = New DevExpress.XtraWizard.WelcomeWizardPage()
        Me.pgConfiguracao = New DevExpress.XtraWizard.WizardPage()
        Me.lbTipoConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.cbTipoConsulta = New CSComboBox.CSComboBox()
        Me.txNomeLayout = New CSText.CSTextBox()
        Me.lbNomeLayout = New DevExpress.XtraEditors.LabelControl()
        Me.pgFinal = New DevExpress.XtraWizard.CompletionWizardPage()
        CType(Me.wizSalvarLayout, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.wizSalvarLayout.SuspendLayout()
        Me.pgConfiguracao.SuspendLayout()
        Me.SuspendLayout()
        '
        'wizSalvarLayout
        '
        Me.wizSalvarLayout.CancelText = "Cancelar"
        Me.wizSalvarLayout.Controls.Add(Me.pgSaudacao)
        Me.wizSalvarLayout.Controls.Add(Me.pgConfiguracao)
        Me.wizSalvarLayout.Controls.Add(Me.pgFinal)
        Me.wizSalvarLayout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wizSalvarLayout.FinishText = "&Gravar"
        Me.wizSalvarLayout.HelpText = "&Ajuda"
        Me.wizSalvarLayout.Location = New System.Drawing.Point(0, 0)
        Me.wizSalvarLayout.Name = "wizSalvarLayout"
        Me.wizSalvarLayout.NextText = "&Próximo >"
        Me.wizSalvarLayout.Pages.AddRange(New DevExpress.XtraWizard.BaseWizardPage() {Me.pgSaudacao, Me.pgConfiguracao, Me.pgFinal})
        Me.wizSalvarLayout.PreviousText = "< &Anterior"
        Me.wizSalvarLayout.Size = New System.Drawing.Size(546, 385)
        '
        'pgSaudacao
        '
        Me.pgSaudacao.IntroductionText = "Este processo irá auxiliá-lo a salva o layout criado."
        Me.pgSaudacao.Name = "pgSaudacao"
        Me.pgSaudacao.ProceedText = "Para continuar, pressione Próximo"
        Me.pgSaudacao.Size = New System.Drawing.Size(329, 252)
        Me.pgSaudacao.Text = "Salvamento de Layout"
        '
        'pgConfiguracao
        '
        Me.pgConfiguracao.Controls.Add(Me.lbTipoConsulta)
        Me.pgConfiguracao.Controls.Add(Me.cbTipoConsulta)
        Me.pgConfiguracao.Controls.Add(Me.txNomeLayout)
        Me.pgConfiguracao.Controls.Add(Me.lbNomeLayout)
        Me.pgConfiguracao.DescriptionText = "Informe as configurações para o layout"
        Me.pgConfiguracao.Name = "pgConfiguracao"
        Me.pgConfiguracao.Size = New System.Drawing.Size(514, 240)
        Me.pgConfiguracao.Text = "Layout de Consulta"
        '
        'lbTipoConsulta
        '
        Me.lbTipoConsulta.Location = New System.Drawing.Point(395, 3)
        Me.lbTipoConsulta.Name = "lbTipoConsulta"
        Me.lbTipoConsulta.Size = New System.Drawing.Size(20, 13)
        Me.lbTipoConsulta.TabIndex = 5
        Me.lbTipoConsulta.Text = "Tipo"
        '
        'cbTipoConsulta
        '
        Me.cbTipoConsulta.AddEmpytItem = False
        Me.cbTipoConsulta.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.cbTipoConsulta.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.cbTipoConsulta.CampoMostrar = ""
        Me.cbTipoConsulta.CampoRetorno = ""
        Me.cbTipoConsulta.CampoToolTip = ""
        Me.cbTipoConsulta.CampoVazio = False
        Me.cbTipoConsulta.ConnectionString = ""
        Me.cbTipoConsulta.DropDownHeight = 106
        Me.cbTipoConsulta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbTipoConsulta.DropDownWidth = 116
        Me.cbTipoConsulta.Estados = False
        Me.cbTipoConsulta.FiltroSQL = ""
        Me.cbTipoConsulta.HabilitarCodUfIBGE = False
        Me.cbTipoConsulta.ListIndex = -1
        Me.cbTipoConsulta.Location = New System.Drawing.Point(395, 22)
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
        'txNomeLayout
        '
        Me.txNomeLayout.AcceptsReturn = False
        Me.txNomeLayout.Alinhamento = System.Windows.Forms.HorizontalAlignment.Left
        Me.txNomeLayout.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.txNomeLayout.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.txNomeLayout.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.txNomeLayout.CampoRetorno = ""
        Me.txNomeLayout.Configuracao = Nothing
        Me.txNomeLayout.ConnectionString = ""
        Me.txNomeLayout.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txNomeLayout.Decimais = CType(0, Byte)
        Me.txNomeLayout.DecimalAutomatica = False
        Me.txNomeLayout.FiltroGrid = ""
        Me.txNomeLayout.FiltroSQL = ""
        Me.txNomeLayout.GridConsulta = Nothing
        Me.txNomeLayout.Location = New System.Drawing.Point(3, 22)
        Me.txNomeLayout.ManterFocu = CType(0, Byte)
        Me.txNomeLayout.Mascara = ""
        Me.txNomeLayout.MaxLength = 100
        Me.txNomeLayout.MaxNumero = 0
        Me.txNomeLayout.MensagemPadrao = "Nome do Layout não pode conter: \ / * : ? < > |"
        Me.txNomeLayout.MinNumero = 0
        Me.txNomeLayout.MostrarCalculadora = True
        Me.txNomeLayout.Multiline = False
        Me.txNomeLayout.Name = "txNomeLayout"
        Me.txNomeLayout.NomeTabela = ""
        Me.txNomeLayout.Obrigatorio = True
        Me.txNomeLayout.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txNomeLayout.ReadOnlyCS = False
        Me.txNomeLayout.ReadOnlyMensagem = True
        Me.txNomeLayout.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.txNomeLayout.Size = New System.Drawing.Size(386, 21)
        Me.txNomeLayout.SomenteNumero = False
        Me.txNomeLayout.TabIndex = 3
        Me.txNomeLayout.TextInvalido = False
        Me.txNomeLayout.TipoCampo = CSText.CSTextBox.csTipoCampo.Texto
        Me.txNomeLayout.ToolTipErro = ""
        Me.txNomeLayout.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txNomeLayout.ToolTipText = ""
        Me.txNomeLayout.ToolTipTitle = "Atenção"
        '
        'lbNomeLayout
        '
        Me.lbNomeLayout.Location = New System.Drawing.Point(3, 3)
        Me.lbNomeLayout.Name = "lbNomeLayout"
        Me.lbNomeLayout.Size = New System.Drawing.Size(78, 13)
        Me.lbNomeLayout.TabIndex = 2
        Me.lbNomeLayout.Text = "Nome do Layout"
        '
        'pgFinal
        '
        Me.pgFinal.FinishText = "* Para desistir da gravação, clique em Cancelar"
        Me.pgFinal.Name = "pgFinal"
        Me.pgFinal.ProceedText = "Para efetuar a gravação, clique em Gravar"
        Me.pgFinal.Size = New System.Drawing.Size(329, 252)
        Me.pgFinal.Text = "Configuração completada"
        '
        'fSalvarLayout
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(546, 385)
        Me.Controls.Add(Me.wizSalvarLayout)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.MaximizeBox = False
        Me.Name = "fSalvarLayout"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Layout de Consulta"
        CType(Me.wizSalvarLayout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.wizSalvarLayout.ResumeLayout(False)
        Me.pgConfiguracao.ResumeLayout(False)
        Me.pgConfiguracao.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents wizSalvarLayout As DevExpress.XtraWizard.WizardControl
    Friend WithEvents pgSaudacao As DevExpress.XtraWizard.WelcomeWizardPage
    Friend WithEvents pgConfiguracao As DevExpress.XtraWizard.WizardPage
    Friend WithEvents pgFinal As DevExpress.XtraWizard.CompletionWizardPage
    Friend WithEvents txNomeLayout As CSText.CSTextBox
    Friend WithEvents lbNomeLayout As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbTipoConsulta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents cbTipoConsulta As CSComboBox.CSComboBox
End Class
