Imports DevExpress.XtraReports.UI
Imports System.Data

Public Class xrRelatorioMensalidadesTurma

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub CarregarRelatorio(ByVal dtMensalidades As DataTable,
                                 ByVal codigoAtividade As Integer,
                                 ByVal descricaoAtividade As String,
                                 ByVal dataInicioAtividade As Date,
                                 ByVal dataTerminoAtividade As Date,
                                 ByVal horarioInicio As String,
                                 ByVal horarioFim As String,
                                 ByVal diaSemana As String,
                                 ByVal codigoTipo As Integer,
                                 ByVal tipoAtividade As String,
                                 ByVal statusDescricao As String,
                                 ByVal codigoProfessor As Integer,
                                 ByVal nomeProfessor As String,
                                 ByVal permitidos As Integer,
                                 ByVal inscritos As Integer,
                                 ByVal valorProfessor As Decimal,
                                 ByVal valorClube As Decimal,
                                 ByVal dataInicialMovimento As Date,
                                 ByVal dataFinalMovimento As Date,
                                 Optional ByVal situacaoMensalidade As String = "Abertas/Pagas",
                                 Optional ByVal filtroDescricao As String = "Todos")

        Me.DataSource = dtMensalidades
        Me.DataMember = ""

        Me.xrLblDataImpressao.Text = "Data : " & woERP.dbADO.DataHoraAtualSGBD.ToString("dd/MM/yyyy HH:mm:ss")
        Me.xrLblSubTitulo.Text = "Mensalidades x Turma (" & situacaoMensalidade & ") - " & filtroDescricao & " - " & FormatDateTime(dataInicialMovimento, DateFormat.ShortDate) & " à " & FormatDateTime(dataFinalMovimento, DateFormat.ShortDate)

        Me.xrLblCodigoAtividade.Text = codigoAtividade.ToString()
        Me.xrLblDescricaoAtividade.Text = descricaoAtividade
        Me.xrLblInicio.Text = FormatDateTime(dataInicioAtividade, DateFormat.ShortDate)
        Me.xrLblTermino.Text = If(FormatDateTime(dataTerminoAtividade, DateFormat.ShortDate) = "01/01/1900", "", FormatDateTime(dataTerminoAtividade, DateFormat.ShortDate))
        Me.xrLblHorarioInicio.Text = FormatDateTime(horarioInicio, DateFormat.ShortTime)
        Me.xrLblHorarioFim.Text = FormatDateTime(horarioFim, DateFormat.ShortTime)
        Me.xrLblPermitidos.Text = permitidos.ToString()
        Me.xrLblInscritos.Text = inscritos.ToString()
        Me.xrLblValorProfessor.Text = valorProfessor.ToString("n2")
        Me.xrLblValorClube.Text = valorClube.ToString("n2")
        Me.xrLblDiaSemana.Text = diaSemana
        Me.xrLblCodigoTipo.Text = codigoTipo.ToString()
        Me.xrLblTipoAtividade.Text = tipoAtividade
        Me.xrLblStatus.Text = statusDescricao
        Me.xrLblCodigoProfessor.Text = codigoProfessor.ToString()
        Me.xrLblNomeProfessor.Text = nomeProfessor

        BindFirst(dtMensalidades, Me.xrLblDetQuinhao, "CodigoAssociacao")
        BindFirst(dtMensalidades, Me.xrLblDetAluno, "NomeAssociacao")
        BindFirst(dtMensalidades, Me.xrLblDetTitular, "NomeTitular")
        BindFirst(dtMensalidades, Me.xrLblDetCompetencia, "Competencia")
        BindFirst(dtMensalidades, Me.xrLblDetIdRecebimento, "Numero")
        BindFirst(dtMensalidades, Me.xrLblDetVencimento, "DataVencimento", "{0:dd/MM/yyyy}")
        BindFirst(dtMensalidades, Me.xrLblDetDataPagamento, "DataPagamento", "{0:dd/MM/yyyy}")
        BindFirst(dtMensalidades, Me.xrLblDetValor, "Valor", "{0:n2}")
        BindFirst(dtMensalidades, Me.xrLblDetValorPago, "ValorPago", "{0:n2}")

        Me.xrLblTotalRegistros.Text = TotalRegistros(dtMensalidades).ToString()
        Me.xrLblTotalValorPago.Text = SomarCampo(dtMensalidades, "ValorPago", "ValorPagto", "Valor").ToString("n2")

        Detail.SortFields.Clear()
        If dtMensalidades IsNot Nothing Then
            If dtMensalidades.Columns.Contains("NomeAssociacao") Then
                Detail.SortFields.Add(New GroupField("NomeAssociacao", XRColumnSortOrder.Ascending))
            ElseIf dtMensalidades.Columns.Contains("Aluno") Then
                Detail.SortFields.Add(New GroupField("Aluno", XRColumnSortOrder.Ascending))
            ElseIf dtMensalidades.Columns.Contains("NomeAluno") Then
                Detail.SortFields.Add(New GroupField("NomeAluno", XRColumnSortOrder.Ascending))
            End If
        End If
    End Sub

    Private Sub BindFirst(ByVal tabela As DataTable, ByVal label As XRLabel, ByVal nome As String, Optional formato As String = "")
        label.DataBindings.Clear()
        If tabela Is Nothing Then
            Return
        End If

        If String.IsNullOrEmpty(formato) Then
            label.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, nome)})
        Else
            label.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, nome, formato)})
        End If
    End Sub

    Private Function TotalRegistros(ByVal tabela As DataTable) As Integer
        If tabela Is Nothing Then
            Return 0
        End If
        Return tabela.Rows.Count
    End Function

    Private Function SomarCampo(ByVal tabela As DataTable, ByVal ParamArray nomes() As String) As Decimal
        If tabela Is Nothing Then
            Return 0D
        End If

        For Each nomeColuna As String In nomes
            If tabela.Columns.Contains(nomeColuna) Then
                Dim total As Decimal = 0D
                For Each linha As DataRow In tabela.Rows
                    If Not IsDBNull(linha(nomeColuna)) Then
                        total += Convert.ToDecimal(linha(nomeColuna))
                    End If
                Next
                Return total
            End If
        Next

        Return 0D
    End Function

    ReadOnly Property ExisteLogo As Boolean
        Get
            Return Me.ReportHeader.Controls("imgLogo") IsNot Nothing
        End Get
    End Property

    Private Sub imgLogo_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs)
        If Not ImagemLogo Is Nothing Then
            imgLogo.Image = ImagemLogo
        End If
    End Sub

    Private Sub xrLblDetDataPagamento_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles xrLblDetDataPagamento.BeforePrint
        If sender.text = "01/01/1900" Then
            sender.text = ""
        End If
    End Sub
End Class
