Imports System
Imports System.Data
Imports System.Data.Odbc
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports System.Windows.Forms
Imports Weers.Maarten.DbTools

Public Class DbOneColumnReader
    ' ATTENTION deze class is niet bewerkt voor SQLITE

    Private _ReadSuccess As Boolean
    Private _SqlString As String
    Private _ConnectionString As String
    Private _ConnectionType As Integer
    Private _ResultCollection As New Collection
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

    ''' <summary>Reads table from database specified by SqlString</summary>
    ''' <remarks>The table is available as ResultCollection</remarks>
    Public Sub ReadFromDataBase()

        Me._ReadSuccess = False
        Me._ResultCollection.Clear()
        Try
            '**********************************************************************************************************
            'Cancel bindingsource edit mode
            'Clear dataset and load dataset from database again
            '**********************************************************************************************************
            Me.ResultCollection.Clear()

            Select Case Me._ConnectionType

                Case Enums.ConnectionConstants.Odbc
                    Dim con As String = Me._ConnectionString
                    Dim com As New OdbcCommand(Me._SqlString, New OdbcConnection(con))
                    com.Connection.Open()
                    Dim dr As OdbcDataReader
                    dr = com.ExecuteReader(CommandBehavior.CloseConnection)
                    If dr.HasRows = True Then
                        While dr.Read
                            Me._ResultCollection.Add(dr(0))
                        End While
                    End If
                    com.Connection.Close()

                Case Enums.ConnectionConstants.OleDb
                    Dim con As String = Me._ConnectionString
                    Dim com As New OleDbCommand(Me._SqlString, New OleDbConnection(con))
                    com.Connection.Open()
                    Dim dr As OleDbDataReader
                    dr = com.ExecuteReader(CommandBehavior.CloseConnection)
                    If dr.HasRows = True Then
                        While dr.Read
                            Me._ResultCollection.Add(dr(0))
                        End While
                    End If
                    com.Connection.Close()

                Case Enums.ConnectionConstants.Sql
                    Dim con As String = Me._ConnectionString
                    Dim com As New SqlCommand(Me._SqlString, New SqlConnection(con))
                    com.Connection.Open()
                    Dim dr As SqlDataReader
                    dr = com.ExecuteReader(CommandBehavior.CloseConnection)
                    If dr.HasRows = True Then
                        While dr.Read
                            Me._ResultCollection.Add(dr(0))
                        End While
                    End If
                    com.Connection.Close()

            End Select

            Me._ReadSuccess = True
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Me._ReadSuccess = False
            Me._ResultCollection.Clear()
        End Try
    End Sub

    ''' <summary>Gets Collection with results from ReadFromDataBase()</summary>
    ''' <remarks>ReadFromDataBase() must be executed first</remarks>
    ''' <returns>A collection containig data from the first column specified by SqlString</returns>
    Public ReadOnly Property ResultCollection() As Collection
        Get
            Return _ResultCollection
        End Get
    End Property

    '%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%

    '''' <summary>Connection type constants for DBColReadConnectionType</summary>
    '''' <remarks>Can be used for setting DBColReadConnectionType</remarks>
    'Public Enum DBColReadConnectionConstants
    '    Odbc = 0
    '    OleDb = 1
    '    Sql = 2
    'End Enum


    'Private _DBColReadSuccess As Boolean
    'Private _DBColReadSqlString As String
    'Private _DBColReadConnectionString As String
    'Private _DBColReadConnectionType As Integer
    'Private _DBColReadResultCol As New Collection

    '''' <summary>Sets or Gets the connection type to be used for the database connection</summary>
    '''' <remarks>A valid connection enum has to be set befor the DBColReadGetData()</remarks>
    '''' <returns>A DBColReadector.DBColReadConnectionConstants reprsenting the connection type Enum</returns>
    'Public Property DBColReadConnectionType() As DBColReadConnectionConstants
    '    Get
    '        Return _DBColReadConnectionType
    '    End Get
    '    Set(ByVal value As DBColReadConnectionConstants)
    '        _DBColReadConnectionType = value
    '    End Set
    'End Property

    '''' <summary>Sets or Gets a string contianing a SQL select statment</summary>
    '''' <remarks>A valid SQL string has to be set befor the DBColReadGetData()</remarks>
    '''' <returns>A System.String representing a SQL select statement</returns>
    'Public Property DBColReadSqlString() As String
    '    Get
    '        Return _DBColReadSqlString
    '    End Get
    '    Set(ByVal value As String)
    '        If value <> "" And Len(value) > 10 Then
    '            _DBColReadSqlString = value
    '        Else
    '            MessageBox.Show("SQL string not valid" & " @ DBColReadector.SqlString")
    '            _DBColReadSqlString = "ERROR"
    '        End If

    '    End Set
    'End Property

    '''' <summary>Sets or Gets a string contianing OLEDB connection information</summary>
    '''' <remarks>A valid connection string has to be set befor the DBColReadGetData()</remarks>
    '''' <returns>A System.String reprsenting the OLEDB connection string</returns>
    'Public Property DBColReadConnectionString() As String
    '    Get
    '        Return _DBColReadConnectionString
    '    End Get
    '    Set(ByVal value As String)

    '        _DBColReadSuccess = False
    '        Try
    '            Dim cn0 As New OdbcConnection
    '            Dim cn1 As New OleDbConnection
    '            Dim cn2 As New SqlConnection

    '            Select Case Me._DBColReadConnectionType
    '                Case DBColReadConnectionConstants.Odbc
    '                    cn0.ConnectionString = value
    '                    cn0.Open()
    '                    _DBColReadConnectionString = value
    '                    cn0.Close()

    '                Case DBColReadConnectionConstants.OleDb
    '                    cn1.ConnectionString = value
    '                    cn1.Open()
    '                    _DBColReadConnectionString = value
    '                    cn1.Close()

    '                Case DBColReadConnectionConstants.Sql
    '                    cn2.ConnectionString = value
    '                    cn2.Open()
    '                    _DBColReadConnectionString = value
    '                    cn2.Close()

    '            End Select

    '            cn0.Dispose()
    '            cn1.Dispose()
    '            cn2.Dispose()

    '            _DBColReadSuccess = True
    '        Catch ex As Exception
    '            MessageBox.Show(ex.Message & " @ DBColReadector.DBColReadConnectionString")
    '            _DBColReadConnectionString = "ERROR"
    '            _DBColReadSuccess = False
    '        End Try

    '    End Set
    'End Property

    '''' <summary>Gets Success of any action in this class</summary>
    '''' <remarks>A messagebox will be displayed when a action is not successfull</remarks>
    '''' <returns>A System.Boolean representing if action successful or not</returns>
    'Public ReadOnly Property DBColReadSuccess() As Boolean
    '    Get
    '        Return _DBColReadSuccess
    '    End Get
    'End Property

    '''' <summary>Reads column from database specified by DBColReadSqlString</summary>
    '''' <remarks>If sql returns more than 1 column, column 0 is returned</remarks>
    'Public Sub DBColReadReadDb()

    '    _DBColReadSuccess = False
    '    Try
    '        '**********************************************************************************************************
    '        'Cancel bindingsource edit mode
    '        'Clear dataset and load dataset from database again
    '        '**********************************************************************************************************

    '        Select Case Me._DBColReadConnectionType
    '            Case DBColReadConnectionConstants.Odbc
    '                Dim con As String = Me._DBColReadConnectionString
    '                Dim com As New OdbcCommand(Me._DBColReadSqlString, New OdbcConnection(con))
    '                com.Connection.Open()
    '                Dim da As OdbcDataReader
    '                Me._DBColReadResultCol.Clear()
    '                da = com.ExecuteReader

    '                While da.Read
    '                    Me._DBColReadResultCol.Add(da(0))
    '                End While

    '                com.Connection.Close()
    '            Case DBColReadConnectionConstants.OleDb
    '                Dim con As String = Me._DBColReadConnectionString
    '                Dim com As New OleDbCommand(Me._DBColReadSqlString, New OleDbConnection(con))
    '                com.Connection.Open()
    '                Dim da As OleDbDataReader
    '                Me._DBColReadResultCol.Clear()
    '                da = com.ExecuteReader

    '                While da.Read
    '                    Me._DBColReadResultCol.Add(da(0))
    '                End While

    '                com.Connection.Close()


    '            Case DBColReadConnectionConstants.Sql
    '                Dim con As String = Me._DBColReadConnectionString
    '                Dim com As New SqlCommand(Me._DBColReadSqlString, New SqlConnection(con))
    '                com.Connection.Open()
    '                Dim da As SqlDataReader
    '                Me._DBColReadResultCol.Clear()
    '                da = com.ExecuteReader
    '                While da.Read
    '                    Me._DBColReadResultCol.Add(da(0))
    '                End While

    '                com.Connection.Close()
    '        End Select





    '        _DBColReadSuccess = True
    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message & " @ DbOneColumnReader.DBColReadReadDb")
    '        _DBColReadSuccess = False
    '    End Try
    'End Sub

    '''' <summary>Gets Result from DBColReadReadDb()</summary>
    '''' <remarks>DBColReadReadDb() must be executed first</remarks>
    '''' <returns>A collection containing data items from first column, from DBColReadReadDb() action</returns>
    'Public ReadOnly Property DBColReadResultCol() As Collection
    '    Get
    '        Return _DBColReadResultCol
    '    End Get
    'End Property
    '%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%%
End Class
