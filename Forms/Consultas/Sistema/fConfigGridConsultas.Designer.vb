<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class fConfigGridConsultas
    Inherits CEOSoftware.ERP.Forms.CSCadastro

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
        Dim CustonColumn3 As CSCheckBox.CustonColumn = New CSCheckBox.CustonColumn()
        Dim CustonColumn4 As CSCheckBox.CustonColumn = New CSCheckBox.CustonColumn()
        Me.cklParametros = New CSCheckBox.CSCheckedListBox()
        Me.gcPropriedades = New DevExpress.XtraEditors.GroupControl()
        Me.pgcPropriedades = New DevExpress.XtraVerticalGrid.PropertyGridControl()
        CType(Me.gcPropriedades, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcPropriedades.SuspendLayout()
        CType(Me.pgcPropriedades, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cklParametros
        '
        Me.cklParametros.Active = False
        Me.cklParametros.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.cklParametros.Caption = "Parametros"
        CustonColumn3.ControlType = CSCheckBox.TControlType.ctLabel
        CustonColumn3.EditMask = Nothing
        CustonColumn3.Left = 0
        CustonColumn3.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        CustonColumn3.Visible = True
        CustonColumn3.Width = 170
        CustonColumn4.ControlType = CSCheckBox.TControlType.ctLink
        CustonColumn4.EditMask = Nothing
        CustonColumn4.Left = 180
        CustonColumn4.MaskType = DevExpress.XtraEditors.Mask.MaskType.None
        CustonColumn4.Visible = True
        CustonColumn4.Width = 80
        Me.cklParametros.Columns = New CSCheckBox.CustonColumn() {CustonColumn3, CustonColumn4}
        Me.cklParametros.Items = New CSCheckBox.Item(-1) {}
        Me.cklParametros.Location = New System.Drawing.Point(12, 34)
        Me.cklParametros.MinimumSize = New System.Drawing.Size(200, 100)
        Me.cklParametros.Name = "cklParametros"
        Me.cklParametros.ShowButtonApply = False
        Me.cklParametros.ShowCaption = True
        Me.cklParametros.Size = New System.Drawing.Size(247, 311)
        Me.cklParametros.TabIndex = 3
        '
        'gcPropriedades
        '
        Me.gcPropriedades.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.gcPropriedades.AppearanceCaption.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gcPropriedades.AppearanceCaption.Options.UseFont = True
        Me.gcPropriedades.AppearanceCaption.Options.UseTextOptions = True
        Me.gcPropriedades.AppearanceCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.gcPropriedades.Controls.Add(Me.pgcPropriedades)
        Me.gcPropriedades.Location = New System.Drawing.Point(265, 34)
        Me.gcPropriedades.Name = "gcPropriedades"
        Me.gcPropriedades.Size = New System.Drawing.Size(397, 311)
        Me.gcPropriedades.TabIndex = 4
        '
        'pgcPropriedades
        '
        Me.pgcPropriedades.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pgcPropriedades.Location = New System.Drawing.Point(2, 22)
        Me.pgcPropriedades.Name = "pgcPropriedades"
        Me.pgcPropriedades.OptionsView.ShowRootCategories = False
        Me.pgcPropriedades.Size = New System.Drawing.Size(393, 287)
        Me.pgcPropriedades.TabIndex = 0
        '
        'fConfigGridConsultas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(674, 374)
        Me.Controls.Add(Me.cklParametros)
        Me.Controls.Add(Me.gcPropriedades)
        Me.Name = "fConfigGridConsultas"
        Me.Text = "Configurações da Grid"
        Me.Controls.SetChildIndex(Me.gcPropriedades, 0)
        Me.Controls.SetChildIndex(Me.cklParametros, 0)
        CType(Me.gcPropriedades, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcPropriedades.ResumeLayout(False)
        CType(Me.pgcPropriedades, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents cklParametros As CSCheckBox.CSCheckedListBox
    Friend WithEvents gcPropriedades As DevExpress.XtraEditors.GroupControl
    Private WithEvents pgcPropriedades As DevExpress.XtraVerticalGrid.PropertyGridControl
End Class
