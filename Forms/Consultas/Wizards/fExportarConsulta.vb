Imports CEOSoftware.Util
Imports System.Data

Public Class fExportarConsulta
    Inherits DevExpress.XtraEditors.XtraForm

    Public Property Consulta As MontaConsulta

    Private Sub fExportarConsulta_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            If Consulta Is Nothing Then
                Throw New Excecao.CEOException("Nenhuma consulta foi informada.", Excecao.ErroTipo.etValidacaoRegraNegocio)
            End If
            lbNomeConsulta.Text = Consulta.NomeConsulta

            lbcLayouts.DisplayMember = "NOMELAYOUT"
            lbcLayouts.ImageIndexMember = 1
            lbcLayouts.DataSource = Consulta.ConsultaLayout.Tables

            lbcFiltro.DisplayMember = "NOMEFILTRO"
            lbcFiltro.ImageIndexMember = 2
            lbcFiltro.DataSource = Consulta.ConsultaFiltro.Tables

            lbcRelatorios.DisplayMember = "NOMERELATORIO"
            lbcRelatorios.ImageIndexMember = 0
            lbcRelatorios.DataSource = Consulta.ConsultaRelatorio.Tables
            MFValidarWizard()
        Catch ex As Exception
            Excecao.CEOException.ShowDialog(ex)
            Me.Close()
        End Try
    End Sub

    Private Sub wziExportar_FinishClick(ByVal sender As System.Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles wziExportar.FinishClick
        Try

            Dim wsFullPath As String = txFileName.Text
            Dim wsPathLayoutRelatorio As String = wsFullPath & "\" & Consulta.NomeConsulta

            If Not MFExisteDiretorio(wsFullPath) Then
                MFCriarDiretorio(wsFullPath)
            End If
            If Not MFExisteDiretorio(wsPathLayoutRelatorio) Then
                MFCriarDiretorio(wsPathLayoutRelatorio)
            End If

            'Salvando o Sql            
            System.IO.File.WriteAllText(wsFullPath & "\" & Consulta.NomeConsulta & ".sql", Consulta.InstrucaoSQL)

            'Salvando os Parametros
            System.IO.File.WriteAllText(wsFullPath & "\" & Consulta.NomeConsulta & ".xml", Consulta.ConsultaSQL.CampoPorNome("PARAMETROS"))

            'Salvando os Layouts
            For Each woRow As DataRow In Consulta.ConsultaLayout.Rows
                System.IO.File.WriteAllText(wsPathLayoutRelatorio & "\" & woRow("NOMELAYOUT") & ".xml", woRow("LAYOUTXML"))
            Next

            'Salvando os Relatorios
            For Each woRow As DataRow In Consulta.ConsultaRelatorio.Rows
                System.IO.File.WriteAllText(wsPathLayoutRelatorio & "\" & woRow("NOMERELATORIO") & ".repx", woRow("LAYOUTXML"))
            Next

            'Salvando os Filtros
            For Each woRow As DataRow In Consulta.ConsultaFiltro.Rows
                System.IO.File.WriteAllText(wsPathLayoutRelatorio & "\" & woRow("NOMEFILTRO") & ".ftr", woRow("FILTROCONFIGURACAO"))
            Next

            ''Salvando configurações da Consulta
            Dim woArquivo As New CEOSoftware.ArquivoINI(wsPathLayoutRelatorio & "\" & Consulta.NomeConsulta & ".ini")
            woArquivo.GravarString("Consulta", "TipoConsulta", Consulta.ConsultaSQL.CampoPorNome("TipoConsulta"))


            If MFPerguntaSimNao("Exportação concluída no diretório " & txFileName.Text & ", deseja abri-lo?") = MsgBoxResult.Yes Then
                ''Abre um diretorio com o arquivo selecionado
                Call Shell("explorer /select," & wsFullPath & "\" & Consulta.NomeConsulta & ".sql", AppWinStyle.NormalFocus)
            End If

        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub btAbrirArquivo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btAbrirArquivo.Click
        fbdDiretorio.SelectedPath = My.Settings.LocalGravacao
        If fbdDiretorio.ShowDialog = Windows.Forms.DialogResult.OK Then
            My.Settings.LocalGravacao = fbdDiretorio.SelectedPath
            My.Settings.Save()
            txFileName.Text = fbdDiretorio.SelectedPath
            MFValidarWizard()
        End If
    End Sub

    Private Sub MFValidarWizard()
        If lbcLayouts.Items.Count = 0 AndAlso lbcRelatorios.Items.Count = 0 AndAlso txFileName.Text.Trim = "" Then
            wpConfiguracao.AllowNext = False
        Else
            wpConfiguracao.AllowNext = True
        End If
    End Sub

End Class