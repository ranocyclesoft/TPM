Imports System.Data.SqlClient

Public Class TrReceiveVoucher

#Region "Variable"

    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _FkSales As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _Buyer As String
    Dim _Description As String
    Dim _CashValue As Decimal
    Dim _ChequeValue As Decimal
    Dim _ChequeDueDate As DateTime
    Dim _ChequeNo As String
    Dim _CreditAccountValue As Decimal
    Dim _CreditAccountNo As String
    Dim _TransferValue As Decimal
    Dim _TransferDate As DateTime
    Dim _TransferNo As String
    Dim _TransferBank As Int64
    Dim _CreatorBranch As Int64
    Dim _CreatorPosition As Int64
    Dim _CreatorBy As String
    Dim _CreatorDate As DateTime
    Dim _LastEditorBranch As Int64
    Dim _LastEditorPosition As Int64
    Dim _LastEditorBy As String
    Dim _LastEditorDate As DateTime
    Dim _isActive As Int64
    Dim _ApprovalStatus As String
    Dim _ApprovalRemarks As String
    Dim _isHeadOffice As String
    Dim _FkBranch As Int64

    Dim _FkMainBranch As Int64

    Dim _BranchName As String
    Dim _MainBranchName As String

    Dim _Result As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _OrderTerm As String
    Dim _Year As String
    Dim _Month As String
    Dim _ApprovalLevel As Integer
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _AlternateBranch As Int64
    Dim _AlternatePosition As Int64
    Dim _FullName As String
    Dim _strSearch1 As String
    Dim _dtSearch1 As String
#End Region

#Region "Property"


    Public Property BranchName() As String
        Get
            BranchName = _BranchName
        End Get
        Set(ByVal value As String)
            _BranchName = value
        End Set
    End Property

    Public Property MainBranchName() As String
        Get
            MainBranchName = _MainBranchName
        End Get
        Set(ByVal value As String)
            _MainBranchName = value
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

    Public Property dtSearch1() As String
        Get
            dtSearch1 = _dtSearch1
        End Get
        Set(ByVal value As String)
            _dtSearch1 = value
        End Set
    End Property

    Public Property Pk() As Int64
        Get
            Pk = _Pk
        End Get
        Set(ByVal value As Int64)
            _Pk = value
        End Set
    End Property

    Public Property FkSales() As Int64
        Get
            FkSales = _FkSales
        End Get
        Set(ByVal value As Int64)
            _FkSales = value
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
    Public Property FullName() As String
        Get
            FullName = _FullName
        End Get
        Set(ByVal value As String)
            _FullName = value
        End Set
    End Property

    Public Property TDate() As DateTime
        Get
            TDate = _TDate
        End Get
        Set(ByVal value As DateTime)
            _TDate = value
        End Set
    End Property

    Public Property Buyer() As String
        Get
            Buyer = _Buyer
        End Get
        Set(ByVal value As String)
            _Buyer = value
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

    Public Property CashValue() As Decimal
        Get
            CashValue = _CashValue
        End Get
        Set(ByVal value As Decimal)
            _CashValue = value
        End Set
    End Property

    Public Property ChequeValue() As Decimal
        Get
            ChequeValue = _ChequeValue
        End Get
        Set(ByVal value As Decimal)
            _ChequeValue = value
        End Set
    End Property

    Public Property ChequeDueDate() As DateTime
        Get
            ChequeDueDate = _ChequeDueDate
        End Get
        Set(ByVal value As DateTime)
            _ChequeDueDate = value
        End Set
    End Property

    Public Property ChequeNo() As String
        Get
            ChequeNo = _ChequeNo
        End Get
        Set(ByVal value As String)
            _ChequeNo = value
        End Set
    End Property

    Public Property CreditAccountValue() As Decimal
        Get
            CreditAccountValue = _CreditAccountValue
        End Get
        Set(ByVal value As Decimal)
            _CreditAccountValue = value
        End Set
    End Property

    Public Property CreditAccountNo() As String
        Get
            CreditAccountNo = _CreditAccountNo
        End Get
        Set(ByVal value As String)
            _CreditAccountNo = value
        End Set
    End Property

    Public Property TransferValue() As Decimal
        Get
            TransferValue = _TransferValue
        End Get
        Set(ByVal value As Decimal)
            _TransferValue = value
        End Set
    End Property

    Public Property TransferDate() As DateTime
        Get
            TransferDate = _TransferDate
        End Get
        Set(ByVal value As DateTime)
            _TransferDate = value
        End Set
    End Property

    Public Property TransferNo() As String
        Get
            TransferNo = _TransferNo
        End Get
        Set(ByVal value As String)
            _TransferNo = value
        End Set
    End Property

    Public Property TransferBank() As Int64
        Get
            TransferBank = _TransferBank
        End Get
        Set(ByVal value As Int64)
            _TransferBank = value
        End Set
    End Property

    Public Property CreatorBranch() As Int64
        Get
            CreatorBranch = _CreatorBranch
        End Get
        Set(ByVal value As Int64)
            _CreatorBranch = value
        End Set
    End Property

    Public Property CreatorPosition() As Int64
        Get
            CreatorPosition = _CreatorPosition
        End Get
        Set(ByVal value As Int64)
            _CreatorPosition = value
        End Set
    End Property

    Public Property CreatorBy() As String
        Get
            CreatorBy = _CreatorBy
        End Get
        Set(ByVal value As String)
            _CreatorBy = value
        End Set
    End Property

    Public Property CreatorDate() As DateTime
        Get
            CreatorDate = _CreatorDate
        End Get
        Set(ByVal value As DateTime)
            _CreatorDate = value
        End Set
    End Property

    Public Property LastEditorBranch() As Int64
        Get
            LastEditorBranch = _LastEditorBranch
        End Get
        Set(ByVal value As Int64)
            _LastEditorBranch = value
        End Set
    End Property

    Public Property LastEditorPosition() As Int64
        Get
            LastEditorPosition = _LastEditorPosition
        End Get
        Set(ByVal value As Int64)
            _LastEditorPosition = value
        End Set
    End Property

    Public Property LastEditorBy() As String
        Get
            LastEditorBy = _LastEditorBy
        End Get
        Set(ByVal value As String)
            _LastEditorBy = value
        End Set
    End Property

    Public Property LastEditorDate() As DateTime
        Get
            LastEditorDate = _LastEditorDate
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDate = value
        End Set
    End Property

    Public Property isActive() As Int64
        Get
            isActive = _isActive
        End Get
        Set(ByVal value As Int64)
            _isActive = value
        End Set
    End Property

    Public Property ApprovalStatus() As String
        Get
            ApprovalStatus = _ApprovalStatus
        End Get
        Set(ByVal value As String)
            _ApprovalStatus = value
        End Set
    End Property

    Public Property ApprovalRemarks() As String
        Get
            ApprovalRemarks = _ApprovalRemarks
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks = value
        End Set
    End Property

    Public Property isHeadOffice() As String
        Get
            isHeadOffice = _isHeadOffice
        End Get
        Set(ByVal value As String)
            _isHeadOffice = value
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
    Public Property FkMainBranch() As Int64
        Get
            FkMainBranch = _FkMainBranch
        End Get
        Set(ByVal value As Int64)
            _FkMainBranch = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property

    Public Property Year() As String
        Get
            Year = _Year
        End Get
        Set(ByVal value As String)
            _Year = value
        End Set
    End Property

    Public Property Month() As String
        Get
            Month = _Month
        End Get
        Set(ByVal value As String)
            _Month = value
        End Set
    End Property

    Public Property ApprovalLevel() As Integer
        Get
            ApprovalLevel = _ApprovalLevel
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel = value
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

    Public Property AlternateBranch() As Int64
        Get
            AlternateBranch = _AlternateBranch
        End Get
        Set(ByVal value As Int64)
            _AlternateBranch = value
        End Set
    End Property

    Public Property AlternatePosition() As Int64
        Get
            AlternatePosition = _AlternatePosition
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition = value
        End Set
    End Property

#End Region

#Region "Retreive"

    Public Function CheckIsHeadOffice(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckIsHeadOffice @FkBranch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("IsHeadOffice")) Then _isHeadOffice = SqlDr("IsHeadOffice")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckReceiveVoucher(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_Check @Code"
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
    Public Function RetrieveReceiveVoucherSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetreiveReceiveVoucher(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetreiveReceiveVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_Sales")) Then _FkSales = SqlDr("Fk_Sales")
                If Not IsDBNull(SqlDr("Code_ReceiveVoucher")) Then _Code = SqlDr("Code_ReceiveVoucher")
                If Not IsDBNull(SqlDr("Date_ReceiveVoucher")) Then _TDate = SqlDr("Date_ReceiveVoucher")
                If Not IsDBNull(SqlDr("Buyer_ReceiveVoucher")) Then _Buyer = SqlDr("Buyer_ReceiveVoucher")
                If Not IsDBNull(SqlDr("Description_ReceiveVoucher")) Then _Description = SqlDr("Description_ReceiveVoucher")
                If Not IsDBNull(SqlDr("CashValue_ReceiveVoucher")) Then _CashValue = SqlDr("CashValue_ReceiveVoucher")
                If Not IsDBNull(SqlDr("ChequeValue_ReceiveVoucher")) Then _ChequeValue = SqlDr("ChequeValue_ReceiveVoucher")
                If Not IsDBNull(SqlDr("ChequeDueDate_ReceiveVoucher")) Then _ChequeDueDate = SqlDr("ChequeDueDate_ReceiveVoucher")
                If Not IsDBNull(SqlDr("ChequeNo_ReceiveVoucher")) Then _ChequeNo = SqlDr("ChequeNo_ReceiveVoucher")
                If Not IsDBNull(SqlDr("CreditAccountValue_ReceiveVoucher")) Then _CreditAccountValue = SqlDr("CreditAccountValue_ReceiveVoucher")
                If Not IsDBNull(SqlDr("CreditAccountNo_ReceiveVoucher")) Then _CreditAccountNo = SqlDr("CreditAccountNo_ReceiveVoucher")
                If Not IsDBNull(SqlDr("TransferValue_ReceiveVoucher")) Then _TransferValue = SqlDr("TransferValue_ReceiveVoucher")
                If Not IsDBNull(SqlDr("TransferDate_ReceiveVoucher")) Then _TransferDate = SqlDr("TransferDate_ReceiveVoucher")
                If Not IsDBNull(SqlDr("TransferNo_ReceiveVoucher")) Then _TransferNo = SqlDr("TransferNo_ReceiveVoucher")
                If Not IsDBNull(SqlDr("TransferBank_ReceiveVoucher")) Then _TransferBank = SqlDr("TransferBank_ReceiveVoucher")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("IsActive")) Then _isActive = SqlDr("IsActive")
                If Not IsDBNull(SqlDr("ApprovalStatus_ReceiveVoucher")) Then _ApprovalStatus = SqlDr("ApprovalStatus_ReceiveVoucher")
                If Not IsDBNull(SqlDr("ApprovalRemarks_ReceiveVoucher")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_ReceiveVoucher")
                If Not IsDBNull(SqlDr("ApprovalLevel_ReceiveVoucher")) Then _ApprovalLevel = SqlDr("ApprovalLevel_ReceiveVoucher")
                If Not IsDBNull(SqlDr("ApproverBranch_ReceiveVoucher")) Then _PICBranch = SqlDr("ApproverBranch_ReceiveVoucher")
                If Not IsDBNull(SqlDr("AppoverPosition_ReceiveVoucher")) Then _PICPosition = SqlDr("AppoverPosition_ReceiveVoucher")
                If Not IsDBNull(SqlDr("AlternateBranch_ReceiveVoucher")) Then _AlternateBranch = SqlDr("AlternateBranch_ReceiveVoucher")
                If Not IsDBNull(SqlDr("AlternatePosition_ReceiveVoucher")) Then _AlternatePosition = SqlDr("AlternatePosition_ReceiveVoucher")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")

                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_MainBranch")) Then _FkMainBranch = SqlDr("Fk_MainBranch")

                If Not IsDBNull(SqlDr("Name_Branch")) Then _BranchName = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("MainBranchName")) Then _MainBranchName = SqlDr("MainBranchName")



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

    Public Function CreateReceiveVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkSales", SqlDbType.BigInt).Value = _FkSales
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TDate
            SqlCmd.Parameters.Add("@Buyer", SqlDbType.VarChar, 50).Value = _Buyer
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@CashValue", SqlDbType.Decimal).Value = _CashValue
            SqlCmd.Parameters.Add("@ChequeValue", SqlDbType.Decimal).Value = _ChequeValue
            If _ChequeDueDate = Convert.ToDateTime("01/01/1900") Then
                SqlCmd.Parameters.Add("@ChequeDueDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@ChequeDueDate", SqlDbType.DateTime).Value = _ChequeDueDate
            End If
            SqlCmd.Parameters.Add("@ChequeNo", SqlDbType.VarChar, 50).Value = _ChequeNo
            SqlCmd.Parameters.Add("@CreditAccountValue", SqlDbType.Decimal).Value = _CreditAccountValue
            SqlCmd.Parameters.Add("@CreditAccountNo", SqlDbType.VarChar, 50).Value = _CreditAccountNo
            SqlCmd.Parameters.Add("@TransferValue", SqlDbType.Decimal).Value = _TransferValue
            If _TransferDate = Convert.ToDateTime("01/01/1900") Then
                SqlCmd.Parameters.Add("@TransferDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@TransferDate", SqlDbType.DateTime).Value = _TransferDate
            End If
            SqlCmd.Parameters.Add("@TransferNo", SqlDbType.VarChar, 50).Value = _TransferNo
            SqlCmd.Parameters.Add("@TransferBank", SqlDbType.BigInt).Value = _TransferBank
            SqlCmd.Parameters.Add("@CreatorBranch", SqlDbType.BigInt).Value = _CreatorBranch
            SqlCmd.Parameters.Add("@CreatorPosition", SqlDbType.BigInt).Value = _CreatorPosition
            SqlCmd.Parameters.Add("@CreatorBy", SqlDbType.VarChar, 50).Value = _CreatorBy
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkMainBranch", SqlDbType.BigInt).Value = _FkMainBranch


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_Insert @FkSales, @Code, @Date, @Buyer, @Description, @CashValue, @ChequeValue, @ChequeDueDate, @ChequeNo, @CreditAccountValue, @CreditAccountNo, @TransferValue, @TransferDate, @TransferNo, @TransferBank, @CreatorBranch, @CreatorPosition, @CreatorBy,@FkBranch,@FkMainBranch"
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

#Region "Edit"

    Public Function EditReceiveVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@FkSales", SqlDbType.BigInt).Value = _FkSales
            'SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TDate
            SqlCmd.Parameters.Add("@Buyer", SqlDbType.VarChar, 50).Value = _Buyer
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@CashValue", SqlDbType.Decimal).Value = _CashValue
            SqlCmd.Parameters.Add("@ChequeValue", SqlDbType.Decimal).Value = _ChequeValue
            If _ChequeDueDate = Convert.ToDateTime("01/01/1900") Then
                SqlCmd.Parameters.Add("@ChequeDueDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@ChequeDueDate", SqlDbType.DateTime).Value = _ChequeDueDate
            End If
            SqlCmd.Parameters.Add("@ChequeNo", SqlDbType.VarChar, 50).Value = _ChequeNo
            SqlCmd.Parameters.Add("@CreditAccountValue", SqlDbType.Decimal).Value = _CreditAccountValue
            SqlCmd.Parameters.Add("@CreditAccountNo", SqlDbType.VarChar, 50).Value = _CreditAccountNo
            SqlCmd.Parameters.Add("@TransferValue", SqlDbType.Decimal).Value = _TransferValue
            If _TransferDate = Convert.ToDateTime("01/01/1900") Then
                SqlCmd.Parameters.Add("@TransferDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@TransferDate", SqlDbType.DateTime).Value = _TransferDate
            End If
            SqlCmd.Parameters.Add("@TransferNo", SqlDbType.VarChar, 50).Value = _TransferNo
            SqlCmd.Parameters.Add("@TransferBank", SqlDbType.BigInt).Value = _TransferBank
            SqlCmd.Parameters.Add("@LastEditorBranch", SqlDbType.BigInt).Value = _LastEditorBranch
            SqlCmd.Parameters.Add("@LastEditorPosition", SqlDbType.BigInt).Value = _LastEditorPosition
            SqlCmd.Parameters.Add("@LastEditorBy", SqlDbType.VarChar, 50).Value = _LastEditorBy

            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkMainBranch", SqlDbType.BigInt).Value = _FkMainBranch


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_Edit @Pk, @FkSales,  @Date, @Buyer, @Description, @CashValue, @ChequeValue, @ChequeDueDate, @ChequeNo, @CreditAccountValue, @CreditAccountNo, @TransferValue, @TransferDate, @TransferNo, @TransferBank, @LastEditorBranch, @LastEditorPosition, @LastEditorBy,@FkBranch,@FkMainBranch"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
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

#Region "Delete"

    Public Function DeleteReceiveVoucher(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "ReceiveVoucher_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "Approval"

    Public Function ApproveReceiveVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function PendingReceiveVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectReceiveVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

#Region "Get Running Number"
    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Year", SqlDbType.VarChar, 4).Value = _Year
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _CreatorBranch 
            SqlCmd.Parameters.Add("@Month", SqlDbType.VarChar, 2).Value = _Month

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReceiveVoucher_GetLastRunningNumber @Year, @Month, @Branch"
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
#End Region

End Class
