<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fRequisicaoCompras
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
        Me.cnsRequisicaoCompras = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'cnsRequisicaoCompras
        '
        Me.cnsRequisicaoCompras.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cnsRequisicaoCompras.GroupHeadPageBreak = False
        Me.cnsRequisicaoCompras.Location = New System.Drawing.Point(0, 0)
        Me.cnsRequisicaoCompras.Name = "cnsRequisicaoCompras"
        Me.cnsRequisicaoCompras.PainelHeight = 110
        Me.cnsRequisicaoCompras.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.cnsRequisicaoCompras.Size = New System.Drawing.Size(701, 422)
        Me.cnsRequisicaoCompras.TabIndex = 1
        Me.cnsRequisicaoCompras.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fRequisicaoCompras
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(701, 422)
        Me.Controls.Add(Me.cnsRequisicaoCompras)
        Me.Name = "fRequisicaoCompras"
        Me.Text = "Requisição de Compras"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.cnsRequisicaoCompras, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cnsRequisicaoCompras As CEOSoftware.ERP.Imprime.ucConsultas
End Class
