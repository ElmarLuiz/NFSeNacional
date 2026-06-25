Imports System.Data
Imports CEOSoftware.Util
Imports CEOSoftware.ERP.Tabelas
Imports CEOSoftware.ERP.Cadastros.Dados
Imports CSText

Public Class fExtratoMovimento
    Inherits CEOSoftware.ERP.Forms.CSForm

    Dim cbFarmaceutico As ParametroTipo = Nothing

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal ObterPercComissao As CEOSoftware.ERP.Calculos.IObterValorComissao = Nothing)
        Dim woForm As New fExtratoMovimento
        Try
            If Not woForm.DesignMode Then
                woForm.cnsEstoque.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub
    Private Sub cnsEstoque_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As Base.TipoLayout) Handles cnsEstoque.AntesAbrirConsulta
        Dim woBetween As ucBetween = cnsEstoque.ParametroItem("clnDataMovimento").Controle

        If woBetween.Values(0).ToString.Trim = "" OrElse woBetween.Values(1).ToString.Trim = "" Then
            woBetween.Values(0) = Now.AddDays(-7)
            woBetween.Values(1) = Now
        End If
    End Sub
    Private Sub cnsEstoque_DepoisAbrirConsulta(ByVal sender As Object, ByRef DataTable As DataTable, ByVal NomeConsulta As String, ByVal TipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout) Handles cnsEstoque.DepoisAbrirConsulta
        Dim cdsDados As DataTable = cnsEstoque.DataSource
        Dim wdValor As Double = 0
        Dim waProdutos As String() = New String() {}
        Dim waValorProduto As Double() = New Double() {}
        Dim wsNumero As String = ""
        Dim wiGrupo As Integer = 0

        For Each Row As DataRow In cdsDados.Rows
            Dim wiFlag As Integer = Array.IndexOf(waProdutos, Row("CodProduto").ToString)
            If wiFlag < 0 Then
                AddItemArray(waProdutos, Row("CodProduto"))
                AddItemArray(waValorProduto, MFVal(Row("SaldoInicial").ToString))
                wiFlag = waProdutos.GetUpperBound(0)
            End If

            wdValor = waValorProduto(wiFlag) + MFVal(Row("QtdEntrada").ToString) - MFVal(Row("QtdSaida").ToString)
            Row("Valor") = wdValor
            waValorProduto(wiFlag) = wdValor
            If Row("Numero").ToString <> wsNumero Then
                wiGrupo += 1
                wsNumero = Row("Numero").ToString
            End If
            Row("Grupo") = wiGrupo
        Next

    End Sub

    Private Sub fExtratoMovimento_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        cbFarmaceutico = cnsEstoque.ParametroItem("clnFarmaceutico")
        CType(cbFarmaceutico.Controle, CSComboBox.CSComboBox).Dados = woERP.dbADO
    End Sub

    Private Sub cnsEstoque_PageHeaderBeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles cnsEstoque.PageHeaderBeforePrint
        Dim wiFarmaceutico As Short = cbFarmaceutico.Controle.SelectedValue

        Dim woPageFooter As DevExpress.XtraReports.UI.PageHeaderBand = CType(sender, DevExpress.XtraReports.UI.PageHeaderBand)
        Dim woRow As DataRow = woERP.dbADO.DataRow("select NomeFarmaceutico, CRFNumero from Farmaceuticos where CodFarmaceutico = " & wiFarmaceutico)

        If woRow Is Nothing Then
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Houve um problema para encontrar o farmaceutico.", Excecao.ErroTipo.etProcessameto)
        Else
            woPageFooter.RootReport.Parameters("pNomeFarmaceutico").Value = woRow("NomeFarmaceutico")
            woPageFooter.RootReport.Parameters("pCRFNumero").Value = woRow("CRFNumero")
        End If

    End Sub

End Class