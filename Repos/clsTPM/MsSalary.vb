Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsSalary
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _FkEmployee As Int64
    Dim _DateSalary As DateTime
    Dim _BasicSalary As Decimal
    Dim _MealAllowance As Decimal
    Dim _InsentiveAllowance As Decimal
    Dim _isWeekly As Boolean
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

    Public Property FkEmployee() As Int64
        Get
            FkEmployee = _FkEmployee
        End Get
        Set(ByVal value As Int64)
            _FkEmployee = value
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
    Public Property BasicSalary() As Decimal
        Get
            BasicSalary = _BasicSalary
        End Get
        Set(ByVal value As Decimal)
            _BasicSalary = value
        End Set
    End Property
    Public Property MealAllowance() As Decimal
        Get
            MealAllowance = _MealAllowance
        End Get
        Set(ByVal value As Decimal)
            _MealAllowance = value
        End Set
    End Property
    Public Property InsentiveAllowance() As Decimal
        Get
            InsentiveAllowance = _InsentiveAllowance
        End Get
        Set(ByVal value As Decimal)
            _InsentiveAllowance = value
        End Set
    End Property
    Public Property IsWeekly() As String
        Get
            IsWeekly = _isWeekly
        End Get
        Set(ByVal value As String)
            _isWeekly = value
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
    Public Function CheckSalary(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@DateSalary", SqlDbType.DateTime).Value = _DateSalary
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_Check @FkEmployee, @DateSalary"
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

    Public Function RetrieveSalary(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_RetrieveAll"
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

    Public Function RetrieveSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Salary")) Then _Code = SqlDr("Code_Salary")
                If Not IsDBNull(SqlDr("Fk_Employee")) Then _FkEmployee = SqlDr("Fk_Employee")
                If Not IsDBNull(SqlDr("Date_Salary")) Then _DateSalary = SqlDr("Date_Salary")
                If Not IsDBNull(SqlDr("Basic_Salary")) Then _BasicSalary = SqlDr("Basic_Salary")
                If Not IsDBNull(SqlDr("Meal_Allowance")) Then _MealAllowance = SqlDr("Meal_Allowance")
                If Not IsDBNull(SqlDr("Insentive_Allowance")) Then _InsentiveAllowance = SqlDr("Insentive_Allowance")
                If Not IsDBNull(SqlDr("IsWeekly")) Then _isWeekly = SqlDr("IsWeekly")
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
    Public Function CreateSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@DateSalary", SqlDbType.DateTime).Value = _DateSalary
            SqlCmd.Parameters.Add("@BasicSalary", SqlDbType.Decimal).Value = _BasicSalary
            SqlCmd.Parameters.Add("@MealAllowance", SqlDbType.Decimal).Value = _MealAllowance
            SqlCmd.Parameters.Add("@InsentiveAllowance", SqlDbType.Decimal).Value = _InsentiveAllowance
            SqlCmd.Parameters.Add("@IsWeekly", SqlDbType.Bit).Value = _isWeekly
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_Insert @Code, @FkEmployee, @DateSalary, @BasicSalary, @MealAllowance, @InsentiveAllowance, @IsWeekly, @Description, @PIC, @PICBranch, @PICPosition"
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

#Region "Edit"
    Public Function EditSalary(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@DateSalary", SqlDbType.DateTime).Value = _DateSalary
            SqlCmd.Parameters.Add("@BasicSalary", SqlDbType.Decimal).Value = _BasicSalary
            SqlCmd.Parameters.Add("@MealAllowance", SqlDbType.Decimal).Value = _MealAllowance
            SqlCmd.Parameters.Add("@InsentiveAllowance", SqlDbType.Decimal).Value = _InsentiveAllowance
            SqlCmd.Parameters.Add("@IsWeekly", SqlDbType.Bit).Value = _isWeekly
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Salary_Edit @Pk, @Code, @FkEmployee, @DateSalary, @BasicSalary, @MealAllowance, @InsentiveAllowance, @IsWeekly, @Description, @PIC, @PICBranch, @PICPosition"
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

#Region "Delete"
    Public Function RemoveSalary(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Salary_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
