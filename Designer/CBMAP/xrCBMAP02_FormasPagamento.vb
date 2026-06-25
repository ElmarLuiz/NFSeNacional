Imports System.Data
Imports DevExpress.XtraReports.UI

Public Class xrCBMAP02_FormasPagamento
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.

        txParcela.DataBindings.Add("Text", Me.DataSource, "Parcela")
        txDataVencimento.DataBindings.Add("Text", Me.DataSource, "DataVencimento", "{0:dd/MM/yyyy}")
    End Sub
End Class