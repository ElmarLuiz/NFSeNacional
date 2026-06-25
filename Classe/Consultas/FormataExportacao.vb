Imports DevExpress.XtraPrinting
Imports System.Drawing.Imaging

Public Class FormataExportacao
    Implements ICommandHandler


    ''Código usado para que relatório passe a disparar o evento abaixo.
    ''Dim pt As New ReportPrintTool(ObterRelatorio(pDataSource, pNomeRelatorio, Filter))

    '' Generate the report's document. This step is required
    '' to activate its PrintingSystem and access it later.
    ''pt.Report.CreateDocument(False)

    '' Override the ExportGraphic command.
    ''pt.PrintingSystem.AddCommandHandler(New FormataExportacao())
    '' Show the report's print preview.
    ''pt.ShowPreviewDialog()

    ''' <summary>
    ''' Evento para sobrescrever a exportação de relatório.
    ''' </summary>
    ''' <param name="command"></param>
    ''' <param name="args"></param>
    ''' <param name="control"></param>
    ''' <param name="handled"></param>
    ''' <remarks></remarks>
    Public Overridable Sub HandleCommand(ByVal command As PrintingSystemCommand, _
    ByVal args() As Object, ByVal control As IPrintControl, _
    ByRef handled As Boolean) Implements ICommandHandler.HandleCommand
        If (Not CanHandleCommand(command, control)) Then
            Return
        End If

        Dim woopcao As New DevExpress.XtraPrinting.TextExportOptions

        woopcao.QuoteStringsWithSeparators = False
        woopcao.TextExportMode = TextExportMode.Text
        woopcao.Separator = ";"

        ' Export the document to png.
        control.PrintingSystem.ExportToText("C:\Report.txt", woopcao)

        ' Set handled to 'true' to prevent the standard exporting procedure from being called.
        handled = True
    End Sub

    ''' <summary>
    ''' 'Evento usado para sobrescrever a exportação de relatório.
    ''' </summary>
    ''' <param name="command"></param>
    ''' <param name="control"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>
    Public Overridable Function CanHandleCommand(ByVal command As PrintingSystemCommand, _
    ByVal control As IPrintControl) As Boolean Implements ICommandHandler.CanHandleCommand
        ' This handler is used for the ExportGraphic command.
        Return command = PrintingSystemCommand.ExportTxt
    End Function
End Class
