<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fDefinirImpressora
    Inherits System.Windows.Forms.Form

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
        Me.cbRelatorio = New CSComboBox.CSComboBox()
        Me.lbRelatório = New System.Windows.Forms.Label()
        Me.cbImpressoras = New CSComboBox.CSComboBox()
        Me.lbImpressora = New System.Windows.Forms.Label()
        Me.btSalvar = New DevExpress.XtraEditors.SimpleButton()
        Me.SuspendLayout()
        '
        'cbRelatorio
        '
        Me.cbRelatorio.AddEmpytItem = False
        Me.cbRelatorio.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.cbRelatorio.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.cbRelatorio.CampoMostrar = ""
        Me.cbRelatorio.CampoRetorno = ""
        Me.cbRelatorio.CampoToolTip = ""
        Me.cbRelatorio.Dados = Nothing
        Me.cbRelatorio.DropDownHeight = 106
        Me.cbRelatorio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbRelatorio.DropDownWidth = 421
        Me.cbRelatorio.EstadoExterior = True
        Me.cbRelatorio.Estados = False
        Me.cbRelatorio.FiltroSQL = ""
        Me.cbRelatorio.HabilitarCodUfIBGE = False
        Me.cbRelatorio.Location = New System.Drawing.Point(12, 25)
        Me.cbRelatorio.Name = "cbRelatorio"
        Me.cbRelatorio.ReadOnlyCS = False
        Me.cbRelatorio.Size = New System.Drawing.Size(421, 21)
        Me.cbRelatorio.Sorted = False
        Me.cbRelatorio.Tabela = ""
        Me.cbRelatorio.TabIndex = 1
        Me.cbRelatorio.TextMostrado = ""
        Me.cbRelatorio.ToolTipErro = ""
        Me.cbRelatorio.ToolTipTexto = ""
        Me.cbRelatorio.ToolTipTitulo = ""
        Me.cbRelatorio.Values = New Object(-1) {}
        '
        'lbRelatório
        '
        Me.lbRelatório.AutoSize = True
        Me.lbRelatório.Location = New System.Drawing.Point(12, 9)
        Me.lbRelatório.Name = "lbRelatório"
        Me.lbRelatório.Size = New System.Drawing.Size(49, 13)
        Me.lbRelatório.TabIndex = 0
        Me.lbRelatório.Text = "Relatório"
        '
        'cbImpressoras
        '
        Me.cbImpressoras.AddEmpytItem = False
        Me.cbImpressoras.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.None
        Me.cbImpressoras.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.None
        Me.cbImpressoras.CampoMostrar = ""
        Me.cbImpressoras.CampoRetorno = ""
        Me.cbImpressoras.CampoToolTip = ""
        Me.cbImpressoras.Dados = Nothing
        Me.cbImpressoras.DropDownHeight = 106
        Me.cbImpressoras.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbImpressoras.DropDownWidth = 421
        Me.cbImpressoras.EstadoExterior = True
        Me.cbImpressoras.Estados = False
        Me.cbImpressoras.FiltroSQL = ""
        Me.cbImpressoras.HabilitarCodUfIBGE = False
        Me.cbImpressoras.Location = New System.Drawing.Point(12, 65)
        Me.cbImpressoras.Name = "cbImpressoras"
        Me.cbImpressoras.ReadOnlyCS = False
        Me.cbImpressoras.Size = New System.Drawing.Size(421, 21)
        Me.cbImpressoras.Sorted = False
        Me.cbImpressoras.Tabela = ""
        Me.cbImpressoras.TabIndex = 3
        Me.cbImpressoras.TextMostrado = ""
        Me.cbImpressoras.ToolTipErro = ""
        Me.cbImpressoras.ToolTipTexto = ""
        Me.cbImpressoras.ToolTipTitulo = ""
        Me.cbImpressoras.Values = New Object(-1) {}
        '
        'lbImpressora
        '
        Me.lbImpressora.AutoSize = True
        Me.lbImpressora.Location = New System.Drawing.Point(12, 49)
        Me.lbImpressora.Name = "lbImpressora"
        Me.lbImpressora.Size = New System.Drawing.Size(58, 13)
        Me.lbImpressora.TabIndex = 2
        Me.lbImpressora.Text = "Impressora"
        '
        'btSalvar
        '
        Me.btSalvar.Image = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoGravar
        Me.btSalvar.Location = New System.Drawing.Point(350, 92)
        Me.btSalvar.Name = "btSalvar"
        Me.btSalvar.Size = New System.Drawing.Size(83, 25)
        Me.btSalvar.TabIndex = 4
        Me.btSalvar.Text = "Salvar"
        '
        'fDefinirImpressora
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(441, 125)
        Me.Controls.Add(Me.btSalvar)
        Me.Controls.Add(Me.cbImpressoras)
        Me.Controls.Add(Me.cbRelatorio)
        Me.Controls.Add(Me.lbRelatório)
        Me.Controls.Add(Me.lbImpressora)
        Me.MaximumSize = New System.Drawing.Size(457, 164)
        Me.MinimumSize = New System.Drawing.Size(457, 164)
        Me.Name = "fDefinirImpressora"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Definir impressora padrão"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cbRelatorio As CSComboBox.CSComboBox
    Friend WithEvents lbRelatório As Windows.Forms.Label
    Friend WithEvents cbImpressoras As CSComboBox.CSComboBox
    Friend WithEvents lbImpressora As Windows.Forms.Label
    Friend WithEvents btSalvar As DevExpress.XtraEditors.SimpleButton
End Class
