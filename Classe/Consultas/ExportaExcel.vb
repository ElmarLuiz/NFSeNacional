Imports System.Data
Imports System.Windows.Forms

Imports CEOSoftware.Util
Public Class ExportaExcel
    Public Property SQLDados As String
    Public Property SQLFormatacao As String
    Public Property PastaExportar As String
    Public Property NomeArquivo As String

    Public Sub New()

        Me.SQLDados = ""
        Me.SQLFormatacao = ""

        Me.PastaExportar = ""
        Me.NomeArquivo = ""

    End Sub

    Public Function GerarPlanilha() As Boolean

        If Me.SQLDados.Trim.Length = 0 Then
            Throw New Exception("Instrução SQL não foi informada.")
            Return False
        End If

        If Me.PastaExportar.Trim.Length = 0 Then
            Throw New Exception("Pasta para geração não foi informada.")
            Return False
        End If

        If Me.NomeArquivo.Trim.Length = 0 Then
            Throw New Exception("Nome do arquivo a ser gerado não foi informado.")
            Return False
        End If

        If Not MFCriarPasta(Me.PastaExportar) Then
            Return False
        End If

        Try
            Dim woGrid As New DevExpress.XtraGrid.GridControl()
            Dim woView = New DevExpress.XtraGrid.Views.Grid.GridView()

            Dim dtFormatacao As DataTable

            If Me.SQLFormatacao.Length > 0 Then
                dtFormatacao = woERP.dbADO.DataSet($"Select * from ({Me.SQLFormatacao}) as tab").Tables(0)
            End If

            woGrid.MainView = woView
            woGrid.Name = "gcExport"

            woView.GridControl = woGrid
            woView.Name = "gvExport"

            woGrid.BindingContext = New BindingContext
            woGrid.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {woView})
            woGrid.ForceInitialize()

            woGrid.DataSource = woERP.dbADO.DataSet(Me.SQLDados).Tables(0)

            For i As Short = 0 To woView.Columns.Count - 1
                Dim woGVCol As New DevExpress.XtraGrid.Columns.GridColumn()

                woView.Columns(i).Caption = woView.Columns(i).FieldName

                If Me.SQLFormatacao.Length > 0 Then
                    Dim drRow() As DataRow = dtFormatacao.Select($"DataField = '{woView.Columns(i).FieldName}'")

                    If drRow.Length > 0 Then
                        woGVCol.Caption = drRow(0)("Caption")
                        woGVCol.VisibleIndex = drRow(0)("ColPosition")

                        woGVCol.DisplayFormat.FormatString = MFAjustaFormat(drRow(0)("Format"), woView.Columns(i).FieldName)

                        If woGVCol.DisplayFormat.FormatString.IndexOf("##") > 0 Then woGVCol.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
                        If woGVCol.DisplayFormat.FormatString.IndexOf("/") > 0 Then woGVCol.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
                    End If
                End If
            Next

            woView.ExportToXlsx($"{Me.PastaExportar}\{Me.NomeArquivo}")

            Return True
        Catch ex As Exception
            MFMsgAlerta(ex.Message)

            Return False
        End Try

    End Function

    Private Function MFAjustaFormat(ByVal psFormat As String, ByVal psFieldName As String) As String

        If Not MFEmpty(psFormat) AndAlso psFormat <> "{0:}" Then
            psFormat = MFStrTran(psFormat, "/mm/", "/MMM/")
            psFormat = MFStrTran(psFormat, "hh:", "HH:")
            psFormat = psFormat & ";"
        Else
            If psFieldName.ToLower.IndexOf("valor") > 0 Then psFormat = "{0:#,##0.00;;##};"
        End If

            Return psFormat

    End Function

End Class
