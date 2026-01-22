Imports System
Imports System.Data
Imports System.Data.Odbc
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Data.OleDb
Imports System.Windows.Forms
Imports Weers.Maarten.DbTools

Public Class DbExecuteSQL
    Private _Success As Boolean
    Private _SqlString As String
    Private _ConnectionString As String
    Private _ConnectionType As Integer
    Private _NumberOfRowsAffected As Integer

    ''' <summary>Sets or Gets the connection type to be used for the database connection</summary>
    ''' <remarks>A valid connection enum has to be set before the ExecuteSql()</remarks>
    ''' <returns>A DbExecuteSQL.ConnectionConstants representing the connection type Enum</returns>
    Public Property ConnectionType() As Enums.ConnectionConstants
        Get
            Return _ConnectionType
        End Get
        Set(ByVal value As Enums.ConnectionConstants)
            _ConnectionType = value
        End Set
    End Property

    ''' <summary>Sets or Gets a string containing a SQL statement to Execute</summary>
    ''' <remarks>A valid SQL string has to be set before the ExecuteSql() is executed</remarks>
    ''' <returns>A System.String representing a SQL statement</returns>
    Public Property SqlString() As String
        Get
            Return Me._SqlString
        End Get
        Set(ByVal value As String)
            If value <> "" And Len(value) > 10 Then
                Me._SqlString = value
            Else
                MessageBox.Show("SQL string not valid" & " @ DBExecuteector.SqlString")
                Me._SqlString = "ERROR"
            End If

        End Set
    End Property

    ''' <summary>Sets or Gets a string containing OLEDB, SQL or ODBC connection information</summary>
    ''' <remarks>A valid connection string has to be set before the ExecuteSql()</remarks>
    ''' <returns>A System.String representing the OLEDB, SQL or ODBC connection string</returns>
    Public Property ConnectionString() As String
        Get
            Return _ConnectionString
        End Get
        Set(ByVal value As String)

            Me._Success = False
            Try
                Dim cn0 As New OdbcConnection
                Dim cn1 As New OleDbConnection
                Dim cn2 As New SqlConnection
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
                End Select

                cn0.Dispose()
                cn1.Dispose()
                cn2.Dispose()
                cn4.Dispose()

                Me._Success = True
            Catch ex As Exception
                MessageBox.Show(ex.Message)
                _ConnectionString = "ERROR"
                Me._Success = False
            End Try

        End Set
    End Property

    ''' <summary>Gets Success of any action in this class</summary>
    ''' <remarks>A message box will be displayed when a action is not successful</remarks>
    ''' <returns>A System.Boolean representing if action successful or not</returns>
    Public ReadOnly Property Success() As Boolean
        Get
            Return Me._Success
        End Get
    End Property

    ''' <summary>
    ''' Returns the number of rows that were affected by the ExecuteSql sub
    ''' </summary>
    ''' <value>-1 = not executed</value>
    ''' <returns>Integer</returns>
    ''' <remarks></remarks>
    Public ReadOnly Property NumberOfRowsAffected() As Integer
        Get
            Return Me._NumberOfRowsAffected
        End Get
    End Property


    ''' <summary>
    ''' Executes action against database, specified by SqlString and optional parameters
    ''' </summary>
    ''' <param name="ParamCollection">Collection with 2 fields array. Array(1) must be same type as db filed type.</param>
    ''' <remarks>Sql statement can not return data</remarks>
    Public Sub ExecuteSql(Optional ByVal ParamCollection As Collection = Nothing)
        Me._NumberOfRowsAffected = -1
        Me._Success = False
        Try  'execute sql command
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
                    Me._NumberOfRowsAffected = com.ExecuteNonQuery()
                    com.Connection.Close()
                Case Enums.ConnectionConstants.OleDb
                    Dim con As String = Me._ConnectionString
                    Dim com As New OleDbCommand(Me._SqlString, New OleDbConnection(con))
                    Dim par As New System.Data.OleDb.OleDbParameter

                    If ParamCollection IsNot Nothing Then
                        For Each Param As OleDbParameter In ParamCollection
                            com.Parameters.Add(Param)
                        Next
                    End If

                    com.Connection.Open()
                    Me._NumberOfRowsAffected = com.ExecuteNonQuery()
                    com.Connection.Close()
                Case Enums.ConnectionConstants.Sql
                    Dim con As String = Me._ConnectionString
                    Dim com As New SqlCommand(Me._SqlString, New SqlConnection(con))

                    If ParamCollection IsNot Nothing Then
                        For Each Param As SqlParameter In ParamCollection
                            com.Parameters.Add(Param)
                        Next
                    End If

                    com.Connection.Open()
                    Me._NumberOfRowsAffected = com.ExecuteNonQuery()
                    com.Connection.Close()
                Case Enums.ConnectionConstants.Sqlite
                    Dim con As String = Me._ConnectionString
                    Dim com As New SQLiteCommand(Me._SqlString, New SQLiteConnection(con))

                    If ParamCollection IsNot Nothing Then
                        Dim ParamSqlite As New SQLiteParameter

                        'For Each Param As String() In ParamCollection
                        For Each Param In ParamCollection
                            com.Parameters.AddWithValue(Param(0), Param(1))
                        Next
                    End If

                    com.Connection.Open()
                    Me._NumberOfRowsAffected = com.ExecuteNonQuery()
                    com.Connection.Close()
            End Select

            Me.ToString()
            Me._Success = True
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Me._Success = False
            Me._NumberOfRowsAffected = -1
        End Try
    End Sub

End Class
