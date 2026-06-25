Imports System.Data
Imports CEOSoftware.Util

Public Class xrCanhoto

    Public Property Danfe As Danfe

    Public Sub PreencherCanhoto()
        Dim waCampos As New List(Of String)
        Dim waValores As New List(Of String)
        Dim wsMsgRecebemosDe As String = "RECEBEMOS DE @RazaoSocial OS PRODUTOS CONSTANTES DA NOTA FISCAL INDICADA AO LADO"

        waCampos.Add("Numero")
        waCampos.Add("Serie")
        waCampos.Add("RecebemosDe")
        waCampos.Add("IdentificacaoCanhoto")

        waValores.Add(Danfe.NumeroNFe)
        waValores.Add(Danfe.SerieNFe)
        waValores.Add(wsMsgRecebemosDe.Replace("@RazaoSocial", Danfe.Empresa("RazaoSocial").ToString))
        waValores.Add(MFIdentificacaoCanhoto())

        If Danfe.DANFEImprimirCanhotoRodape Then
            Danfe.PreencherControle(gfCanhotoRodape.Controls, waCampos, waValores)
        Else
            Danfe.PreencherControle(ghCanhoto.Controls, waCampos, waValores)
        End If

    End Sub

    Private Function MFIdentificacaoCanhoto() As String
        Dim wsIdentificacaoCanhoto As New System.Text.StringBuilder
        Dim wsVencimentos As String = ""
        If Danfe.DANFEImprimirIdentificacaoCanhoto Then
            If Danfe.TipoAmbienteNFe = Imprime.Danfe.TipoAmbiente.Homologacao Then
                wsIdentificacaoCanhoto.Append(Danfe.CNT_RAZAO_SOCIAL_HOMOLOGACAO)
            Else
                wsIdentificacaoCanhoto.Append(Danfe.NotaSaida("NomeCliente").ToString)
            End If
            wsIdentificacaoCanhoto.Append(" (" & Danfe.NotaSaida("NomeCliente").ToString & ")")
            wsIdentificacaoCanhoto.Append(" - " & Danfe.CodCliente & "")
            wsIdentificacaoCanhoto.Append(" - R$ " & MFFormatarMoeda(MFVal(Danfe.NotaSaida("ValorNota").ToString)) & "")
            If Not MFEmpty(Danfe.NotaSaida("NomePortador").ToString) Then
                wsIdentificacaoCanhoto.Append(" - " & Danfe.NotaSaida("NomePortador").ToString & "")
            End If
            wsVencimentos = Danfe.Vencimentos()
            If wsVencimentos.Trim <> "" Then
                wsIdentificacaoCanhoto.Append(" - Vencimento(s): " & wsVencimentos)
            End If
            If Danfe.NotaSaida("NomeCondicao").ToString.Trim <> "" Then
                wsIdentificacaoCanhoto.Append(" - Cond. pagto. " & Danfe.NotaSaida("NomeCondicao").ToString)
            End If
        End If

        If Danfe.DANFEImprimirCodVendedorCanhoto AndAlso Danfe.DANFEImprimirNomeVendedor Then
            wsIdentificacaoCanhoto.Append(" Vend.: " & Danfe.NotaSaida("CodVendedor").ToString & " - " & Danfe.NotaSaida("NomeVendedor").ToString)
        ElseIf Danfe.DANFEImprimirCodVendedorCanhoto AndAlso Not Danfe.DANFEImprimirNomeVendedor Then
            wsIdentificacaoCanhoto.Append(" Vend.: " & Danfe.NotaSaida("CodVendedor").ToString)
        ElseIf Not Danfe.DANFEImprimirCodVendedorCanhoto AndAlso Danfe.DANFEImprimirNomeVendedor Then
            wsIdentificacaoCanhoto.Append(" Vend.: " & Danfe.NotaSaida("NomeVendedor").ToString)
        End If

        If Danfe.DANFEImprimirCodCargaCanhoto AndAlso MFVal(Danfe.NotaSaida("CodCarga").ToString) > 0 Then
            wsIdentificacaoCanhoto.Append("  Carga: " & Danfe.NotaSaida("CodCarga").ToString)
        End If

        Return wsIdentificacaoCanhoto.ToString
    End Function

End Class