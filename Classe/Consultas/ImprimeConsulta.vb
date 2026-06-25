Imports CEOSoftware.Util

Imports System.Data

Public Class ImprimeConsulta
    Public Shared Sub Imprimir(ByVal psNomeConsulta As String, ByVal psNomeRelatorio As String, ByVal psFiltro As String, ByVal tpImpressao As MontaConsulta.RelatorioEstado, Optional pModal As Boolean = False, Optional pReplaceChave As String = "", Optional pReplaceValor As String = "")
        Dim Consulta As New MontaConsulta
        Dim wdtImprimirConsulta As DataTable = Nothing
        Dim wsTabelaConculta As String

        If Not MFEmpty(psNomeConsulta) Then
            Consulta.AbrirConsulta(psNomeConsulta)
            wsTabelaConculta = Consulta.ObterConsulta(psFiltro)
            If Not MFEmpty(pReplaceChave) AndAlso Not MFEmpty(pReplaceValor) Then
                wsTabelaConculta = wsTabelaConculta.Replace(pReplaceChave, pReplaceValor)
            End If
            wdtImprimirConsulta = woERP.dbADO.DataTable(wsTabelaConculta)
        Else
            Throw New CEOSoftware.ERP.Excecao.CEOException("Consulta não foi encontrada.", ERP.Excecao.ErroTipo.etValidacaoTela)
        End If

        fProcessandoDev.Descricao("Aguarde - Imprimindo relatório...")
        fProcessandoDev.ShowForm()

        If Not MFEmpty(psNomeRelatorio) Then
            If tpImpressao = MontaConsulta.RelatorioEstado.reVisualizar Then
                Consulta.PreVisualizar("", psNomeRelatorio, wdtImprimirConsulta, pModal)
                fProcessandoDev.CloseForm()
            ElseIf tpImpressao = MontaConsulta.RelatorioEstado.reImprimir Then
                Consulta.Imprimir("", psNomeRelatorio, wdtImprimirConsulta, "")
                fProcessandoDev.CloseForm()
            End If
        Else
            Throw New CEOSoftware.ERP.Excecao.CEOException("Relatório não foi encontrado.", ERP.Excecao.ErroTipo.etValidacaoTela)
        End If
    End Sub
    Public Shared Function Relatorios(ByVal pConsulta As String) As List(Of String)
        Dim waRetorno As New List(Of String)
        Dim wdtRel As DataTable = woERP.dbADO.DataTable($"Select NomeRelatorio from ConsultaRelatorio where NomeConsulta = '{pConsulta}'")
        For Each drRel In wdtRel.Rows
            waRetorno.Add(drRel("NomeRelatorio"))
        Next
        Return waRetorno
    End Function
End Class
