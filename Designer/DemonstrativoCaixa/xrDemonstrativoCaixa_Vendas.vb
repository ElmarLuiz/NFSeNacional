Imports System.Data
Imports CEOSoftware.ADO
Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Security.Permissions

Public Class xrDemonstrativoCaixa_Vendas

    Private ValorTotal As Decimal = 0
    Private SomatorioTotal As Decimal = 0
    Private TotalDevolucao As Decimal = 0
    Private TotalDesconto As Decimal = 0
    Private TotalLiquido As Decimal = 0

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        Dim wsTag, wsFormat As String
        Dim groupField As New GroupField()

        For b As Integer = 0 To (Me.Bands.Count - 1)
            If Me.Bands(b).GetType.ToString = "DevExpress.XtraReports.UI.GroupHeaderBand" Then
                Dim GhBand As New GroupHeaderBand()
                groupField = New GroupField()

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
                    ElseIf Me.Bands(b).Controls(i).ToString = "DevExpress.XtraReports.UI.XRPanel" Then

                        For x As Integer = 0 To (Me.Bands(b).Controls(i).Controls.Count - 1)
                            Dim wiIndc As Short = Me.Bands(b).Controls(i).Controls(x).Tag.ToString.IndexOf("|")

                            If wiIndc < 0 Then
                                wsTag = Me.Bands(b).Controls(i).Controls(x).Tag
                            Else
                                If wiIndc > 0 Then
                                    wsTag = Me.Bands(b).Controls(i).Controls(x).Tag.ToString.Substring(0, wiIndc)
                                    wsFormat = "{0:" & Me.Bands(b).Controls(i).Controls(x).Tag.ToString.Substring(wiIndc + 1, Me.Bands(b).Controls(i).Controls(x).Tag.ToString.Length - wiIndc - 1) & "}"
                                Else
                                    wsFormat = "{0:" & Me.Bands(b).Controls(i).Controls(x).Tag.ToString.Substring(1) & "}"
                                End If
                            End If

                            If wsTag.Trim.Length > 0 Then
                                Me.Bands(b).Controls(i).Controls(x).DataBindings.Add("Text", Me.DataSource, wsTag, wsFormat)
                            End If
                        Next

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

    Private Sub lbTotal_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbTotal.BeforePrint

        If RowCount > 0 Then
            ValorTotal = (GetCurrentRow().Row("Avista") + GetCurrentRow().Row("Cartao") + GetCurrentRow().Row("Cheque") + GetCurrentRow().Row("Prazo"))
            SomatorioTotal += ValorTotal
        End If

        lbTotal.Text = String.Format("{0:N2}", ValorTotal)
    End Sub

    Private Sub lbSomatorioTotal_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbSomatorioTotal.BeforePrint
        lbSomatorioTotal.Text = String.Format("{0:N2}", SomatorioTotal)
    End Sub

    Private Sub lbTotalDevolucao_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbTotalDevolucao.BeforePrint
        If RowCount > 0 Then
            TotalDevolucao = (GetCurrentRow().Row("DevolucaoAvista") + GetCurrentRow().Row("DevolucaoCartao") + GetCurrentRow().Row("DevolucaoCheque") + GetCurrentRow().Row("DevolucaoPrazo"))
        End If

        lbTotalDevolucao.Text = String.Format("{0:N2}", TotalDevolucao)
    End Sub

    Private Sub lbTotalDesconto_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbTotalDesconto.BeforePrint
        If RowCount > 0 Then
            TotalDesconto = (GetCurrentRow().Row("DescAvista") + GetCurrentRow().Row("DescCartao") + GetCurrentRow().Row("DescCheque") + GetCurrentRow().Row("DescPrazo"))
        End If
        lbTotalDesconto.Text = String.Format("{0:N2}", TotalDesconto)
    End Sub

    Private Sub lbTotalliquido_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbTotalliquido.BeforePrint
        TotalLiquido = SomatorioTotal - (TotalDevolucao + TotalDesconto)
        lbTotalliquido.Text = String.Format("{0:N2}", TotalLiquido)
    End Sub

    Private Sub XrLabel7_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel7.BeforePrint
        XrLabel7.Text = If(XrLabel7.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel7.Text))
    End Sub

    Private Sub XrLabel8_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel8.BeforePrint
        XrLabel8.Text = If(XrLabel8.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel8.Text))
    End Sub

    Private Sub XrLabel9_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel9.BeforePrint
        XrLabel9.Text = If(XrLabel9.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel9.Text))
    End Sub

    Private Sub XrLabel10_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel10.BeforePrint
        XrLabel10.Text = If(XrLabel10.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel10.Text))
    End Sub

    Private Sub XrLabel13_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel13.BeforePrint
        XrLabel13.Text = If(XrLabel13.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel13.Text))
    End Sub

    Private Sub XrLabel14_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel14.BeforePrint
        XrLabel9.Text = If(XrLabel9.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel14.Text))
    End Sub

    Private Sub XrLabel15_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel15.BeforePrint
        XrLabel14.Text = If(XrLabel14.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel9.Text))
    End Sub

    Private Sub XrLabel16_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel16.BeforePrint
        XrLabel16.Text = If(XrLabel16.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel16.Text))
    End Sub

    Private Sub XrLabel20_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel20.BeforePrint
        XrLabel20.Text = If(XrLabel20.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel20.Text))
    End Sub

    Private Sub XrLabel21_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel21.BeforePrint
        XrLabel21.Text = If(XrLabel21.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel21.Text))
    End Sub

    Private Sub XrLabel22_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel22.BeforePrint
        XrLabel22.Text = If(XrLabel22.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel22.Text))
    End Sub

    Private Sub XrLabel23_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel23.BeforePrint
        XrLabel23.Text = If(XrLabel23.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel23.Text))
    End Sub

    Private Sub XrLabel25_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel25.BeforePrint
        XrLabel25.Text = If(XrLabel25.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel25.Text))
    End Sub

    Private Sub XrLabel26_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel26.BeforePrint
        XrLabel26.Text = If(XrLabel26.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel26.Text))
    End Sub

    Private Sub XrLabel27_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel27.BeforePrint
        XrLabel27.Text = If(XrLabel27.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel27.Text))
    End Sub

    Private Sub XrLabel28_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel28.BeforePrint
        XrLabel28.Text = If(XrLabel28.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel28.Text))
    End Sub
End Class