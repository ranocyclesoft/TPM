Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrDriverSalary
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _DateSalary As DateTime
    Dim _FkDriver As Int64
    Dim _Garasi As String
    Dim _BasicSalary As Decimal
    Dim _LUJ As Decimal
    Dim _SJA As Decimal
    Dim _PU As Decimal
    Dim _PGB As Decimal
    Dim _BPJSKetenagakerjaan As Decimal
    Dim _BPJSKesehatan As Decimal
    Dim _TotalSalary As Decimal

    Dim _StartDate As DateTime
    Dim _FinishDate As DateTime
    Dim _DriverSearch As String
    Dim _GarasiSearch As String

    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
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
    Public Property DateSalary() As DateTime
        Get
            DateSalary = _DateSalary
        End Get
        Set(ByVal value As DateTime)
            _DateSalary = value
        End Set
    End Property
    Public Property FkDriver() As Int64
        Get
            FkDriver = _FkDriver
        End Get
        Set(ByVal value As Int64)
            _FkDriver = value
        End Set
    End Property
    Public Property Garasi() As String
        Get
            Garasi = _Garasi
        End Get
        Set(ByVal value As String)
            _Garasi = value
        End Set
    End Property
    Public Property BasicSalary() As Decimal
        Get
            BasicSalary = _BasicSalary
        End Get
        Set(ByVal value As Decimal)
            _BasicSalary = value
        End Set
    End Property
    Public Property LUJ() As Decimal
        Get
            LUJ = _LUJ
        End Get
        Set(ByVal value As Decimal)
            _LUJ = value
        End Set
    End Property
    Public Property SJA() As Decimal
        Get
            SJA = _SJA
        End Get
        Set(ByVal value As Decimal)
            _SJA = value
        End Set
    End Property
    Public Property PU() As Decimal
        Get
            PU = _PU
        End Get
        Set(ByVal value As Decimal)
            _PU = value
        End Set
    End Property
    Public Property PGB() As Decimal
        Get
            PGB = _PGB
        End Get
        Set(ByVal value As Decimal)
            _PGB = value
        End Set
    End Property
    Public Property BPJSKetenagakerjaan() As Decimal
        Get
            BPJSKetenagakerjaan = _BPJSKetenagakerjaan
        End Get
        Set(ByVal value As Decimal)
            _BPJSKetenagakerjaan = value
        End Set
    End Property
    Public Property BPJSKesehatan() As Decimal
        Get
            BPJSKesehatan = _BPJSKesehatan
        End Get
        Set(ByVal value As Decimal)
            _BPJSKesehatan = value
        End Set
    End Property
    Public Property TotalSalary() As Decimal
        Get
            TotalSalary = _TotalSalary
        End Get
        Set(ByVal value As Decimal)
            _TotalSalary = value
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
    Public Property FinishDate() As DateTime
        Get
            FinishDate = _FinishDate
        End Get
        Set(ByVal value As DateTime)
            _FinishDate = value
        End Set
    End Property
    Public Property DriverSearch() As String
        Get
            DriverSearch = _DriverSearch
        End Get
        Set(ByVal value As String)
            _DriverSearch = value
        End Set
    End Property
    Public Property GarasiSearch() As String
        Get
            GarasiSearch = _GarasiSearch
        End Get
        Set(ByVal value As String)
            _GarasiSearch = value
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

    Public Property Result() As Int64
        Get
            Result = _Result
        End Get
        Set(ByVal value As Int64)
            _Result = value
        End Set
    End Property

#End Region

#Region "Retrieve"
    Public Function RetrieveDriverSalary(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 20).Value = _GarasiSearch
            SqlCmd.Parameters.Add("@Driver", SqlDbType.VarChar, 50).Value = _DriverSearch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DriverSalary_RetrieveAll @StartDate, @FinishDate, @Garasi, @Driver"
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
    Public Function RetrieveDriverSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DriverSalary_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Date_DriverSalary")) Then _DateSalary = SqlDr("Date_DriverSalary")
                If Not IsDBNull(SqlDr("Fk_Driver")) Then _FkDriver = SqlDr("Fk_Driver")
                If Not IsDBNull(SqlDr("Garasi")) Then _Garasi = SqlDr("Garasi")
                If Not IsDBNull(SqlDr("Basic_Salary")) Then _BasicSalary = SqlDr("Basic_Salary")
                If Not IsDBNull(SqlDr("LUJ")) Then _LUJ = SqlDr("LUJ")
                If Not IsDBNull(SqlDr("SJA")) Then _SJA = SqlDr("SJA")
                If Not IsDBNull(SqlDr("PU")) Then _PU = SqlDr("PU")
                If Not IsDBNull(SqlDr("PGB")) Then _PGB = SqlDr("PGB")
                If Not IsDBNull(SqlDr("BPJS_Kesehatan")) Then _BPJSKesehatan = SqlDr("BPJS_Kesehatan")
                If Not IsDBNull(SqlDr("BPJS_Ketenagakerjaan")) Then _BPJSKetenagakerjaan = SqlDr("BPJS_Ketenagakerjaan")
                If Not IsDBNull(SqlDr("Total_Salary")) Then _TotalSalary = SqlDr("Total_Salary")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveDriverSalaryLUJ_SJA_PU_PGB(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DriverSalaryRetrieve_LUJ_SJA_PU_PGB"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("SJA")) Then _SJA = SqlDr("SJA")
                If Not IsDBNull(SqlDr("PU")) Then _PU = SqlDr("PU")
                If Not IsDBNull(SqlDr("PGB")) Then _PGB = SqlDr("PGB")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSalaryOrderDriver(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            SqlCmd.CommandText = "SalaryOrderDriver_RetrieveByFkDriver @FkDriver"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("BasicSalary")) Then _BasicSalary = SqlDr("BasicSalary")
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
    Public Function CreateDriverSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@DateDriver", SqlDbType.DateTime).Value = _DateSalary
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 5).Value = _Garasi
            SqlCmd.Parameters.Add("@BasicSalary", SqlDbType.Decimal).Value = _BasicSalary

            SqlCmd.Parameters.Add("@LUJ", SqlDbType.Decimal).Value = _LUJ
            SqlCmd.Parameters.Add("@SJA", SqlDbType.Decimal).Value = _SJA
            SqlCmd.Parameters.Add("@PU", SqlDbType.Decimal).Value = _PU
            SqlCmd.Parameters.Add("@PGB", SqlDbType.Decimal).Value = _PGB
            SqlCmd.Parameters.Add("@BPJSKesehatan", SqlDbType.Decimal).Value = _BPJSKesehatan
            SqlCmd.Parameters.Add("@BPJSKetenagakerjaan", SqlDbType.Decimal).Value = _BPJSKetenagakerjaan
            SqlCmd.Parameters.Add("@TotalSalary", SqlDbType.Decimal).Value = _TotalSalary

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DriverSalary_Insert @Code, @DateDriver, @FkDriver, @Garasi, @BasicSalary, @LUJ, @SJA, @PU, @PGB, @BPJSKesehatan, @BPJSKetenagakerjaan, @TotalSalary, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditDriverSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@DateDriver", SqlDbType.DateTime).Value = _DateSalary
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 5).Value = _Garasi
            SqlCmd.Parameters.Add("@BasicSalary", SqlDbType.Decimal).Value = _BasicSalary

            SqlCmd.Parameters.Add("@LUJ", SqlDbType.Decimal).Value = _LUJ
            SqlCmd.Parameters.Add("@SJA", SqlDbType.Decimal).Value = _SJA
            SqlCmd.Parameters.Add("@PU", SqlDbType.Decimal).Value = _PU
            SqlCmd.Parameters.Add("@PGB", SqlDbType.Decimal).Value = _PGB
            SqlCmd.Parameters.Add("@BPJSKesehatan", SqlDbType.Decimal).Value = _BPJSKesehatan
            SqlCmd.Parameters.Add("@BPJSKetenagakerjaan", SqlDbType.Decimal).Value = _BPJSKetenagakerjaan
            SqlCmd.Parameters.Add("@TotalSalary", SqlDbType.Decimal).Value = _TotalSalary

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DriverSalary_Edit @Pk, @DateDriver, @FkDriver, @Garasi, @BasicSalary, @LUJ, @SJA, @PU, @PGB, @BPJSKesehatan, @BPJSKetenagakerjaan, @TotalSalary,@PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveDriverSalary(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "DriverSalary_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
