<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fCompraCliente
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
        Me.ucCompraCliente = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'ucCompraCliente
        '
        Me.ucCompraCliente.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucCompraCliente.GroupHeadPageBreak = False
        Me.ucCompraCliente.Location = New System.Drawing.Point(0, 0)
        Me.ucCompraCliente.Name = "ucCompraCliente"
        Me.ucCompraCliente.PainelHeight = 110
        Me.ucCompraCliente.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.ucCompraCliente.Size = New System.Drawing.Size(675, 424)
        Me.ucCompraCliente.TabIndex = 0
        Me.ucCompraCliente.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fCompraCliente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(675, 424)
        Me.Controls.Add(Me.ucCompraCliente)
        Me.Name = "fCompraCliente"
        Me.Text = "fCompraCliente"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.ucCompraCliente, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ucCompraCliente As CEOSoftware.ERP.Imprime.ucConsultas
End Class
