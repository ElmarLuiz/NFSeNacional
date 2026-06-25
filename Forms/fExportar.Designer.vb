<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fExportar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(fExportar))
        Me.gcFormatoArquivo = New DevExpress.XtraEditors.GroupControl()
        Me.opFormato = New DevExpress.XtraEditors.RadioGroup()
        Me.txArquivo = New CSText.CSTextBox()
        Me.lbArquivo = New System.Windows.Forms.Label()
        Me.btSair = New DevExpress.XtraEditors.SimpleButton()
        Me.btExportar = New DevExpress.XtraEditors.SimpleButton()
        Me.woSalvarArquivo = New System.Windows.Forms.SaveFileDialog()
        CType(Me.gcFormatoArquivo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcFormatoArquivo.SuspendLayout()
        CType(Me.opFormato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'gcFormatoArquivo
        '
        Me.gcFormatoArquivo.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gcFormatoArquivo.AppearanceCaption.Options.UseFont = True
        Me.gcFormatoArquivo.Controls.Add(Me.opFormato)
        Me.gcFormatoArquivo.Location = New System.Drawing.Point(7, 7)
        Me.gcFormatoArquivo.Name = "gcFormatoArquivo"
        Me.gcFormatoArquivo.Size = New System.Drawing.Size(284, 80)
        Me.gcFormatoArquivo.TabIndex = 0
        Me.gcFormatoArquivo.Text = "Formato do Arquivo"
        '
        'opFormato
        '
        Me.opFormato.Dock = System.Windows.Forms.DockStyle.Fill
        Me.opFormato.EditValue = "PDF"
        Me.opFormato.Location = New System.Drawing.Point(2, 22)
        Me.opFormato.Name = "opFormato"
        Me.opFormato.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.opFormato.Properties.Appearance.Options.UseBackColor = True
        Me.opFormato.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem("PDF", "Arquivo PDF"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Html", "Arquivo Html"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Excel", "Arquivo Excel"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Word", "Arquivo Word")})
        Me.opFormato.Size = New System.Drawing.Size(280, 56)
        Me.opFormato.TabIndex = 0
        '
        'txArquivo
        '
        Me.txArquivo.Alinhamento = System.Windows.Forms.HorizontalAlignment.Left
        Me.txArquivo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Default
        Me.txArquivo.CampoRetorno = ""
        Me.txArquivo.Configuracao = Nothing
        Me.txArquivo.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txArquivo.Decimais = CType(0, Byte)
        Me.txArquivo.FiltroGrid = ""
        Me.txArquivo.FiltroSQL = ""
        Me.txArquivo.Location = New System.Drawing.Point(7, 126)
        Me.txArquivo.ManterFocu = CType(0, Byte)
        Me.txArquivo.Mascara = ""
        Me.txArquivo.MaxNumero = 0
        Me.txArquivo.MensagemPadrao = ""
        Me.txArquivo.MinNumero = 0
        Me.txArquivo.MostrarCalculadora = False
        Me.txArquivo.Name = "txArquivo"
        Me.txArquivo.NomeTabela = ""
        Me.txArquivo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txArquivo.ReadOnlyCS = False
        Me.txArquivo.ReadOnlyMensagem = True
        Me.txArquivo.Size = New System.Drawing.Size(514, 21)
        Me.txArquivo.SomenteNumero = False
        Me.txArquivo.TabIndex = 3
        Me.txArquivo.Tag = "Arquivo"
        Me.txArquivo.TextInvalido = False
        Me.txArquivo.TipoCampo = CSText.CSTextBox.csTipoCampo.Texto
        Me.txArquivo.ToolTipErro = ""
        Me.txArquivo.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.txArquivo.ToolTipText = "Informe o diretório com o nome do arquivo a ser gerado."
        Me.txArquivo.ToolTipTitle = "Atenção"
        '
        'lbArquivo
        '
        Me.lbArquivo.AutoSize = True
        Me.lbArquivo.Location = New System.Drawing.Point(6, 109)
        Me.lbArquivo.Name = "lbArquivo"
        Me.lbArquivo.Size = New System.Drawing.Size(108, 13)
        Me.lbArquivo.TabIndex = 5
        Me.lbArquivo.Text = "Arquivo a ser gerado"
        '
        'btSair
        '
        Me.btSair.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.btSair.Location = New System.Drawing.Point(446, 7)
        Me.btSair.Name = "btSair"
        Me.btSair.Size = New System.Drawing.Size(75, 54)
        Me.btSair.TabIndex = 2
        Me.btSair.Text = "&Sair"
        '
        'btExportar
        '
        Me.btExportar.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.btExportar.Location = New System.Drawing.Point(365, 7)
        Me.btExportar.Name = "btExportar"
        Me.btExportar.Size = New System.Drawing.Size(75, 54)
        Me.btExportar.TabIndex = 1
        Me.btExportar.Text = "E&xportar"
        '
        'woSalvarArquivo
        '
        Me.woSalvarArquivo.RestoreDirectory = True
        Me.woSalvarArquivo.Title = "Selecione o local para a gravação do arquivo"
        '
        'fExportar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(528, 158)
        Me.Controls.Add(Me.lbArquivo)
        Me.Controls.Add(Me.txArquivo)
        Me.Controls.Add(Me.btSair)
        Me.Controls.Add(Me.btExportar)
        Me.Controls.Add(Me.gcFormatoArquivo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.MaximizeBox = False
        Me.Name = "fExportar"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Exportação de Relatórios"
        CType(Me.gcFormatoArquivo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcFormatoArquivo.ResumeLayout(False)
        CType(Me.opFormato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gcFormatoArquivo As DevExpress.XtraEditors.GroupControl
    Friend WithEvents opFormato As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents btExportar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btSair As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents txArquivo As CSText.CSTextBox
    Friend WithEvents lbArquivo As System.Windows.Forms.Label
    Friend WithEvents woSalvarArquivo As System.Windows.Forms.SaveFileDialog
End Class
