<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fConsultaAtendimento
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
        Me.ucCnsAtendimento = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'ucCnsAtendimento
        '
        Me.ucCnsAtendimento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucCnsAtendimento.GroupHeadPageBreak = False
        Me.ucCnsAtendimento.Location = New System.Drawing.Point(0, 0)
        Me.ucCnsAtendimento.Name = "ucCnsAtendimento"
        Me.ucCnsAtendimento.PainelHeight = 110
        Me.ucCnsAtendimento.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.ucCnsAtendimento.Size = New System.Drawing.Size(665, 402)
        Me.ucCnsAtendimento.TabIndex = 0
        Me.ucCnsAtendimento.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fConsultaAtendimento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(665, 402)
        Me.Controls.Add(Me.ucCnsAtendimento)
        Me.Name = "fConsultaAtendimento"
        Me.Text = "Consulta de atendimentos"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ucCnsAtendimento As CEOSoftware.ERP.Imprime.ucConsultas
End Class
