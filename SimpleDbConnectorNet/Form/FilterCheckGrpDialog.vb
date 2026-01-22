Imports System
Imports System.Windows.Forms

Public Class FilterCheckGrpDialog


    Private _CheckBoxGroup As Control
    Private strFilter As String = ""
    Dim NewCheckBox As CheckBox

    Public Property BoundControlIn() As Control
        Get
            Return _CheckBoxGroup
        End Get
        Set(ByVal value As Control)
            _CheckBoxGroup = value
        End Set
    End Property

    Public ReadOnly Property SearchResult() As String
        Get
            Return Me.strFilter
        End Get
    End Property

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()

    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub DbFilterOnCheckGrpDialog_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            Dim intFormHeigth As Integer
            Dim NoOfCheckBoxes As Integer = _CheckBoxGroup.Controls.Count
            Dim ctrl1 As Control

            Dim i As Integer = 0

            For Each ctrl1 In _CheckBoxGroup.Controls
                If ctrl1.GetType.ToString = "System.Windows.Forms.CheckBox" Then
                    i = i + 1
                End If
            Next

            intFormHeigth = (i - 1) * 20 + 200

            For Each ctrl1 In _CheckBoxGroup.Controls
                If ctrl1.GetType.ToString = "System.Windows.Forms.CheckBox" Then
                    NewCheckBox = New CheckBox
                    NewCheckBox.Parent = Panel1
                    NewCheckBox.Width = 200
                    NewCheckBox.Text = ctrl1.Text
                    NewCheckBox.Tag = ctrl1.Tag
                    NewCheckBox.Top = (i - 1) * 20
                    NewCheckBox.Visible = True
                    NewCheckBox.ThreeState = True
                    NewCheckBox.CheckState = CheckState.Indeterminate
                    AddHandler NewCheckBox.Click, AddressOf NewCheckBox_Click
                    i = i - 1
                End If
            Next

            If intFormHeigth > 400 Then
                intFormHeigth = 400
            End If
            If intFormHeigth < 100 Then
                intFormHeigth = 100
            End If
            Me.Height = intFormHeigth


        Catch ex As Exception
            MessageBox.Show(ex.Message & " DbFilterOnCheckGrpDialog.DbFilterOnCheckGrpDialog_load")

        End Try
    End Sub

    Private Sub NewCheckBox_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Try
            strFilter = ""
            Dim ctrlCheckBox As CheckBox
            For Each ctrlCheckBox In Me.Panel1.Controls
                If ctrlCheckBox.CheckState = CheckState.Checked Then
                    If strFilter = "" Then
                        strFilter = ctrlCheckBox.Tag & " = TRUE"
                    Else
                        strFilter = strFilter & " OR " & ctrlCheckBox.Tag & " = TRUE"
                    End If
                ElseIf ctrlCheckBox.CheckState = CheckState.Unchecked Then
                    If strFilter = "" Then
                        strFilter = ctrlCheckBox.Tag & " = FALSE"
                    Else
                        strFilter = strFilter & " OR " & ctrlCheckBox.Tag & " = FALSE"
                    End If
                End If
            Next

            If strFilter <> "" Then
                strFilter = "(" & strFilter & ")"
            Else
                strFilter = ""
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message & " DbFilterOnCheckGrpDialog.NewCheckBox_Click")

        End Try
    End Sub


End Class
