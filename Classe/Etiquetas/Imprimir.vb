Public Class Imprimir
    'Inherits CEOSoftware.ERP.Imprime.Base.ExecutarReportBase

    Protected IGerarEtiquetas As Base.IImprimirEtiqueta

    Private Sub New()
        ''somente para esconder a rotina e não permitir que o objeto seja instanciado
    End Sub

    ''' <summary>
    ''' Executa a impressão para o relatório indicado atendendo os parametros informados.
    ''' </summary>
    ''' <param name="TipoRelatorio">Informa qual o modelo pré-definido será usado para impressão</param>
    ''' <param name="TipoImpressao">Informa se o relatório será impresso, visalizado ou exportado para arquivo</param>
    ''' <param name="DataSource">DataSource contendo os dados a serem usados. Esse Objeto deve atender os requisitos do modelo usado.</param>
    ''' <param name="LocalFileName">Quando exportado deve se informar o local onde o arquivo será gravado junto com o nome do arquivo.</param>
    ''' <remarks></remarks>
    Public Shared Sub ExecutarImpressao(ByVal TipoRelatorio As ReportTipo, ByVal TipoImpressao As Base.TipoImpressao, ByVal DataSource As Data.DataSet, Optional ByVal LocalFileName As String = "", Optional ByVal pParametrosNome() As String = Nothing, Optional ByVal pParametrosValores() As String = Nothing)

        Dim woEtiquestas As New Imprimir
        Select Case TipoRelatorio
            Case ReportTipo.rtCodigoBarrasMoldeBasico
               '' woEtiquestas.IGerarEtiquetas = New CodigoBarrasMoldeBasico(DataSource, pParametrosNome, pParametrosValores)
            Case ReportTipo.rtCodigoBarrasMoldeCompleto
                '' woEtiquestas.IGerarEtiquetas = New CodigoBarrasMoldeCompleto(DataSource, pParametrosNome, pParametrosValores)
        End Select

        woEtiquestas.IGerarEtiquetas.Imprimir(TipoImpressao, LocalFileName)
    End Sub
End Class
Public Enum ReportTipo
    rtCodigoBarrasMoldeBasico

    rtCodigoBarrasMoldeCompleto

End Enum