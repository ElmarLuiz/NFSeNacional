<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fComissaoVendas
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
        Dim ParametroTipo1 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo2 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo3 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo4 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo5 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo6 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo7 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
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
        Me.btCalcularComissao.Location = New System.Drawing.Point(560, 56)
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
        Me.cnsComissaoVendas.CodUsuario = 0
        Me.cnsComissaoVendas.DataSelecao = ""
        Me.cnsComissaoVendas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cnsComissaoVendas.Location = New System.Drawing.Point(0, 0)
        Me.cnsComissaoVendas.Name = "cnsComissaoVendas"
        Me.cnsComissaoVendas.PainelConfigLayoutVisivel = False
        Me.cnsComissaoVendas.PainelHeight = 90
        Me.cnsComissaoVendas.PainelVisivel = True
        ParametroTipo1.CampoMostrar = ""
        ParametroTipo1.CampoRetorno = ""
        ParametroTipo1.Caption = "Período inicial"
        ParametroTipo1.ConnectionString = ""
        ParametroTipo1.FiltroSQL = ""
        ParametroTipo1.Items = Nothing
        ParametroTipo1.Location = New System.Drawing.Point(5, 60)
        ParametroTipo1.Name = "txDataInicio"
        ParametroTipo1.NaoCompoeWhere = True
        ParametroTipo1.NomeCampo = "DataEntrada"
        ParametroTipo1.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oIgual
        ParametroTipo1.Size = New System.Drawing.Size(70, 23)
        ParametroTipo1.Tabela = "NotaEntrada"
        ParametroTipo1.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcEdit
        ParametroTipo1.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csData
        ParametroTipo1.Valor = ""
        ParametroTipo1.Values = Nothing
        ParametroTipo2.CampoMostrar = ""
        ParametroTipo2.CampoRetorno = ""
        ParametroTipo2.Caption = "final"
        ParametroTipo2.ConnectionString = ""
        ParametroTipo2.FiltroSQL = ""
        ParametroTipo2.Items = Nothing
        ParametroTipo2.Location = New System.Drawing.Point(80, 60)
        ParametroTipo2.Name = "txDataFim"
        ParametroTipo2.NaoCompoeWhere = True
        ParametroTipo2.NomeCampo = "DataEntrada"
        ParametroTipo2.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oIgual
        ParametroTipo2.Size = New System.Drawing.Size(70, 23)
        ParametroTipo2.Tabela = "NotaEntrada"
        ParametroTipo2.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcEdit
        ParametroTipo2.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csData
        ParametroTipo2.Valor = ""
        ParametroTipo2.Values = Nothing
        ParametroTipo3.CampoMostrar = ""
        ParametroTipo3.CampoRetorno = "CodVendedor"
        ParametroTipo3.Caption = "Vendedor"
        ParametroTipo3.ConnectionString = ""
        ParametroTipo3.FiltroSQL = ""
        ParametroTipo3.Items = Nothing
        ParametroTipo3.Location = New System.Drawing.Point(157, 60)
        ParametroTipo3.Name = "txCodVendedor"
        ParametroTipo3.NaoCompoeWhere = True
        ParametroTipo3.NomeCampo = "CodVendedor"
        ParametroTipo3.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oIgual
        ParametroTipo3.Size = New System.Drawing.Size(60, 23)
        ParametroTipo3.Tabela = "Vendedores"
        ParametroTipo3.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcEdit
        ParametroTipo3.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo3.Valor = ""
        ParametroTipo3.Values = Nothing
        ParametroTipo4.CampoMostrar = ""
        ParametroTipo4.CampoRetorno = ""
        ParametroTipo4.Caption = "Saltar de folha por vendedor"
        ParametroTipo4.ConnectionString = ""
        ParametroTipo4.FiltroSQL = ""
        ParametroTipo4.Items = Nothing
        ParametroTipo4.Location = New System.Drawing.Point(230, 45)
        ParametroTipo4.Name = "ckSaltarFolhaVendedor"
        ParametroTipo4.NaoCompoeWhere = True
        ParametroTipo4.NomeCampo = ""
        ParametroTipo4.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oIgual
        ParametroTipo4.Size = New System.Drawing.Size(110, 23)
        ParametroTipo4.Tabela = ""
        ParametroTipo4.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcCheckEdit
        ParametroTipo4.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo4.Valor = "True"
        ParametroTipo4.Values = Nothing
        ParametroTipo5.CampoMostrar = ""
        ParametroTipo5.CampoRetorno = ""
        ParametroTipo5.Caption = "Incluir pedidos"
        ParametroTipo5.ConnectionString = ""
        ParametroTipo5.FiltroSQL = ""
        ParametroTipo5.Items = Nothing
        ParametroTipo5.Location = New System.Drawing.Point(230, 65)
        ParametroTipo5.Name = "ckIncluirPedido"
        ParametroTipo5.NaoCompoeWhere = True
        ParametroTipo5.NomeCampo = ""
        ParametroTipo5.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oIgual
        ParametroTipo5.Size = New System.Drawing.Size(150, 23)
        ParametroTipo5.Tabela = ""
        ParametroTipo5.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcCheckEdit
        ParametroTipo5.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo5.Valor = "True"
        ParametroTipo5.Values = Nothing
        ParametroTipo6.CampoMostrar = ""
        ParametroTipo6.CampoRetorno = ""
        ParametroTipo6.Caption = "Somente Empresa Atual"
        ParametroTipo6.ConnectionString = ""
        ParametroTipo6.FiltroSQL = ""
        ParametroTipo6.Items = Nothing
        ParametroTipo6.Location = New System.Drawing.Point(420, 45)
        ParametroTipo6.Name = "ckSomenteEmpAtual"
        ParametroTipo6.NaoCompoeWhere = True
        ParametroTipo6.NomeCampo = ""
        ParametroTipo6.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oIgual
        ParametroTipo6.Size = New System.Drawing.Size(110, 23)
        ParametroTipo6.Tabela = ""
        ParametroTipo6.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcCheckEdit
        ParametroTipo6.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo6.Valor = "True"
        ParametroTipo6.Values = Nothing
        ParametroTipo7.CampoMostrar = ""
        ParametroTipo7.CampoRetorno = ""
        ParametroTipo7.Caption = "Conciliar Comissão"
        ParametroTipo7.ConnectionString = ""
        ParametroTipo7.FiltroSQL = ""
        ParametroTipo7.Items = Nothing
        ParametroTipo7.Location = New System.Drawing.Point(420, 65)
        ParametroTipo7.Name = "ckConciliarComissao"
        ParametroTipo7.NaoCompoeWhere = True
        ParametroTipo7.NomeCampo = ""
        ParametroTipo7.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oIgual
        ParametroTipo7.Size = New System.Drawing.Size(110, 23)
        ParametroTipo7.Tabela = ""
        ParametroTipo7.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcCheckEdit
        ParametroTipo7.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo7.Valor = ""
        ParametroTipo7.Values = Nothing
        Me.cnsComissaoVendas.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo() {ParametroTipo1, ParametroTipo2, ParametroTipo3, ParametroTipo4, ParametroTipo5, ParametroTipo6, ParametroTipo7}
        Me.cnsComissaoVendas.RegistroSelecao = ""
        Me.cnsComissaoVendas.Size = New System.Drawing.Size(659, 422)
        Me.cnsComissaoVendas.TabIndex = 0
        Me.cnsComissaoVendas.Tipo = CEOSoftware.ERP.Imprime.mdlImprime.TipoLayout.tlPublico
        Me.cnsComissaoVendas.Where = ""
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
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Comissão de vendas"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.pbGerral.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbIndividual.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gcStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcStatus.ResumeLayout(False)
        Me.gcStatus.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents cnsComissaoVendas As CEOSoftware.ERP.Imprime.ucConsultas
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
End Class
