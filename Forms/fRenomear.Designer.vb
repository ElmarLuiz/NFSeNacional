<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fRenomear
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
        Me.txNomeNovo = New CSText.CSTextBox()
        Me.btExecutar = New DevExpress.XtraEditors.SimpleButton()
        Me.lbNomeComponente = New System.Windows.Forms.Label()
        Me.lbNovoNome = New System.Windows.Forms.Label()
        Me.lbNomeAtual = New System.Windows.Forms.Label()
        CType(Me.txNomeNovo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txNomeNovo
        '
        Me.txNomeNovo.AutoCompletSource = Nothing
        Me.txNomeNovo.BuscarValor = Nothing
        Me.txNomeNovo.Configuracao = Nothing
        Me.txNomeNovo.CorFocus = System.Drawing.Color.LemonChiffon
        Me.txNomeNovo.Dados = Nothing
        Me.txNomeNovo.Decimais = CType(0, Byte)
        Me.txNomeNovo.EnterMoveNextControl = True
        Me.txNomeNovo.ExecutarBuscarTextChange = True
        Me.txNomeNovo.ExibeTouch = True
        Me.txNomeNovo.ListaModelo = Nothing
        Me.txNomeNovo.Location = New System.Drawing.Point(12, 62)
        Me.txNomeNovo.ManterFocu = CType(0, Byte)
        Me.txNomeNovo.MaxLength = "0"
        Me.txNomeNovo.Modelo = Nothing
        Me.txNomeNovo.MostrarDataVazia = False
        Me.txNomeNovo.Name = "txNomeNovo"
        Me.txNomeNovo.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txNomeNovo.Properties.Appearance.ForeColor = System.Drawing.Color.LightGray
        Me.txNomeNovo.Properties.Appearance.Options.UseForeColor = True
        Me.txNomeNovo.Properties.Mask.ShowPlaceHolders = False
        Me.txNomeNovo.Size = New System.Drawing.Size(250, 20)
        Me.txNomeNovo.TabIndex = 1
        Me.txNomeNovo.TextInvalido = False
        Me.txNomeNovo.ToolTipErro = Nothing
        Me.txNomeNovo.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        '
        'btExecutar
        '
        Me.btExecutar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btExecutar.Image = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgRenomear
        Me.btExecutar.Location = New System.Drawing.Point(179, 88)
        Me.btExecutar.Name = "btExecutar"
        Me.btExecutar.Size = New System.Drawing.Size(83, 25)
        Me.btExecutar.TabIndex = 4
        Me.btExecutar.Text = "Renomear"
        '
        'lbNomeComponente
        '
        Me.lbNomeComponente.AutoSize = True
        Me.lbNomeComponente.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lbNomeComponente.Location = New System.Drawing.Point(12, 9)
        Me.lbNomeComponente.Name = "lbNomeComponente"
        Me.lbNomeComponente.Size = New System.Drawing.Size(74, 13)
        Me.lbNomeComponente.TabIndex = 5
        Me.lbNomeComponente.Text = "Nome atual:"
        '
        'lbNovoNome
        '
        Me.lbNovoNome.AutoSize = True
        Me.lbNovoNome.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lbNovoNome.Location = New System.Drawing.Point(12, 46)
        Me.lbNovoNome.Name = "lbNovoNome"
        Me.lbNovoNome.Size = New System.Drawing.Size(73, 13)
        Me.lbNovoNome.TabIndex = 6
        Me.lbNovoNome.Text = "Novo Nome:"
        '
        'lbNomeAtual
        '
        Me.lbNomeAtual.Font = New System.Drawing.Font("Tahoma", 8.25!)
        Me.lbNomeAtual.Location = New System.Drawing.Point(12, 22)
        Me.lbNomeAtual.Name = "lbNomeAtual"
        Me.lbNomeAtual.Size = New System.Drawing.Size(249, 13)
        Me.lbNomeAtual.TabIndex = 7
        '
        'fRenomear
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.ClientSize = New System.Drawing.Size(274, 141)
        Me.Controls.Add(Me.lbNomeAtual)
        Me.Controls.Add(Me.lbNovoNome)
        Me.Controls.Add(Me.lbNomeComponente)
        Me.Controls.Add(Me.btExecutar)
        Me.Controls.Add(Me.txNomeNovo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "fRenomear"
        Me.Text = "Layout"
        Me.Controls.SetChildIndex(Me.txNomeNovo, 0)
        Me.Controls.SetChildIndex(Me.btExecutar, 0)
        Me.Controls.SetChildIndex(Me.lbNomeComponente, 0)
        Me.Controls.SetChildIndex(Me.lbNovoNome, 0)
        Me.Controls.SetChildIndex(Me.lbNomeAtual, 0)
        CType(Me.txNomeNovo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txNomeNovo As CSText.CSTextBox
    Friend WithEvents btExecutar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents lbNomeComponente As System.Windows.Forms.Label
    Friend WithEvents lbNovoNome As System.Windows.Forms.Label
    Friend WithEvents lbNomeAtual As System.Windows.Forms.Label

End Class
