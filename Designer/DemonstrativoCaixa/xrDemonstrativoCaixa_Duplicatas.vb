Imports System.Data
Imports CEOSoftware.ADO
Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Security.Permissions

Public Class xrDemonstrativoCaixa_Duplicatas

    Private ValorTotal As Decimal = 0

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

    Private Sub XrLabel11_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel11.BeforePrint
        XrLabel11.Text = If(XrLabel11.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel11.Text))
    End Sub

    Private Sub XrLabel15_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel15.BeforePrint
        XrLabel15.Text = If(XrLabel15.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel15.Text))
    End Sub

    Private Sub XrLabel16_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel16.BeforePrint
        XrLabel16.Text = If(XrLabel16.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel16.Text))
    End Sub

    Private Sub XrLabel17_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel17.BeforePrint
        XrLabel17.Text = If(XrLabel17.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", XrLabel17.Text))
    End Sub

    Private Sub lbValorTotal_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbValorTotal.BeforePrint
        ValorTotal = (GetCurrentRow().Row("SaldoAnterior") + GetCurrentRow().Row("Recebimentos") + GetCurrentRow().Row("Entradas")) - GetCurrentRow().Row("Devolucao")
        lbValorTotal.Text = String.Format("{0:N2}", ValorTotal)
    End Sub
End Class