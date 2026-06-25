Imports System.Data
Imports CEOSoftware.ADO
Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Security.Permissions

Public Class xrDemonstrativoCaixa_ResumoCaixa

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

    Private Sub lbDinheiro_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbDinheiro.BeforePrint
        lbDinheiro.Text = If(lbDinheiro.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", GetCurrentRow().Row("Dinheiro")))
    End Sub

    Private Sub lbCartao_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbCartao.BeforePrint
        lbCartao.Text = If(lbCartao.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", GetCurrentRow().Row("Cartao")))
    End Sub

    Private Sub XrLabel16_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbCheque.BeforePrint
        lbCheque.Text = If(lbCheque.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", GetCurrentRow().Row("Cheque")))
    End Sub

    Private Sub XrLabel4_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbChequeDevolvido.BeforePrint
        lbChequeDevolvido.Text = If(lbChequeDevolvido.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", GetCurrentRow().Row("ChequeDevolvido")))
    End Sub

    Private Sub XrLabel5_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbValeFuncionario.BeforePrint
        lbValeFuncionario.Text = If(lbValeFuncionario.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", GetCurrentRow().Row("ValeFuncionario")))
    End Sub

    Private Sub lbTroco_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbTroco.BeforePrint
        lbTroco.Text = If(lbTroco.Text = String.Empty, String.Format("{0:N2}", "0,00"), String.Format("{0:N2}", lbTroco.Text))
    End Sub

    Private Sub XrLabel20_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel20.BeforePrint
        Dim Soma As Decimal = 0

        Soma = MFVal(lbDinheiro.Text) + MFVal(lbCartao.Text) + MFVal(lbCheque.Text) + MFVal(lbChequeDevolvido.Text) + MFVal(lbValeFuncionario.Text) + MFVal(lbTroco.Text)
        XrLabel20.Text = String.Format("{0:N2}", Soma)
    End Sub

End Class