Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsTrailer
#Region "Variable"

    Dim _Pk As Int64
    Dim _Code As String
    Dim _KIRNo As String
    Dim _KIRExpiredDate As DateTime
    Dim _Size As String
    Dim _Description As String
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _Result As Integer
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

    Public Property Code() As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property
    Public Property KIRNo() As String
        Get
            KIRNo = _KIRNo
        End Get
        Set(ByVal value As String)
            _KIRNo = value
        End Set
    End Property
    Public Property KIRExpiredDate() As DateTime
        Get
            KIRExpiredDate = _KIRExpiredDate
        End Get
        Set(ByVal value As DateTime)
            _KIRExpiredDate = value
        End Set
    End Property
    Public Property Size() As String
        Get
            Size = _Size
        End Get
        Set(ByVal value As String)
            _Size = value
        End Set
    End Property
    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property

    Public Property PICBranch() As Int64
        Get
            PICBranch = _PICBranch
        End Get
        Set(ByVal value As Int64)
            _PICBranch = value
        End Set
    End Property

    Public Property PICPosition() As Int64
        Get
            PICPosition = _PICPosition
        End Get
        Set(ByVal value As Int64)
            _PICPosition = value
        End Set
    End Property
    Public Property PICBy() As String
        Get
            PICBy = _PICBy
        End Get
        Set(ByVal value As String)
            _PICBy = value
        End Set
    End Property
    Public Property PICDate() As DateTime
        Get
            PICDate = _PICDate
        End Get
        Set(ByVal value As DateTime)
            _PICDate = value
        End Set
    End Property
    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property

#End Region

#Region "Retrieve"
    Public Function CheckTrailer(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@KIRNo", SqlDbType.VarChar, 50).Value = _KIRNo
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Trailer_Check @KIRNo"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Result = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTrailer(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Trailer_RetrieveAll"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTrailer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Trailer_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Trailer")) Then _Code = SqlDr("Code_Trailer")
                If Not IsDBNull(SqlDr("KIRNo")) Then _KIRNo = SqlDr("KIRNo")
                If Not IsDBNull(SqlDr("KIR_ExpiredDate")) Then _KIRExpiredDate = SqlDr("KIR_ExpiredDate")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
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

#Region "Insert"
    Public Function CreateTrailer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@KIRNo", SqlDbType.VarChar, 50).Value = _KIRNo
            SqlCmd.Parameters.Add("@KIRExpiredDate", SqlDbType.DateTime).Value = _KIRExpiredDate
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Trailer_Insert @Code, @KIRNo, @KIRExpiredDate, @Size, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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

#Region "Edit"
    Public Function EditTrailer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@KIRNo", SqlDbType.VarChar, 50).Value = _KIRNo
            SqlCmd.Parameters.Add("@KIRExpiredDate", SqlDbType.DateTime).Value = _KIRExpiredDate
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Trailer_Edit @Pk, @Code, @KIRNo, @KIRExpiredDate, @Size, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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

#Region "Delete"
    Public Function RemoveTrailer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Trailer_Delete @Pk, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
