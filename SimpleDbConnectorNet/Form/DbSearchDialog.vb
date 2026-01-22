Imports System
Imports System.Data
Imports System.Data.Odbc
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports System.Windows.Forms
Imports Weers.Maarten.DbTools


Public Class DbSearchDialog

    ''' <summary>Connection type constants for ConnectionType</summary>
    ''' <remarks>Can be used for setting ConnectionType</remarks>
    Public Enum ConnectionConstants
        Odbc = 0
        OleDb = 1
        Sql = 2
    End Enum

#Region "Private objects and variable declaration"
    Private dataAdapter0 As New OdbcDataAdapter()
    Private dataAdapter1 As New OleDbDataAdapter()
    Private dataAdapter2 As New SqlDataAdapter()



    Private _strConn1 As String = ""
    Private _strSql As String = ""
    Private _ColumnHeaderTexts As New Collection
    Private _ColumnWidths As New Collection
    Private _ConnectionType As ConnectionConstants
    Private _MultiSelect As Boolean = False
    Private _ResultColumn0Collection As New Collection
    Private _ResultRowCollection As New Collection
    Private _FormTitle As String = "Search and Select"
    Private _SingleResultString As String = ""


    Private strPanel1Name As String = ""
#End Region


#Region "Public properties"
    Public bindingsource1 As New BindingSource
    Public SearchDataTable As New DataTable()
    Public Property ConnectionType() As ConnectionConstants
        Get
            Return Me._ConnectionType
        End Get
        Set(ByVal value As ConnectionConstants)
            Me._ConnectionType = value
        End Set
    End Property
    Public Property ConnectionString() As String
        Get
            Return Me._strConn1
        End Get
        Set(ByVal value As String)
            Me._strConn1 = value
        End Set
    End Property
    Public Property SqlString() As String
        Get
            Return Me._strSql
        End Get
        Set(ByVal value As String)
            Me._strSql = value
        End Set
    End Property

    ''' <summary>
    ''' Colection of Strings that are shown as column headers on the form
    ''' </summary>
    ''' <value>collection of strings</value>
    Public Property ColumnHeaderTexts() As Collection
        Get
            Return Me._ColumnHeaderTexts
        End Get
        Set(ByVal value As Collection)
            Me._ColumnHeaderTexts = value
        End Set
    End Property

    ''' <summary>
    ''' Colection of integers to set each column to a specific width in % of the total width
    ''' </summary>
    ''' <value>collection of integers</value>
    ''' <remarks>Last column is automaticaly set to the remainder of 100%</remarks>
    Public Property ColumnWidths As Collection
        Get
            Return Me._ColumnWidths
        End Get
        Set(ByVal value As Collection)
            Me._ColumnWidths = value
        End Set
    End Property

    Public Property MultiSelect() As Boolean
        Get
            Return Me._MultiSelect
        End Get
        Set(ByVal value As Boolean)
            Me._MultiSelect = value
        End Set
    End Property
    Public Property ResultColumn0Collection() As Collection
        Get
            Return Me._ResultColumn0Collection
        End Get
        Set(ByVal value As Collection)
            Me._ResultColumn0Collection = value
        End Set
    End Property
    ''' <summary>Gets of all selected cels</summary>
    ''' <remarks>All selected values in the datagrid</remarks>
    ''' <returns>A collection of rows (a colection cell values)</returns>
    Public Property ResultRowCollection() As Collection
        Get
            Return Me._ResultRowCollection
        End Get
        Set(ByVal value As Collection)
            Me._ResultRowCollection = value
        End Set
    End Property
    Public Property FormTitle() As String
        Get
            Return Me._FormTitle
        End Get
        Set(ByVal value As String)
            Me._FormTitle = value
        End Set
    End Property
    Public Property SingleResultString() As String
        Get
            Return Me._SingleResultString
        End Get
        Set(ByVal value As String)
            Me._SingleResultString = value
        End Set
    End Property

    Public Property ColumnSeachBoxFocus As Integer = 0

    ''' <summary>
    ''' Row number from the row to preselect when form is loaded for the first time. -1 is no preselect
    ''' If value is higher then the number of rows available then row 0 will be selected.
    ''' </summary>
    ''' <value>integer number -1 or 0 to number of rows available -1</value>
    Public Property PreselectRowNumber As Integer = -1

    'Public Property CompleteResultCollection As Collection  for future
#End Region


#Region "OK and CANCEL"
    Private Sub OK_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK_Button.Click

        Me.GetResults()
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()

    End Sub
    Private Sub Cancel_Button_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel_Button.Click
        'clear old results
        Me._ResultColumn0Collection.Clear()
        Me._ResultRowCollection.Clear()
        Me._SingleResultString = ""
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Close()
    End Sub
#End Region

    Private Sub dlgSearchInTable_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        Me.FocusToTb1()
    End Sub

    Private Sub Form_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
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

    Private Sub Form_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ' Set form title
        Me.Text = Me._FormTitle
        Me.lblRecords.Text = "0 Records"

        Cursor.Current = Cursors.WaitCursor

        Try
            Me.KeyPreview = True


            Select Case Me._ConnectionType
                Case ConnectionConstants.Odbc
                    ' Create a new data adapter based on the specified query.
                    Me.dataAdapter0 = New OdbcDataAdapter(_strSql, _strConn1)
                Case ConnectionConstants.OleDb
                    ' Create a new data adapter based on the specified query.
                    Me.dataAdapter1 = New OleDbDataAdapter(_strSql, _strConn1)
                Case ConnectionConstants.Sql
                    ' Create a new data adapter based on the specified query.
                    Me.dataAdapter2 = New SqlDataAdapter(_strSql, _strConn1)
            End Select

            ' Populate a new datatable and bind it to the BindingSource.
            Me.SearchDataTable.Locale = System.Globalization.CultureInfo.InvariantCulture
            Me.SearchDataTable.Clear()

            Select Case Me._ConnectionType
                Case ConnectionConstants.Odbc
                    Me.dataAdapter0.Fill(Me.SearchDataTable)
                Case ConnectionConstants.OleDb
                    Me.dataAdapter1.Fill(Me.SearchDataTable)
                Case ConnectionConstants.Sql
                    Me.dataAdapter2.Fill(Me.SearchDataTable)
            End Select

            Me.bindingsource1.DataSource = Me.SearchDataTable

            Me.DataGridView1.AutoGenerateColumns = True
            Me.DataGridView1.DataSource = Me.bindingsource1
            Me.DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            Me.DataGridView1.MultiSelect = Me._MultiSelect
            Me.HideColumns()
            Me.SetDatagridColumnHeaderNames()
            Me.ChangeColumnWidths()
            'add search textboxes and options for each column in datagridview
            Me.AddSearchControls()

            'if requested (PreselectRow property <> -1) then pre select row
            Me.PreselectRow()

            Me.OK_Button.Enabled = True

            Me.lblRecords.Text = Me.SearchDataTable.Rows.Count.ToString + " Records"



        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub AddSearchControls()

        '............................................................................
        'Add controls above each column for seaching the column
        Dim panleft As Integer = Me.DataGridView1.Left + Me.DataGridView1.RowHeadersWidth
        Dim int As Integer = 1
        Me.strPanel1Name = ""

        For Each c As DataGridViewColumn In Me.DataGridView1.Columns

            'if column not is vissible then do not create search controls
            If c.Visible = False Then
                int += 1
                Continue For
            End If

            'store panel name from first panel (used in Me.ColWidthChanged() )
            If Me.strPanel1Name = "" Then
                Me.strPanel1Name = "Pan_" & int
            End If

            Dim pan As New Panel
            pan.Height = 85
            pan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            pan.Top = Me.DataGridView1.Top - pan.Height - 2
            pan.Left = panleft
            pan.Width = c.Width
            pan.Name = "Pan_" & int
            Me.Controls.Add(pan)
            panleft = pan.Left + pan.Width

            Dim radio1 As New RadioButton
            radio1.Name = "RadStartsWith_" & int
            radio1.Text = "Starts with"
            radio1.Left = 5
            radio1.Top = 2
            pan.Controls.Add(radio1)

            Dim radio2 As New RadioButton
            radio2.Name = "RadEndsWith_" & int
            radio2.Text = "Ends with"
            radio2.Left = 5
            radio2.Top = 20
            pan.Controls.Add(radio2)

            Dim radio3 As New RadioButton
            radio3.Name = "RadContains_" & int
            radio3.Text = "Contains"
            radio3.Left = 5
            radio3.Top = 38
            pan.Controls.Add(radio3)

            Dim tbp As New TextBox
            tbp.Name = "Txt_" & int
            pan.Controls.Add(tbp)
            tbp.Dock = System.Windows.Forms.DockStyle.Bottom

            '............................................................................
            'Enable or disable controls depending on column datatyp
            If c.ValueType.ToString.Contains("Decimal") Or _
                c.ValueType.ToString.Contains("Int16") Or _
                c.ValueType.ToString.Contains("Int32") Or _
                c.ValueType.ToString.Contains("Int64") Or _
                c.ValueType.ToString.Contains("Integer") Or _
                c.ValueType.ToString.Contains("Single") Or _
                c.ValueType.ToString.Contains("Double") Then
                radio1.Checked = True
                radio1.Enabled = False
                radio2.Enabled = False
                radio3.Enabled = False
                tbp.Enabled = True
            ElseIf c.ValueType.ToString.Contains("String") Then
                radio3.Checked = True
                radio1.Enabled = True
                radio2.Enabled = True
                radio3.Enabled = True
                tbp.Enabled = True
            Else
                radio3.Checked = False
                radio1.Enabled = False
                radio2.Enabled = False
                radio3.Enabled = False
                tbp.Enabled = False
            End If
            '----------------------------------------------------------------------------

            '............................................................................
            'Create event handler wich is fired when the new textbox text is changed
            Dim handler1 As New EventHandler(AddressOf Me.TextBox_TextChanged)
            AddHandler tbp.TextChanged, handler1
            'Create event handler wich is fired when the new textbox text is changed
            Dim handler2 As New EventHandler(AddressOf Me.RadioButton_CheckedChanged)
            AddHandler radio1.CheckedChanged, handler2
            AddHandler radio2.CheckedChanged, handler2
            AddHandler radio3.CheckedChanged, handler2
            '----------------------------------------------------------------------------

            int += 1
        Next
        '----------------------------------------------------------------------------

        'set also locations and widths for all controls on form whitch are related to datagrid columns
        Me.ColWidthChanged()

    End Sub

    Private Sub SetDatagridColumnHeaderNames()

        'if there are column header texts and the number of column header texts does not match the number of columns then do nothing
        If Me._ColumnHeaderTexts.Count = 0 OrElse Me.DataGridView1.Columns.Count <> Me._ColumnHeaderTexts.Count Then
            Exit Sub
        End If

        'Set column header texts to datatables fieldnames when no column header texts are added to collection property

        Dim intCol As Integer = 1
        For Each c As DataGridViewColumn In Me.DataGridView1.Columns
            If Me._ColumnHeaderTexts.Count >= intCol Then
                If Me._ColumnHeaderTexts(intCol) <> "" Then
                    c.HeaderText = Me._ColumnHeaderTexts(intCol)
                End If
            End If
            intCol += 1

        Next

    End Sub

    Private Sub TextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.ChangeFilter()
    End Sub

    Private Sub RadioButton_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.ChangeFilter()
    End Sub

    Private Sub ChangeFilter()

        'Create filter string based on text typed in textboxes above columns or the textbox above the total datagrid
        'and the coresponding radio buttons.
        'This filterstring filters the datasource bound to the datagrid.

        Dim lCnt As Integer = 0
        Dim tb As TextBox = Nothing
        Dim rad1 As RadioButton = Nothing
        Dim rad2 As RadioButton = Nothing
        Dim rad3 As RadioButton = Nothing
        Dim pan As Panel
        Dim colNo As Integer = 0
        Dim strColFilterAND As String = ""
        Dim strFilterAND As String = ""
        Dim strColFilterOR As String = ""
        Dim strFilterOR As String = ""

        For Each ctrl As Control In Me.Controls
            If ctrl.Name.Contains("Pan_") Then
                pan = ctrl
                'Get column number from pannel name
                colNo = CInt(Replace(ctrl.Name, "Pan_", "")) - 1

                'Get controls in pannel
                For Each PanCtrl As Control In ctrl.Controls
                    If PanCtrl.Name.Contains("RadStartsWith_") Then
                        rad1 = PanCtrl
                    ElseIf PanCtrl.Name.Contains("RadEndsWith_") Then
                        rad2 = PanCtrl
                    ElseIf PanCtrl.Name.Contains("RadContains_") Then
                        rad3 = PanCtrl
                    ElseIf PanCtrl.Name.Contains("Txt_") Then
                        tb = PanCtrl
                    End If
                Next

                'check if search column textbox value is not "" in this case apppend filterstring for this col to AND filterstring
                If Len(tb.Text) > 0 Then

                    'build this columns filter string
                    If Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("Decimal") Or _
                        Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("Int16") Or _
                        Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("Int32") Or _
                        Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("Int64") Or _
                        Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("Integer") Or _
                        Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("Single") Or _
                        Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("Double") Then
                        strColFilterAND = "Convert(" & Me.DataGridView1.Columns(colNo).DataPropertyName & ", 'System.String')" & " LIKE '" & tb.Text & "%'"
                    ElseIf Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("String") Then

                        If rad1.Checked Then
                            strColFilterAND = Me.DataGridView1.Columns(colNo).DataPropertyName & " LIKE '" & tb.Text & "%'"
                        ElseIf rad2.Checked Then
                            strColFilterAND = Me.DataGridView1.Columns(colNo).DataPropertyName & " LIKE '%" & tb.Text & "'"
                        ElseIf rad3.Checked Then
                            strColFilterAND = Me.DataGridView1.Columns(colNo).DataPropertyName & " LIKE '%" & tb.Text & "%'"
                        End If

                    End If

                    'append column filter string to actual AND filterstring
                    If strFilterAND = "" Then
                        strFilterAND = strColFilterAND
                    Else
                        strFilterAND = strFilterAND & " AND " & strColFilterAND
                    End If

                End If

                'check if search all textbox value is not "" in this case apppend filterstring for this col to OR filterstring
                If Len(Me.tbSearchAll.Text) > 0 Then

                    'build this columns filter string
                    If Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("Decimal") Then
                        strColFilterOR = "Convert(" & Me.DataGridView1.Columns(colNo).DataPropertyName & ", 'System.String')" & " LIKE '" & Me.tbSearchAll.Text & "%'"
                    ElseIf Me.DataGridView1.Columns(colNo).ValueType.ToString.Contains("String") Then

                        If Me.RadioButton1.Checked Then
                            strColFilterOR = Me.DataGridView1.Columns(colNo).DataPropertyName & " LIKE '" & Me.tbSearchAll.Text & "%'"
                        ElseIf Me.RadioButton2.Checked Then
                            strColFilterOR = Me.DataGridView1.Columns(colNo).DataPropertyName & " LIKE '%" & Me.tbSearchAll.Text & "'"
                        ElseIf Me.RadioButton3.Checked Then
                            strColFilterOR = Me.DataGridView1.Columns(colNo).DataPropertyName & " LIKE '%" & Me.tbSearchAll.Text & "%'"
                        End If

                    End If

                    'append column filter string to actual OR filterstring
                    If strFilterOR = "" Then
                        strFilterOR = strColFilterOR
                    Else
                        strFilterOR = strFilterOR & " OR " & strColFilterOR
                    End If


                End If

            End If
            lCnt += 1
        Next

        'append AND filter string to OR filterstring
        If strFilterOR = "" Then
            Me.bindingsource1.Filter = strFilterAND
        ElseIf strFilterAND = "" Then
            Me.bindingsource1.Filter = strFilterOR
        Else
            Me.bindingsource1.Filter = strFilterAND & " AND (" & strFilterOR & ")"
        End If



    End Sub

    Private Sub FocusToTb1()
        'set focus to chosen column search textbox or to search all textbox when 0
        If Me.ColumnSeachBoxFocus = 0 Then
            Me.tbSearchAll.Focus()
        ElseIf Me.ColumnSeachBoxFocus < 0 Then
            Me.tbSearchAll.Focus()
        ElseIf Me.ColumnSeachBoxFocus < Me.DataGridView1.ColumnCount Then
            Me.tbSearchAll.Focus()
        Else
            For Each ctrl As Control In Me.Controls
                For Each panctrl As Control In ctrl.Controls
                    If panctrl.Name.Contains("Txt_" & Me.ColumnSeachBoxFocus.ToString) Then
                        panctrl.Focus()
                    End If
                Next
            Next
        End If
    End Sub

    Private Sub PreselectRow()
        '***preselect a row on form load****

        'check if preselect row is requested
        If Me.PreselectRowNumber = -1 Then
            Exit Sub
        End If

        'check if rows are available
        If Me.DataGridView1.Rows.Count < 1 Then
            Exit Sub
        End If

        Me.DataGridView1.Rows(Me.PreselectRowNumber).Selected = True

    End Sub

    Private Sub GetResults()
        'clear old results
        Me._ResultColumn0Collection.Clear()
        Me._ResultRowCollection.Clear()
        Me._SingleResultString = ""


        If Me._MultiSelect = False Then

            'get selected rows and put column 0 in collection
            If Me.DataGridView1.SelectedCells.Count > 0 Then
                For Each cell As DataGridViewCell In Me.DataGridView1.SelectedCells
                    Me._ResultRowCollection.Add(cell.Value.ToString)
                    If cell.ColumnIndex = 0 Then
                        Me._SingleResultString = cell.Value.ToString
                    End If
                Next
            End If

        Else

            If Me.DataGridView1.SelectedRows.Count > 0 Then

                For selcnt As Integer = 0 To Me.DataGridView1.SelectedRows.Count - 1
                    Dim r As DataGridViewRow = Me.DataGridView1.SelectedRows(Me.DataGridView1.SelectedRows.Count - 1 - selcnt)
                    'For Each r As DataGridViewRow In Me.DataGridView1.SelectedRows
                    'For ii = Me.DataGridView1.SelectedRows.Count - 1 To 0
                    'Dim r As DataGridViewRow = Me.DataGridView1.SelectedRows(ii)
                    Dim rc As New Collection

                    'For i = 0 To r.Cells.Count - 1
                    For Each dgc As DataGridViewCell In r.Cells
                        rc.Add(dgc.Value.ToString)
                    Next

                    Me._ResultRowCollection.Add(rc)

                    Me._ResultColumn0Collection.Add(r.Cells(0).Value.ToString)

                Next


            End If



        End If
    End Sub

    Private Sub tbSearchAll_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tbSearchAll.TextChanged
        Me.ChangeFilter()
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        Me.ChangeFilter()
    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
        Me.ChangeFilter()
    End Sub

    Private Sub RadioButton3_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton3.CheckedChanged
        Me.ChangeFilter()
    End Sub

#Region "Collumn width"

    Private Sub HideColumns()

        'If there are less then 2 columns or the number of column witdths does not match the number of columns or no column widths are given then do nothing
        If Me.DataGridView1.Columns.Count < 2 OrElse Me.DataGridView1.Columns.Count <> Me._ColumnWidths.Count OrElse Me._ColumnWidths.Count < 1 Then
            Exit Sub
        End If

        'if there are column header texts and the number of column header texts does not match the number of columns then do nothing
        If Me._ColumnHeaderTexts.Count <> 0 AndAlso Me.DataGridView1.Columns.Count <> Me._ColumnHeaderTexts.Count Then
            Exit Sub
        End If


        Dim i As Integer = 1
        Dim strCname As String = ""
        Dim ColIndex As New Collection

        'Hide column when width is 0%
        For Each c As DataGridViewColumn In Me.DataGridView1.Columns

            If Me._ColumnWidths(i) = 0 Then
                c.Visible = False
                ColIndex.Add(i)
            End If

            i += 1

        Next

        ' ''For Each ColInd As Integer In ColIndex
        ' ''    Me.DataGridView1.Columns.Remove(Me.DataGridView1.Columns(ColInd - 1).Name)
        ' ''    Me._ColumnWidths.Remove(ColInd)

        ' ''    If Me._ColumnHeaderTexts.Count < 0 Then
        ' ''        Me._ColumnHeaderTexts.Remove(ColInd)
        ' ''    End If

        ' ''Next


    End Sub

    Private Sub ChangeColumnWidths()

        'If there are less then 2 columns or the number of column witdths does not match the number of columns or no column widths are given then do nothing
        If Me.DataGridView1.Columns.Count < 2 OrElse Me.DataGridView1.Columns.Count <> Me._ColumnWidths.Count OrElse Me._ColumnWidths.Count < 1 Then
            Exit Sub
        End If

        'Get total width from all columns
        Dim intTotalWidth As Integer = 0
        For Each c As DataGridViewColumn In Me.DataGridView1.Columns
            intTotalWidth = intTotalWidth + c.Width
        Next
        'Get number of columns
        Dim intColCount As Integer = Me.DataGridView1.Columns.Count

        Dim i As Integer = 1
        Dim intWidthCount As Integer = 0
        Dim intOnePercentFromTotalWidth As Integer = intTotalWidth / 100
        Dim intNewWidth As Integer = 0

        'Set width for each column
        For Each c As DataGridViewColumn In Me.DataGridView1.Columns

            If i = intColCount Then 'last column
                intNewWidth = intTotalWidth - intWidthCount
            Else 'other columns
                intNewWidth = Me._ColumnWidths(i) * intOnePercentFromTotalWidth
            End If

            c.Width = intNewWidth
            i += 1
            intWidthCount = intWidthCount + intNewWidth

        Next

    End Sub

    Private Sub DataGridView1_ColumnWidthChanged(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewColumnEventArgs) Handles DataGridView1.ColumnWidthChanged
        Me.ColWidthChanged()
    End Sub

    Private Sub ColWidthChanged()
        Dim TotLeft As Integer = Me.PanSerachAllCtrls.Left
        Dim TotWidth As Integer = Me.PanSerachAllCtrls.Width


        Dim tbleft As Integer = Me.DataGridView1.Left + Me.DataGridView1.RowHeadersWidth
        Dim panleft As Integer = Me.DataGridView1.Left + Me.DataGridView1.RowHeadersWidth
        'Dim tb As TextBox
        Dim pan As Panel
        Dim intC As Integer = 1
        For Each c As DataGridViewColumn In Me.DataGridView1.Columns

            'if column is not vissible then column has no panel (no search controls)
            If c.Visible = False Then
                intC += 1
                Continue For
            End If

            For Each itm In Me.Controls

                If itm.name.ToString.Contains("Pan_" & intC) Then
                    pan = itm
                    If pan.Name.ToString.Contains(Me.strPanel1Name) Then  'check if panel is panel above column 1
                        TotLeft = pan.Left
                        TotWidth = 0
                    End If
                    pan.Left = panleft
                    pan.Width = c.Width
                    panleft = pan.Left + pan.Width
                    TotWidth = TotWidth + pan.Width
                End If
            Next
            intC += 1
        Next
        Me.PanSerachAllCtrls.Left = TotLeft
        Me.PanSerachAllCtrls.Width = TotWidth

    End Sub

#End Region

#Region "events"



#End Region



End Class
