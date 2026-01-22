Imports System
Imports System.Data
Imports System.Data.Odbc
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports System.Windows.Forms

Public Class FilterStringDialog
    'Private dataAdapter0 As New OdbcDataAdapter()
    'Private dataAdapter1 As New OleDbDataAdapter()
    'Private dataAdapter2 As New SqlDataAdapter()

    Public datatable1 As New DataTable()
    Private bindingsource1 As New BindingSource

    Private _ColumnName As String
    'Private _InitialFilter As String
    Private _DialogTypeToShow As Integer
    'Private _TableName As String
    'Private _strConn1 As String
    Private _SearchResult As String
    'Private _ConnectionType As DbConnector.ConnectionConstants
    Private result As String = ""

    Public Enum DialogType As Integer
        SearchOnly = 0
        WildcardOnly = 1
        SearchAndWildcard = 2
    End Enum

    'Public Property ConnectionType() As DbConnector.ConnectionConstants
    '    Get
    '        Return Me._ConnectionType
    '    End Get
    '    Set(ByVal value As DbConnector.ConnectionConstants)
    '        Me._ConnectionType = value
    '    End Set
    'End Property

    'Public Property ConnectionString() As String
    '    Get
    '        Return Me._strConn1
    '    End Get
    '    Set(ByVal value As String)
    '        Me._strConn1 = value
    '    End Set
    'End Property

    'Public Property InitialFilterString() As String
    '    Get
    '        Return Me._InitialFilter
    '    End Get
    '    Set(ByVal value As String)
    '        _InitialFilter = value
    '    End Set
    'End Property

    Public Property DialogTypeToShow() As DialogType
        Get
            Return Me._DialogTypeToShow
        End Get
        Set(ByVal value As DialogType)
            _DialogTypeToShow = value
        End Set
    End Property

    Public ReadOnly Property SearchResult() As String
        Get
            Return Me._SearchResult
        End Get
    End Property

    'Public Property TableName() As String
    '    Get
    '        Return _TableName
    '    End Get
    '    Set(ByVal value As String)
    '        _TableName = value
    '    End Set
    'End Property

    Public Property ColumnName() As String
        Get
            Return _ColumnName
        End Get
        Set(ByVal value As String)
            _ColumnName = value
        End Set
    End Property

    'Public Property SqlString As String = ""

    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        If CheckBox1.Checked = True Then
            Me._SearchResult = MakeFilterString() '_ColumnName & " = '" & TextBox2.Text & "'"
        Else
            If Me.result = "" Then
                Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
                Me._SearchResult = ""
            Else
                Me._SearchResult = Me.result
            End If

        End If

        Me.Close()
    End Sub

    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me._SearchResult = ""

        Me.Close()
    End Sub

    Private Sub DbSearchDialog_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        Me.RadioButton1.Checked = True
        Me.TextBox1.Focus()
    End Sub

    Private Sub DbSearchDialog_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case 38
                e.SuppressKeyPress = True
                Me.bindingsource1.MovePrevious()
            Case 40
                e.SuppressKeyPress = True
                Me.bindingsource1.MoveNext()
            Case Else
        End Select

    End Sub

    Private Sub DbSearchDialog_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            Me.KeyPreview = True

            '' '' ''Dim strSql1 As String = ""

            '' '' ''If _InitialFilter = "" Then
            '' '' ''    strSql1 = "SELECT DISTINCT " & _ColumnName & " FROM " & _TableName & ";"
            '' '' ''ElseIf _InitialFilter.Contains("#") Then
            '' '' ''    strSql1 = "SELECT DISTINCT " & _ColumnName & " FROM " & _TableName & " WHERE " & Me._InitialFilter & ";"
            '' '' ''    strSql1 = Replace(strSql1, "#", "'")
            '' '' ''Else
            '' '' ''    strSql1 = "SELECT DISTINCT " & _ColumnName & " FROM " & _TableName & " WHERE " & Me._InitialFilter & ";"
            '' '' ''End If

            '' '' ''Select Case Me._ConnectionType
            '' '' ''    Case DbConnector.ConnectionConstants.Odbc
            '' '' ''        ' Create a new data adapter based on the specified query.
            '' '' ''        Me.dataAdapter0 = New OdbcDataAdapter(strSql1, _strConn1)
            '' '' ''    Case DbConnector.ConnectionConstants.OleDb
            '' '' ''        ' Create a new data adapter based on the specified query.
            '' '' ''        Me.dataAdapter1 = New OleDbDataAdapter(strSql1, _strConn1)
            '' '' ''    Case DbConnector.ConnectionConstants.Sql
            '' '' ''        ' Create a new data adapter based on the specified query.
            '' '' ''        Me.dataAdapter2 = New SqlDataAdapter(strSql1, _strConn1)
            '' '' ''End Select

            ' '' '' '' Populate a new datatable and bind it to the BindingSource.
            '' '' ''Me.datatable1.Locale = System.Globalization.CultureInfo.InvariantCulture
            '' '' ''Me.datatable1.Clear()

            '' '' ''Select Case Me._ConnectionType
            '' '' ''    Case DbConnector.ConnectionConstants.Odbc
            '' '' ''        Me.dataAdapter0.Fill(Me.datatable1)
            '' '' ''    Case DbConnector.ConnectionConstants.OleDb
            '' '' ''        Me.dataAdapter1.Fill(Me.datatable1)
            '' '' ''    Case DbConnector.ConnectionConstants.Sql
            '' '' ''        Me.dataAdapter2.Fill(Me.datatable1)
            '' '' ''End Select

            '## put distinct values from datatable as new datatable in bindingsource.datasource
            Me.bindingsource1.DataSource = datatable1.DefaultView.ToTable(True, _ColumnName)

            Me.DataGridView1.AutoGenerateColumns = True
            Me.DataGridView1.DataSource = Me.bindingsource1



            Me.TextBox2.DataBindings.Add("Text", Me.bindingsource1, _ColumnName, False, DataSourceUpdateMode.OnPropertyChanged)

            Me.bindingsource1.Sort = _ColumnName


            Select Case Me.DialogTypeToShow
                Case DialogType.SearchAndWildcard
                    Me.CheckBox1.Checked = False
                    Me.CheckBox1.Enabled = True

                Case DialogType.SearchOnly
                    Me.CheckBox1.Checked = True
                    Me.CheckBox1.Enabled = False

                Case DialogType.WildcardOnly
                    Me.CheckBox1.Checked = False
                    Me.CheckBox1.Enabled = False


            End Select

        Catch ex As Exception
            MessageBox.Show(ex.Message & " DbSearchDialog.DbSearchDialog_load")

        End Try
    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox1.TextChanged

        Call ReadData()

    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged

        Call ReadData()

        Me.TextBox1.Focus()
    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged

        Call ReadData()

        Me.TextBox1.Focus()
    End Sub

    Private Sub RadioButton3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton3.CheckedChanged

        Call ReadData()

        Me.TextBox1.Focus()
    End Sub

    Private Sub CheckBox1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles CheckBox1.CheckedChanged
        Call ReadData()
        If Me.CheckBox1.Checked = True Then
            Me.DataGridView1.Show()
        Else
            Me.DataGridView1.Hide()
        End If
        Me.TextBox1.Focus()
    End Sub

    Private Sub ReadData()
        Try

            Dim SearchString As String
            SearchString = ""

            If RadioButton1.Checked Then
                SearchString = "%" & TextBox1.Text & "%"
            End If
            If RadioButton2.Checked Then
                SearchString = TextBox1.Text & "%"
            End If
            If RadioButton3.Checked Then
                SearchString = "%" & TextBox1.Text
            End If

            If Len(TextBox1.Text) > 0 Then
                If Me.CheckBox1.Checked = True Then
                    Me.bindingsource1.Filter = _ColumnName & " like '" & SearchString & "'"
                Else
                    Me.result = _ColumnName & " like '" & SearchString & "'"
                End If
            Else
                If Me.CheckBox1.Checked = True Then
                    Me.bindingsource1.Filter = ""
                Else
                    Me.result = ""
                End If
            End If
            Me.bindingsource1.Sort = _ColumnName

        Catch ex As Exception
            MessageBox.Show(ex.Message & " DbSearchDialog.ReadData")
        End Try

    End Sub

    Private Function MakeFilterString()


        Dim strFilt As String = ""
        If Me.DataGridView1.SelectedCells.Count > 0 Then
            For Each cell As DataGridViewCell In Me.DataGridView1.SelectedCells

                If IsDBNull(cell.Value) = False Then
                    If strFilt = "" Then
                        strFilt = _ColumnName & " = '" & cell.Value.ToString & "'"
                    Else
                        strFilt = strFilt & " OR " & _ColumnName & " = '" & cell.Value.ToString & "'"
                    End If
                End If
            Next
        End If

        If strFilt <> "" Then
            strFilt = "(" & strFilt & ")"
        End If

        Return strFilt
    End Function



End Class
