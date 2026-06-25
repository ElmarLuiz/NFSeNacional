Imports CEOSoftware.ADO
Imports CEOSoftware.Util

Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraReports.UI

Imports System.Drawing
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.Data

Public Class xrNovoRelatorio
    Inherits XtraReport

    Dim wiPageWidth As Integer = 0

    ReadOnly Property ExisteLogo As Boolean
        Get
            Return Me.PageHeader.Controls("imgLogo") IsNot Nothing OrElse Me.Detail.Controls("imgLogo") IsNot Nothing
        End Get
    End Property

#Region "Variáveis e Constantes"
    Dim woSQL As New SQL

    Dim dbADO As New Dados

    Const csFieldName As Integer = 0
    Const csCaption As Integer = 1
#End Region

    Public Sub New()

        InitializeComponent()

    End Sub

    Public Sub New(ByVal poDataSource As Object, ByVal poGrid As GridView)

        InitializeComponent()

        MFInicializa(poDataSource, poGrid, False)

    End Sub

    Public Sub New(ByVal poDataSource As Object, ByVal poGrid As GridView, ByVal pPaisagem As Boolean)

        InitializeComponent()

        MFInicializa(poDataSource, poGrid, pPaisagem)

    End Sub

    Public Sub MFInicializa(ByVal poDataSource As Object, ByVal poGrid As GridView, ByVal pPaisagem As Boolean)

        Dim waColumn(1, 0) As String

        Dim waTamanho As New ArrayList

        Me.Landscape = pPaisagem

        wiPageWidth = (Me.PageWidth - (Margins.Left + Margins.Right))

        If pPaisagem Then
            XrLine1.Size = New Size(wiPageWidth, XrLine1.Size.Height)
            XrPageInfo1.Location = New Point(wiPageWidth - XrPageInfo1.Size.Width, XrPageInfo1.LocationF.Y)
            XrLabel7.Location = New Point(wiPageWidth - XrLabel7.Size.Width, XrLabel7.LocationF.Y)
            XrLabel5.Location = New Point(wiPageWidth - XrLabel5.Size.Width, XrLabel5.LocationF.Y)
            XrLabel3.Location = New Point(wiPageWidth - XrLabel3.Size.Width, XrLabel3.LocationF.Y)
            XrLabel1.Location = New Point(wiPageWidth - XrLabel1.Size.Width, XrLabel1.LocationF.Y)
            XrLabel6.Location = New Point(wiPageWidth - (XrLabel6.Size.Width + XrLabel1.Size.Width), XrLabel6.LocationF.Y)
        End If

        Me.Margins.Right = 0
        Me.DataSource = poDataSource

        Dim wiTamanhoGrid As Integer = 0

        For i As Integer = 0 To poGrid.Columns.Count - 1
            If poGrid.Columns(i).Visible AndAlso poGrid.Columns(i).GroupIndex < 0 Then
                wiTamanhoGrid += poGrid.Columns(i).Width
            End If
        Next i

        '' 15/05/2015 - Alterado para criar os campos de acordo com a ordem visivel no Grid
        Dim wiCol As Integer = 0
        Dim wiTCols As Integer = poGrid.VisibleColumns.Count - 1

        While wiCol <= wiTCols
            For i As Integer = 0 To poGrid.Columns.Count - 1
                If poGrid.Columns(i).VisibleIndex = wiCol AndAlso poGrid.Columns(i).Visible AndAlso poGrid.Columns(i).GroupIndex < 0 Then
                    Dim wdlPerc As Double = ((poGrid.Columns(i).Width * 100) / wiTamanhoGrid)

                    If Not waColumn(0, 0) = Nothing Then
                        ReDim Preserve waColumn(1, waColumn.GetUpperBound(1) + 1)
                    End If

                    waColumn(csFieldName, waColumn.GetUpperBound(1)) = poGrid.Columns(i).FieldName
                    waColumn(csCaption, waColumn.GetUpperBound(1)) = poGrid.Columns(i).Caption

                    waTamanho.Add(Int(wdlPerc * wiPageWidth))

                    Exit For
                End If
            Next i

            wiCol += 1
        End While

        MFDetail(waColumn, waTamanho)

        '' Monta Grupos **************************************
        For i As Integer = poGrid.GroupCount - 1 To 0 Step -1
            MFGroupHeader(poGrid.GroupedColumns(i), i)

            Dim waLista = New ArrayList

            For j As Integer = poGrid.GroupSummary.Count - 1 To 0 Step -1
                If poGrid.Columns(poGrid.GroupSummary(j).FieldName).VisibleIndex >= 0 Then
                    '' Geovani - 15/05/2015
                    '' Na grid usada como exemplo, de 3 colunas definidas como Summary estavam aparecendo 6
                    '' como não foi encontrado o motivo ...
                    Dim wbExiste As Boolean = False

                    For Each woCol As GridColumn In waLista
                        If woCol.FieldName = poGrid.GroupSummary(j).FieldName Then
                            wbExiste = True
                            Exit For
                        End If
                    Next

                    If Not wbExiste Then waLista.Add(poGrid.Columns(poGrid.GroupSummary(j).FieldName))
                End If
            Next j

            If waLista.Count > 0 Then MFGroupFooter(waLista, i)
        Next i

        '' Monta ReportFooter **************************************
        Dim waRptFooter As New ArrayList

        For j As Integer = poGrid.GroupSummary.Count - 1 To 0 Step -1
            If poGrid.Columns(poGrid.GroupSummary(j).FieldName).VisibleIndex >= 0 Then
                '' Geovani - 15/05/2015
                '' Na grid usada como exemplo, de 3 colunas definidas como Summary estavam aparecendo 6
                '' como não foi encontrado o motivo ...
                Dim wbExiste As Boolean = False

                For Each woCol As GridColumn In waRptFooter
                    If woCol.FieldName = poGrid.GroupSummary(j).FieldName Then
                        wbExiste = True
                        Exit For
                    End If
                Next

                If Not wbExiste Then waRptFooter.Add(poGrid.Columns(poGrid.GroupSummary(j).FieldName))
            End If
        Next j

        If waRptFooter.Count > 0 Then MFReportFooter(waRptFooter)

    End Sub

#Region "Report"
    ''' <summary>
    ''' Preenhce o Detail do relatório
    ''' </summary>
    ''' <param name="paCampos">Campos que estão visíves na grid.</param>
    ''' <param name="paTamanho">Tamanho dos campos na grid.</param>
    ''' <remarks></remarks>
    Private Sub MFDetail(ByVal paCampos(,) As String, ByVal paTamanho As ArrayList)

        ''Dim wiPageWidth As Integer = (Me.PageWidth - (Margins.Left + IIf(Margins.Right = 0, 30, Margins.Right)))
        Dim wiCountColumn As Integer = paCampos.GetUpperBound(1)
        Dim wiColumnWidth As Integer = wiPageWidth \ (wiCountColumn + 1)

        Dim xrtTable1, xrtTable2 As New XRTable()
        Dim xrrRow1, xrrRow2 As New XRTableRow()
        Dim xrlLinha As New XRLine()

        xrlLinha.LineWidth = 1
        xrlLinha.Height = 2
        xrlLinha.Width = 779
        xrlLinha.Location = New Point(0, 80)

        For i As Integer = 0 To wiCountColumn
            '' Cabeçalho  ********************************
            Dim xrcCell As New XRTableCell()

            xrcCell.Name = "lbl" & paCampos(csFieldName, i).ToString()
            xrcCell.Font = New Font("Arial", 8, FontStyle.Bold)
            xrcCell.Padding = New PaddingInfo(2, 0, 0, 0)
            xrcCell.Width = CInt(Fix(paTamanho(i)))
            xrcCell.Text = paCampos(csCaption, i).ToString()
            xrcCell.WordWrap = False

            If paCampos(csFieldName, i).Contains("Data") Then
                xrcCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter

            ElseIf paCampos(csFieldName, i).Contains("Hora") Then
                xrcCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter

            ElseIf paCampos(csFieldName, i).Contains("Quantidade") OrElse paCampos(csFieldName, i).Contains("Peso") Then
                xrcCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
            ElseIf paCampos(csFieldName, i).Contains("Valor") OrElse paCampos(csFieldName, i).Contains("Total") OrElse paCampos(csFieldName, i).Contains("Perc") OrElse paCampos(csFieldName, i).Contains("Lucro") OrElse paCampos(csFieldName, i).Contains("Devolucao") Then
                xrcCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
            Else
                xrcCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
            End If

            xrrRow1.Cells.Add(xrcCell)

            '' Detalhe *****************************
            Dim xrcCell2 As New XRTableCell()

            If Not MFEmpty(xrcCell.Text) Then
                If paCampos(csFieldName, i).Contains("Data") Then
                    xrcCell2.DataBindings.Add("Text", Nothing, paCampos(csFieldName, i).ToString(), "{0:dd/MM/yy}")
                    xrcCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter

                ElseIf paCampos(csFieldName, i).Contains("Hora") Then
                    xrcCell2.DataBindings.Add("Text", Nothing, paCampos(csFieldName, i).ToString(), "{0:HH:mm}")
                    xrcCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter

                ElseIf paCampos(csFieldName, i).Contains("Quantidade") OrElse paCampos(csFieldName, i).Contains("Peso") Then
                    xrcCell2.DataBindings.Add("Text", Nothing, paCampos(csFieldName, i).ToString(), "{0:#,##0.000;##}")
                    xrcCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                ElseIf paCampos(csFieldName, i).Contains("Valor") OrElse paCampos(csFieldName, i).Contains("Total") OrElse paCampos(csFieldName, i).Contains("Perc") OrElse paCampos(csFieldName, i).Contains("Lucro") OrElse paCampos(csFieldName, i).Contains("Devolucao") Then
                    xrcCell2.DataBindings.Add("Text", Nothing, paCampos(csFieldName, i).ToString(), "{0:#,##0.00;##}")
                    xrcCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                Else
                    xrcCell2.DataBindings.Add("Text", Nothing, paCampos(csFieldName, i).ToString())
                    xrcCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
                End If

                xrcCell2.Name = "txt" & paCampos(csFieldName, i).ToString()
                xrcCell2.Font = New Font("Arial", 8, FontStyle.Regular)
                xrcCell2.Padding = New PaddingInfo(2, 0, 0, 0)
                xrcCell2.Width = CInt(Fix(paTamanho(i)))
                xrcCell2.WordWrap = False

                xrrRow2.Cells.Add(xrcCell2)
            End If
        Next i

        xrtTable1.Rows.Add(xrrRow1)
        xrtTable1.Height = 15
        xrtTable1.Width = wiPageWidth
        xrtTable1.Location = New Point(0, Bands(BandKind.PageHeader).Height - xrtTable1.Height)
        xrtTable1.Borders = BorderSide.Bottom

        xrtTable2.Rows.Add(xrrRow2)
        xrtTable2.Height = 12
        xrtTable2.Width = wiPageWidth
        xrtTable2.Padding = New PaddingInfo(2, 0, 0, 0)
        xrtTable2.Location = New Point(0, 4)

        Bands(BandKind.PageHeader).Controls.Add(xrtTable1)
        Bands(BandKind.Detail).Controls.Add(xrtTable2)
        Bands(BandKind.Detail).Height = 14
    End Sub

    ''' <summary>
    ''' Insere os agrupamentos se houver no layout da grid e se o usuário selecionar relatório pré-defindo.
    ''' </summary>
    ''' <param name="poColumn">Coluna a ser agrupada</param>
    ''' <param name="i"></param>
    ''' <remarks></remarks>
    Private Sub MFGroupHeader(ByVal poColumn As GridColumn, ByVal i As Integer)

        Dim ghGroupHeader As New GroupHeaderBand()

        ghGroupHeader.Height = 20
        ghGroupHeader.RepeatEveryPage = True

        Dim xrlLabel As New XRLabel()

        If poColumn.FieldName.Contains("Data") Then
            xrlLabel.DataBindings.Add("Text", Me.DataSource, poColumn.FieldName, "{0:dd/MM/yyyy}")
        ElseIf poColumn.FieldName.Contains("Hora") Then
            xrlLabel.DataBindings.Add("Text", Me.DataSource, poColumn.FieldName, "{0:HH:mm}")
        ElseIf poColumn.FieldName.Contains("Quantidade") Or poColumn.FieldName.Contains("Peso") Then
            xrlLabel.DataBindings.Add("Text", Me.DataSource, poColumn.FieldName, "{0:#,##0.000;##}")
        ElseIf poColumn.FieldName.Contains("Valor") Or poColumn.FieldName.Contains("Total") Or poColumn.FieldName.Contains("Lucro") Or poColumn.FieldName.Contains("Perc") Or poColumn.FieldName.Contains("Devolucao") Then
            xrlLabel.DataBindings.Add("Text", Me.DataSource, poColumn.FieldName, "{0:#,##0.00;##}")
        Else
            xrlLabel.DataBindings.Add("Text", Me.DataSource, poColumn.FieldName)
        End If

        xrlLabel.Text = poColumn.Caption
        xrlLabel.Size = New Size(300, 14)
        xrlLabel.Location = New Point(0 + i * 20, ghGroupHeader.Height - 14)
        xrlLabel.Font = New Font("Arial", 11, FontStyle.Bold)

        ghGroupHeader.Controls.Add(xrlLabel)

        Dim gfGroupField As GroupField

        If poColumn.SortOrder = ColumnSortOrder.Ascending Then
            gfGroupField = New GroupField(poColumn.FieldName, XRColumnSortOrder.Ascending)
        Else
            gfGroupField = New GroupField(poColumn.FieldName, XRColumnSortOrder.Descending)
        End If

        ghGroupHeader.GroupFields.Add(gfGroupField)

        Me.Bands.Add(ghGroupHeader)
    End Sub

    Private Sub MFGroupFooter(ByVal paColumn As ArrayList, ByVal i As Integer)

        Dim ghbGroupFooter As New GroupFooterBand()

        ghbGroupFooter.Height = 20
        ghbGroupFooter.RepeatEveryPage = True
        ghbGroupFooter.KeepTogether = True

        Dim xrlLabel As New XRLabel()

        xrlLabel.Text = "Subtotal"
        xrlLabel.AutoWidth = True
        xrlLabel.Font = New Font("Arial", 8, FontStyle.Bold)
        xrlLabel.Size = New Size(58, 14)
        xrlLabel.Location = New Point(0, 5)

        ghbGroupFooter.Controls.Add(xrlLabel)

        For Each pColumn As GridColumn In paColumn
            xrlLabel = New XRLabel()

            If pColumn.FieldName.Contains("Data") Then
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName, "{0:dd/MM/yyyy}")
                xrlLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
                xrlLabel.Summary.FormatString = "{0:dd/MM/yyyy}"
            ElseIf pColumn.FieldName.Contains("Hora") Then
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName, "{0:HH:mm}")
                xrlLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
                xrlLabel.Summary.FormatString = "{0:HH:mm}"
            ElseIf pColumn.FieldName.Contains("Quantidade") OrElse pColumn.FieldName.Contains("Peso") Then
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName, "{0:#,##0.000;##}")
                xrlLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                xrlLabel.Summary.FormatString = "{0:#,##0.000;##}"
            ElseIf pColumn.FieldName.Contains("Valor") OrElse pColumn.FieldName.Contains("Total") Or pColumn.FieldName.Contains("Lucro") OrElse pColumn.FieldName.Contains("Perc") OrElse pColumn.FieldName.Contains("Devolucao") Then
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName, "{0:#,##0.00;##}")
                xrlLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                xrlLabel.Summary.FormatString = "{0:#,##0.00;##}"
            Else
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName)
            End If

            xrlLabel.Text = pColumn.Caption
            xrlLabel.Size = New Size(300, 14)
            xrlLabel.Location = New Point(0 + i * 20, 10)
            xrlLabel.Font = New Font("Arial", 8, FontStyle.Bold)
            xrlLabel.Summary.Running = SummaryRunning.Group
            xrlLabel.Tag = pColumn.SummaryItem.Tag

            Dim woCel As XRControl = Me.FindControl("txt" & pColumn.FieldName, True)
            If woCel.Name <> "" Then
                xrlLabel.Size = New Size(woCel.Size.Width, 14)
                xrlLabel.Location = New Point(woCel.Location.X, 5)
            End If

            Select Case pColumn.SummaryItem.SummaryType
                Case SummaryItemType.Average
                    xrlLabel.Summary.Func = SummaryFunc.Avg
                Case SummaryItemType.Count
                    xrlLabel.Summary.Func = SummaryFunc.Count
                Case SummaryItemType.Custom
                    xrlLabel.Summary.Func = SummaryFunc.Custom
                Case SummaryItemType.Max
                    xrlLabel.Summary.Func = SummaryFunc.Max
                Case SummaryItemType.Min
                    xrlLabel.Summary.Func = SummaryFunc.Min
                Case SummaryItemType.None
                    ''xrlLabel.Summary.Func = SummaryFunc.
                Case SummaryItemType.Sum
                    xrlLabel.Summary.Func = SummaryFunc.DSum
            End Select

            ghbGroupFooter.Controls.Add(xrlLabel)
        Next

        Dim woLine As New XRLine

        woLine.LineStyle = Drawing2D.DashStyle.Dot
        woLine.LocationF = New Point(0, 21)
        woLine.Size = New Size(wiPageWidth, 2)

        ghbGroupFooter.Controls.Add(woLine)

        Me.Bands.Add(ghbGroupFooter)
    End Sub

    Private Sub MFReportFooter(ByVal paColumn As ArrayList)

        Dim ghbReportFooter As New ReportFooterBand()

        ghbReportFooter.Height = 20
        ghbReportFooter.KeepTogether = True

        Dim xrlLabel As New XRLabel()

        xrlLabel.Text = "Total Geral"
        xrlLabel.AutoWidth = True
        xrlLabel.Font = New Font("Arial", 8, FontStyle.Bold)
        xrlLabel.Size = New Size(58, 14)
        xrlLabel.Location = New Point(0, 5)

        ghbReportFooter.Controls.Add(xrlLabel)

        For Each pColumn As GridColumn In paColumn
            xrlLabel = New XRLabel()

            If pColumn.FieldName.Contains("Data") Then
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName, "{0:dd/MM/yyyy}")
                xrlLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
                xrlLabel.Summary.FormatString = "{0:dd/MM/yyyy}"
            ElseIf pColumn.FieldName.Contains("Hora") Then
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName, "{0:HH:mm}")
                xrlLabel.Summary.FormatString = "{0:HH:mm}"
                xrlLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
            ElseIf pColumn.FieldName.Contains("Quantidade") OrElse pColumn.FieldName.Contains("Peso") Then
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName, "{0:#,##0.000;##}")
                xrlLabel.Summary.FormatString = "{0:#,##0.000;##}"
                xrlLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
            ElseIf pColumn.FieldName.Contains("Valor") OrElse pColumn.FieldName.Contains("Total") Or pColumn.FieldName.Contains("Lucro") OrElse pColumn.FieldName.Contains("Perc") OrElse pColumn.FieldName.Contains("Devolucao") Then
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName, "{0:#,##0.00;##}")
                xrlLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
                xrlLabel.Summary.FormatString = "{0:#,##0.00;##}"
            Else
                xrlLabel.DataBindings.Add("Text", Me.DataSource, pColumn.FieldName)
            End If

            xrlLabel.Text = pColumn.Caption
            xrlLabel.Size = New Size(300, 14)
            xrlLabel.Location = New Point(20, 10)
            xrlLabel.Font = New Font("Arial", 8, FontStyle.Bold)
            xrlLabel.Summary.Running = SummaryRunning.Report
            xrlLabel.Tag = pColumn.SummaryItem.Tag

            Dim woCel As XRControl = Me.FindControl("txt" & pColumn.FieldName, True)
            If woCel.Name <> "" Then
                xrlLabel.Size = New Size(woCel.Size.Width, 14)
                xrlLabel.Location = New Point(woCel.Location.X, 5)
            End If

            Select Case pColumn.SummaryItem.SummaryType
                Case SummaryItemType.Average
                    xrlLabel.Summary.Func = SummaryFunc.Avg
                Case SummaryItemType.Count
                    xrlLabel.Summary.Func = SummaryFunc.Count
                Case SummaryItemType.Custom
                    xrlLabel.Summary.Func = SummaryFunc.Custom
                Case SummaryItemType.Max
                    xrlLabel.Summary.Func = SummaryFunc.Max
                Case SummaryItemType.Min
                    xrlLabel.Summary.Func = SummaryFunc.Min
                Case SummaryItemType.None
                    ''xrlLabel.Summary.Func = SummaryFunc.
                Case SummaryItemType.Sum
                    xrlLabel.Summary.Func = SummaryFunc.DSum
            End Select

            ghbReportFooter.Controls.Add(xrlLabel)
        Next

        Dim woLine As New XRLine

        woLine.LineStyle = Drawing2D.DashStyle.Solid
        woLine.Location = New Point(0, 2)
        woLine.Size = New Size(wiPageWidth, 2)

        ghbReportFooter.Controls.Add(woLine)

        Me.Bands.Add(ghbReportFooter)
    End Sub

#End Region

    Private Sub imgLogo_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles imgLogo.BeforePrint
        If Not ImagemLogo Is Nothing Then
            imgLogo.Image = ImagemLogo
        End If
    End Sub
End Class