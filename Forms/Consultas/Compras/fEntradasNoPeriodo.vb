Imports CEOSoftware.Util
Imports CEOSoftware.ERP.Cadastros

Imports System.Data
Imports CSText

Public Class fEntradasNoPeriodo

#Region "Variáveis e Enum"
    Enum csDataSelecao
        DataDigitacao
        DataEmissao
        DataEntrada
    End Enum

    Private waConferentes As String(,) = New String(,) {}
#End Region

#Region "Evento"
    Private Sub fEntradasNoPeriodo_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not DesignMode AndAlso Not woERP Is Nothing Then
            Me.LookAndFeel.SkinName = woERP.NomeSkin

            Dim cbComboBox As CSComboBox.CSComboBox = CnsEntradaNoPeriodo.ParametroItem("clnConferente1").Controle
            cbComboBox.Dados = woERP.dbADO
            cbComboBox = CnsEntradaNoPeriodo.ParametroItem("clnConferente2").Controle
            cbComboBox.Dados = woERP.dbADO
            cbComboBox = CnsEntradaNoPeriodo.ParametroItem("clnConferente3").Controle
            cbComboBox.Dados = woERP.dbADO
        End If
    End Sub

    Private Sub ucRelatorioEntrada_AntesAbrirConsulta(ByRef sender As Object, ByVal NomeConsulta As String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles CnsEntradaNoPeriodo.AntesAbrirConsulta

        Dim wshConferente1 As Short = CnsEntradaNoPeriodo.ParametroItem("clnConferente1").Controle.SelectedValue
        Dim wshConferente2 As Short = CnsEntradaNoPeriodo.ParametroItem("clnConferente2").Controle.SelectedValue
        Dim wshConferente3 As Short = CnsEntradaNoPeriodo.ParametroItem("clnConferente3").Controle.SelectedValue

        Dim woBetween As ucBetween = CnsEntradaNoPeriodo.ParametroItem("clnDataBuscar").Controle

        If woBetween.Values(0).Trim = "" OrElse woBetween.Values(1).Trim = "" Then
            woBetween.Values(0) = Now
            woBetween.Values(1) = Now
        End If

        Dim cbComboBox As CSComboBox.CSComboBox = CnsEntradaNoPeriodo.ParametroItem("clnDataSelecao").Controle
        If cbComboBox.ListIndex = -1 Then cbComboBox.ListIndex = 0

    End Sub

    Private Sub ucRelatorioEntrada_ParametroClick(ByVal sender As System.Object) Handles CnsEntradaNoPeriodo.ControlChange

        If sender.Parent.Tag = "DataSelecao" Then
            Select Case DirectCast(CnsEntradaNoPeriodo.ParametroItem("clnDataSelecao").Controle.ListIndex, csDataSelecao)
                Case csDataSelecao.DataDigitacao
                    CnsEntradaNoPeriodo.ParametroItem("clnDataBuscar").NomeCampo = csDataSelecao.DataDigitacao.ToString
                Case csDataSelecao.DataEmissao
                    CnsEntradaNoPeriodo.ParametroItem("clnDataBuscar").NomeCampo = csDataSelecao.DataEmissao.ToString
                Case csDataSelecao.DataEntrada
                    CnsEntradaNoPeriodo.ParametroItem("clnDataBuscar").NomeCampo = csDataSelecao.DataEntrada.ToString
            End Select
        End If

    End Sub

    Private Sub ucRelatorioEntrada_PageHeaderBeforePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles CnsEntradaNoPeriodo.PageHeaderBeforePrint

        Dim woTable As DataTable = CnsEntradaNoPeriodo.DataSource

        If woTable Is Nothing OrElse woTable.Rows.Count = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Nenhum registro encontrado.", Excecao.ErroTipo.etAcessoBancoDados)
        End If

        Dim wshConferente1 As Short = CnsEntradaNoPeriodo.ParametroItem("clnConferente1").Controle.SelectedValue
        Dim wshConferente2 As Short = CnsEntradaNoPeriodo.ParametroItem("clnConferente2").Controle.SelectedValue
        Dim wshConferente3 As Short = CnsEntradaNoPeriodo.ParametroItem("clnConferente3").Controle.SelectedValue

        Try
            MFValidaDadosCombo(wshConferente1, wshConferente2, wshConferente3)
            MFPreencheArray(wshConferente1, wshConferente2, wshConferente3)
            MFDefineParametros(sender)
            MFSetaValorParametrosConferentes(sender, False)
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
            MFSetaValorParametrosConferentes(sender, True)
        Finally
            wshConferente1 = -1
            wshConferente2 = -1
            wshConferente3 = -1
        End Try
    End Sub

    'Private Sub ucRelatorioEntrada_DepoisAbrirConsulta(ByVal sender As System.Object, ByVal DataTable As System.Data.DataTable, ByVal NomeConsulta As System.String, ByVal TipoLayout As Dados.TipoLayout) Handles CnsEntradaNoPeriodo.DepoisAbrirConsulta

    '    Dim txDataInicio As CSText.CSTextBox = CnsEntradaNoPeriodo.ParametroItem("clnDataInicio").Controle
    '    Dim txDataTermino As CSText.CSTextBox = CnsEntradaNoPeriodo.ParametroItem("clnDataTermino").Controle

    '    If txDataInicio.Text = Format(csDataVazia.AddDays(1), "dd/MM/yyyy") OrElse txDataTermino.Text = Format(csDataVazia.AddDays(1), "dd/MM/yyyy") Then
    '        txDataInicio.Text = ""
    '        txDataTermino.Text = ""
    '    End If

    'End Sub
#End Region

#Region "Funções  e Métodos"
    ''' <summary>
    ''' Valida se as 3 combos tem valores distintos.
    ''' </summary>
    ''' <param name="pConferente1">Código o Conferente 1(Referente cadastro).</param>
    ''' <param name="pConferente2">Código o Conferente 2(Referente cadastro).</param>
    ''' <param name="pConferente3">Código o Conferente 3(Referente cadastro).</param>
    ''' <remarks></remarks>
    Private Sub MFValidaDadosCombo(ByVal pConferente1 As Short, ByVal pConferente2 As Short, ByVal pConferente3 As Short)

        If pConferente1 = pConferente2 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Nome do Conferente 1 não pode ser igual ao Nome do Conferente 2.", Excecao.ErroTipo.etValidacaoTela)
        ElseIf pConferente1 = pConferente3 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Nome do Conferente 1 não pode ser igual ao Nome do Conferente 3.", Excecao.ErroTipo.etValidacaoTela)
        ElseIf pConferente2 = pConferente3 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Nome do Conferente 2 não pode ser igual ao Nome do Conferente 3.", Excecao.ErroTipo.etValidacaoTela)
        End If

    End Sub

    ''' <summary>
    ''' Preenche o array waConferentes.
    ''' </summary>
    ''' <param name="pConferente1">Código o Conferente 1(Referente cadastro).</param>
    ''' <param name="pConferente2">Código o Conferente 2(Referente cadastro).</param>
    ''' <param name="pConferente3">Código o Conferente 3(Referente cadastro).</param>
    ''' <remarks></remarks>
    Private Sub MFPreencheArray(ByVal pConferente1 As Short, ByVal pConferente2 As Short, ByVal pConferente3 As Short)

        ReDim Preserve waConferentes(3, -1)

        Dim waCodConferente As String() = New String() {pConferente1, pConferente2, pConferente3}

        For wiInd As Short = 0 To waCodConferente.Length - 1
            Dim Row As DataRow = woERP.dbADO.DataRow("Select * from Conferentes Where CodConferente = " & waCodConferente(wiInd))

            Dim wiRow As Integer = MFAScan(waConferentes, 0, Row("CodConferente"))
            If wiRow < 0 Then
                wiRow = waConferentes.GetUpperBound(1) + 1

                ReDim Preserve waConferentes(3, wiRow)

                waConferentes(0, wiRow) = Row("CodConferente")
                waConferentes(1, wiRow) = Row("NomeConferente")
                waConferentes(2, wiRow) = Row("EmailConferente")
                waConferentes(3, wiRow) = Row("SetorConferente")
            End If
        Next

    End Sub

    ''' <summary>
    ''' Seta valor para os parâmetros do relatório.
    ''' </summary>
    ''' <param name="sender">Objeto Page Footer do Relatório.</param>
    ''' <param name="pbValorVazio">True se os dados da combo não forem validados.</param>
    ''' <remarks></remarks>
    Private Sub MFSetaValorParametrosConferentes(ByVal sender As Object, ByVal pbValorVazio As Boolean)

        Dim woPageFooter As DevExpress.XtraReports.UI.PageHeaderBand = CType(sender, DevExpress.XtraReports.UI.PageHeaderBand)

        If Not pbValorVazio Then
            woPageFooter.RootReport.Parameters("pConferente1").Value = waConferentes(1, 0)
            woPageFooter.RootReport.Parameters("pEmailConferente1").Value = waConferentes(2, 0)
            woPageFooter.RootReport.Parameters("pSetorConferente1").Value = waConferentes(3, 0)

            woPageFooter.RootReport.Parameters("pConferente2").Value = waConferentes(1, 1)
            woPageFooter.RootReport.Parameters("pEmailConferente2").Value = waConferentes(2, 1)
            woPageFooter.RootReport.Parameters("pSetorConferente2").Value = waConferentes(3, 1)

            woPageFooter.RootReport.Parameters("pConferente3").Value = waConferentes(1, 2)
            woPageFooter.RootReport.Parameters("pEmailConferente3").Value = waConferentes(2, 2)
            woPageFooter.RootReport.Parameters("pSetorConferente3").Value = waConferentes(3, 2)
        Else
            woPageFooter.RootReport.Parameters("pConferente1").Value = ""
            woPageFooter.RootReport.Parameters("pEmailConferente1").Value = ""
            woPageFooter.RootReport.Parameters("pSetorConferente1").Value = ""

            woPageFooter.RootReport.Parameters("pConferente2").Value = ""
            woPageFooter.RootReport.Parameters("pEmailConferente2").Value = ""
            woPageFooter.RootReport.Parameters("pSetorConferente2").Value = ""

            woPageFooter.RootReport.Parameters("pConferente3").Value = ""
            woPageFooter.RootReport.Parameters("pEmailConferente3").Value = ""
            woPageFooter.RootReport.Parameters("pSetorConferente3").Value = ""
        End If

    End Sub

    Private Sub MFDefineParametros(ByVal sender As Object)

        Dim woReport As DevExpress.XtraReports.UI.XtraReport = CType(sender.RootReport, DevExpress.XtraReports.UI.XtraReport)

        Dim woBetween As ucBetween = CnsEntradaNoPeriodo.ParametroItem("clnDataBuscar").Controle

        woReport.Parameters("pPeriodo").Value = "Período de " & woBetween.Values(0) & " até " & woBetween.Values(1)

    End Sub

    Public Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
        Dim woForm As New fEntradasNoPeriodo
        If Not woForm.DesignMode Then
            woForm.CnsEntradaNoPeriodo.AbrirConsulta(pNomeConsulta, pTipoLayout)
        End If
    End Sub
#End Region

End Class
