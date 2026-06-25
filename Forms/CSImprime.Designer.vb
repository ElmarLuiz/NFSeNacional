Imports CEOSoftware.ERP.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CSImprime
    Inherits CSForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.popImprimir = New DevExpress.XtraBars.PopupMenu(Me.components)
        Me.mnuModeloBasico = New DevExpress.XtraBars.BarStaticItem()
        Me.mnuModeloCompleto = New DevExpress.XtraBars.BarStaticItem()
        Me.mnuExportar = New DevExpress.XtraBars.BarSubItem()
        Me.mnuPdf = New DevExpress.XtraBars.BarStaticItem()
        Me.mnuHtml = New DevExpress.XtraBars.BarStaticItem()
        Me.mnuImagem = New DevExpress.XtraBars.BarStaticItem()
        Me.mnuXRtf = New DevExpress.XtraBars.BarStaticItem()
        Me.mnuXls = New DevExpress.XtraBars.BarStaticItem()
        Me.mnuTxt = New DevExpress.XtraBars.BarStaticItem()
        Me.mnuImprimir = New DevExpress.XtraBars.BarStaticItem()
        Me.mnuVisualizar = New DevExpress.XtraBars.BarStaticItem()
        Me.bmOpcoes = New DevExpress.XtraBars.BarManager(Me.components)
        Me.Bar2 = New DevExpress.XtraBars.Bar()
        Me.Bar3 = New DevExpress.XtraBars.Bar()
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.btImprimir = New DevExpress.XtraEditors.DropDownButton()
        Me.sfdExport = New System.Windows.Forms.SaveFileDialog()
        CType(Me.popImprimir, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bmOpcoes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'popImprimir
        '
        Me.popImprimir.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.mnuModeloBasico), New DevExpress.XtraBars.LinkPersistInfo(Me.mnuModeloCompleto), New DevExpress.XtraBars.LinkPersistInfo(Me.mnuExportar), New DevExpress.XtraBars.LinkPersistInfo(Me.mnuImprimir), New DevExpress.XtraBars.LinkPersistInfo(Me.mnuVisualizar)})
        Me.popImprimir.Manager = Me.bmOpcoes
        Me.popImprimir.Name = "popImprimir"
        '
        'mnuModeloBasico
        '
        Me.mnuModeloBasico.Caption = "Modelo Básico"
        Me.mnuModeloBasico.Id = 17
        Me.mnuModeloBasico.Name = "mnuModeloBasico"
        Me.mnuModeloBasico.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'mnuModeloCompleto
        '
        Me.mnuModeloCompleto.Caption = "Modelo Completo"
        Me.mnuModeloCompleto.Id = 18
        Me.mnuModeloCompleto.Name = "mnuModeloCompleto"
        Me.mnuModeloCompleto.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'mnuExportar
        '
        Me.mnuExportar.Caption = "Exportar para arquivo"
        Me.mnuExportar.Id = 4
        Me.mnuExportar.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.mnuPdf), New DevExpress.XtraBars.LinkPersistInfo(Me.mnuHtml), New DevExpress.XtraBars.LinkPersistInfo(Me.mnuImagem), New DevExpress.XtraBars.LinkPersistInfo(Me.mnuXRtf), New DevExpress.XtraBars.LinkPersistInfo(Me.mnuXls), New DevExpress.XtraBars.LinkPersistInfo(Me.mnuTxt)})
        Me.mnuExportar.Name = "mnuExportar"
        '
        'mnuPdf
        '
        Me.mnuPdf.Caption = "Arquivo PDF"
        Me.mnuPdf.Id = 6
        Me.mnuPdf.Name = "mnuPdf"
        Me.mnuPdf.Tag = 2.0R
        Me.mnuPdf.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'mnuHtml
        '
        Me.mnuHtml.Caption = "Arquivo HTML"
        Me.mnuHtml.Id = 7
        Me.mnuHtml.Name = "mnuHtml"
        Me.mnuHtml.Tag = 3.0R
        Me.mnuHtml.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'mnuImagem
        '
        Me.mnuImagem.Caption = "Arquivo de Imagem"
        Me.mnuImagem.Id = 8
        Me.mnuImagem.Name = "mnuImagem"
        Me.mnuImagem.Tag = 4.0R
        Me.mnuImagem.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'mnuXRtf
        '
        Me.mnuXRtf.Caption = "Aqruito Rtf"
        Me.mnuXRtf.Id = 9
        Me.mnuXRtf.Name = "mnuXRtf"
        Me.mnuXRtf.Tag = 5.0R
        Me.mnuXRtf.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'mnuXls
        '
        Me.mnuXls.Caption = "Arquivo Xls"
        Me.mnuXls.Id = 10
        Me.mnuXls.Name = "mnuXls"
        Me.mnuXls.Tag = 6.0R
        Me.mnuXls.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'mnuTxt
        '
        Me.mnuTxt.Caption = "Arquivo de Texto"
        Me.mnuTxt.Id = 11
        Me.mnuTxt.Name = "mnuTxt"
        Me.mnuTxt.Tag = 7.0R
        Me.mnuTxt.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'mnuImprimir
        '
        Me.mnuImprimir.Caption = "Imprimir"
        Me.mnuImprimir.Enabled = False
        Me.mnuImprimir.Id = 0
        Me.mnuImprimir.Name = "mnuImprimir"
        Me.mnuImprimir.Tag = 0.0R
        Me.mnuImprimir.TextAlignment = System.Drawing.StringAlignment.Near
        Me.mnuImprimir.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'mnuVisualizar
        '
        Me.mnuVisualizar.Caption = "Visualizar"
        Me.mnuVisualizar.Enabled = False
        Me.mnuVisualizar.Id = 1
        Me.mnuVisualizar.Name = "mnuVisualizar"
        Me.mnuVisualizar.Tag = 1.0R
        Me.mnuVisualizar.TextAlignment = System.Drawing.StringAlignment.Near
        Me.mnuVisualizar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'bmOpcoes
        '
        Me.bmOpcoes.Bars.AddRange(New DevExpress.XtraBars.Bar() {Me.Bar2, Me.Bar3})
        Me.bmOpcoes.DockControls.Add(Me.barDockControlTop)
        Me.bmOpcoes.DockControls.Add(Me.barDockControlBottom)
        Me.bmOpcoes.DockControls.Add(Me.barDockControlLeft)
        Me.bmOpcoes.DockControls.Add(Me.barDockControlRight)
        Me.bmOpcoes.Form = Me
        Me.bmOpcoes.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.mnuImprimir, Me.mnuVisualizar, Me.mnuExportar, Me.mnuPdf, Me.mnuHtml, Me.mnuImagem, Me.mnuXRtf, Me.mnuXls, Me.mnuTxt, Me.mnuModeloBasico, Me.mnuModeloCompleto})
        Me.bmOpcoes.MainMenu = Me.Bar2
        Me.bmOpcoes.MaxItemId = 19
        Me.bmOpcoes.StatusBar = Me.Bar3
        '
        'Bar2
        '
        Me.Bar2.BarName = "Main menu"
        Me.Bar2.DockCol = 0
        Me.Bar2.DockRow = 0
        Me.Bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top
        Me.Bar2.OptionsBar.MultiLine = True
        Me.Bar2.OptionsBar.UseWholeRow = True
        Me.Bar2.Text = "Main menu"
        Me.Bar2.Visible = False
        '
        'Bar3
        '
        Me.Bar3.BarName = "Status bar"
        Me.Bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom
        Me.Bar3.DockCol = 0
        Me.Bar3.DockRow = 0
        Me.Bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom
        Me.Bar3.OptionsBar.AllowQuickCustomization = False
        Me.Bar3.OptionsBar.DrawDragBorder = False
        Me.Bar3.OptionsBar.UseWholeRow = True
        Me.Bar3.Text = "Status bar"
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Size = New System.Drawing.Size(328, 22)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 212)
        Me.barDockControlBottom.Size = New System.Drawing.Size(328, 23)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 22)
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 190)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(328, 22)
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 190)
        '
        'btImprimir
        '
        Me.btImprimir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btImprimir.DropDownControl = Me.popImprimir
        Me.btImprimir.Image = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgImprimir
        Me.btImprimir.Location = New System.Drawing.Point(222, 184)
        Me.btImprimir.MenuManager = Me.bmOpcoes
        Me.btImprimir.Name = "btImprimir"
        Me.btImprimir.Size = New System.Drawing.Size(94, 23)
        Me.btImprimir.TabIndex = 5
        Me.btImprimir.Text = "Imprimir"
        '
        'sfdExport
        '
        Me.sfdExport.Title = "Exportação de Arquivos"
        '
        'CSImprime
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(328, 235)
        Me.Controls.Add(Me.btImprimir)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "CSImprime"
        Me.Text = "CSImprime"
        Me.Controls.SetChildIndex(Me.barDockControlTop, 0)
        Me.Controls.SetChildIndex(Me.barDockControlBottom, 0)
        Me.Controls.SetChildIndex(Me.barDockControlRight, 0)
        Me.Controls.SetChildIndex(Me.barDockControlLeft, 0)
        Me.Controls.SetChildIndex(Me.btImprimir, 0)
        CType(Me.popImprimir, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bmOpcoes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Bar2 As DevExpress.XtraBars.Bar
    Friend WithEvents Bar3 As DevExpress.XtraBars.Bar
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents mnuExportar As DevExpress.XtraBars.BarSubItem
    Friend WithEvents mnuPdf As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents mnuHtml As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents mnuImagem As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents mnuXRtf As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents mnuXls As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents mnuTxt As DevExpress.XtraBars.BarStaticItem
    Public WithEvents btImprimir As DevExpress.XtraEditors.DropDownButton
    Public WithEvents popImprimir As DevExpress.XtraBars.PopupMenu
    Public WithEvents bmOpcoes As DevExpress.XtraBars.BarManager
    Public WithEvents sfdExport As System.Windows.Forms.SaveFileDialog
    Friend WithEvents mnuModeloBasico As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents mnuModeloCompleto As DevExpress.XtraBars.BarStaticItem
    Public WithEvents mnuImprimir As DevExpress.XtraBars.BarStaticItem
    Public WithEvents mnuVisualizar As DevExpress.XtraBars.BarStaticItem
End Class
