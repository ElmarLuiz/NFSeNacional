Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Data
Imports System.Drawing
Imports System.Globalization

Public Class xrRelOrcamentoRenovacao
    Private dtTabelaOrdemServico As New DataTable

    Dim waNumeros As New ArrayList
    Dim wsDataInicio As String
    Dim wsDataTermino As String

    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()


        ' =============================================
        ' MARGENS DA PÁGINA (em centésimos de polegada)
        ' Superior: 4,25cm | Inferior: 2,5cm
        ' Esquerda: 3cm    | Direita:  1,5cm
        ' =============================================
        Me.Margins = New System.Drawing.Printing.Margins(
        left:=CInt(3.0 / 2.54 * 100),    ' 118 = 3,00 cm
        right:=CInt(1.5 / 2.54 * 100),   '  59 = 1,50 cm
        top:=CInt(4.25 / 2.54 * 100),    ' 167 = 4,25 cm
        bottom:=CInt(2.5 / 2.54 * 100)   '  98 = 2,50 cm
    )

        ' =============================================
        ' RECUO DOS LABELS (Padding interno)
        ' Esquerda: 0,5cm | Direita: 0,5cm
        ' 0,5cm ≈ 14 pixels a 96dpi
        ' =============================================
        Dim wPadding As New DevExpress.XtraPrinting.PaddingInfo(
        left:=14,   ' ~0,5 cm
        right:=14,  ' ~0,5 cm
        top:=0,
        bottom:=0,
        dpi:=96
    )

        Dim walabelsSemPadding As String() = {"XrLabel8", "XrLabel1"} ' coloque os nomes reais

        For b As Integer = 0 To Me.Bands.Count - 1
            For i As Integer = 0 To Me.Bands(b).Controls.Count - 1
                If TypeOf Me.Bands(b).Controls(i) Is XRLabel Then
                    Dim lbl As XRLabel = CType(Me.Bands(b).Controls(i), XRLabel)

                    If Array.IndexOf(walabelsSemPadding, lbl.Name) >= 0 Then
                        '' Sem padding — mais à esquerda
                        lbl.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 96)
                    Else
                        lbl.Padding = wPadding
                        lbl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopJustify
                    End If
                End If
            Next
        Next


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
        dtTabelaOrdemServico = woERP.dbADO.DataTable($"Select * From CnsOrdemServico WITH (NOLOCK) where {pFiltro} and TipoItem='S'")

        If dtTabelaOrdemServico.Rows.Count = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Não foram encontradas notas com os filtros informados.", ERP.Excecao.ErroTipo.etAlerta)
        End If
        Me.DataSource = dtTabelaOrdemServico

        Me.ShowPreviewDialog()
    End Sub
    Private Sub Detail_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles Detail.BeforePrint
        With XrLabel13
            .DataBindings.Clear()
            .DataBindings.Add("Text", Nothing, "Aplicacao")
        End With
    End Sub
    Private Sub xrLabel13_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel13.BeforePrint
        If Not String.IsNullOrWhiteSpace(XrLabel13.Text) Then
            Dim wstexto As String = XrLabel13.Text
            Dim wiQtd As Integer = CInt(GetCurrentColumnValue("Quantidade"))
            Dim wsQtdExtenso As String = MFValorExtenso(wiQtd, True)

            wstexto = wstexto.Replace("@quantidade", $"{wiQtd}({wsQtdExtenso})")

            ' Adiciona "• " em cada linha
            Dim wslinhas As String() = wstexto.Split(New String() {Environment.NewLine, vbCrLf, vbLf, vbCr}, StringSplitOptions.RemoveEmptyEntries)
            Dim wsresultado As New System.Text.StringBuilder

            For Each linha As String In wslinhas
                wsresultado.AppendLine("• " & linha.Trim())
            Next

            XrLabel13.Text = wsresultado.ToString().TrimEnd()
        End If
    End Sub

    Private Sub XrLabel14_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel14.BeforePrint
        Dim culturaBR As New CultureInfo("pt-BR")
        XrLabel14.Text = $"Juiz de Fora, {woERP.dbADO.DataAtualSGBD.ToString("dd 'de' MMMM 'de' yyyy", culturaBR)}"
    End Sub
    Private Sub XrLabel2_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles XrLabel2.BeforePrint
        Dim wsObservacaoPadrao As String = "Os valores referentes a RRT (Registro junto ao Conselho de Arquitetura) e taxa de análise/vistoria são de responsabilidade do cliente. O valor da taxa de RRT é de R$130,64 e o valor da taxa de análise/vistoria é calculado com base na área (m²) da edificação, tendo como média R$0,36/m² (apenas extintores) ou R$0,58/m² (hidrantes). A taxa mínima para análise é R$ 79,20 e, no caso de vistorias, a taxa mínima será R$279,82."
        XrLabel2.Text = $"OBS: {wsObservacaoPadrao}{vbCrLf} {MFRtfToString(GetCurrentColumnValue("ObservacaoOS"))}"
    End Sub
    Private Sub XrLabel4_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles XrLabel4.BeforePrint
        Dim wsValorServico As String = Convert.ToDecimal(GetCurrentColumnValue("ValorServicos")).ToString("F2")
        Dim wsValorExtenso As String = $"({GetCurrentColumnValue("Valorextenso")})"

        XrLabel4.Text = $"Valor do serviço: R$ {wsValorServico} {wsValorExtenso};"
    End Sub

    Private Sub XrLabel12_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles XrLabel12.BeforePrint
        XrLabel12.Text = "Validade: Esta proposta é válida por 30 (trinta) dias"
    End Sub
End Class