Imports CEOSoftware.Util
Imports System.Text

Public Module mdlImprime
    Private woImagem As System.Drawing.Image = Nothing
    Private wsDirLayout As String = ""
    Private wsDirRelatorio As String = ""
    
#Region "Enum"
    Public Enum OpcaoSalvar
        osAutomatico
        osConfirmacao
        osNaoSalvar
    End Enum
    Public Enum ConfiguracaoConsulta
        ccLer
        ccGravar
    End Enum
    Public Enum AbaExibicao
        aeLayouts
        aeRelatorios
    End Enum
    Enum BotoesMenu
        bmNovo
        bmAlterar
        bmImportar
        bmExportar
        bmEmail
        bmSalvar
        bmExcluir
    End Enum
#End Region

#Region "Propriedades"
    Public Property DirLayout As String
        Get
            If MFEmpty(wsDirLayout) Then
                wsDirLayout = $"{Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)}\CEOSoftware\Layouts\"
                If Not MFExisteDiretorio(wsDirLayout) Then
                    MFCriarPasta(wsDirLayout)

                    '' Geovani - solução quando não consegue criar a pasta
                    If Not MFExisteDiretorio(wsDirLayout) Then
                        wsDirLayout = $"{woERP.Diretorio.Aplicacao}\Usuarios\{woERP.Configuracao.Usuario.Nome}\Layouts\"
                        MFCriarPasta(wsDirLayout)
                    End If
                End If
            End If

            Return wsDirLayout
        End Get
        Set(value As String)
            wsDirLayout = value
        End Set
    End Property
    Public Property DirRelatorio As String
        Get
            If MFEmpty(wsDirRelatorio) Then
                wsDirRelatorio = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) & "\CEOSoftware\Relatorio\"
            End If

            Return wsDirRelatorio
        End Get
        Set(value As String)
            wsDirRelatorio = value
        End Set
    End Property
    Public ReadOnly Property woERP As CEOSoftware.ERP.Padrao
        Get
            Return CEOSoftware.ERP.Tabelas.woERP
        End Get        
    End Property
    Public ReadOnly Property ImagemLogo As System.Drawing.Image
        Get
            If woERP.Configuracao.Empresa.NomeLogoTipo.Trim <> "" AndAlso System.IO.File.Exists(woERP.Configuracao.Empresa.NomeLogoTipo) Then
                If woImagem Is Nothing Then
                    Return System.Drawing.Image.FromFile(woERP.Configuracao.Empresa.NomeLogoTipo)
                Else
                    Return woImagem
                End If
            Else
                Return Nothing
            End If
        End Get
    End Property
    Public WriteOnly Property ImgLogo As System.Drawing.Image
        Set(ByVal value As System.Drawing.Image)
            woImagem = value
        End Set
    End Property
#End Region
    
#Region "Métodos e Funções"
    Public Function CriaDiretorioSistema() As Boolean

        Dim wsErro As New StringBuilder

        Try
            wsErro.Append("Não foi possível criar o(s) seguinte(s) diretório(s): ").AppendLine.AppendLine()

            If Not MFExisteDiretorio(DirLayout.ToString) Then
                If Not MFCriarDiretorio(DirLayout.ToString) Then
                    wsErro.Append("1 - " & DirLayout).AppendLine()
                End If
            End If

            If Not MFExisteDiretorio(DirRelatorio.ToString) Then
                If Not MFCriarDiretorio(DirRelatorio.ToString) Then
                    wsErro.Append("2 - " & DirRelatorio)
                End If
            End If

        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog(wsErro.ToString, Excecao.ErroTipo.etAcessoArquivo)

            Return False
        End Try

        Return True
    End Function
#End Region

End Module
