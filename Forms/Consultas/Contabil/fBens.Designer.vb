Imports CEOSoftware.ERP.Cadastros.Dados

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fBens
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
        Dim ParametroTipo1 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo2 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Me.ucBens = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'ucBens
        '
        Me.ucBens.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucBens.GroupHeadPageBreak = False
        Me.ucBens.Location = New System.Drawing.Point(0, 0)
        Me.ucBens.MenuVisible = True
        Me.ucBens.Name = "ucBens"
        Me.ucBens.PainelConfigLayoutVisivel = False
        Me.ucBens.PainelHeight = 80
        Me.ucBens.PainelVisivel = True
        ParametroTipo1.CampoMostrar = ""
        ParametroTipo1.CampoRetorno = ""
        ParametroTipo1.Titulo = "Data Início"
        ParametroTipo1.StringDeConexao = ""
        ParametroTipo1.FiltroSQL = ""
        ParametroTipo1.Itens = Nothing
        ParametroTipo1.Localizacao = New System.Drawing.Point(10, 50)
        ParametroTipo1.Nome = "txDataInicio"
        ParametroTipo1.NaoCompoeFiltro = False
        ParametroTipo1.NomeCampo = "coalesce(B.DataAquisicao, MO.DataMovimento)"
        ParametroTipo1.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.MaiorOuIgual
        ParametroTipo1.Propriedades = Nothing
        ParametroTipo1.Tamanho = New System.Drawing.Size(70, 23)
        ParametroTipo1.Tabela = ""
        ParametroTipo1.Tipo = CEOSoftware.ERP.Imprime.TipoControle.Edit
        ParametroTipo1.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csDataHora
        ParametroTipo1.Valor = ""
        ParametroTipo1.Valores = Nothing
        ParametroTipo2.CampoMostrar = ""
        ParametroTipo2.CampoRetorno = ""
        ParametroTipo2.Titulo = "Data Termino"
        ParametroTipo2.StringDeConexao = ""
        ParametroTipo2.FiltroSQL = ""
        ParametroTipo2.Itens = Nothing
        ParametroTipo2.Localizacao = New System.Drawing.Point(90, 50)
        ParametroTipo2.Nome = "txDataFim"
        ParametroTipo2.NaoCompoeFiltro = False
        ParametroTipo2.NomeCampo = "coalesce(B.DataAquisicao, MO.DataMovimento)"
        ParametroTipo2.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.MenorOuIgual
        ParametroTipo2.Propriedades = Nothing
        ParametroTipo2.Tamanho = New System.Drawing.Size(70, 23)
        ParametroTipo2.Tabela = ""
        ParametroTipo2.Tipo = CEOSoftware.ERP.Imprime.TipoControle.Edit
        ParametroTipo2.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csDataHora
        ParametroTipo2.Valor = ""
        ParametroTipo2.Valores = Nothing
        Me.ucBens.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo() {ParametroTipo1, ParametroTipo2}
        Me.ucBens.Size = New System.Drawing.Size(558, 400)
        Me.ucBens.TabIndex = 1
        Me.ucBens.Tipo = CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout.tlPublico
        '
        'fBens
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(558, 400)
        Me.Controls.Add(Me.ucBens)
        Me.Name = "fBens"
        Me.Text = "Consulta de Bens"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Controls.SetChildIndex(Me.ucBens, 0)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ucBens As CEOSoftware.ERP.Imprime.ucConsultas
End Class
