Imports System.Data.SqlClient

Public Class SysSystem
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _AlternateType As String
    Dim _AlternateValue As Integer
    Dim _PasswordExpired As Integer
    Dim _MinimumPassword As Integer
    Dim _LockDays As Integer
    Dim _LockInvalid As Integer
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _IsInUsed As Boolean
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
    Public Property AlternateType() As String
        Get
            AlternateType = _AlternateType
        End Get
        Set(ByVal value As String)
            _AlternateType = value
        End Set
    End Property

    Public Property AlternateValue() As Integer
        Get
            AlternateValue = _AlternateValue
        End Get
        Set(ByVal value As Integer)
            _AlternateValue = value
        End Set
    End Property

    Public Property PasswordExpired() As Integer
        Get
            PasswordExpired = _PasswordExpired
        End Get
        Set(ByVal value As Integer)
            _PasswordExpired = value
        End Set
    End Property

    Public Property MinimumPassword() As Integer
        Get
            MinimumPassword = _MinimumPassword
        End Get
        Set(ByVal value As Integer)
            _MinimumPassword = value
        End Set
    End Property

    Public Property LockDays() As Integer
        Get
            LockDays = _LockDays
        End Get
        Set(ByVal value As Integer)
            _LockDays = value
        End Set
    End Property

    Public Property LockInvalid() As Integer
        Get
            LockInvalid = _LockInvalid
        End Get
        Set(ByVal value As Integer)
            _LockInvalid = value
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

    Public Property SearchTerm() As String
        Get
            SearchTerm = _SearchTerm
        End Get
        Set(ByVal value As String)
            _SearchTerm = value
        End Set
    End Property

    Public Property CurrentPage() As Integer
        Get
            CurrentPage = _CurrentPage
        End Get
        Set(ByVal value As Integer)
            _CurrentPage = value
        End Set
    End Property

    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property
#End Region

#Region "Retrieve"
    Public Function RetrieveAlternate(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Alternate_Retrieve"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Type_Alternate")) Then _AlternateType = SqlDr("Type_Alternate")
                If Not IsDBNull(SqlDr("Value_Alternate")) Then _AlternateValue = SqlDr("Value_Alternate")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Login_Retrieve"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("ExpiredPeriod_Login")) Then _PasswordExpired = SqlDr("ExpiredPeriod_Login")
                If Not IsDBNull(SqlDr("MinimumLength_Login")) Then _MinimumPassword = SqlDr("MinimumLength_Login")
                If Not IsDBNull(SqlDr("LockDays_Login")) Then _LockDays = SqlDr("LockDays_Login")
                If Not IsDBNull(SqlDr("LockInvalid_Login")) Then _LockInvalid = SqlDr("LockInvalid_Login")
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
    Public Function EditAlternate(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 10).Value = _AlternateType
            SqlCmd.Parameters.Add("@Value", SqlDbType.Int).Value = _AlternateValue
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Alternate_Edit @Type, @Value"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Expired", SqlDbType.Int).Value = _PasswordExpired
            SqlCmd.Parameters.Add("@MinimumLength", SqlDbType.Int).Value = _MinimumPassword
            SqlCmd.Parameters.Add("@LockDays", SqlDbType.Int).Value = _LockDays
            SqlCmd.Parameters.Add("@LockInvalid", SqlDbType.Int).Value = _LockInvalid
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Login_Edit @Expired, @MinimumLength, @LockDays, @LockInvalid"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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
