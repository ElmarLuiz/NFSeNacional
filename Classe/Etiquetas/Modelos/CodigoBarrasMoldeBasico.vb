Imports CEOSoftware.ERP.Imprime.Base

Public Class CodigoBarrasMoldeBasico
    Inherits ERP.Imprime.Base.ExecutarReportBase

    Private woPainel As New xrCodigoBarrasMoldeBasico
    'Private woRelatorio As New xrEtiquetas
    Private woDataTable As Data.DataTable

    ''' <summary>
    ''' Inicialização da classe para controle de layout para código de barras no Formato EAN13.
    ''' </summary>
    ''' <param name="DataSource">Necessário que o campo com a numeração chame CodigoNumero.</param>
    ''' <remarks>O código passado não deve conter o digito verificador.</remarks>
    Public Sub New(ByVal DataSource As Data.DataSet, Optional ByVal pParametrosNome() As String = Nothing, Optional ByVal pParametrosValores() As String = Nothing)
        Me.Etiqueta = woPainel.pnlEtiqueta
        Me.Report = woPainel
        woDataTable = DataSource.Tables(0)
        Me.Report.DataSource = woDataTable
        If pParametrosNome IsNot Nothing AndAlso pParametrosValores IsNot Nothing AndAlso woPainel.Parameters.Count > 0 Then
            For i As Integer = 0 To pParametrosNome.Length - 1
                woPainel.Parameters(pParametrosNome(i)).Value = pParametrosValores(i)
            Next
        End If        

    End Sub

    
End Class
