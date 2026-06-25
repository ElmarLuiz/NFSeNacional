Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fContasReceber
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
        Me.cnsContasReceber = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'cnsContasReceber
        '
        Me.cnsContasReceber.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cnsContasReceber.GroupHeadPageBreak = False
        Me.cnsContasReceber.Location = New System.Drawing.Point(0, 0)
        Me.cnsContasReceber.MenuVisible = True
        Me.cnsContasReceber.Name = "cnsContasReceber"
        Me.cnsContasReceber.PainelConfigLayoutVisivel = False
        Me.cnsContasReceber.PainelHeight = 90
        Me.cnsContasReceber.PainelVisivel = True
        Me.cnsContasReceber.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.cnsContasReceber.Size = New System.Drawing.Size(659, 422)
        Me.cnsContasReceber.TabIndex = 0
        Me.cnsContasReceber.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fContasReceber
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(659, 422)
        Me.Controls.Add(Me.cnsContasReceber)
        Me.Name = "fContasReceber"
        Me.Text = "Contas a Receber"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.cnsContasReceber, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cnsContasReceber As CEOSoftware.ERP.Imprime.ucConsultas
End Class
