Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fExtratoMovimento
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
        Me.cnsEstoque = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'cnsEstoque
        '
        Me.cnsEstoque.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cnsEstoque.GroupHeadPageBreak = False
        Me.cnsEstoque.Location = New System.Drawing.Point(0, 0)
        Me.cnsEstoque.MenuVisible = True
        Me.cnsEstoque.Name = "cnsEstoque"
        Me.cnsEstoque.PainelConfigLayoutVisivel = False
        Me.cnsEstoque.PainelHeight = 80
        Me.cnsEstoque.PainelVisivel = True
        Me.cnsEstoque.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.cnsEstoque.Size = New System.Drawing.Size(655, 390)
        Me.cnsEstoque.TabIndex = 1
        Me.cnsEstoque.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fExtratoMovimento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(655, 390)
        Me.Controls.Add(Me.cnsEstoque)
        Me.Name = "fExtratoMovimento"
        Me.Text = "Extrato de Movimento"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.cnsEstoque, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cnsEstoque As CEOSoftware.ERP.Imprime.ucConsultas
End Class
