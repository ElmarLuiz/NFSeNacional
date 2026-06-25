Imports CEOSoftware.Util
Imports System.Windows.Forms
Imports System.Data
Imports System.Drawing

Public Class fPosicionarControle
    Inherits DevExpress.XtraEditors.XtraForm

    Private woLabels As List(Of Control)
    Private wdtControles As DataTable

    Public WriteOnly Property Controles As System.Windows.Forms.Control.ControlCollection
        Set(value As System.Windows.Forms.Control.ControlCollection)
            MFLimparControles()

            For Each Control As Windows.Forms.Control In value
                MFAdicionaControle(Control)
            Next
        End Set
    End Property
    Public ReadOnly Property ObterControles As System.Windows.Forms.Control.ControlCollection
        Get
            Return Me.Controls
        End Get
    End Property

    Public Shadows Function Show(ByRef poForm As Windows.Forms.Form) As Boolean
        Dim bounds = New Microsoft.VisualBasic.Devices.Computer().Screen.Bounds
        Me.Size = New Size(bounds.Width, bounds.Height - 30)

        Me.Icon = woERP.Icone
        MFConfigurarSkin(Me, woERP.NomeSkin)

        Dim wiDialogResult As System.Windows.Forms.DialogResult = Me.ShowDialog(poForm)

        Select Case wiDialogResult
            Case System.Windows.Forms.DialogResult.OK, System.Windows.Forms.DialogResult.Yes
                MFOrdenaTabOrder()
                Return True
            Case Else : Return False
        End Select
    End Function
    Private Sub MFAdicionaControle(ByVal poControle As Control)
        Dim woControle As Control = ControlFactory.ClonaControle(poControle)

        Me.Controls.Add(woControle)
        If (Not TypeOf woControle Is DevExpress.XtraEditors.LabelControl AndAlso Not TypeOf woControle Is Windows.Forms.Label) Then
            wdtControles.Rows.Add(woControle.Name, woControle.Top, woControle.Left)
            Dim rc As New PosicionarControle(woControle, True)
            AddHandler woControle.LocationChanged, AddressOf MFPosicaoAlterada
        Else
            woLabels.Add(woControle)
        End If

        If TypeOf woControle Is CSComboBox.CSComboBox Then
            DirectCast(woControle, CSComboBox.CSComboBox).ReadOnlyCS = True
        End If

    End Sub
    Private Sub MFLimparControles()
        woLabels = New List(Of Control)
        MFDataTableControles()
        For Each Control As Windows.Forms.Control In Me.Controls
            If Control.Name <> btCancelar.Name AndAlso Control.Name <> btConfirmar.Name Then
                Me.Controls.Remove(Control)
            End If
        Next
    End Sub
    Private Sub btConfirmar_Click_1(sender As Object, e As EventArgs) Handles btConfirmar.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
    End Sub
    Private Sub btCancelar_Click_1(sender As Object, e As EventArgs) Handles btCancelar.Click
        Me.Close()
    End Sub
    Private Function MFCancelar() As Boolean
        If MFPerguntaSimNao("Deseja realmente cancelar a operação ?") = vbYes Then
            Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub MFPosicaoAlterada(sender As Object, e As EventArgs)
        Dim woLabel As DevExpress.XtraEditors.LabelControl = MFObterLabelControle(sender.Name)
        If woLabel IsNot Nothing Then
            woLabel.Location = New System.Drawing.Point(sender.LOCATION.X, (sender.LOCATION.Y - 15))
        End If
        If wdtControles.Rows.Find(sender.Name) IsNot Nothing Then
            wdtControles.Rows.Find(sender.Name)("Y") = DirectCast(sender, Control).Top
            wdtControles.Rows.Find(sender.Name)("X") = DirectCast(sender, Control).Left
        End If
    End Sub
    Private Function MFObterLabelControle(psNomeControle As String) As DevExpress.XtraEditors.LabelControl

        For Each woLabel As DevExpress.XtraEditors.LabelControl In woLabels
            If woLabel IsNot Nothing AndAlso woLabel.Tag.ToUpper = psNomeControle.ToUpper Then
                Return woLabel
            End If
        Next

        Return Nothing
    End Function
    Private Sub fPosicionarControle_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Me.DialogResult <> Windows.Forms.DialogResult.OK Then
            If Not MFCancelar() Then
                e.Cancel = True
            End If
        End If
    End Sub

#Region "TabOrder"
    Private Function MFOrdenaTabOrder() As Boolean
        Dim wiTabIndex As Short = 0
        wdtControles.DefaultView.Sort = "Y asc, X asc"
        Try
            For Each drControle As DataRowView In wdtControles.DefaultView
                If Me.Controls.Find(drControle("Controle"), True) IsNot Nothing AndAlso Me.Controls.Find(drControle("Controle"), True).Length > 0 Then
                    Me.Controls.Find(drControle("Controle"), True)(0).TabIndex = wiTabIndex
                    wiTabIndex += 1
                End If
            Next
        Finally
        End Try

        Return True
    End Function
    Private Function MFDataTableControles() As Boolean
        Dim drChave(0) As DataColumn

        wdtControles = New DataTable

        wdtControles.Columns.Add("Controle", System.Type.GetType("System.String"))
        wdtControles.Columns.Add("Y", System.Type.GetType("System.Int32"))
        wdtControles.Columns.Add("X", System.Type.GetType("System.Int32"))

        drChave(0) = wdtControles.Columns(0)
        wdtControles.PrimaryKey = drChave

        Return True
    End Function
#End Region

#Region "Posicionar_Redimensionar"
    Public Class PosicionarControle

        Private WithEvents woControl As Control
        Private wbMouseDown As Boolean = False
        Private tpEdge As tpPosicaoMouse = tpPosicaoMouse.None
        Private wshWidth As Short = 8
        Private wbDesenhar As Boolean = False
        Private wbRedimensionar As Boolean = False

        Public Event DepoisPosicionar()

        Private Enum tpPosicaoMouse
            None
            Direita
            Controle
        End Enum

        Public Sub New(ByVal Control As Control, pbRedimensionar As Boolean)
            If TypeOf Control Is CSComboBox.CSComboBox Then
                woControl = CType(Control, CSComboBox.CSComboBox).ComboBox
                AddHandler CType(Control, CSComboBox.CSComboBox).Combo.MouseMove, AddressOf woControl_MouseMove
                AddHandler CType(Control, CSComboBox.CSComboBox).Combo.MouseLeave, AddressOf woControl_MouseLeave
                AddHandler CType(Control, CSComboBox.CSComboBox).Combo.MouseDown, AddressOf woControl_MouseDown
                AddHandler CType(Control, CSComboBox.CSComboBox).Combo.MouseUp, AddressOf woControl_MouseLeave
            Else
                woControl = Control
            End If
            wbRedimensionar = pbRedimensionar
        End Sub

        Private Sub woControl_MouseDown(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles woControl.MouseDown
            If e.Button = Windows.Forms.MouseButtons.Left Then
                wbMouseDown = True
            End If
        End Sub

        Private Sub mControl_MouseUp(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles woControl.MouseUp
            wbMouseDown = False
        End Sub

        Private Sub woControl_MouseMove(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles woControl.MouseMove
            Dim woControle As Control
            Dim woGrafico As Graphics
            Dim wiTop As Integer = 0

            If TypeOf sender Is ComboBox Then
                woControle = woControl
            Else
                If TypeOf sender Is CSComboBox.CSComboCheckBox Then
                    If DirectCast(sender, CSComboBox.CSComboCheckBox).IsPopupOpen Then
                        DirectCast(sender, CSComboBox.CSComboCheckBox).CancelPopup()
                    End If
                End If

                woControle = CType(sender, Control)
            End If
            woGrafico = woControle.CreateGraphics

            Select Case tpEdge
                'Case EdgeEnum.TopLeft
                Case tpPosicaoMouse.Direita
                    If wbRedimensionar Then
                        woGrafico.FillRectangle(Brushes.Red, woControle.Width - wshWidth, 0, woControle.Width, woControle.Height)
                        wbDesenhar = True
                    End If
                Case tpPosicaoMouse.None
                    If wbDesenhar Then
                        woControle.Refresh()
                        wbDesenhar = False
                    End If
            End Select

            If wbMouseDown And tpEdge <> tpPosicaoMouse.None Then
                woControle.SuspendLayout()

                Select Case tpEdge
                    Case tpPosicaoMouse.Controle
                        wiTop = MFTopControleProximo(woControle, (woControle.Top + e.Y))
                        woControle.SetBounds(woControle.Left + e.X, IIf(wiTop > 0, wiTop, woControle.Top + e.Y), woControle.Width, woControle.Height)
                    Case tpPosicaoMouse.Direita
                        woControle.SetBounds(woControle.Left, woControle.Top, woControle.Width - (woControle.Width - e.X), woControle.Height)
                End Select
                woControle.ResumeLayout()
            Else
                Select Case True
                    Case e.X > woControle.Width - (wshWidth + 1) 'right edge
                        woControle.Cursor = Cursors.VSplit
                        tpEdge = tpPosicaoMouse.Direita
                    Case Else 'no edge
                        woControle.Cursor = Cursors.SizeAll
                        tpEdge = tpPosicaoMouse.Controle
                End Select
            End If
        End Sub
        Private Function MFTopControleProximo(poControle As Control, pTop As Integer) As Integer
            Dim wiPercentual As Short = 0
            Dim wiTemp As Short = 0
            Dim wiRetorno As Integer = 0

            For Each woControl As Control In poControle.FindForm.Controls
                If woControl.Name <> poControle.Name AndAlso (Not TypeOf woControl Is DevExpress.XtraEditors.LabelControl AndAlso Not TypeOf woControl Is Windows.Forms.Label) Then
                    If (pTop > woControl.Top) AndAlso ((pTop - woControl.Top) < woControl.Height) Then
                        wiRetorno = (woControl.Top + woControl.Height) - poControle.Height
                    End If
                End If
            Next

            Return wiRetorno
        End Function
        Private Sub woControl_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles woControl.MouseLeave
            Dim c As Control = CType(sender, Control)
            tpEdge = tpPosicaoMouse.None
            c.Refresh()
            wbMouseDown = False
        End Sub
    End Class

#End Region
End Class
