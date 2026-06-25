Imports System.Text
Imports CEOSoftware.ERP.Excecao
Imports CEOSoftware.Util

Public Class Balanca
    Declare Function PegaPeso Lib "P05.DLL" (ByVal pOpcaoEscrita As Integer, ByVal pPeso As StringBuilder, ByVal pDiretorio As String) As Integer
    Declare Function AbrePorta Lib "P05.DLL" (ByVal pPorta As Integer, ByVal pBaudRate As Integer, ByVal pDataBits As Integer, ByVal pParidade As Integer) As Integer
    Declare Function FechaPorta Lib "P05.DLL" () As Integer

    Public Function ConectarBalanca(ByVal pPorta As Integer, ByVal pBaudRate As Integer, ByVal pDataBits As Integer, ByVal pParidade As Integer, ByVal pTesteConexao As Boolean) As Double
        Dim wdQuantidade As Double = 0
        Dim wiRetorno As Integer
        Dim wsPeso As New StringBuilder

        'Porta : 1=com1 2=com2 3=com3
        'Bitrate: 0=2400 1=4800 2=9600
        'Databits: 0=7 1=8
        'Paridade: 0=nenhum 1=ímpar 2=par 3=espaço 

        'Padrão: porta 1     velocidade 4800,    bits 8     paridade nenhuma
        Try
            Try
                wiRetorno = AbrePorta(pPorta, pBaudRate, pDataBits, pParidade)
            Catch ex As Exception
                CEOException.ShowDialog(ex.Message, ErroTipo.etAlerta)
            End Try

            'Testando comunicação com a porta
            If wiRetorno <> 1 Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("Erro ao Comunicar com a Balança.", CEOSoftware.ERP.Excecao.ErroTipo.etAlerta)
            End If

            'Retornando o peso da balança
            For i As Integer = 1 To 7
                wiRetorno = PegaPeso(0, wsPeso, "C:\")
            Next

            If Not pTesteConexao Then
                If wiRetorno <> 1 Then
                    While wiRetorno <> 1 AndAlso MFPerguntaSimNao("Não foi possível pegar o Peso. Deseja tentar novamente ?") = MsgBoxResult.Yes
                        For i As Integer = 1 To 7
                            wiRetorno = PegaPeso(0, wsPeso, "C:\")
                        Next
                        wdQuantidade = CInt(MFVal(wsPeso.ToString)) / 1000
                    End While
                Else
                    wdQuantidade = CInt(MFVal(wsPeso.ToString)) / 1000
                End If
            End If
            Try
                wiRetorno = FechaPorta()
            Catch ex As Exception
                CEOException.ShowDialog(ex.Message, ErroTipo.etAlerta)
            End Try

            If wiRetorno <> 1 Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("Erro ao fechar a porta.", CEOSoftware.ERP.Excecao.ErroTipo.etAlerta)
            ElseIf pTesteConexao Then
                Throw New CEOSoftware.ERP.Excecao.CEOException("Teste de comunicação efetuado com sucesso.", CEOSoftware.ERP.Excecao.ErroTipo.etAlerta)
            End If

            Return wdQuantidade
        Catch ex As Exception
            CEOException.ShowDialog(ex.Message, ErroTipo.etAlerta)
        End Try
        Return wdQuantidade
    End Function
End Class
