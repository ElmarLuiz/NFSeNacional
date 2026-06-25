Imports CEOSoftware.Util
Imports WSComunication
Imports DevExpress.XtraGrid.Controls
Imports CEOSoftware.ERP.CSCT_e.DLL
Imports System.Data

Public Class xrModais

    Private woCte As clsCTe
    Private woCaractAdicional As New clsCadCaracteristicaAdicional

    Private Sub MFLoadDataModalAereo()
        If IsNumeric(woCte.CTeIdentificacao.CampoPorNome("CodCaractAdicionalServico")) Then
            woCaractAdicional.Abrir(CInt(woCte.CTeIdentificacao.CampoPorNome("CodCaractAdicionalServico")))
            txtCaractAdicionalServico.Text = woCaractAdicional.CTeCaracteristicasAdicionais.CampoPorNome("DescricaoCaracteristicaAdicional")
        End If

        If IsNumeric(woCte.CTeIdentificacao.CampoPorNome("CodCaractAdicionalTransporte")) Then
            woCaractAdicional.Abrir(CInt(woCte.CTeIdentificacao.CampoPorNome("CodCaractAdicionalTransporte")))
            txtCaractAdicionalTransporte.Text = woCaractAdicional.CTeCaracteristicasAdicionais.CampoPorNome("DescricaoCaracteristicaAdicional")
        End If

        'woCte.Fields.LookupField("CodCaractAdicionalServico", CTeIdentificacao).KeyValue = woCte.CTeIdentificacao.CampoPorNome("CodCaractAdicionalServico")
        'woCte.Fields.LookupField("CodCaractAdicionalTransporte", CTeIdentificacao).KeyValue = woCte.CTeIdentificacao.CampoPorNome("CodCaractAdicionalTransporte")

        'txtCaractAdicionalServico.Text = woCte.Fields.LookupField("CodCaractAdicionalServico", CTeIdentificacao).FieldValue
        'txtCaractAdicionalTransporte.Text = woCte.Fields.LookupField("CodCaractAdicionalTransporte", CTeIdentificacao).FieldValue

        txtNumeroOperacional.Text = woCte.CTeModalAereo.CampoPorNome("NumeroOper")
        txtTrecho.Text = woCte.CTeModalAereo.CampoPorNome("Trecho")
        txtPortoDestino.Text = woCte.CTeModalAereo.CampoPorNome("CL")
        txtCodigo.Text = woCte.CTeModalAereo.CampoPorNome("CodigoTarifa")
        txtValorTarifa.Text = woCte.CTeModalAereo.CampoPorNome("ValorTarifa")
        txtContaCorrente.Text = ""
        txtMinuta.Text = woCte.CTeModalAereo.CampoPorNome("NumeroMinuta")
        If woCte.CTeIdentificacao.CampoPorNome("RetiraDestino") Then
            chkNao.Checked = False
            chkSim.Checked = True
        Else
            chkNao.Checked = True
            chkSim.Checked = False
        End If
        txtDadosRetira.Text = woCte.CTeIdentificacao.CampoPorNome("DescRetirada")
        txtLoja.Text = woCte.CTeModalAereo.CampoPorNome("AgenteEmissor")
    End Sub
    Private Sub MFLoadDataModalAquaviario()
        'woCte.Fields.LookupField("CodPortoEmbarque", CTeModalAquaviario).KeyValue = woCte.CTeModalAquaviario.CampoPorNome("CodPortoEmbarque")
        'woCte.Fields.LookupField("CodPortoDestino", CTeModalAquaviario).KeyValue = woCte.CTeModalAquaviario.CampoPorNome("CodPortoDestino")

        'txtPortoEmbarque.Text = woCte.Fields.LookupField("CodPortoEmbarque", CTeModalAquaviario).FieldValue
        'txtPortoDestino.Text = woCte.Fields.LookupField("CodPortoDestino", CTeModalAquaviario).FieldValue
        txtIDNavio.Text = woCte.CTeModalAquaviario.CampoPorNome("IdNavio")
        txtBaseCalcAFRMM.Text = Format(MFVal(woCte.CTeModalAquaviario.CampoPorNome("BaseCalculoAFRMM")), "#,##0.00")
        txtValorAFRMM.Text = Format(MFVal(woCte.CTeModalAquaviario.CampoPorNome("AFRMM")), "#,##0.00")

        Select Case woCte.CTeModalAquaviario.CampoPorNome("TipoNavegacao")
            Case TipoNavegacaoCabotagem : txtTipoNavegacao.Text = "CABOTAGEM"
            Case TipoNavegacaoInterior : txtTipoNavegacao.Text = "INTERIOR"
        End Select

        Select Case woCte.CTeModalAquaviario.CampoPorNome("Direcao")
            Case "N" : txtDirecao.Text = "NORTE"
            Case "S" : txtDirecao.Text = "SUL"
            Case "L" : txtDirecao.Text = "LESTE"
            Case "O" : txtDirecao.Text = "OESTE"
        End Select

        txtContainers.Text = ""

    End Sub

    Private Sub MFLoadDataModalARodoviarioLotacao()
        Dim woRNTRC As New cslCadRNTRC
        woRNTRC.Abrir(CInt(woCte.CTeModalRodoviario.CampoPorNome("CodRNTRC")))
        txtRNTRC.Text = woRNTRC.CTeRNTRC.CampoPorNome("Registro")

        txtDataEntrega.Text = Format(CDate(woCte.CTeModalRodoviario.CampoPorNome("DataPrevEntrega")), "dd/MM/yyyy")
        txtMotorista.Text = ""
        txtCPFMotorista.Text = ""
        txCnpjFornecedorValePedagio.Text = ""
        txNumComprovanteValePedagio.Text = ""
        txCnpjResponsavelValePedagio.Text = ""

        Dim woMotorista As New clsCadMotorista
        For Each woRow As DataRow In woCte.CTeMotoristaModalRodoviario.Rows
            woMotorista.Abrir(CInt(woRow("CodMotorista").ToString))
            txtMotorista.Text &= IIf(txtMotorista.Text.Trim = "", "", vbCrLf) & woMotorista.CTeMotorista.CampoPorNome("NomeMotorista")
            txtCPFMotorista.Text &= IIf(txtCPFMotorista.Text.Trim = "", "", vbCrLf) & woMotorista.CTeMotorista.CampoPorNome("CPFMotorista")
        Next

        For i As Integer = 1 To 4
            Dim ObjTipo As DevExpress.XtraReports.UI.XRLabel = Nothing
            Dim ObjPlaca As DevExpress.XtraReports.UI.XRLabel = Nothing
            Dim ObjUf As DevExpress.XtraReports.UI.XRLabel = Nothing
            Dim ObjRNTRC As DevExpress.XtraReports.UI.XRLabel = Nothing

            ObjTipo = FindControl("txtTipo" & i.ToString, True)
            ObjPlaca = FindControl("txtPlaca" & i.ToString, True)
            ObjUf = FindControl("txtUf" & i.ToString, True)
            ObjRNTRC = FindControl("txtRNTRC" & i.ToString, True)

            ObjTipo.Text = ""
            ObjPlaca.Text = ""
            ObjUf.Text = ""
            ObjRNTRC.Text = ""
        Next

        'txtNumeroResgVale.Text = woCte.CTeModalRodoviario.CampoPorNome("NumeroCertificadoVale")
        If woCte.CTeInfoDispositivoValePedagio.Rows.Count > 0 Then
            txCnpjFornecedorValePedagio.Text = woERP.dbADO.ValorCampoString("Select CGC_CPF from Clientes Where CodCliente = '" & woCte.CTeInfoDispositivoValePedagio.Rows(0)("CodFornecedor") & "'")
            txNumComprovanteValePedagio.Text = woCte.CTeInfoDispositivoValePedagio.Rows(0)("NumeroComprovante")
        End If

        Select Case woCte.CTeModalRodoviario.CampoPorNome("ResponsavelPgtoVale")
            Case "1" : txCnpjResponsavelValePedagio.Text = woCte.CTeIdentificacao.CampoPorNome("CnpjEmitente")          ' "EMITENTE DO CT-E"
            Case "2" : txCnpjResponsavelValePedagio.Text = woCte.CTeIdentificacao.CampoPorNome("CnpjCpfRemetente")      ' "REMETENTE"
            Case "3" : txCnpjResponsavelValePedagio.Text = woCte.CTeIdentificacao.CampoPorNome("CnpjCpfExpedidor")      ' "EXPEDIDOR"
            Case "4" : txCnpjResponsavelValePedagio.Text = woCte.CTeIdentificacao.CampoPorNome("CnpjCpfRecebedor")      ' "RECEBEDOR"
            Case "5" : txCnpjResponsavelValePedagio.Text = woCte.CTeIdentificacao.CampoPorNome("CnpjCpfDestinatario")   ' "DESTINATÁRIO"
            Case "6" : txCnpjResponsavelValePedagio.Text = woCte.CTeIdentificacao.CampoPorNome("CnpjTomador")           ' "TOMADOR DE SERVIÇO"
        End Select

        txtLacres.Text = ""
        For i As Integer = 1 To 8
            If i < woCte.CTeLacre.Rows.Count Then
                txtLacres.Text &= IIf(txtLacres.Text.Trim.Length > 0, "/", "") & woCte.CTeLacre.Rows(i)("NumeroLacre")
            Else
                Exit For
            End If
        Next
    End Sub
    Private Sub MFLoadDataModalRodoviarioFracionada()
        Dim woRNTRC As New cslCadRNTRC
        woRNTRC.Abrir(CInt(woCte.CTeModalRodoviario.CampoPorNome("CodRNTRC")))
        txtRNTRCFrac.Text = woRNTRC.CTeRNTRC.CampoPorNome("Registro")

        txtDataEntregaFrac.Text = Format(CDate(woCte.CTeModalRodoviario.CampoPorNome("DataPrevEntrega")), "dd/MM/yyyy")
    End Sub
    Public Sub LoadDataModal(ByVal pCTe As clsCTe)
        woCte = pCTe
        If woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalAereo Then
            MFLoadDataModalAereo()
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalAquaviario Then
            MFLoadDataModalAquaviario()
        ElseIf woCte.CTeIdentificacao.CampoPorNome("Modal") = ModalRodoviario Then
            If woCte.CTeModalRodoviario.CampoPorNome("IndicadorLotacao") = True Then
                MFLoadDataModalARodoviarioLotacao()
            Else
                MFLoadDataModalRodoviarioFracionada()
            End If
        End If
    End Sub

End Class