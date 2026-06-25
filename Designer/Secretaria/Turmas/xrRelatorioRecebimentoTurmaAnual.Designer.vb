Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraReports.Parameters
Imports System.Drawing
Imports System.Drawing.Printing

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Public Class xrRelatorioRecebimentoTurmas
    Inherits DevExpress.XtraReports.UI.XtraReport

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(xrRelatorioRecebimentoTurmas))
        Me.Detail = New DevExpress.XtraReports.UI.DetailBand()
        Me.xrLblDetQuinhao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetNomeSocio = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetAno = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetJaneiro = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetFevereiro = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetMarco = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetAbril = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetMaio = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetJunho = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetJulho = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetAgosto = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetSetembro = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetOutubro = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetNovembro = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblDetDezembro = New DevExpress.XtraReports.UI.XRLabel()
        Me.TopMargin = New DevExpress.XtraReports.UI.TopMarginBand()
        Me.BottomMargin = New DevExpress.XtraReports.UI.BottomMarginBand()
        Me.ReportHeader = New DevExpress.XtraReports.UI.ReportHeaderBand()
        Me.xrLblTitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLblSubTitulo = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrLineCabecalho = New DevExpress.XtraReports.UI.XRLine()
        Me.xrTableCabecalho = New DevExpress.XtraReports.UI.XRTable()
        Me.rowAtividade = New DevExpress.XtraReports.UI.XRTableRow()
        Me.celCodigoLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celCodigo = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmCodigoAtividade = New DevExpress.XtraReports.Parameters.Parameter()
        Me.celDescLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celDesc = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmDescricaoAtividade = New DevExpress.XtraReports.Parameters.Parameter()
        Me.celIniLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celIni = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmDataInicio = New DevExpress.XtraReports.Parameters.Parameter()
        Me.celFimLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celFim = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmDataFim = New DevExpress.XtraReports.Parameters.Parameter()
        Me.celHoraIniLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celHoraIni = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmHorarioInicio = New DevExpress.XtraReports.Parameters.Parameter()
        Me.celHoraFimLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celHoraFim = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmHorarioFim = New DevExpress.XtraReports.Parameters.Parameter()
        Me.rowTipo = New DevExpress.XtraReports.UI.XRTableRow()
        Me.celDiaLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celDia = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmDiaSemana = New DevExpress.XtraReports.Parameters.Parameter()
        Me.celTipoLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celTipoAtivLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celTipoCod = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmCodigoTipo = New DevExpress.XtraReports.Parameters.Parameter()
        Me.celTipo = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTipoAtividade = New DevExpress.XtraReports.Parameters.Parameter()
        Me.celProfessorLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celProfessor = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmValorSocio = New DevExpress.XtraReports.Parameters.Parameter()
        Me.celClubeLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.celClube = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmValorNaoSocio = New DevExpress.XtraReports.Parameters.Parameter()
        Me.rowProfessorTitulo = New DevExpress.XtraReports.UI.XRTableRow()
        Me.prCodLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prDescLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prTelLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prTel2Lbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prPermLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prInscLbl = New DevExpress.XtraReports.UI.XRTableCell()
        Me.rowProfessor = New DevExpress.XtraReports.UI.XRTableRow()
        Me.prCod = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmCodigoProfessor = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prDesc = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmNomeProfessor = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prTel = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTelefoneProfessor = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prTel2 = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prPerm = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmPermitidos = New DevExpress.XtraReports.Parameters.Parameter()
        Me.prInsc = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmInscritos = New DevExpress.XtraReports.Parameters.Parameter()
        Me.imgLogo = New DevExpress.XtraReports.UI.XRPictureBox()
        Me.GroupHeaderColunas = New DevExpress.XtraReports.UI.GroupHeaderBand()
        Me.xrTableHeaderColunas = New DevExpress.XtraReports.UI.XRTable()
        Me.rowColunas = New DevExpress.XtraReports.UI.XRTableRow()
        Me.hQuinhao = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hNome = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hAno = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hJan = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hFev = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hMar = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hAbr = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hMai = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hJun = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hJul = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hAgo = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hSet = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hOut = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hNov = New DevExpress.XtraReports.UI.XRTableCell()
        Me.hDez = New DevExpress.XtraReports.UI.XRTableCell()
        Me.ReportFooter = New DevExpress.XtraReports.UI.ReportFooterBand()
        Me.xrTableTotais = New DevExpress.XtraReports.UI.XRTable()
        Me.trTot1 = New DevExpress.XtraReports.UI.XRTableRow()
        Me.tJan = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalJaneiro = New DevExpress.XtraReports.Parameters.Parameter()
        Me.tAbr = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalAbril = New DevExpress.XtraReports.Parameters.Parameter()
        Me.tJul = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalJulho = New DevExpress.XtraReports.Parameters.Parameter()
        Me.tOut = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalOutubro = New DevExpress.XtraReports.Parameters.Parameter()
        Me.trTot2 = New DevExpress.XtraReports.UI.XRTableRow()
        Me.tFev = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalFevereiro = New DevExpress.XtraReports.Parameters.Parameter()
        Me.tMai = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalMaio = New DevExpress.XtraReports.Parameters.Parameter()
        Me.tAgo = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalAgosto = New DevExpress.XtraReports.Parameters.Parameter()
        Me.tNov = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalNovembro = New DevExpress.XtraReports.Parameters.Parameter()
        Me.trTot3 = New DevExpress.XtraReports.UI.XRTableRow()
        Me.tMar = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalMarco = New DevExpress.XtraReports.Parameters.Parameter()
        Me.tJun = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalJunho = New DevExpress.XtraReports.Parameters.Parameter()
        Me.tSet = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalSetembro = New DevExpress.XtraReports.Parameters.Parameter()
        Me.tDez = New DevExpress.XtraReports.UI.XRTableCell()
        Me.prmTotalDezembro = New DevExpress.XtraReports.Parameters.Parameter()
        Me.PageFooter = New DevExpress.XtraReports.UI.PageFooterBand()
        Me.xrLineRodape = New DevExpress.XtraReports.UI.XRLine()
        Me.xrLblDataImpressao = New DevExpress.XtraReports.UI.XRLabel()
        Me.xrPageInfoPagina = New DevExpress.XtraReports.UI.XRPageInfo()
        Me.xrLblVersao = New DevExpress.XtraReports.UI.XRLabel()
        CType(Me.xrTableCabecalho, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xrTableHeaderColunas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.xrTableTotais, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'Detail
        '
        Me.Detail.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblDetQuinhao, Me.xrLblDetNomeSocio, Me.xrLblDetAno, Me.xrLblDetJaneiro, Me.xrLblDetFevereiro, Me.xrLblDetMarco, Me.xrLblDetAbril, Me.xrLblDetMaio, Me.xrLblDetJunho, Me.xrLblDetJulho, Me.xrLblDetAgosto, Me.xrLblDetSetembro, Me.xrLblDetOutubro, Me.xrLblDetNovembro, Me.xrLblDetDezembro})
        Me.Detail.Dpi = 100.0!
        Me.Detail.HeightF = 16.0!
        Me.Detail.Name = "Detail"
        '
        'xrLblDetQuinhao
        '
        Me.xrLblDetQuinhao.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetQuinhao.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetQuinhao.Dpi = 100.0!
        Me.xrLblDetQuinhao.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetQuinhao.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrLblDetQuinhao.Name = "xrLblDetQuinhao"
        Me.xrLblDetQuinhao.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetQuinhao.SizeF = New System.Drawing.SizeF(50.0!, 16.0!)
        Me.xrLblDetQuinhao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblDetNomeSocio
        '
        Me.xrLblDetNomeSocio.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetNomeSocio.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetNomeSocio.Dpi = 100.0!
        Me.xrLblDetNomeSocio.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetNomeSocio.LocationFloat = New DevExpress.Utils.PointFloat(50.0!, 0!)
        Me.xrLblDetNomeSocio.Name = "xrLblDetNomeSocio"
        Me.xrLblDetNomeSocio.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetNomeSocio.SizeF = New System.Drawing.SizeF(250.0!, 16.0!)
        Me.xrLblDetNomeSocio.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        '
        'xrLblDetAno
        '
        Me.xrLblDetAno.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetAno.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetAno.Dpi = 100.0!
        Me.xrLblDetAno.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetAno.LocationFloat = New DevExpress.Utils.PointFloat(300.0!, 0!)
        Me.xrLblDetAno.Name = "xrLblDetAno"
        Me.xrLblDetAno.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetAno.SizeF = New System.Drawing.SizeF(35.0!, 16.0!)
        Me.xrLblDetAno.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblDetJaneiro
        '
        Me.xrLblDetJaneiro.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetJaneiro.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetJaneiro.Dpi = 100.0!
        Me.xrLblDetJaneiro.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetJaneiro.LocationFloat = New DevExpress.Utils.PointFloat(335.0!, 0!)
        Me.xrLblDetJaneiro.Name = "xrLblDetJaneiro"
        Me.xrLblDetJaneiro.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetJaneiro.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetJaneiro.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetFevereiro
        '
        Me.xrLblDetFevereiro.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetFevereiro.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetFevereiro.Dpi = 100.0!
        Me.xrLblDetFevereiro.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetFevereiro.LocationFloat = New DevExpress.Utils.PointFloat(399.5!, 0!)
        Me.xrLblDetFevereiro.Name = "xrLblDetFevereiro"
        Me.xrLblDetFevereiro.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetFevereiro.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetFevereiro.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetMarco
        '
        Me.xrLblDetMarco.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetMarco.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetMarco.Dpi = 100.0!
        Me.xrLblDetMarco.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetMarco.LocationFloat = New DevExpress.Utils.PointFloat(464.0!, 0!)
        Me.xrLblDetMarco.Name = "xrLblDetMarco"
        Me.xrLblDetMarco.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetMarco.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetMarco.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetAbril
        '
        Me.xrLblDetAbril.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetAbril.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetAbril.Dpi = 100.0!
        Me.xrLblDetAbril.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetAbril.LocationFloat = New DevExpress.Utils.PointFloat(528.5!, 0!)
        Me.xrLblDetAbril.Name = "xrLblDetAbril"
        Me.xrLblDetAbril.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetAbril.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetAbril.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetMaio
        '
        Me.xrLblDetMaio.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetMaio.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetMaio.Dpi = 100.0!
        Me.xrLblDetMaio.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetMaio.LocationFloat = New DevExpress.Utils.PointFloat(593.0!, 0!)
        Me.xrLblDetMaio.Name = "xrLblDetMaio"
        Me.xrLblDetMaio.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetMaio.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetMaio.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetJunho
        '
        Me.xrLblDetJunho.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetJunho.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetJunho.Dpi = 100.0!
        Me.xrLblDetJunho.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetJunho.LocationFloat = New DevExpress.Utils.PointFloat(657.5!, 0!)
        Me.xrLblDetJunho.Name = "xrLblDetJunho"
        Me.xrLblDetJunho.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetJunho.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetJunho.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetJulho
        '
        Me.xrLblDetJulho.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetJulho.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetJulho.Dpi = 100.0!
        Me.xrLblDetJulho.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetJulho.LocationFloat = New DevExpress.Utils.PointFloat(722.0!, 0!)
        Me.xrLblDetJulho.Name = "xrLblDetJulho"
        Me.xrLblDetJulho.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetJulho.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetJulho.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetAgosto
        '
        Me.xrLblDetAgosto.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetAgosto.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetAgosto.Dpi = 100.0!
        Me.xrLblDetAgosto.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetAgosto.LocationFloat = New DevExpress.Utils.PointFloat(786.5!, 0!)
        Me.xrLblDetAgosto.Name = "xrLblDetAgosto"
        Me.xrLblDetAgosto.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetAgosto.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetAgosto.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetSetembro
        '
        Me.xrLblDetSetembro.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetSetembro.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetSetembro.Dpi = 100.0!
        Me.xrLblDetSetembro.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetSetembro.LocationFloat = New DevExpress.Utils.PointFloat(851.0!, 0!)
        Me.xrLblDetSetembro.Name = "xrLblDetSetembro"
        Me.xrLblDetSetembro.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetSetembro.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetSetembro.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetOutubro
        '
        Me.xrLblDetOutubro.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetOutubro.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetOutubro.Dpi = 100.0!
        Me.xrLblDetOutubro.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetOutubro.LocationFloat = New DevExpress.Utils.PointFloat(915.5!, 0!)
        Me.xrLblDetOutubro.Name = "xrLblDetOutubro"
        Me.xrLblDetOutubro.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetOutubro.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetOutubro.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetNovembro
        '
        Me.xrLblDetNovembro.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetNovembro.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetNovembro.Dpi = 100.0!
        Me.xrLblDetNovembro.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetNovembro.LocationFloat = New DevExpress.Utils.PointFloat(980.0!, 0!)
        Me.xrLblDetNovembro.Name = "xrLblDetNovembro"
        Me.xrLblDetNovembro.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetNovembro.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetNovembro.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrLblDetDezembro
        '
        Me.xrLblDetDezembro.BorderColor = System.Drawing.Color.Silver
        Me.xrLblDetDezembro.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrLblDetDezembro.Dpi = 100.0!
        Me.xrLblDetDezembro.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrLblDetDezembro.LocationFloat = New DevExpress.Utils.PointFloat(1044.5!, 0!)
        Me.xrLblDetDezembro.Name = "xrLblDetDezembro"
        Me.xrLblDetDezembro.Padding = New DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100.0!)
        Me.xrLblDetDezembro.SizeF = New System.Drawing.SizeF(64.5!, 16.0!)
        Me.xrLblDetDezembro.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'TopMargin
        '
        Me.TopMargin.Dpi = 100.0!
        Me.TopMargin.HeightF = 18.0!
        Me.TopMargin.Name = "TopMargin"
        '
        'BottomMargin
        '
        Me.BottomMargin.Dpi = 100.0!
        Me.BottomMargin.HeightF = 18.0!
        Me.BottomMargin.Name = "BottomMargin"
        '
        'ReportHeader
        '
        Me.ReportHeader.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrLblTitulo, Me.xrLblSubTitulo, Me.xrLineCabecalho, Me.xrTableCabecalho, Me.imgLogo})
        Me.ReportHeader.Dpi = 100.0!
        Me.ReportHeader.HeightF = 168.0!
        Me.ReportHeader.Name = "ReportHeader"
        '
        'xrLblTitulo
        '
        Me.xrLblTitulo.Dpi = 100.0!
        Me.xrLblTitulo.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.xrLblTitulo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 31.0!)
        Me.xrLblTitulo.Name = "xrLblTitulo"
        Me.xrLblTitulo.SizeF = New System.Drawing.SizeF(1109.0!, 20.0!)
        Me.xrLblTitulo.Text = "Cascatinha Country Clube"
        Me.xrLblTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLblSubTitulo
        '
        Me.xrLblSubTitulo.Dpi = 100.0!
        Me.xrLblSubTitulo.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.xrLblSubTitulo.LocationFloat = New DevExpress.Utils.PointFloat(0!, 55.0!)
        Me.xrLblSubTitulo.Name = "xrLblSubTitulo"
        Me.xrLblSubTitulo.SizeF = New System.Drawing.SizeF(1109.0!, 16.0!)
        Me.xrLblSubTitulo.Text = "Recebimento de Turmas - Resumo Anual"
        Me.xrLblSubTitulo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'xrLineCabecalho
        '
        Me.xrLineCabecalho.Dpi = 100.0!
        Me.xrLineCabecalho.LocationFloat = New DevExpress.Utils.PointFloat(0!, 87.0!)
        Me.xrLineCabecalho.Name = "xrLineCabecalho"
        Me.xrLineCabecalho.SizeF = New System.Drawing.SizeF(1109.0!, 2.0!)
        '
        'xrTableCabecalho
        '
        Me.xrTableCabecalho.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.xrTableCabecalho.BorderColor = System.Drawing.Color.Silver
        Me.xrTableCabecalho.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrTableCabecalho.Dpi = 100.0!
        Me.xrTableCabecalho.Font = New System.Drawing.Font("Arial", 7.0!)
        Me.xrTableCabecalho.LocationFloat = New DevExpress.Utils.PointFloat(0!, 92.0!)
        Me.xrTableCabecalho.Name = "xrTableCabecalho"
        Me.xrTableCabecalho.Rows.AddRange(New DevExpress.XtraReports.UI.XRTableRow() {Me.rowAtividade, Me.rowTipo, Me.rowProfessorTitulo, Me.rowProfessor})
        Me.xrTableCabecalho.SizeF = New System.Drawing.SizeF(1109.0!, 76.0!)
        Me.xrTableCabecalho.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'rowAtividade
        '
        Me.rowAtividade.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.celCodigoLbl, Me.celCodigo, Me.celDescLbl, Me.celDesc, Me.celIniLbl, Me.celIni, Me.celFimLbl, Me.celFim, Me.celHoraIniLbl, Me.celHoraIni, Me.celHoraFimLbl, Me.celHoraFim})
        Me.rowAtividade.Dpi = 100.0!
        Me.rowAtividade.Name = "rowAtividade"
        Me.rowAtividade.Weight = 0.30263157894736842R
        '
        'celCodigoLbl
        '
        Me.celCodigoLbl.Dpi = 100.0!
        Me.celCodigoLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celCodigoLbl.Name = "celCodigoLbl"
        Me.celCodigoLbl.Text = "Código"
        Me.celCodigoLbl.Weight = 0.42R
        '
        'celCodigo
        '
        Me.celCodigo.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmCodigoAtividade, "Text", "")})
        Me.celCodigo.Dpi = 100.0!
        Me.celCodigo.Name = "celCodigo"
        Me.celCodigo.Weight = 0.42R
        '
        'prmCodigoAtividade
        '
        Me.prmCodigoAtividade.Description = "Codigo Atividade"
        Me.prmCodigoAtividade.Name = "prmCodigoAtividade"
        Me.prmCodigoAtividade.Visible = False
        '
        'celDescLbl
        '
        Me.celDescLbl.Dpi = 100.0!
        Me.celDescLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celDescLbl.Name = "celDescLbl"
        Me.celDescLbl.Text = "Descrição"
        Me.celDescLbl.Weight = 0.72R
        '
        'celDesc
        '
        Me.celDesc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmDescricaoAtividade, "Text", "")})
        Me.celDesc.Dpi = 100.0!
        Me.celDesc.Name = "celDesc"
        Me.celDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.celDesc.Weight = 2.3R
        '
        'prmDescricaoAtividade
        '
        Me.prmDescricaoAtividade.Description = "Descricao Atividade"
        Me.prmDescricaoAtividade.Name = "prmDescricaoAtividade"
        Me.prmDescricaoAtividade.Visible = False
        '
        'celIniLbl
        '
        Me.celIniLbl.Dpi = 100.0!
        Me.celIniLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celIniLbl.Name = "celIniLbl"
        Me.celIniLbl.Text = "Data Início"
        Me.celIniLbl.Weight = 0.75R
        '
        'celIni
        '
        Me.celIni.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmDataInicio, "Text", "{0:dd/MM/yyyy}")})
        Me.celIni.Dpi = 100.0!
        Me.celIni.Name = "celIni"
        Me.celIni.Weight = 0.72R
        '
        'prmDataInicio
        '
        Me.prmDataInicio.Description = "Data Inicio"
        Me.prmDataInicio.Name = "prmDataInicio"
        Me.prmDataInicio.Type = GetType(Date)
        Me.prmDataInicio.Visible = False
        '
        'celFimLbl
        '
        Me.celFimLbl.Dpi = 100.0!
        Me.celFimLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celFimLbl.Name = "celFimLbl"
        Me.celFimLbl.Text = "Data Fim"
        Me.celFimLbl.Weight = 0.65R
        '
        'celFim
        '
        Me.celFim.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmDataFim, "Text", "{0:dd/MM/yyyy}")})
        Me.celFim.Dpi = 100.0!
        Me.celFim.Name = "celFim"
        Me.celFim.Weight = 0.72R
        '
        'prmDataFim
        '
        Me.prmDataFim.Description = "Data Fim"
        Me.prmDataFim.Name = "prmDataFim"
        Me.prmDataFim.Visible = False
        '
        'celHoraIniLbl
        '
        Me.celHoraIniLbl.Dpi = 100.0!
        Me.celHoraIniLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celHoraIniLbl.Name = "celHoraIniLbl"
        Me.celHoraIniLbl.Text = "Horário Início"
        Me.celHoraIniLbl.Weight = 0.85R
        '
        'celHoraIni
        '
        Me.celHoraIni.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmHorarioInicio, "Text", "")})
        Me.celHoraIni.Dpi = 100.0!
        Me.celHoraIni.Name = "celHoraIni"
        Me.celHoraIni.Weight = 0.55R
        '
        'prmHorarioInicio
        '
        Me.prmHorarioInicio.Description = "Horario Inicio"
        Me.prmHorarioInicio.Name = "prmHorarioInicio"
        Me.prmHorarioInicio.Visible = False
        '
        'celHoraFimLbl
        '
        Me.celHoraFimLbl.Dpi = 100.0!
        Me.celHoraFimLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celHoraFimLbl.Name = "celHoraFimLbl"
        Me.celHoraFimLbl.Text = "Horário fim"
        Me.celHoraFimLbl.Weight = 0.75R
        '
        'celHoraFim
        '
        Me.celHoraFim.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmHorarioFim, "Text", "")})
        Me.celHoraFim.Dpi = 100.0!
        Me.celHoraFim.Name = "celHoraFim"
        Me.celHoraFim.Weight = 0.55R
        '
        'prmHorarioFim
        '
        Me.prmHorarioFim.Description = "Horario Fim"
        Me.prmHorarioFim.Name = "prmHorarioFim"
        Me.prmHorarioFim.Visible = False
        '
        'rowTipo
        '
        Me.rowTipo.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.celDiaLbl, Me.celDia, Me.celTipoLbl, Me.celTipoAtivLbl, Me.celTipoCod, Me.celTipo, Me.celProfessorLbl, Me.celProfessor, Me.celClubeLbl, Me.celClube})
        Me.rowTipo.Dpi = 100.0!
        Me.rowTipo.Name = "rowTipo"
        Me.rowTipo.Weight = 0.30263157894736842R
        '
        'celDiaLbl
        '
        Me.celDiaLbl.Dpi = 100.0!
        Me.celDiaLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celDiaLbl.Name = "celDiaLbl"
        Me.celDiaLbl.Text = "Dia da Semana"
        Me.celDiaLbl.Weight = 1.2R
        '
        'celDia
        '
        Me.celDia.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmDiaSemana, "Text", "")})
        Me.celDia.Dpi = 100.0!
        Me.celDia.Name = "celDia"
        Me.celDia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.celDia.Weight = 1.83R
        '
        'prmDiaSemana
        '
        Me.prmDiaSemana.Description = "Dia Semana"
        Me.prmDiaSemana.Name = "prmDiaSemana"
        Me.prmDiaSemana.Visible = False
        '
        'celTipoLbl
        '
        Me.celTipoLbl.Dpi = 100.0!
        Me.celTipoLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celTipoLbl.Name = "celTipoLbl"
        Me.celTipoLbl.Text = "Tipo"
        Me.celTipoLbl.Weight = 0.42R
        '
        'celTipoAtivLbl
        '
        Me.celTipoAtivLbl.Dpi = 100.0!
        Me.celTipoAtivLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celTipoAtivLbl.Name = "celTipoAtivLbl"
        Me.celTipoAtivLbl.Text = "Tipo de Atividade"
        Me.celTipoAtivLbl.Weight = 1.35R
        '
        'celTipoCod
        '
        Me.celTipoCod.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmCodigoTipo, "Text", "")})
        Me.celTipoCod.Dpi = 100.0!
        Me.celTipoCod.Name = "celTipoCod"
        Me.celTipoCod.Weight = 0.38R
        '
        'prmCodigoTipo
        '
        Me.prmCodigoTipo.Description = "Codigo Tipo"
        Me.prmCodigoTipo.Name = "prmCodigoTipo"
        Me.prmCodigoTipo.Visible = False
        '
        'celTipo
        '
        Me.celTipo.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTipoAtividade, "Text", "")})
        Me.celTipo.Dpi = 100.0!
        Me.celTipo.Name = "celTipo"
        Me.celTipo.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.celTipo.Weight = 2.4R
        '
        'prmTipoAtividade
        '
        Me.prmTipoAtividade.Description = "Tipo Atividade"
        Me.prmTipoAtividade.Name = "prmTipoAtividade"
        Me.prmTipoAtividade.Visible = False
        '
        'celProfessorLbl
        '
        Me.celProfessorLbl.Dpi = 100.0!
        Me.celProfessorLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celProfessorLbl.Name = "celProfessorLbl"
        Me.celProfessorLbl.Text = "Vl. Sócio"
        Me.celProfessorLbl.Weight = 0.9R
        '
        'celProfessor
        '
        Me.celProfessor.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmValorSocio, "Text", "{0:n2}")})
        Me.celProfessor.Dpi = 100.0!
        Me.celProfessor.Name = "celProfessor"
        Me.celProfessor.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.celProfessor.Weight = 0.65R
        '
        'prmValorSocio
        '
        Me.prmValorSocio.Description = "Valor Sócio"
        Me.prmValorSocio.Name = "prmValorSocio"
        Me.prmValorSocio.Type = GetType(Decimal)
        Me.prmValorSocio.ValueInfo = "0"
        Me.prmValorSocio.Visible = False
        '
        'celClubeLbl
        '
        Me.celClubeLbl.Dpi = 100.0!
        Me.celClubeLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.celClubeLbl.Name = "celClubeLbl"
        Me.celClubeLbl.Text = "Vl. Não sócio"
        Me.celClubeLbl.Weight = 0.65R
        '
        'celClube
        '
        Me.celClube.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmValorNaoSocio, "Text", "{0:n2}")})
        Me.celClube.Dpi = 100.0!
        Me.celClube.Name = "celClube"
        Me.celClube.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        Me.celClube.Weight = 0.62R
        '
        'prmValorNaoSocio
        '
        Me.prmValorNaoSocio.Description = "Valor Clube"
        Me.prmValorNaoSocio.Name = "prmValorNaoSocio"
        Me.prmValorNaoSocio.Type = GetType(Decimal)
        Me.prmValorNaoSocio.ValueInfo = "0"
        Me.prmValorNaoSocio.Visible = False
        '
        'rowProfessorTitulo
        '
        Me.rowProfessorTitulo.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.prCodLbl, Me.prDescLbl, Me.prTelLbl, Me.prTel2Lbl, Me.prPermLbl, Me.prInscLbl})
        Me.rowProfessorTitulo.Dpi = 100.0!
        Me.rowProfessorTitulo.Name = "rowProfessorTitulo"
        Me.rowProfessorTitulo.Weight = 0.30263157894736842R
        '
        'prCodLbl
        '
        Me.prCodLbl.Dpi = 100.0!
        Me.prCodLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.prCodLbl.Name = "prCodLbl"
        Me.prCodLbl.Text = "Código"
        Me.prCodLbl.Weight = 0.6R
        '
        'prDescLbl
        '
        Me.prDescLbl.Dpi = 100.0!
        Me.prDescLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.prDescLbl.Name = "prDescLbl"
        Me.prDescLbl.Text = "Descrição"
        Me.prDescLbl.Weight = 5.05R
        '
        'prTelLbl
        '
        Me.prTelLbl.Dpi = 100.0!
        Me.prTelLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.prTelLbl.Name = "prTelLbl"
        Me.prTelLbl.Text = "Telefone"
        Me.prTelLbl.Weight = 1.15R
        '
        'prTel2Lbl
        '
        Me.prTel2Lbl.Dpi = 100.0!
        Me.prTel2Lbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.prTel2Lbl.Name = "prTel2Lbl"
        Me.prTel2Lbl.Weight = 1.15R
        '
        'prPermLbl
        '
        Me.prPermLbl.Dpi = 100.0!
        Me.prPermLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.prPermLbl.Name = "prPermLbl"
        Me.prPermLbl.Text = "Permitidos"
        Me.prPermLbl.Weight = 0.9R
        '
        'prInscLbl
        '
        Me.prInscLbl.Dpi = 100.0!
        Me.prInscLbl.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.prInscLbl.Name = "prInscLbl"
        Me.prInscLbl.Text = "Inscritos"
        Me.prInscLbl.Weight = 0.9R
        '
        'rowProfessor
        '
        Me.rowProfessor.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.prCod, Me.prDesc, Me.prTel, Me.prTel2, Me.prPerm, Me.prInsc})
        Me.rowProfessor.Dpi = 100.0!
        Me.rowProfessor.Name = "rowProfessor"
        Me.rowProfessor.Weight = 0.30263157894736842R
        '
        'prCod
        '
        Me.prCod.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmCodigoProfessor, "Text", "")})
        Me.prCod.Dpi = 100.0!
        Me.prCod.Name = "prCod"
        Me.prCod.Weight = 0.6R
        '
        'prmCodigoProfessor
        '
        Me.prmCodigoProfessor.Description = "Codigo Professor"
        Me.prmCodigoProfessor.Name = "prmCodigoProfessor"
        Me.prmCodigoProfessor.Visible = False
        '
        'prDesc
        '
        Me.prDesc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmNomeProfessor, "Text", "")})
        Me.prDesc.Dpi = 100.0!
        Me.prDesc.Name = "prDesc"
        Me.prDesc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft
        Me.prDesc.Weight = 5.05R
        '
        'prmNomeProfessor
        '
        Me.prmNomeProfessor.Description = "Nome Professor"
        Me.prmNomeProfessor.Name = "prmNomeProfessor"
        Me.prmNomeProfessor.Visible = False
        '
        'prTel
        '
        Me.prTel.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTelefoneProfessor, "Text", "")})
        Me.prTel.Dpi = 100.0!
        Me.prTel.Name = "prTel"
        Me.prTel.Weight = 1.15R
        '
        'prmTelefoneProfessor
        '
        Me.prmTelefoneProfessor.Description = "Telefone Professor"
        Me.prmTelefoneProfessor.Name = "prmTelefoneProfessor"
        Me.prmTelefoneProfessor.Visible = False
        '
        'prTel2
        '
        Me.prTel2.Dpi = 100.0!
        Me.prTel2.Name = "prTel2"
        Me.prTel2.Weight = 1.15R
        '
        'prPerm
        '
        Me.prPerm.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmPermitidos, "Text", "")})
        Me.prPerm.Dpi = 100.0!
        Me.prPerm.Name = "prPerm"
        Me.prPerm.Weight = 0.9R
        '
        'prmPermitidos
        '
        Me.prmPermitidos.Description = "Permitidos"
        Me.prmPermitidos.Name = "prmPermitidos"
        Me.prmPermitidos.Visible = False
        '
        'prInsc
        '
        Me.prInsc.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmInscritos, "Text", "")})
        Me.prInsc.Dpi = 100.0!
        Me.prInsc.Name = "prInsc"
        Me.prInsc.Weight = 0.9R
        '
        'prmInscritos
        '
        Me.prmInscritos.Description = "Inscritos"
        Me.prmInscritos.Name = "prmInscritos"
        Me.prmInscritos.Visible = False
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
        'GroupHeaderColunas
        '
        Me.GroupHeaderColunas.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrTableHeaderColunas})
        Me.GroupHeaderColunas.Dpi = 100.0!
        Me.GroupHeaderColunas.HeightF = 18.0!
        Me.GroupHeaderColunas.Name = "GroupHeaderColunas"
        '
        'xrTableHeaderColunas
        '
        Me.xrTableHeaderColunas.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(246, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.xrTableHeaderColunas.BorderColor = System.Drawing.Color.Silver
        Me.xrTableHeaderColunas.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrTableHeaderColunas.Dpi = 100.0!
        Me.xrTableHeaderColunas.Font = New System.Drawing.Font("Arial", 7.0!, System.Drawing.FontStyle.Bold)
        Me.xrTableHeaderColunas.LocationFloat = New DevExpress.Utils.PointFloat(0!, 0!)
        Me.xrTableHeaderColunas.Name = "xrTableHeaderColunas"
        Me.xrTableHeaderColunas.Rows.AddRange(New DevExpress.XtraReports.UI.XRTableRow() {Me.rowColunas})
        Me.xrTableHeaderColunas.SizeF = New System.Drawing.SizeF(1109.0!, 18.0!)
        Me.xrTableHeaderColunas.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter
        '
        'rowColunas
        '
        Me.rowColunas.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.hQuinhao, Me.hNome, Me.hAno, Me.hJan, Me.hFev, Me.hMar, Me.hAbr, Me.hMai, Me.hJun, Me.hJul, Me.hAgo, Me.hSet, Me.hOut, Me.hNov, Me.hDez})
        Me.rowColunas.Dpi = 100.0!
        Me.rowColunas.Name = "rowColunas"
        Me.rowColunas.Weight = 1.2777777777777777R
        '
        'hQuinhao
        '
        Me.hQuinhao.Dpi = 100.0!
        Me.hQuinhao.Name = "hQuinhao"
        Me.hQuinhao.Text = "Quinhão"
        Me.hQuinhao.Weight = 0.5R
        '
        'hNome
        '
        Me.hNome.Dpi = 100.0!
        Me.hNome.Name = "hNome"
        Me.hNome.Text = "Nome sócio"
        Me.hNome.Weight = 2.5R
        '
        'hAno
        '
        Me.hAno.Dpi = 100.0!
        Me.hAno.Name = "hAno"
        Me.hAno.Text = "Ano"
        Me.hAno.Weight = 0.35R
        '
        'hJan
        '
        Me.hJan.Dpi = 100.0!
        Me.hJan.Name = "hJan"
        Me.hJan.Text = "Janeiro"
        Me.hJan.Weight = 0.645R
        '
        'hFev
        '
        Me.hFev.Dpi = 100.0!
        Me.hFev.Name = "hFev"
        Me.hFev.Text = "Fevereiro"
        Me.hFev.Weight = 0.645R
        '
        'hMar
        '
        Me.hMar.Dpi = 100.0!
        Me.hMar.Name = "hMar"
        Me.hMar.Text = "Março"
        Me.hMar.Weight = 0.645R
        '
        'hAbr
        '
        Me.hAbr.Dpi = 100.0!
        Me.hAbr.Name = "hAbr"
        Me.hAbr.Text = "Abril"
        Me.hAbr.Weight = 0.645R
        '
        'hMai
        '
        Me.hMai.Dpi = 100.0!
        Me.hMai.Name = "hMai"
        Me.hMai.Text = "Maio"
        Me.hMai.Weight = 0.645R
        '
        'hJun
        '
        Me.hJun.Dpi = 100.0!
        Me.hJun.Name = "hJun"
        Me.hJun.Text = "Junho"
        Me.hJun.Weight = 0.645R
        '
        'hJul
        '
        Me.hJul.Dpi = 100.0!
        Me.hJul.Name = "hJul"
        Me.hJul.Text = "Julho"
        Me.hJul.Weight = 0.645R
        '
        'hAgo
        '
        Me.hAgo.Dpi = 100.0!
        Me.hAgo.Name = "hAgo"
        Me.hAgo.Text = "Agosto"
        Me.hAgo.Weight = 0.645R
        '
        'hSet
        '
        Me.hSet.Dpi = 100.0!
        Me.hSet.Name = "hSet"
        Me.hSet.Text = "Setembro"
        Me.hSet.Weight = 0.645R
        '
        'hOut
        '
        Me.hOut.Dpi = 100.0!
        Me.hOut.Name = "hOut"
        Me.hOut.Text = "Outubro"
        Me.hOut.Weight = 0.645R
        '
        'hNov
        '
        Me.hNov.Dpi = 100.0!
        Me.hNov.Name = "hNov"
        Me.hNov.Text = "Novembro"
        Me.hNov.Weight = 0.645R
        '
        'hDez
        '
        Me.hDez.Dpi = 100.0!
        Me.hDez.Name = "hDez"
        Me.hDez.Text = "Dezembro"
        Me.hDez.Weight = 0.645R
        '
        'ReportFooter
        '
        Me.ReportFooter.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.ReportFooter.Controls.AddRange(New DevExpress.XtraReports.UI.XRControl() {Me.xrTableTotais})
        Me.ReportFooter.Dpi = 100.0!
        Me.ReportFooter.HeightF = 70.0!
        Me.ReportFooter.Name = "ReportFooter"
        '
        'xrTableTotais
        '
        Me.xrTableTotais.BorderColor = System.Drawing.Color.Silver
        Me.xrTableTotais.Borders = CType((((DevExpress.XtraPrinting.BorderSide.Left Or DevExpress.XtraPrinting.BorderSide.Top) _
            Or DevExpress.XtraPrinting.BorderSide.Right) _
            Or DevExpress.XtraPrinting.BorderSide.Bottom), DevExpress.XtraPrinting.BorderSide)
        Me.xrTableTotais.Dpi = 100.0!
        Me.xrTableTotais.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.xrTableTotais.LocationFloat = New DevExpress.Utils.PointFloat(300.0!, 8.0!)
        Me.xrTableTotais.Name = "xrTableTotais"
        Me.xrTableTotais.Padding = New DevExpress.XtraPrinting.PaddingInfo(0, 2, 0, 0, 100.0!)
        Me.xrTableTotais.Rows.AddRange(New DevExpress.XtraReports.UI.XRTableRow() {Me.trTot1, Me.trTot2, Me.trTot3})
        Me.xrTableTotais.SizeF = New System.Drawing.SizeF(809.0!, 54.0!)
        Me.xrTableTotais.StylePriority.UsePadding = False
        Me.xrTableTotais.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'trTot1
        '
        Me.trTot1.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.tJan, Me.tAbr, Me.tJul, Me.tOut})
        Me.trTot1.Dpi = 100.0!
        Me.trTot1.Name = "trTot1"
        Me.trTot1.Weight = 0.42592592592592593R
        '
        'tJan
        '
        Me.tJan.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalJaneiro, "Text", "Janeiro : {0:n2}")})
        Me.tJan.Dpi = 100.0!
        Me.tJan.Name = "tJan"
        Me.tJan.Weight = 0.24449877750611246R
        '
        'prmTotalJaneiro
        '
        Me.prmTotalJaneiro.Description = "Total Janeiro"
        Me.prmTotalJaneiro.Name = "prmTotalJaneiro"
        Me.prmTotalJaneiro.Type = GetType(Decimal)
        Me.prmTotalJaneiro.ValueInfo = "0"
        Me.prmTotalJaneiro.Visible = False
        '
        'tAbr
        '
        Me.tAbr.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalAbril, "Text", "Abril : {0:n2}")})
        Me.tAbr.Dpi = 100.0!
        Me.tAbr.Name = "tAbr"
        Me.tAbr.Weight = 0.24449877750611246R
        '
        'prmTotalAbril
        '
        Me.prmTotalAbril.Description = "Total Abril"
        Me.prmTotalAbril.Name = "prmTotalAbril"
        Me.prmTotalAbril.Type = GetType(Decimal)
        Me.prmTotalAbril.ValueInfo = "0"
        Me.prmTotalAbril.Visible = False
        '
        'tJul
        '
        Me.tJul.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalJulho, "Text", "Julho : {0:n2}")})
        Me.tJul.Dpi = 100.0!
        Me.tJul.Name = "tJul"
        Me.tJul.Weight = 0.24449877750611246R
        '
        'prmTotalJulho
        '
        Me.prmTotalJulho.Description = "Total Julho"
        Me.prmTotalJulho.Name = "prmTotalJulho"
        Me.prmTotalJulho.Type = GetType(Decimal)
        Me.prmTotalJulho.ValueInfo = "0"
        Me.prmTotalJulho.Visible = False
        '
        'tOut
        '
        Me.tOut.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalOutubro, "Text", "Outubro : {0:n2}")})
        Me.tOut.Dpi = 100.0!
        Me.tOut.Name = "tOut"
        Me.tOut.Weight = 0.24449877750611246R
        '
        'prmTotalOutubro
        '
        Me.prmTotalOutubro.Description = "Total Outubro"
        Me.prmTotalOutubro.Name = "prmTotalOutubro"
        Me.prmTotalOutubro.Type = GetType(Decimal)
        Me.prmTotalOutubro.ValueInfo = "0"
        Me.prmTotalOutubro.Visible = False
        '
        'trTot2
        '
        Me.trTot2.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.tFev, Me.tMai, Me.tAgo, Me.tNov})
        Me.trTot2.Dpi = 100.0!
        Me.trTot2.Name = "trTot2"
        Me.trTot2.Weight = 0.42592592592592593R
        '
        'tFev
        '
        Me.tFev.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalFevereiro, "Text", "Fevereiro : {0:n2}")})
        Me.tFev.Dpi = 100.0!
        Me.tFev.Name = "tFev"
        Me.tFev.Weight = 0.24449877750611246R
        '
        'prmTotalFevereiro
        '
        Me.prmTotalFevereiro.Description = "Total Fevereiro"
        Me.prmTotalFevereiro.Name = "prmTotalFevereiro"
        Me.prmTotalFevereiro.Type = GetType(Decimal)
        Me.prmTotalFevereiro.ValueInfo = "0"
        Me.prmTotalFevereiro.Visible = False
        '
        'tMai
        '
        Me.tMai.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalMaio, "Text", "Maio : {0:n2}")})
        Me.tMai.Dpi = 100.0!
        Me.tMai.Name = "tMai"
        Me.tMai.Weight = 0.24449877750611246R
        '
        'prmTotalMaio
        '
        Me.prmTotalMaio.Description = "Total Maio"
        Me.prmTotalMaio.Name = "prmTotalMaio"
        Me.prmTotalMaio.Type = GetType(Decimal)
        Me.prmTotalMaio.ValueInfo = "0"
        Me.prmTotalMaio.Visible = False
        '
        'tAgo
        '
        Me.tAgo.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalAgosto, "Text", "Agosto : {0:n2}")})
        Me.tAgo.Dpi = 100.0!
        Me.tAgo.Name = "tAgo"
        Me.tAgo.Weight = 0.24449877750611246R
        '
        'prmTotalAgosto
        '
        Me.prmTotalAgosto.Description = "Total Agosto"
        Me.prmTotalAgosto.Name = "prmTotalAgosto"
        Me.prmTotalAgosto.Type = GetType(Decimal)
        Me.prmTotalAgosto.ValueInfo = "0"
        Me.prmTotalAgosto.Visible = False
        '
        'tNov
        '
        Me.tNov.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalNovembro, "Text", "Novembro : {0:n2}")})
        Me.tNov.Dpi = 100.0!
        Me.tNov.Name = "tNov"
        Me.tNov.Weight = 0.24449877750611246R
        '
        'prmTotalNovembro
        '
        Me.prmTotalNovembro.Description = "Total Novembro"
        Me.prmTotalNovembro.Name = "prmTotalNovembro"
        Me.prmTotalNovembro.Type = GetType(Decimal)
        Me.prmTotalNovembro.ValueInfo = "0"
        Me.prmTotalNovembro.Visible = False
        '
        'trTot3
        '
        Me.trTot3.Cells.AddRange(New DevExpress.XtraReports.UI.XRTableCell() {Me.tMar, Me.tJun, Me.tSet, Me.tDez})
        Me.trTot3.Dpi = 100.0!
        Me.trTot3.Name = "trTot3"
        Me.trTot3.Weight = 0.42592592592592593R
        '
        'tMar
        '
        Me.tMar.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalMarco, "Text", "Março : {0:n2}")})
        Me.tMar.Dpi = 100.0!
        Me.tMar.Name = "tMar"
        Me.tMar.Weight = 0.24449877750611246R
        '
        'prmTotalMarco
        '
        Me.prmTotalMarco.Description = "Total Marco"
        Me.prmTotalMarco.Name = "prmTotalMarco"
        Me.prmTotalMarco.Type = GetType(Decimal)
        Me.prmTotalMarco.ValueInfo = "0"
        Me.prmTotalMarco.Visible = False
        '
        'tJun
        '
        Me.tJun.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalJunho, "Text", "Junho : {0:n2}")})
        Me.tJun.Dpi = 100.0!
        Me.tJun.Name = "tJun"
        Me.tJun.Weight = 0.24449877750611246R
        '
        'prmTotalJunho
        '
        Me.prmTotalJunho.Description = "Total Junho"
        Me.prmTotalJunho.Name = "prmTotalJunho"
        Me.prmTotalJunho.Type = GetType(Decimal)
        Me.prmTotalJunho.ValueInfo = "0"
        Me.prmTotalJunho.Visible = False
        '
        'tSet
        '
        Me.tSet.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalSetembro, "Text", "Setembro : {0:n2}")})
        Me.tSet.Dpi = 100.0!
        Me.tSet.Name = "tSet"
        Me.tSet.Weight = 0.24449877750611246R
        '
        'prmTotalSetembro
        '
        Me.prmTotalSetembro.Description = "Total Setembro"
        Me.prmTotalSetembro.Name = "prmTotalSetembro"
        Me.prmTotalSetembro.Type = GetType(Decimal)
        Me.prmTotalSetembro.ValueInfo = "0"
        Me.prmTotalSetembro.Visible = False
        '
        'tDez
        '
        Me.tDez.DataBindings.AddRange(New DevExpress.XtraReports.UI.XRBinding() {New DevExpress.XtraReports.UI.XRBinding(Me.prmTotalDezembro, "Text", "Dezembro : {0:n2}")})
        Me.tDez.Dpi = 100.0!
        Me.tDez.Name = "tDez"
        Me.tDez.Weight = 0.24449877750611246R
        '
        'prmTotalDezembro
        '
        Me.prmTotalDezembro.Description = "Total Dezembro"
        Me.prmTotalDezembro.Name = "prmTotalDezembro"
        Me.prmTotalDezembro.Type = GetType(Decimal)
        Me.prmTotalDezembro.ValueInfo = "0"
        Me.prmTotalDezembro.Visible = False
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
        Me.xrLblVersao.Text = "Versao : 26.05.01"
        Me.xrLblVersao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight
        '
        'xrRelatorioRecebimentoTurmas
        '
        Me.Bands.AddRange(New DevExpress.XtraReports.UI.Band() {Me.TopMargin, Me.ReportHeader, Me.GroupHeaderColunas, Me.Detail, Me.ReportFooter, Me.PageFooter, Me.BottomMargin})
        Me.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.Landscape = True
        Me.Margins = New System.Drawing.Printing.Margins(30, 30, 18, 18)
        Me.PageHeight = 827
        Me.PageWidth = 1169
        Me.PaperKind = System.Drawing.Printing.PaperKind.A4
        Me.Parameters.AddRange(New DevExpress.XtraReports.Parameters.Parameter() {Me.prmCodigoAtividade, Me.prmDescricaoAtividade, Me.prmDataInicio, Me.prmDataFim, Me.prmHorarioInicio, Me.prmHorarioFim, Me.prmDiaSemana, Me.prmCodigoTipo, Me.prmTipoAtividade, Me.prmValorSocio, Me.prmValorNaoSocio, Me.prmCodigoProfessor, Me.prmNomeProfessor, Me.prmTelefoneProfessor, Me.prmPermitidos, Me.prmInscritos, Me.prmTotalJaneiro, Me.prmTotalFevereiro, Me.prmTotalMarco, Me.prmTotalAbril, Me.prmTotalMaio, Me.prmTotalJunho, Me.prmTotalJulho, Me.prmTotalAgosto, Me.prmTotalSetembro, Me.prmTotalOutubro, Me.prmTotalNovembro, Me.prmTotalDezembro})
        Me.Version = "16.1"
        CType(Me.xrTableCabecalho, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xrTableHeaderColunas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.xrTableTotais, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents xrTableCabecalho As DevExpress.XtraReports.UI.XRTable
    Friend WithEvents xrTableHeaderColunas As DevExpress.XtraReports.UI.XRTable
    Friend WithEvents xrTableTotais As DevExpress.XtraReports.UI.XRTable

    Friend WithEvents prmCodigoAtividade As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmDescricaoAtividade As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmDataInicio As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmDataFim As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmHorarioInicio As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmHorarioFim As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmDiaSemana As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmCodigoTipo As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTipoAtividade As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmValorSocio As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmValorNaoSocio As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmCodigoProfessor As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmNomeProfessor As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTelefoneProfessor As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmPermitidos As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmInscritos As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalJaneiro As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalFevereiro As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalMarco As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalAbril As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalMaio As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalJunho As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalJulho As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalAgosto As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalSetembro As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalOutubro As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalNovembro As DevExpress.XtraReports.Parameters.Parameter
    Friend WithEvents prmTotalDezembro As DevExpress.XtraReports.Parameters.Parameter

    Friend WithEvents xrLblDetQuinhao As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetNomeSocio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetAno As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetJaneiro As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetFevereiro As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetMarco As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetAbril As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetMaio As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetJunho As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetJulho As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetAgosto As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetSetembro As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetOutubro As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetNovembro As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents xrLblDetDezembro As DevExpress.XtraReports.UI.XRLabel
    Friend WithEvents rowAtividade As XRTableRow
    Friend WithEvents celCodigoLbl As XRTableCell
    Friend WithEvents celCodigo As XRTableCell
    Friend WithEvents celDescLbl As XRTableCell
    Friend WithEvents celDesc As XRTableCell
    Friend WithEvents celIniLbl As XRTableCell
    Friend WithEvents celIni As XRTableCell
    Friend WithEvents celFimLbl As XRTableCell
    Friend WithEvents celFim As XRTableCell
    Friend WithEvents celHoraIniLbl As XRTableCell
    Friend WithEvents celHoraIni As XRTableCell
    Friend WithEvents celHoraFimLbl As XRTableCell
    Friend WithEvents celHoraFim As XRTableCell
    Friend WithEvents rowTipo As XRTableRow
    Friend WithEvents celDiaLbl As XRTableCell
    Friend WithEvents celDia As XRTableCell
    Friend WithEvents celTipoLbl As XRTableCell
    Friend WithEvents celTipoAtivLbl As XRTableCell
    Friend WithEvents celTipoCod As XRTableCell
    Friend WithEvents celTipo As XRTableCell
    Friend WithEvents celProfessorLbl As XRTableCell
    Friend WithEvents celProfessor As XRTableCell
    Friend WithEvents celClubeLbl As XRTableCell
    Friend WithEvents celClube As XRTableCell
    Friend WithEvents rowProfessorTitulo As XRTableRow
    Friend WithEvents prCodLbl As XRTableCell
    Friend WithEvents prDescLbl As XRTableCell
    Friend WithEvents prTelLbl As XRTableCell
    Friend WithEvents prTel2Lbl As XRTableCell
    Friend WithEvents prPermLbl As XRTableCell
    Friend WithEvents prInscLbl As XRTableCell
    Friend WithEvents rowProfessor As XRTableRow
    Friend WithEvents prCod As XRTableCell
    Friend WithEvents prDesc As XRTableCell
    Friend WithEvents prTel As XRTableCell
    Friend WithEvents prTel2 As XRTableCell
    Friend WithEvents prPerm As XRTableCell
    Friend WithEvents prInsc As XRTableCell
    Friend WithEvents rowColunas As XRTableRow
    Friend WithEvents hQuinhao As XRTableCell
    Friend WithEvents hNome As XRTableCell
    Friend WithEvents hAno As XRTableCell
    Friend WithEvents hJan As XRTableCell
    Friend WithEvents hFev As XRTableCell
    Friend WithEvents hMar As XRTableCell
    Friend WithEvents hAbr As XRTableCell
    Friend WithEvents hMai As XRTableCell
    Friend WithEvents hJun As XRTableCell
    Friend WithEvents hJul As XRTableCell
    Friend WithEvents hAgo As XRTableCell
    Friend WithEvents hSet As XRTableCell
    Friend WithEvents hOut As XRTableCell
    Friend WithEvents hNov As XRTableCell
    Friend WithEvents hDez As XRTableCell
    Friend WithEvents trTot1 As XRTableRow
    Friend WithEvents tJan As XRTableCell
    Friend WithEvents tAbr As XRTableCell
    Friend WithEvents tJul As XRTableCell
    Friend WithEvents tOut As XRTableCell
    Friend WithEvents trTot2 As XRTableRow
    Friend WithEvents tFev As XRTableCell
    Friend WithEvents tMai As XRTableCell
    Friend WithEvents tAgo As XRTableCell
    Friend WithEvents tNov As XRTableCell
    Friend WithEvents trTot3 As XRTableRow
    Friend WithEvents tMar As XRTableCell
    Friend WithEvents tJun As XRTableCell
    Friend WithEvents tSet As XRTableCell
    Friend WithEvents tDez As XRTableCell
    Public WithEvents imgLogo As XRPictureBox
End Class
