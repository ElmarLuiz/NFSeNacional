Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI

Public Class xrEMPILHATEC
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

    Private Sub lbCNPJ_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles lbCNPJ.BeforePrint
        lbCNPJ.Text = MFFormatarCPFCNPJ(lbCNPJ.Text)
    End Sub

    Private Sub label14_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles label14.BeforePrint
        label14.Text = MFFormatarCPFCNPJ(label14.Text)
    End Sub

    Private Sub XrLabel10_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel10.BeforePrint

        If XrLabel10.Text.Length = 8 Then
            XrLabel10.Text = XrLabel10.Text.Substring(0, 5) + "-" + XrLabel10.Text.Substring(5, 3)
        Else
            XrLabel10.Text = If(XrLabel10.Text = String.Empty, "", XrLabel10.Text)
        End If

    End Sub
End Class