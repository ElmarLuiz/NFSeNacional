<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fExportarConsulta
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(fExportarConsulta))
        Me.wziExportar = New DevExpress.XtraWizard.WizardControl()
        Me.wpInicio = New DevExpress.XtraWizard.WelcomeWizardPage()
        Me.wpConfiguracao = New DevExpress.XtraWizard.WizardPage()
        Me.pnlArquivosFiltro = New DevExpress.XtraEditors.GroupControl()
        Me.lbcFiltro = New DevExpress.XtraEditors.ImageListBoxControl()
        Me.imgLista = New System.Windows.Forms.ImageList(Me.components)
        Me.lbFileName = New DevExpress.XtraEditors.LabelControl()
        Me.pnlArquivosRelatorio = New DevExpress.XtraEditors.GroupControl()
        Me.lbcRelatorios = New DevExpress.XtraEditors.ImageListBoxControl()
        Me.pnlArquivosLayout = New DevExpress.XtraEditors.GroupControl()
        Me.lbcLayouts = New DevExpress.XtraEditors.ImageListBoxControl()
        Me.lbNomeConsulta = New DevExpress.XtraEditors.LabelControl()
        Me.lbNomeConsulta1 = New DevExpress.XtraEditors.LabelControl()
        Me.txFileName = New CSText.CSTextBox()
        Me.btAbrirArquivo = New DevExpress.XtraEditors.SimpleButton()
        Me.wpFim = New DevExpress.XtraWizard.CompletionWizardPage()
        Me.fbdDiretorio = New System.Windows.Forms.FolderBrowserDialog()
        CType(Me.wziExportar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.wziExportar.SuspendLayout()
        Me.wpConfiguracao.SuspendLayout()
        CType(Me.pnlArquivosFiltro, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlArquivosFiltro.SuspendLayout()
        CType(Me.lbcFiltro, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pnlArquivosRelatorio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlArquivosRelatorio.SuspendLayout()
        CType(Me.lbcRelatorios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pnlArquivosLayout, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlArquivosLayout.SuspendLayout()
        CType(Me.lbcLayouts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txFileName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'wziExportar
        '
        Me.wziExportar.Controls.Add(Me.wpInicio)
        Me.wziExportar.Controls.Add(Me.wpConfiguracao)
        Me.wziExportar.Controls.Add(Me.wpFim)
        Me.wziExportar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.wziExportar.FinishText = "&Concluir"
        Me.wziExportar.Location = New System.Drawing.Point(0, 0)
        Me.wziExportar.Name = "wziExportar"
        Me.wziExportar.NextText = "&Próximo >"
        Me.wziExportar.Pages.AddRange(New DevExpress.XtraWizard.BaseWizardPage() {Me.wpInicio, Me.wpConfiguracao, Me.wpFim})
        Me.wziExportar.PreviousText = "< &Voltar"
        Me.wziExportar.Size = New System.Drawing.Size(563, 378)
        Me.wziExportar.Text = "Exportação de Consultas"
        '
        'wpInicio
        '
        Me.wpInicio.IntroductionText = "Este processo irá auxiliá-lo na na exportação da consulta"
        Me.wpInicio.Name = "wpInicio"
        Me.wpInicio.ProceedText = "Pra continuar clique em Próximo"
        Me.wpInicio.Size = New System.Drawing.Size(346, 222)
        Me.wpInicio.Text = "Exportação de consultas para arquivos"
        '
        'wpConfiguracao
        '
        Me.wpConfiguracao.Controls.Add(Me.pnlArquivosFiltro)
        Me.wpConfiguracao.Controls.Add(Me.lbFileName)
        Me.wpConfiguracao.Controls.Add(Me.pnlArquivosRelatorio)
        Me.wpConfiguracao.Controls.Add(Me.pnlArquivosLayout)
        Me.wpConfiguracao.Controls.Add(Me.lbNomeConsulta)
        Me.wpConfiguracao.Controls.Add(Me.lbNomeConsulta1)
        Me.wpConfiguracao.Controls.Add(Me.txFileName)
        Me.wpConfiguracao.Controls.Add(Me.btAbrirArquivo)
        Me.wpConfiguracao.DescriptionText = "Escolha o local onde serão gravados os arquivos"
        Me.wpConfiguracao.Name = "wpConfiguracao"
        Me.wpConfiguracao.Size = New System.Drawing.Size(531, 233)
        Me.wpConfiguracao.Text = "Configuração da exportação"
        '
        'pnlArquivosFiltro
        '
        Me.pnlArquivosFiltro.Controls.Add(Me.lbcFiltro)
        Me.pnlArquivosFiltro.Location = New System.Drawing.Point(178, 68)
        Me.pnlArquivosFiltro.Name = "pnlArquivosFiltro"
        Me.pnlArquivosFiltro.Size = New System.Drawing.Size(173, 165)
        Me.pnlArquivosFiltro.TabIndex = 9
        Me.pnlArquivosFiltro.Text = "Arquivos de Filtro"
        '
        'lbcFiltro
        '
        Me.lbcFiltro.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbcFiltro.ImageList = Me.imgLista
        Me.lbcFiltro.Location = New System.Drawing.Point(2, 20)
        Me.lbcFiltro.Name = "lbcFiltro"
        Me.lbcFiltro.Size = New System.Drawing.Size(169, 143)
        Me.lbcFiltro.TabIndex = 6
        '
        'imgLista
        '
        Me.imgLista.ImageStream = CType(resources.GetObject("imgLista.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imgLista.TransparentColor = System.Drawing.Color.Transparent
        Me.imgLista.Images.SetKeyName(0, "imgReportFile.png")
        Me.imgLista.Images.SetKeyName(1, "imgXMLFile.png")
        Me.imgLista.Images.SetKeyName(2, "imgFilter48_48.png")
        '
        'lbFileName
        '
        Me.lbFileName.Location = New System.Drawing.Point(3, 3)
        Me.lbFileName.Name = "lbFileName"
        Me.lbFileName.Size = New System.Drawing.Size(151, 13)
        Me.lbFileName.TabIndex = 10
        Me.lbFileName.Text = "Local de gravação dos arquivos"
        '
        'pnlArquivosRelatorio
        '
        Me.pnlArquivosRelatorio.Controls.Add(Me.lbcRelatorios)
        Me.pnlArquivosRelatorio.Location = New System.Drawing.Point(357, 65)
        Me.pnlArquivosRelatorio.Name = "pnlArquivosRelatorio"
        Me.pnlArquivosRelatorio.Size = New System.Drawing.Size(171, 165)
        Me.pnlArquivosRelatorio.TabIndex = 8
        Me.pnlArquivosRelatorio.Text = "Arquivos de Relatório"
        '
        'lbcRelatorios
        '
        Me.lbcRelatorios.Cursor = System.Windows.Forms.Cursors.Default
        Me.lbcRelatorios.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lbcRelatorios.ImageList = Me.imgLista
        Me.lbcRelatorios.Location = New System.Drawing.Point(2, 20)
        Me.lbcRelatorios.Name = "lbcRelatorios"
        Me.lbcRelatorios.Size = New System.Drawing.Size(167, 143)
        Me.lbcRelatorios.TabIndex = 6
        '
        'pnlArquivosLayout
        '
        Me.pnlArquivosLayout.Controls.Add(Me.lbcLayouts)
        Me.pnlArquivosLayout.Location = New System.Drawing.Point(3, 68)
        Me.pnlArquivosLayout.Name = "pnlArquivosLayout"
        Me.pnlArquivosLayout.Size = New System.Drawing.Size(169, 165)
        Me.pnlArquivosLayout.TabIndex = 7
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
        'lbNomeConsulta
        '
        Me.lbNomeConsulta.Location = New System.Drawing.Point(112, 49)
        Me.lbNomeConsulta.Name = "lbNomeConsulta"
        Me.lbNomeConsulta.Size = New System.Drawing.Size(12, 13)
        Me.lbNomeConsulta.TabIndex = 6
        Me.lbNomeConsulta.Text = "..."
        '
        'lbNomeConsulta1
        '
        Me.lbNomeConsulta1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNomeConsulta1.Appearance.Options.UseFont = True
        Me.lbNomeConsulta1.Location = New System.Drawing.Point(3, 49)
        Me.lbNomeConsulta1.Name = "lbNomeConsulta1"
        Me.lbNomeConsulta1.Size = New System.Drawing.Size(103, 13)
        Me.lbNomeConsulta1.TabIndex = 5
        Me.lbNomeConsulta1.Text = "Nome da consulta:"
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
        Me.txFileName.Size = New System.Drawing.Size(496, 20)
        Me.txFileName.TabIndex = 4
        Me.txFileName.TabStop = False
        Me.txFileName.TextInvalido = False
        Me.txFileName.TipoCampo = CSText.CSTextBox.csTipoCampo.Texto
        Me.txFileName.ToolTipErro = Nothing
        Me.txFileName.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txFileName.ToolTipTitle = "Atenção"
        '
        'btAbrirArquivo
        '
        Me.btAbrirArquivo.Image = CType(resources.GetObject("btAbrirArquivo.Image"), System.Drawing.Image)
        Me.btAbrirArquivo.Location = New System.Drawing.Point(505, 22)
        Me.btAbrirArquivo.Name = "btAbrirArquivo"
        Me.btAbrirArquivo.Size = New System.Drawing.Size(23, 23)
        Me.btAbrirArquivo.TabIndex = 3
        '
        'wpFim
        '
        Me.wpFim.FinishText = "Finalização do processo de gravação de arquivos em disco."
        Me.wpFim.Name = "wpFim"
        Me.wpFim.ProceedText = "Para finalizar o processo clique em Concluir"
        Me.wpFim.Size = New System.Drawing.Size(346, 245)
        Me.wpFim.Text = "Wizzard Completo"
        '
        'fExportarConsulta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(563, 378)
        Me.Controls.Add(Me.wziExportar)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(579, 417)
        Me.MinimumSize = New System.Drawing.Size(579, 416)
        Me.Name = "fExportarConsulta"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Exportar consultas"
        CType(Me.wziExportar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.wziExportar.ResumeLayout(False)
        Me.wpConfiguracao.ResumeLayout(False)
        Me.wpConfiguracao.PerformLayout()
        CType(Me.pnlArquivosFiltro, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlArquivosFiltro.ResumeLayout(False)
        CType(Me.lbcFiltro, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pnlArquivosRelatorio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlArquivosRelatorio.ResumeLayout(False)
        CType(Me.lbcRelatorios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pnlArquivosLayout, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlArquivosLayout.ResumeLayout(False)
        CType(Me.lbcLayouts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txFileName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents wziExportar As DevExpress.XtraWizard.WizardControl
    Friend WithEvents wpInicio As DevExpress.XtraWizard.WelcomeWizardPage
    Friend WithEvents wpConfiguracao As DevExpress.XtraWizard.WizardPage
    Friend WithEvents wpFim As DevExpress.XtraWizard.CompletionWizardPage
    Friend WithEvents txFileName As CSText.CSTextBox
    Friend WithEvents btAbrirArquivo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents fbdDiretorio As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents lbNomeConsulta As DevExpress.XtraEditors.LabelControl
    Friend WithEvents lbNomeConsulta1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents pnlArquivosRelatorio As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lbcRelatorios As DevExpress.XtraEditors.ImageListBoxControl
    Friend WithEvents pnlArquivosLayout As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lbcLayouts As DevExpress.XtraEditors.ImageListBoxControl
    Friend WithEvents imgLista As System.Windows.Forms.ImageList
    Friend WithEvents lbFileName As DevExpress.XtraEditors.LabelControl
    Friend WithEvents pnlArquivosFiltro As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lbcFiltro As DevExpress.XtraEditors.ImageListBoxControl
End Class
