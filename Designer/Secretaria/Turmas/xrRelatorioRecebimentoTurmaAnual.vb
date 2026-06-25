Imports DevExpress.XtraReports.UI
Imports System.Data
Imports System.Drawing

Public Class xrRelatorioRecebimentoTurmas

    Public Sub New()
        InitializeComponent()
    End Sub

    ''' <summary>
    ''' Define o DataSource principal e os parâmetros do relatório anual de recebimento de turmas.
    ''' </summary>
    Public Sub CarregarRelatorio(ByVal dtRecebimentos As DataTable,
                                 ByVal codigoAtividade As Integer,
                                 ByVal descricaoAtividade As String,
                                 ByVal dataInicio As Date,
                                 ByVal dataFim As Date,
                                 ByVal horarioInicio As String,
                                 ByVal horarioFim As String,
                                 ByVal diaSemana As String,
                                 ByVal codigoTipo As Integer,
                                 ByVal tipoAtividade As String,
                                 ByVal valorSocio As Decimal,
                                 ByVal valorNaoSocio As Decimal,
                                 ByVal codigoProfessor As Integer,
                                 ByVal nomeProfessor As String,
                                 ByVal telefoneProfessor As String,
                                 ByVal permitidos As Integer,
                                 ByVal inscritos As Integer)

        Me.DataSource = dtRecebimentos
        Me.DataMember = ""

        Me.xrLblDataImpressao.Text = "Data : " & woERP.dbADO.DataHoraAtualSGBD.ToString("dd/MM/yyyy  HH:mm:ss")

        Me.Parameters("prmCodigoAtividade").Value = codigoAtividade
        Me.Parameters("prmDescricaoAtividade").Value = descricaoAtividade
        Me.Parameters("prmDataInicio").Value = FormatDateTime(dataInicio, DateFormat.ShortDate)
        Me.Parameters("prmDataFim").Value = If(FormatDateTime(dataFim, DateFormat.ShortDate) = "01/01/1900", "", FormatDateTime(dataFim, DateFormat.ShortDate))
        Me.Parameters("prmHorarioInicio").Value = FormatDateTime(horarioInicio, DateFormat.ShortTime)
        Me.Parameters("prmHorarioFim").Value = FormatDateTime(horarioFim, DateFormat.ShortTime)
        Me.Parameters("prmDiaSemana").Value = diaSemana
        Me.Parameters("prmCodigoTipo").Value = codigoTipo
        Me.Parameters("prmTipoAtividade").Value = tipoAtividade
        Me.Parameters("prmValorSocio").Value = valorSocio
        Me.Parameters("prmValorNaoSocio").Value = valorNaoSocio
        Me.Parameters("prmCodigoProfessor").Value = codigoProfessor
        Me.Parameters("prmNomeProfessor").Value = nomeProfessor
        Me.Parameters("prmTelefoneProfessor").Value = telefoneProfessor
        Me.Parameters("prmPermitidos").Value = permitidos
        Me.Parameters("prmInscritos").Value = inscritos

        Dim totalJaneiro As Decimal = SomarMes(dtRecebimentos, "Janeiro")
        Dim totalFevereiro As Decimal = SomarMes(dtRecebimentos, "Fevereiro")
        Dim totalMarco As Decimal = SomarMes(dtRecebimentos, "Marco")
        Dim totalAbril As Decimal = SomarMes(dtRecebimentos, "Abril")
        Dim totalMaio As Decimal = SomarMes(dtRecebimentos, "Maio")
        Dim totalJunho As Decimal = SomarMes(dtRecebimentos, "Junho")
        Dim totalJulho As Decimal = SomarMes(dtRecebimentos, "Julho")
        Dim totalAgosto As Decimal = SomarMes(dtRecebimentos, "Agosto")
        Dim totalSetembro As Decimal = SomarMes(dtRecebimentos, "Setembro")
        Dim totalOutubro As Decimal = SomarMes(dtRecebimentos, "Outubro")
        Dim totalNovembro As Decimal = SomarMes(dtRecebimentos, "Novembro")
        Dim totalDezembro As Decimal = SomarMes(dtRecebimentos, "Dezembro")

        Me.Parameters("prmTotalJaneiro").Value = totalJaneiro
        Me.Parameters("prmTotalFevereiro").Value = totalFevereiro
        Me.Parameters("prmTotalMarco").Value = totalMarco
        Me.Parameters("prmTotalAbril").Value = totalAbril
        Me.Parameters("prmTotalMaio").Value = totalMaio
        Me.Parameters("prmTotalJunho").Value = totalJunho
        Me.Parameters("prmTotalJulho").Value = totalJulho
        Me.Parameters("prmTotalAgosto").Value = totalAgosto
        Me.Parameters("prmTotalSetembro").Value = totalSetembro
        Me.Parameters("prmTotalOutubro").Value = totalOutubro
        Me.Parameters("prmTotalNovembro").Value = totalNovembro
        Me.Parameters("prmTotalDezembro").Value = totalDezembro

        BindText(Me.xrLblDetQuinhao, "CodigoAssociacao")
        BindText(Me.xrLblDetNomeSocio, "NomeAssociacao")
        BindText(Me.xrLblDetAno, "Ano")
        BindText(Me.xrLblDetJaneiro, "Janeiro", "{0:n2}")
        BindText(Me.xrLblDetFevereiro, "Fevereiro", "{0:n2}")
        BindText(Me.xrLblDetMarco, "Marco", "{0:n2}")
        BindText(Me.xrLblDetAbril, "Abril", "{0:n2}")
        BindText(Me.xrLblDetMaio, "Maio", "{0:n2}")
        BindText(Me.xrLblDetJunho, "Junho", "{0:n2}")
        BindText(Me.xrLblDetJulho, "Julho", "{0:n2}")
        BindText(Me.xrLblDetAgosto, "Agosto", "{0:n2}")
        BindText(Me.xrLblDetSetembro, "Setembro", "{0:n2}")
        BindText(Me.xrLblDetOutubro, "Outubro", "{0:n2}")
        BindText(Me.xrLblDetNovembro, "Novembro", "{0:n2}")
        BindText(Me.xrLblDetDezembro, "Dezembro", "{0:n2}")

        Detail.SortFields.Add(New GroupField("NomeSocio", XRColumnSortOrder.Ascending))
    End Sub

    Private Sub BindText(ByVal label As XRLabel, ByVal fieldName As String, Optional ByVal formatString As String = "")
        label.DataBindings.Clear()
        If String.IsNullOrEmpty(formatString) Then
            label.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, fieldName)})
        Else
            label.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding("Text", Nothing, fieldName, formatString)})
        End If
    End Sub

    Private Sub Detail_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles Detail.BeforePrint
        Dim tipoAssociacao As String = Convert.ToString(GetCurrentColumnValue("TipoAssociacao")).Trim()
        Dim corLinha As Color

        If String.Equals(tipoAssociacao, "Sócio", StringComparison.OrdinalIgnoreCase) Then
            corLinha = Color.RoyalBlue
        Else
            corLinha = Color.SeaGreen
        End If

        AplicarCorDetalhe(corLinha)
    End Sub

    Private Sub AplicarCorDetalhe(ByVal corLinha As Color)
        Detail.ForeColor = corLinha
        xrLblDetQuinhao.ForeColor = corLinha
        xrLblDetNomeSocio.ForeColor = corLinha
        xrLblDetAno.ForeColor = corLinha
        xrLblDetJaneiro.ForeColor = corLinha
        xrLblDetFevereiro.ForeColor = corLinha
        xrLblDetMarco.ForeColor = corLinha
        xrLblDetAbril.ForeColor = corLinha
        xrLblDetMaio.ForeColor = corLinha
        xrLblDetJunho.ForeColor = corLinha
        xrLblDetJulho.ForeColor = corLinha
        xrLblDetAgosto.ForeColor = corLinha
        xrLblDetSetembro.ForeColor = corLinha
        xrLblDetOutubro.ForeColor = corLinha
        xrLblDetNovembro.ForeColor = corLinha
        xrLblDetDezembro.ForeColor = corLinha
    End Sub
    Private Function SomarMes(ByVal tabela As DataTable, ByVal nomeColuna As String) As Decimal
        If tabela Is Nothing OrElse Not tabela.Columns.Contains(nomeColuna) Then
            Return 0D
        End If

        Dim total As Decimal = 0D
        For Each linha As DataRow In tabela.Rows
            If Not IsDBNull(linha(nomeColuna)) Then
                total += Convert.ToDecimal(linha(nomeColuna))
            End If
        Next
        Return total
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
End Class
