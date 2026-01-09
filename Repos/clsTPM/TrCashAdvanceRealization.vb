Imports System.Data.SqlClient

Public Class TrCashAdvanceRealization
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _CashAdvanceNo As String
    Dim _FkPaymentVoucher As Int64
    Dim _FkBranch As Int64
    Dim _CashAdvanceDate As Date
    Dim _Currency As String
    Dim _PaymentVoucherNo As String
    Dim _TotalAmountPaymentVoucher As Decimal
    Dim _TotalAmountRealization As Decimal
    Dim _Description As String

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
    Dim _Result As String
    Dim _CreatorBy As String
    Dim _PICName As String
    Dim _LastEditorBy As String
    Dim _LastEditorDate As DateTime
    Dim _ApprovalStatus As String
    Dim _ApprovalRemarks As String
    Dim _ApprovalLevel As Integer
    Dim _AlternateBranch As Int64
    Dim _AlternatePosition As Int64
    Dim _NameUserGroup As String
    Dim _FullName As String
    Dim _NameBranch As String


    Dim _FkCashAdvanceRequest As Int64
    Dim _TransferTo As String
    Dim _AmountRealizationTransfer As Decimal
    Dim _RekQNB As String
    Dim _FkPks As Int64
    Dim _PksRealizationClaim As String
    Dim _NameEmployee As String
    Dim _FkBank As Int64
    Dim _BankName As String
    Dim _AccNoRealizationEmployee As String
    Dim _AccNameRealizationEmployee As String
    Dim _FkCurrency As Int64
    Dim _CurrencyName As String
    Dim _dtRealization As DataTable
    Dim _dtInventoryDocumentDetail As DataTable
    Dim _CARequest As String
    Dim _ApproveName As String
    Dim _AmountRealizationCA As Decimal

#End Region

#Region "Property"


    Public Property AmountRealizationTransfer() As Decimal
        Get
            AmountRealizationTransfer = _AmountRealizationTransfer
        End Get
        Set(ByVal value As Decimal)
            _AmountRealizationTransfer = value
        End Set
    End Property
    Public Property AmountRealizationCA() As Decimal
        Get
            AmountRealizationCA = _AmountRealizationCA
        End Get
        Set(ByVal value As Decimal)
            _AmountRealizationCA = value
        End Set
    End Property

    Public Property ApproveName() As String
        Get
            ApproveName = _ApproveName
        End Get
        Set(ByVal value As String)
            _ApproveName = value
        End Set
    End Property
    Public Property CARequest() As String
        Get
            CARequest = _CARequest
        End Get
        Set(ByVal value As String)
            _CARequest = value
        End Set
    End Property
    Public Property dtInventoryDocumentDetail() As DataTable
        Get
            dtInventoryDocumentDetail = _dtInventoryDocumentDetail
        End Get
        Set(ByVal value As DataTable)
            _dtInventoryDocumentDetail = value
        End Set
    End Property
    Public Property dtRealization() As DataTable
        Get
            dtRealization = _dtRealization
        End Get
        Set(ByVal value As DataTable)
            _dtRealization = value
        End Set
    End Property
    Public Property CurrencyName() As String
        Get
            CurrencyName = _CurrencyName
        End Get
        Set(ByVal value As String)
            _CurrencyName = value
        End Set
    End Property
    Public Property FkCurrency() As Int64
        Get
            FkCurrency = _FkCurrency
        End Get
        Set(ByVal value As Int64)
            _FkCurrency = value
        End Set
    End Property
    Public Property AccNameRealizationEmployee() As String
        Get
            AccNameRealizationEmployee = _AccNameRealizationEmployee
        End Get
        Set(ByVal value As String)
            _AccNameRealizationEmployee = value
        End Set
    End Property
    Public Property AccNoRealizationEmployee() As String
        Get
            AccNoRealizationEmployee = _AccNoRealizationEmployee
        End Get
        Set(ByVal value As String)
            _AccNoRealizationEmployee = value
        End Set
    End Property
    Public Property BankName() As String
        Get
            BankName = _BankName
        End Get
        Set(ByVal value As String)
            _BankName = value
        End Set
    End Property
    Public Property FkBank() As Int64
        Get
            FkBank = _FkBank
        End Get
        Set(ByVal value As Int64)
            _FkBank = value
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
    Public Property PksRealizationClaim() As String
        Get
            PksRealizationClaim = _PksRealizationClaim
        End Get
        Set(ByVal value As String)
            _PksRealizationClaim = value
        End Set
    End Property

    Public Property FkPks() As Int64
        Get
            FkPks = _FkPks
        End Get
        Set(ByVal value As Int64)
            _FkPks = value
        End Set
    End Property

    Public Property RekQNB() As String
        Get
            RekQNB = _RekQNB
        End Get
        Set(ByVal value As String)
            _RekQNB = value
        End Set
    End Property
    Public Property FkCashAdvanceRequest() As Int64
        Get
            FkCashAdvanceRequest = _FkCashAdvanceRequest
        End Get
        Set(ByVal value As Int64)
            _FkCashAdvanceRequest = value
        End Set
    End Property

    Public Property TransferTo() As String
        Get
            TransferTo = _TransferTo
        End Get
        Set(ByVal value As String)
            _TransferTo = value
        End Set
    End Property
    'Public Property AmountRealization() As Decimal
    '    Get
    '        AmountRealization = _AmountRealization
    '    End Get
    '    Set(ByVal value As Decimal)
    '        _AmountRealization = value
    '    End Set
    'End Property


    Public Property Pk() As Int64
        Get
            Pk = _Pk
        End Get
        Set(ByVal value As Int64)
            _Pk = value
        End Set
    End Property

    Public Property NameUserGroup() As String
        Get
            NameUserGroup = _NameUserGroup
        End Get
        Set(ByVal value As String)
            _NameUserGroup = value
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

    Public Property NameBranch() As String
        Get
            NameBranch = _NameBranch
        End Get
        Set(ByVal value As String)
            _NameBranch = value
        End Set
    End Property

    Public Property CashAdvanceDate() As Date
        Get
            CashAdvanceDate = _CashAdvanceDate
        End Get
        Set(ByVal value As Date)
            _CashAdvanceDate = value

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

    Public Property CashAdvanceNo() As String
        Get
            CashAdvanceNo = _CashAdvanceNo
        End Get
        Set(ByVal value As String)
            _CashAdvanceNo = value
        End Set
    End Property

    Public Property FkPaymentVoucher() As Int64
        Get
            FkPaymentVoucher = _FkPaymentVoucher
        End Get
        Set(ByVal value As Int64)
            _FkPaymentVoucher = value
        End Set
    End Property

    Public Property Currency() As String
        Get
            Currency = _Currency
        End Get
        Set(ByVal value As String)
            _Currency = value
        End Set
    End Property

    Public Property PaymentVoucherNo() As String
        Get
            PaymentVoucherNo = _PaymentVoucherNo
        End Get
        Set(ByVal value As String)
            _PaymentVoucherNo = value
        End Set
    End Property

    Public Property TotalAmountPaymentVoucher() As Decimal
        Get
            TotalAmountPaymentVoucher = _TotalAmountPaymentVoucher
        End Get
        Set(ByVal value As Decimal)
            _TotalAmountPaymentVoucher = value
        End Set
    End Property


    Public Property TotalAmountRealization() As Decimal
        Get
            TotalAmountRealization = _TotalAmountRealization
        End Get
        Set(ByVal value As Decimal)
            _TotalAmountRealization = value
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

    Public ReadOnly Property Result() As String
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

    Public Property CreatorBy() As String
        Get
            CreatorBy = _CreatorBy
        End Get
        Set(ByVal value As String)
            _CreatorBy = value
        End Set
    End Property
    Public Property PICName() As String
        Get
            PICName = _PICName
        End Get
        Set(ByVal value As String)
            _PICName = value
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
    Public Property LastEditorBy() As String
        Get
            LastEditorBy = _LastEditorBy
        End Get
        Set(ByVal value As String)
            _LastEditorBy = value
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

    Public Property ApprovalLevel() As Integer
        Get
            ApprovalLevel = _ApprovalLevel
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel = value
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

#Region "Retrieve"
    Public Function CashAdvanceDocumentDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@Fk_CashAdvanceRealization_Id", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "CashAdvanceRealizationDocument_Retrieve @Fk_CashAdvanceRealization_Id"
                .Connection = o_sqlConn
            End With

            Dim o_sqlDA As New SqlDataAdapter(o_sqlCmd)
            o_sqlDA.Fill(o_dsJournalDetail)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try
    End Function

    Public Function RetrieveCashAdvanceRealizationDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_CashAdvanceRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealizationDetail_RetrieveAll @Fk_CashAdvanceRequest"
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

    Public Function RetrieveCashAdvanceRealizationPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealization_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("CashAdvanceRealizationCode")) Then _CashAdvanceNo = SqlDr("CashAdvanceRealizationCode")
                If Not IsDBNull(SqlDr("FkBranch_CR")) Then _FkBranch = SqlDr("FkBranch_CR")
                If Not IsDBNull(SqlDr("FkCashAdvanceRequest")) Then _FkCashAdvanceRequest = SqlDr("FkCashAdvanceRequest")
                If Not IsDBNull(SqlDr("CashAdvanceRequestCode")) Then _CARequest = SqlDr("CashAdvanceRequestCode")
                If Not IsDBNull(SqlDr("TransferTo_CR")) Then _TransferTo = SqlDr("TransferTo_CR")
                If Not IsDBNull(SqlDr("TransferAmount_CR")) Then _AmountRealizationTransfer = SqlDr("TransferAmount_CR")
                If Not IsDBNull(SqlDr("AccountNoQNB_CR")) Then _RekQNB = SqlDr("AccountNoQNB_CR")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")

                If Not IsDBNull(SqlDr("ApprovalStatus_CRRealization")) Then _ApprovalStatus = SqlDr("ApprovalStatus_CRRealization")

                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")

                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")

                If Not IsDBNull(SqlDr("ApprovalRemarks_CRRealization")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_CRRealization")

                If Not IsDBNull(SqlDr("Amount_Realization")) Then _AmountRealizationCA = SqlDr("Amount_Realization")

                If Not IsDBNull(SqlDr("TotalAmount_CA")) Then _TotalAmountRealization = SqlDr("TotalAmount_CA")

                If Not IsDBNull(SqlDr("FkEmp_CR")) Then _FkPks = SqlDr("FkEmp_CR")
                If Not IsDBNull(SqlDr("PKS_CR")) Then _PksRealizationClaim = SqlDr("PKS_CR")
                If Not IsDBNull(SqlDr("EmployeeName_CR")) Then _NameEmployee = SqlDr("EmployeeName_CR")
                If Not IsDBNull(SqlDr("FkBank_CR")) Then _FkBank = SqlDr("FkBank_CR")
                If Not IsDBNull(SqlDr("BankName_CR")) Then _BankName = SqlDr("BankName_CR")
                If Not IsDBNull(SqlDr("AccountNo_CR")) Then _AccNoRealizationEmployee = SqlDr("AccountNo_CR")
                If Not IsDBNull(SqlDr("AccountName_CR")) Then _AccNameRealizationEmployee = SqlDr("AccountName_CR")
                If Not IsDBNull(SqlDr("FkCurrency")) Then _FkCurrency = SqlDr("FkCurrency")
                If Not IsDBNull(SqlDr("Name_Currency")) Then _CurrencyName = SqlDr("Name_Currency")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("ApproveName")) Then _ApproveName = SqlDr("ApproveName")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveCashAdvanceRealizationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealization_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveCashAdvanceRealization(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealization_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveCashAdvance(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealization_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrieveCashAdvanceSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CashAdvance_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrieveCashAdvancePk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealization_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("CashAdvanceRealizationCode")) Then _CashAdvanceNo = SqlDr("CashAdvanceRealizationCode")
                If Not IsDBNull(SqlDr("CashAdvanceRealizationDate")) Then _CashAdvanceDate = SqlDr("CashAdvanceRealizationDate")
                If Not IsDBNull(SqlDr("FkBranch")) Then _FkBranch = SqlDr("FkBranch")
                If Not IsDBNull(SqlDr("FkPaymentVoucher")) Then _FkPaymentVoucher = SqlDr("FkPaymentVoucher")
                If Not IsDBNull(SqlDr("Currency")) Then _Currency = SqlDr("Currency")
                If Not IsDBNull(SqlDr("PaymentVoucherCode")) Then _PaymentVoucherNo = SqlDr("PaymentVoucherCode")
                If Not IsDBNull(SqlDr("TotalAmountPaymentVoucher")) Then _TotalAmountPaymentVoucher = SqlDr("TotalAmountPaymentVoucher")
                If Not IsDBNull(SqlDr("TotalAmountRealization")) Then _TotalAmountRealization = SqlDr("TotalAmountRealization")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_CashAdvance")) Then _ApprovalStatus = SqlDr("ApprovalStatus_CashAdvance")
                If Not IsDBNull(SqlDr("ApprovalRemarks_CashAdvance")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_CashAdvance")
                If Not IsDBNull(SqlDr("ApprovalLevel_CashAdvance")) Then _ApprovalLevel = SqlDr("ApprovalLevel_CashAdvance")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")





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
    Public Function CreateCashAdvanceRealization(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ClaimCode", SqlDbType.VarChar, 50).Value = _CashAdvanceNo
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkClaim", SqlDbType.BigInt).Value = _FkCashAdvanceRequest
            SqlCmd.Parameters.Add("@TfTo", SqlDbType.VarChar, 50).Value = _TransferTo
            SqlCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = _AmountRealizationTransfer
            SqlCmd.Parameters.Add("@RekQNB", SqlDbType.VarChar, 20).Value = _RekQNB
            SqlCmd.Parameters.Add("@FkPKS", SqlDbType.BigInt).Value = _FkPks
            SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 20).Value = _PksRealizationClaim
            SqlCmd.Parameters.Add("@EmpName", SqlDbType.VarChar, 50).Value = _NameEmployee
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankName", SqlDbType.VarChar, 100).Value = _BankName
            SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 20).Value = _AccNoRealizationEmployee
            SqlCmd.Parameters.Add("@AccName", SqlDbType.VarChar, 100).Value = _AccNameRealizationEmployee
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealization_Insert @ClaimCode,@FkBranch, @FkClaim, @TfTo, @Amount, @RekQNB, @FkPKS, @PKS,@EmpName,@FkBank,@BankName,@AccNo,@AccName,@FkCurrency, @PIC, @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtRealization.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_CashAdvanceRequest", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@TransactionType_CashAdvance", SqlDbType.VarChar, 50).Value = _dtRealization.Rows(i).Item("TransactionType_CARequest").ToString
                SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtRealization.Rows(i).Item("TransactionDateCARequest").ToString
                SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _dtRealization.Rows(i).Item("LocationCARequest").ToString
                'SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtStaff.Rows(i).Item("FkCurrency").ToString
                SqlCmd.Parameters.Add("@Amount_CashAdvance", SqlDbType.Decimal).Value = _dtRealization.Rows(i).Item("Amount_CARequest").ToString
                SqlCmd.Parameters.Add("@Description_CashAdvance", SqlDbType.VarChar, 50).Value = _dtRealization.Rows(i).Item("PurposeCARequest").ToString
                SqlCmd.Parameters.Add("@Comment", SqlDbType.VarChar, -1).Value = _dtRealization.Rows(i).Item("CommentCARequest").ToString
                SqlCmd.Parameters.Add("@NoGl", SqlDbType.VarChar, 20).Value = _dtRealization.Rows(i).Item("No_GLCARequest").ToString
                SqlCmd.Parameters.Add("@FkGl", SqlDbType.BigInt).Value = _dtRealization.Rows(i).Item("Fk_GLCARequest").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CashAdvanceRealizationDetail_Insert @Fk_CashAdvanceRequest, @TransactionType_CashAdvance, @Date, @Location,@Amount_CashAdvance, @Description_CashAdvance, @Comment, @NoGl, @FkGl"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next



            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_CashAdvanceRealization_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "CashAdvanceRealizationDocument_insert" & _
                                            " @Fk_CashAdvanceRealization_Id," & _
                                            " @documentNo," & _
                                            " @fileName," & _
                                            " @contentType," & _
                                            " @isiFile," & _
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()

                End If
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally

            SqlConn.Close()
            SqlConn.Dispose()

            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditCashAdvanceRealization(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkClaim", SqlDbType.BigInt).Value = _FkCashAdvanceRequest
            SqlCmd.Parameters.Add("@TfTo", SqlDbType.VarChar, 50).Value = _TransferTo
            SqlCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = _AmountRealizationTransfer
            SqlCmd.Parameters.Add("@RekQNB", SqlDbType.VarChar, 20).Value = _RekQNB
            SqlCmd.Parameters.Add("@FkPKS", SqlDbType.BigInt).Value = _FkPks
            SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 20).Value = _PksRealizationClaim
            SqlCmd.Parameters.Add("@EmpName", SqlDbType.VarChar, 50).Value = _NameEmployee
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankName", SqlDbType.VarChar, 100).Value = _BankName
            SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 20).Value = _AccNoRealizationEmployee
            SqlCmd.Parameters.Add("@AccName", SqlDbType.VarChar, 100).Value = _AccNameRealizationEmployee
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealization_Edit @Pk,@FkBranch, @FkClaim, @TfTo, @Amount, @RekQNB, @FkPKS, @PKS,@EmpName,@FkBank,@BankName,@AccNo,@AccName,@FkCurrency, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_CashAdvanceRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealizationDetail_Delete @Fk_CashAdvanceRequest"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtRealization.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_CashAdvanceRequest", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@TransactionType_CashAdvance", SqlDbType.VarChar, 50).Value = _dtRealization.Rows(i).Item("TransactionType_Realization").ToString
                SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtRealization.Rows(i).Item("TransactionDate_Realization").ToString
                SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _dtRealization.Rows(i).Item("Location_Realization").ToString
                'SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtRealization.Rows(i).Item("FkCurrency").ToString
                SqlCmd.Parameters.Add("@Amount_CashAdvance", SqlDbType.Decimal).Value = _dtRealization.Rows(i).Item("Amount_Realization").ToString
                SqlCmd.Parameters.Add("@Description_CashAdvance", SqlDbType.VarChar, 50).Value = _dtRealization.Rows(i).Item("Purpose_Realization").ToString
                SqlCmd.Parameters.Add("@Comment", SqlDbType.VarChar, -1).Value = _dtRealization.Rows(i).Item("Comment_Realization").ToString
                SqlCmd.Parameters.Add("@NoGl", SqlDbType.VarChar, 20).Value = _dtRealization.Rows(i).Item("No_GLRealization").ToString
                SqlCmd.Parameters.Add("@FkGl", SqlDbType.BigInt).Value = _dtRealization.Rows(i).Item("Fk_GLRealization").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "CashAdvanceRealizationDetail_Insert @Fk_CashAdvanceRequest, @TransactionType_CashAdvance, @Date, @Location,@Amount_CashAdvance, @Description_CashAdvance, @Comment, @NoGl, @FkGl"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next



            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_CashAdvanceRealization_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealizationDocument_delete @Fk_CashAdvanceRealization_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_CashAdvanceRealization_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "CashAdvanceRealizationDocument_insert" & _
                                            " @Fk_CashAdvanceRealization_Id," & _
                                            " @documentNo," & _
                                            " @fileName," & _
                                            " @contentType," & _
                                            " @isiFile," & _
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()

                End If
            Next
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()

            'SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveCashAdvanceRealization(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CashAdvanceRealization_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

    Public Function ApproveCashAdvanceRealization(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CashAdvanceRealization_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function PendingCashAdvanceRealization(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CashAdvanceRealization_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectCashAdvanceRealization(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CashAdvanceRealization_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _FkBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CashAdvanceRealization_GetLasRunningNumber @Branch"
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

End Class
