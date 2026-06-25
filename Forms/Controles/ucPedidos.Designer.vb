<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucPedidos
    Inherits DevExpress.XtraEditors.XtraUserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.ucConsultaPedidos.ExibirPainelAgrupamento = False
        Me.ucConsultaPedidos.ExibirPainelFiltro = False
        Me.ucConsultaPedidos.ExibirRodapeGrid = False
        Me.ucConsultaPedidos.ExibirTituloGrid = False
        Me.ucConsultaPedidos.FecharVisivel = False
        Me.ucConsultaPedidos.GroupHeadPageBreak = False
        Me.ucConsultaPedidos.Location = New System.Drawing.Point(0, 0)
        Me.ucConsultaPedidos.Name = "ucConsultaPedidos"
        Me.ucConsultaPedidos.PainelHeight = 110
        Me.ucConsultaPedidos.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.ucConsultaPedidos.Size = New System.Drawing.Size(657, 408)
        Me.ucConsultaPedidos.TabIndex = 0
        Me.ucConsultaPedidos.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'ucPedidos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ucConsultaPedidos)
        Me.Name = "ucPedidos"
        Me.Size = New System.Drawing.Size(657, 408)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ucConsultaPedidos As CEOSoftware.ERP.Imprime.ucConsultas

End Class
