Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fCnsComuns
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
        Me.components = New System.ComponentModel.Container()
        Me.ucCnsComuns = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'ucCnsComuns
        '
        Me.ucCnsComuns.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucCnsComuns.ExecutaConsultaF5 = False
        Me.ucCnsComuns.GroupHeadPageBreak = False
        Me.ucCnsComuns.Location = New System.Drawing.Point(0, 0)
        Me.ucCnsComuns.Name = "ucCnsComuns"
        Me.ucCnsComuns.PainelHeight = 141
        Me.ucCnsComuns.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.ucCnsComuns.Size = New System.Drawing.Size(984, 535)
        Me.ucCnsComuns.TabIndex = 0
        Me.ucCnsComuns.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fCnsComuns
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(984, 561)
        Me.Controls.Add(Me.ucCnsComuns)
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Name = "fCnsComuns"
        Me.Text = "Consultas - CEOsoftware"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.ucCnsComuns, 0)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btExcluir As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btImportar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents ucCnsComuns As CEOSoftware.ERP.Imprime.ucConsultas
End Class
