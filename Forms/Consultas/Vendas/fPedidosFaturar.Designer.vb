Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fPedidosFaturar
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
        Me.cnsPedidosFaturar = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'cnsPedidosFaturar
        '
        Me.cnsPedidosFaturar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cnsPedidosFaturar.GroupHeadPageBreak = False
        Me.cnsPedidosFaturar.Location = New System.Drawing.Point(0, 0)
        Me.cnsPedidosFaturar.MenuVisible = True
        Me.cnsPedidosFaturar.Name = "cnsPedidosFaturar"
        Me.cnsPedidosFaturar.PainelConfigLayoutVisivel = False
        Me.cnsPedidosFaturar.PainelHeight = 90
        Me.cnsPedidosFaturar.PainelVisivel = True
        Me.cnsPedidosFaturar.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.cnsPedidosFaturar.Size = New System.Drawing.Size(659, 422)
        Me.cnsPedidosFaturar.TabIndex = 0
        Me.cnsPedidosFaturar.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fPedidosFaturar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(659, 422)
        Me.Controls.Add(Me.cnsPedidosFaturar)
        Me.Name = "fPedidosFaturar"
        Me.Text = "Pedidos a Faturar"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.cnsPedidosFaturar, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cnsPedidosFaturar As CEOSoftware.ERP.Imprime.ucConsultas
End Class
