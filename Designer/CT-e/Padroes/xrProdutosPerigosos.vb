Public Class xrProdutosPerigosos
    Public Sub New(ByVal psChaveAcessoCte As String, ByVal piCodEmpresa As Integer)
        ' This call is required by the designer.
        InitializeComponent()

        Me.DataSource = woERP.dbADO.DataTable("SELECT PP.NumeroONU" & _
                                             "      , PP.NomeEmbarque" & _
                                             "      , CR.ClasseRisco" & _
                                             "      , EPP.NomeEmbalagem" & _
                                             "      , QP.QtdTotalProduto" & _
                                             "  FROM CTeProdutosPerigosos PP" & _
                                             "  JOIN CTeClasseRisco CR ON PP.CodClasseRisco = CR.CodClasseRisco" & _
                                             "  JOIN CTeEmbalagemProdPerigoso EPP ON PP.CodEmbalagem = EPP.CodEmbalagem" & _
                                             "  JOIN CTeQtdProduto QP ON PP.CodQtdProduto = QP.CodQtdProduto" & _
                                             " WHERE PP.ChaveAcessoCte = '" & psChaveAcessoCte & "'" & _
                                             "   AND PP.CodEmpresa = " & piCodEmpresa)

        txtValNroOnu.DataBindings.Add("Text", Me.DataSource, "NumeroONU")
        txtValNomeApropriado.DataBindings.Add("Text", Me.DataSource, "NomeEmbarque")
        txtValClasseRisco.DataBindings.Add("Text", Me.DataSource, "ClasseRisco")
        txtValGrupoEmbalagem.DataBindings.Add("Text", Me.DataSource, "NomeEmbalagem")
        txtValQtdTotProduto.DataBindings.Add("Text", Me.DataSource, "QtdTotalProduto")
    End Sub
End Class