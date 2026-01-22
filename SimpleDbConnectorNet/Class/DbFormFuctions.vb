Imports System
Imports System.ComponentModel
Imports System.Windows.Forms



Public Class DbFormFuctions

    Private _DBFormFuncSuccess As Boolean



    ''' <summary>Gets Success of any action in this class</summary>
    ''' <remarks>A messagebox will be displayed when a action is not successfull</remarks>
    ''' <returns>A System.Boolean representing if action successful or not</returns>
    Public ReadOnly Property DBFFSuccess() As Boolean
        Get
            Return _DBFormFuncSuccess
        End Get
    End Property


    '''<summary>
    '''Binds controls in ControlsCollection Object to CollectionBindingSource
    '''</summary>
    ''' <remarks>
    ''' Control.tag property is used as datamember (table field)
    ''' </remarks>
    ''' <param name="ControlsCollection">Object that contains controls like a form or a panel</param>
    ''' <param name="CollectionBindinsSource">Bindingssource to bind the controls to</param>
    <Description("Binds controls in ControlsCollection Object to CollectionBindingSource"), _
Category("Data Binding")> _
    Public Sub DBFFBindFromControls(ByVal ControlsCollection As Object, ByVal CollectionBindinsSource As BindingSource)

        _DBFormFuncSuccess = False

        Try
            '************************************************************************************************
            ' Bind all controls to the same data as the navigator with control.tag as column-name
            ' only aply's to textboxes, comboboxes, checkboxes and datetimepickers
            '************************************************************************************************
            Dim colTaggedCtrls As Collection = GetTaggedControls(ControlsCollection)

            Dim CtrlA As Control
            Dim CtrlParent As Control
            'Dim CtrlChild As Control
            'Dim CtrlSubChild As Control
            'Dim CtrlSubSubChild As Control


            For Each CtrlParent In colTaggedCtrls 'ControlsCollection.Controls
                CtrlA = CtrlParent
                If CtrlA.GetType.ToString.Contains("TextBox") And Len(CtrlA.Tag) >= 1 Then
                    CtrlA.DataBindings.Clear()
                    CtrlA.DataBindings.Add("Text", CollectionBindinsSource, CtrlA.Tag, True, DataSourceUpdateMode.OnPropertyChanged)
                    CtrlA.DataBindings.Item("Text").NullValue = ""
                    CtrlA.DataBindings.Item("Text").DataSourceNullValue = DBNull.Value      'DBNull.Value   ?????????????? 3.1.1.17
                    CtrlA.DataBindings.Item("Text").ControlUpdateMode = ControlUpdateMode.OnPropertyChanged
                End If
                If CtrlA.GetType.ToString.Contains("ComboBox") And Len(CtrlA.Tag) >= 1 Then
                    CtrlA.DataBindings.Clear()
                    CtrlA.DataBindings.Add("Text", CollectionBindinsSource, CtrlA.Tag, True, DataSourceUpdateMode.OnPropertyChanged)
                    CtrlA.DataBindings.Item("Text").NullValue = ""
                    CtrlA.DataBindings.Item("Text").DataSourceNullValue = ""    'DBNull.Value   ?????????????? 3.1.1.17
                    CtrlA.DataBindings.Item("Text").ControlUpdateMode = ControlUpdateMode.OnPropertyChanged
                End If
                If CtrlA.GetType.ToString.Contains("CheckBox") And Len(CtrlA.Tag) >= 1 Then
                    CtrlA.DataBindings.Clear()
                    CtrlA.DataBindings.Add("Checked", CollectionBindinsSource, CtrlA.Tag, True, DataSourceUpdateMode.OnPropertyChanged)
                    CtrlA.DataBindings.Item("Checked").NullValue = False
                    CtrlA.DataBindings.Item("Checked").DataSourceNullValue = False
                    CtrlA.DataBindings.Item("Checked").ControlUpdateMode = ControlUpdateMode.OnPropertyChanged
                End If
                If CtrlA.GetType.ToString.Contains("DateTimePicker") And Len(CtrlA.Tag) >= 1 Then
                    CtrlA.DataBindings.Add("Text", CollectionBindinsSource, CtrlA.Tag, False, DataSourceUpdateMode.OnPropertyChanged)
                End If

 
            Next

            _DBFormFuncSuccess = True
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ DbFormFunctions.BindFromControls")
            _DBFormFuncSuccess = False
        End Try
    End Sub


    '''<summary>
    '''Creates simple SQL Select statment from from controls in ControlsCollection object,
    '''with control.tag property as fieldname and ControlsCollection.tag property as tablename
    '''</summary>
    ''' <remarks>
    ''' Use sortfield to indicate wich field should be sorted ascending 
    ''' </remarks>
    ''' <param name="ControlsCollection">Object that contains controls like a form or a panel</param>
    <Description("Binds controls in ControlsCollection Object to CollectionBindingSource"), _
Category("Data Binding")> _
    Public Function DBFFCreateFormSqlString(ByVal ControlsCollection As Object, Optional ByVal SortField As String = "", Optional ByVal WhereClause As String = "") As String

        _DBFormFuncSuccess = False
        Try

            '*************************************************************************************************************
            ' create sql select statement with only columns for controls used one the form with control.tag as column name
            ' and form.tag as table name
            ' only aply's to textboxes, comboboxes, checkboxes and datetimepickers
            '*************************************************************************************************************

            Dim colTaggedCtrls As Collection = GetTaggedControls(ControlsCollection)

            Dim TableName As String
            Dim CtrlA As Control
            Dim CtrlParent As Control
            'Dim CtrlChild As Control
            'Dim CtrlSubChild As Control
            'Dim CtrlSubSubChild As Control
            Dim strColumnList As String = ""
            Dim strSqlResult As String = ""

            TableName = ControlsCollection.Tag


            For Each CtrlParent In colTaggedCtrls 'ControlsCollection.Controls
                CtrlA = CtrlParent
                If CtrlA.GetType.ToString.Contains("TextBox") And Len(CtrlA.Tag) >= 1 Then
                    strColumnList = strColumnList & ", " & CtrlA.Tag
                End If
                If CtrlA.GetType.ToString.Contains("ComboBox") And Len(CtrlA.Tag) >= 1 Then
                    strColumnList = strColumnList & ", " & CtrlA.Tag
                End If
                If CtrlA.GetType.ToString.Contains("CheckBox") And Len(CtrlA.Tag) >= 1 Then
                    strColumnList = strColumnList & ", " & CtrlA.Tag
                End If
                If CtrlA.GetType.ToString.Contains("DateTimePicker") And Len(CtrlA.Tag) >= 1 Then
                    strColumnList = strColumnList & ", " & CtrlA.Tag
                End If


            Next

            strSqlResult = Replace(strColumnList, ", ", "SELECT ", 1, 1)


            If SortField = "" AndAlso WhereClause = "" Then
                strSqlResult = strSqlResult & " FROM " & TableName & ";"

            ElseIf SortField <> "" AndAlso WhereClause = "" Then
                strSqlResult = strSqlResult & " FROM " & TableName & " ORDER BY " & SortField & ";"

            ElseIf SortField = "" AndAlso WhereClause <> "" Then
                strSqlResult = strSqlResult & " FROM " & TableName & " " & WhereClause & ";"

            ElseIf SortField <> "" AndAlso WhereClause <> "" Then
                strSqlResult = strSqlResult & " FROM " & TableName & " " & WhereClause & " ORDER BY " & SortField & ";"

            End If


            _DBFormFuncSuccess = True
            Return strSqlResult
        Catch ex As Exception
            MessageBox.Show(ex.Message & " @ clsDataFormFuctions.CreateFormSqlString")
            Return ""
            _DBFormFuncSuccess = False
        End Try
    End Function

    Private Function GetTaggedControls(ByVal ObjCtrls As Object) As Collection
        Dim TaggedControls As New Collection
        Try
            TaggedControls.Clear()
            Dim GetCtrlList As New TaggedControlList
            GetCtrlList.GetTaggedCtrls(ObjCtrls, TaggedControls)
            GetTaggedControls = TaggedControls
        Catch ex As Exception
            MsgBox(ex.Message)
            TaggedControls.Clear()
            GetTaggedControls = TaggedControls
            Exit Function
        End Try
    End Function

End Class
