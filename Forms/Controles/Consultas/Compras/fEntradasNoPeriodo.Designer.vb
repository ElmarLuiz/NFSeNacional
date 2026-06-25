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
        Dim ParametroTipo1 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo2 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo3 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo4 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo5 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Dim ParametroTipo6 As CEOSoftware.ERP.Imprime.ParametroTipo = New CEOSoftware.ERP.Imprime.ParametroTipo()
        Me.ucRelatorioEntrada = New CEOSoftware.ERP.Imprime.ucConsultas()
        Me.SuspendLayout()
        '
        'ucRelatorioEntrada
        '
        Me.ucRelatorioEntrada.CodUsuario = 0
        Me.ucRelatorioEntrada.DataSelecao = ""
        Me.ucRelatorioEntrada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ucRelatorioEntrada.Location = New System.Drawing.Point(0, 0)
        Me.ucRelatorioEntrada.Name = "ucRelatorioEntrada"
        Me.ucRelatorioEntrada.PainelHeight = 130
        Me.ucRelatorioEntrada.PainelVisivel = True
        ParametroTipo1.CampoMostrar = ""
        ParametroTipo1.CampoRetorno = ""
        ParametroTipo1.Caption = "Início"
        ParametroTipo1.ConnectionString = ""
        ParametroTipo1.FiltroSQL = ""
        ParametroTipo1.Items = Nothing
        ParametroTipo1.Location = New System.Drawing.Point(5, 45)
        ParametroTipo1.NaoCompoeWhere = False
        ParametroTipo1.NomeCampo = ""
        ParametroTipo1.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oMaiorIgual
        ParametroTipo1.Size = New System.Drawing.Size(80, 23)
        ParametroTipo1.Tabela = "NotaEntrada"
        ParametroTipo1.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcEdit
        ParametroTipo1.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csData
        ParametroTipo1.Valor = ""
        ParametroTipo1.Values = Nothing
        ParametroTipo2.CampoMostrar = ""
        ParametroTipo2.CampoRetorno = ""
        ParametroTipo2.Caption = "Término"
        ParametroTipo2.ConnectionString = ""
        ParametroTipo2.FiltroSQL = ""
        ParametroTipo2.Items = Nothing
        ParametroTipo2.Location = New System.Drawing.Point(90, 45)
        ParametroTipo2.NaoCompoeWhere = False
        ParametroTipo2.NomeCampo = ""
        ParametroTipo2.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oMenorIgual
        ParametroTipo2.Size = New System.Drawing.Size(80, 23)
        ParametroTipo2.Tabela = "NotaEntrada"
        ParametroTipo2.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcEdit
        ParametroTipo2.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csData
        ParametroTipo2.Valor = ""
        ParametroTipo2.Values = Nothing
        ParametroTipo3.CampoMostrar = ""
        ParametroTipo3.CampoRetorno = ""
        ParametroTipo3.Caption = "Selecionar período por:"
        ParametroTipo3.ConnectionString = ""
        ParametroTipo3.FiltroSQL = ""
        ParametroTipo3.Items = New String() {"Data de Digitação", "Data de Emissão", "Data de Entrada"}
        ParametroTipo3.Location = New System.Drawing.Point(175, 45)
        ParametroTipo3.NaoCompoeWhere = True
        ParametroTipo3.NomeCampo = "DataSelecao"
        ParametroTipo3.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oIgual
        ParametroTipo3.Size = New System.Drawing.Size(165, 25)
        ParametroTipo3.Tabela = "NotaEntrada"
        ParametroTipo3.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcComboBoxEdit
        ParametroTipo3.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo3.Valor = ""
        ParametroTipo3.Values = New String() {"0", "1", "2"}
        ParametroTipo4.CampoMostrar = "NomeConferente"
        ParametroTipo4.CampoRetorno = "CodConferente"
        ParametroTipo4.Caption = "1º Conferente"
        ParametroTipo4.ConnectionString = ""
        ParametroTipo4.FiltroSQL = ""
        ParametroTipo4.Items = Nothing
        ParametroTipo4.Location = New System.Drawing.Point(5, 100)
        ParametroTipo4.NaoCompoeWhere = True
        ParametroTipo4.NomeCampo = "NomeConferente"
        ParametroTipo4.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oLike
        ParametroTipo4.Size = New System.Drawing.Size(165, 25)
        ParametroTipo4.Tabela = "Conferentes"
        ParametroTipo4.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcComboBoxEdit
        ParametroTipo4.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo4.Valor = ""
        ParametroTipo4.Values = Nothing
        ParametroTipo5.CampoMostrar = "NomeConferente"
        ParametroTipo5.CampoRetorno = "CodConferente"
        ParametroTipo5.Caption = "2º Conferente"
        ParametroTipo5.ConnectionString = ""
        ParametroTipo5.FiltroSQL = ""
        ParametroTipo5.Items = Nothing
        ParametroTipo5.Location = New System.Drawing.Point(175, 100)
        ParametroTipo5.NaoCompoeWhere = True
        ParametroTipo5.NomeCampo = "NomeConferente"
        ParametroTipo5.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oLike
        ParametroTipo5.Size = New System.Drawing.Size(165, 25)
        ParametroTipo5.Tabela = "Conferentes"
        ParametroTipo5.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcComboBoxEdit
        ParametroTipo5.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo5.Valor = ""
        ParametroTipo5.Values = Nothing
        ParametroTipo6.CampoMostrar = "NomeConferente"
        ParametroTipo6.CampoRetorno = "CodConferente"
        ParametroTipo6.Caption = "3º Conferente"
        ParametroTipo6.ConnectionString = ""
        ParametroTipo6.FiltroSQL = ""
        ParametroTipo6.Items = Nothing
        ParametroTipo6.Location = New System.Drawing.Point(345, 100)
        ParametroTipo6.NaoCompoeWhere = True
        ParametroTipo6.NomeCampo = "NomeConferente"
        ParametroTipo6.Operador = CEOSoftware.ERP.Tabelas.PacoteDados.SqlOperador.oLike
        ParametroTipo6.Size = New System.Drawing.Size(165, 25)
        ParametroTipo6.Tabela = "Conferentes"
        ParametroTipo6.Tipo = CEOSoftware.ERP.Imprime.TipoControle.tcComboBoxEdit
        ParametroTipo6.TipoCampo = CEOSoftware.ADO.SQL.TipoCampo.csString
        ParametroTipo6.Valor = ""
        ParametroTipo6.Values = Nothing
        Me.ucRelatorioEntrada.Parametros = New CEOSoftware.ERP.Imprime.ParametroTipo() {ParametroTipo1, ParametroTipo2, ParametroTipo3, ParametroTipo4, ParametroTipo5, ParametroTipo6}
        Me.ucRelatorioEntrada.RegistroSelecao = ""
        Me.ucRelatorioEntrada.Size = New System.Drawing.Size(932, 573)
        Me.ucRelatorioEntrada.TabIndex = 0
        Me.ucRelatorioEntrada.Tipo = CEOSoftware.ERP.Imprime.mdlImprime.TipoLayout.tlPublico
        Me.ucRelatorioEntrada.Where = ""
        '
        'fEntradasNoPeriodo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(932, 573)
        Me.Controls.Add(Me.ucRelatorioEntrada)
        Me.MinimumSize = New System.Drawing.Size(948, 611)
        Me.Name = "fEntradasNoPeriodo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Relatório de Entradas no Período"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ucRelatorioEntrada As CEOSoftware.ERP.Imprime.ucConsultas
End Class
