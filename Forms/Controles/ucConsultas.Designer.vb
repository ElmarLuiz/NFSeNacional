<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucConsultas
    Inherits DevExpress.XtraEditors.XtraUserControl

    'UserControl overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ucConsultas))
        Me.xgLayouts = New DevExpress.XtraGrid.GridControl()
        Me.gvLayouts = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gclCnsGrupo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gclCnsNomeLayout = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.xgPrincipal = New DevExpress.XtraGrid.GridControl()
        Me.gvPrincipal = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.rteRepository = New DevExpress.XtraEditors.Repository.RepositoryItemRichTextEdit()
        Me.xgRelatorios = New DevExpress.XtraGrid.GridControl()
        Me.gvRelatorios = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gclRelGrupo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gclRelNomeRelatorio = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.bmMenuPrincipal = New DevExpress.XtraBars.BarManager(Me.components)
        Me.Bar2 = New DevExpress.XtraBars.Bar()
        Me.btNovo = New DevExpress.XtraBars.BarButtonItem()
        Me.btAlterar = New DevExpress.XtraBars.BarButtonItem()
        Me.btExportar = New DevExpress.XtraBars.BarButtonItem()
        Me.btImportar = New DevExpress.XtraBars.BarButtonItem()
        Me.btEmail = New DevExpress.XtraBars.BarButtonItem()
        Me.btGravar = New DevExpress.XtraBars.BarButtonItem()
        Me.btExcluir = New DevExpress.XtraBars.BarButtonItem()
        Me.btEditarGrid = New DevExpress.XtraBars.BarButtonItem()
        Me.btEditarPainelFiltro = New DevExpress.XtraBars.BarButtonItem()
        Me.btSair = New DevExpress.XtraBars.BarButtonItem()
        Me.btOcorrencia = New DevExpress.XtraBars.BarButtonItem()
        Me.sbBarraStatus = New DevExpress.XtraBars.Bar()
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.DockManager = New DevExpress.XtraBars.Docking.DockManager(Me.components)
        Me.hideContainerLeft = New DevExpress.XtraBars.Docking.AutoHideContainer()
        Me.dpRelatorios = New DevExpress.XtraBars.Docking.DockPanel()
        Me.ControlContainer1 = New DevExpress.XtraBars.Docking.ControlContainer()
        Me.dpConsultas = New DevExpress.XtraBars.Docking.DockPanel()
        Me.DockPanel1_Container = New DevExpress.XtraBars.Docking.ControlContainer()
        Me.dpFiltro = New DevExpress.XtraBars.Docking.DockPanel()
        Me.ControlContainer3 = New DevExpress.XtraBars.Docking.ControlContainer()
        Me.chkAtualizarClicar = New DevExpress.XtraEditors.CheckEdit()
        Me.xgFiltro = New DevExpress.XtraGrid.GridControl()
        Me.gvFiltro = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.gclCnsGrupoFiltro = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.gclNomeFiltro = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.imgList = New System.Windows.Forms.ImageList(Me.components)
        Me.dpConfiguracoes = New DevExpress.XtraBars.Docking.DockPanel()
        Me.ControlContainer2 = New DevExpress.XtraBars.Docking.ControlContainer()
        Me.pcFiltro = New DevExpress.XtraEditors.PanelControl()
        Me.gcFiltros = New DevExpress.XtraEditors.GroupControl()
        Me.pnlFiltros = New DevExpress.XtraEditors.XtraScrollableControl()
        Me.pnlBtAtualizar = New DevExpress.XtraEditors.PanelControl()
        Me.btSQLMontada = New DevExpress.XtraEditors.SimpleButton()
        Me.btExecutarFiltro = New DevExpress.XtraEditors.SimpleButton()
        Me.bbiNovoLayout = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiExcluirLayout = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiNovoRelatorio = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiAlterarRelatorio = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiPreVisualizarRel = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiImportarRelatorio = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiExcluirRelatorio = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiRenomearLayout = New DevExpress.XtraBars.BarButtonItem()
        Me.beiTipoLayout = New DevExpress.XtraBars.BarEditItem()
        Me.cbTipoLayout = New DevExpress.XtraEditors.Repository.RepositoryItemComboBox()
        Me.bsiTipoLayout = New DevExpress.XtraBars.BarSubItem()
        Me.bbiRenomearRelatorio = New DevExpress.XtraBars.BarButtonItem()
        Me.BarStaticItem1 = New DevExpress.XtraBars.BarStaticItem()
        Me.bsiTipoRelatorio = New DevExpress.XtraBars.BarSubItem()
        Me.beiTipoRelatorio = New DevExpress.XtraBars.BarEditItem()
        Me.cbTipoRelatorio = New DevExpress.XtraEditors.Repository.RepositoryItemComboBox()
        Me.BarEditItem1 = New DevExpress.XtraBars.BarEditItem()
        Me.RepositoryItemTextEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.BarEditItem2 = New DevExpress.XtraBars.BarEditItem()
        Me.RepositoryItemTextEdit2 = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.BarButtonItem1 = New DevExpress.XtraBars.BarButtonItem()
        Me.bsiExportar = New DevExpress.XtraBars.BarSubItem()
        Me.bbiExportarExcel = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiExportarPDF = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiExportarWord = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiExportarHTML = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiNovoFiltro = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiExcluirFiltro = New DevExpress.XtraBars.BarButtonItem()
        Me.bbiRenomearFiltro = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem5 = New DevExpress.XtraBars.BarButtonItem()
        Me.BarStaticItem2 = New DevExpress.XtraBars.BarStaticItem()
        Me.bsiTipoFiltro = New DevExpress.XtraBars.BarSubItem()
        Me.beiTipoFiltro = New DevExpress.XtraBars.BarEditItem()
        Me.BarButtonItem6 = New DevExpress.XtraBars.BarButtonItem()
        Me.BarSubItem2 = New DevExpress.XtraBars.BarSubItem()
        Me.bbiNovoRelatorioPaisagem = New DevExpress.XtraBars.BarButtonItem()
        Me.btDefinirImpressora = New DevExpress.XtraBars.BarButtonItem()
        Me.Bar1 = New DevExpress.XtraBars.Bar()
        Me.sdSaveFile = New System.Windows.Forms.SaveFileDialog()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.PanelControl3 = New DevExpress.XtraEditors.PanelControl()
        Me.btnInutilizarNumeracao = New DevExpress.XtraEditors.DropDownButton()
        Me.mnExportar = New DevExpress.XtraBars.PopupMenu(Me.components)
        Me.btnExportarCSV = New DevExpress.XtraBars.BarButtonItem()
        Me.btnExportarXLS = New DevExpress.XtraBars.BarButtonItem()
        Me.btnExportarXLSX = New DevExpress.XtraBars.BarButtonItem()
        Me.btnExportarPDF = New DevExpress.XtraBars.BarButtonItem()
        Me.btnExportarTXT = New DevExpress.XtraBars.BarButtonItem()
        Me.btnExportarRTF = New DevExpress.XtraBars.BarButtonItem()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.BarDockControl1 = New DevExpress.XtraBars.BarDockControl()
        Me.BarDockControl2 = New DevExpress.XtraBars.BarDockControl()
        Me.BarDockControl3 = New DevExpress.XtraBars.BarDockControl()
        Me.BarDockControl4 = New DevExpress.XtraBars.BarDockControl()
        Me.pmLayout = New DevExpress.XtraBars.PopupMenu(Me.components)
        Me.pmRelatorio = New DevExpress.XtraBars.PopupMenu(Me.components)
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl()
        Me.GridView3 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridControl2 = New DevExpress.XtraGrid.GridControl()
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridView2 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridColumn3 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn4 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.pmFiltro = New DevExpress.XtraBars.PopupMenu(Me.components)
        Me.btnExportar = New DevExpress.XtraEditors.DropDownButton()
        CType(Me.xgLayouts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvLayouts, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgPrincipal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvPrincipal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rteRepository, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgRelatorios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRelatorios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bmMenuPrincipal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DockManager, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.hideContainerLeft.SuspendLayout()
        Me.dpRelatorios.SuspendLayout()
        Me.ControlContainer1.SuspendLayout()
        Me.dpConsultas.SuspendLayout()
        Me.DockPanel1_Container.SuspendLayout()
        Me.dpFiltro.SuspendLayout()
        Me.ControlContainer3.SuspendLayout()
        CType(Me.chkAtualizarClicar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xgFiltro, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvFiltro, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.dpConfiguracoes.SuspendLayout()
        Me.ControlContainer2.SuspendLayout()
        CType(Me.pcFiltro, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pcFiltro.SuspendLayout()
        CType(Me.gcFiltros, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gcFiltros.SuspendLayout()
        CType(Me.pnlBtAtualizar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBtAtualizar.SuspendLayout()
        CType(Me.cbTipoLayout, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cbTipoRelatorio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl3.SuspendLayout()
        CType(Me.mnExportar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pmLayout, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pmRelatorio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pmFiltro, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'xgLayouts
        '
        Me.xgLayouts.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.xgLayouts.Cursor = System.Windows.Forms.Cursors.Default
        Me.xgLayouts.Location = New System.Drawing.Point(3, 0)
        Me.xgLayouts.MainView = Me.gvLayouts
        Me.xgLayouts.Name = "xgLayouts"
        Me.xgLayouts.Size = New System.Drawing.Size(291, 315)
        Me.xgLayouts.TabIndex = 0
        Me.xgLayouts.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvLayouts})
        '
        'gvLayouts
        '
        Me.gvLayouts.Appearance.FocusedRow.BackColor = System.Drawing.Color.Teal
        Me.gvLayouts.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.White
        Me.gvLayouts.Appearance.FocusedRow.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gvLayouts.Appearance.FocusedRow.ForeColor = System.Drawing.Color.Black
        Me.gvLayouts.Appearance.FocusedRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.gvLayouts.Appearance.FocusedRow.Options.UseBackColor = True
        Me.gvLayouts.Appearance.FocusedRow.Options.UseFont = True
        Me.gvLayouts.Appearance.FocusedRow.Options.UseForeColor = True
        Me.gvLayouts.Appearance.FooterPanel.BackColor = System.Drawing.Color.DarkGray
        Me.gvLayouts.Appearance.FooterPanel.BorderColor = System.Drawing.Color.DarkGray
        Me.gvLayouts.Appearance.FooterPanel.Options.UseBackColor = True
        Me.gvLayouts.Appearance.FooterPanel.Options.UseBorderColor = True
        Me.gvLayouts.Appearance.GroupButton.BackColor = System.Drawing.Color.Silver
        Me.gvLayouts.Appearance.GroupButton.BorderColor = System.Drawing.Color.Silver
        Me.gvLayouts.Appearance.GroupButton.Options.UseBackColor = True
        Me.gvLayouts.Appearance.GroupButton.Options.UseBorderColor = True
        Me.gvLayouts.Appearance.GroupFooter.BackColor = System.Drawing.Color.Silver
        Me.gvLayouts.Appearance.GroupFooter.BorderColor = System.Drawing.Color.Silver
        Me.gvLayouts.Appearance.GroupFooter.Options.UseBackColor = True
        Me.gvLayouts.Appearance.GroupFooter.Options.UseBorderColor = True
        Me.gvLayouts.Appearance.GroupPanel.BackColor = System.Drawing.Color.DimGray
        Me.gvLayouts.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White
        Me.gvLayouts.Appearance.GroupPanel.Options.UseBackColor = True
        Me.gvLayouts.Appearance.GroupPanel.Options.UseForeColor = True
        Me.gvLayouts.Appearance.GroupRow.BackColor = System.Drawing.Color.White
        Me.gvLayouts.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Bold)
        Me.gvLayouts.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black
        Me.gvLayouts.Appearance.GroupRow.Options.UseBackColor = True
        Me.gvLayouts.Appearance.GroupRow.Options.UseFont = True
        Me.gvLayouts.Appearance.GroupRow.Options.UseForeColor = True
        Me.gvLayouts.Appearance.HeaderPanel.BackColor = System.Drawing.Color.DarkGray
        Me.gvLayouts.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.DarkGray
        Me.gvLayouts.Appearance.HeaderPanel.Options.UseBackColor = True
        Me.gvLayouts.Appearance.HeaderPanel.Options.UseBorderColor = True
        Me.gvLayouts.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Teal
        Me.gvLayouts.Appearance.HideSelectionRow.BackColor2 = System.Drawing.Color.White
        Me.gvLayouts.Appearance.HideSelectionRow.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gvLayouts.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.Black
        Me.gvLayouts.Appearance.HideSelectionRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.gvLayouts.Appearance.HideSelectionRow.Options.UseBackColor = True
        Me.gvLayouts.Appearance.HideSelectionRow.Options.UseFont = True
        Me.gvLayouts.Appearance.HideSelectionRow.Options.UseForeColor = True
        Me.gvLayouts.Appearance.HorzLine.BackColor = System.Drawing.Color.LightGray
        Me.gvLayouts.Appearance.HorzLine.Options.UseBackColor = True
        Me.gvLayouts.Appearance.OddRow.BackColor = System.Drawing.Color.WhiteSmoke
        Me.gvLayouts.Appearance.OddRow.Options.UseBackColor = True
        Me.gvLayouts.Appearance.Preview.BackColor = System.Drawing.Color.Gainsboro
        Me.gvLayouts.Appearance.Preview.ForeColor = System.Drawing.Color.DimGray
        Me.gvLayouts.Appearance.Preview.Options.UseBackColor = True
        Me.gvLayouts.Appearance.Preview.Options.UseForeColor = True
        Me.gvLayouts.Appearance.Row.BackColor = System.Drawing.Color.White
        Me.gvLayouts.Appearance.Row.Options.UseBackColor = True
        Me.gvLayouts.Appearance.RowSeparator.BackColor = System.Drawing.Color.DimGray
        Me.gvLayouts.Appearance.RowSeparator.Options.UseBackColor = True
        Me.gvLayouts.Appearance.SelectedRow.BackColor = System.Drawing.Color.DimGray
        Me.gvLayouts.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvLayouts.Appearance.VertLine.BackColor = System.Drawing.Color.LightGray
        Me.gvLayouts.Appearance.VertLine.Options.UseBackColor = True
        Me.gvLayouts.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.gclCnsGrupo, Me.gclCnsNomeLayout})
        Me.gvLayouts.GridControl = Me.xgLayouts
        Me.gvLayouts.GroupCount = 1
        Me.gvLayouts.Name = "gvLayouts"
        Me.gvLayouts.OptionsBehavior.AllowIncrementalSearch = True
        Me.gvLayouts.OptionsBehavior.AutoExpandAllGroups = True
        Me.gvLayouts.OptionsBehavior.Editable = False
        Me.gvLayouts.OptionsCustomization.AllowColumnMoving = False
        Me.gvLayouts.OptionsCustomization.AllowColumnResizing = False
        Me.gvLayouts.OptionsCustomization.AllowGroup = False
        Me.gvLayouts.OptionsMenu.EnableColumnMenu = False
        Me.gvLayouts.OptionsSelection.InvertSelection = True
        Me.gvLayouts.OptionsView.EnableAppearanceOddRow = True
        Me.gvLayouts.OptionsView.GroupDrawMode = DevExpress.XtraGrid.Views.Grid.GroupDrawMode.Office2003
        Me.gvLayouts.OptionsView.ShowAutoFilterRow = True
        Me.gvLayouts.OptionsView.ShowColumnHeaders = False
        Me.gvLayouts.OptionsView.ShowGroupPanel = False
        Me.gvLayouts.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.[False]
        Me.gvLayouts.OptionsView.ShowIndicator = False
        Me.gvLayouts.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.[False]
        Me.gvLayouts.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.gclCnsGrupo, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'gclCnsGrupo
        '
        Me.gclCnsGrupo.Caption = "Grupo"
        Me.gclCnsGrupo.FieldName = "TIPOCONSULTA"
        Me.gclCnsGrupo.Name = "gclCnsGrupo"
        '
        'gclCnsNomeLayout
        '
        Me.gclCnsNomeLayout.Caption = "Consulta"
        Me.gclCnsNomeLayout.FieldName = "NOMELAYOUT"
        Me.gclCnsNomeLayout.Name = "gclCnsNomeLayout"
        Me.gclCnsNomeLayout.Visible = True
        Me.gclCnsNomeLayout.VisibleIndex = 0
        '
        'xgPrincipal
        '
        Me.xgPrincipal.Cursor = System.Windows.Forms.Cursors.Default
        Me.xgPrincipal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.xgPrincipal.EmbeddedNavigator.Buttons.Append.Visible = False
        Me.xgPrincipal.EmbeddedNavigator.Buttons.CancelEdit.Visible = False
        Me.xgPrincipal.EmbeddedNavigator.Buttons.Edit.Visible = False
        Me.xgPrincipal.EmbeddedNavigator.Buttons.EndEdit.Visible = False
        Me.xgPrincipal.EmbeddedNavigator.Buttons.Remove.Visible = False
        Me.xgPrincipal.Location = New System.Drawing.Point(2, 2)
        Me.xgPrincipal.MainView = Me.gvPrincipal
        Me.xgPrincipal.Name = "xgPrincipal"
        Me.xgPrincipal.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.rteRepository})
        Me.xgPrincipal.Size = New System.Drawing.Size(765, 220)
        Me.xgPrincipal.TabIndex = 0
        Me.xgPrincipal.UseEmbeddedNavigator = True
        Me.xgPrincipal.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvPrincipal})
        '
        'gvPrincipal
        '
        Me.gvPrincipal.GridControl = Me.xgPrincipal
        Me.gvPrincipal.Name = "gvPrincipal"
        Me.gvPrincipal.OptionsBehavior.AllowIncrementalSearch = True
        Me.gvPrincipal.OptionsBehavior.AutoExpandAllGroups = True
        Me.gvPrincipal.OptionsBehavior.Editable = False
        Me.gvPrincipal.OptionsBehavior.SummariesIgnoreNullValues = True
        Me.gvPrincipal.OptionsMenu.ShowGroupSummaryEditorItem = True
        Me.gvPrincipal.OptionsView.ColumnAutoWidth = False
        Me.gvPrincipal.OptionsView.EnableAppearanceEvenRow = True
        Me.gvPrincipal.OptionsView.GroupDrawMode = DevExpress.XtraGrid.Views.Grid.GroupDrawMode.Office2003
        Me.gvPrincipal.OptionsView.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.VisibleAlways
        Me.gvPrincipal.OptionsView.RowAutoHeight = True
        Me.gvPrincipal.OptionsView.ShowAutoFilterRow = True
        Me.gvPrincipal.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.ShowAlways
        Me.gvPrincipal.OptionsView.ShowFooter = True
        Me.gvPrincipal.OptionsView.ShowViewCaption = True
        Me.gvPrincipal.ViewCaption = " "
        '
        'rteRepository
        '
        Me.rteRepository.Name = "rteRepository"
        Me.rteRepository.OptionsVerticalScrollbar.Visibility = DevExpress.XtraRichEdit.RichEditScrollbarVisibility.Visible
        Me.rteRepository.ShowCaretInReadOnly = False
        '
        'xgRelatorios
        '
        Me.xgRelatorios.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.xgRelatorios.Cursor = System.Windows.Forms.Cursors.Default
        Me.xgRelatorios.Location = New System.Drawing.Point(3, 0)
        Me.xgRelatorios.MainView = Me.gvRelatorios
        Me.xgRelatorios.Name = "xgRelatorios"
        Me.xgRelatorios.Size = New System.Drawing.Size(242, 315)
        Me.xgRelatorios.TabIndex = 4
        Me.xgRelatorios.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvRelatorios})
        '
        'gvRelatorios
        '
        Me.gvRelatorios.Appearance.FocusedRow.BackColor = System.Drawing.Color.Teal
        Me.gvRelatorios.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.White
        Me.gvRelatorios.Appearance.FocusedRow.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gvRelatorios.Appearance.FocusedRow.ForeColor = System.Drawing.Color.Black
        Me.gvRelatorios.Appearance.FocusedRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.gvRelatorios.Appearance.FocusedRow.Options.UseBackColor = True
        Me.gvRelatorios.Appearance.FocusedRow.Options.UseFont = True
        Me.gvRelatorios.Appearance.FocusedRow.Options.UseForeColor = True
        Me.gvRelatorios.Appearance.GroupRow.BackColor = System.Drawing.Color.White
        Me.gvRelatorios.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gvRelatorios.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black
        Me.gvRelatorios.Appearance.GroupRow.Options.UseBackColor = True
        Me.gvRelatorios.Appearance.GroupRow.Options.UseFont = True
        Me.gvRelatorios.Appearance.GroupRow.Options.UseForeColor = True
        Me.gvRelatorios.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Teal
        Me.gvRelatorios.Appearance.HideSelectionRow.BackColor2 = System.Drawing.Color.White
        Me.gvRelatorios.Appearance.HideSelectionRow.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gvRelatorios.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.Black
        Me.gvRelatorios.Appearance.HideSelectionRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.gvRelatorios.Appearance.HideSelectionRow.Options.UseBackColor = True
        Me.gvRelatorios.Appearance.HideSelectionRow.Options.UseFont = True
        Me.gvRelatorios.Appearance.HideSelectionRow.Options.UseForeColor = True
        Me.gvRelatorios.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.gclRelGrupo, Me.gclRelNomeRelatorio})
        Me.gvRelatorios.GridControl = Me.xgRelatorios
        Me.gvRelatorios.GroupCount = 1
        Me.gvRelatorios.GroupFormat = "[#image]{1} {2}"
        Me.gvRelatorios.Name = "gvRelatorios"
        Me.gvRelatorios.OptionsBehavior.AllowIncrementalSearch = True
        Me.gvRelatorios.OptionsBehavior.AutoExpandAllGroups = True
        Me.gvRelatorios.OptionsBehavior.Editable = False
        Me.gvRelatorios.OptionsCustomization.AllowColumnMoving = False
        Me.gvRelatorios.OptionsCustomization.AllowColumnResizing = False
        Me.gvRelatorios.OptionsCustomization.AllowGroup = False
        Me.gvRelatorios.OptionsMenu.EnableColumnMenu = False
        Me.gvRelatorios.OptionsSelection.InvertSelection = True
        Me.gvRelatorios.OptionsView.GroupDrawMode = DevExpress.XtraGrid.Views.Grid.GroupDrawMode.Office2003
        Me.gvRelatorios.OptionsView.ShowAutoFilterRow = True
        Me.gvRelatorios.OptionsView.ShowColumnHeaders = False
        Me.gvRelatorios.OptionsView.ShowGroupPanel = False
        Me.gvRelatorios.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.[False]
        Me.gvRelatorios.OptionsView.ShowIndicator = False
        Me.gvRelatorios.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.gclRelGrupo, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'gclRelGrupo
        '
        Me.gclRelGrupo.Caption = "Grupo"
        Me.gclRelGrupo.FieldName = "TIPORELATORIO"
        Me.gclRelGrupo.Name = "gclRelGrupo"
        Me.gclRelGrupo.Visible = True
        Me.gclRelGrupo.VisibleIndex = 0
        '
        'gclRelNomeRelatorio
        '
        Me.gclRelNomeRelatorio.Caption = "Relatório"
        Me.gclRelNomeRelatorio.FieldName = "NOMERELATORIO"
        Me.gclRelNomeRelatorio.Name = "gclRelNomeRelatorio"
        Me.gclRelNomeRelatorio.Visible = True
        Me.gclRelNomeRelatorio.VisibleIndex = 0
        '
        'bmMenuPrincipal
        '
        Me.bmMenuPrincipal.AllowCustomization = False
        Me.bmMenuPrincipal.AllowMoveBarOnToolbar = False
        Me.bmMenuPrincipal.AllowQuickCustomization = False
        Me.bmMenuPrincipal.Bars.AddRange(New DevExpress.XtraBars.Bar() {Me.Bar2, Me.sbBarraStatus})
        Me.bmMenuPrincipal.DockControls.Add(Me.barDockControlTop)
        Me.bmMenuPrincipal.DockControls.Add(Me.barDockControlBottom)
        Me.bmMenuPrincipal.DockControls.Add(Me.barDockControlLeft)
        Me.bmMenuPrincipal.DockControls.Add(Me.barDockControlRight)
        Me.bmMenuPrincipal.DockManager = Me.DockManager
        Me.bmMenuPrincipal.Form = Me
        Me.bmMenuPrincipal.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.btNovo, Me.btAlterar, Me.btImportar, Me.btExportar, Me.btEmail, Me.btGravar, Me.btExcluir, Me.btSair, Me.bbiNovoLayout, Me.bbiExcluirLayout, Me.bbiNovoRelatorio, Me.bbiAlterarRelatorio, Me.bbiPreVisualizarRel, Me.bbiImportarRelatorio, Me.bbiExcluirRelatorio, Me.bbiRenomearLayout, Me.beiTipoLayout, Me.bsiTipoLayout, Me.bbiRenomearRelatorio, Me.BarStaticItem1, Me.bsiTipoRelatorio, Me.BarEditItem1, Me.BarEditItem2, Me.beiTipoRelatorio, Me.BarButtonItem1, Me.bsiExportar, Me.bbiExportarExcel, Me.bbiExportarPDF, Me.bbiExportarWord, Me.bbiExportarHTML, Me.btEditarGrid, Me.bbiNovoFiltro, Me.bbiExcluirFiltro, Me.bbiRenomearFiltro, Me.BarButtonItem5, Me.BarStaticItem2, Me.bsiTipoFiltro, Me.beiTipoFiltro, Me.BarButtonItem6, Me.BarSubItem2, Me.btEditarPainelFiltro, Me.btOcorrencia, Me.bbiNovoRelatorioPaisagem, Me.btDefinirImpressora})
        Me.bmMenuPrincipal.MainMenu = Me.Bar2
        Me.bmMenuPrincipal.MaxItemId = 58
        Me.bmMenuPrincipal.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.cbTipoLayout, Me.RepositoryItemTextEdit1, Me.RepositoryItemTextEdit2, Me.cbTipoRelatorio})
        Me.bmMenuPrincipal.StatusBar = Me.sbBarraStatus
        '
        'Bar2
        '
        Me.Bar2.BarName = "Main menu"
        Me.Bar2.DockCol = 0
        Me.Bar2.DockRow = 0
        Me.Bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top
        Me.Bar2.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btNovo, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btAlterar, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btExportar, "", True, True, True, 0, Nothing, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btImportar, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btEmail, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btGravar, "", True, True, True, 0, Nothing, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btExcluir, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(Me.btEditarGrid, True), New DevExpress.XtraBars.LinkPersistInfo(Me.btEditarPainelFiltro, True), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btSair, "", True, True, True, 0, Nothing, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(Me.btOcorrencia)})
        Me.Bar2.OptionsBar.AllowQuickCustomization = False
        Me.Bar2.OptionsBar.DrawDragBorder = False
        Me.Bar2.OptionsBar.UseWholeRow = True
        Me.Bar2.Text = "Main menu"
        '
        'btNovo
        '
        Me.btNovo.Caption = "&Novo"
        Me.btNovo.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoNovo
        Me.btNovo.Id = 0
        Me.btNovo.Name = "btNovo"
        Me.btNovo.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btAlterar
        '
        Me.btAlterar.Caption = "&Alterar"
        Me.btAlterar.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoAlterar
        Me.btAlterar.Id = 1
        Me.btAlterar.Name = "btAlterar"
        Me.btAlterar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btExportar
        '
        Me.btExportar.Caption = "&Exportar"
        Me.btExportar.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgExportar
        Me.btExportar.Id = 3
        Me.btExportar.Name = "btExportar"
        Me.btExportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btImportar
        '
        Me.btImportar.Caption = "&Importar"
        Me.btImportar.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgImportar
        Me.btImportar.Id = 2
        Me.btImportar.Name = "btImportar"
        Me.btImportar.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btEmail
        '
        Me.btEmail.Caption = "E-&mail"
        Me.btEmail.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgEmail
        Me.btEmail.Id = 4
        Me.btEmail.Name = "btEmail"
        Me.btEmail.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btGravar
        '
        Me.btGravar.Caption = "&Salvar"
        Me.btGravar.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoGravar
        Me.btGravar.Id = 5
        Me.btGravar.Name = "btGravar"
        '
        'btExcluir
        '
        Me.btExcluir.Caption = "E&xcluir"
        Me.btExcluir.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoExcluir
        Me.btExcluir.Id = 6
        Me.btExcluir.Name = "btExcluir"
        Me.btExcluir.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btEditarGrid
        '
        Me.btEditarGrid.Caption = "Editar Grid"
        Me.btEditarGrid.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgGrid
        Me.btEditarGrid.Id = 42
        Me.btEditarGrid.Name = "btEditarGrid"
        Me.btEditarGrid.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        Me.btEditarGrid.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btEditarPainelFiltro
        '
        Me.btEditarPainelFiltro.Caption = "Editar filtro"
        Me.btEditarPainelFiltro.Description = "Posiciona e redimensiona controles que compõem filtro"
        Me.btEditarPainelFiltro.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.LocationResize
        Me.btEditarPainelFiltro.Id = 54
        Me.btEditarPainelFiltro.Name = "btEditarPainelFiltro"
        Me.btEditarPainelFiltro.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        Me.btEditarPainelFiltro.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btSair
        '
        Me.btSair.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right
        Me.btSair.Caption = "Sai&r"
        Me.btSair.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoSair
        Me.btSair.Id = 7
        Me.btSair.Name = "btSair"
        '
        'btOcorrencia
        '
        Me.btOcorrencia.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgAlvoOcorrencia
        Me.btOcorrencia.Id = 55
        Me.btOcorrencia.Name = "btOcorrencia"
        '
        'sbBarraStatus
        '
        Me.sbBarraStatus.BarName = "Status bar"
        Me.sbBarraStatus.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom
        Me.sbBarraStatus.DockCol = 0
        Me.sbBarraStatus.DockRow = 0
        Me.sbBarraStatus.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom
        Me.sbBarraStatus.OptionsBar.AllowQuickCustomization = False
        Me.sbBarraStatus.OptionsBar.DrawDragBorder = False
        Me.sbBarraStatus.OptionsBar.UseWholeRow = True
        Me.sbBarraStatus.Text = "Status bar"
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Size = New System.Drawing.Size(811, 34)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 403)
        Me.barDockControlBottom.Size = New System.Drawing.Size(811, 22)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 34)
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 369)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(811, 34)
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 369)
        '
        'DockManager
        '
        Me.DockManager.AutoHideContainers.AddRange(New DevExpress.XtraBars.Docking.AutoHideContainer() {Me.hideContainerLeft})
        Me.DockManager.Form = Me
        Me.DockManager.Images = Me.imgList
        Me.DockManager.MenuManager = Me.bmMenuPrincipal
        Me.DockManager.RootPanels.AddRange(New DevExpress.XtraBars.Docking.DockPanel() {Me.dpConfiguracoes})
        Me.DockManager.TopZIndexControls.AddRange(New String() {"DevExpress.XtraBars.BarDockControl", "DevExpress.XtraBars.StandaloneBarDockControl", "System.Windows.Forms.StatusBar", "DevExpress.XtraBars.Ribbon.RibbonStatusBar", "DevExpress.XtraBars.Ribbon.RibbonControl"})
        '
        'hideContainerLeft
        '
        Me.hideContainerLeft.BackColor = System.Drawing.Color.White
        Me.hideContainerLeft.Controls.Add(Me.dpRelatorios)
        Me.hideContainerLeft.Controls.Add(Me.dpConsultas)
        Me.hideContainerLeft.Controls.Add(Me.dpFiltro)
        Me.hideContainerLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.hideContainerLeft.Location = New System.Drawing.Point(0, 34)
        Me.hideContainerLeft.Name = "hideContainerLeft"
        Me.hideContainerLeft.Size = New System.Drawing.Size(38, 369)
        '
        'dpRelatorios
        '
        Me.dpRelatorios.Appearance.BackColor = System.Drawing.SystemColors.Control
        Me.dpRelatorios.Appearance.Options.UseBackColor = True
        Me.dpRelatorios.Controls.Add(Me.ControlContainer1)
        Me.dpRelatorios.Dock = DevExpress.XtraBars.Docking.DockingStyle.Left
        Me.dpRelatorios.ID = New System.Guid("5e19ed37-ad50-4169-828a-da027bc0af78")
        Me.dpRelatorios.ImageIndex = 0
        Me.dpRelatorios.Location = New System.Drawing.Point(0, 0)
        Me.dpRelatorios.Name = "dpRelatorios"
        Me.dpRelatorios.Options.AllowFloating = False
        Me.dpRelatorios.Options.FloatOnDblClick = False
        Me.dpRelatorios.Options.ShowCloseButton = False
        Me.dpRelatorios.Options.ShowMaximizeButton = False
        Me.dpRelatorios.OriginalSize = New System.Drawing.Size(256, 200)
        Me.dpRelatorios.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.dpRelatorios.SavedDock = DevExpress.XtraBars.Docking.DockingStyle.Left
        Me.dpRelatorios.SavedIndex = 0
        Me.dpRelatorios.Size = New System.Drawing.Size(256, 345)
        Me.dpRelatorios.Text = "Relatórios"
        Me.dpRelatorios.Visibility = DevExpress.XtraBars.Docking.DockVisibility.AutoHide
        '
        'ControlContainer1
        '
        Me.ControlContainer1.Controls.Add(Me.xgRelatorios)
        Me.ControlContainer1.Location = New System.Drawing.Point(4, 23)
        Me.ControlContainer1.Name = "ControlContainer1"
        Me.ControlContainer1.Size = New System.Drawing.Size(248, 318)
        Me.ControlContainer1.TabIndex = 0
        '
        'dpConsultas
        '
        Me.dpConsultas.Appearance.BackColor = System.Drawing.SystemColors.Control
        Me.dpConsultas.Appearance.Options.UseBackColor = True
        Me.dpConsultas.Controls.Add(Me.DockPanel1_Container)
        Me.dpConsultas.Dock = DevExpress.XtraBars.Docking.DockingStyle.Left
        Me.dpConsultas.ID = New System.Guid("4b1277c2-e763-47bb-8fa2-5eba80c26a35")
        Me.dpConsultas.ImageIndex = 1
        Me.dpConsultas.Location = New System.Drawing.Point(0, 0)
        Me.dpConsultas.Name = "dpConsultas"
        Me.dpConsultas.Options.AllowFloating = False
        Me.dpConsultas.Options.FloatOnDblClick = False
        Me.dpConsultas.Options.ShowCloseButton = False
        Me.dpConsultas.Options.ShowMaximizeButton = False
        Me.dpConsultas.OriginalSize = New System.Drawing.Size(305, 200)
        Me.dpConsultas.SavedDock = DevExpress.XtraBars.Docking.DockingStyle.Left
        Me.dpConsultas.SavedIndex = 1
        Me.dpConsultas.Size = New System.Drawing.Size(305, 345)
        Me.dpConsultas.Text = "Layout Consulta"
        Me.dpConsultas.Visibility = DevExpress.XtraBars.Docking.DockVisibility.AutoHide
        '
        'DockPanel1_Container
        '
        Me.DockPanel1_Container.Controls.Add(Me.xgLayouts)
        Me.DockPanel1_Container.Location = New System.Drawing.Point(4, 23)
        Me.DockPanel1_Container.Name = "DockPanel1_Container"
        Me.DockPanel1_Container.Size = New System.Drawing.Size(297, 318)
        Me.DockPanel1_Container.TabIndex = 0
        '
        'dpFiltro
        '
        Me.dpFiltro.Appearance.BackColor = System.Drawing.SystemColors.Control
        Me.dpFiltro.Appearance.Options.UseBackColor = True
        Me.dpFiltro.Controls.Add(Me.ControlContainer3)
        Me.dpFiltro.Dock = DevExpress.XtraBars.Docking.DockingStyle.Left
        Me.dpFiltro.ID = New System.Guid("c3583211-5077-4128-9790-a2e2075b6793")
        Me.dpFiltro.ImageIndex = 3
        Me.dpFiltro.Location = New System.Drawing.Point(0, 0)
        Me.dpFiltro.Name = "dpFiltro"
        Me.dpFiltro.Options.AllowFloating = False
        Me.dpFiltro.Options.FloatOnDblClick = False
        Me.dpFiltro.Options.ShowCloseButton = False
        Me.dpFiltro.Options.ShowMaximizeButton = False
        Me.dpFiltro.OriginalSize = New System.Drawing.Size(259, 200)
        Me.dpFiltro.SavedDock = DevExpress.XtraBars.Docking.DockingStyle.Left
        Me.dpFiltro.SavedIndex = 0
        Me.dpFiltro.Size = New System.Drawing.Size(259, 345)
        Me.dpFiltro.Text = "Filtros"
        Me.dpFiltro.Visibility = DevExpress.XtraBars.Docking.DockVisibility.AutoHide
        '
        'ControlContainer3
        '
        Me.ControlContainer3.Controls.Add(Me.chkAtualizarClicar)
        Me.ControlContainer3.Controls.Add(Me.xgFiltro)
        Me.ControlContainer3.Location = New System.Drawing.Point(4, 23)
        Me.ControlContainer3.Name = "ControlContainer3"
        Me.ControlContainer3.Size = New System.Drawing.Size(251, 318)
        Me.ControlContainer3.TabIndex = 0
        '
        'chkAtualizarClicar
        '
        Me.chkAtualizarClicar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.chkAtualizarClicar.EditValue = True
        Me.chkAtualizarClicar.Location = New System.Drawing.Point(3, 297)
        Me.chkAtualizarClicar.MenuManager = Me.bmMenuPrincipal
        Me.chkAtualizarClicar.Name = "chkAtualizarClicar"
        Me.chkAtualizarClicar.Properties.Caption = "Atualizar dados ao selecionar filtro"
        Me.chkAtualizarClicar.Size = New System.Drawing.Size(245, 19)
        Me.chkAtualizarClicar.TabIndex = 1
        '
        'xgFiltro
        '
        Me.xgFiltro.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.xgFiltro.Location = New System.Drawing.Point(0, 4)
        Me.xgFiltro.MainView = Me.gvFiltro
        Me.xgFiltro.MenuManager = Me.bmMenuPrincipal
        Me.xgFiltro.Name = "xgFiltro"
        Me.xgFiltro.Size = New System.Drawing.Size(251, 292)
        Me.xgFiltro.TabIndex = 0
        Me.xgFiltro.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvFiltro})
        '
        'gvFiltro
        '
        Me.gvFiltro.Appearance.FocusedRow.BackColor = System.Drawing.Color.Teal
        Me.gvFiltro.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.White
        Me.gvFiltro.Appearance.FocusedRow.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gvFiltro.Appearance.FocusedRow.ForeColor = System.Drawing.Color.Black
        Me.gvFiltro.Appearance.FocusedRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.gvFiltro.Appearance.FocusedRow.Options.UseBackColor = True
        Me.gvFiltro.Appearance.FocusedRow.Options.UseFont = True
        Me.gvFiltro.Appearance.FocusedRow.Options.UseForeColor = True
        Me.gvFiltro.Appearance.FooterPanel.BackColor = System.Drawing.Color.DarkGray
        Me.gvFiltro.Appearance.FooterPanel.BorderColor = System.Drawing.Color.DarkGray
        Me.gvFiltro.Appearance.FooterPanel.Options.UseBackColor = True
        Me.gvFiltro.Appearance.FooterPanel.Options.UseBorderColor = True
        Me.gvFiltro.Appearance.GroupButton.BackColor = System.Drawing.Color.Silver
        Me.gvFiltro.Appearance.GroupButton.BorderColor = System.Drawing.Color.Silver
        Me.gvFiltro.Appearance.GroupButton.Options.UseBackColor = True
        Me.gvFiltro.Appearance.GroupButton.Options.UseBorderColor = True
        Me.gvFiltro.Appearance.GroupFooter.BackColor = System.Drawing.Color.Silver
        Me.gvFiltro.Appearance.GroupFooter.BorderColor = System.Drawing.Color.Silver
        Me.gvFiltro.Appearance.GroupFooter.Options.UseBackColor = True
        Me.gvFiltro.Appearance.GroupFooter.Options.UseBorderColor = True
        Me.gvFiltro.Appearance.GroupPanel.BackColor = System.Drawing.Color.DimGray
        Me.gvFiltro.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White
        Me.gvFiltro.Appearance.GroupPanel.Options.UseBackColor = True
        Me.gvFiltro.Appearance.GroupPanel.Options.UseForeColor = True
        Me.gvFiltro.Appearance.GroupRow.BackColor = System.Drawing.Color.White
        Me.gvFiltro.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gvFiltro.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black
        Me.gvFiltro.Appearance.GroupRow.Options.UseBackColor = True
        Me.gvFiltro.Appearance.GroupRow.Options.UseFont = True
        Me.gvFiltro.Appearance.GroupRow.Options.UseForeColor = True
        Me.gvFiltro.Appearance.HeaderPanel.BackColor = System.Drawing.Color.DarkGray
        Me.gvFiltro.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.DarkGray
        Me.gvFiltro.Appearance.HeaderPanel.Options.UseBackColor = True
        Me.gvFiltro.Appearance.HeaderPanel.Options.UseBorderColor = True
        Me.gvFiltro.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Teal
        Me.gvFiltro.Appearance.HideSelectionRow.BackColor2 = System.Drawing.Color.White
        Me.gvFiltro.Appearance.HideSelectionRow.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold)
        Me.gvFiltro.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.Black
        Me.gvFiltro.Appearance.HideSelectionRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal
        Me.gvFiltro.Appearance.HideSelectionRow.Options.UseBackColor = True
        Me.gvFiltro.Appearance.HideSelectionRow.Options.UseFont = True
        Me.gvFiltro.Appearance.HideSelectionRow.Options.UseForeColor = True
        Me.gvFiltro.Appearance.HorzLine.BackColor = System.Drawing.Color.LightGray
        Me.gvFiltro.Appearance.HorzLine.Options.UseBackColor = True
        Me.gvFiltro.Appearance.OddRow.BackColor = System.Drawing.Color.WhiteSmoke
        Me.gvFiltro.Appearance.OddRow.Options.UseBackColor = True
        Me.gvFiltro.Appearance.Preview.BackColor = System.Drawing.Color.Gainsboro
        Me.gvFiltro.Appearance.Preview.ForeColor = System.Drawing.Color.DimGray
        Me.gvFiltro.Appearance.Preview.Options.UseBackColor = True
        Me.gvFiltro.Appearance.Preview.Options.UseForeColor = True
        Me.gvFiltro.Appearance.Row.BackColor = System.Drawing.Color.White
        Me.gvFiltro.Appearance.Row.Options.UseBackColor = True
        Me.gvFiltro.Appearance.RowSeparator.BackColor = System.Drawing.Color.DimGray
        Me.gvFiltro.Appearance.RowSeparator.Options.UseBackColor = True
        Me.gvFiltro.Appearance.SelectedRow.BackColor = System.Drawing.Color.DimGray
        Me.gvFiltro.Appearance.SelectedRow.Options.UseBackColor = True
        Me.gvFiltro.Appearance.VertLine.BackColor = System.Drawing.Color.LightGray
        Me.gvFiltro.Appearance.VertLine.Options.UseBackColor = True
        Me.gvFiltro.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.gclCnsGrupoFiltro, Me.gclNomeFiltro})
        Me.gvFiltro.GridControl = Me.xgFiltro
        Me.gvFiltro.GroupCount = 1
        Me.gvFiltro.Name = "gvFiltro"
        Me.gvFiltro.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.[False]
        Me.gvFiltro.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.[False]
        Me.gvFiltro.OptionsBehavior.AllowIncrementalSearch = True
        Me.gvFiltro.OptionsBehavior.AutoExpandAllGroups = True
        Me.gvFiltro.OptionsBehavior.Editable = False
        Me.gvFiltro.OptionsCustomization.AllowColumnMoving = False
        Me.gvFiltro.OptionsCustomization.AllowColumnResizing = False
        Me.gvFiltro.OptionsCustomization.AllowGroup = False
        Me.gvFiltro.OptionsMenu.EnableColumnMenu = False
        Me.gvFiltro.OptionsSelection.InvertSelection = True
        Me.gvFiltro.OptionsView.EnableAppearanceOddRow = True
        Me.gvFiltro.OptionsView.GroupDrawMode = DevExpress.XtraGrid.Views.Grid.GroupDrawMode.Office2003
        Me.gvFiltro.OptionsView.ShowAutoFilterRow = True
        Me.gvFiltro.OptionsView.ShowColumnHeaders = False
        Me.gvFiltro.OptionsView.ShowGroupPanel = False
        Me.gvFiltro.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.[False]
        Me.gvFiltro.OptionsView.ShowIndicator = False
        Me.gvFiltro.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.[False]
        Me.gvFiltro.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.gclCnsGrupoFiltro, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'gclCnsGrupoFiltro
        '
        Me.gclCnsGrupoFiltro.Caption = "Grupo"
        Me.gclCnsGrupoFiltro.FieldName = "TIPOCONSULTA"
        Me.gclCnsGrupoFiltro.Name = "gclCnsGrupoFiltro"
        Me.gclCnsGrupoFiltro.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.[True]
        Me.gclCnsGrupoFiltro.Visible = True
        Me.gclCnsGrupoFiltro.VisibleIndex = 0
        '
        'gclNomeFiltro
        '
        Me.gclNomeFiltro.Caption = "Nome"
        Me.gclNomeFiltro.FieldName = "NOMEFILTRO"
        Me.gclNomeFiltro.Name = "gclNomeFiltro"
        Me.gclNomeFiltro.Visible = True
        Me.gclNomeFiltro.VisibleIndex = 0
        '
        'imgList
        '
        Me.imgList.ImageStream = CType(resources.GetObject("imgList.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imgList.TransparentColor = System.Drawing.Color.Transparent
        Me.imgList.Images.SetKeyName(0, "imgRelatorio.png")
        Me.imgList.Images.SetKeyName(1, "imgConsulta.png")
        Me.imgList.Images.SetKeyName(2, "imgFiltro.gif")
        Me.imgList.Images.SetKeyName(3, "")
        '
        'dpConfiguracoes
        '
        Me.dpConfiguracoes.Controls.Add(Me.ControlContainer2)
        Me.dpConfiguracoes.Dock = DevExpress.XtraBars.Docking.DockingStyle.Top
        Me.dpConfiguracoes.ID = New System.Guid("849ceda2-c231-477c-bf64-150f5cf7d6dc")
        Me.dpConfiguracoes.ImageIndex = 2
        Me.dpConfiguracoes.Location = New System.Drawing.Point(38, 34)
        Me.dpConfiguracoes.Name = "dpConfiguracoes"
        Me.dpConfiguracoes.Options.AllowFloating = False
        Me.dpConfiguracoes.Options.FloatOnDblClick = False
        Me.dpConfiguracoes.Options.ShowCloseButton = False
        Me.dpConfiguracoes.Options.ShowMaximizeButton = False
        Me.dpConfiguracoes.OriginalSize = New System.Drawing.Size(200, 141)
        Me.dpConfiguracoes.Size = New System.Drawing.Size(773, 141)
        Me.dpConfiguracoes.Text = "Configurações"
        '
        'ControlContainer2
        '
        Me.ControlContainer2.Controls.Add(Me.pcFiltro)
        Me.ControlContainer2.Location = New System.Drawing.Point(4, 38)
        Me.ControlContainer2.Name = "ControlContainer2"
        Me.ControlContainer2.Size = New System.Drawing.Size(765, 98)
        Me.ControlContainer2.TabIndex = 0
        '
        'pcFiltro
        '
        Me.pcFiltro.Controls.Add(Me.gcFiltros)
        Me.pcFiltro.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pcFiltro.Location = New System.Drawing.Point(0, 0)
        Me.pcFiltro.Name = "pcFiltro"
        Me.pcFiltro.Size = New System.Drawing.Size(765, 98)
        Me.pcFiltro.TabIndex = 14
        '
        'gcFiltros
        '
        Me.gcFiltros.Controls.Add(Me.pnlFiltros)
        Me.gcFiltros.Controls.Add(Me.pnlBtAtualizar)
        Me.gcFiltros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gcFiltros.Location = New System.Drawing.Point(2, 2)
        Me.gcFiltros.Name = "gcFiltros"
        Me.gcFiltros.ShowCaption = False
        Me.gcFiltros.Size = New System.Drawing.Size(761, 94)
        Me.gcFiltros.TabIndex = 7
        Me.gcFiltros.Text = "Configurações"
        '
        'pnlFiltros
        '
        Me.pnlFiltros.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnlFiltros.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.pnlFiltros.Appearance.Options.UseBackColor = True
        Me.pnlFiltros.Location = New System.Drawing.Point(6, 6)
        Me.pnlFiltros.Name = "pnlFiltros"
        Me.pnlFiltros.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.pnlFiltros.Size = New System.Drawing.Size(640, 83)
        Me.pnlFiltros.TabIndex = 5
        '
        'pnlBtAtualizar
        '
        Me.pnlBtAtualizar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.pnlBtAtualizar.Controls.Add(Me.btSQLMontada)
        Me.pnlBtAtualizar.Controls.Add(Me.btExecutarFiltro)
        Me.pnlBtAtualizar.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlBtAtualizar.Location = New System.Drawing.Point(652, 2)
        Me.pnlBtAtualizar.Name = "pnlBtAtualizar"
        Me.pnlBtAtualizar.Size = New System.Drawing.Size(107, 90)
        Me.pnlBtAtualizar.TabIndex = 4
        '
        'btSQLMontada
        '
        Me.btSQLMontada.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btSQLMontada.Image = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgFiltro
        Me.btSQLMontada.Location = New System.Drawing.Point(5, -13)
        Me.btSQLMontada.Name = "btSQLMontada"
        Me.btSQLMontada.Size = New System.Drawing.Size(92, 25)
        Me.btSQLMontada.TabIndex = 3
        Me.btSQLMontada.Text = "Copiar SQL"
        Me.btSQLMontada.Visible = False
        '
        'btExecutarFiltro
        '
        Me.btExecutarFiltro.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btExecutarFiltro.Image = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgRefresh
        Me.btExecutarFiltro.Location = New System.Drawing.Point(5, 62)
        Me.btExecutarFiltro.Name = "btExecutarFiltro"
        Me.btExecutarFiltro.Size = New System.Drawing.Size(92, 25)
        Me.btExecutarFiltro.TabIndex = 2
        Me.btExecutarFiltro.Text = "Atualizar"
        '
        'bbiNovoLayout
        '
        Me.bbiNovoLayout.Caption = "Novo"
        Me.bbiNovoLayout.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoNovo
        Me.bbiNovoLayout.Id = 10
        Me.bbiNovoLayout.Name = "bbiNovoLayout"
        Me.bbiNovoLayout.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiExcluirLayout
        '
        Me.bbiExcluirLayout.Caption = "Excluir"
        Me.bbiExcluirLayout.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoExcluir
        Me.bbiExcluirLayout.Id = 11
        Me.bbiExcluirLayout.Name = "bbiExcluirLayout"
        Me.bbiExcluirLayout.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiNovoRelatorio
        '
        Me.bbiNovoRelatorio.Caption = "Novo"
        Me.bbiNovoRelatorio.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoNovo
        Me.bbiNovoRelatorio.Id = 12
        Me.bbiNovoRelatorio.Name = "bbiNovoRelatorio"
        Me.bbiNovoRelatorio.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiAlterarRelatorio
        '
        Me.bbiAlterarRelatorio.Caption = "Alterar"
        Me.bbiAlterarRelatorio.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoAlterar
        Me.bbiAlterarRelatorio.Id = 13
        Me.bbiAlterarRelatorio.Name = "bbiAlterarRelatorio"
        Me.bbiAlterarRelatorio.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiPreVisualizarRel
        '
        Me.bbiPreVisualizarRel.Caption = "Pre Visualizar"
        Me.bbiPreVisualizarRel.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgImprimir
        Me.bbiPreVisualizarRel.Id = 14
        Me.bbiPreVisualizarRel.Name = "bbiPreVisualizarRel"
        Me.bbiPreVisualizarRel.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiImportarRelatorio
        '
        Me.bbiImportarRelatorio.Caption = "Importar"
        Me.bbiImportarRelatorio.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgImportar
        Me.bbiImportarRelatorio.Id = 15
        Me.bbiImportarRelatorio.Name = "bbiImportarRelatorio"
        Me.bbiImportarRelatorio.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiExcluirRelatorio
        '
        Me.bbiExcluirRelatorio.Caption = "Excluir"
        Me.bbiExcluirRelatorio.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoExcluir
        Me.bbiExcluirRelatorio.Id = 16
        Me.bbiExcluirRelatorio.Name = "bbiExcluirRelatorio"
        Me.bbiExcluirRelatorio.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiRenomearLayout
        '
        Me.bbiRenomearLayout.Caption = "Renomear"
        Me.bbiRenomearLayout.Glyph = CType(resources.GetObject("bbiRenomearLayout.Glyph"), System.Drawing.Image)
        Me.bbiRenomearLayout.Id = 17
        Me.bbiRenomearLayout.Name = "bbiRenomearLayout"
        Me.bbiRenomearLayout.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        Me.bbiRenomearLayout.ShortcutKeyDisplayString = "F2"
        '
        'beiTipoLayout
        '
        Me.beiTipoLayout.Edit = Me.cbTipoLayout
        Me.beiTipoLayout.EditWidth = 120
        Me.beiTipoLayout.Glyph = CType(resources.GetObject("beiTipoLayout.Glyph"), System.Drawing.Image)
        Me.beiTipoLayout.Id = 18
        Me.beiTipoLayout.Name = "beiTipoLayout"
        Me.beiTipoLayout.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'cbTipoLayout
        '
        Me.cbTipoLayout.AutoComplete = False
        Me.cbTipoLayout.AutoHeight = False
        Me.cbTipoLayout.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cbTipoLayout.Name = "cbTipoLayout"
        Me.cbTipoLayout.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        '
        'bsiTipoLayout
        '
        Me.bsiTipoLayout.Caption = "Tipo"
        Me.bsiTipoLayout.Id = 19
        Me.bsiTipoLayout.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.beiTipoLayout)})
        Me.bsiTipoLayout.Name = "bsiTipoLayout"
        '
        'bbiRenomearRelatorio
        '
        Me.bbiRenomearRelatorio.Caption = "Renomear"
        Me.bbiRenomearRelatorio.Glyph = CType(resources.GetObject("bbiRenomearRelatorio.Glyph"), System.Drawing.Image)
        Me.bbiRenomearRelatorio.Id = 20
        Me.bbiRenomearRelatorio.Name = "bbiRenomearRelatorio"
        Me.bbiRenomearRelatorio.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        Me.bbiRenomearRelatorio.ShortcutKeyDisplayString = "F2"
        '
        'BarStaticItem1
        '
        Me.BarStaticItem1.Caption = "Tipo"
        Me.BarStaticItem1.Id = 21
        Me.BarStaticItem1.Name = "BarStaticItem1"
        Me.BarStaticItem1.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'bsiTipoRelatorio
        '
        Me.bsiTipoRelatorio.Caption = "Tipo"
        Me.bsiTipoRelatorio.Id = 22
        Me.bsiTipoRelatorio.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.beiTipoRelatorio)})
        Me.bsiTipoRelatorio.Name = "bsiTipoRelatorio"
        '
        'beiTipoRelatorio
        '
        Me.beiTipoRelatorio.Edit = Me.cbTipoRelatorio
        Me.beiTipoRelatorio.EditWidth = 120
        Me.beiTipoRelatorio.Glyph = CType(resources.GetObject("beiTipoRelatorio.Glyph"), System.Drawing.Image)
        Me.beiTipoRelatorio.Id = 25
        Me.beiTipoRelatorio.Name = "beiTipoRelatorio"
        Me.beiTipoRelatorio.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'cbTipoRelatorio
        '
        Me.cbTipoRelatorio.AutoComplete = False
        Me.cbTipoRelatorio.AutoHeight = False
        Me.cbTipoRelatorio.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.cbTipoRelatorio.Name = "cbTipoRelatorio"
        Me.cbTipoRelatorio.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        '
        'BarEditItem1
        '
        Me.BarEditItem1.Caption = "BarEditItem1"
        Me.BarEditItem1.Edit = Me.RepositoryItemTextEdit1
        Me.BarEditItem1.Id = 23
        Me.BarEditItem1.Name = "BarEditItem1"
        '
        'RepositoryItemTextEdit1
        '
        Me.RepositoryItemTextEdit1.AutoHeight = False
        Me.RepositoryItemTextEdit1.Name = "RepositoryItemTextEdit1"
        '
        'BarEditItem2
        '
        Me.BarEditItem2.Caption = "BarEditItem2"
        Me.BarEditItem2.Edit = Me.RepositoryItemTextEdit2
        Me.BarEditItem2.Id = 24
        Me.BarEditItem2.Name = "BarEditItem2"
        '
        'RepositoryItemTextEdit2
        '
        Me.RepositoryItemTextEdit2.AutoHeight = False
        Me.RepositoryItemTextEdit2.Name = "RepositoryItemTextEdit2"
        '
        'BarButtonItem1
        '
        Me.BarButtonItem1.ActAsDropDown = True
        Me.BarButtonItem1.Caption = "BarButtonItem1"
        Me.BarButtonItem1.Id = 32
        Me.BarButtonItem1.Name = "BarButtonItem1"
        '
        'bsiExportar
        '
        Me.bsiExportar.Caption = "Exportar"
        Me.bsiExportar.Id = 36
        Me.bsiExportar.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.bbiExportarExcel), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiExportarPDF), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiExportarWord), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiExportarHTML)})
        Me.bsiExportar.Name = "bsiExportar"
        '
        'bbiExportarExcel
        '
        Me.bbiExportarExcel.Caption = "Excel"
        Me.bbiExportarExcel.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoExcel
        Me.bbiExportarExcel.Id = 37
        Me.bbiExportarExcel.Name = "bbiExportarExcel"
        Me.bbiExportarExcel.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiExportarPDF
        '
        Me.bbiExportarPDF.Caption = "PDF"
        Me.bbiExportarPDF.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgPdf
        Me.bbiExportarPDF.Id = 38
        Me.bbiExportarPDF.Name = "bbiExportarPDF"
        Me.bbiExportarPDF.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiExportarWord
        '
        Me.bbiExportarWord.Caption = "Word"
        Me.bbiExportarWord.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgWord
        Me.bbiExportarWord.Id = 39
        Me.bbiExportarWord.Name = "bbiExportarWord"
        Me.bbiExportarWord.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiExportarHTML
        '
        Me.bbiExportarHTML.Caption = "Html"
        Me.bbiExportarHTML.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgHtml
        Me.bbiExportarHTML.Id = 40
        Me.bbiExportarHTML.Name = "bbiExportarHTML"
        Me.bbiExportarHTML.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'bbiNovoFiltro
        '
        Me.bbiNovoFiltro.Caption = "Novo"
        Me.bbiNovoFiltro.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoNovo
        Me.bbiNovoFiltro.Id = 43
        Me.bbiNovoFiltro.Name = "bbiNovoFiltro"
        '
        'bbiExcluirFiltro
        '
        Me.bbiExcluirFiltro.Caption = "Excluir"
        Me.bbiExcluirFiltro.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.icoExcluir
        Me.bbiExcluirFiltro.Id = 44
        Me.bbiExcluirFiltro.Name = "bbiExcluirFiltro"
        '
        'bbiRenomearFiltro
        '
        Me.bbiRenomearFiltro.Caption = "Renomear"
        Me.bbiRenomearFiltro.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgRenomear
        Me.bbiRenomearFiltro.Id = 45
        Me.bbiRenomearFiltro.Name = "bbiRenomearFiltro"
        Me.bbiRenomearFiltro.ShortcutKeyDisplayString = "F2"
        '
        'BarButtonItem5
        '
        Me.BarButtonItem5.Caption = "Tipo"
        Me.BarButtonItem5.Id = 46
        Me.BarButtonItem5.Name = "BarButtonItem5"
        '
        'BarStaticItem2
        '
        Me.BarStaticItem2.Caption = "Tipo"
        Me.BarStaticItem2.Id = 47
        Me.BarStaticItem2.Name = "BarStaticItem2"
        Me.BarStaticItem2.TextAlignment = System.Drawing.StringAlignment.Near
        '
        'bsiTipoFiltro
        '
        Me.bsiTipoFiltro.Caption = "Tipo"
        Me.bsiTipoFiltro.Id = 48
        Me.bsiTipoFiltro.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.beiTipoFiltro)})
        Me.bsiTipoFiltro.Name = "bsiTipoFiltro"
        '
        'beiTipoFiltro
        '
        Me.beiTipoFiltro.Edit = Me.cbTipoLayout
        Me.beiTipoFiltro.EditWidth = 120
        Me.beiTipoFiltro.Glyph = Global.CEOSoftware.ERP.Imprime.My.Resources.Resources.imgTipoConsulta
        Me.beiTipoFiltro.Id = 49
        Me.beiTipoFiltro.Name = "beiTipoFiltro"
        Me.beiTipoFiltro.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'BarButtonItem6
        '
        Me.BarButtonItem6.Caption = "BarButtonItem6"
        Me.BarButtonItem6.Id = 50
        Me.BarButtonItem6.Name = "BarButtonItem6"
        '
        'BarSubItem2
        '
        Me.BarSubItem2.Caption = "Exportar"
        Me.BarSubItem2.Id = 51
        Me.BarSubItem2.Name = "BarSubItem2"
        '
        'bbiNovoRelatorioPaisagem
        '
        Me.bbiNovoRelatorioPaisagem.Caption = "Novo (paisagem)"
        Me.bbiNovoRelatorioPaisagem.Id = 56
        Me.bbiNovoRelatorioPaisagem.Name = "bbiNovoRelatorioPaisagem"
        '
        'btDefinirImpressora
        '
        Me.btDefinirImpressora.Caption = "Definir Impressora"
        Me.btDefinirImpressora.Glyph = CType(resources.GetObject("btDefinirImpressora.Glyph"), System.Drawing.Image)
        Me.btDefinirImpressora.Id = 57
        Me.btDefinirImpressora.LargeGlyph = CType(resources.GetObject("btDefinirImpressora.LargeGlyph"), System.Drawing.Image)
        Me.btDefinirImpressora.Name = "btDefinirImpressora"
        '
        'Bar1
        '
        Me.Bar1.BarName = "Main menu"
        Me.Bar1.DockCol = 0
        Me.Bar1.DockRow = 0
        Me.Bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top
        Me.Bar1.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btNovo, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btAlterar, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btExportar, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btImportar, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btEmail, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btGravar, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btExcluir, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph), New DevExpress.XtraBars.LinkPersistInfo(DevExpress.XtraBars.BarLinkUserDefines.PaintStyle, Me.btSair, "", True, True, True, 0, Nothing, DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph)})
        Me.Bar1.OptionsBar.AllowQuickCustomization = False
        Me.Bar1.OptionsBar.DrawDragBorder = False
        Me.Bar1.OptionsBar.UseWholeRow = True
        Me.Bar1.Text = "Main menu"
        '
        'PanelControl1
        '
        Me.PanelControl1.Controls.Add(Me.PanelControl3)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl1.Location = New System.Drawing.Point(38, 175)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(773, 228)
        Me.PanelControl1.TabIndex = 13
        '
        'PanelControl3
        '
        Me.PanelControl3.Controls.Add(Me.btnInutilizarNumeracao)
        Me.PanelControl3.Controls.Add(Me.xgPrincipal)
        Me.PanelControl3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl3.Location = New System.Drawing.Point(2, 2)
        Me.PanelControl3.Name = "PanelControl3"
        Me.PanelControl3.Size = New System.Drawing.Size(769, 224)
        Me.PanelControl3.TabIndex = 15
        '
        'btnInutilizarNumeracao
        '
        Me.btnInutilizarNumeracao.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnInutilizarNumeracao.Appearance.Options.UseTextOptions = True
        Me.btnInutilizarNumeracao.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.btnInutilizarNumeracao.DropDownControl = Me.mnExportar
        Me.btnInutilizarNumeracao.Image = CType(resources.GetObject("btnInutilizarNumeracao.Image"), System.Drawing.Image)
        Me.btnInutilizarNumeracao.Location = New System.Drawing.Point(661, 31)
        Me.btnInutilizarNumeracao.MenuManager = Me.BarManager1
        Me.btnInutilizarNumeracao.Name = "btnInutilizarNumeracao"
        Me.btnInutilizarNumeracao.Size = New System.Drawing.Size(92, 23)
        Me.btnInutilizarNumeracao.TabIndex = 3
        Me.btnInutilizarNumeracao.Text = "Exportar"
        '
        'mnExportar
        '
        Me.mnExportar.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.btnExportarCSV), New DevExpress.XtraBars.LinkPersistInfo(Me.btnExportarXLS), New DevExpress.XtraBars.LinkPersistInfo(Me.btnExportarXLSX), New DevExpress.XtraBars.LinkPersistInfo(Me.btnExportarPDF), New DevExpress.XtraBars.LinkPersistInfo(Me.btnExportarTXT), New DevExpress.XtraBars.LinkPersistInfo(Me.btnExportarRTF)})
        Me.mnExportar.Manager = Me.BarManager1
        Me.mnExportar.MenuAppearance.HeaderItemAppearance.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.mnExportar.MenuAppearance.HeaderItemAppearance.Options.UseFont = True
        Me.mnExportar.Name = "mnExportar"
        '
        'btnExportarCSV
        '
        Me.btnExportarCSV.Caption = "Exportar .CSV"
        Me.btnExportarCSV.Glyph = CType(resources.GetObject("btnExportarCSV.Glyph"), System.Drawing.Image)
        Me.btnExportarCSV.Id = 9
        Me.btnExportarCSV.LargeGlyph = CType(resources.GetObject("btnExportarCSV.LargeGlyph"), System.Drawing.Image)
        Me.btnExportarCSV.Name = "btnExportarCSV"
        '
        'btnExportarXLS
        '
        Me.btnExportarXLS.Caption = "Exportar .XLS"
        Me.btnExportarXLS.Glyph = CType(resources.GetObject("btnExportarXLS.Glyph"), System.Drawing.Image)
        Me.btnExportarXLS.Id = 10
        Me.btnExportarXLS.LargeGlyph = CType(resources.GetObject("btnExportarXLS.LargeGlyph"), System.Drawing.Image)
        Me.btnExportarXLS.Name = "btnExportarXLS"
        '
        'btnExportarXLSX
        '
        Me.btnExportarXLSX.Caption = "Exportar .XLSX"
        Me.btnExportarXLSX.Glyph = CType(resources.GetObject("btnExportarXLSX.Glyph"), System.Drawing.Image)
        Me.btnExportarXLSX.Id = 12
        Me.btnExportarXLSX.LargeGlyph = CType(resources.GetObject("btnExportarXLSX.LargeGlyph"), System.Drawing.Image)
        Me.btnExportarXLSX.Name = "btnExportarXLSX"
        '
        'btnExportarPDF
        '
        Me.btnExportarPDF.Caption = "Exportar .PDF"
        Me.btnExportarPDF.Glyph = CType(resources.GetObject("btnExportarPDF.Glyph"), System.Drawing.Image)
        Me.btnExportarPDF.Id = 11
        Me.btnExportarPDF.LargeGlyph = CType(resources.GetObject("btnExportarPDF.LargeGlyph"), System.Drawing.Image)
        Me.btnExportarPDF.Name = "btnExportarPDF"
        '
        'btnExportarTXT
        '
        Me.btnExportarTXT.Caption = "Exportar .TXT"
        Me.btnExportarTXT.Glyph = CType(resources.GetObject("btnExportarTXT.Glyph"), System.Drawing.Image)
        Me.btnExportarTXT.Id = 13
        Me.btnExportarTXT.LargeGlyph = CType(resources.GetObject("btnExportarTXT.LargeGlyph"), System.Drawing.Image)
        Me.btnExportarTXT.Name = "btnExportarTXT"
        '
        'btnExportarRTF
        '
        Me.btnExportarRTF.Caption = "Exportar .RTF"
        Me.btnExportarRTF.Glyph = CType(resources.GetObject("btnExportarRTF.Glyph"), System.Drawing.Image)
        Me.btnExportarRTF.Id = 14
        Me.btnExportarRTF.LargeGlyph = CType(resources.GetObject("btnExportarRTF.LargeGlyph"), System.Drawing.Image)
        Me.btnExportarRTF.Name = "btnExportarRTF"
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.BarDockControl1)
        Me.BarManager1.DockControls.Add(Me.BarDockControl2)
        Me.BarManager1.DockControls.Add(Me.BarDockControl3)
        Me.BarManager1.DockControls.Add(Me.BarDockControl4)
        Me.BarManager1.DockWindowTabFont = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.BarManager1.Form = Me
        Me.BarManager1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.btnExportarCSV, Me.btnExportarXLS, Me.btnExportarXLSX, Me.btnExportarPDF, Me.btnExportarTXT, Me.btnExportarRTF})
        Me.BarManager1.MaxItemId = 15
        '
        'BarDockControl1
        '
        Me.BarDockControl1.CausesValidation = False
        Me.BarDockControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.BarDockControl1.Location = New System.Drawing.Point(0, 0)
        Me.BarDockControl1.Size = New System.Drawing.Size(811, 0)
        '
        'BarDockControl2
        '
        Me.BarDockControl2.CausesValidation = False
        Me.BarDockControl2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BarDockControl2.Location = New System.Drawing.Point(0, 425)
        Me.BarDockControl2.Size = New System.Drawing.Size(811, 0)
        '
        'BarDockControl3
        '
        Me.BarDockControl3.CausesValidation = False
        Me.BarDockControl3.Dock = System.Windows.Forms.DockStyle.Left
        Me.BarDockControl3.Location = New System.Drawing.Point(0, 0)
        Me.BarDockControl3.Size = New System.Drawing.Size(0, 425)
        '
        'BarDockControl4
        '
        Me.BarDockControl4.CausesValidation = False
        Me.BarDockControl4.Dock = System.Windows.Forms.DockStyle.Right
        Me.BarDockControl4.Location = New System.Drawing.Point(811, 0)
        Me.BarDockControl4.Size = New System.Drawing.Size(0, 425)
        '
        'pmLayout
        '
        Me.pmLayout.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.bbiNovoLayout), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiExcluirLayout), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiRenomearLayout), New DevExpress.XtraBars.LinkPersistInfo(Me.bsiTipoLayout), New DevExpress.XtraBars.LinkPersistInfo(Me.bsiExportar)})
        Me.pmLayout.Manager = Me.bmMenuPrincipal
        Me.pmLayout.Name = "pmLayout"
        '
        'pmRelatorio
        '
        Me.pmRelatorio.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.bbiNovoRelatorio), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiNovoRelatorioPaisagem), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiAlterarRelatorio), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiExcluirRelatorio), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiRenomearRelatorio), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiPreVisualizarRel), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiImportarRelatorio), New DevExpress.XtraBars.LinkPersistInfo(Me.bsiTipoRelatorio), New DevExpress.XtraBars.LinkPersistInfo(Me.btDefinirImpressora)})
        Me.pmRelatorio.Manager = Me.bmMenuPrincipal
        Me.pmRelatorio.Name = "pmRelatorio"
        '
        'GridControl1
        '
        Me.GridControl1.Location = New System.Drawing.Point(0, 0)
        Me.GridControl1.MainView = Me.GridView3
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.Size = New System.Drawing.Size(400, 200)
        Me.GridControl1.TabIndex = 0
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView3})
        '
        'GridView3
        '
        Me.GridView3.GridControl = Me.GridControl1
        Me.GridView3.Name = "GridView3"
        '
        'GridView1
        '
        Me.GridView1.Name = "GridView1"
        '
        'GridColumn1
        '
        Me.GridColumn1.Name = "GridColumn1"
        '
        'GridColumn2
        '
        Me.GridColumn2.Name = "GridColumn2"
        '
        'GridControl2
        '
        Me.GridControl2.Location = New System.Drawing.Point(0, 0)
        Me.GridControl2.MainView = Me.GridView4
        Me.GridControl2.Name = "GridControl2"
        Me.GridControl2.Size = New System.Drawing.Size(400, 200)
        Me.GridControl2.TabIndex = 0
        Me.GridControl2.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView4})
        '
        'GridView4
        '
        Me.GridView4.GridControl = Me.GridControl2
        Me.GridView4.Name = "GridView4"
        '
        'GridView2
        '
        Me.GridView2.Name = "GridView2"
        '
        'GridColumn3
        '
        Me.GridColumn3.Name = "GridColumn3"
        '
        'GridColumn4
        '
        Me.GridColumn4.Name = "GridColumn4"
        '
        'pmFiltro
        '
        Me.pmFiltro.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.bbiNovoFiltro), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiExcluirFiltro), New DevExpress.XtraBars.LinkPersistInfo(Me.bbiRenomearFiltro), New DevExpress.XtraBars.LinkPersistInfo(Me.bsiTipoFiltro)})
        Me.pmFiltro.Manager = Me.bmMenuPrincipal
        Me.pmFiltro.Name = "pmFiltro"
        '
        'btnExportar
        '
        Me.btnExportar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnExportar.Appearance.Options.UseTextOptions = True
        Me.btnExportar.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.btnExportar.DropDownControl = Me.mnExportar
        Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"), System.Drawing.Image)
        Me.btnExportar.Location = New System.Drawing.Point(717, 399)
        Me.btnExportar.MenuManager = Me.BarManager1
        Me.btnExportar.Name = "btnExportar"
        Me.btnExportar.Size = New System.Drawing.Size(92, 23)
        Me.btnExportar.TabIndex = 24
        Me.btnExportar.Text = "Exportar"
        Me.btnExportar.Visible = False
        '
        'ucConsultas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.btnExportar)
        Me.Controls.Add(Me.PanelControl1)
        Me.Controls.Add(Me.dpConfiguracoes)
        Me.Controls.Add(Me.hideContainerLeft)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Controls.Add(Me.BarDockControl3)
        Me.Controls.Add(Me.BarDockControl4)
        Me.Controls.Add(Me.BarDockControl2)
        Me.Controls.Add(Me.BarDockControl1)
        Me.Name = "ucConsultas"
        Me.Size = New System.Drawing.Size(811, 425)
        CType(Me.xgLayouts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvLayouts, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgPrincipal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvPrincipal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rteRepository, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgRelatorios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRelatorios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bmMenuPrincipal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DockManager, System.ComponentModel.ISupportInitialize).EndInit()
        Me.hideContainerLeft.ResumeLayout(False)
        Me.dpRelatorios.ResumeLayout(False)
        Me.ControlContainer1.ResumeLayout(False)
        Me.dpConsultas.ResumeLayout(False)
        Me.DockPanel1_Container.ResumeLayout(False)
        Me.dpFiltro.ResumeLayout(False)
        Me.ControlContainer3.ResumeLayout(False)
        CType(Me.chkAtualizarClicar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xgFiltro, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvFiltro, System.ComponentModel.ISupportInitialize).EndInit()
        Me.dpConfiguracoes.ResumeLayout(False)
        Me.ControlContainer2.ResumeLayout(False)
        CType(Me.pcFiltro, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pcFiltro.ResumeLayout(False)
        CType(Me.gcFiltros, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gcFiltros.ResumeLayout(False)
        CType(Me.pnlBtAtualizar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBtAtualizar.ResumeLayout(False)
        CType(Me.cbTipoLayout, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cbTipoRelatorio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTextEdit2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl3.ResumeLayout(False)
        CType(Me.mnExportar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pmLayout, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pmRelatorio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridControl2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pmFiltro, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents gvRelatorios As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents gclRelGrupo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gclRelNomeRelatorio As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents bmMenuPrincipal As DevExpress.XtraBars.BarManager
    Friend WithEvents btNovo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btAlterar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btImportar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents btExportar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btEmail As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btGravar As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btExcluir As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents Bar2 As DevExpress.XtraBars.Bar
    Friend WithEvents btSair As DevExpress.XtraBars.BarButtonItem
    Protected WithEvents xgRelatorios As DevExpress.XtraGrid.GridControl
    Protected WithEvents xgLayouts As DevExpress.XtraGrid.GridControl
    Friend WithEvents gclCnsGrupo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gclCnsNomeLayout As DevExpress.XtraGrid.Columns.GridColumn
    'Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    'Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents Bar1 As DevExpress.XtraBars.Bar
    Friend WithEvents sdSaveFile As System.Windows.Forms.SaveFileDialog
    Friend WithEvents dpRelatorios As DevExpress.XtraBars.Docking.DockPanel
    Friend WithEvents ControlContainer1 As DevExpress.XtraBars.Docking.ControlContainer
    Friend WithEvents dpConsultas As DevExpress.XtraBars.Docking.DockPanel
    Friend WithEvents DockPanel1_Container As DevExpress.XtraBars.Docking.ControlContainer
    Friend WithEvents imgList As System.Windows.Forms.ImageList
    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelControl3 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents pmRelatorio As DevExpress.XtraBars.PopupMenu
    Friend WithEvents bbiNovoLayout As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiExcluirLayout As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents pmLayout As DevExpress.XtraBars.PopupMenu
    Friend WithEvents bbiNovoRelatorio As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiAlterarRelatorio As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiPreVisualizarRel As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiImportarRelatorio As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiExcluirRelatorio As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents gvLayouts As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents hideContainerLeft As DevExpress.XtraBars.Docking.AutoHideContainer
    Friend WithEvents bbiRenomearLayout As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents beiTipoLayout As DevExpress.XtraBars.BarEditItem
    Friend WithEvents cbTipoLayout As DevExpress.XtraEditors.Repository.RepositoryItemComboBox
    Friend WithEvents bsiTipoLayout As DevExpress.XtraBars.BarSubItem
    Friend WithEvents bbiRenomearRelatorio As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarStaticItem1 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents bsiTipoRelatorio As DevExpress.XtraBars.BarSubItem
    Friend WithEvents beiTipoRelatorio As DevExpress.XtraBars.BarEditItem
    Friend WithEvents cbTipoRelatorio As DevExpress.XtraEditors.Repository.RepositoryItemComboBox
    Friend WithEvents BarEditItem1 As DevExpress.XtraBars.BarEditItem
    Friend WithEvents RepositoryItemTextEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents BarEditItem2 As DevExpress.XtraBars.BarEditItem
    Friend WithEvents RepositoryItemTextEdit2 As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents BarButtonItem1 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bsiExportar As DevExpress.XtraBars.BarSubItem
    Friend WithEvents bbiExportarExcel As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiExportarPDF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiExportarWord As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiExportarHTML As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rteRepository As DevExpress.XtraEditors.Repository.RepositoryItemRichTextEdit
    Friend WithEvents dpConfiguracoes As DevExpress.XtraBars.Docking.DockPanel
    Friend WithEvents ControlContainer2 As DevExpress.XtraBars.Docking.ControlContainer
    Protected WithEvents gcFiltros As DevExpress.XtraEditors.GroupControl
    Friend WithEvents btExecutarFiltro As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents pcFiltro As DevExpress.XtraEditors.PanelControl
    Public WithEvents gvPrincipal As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents btEditarGrid As DevExpress.XtraBars.BarButtonItem
    Private WithEvents xgPrincipal As DevExpress.XtraGrid.GridControl
    Friend WithEvents pnlBtAtualizar As DevExpress.XtraEditors.PanelControl
    Friend WithEvents pnlFiltros As DevExpress.XtraEditors.XtraScrollableControl
    Public WithEvents DockManager As DevExpress.XtraBars.Docking.DockManager
    Friend WithEvents dpFiltro As DevExpress.XtraBars.Docking.DockPanel
    Friend WithEvents ControlContainer3 As DevExpress.XtraBars.Docking.ControlContainer
    Protected WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn2 As DevExpress.XtraGrid.Columns.GridColumn
    Protected WithEvents GridControl2 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView2 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridColumn3 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn4 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridView3 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents xgFiltro As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvFiltro As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents bbiNovoFiltro As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiExcluirFiltro As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents bbiRenomearFiltro As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarButtonItem5 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents pmFiltro As DevExpress.XtraBars.PopupMenu
    Friend WithEvents BarStaticItem2 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents bsiTipoFiltro As DevExpress.XtraBars.BarSubItem
    Friend WithEvents beiTipoFiltro As DevExpress.XtraBars.BarEditItem
    Friend WithEvents BarButtonItem6 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarSubItem2 As DevExpress.XtraBars.BarSubItem
    Friend WithEvents gclCnsGrupoFiltro As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents gclNomeFiltro As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents chkAtualizarClicar As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents btEditarPainelFiltro As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btOcorrencia As DevExpress.XtraBars.BarButtonItem
    Public WithEvents sbBarraStatus As DevExpress.XtraBars.Bar
    Friend WithEvents bbiNovoRelatorioPaisagem As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btSQLMontada As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btDefinirImpressora As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnInutilizarNumeracao As DevExpress.XtraEditors.DropDownButton
    Friend WithEvents BarDockControl3 As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarDockControl4 As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarDockControl2 As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarDockControl1 As DevExpress.XtraBars.BarDockControl
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents mnExportar As DevExpress.XtraBars.PopupMenu
    Friend WithEvents btnExportarCSV As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnExportarXLS As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnExportarPDF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnExportarXLSX As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnExportarTXT As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnExportarRTF As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnExportar As DevExpress.XtraEditors.DropDownButton
End Class
