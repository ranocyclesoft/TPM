Imports System.Configuration
Imports System.Data.SqlClient

Public Class EndOfMonth

#Region "Variable"
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())

    Dim _Pk As Int64
    Dim _DateCurrent As DateTime
    Dim _DateNext As DateTime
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

    Public Property DateCurrent() As DateTime
        Get
            DateCurrent = _DateCurrent
        End Get
        Set(ByVal value As DateTime)
            _DateCurrent = value
        End Set
    End Property

    Public Property DateNext() As DateTime
        Get
            DateNext = _DateNext
        End Get
        Set(ByVal value As DateTime)
            _DateNext = value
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
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EndOfMonth_Retreive"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_ParameterDepreciation")) Then _Pk = SqlDr("Pk_ParameterDepreciation")
                If Not IsDBNull(SqlDr("Date_ParameterDepreciationCurrent")) Then _DateCurrent = SqlDr("Date_ParameterDepreciationCurrent")
                If Not IsDBNull(SqlDr("Date_ParameterDepreciationNext")) Then _DateNext = SqlDr("Date_ParameterDepreciationNext")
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
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@DateCurrent", SqlDbType.DateTime).Value = _DateCurrent
            SqlCmd.Parameters.Add("@DateNext", SqlDbType.DateTime).Value = _DateNext
            SqlCmd.Parameters.Add("@UpdateBy", SqlDbType.VarChar, 50).Value = _UpdateBy
            SqlCmd.Parameters.Add("@UpdateDate", SqlDbType.DateTime).Value = _UpdateDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EndOfMonth_Update @Pk, @DateCurrent, @DateNext, @UpdateBy, @UpdateDate"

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
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlTransc.Dispose()
            SqlConn.Close()
        End Try

    End Function
#End Region

End Class
