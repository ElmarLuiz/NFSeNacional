<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fCnsPesquisa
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
        Me.ucCnsPesquisa = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'ucCnsPesquisa
        '
        Me.ucCnsPesquisa.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucCnsPesquisa.GroupHeadPageBreak = False
        Me.ucCnsPesquisa.Location = New System.Drawing.Point(0, 0)
        Me.ucCnsPesquisa.Name = "ucCnsPesquisa"
        Me.ucCnsPesquisa.PainelHeight = 110
        Me.ucCnsPesquisa.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.ucCnsPesquisa.Size = New System.Drawing.Size(675, 427)
        Me.ucCnsPesquisa.TabIndex = 1
        Me.ucCnsPesquisa.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fCnsPesquisa
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(675, 427)
        Me.Controls.Add(Me.ucCnsPesquisa)
        Me.Name = "fCnsPesquisa"
        Me.Text = "Consulta de pesquisa"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.ucCnsPesquisa, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ucCnsPesquisa As CEOSoftware.ERP.Imprime.ucConsultas
End Class
