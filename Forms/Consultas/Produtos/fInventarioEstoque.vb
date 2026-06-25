Imports CEOSoftware.ERP.Cadastros.Dados
Imports System.Data
Imports CEOSoftware.Util
Imports CSText

Public Class fInventarioEstoque
    Inherits CEOSoftware.ERP.Forms.CSForm

    Private Property DataSourceRelatorio As DataTable = Nothing

    Public Overloads Shared Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout, Optional ByVal ObterPercComissao As CEOSoftware.ERP.Calculos.IObterValorComissao = Nothing)
        Dim woForm As New fInventarioEstoque
        Try
            If Not woForm.DesignMode Then
                woForm.cnsEstoque.AbrirConsulta(pNomeConsulta, pTipoLayout)
            End If
        Catch ex As Exception
            woForm = Nothing
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(ex)
        End Try
    End Sub

    Private Sub cnsEstoque_AntesAbrirConsulta(ByRef sender As System.Object, ByVal NomeConsulta As System.String, ByVal TipoLayout As Base.TipoLayout) Handles cnsEstoque.AntesAbrirConsulta
        Dim woBetween As ucBetween = cnsEstoque.ParametroItem("clnDataValidade").Controle

        If woBetween.Values(0).Trim = "" OrElse woBetween.Values(1).Trim = "" Then
            woBetween.Values(0) = Now.AddDays(-7)
            woBetween.Values(1) = Now
        End If
    End Sub


    Private Sub cnsEstoque_AntesAbrirRelatorio(ByRef sender As System.Object, ByVal NomeRelatorio As System.String, ByRef DataSource As System.Object) Handles cnsEstoque.AntesAbrirRelatorio
        If NomeRelatorio.ToUpper = "PRODUTO X CLIENTE - RESUMIDO (NUMSERIE)" OrElse NomeRelatorio.ToUpper = "CLIENTE X PRODUTO - RESUMIDO (NUMSERIE)" Then

            If DataSource.GetType.Name.ToUpper = "DATATABLE" Then
                ''Como o datasorce do relatorio é modificado para exibir as series agrupadas
                ''é necessario voltar o datasource para o que era no inicio para não ocorrer erro nos outros relatorios desta consulta
                DataSourceRelatorio = New DataTable

                Dim XML As System.IO.TextWriter = New System.IO.StringWriter()
                CType(DataSource, DataTable).WriteXml(XML)
                Dim XMLFinal As System.IO.TextReader = New System.IO.StringReader(XML.ToString)

                DataSourceRelatorio = CType(DataSource, DataTable).Clone
                DataSourceRelatorio.ReadXml(XMLFinal)

                Dim woTabela As DataTable = CType(DataSource, DataTable).Clone()
                woTabela.Rows.Clear()

                ''Ordenando o datasource por CodProduto e NumSerie
                Dim woDataView As New DataView(CType(DataSource, DataTable))
                woDataView.Sort = "CodProduto, NumSerie, CodCliente"
                DataSource = woDataView.Table

                Dim woDataSource As DataTable = CType(DataSource, DataTable)

                Dim wiSerieInicial As Integer = -1
                Dim woRowAnterior As DataRow = Nothing
                For Each woRow As DataRow In CType(DataSource, DataTable).Rows
                    If woRow("NumSerie").ToString <> "" Then
                        If wiSerieInicial = -1 Then
                            wiSerieInicial = woRow("NumSerie")
                            woRowAnterior = woRow
                        Else
                            If (MFVal(woRowAnterior("NumSerie").ToString) + 1) = MFVal(woRow("NumSerie").ToString) AndAlso woRowAnterior("CodCliente") = woRow("CodCliente") AndAlso woRowAnterior("CodProduto") = woRow("CodProduto") Then
                                woRowAnterior("NumSerie") = woRow("NumSerie")
                            Else
                                Dim wsNumSerie As String = (wiSerieInicial & IIf(woRowAnterior("NumSerie") <> wiSerieInicial, " a " & woRowAnterior("NumSerie"), "")).ToString
                                MFAdicionarLinhaDataTable(woTabela, woRowAnterior, wsNumSerie)

                                wiSerieInicial = woRow("NumSerie")
                                woRowAnterior = woRow
                            End If
                        End If
                    Else
                        MFAdicionarLinhaDataTable(woTabela, woRow, woRow("NumSerie").ToString)
                    End If

                Next

                DataSource = woTabela
            End If
        End If
    End Sub

    Private Sub cnsEstoque_DepoisAbrirRelatorio(ByRef sender As System.Object, ByVal NomeRelatorio As System.String, ByRef DataSource As System.Object) Handles cnsEstoque.DepoisAbrirRelatorio
        If NomeRelatorio.ToUpper = "PRODUTO X CLIENTE - RESUMIDO (NUMSERIE)" OrElse NomeRelatorio.ToUpper = "CLIENTE X PRODUTO - RESUMIDO (NUMSERIE)" Then
            If Not DataSourceRelatorio Is Nothing Then
                DataSource = DataSourceRelatorio
                DataSourceRelatorio = Nothing
            End If
        End If
    End Sub

    Private Sub MFAdicionarLinhaDataTable(ByRef pTable As DataTable, ByVal pRow As DataRow, ByVal pNumSerie As String)
        Dim woNewRow As DataRow = pTable.NewRow
        woNewRow("CodProduto") = pRow("CodProduto")
        woNewRow("DescricaoProduto") = pRow("DescricaoProduto")
        woNewRow("CustoMedio") = pRow("CustoMedio")
        woNewRow("Local") = pRow("Local")
        woNewRow("CodCliente") = pRow("CodCliente")
        woNewRow("NomeCliente") = pRow("NomeCliente")
        woNewRow("Unidade") = pRow("Unidade")
        woNewRow("NumLote") = pRow("NumLote")
        woNewRow("DataValidade") = pRow("DataValidade")
        woNewRow("DataMovimento") = pRow("DataMovimento")
        woNewRow("Quantidade") = pRow("Quantidade")
        woNewRow("NumSerie") = pNumSerie
        woNewRow("NomeGrupo") = pRow("NomeGrupo")

        pTable.Rows.Add(woNewRow)
    End Sub
End Class