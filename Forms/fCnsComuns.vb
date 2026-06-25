Imports CEOSoftware
Imports CEOSoftware.ADO
Imports CEOSoftware.ERP
Imports CEOSoftware.Util

Imports System.Windows.Forms
Imports System.Text
Imports System.Data
Imports CEOSoftware.ERP.Cadastros.Dados

Public Class fCnsComuns
    Inherits CEOSoftware.ERP.Forms.CSForm

#Region "Eventos"
    Private Sub fCnsComuns_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If Not DesignMode AndAlso Not woERP Is Nothing Then
            Me.LookAndFeel.SkinName = woERP.NomeSkin
        End If
    End Sub
    Private Sub fCnsComuns_FormClosing(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        ''If Not DesignMode Then
        ''    ucCnsComuns.ExecutarGravacao()
        ''End If
    End Sub
#End Region

#Region "Funções  e Métodos"
    Public Shared Shadows Sub ShowForm(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
        Dim woForm As New fCnsComuns()
        If Not woForm.DesignMode Then
            woForm.ucCnsComuns.AbrirConsulta(pNomeConsulta, pTipoLayout)
            woForm.Text = pNomeConsulta & " - " & IIf(pTipoLayout = Base.TipoLayout.tlPublico, "Público", "Particular") & " | " & woERP.Configuracao.Empresa.Codigo & " - " & woERP.Configuracao.Empresa.NomeFantasia & " | " & woERP.Configuracao.Usuario.Nome
        End If
    End Sub

    Public Overloads Shared Sub ShowDialog(ByVal pNomeConsulta As String, ByVal pTipoLayout As CEOSoftware.ERP.Imprime.Base.mdlImprimeBase.TipoLayout)
        Dim woForm As New fCnsComuns()
        If Not woForm.DesignMode Then
            woForm.ucCnsComuns.AbrirConsulta(pNomeConsulta, pTipoLayout, True)
        End If
    End Sub
#End Region
End Class