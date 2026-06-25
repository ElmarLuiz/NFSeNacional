Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Data
Imports System.Drawing
Imports System.Globalization

Public Class xrRelOrcamentoVenda
    Private dtTabelaOrdemServico As New DataTable

    Dim waNumeros As New ArrayList
    Dim wsDataInicio As String
    Dim wsDataTermino As String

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
    Public Sub Imprime(ByVal pFiltro As String)
        dtTabelaOrdemServico = woERP.dbADO.DataTable($"Select * From CnsOrdemServico WITH (NOLOCK) where {pFiltro} and TipoItem='M'")

        If dtTabelaOrdemServico.Rows.Count = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Não foram encontradas notas com os filtros informados.", ERP.Excecao.ErroTipo.etAlerta)
        End If
        Me.DataSource = dtTabelaOrdemServico

        Me.ShowPreviewDialog()
    End Sub
    Private Sub XrLabel14_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel14.BeforePrint
        Dim culturaBR As New CultureInfo("pt-BR")
        XrLabel14.Text = $"Juiz de Fora, {woERP.dbADO.DataAtualSGBD.ToString("dd 'de' MMMM 'de' yyyy", culturaBR)}"
    End Sub
    Private Sub XrLabel19_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles XrLabel19.BeforePrint
        XrLabel19.Text = GetCurrentColumnValue("ValorMercadorias")
    End Sub

    Private Sub XrLabel20_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles XrLabel20.BeforePrint
        Dim wsValorExtenso As String = GetCurrentColumnValue("ValorextensoM")
        XrLabel20.Text = $"({wsValorExtenso})"
    End Sub

    Private Sub XrLabel23_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles XrLabel23.BeforePrint
        Dim wdQuantidade As Decimal = GetCurrentColumnValue("Quantidade")
        Dim wdValorMercadoria As Decimal = GetCurrentColumnValue("ValorMercadorias")
        XrLabel23.Text = MFRound(wdQuantidade * wdValorMercadoria, 2)
    End Sub
End Class