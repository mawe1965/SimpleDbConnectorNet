Imports System
Imports System.Windows.Forms

Public Class FilterNumericDialog

    Private _ColumnName As String
    Private strFilter As String = ""

    Public Property ColumnName() As String
        Get
            Return _ColumnName
        End Get
        Set(ByVal value As String)
            _ColumnName = value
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
            Me.RadioButton3.Checked = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ " & Me.Name & ".Form_load")
        End Try
    End Sub


    Private Sub RadioButton3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton3.CheckedChanged
        If RadioButton3.Checked = True Then
            Me.TextBox2.Visible = True
        Else
            Me.TextBox2.Visible = False
        End If
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged
        CreateFilterString()
    End Sub

    Private Sub TextBox2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox2.TextChanged
        CreateFilterString()
    End Sub

    Private Sub CreateFilterString()
        Try
            Dim strNumber1 As String = ""
            Dim strNumber2 As String = ""

            strFilter = ""
            If RadioButton1.Checked = True Then
                strNumber1 = TextBox1.Text
                strFilter = _ColumnName & " <= " & strNumber1
            End If

            If RadioButton2.Checked = True Then
                strNumber1 = TextBox1.Text
                strFilter = _ColumnName & " >= " & strNumber1
            End If

            If RadioButton3.Checked = True Then
                strNumber1 = TextBox1.Text
                strNumber2 = TextBox2.Text
                strFilter = "(" & _ColumnName & " >= " & strNumber1 & " AND " & _ColumnName & " <= " & strNumber2 & ")"
            End If

            If RadioButton4.Checked = True Then
                strNumber1 = TextBox1.Text
                strFilter = _ColumnName & " = " & strNumber1
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ " & Me.Name & ".CreateFilterString")
        End Try

    End Sub


    Private Sub TextBox_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TextBox1.KeyDown, TextBox2.KeyDown
        If e.Control = False Then

            Select Case e.KeyCode
                Case Keys.Back
                Case Keys.Cancel
                Case Keys.Tab
                Case Keys.Enter
                Case Keys.Delete
                Case Keys.D0 To Keys.D9
                Case Keys.NumPad0 To Keys.NumPad9
                Case Keys.Decimal
                Case Keys.Oemcomma
                Case Keys.OemPeriod
                Case Else
                    e.SuppressKeyPress = True
            End Select
        End If
    End Sub
End Class
