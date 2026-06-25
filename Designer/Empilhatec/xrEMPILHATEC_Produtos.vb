Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Data
Imports System.Drawing

Public Class xrEMPILHATEC_Produtos

    Dim wbObservacao As Boolean = False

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
                    ElseIf Me.Bands(b).Controls(i).ToString = "DevExpress.XtraReports.UI.XRTable" Then

                        For x As Integer = 0 To (Me.Bands(b).Controls(i).Controls.Count - 1)
                            If Me.Bands(b).Controls(i).Controls(x).Controls.Count Then
                                For c As Integer = 0 To (Me.Bands(b).Controls(i).Controls(x).Controls.Count - 1)
                                    Dim wiIndc As Short = Me.Bands(b).Controls(i).Controls(x).Controls(c).Tag.ToString.IndexOf("|")

                                    If wiIndc < 0 Then
                                        wsTag = Me.Bands(b).Controls(i).Controls(x).Controls(c).Tag
                                    Else
                                        If wiIndc > 0 Then
                                            wsTag = Me.Bands(b).Controls(i).Controls(x).Controls(c).Tag.ToString.Substring(0, wiIndc)
                                            wsFormat = "{0:" & Me.Bands(b).Controls(i).Controls(x).Controls(c).Tag.ToString.Substring(wiIndc + 1, Me.Bands(b).Controls(i).Controls(x).Controls(c).Tag.ToString.Length - wiIndc - 1) & "}"
                                        Else
                                            wsFormat = "{0:" & Me.Bands(b).Controls(i).Controls(x).Controls(c).Tag.ToString.Substring(1) & "}"
                                        End If
                                    End If

                                    If wsTag.Trim.Length > 0 Then
                                        Me.Bands(b).Controls(i).Controls(x).Controls(c).DataBindings.Add("Text", Me.DataSource, wsTag, wsFormat)
                                    End If
                                Next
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

        lbValorNota.DataBindings.Clear()
    End Sub

    Private Sub GroupFooter1_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles GroupFooter1.BeforePrint

        If Me.DataSource IsNot Nothing Then
            lbValorNota.Text = MFFormatarMoeda(DirectCast(Me.DataSource, DataTable).Rows(0)("ValorNota"), 2)
        End If

    End Sub
End Class