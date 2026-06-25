Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fCriticaCirurgia
    Inherits CEOSoftware.ERP.Forms.CSForm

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
        Me.cnsCirurgias = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'cnsCirurgias
        '
        Me.cnsCirurgias.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cnsCirurgias.GroupHeadPageBreak = False
        Me.cnsCirurgias.Location = New System.Drawing.Point(0, 0)
        Me.cnsCirurgias.MenuVisible = True
        Me.cnsCirurgias.Name = "cnsCirurgias"
        Me.cnsCirurgias.PainelConfigLayoutVisivel = False
        Me.cnsCirurgias.PainelHeight = 80
        Me.cnsCirurgias.PainelVisivel = True
        Me.cnsCirurgias.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.cnsCirurgias.Size = New System.Drawing.Size(684, 462)
        Me.cnsCirurgias.TabIndex = 1
        Me.cnsCirurgias.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fCriticaCirurgia
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(684, 462)
        Me.Controls.Add(Me.cnsCirurgias)
        Me.Name = "fCriticaCirurgia"
        Me.Text = "Crítica de Cirurgias"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.cnsCirurgias, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cnsCirurgias As CEOSoftware.ERP.Imprime.ucConsultas
End Class
