Imports System
Imports System.Data
Imports System.Data.Odbc
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports System.Windows.Forms
Imports Weers.Maarten.DbTools

Public Class DbMultiColumnReader
    ' ATTENTION deze class is niet bewerkt voor SQLITE

    Private _ReadSuccess As Boolean
    Private _SqlString As String
    Private _ConnectionString As String
    Private _ConnectionType As Integer
    Private _ResultCollection As New Collection
    Private _ResultStringCollection As New Collection
    Private _DataTable As New DataTable

    ''' <summary>Sets or Gets the connection type to be used for the database connection</summary>
    ''' <remarks>A valid connection enum has to be set befor the ReadFromDataBase()</remarks>
    ''' <returns>A DBMultiColReader.ConnectionConstants representing the connection type Enum</returns>
    Public Property ConnectionType() As Enums.ConnectionConstants
        Get
            Return _ConnectionType
        End Get
        Set(ByVal value As Enums.ConnectionConstants)
            _ConnectionType = value
        End Set
    End Property

    ''' <summary>Sets or Gets a string contianing a SQL select statment</summary>
    ''' <remarks>A valid SQL string has to be set befor the ReadFromDataBase() is executed</remarks>
    ''' <returns>A System.String representing a SQL select statement</returns>
    Public Property SqlString() As String
        Get
            Return _SqlString
        End Get
        Set(ByVal value As String)
            If value <> "" And Len(value) > 10 Then
                _SqlString = value
            Else
                MessageBox.Show("SQL string not valid" & " @ DBMultiColReadConnector.SqlString")
                _SqlString = "ERROR"
            End If

        End Set
    End Property

    ''' <summary>Sets or Gets a string contianing OLEDB SQL or ODBC connection information</summary>
    ''' <remarks>A valid connection string has to be set befor the ReadFromDataBase() is executed</remarks>
    ''' <returns>A System.String reprsenting the OLEDB connection string</returns>
    Public Property ConnectionString() As String
        Get
            Return _ConnectionString
        End Get
        Set(ByVal value As String)

            _ReadSuccess = False
            Try
                Dim cn0 As New OdbcConnection
                Dim cn1 As New OleDbConnection
                Dim cn2 As New SqlConnection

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

                End Select

                cn0.Dispose()
                cn1.Dispose()
                cn2.Dispose()

                _ReadSuccess = True
            Catch ex As Exception
                MessageBox.Show(ex.Message)
                _ConnectionString = "ERROR"
                _ReadSuccess = False
            End Try

        End Set
    End Property

    ''' <summary>Gets Success of any action in this class</summary>
    ''' <remarks>A messagebox will be displayed when a action is not successfull</remarks>
    ''' <returns>A System.Boolean representing if action successful or not</returns>
    Public ReadOnly Property ReadSuccess() As Boolean
        Get
            Return _ReadSuccess
        End Get
    End Property

    ''' <summary>Gets datatable with results of read action in this class</summary>
    ''' <remarks>ReadFromDataBase() must be executed first</remarks>
    ''' <returns>A System.Data.DataTable representing result table</returns>
    Public ReadOnly Property DataTable() As System.Data.DataTable
        Get
            Return Me._DataTable
        End Get
    End Property

    ''' <summary>Reads table from database specified by SqlString and optional parameters</summary>
    ''' <remarks>The table is available as ResultCollection and as DataTable</remarks>
    Public Sub ReadFromDataBase(Optional ByVal ParamCollection As Collection = Nothing)

        Me._ReadSuccess = False
        Try
            '**********************************************************************************************************
            'Cancel bindingsource edit mode
            'Clear dataset and load dataset from database again
            '**********************************************************************************************************
            Me._ResultCollection.Clear()
            Me._ResultStringCollection.Clear()
            Me._DataTable.Clear()


            Select Case Me._ConnectionType

                Case Enums.ConnectionConstants.Odbc
                    Dim con As String = Me._ConnectionString
                    Dim com As New OdbcCommand(Me._SqlString, New OdbcConnection(con))

                    If ParamCollection IsNot Nothing Then
                        For Each Param As OdbcParameter In ParamCollection
                            com.Parameters.Add(Param)
                        Next
                    End If

                    com.Connection.Open()
                    Dim dr_odbc As OdbcDataReader
                    dr_odbc = com.ExecuteReader(CommandBehavior.CloseConnection)
                    If dr_odbc.HasRows = True Then
                        Me._DataTable.Load(dr_odbc)
                    End If

                    com.Connection.Close()

                Case Enums.ConnectionConstants.OleDb
                    Dim con As String = Me._ConnectionString
                    Dim com As New OleDbCommand(Me._SqlString, New OleDbConnection(con))

                    If ParamCollection IsNot Nothing Then
                        For Each Param As OleDbParameter In ParamCollection
                            com.Parameters.Add(Param)
                        Next
                    End If

                    com.Connection.Open()
                    Dim dr_oledb As OleDbDataReader
                    dr_oledb = com.ExecuteReader(CommandBehavior.CloseConnection)
                    If dr_oledb.HasRows = True Then
                        Me._DataTable.Load(dr_oledb)
                    End If

                    com.Connection.Close()

                Case Enums.ConnectionConstants.Sql
                    Dim con As String = Me._ConnectionString
                    Dim com As New SqlCommand(Me._SqlString, New SqlConnection(con))

                    If ParamCollection IsNot Nothing Then
                        For Each Param As SqlClient.SqlParameter In ParamCollection
                            com.Parameters.Add(Param)
                        Next
                    End If

                    com.Connection.Open()
                    Dim dr_sql As SqlDataReader
                    dr_sql = com.ExecuteReader(CommandBehavior.CloseConnection)
                    If dr_sql.HasRows = True Then
                        Me._DataTable.Load(dr_sql)
                    End If

                    com.Connection.Close()

            End Select

            'convert datatable to collection of row colections

            For Each dRow As DataRow In Me._DataTable.Rows
                Dim cRow As New Collection
                Dim cRowString As New Collection
                Dim aRowString As New List(Of String)
                For Each dCol In dRow.ItemArray
                    cRow.Add(dCol)
                    cRowString.Add(dCol.ToString)
                    aRowString.Add(dCol.ToString)
                Next
                Me._ResultCollection.Add(cRow)
                Me._ResultStringCollection.Add(cRowString)
            Next

            Me._ReadSuccess = True
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Me._ReadSuccess = False
            Me._ResultCollection.Clear()
            Me._ResultStringCollection.Clear()
            Me._DataTable.Clear()
        End Try
    End Sub

    ''' <summary>Gets Collection with results from ReadFromDataBase()</summary>
    ''' <remarks>ReadFromDataBase() must be executed first</remarks>
    ''' <returns>A collection of collections of row data</returns>
    Public ReadOnly Property ResultCollection() As Collection
        Get
            Return _ResultCollection
        End Get
    End Property

    ''' <summary>Gets Collection with results from ReadFromDataBase()</summary>
    ''' <remarks>ReadFromDataBase() must be executed first</remarks>
    ''' <returns>A collection (rows) of collections (fields) of field strings</returns>
    Public ReadOnly Property ResultStringCollection() As Collection
        Get
            Return _ResultStringCollection
        End Get
    End Property

End Class
