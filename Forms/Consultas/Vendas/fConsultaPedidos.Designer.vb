<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fConsultaPedidos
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
        Me.ucConsultaPedidos = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'ucConsultaPedidos
        '
        Me.ucConsultaPedidos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucConsultaPedidos.GroupHeadPageBreak = False
        Me.ucConsultaPedidos.Location = New System.Drawing.Point(0, 0)
        Me.ucConsultaPedidos.Name = "ucConsultaPedidos"
        Me.ucConsultaPedidos.PainelHeight = 110
        Me.ucConsultaPedidos.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.ucConsultaPedidos.Size = New System.Drawing.Size(622, 444)
        Me.ucConsultaPedidos.TabIndex = 1
        Me.ucConsultaPedidos.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fConsultaPedidos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(622, 444)
        Me.Controls.Add(Me.ucConsultaPedidos)
        Me.Name = "fConsultaPedidos"
        Me.Text = "fConsultaPedidos"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.ucConsultaPedidos, 0)
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents ucConsultaPedidos As CEOSoftware.ERP.Imprime.ucConsultas
End Class
