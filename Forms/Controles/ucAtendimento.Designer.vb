<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ucAtendimento
    Inherits DevExpress.XtraEditors.XtraUserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.ucCnsAtendimentos = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'ucCnsAtendimentos
        '
        Me.ucCnsAtendimentos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucCnsAtendimentos.ExibirPainelAgrupamento = False
        Me.ucCnsAtendimentos.ExibirPainelFiltro = False
        Me.ucCnsAtendimentos.ExibirRodapeGrid = False
        Me.ucCnsAtendimentos.ExibirTituloGrid = False
        Me.ucCnsAtendimentos.FecharVisivel = False
        Me.ucCnsAtendimentos.GroupHeadPageBreak = False
        Me.ucCnsAtendimentos.Location = New System.Drawing.Point(0, 0)
        Me.ucCnsAtendimentos.Name = "ucCnsAtendimentos"
        Me.ucCnsAtendimentos.PainelHeight = 110
        Me.ucCnsAtendimentos.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.ucCnsAtendimentos.Size = New System.Drawing.Size(656, 421)
        Me.ucCnsAtendimentos.TabIndex = 0
        Me.ucCnsAtendimentos.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'ucAtendimento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.ucCnsAtendimentos)
        Me.Name = "ucAtendimento"
        Me.Size = New System.Drawing.Size(656, 421)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ucCnsAtendimentos As CEOSoftware.ERP.Imprime.ucConsultas
    Private WithEvents hideContainerNone As DevExpress.XtraBars.Docking.AutoHideContainer

End Class
