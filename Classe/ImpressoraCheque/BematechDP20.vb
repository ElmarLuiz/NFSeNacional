Imports CEOSoftware

Imports Bematech.Perifericos

Imports System.Linq
Imports System.Xml.Linq

Public Class BematechDP20

#Region "Propriedades"
    Public Property Porta As String
    Public Property MoedaSingular As String
    Public Property MoedaPlural As String

    Public Property CodBanco As Integer

    Public Property ValorCheque As Double
    Public Property FavorecidoCheque As String
    Public Property CidadeCheque As String
    Public Property MensagemCheque As String
    Public Property DataCheque As String

    Public Property DigitosAno As Integer
#End Region

    Dim woCheque As New Bematech.Perifericos.Cheque

    Dim wcsConfig As CSConfiguracao

    Structure CSLinCol
        Dim Linha As Integer
        Dim Coluna As Integer
    End Structure

    Structure CSCol
        Dim Linha As Integer
        Dim Coluna As Integer
    End Structure

    Structure CSConfiguracao
        Dim Valor As CSLinCol
        Dim Extenso1 As CSLinCol
        Dim Extenso2 As CSLinCol
        Dim Favorecido As CSLinCol
        Dim Cidade As CSLinCol
        Dim Dia As CSCol
        Dim Mes As CSCol
        Dim Ano As CSCol
    End Structure

    Public Function Imprimir() As Boolean

        If Not MFLerConfiguracao() Then Return False

        woCheque.Valor = ValorCheque
        woCheque.Favorecido = FavorecidoCheque
        woCheque.Cidade = CidadeCheque
        woCheque.Mensagem = MensagemCheque

        If IsDate(DataCheque) Then
            woCheque.Data = CDate(DataCheque)
        Else
            woCheque.Data = Now.Date
        End If

        woCheque.NumeroBanco = CodBanco

        If Not MFValidaConfiguracao() Then Return False

        Try
            Dim woImpressora As New ImpressorasCheque.ImpressoraCheque(Porta)

            ''woImpressora.ProgramarBanco(CodBanco,
            ''                            wcsConfig.Valor.Linha, wcsConfig.Valor.Coluna,
            ''                            wcsConfig.Extenso1.Linha, wcsConfig.Extenso1.Coluna,
            ''                            wcsConfig.Extenso2.Linha, wcsConfig.Extenso2.Coluna,
            ''                            wcsConfig.Favorecido.Linha, wcsConfig.Favorecido.Coluna,
            ''                            wcsConfig.Cidade.Linha, wcsConfig.Cidade.Coluna,
            ''                           wcsConfig.Dia.Coluna, wcsConfig.Mes.Coluna, wcsConfig.Ano.Coluna)

            woImpressora.ProgramarDigitosAno(DigitosAno)
            woImpressora.ProgramarMoeda(MoedaSingular, MoedaPlural)
            woImpressora.Imprimir(woCheque)

            Return True
        Catch ex As Exception
            Throw New CEOSoftware.ERP.Excecao.CEOException(ex.Message.ToString, CEOSoftware.ERP.Excecao.ErroTipo.etAlerta)
            Return False
        End Try

    End Function

    Public Sub New()

        MFLimpaConfiguracao()

        Porta = "COM1"
        MoedaSingular = "real"
        MoedaPlural = "reais"

        DigitosAno = 4


        ValorCheque = 0
        FavorecidoCheque = ""
        MensagemCheque = ""
        DataCheque = ""

    End Sub

    Private Sub MFLimpaConfiguracao()

        wcsConfig.Valor.Linha = 0
        wcsConfig.Valor.Coluna = 0

        wcsConfig.Extenso1.Linha = 0
        wcsConfig.Extenso1.Coluna = 0

        wcsConfig.Extenso2.Linha = 0
        wcsConfig.Extenso2.Coluna = 0

        wcsConfig.Favorecido.Linha = 0
        wcsConfig.Favorecido.Coluna = 0

        wcsConfig.Cidade.Linha = 0
        wcsConfig.Cidade.Coluna = 0

        wcsConfig.Dia.Coluna = 0
        wcsConfig.Mes.Coluna = 0
        wcsConfig.Ano.Coluna = 0

    End Sub

    Private Function MFLerConfiguracao() As Boolean

        Dim waConfig As ArrayList

        MFLimpaConfiguracao()

        ''Ordem de Leitura
        ''0        1        2           3           4           5           6             7             8         9         10     11     12
        ''LinValor,ColValor,LinExtenso1,ColExtenso1,LinExtenso2,ColExtenso2,LinFavorecido,ColFavorecido,LinCidade,ColCidade,ColDia,ColMes,ColAno

        waConfig = Util.MFExplode(",", woERP.dbADO.ValorCampoString("Select Conteudo from ConfiguracaoVariavel where NomeVariavel = '" & MFNomeVariavel() & "'"))

        If waConfig.Count >= 13 Then
            wcsConfig.Valor.Linha = CInt(waConfig(0))
            wcsConfig.Valor.Coluna = CInt(waConfig(1))

            wcsConfig.Extenso1.Linha = CInt(waConfig(2))
            wcsConfig.Extenso1.Coluna = CInt(waConfig(3))

            wcsConfig.Extenso2.Linha = CInt(waConfig(4))
            wcsConfig.Extenso2.Coluna = CInt(waConfig(5))

            wcsConfig.Favorecido.Linha = CInt(waConfig(6))
            wcsConfig.Favorecido.Coluna = CInt(waConfig(7))

            wcsConfig.Cidade.Linha = CInt(waConfig(8))
            wcsConfig.Cidade.Coluna = CInt(waConfig(9))

            wcsConfig.Dia.Coluna = CInt(waConfig(10))
            wcsConfig.Mes.Coluna = CInt(waConfig(11))
            wcsConfig.Ano.Coluna = CInt(waConfig(12))

            MFLerConfiguracao = True
        Else
            Throw New CEOSoftware.ERP.Excecao.CEOException("Não encontrada configuração para o banco: " & CodBanco, CEOSoftware.ERP.Excecao.ErroTipo.etAlerta)

            MFLerConfiguracao = False
        End If

    End Function

    Private Function MFValidaConfiguracao() As Boolean

        If woCheque.Valor <= 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Valor do cheque não é válido !", CEOSoftware.ERP.Excecao.ErroTipo.etAlerta)
            Return False
        End If

        If woCheque.Cidade.Trim.Length = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Cidade deve ser informada !", CEOSoftware.ERP.Excecao.ErroTipo.etAlerta)
            Return False
        End If

        If Porta.Trim.Length = 0 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Porta de comunicação deve ser informada !", CEOSoftware.ERP.Excecao.ErroTipo.etAlerta)
            Return False
        End If

        If MoedaSingular.Trim.Length = 0 Then MoedaSingular = "real"
        If MoedaPlural.Trim.Length = 0 Then MoedaPlural = "reais"

        If CodBanco <= 0 Or CodBanco > 999 Then
            Throw New CEOSoftware.ERP.Excecao.CEOException("Código do banco não informado ou inválido !", CEOSoftware.ERP.Excecao.ErroTipo.etAlerta)
            Return False
        End If

        If DigitosAno <> 2 AndAlso DigitosAno <> 4 Then DigitosAno = 4

        Return True

    End Function

    Private Function MFNomeVariavel() As String

        Return "BematechDP20." & CodBanco

    End Function

End Class
