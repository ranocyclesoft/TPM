Imports System.Configuration
Imports System.Data.SqlClient


Public Class MsEmployee
#Region "Variable"
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())

    Dim _Pk As Int64
    Dim _PKS As String
    Dim _NameEmployee As String
    Dim _FkBranch As Int64
    Dim _LevelEmployee As String
    Dim _PositionEnglish As String
    Dim _PositionIndonesia As String
    Dim _OfficeEmail As String
    Dim _OfficeAddress As String
    Dim _Phone As String
    Dim _Ext As String
    Dim _Fax As String
    Dim _MobilePhone As String
    Dim _CardType As String
    Dim _DescriptionEmployee As String
    Dim _NameBranch As String

    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _QNBBankAccount As String
    Dim _FkLevelHead As Int64
    Dim _LevelHead As String
    Dim _QNBAccountName As String
    Dim _Grade As Boolean
    Dim _GradeValue As Decimal
    Dim _QNBAccountNo As String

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
    Public Property FkLevelHead() As Int64
        Get
            FkLevelHead = _FkLevelHead
        End Get
        Set(ByVal value As Int64)
            _FkLevelHead = value
        End Set
    End Property
    Public Property LevelHead() As String
        Get
            LevelHead = _LevelHead
        End Get
        Set(ByVal value As String)
            _LevelHead = value
        End Set
    End Property

    Public Property PKS() As String
        Get
            PKS = _PKS
        End Get
        Set(ByVal value As String)
            _PKS = value
        End Set
    End Property
    Public Property NameBranch() As String
        Get
            NameBranch = _NameBranch
        End Get
        Set(ByVal value As String)
            _NameBranch = value
        End Set
    End Property

    Public Property QNBBankAccount() As String
        Get
            QNBBankAccount = _QNBBankAccount
        End Get
        Set(ByVal value As String)
            _QNBBankAccount = value
        End Set
    End Property

    Public Property DescriptionEmployee() As String
        Get
            DescriptionEmployee = _DescriptionEmployee
        End Get
        Set(ByVal value As String)
            _DescriptionEmployee = value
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

    Public Property FkBranch() As Int64
        Get
            FkBranch = _FkBranch
        End Get
        Set(ByVal value As Int64)
            _FkBranch = value
        End Set
    End Property
    Public Property LevelEmployee() As String
        Get
            LevelEmployee = _LevelEmployee
        End Get
        Set(ByVal value As String)
            _LevelEmployee = value
        End Set
    End Property
    Public Property PositionEnglish() As String
        Get
            PositionEnglish = _PositionEnglish
        End Get
        Set(ByVal value As String)
            _PositionEnglish = value
        End Set
    End Property
    Public Property OfficeEmail() As String
        Get
            OfficeEmail = _OfficeEmail
        End Get
        Set(ByVal value As String)
            _OfficeEmail = value
        End Set
    End Property

    Public Property OfficeAddress() As String
        Get
            OfficeAddress = _OfficeAddress
        End Get
        Set(ByVal value As String)
            _OfficeAddress = value
        End Set
    End Property
    Public Property Phone() As String
        Get
            Phone = _Phone
        End Get
        Set(ByVal value As String)
            _Phone = value
        End Set
    End Property
    Public Property Ext() As String
        Get
            Ext = _Ext
        End Get
        Set(ByVal value As String)
            _Ext = value
        End Set
    End Property
    Public Property Fax() As String
        Get
            Fax = _Fax
        End Get
        Set(ByVal value As String)
            _Fax = value
        End Set
    End Property

    Public Property PositionIndonesia() As String
        Get
            PositionIndonesia = _PositionIndonesia
        End Get
        Set(ByVal value As String)
            _PositionIndonesia = value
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
    Public Property CardType() As String
        Get
            CardType = _CardType
        End Get
        Set(ByVal value As String)
            _CardType = value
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
    Public Property QNBBankAccountName() As String
        Get
            QNBBankAccountName = _QNBAccountName
        End Get
        Set(ByVal value As String)
            _QNBAccountName = value
        End Set
    End Property
    Public Property QNBBankAccountNo() As String
        Get
            QNBBankAccountNo = _QNBAccountNo
        End Get
        Set(ByVal value As String)
            _QNBAccountNo = value
        End Set
    End Property
    Public Property Grade() As Boolean
        Get
            Grade = _Grade
        End Get
        Set(ByVal value As Boolean)
            _Grade = value
        End Set
    End Property
    Public Property GradeValue() As Decimal
        Get
            GradeValue = _GradeValue
        End Get
        Set(ByVal value As Decimal)
            _GradeValue = value
        End Set
    End Property
#End Region

#Region "Retrieve"

    Public Function CheckEmployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 50).Value = _PKS
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_Check @PKS"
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
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveEmployeePop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrieveEmployeePopLevelHead(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePopLevelHead_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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




    Public Function RetrieveEmployeeExport(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveAllExportNew @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveEmployeeSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveEmployeeSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePop_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveEmployeeSearchPopLevelHead(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EmployeePopLevelHead_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveEmployeeSearchExport(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_RetrieveBySearchExportNew @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
                If Not IsDBNull(SqlDr("PKS")) Then _PKS = SqlDr("PKS")
                If Not IsDBNull(SqlDr("Name_Employee")) Then _NameEmployee = SqlDr("Name_Employee")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Level_Employee")) Then _LevelEmployee = SqlDr("Level_Employee")
                If Not IsDBNull(SqlDr("PositionEnglish")) Then _PositionEnglish = SqlDr("PositionEnglish")
                If Not IsDBNull(SqlDr("PositionIndonesia")) Then _PositionIndonesia = SqlDr("PositionIndonesia")
                If Not IsDBNull(SqlDr("OfficeEmail")) Then _OfficeEmail = SqlDr("OfficeEmail")
                If Not IsDBNull(SqlDr("OfficeAddress")) Then _OfficeAddress = SqlDr("OfficeAddress")
                If Not IsDBNull(SqlDr("Phone")) Then _Phone = SqlDr("Phone")
                If Not IsDBNull(SqlDr("Ext")) Then _Ext = SqlDr("Ext")
                If Not IsDBNull(SqlDr("Fax")) Then _Fax = SqlDr("Fax")
                If Not IsDBNull(SqlDr("MobilePhone")) Then _MobilePhone = SqlDr("MobilePhone")
                If Not IsDBNull(SqlDr("CardType")) Then _CardType = SqlDr("CardType")
                If Not IsDBNull(SqlDr("QNBBankAccount")) Then _QNBBankAccount = SqlDr("QNBBankAccount")
                If Not IsDBNull(SqlDr("AccountName")) Then _QNBAccountName = SqlDr("AccountName")
                If Not IsDBNull(SqlDr("Grade")) Then _Grade = SqlDr("Grade")
                If Not IsDBNull(SqlDr("AccountNo")) Then _QNBAccountNo = SqlDr("AccountNo")
                If Not IsDBNull(SqlDr("GradeValue")) Then _GradeValue = SqlDr("GradeValue")
                If Not IsDBNull(SqlDr("Description_Employee")) Then _DescriptionEmployee = SqlDr("Description_Employee")
                If Not IsDBNull(SqlDr("Fk_LevelHead")) Then _FkLevelHead = SqlDr("Fk_LevelHead")
                If Not IsDBNull(SqlDr("LevelHead")) Then _LevelHead = SqlDr("LevelHead")

                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")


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
    Public Function CreateEmployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 100).Value = _PKS
            SqlCmd.Parameters.Add("@NameEmployee", SqlDbType.VarChar, 100).Value = _NameEmployee
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@LevelEmployee", SqlDbType.VarChar, 100).Value = _LevelEmployee
            SqlCmd.Parameters.Add("@PositionEng", SqlDbType.VarChar, 100).Value = _PositionEnglish
            SqlCmd.Parameters.Add("@PositionInd", SqlDbType.VarChar, 100).Value = _PositionIndonesia
            SqlCmd.Parameters.Add("@OfficeEmail", SqlDbType.VarChar, 100).Value = _OfficeEmail
            SqlCmd.Parameters.Add("@OfficeAddress", SqlDbType.VarChar, -1).Value = _OfficeAddress
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 100).Value = _Phone
            SqlCmd.Parameters.Add("@Ext", SqlDbType.VarChar, 100).Value = _Ext
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 100).Value = _Fax
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 100).Value = _MobilePhone
            SqlCmd.Parameters.Add("@CardType", SqlDbType.VarChar, 100).Value = _CardType
            SqlCmd.Parameters.Add("@QNBBankAccount", SqlDbType.VarChar, 100).Value = _QNBBankAccount
            SqlCmd.Parameters.Add("@QNBNo", SqlDbType.VarChar, 20).Value = _QNBAccountNo
            SqlCmd.Parameters.Add("@QNBName", SqlDbType.VarChar, 100).Value = _QNBAccountName
            SqlCmd.Parameters.Add("@Grade", SqlDbType.Bit).Value = _Grade
            SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _GradeValue
            SqlCmd.Parameters.Add("@DescriptionEmployee", SqlDbType.VarChar, -1).Value = _DescriptionEmployee
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkLevelHead", SqlDbType.BigInt).Value = _FkLevelHead
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_Insert @PKS, @NameEmployee, @FkBranch, @LevelEmployee, @PositionEng, @PositionInd, " &
                                  " @OfficeEmail, @OfficeAddress, @Phone,@Ext, @Fax, @MobilePhone, " &
                                  " @CardType,@QNBBankAccount, @QNBNo, @QNBName, @Grade, @Value, @DescriptionEmployee, @PIC, @PICBranch, @PICPosition, @FkLevelHead"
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
    Public Function EditEmployee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 100).Value = _PKS
            SqlCmd.Parameters.Add("@NameEmployee", SqlDbType.VarChar, 100).Value = _NameEmployee
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@LevelEmployee", SqlDbType.VarChar, 100).Value = _LevelEmployee
            SqlCmd.Parameters.Add("@PositionEng", SqlDbType.VarChar, 100).Value = _PositionEnglish
            SqlCmd.Parameters.Add("@PositionInd", SqlDbType.VarChar, 100).Value = _PositionIndonesia
            SqlCmd.Parameters.Add("@OfficeEmail", SqlDbType.VarChar, 100).Value = _OfficeEmail
            SqlCmd.Parameters.Add("@OfficeAddress", SqlDbType.VarChar, -1).Value = _OfficeAddress
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 100).Value = _Phone
            SqlCmd.Parameters.Add("@Ext", SqlDbType.VarChar, 100).Value = _Ext
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 100).Value = _Fax
            SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 100).Value = _MobilePhone
            SqlCmd.Parameters.Add("@CardType", SqlDbType.VarChar, 100).Value = _CardType
            SqlCmd.Parameters.Add("@QNBBankAccount", SqlDbType.VarChar, 100).Value = _QNBBankAccount
            SqlCmd.Parameters.Add("@QNBNo", SqlDbType.VarChar, 20).Value = _QNBAccountNo
            SqlCmd.Parameters.Add("@QNBName", SqlDbType.VarChar, 100).Value = _QNBAccountName
            SqlCmd.Parameters.Add("@Grade", SqlDbType.Bit).Value = _Grade
            SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _GradeValue
            SqlCmd.Parameters.Add("@DescriptionEmployee", SqlDbType.VarChar, -1).Value = _DescriptionEmployee
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkLevelHead", SqlDbType.BigInt).Value = _FkLevelHead
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Employee_Edit @Pk, @PKS, @NameEmployee, @FkBranch, @LevelEmployee, @PositionEng, @PositionInd, " &
                                  " @OfficeEmail, @OfficeAddress, @Phone,@Ext, @Fax, @MobilePhone, " &
                                  " @CardType,@QNBBankAccount, @QNBNo, @QNBName, @Grade, @Value, @DescriptionEmployee, @PIC, @PICBranch, @PICPosition, @fklevelhead"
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
