Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fEntradasNoPeriodo
    Inherits DevExpress.XtraEditors.XtraForm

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
        Me.CnsEntradaNoPeriodo = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'CnsEntradaNoPeriodo
        '
        Me.CnsEntradaNoPeriodo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CnsEntradaNoPeriodo.GroupHeadPageBreak = False
        Me.CnsEntradaNoPeriodo.Location = New System.Drawing.Point(0, 0)
        Me.CnsEntradaNoPeriodo.MenuVisible = True
        Me.CnsEntradaNoPeriodo.Name = "CnsEntradaNoPeriodo"
        Me.CnsEntradaNoPeriodo.PainelConfigLayoutVisivel = False
        Me.CnsEntradaNoPeriodo.PainelHeight = 130
        Me.CnsEntradaNoPeriodo.PainelVisivel = True
        Me.CnsEntradaNoPeriodo.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.CnsEntradaNoPeriodo.Size = New System.Drawing.Size(659, 422)
        Me.CnsEntradaNoPeriodo.TabIndex = 0
        Me.CnsEntradaNoPeriodo.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fEntradasNoPeriodo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(659, 422)
        Me.Controls.Add(Me.CnsEntradaNoPeriodo)
        Me.Name = "fEntradasNoPeriodo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Relatório de Entradas no Período"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents CnsEntradaNoPeriodo As CEOSoftware.ERP.Imprime.ucConsultas
End Class
