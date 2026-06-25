Imports CEOSoftware.Util

Imports System.Data
Imports System.Linq
Imports System.Drawing.Printing

Public Class fDefinirImpressora

    Public Property Relatorios As DataTable

    Private Sub fDefinirImpressora_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MFDefineCombos
    End Sub
    Private Sub MFDefineCombos()
        Dim waRelatorios As New List(Of String)
        Dim waImpressoras As List(Of String) = CEOSoftware.Util.ImpressorasInstaladas
        For Each woRel In Relatorios.Rows
            waRelatorios.Add(woRel("NomeRelatorio"))
        Next
        cbRelatorio.StringAdd(waRelatorios.ToArray)
        cbRelatorio.Values = waRelatorios.ToArray

        waImpressoras.Insert(0, "")
        cbImpressoras.StringAdd(waImpressoras.ToArray)
        waImpressoras(0) = -1
        cbImpressoras.Values = waImpressoras.ToArray
    End Sub

    Private Sub cbRelatorio_Click(sender As Object, e As EventArgs) Handles cbRelatorio.Click
        cbImpressoras.SetValue(-1)
        Dim waRelatorio As DataRow() = Relatorios.Select(String.Format("NomeRelatorio = '{0}'", cbRelatorio.Text))
        If waRelatorio IsNot Nothing AndAlso waRelatorio.Count > 0 Then
            cbImpressoras.SetValue(waRelatorio(0)("NomeImpressora"))
        End If
    End Sub

    Private Sub btSalvar_Click(sender As Object, e As EventArgs) Handles btSalvar.Click
        If MFEmpty(cbImpressoras.SelectedValue) Then
            MFMsgAlerta("Impressora deve ser informada.")
            Exit Sub
        End If
        Dim waRelatorio As DataRow() = Relatorios.Select(String.Format("NomeRelatorio = '{0}'", cbRelatorio.Text))
        If waRelatorio IsNot Nothing AndAlso waRelatorio.Count > 0 Then
            waRelatorio(0)("NomeImpressora") = cbImpressoras.SelectedValue
            MFMsgAviso("Impressora referenciada ao relatório, consulta deve ser salva para completar associação.")
        End If
    End Sub
End Class