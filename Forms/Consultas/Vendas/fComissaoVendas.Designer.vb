Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fComissaoVendas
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
        Me.btCalcularComissao = New DevExpress.XtraEditors.SimpleButton()
        Me.pbGerral = New DevExpress.XtraEditors.ProgressBarControl()
        Me.lbInfoGeral = New DevExpress.XtraEditors.LabelControl()
        Me.pbIndividual = New DevExpress.XtraEditors.ProgressBarControl()
        Me.lbInfoParcial = New DevExpress.XtraEditors.LabelControl()
        Me.gcStatus = New DevExpress.XtraEditors.GroupControl()
        Me.cnsComissaoVendas = New CEOSoftware.ERP.Imprime.ucConsultas()
        CType(Me.pbGerral.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbIndividual.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gcStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcStatus.SuspendLayout()
        Me.SuspendLayout()
        '
        'btCalcularComissao
        '
        Me.btCalcularComissao.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btCalcularComissao.Image = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgRecalcPercentual
        Me.btCalcularComissao.Location = New System.Drawing.Point(567, 54)
        Me.btCalcularComissao.Name = "btCalcularComissao"
        Me.btCalcularComissao.Size = New System.Drawing.Size(83, 25)
        Me.btCalcularComissao.TabIndex = 1
        Me.btCalcularComissao.Text = "Calcular"
        '
        'pbGerral
        '
        Me.pbGerral.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbGerral.Location = New System.Drawing.Point(5, 90)
        Me.pbGerral.Name = "pbGerral"
        Me.pbGerral.Size = New System.Drawing.Size(284, 18)
        Me.pbGerral.TabIndex = 0
        '
        'lbInfoGeral
        '
        Me.lbInfoGeral.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lbInfoGeral.Location = New System.Drawing.Point(6, 70)
        Me.lbInfoGeral.Name = "lbInfoGeral"
        Me.lbInfoGeral.Size = New System.Drawing.Size(71, 13)
        Me.lbInfoGeral.TabIndex = 2
        Me.lbInfoGeral.Text = "Aguardando..."
        '
        'pbIndividual
        '
        Me.pbIndividual.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pbIndividual.EditValue = "0"
        Me.pbIndividual.Location = New System.Drawing.Point(5, 46)
        Me.pbIndividual.Name = "pbIndividual"
        Me.pbIndividual.Size = New System.Drawing.Size(284, 18)
        Me.pbIndividual.TabIndex = 1
        '
        'lbInfoParcial
        '
        Me.lbInfoParcial.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.lbInfoParcial.Location = New System.Drawing.Point(5, 26)
        Me.lbInfoParcial.Name = "lbInfoParcial"
        Me.lbInfoParcial.Size = New System.Drawing.Size(55, 13)
        Me.lbInfoParcial.TabIndex = 3
        Me.lbInfoParcial.Text = "Iniciando..."
        '
        'gcStatus
        '
        Me.gcStatus.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.gcStatus.Controls.Add(Me.lbInfoParcial)
        Me.gcStatus.Controls.Add(Me.pbIndividual)
        Me.gcStatus.Controls.Add(Me.lbInfoGeral)
        Me.gcStatus.Controls.Add(Me.pbGerral)
        Me.gcStatus.Location = New System.Drawing.Point(189, 153)
        Me.gcStatus.Name = "gcStatus"
        Me.gcStatus.Size = New System.Drawing.Size(294, 113)
        Me.gcStatus.TabIndex = 3
        Me.gcStatus.Visible = False
        '
        'cnsComissaoVendas
        '
        Me.cnsComissaoVendas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cnsComissaoVendas.GroupHeadPageBreak = False
        Me.cnsComissaoVendas.Location = New System.Drawing.Point(0, 0)
        Me.cnsComissaoVendas.MenuVisible = True
        Me.cnsComissaoVendas.Name = "cnsComissaoVendas"
        Me.cnsComissaoVendas.PainelConfigLayoutVisivel = False
        Me.cnsComissaoVendas.PainelHeight = 90
        Me.cnsComissaoVendas.PainelVisivel = True
        Me.cnsComissaoVendas.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo(-1) {}
        Me.cnsComissaoVendas.Size = New System.Drawing.Size(659, 422)
        Me.cnsComissaoVendas.TabIndex = 0
        Me.cnsComissaoVendas.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fComissaoVendas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(659, 422)
        Me.Controls.Add(Me.gcStatus)
        Me.Controls.Add(Me.btCalcularComissao)
        Me.Controls.Add(Me.cnsComissaoVendas)
        Me.MinimumSize = New System.Drawing.Size(675, 460)
        Me.Name = "fComissaoVendas"
        Me.Text = "Comissão de vendas"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.cnsComissaoVendas, 0)
        Me.Controls.SetChildIndex(Me.btCalcularComissao, 0)
        Me.Controls.SetChildIndex(Me.gcStatus, 0)
        CType(Me.pbGerral.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbIndividual.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcStatus.ResumeLayout(False)
        Me.gcStatus.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ptPeriodoInicial As CEOSoftware.ERP.Imprime.ParametroTipo
    Friend WithEvents ptDataFinal As CEOSoftware.ERP.Imprime.ParametroTipo
    Friend WithEvents ptSaltarFolha As CEOSoftware.ERP.Imprime.ParametroTipo
    Friend WithEvents ptIncluirPedido As CEOSoftware.ERP.Imprime.ParametroTipo
    Friend WithEvents ptSomenteEmpresaAtual As CEOSoftware.ERP.Imprime.ParametroTipo
    Friend WithEvents ptRefazerPercentuais As CEOSoftware.ERP.Imprime.ParametroTipo
    Friend WithEvents ptVerificarProdutSemComissao As CEOSoftware.ERP.Imprime.ParametroTipo
    Friend WithEvents ptConciliarComissao As CEOSoftware.ERP.Imprime.ParametroTipo
    Friend WithEvents btCalcularComissao As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pbGerral As DevExpress.XtraEditors.ProgressBarControl
    Friend WithEvents lbInfoGeral As DevExpress.XtraEditors.LabelControl
    Friend WithEvents pbIndividual As DevExpress.XtraEditors.ProgressBarControl
    Friend WithEvents lbInfoParcial As DevExpress.XtraEditors.LabelControl
    Friend WithEvents gcStatus As DevExpress.XtraEditors.GroupControl
    Public WithEvents cnsComissaoVendas As CEOSoftware.ERP.Imprime.ucConsultas
End Class
