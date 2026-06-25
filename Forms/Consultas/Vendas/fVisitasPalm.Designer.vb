Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fVisitasPalm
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
        Me.cnsVIsitasPalm = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'cnsVIsitasPalm
        '
        Me.cnsVIsitasPalm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cnsVIsitasPalm.GroupHeadPageBreak = False
        Me.cnsVIsitasPalm.Location = New System.Drawing.Point(0, 0)
        Me.cnsVIsitasPalm.MenuVisible = True
        Me.cnsVIsitasPalm.Name = "cnsVIsitasPalm"
        Me.cnsVIsitasPalm.PainelConfigLayoutVisivel = False
        Me.cnsVIsitasPalm.PainelHeight = 75
        Me.cnsVIsitasPalm.PainelVisivel = True
        Me.cnsVIsitasPalm.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.cnsVIsitasPalm.Size = New System.Drawing.Size(784, 562)
        Me.cnsVIsitasPalm.TabIndex = 0
        Me.cnsVIsitasPalm.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fVisitasPalm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 562)
        Me.Controls.Add(Me.cnsVIsitasPalm)
        Me.Name = "fVisitasPalm"
        Me.Text = "Visitas Palm"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.cnsVIsitasPalm, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cnsVIsitasPalm As CEOSoftware.ERP.Imprime.ucConsultas
End Class
