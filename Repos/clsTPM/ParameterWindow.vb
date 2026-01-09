Imports System.Data.SqlClient

Public Class ParameterWindow
#Region "Variable"
    Dim _TPMConnectionString As String = Configuration.ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString
    Dim _Pk As Int64
    Dim _StartDate As DateTime
    Dim _EndDate As DateTime
    Dim _UpdateBy As String
    Dim _UpdateDate As DateTime
    Dim _Result As String

#End Region
#Region "Property"

    Public Property Pk() As Int64
        Get
            Pk = _Pk
        End Get
        Set(ByVal value As Int64)
            _Pk = value
        End Set
    End Property

    Public Property StartDate() As DateTime
        Get
            StartDate = _StartDate
        End Get
        Set(ByVal value As DateTime)
            _StartDate = value
        End Set
    End Property

    Public Property EndDate() As DateTime
        Get
            EndDate = _EndDate
        End Get
        Set(ByVal value As DateTime)
            _EndDate = value
        End Set
    End Property

    Public Property UpdateBy() As String
        Get
            UpdateBy = _UpdateBy
        End Get
        Set(ByVal value As String)
            _UpdateBy = value
        End Set
    End Property

    Public Property UpdateDate() As DateTime
        Get
            UpdateDate = _UpdateDate
        End Get
        Set(ByVal value As DateTime)
            _UpdateDate = value
        End Set
    End Property

    Public Property Result() As String
        Get
            Result = _Result
        End Get
        Set(ByVal value As String)
            _Result = value
        End Set
    End Property

#End Region
#Region "Retreive"
    Public Function RetreiveDate(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ParameterWindow_Retrieve"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_ParameterWindow")) Then _Pk = SqlDr("Pk_ParameterWindow")
                If Not IsDBNull(SqlDr("StartDate_ParameterWindow")) Then _StartDate = SqlDr("StartDate_ParameterWindow")
                If Not IsDBNull(SqlDr("EndDate_ParameterWindow")) Then _EndDate = SqlDr("EndDate_ParameterWindow")
                If Not IsDBNull(SqlDr("Last_UpdateBy")) Then _UpdateBy = SqlDr("Last_UpdateBy")
                If Not IsDBNull(SqlDr("Last_UpdateDate")) Then _UpdateDate = SqlDr("Last_UpdateDate")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

#End Region

#Region "Edit"
    Public Function EditDate(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(_TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = _EndDate
            SqlCmd.Parameters.Add("@UpdateBy", SqlDbType.VarChar, 50).Value = _UpdateBy
            SqlCmd.Parameters.Add("@UpdateDate", SqlDbType.DateTime).Value = _UpdateDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ParameterWindow_Update @Pk, @StartDate, @EndDate, @UpdateBy, @UpdateDate"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try

    End Function
#End Region
End Class
