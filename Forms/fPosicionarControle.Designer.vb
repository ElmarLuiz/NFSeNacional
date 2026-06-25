<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fPosicionarControle
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btConfirmar = New DevExpress.XtraEditors.SimpleButton()
        Me.btCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.SuspendLayout()
        '
        'btConfirmar
        '
        Me.btConfirmar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btConfirmar.Image = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.Check_16x16
        Me.btConfirmar.Location = New System.Drawing.Point(945, 545)
        Me.btConfirmar.Name = "btConfirmar"
        Me.btConfirmar.Size = New System.Drawing.Size(75, 23)
        Me.btConfirmar.TabIndex = 0
        Me.btConfirmar.Text = "&Confirmar"
        '
        'btCancelar
        '
        Me.btCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.btCancelar.Image = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoSair
        Me.btCancelar.Location = New System.Drawing.Point(12, 545)
        Me.btCancelar.Name = "btCancelar"
        Me.btCancelar.Size = New System.Drawing.Size(75, 23)
        Me.btCancelar.TabIndex = 1
        Me.btCancelar.Text = "C&ancelar"
        '
        'fPosicionarControle
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1032, 580)
        Me.Controls.Add(Me.btCancelar)
        Me.Controls.Add(Me.btConfirmar)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "fPosicionarControle"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Posicionar controles"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btConfirmar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btCancelar As DevExpress.XtraEditors.SimpleButton
End Class
