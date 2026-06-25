Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fContasAPagar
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
        Me.CnsContasAPagar = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'CnsContasAPagar
        '
        Me.CnsContasAPagar.Cursor = System.Windows.Forms.Cursors.Default
        Me.CnsContasAPagar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.CnsContasAPagar.GroupHeadPageBreak = False
        Me.CnsContasAPagar.Location = New System.Drawing.Point(0, 0)
        Me.CnsContasAPagar.MenuVisible = True
        Me.CnsContasAPagar.Name = "CnsContasAPagar"
        Me.CnsContasAPagar.PainelHeight = 120
        Me.CnsContasAPagar.PainelVisivel = True
        ParametroTipo1.CampoMostrar = ""
        ParametroTipo1.CampoRetorno = ""
        ParametroTipo1.Titulo = "Início"
        ParametroTipo1.StringDeConexao = ""
        ParametroTipo1.FiltroSQL = ""
        ParametroTipo1.Itens = Nothing
        ParametroTipo1.Localizacao = New System.Drawing.Point(127, 45)
        ParametroTipo1.Nome = "txInicio"
        ParametroTipo1.NaoCompoeFiltro = False
        ParametroTipo1.NomeCampo = ""
        ParametroTipo1.Obrigatorio = False
        ParametroTipo1.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.MaiorOuIgual
        ParametroTipo1.Propriedades = Nothing
        ParametroTipo1.Tamanho = New System.Drawing.Size(76, 12)
        ParametroTipo1.Tabela = ""
        ParametroTipo1.TabelaFiltrar = "aPagar"
        ParametroTipo1.Tipo = CEOSoftware.ERP.Imprime.TipoControle.Edit
        ParametroTipo1.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csData
        ParametroTipo1.Valor = ""
        ParametroTipo1.Valores = Nothing
        ParametroTipo1.VisivelNaGrid = True
        ParametroTipo1.VisivelNoFiltro = False
        ParametroTipo2.CampoMostrar = ""
        ParametroTipo2.CampoRetorno = ""
        ParametroTipo2.Titulo = "Término"
        ParametroTipo2.StringDeConexao = ""
        ParametroTipo2.FiltroSQL = ""
        ParametroTipo2.Itens = Nothing
        ParametroTipo2.Localizacao = New System.Drawing.Point(210, 45)
        ParametroTipo2.Nome = "txTermino"
        ParametroTipo2.NaoCompoeFiltro = False
        ParametroTipo2.NomeCampo = ""
        ParametroTipo2.Obrigatorio = False
        ParametroTipo2.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.MenorOuIgual
        ParametroTipo2.Propriedades = Nothing
        ParametroTipo2.Tamanho = New System.Drawing.Size(76, 12)
        ParametroTipo2.Tabela = ""
        ParametroTipo2.TabelaFiltrar = "aPagar"
        ParametroTipo2.Tipo = CEOSoftware.ERP.Imprime.TipoControle.Edit
        ParametroTipo2.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csData
        ParametroTipo2.Valor = ""
        ParametroTipo2.Valores = Nothing
        ParametroTipo2.VisivelNaGrid = True
        ParametroTipo2.VisivelNoFiltro = False
        ParametroTipo3.CampoMostrar = ""
        ParametroTipo3.CampoRetorno = ""
        ParametroTipo3.Titulo = "Data de:"
        ParametroTipo3.StringDeConexao = ""
        ParametroTipo3.FiltroSQL = ""
        ParametroTipo3.Itens = New String() {"Data de Emissão", "Data de Entrada", "Data de Pagamento", "Data de Previsão", "Data de Vencimento"}
        ParametroTipo3.Localizacao = New System.Drawing.Point(10, 45)
        ParametroTipo3.Nome = "cbDataSelecao"
        ParametroTipo3.NaoCompoeFiltro = True
        ParametroTipo3.NomeCampo = "DataSelecao"
        ParametroTipo3.Obrigatorio = False
        ParametroTipo3.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.Igual
        ParametroTipo3.Propriedades = Nothing
        ParametroTipo3.Tamanho = New System.Drawing.Size(110, 12)
        ParametroTipo3.Tabela = ""
        ParametroTipo3.TabelaFiltrar = ""
        ParametroTipo3.Tipo = CEOSoftware.ERP.Imprime.TipoControle.ComboBoxEdit
        ParametroTipo3.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo3.Valor = ""
        ParametroTipo3.Valores = New String() {"0", "1", "2", "3", "4"}
        ParametroTipo3.VisivelNaGrid = True
        ParametroTipo3.VisivelNoFiltro = True
        ParametroTipo4.CampoMostrar = "RazaoSocial"
        ParametroTipo4.CampoRetorno = "CodEmpresa"
        ParametroTipo4.Titulo = "Empresa"
        ParametroTipo4.StringDeConexao = ""
        ParametroTipo4.FiltroSQL = ""
        ParametroTipo4.Itens = Nothing
        ParametroTipo4.Localizacao = New System.Drawing.Point(10, 90)
        ParametroTipo4.Nome = "cbEmpresas"
        ParametroTipo4.NaoCompoeFiltro = False
        ParametroTipo4.NomeCampo = "RazaoSocial"
        ParametroTipo4.Obrigatorio = False
        ParametroTipo4.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.Igual
        ParametroTipo4.Propriedades = Nothing
        ParametroTipo4.Tamanho = New System.Drawing.Size(750, 21)
        ParametroTipo4.Tabela = "Empresas"
        ParametroTipo4.TabelaFiltrar = "Empresas"
        ParametroTipo4.Tipo = CEOSoftware.ERP.Imprime.TipoControle.ComboCheckBoxEdit
        ParametroTipo4.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo4.Valor = ""
        ParametroTipo4.Valores = Nothing
        ParametroTipo4.VisivelNaGrid = True
        ParametroTipo4.VisivelNoFiltro = True
        Me.CnsContasAPagar.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo() {ParametroTipo1, ParametroTipo2, ParametroTipo3, ParametroTipo4}
        Me.CnsContasAPagar.Size = New System.Drawing.Size(862, 479)
        Me.CnsContasAPagar.TabIndex = 0
        Me.CnsContasAPagar.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fContasAPagar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(862, 479)
        Me.Controls.Add(Me.CnsContasAPagar)
        Me.Name = "fContasAPagar"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Consulta de Contas a Pagar"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CnsContasAPagar As CEOSoftware.ERP.Imprime.ucConsultas
End Class
