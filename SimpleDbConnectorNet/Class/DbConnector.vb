'**********************************************************************************************************
Imports System
Imports System.Data
Imports System.Data.Odbc
Imports Microsoft.Data.SqlClient
Imports System.Data.SQLite
Imports System.Data.OleDb
'Imports System.Data.SqlServerCe
Imports System.Windows.Forms
Imports Weers.Maarten.DbTools



''' <summary>
''' Class DbConnector Reads the data defined in the SqlString Property from the Database.
''' The data is available trough the data table property and bound to the BindingSource property.
''' The UpdateToDatabase method updates changes to the data table (trough the BindingSource or direct) to the database
''' When using a JOIN Query in the SqlString Property, you can not use the UpdateToDatabase Method.
''' You can however use the SqlStringUpdateTable property to specify a single table query to update.
''' This table must match the main table in the JOIN query
''' A number of filter options are available to filter the data in the binding source.
''' </summary>
''' <remarks></remarks>
Public Class DbConnector
    Private dataAdapter0 As New OdbcDataAdapter()
    Private dataAdapter1 As New OleDbDataAdapter()
    Private dataAdapter2 As New SqlDataAdapter()
    'Private dataAdapter3 As New SqlCeDataAdapter()
    Private dataAdapter4 As New SQLiteDataAdapter()

    Private _collectionFilterLevels As New Collection
    Private _CurrentFilterLevel As Integer
    Private strCurrentFilter As String
    Private _Success As Boolean
    Private _SqlString As String
    Private _SqlStringUpdateTable As String
    Private _ConnectionString As String
    Private _ConnectionType As Integer
    Private blnGetDataDone As Boolean = False
    Private ParameterCollection As Collection = Nothing

    ''' <summary>Public bindings source bound to data table in this class</summary>
    ''' <remarks>This bindings source binds the objects in your project to the data table in this class</remarks>
    Public WithEvents BindingSource As New BindingSource()

    ''' <summary>Public Data table</summary>
    ''' <remarks>Data table contains data according ConnectionString() after GetData()</remarks>
    Public DataTable As New DataTable()

    ''' <summary>Sets or Gets the connection type to be used for the database connection</summary>
    ''' <remarks>A valid connection enum has to be set before the GetData()</remarks>
    ''' <returns>A DbConnector.ConnectionConstants representing the connection type Enum</returns>
    Public Property ConnectionType() As Enums.ConnectionConstants  'DbConnector.ConnectionConstants
        Get
            Return _ConnectionType
        End Get
        Set(ByVal value As Enums.ConnectionConstants)
            _ConnectionType = value
        End Set
    End Property

    ''' <summary>
    ''' Collection of all filter levels currently defined
    ''' </summary>
    ''' <returns></returns>
    Public ReadOnly Property CollectionOfFilterLevels As Collection
        Get
            Return Me._collectionFilterLevels
        End Get
    End Property


    '''<summary>Number of filters thats currently on the dataset</summary>
    ''' <remarks>Increases after OpenFilterDialog() and decreases after RemoveLastFilterLevel()</remarks>
    ''' <returns>A System.Integer representing the number of filters</returns>
    Public ReadOnly Property CurrentFilterLevel() As Integer
        Get
            Return _CurrentFilterLevel
        End Get
    End Property

    ''' <summary>Gets Success of any action in this class</summary>
    ''' <remarks>A message box will be displayed when a action is not successful</remarks>
    ''' <returns>A System.Boolean representing if action successful or not</returns>
    Public ReadOnly Property Success() As Boolean
        Get
            Return _Success
        End Get
    End Property

    ''' <summary>Sets or Gets a string containing OLEDB connection information</summary>
    ''' <remarks>A valid connection string has to be set before the GetData()</remarks>
    ''' <returns>A System.String representing the OLEDB connection string</returns>
    Public Property ConnectionString() As String
        Get
            Return _ConnectionString
        End Get
        Set(ByVal value As String)

            _Success = False
            Try
                Dim cn0 As New OdbcConnection
                Dim cn1 As New OleDbConnection
                Dim cn2 As New SqlConnection
                'Dim cn3 As New SqlCeConnection
                Dim cn4 As New SQLiteConnection

                Select Case Me._ConnectionType
                    Case Enums.ConnectionConstants.Odbc
                        cn0.ConnectionString = value
                        cn0.Open()
                        _ConnectionString = value
                        cn0.Close()

                    Case Enums.ConnectionConstants.OleDb
                        cn1.ConnectionString = value
                        cn1.Open()
                        _ConnectionString = value
                        cn1.Close()

                    Case Enums.ConnectionConstants.Sql
                        cn2.ConnectionString = value
                        cn2.Open()
                        _ConnectionString = value
                        cn2.Close()

                    Case Enums.ConnectionConstants.Sqlite
                        cn4.ConnectionString = value
                        cn4.Open()
                        _ConnectionString = value
                        cn4.Close()

                        'Case ConnectionConstants.SqlCe
                        '    cn3.ConnectionString = value
                        '    cn3.Open()
                        '    _ConnectionString = value
                        '    cn3.Close()

                End Select

                cn0.Dispose()
                cn1.Dispose()
                cn2.Dispose()
                'cn3.Dispose()
                cn4.Dispose()

                _Success = True
            Catch ex As Exception
                MessageBox.Show(ex.Message & " @ DbConnector.ConnectionString")
                _ConnectionString = "ERROR"
                _Success = False
            End Try

        End Set
    End Property

    ''' <summary>Sets or Gets a string containing a SQL select statement</summary>
    ''' <remarks>A valid SQL string has to be set before the GetData()</remarks>
    ''' <returns>A System.String representing a SQL select statement</returns>
    Public Property SqlString() As String
        Get
            Return _SqlString
        End Get
        Set(ByVal value As String)
            If value <> "" And Len(value) > 10 Then
                _SqlString = value
            Else
                MessageBox.Show("SQL string not valid" & " @ DbConnector.SqlString")
                _SqlString = "ERROR"
            End If

        End Set
    End Property

    ''' <summary>Sets or Gets a string containing a SQL select statement
    ''' This sq statement should be a select with all the fields from the main table in the "SqlString",
    ''' when this string contains a join query
    ''' </summary>
    ''' <remarks>A valid SQL string has to be set before the GetData()</remarks>
    ''' <returns>A System.String representing a SQL select statement</returns>
    Public Property SqlStringUpdateTable() As String
        Get
            Return _SqlStringUpdateTable
        End Get
        Set(ByVal value As String)

            _SqlStringUpdateTable = value

        End Set
    End Property



    ''' <summary>Creates data table, fills it with data from database and binds data table to binding source</summary>
    ''' <remarks>ConnectionString(), SqlString() have to be set with a valid string before using this Sub</remarks>
    Public Sub GetData(Optional ByVal ParamCollection As Collection = Nothing)
        _Success = False
        Try

            'copy parameters locally
            Me.ParameterCollection = ParamCollection
            'connection string
            'Dim con As String = Me._ConnectionString

            ' Create a new data adapter based on the specified query.
            Select Case Me._ConnectionType
                Case Enums.ConnectionConstants.Odbc
                    Dim com As New OdbcCommand(Me._SqlString, New OdbcConnection(Me._ConnectionString))
                    If Me.ParameterCollection IsNot Nothing Then
                        For Each Param As Odbc.OdbcParameter In ParamCollection
                            com.Parameters.Add(Param)
                        Next
                    End If
                    Me.dataAdapter0 = New OdbcDataAdapter(com)

                Case Enums.ConnectionConstants.OleDb
                    Dim com As New OleDbCommand(Me._SqlString, New OleDbConnection(Me._ConnectionString))
                    If Me.ParameterCollection IsNot Nothing Then
                        For Each Param As OleDb.OleDbParameter In ParamCollection
                            com.Parameters.Add(Param)
                        Next
                    End If
                    Me.dataAdapter1 = New OleDbDataAdapter(com)

                Case Enums.ConnectionConstants.Sql
                    Dim com As New SqlCommand(Me._SqlString, New SqlConnection(Me._ConnectionString))
                    If Me.ParameterCollection IsNot Nothing Then
                        For Each Param As SqlClient.SqlParameter In ParamCollection
                            com.Parameters.Add(Param)
                        Next
                    End If
                    Me.dataAdapter2 = New SqlDataAdapter(com)

                Case Enums.ConnectionConstants.Sqlite
                    Dim com As New SQLiteCommand(Me._SqlString, New SQLiteConnection(Me._ConnectionString))
                    If Me.ParameterCollection IsNot Nothing Then
                        For Each Param As SQLite.SQLiteParameter In ParamCollection
                            com.Parameters.Add(Param)
                        Next
                    End If
                    Me.dataAdapter4 = New SQLiteDataAdapter(com)

            End Select

            ' Populate a new dataset and data table and bind it to the BindingSource.
            Me.DataTable.Locale = System.Globalization.CultureInfo.InvariantCulture
            Me.DataTable.Clear()

            Select Case Me._ConnectionType
                Case Enums.ConnectionConstants.Odbc
                    Me.dataAdapter0.Fill(Me.DataTable)
                Case Enums.ConnectionConstants.OleDb
                    Me.dataAdapter1.Fill(Me.DataTable)
                Case Enums.ConnectionConstants.Sql
                    Me.dataAdapter2.Fill(Me.DataTable)
                Case Enums.ConnectionConstants.Sqlite
                    Me.dataAdapter4.Fill(Me.DataTable)
            End Select

            Me.BindingSource.DataSource = Me.DataTable


            _Success = True
            Me.blnGetDataDone = True

        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.GetData")
            _Success = False
        End Try


    End Sub

    ''' <summary>Creates a command builder and updates the database with changes made to the DataTable()</summary>
    ''' <remarks>GetData() must have been executed and select statement in stringing may not select from more then one database table</remarks>
    Public Sub UpdateToDatabase()

        _Success = False
        Try
            '**********************************************************************************************************
            ' Create a command builder to generate SQL update, insert, and
            ' delete commands based on selectCommand. These are used to
            ' update the database.
            '**********************************************************************************************************
            If Me.blnGetDataDone = False Then       'if get date is not done you can not update to database
                Exit Sub
            End If

            Me.BindingSource.EndEdit()

            Dim strSqlSelect As String = ""
            If Me._SqlStringUpdateTable = "" Then
                strSqlSelect = Me._SqlString
            Else
                strSqlSelect = Me._SqlStringUpdateTable
            End If

            Select Case Me._ConnectionType

                Case Enums.ConnectionConstants.Odbc
                    If Me.dataAdapter0.SelectCommand Is Nothing Then        'if get data is not done there is nothing to update
                        Exit Sub
                    End If
                    Me.dataAdapter0.SelectCommand.CommandText = strSqlSelect
                    Dim commandBuilder0 As New OdbcCommandBuilder(Me.dataAdapter0)
                    'update DB with values from dataset
                    Me.dataAdapter0.Update(Me.DataTable)

                Case Enums.ConnectionConstants.OleDb
                    If Me.dataAdapter1.SelectCommand Is Nothing Then
                        Exit Sub
                    End If
                    Me.dataAdapter1.SelectCommand.CommandText = strSqlSelect
                    Dim commandBuilder1 As New OleDbCommandBuilder(Me.dataAdapter1)
                    'update DB with values from dataset
                    Me.dataAdapter1.Update(Me.DataTable)

                Case Enums.ConnectionConstants.Sql
                    If Me.dataAdapter2.SelectCommand Is Nothing Then
                        Exit Sub
                    End If
                    Me.dataAdapter2.SelectCommand.CommandText = strSqlSelect
                    Dim commandBuilder2 As New SqlCommandBuilder(Me.dataAdapter2)
                    'update DB with values from dataset
                    Me.dataAdapter2.Update(Me.DataTable)

                Case Enums.ConnectionConstants.Sqlite
                    If Me.dataAdapter4.SelectCommand Is Nothing Then
                        Exit Sub
                    End If
                    Me.dataAdapter4.SelectCommand.CommandText = strSqlSelect
                    Dim commandBuilder4 As New SQLiteCommandBuilder(Me.dataAdapter4)
                    'update DB with values from dataset
                    Me.dataAdapter4.Update(Me.DataTable)
            End Select

            _Success = True

            'RaiseEvent DataPosOrDataChanged()
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.UpdateToDatabase")
            _Success = False

        End Try
    End Sub

    ''' <summary>Rereads data from database and changes made to DataTable() are lost</summary>
    ''' <param name="ResetDataTable">Reset the data table (remove all current columns)</param>
    ''' <remarks>GetData() must have been executed</remarks>
    Public Sub ReReadFromDatabase(Optional ResetDataTable As Boolean = False)

        _Success = False
        Try
            '**********************************************************************************************************
            'Cancel binding source edit mode
            'Clear dataset and load dataset from database again
            '**********************************************************************************************************
            If Me.blnGetDataDone = False Then       'if get date is not done you can not reread from database
                Exit Sub
            End If

            Me.BindingSource.CancelEdit()

            If ResetDataTable Then
                Me.DataTable.Reset()
            Else
                Me.DataTable.Clear()
            End If

            Select Case Me._ConnectionType
                Case Enums.ConnectionConstants.Odbc
                    If Me.dataAdapter0.SelectCommand Is Nothing Then        'if get data is not done there is nothing to update
                        Exit Sub
                    End If
                    Me.dataAdapter0.SelectCommand.CommandText = Me._SqlString
                    Me.dataAdapter0.Fill(Me.DataTable)
                Case Enums.ConnectionConstants.OleDb
                    If Me.dataAdapter1.SelectCommand Is Nothing Then
                        Exit Sub
                    End If
                    Me.dataAdapter1.SelectCommand.CommandText = Me._SqlString
                    Me.dataAdapter1.Fill(Me.DataTable)
                Case Enums.ConnectionConstants.Sql
                    If Me.dataAdapter2.SelectCommand Is Nothing Then
                        Exit Sub
                    End If
                    Me.dataAdapter2.SelectCommand.CommandText = Me._SqlString
                    Me.dataAdapter2.Fill(Me.DataTable)
                Case Enums.ConnectionConstants.Sqlite
                    If Me.dataAdapter4.SelectCommand Is Nothing Then
                        Exit Sub
                    End If
                    Me.dataAdapter4.SelectCommand.CommandText = Me._SqlString
                    Me.dataAdapter4.Fill(Me.DataTable)
            End Select

            _Success = True
            'RaiseEvent DataPosOrDataChanged()
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.ReReadFromDatabase")
            _Success = False
        End Try
    End Sub

    ''' <summary>Cancels changes made to DataTable()</summary>
    ''' <remarks>GetData() must have been executed</remarks>
    Public Sub CancelEdit()

        _Success = False
        Try
            '**********************************************************************************************************
            'Cancel binding source edit mode
            '**********************************************************************************************************
            Me.BindingSource.CancelEdit()

            _Success = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.CancelEdit")
            _Success = False
        End Try
    End Sub

    ''' <summary>Shows filter dialog, add filter string to filter string collection and apply complete filter string to BindingSource()</summary>
    ''' <remarks>Data type and dialog type are determinant by control type. CurrentFilterLevel() is increased with 1</remarks>
    ''' <param name="BoundControl">A System.Windows.Forms.Control where filter field is got from control.tag and filter type is determinant by control type</param>
    Public Sub OpenFilterDialog(ByVal BoundControl As Control)

        _Success = False
        Try
            Dim result As DialogResult

            Select Case BoundControl.GetType.ToString
                Case "System.Windows.Forms.TextBox"

                    Dim ColumnDataType As String = ""

                    If Len(BoundControl.Tag) >= 1 Then
                        ColumnDataType = Me.DataTable.Columns.Item(BoundControl.Tag).DataType.ToString
                    End If

                    If ColumnDataType = "System.String" Then
                        'Dim TableName As String = Me.GetTableNameFromSqlString(Me._SqlString)
                        Dim ColumnName As String = BoundControl.Tag
                        Dim SearchForm As New FilterStringDialog

                        'SearchForm.ConnectionType = Me.ConnectionType
                        'SearchForm.ConnectionString = _ConnectionString
                        SearchForm.datatable1 = Me.DataTable
                        SearchForm.ColumnName = ColumnName
                        'SearchForm.TableName = TableName
                        'SearchForm.SqlString = Me.SqlString
                        'SearchForm.InitialFilterString = Me.strCurrentFilter
                        SearchForm.DialogTypeToShow = FilterStringDialog.DialogType.SearchAndWildcard

                        result = SearchForm.ShowDialog()
                        If result = DialogResult.OK Then
                            SetFilter(SearchForm.SearchResult)
                        End If
                    End If

                    If ColumnDataType = "System.Int16" Or ColumnDataType = "System.Int32" Or ColumnDataType = "System.Int64" _
                    Or ColumnDataType = "System.Single" Or ColumnDataType = "System.Double" Or ColumnDataType = "System.Decimal" Then
                        Dim frmFilterNUM As New FilterNumericDialog
                        frmFilterNUM.ColumnName = BoundControl.Tag

                        result = frmFilterNUM.ShowDialog()
                        If result = DialogResult.OK Then
                            SetFilter(frmFilterNUM.SearchResult)
                        End If

                    End If

                    If ColumnDataType = "System.DateTime" Then
                        Dim frmFilterDT As New FilterDateDialog
                        frmFilterDT.ColumnName = BoundControl.Tag

                        result = frmFilterDT.ShowDialog()
                        If result = DialogResult.OK Then
                            SetFilter(frmFilterDT.SearchResult)
                        End If
                    End If

                Case "System.Windows.Forms.ComboBox"

                    'Dim frmFilterCB As New FilterComboBoxDialog
                    'frmFilterCB.BoundControlIn = BoundControl

                    'result = frmFilterCB.ShowDialog()
                    'If result = DialogResult.OK Then
                    '    SetFilter(frmFilterCB.SearchResult)
                    'End If
                    'Dim TableName As String = Me.GetTableNameFromSqlString(Me._SqlString)
                    Dim ColumnName As String = BoundControl.Tag
                    Dim SearchForm As New FilterStringDialog

                    'SearchForm.ConnectionType = Me.ConnectionType
                    'SearchForm.ConnectionString = _ConnectionString
                    SearchForm.datatable1 = Me.DataTable
                    SearchForm.ColumnName = ColumnName
                    'SearchForm.TableName = TableName
                    'SearchForm.SqlString = Me.SqlString
                    'SearchForm.InitialFilterString = Me.strCurrentFilter
                    SearchForm.DialogTypeToShow = FilterStringDialog.DialogType.SearchOnly

                    result = SearchForm.ShowDialog()
                    If result = DialogResult.OK Then
                        SetFilter(SearchForm.SearchResult)
                    End If
                Case "System.Windows.Forms.DateTimePicker"
                    Dim frmFilterDT As New FilterDateDialog
                    frmFilterDT.ColumnName = BoundControl.Tag

                    result = frmFilterDT.ShowDialog()
                    If result = DialogResult.OK Then
                        SetFilter(frmFilterDT.SearchResult)
                    End If
                Case "System.Windows.Forms.GroupBox"
                    Dim frmFilterCGD As New FilterCheckGrpDialog
                    frmFilterCGD.BoundControlIn = BoundControl

                    result = frmFilterCGD.ShowDialog()
                    If result = DialogResult.OK Then
                        SetFilter(frmFilterCGD.SearchResult)
                    End If
                Case Else
            End Select

            _Success = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.OpenFilterDialog")
            _Success = False
        End Try

    End Sub

    ''' <summary>Shows filter dialog, add filter string to filter string collection and apply complete filter string to BindingSource()</summary>
    ''' <remarks>Data type and dialog type are mandatory by field name. CurrentFilterLevel() is increased with 1</remarks>
    ''' <param name="ColumnName">field to filter</param>
    Public Sub OpenFilterDialogOnDataType(ByVal ColumnName As String)

        _Success = False
        Try
            Dim result As DialogResult
            Dim _ColumnName As String = ColumnName
            'Dim TableName As String = Me.GetTableNameFromSqlString(Me._SqlString)
            Dim ColumnDataType As String = Me.DataTable.Columns.Item(ColumnName).DataType.ToString

            Select Case ColumnDataType
                Case "System.String"
                    Dim SearchForm As New FilterStringDialog

                    'SearchForm.ConnectionType = Me.ConnectionType
                    'SearchForm.ConnectionString = _ConnectionString
                    SearchForm.datatable1 = Me.DataTable
                    SearchForm.ColumnName = _ColumnName
                    'SearchForm.TableName = TableName
                    'SearchForm.InitialFilterString = Me.strCurrentFilter
                    SearchForm.DialogTypeToShow = FilterStringDialog.DialogType.SearchAndWildcard

                    result = SearchForm.ShowDialog()
                    If result = DialogResult.OK Then
                        SetFilter(SearchForm.SearchResult)
                    End If
                Case "System.Int16", "System.Int32", "System.Int64", "System.Single", "System.Double", "System.Decimal"
                    Dim frmFilterNUM As New FilterNumericDialog
                    frmFilterNUM.ColumnName = _ColumnName

                    result = frmFilterNUM.ShowDialog()
                    If result = DialogResult.OK Then
                        SetFilter(frmFilterNUM.SearchResult)
                    End If
                Case "System.DateTime"
                    Dim frmFilterDT As New FilterDateDialog
                    frmFilterDT.ColumnName = ColumnName

                    result = frmFilterDT.ShowDialog()
                    If result = DialogResult.OK Then
                        SetFilter(frmFilterDT.SearchResult)
                    End If
                Case Else
            End Select

            _Success = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.OpenFilterDialog")
            _Success = False
        End Try

    End Sub

    ''' <summary>Removes last filter string from filter string-collection and apply complete filter string to BindingSource()</summary>
    ''' <remarks>CurrentFilterLevel() is decreased with 1</remarks>
    Public Sub RemoveLastFilterLevel()
        _Success = False
        Try
            Dim i As Integer = Me._collectionFilterLevels.Count
            If i <> 0 Then
                Me._collectionFilterLevels.Remove(i)
                Me._CurrentFilterLevel = Me._collectionFilterLevels.Count

                Dim str1 As String
                Me.strCurrentFilter = ""
                For Each str1 In _collectionFilterLevels
                    If Me.strCurrentFilter = "" Then
                        Me.strCurrentFilter = str1
                    Else
                        Me.strCurrentFilter = Me.strCurrentFilter & " AND " & str1
                    End If
                Next
                Me.BindingSource.Filter = Me.strCurrentFilter
                If Me.strCurrentFilter = "" Then
                    Me.BindingSource.RemoveFilter()
                End If
            End If

            _Success = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.RemoveLastFilterLevel")
            _Success = False
        End Try
    End Sub

    ''' <summary>Removes  filter string from filter string-collection and apply complete filter string to BindingSource()</summary>
    ''' <remarks>CurrentFilterLevel() is decreased with 1</remarks>
    Public Sub RemoveFilterLevel(Level As Integer)
        _Success = False
        Try
            If Me._collectionFilterLevels.Count > 0 Then
                If Level < 1 Or Level > Me._collectionFilterLevels.Count Then
                    MsgBox("Incorrect Value of Level" & " @ DbConnector.RemoveFilterLevel")
                    _Success = False
                    Exit Sub
                End If

                Me._collectionFilterLevels.Remove(Level)
                Me._CurrentFilterLevel = Me._collectionFilterLevels.Count

                Me.strCurrentFilter = ""
                For Each FilterLevel As String In _collectionFilterLevels
                    If Me.strCurrentFilter = "" Then
                        Me.strCurrentFilter = FilterLevel
                    Else
                        Me.strCurrentFilter = Me.strCurrentFilter & " AND " & FilterLevel
                    End If
                Next
                Me.BindingSource.Filter = Me.strCurrentFilter
                If Me.strCurrentFilter = "" Then
                    Me.BindingSource.RemoveFilter()
                End If
            End If

            _Success = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.RemoveFilterLevel")
            _Success = False
        End Try
    End Sub

    ''' <summary>Removes filter string from filter string-collection and apply complete filter string to BindingSource()</summary>
    ''' <remarks>CurrentFilterLevel() is decreased with 1</remarks>
    Public Sub RemoveFilterLevel()
        _Success = False
        Try
            If Me._collectionFilterLevels.Count > 0 Then
                Dim dtLevels As New DataTable
                dtLevels.Columns.Add("Filter")
                For Each FilterLevel As String In Me._collectionFilterLevels
                    dtLevels.Rows.Add(FilterLevel)
                Next
                Dim frmFilterRemoveLevel As New FilterRemoveLevelDialog
                frmFilterRemoveLevel.dgvFilterLevels.DataSource = dtLevels
                frmFilterRemoveLevel.dgvFilterLevels.RowHeadersVisible = False
                frmFilterRemoveLevel.dgvFilterLevels.AutoResizeColumns(DataGridViewAutoSizeColumnMode.AllCells)
                frmFilterRemoveLevel.ShowDialog()

                If frmFilterRemoveLevel.DialogResult = DialogResult.OK Then
                    Me.RemoveFilterLevel(frmFilterRemoveLevel.RowIndex + 1) 'correction of zero based index
                End If
            End If

            _Success = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.RemoveFilterLevel")
            _Success = False
        End Try
    End Sub

    ''' <summary>Clears filter string-collection and removes filter from BindingSource()</summary>
    ''' <remarks>CurrentFilterLevel() is set to 0</remarks>
    Public Sub ClearFilter()
        _Success = False
        Try
            Me._collectionFilterLevels.Clear()
            Me.BindingSource.RemoveFilter()
            Me._CurrentFilterLevel = 0
            _Success = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.ClearFilter")
            _Success = False
        End Try
    End Sub

    ''' <summary>Adds filter string to collection and applies filter from BindingSource()</summary>
    ''' <remarks>CurrentFilterLevel() is incremented</remarks>
    Public Sub SetFilter(ByVal strNewFilterLevel As String)
        'Concatenates all strings in collectionFilterLevels and apply filter to BindingSource
        _Success = False
        Try
            If Len(strNewFilterLevel) > 0 Then
                Me._collectionFilterLevels.Add(strNewFilterLevel)
                Me._CurrentFilterLevel = Me._collectionFilterLevels.Count

                Dim str1 As String
                Me.strCurrentFilter = ""
                For Each str1 In _collectionFilterLevels
                    If Me.strCurrentFilter = "" Then
                        Me.strCurrentFilter = str1
                    Else
                        Me.strCurrentFilter = Me.strCurrentFilter & " AND " & str1
                    End If
                Next
                Me.BindingSource.Filter = Me.strCurrentFilter
                If Me.strCurrentFilter = "" Then
                    Me.BindingSource.RemoveFilter()
                End If
            End If

            _Success = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbConnector.SetFilter")
            _Success = False
        End Try
    End Sub

#Region "Raise event when there is a data change or a position change"
    Public Sub New()
        'set RaiseListChangedEvents to true in order for event to trigger
        BindingSource.RaiseListChangedEvents = True
    End Sub

    Private Sub DataPosChanged() Handles BindingSource.PositionChanged
        RaiseEvent DataPosOrDataChanged()
    End Sub

    Private Sub DataListChanged() Handles BindingSource.ListChanged
        RaiseEvent DataPosOrDataChanged()
    End Sub

    Private Sub BindingComplete() Handles BindingSource.BindingComplete
        RaiseEvent DataPosOrDataChanged()
    End Sub

    ''' <summary>Public event DataPosOrDataChanged()</summary>
    ''' <remarks>Is raised when the data position changes are the fatalist changes or when data is reloaded, loaded, filtered etc.</remarks>
    Public Event DataPosOrDataChanged()
#End Region

End Class
