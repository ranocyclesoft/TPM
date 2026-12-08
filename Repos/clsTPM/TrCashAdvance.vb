Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrCashAdvance
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _DateCashAdvance As DateTime
    Dim _FkEmployee As Int64
    Dim _Garasi As String
    Dim _TotalCashAdvance As Decimal
    Dim _TypePayment As String
    Dim _TypeInstalment As String
    Dim _InstallmentAmount As Decimal
    Dim _Status As String
    Dim _isPaidOff As Boolean

    Dim _StartDate As DateTime
    Dim _FinishDate As DateTime
    Dim _EmployeeSearch As String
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
    Public Property DateCashAdvance() As DateTime
        Get
            DateCashAdvance = _DateCashAdvance
        End Get
        Set(ByVal value As DateTime)
            _DateCashAdvance = value
        End Set
    End Property
    Public Property FkEmployee() As Int64
        Get
            FkEmployee = _FkEmployee
        End Get
        Set(ByVal value As Int64)
            _FkEmployee = value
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
    Public Property TotalCashAdvance() As Decimal
        Get
            TotalCashAdvance = _TotalCashAdvance
        End Get
        Set(ByVal value As Decimal)
            _TotalCashAdvance = value
        End Set
    End Property
    Public Property InstallmentAmount() As Decimal
        Get
            InstallmentAmount = _InstallmentAmount
        End Get
        Set(ByVal value As Decimal)
            _InstallmentAmount = value
        End Set
    End Property
    Public Property TypePayment() As String
        Get
            TypePayment = _TypePayment
        End Get
        Set(ByVal value As String)
            _TypePayment = value
        End Set
    End Property
    Public Property TypeInstalment() As String
        Get
            TypeInstalment = _TypeInstalment
        End Get
        Set(ByVal value As String)
            _TypeInstalment = value
        End Set
    End Property
    Public Property isPaidOff() As Boolean
        Get
            isPaidOff = _isPaidOff
        End Get
        Set(ByVal value As Boolean)
            _isPaidOff = value
        End Set
    End Property
    Public Property Status() As String
        Get
            Status = _Status
        End Get
        Set(ByVal value As String)
            _Status = value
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
    Public Property EmployeeSearch() As String
        Get
            EmployeeSearch = _EmployeeSearch
        End Get
        Set(ByVal value As String)
            _EmployeeSearch = value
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
    Public Function CheckCashAdvance(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvance_Check @FkEmployee"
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
    Public Function RetrieveCashAdvance(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            'SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 10).Value = _GarasiSearch
            'SqlCmd.Parameters.Add("@Employee", SqlDbType.VarChar, 50).Value = _EmployeeSearch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvance_RetrieveAll @StartDate, @FinishDate"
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
    Public Function RetrieveCashAdvance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvance_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Date_CashAdvance")) Then _DateCashAdvance = SqlDr("Date_CashAdvance")
                If Not IsDBNull(SqlDr("Fk_Employee")) Then _FkEmployee = SqlDr("Fk_Employee")
                If Not IsDBNull(SqlDr("Garasi")) Then _Garasi = SqlDr("Garasi")
                If Not IsDBNull(SqlDr("Total_CashAdvance")) Then _TotalCashAdvance = SqlDr("Total_CashAdvance")
                If Not IsDBNull(SqlDr("Type_Payment")) Then _TypePayment = SqlDr("Type_Payment")
                If Not IsDBNull(SqlDr("Type_Instalment")) Then _TypeInstalment = SqlDr("Type_Instalment")
                If Not IsDBNull(SqlDr("Installment_Amount")) Then _InstallmentAmount = SqlDr("Installment_Amount")
                If Not IsDBNull(SqlDr("Status")) Then _Status = SqlDr("Status")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveCashAdvanceInstallment(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCashAdvance", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceInstallment_Retrieve @FkCashAdvance"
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
#End Region

#Region "Insert"
    Public Function CreateCashAdvance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@DateCashAdvance", SqlDbType.DateTime).Value = _DateCashAdvance
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 5).Value = _Garasi
            SqlCmd.Parameters.Add("@TotalCashAdvance", SqlDbType.Decimal).Value = _TotalCashAdvance
            SqlCmd.Parameters.Add("@TypePayment", SqlDbType.VarChar, 20).Value = _TypePayment
            SqlCmd.Parameters.Add("@TypeInstalment", SqlDbType.VarChar, 20).Value = _TypeInstalment
            SqlCmd.Parameters.Add("@InstallmentAmount", SqlDbType.Decimal).Value = _InstallmentAmount

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvance_Insert @Code, @DateCashAdvance, @Garasi, @FkEmployee, @TotalCashAdvance, @TypePayment, @TypeInstalment, @InstallmentAmount, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditCashAdvance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@DateCashAdvance", SqlDbType.DateTime).Value = _DateCashAdvance
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 5).Value = _Garasi
            SqlCmd.Parameters.Add("@TotalCashAdvance", SqlDbType.Decimal).Value = _TotalCashAdvance
            SqlCmd.Parameters.Add("@TypePayment", SqlDbType.VarChar, 20).Value = _TypePayment
            SqlCmd.Parameters.Add("@TypeInstalment", SqlDbType.VarChar, 20).Value = _TypeInstalment
            SqlCmd.Parameters.Add("@InstallmentAmount", SqlDbType.Decimal).Value = _InstallmentAmount
            SqlCmd.Parameters.Add("@isPaidOff", SqlDbType.Bit).Value = _isPaidOff


            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvance_Edit @Pk, @DateCashAdvance, @Garasi, @FkEmployee, @TotalCashAdvance, @TypePayment, @TypeInstalment, @InstallmentAmount, @isPaidOff, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveCashAdvance(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CashAdvance_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
