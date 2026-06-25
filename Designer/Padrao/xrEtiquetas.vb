Public Class xrEtiquetas

    Private woEtiqueta As DevExpress.XtraReports.UI.XRPanel = Nothing

    Public Property QuantidadeColunas As Integer
        Get
            Return Me.dEtiquetas.MultiColumn.ColumnCount
        End Get
        Set(ByVal value As Integer)
            Me.dEtiquetas.MultiColumn.ColumnCount = value
        End Set
    End Property
    Public Property EspacoEntreColunas As Integer
        Get
            Return Me.dEtiquetas.MultiColumn.ColumnSpacing
        End Get
        Set(ByVal value As Integer)
            Me.dEtiquetas.MultiColumn.ColumnSpacing = value
        End Set
    End Property
    Public Property LarguraColuna As Integer
        Get
            Return Me.dEtiquetas.MultiColumn.ColumnWidth
        End Get
        Set(ByVal value As Integer)
            Me.dEtiquetas.MultiColumn.ColumnWidth = value
        End Set
    End Property
    Public Property AlturaColuna As Integer = 180
    Public Property Etiqueta As DevExpress.XtraReports.UI.XRPanel
        Get
            Return woEtiqueta
        End Get
        Set(ByVal value As DevExpress.XtraReports.UI.XRPanel)
            If LarguraColuna = 300 Then
                LarguraColuna = value.WidthF
            End If
            If AlturaColuna = 180 Then
                AlturaColuna = value.HeightF
            End If
            woEtiqueta = value
        End Set
    End Property

    Private Sub dEtiquetas_BeforePrint(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintEventArgs) Handles dEtiquetas.BeforePrint
        Me.dEtiquetas.HeightF = AlturaColuna
        Me.Etiqueta.Parent = Me.dEtiquetas
        Me.Etiqueta.LeftF = 0
        Me.Etiqueta.TopF = 0
    End Sub
End Class