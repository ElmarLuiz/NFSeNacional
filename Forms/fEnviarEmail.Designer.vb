<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fEnviarEmail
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(fEnviarEmail))
        Me.PainelRodape = New DevExpress.XtraEditors.PanelControl()
        Me.PainelRodapeDireita = New DevExpress.XtraEditors.PanelControl()
        Me.btExcluir = New DevExpress.XtraEditors.SimpleButton()
        Me.btIncluirAnexo = New DevExpress.XtraEditors.SimpleButton()
        Me.PainelRodapeEsquerda = New DevExpress.XtraEditors.PanelControl()
        Me.xgAnexos = New DevExpress.XtraGrid.GridControl()
        Me.gvAnexos = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gclNomeArquivo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.ckbEmailCopia = New CSComboBox.CSComboCheckBox()
        Me.lbMensagem = New System.Windows.Forms.Label()
        Me.lbAssunto = New System.Windows.Forms.Label()
        Me.lbEmailComCopia = New System.Windows.Forms.Label()
        Me.lbEmailPara = New System.Windows.Forms.Label()
        Me.lbEmailDe = New System.Windows.Forms.Label()
        Me.txEmailDe = New CSText.CSTextBox()
        Me.txEmailPara = New CSText.CSTextBox()
        Me.txAssunto = New CSText.CSTextBox()
        Me.txMensagem = New CSText.CSMemo()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.Bar2 = New DevExpress.XtraBars.Bar()
        Me.btEnviar = New DevExpress.XtraBars.BarButtonItem()
        Me.btSair = New DevExpress.XtraBars.BarButtonItem()
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        CType(Me.PainelRodape, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PainelRodape.SuspendLayout()
        CType(Me.PainelRodapeDireita, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PainelRodapeDireita.SuspendLayout()
        CType(Me.PainelRodapeEsquerda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PainelRodapeEsquerda.SuspendLayout()
        CType(Me.xgAnexos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvAnexos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PainelRodape
        '
        Me.PainelRodape.Controls.Add(Me.PainelRodapeDireita)
        Me.PainelRodape.Controls.Add(Me.PainelRodapeEsquerda)
        Me.PainelRodape.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PainelRodape.Location = New System.Drawing.Point(0, 362)
        Me.PainelRodape.Name = "PainelRodape"
        Me.PainelRodape.Size = New System.Drawing.Size(587, 153)
        Me.PainelRodape.TabIndex = 1
        '
        'PainelRodapeDireita
        '
        Me.PainelRodapeDireita.Controls.Add(Me.btExcluir)
        Me.PainelRodapeDireita.Controls.Add(Me.btIncluirAnexo)
        Me.PainelRodapeDireita.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PainelRodapeDireita.Location = New System.Drawing.Point(504, 2)
        Me.PainelRodapeDireita.Name = "PainelRodapeDireita"
        Me.PainelRodapeDireita.Size = New System.Drawing.Size(81, 149)
        Me.PainelRodapeDireita.TabIndex = 1
        '
        'btExcluir
        '
        Me.btExcluir.Location = New System.Drawing.Point(6, 31)
        Me.btExcluir.Name = "btExcluir"
        Me.btExcluir.Size = New System.Drawing.Size(70, 22)
        Me.btExcluir.TabIndex = 1
        Me.btExcluir.Text = "&Excluir"
        '
        'btIncluirAnexo
        '
        Me.btIncluirAnexo.Location = New System.Drawing.Point(6, 3)
        Me.btIncluirAnexo.Name = "btIncluirAnexo"
        Me.btIncluirAnexo.Size = New System.Drawing.Size(70, 22)
        Me.btIncluirAnexo.TabIndex = 0
        Me.btIncluirAnexo.Text = "&Incluir"
        '
        'PainelRodapeEsquerda
        '
        Me.PainelRodapeEsquerda.Controls.Add(Me.xgAnexos)
        Me.PainelRodapeEsquerda.Dock = System.Windows.Forms.DockStyle.Left
        Me.PainelRodapeEsquerda.Location = New System.Drawing.Point(2, 2)
        Me.PainelRodapeEsquerda.Name = "PainelRodapeEsquerda"
        Me.PainelRodapeEsquerda.Size = New System.Drawing.Size(502, 149)
        Me.PainelRodapeEsquerda.TabIndex = 0
        '
        'xgAnexos
        '
        Me.xgAnexos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xgAnexos.Location = New System.Drawing.Point(2, 2)
        Me.xgAnexos.MainView = Me.gvAnexos
        Me.xgAnexos.Name = "xgAnexos"
        Me.xgAnexos.Size = New System.Drawing.Size(498, 145)
        Me.xgAnexos.TabIndex = 0
        Me.xgAnexos.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvAnexos})
        '
        'gvAnexos
        '
        Me.gvAnexos.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.gclNomeArquivo})
        Me.gvAnexos.GridControl = Me.xgAnexos
        Me.gvAnexos.GroupPanelText = "Arraste uma coluna para agrupar"
        Me.gvAnexos.HorzScrollStep = 1
        Me.gvAnexos.Name = "gvAnexos"
        Me.gvAnexos.OptionsBehavior.AllowIncrementalSearch = True
        Me.gvAnexos.OptionsBehavior.AutoExpandAllGroups = True
        Me.gvAnexos.OptionsBehavior.Editable = False
        Me.gvAnexos.OptionsView.AutoCalcPreviewLineCount = True
        Me.gvAnexos.OptionsView.ColumnAutoWidth = False
        Me.gvAnexos.OptionsView.EnableAppearanceEvenRow = True
        Me.gvAnexos.OptionsView.EnableAppearanceOddRow = True
        Me.gvAnexos.OptionsView.ShowGroupPanel = False
        Me.gvAnexos.PreviewFieldName = "TextoIteracao"
        Me.gvAnexos.RowHeight = 1
        '
        'gclNomeArquivo
        '
        Me.gclNomeArquivo.Caption = "Arquivo"
        Me.gclNomeArquivo.FieldName = "NomeArquivo"
        Me.gclNomeArquivo.Name = "gclNomeArquivo"
        Me.gclNomeArquivo.Visible = True
        Me.gclNomeArquivo.VisibleIndex = 0
        Me.gclNomeArquivo.Width = 543
        '
        'PanelControl1
        '
        Me.PanelControl1.Controls.Add(Me.ckbEmailCopia)
        Me.PanelControl1.Controls.Add(Me.lbMensagem)
        Me.PanelControl1.Controls.Add(Me.lbAssunto)
        Me.PanelControl1.Controls.Add(Me.lbEmailComCopia)
        Me.PanelControl1.Controls.Add(Me.lbEmailPara)
        Me.PanelControl1.Controls.Add(Me.lbEmailDe)
        Me.PanelControl1.Controls.Add(Me.txEmailDe)
        Me.PanelControl1.Controls.Add(Me.txEmailPara)
        Me.PanelControl1.Controls.Add(Me.txAssunto)
        Me.PanelControl1.Controls.Add(Me.txMensagem)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelControl1.Location = New System.Drawing.Point(0, 24)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(587, 315)
        Me.PanelControl1.TabIndex = 0
        '
        'ckbEmailCopia
        '
        Me.ckbEmailCopia.CampoMostrar = "NomeUsuario"
        Me.ckbEmailCopia.CampoRetorno = "CodUsuario"
        Me.ckbEmailCopia.Estados = False
        Me.ckbEmailCopia.FiltroSQL = ""
        Me.ckbEmailCopia.Location = New System.Drawing.Point(12, 107)
        Me.ckbEmailCopia.Name = "ckbEmailCopia"
        Me.ckbEmailCopia.ReadOnlyCS = False
        Me.ckbEmailCopia.Size = New System.Drawing.Size(563, 20)
        Me.ckbEmailCopia.Sorted = True
        Me.ckbEmailCopia.Tabela = "Usuarios"
        Me.ckbEmailCopia.TabIndex = 10
        Me.ckbEmailCopia.TextMostrado = ""
        '
        'lbMensagem
        '
        Me.lbMensagem.AutoSize = True
        Me.lbMensagem.Location = New System.Drawing.Point(12, 173)
        Me.lbMensagem.Name = "lbMensagem"
        Me.lbMensagem.Size = New System.Drawing.Size(62, 13)
        Me.lbMensagem.TabIndex = 8
        Me.lbMensagem.Tag = ""
        Me.lbMensagem.Text = "Mensagem:"
        '
        'lbAssunto
        '
        Me.lbAssunto.AutoSize = True
        Me.lbAssunto.Location = New System.Drawing.Point(12, 130)
        Me.lbAssunto.Name = "lbAssunto"
        Me.lbAssunto.Size = New System.Drawing.Size(50, 13)
        Me.lbAssunto.TabIndex = 6
        Me.lbAssunto.Text = "Assunto:"
        '
        'lbEmailComCopia
        '
        Me.lbEmailComCopia.AutoSize = True
        Me.lbEmailComCopia.Location = New System.Drawing.Point(12, 91)
        Me.lbEmailComCopia.Name = "lbEmailComCopia"
        Me.lbEmailComCopia.Size = New System.Drawing.Size(29, 13)
        Me.lbEmailComCopia.TabIndex = 4
        Me.lbEmailComCopia.Text = "C/C:"
        '
        'lbEmailPara
        '
        Me.lbEmailPara.AutoSize = True
        Me.lbEmailPara.Location = New System.Drawing.Point(12, 50)
        Me.lbEmailPara.Name = "lbEmailPara"
        Me.lbEmailPara.Size = New System.Drawing.Size(33, 13)
        Me.lbEmailPara.TabIndex = 2
        Me.lbEmailPara.Text = "Para:"
        '
        'lbEmailDe
        '
        Me.lbEmailDe.AutoSize = True
        Me.lbEmailDe.Location = New System.Drawing.Point(9, 9)
        Me.lbEmailDe.Name = "lbEmailDe"
        Me.lbEmailDe.Size = New System.Drawing.Size(24, 13)
        Me.lbEmailDe.TabIndex = 0
        Me.lbEmailDe.Text = "De:"
        '
        'txEmailDe
        '
        Me.txEmailDe.Alinhamento = System.Windows.Forms.HorizontalAlignment.Left
        Me.txEmailDe.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
        Me.txEmailDe.CampoRetorno = ""
        Me.txEmailDe.Configuracao = Nothing
        Me.txEmailDe.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txEmailDe.Decimais = CType(0, Byte)
        Me.txEmailDe.FiltroGrid = ""
        Me.txEmailDe.FiltroSQL = ""
        Me.txEmailDe.Location = New System.Drawing.Point(12, 25)
        Me.txEmailDe.ManterFocu = CType(0, Byte)
        Me.txEmailDe.Mascara = ""
        Me.txEmailDe.MaxNumero = 0
        Me.txEmailDe.MensagemPadrao = ""
        Me.txEmailDe.MinNumero = 0
        Me.txEmailDe.MostrarCalculadora = False
        Me.txEmailDe.Name = "txEmailDe"
        Me.txEmailDe.NomeTabela = ""
        Me.txEmailDe.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txEmailDe.ReadOnlyCS = False
        Me.txEmailDe.ReadOnlyMensagem = True
        Me.txEmailDe.Size = New System.Drawing.Size(563, 21)
        Me.txEmailDe.SomenteNumero = False
        Me.txEmailDe.TabIndex = 1
        Me.txEmailDe.Tag = "EmailDe"
        Me.txEmailDe.TextInvalido = False
        Me.txEmailDe.TipoCampo = CSText.CSTextBox.csTipoCampo.Texto
        Me.txEmailDe.ToolTipErro = ""
        Me.txEmailDe.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txEmailDe.ToolTipText = ""
        Me.txEmailDe.ToolTipTitle = "Atenção"
        '
        'txEmailPara
        '
        Me.txEmailPara.Alinhamento = System.Windows.Forms.HorizontalAlignment.Left
        Me.txEmailPara.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
        Me.txEmailPara.CampoRetorno = ""
        Me.txEmailPara.Configuracao = Nothing
        Me.txEmailPara.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txEmailPara.Decimais = CType(0, Byte)
        Me.txEmailPara.FiltroGrid = ""
        Me.txEmailPara.FiltroSQL = ""
        Me.txEmailPara.Location = New System.Drawing.Point(12, 66)
        Me.txEmailPara.ManterFocu = CType(0, Byte)
        Me.txEmailPara.Mascara = ""
        Me.txEmailPara.MaxNumero = 0
        Me.txEmailPara.MensagemPadrao = ""
        Me.txEmailPara.MinNumero = 0
        Me.txEmailPara.MostrarCalculadora = False
        Me.txEmailPara.Name = "txEmailPara"
        Me.txEmailPara.NomeTabela = ""
        Me.txEmailPara.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txEmailPara.ReadOnlyCS = False
        Me.txEmailPara.ReadOnlyMensagem = True
        Me.txEmailPara.Size = New System.Drawing.Size(563, 21)
        Me.txEmailPara.SomenteNumero = False
        Me.txEmailPara.TabIndex = 3
        Me.txEmailPara.Tag = "EmailPara"
        Me.txEmailPara.TextInvalido = False
        Me.txEmailPara.TipoCampo = CSText.CSTextBox.csTipoCampo.Texto
        Me.txEmailPara.ToolTipErro = ""
        Me.txEmailPara.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txEmailPara.ToolTipText = ""
        Me.txEmailPara.ToolTipTitle = "Atenção"
        '
        'txAssunto
        '
        Me.txAssunto.Alinhamento = System.Windows.Forms.HorizontalAlignment.Left
        Me.txAssunto.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
        Me.txAssunto.CampoRetorno = ""
        Me.txAssunto.Configuracao = Nothing
        Me.txAssunto.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txAssunto.Decimais = CType(0, Byte)
        Me.txAssunto.FiltroGrid = ""
        Me.txAssunto.FiltroSQL = ""
        Me.txAssunto.Location = New System.Drawing.Point(12, 147)
        Me.txAssunto.ManterFocu = CType(0, Byte)
        Me.txAssunto.Mascara = ""
        Me.txAssunto.MaxNumero = 0
        Me.txAssunto.MensagemPadrao = ""
        Me.txAssunto.MinNumero = 0
        Me.txAssunto.MostrarCalculadora = False
        Me.txAssunto.Name = "txAssunto"
        Me.txAssunto.NomeTabela = ""
        Me.txAssunto.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txAssunto.ReadOnlyCS = False
        Me.txAssunto.ReadOnlyMensagem = True
        Me.txAssunto.Size = New System.Drawing.Size(563, 21)
        Me.txAssunto.SomenteNumero = False
        Me.txAssunto.TabIndex = 7
        Me.txAssunto.Tag = "Assunto"
        Me.txAssunto.TextInvalido = False
        Me.txAssunto.TipoCampo = CSText.CSTextBox.csTipoCampo.Texto
        Me.txAssunto.ToolTipErro = ""
        Me.txAssunto.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txAssunto.ToolTipText = ""
        Me.txAssunto.ToolTipTitle = "Atenção"
        '
        'txMensagem
        '
        Me.txMensagem.Alinhamento = System.Windows.Forms.HorizontalAlignment.Left
        Me.txMensagem.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
        Me.txMensagem.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txMensagem.Location = New System.Drawing.Point(12, 189)
        Me.txMensagem.Name = "txMensagem"
        Me.txMensagem.ReadOnlyCS = False
        Me.txMensagem.ReadOnlyMensagem = True
        Me.txMensagem.Size = New System.Drawing.Size(563, 116)
        Me.txMensagem.TabIndex = 9
        Me.txMensagem.Tag = "Mensagem"
        Me.txMensagem.ToolTipTitle = "Atenção"
        '
        'BarManager1
        '
        Me.BarManager1.Bars.AddRange(New DevExpress.XtraBars.Bar() {Me.Bar2})
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.btEnviar, Me.btSair})
        Me.BarManager1.MainMenu = Me.Bar2
        Me.BarManager1.MaxItemId = 3
        '
        'Bar2
        '
        Me.Bar2.BarName = "Main menu"
        Me.Bar2.DockCol = 0
        Me.Bar2.DockRow = 0
        Me.Bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top
        Me.Bar2.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btEnviar, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btSair, "", True, True, True, 0, Nothing, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)})
        Me.Bar2.OptionsBar.AllowQuickCustomization = False
        Me.Bar2.OptionsBar.DisableCustomization = True
        Me.Bar2.OptionsBar.DrawDragBorder = False
        Me.Bar2.OptionsBar.UseWholeRow = True
        Me.Bar2.Text = "Main menu"
        '
        'btEnviar
        '
        Me.btEnviar.Caption = "&Enviar "
        Me.btEnviar.Id = 0
        Me.btEnviar.LargeGlyph = CType(resources.GetObject("btEnviar.LargeGlyph"), System.Drawing.Image)
        Me.btEnviar.Name = "btEnviar"
        '
        'btSair
        '
        Me.btSair.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right
        Me.btSair.Caption = "&Sair"
        Me.btSair.Id = 2
        Me.btSair.Name = "btSair"
        '
        'fEnviarEmail
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(587, 515)
        Me.Controls.Add(Me.PanelControl1)
        Me.Controls.Add(Me.PainelRodape)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Name = "fEnviarEmail"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Enviar relatório por e-mail"
        CType(Me.PainelRodape, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PainelRodape.ResumeLayout(False)
        CType(Me.PainelRodapeDireita, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PainelRodapeDireita.ResumeLayout(False)
        CType(Me.PainelRodapeEsquerda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PainelRodapeEsquerda.ResumeLayout(False)
        CType(Me.xgAnexos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvAnexos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        Me.PanelControl1.PerformLayout()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PainelRodape As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PainelRodapeEsquerda As DevExpress.XtraEditors.PanelControl
    Friend WithEvents xgAnexos As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvAnexos As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gclNomeArquivo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents PainelRodapeDireita As DevExpress.XtraEditors.PanelControl
    Friend WithEvents btExcluir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btIncluirAnexo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents txMensagem As CSText.CSMemo
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents Bar2 As DevExpress.XtraBars.Bar
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents btEnviar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btSair As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents lbEmailDe As System.Windows.Forms.Label
    Friend WithEvents txEmailDe As CSText.CSTextBox
    Friend WithEvents txEmailPara As CSText.CSTextBox
    Friend WithEvents txAssunto As CSText.CSTextBox
    Friend WithEvents lbEmailPara As System.Windows.Forms.Label
    Friend WithEvents lbEmailComCopia As System.Windows.Forms.Label
    Friend WithEvents lbAssunto As System.Windows.Forms.Label
    Friend WithEvents lbMensagem As System.Windows.Forms.Label
    Friend WithEvents ckbEmailCopia As CSComboBox.CSComboCheckBox
End Class
