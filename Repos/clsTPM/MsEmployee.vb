Imports System.Configuration
Imports System.Data.SqlClient


Public Class MsEmployee
#Region "Variable"

    Dim _Pk As Int64
    Dim _Code As String
    Dim _NIK As String
    Dim _NameEmployee As String
    Dim _NickName As String
    Dim _DateofBirth As DateTime
    Dim _Address As String
    Dim _CompanyCode As String
    Dim _Garasi As String
    Dim _BPJSTKNo As String

    Dim _FkPosition As Int64
    Dim _FkBranch As Int64
    Dim _FkBank As Int64
    Dim _AccNo As String
    Dim _MobilePhone As String
    Dim _LimitCashReceipt As Decimal
    Dim _VehiclePlate As String
    Dim _VehicleType As String
    Dim _CashAdvanceType As String
    Dim _Status As String
    Dim _InstallmentType As String
    Dim _isDummy As Boolean
    Dim _dtDetail As DataTable
    Dim _CashAdvanceLimit As Decimal

    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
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
    Public Property NIK() As String
        Get
            NIK = _NIK
        End Get
        Set(ByVal value As String)
            _NIK = value
        End Set
    End Property
    Public Property NickName() As String
        Get
            NickName = _NickName
        End Get
        Set(ByVal value As String)
            _NickName = value
        End Set
    End Property

    Public Property DateofBirth() As DateTime
        Get
            DateofBirth = _DateofBirth
        End Get
        Set(ByVal value As DateTime)
            _DateofBirth = value
        End Set
    End Property

    Public Property Address() As String
        Get
            Address = _Address
        End Get
        Set(ByVal value As String)
            _Address = value
        End Set
    End Property
    Public Property NameEmployee() As String
        Get
            NameEmployee = _NameEmployee
        End Get
        Set(ByVal value As String)
            _NameEmployee = value
        End Set
    End Property
    Public Property CompanyCode() As String
        Get
            CompanyCode = _CompanyCode
        End Get
        Set(ByVal value As String)
            _CompanyCode = value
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
    Public Property BPJSTKNo() As String
        Get
            BPJSTKNo = _BPJSTKNo
        End Get
        Set(ByVal value As String)
            _BPJSTKNo = value
        End Set
    End Property
    Public Property FkPosition() As Int64
        Get
            FkPosition = _FkPosition
        End Get
        Set(ByVal value As Int64)
            _FkPosition = value
        End Set
    End Property

    Public Property FkBranch() As Int64
        Get
            FkBranch = _FkBranch
        End Get
        Set(ByVal value As Int64)
            _FkBranch = value
        End Set
    End Property
    Public Property FkBank() As String
        Get
            FkBank = _FkBank
        End Get
        Set(ByVal value As String)
            _FkBank = value
        End Set
    End Property
    Public Property AccNo() As String
        Get
            AccNo = _AccNo
        End Get
        Set(ByVal value As String)
            _AccNo = value
        End Set
    End Property
    Public Property LimitCashReceipt() As Decimal
        Get
            LimitCashReceipt = _LimitCashReceipt
        End Get
        Set(ByVal value As Decimal)
            _LimitCashReceipt = value
        End Set
    End Property

    Public Property VehiclePlate() As String
        Get
            VehiclePlate = _VehiclePlate
        End Get
        Set(ByVal value As String)
            _VehiclePlate = value
        End Set
    End Property

    Public Property MobilePhone() As String
        Get
            MobilePhone = _MobilePhone
        End Get
        Set(ByVal value As String)
            _MobilePhone = value
        End Set
    End Property
    Public Property VehicleType() As String
        Get
            VehicleType = _VehicleType
        End Get
        Set(ByVal value As String)
            _VehicleType = value
        End Set
    End Property
    Public Property CashAdvanceType() As String
        Get
            CashAdvanceType = _CashAdvanceType
        End Get
        Set(ByVal value As String)
            _CashAdvanceType = value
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
    Public Property InstallmentType() As String
        Get
            InstallmentType = _InstallmentType
        End Get
        Set(ByVal value As String)
            _InstallmentType = value
        End Set
    End Property
    Public Property isDummy() As String
        Get
            isDummy = _isDummy
        End Get
        Set(ByVal value As String)
            _isDummy = value
        End Set
    End Property
    Public Property CashAdvanceLimit() As Decimal
        Get
            CashAdvanceLimit = _CashAdvanceLimit
        End Get
        Set(ByVal value As Decimal)
            _CashAdvanceLimit = value
        End Set
    End Property

    Public Property dtDetail() As DataTable
        Get
            dtDetail = _dtDetail
        End Get
        Set(ByVal value As DataTable)
            _dtDetail = value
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

    Public Property isActive() As Boolean
        Get
            isActive = _isActive
        End Get
        Set(ByVal value As Boolean)
            _isActive = value
        End Set
    End Property
    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property

#End Region

#Region "Retrieve"

    Public Function CheckEmployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_Check @Code"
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
    Public Function RetrieveEmployee(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveAll"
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
    Public Function RetrieveEmployeePK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Employee")) Then _Code = SqlDr("Code_Employee")
                If Not IsDBNull(SqlDr("NIK")) Then _NIK = SqlDr("NIK")
                If Not IsDBNull(SqlDr("Name_Employee")) Then _NameEmployee = SqlDr("Name_Employee")
                If Not IsDBNull(SqlDr("NickName")) Then _NickName = SqlDr("NickName")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("DateofBirth")) Then _DateofBirth = SqlDr("DateofBirth")
                If Not IsDBNull(SqlDr("Address")) Then _Address = SqlDr("Address")
                If Not IsDBNull(SqlDr("CompanyCode")) Then _CompanyCode = SqlDr("CompanyCode")
                If Not IsDBNull(SqlDr("Garasi")) Then _Garasi = SqlDr("Garasi")
                If Not IsDBNull(SqlDr("BPJSTKNo")) Then _BPJSTKNo = SqlDr("BPJSTKNo")
                If Not IsDBNull(SqlDr("Fk_Position")) Then _FkPosition = SqlDr("Fk_Position")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Bank")) Then _FkBank = SqlDr("Fk_Bank")
                If Not IsDBNull(SqlDr("AccNo")) Then _AccNo = SqlDr("AccNo")
                If Not IsDBNull(SqlDr("MobilePhone")) Then _MobilePhone = SqlDr("MobilePhone")
                If Not IsDBNull(SqlDr("LimitCashReceipt")) Then _LimitCashReceipt = SqlDr("LimitCashReceipt")
                If Not IsDBNull(SqlDr("VehiclePlate")) Then _VehiclePlate = SqlDr("VehiclePlate")
                If Not IsDBNull(SqlDr("VehicleType")) Then _VehicleType = SqlDr("VehicleType")
                If Not IsDBNull(SqlDr("CashAdvance_Type")) Then _CashAdvanceType = SqlDr("CashAdvance_Type")
                If Not IsDBNull(SqlDr("Status")) Then _Status = SqlDr("Status")
                If Not IsDBNull(SqlDr("Installment_Type")) Then _InstallmentType = SqlDr("Installment_Type")
                If Not IsDBNull(SqlDr("isDummy")) Then _isDummy = SqlDr("isDummy")
                If Not IsDBNull(SqlDr("LimitCashReceipt")) Then _CashAdvanceLimit = SqlDr("LimitCashReceipt")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePettyCashDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePettyCashDetail_Retrieve @FkEmployee"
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
    Public Function CreateEmployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code_Employee", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@NIK", SqlDbType.VarChar, 16).Value = _NIK
            SqlCmd.Parameters.Add("@Name_Employee", SqlDbType.VarChar, 50).Value = _NameEmployee
            SqlCmd.Parameters.Add("@NickName", SqlDbType.VarChar, 20).Value = _NickName
            SqlCmd.Parameters.Add("@DateofBirth", SqlDbType.DateTime, 100).Value = _DateofBirth

            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@CompanyCode", SqlDbType.VarChar, 5).Value = _CompanyCode
            SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 5).Value = _Garasi
            SqlCmd.Parameters.Add("@BPJSTKNo", SqlDbType.VarChar, 11).Value = _BPJSTKNo
            SqlCmd.Parameters.Add("@Fk_Position", SqlDbType.BigInt).Value = _FkPosition
            SqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.BigInt).Value = _FkBranch

            SqlCmd.Parameters.Add("@Fk_Bank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 20).Value = _AccNo
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 100).Value = _MobilePhone
            SqlCmd.Parameters.Add("@LimitCashReceipt", SqlDbType.Decimal).Value = _LimitCashReceipt
            SqlCmd.Parameters.Add("@VehiclePlate", SqlDbType.VarChar, 10).Value = _VehiclePlate

            SqlCmd.Parameters.Add("@VehicleType", SqlDbType.VarChar, 5).Value = _VehicleType
            SqlCmd.Parameters.Add("@CashAdvance_Type", SqlDbType.VarChar, 50).Value = _CashAdvanceType
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = _Status
            SqlCmd.Parameters.Add("@InstallmentType", SqlDbType.VarChar, 10).Value = _InstallmentType
            SqlCmd.Parameters.Add("@isDummy", SqlDbType.Bit).Value = _isDummy
            SqlCmd.Parameters.Add("@CashAdvanceLimit", SqlDbType.Decimal).Value = _CashAdvanceLimit

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_Insert @Code_Employee, @NIK, @Name_Employee, @NickName, @DateofBirth, 
                                    @Address, @CompanyCode, @Garasi, @BPJSTKNo, @Fk_Position, @Fk_Branch, 
                                    @Fk_Bank, @AccNo, @MobilePhone, @LimitCashReceipt, @VehiclePlate, 
                                    @VehicleType, @CashAdvance_Type, @Status, @InstallmentType, @isDummy, @CashAdvanceLimit, @PIC, 
                                    @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_PettyCash").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkPettyCash", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Fk_PettyCash").ToString
                    SqlCmd.Parameters.Add("@LimitPettyCash", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Limit_PettyCash").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeePettyCash_Insert @FkEmployee, @FkPettyCash, @LimitPettyCash"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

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
    Public Function EditEmployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code_Employee", SqlDbType.VarChar, 10).Value = _Code
            SqlCmd.Parameters.Add("@NIK", SqlDbType.VarChar, 16).Value = _NIK
            SqlCmd.Parameters.Add("@Name_Employee", SqlDbType.VarChar, 50).Value = _NameEmployee
            SqlCmd.Parameters.Add("@NickName", SqlDbType.VarChar, 20).Value = _NickName
            SqlCmd.Parameters.Add("@DateofBirth", SqlDbType.DateTime, 100).Value = _DateofBirth
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@CompanyCode", SqlDbType.VarChar, 5).Value = _CompanyCode
            SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 5).Value = _Garasi
            SqlCmd.Parameters.Add("@BPJSTKNo", SqlDbType.VarChar, 11).Value = _BPJSTKNo
            SqlCmd.Parameters.Add("@Fk_Position", SqlDbType.BigInt).Value = _FkPosition
            SqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@Fk_Bank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 20).Value = _AccNo
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 100).Value = _MobilePhone
            SqlCmd.Parameters.Add("@LimitCashReceipt", SqlDbType.Decimal).Value = _LimitCashReceipt
            SqlCmd.Parameters.Add("@VehiclePlate", SqlDbType.VarChar, 10).Value = _VehiclePlate
            SqlCmd.Parameters.Add("@VehicleType", SqlDbType.VarChar, 5).Value = _VehicleType
            SqlCmd.Parameters.Add("@CashAdvance_Type", SqlDbType.VarChar).Value = _CashAdvanceType
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = _Status
            SqlCmd.Parameters.Add("@InstallmentType", SqlDbType.VarChar, 10).Value = _InstallmentType
            SqlCmd.Parameters.Add("@isDummy", SqlDbType.Bit).Value = _isDummy
            SqlCmd.Parameters.Add("@CashAdvanceLimit", SqlDbType.Decimal).Value = _CashAdvanceLimit

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_Edit @Pk, @Code_Employee, @NIK, @Name_Employee, @NickName, @DateofBirth, @Address, " &
                                  " @CompanyCode, @Garasi, @BPJSTKNo, @Fk_Position, @Fk_Branch, @Fk_Bank, @AccNo, @MobilePhone, @LimitCashReceipt, " &
                                  " @VehiclePlate, @VehicleType, @CashAdvance_Type, @Status, @InstallmentType, @isDummy, @CashAdvanceLimit, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePettyCash_Delete @FkEmployee"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_PettyCash").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkPettyCash", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Fk_PettyCash").ToString
                    SqlCmd.Parameters.Add("@LimitPettyCash", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Limit_PettyCash").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "EmployeePettyCash_Insert @FkEmployee, @FkPettyCash, @LimitPettyCash"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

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
    Public Function RemoveEmployee(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Employee_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

End Class
