Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Data
Public Class xrRelControleTransporte
    Private dtTabelaControleTransporte As New DataTable
    Private dtTabelaControleTransporteMovimento As New DataTable
    Private woRelControleEntrega_Pedido As New xrRelPedido
    Private woRelControleEntrega_Palete As New xrRelpalete
    Private woRelControleEntrega_devolucao As New xrReldevolucao
    Private dtTabelaControleEntregaPalete As New DataTable
    Private dtTabelaControleEntregaDevolucao As New DataTable

    Dim wiCodControleEntrega As Integer
    Dim wiCodEmpresa As Integer
    Dim wdPesoLiquido As Decimal
    Dim wsObservacao As Decimal
    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()
        Dim wsTag, wsFormat As String

        For b As Integer = 0 To (Me.Bands.Count - 1)
            If Me.Bands(b).GetType.ToString = "DevExpress.XtraReports.UI.GroupHeaderBand" Then
                Dim GhBand As New GroupHeaderBand()
                Dim groupField As New GroupField()

                wsTag = Me.Bands(b).Tag

                If wsTag.Trim.Length > 0 Then
                    GhBand = Me.Bands(b)
                    ' Set its field name.
                    groupField.FieldName = wsTag
                    GhBand.GroupFields.Add(groupField)

                    Report.Bands.Add(GhBand)
                End If
            End If

            For i As Integer = 0 To (Me.Bands(b).Controls.Count - 1)
                Dim wiInd As Short = Me.Bands(b).Controls(i).Tag.ToString.IndexOf("|")

                wsTag = ""
                wsFormat = ""

                If wiInd < 0 Then
                    If Me.Bands(b).Controls(i).ToString = "DevExpress.XtraReports.UI.XRLabel" Then
                        wsTag = Me.Bands(b).Controls(i).Tag
                    End If
                Else
                    If wiInd > 0 Then
                        wsTag = Me.Bands(b).Controls(i).Tag.ToString.Substring(0, wiInd)
                        wsFormat = "{0:" & Me.Bands(b).Controls(i).Tag.ToString.Substring(wiInd + 1, Me.Bands(b).Controls(i).Tag.ToString.Length - wiInd - 1) & "}"
                    Else
                        wsFormat = "{0:" & Me.Bands(b).Controls(i).Tag.ToString.Substring(1) & "}"
                    End If
                End If

                If wsTag.Trim.Length > 0 Then
                    Me.Bands(b).Controls(i).DataBindings.Add("Text", Me.DataSource, wsTag, wsFormat)
                End If
            Next
        Next
        ' Add any initialization after the InitializeComponent() call.
    End Sub
    Public Sub Imprime(ByVal pCodEmpresa As String, ByVal pCodEntrega As String)
        wiCodEmpresa = pCodEmpresa
        wiCodControleEntrega = pCodEntrega
        Dim waCodCarga As New ArrayList
        Dim waCodCargaEmpresa As New ArrayList

        dtTabelaControleTransporte = woERP.dbADO.DataTable($"select * from CnsRelatorioControleTransporte WHERE CnsRelatorioControleTransporte.CodEmpresa={pCodEmpresa} and CnsRelatorioControleTransporte.CodEntrega ={pCodEntrega}")

        If dtTabelaControleTransporte.Rows.Count = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Não foram encontradas notas com os filtros informados.", ERP.Excecao.ErroTipo.etAlerta)
        End If


        For Each worow In dtTabelaControleTransporte.Rows
            waCodCarga.Add(worow("CodCarga"))
            waCodCargaEmpresa.Add(worow("CodEmpresaCarga"))
        Next

        dtTabelaControleTransporteMovimento = woERP.dbADO.DataTable($"Select * from CnsRelatorioControleTransporteMovimento WITH (NOLOCK) where CodEmpresa IN ('{MFImplode("','", waCodCargaEmpresa)}') and CodCarga IN ('{MFImplode("','", waCodCarga)}')")

        For Each worow In dtTabelaControleTransporteMovimento.Rows
            wdPesoLiquido += worow("Pesoliquido")
        Next

        Me.DataSource = dtTabelaControleTransporteMovimento

        Me.ShowPreviewDialog()
    End Sub
    Private Sub GroupFooter1_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles GroupFooter1.BeforePrint
        woRelControleEntrega_Pedido.DataSource = dtTabelaControleTransporteMovimento
        Me.XrPedido.ReportSource = woRelControleEntrega_Pedido


        '*************** Palete ***************
        dtTabelaControleEntregaPalete = woERP.dbADO.DataTable($"SELECT *,(CASE WHEN ISNULL(CEP.Estado, 0) = 1 THEN 'Bom estado'	WHEN ISNULL(CEP.Estado, 0) = 2 THEN 'Reformado'	WHEN ISNULL(CEP.Estado, 0) = 3 THEN 'Quebrado'ELSE 'Sucata'END) AS EstadoPalete FROM ControleEntregaPalete CEP WITH (NOLOCK) 
                                                                INNER JOIN TipoPalete TP WITH (NOLOCK) ON CEP.CodTipoPalete = TP.CodTipoPalete 
                                                                INNER JOIN ControleEntregaPaleteComposicao CEPC WITH (NOLOCK) ON CEP.CodEmpresa = CEPC.CodEmpresa AND CEP.CodEntrega = CEPC.CodEntrega AND CEP.CodTipoPalete = CEPC.CodTipoPalete AND CEP.OrdemItem = CEPC.OrdemItem 
                                                                INNER JOIN Produtos PPL WITH (NOLOCK) ON CEPC.CodProduto = PPL.CodProduto 
                                                                where CEP.CodEmpresa ={wiCodEmpresa} and  CEP.CodEntrega={wiCodControleEntrega}")

        woRelControleEntrega_Palete.DataSource = dtTabelaControleEntregaPalete
        Me.XrPalete.ReportSource = woRelControleEntrega_Palete
        '*************** Palete ***************

        '*************** Devoluçao ***************
        dtTabelaControleEntregaDevolucao = woERP.dbADO.DataTable($"Select CD.*,CE.PlacaVeiculo from ControleEntregaDevolucao CD WITH (NOLOCK) 
                                                                  Inner Join ControleEntrega CE WITH (NOLOCK) on  CE.CodEmpresa=CD.CodEmpresa and CE.CodEntrega=CD.CodEntrega
                                                                   where CD.CodEmpresa ={wiCodEmpresa} and CD.CodEntrega={wiCodControleEntrega}")

        If dtTabelaControleEntregaDevolucao.Rows.Count > 0 Then
            woRelControleEntrega_devolucao.DataSource = dtTabelaControleEntregaDevolucao
            Me.XrDevolucao.ReportSource = woRelControleEntrega_devolucao
        End If
        '*************** Devoluçao ***************

    End Sub
    Private Sub XrLabel6_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel6.BeforePrint
        XrLabel6.Text = $"{woERP.Configuracao.Usuario.Codigo} - {woERP.Configuracao.Usuario.Nome}"
    End Sub
    Private Sub label55_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles label55.BeforePrint
        label55.Text = If(dtTabelaControleEntregaDevolucao.Rows.Count > 0, dtTabelaControleTransporte.Rows(0)("Motorista"), String.Empty)
    End Sub
    Private Sub XrLabel3_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel3.BeforePrint
        XrLabel3.Text = $"{woERP.Configuracao.Empresa.Codigo} - {woERP.Configuracao.Empresa.NomeFantasia}"
    End Sub
    Private Sub XrLabel4_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel4.BeforePrint
        XrLabel4.Text = If(dtTabelaControleEntregaDevolucao.Rows.Count > 0, dtTabelaControleEntregaPalete.Rows(0)("Quantidade"), 0)
    End Sub
    Private Sub XrLabel71_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel71.BeforePrint
        XrLabel71.Text = If(dtTabelaControleEntregaDevolucao.Rows.Count > 0, wdPesoLiquido, 0)
    End Sub
    Private Sub XrLabel73_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel73.BeforePrint
        XrLabel73.Text = If(dtTabelaControleEntregaDevolucao.Rows.Count > 0, wdPesoLiquido, 0)
    End Sub
    Private Sub XrLabel75_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel75.BeforePrint
        XrLabel75.Text = If(dtTabelaControleEntregaDevolucao.Rows.Count > 0, wdPesoLiquido, 0)
    End Sub

    Private Sub label13_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles label13.BeforePrint
        label13.Text = If(dtTabelaControleEntregaPalete.Rows.Count > 0, dtTabelaControleTransporteMovimento.Rows(0)("ObservacaoPedido"), "")
    End Sub
End Class