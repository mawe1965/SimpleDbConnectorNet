Imports System
Imports System.Windows.Forms

Public Class FilterComboBoxDialog


    Private _BoundControl As Control
    Private strFilter As String = ""

    Public Property BoundControlIn() As Control
        Get
            Return _BoundControl
        End Get
        Set(ByVal value As Control)
            _BoundControl = value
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

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            Dim ComboSource As New ComboBox
            ComboSource = Me._BoundControl
            If ComboSource.Items.Count > 0 Then
                For Each Item In ComboSource.Items
                    Me.ComboBox1.Items.Add(Item)
                Next
                Me.ComboBox1.SelectedIndex = 0
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ " & Me.Name & ".Form_load")
        End Try
    End Sub




    Private Sub ComboBox1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ComboBox1.SelectedIndexChanged
        Try
            Dim ComboSource As New ComboBox
            ComboSource = Me._BoundControl
            If ComboSource.Items.Count > 0 Then
                strFilter = ""
                strFilter = _BoundControl.Tag & " = '" & Me.ComboBox1.Text & "'"
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ " & Me.Name & ".ComboBox1_SelectedIndexChanged")
        End Try
    End Sub
End Class
