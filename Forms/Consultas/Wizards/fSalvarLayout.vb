Imports CEOSoftware.ADO
Imports CEOSoftware.Util
Imports CEOSoftware.ERP.Cadastros.Dados

Public Class fSalvarLayout

    Private Const csNovo As String = "[Novo]"
    Private woConsulta As MontaConsulta = Nothing

#Region "Propriedades"

    Public Property NomeLayout() As String
        Get
            Return txNomeLayout.Text
        End Get
        Set(ByVal value As String)
            txNomeLayout.Text = value
        End Set
    End Property
    Public Property TipoLayout As Integer
        Get
            Return cbTipoConsulta.SelectedValue
        End Get
        Set(ByVal value As Integer)
            cbTipoConsulta.ListIndex = value
        End Set
    End Property

    Public Property Alteracao As Boolean = False

#End Region

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

    End Sub

    Private Sub fSalvarLayout_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        MFConfiguraCampos()
    End Sub

    Private Sub cbTipoConsulta_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles cbTipoConsulta.Click

    End Sub
    
    Private Sub txNomeLayout_Leave(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txNomeLayout.Leave
        MFNomeInvalido()
    End Sub

    Private Function MFNomeInvalido() As Boolean

        Dim waCaracter As ArrayList = MFExplode(",", "\,/,:,*,?,<,>,|")

        Dim wsCaracteres As String = "\ / : * ? < > |"

        For i As Integer = 0 To waCaracter.Count - 1
            If txNomeLayout.Text.Contains(waCaracter(i).ToString) Then
                CEOSoftware.ERP.Excecao.CEOException.ShowDialog("O nome do layout não pode conter os seguintes caracteres: " & wsCaracteres, Excecao.ErroTipo.etAlerta)
                txNomeLayout.Focus()
                Return True
            End If
        Next

        Return False

    End Function

    Private Sub MFConfiguraCampos()
        cbTipoConsulta.StringAdd(New String() {"Público", "Particular"})
        cbTipoConsulta.Values = New Object() {"0", "1"}
        cbTipoConsulta.ListIndex = 0

        txNomeLayout.ReadOnlyCS = Alteracao
    End Sub

End Class