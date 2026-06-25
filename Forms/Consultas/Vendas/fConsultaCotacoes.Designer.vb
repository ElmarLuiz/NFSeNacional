<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fConsultaCotacoes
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
        Me.ucCnsConsultaCotacoes = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'UcConsultaCotacoes
        '
        Me.ucCnsConsultaCotacoes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucCnsConsultaCotacoes.FecharVisivel = True
        Me.ucCnsConsultaCotacoes.GroupHeadPageBreak = False
        Me.ucCnsConsultaCotacoes.Location = New System.Drawing.Point(0, 0)
        Me.ucCnsConsultaCotacoes.Name = "UcConsultaCotacoes"
        Me.ucCnsConsultaCotacoes.PainelHeight = 72
        Me.ucCnsConsultaCotacoes.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.ucCnsConsultaCotacoes.Size = New System.Drawing.Size(681, 450)
        Me.ucCnsConsultaCotacoes.TabIndex = 0
        Me.ucCnsConsultaCotacoes.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fConsultaCotacoes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(681, 450)
        Me.Controls.Add(Me.ucCnsConsultaCotacoes)
        Me.Name = "fConsultaCotacoes"
        Me.Text = "Consulta Cotações"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.ucCnsConsultaCotacoes, 0)
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents ucCnsConsultaCotacoes As CEOSoftware.ERP.Imprime.ucConsultas
End Class
