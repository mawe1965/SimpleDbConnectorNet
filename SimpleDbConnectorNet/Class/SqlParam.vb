Imports System
Imports System.Data


''' <summary>
''' Creates a Sql Parameter which can be used when setting up SQL queries
''' </summary>
''' <remarks></remarks>
Public Class SqlParam
    ''' <summary>
    ''' Field name (For example: 'Description')
    ''' </summary>
    ''' <remarks></remarks>
    Private _FieldName As String
    Public ReadOnly Property FieldName() As String
        Get
            Return _FieldName
        End Get
    End Property

    ''' <summary>
    ''' SQL data type of parameter.
    ''' </summary>
    ''' <remarks></remarks>
    Private _SqlDbType As SqlDbType
    Public ReadOnly Property SqlDbType() As SqlDbType
        Get
            Return _SqlDbType
        End Get
    End Property

    ''' <summary>
    ''' Field Size (for example: 10)
    ''' </summary>
    ''' <remarks></remarks>
    Private _FieldSize As Integer
    Public ReadOnly Property FieldSize() As Integer
        Get
            Return _FieldSize
        End Get
    End Property

    ''' <summary>
    ''' Field value (for example: 'Hello World')
    ''' </summary>
    ''' <remarks></remarks>
    Private _FieldValue As Object
    Public ReadOnly Property FieldValue() As Object
        Get
            Return _FieldValue
        End Get
    End Property

    ''' <summary>
    ''' Creates a Sql Parameter which can be used when setting up SQl queries
    ''' </summary>
    ''' <param name="FieldName">Name of parameter. (for example '@msg')</param>
    ''' <param name="SqlDbType">One of the System.Data.SqlDbType values.</param>
    ''' <param name="Fieldvalue">Value of parameter. (for example "Hello World" or date object)</param>
    ''' <param name="FieldSize">Size of field. (See definition database table)</param>
    ''' <remarks></remarks>
    Public Sub New(FieldName As String, SqlDbType As SqlDbType, FieldValue As Object, Optional ByVal FieldSize As Integer = 0)
        _FieldName = "@" & FieldName
        _SqlDbType = SqlDbType
        _FieldValue = FieldValue

        If FieldSize <> 0 Then
            _FieldSize = FieldSize
        End If

    End Sub
End Class
