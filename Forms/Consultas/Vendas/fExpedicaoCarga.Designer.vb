Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fExpedicaoCarga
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
        Me.cnsExpedicaoCarga = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'cnsExpedicaoCarga
        '
        Me.cnsExpedicaoCarga.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cnsExpedicaoCarga.ExecutaConsultaF5 = False
        Me.cnsExpedicaoCarga.GroupHeadPageBreak = True
        Me.cnsExpedicaoCarga.Location = New System.Drawing.Point(0, 0)
        Me.cnsExpedicaoCarga.Name = "cnsExpedicaoCarga"
        Me.cnsExpedicaoCarga.PainelConfigLayoutVisivel = False
        Me.cnsExpedicaoCarga.PainelHeight = 110
        Me.cnsExpedicaoCarga.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.cnsExpedicaoCarga.Size = New System.Drawing.Size(667, 473)
        Me.cnsExpedicaoCarga.TabIndex = 1
        Me.cnsExpedicaoCarga.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fExpedicaoCarga
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(667, 473)
        Me.Controls.Add(Me.cnsExpedicaoCarga)
        Me.Name = "fExpedicaoCarga"
        Me.Text = "Expedição de Carga"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.cnsExpedicaoCarga, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cnsExpedicaoCarga As CEOSoftware.ERP.Imprime.ucConsultas
End Class
