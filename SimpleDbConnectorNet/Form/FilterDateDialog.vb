Imports System
Imports System.Windows.Forms

Public Class FilterDateDialog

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
        CreateFilterString()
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
            Me.MonthCalendar2.Visible = True
        Else
            Me.MonthCalendar2.Visible = False
        End If
    End Sub

    Private Sub MonthCalendar1_DateChanged(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DateRangeEventArgs) Handles MonthCalendar1.DateChanged
        CreateFilterString()
    End Sub

    Private Sub MonthCalendar2_DateChanged(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DateRangeEventArgs) Handles MonthCalendar2.DateChanged
        CreateFilterString()
    End Sub

    Private Sub CreateFilterString()
        Try
            Dim strDate1 As String = ""
            Dim strDate2 As String = ""

            strFilter = ""
            If RadioButton1.Checked = True Then
                strDate1 = Format(Me.MonthCalendar1.SelectionStart, "M/dd/yyyy")
                strFilter = _ColumnName & " <= #" & strDate1 & "#"
            End If

            If RadioButton2.Checked = True Then
                strDate1 = Format(Me.MonthCalendar1.SelectionStart, "M/dd/yyyy")
                strFilter = _ColumnName & " >= #" & strDate1 & "#"
            End If

            If RadioButton3.Checked = True Then
                strDate1 = Format(Me.MonthCalendar1.SelectionStart, "M/dd/yyyy")
                strDate2 = Format(Me.MonthCalendar2.SelectionStart, "M/dd/yyyy")
                strFilter = "(" & _ColumnName & " >= #" & strDate1 & "# AND " & _ColumnName & " <= #" & strDate2 & "#)"
            End If

            If RadioButton4.Checked = True Then
                strDate1 = Format(Me.MonthCalendar1.SelectionStart, "M/dd/yyyy")
                strFilter = _ColumnName & " = #" & strDate1 & "#"
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ " & Me.Name & ".CreateFilterString")
        End Try

    End Sub
End Class
