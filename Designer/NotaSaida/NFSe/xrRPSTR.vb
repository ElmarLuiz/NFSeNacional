Public Class xrRPSTR

    Friend ghPetropolis As Object

    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()
    End Sub

    Private Sub XrLabel119_BeforePrint(sender As Object, e As Drawing.Printing.PrintEventArgs) Handles XrLabel119.BeforePrint
        XrLabel119.Text = "N/" & XrLabel119.Text
    End Sub
End Class