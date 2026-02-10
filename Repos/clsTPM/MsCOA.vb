Imports System.Configuration
Imports System.Data.SqlClient
Public Class MsCOA
#Region "Variable"

    Dim _Pk As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _MasterCode As String
    Dim _COALevel As Int64
    Dim _COAType As Int64
    Dim _COAReport As Int64
    Dim _COAPosition As String
    Dim _COADebet As Decimal
    Dim _COACredit As Decimal
    Dim _PICBy As String
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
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

    Public Property Name() As String
        Get
            Name = _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property MasterCode() As String
        Get
            MasterCode = _MasterCode
        End Get
        Set(ByVal value As String)
            _MasterCode = value
        End Set
    End Property

    Public Property COALevel() As Int64
        Get
            COALevel = _COALevel
        End Get
        Set(ByVal value As Int64)
            _COALevel = value
        End Set
    End Property

    Public Property COAType() As Int64
        Get
            COAType = _COAType
        End Get
        Set(ByVal value As Int64)
            _COAType = value
        End Set
    End Property

    Public Property COAReport() As Int64
        Get
            COAReport = _COAReport
        End Get
        Set(ByVal value As Int64)
            _COAReport = value
        End Set
    End Property
    Public Property COAPosition() As String
        Get
            COAPosition = _COAPosition
        End Get
        Set(ByVal value As String)
            _COAPosition = value
        End Set
    End Property

    Public Property COADebit() As Int64
        Get
            COADebit = _COADebet
        End Get
        Set(ByVal value As Int64)
            _COADebet = value
        End Set
    End Property
    Public Property COACredit() As Int64
        Get
            COACredit = _COACredit
        End Get
        Set(ByVal value As Int64)
            _COACredit = value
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
    Public Property PICDate() As DateTime
        Get
            PICDate = _PICDate
        End Get
        Set(ByVal value As DateTime)
            _PICDate = value
        End Set
    End Property

    Public Property SearchCount() As Integer
        Get
            SearchCount = _SearchCount
        End Get
        Set(ByVal value As Integer)
            _SearchCount = value
        End Set
    End Property

    Public Property strSearch1() As String
        Get
            strSearch1 = _strSearch1
        End Get
        Set(ByVal value As String)
            _strSearch1 = value
        End Set
    End Property

    Public Property strSearch2() As String
        Get
            strSearch2 = _strSearch2
        End Get
        Set(ByVal value As String)
            _strSearch2 = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property
#End Region

#Region "Retrieve"
    Public Function CheckCOA(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COA_Check @Code"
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

    Public Function RetrieveCOA(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COA_RetrieveAll"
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

    Public Function RetrieveCOA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COA_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_COA")) Then _Code = SqlDr("Code_COA")
                If Not IsDBNull(SqlDr("Name_COA")) Then _Name = SqlDr("Name_COA")
                If Not IsDBNull(SqlDr("MAsterCode_COA")) Then _MasterCode = SqlDr("MAsterCode_COA")
                If Not IsDBNull(SqlDr("Level_COA")) Then _COALevel = SqlDr("Level_COA")
                If Not IsDBNull(SqlDr("Type_COA")) Then _COAType = SqlDr("Type_COA")
                If Not IsDBNull(SqlDr("Report_COA")) Then _COAReport = SqlDr("Report_COA")
                If Not IsDBNull(SqlDr("Position_COA")) Then _COAPosition = SqlDr("Position_COA")
                If Not IsDBNull(SqlDr("Debet_COA")) Then _COADebet = SqlDr("Debet_COA")
                If Not IsDBNull(SqlDr("Credit_COA")) Then _COACredit = SqlDr("Credit_COA")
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
    Public Function CreateCOA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@MasterCode", SqlDbType.VarChar, 10).Value = _MasterCode
            SqlCmd.Parameters.Add("@Level", SqlDbType.Int).Value = _COALevel
            SqlCmd.Parameters.Add("@Type", SqlDbType.Int).Value = _COAType
            SqlCmd.Parameters.Add("@Report", SqlDbType.Int).Value = _COAReport
            SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _COAPosition
            SqlCmd.Parameters.Add("@Debet", SqlDbType.Float).Value = _COADebet
            SqlCmd.Parameters.Add("@Credit", SqlDbType.Float).Value = _COACredit
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COA_Insert @Code, @Name, @MasterCode, @Level, @Type, @Report, @Position, @Debet, @Credit, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditCOA(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 10).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@MasterCode", SqlDbType.VarChar, 10).Value = _MasterCode
            SqlCmd.Parameters.Add("@Level", SqlDbType.Int).Value = _COALevel
            SqlCmd.Parameters.Add("@Type", SqlDbType.Int).Value = _COAType
            SqlCmd.Parameters.Add("@Report", SqlDbType.Int).Value = _COAReport
            SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 10).Value = _COAPosition
            SqlCmd.Parameters.Add("@Debet", SqlDbType.Float).Value = _COADebet
            SqlCmd.Parameters.Add("@Credit", SqlDbType.Float).Value = _COACredit
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "COA_Edit @Pk, @Code, @Name, @MasterCode, @Level, @Type, @Report, @Position, @Debet, @Credit, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveCOA(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "COA_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
