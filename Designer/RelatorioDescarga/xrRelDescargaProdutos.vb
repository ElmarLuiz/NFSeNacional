Imports CEOSoftware.Util
Imports DevExpress.XtraReports.UI
Imports System.Data
Public Class xrRelDescargaProdutos
    Private dtTabelaDescargaProdutos As New DataTable
    Private dtTabelaFormaPagamento As New DataTable
    Private dtTabelaPortador As New DataTable
    Private dtTabelaTipoDocumento As New DataTable
    Private woRelDescarga_FormaPagamento As New xrRelDescarga_FormaPagamento
    Private woRelDescarga_Portador As New xrRelDescarga_Portador
    Private woRelDescarga_TipoDocumento As New xrRelDescarga_TipoDocumento

    Dim waNumeros As New ArrayList
    Dim wsDataInicio As String
    Dim wsDataTermino As String

    Public Enum AgruparPor
        DataEmissao = 0
        Cliente = 1
        Vendedor = 2
    End Enum
    Public Sub New(ByVal pDataInicio As String, pDatatermino As String)
        ' This call is required by the designer.
        InitializeComponent()
        Dim wsTag, wsFormat As String

        wsDataInicio = pDataInicio
        wsDataTermino = pDatatermino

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
    Public Sub Imprime(ByVal pAgruparPor As Integer, ByVal pFiltro As String)
        If pAgruparPor = AgruparPor.DataEmissao Then
            lbData.Visible = True
            label2.Visible = True
            GroupHeader1.GroupFields.Add(New GroupField("DataEmissao"))
        ElseIf pAgruparPor = AgruparPor.Cliente Then
            lbCliente.Visible = True
            lbCliente.LocationFloat = New DevExpress.Utils.PointFloat(2.863388!, 0!)
            XrLabel8.Visible = True
            XrLabel8.LocationFloat = label2.LocationFloat
            GroupHeader1.GroupFields.Add(New GroupField("NomeCliente"))
        Else
            lbVendedor.Visible = True
            lbVendedor.LocationFloat = New DevExpress.Utils.PointFloat(2.863388!, 0!)
            XrLabel9.Visible = True
            XrLabel9.LocationFloat = label2.LocationFloat
            GroupHeader1.GroupFields.Add(New GroupField("NomeVendedor"))
        End If
        GroupHeader2.GroupFields.Add(New GroupField("Numero"))

        dtTabelaDescargaProdutos = woERP.dbADO.DataTable($"Select * From CnsDescargaProdutos WITH (NOLOCK) where {pFiltro}")

        If dtTabelaDescargaProdutos.Rows.Count = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Não foram encontradas notas com os filtros informados.", ERP.Excecao.ErroTipo.etAlerta)
        End If
        Me.DataSource = dtTabelaDescargaProdutos

        Me.ShowPreviewDialog()
    End Sub
    Private Sub ReportFooter_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles ReportFooter.BeforePrint
        For Each worow In dtTabelaDescargaProdutos.Rows
            waNumeros.Add(worow("Numero"))
        Next

        '*************** Forma Pagamento ***************
        dtTabelaFormaPagamento = woERP.dbADO.DataTable($"SELECT (CONVERT(NVARCHAR(2),NSCP.CodCondicao) +'- '+ CP.NomeCondicao)  as CondicaoPagamento,SUM(ValorCondicao) AS ValorSomaCondicao FROM NotaSaidaCondicaoPagamento NSCP WITH(NOLOCK)
                                                         INNER JOIN NotaSaida AS NS WITH(NOLOCK) ON NS.Numero = NSCP.Numero  and NS.CodEmpresa=NSCP.CodEmpresa
                                                         INNER JOIN CondicaoPagamento AS CP WITH(NOLOCK) ON CP.CodCondicao = NSCP.CodCondicao 
                                                         WHERE NS.Numero in ('{MFImplode("','", waNumeros)}') 
                                                         GROUP by NSCP.CodCondicao,CP.NomeCondicao")
        woRelDescarga_FormaPagamento.DataSource = dtTabelaFormaPagamento
        Me.xrFormasPagamento.ReportSource = woRelDescarga_FormaPagamento
        '*************** Forma Pagamento ***************

        '*************** Portador ***************
        dtTabelaPortador = woERP.dbADO.DataTable($"SELECT (CONVERT(NVARCHAR(2),P.CodPortador) +'- '+ P.NomePortador)  as Portador,SUM(ValorCondicao) AS ValorSomaPortador FROM NotaSaidaCondicaoPagamento NSCP WITH(NOLOCK)
                                                   INNER JOIN NotaSaida AS NS ON NS.Numero = NSCP.Numero and NS.CodEmpresa=NSCP.CodEmpresa 
                                                   INNER JOIN CondicaoPagamento AS CP WITH(NOLOCK) ON CP.CodCondicao = NSCP.CodCondicao 
                                                   INNER JOIN Portadores AS P WITH(NOLOCK) ON P.CodPortador = CP.CodPortador	
                                                   WHERE NS.Numero in ('{MFImplode("','", waNumeros)}')
                                                   GROUP by P.CodPortador,p.NomePortador")
        woRelDescarga_Portador.DataSource = dtTabelaPortador
        Me.XrPortador.ReportSource = woRelDescarga_Portador
        '*************** Portador ***************

        '*************** TipoDocumento ***************
        dtTabelaTipoDocumento = woERP.dbADO.DataTable($"SELECT (CONVERT(NVARCHAR(2),Tp.CodTipoDocumento) +'- '+ Tp.NomeTipoDocumento)  as TipoDocumento ,SUM(ValorCondicao) AS ValorSomaDocumento FROM NotaSaidaCondicaoPagamento NSCP WITH(NOLOCK)
                                                        INNER JOIN NotaSaida AS NS WITH(NOLOCK) ON NS.Numero = NSCP.Numero and NS.CodEmpresa=NSCP.CodEmpresa
                                                        INNER JOIN CondicaoPagamento AS CP WITH(NOLOCK) ON CP.CodCondicao = NSCP.CodCondicao 
                                                        INNER JOIN TipoDocumento AS TP WITH(NOLOCK) ON TP.CodTipoDocumento=CP.CodTipoDocumento 
                                                        WHERE NS.Numero in ('{MFImplode("','", waNumeros)}')
                                                        GROUP by TP.CodTipoDocumento,TP.NomeTipoDocumento")

        woRelDescarga_TipoDocumento.DataSource = dtTabelaTipoDocumento
        Me.XrTipoDocumento.ReportSource = woRelDescarga_TipoDocumento
        '*************** TipoDocumento ***************
    End Sub
    Private Sub XrLabel3_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel3.BeforePrint
        XrLabel3.Text = $"{woERP.Configuracao.Empresa.Codigo}- {woERP.Configuracao.Empresa.NomeFantasia}"
    End Sub
    Private Sub XrLabel1_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel1.BeforePrint
        XrLabel1.Text = $"Período {wsDataInicio} até {wsDataTermino}"
    End Sub
    Private Sub GroupHeader2_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles GroupHeader2.BeforePrint
        If GetCurrentColumnValue("CodProduto") & "" = "" Then
            lbDescricao.Visible = False
            lbCodOriginal.Visible = False
            lbCodProduto.Visible = False
            lbQuantidade.Visible = False
            lbUnidade.Visible = False
            lbPreco.Visible = False
            lbdesconto.Visible = False
            lbTotal.Visible = False
        Else
            lbDescricao.Visible = True
            lbCodOriginal.Visible = True
            lbCodProduto.Visible = True
            lbQuantidade.Visible = True
            lbUnidade.Visible = True
            lbPreco.Visible = True
            lbdesconto.Visible = True
            lbTotal.Visible = True
        End If
    End Sub
    Private Sub XrLabel30_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel30.BeforePrint
        XrLabel30.Text = $"{woERP.Configuracao.Usuario.Codigo} - {woERP.Configuracao.Usuario.Nome}"
    End Sub
End Class