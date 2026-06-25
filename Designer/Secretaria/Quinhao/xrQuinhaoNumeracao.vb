Imports CEOSoftware.ADO
Imports CEOSoftware.Util

Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraReports.UI
Imports System.Data
Imports System.Drawing

Public Class xrQuinhaoNumeracao
    Inherits XtraReport

    Const LARGURA_TABELA As Single = 750

    Dim wiPageWidth As Integer = 0

    Private dtSituacoes As DataTable
    Private dtQuinhoes As DataTable

    Public Sub New()

        InitializeComponent()

    End Sub
    Private Function CorFundo(ByVal pSituacao As String) As Color
        Select Case pSituacao.ToUpper()

            Case "ATIVO"
                Return Color.White

            Case "INATIVO"
                Return Color.Yellow

            Case "REMIDO"
                Return Color.Turquoise

            Case "BENEMÉRITO", "BENEMERITO"
                Return Color.Silver

            Case "BLOQUEADO"
                Return Color.Red

            Case "EM REMISSÃO"
                Return Color.Salmon

            Case Else
                Return Color.LightGreen

        End Select
    End Function
    Private Function CorLetra(ByVal pSituacao As String) As Color
        If pSituacao.ToUpper = "BLOQUEADO" Then
            Return Color.White
        End If
        Return Color.Black
    End Function
    Public Sub CarregarRelatorio(ByVal dtSituacoes As DataTable,
                                 ByVal dtQuinhoes As DataTable)

        Me.dtSituacoes = dtSituacoes
        Me.dtQuinhoes = dtQuinhoes

        Me.pCodNomeUsuario.Value = woERP.Configuracao.Usuario.Nome
        Me.pCodNomeEmpresa.Value = woERP.Configuracao.Empresa.NomeFantasia
        Me.pVersao.Value = "1.00"
        Me.pNomeConsulta.Value = "Quinhão x Numeração"
        Me.pNomeRelatorio.Value = "Quinhão x Numeração"
        Me.pDataHoraEmissao.Value = woERP.dbADO.DataHoraAtualSGBD

        Const TOTAL_COLUNAS As Integer = 15
        Const ALTURA_CELULA As Single = 24

        '====================================================
        ' LEGENDA
        '====================================================

        Dim tableLegenda As New XRTable()

        tableLegenda.BeginInit()

        tableLegenda.LocationF = New PointF(0, 120)
        tableLegenda.WidthF = LARGURA_TABELA
        tableLegenda.Borders = BorderSide.All
        tableLegenda.Font = New Font("Tahoma", 8, FontStyle.Bold)
        tableLegenda.Name = "tableLegenda"

        Dim rowLegenda As New XRTableRow()

        Dim larguraLegenda As Single =
        LARGURA_TABELA / dtSituacoes.Rows.Count

        For Each drSituacao As DataRow In dtSituacoes.Rows

            Dim cellLegenda As New XRTableCell()

            cellLegenda.Text =
            drSituacao("NomeSituacaoCliente").ToString()

            cellLegenda.WidthF = larguraLegenda

            cellLegenda.Weight = 1

            cellLegenda.HeightF = ALTURA_CELULA

            cellLegenda.TextAlignment =
            DevExpress.XtraPrinting.TextAlignment.MiddleCenter

            cellLegenda.BackColor = CorFundo(drSituacao("NomeSituacaoCliente").ToString())
            cellLegenda.ForeColor = CorLetra(drSituacao("NomeSituacaoCliente").ToString())

            rowLegenda.Cells.Add(cellLegenda)

        Next

        tableLegenda.Rows.Add(rowLegenda)

        tableLegenda.EndInit()

        PageHeader.Controls.Add(tableLegenda)

        '====================================================
        ' DETAIL
        '====================================================

        Dim detail As DetailBand =
        CType(Me.Bands(BandKind.Detail), DetailBand)

        detail.HeightF = 2000

        '====================================================
        ' TABELA PRINCIPAL
        '====================================================

        Dim table As New XRTable()

        table.BeginInit()

        table.LocationF = New PointF(0, 0)

        table.WidthF = LARGURA_TABELA

        table.Borders = BorderSide.All

        Dim coluna As Integer = 0

        Dim row As XRTableRow = Nothing

        Dim larguraCelula As Single =
        LARGURA_TABELA / TOTAL_COLUNAS

        For Each dr As DataRow In dtQuinhoes.Rows

            If coluna = 0 Then

                row = New XRTableRow()

            End If

            Dim cell As New XRTableCell()

            cell.Text = dr("CodQuinhao").ToString()

            cell.WidthF = larguraCelula

            cell.Weight = 1

            cell.HeightF = ALTURA_CELULA

            cell.TextAlignment =
            DevExpress.XtraPrinting.TextAlignment.MiddleCenter

            cell.BackColor = CorFundo(dr("NomeSituacaoCliente").ToString())
            cell.ForeColor = CorLetra(dr("NomeSituacaoCliente").ToString())

            row.Cells.Add(cell)

            coluna += 1

            '========================================
            ' FECHOU 15 COLUNAS
            '========================================

            If coluna = TOTAL_COLUNAS Then

                table.Rows.Add(row)

                coluna = 0

            End If

        Next

        '====================================================
        ' COMPLETAR ÚLTIMA LINHA
        '====================================================

        If coluna > 0 Then

            While coluna < TOTAL_COLUNAS

                Dim cellVazia As New XRTableCell()

                cellVazia.Text = ""

                cellVazia.WidthF = larguraCelula

                cellVazia.Weight = 1

                cellVazia.HeightF = ALTURA_CELULA

                row.Cells.Add(cellVazia)

                coluna += 1

            End While

            table.Rows.Add(row)

        End If

        table.EndInit()

        detail.Controls.Add(table)
    End Sub

    Private Sub MFResumo()
        '====================================================
        ' RESUMO
        '====================================================
        PageHeader.Controls("tableLegenda").Visible = False

        Dim lblResumo As New XRLabel()

        lblResumo.Text = "Resumo"
        lblResumo.LocationF = New PointF(0, 0)
        lblResumo.SizeF = New SizeF(LARGURA_TABELA, 22)
        lblResumo.BackColor = Color.LightGray

        lblResumo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter

        ReportFooter.Controls.Add(lblResumo)

        '====================================================
        ' TABELA RESUMO
        '====================================================

        Dim tableResumo As New XRTable()

        tableResumo.BeginInit()
        tableResumo.LocationF = New PointF(22, 22)
        tableResumo.WidthF = LARGURA_TABELA - 100
        tableResumo.Borders = BorderSide.None
        tableResumo.Font = New Font("Tahoma", 8, FontStyle.Regular)
        '====================================================
        ' CABEÇALHO
        '====================================================

        Dim rowCabecalho As New XRTableRow()

        Dim cCodigo As New XRTableCell()
        cCodigo.Text = "Codigo"
        cCodigo.WidthF = 80
        cCodigo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft

        Dim cDescricao As New XRTableCell()
        cDescricao.Text = "Descrição"
        cDescricao.WidthF = 500
        cDescricao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft

        Dim cQtd As New XRTableCell()
        cQtd.Text = "Qtd"
        cQtd.WidthF = 100
        cQtd.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight

        rowCabecalho.Cells.Add(cCodigo)
        rowCabecalho.Cells.Add(cDescricao)
        rowCabecalho.Cells.Add(cQtd)

        tableResumo.Rows.Add(rowCabecalho)

        '====================================================
        ' DADOS
        '====================================================

        For Each drSituacao As DataRow In dtSituacoes.Rows

            Dim rowResumo As New XRTableRow()

            Dim cellCodigo As New XRTableCell()

            cellCodigo.Text =
                drSituacao("CodSituacaoCliente").ToString()

            cellCodigo.WidthF = 80

            cellCodigo.TextAlignment =
                DevExpress.XtraPrinting.TextAlignment.MiddleLeft

            Dim cellDescricao As New XRTableCell()

            cellDescricao.Text =
                drSituacao("NomeSituacaoCliente").ToString().ToUpper()

            cellDescricao.WidthF = 500

            cellDescricao.TextAlignment =
                DevExpress.XtraPrinting.TextAlignment.MiddleLeft

            Dim qtd As Integer =
                dtQuinhoes.Select(
                    "NomeSituacaoCliente = '" &
                    drSituacao("NomeSituacaoCliente").ToString().Replace("'", "''") &
                    "'").Length

            Dim cellQtd As New XRTableCell()

            cellQtd.Text = qtd.ToString("n0")

            cellQtd.WidthF = 100

            cellQtd.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight

            rowResumo.Cells.Add(cellCodigo)
            rowResumo.Cells.Add(cellDescricao)
            rowResumo.Cells.Add(cellQtd)

            tableResumo.Rows.Add(rowResumo)

        Next

        tableResumo.EndInit()

        ReportFooter.Controls.Add(tableResumo)
    End Sub

    ReadOnly Property ExisteLogo As Boolean
        Get
            Return Me.PageHeader.Controls("imgLogo") IsNot Nothing OrElse Me.Detail.Controls("imgLogo") IsNot Nothing
        End Get
    End Property
    Private Sub imgLogo_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles imgLogo.BeforePrint
        If Not ImagemLogo Is Nothing Then
            imgLogo.Image = ImagemLogo
        End If
    End Sub

    Private Sub ReportFooter_BeforePrint(sender As Object, e As Printing.PrintEventArgs) Handles ReportFooter.BeforePrint
        MFResumo()
    End Sub
End Class