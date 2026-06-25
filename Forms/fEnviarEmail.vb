Imports CEOSoftware.ADO

Imports CEOSoftware.Util

Imports System.Text
Imports System.Windows.Forms
Imports System.IO
Imports System.Data

Public Class fEnviarEmail

#Region "Variáveis"

    Dim woOpen As New OpenFileDialog

    Dim woEmail As New Email

    Dim woGrid As DevExpress.XtraGrid.Views.Grid.GridView
    ''##### Variáveis de Propriedades #####
#End Region

#Region "Propriedades"
    Public Property Grid() As DevExpress.XtraGrid.Views.Grid.GridView
        Get
            Return woGrid
        End Get
        Set(ByVal value As DevExpress.XtraGrid.Views.Grid.GridView)
            woGrid = value
        End Set
    End Property
#End Region

#Region "Enviar E-Mail"

    Private Sub fEnviarEmail_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        MFConfiguraEmail()

        ckbEmailCopia.Dados = woERP.dbADO

        Me.LookAndFeel.SkinName = woERP.NomeSkin

    End Sub

    Private Sub btEnviar_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btEnviar.ItemClick

        If MFValidaCamposObrigatorios() Then
            If woEmail.EnviarEmail(txEmailPara.Text, ckbEmailCopia.Text, txAssunto.Text, txMensagem.Text, MFRetornaAnexo) Then
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Email enviado com sucesso", Excecao.ErroTipo.etAviso)
            End If
        End If

    End Sub

    Private Sub btIncluirAnexo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btIncluirAnexo.Click

        IncluirAnexo(woOpen.FileName)

    End Sub

    Private Sub IncluirAnexo(ByVal psNomeArquivo As String)

        Dim woDialogo As New OpenFileDialog

        Dim dtTabela As New DataTable
        dtTabela.Columns.Add("NomeArquivo")

        Dim drNewRow As DataRow

        Dim wsLayoutXML As String = ""

        ''woDialogo.Filter = " Arquivos REPX (*.repx)|*.repx"
        woDialogo.Multiselect = True
        woDialogo.RestoreDirectory = True
        woDialogo.Title = "Selecione os arquivos para a importação..."

        If woDialogo.ShowDialog = Windows.Forms.DialogResult.OK Then
            MFProcessando(True)

            For wiInd As Integer = 0 To woDialogo.SafeFileNames.Length - 1

                Dim XML As TextReader = File.OpenText(woDialogo.FileNames(wiInd))

                While XML.Peek() <> -1
                    wsLayoutXML += XML.ReadLine
                End While
                XML.Close()

                drNewRow = dtTabela.NewRow
                ''drNewRow("NomeArquivo") = MFStrTran(woDialogo.SafeFileNames(wiInd), ".repx", "")
                drNewRow("NomeArquivo") = woDialogo.FileNames(wiInd)

                dtTabela.Rows.Add(drNewRow)
            Next
            xgAnexos.DataSource = dtTabela

            MFProcessando(False)
        End If

    End Sub

    Private Function MFRetornaAnexo() As String

        If gvAnexos.RowCount = 0 Then Return ""

        Dim waAnexos As New ArrayList

        For i As Integer = 0 To gvAnexos.RowCount - 1
            waAnexos.Add(gvAnexos.GetRowCellValue(i, gclNomeArquivo))
        Next

        If waAnexos.Count > 2 Then
            Return MFImplode(",", waAnexos)
        Else
            Return waAnexos(0)
        End If

    End Function

    Private Function MFConfiguraEmail() As Boolean

        Dim dr As DataRow = woERP.dbADO.DataRow("Select RazaoSocial, ServidorSMTP, UsuarioSMTP, SenhaSMTP FROM Empresas where CodEmpresa = " & woERP.Configuracao.Empresa.Codigo)

        Try
            woEmail.ServidorIMAP = woERP.Configuracao.Email.ServidorIMAP
            woEmail.ServidorPOP = woERP.Configuracao.Email.ServidorPOP
            woEmail.ServidorSMTP = dr("ServidorSMTP")
            woEmail.LoginUsuario = dr("UsuarioSMTP")
            woEmail.Senha = dr("SenhaSMTP")
            woEmail.NomeUsuario = dr("RazaoSocial")
            woEmail.EmailUsuario = dr("UsuarioSMTP")

            Return True
        Catch ex As Exception
            CEOSoftware.ERP.Excecao.CEOException.ShowDialog("Erro ao configurar email" & vbCrLf & vbCrLf & ex.Message, Excecao.ErroTipo.etProcessameto)

            Return False
        End Try
    End Function

    Private Function MFValidaCamposObrigatorios() As Boolean

        Dim woErros As New StringBuilder

        If MFEmpty(txEmailDe.Text) Then woErros.Append("Informe o e-mail de origem.")
        If MFEmpty(txEmailPara.Text) Then woErros.Append("Informe o e-mail de destino.")

        If woErros.ToString.Trim.Length = 0 Then
            Return True
        Else
            Return False
        End If

    End Function
#End Region
End Class