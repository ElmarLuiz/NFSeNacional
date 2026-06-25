Imports DevExpress.XtraReports.UI
Imports System.Drawing
Imports System.Drawing.Printing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrRelatorioMensalidadesTurma
    Inherits DevExpress.XtraReports.UI.XtraReport

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrRelatorioMensalidadesTurma))
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.xrLblDetValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetQuinhao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetAluno = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetTitular = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetCompetencia = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetIdRecebimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetDataPagamento = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.imgLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.xrLblTitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblSubTitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLineCabecalho = New DevExpress.XtraReports.UI.XRLine()
        Me.lblCodigo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblCodigoAtividade = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDescricaoAtividade = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblInicio = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblInicio = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTermino = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTermino = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblHInicio = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblHorarioInicio = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblHFim = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblHorarioFim = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblPerm = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblPermitidos = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblInsc = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblInscritos = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblVlProf = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblValorProfessor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblVlClube = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblValorClube = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblDia = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDiaSemana = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTipoCodigo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblCodigoTipo = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTipoDescricao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTipoAtividade = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblStatus = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblStatus = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblProfessorCodigo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblCodigoProfessor = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblProfessorNome = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblNomeProfessor = New DevExpress.XtraReports.UI.XRLabel()
        Me.GroupHeaderColunas = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.XrLabel1 = New DevExpress.XtraReports.UI.XRLabel()
        Me.colQuinhao = New DevExpress.XtraReports.UI.XRLabel()
        Me.colAluno = New DevExpress.XtraReports.UI.XRLabel()
        Me.colTitular = New DevExpress.XtraReports.UI.XRLabel()
        Me.colComp = New DevExpress.XtraReports.UI.XRLabel()
        Me.colIdRec = New DevExpress.XtraReports.UI.XRLabel()
        Me.colVencimento = New DevExpress.XtraReports.UI.XRLabel()
        Me.colDataPagto = New DevExpress.XtraReports.UI.XRLabel()
        Me.colValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.lblTotais = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalRegistros = New DevExpress.XtraReports.UI.XRLabel()
        Me.lblTotalValor = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblTotalValorPago = New DevExpress.XtraReports.UI.XRLabel()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.xrLineRodape = New DevExpress.XtraReports.UI.XRLine()
        Me.xrLblDataImpressao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrPageInfoPagina = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.xrLblVersao = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblDetValor, Me.xrLblDetQuinhao, Me.xrLblDetAluno, Me.xrLblDetTitular, Me.xrLblDetCompetencia, Me.xrLblDetIdRecebimento, Me.xrLblDetVencimento, Me.xrLblDetDataPagamento, Me.xrLblDetValorPago})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 16.0!
        Me.Detail.Name = "Detail"
        '
        'xrLblDetValor
        '
        Me.xrLblDetValor.Dpi = 100.0!
        Me.xrLblDetValor.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetValor.LocationFloat = New DevExpress.Utils.PointFloat(836.0001!, 0!)
        Me.xrLblDetValor.Name = "xrLblDetValor"
        Me.xrLblDetValor.SizeF = New System.Drawing.SizeF(80.45825!, 16.0!)
        Me.xrLblDetValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetQuinhao
        '
        Me.xrLblDetQuinhao.Dpi = 100.0!
        Me.xrLblDetQuinhao.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetQuinhao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrLblDetQuinhao.Name = "xrLblDetQuinhao"
        Me.xrLblDetQuinhao.SizeF = New System.Drawing.SizeF(60.0!, 16.0!)
        Me.xrLblDetQuinhao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblDetAluno
        '
        Me.xrLblDetAluno.Dpi = 100.0!
        Me.xrLblDetAluno.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetAluno.LocationFloat = New DevExpress.Utils.PointFloat(60.0!, 0!)
        Me.xrLblDetAluno.Name = "xrLblDetAluno"
        Me.xrLblDetAluno.SizeF = New System.Drawing.SizeF(300.0!, 16.0!)
        Me.xrLblDetAluno.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'xrLblDetTitular
        '
        Me.xrLblDetTitular.Dpi = 100.0!
        Me.xrLblDetTitular.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetTitular.LocationFloat = New DevExpress.Utils.PointFloat(360.0!, 0!)
        Me.xrLblDetTitular.Name = "xrLblDetTitular"
        Me.xrLblDetTitular.SizeF = New System.Drawing.SizeF(281.4584!, 16.0!)
        Me.xrLblDetTitular.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'xrLblDetCompetencia
        '
        Me.xrLblDetCompetencia.Dpi = 100.0!
        Me.xrLblDetCompetencia.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetCompetencia.LocationFloat = New DevExpress.Utils.PointFloat(641.4584!, 0!)
        Me.xrLblDetCompetencia.Name = "xrLblDetCompetencia"
        Me.xrLblDetCompetencia.SizeF = New System.Drawing.SizeF(55.0!, 16.0!)
        Me.xrLblDetCompetencia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblDetIdRecebimento
        '
        Me.xrLblDetIdRecebimento.Dpi = 100.0!
        Me.xrLblDetIdRecebimento.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetIdRecebimento.LocationFloat = New DevExpress.Utils.PointFloat(696.4584!, 0!)
        Me.xrLblDetIdRecebimento.Name = "xrLblDetIdRecebimento"
        Me.xrLblDetIdRecebimento.SizeF = New System.Drawing.SizeF(65.0!, 16.0!)
        Me.xrLblDetIdRecebimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblDetVencimento
        '
        Me.xrLblDetVencimento.Dpi = 100.0!
        Me.xrLblDetVencimento.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetVencimento.LocationFloat = New DevExpress.Utils.PointFloat(761.4584!, 0!)
        Me.xrLblDetVencimento.Name = "xrLblDetVencimento"
        Me.xrLblDetVencimento.SizeF = New System.Drawing.SizeF(72.08337!, 16.0!)
        Me.xrLblDetVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblDetDataPagamento
        '
        Me.xrLblDetDataPagamento.Dpi = 100.0!
        Me.xrLblDetDataPagamento.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetDataPagamento.LocationFloat = New DevExpress.Utils.PointFloat(916.4584!, 0!)
        Me.xrLblDetDataPagamento.Name = "xrLblDetDataPagamento"
        Me.xrLblDetDataPagamento.SizeF = New System.Drawing.SizeF(97.08337!, 16.0!)
        Me.xrLblDetDataPagamento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblDetValorPago
        '
        Me.xrLblDetValorPago.Dpi = 100.0!
        Me.xrLblDetValorPago.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetValorPago.LocationFloat = New DevExpress.Utils.PointFloat(1013.542!, 0!)
        Me.xrLblDetValorPago.Name = "xrLblDetValorPago"
        Me.xrLblDetValorPago.SizeF = New System.Drawing.SizeF(95.45825!, 16.0!)
        Me.xrLblDetValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'TopMargin
        '
        Me.TopMargin.Dpi = 100.0!
        Me.TopMargin.HeightF = 20.0!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.Dpi = 100.0!
        Me.BottomMargin.HeightF = 20.0!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'ReportHeader
        '
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.imgLogo, Me.xrLblTitulo, Me.xrLblSubTitulo, Me.xrLineCabecalho, Me.lblCodigo, Me.xrLblCodigoAtividade, Me.lblDescricao, Me.xrLblDescricaoAtividade, Me.lblInicio, Me.xrLblInicio, Me.lblTermino, Me.xrLblTermino, Me.lblHInicio, Me.xrLblHorarioInicio, Me.lblHFim, Me.xrLblHorarioFim, Me.lblPerm, Me.xrLblPermitidos, Me.lblInsc, Me.xrLblInscritos, Me.lblVlProf, Me.xrLblValorProfessor, Me.lblVlClube, Me.xrLblValorClube, Me.lblDia, Me.xrLblDiaSemana, Me.lblTipoCodigo, Me.xrLblCodigoTipo, Me.lblTipoDescricao, Me.xrLblTipoAtividade, Me.lblStatus, Me.xrLblStatus, Me.lblProfessorCodigo, Me.xrLblCodigoProfessor, Me.lblProfessorNome, Me.xrLblNomeProfessor})
        Me.ReportHeader.Dpi = 100.0!
        Me.ReportHeader.HeightF = 140.0833!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'imgLogo
        '
        Me.imgLogo.Dpi = 100.0!
        Me.imgLogo.Image = CType(resources.GetObject("imgLogo.Image"), System.Drawing.Image)
        Me.imgLogo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.imgLogo.Name = "imgLogo"
        Me.imgLogo.SizeF = New System.Drawing.SizeF(87.0!, 87.0!)
        Me.imgLogo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage
        '
        'xrLblTitulo
        '
        Me.xrLblTitulo.Dpi = 100.0!
        Me.xrLblTitulo.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTitulo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 6.0!)
        Me.xrLblTitulo.Name = "xrLblTitulo"
        Me.xrLblTitulo.SizeF = New System.Drawing.SizeF(1109.0!, 20.0!)
        Me.xrLblTitulo.Text = "Cascatinha Country Clube"
        Me.xrLblTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblSubTitulo
        '
        Me.xrLblSubTitulo.Dpi = 100.0!
        Me.xrLblSubTitulo.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.xrLblSubTitulo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 34.0!)
        Me.xrLblSubTitulo.Name = "xrLblSubTitulo"
        Me.xrLblSubTitulo.SizeF = New System.Drawing.SizeF(1109.0!, 16.0!)
        Me.xrLblSubTitulo.Text = "Mensalidades x Turma (Abertas/Pagas) - Todos"
        Me.xrLblSubTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLineCabecalho
        '
        Me.xrLineCabecalho.BackColor = System.Drawing.Color.Transparent
        Me.xrLineCabecalho.Dpi = 100.0!
        Me.xrLineCabecalho.LocationFloat = New DevExpress.Utils.PointFloat(0!, 96.08333!)
        Me.xrLineCabecalho.Name = "xrLineCabecalho"
        Me.xrLineCabecalho.SizeF = New System.Drawing.SizeF(1109.0!, 2.0!)
        Me.xrLineCabecalho.StylePriority.UseBackColor = False
        '
        'lblCodigo
        '
        Me.lblCodigo.BackColor = System.Drawing.Color.Transparent
        Me.lblCodigo.BorderColor = System.Drawing.Color.Silver
        Me.lblCodigo.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblCodigo.Dpi = 100.0!
        Me.lblCodigo.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblCodigo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 98.08333!)
        Me.lblCodigo.Name = "lblCodigo"
        Me.lblCodigo.SizeF = New System.Drawing.SizeF(50.0!, 14.0!)
        Me.lblCodigo.StylePriority.UseBackColor = False
        Me.lblCodigo.StylePriority.UseBorderColor = False
        Me.lblCodigo.StylePriority.UseBorders = False
        Me.lblCodigo.Text = "Código"
        '
        'xrLblCodigoAtividade
        '
        Me.xrLblCodigoAtividade.BackColor = System.Drawing.Color.Transparent
        Me.xrLblCodigoAtividade.BorderColor = System.Drawing.Color.Silver
        Me.xrLblCodigoAtividade.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblCodigoAtividade.Dpi = 100.0!
        Me.xrLblCodigoAtividade.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblCodigoAtividade.LocationFloat = New DevExpress.Utils.PointFloat(50.0!, 98.08333!)
        Me.xrLblCodigoAtividade.Name = "xrLblCodigoAtividade"
        Me.xrLblCodigoAtividade.SizeF = New System.Drawing.SizeF(55.0!, 14.0!)
        Me.xrLblCodigoAtividade.StylePriority.UseBackColor = False
        Me.xrLblCodigoAtividade.StylePriority.UseBorderColor = False
        Me.xrLblCodigoAtividade.StylePriority.UseBorders = False
        Me.xrLblCodigoAtividade.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblDescricao
        '
        Me.lblDescricao.BackColor = System.Drawing.Color.Transparent
        Me.lblDescricao.BorderColor = System.Drawing.Color.Silver
        Me.lblDescricao.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblDescricao.Dpi = 100.0!
        Me.lblDescricao.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblDescricao.LocationFloat = New DevExpress.Utils.PointFloat(105.0!, 98.08333!)
        Me.lblDescricao.Name = "lblDescricao"
        Me.lblDescricao.SizeF = New System.Drawing.SizeF(70.0!, 14.0!)
        Me.lblDescricao.StylePriority.UseBackColor = False
        Me.lblDescricao.StylePriority.UseBorderColor = False
        Me.lblDescricao.StylePriority.UseBorders = False
        Me.lblDescricao.Text = "Descrição"
        '
        'xrLblDescricaoAtividade
        '
        Me.xrLblDescricaoAtividade.BackColor = System.Drawing.Color.Transparent
        Me.xrLblDescricaoAtividade.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDescricaoAtividade.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDescricaoAtividade.Dpi = 100.0!
        Me.xrLblDescricaoAtividade.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDescricaoAtividade.LocationFloat = New DevExpress.Utils.PointFloat(175.0!, 98.08333!)
        Me.xrLblDescricaoAtividade.Name = "xrLblDescricaoAtividade"
        Me.xrLblDescricaoAtividade.SizeF = New System.Drawing.SizeF(380.0!, 14.0!)
        Me.xrLblDescricaoAtividade.StylePriority.UseBackColor = False
        Me.xrLblDescricaoAtividade.StylePriority.UseBorderColor = False
        Me.xrLblDescricaoAtividade.StylePriority.UseBorders = False
        '
        'lblInicio
        '
        Me.lblInicio.BackColor = System.Drawing.Color.Transparent
        Me.lblInicio.BorderColor = System.Drawing.Color.Silver
        Me.lblInicio.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblInicio.Dpi = 100.0!
        Me.lblInicio.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblInicio.LocationFloat = New DevExpress.Utils.PointFloat(555.0!, 98.08333!)
        Me.lblInicio.Name = "lblInicio"
        Me.lblInicio.SizeF = New System.Drawing.SizeF(55.0!, 14.0!)
        Me.lblInicio.StylePriority.UseBackColor = False
        Me.lblInicio.StylePriority.UseBorderColor = False
        Me.lblInicio.StylePriority.UseBorders = False
        Me.lblInicio.Text = "Início"
        '
        'xrLblInicio
        '
        Me.xrLblInicio.BackColor = System.Drawing.Color.Transparent
        Me.xrLblInicio.BorderColor = System.Drawing.Color.Silver
        Me.xrLblInicio.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblInicio.Dpi = 100.0!
        Me.xrLblInicio.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblInicio.LocationFloat = New DevExpress.Utils.PointFloat(610.0!, 98.08333!)
        Me.xrLblInicio.Name = "xrLblInicio"
        Me.xrLblInicio.SizeF = New System.Drawing.SizeF(75.0!, 14.0!)
        Me.xrLblInicio.StylePriority.UseBackColor = False
        Me.xrLblInicio.StylePriority.UseBorderColor = False
        Me.xrLblInicio.StylePriority.UseBorders = False
        Me.xrLblInicio.StylePriority.UseTextAlignment = False
        Me.xrLblInicio.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lblTermino
        '
        Me.lblTermino.BackColor = System.Drawing.Color.Transparent
        Me.lblTermino.BorderColor = System.Drawing.Color.Silver
        Me.lblTermino.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblTermino.Dpi = 100.0!
        Me.lblTermino.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblTermino.LocationFloat = New DevExpress.Utils.PointFloat(685.0!, 98.08333!)
        Me.lblTermino.Name = "lblTermino"
        Me.lblTermino.SizeF = New System.Drawing.SizeF(70.0!, 14.0!)
        Me.lblTermino.StylePriority.UseBackColor = False
        Me.lblTermino.StylePriority.UseBorderColor = False
        Me.lblTermino.StylePriority.UseBorders = False
        Me.lblTermino.Text = "Término"
        '
        'xrLblTermino
        '
        Me.xrLblTermino.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTermino.BorderColor = System.Drawing.Color.Silver
        Me.xrLblTermino.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblTermino.Dpi = 100.0!
        Me.xrLblTermino.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblTermino.LocationFloat = New DevExpress.Utils.PointFloat(755.0!, 98.08333!)
        Me.xrLblTermino.Name = "xrLblTermino"
        Me.xrLblTermino.SizeF = New System.Drawing.SizeF(75.0!, 14.0!)
        Me.xrLblTermino.StylePriority.UseBackColor = False
        Me.xrLblTermino.StylePriority.UseBorderColor = False
        Me.xrLblTermino.StylePriority.UseBorders = False
        Me.xrLblTermino.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblHInicio
        '
        Me.lblHInicio.BackColor = System.Drawing.Color.Transparent
        Me.lblHInicio.BorderColor = System.Drawing.Color.Silver
        Me.lblHInicio.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblHInicio.Dpi = 100.0!
        Me.lblHInicio.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblHInicio.LocationFloat = New DevExpress.Utils.PointFloat(830.0!, 98.08333!)
        Me.lblHInicio.Name = "lblHInicio"
        Me.lblHInicio.SizeF = New System.Drawing.SizeF(55.0!, 14.0!)
        Me.lblHInicio.StylePriority.UseBackColor = False
        Me.lblHInicio.StylePriority.UseBorderColor = False
        Me.lblHInicio.StylePriority.UseBorders = False
        Me.lblHInicio.Text = "H. Início"
        '
        'xrLblHorarioInicio
        '
        Me.xrLblHorarioInicio.BackColor = System.Drawing.Color.Transparent
        Me.xrLblHorarioInicio.BorderColor = System.Drawing.Color.Silver
        Me.xrLblHorarioInicio.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblHorarioInicio.Dpi = 100.0!
        Me.xrLblHorarioInicio.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblHorarioInicio.LocationFloat = New DevExpress.Utils.PointFloat(885.0!, 98.08333!)
        Me.xrLblHorarioInicio.Name = "xrLblHorarioInicio"
        Me.xrLblHorarioInicio.SizeF = New System.Drawing.SizeF(55.0!, 14.0!)
        Me.xrLblHorarioInicio.StylePriority.UseBackColor = False
        Me.xrLblHorarioInicio.StylePriority.UseBorderColor = False
        Me.xrLblHorarioInicio.StylePriority.UseBorders = False
        Me.xrLblHorarioInicio.StylePriority.UseTextAlignment = False
        Me.xrLblHorarioInicio.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lblHFim
        '
        Me.lblHFim.BackColor = System.Drawing.Color.Transparent
        Me.lblHFim.BorderColor = System.Drawing.Color.Silver
        Me.lblHFim.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblHFim.Dpi = 100.0!
        Me.lblHFim.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblHFim.LocationFloat = New DevExpress.Utils.PointFloat(940.0!, 98.08333!)
        Me.lblHFim.Name = "lblHFim"
        Me.lblHFim.SizeF = New System.Drawing.SizeF(45.0!, 14.0!)
        Me.lblHFim.StylePriority.UseBackColor = False
        Me.lblHFim.StylePriority.UseBorderColor = False
        Me.lblHFim.StylePriority.UseBorders = False
        Me.lblHFim.Text = "H. Fim"
        '
        'xrLblHorarioFim
        '
        Me.xrLblHorarioFim.BackColor = System.Drawing.Color.Transparent
        Me.xrLblHorarioFim.BorderColor = System.Drawing.Color.Silver
        Me.xrLblHorarioFim.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblHorarioFim.Dpi = 100.0!
        Me.xrLblHorarioFim.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblHorarioFim.LocationFloat = New DevExpress.Utils.PointFloat(985.0!, 98.08333!)
        Me.xrLblHorarioFim.Name = "xrLblHorarioFim"
        Me.xrLblHorarioFim.SizeF = New System.Drawing.SizeF(45.0!, 14.0!)
        Me.xrLblHorarioFim.StylePriority.UseBackColor = False
        Me.xrLblHorarioFim.StylePriority.UseBorderColor = False
        Me.xrLblHorarioFim.StylePriority.UseBorders = False
        Me.xrLblHorarioFim.StylePriority.UseTextAlignment = False
        Me.xrLblHorarioFim.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lblPerm
        '
        Me.lblPerm.BackColor = System.Drawing.Color.Transparent
        Me.lblPerm.BorderColor = System.Drawing.Color.Silver
        Me.lblPerm.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblPerm.Dpi = 100.0!
        Me.lblPerm.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblPerm.LocationFloat = New DevExpress.Utils.PointFloat(1030.0!, 98.08333!)
        Me.lblPerm.Name = "lblPerm"
        Me.lblPerm.SizeF = New System.Drawing.SizeF(35.0!, 14.0!)
        Me.lblPerm.StylePriority.UseBackColor = False
        Me.lblPerm.StylePriority.UseBorderColor = False
        Me.lblPerm.StylePriority.UseBorders = False
        Me.lblPerm.Text = "Perm."
        '
        'xrLblPermitidos
        '
        Me.xrLblPermitidos.BackColor = System.Drawing.Color.Transparent
        Me.xrLblPermitidos.BorderColor = System.Drawing.Color.Silver
        Me.xrLblPermitidos.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblPermitidos.Dpi = 100.0!
        Me.xrLblPermitidos.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblPermitidos.LocationFloat = New DevExpress.Utils.PointFloat(1065.0!, 98.08333!)
        Me.xrLblPermitidos.Name = "xrLblPermitidos"
        Me.xrLblPermitidos.SizeF = New System.Drawing.SizeF(44.0!, 14.0!)
        Me.xrLblPermitidos.StylePriority.UseBackColor = False
        Me.xrLblPermitidos.StylePriority.UseBorderColor = False
        Me.xrLblPermitidos.StylePriority.UseBorders = False
        Me.xrLblPermitidos.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblInsc
        '
        Me.lblInsc.BackColor = System.Drawing.Color.Transparent
        Me.lblInsc.BorderColor = System.Drawing.Color.Silver
        Me.lblInsc.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblInsc.Dpi = 100.0!
        Me.lblInsc.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblInsc.LocationFloat = New DevExpress.Utils.PointFloat(1.583366!, 112.0833!)
        Me.lblInsc.Name = "lblInsc"
        Me.lblInsc.SizeF = New System.Drawing.SizeF(35.0!, 14.0!)
        Me.lblInsc.StylePriority.UseBackColor = False
        Me.lblInsc.StylePriority.UseBorderColor = False
        Me.lblInsc.StylePriority.UseBorders = False
        Me.lblInsc.Text = "Insc."
        '
        'xrLblInscritos
        '
        Me.xrLblInscritos.BackColor = System.Drawing.Color.Transparent
        Me.xrLblInscritos.BorderColor = System.Drawing.Color.Silver
        Me.xrLblInscritos.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblInscritos.Dpi = 100.0!
        Me.xrLblInscritos.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblInscritos.LocationFloat = New DevExpress.Utils.PointFloat(36.58336!, 112.0833!)
        Me.xrLblInscritos.Name = "xrLblInscritos"
        Me.xrLblInscritos.SizeF = New System.Drawing.SizeF(50.41664!, 14.0!)
        Me.xrLblInscritos.StylePriority.UseBackColor = False
        Me.xrLblInscritos.StylePriority.UseBorderColor = False
        Me.xrLblInscritos.StylePriority.UseBorders = False
        Me.xrLblInscritos.StylePriority.UseTextAlignment = False
        Me.xrLblInscritos.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'lblVlProf
        '
        Me.lblVlProf.BackColor = System.Drawing.Color.Transparent
        Me.lblVlProf.BorderColor = System.Drawing.Color.Silver
        Me.lblVlProf.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblVlProf.Dpi = 100.0!
        Me.lblVlProf.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblVlProf.LocationFloat = New DevExpress.Utils.PointFloat(87.0!, 112.0833!)
        Me.lblVlProf.Name = "lblVlProf"
        Me.lblVlProf.SizeF = New System.Drawing.SizeF(55.0!, 14.0!)
        Me.lblVlProf.StylePriority.UseBackColor = False
        Me.lblVlProf.StylePriority.UseBorderColor = False
        Me.lblVlProf.StylePriority.UseBorders = False
        Me.lblVlProf.Text = "Vl. Prof."
        '
        'xrLblValorProfessor
        '
        Me.xrLblValorProfessor.BackColor = System.Drawing.Color.Transparent
        Me.xrLblValorProfessor.BorderColor = System.Drawing.Color.Silver
        Me.xrLblValorProfessor.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblValorProfessor.Dpi = 100.0!
        Me.xrLblValorProfessor.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblValorProfessor.LocationFloat = New DevExpress.Utils.PointFloat(142.0!, 112.0833!)
        Me.xrLblValorProfessor.Name = "xrLblValorProfessor"
        Me.xrLblValorProfessor.SizeF = New System.Drawing.SizeF(65.0!, 14.0!)
        Me.xrLblValorProfessor.StylePriority.UseBackColor = False
        Me.xrLblValorProfessor.StylePriority.UseBorderColor = False
        Me.xrLblValorProfessor.StylePriority.UseBorders = False
        Me.xrLblValorProfessor.StylePriority.UseTextAlignment = False
        Me.xrLblValorProfessor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'lblVlClube
        '
        Me.lblVlClube.BackColor = System.Drawing.Color.Transparent
        Me.lblVlClube.BorderColor = System.Drawing.Color.Silver
        Me.lblVlClube.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblVlClube.Dpi = 100.0!
        Me.lblVlClube.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblVlClube.LocationFloat = New DevExpress.Utils.PointFloat(207.0!, 112.0833!)
        Me.lblVlClube.Name = "lblVlClube"
        Me.lblVlClube.SizeF = New System.Drawing.SizeF(60.0!, 14.0!)
        Me.lblVlClube.StylePriority.UseBackColor = False
        Me.lblVlClube.StylePriority.UseBorderColor = False
        Me.lblVlClube.StylePriority.UseBorders = False
        Me.lblVlClube.Text = "Vl. Clube"
        '
        'xrLblValorClube
        '
        Me.xrLblValorClube.BackColor = System.Drawing.Color.Transparent
        Me.xrLblValorClube.BorderColor = System.Drawing.Color.Silver
        Me.xrLblValorClube.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblValorClube.Dpi = 100.0!
        Me.xrLblValorClube.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblValorClube.LocationFloat = New DevExpress.Utils.PointFloat(267.0!, 112.0833!)
        Me.xrLblValorClube.Name = "xrLblValorClube"
        Me.xrLblValorClube.SizeF = New System.Drawing.SizeF(70.0!, 14.0!)
        Me.xrLblValorClube.StylePriority.UseBackColor = False
        Me.xrLblValorClube.StylePriority.UseBorderColor = False
        Me.xrLblValorClube.StylePriority.UseBorders = False
        Me.xrLblValorClube.StylePriority.UseTextAlignment = False
        Me.xrLblValorClube.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight
        '
        'lblDia
        '
        Me.lblDia.BackColor = System.Drawing.Color.Transparent
        Me.lblDia.BorderColor = System.Drawing.Color.Silver
        Me.lblDia.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblDia.Dpi = 100.0!
        Me.lblDia.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblDia.LocationFloat = New DevExpress.Utils.PointFloat(0!, 126.0833!)
        Me.lblDia.Name = "lblDia"
        Me.lblDia.SizeF = New System.Drawing.SizeF(142.0!, 13.99999!)
        Me.lblDia.StylePriority.UseBackColor = False
        Me.lblDia.StylePriority.UseBorderColor = False
        Me.lblDia.StylePriority.UseBorders = False
        Me.lblDia.Text = "Dia da Semana"
        '
        'xrLblDiaSemana
        '
        Me.xrLblDiaSemana.BackColor = System.Drawing.Color.Transparent
        Me.xrLblDiaSemana.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDiaSemana.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDiaSemana.Dpi = 100.0!
        Me.xrLblDiaSemana.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDiaSemana.LocationFloat = New DevExpress.Utils.PointFloat(142.0!, 126.0833!)
        Me.xrLblDiaSemana.Name = "xrLblDiaSemana"
        Me.xrLblDiaSemana.SizeF = New System.Drawing.SizeF(125.0!, 13.99999!)
        Me.xrLblDiaSemana.StylePriority.UseBackColor = False
        Me.xrLblDiaSemana.StylePriority.UseBorderColor = False
        Me.xrLblDiaSemana.StylePriority.UseBorders = False
        '
        'lblTipoCodigo
        '
        Me.lblTipoCodigo.BackColor = System.Drawing.Color.Transparent
        Me.lblTipoCodigo.BorderColor = System.Drawing.Color.Silver
        Me.lblTipoCodigo.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblTipoCodigo.Dpi = 100.0!
        Me.lblTipoCodigo.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblTipoCodigo.LocationFloat = New DevExpress.Utils.PointFloat(267.0!, 126.0833!)
        Me.lblTipoCodigo.Name = "lblTipoCodigo"
        Me.lblTipoCodigo.SizeF = New System.Drawing.SizeF(53.0!, 13.99999!)
        Me.lblTipoCodigo.StylePriority.UseBackColor = False
        Me.lblTipoCodigo.StylePriority.UseBorderColor = False
        Me.lblTipoCodigo.StylePriority.UseBorders = False
        Me.lblTipoCodigo.Text = "Código"
        '
        'xrLblCodigoTipo
        '
        Me.xrLblCodigoTipo.BackColor = System.Drawing.Color.Transparent
        Me.xrLblCodigoTipo.BorderColor = System.Drawing.Color.Silver
        Me.xrLblCodigoTipo.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblCodigoTipo.Dpi = 100.0!
        Me.xrLblCodigoTipo.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblCodigoTipo.LocationFloat = New DevExpress.Utils.PointFloat(320.0!, 126.0833!)
        Me.xrLblCodigoTipo.Name = "xrLblCodigoTipo"
        Me.xrLblCodigoTipo.SizeF = New System.Drawing.SizeF(45.0!, 14.0!)
        Me.xrLblCodigoTipo.StylePriority.UseBackColor = False
        Me.xrLblCodigoTipo.StylePriority.UseBorderColor = False
        Me.xrLblCodigoTipo.StylePriority.UseBorders = False
        Me.xrLblCodigoTipo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblTipoDescricao
        '
        Me.lblTipoDescricao.BackColor = System.Drawing.Color.Transparent
        Me.lblTipoDescricao.BorderColor = System.Drawing.Color.Silver
        Me.lblTipoDescricao.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblTipoDescricao.Dpi = 100.0!
        Me.lblTipoDescricao.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblTipoDescricao.LocationFloat = New DevExpress.Utils.PointFloat(365.0!, 126.0833!)
        Me.lblTipoDescricao.Name = "lblTipoDescricao"
        Me.lblTipoDescricao.SizeF = New System.Drawing.SizeF(95.0!, 14.0!)
        Me.lblTipoDescricao.StylePriority.UseBackColor = False
        Me.lblTipoDescricao.StylePriority.UseBorderColor = False
        Me.lblTipoDescricao.StylePriority.UseBorders = False
        Me.lblTipoDescricao.Text = "Tipo de Atividade"
        '
        'xrLblTipoAtividade
        '
        Me.xrLblTipoAtividade.BackColor = System.Drawing.Color.Transparent
        Me.xrLblTipoAtividade.BorderColor = System.Drawing.Color.Silver
        Me.xrLblTipoAtividade.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblTipoAtividade.Dpi = 100.0!
        Me.xrLblTipoAtividade.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblTipoAtividade.LocationFloat = New DevExpress.Utils.PointFloat(460.0!, 126.0833!)
        Me.xrLblTipoAtividade.Name = "xrLblTipoAtividade"
        Me.xrLblTipoAtividade.SizeF = New System.Drawing.SizeF(225.0!, 14.0!)
        Me.xrLblTipoAtividade.StylePriority.UseBackColor = False
        Me.xrLblTipoAtividade.StylePriority.UseBorderColor = False
        Me.xrLblTipoAtividade.StylePriority.UseBorders = False
        '
        'lblStatus
        '
        Me.lblStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblStatus.BorderColor = System.Drawing.Color.Silver
        Me.lblStatus.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblStatus.Dpi = 100.0!
        Me.lblStatus.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatus.LocationFloat = New DevExpress.Utils.PointFloat(685.0!, 126.0833!)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.SizeF = New System.Drawing.SizeF(45.0!, 14.0!)
        Me.lblStatus.StylePriority.UseBackColor = False
        Me.lblStatus.StylePriority.UseBorderColor = False
        Me.lblStatus.StylePriority.UseBorders = False
        Me.lblStatus.Text = "Status"
        '
        'xrLblStatus
        '
        Me.xrLblStatus.BackColor = System.Drawing.Color.Transparent
        Me.xrLblStatus.BorderColor = System.Drawing.Color.Silver
        Me.xrLblStatus.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblStatus.Dpi = 100.0!
        Me.xrLblStatus.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblStatus.LocationFloat = New DevExpress.Utils.PointFloat(730.0!, 126.0833!)
        Me.xrLblStatus.Name = "xrLblStatus"
        Me.xrLblStatus.SizeF = New System.Drawing.SizeF(379.0004!, 14.0!)
        Me.xrLblStatus.StylePriority.UseBackColor = False
        Me.xrLblStatus.StylePriority.UseBorderColor = False
        Me.xrLblStatus.StylePriority.UseBorders = False
        '
        'lblProfessorCodigo
        '
        Me.lblProfessorCodigo.BackColor = System.Drawing.Color.Transparent
        Me.lblProfessorCodigo.BorderColor = System.Drawing.Color.Silver
        Me.lblProfessorCodigo.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblProfessorCodigo.Dpi = 100.0!
        Me.lblProfessorCodigo.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblProfessorCodigo.LocationFloat = New DevExpress.Utils.PointFloat(337.0!, 112.0833!)
        Me.lblProfessorCodigo.Name = "lblProfessorCodigo"
        Me.lblProfessorCodigo.SizeF = New System.Drawing.SizeF(45.0!, 14.0!)
        Me.lblProfessorCodigo.StylePriority.UseBackColor = False
        Me.lblProfessorCodigo.StylePriority.UseBorderColor = False
        Me.lblProfessorCodigo.StylePriority.UseBorders = False
        Me.lblProfessorCodigo.Text = "Código"
        '
        'xrLblCodigoProfessor
        '
        Me.xrLblCodigoProfessor.BackColor = System.Drawing.Color.Transparent
        Me.xrLblCodigoProfessor.BorderColor = System.Drawing.Color.Silver
        Me.xrLblCodigoProfessor.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblCodigoProfessor.Dpi = 100.0!
        Me.xrLblCodigoProfessor.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblCodigoProfessor.LocationFloat = New DevExpress.Utils.PointFloat(382.0!, 112.0833!)
        Me.xrLblCodigoProfessor.Name = "xrLblCodigoProfessor"
        Me.xrLblCodigoProfessor.SizeF = New System.Drawing.SizeF(45.0!, 14.0!)
        Me.xrLblCodigoProfessor.StylePriority.UseBackColor = False
        Me.xrLblCodigoProfessor.StylePriority.UseBorderColor = False
        Me.xrLblCodigoProfessor.StylePriority.UseBorders = False
        Me.xrLblCodigoProfessor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblProfessorNome
        '
        Me.lblProfessorNome.BackColor = System.Drawing.Color.Transparent
        Me.lblProfessorNome.BorderColor = System.Drawing.Color.Silver
        Me.lblProfessorNome.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.lblProfessorNome.Dpi = 100.0!
        Me.lblProfessorNome.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblProfessorNome.LocationFloat = New DevExpress.Utils.PointFloat(427.0!, 112.0833!)
        Me.lblProfessorNome.Name = "lblProfessorNome"
        Me.lblProfessorNome.SizeF = New System.Drawing.SizeF(83.54187!, 14.0!)
        Me.lblProfessorNome.StylePriority.UseBackColor = False
        Me.lblProfessorNome.StylePriority.UseBorderColor = False
        Me.lblProfessorNome.StylePriority.UseBorders = False
        Me.lblProfessorNome.Text = "Nome Professor"
        '
        'xrLblNomeProfessor
        '
        Me.xrLblNomeProfessor.BackColor = System.Drawing.Color.Transparent
        Me.xrLblNomeProfessor.BorderColor = System.Drawing.Color.Silver
        Me.xrLblNomeProfessor.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblNomeProfessor.Dpi = 100.0!
        Me.xrLblNomeProfessor.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblNomeProfessor.LocationFloat = New DevExpress.Utils.PointFloat(510.5419!, 112.0834!)
        Me.xrLblNomeProfessor.Name = "xrLblNomeProfessor"
        Me.xrLblNomeProfessor.SizeF = New System.Drawing.SizeF(598.4581!, 14.0!)
        Me.xrLblNomeProfessor.StylePriority.UseBackColor = False
        Me.xrLblNomeProfessor.StylePriority.UseBorderColor = False
        Me.xrLblNomeProfessor.StylePriority.UseBorders = False
        '
        'GroupHeaderColunas
        '
        Me.GroupHeaderColunas.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.XrLabel1, Me.colQuinhao, Me.colAluno, Me.colTitular, Me.colComp, Me.colIdRec, Me.colVencimento, Me.colDataPagto, Me.colValorPago})
        Me.GroupHeaderColunas.Dpi = 100.0!
        Me.GroupHeaderColunas.HeightF = 16.0!
        Me.GroupHeaderColunas.Name = "GroupHeaderColunas"
        '
        'XrLabel1
        '
        Me.XrLabel1.BackColor = System.Drawing.Color.Transparent
        Me.XrLabel1.BorderColor = System.Drawing.Color.Silver
        Me.XrLabel1.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.XrLabel1.Dpi = 100.0!
        Me.XrLabel1.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.XrLabel1.LocationFloat = New DevExpress.Utils.PointFloat(833.5417!, 0!)
        Me.XrLabel1.Name = "XrLabel1"
        Me.XrLabel1.SizeF = New System.Drawing.SizeF(80.0!, 16.0!)
        Me.XrLabel1.StylePriority.UseBackColor = False
        Me.XrLabel1.StylePriority.UseBorderColor = False
        Me.XrLabel1.StylePriority.UseBorders = False
        Me.XrLabel1.Text = "Valor"
        Me.XrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'colQuinhao
        '
        Me.colQuinhao.BackColor = System.Drawing.Color.Transparent
        Me.colQuinhao.BorderColor = System.Drawing.Color.Silver
        Me.colQuinhao.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.colQuinhao.Dpi = 100.0!
        Me.colQuinhao.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.colQuinhao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.colQuinhao.Name = "colQuinhao"
        Me.colQuinhao.SizeF = New System.Drawing.SizeF(60.0!, 16.0!)
        Me.colQuinhao.StylePriority.UseBackColor = False
        Me.colQuinhao.StylePriority.UseBorderColor = False
        Me.colQuinhao.StylePriority.UseBorders = False
        Me.colQuinhao.Text = "Quinhão"
        '
        'colAluno
        '
        Me.colAluno.BackColor = System.Drawing.Color.Transparent
        Me.colAluno.BorderColor = System.Drawing.Color.Silver
        Me.colAluno.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.colAluno.Dpi = 100.0!
        Me.colAluno.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.colAluno.LocationFloat = New DevExpress.Utils.PointFloat(60.0!, 0!)
        Me.colAluno.Name = "colAluno"
        Me.colAluno.SizeF = New System.Drawing.SizeF(300.0!, 16.0!)
        Me.colAluno.StylePriority.UseBackColor = False
        Me.colAluno.StylePriority.UseBorderColor = False
        Me.colAluno.StylePriority.UseBorders = False
        Me.colAluno.Text = "Aluno"
        Me.colAluno.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'colTitular
        '
        Me.colTitular.BackColor = System.Drawing.Color.Transparent
        Me.colTitular.BorderColor = System.Drawing.Color.Silver
        Me.colTitular.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.colTitular.Dpi = 100.0!
        Me.colTitular.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.colTitular.LocationFloat = New DevExpress.Utils.PointFloat(360.0!, 0!)
        Me.colTitular.Name = "colTitular"
        Me.colTitular.SizeF = New System.Drawing.SizeF(281.4584!, 16.0!)
        Me.colTitular.StylePriority.UseBackColor = False
        Me.colTitular.StylePriority.UseBorderColor = False
        Me.colTitular.StylePriority.UseBorders = False
        Me.colTitular.Text = "Titular"
        Me.colTitular.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'colComp
        '
        Me.colComp.BackColor = System.Drawing.Color.Transparent
        Me.colComp.BorderColor = System.Drawing.Color.Silver
        Me.colComp.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.colComp.Dpi = 100.0!
        Me.colComp.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.colComp.LocationFloat = New DevExpress.Utils.PointFloat(641.4584!, 0!)
        Me.colComp.Name = "colComp"
        Me.colComp.SizeF = New System.Drawing.SizeF(55.0!, 16.0!)
        Me.colComp.StylePriority.UseBackColor = False
        Me.colComp.StylePriority.UseBorderColor = False
        Me.colComp.StylePriority.UseBorders = False
        Me.colComp.StylePriority.UseTextAlignment = False
        Me.colComp.Text = "Comp."
        Me.colComp.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'colIdRec
        '
        Me.colIdRec.BackColor = System.Drawing.Color.Transparent
        Me.colIdRec.BorderColor = System.Drawing.Color.Silver
        Me.colIdRec.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.colIdRec.Dpi = 100.0!
        Me.colIdRec.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.colIdRec.LocationFloat = New DevExpress.Utils.PointFloat(696.4584!, 0!)
        Me.colIdRec.Name = "colIdRec"
        Me.colIdRec.SizeF = New System.Drawing.SizeF(65.0!, 16.0!)
        Me.colIdRec.StylePriority.UseBackColor = False
        Me.colIdRec.StylePriority.UseBorderColor = False
        Me.colIdRec.StylePriority.UseBorders = False
        Me.colIdRec.Text = "Número"
        '
        'colVencimento
        '
        Me.colVencimento.BackColor = System.Drawing.Color.Transparent
        Me.colVencimento.BorderColor = System.Drawing.Color.Silver
        Me.colVencimento.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.colVencimento.Dpi = 100.0!
        Me.colVencimento.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.colVencimento.LocationFloat = New DevExpress.Utils.PointFloat(761.4584!, 0!)
        Me.colVencimento.Name = "colVencimento"
        Me.colVencimento.SizeF = New System.Drawing.SizeF(72.08331!, 16.0!)
        Me.colVencimento.StylePriority.UseBackColor = False
        Me.colVencimento.StylePriority.UseBorderColor = False
        Me.colVencimento.StylePriority.UseBorders = False
        Me.colVencimento.StylePriority.UseTextAlignment = False
        Me.colVencimento.Text = "Vencimento"
        Me.colVencimento.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'colDataPagto
        '
        Me.colDataPagto.BackColor = System.Drawing.Color.Transparent
        Me.colDataPagto.BorderColor = System.Drawing.Color.Silver
        Me.colDataPagto.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.colDataPagto.Dpi = 100.0!
        Me.colDataPagto.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.colDataPagto.LocationFloat = New DevExpress.Utils.PointFloat(913.5417!, 0!)
        Me.colDataPagto.Name = "colDataPagto"
        Me.colDataPagto.SizeF = New System.Drawing.SizeF(100.0!, 16.0!)
        Me.colDataPagto.StylePriority.UseBackColor = False
        Me.colDataPagto.StylePriority.UseBorderColor = False
        Me.colDataPagto.StylePriority.UseBorders = False
        Me.colDataPagto.StylePriority.UseTextAlignment = False
        Me.colDataPagto.Text = "Data Pagto"
        Me.colDataPagto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter
        '
        'colValorPago
        '
        Me.colValorPago.BackColor = System.Drawing.Color.Transparent
        Me.colValorPago.BorderColor = System.Drawing.Color.Silver
        Me.colValorPago.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.colValorPago.Dpi = 100.0!
        Me.colValorPago.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.colValorPago.LocationFloat = New DevExpress.Utils.PointFloat(1013.542!, 0!)
        Me.colValorPago.Name = "colValorPago"
        Me.colValorPago.SizeF = New System.Drawing.SizeF(95.45837!, 16.0!)
        Me.colValorPago.StylePriority.UseBackColor = False
        Me.colValorPago.StylePriority.UseBorderColor = False
        Me.colValorPago.StylePriority.UseBorders = False
        Me.colValorPago.Text = "Valor Pago"
        Me.colValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'ReportFooter
        '
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.lblTotais, Me.xrLblTotalRegistros, Me.lblTotalValor, Me.xrLblTotalValorPago})
        Me.ReportFooter.Dpi = 100.0!
        Me.ReportFooter.HeightF = 18.0!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'lblTotais
        '
        Me.lblTotais.Dpi = 100.0!
        Me.lblTotais.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotais.LocationFloat = New DevExpress.Utils.PointFloat(610.0!, 0!)
        Me.lblTotais.Name = "lblTotais"
        Me.lblTotais.SizeF = New System.Drawing.SizeF(70.0!, 16.0!)
        Me.lblTotais.Text = "Totais :"
        Me.lblTotais.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalRegistros
        '
        Me.xrLblTotalRegistros.Dpi = 100.0!
        Me.xrLblTotalRegistros.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTotalRegistros.LocationFloat = New DevExpress.Utils.PointFloat(680.0!, 0!)
        Me.xrLblTotalRegistros.Name = "xrLblTotalRegistros"
        Me.xrLblTotalRegistros.SizeF = New System.Drawing.SizeF(70.0!, 16.0!)
        Me.xrLblTotalRegistros.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'lblTotalValor
        '
        Me.lblTotalValor.Dpi = 100.0!
        Me.lblTotalValor.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalValor.LocationFloat = New DevExpress.Utils.PointFloat(790.0!, 0!)
        Me.lblTotalValor.Name = "lblTotalValor"
        Me.lblTotalValor.SizeF = New System.Drawing.SizeF(180.0!, 16.0!)
        Me.lblTotalValor.Text = "Mensalidade"
        Me.lblTotalValor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblTotalValorPago
        '
        Me.xrLblTotalValorPago.Dpi = 100.0!
        Me.xrLblTotalValorPago.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTotalValorPago.LocationFloat = New DevExpress.Utils.PointFloat(970.0!, 0!)
        Me.xrLblTotalValorPago.Name = "xrLblTotalValorPago"
        Me.xrLblTotalValorPago.SizeF = New System.Drawing.SizeF(139.0!, 16.0!)
        Me.xrLblTotalValorPago.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'PageFooter
        '
        Me.PageFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLineRodape, Me.xrLblDataImpressao, Me.xrPageInfoPagina, Me.xrLblVersao})
        Me.PageFooter.Dpi = 100.0!
        Me.PageFooter.HeightF = 25.0!
        Me.PageFooter.Name = "PageFooter"
        '
        'xrLineRodape
        '
        Me.xrLineRodape.Dpi = 100.0!
        Me.xrLineRodape.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrLineRodape.Name = "xrLineRodape"
        Me.xrLineRodape.SizeF = New System.Drawing.SizeF(1109.0!, 2.0!)
        '
        'xrLblDataImpressao
        '
        Me.xrLblDataImpressao.Dpi = 100.0!
        Me.xrLblDataImpressao.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.xrLblDataImpressao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 5.0!)
        Me.xrLblDataImpressao.Name = "xrLblDataImpressao"
        Me.xrLblDataImpressao.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        '
        'xrPageInfoPagina
        '
        Me.xrPageInfoPagina.Dpi = 100.0!
        Me.xrPageInfoPagina.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.xrPageInfoPagina.Format = "Pagina : {0} / {1}"
        Me.xrPageInfoPagina.LocationFloat = New DevExpress.Utils.PointFloat(405.0!, 5.0!)
        Me.xrPageInfoPagina.Name = "xrPageInfoPagina"
        Me.xrPageInfoPagina.SizeF = New System.Drawing.SizeF(300.0!, 14.0!)
        Me.xrPageInfoPagina.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblVersao
        '
        Me.xrLblVersao.Dpi = 100.0!
        Me.xrLblVersao.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.xrLblVersao.LocationFloat = New DevExpress.Utils.PointFloat(909.0!, 5.0!)
        Me.xrLblVersao.Name = "xrLblVersao"
        Me.xrLblVersao.SizeF = New System.Drawing.SizeF(200.0!, 14.0!)
        Me.xrLblVersao.Text = "Versao : 20.24.7.31"
        Me.xrLblVersao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrRelatorioMensalidadesTurma
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.ReportHeader, Me.GroupHeaderColunas, Me.Detail, Me.ReportFooter, Me.PageFooter, Me.BottomMargin})
        Me.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.Landscape = True
        Me.Margins = New System.Drawing.Printing.Margins(30, 30, 20, 20)
        Me.PageHeight = 827
        Me.PageWidth = 1169
        Me.PaperKind = System.Drawing.Printing.PaperKind.A4
        Me.Version = "16.1"
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents Detail As DevExpress.XtraReports.UI.DetailBand
    Friend WithEvents TopMargin As DevExpress.XtraReports.UI.TopMarginBand
    Friend WithEvents BottomMargin As DevExpress.XtraReports.UI.BottomMarginBand
    Friend WithEvents ReportHeader As DevExpress.XtraReports.UI.ReportHeaderBand
    Friend WithEvents GroupHeaderColunas As DevExpress.XtraReports.UI.GroupHeaderBand
    Friend WithEvents ReportFooter As DevExpress.XtraReports.UI.ReportFooterBand
    Friend WithEvents PageFooter As DevExpress.XtraReports.UI.PageFooterBand
    Friend WithEvents xrLblTitulo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblSubTitulo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLineCabecalho As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents xrLineRodape As DevExpress.XtraReports.UI.XRLine
    Friend WithEvents xrLblDataImpressao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrPageInfoPagina As DevExpress.XtraReports.UI.XRPageInfo
    Friend WithEvents xrLblVersao As DevExpress.XtraReports.UI.XRLabel

    Friend WithEvents xrLblCodigoAtividade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDescricaoAtividade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblInicio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTermino As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblHorarioInicio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblHorarioFim As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblPermitidos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblInscritos As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblValorProfessor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblValorClube As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDiaSemana As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblCodigoTipo As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTipoAtividade As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblStatus As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblCodigoProfessor As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblNomeProfessor As DevExpress.XtraReports.UI.XRLabel

    Friend WithEvents xrLblDetQuinhao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetAluno As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetTitular As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetCompetencia As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetIdRecebimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetVencimento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetDataPagamento As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetValorPago As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalRegistros As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblTotalValorPago As DevExpress.XtraReports.UI.XRLabel
    Public WithEvents imgLogo As XRPictureBox
    Friend WithEvents lblCodigo As XRLabel
    Friend WithEvents lblDescricao As XRLabel
    Friend WithEvents lblInicio As XRLabel
    Friend WithEvents lblTermino As XRLabel
    Friend WithEvents lblHInicio As XRLabel
    Friend WithEvents lblHFim As XRLabel
    Friend WithEvents lblPerm As XRLabel
    Friend WithEvents lblInsc As XRLabel
    Friend WithEvents lblVlProf As XRLabel
    Friend WithEvents lblVlClube As XRLabel
    Friend WithEvents lblDia As XRLabel
    Friend WithEvents lblTipoCodigo As XRLabel
    Friend WithEvents lblTipoDescricao As XRLabel
    Friend WithEvents lblStatus As XRLabel
    Friend WithEvents lblProfessorCodigo As XRLabel
    Friend WithEvents lblProfessorNome As XRLabel
    Friend WithEvents colQuinhao As XRLabel
    Friend WithEvents colAluno As XRLabel
    Friend WithEvents colTitular As XRLabel
    Friend WithEvents colComp As XRLabel
    Friend WithEvents colIdRec As XRLabel
    Friend WithEvents colVencimento As XRLabel
    Friend WithEvents colDataPagto As XRLabel
    Friend WithEvents colValorPago As XRLabel
    Friend WithEvents lblTotais As XRLabel
    Friend WithEvents lblTotalValor As XRLabel
    Friend WithEvents XrLabel1 As XRLabel
    Friend WithEvents xrLblDetValor As XRLabel
End Class
