Imports System.Data

Public Class fRenomear
    ''' <summary>
    ''' Valor antigo do layout/filtro a ter seu nome modificado
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property ValorAntigo As String = ""

    ''' <summary>
    ''' Nome do campo cujo valor será renomeado
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property CampoRenomear As String = ""

    ''' <summary>
    ''' Sinaliza que o usuário está criando um novo layout/filtro ao invés de renomear algum já existente
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property Novo As Boolean = False

    ''' <summary>
    ''' Pacote de dados que possui o campo informado em "CampoRenomear"
    ''' </summary>
    ''' <value></value>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Property PacoteDados As Tabelas.PacoteDados

    Public Property ConsultaRelatorioEmail As Tabelas.PacoteDados
    Public Property ConsultaRelatorioEmailLog As Tabelas.PacoteDados

    ''' <summary>
    ''' Atribui um valor para os campos e define sua visibilidade
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub fRenomear_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lbNomeAtual.Text = Me.ValorAntigo
        txNomeNovo.MensagemPadrao = Me.ValorAntigo

        If Me.Novo Then
            btExecutar.Location = New Drawing.Point(btExecutar.Location.X, txNomeNovo.Location.Y + 10)
            btExecutar.Text = "OK"

            txNomeNovo.Location = New Drawing.Point(lbNovoNome.Location.X, lbNovoNome.Location.Y)
            lbNovoNome.Location = New Drawing.Point(lbNomeAtual.Location.X, lbNomeAtual.Location.Y)

            lbNomeComponente.Visible = False
            lbNomeAtual.Visible = False
        End If

    End Sub

    ''' <summary>
    ''' Efetua a nomeação do campo informado, do pacote de dados informado
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <remarks></remarks>
    Private Sub btExecutar_Click(sender As Object, e As EventArgs) Handles btExecutar.Click
        If txNomeNovo.Text.Trim = "" Then
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Informe o novo nome a ser usado.", Excecao.ErroTipo.etValidacaoTela)
        Else
            If Me.PacoteDados.Tables.Select(Me.CampoRenomear & " = '" & txNomeNovo.Text & "'").Length >= 1 Then
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Nome informado já existe. Informe outro nome.", Excecao.ErroTipo.etValidacaoTela)
            Else
                MFAtribuirValorPacoteDados(Me.PacoteDados, {Me.CampoRenomear}, {lbNomeAtual.Text})

                If Me.PacoteDados.NomeTabela = "CONSULTARELATORIO" AndAlso Not Me.Novo Then
                    Dim waNomeCamposFiltrar As String() = {"NOMECONSULTA", Me.CampoRenomear}
                    Dim waValoresCamposFiltrar As String() = {Me.ConsultaRelatorioEmail.CampoPorNome("NOMECONSULTA"), lbNomeAtual.Text}

                    MFAtribuirValorPacoteDados(Me.ConsultaRelatorioEmail, waNomeCamposFiltrar, waValoresCamposFiltrar)
                    MFAtribuirValorPacoteDados(Me.ConsultaRelatorioEmailLog, waNomeCamposFiltrar, waValoresCamposFiltrar)
                End If

                Me.Close()
            End If
        End If
    End Sub

    Private Sub MFAtribuirValorPacoteDados(ByRef pPacoteDados As Tabelas.PacoteDados, ByVal pNomeCamposFiltrar As String(), ByVal pValoresCamposFiltrar As String())
        Dim iLinha As Integer = If(Me.Novo, pPacoteDados.Tables.Rows.Count - 1, pPacoteDados.ObterRegistroLinha(pNomeCamposFiltrar, pValoresCamposFiltrar))

        If iLinha >= 0 Then
            Dim waRegistro As Object() = New Object() {}

            If pPacoteDados.State = Tabelas.StateMode.smInactive Then
                pPacoteDados.Abrir()
            End If

            For i As Integer = 0 To pPacoteDados.Tables.Columns.Count - 1
                If pPacoteDados.Tables.Columns(i).ColumnName.ToUpper = Me.CampoRenomear.ToUpper Then
                    Util.AddItemArray(waRegistro, txNomeNovo.Text)
                Else
                    Util.AddItemArray(waRegistro, pPacoteDados.Rows(iLinha)(i))
                End If
            Next

            pPacoteDados.Editar()
            pPacoteDados.DeleteRow(pPacoteDados.Rows(iLinha))
            pPacoteDados.Tables.Rows.Add(waRegistro)
        End If
    End Sub
End Class
