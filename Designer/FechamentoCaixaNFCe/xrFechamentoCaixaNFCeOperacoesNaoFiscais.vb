Imports System.Data
Imports CEOSoftware.ADO
Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Security.Permissions

Public Class xrFechamentoCaixaNFCeOperacoesNaoFiscais

    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()

        Dim wsTag, wsFormat As String
        Dim groupField As New GroupField()

        For b As Integer = 0 To (Me.Bands.Count - 1)
            If Me.Bands(b).GetType.ToString = "DevExpress.XtraReports.UI.GroupHeaderBand" Then
                Dim GhBand As New GroupHeaderBand()
                groupField = New GroupField()

                For i As Integer = 0 To (Me.Bands(b).Controls.Count - 1)
                    Dim wiInd As Short = Me.Bands(b).Controls(i).Tag.ToString.IndexOf("|")
                    If wiInd < 0 Then
                        If Me.Bands(b).Controls(i).ToString = "DevExpress.XtraReports.UI.XRLabel" Then
                            wsTag = Me.Bands(b).Controls(i).Tag


                            If wsTag.Trim.Length > 0 Then
                                GhBand = Me.Bands(b)
                                ' Set its field name.
                                groupField.FieldName = wsTag
                                GhBand.GroupFields.Add(groupField)

                                Report.Bands.Add(GhBand)
                            End If
                        End If
                    End If
                Next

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

    Private Sub lbTipoMovimento_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbTipoMovimento.BeforePrint
        lbTipoMovimento.Text = If(GetCurrentRow() IsNot Nothing, GetCurrentRow().Row("TipoMovimento"), String.Empty)
    End Sub

    Private Sub lbValorTotal_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbValorTotal.BeforePrint
        lbValorTotal.Text = If(GetCurrentRow() IsNot Nothing, String.Format("{0:N2}", GetCurrentRow().Row("ValorTotal")), String.Empty)
    End Sub

    Private Sub lbDataEmissao_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbDataEmissao.BeforePrint
        lbDataEmissao.Text = If(GetCurrentRow() IsNot Nothing, FormatDateTime(GetCurrentRow().Row("DataEmissao"), DateFormat.LongDate), String.Empty)
    End Sub

    Private Sub GroupHeader1_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles GroupHeader1.BeforePrint
        lbDataEmissao.Visible = If(GetCurrentRow() IsNot Nothing, True, False)
    End Sub

    Private Sub lbFormaPagamento_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbFormaPagamento.BeforePrint
        lbFormaPagamento.Text = If(GetCurrentRow() IsNot Nothing, GetCurrentRow().Row("NomeFormaPagamento"), String.Empty)
    End Sub
End Class