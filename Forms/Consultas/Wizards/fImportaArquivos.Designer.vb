<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fImportaArquivos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(fImportaArquivos))
        Me.WizardControl1 = New DevExpress.XtraWizard.WizardControl()
        Me.wziImportacao = New DevExpress.XtraWizard.WelcomeWizardPage()
        Me.wpConfiguracao = New DevExpress.XtraWizard.WizardPage()
        Me.lbNomeConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.pnlArquivosRelatorio = New DevExpress.XtraEditors.GroupControl()
        Me.lbcRelatorios = New DevExpress.XtraEditors.ImageListBoxControl()
        Me.imgLista = New System.Windows.Forms.ImageList(Me.components)
        Me.txFileName = New CSText.CSTextBox()
        Me.btAbrirArquivo = New DevExpress.XtraEditors.SimpleButton()
        Me.CompletionWizardPage1 = New DevExpress.XtraWizard.CompletionWizardPage()
        Me.opdLayout = New System.Windows.Forms.OpenFileDialog()
        CType(Me.WizardControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.WizardControl1.SuspendLayout()
        Me.wpConfiguracao.SuspendLayout()
        CType(Me.pnlArquivosRelatorio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlArquivosRelatorio.SuspendLayout()
        CType(Me.lbcRelatorios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txFileName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WizardControl1
        '
        Me.WizardControl1.Controls.Add(Me.wziImportacao)
        Me.WizardControl1.Controls.Add(Me.wpConfiguracao)
        Me.WizardControl1.Controls.Add(Me.CompletionWizardPage1)
        Me.WizardControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.WizardControl1.FinishText = "&Gravar"
        Me.WizardControl1.Location = New System.Drawing.Point(0, 0)
        Me.WizardControl1.Name = "WizardControl1"
        Me.WizardControl1.NextText = "&Próximo >"
        Me.WizardControl1.Pages.AddRange(New DevExpress.XtraWizard.BaseWizardPage() {Me.wziImportacao, Me.wpConfiguracao, Me.CompletionWizardPage1})
        Me.WizardControl1.PreviousText = "< &Anterior"
        Me.WizardControl1.Size = New System.Drawing.Size(563, 378)
        '
        'wziImportacao
        '
        Me.wziImportacao.IntroductionText = "Este processo irá auxiliá-lo na importação e na importação de  arquivos de Layout" &
    " de Relatórios."
        Me.wziImportacao.Name = "wziImportacao"
        Me.wziImportacao.ProceedText = "Para continuar clique em próximo"
        Me.wziImportacao.Size = New System.Drawing.Size(346, 222)
        Me.wziImportacao.Text = "Importação de arquivos de Layout de Relatórios"
        '
        'wpConfiguracao
        '
        Me.wpConfiguracao.Controls.Add(Me.lbNomeConsulta)
        Me.wpConfiguracao.Controls.Add(Me.LabelControl1)
        Me.wpConfiguracao.Controls.Add(Me.pnlArquivosRelatorio)
        Me.wpConfiguracao.Controls.Add(Me.txFileName)
        Me.wpConfiguracao.Controls.Add(Me.btAbrirArquivo)
        Me.wpConfiguracao.DescriptionText = "Selecione os arquivos a serem importados para a consulta"
        Me.wpConfiguracao.Name = "wpConfiguracao"
        Me.wpConfiguracao.Size = New System.Drawing.Size(531, 233)
        Me.wpConfiguracao.Text = "Seleção dos arquivos a serem importados"
        '
        'lbNomeConsulta
        '
        Me.lbNomeConsulta.Location = New System.Drawing.Point(97, 37)
        Me.lbNomeConsulta.Name = "lbNomeConsulta"
        Me.lbNomeConsulta.Size = New System.Drawing.Size(12, 13)
        Me.lbNomeConsulta.TabIndex = 9
        Me.lbNomeConsulta.Text = "..."
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Appearance.Options.UseFont = True
        Me.LabelControl1.Location = New System.Drawing.Point(5, 37)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(86, 13)
        Me.LabelControl1.TabIndex = 8
        Me.LabelControl1.Text = "Nome consulta:"
        '
        'pnlArquivosRelatorio
        '
        Me.pnlArquivosRelatorio.Controls.Add(Me.lbcRelatorios)
        Me.pnlArquivosRelatorio.Location = New System.Drawing.Point(3, 56)
        Me.pnlArquivosRelatorio.Name = "pnlArquivosRelatorio"
        Me.pnlArquivosRelatorio.Size = New System.Drawing.Size(523, 174)
        Me.pnlArquivosRelatorio.TabIndex = 6
        Me.pnlArquivosRelatorio.Text = "Arquivos de Relatório"
        '
        'lbcRelatorios
        '
        Me.lbcRelatorios.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbcRelatorios.ImageList = Me.imgLista
        Me.lbcRelatorios.Location = New System.Drawing.Point(2, 20)
        Me.lbcRelatorios.Name = "lbcRelatorios"
        Me.lbcRelatorios.Size = New System.Drawing.Size(519, 152)
        Me.lbcRelatorios.TabIndex = 6
        '
        'imgLista
        '
        Me.imgLista.ImageStream = CType(resources.GetObject("imgLista.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imgLista.TransparentColor = System.Drawing.Color.Transparent
        Me.imgLista.Images.SetKeyName(0, "imgReportFile.png")
        Me.imgLista.Images.SetKeyName(1, "imgXMLFile.png")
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
        Me.txFileName.Location = New System.Drawing.Point(5, 10)
        Me.txFileName.ManterFocu = CType(0, Byte)
        Me.txFileName.Mascara = "[a-zA-Z0-9 ]+"
        Me.txFileName.MaxLength = "0"
        Me.txFileName.Modelo = Nothing
        Me.txFileName.MostrarDataVazia = False
        Me.txFileName.Name = "txFileName"
        Me.txFileName.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txFileName.Properties.Appearance.ForeColor = System.Drawing.Color.LightGray
        Me.txFileName.Properties.Appearance.Options.UseForeColor = True
        Me.txFileName.Properties.Appearance.Options.UseTextOptions = True
        Me.txFileName.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txFileName.Properties.Mask.EditMask = "[a-zA-Z0-9 ]+"
        Me.txFileName.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx
        Me.txFileName.Properties.Mask.ShowPlaceHolders = False
        Me.txFileName.Properties.ReadOnly = True
        Me.txFileName.ReadOnlyCS = True
        Me.txFileName.Size = New System.Drawing.Size(490, 20)
        Me.txFileName.TabIndex = 4
        Me.txFileName.TabStop = False
        Me.txFileName.TextInvalido = False
        Me.txFileName.TipoCampo = CSText.CSTextBox.csTipoCampo.Texto
        Me.txFileName.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txFileName.ToolTipTitle = "Atenção"
        '
        'btAbrirArquivo
        '
        Me.btAbrirArquivo.Image = CType(resources.GetObject("btAbrirArquivo.Image"), System.Drawing.Image)
        Me.btAbrirArquivo.Location = New System.Drawing.Point(501, 8)
        Me.btAbrirArquivo.Name = "btAbrirArquivo"
        Me.btAbrirArquivo.Size = New System.Drawing.Size(23, 23)
        Me.btAbrirArquivo.TabIndex = 3
        '
        'CompletionWizardPage1
        '
        Me.CompletionWizardPage1.FinishText = "**Para desistir da gravação, clique em Cancelar."
        Me.CompletionWizardPage1.Name = "CompletionWizardPage1"
        Me.CompletionWizardPage1.ProceedText = "Para finalizar a gravação, clique em Gravar."
        Me.CompletionWizardPage1.Size = New System.Drawing.Size(346, 245)
        Me.CompletionWizardPage1.Text = "Configuração completada"
        '
        'opdLayout
        '
        Me.opdLayout.AddExtension = False
        Me.opdLayout.Filter = "Arquivos de Layout|*.repx"
        Me.opdLayout.Multiselect = True
        Me.opdLayout.RestoreDirectory = True
        Me.opdLayout.Title = "Abertura de aquivos de Layout"
        '
        'fImportaArquivos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(563, 378)
        Me.Controls.Add(Me.WizardControl1)
        Me.MaximumSize = New System.Drawing.Size(579, 417)
        Me.MinimumSize = New System.Drawing.Size(579, 417)
        Me.Name = "fImportaArquivos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Importação de Arquivos"
        CType(Me.WizardControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.WizardControl1.ResumeLayout(False)
        Me.wpConfiguracao.ResumeLayout(False)
        Me.wpConfiguracao.PerformLayout()
        CType(Me.pnlArquivosRelatorio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlArquivosRelatorio.ResumeLayout(False)
        CType(Me.lbcRelatorios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txFileName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents WizardControl1 As DevExpress.XtraWizard.WizardControl
    Friend WithEvents wziImportacao As DevExpress.XtraWizard.WelcomeWizardPage
    Friend WithEvents wpConfiguracao As DevExpress.XtraWizard.WizardPage
    Friend WithEvents CompletionWizardPage1 As DevExpress.XtraWizard.CompletionWizardPage
    Friend WithEvents txFileName As CSText.CSTextBox
    Friend WithEvents btAbrirArquivo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pnlArquivosRelatorio As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lbcRelatorios As DevExpress.XtraEditors.ImageListBoxControl
    Friend WithEvents lbNomeConsulta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents imgLista As System.Windows.Forms.ImageList
    Friend WithEvents opdLayout As System.Windows.Forms.OpenFileDialog
End Class
