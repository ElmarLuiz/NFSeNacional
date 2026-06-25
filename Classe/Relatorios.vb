Imports CEOSoftware.Util

Imports System.IO
Imports System.Data
Imports System.ComponentModel

Imports DevExpress.XtraReports.UI

''' <summary>
''' Classe criada para criar um relatório em branco na inicialização do sistema para agilizar próximas visualizações
''' https://supportcenter.devexpress.com/ticket/details/t102167/reports-are-loading-very-slow-for-the-first-time
''' </summary>
Public Class Relatorios
    ''Private Shared WithEvents ticker As New System.Windows.Forms.Timer
    Private Shared WithEvents bkWorker As BackgroundWorker
    Private Shared woImprimir As ucConsultas
    Public Shared Sub IniciarRelatorios()
        bkWorker = New BackgroundWorker
        bkWorker.RunWorkerAsync()
    End Sub
    Private Shared Sub bkWorker_DoWork(sender As Object, e As DoWorkEventArgs) Handles bkWorker.DoWork
        MFCriaNovoRelatorio()
    End Sub
    Private Shared Sub bkWorker_DoWork(sender As Object, e As RunWorkerCompletedEventArgs) Handles bkWorker.RunWorkerCompleted
        woImprimir = Nothing
    End Sub
    Private Shared Sub MFCriaNovoRelatorio()
        Try
            Dim woRpt As New xrNovoRelatorio
            woRpt.PaperKind = Drawing.Printing.PaperKind.Custom
            woRpt.PageHeight = 10
            woRpt.PageWidth = 20
            woRpt.ShowPreview()
            System.Threading.Thread.Sleep(100)
            woRpt.ClosePreview
        Catch ex As Exception
        End Try
    End Sub
End Class
