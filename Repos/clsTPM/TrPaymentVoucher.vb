Imports System.Data.SqlClient

Public Class TrPaymentVoucher
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _FkPaymentRequest As Int64
    Dim _FkBranch As Int64
    Dim _Description As String
    Dim _FkCurrency As Int64
    Dim _CurrencyRate As Decimal
    Dim _CashValue As Decimal
    Dim _ChequeValue As Decimal
    Dim _ChequeDueDate As DateTime
    Dim _ChequeNo As String
    Dim _CreditAccountValue As Decimal
    Dim _CreditAccountNo As String
    Dim _TransferValue As Int64
    Dim _TransferDate As DateTime
    Dim _TransferNo As String
    Dim _TransferBank As Int64
    Dim _FkItemGroup As Int64
    Dim _CreatorBranch As Int64
    Dim _CreatorPosition As Int64
    Dim _CreatorBy As String
    Dim _CreatorDate As DateTime
    Dim _LastEditorBranch As Int64
    Dim _LastEditorPosition As Int64
    Dim _LastEditorBy As String
    Dim _LastEditorDate As DateTime
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _isCreatedNextProcess As Boolean
    Dim _ApprovalStatus As String
    Dim _ApprovalRemarks As String
    Dim _ApprovalLevel As Integer
    Dim _ApproverBranch As Int64
    Dim _ApproverPosition As Int64
    Dim _AlternateBranch As Int64
    Dim _AlternatePosition As Int64
    Dim _Approval_by_Fincon As String
    Dim _IsCheckedReject As Boolean
    Dim _RejectRemarks As String
    Dim _Version As Integer
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String

    Dim _strSearch2 As String
    Dim _strStaffSearch As String
    Dim _strCashSearch As String
    Dim _strPettySearch As String
    Dim _strPaymentSearch As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As String
    Dim _DatePaymentRequest As DateTime
    Dim _CodeBranch As String
    Dim _NameBranch As String
    Dim _CodeApproverBranch As String
    Dim _NameApproverBranch As String
    Dim _CodeApproverPosition As String
    Dim _NameApproverPosition As String
    Dim _CodeAlternateBranch As String
    Dim _NameAlternateBranch As String
    Dim _CodeAlternatePosition As String
    Dim _NameAlternatePosition As String
    Dim _CodeTransferBank As String
    Dim _NameTransferBank As String
    Dim _NameCurrency As String
    Dim _InvoiceNo As String
    'Dim _CodePurchaseOrder As String
    Dim _CodePaymentRequest As String
    Dim _PaymentValuePaymentRequest As String
    Dim _isHeadOffice As String
    Dim _FullName As String
    Dim _TotalPaymentVoucher As Decimal
    Dim _FkStaffClaim As Int64
    Dim _ClaimCode As String
    Dim _dtProposed As DataTable
    Dim _FkPettyCash As Int64
    Dim _FkCashAdvance As Int64
    Dim _FkVendor As Int64
    Dim _FkBank As Int64
    Dim _dtDocument As DataTable
    Dim _ckDepre As Boolean


    Dim _BankNamePV As String
    Dim _AccountNoPV As String
    Dim _AccountNamePV As String
    Dim _CurrencyPV As String
    Dim _ResidentTypePV As String
    Dim _CountryPV As String
    Dim _BranchBankPV As String
    Dim _DescriptionBankPV As String
    Dim _isCheckList As Boolean

    Dim _Approval_Remarks_Fincon As String
#End Region

#Region "Property"
    Public Property DescriptionBankPV() As String
        Get
            DescriptionBankPV = _DescriptionBankPV
        End Get
        Set(ByVal value As String)
            _DescriptionBankPV = value
        End Set
    End Property
    Public Property Approval_Remarks_Fincon() As String
        Get
            Approval_Remarks_Fincon = _Approval_Remarks_Fincon
        End Get
        Set(ByVal value As String)
            _Approval_Remarks_Fincon = value
        End Set
    End Property
    Public Property RejectRemarks() As String
        Get
            RejectRemarks = _RejectRemarks
        End Get
        Set(ByVal value As String)
            _RejectRemarks = value
        End Set
    End Property
    Public Property ckDepre() As Boolean
        Get
            ckDepre = _ckDepre
        End Get
        Set(ByVal value As Boolean)
            _ckDepre = value
        End Set
    End Property
    Public Property isCheckList() As Boolean
        Get
            isCheckList = _isCheckList
        End Get
        Set(ByVal value As Boolean)
            _isCheckList = value
        End Set
    End Property
    Public Property IsCheckedReject() As Boolean
        Get
            IsCheckedReject = _IsCheckedReject
        End Get
        Set(ByVal value As Boolean)
            _IsCheckedReject = value
        End Set
    End Property
    Public Property BranchBankPV() As String
        Get
            BranchBankPV = _BranchBankPV
        End Get
        Set(ByVal value As String)
            _BranchBankPV = value
        End Set
    End Property
    Public Property CountryPV() As String
        Get
            CountryPV = _CountryPV
        End Get
        Set(ByVal value As String)
            _CountryPV = value
        End Set
    End Property
    Public Property ResidentTypePV() As String
        Get
            ResidentTypePV = _ResidentTypePV
        End Get
        Set(ByVal value As String)
            _ResidentTypePV = value
        End Set
    End Property
    Public Property CurrencyPV() As String
        Get
            CurrencyPV = _CurrencyPV
        End Get
        Set(ByVal value As String)
            _CurrencyPV = value
        End Set
    End Property
    Public Property AccountNamePV() As String
        Get
            AccountNamePV = _AccountNamePV
        End Get
        Set(ByVal value As String)
            _AccountNamePV = value
        End Set
    End Property
    Public Property AccountNoPV() As String
        Get
            AccountNoPV = _AccountNoPV
        End Get
        Set(ByVal value As String)
            _AccountNoPV = value
        End Set
    End Property
    Public Property BankNamePV() As String
        Get
            BankNamePV = _BankNamePV
        End Get
        Set(ByVal value As String)
            _BankNamePV = value
        End Set
    End Property


    Public Property dtProposed() As DataTable
        Get

            dtProposed = _dtProposed
        End Get
        Set(ByVal value As DataTable)
            _dtProposed = value

        End Set
    End Property
    Public Property dtDocument() As DataTable
        Get

            dtDocument = _dtDocument
        End Get
        Set(ByVal value As DataTable)
            _dtDocument = value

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

    Public Property FkBank() As Int64
        Get
            FkBank = _FkBank
        End Get
        Set(ByVal value As Int64)
            _FkBank = value
        End Set
    End Property

    Public Property FkPettyCash() As Int64
        Get
            FkPettyCash = _FkPettyCash
        End Get
        Set(ByVal value As Int64)
            _FkPettyCash = value
        End Set
    End Property
    Public Property FkCashAdvance() As Int64
        Get
            FkCashAdvance = _FkCashAdvance
        End Get
        Set(ByVal value As Int64)
            _FkCashAdvance = value
        End Set
    End Property
    Public Property FkVendor() As Int64
        Get
            FkVendor = _FkVendor
        End Get
        Set(ByVal value As Int64)
            _FkVendor = value
        End Set
    End Property

    Public Property FkStaffClaim() As Int64
        Get
            FkStaffClaim = _FkStaffClaim
        End Get
        Set(ByVal value As Int64)
            _FkStaffClaim = value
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

    Public Property ClaimCode() As String
        Get
            ClaimCode = _ClaimCode
        End Get
        Set(ByVal value As String)
            _ClaimCode = value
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
    Public Property TotalPaymentVoucher() As Decimal
        Get
            TotalPaymentVoucher = _TotalPaymentVoucher
        End Get
        Set(ByVal value As Decimal)
            _TotalPaymentVoucher = value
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

    Public Property FkPaymentRequest() As Int64
        Get
            FkPaymentRequest = _FkPaymentRequest
        End Get
        Set(ByVal value As Int64)
            _FkPaymentRequest = value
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

    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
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

    Public Property CurrencyRate() As Decimal
        Get
            CurrencyRate = _CurrencyRate
        End Get
        Set(ByVal value As Decimal)
            _CurrencyRate = value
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

    Public Property TransferValue() As Int64
        Get
            TransferValue = _TransferValue
        End Get
        Set(ByVal value As Int64)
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

    Public Property FkItemGroup() As Int64
        Get
            FkItemGroup = _FkItemGroup
        End Get
        Set(ByVal value As Int64)
            _FkItemGroup = value
        End Set
    End Property

    Public ReadOnly Property CreatorBranch() As Int64
        Get
            CreatorBranch = _CreatorBranch
        End Get
    End Property

    Public ReadOnly Property CreatorPosition() As Int64
        Get
            CreatorPosition = _CreatorPosition
        End Get
    End Property

    Public ReadOnly Property CreatorBy() As String
        Get
            CreatorBy = _CreatorBy
        End Get
    End Property

    Public ReadOnly Property CreatorDate() As DateTime
        Get
            CreatorDate = _CreatorDate
        End Get
    End Property

    Public ReadOnly Property LastEditorBranch() As Int64
        Get
            LastEditorBranch = _LastEditorBranch
        End Get
    End Property

    Public ReadOnly Property LastEditorPosition() As Int64
        Get
            LastEditorPosition = _LastEditorPosition
        End Get
    End Property

    Public ReadOnly Property LastEditorBy() As String
        Get
            LastEditorBy = _LastEditorBy
        End Get
    End Property

    Public ReadOnly Property LastEditorDate() As DateTime
        Get
            LastEditorDate = _LastEditorDate
        End Get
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

    Public Property isCreatedNextProcess() As Boolean
        Get
            isCreatedNextProcess = _isCreatedNextProcess
        End Get
        Set(ByVal value As Boolean)
            _isCreatedNextProcess = value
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

    Public Property ApproverBranch() As Int64
        Get
            ApproverBranch = _ApproverBranch
        End Get
        Set(ByVal value As Int64)
            _ApproverBranch = value
        End Set
    End Property

    Public Property ApproverPosition() As Int64
        Get
            ApproverPosition = _ApproverPosition
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition = value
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
    Public Property Approval_by_Fincon() As String
        Get
            Approval_by_Fincon = _Approval_by_Fincon
        End Get
        Set(ByVal value As String)
            _Approval_by_Fincon = value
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
    Public Property strStaffSearch() As String
        Get
            strStaffSearch = _strStaffSearch
        End Get
        Set(ByVal value As String)
            _strStaffSearch = value
        End Set
    End Property
    Public Property strCashSearch() As String
        Get
            strCashSearch = _strCashSearch
        End Get
        Set(ByVal value As String)
            _strCashSearch = value
        End Set
    End Property
    Public Property strPettySearch() As String
        Get
            strPettySearch = _strPettySearch
        End Get
        Set(ByVal value As String)
            _strPettySearch = value
        End Set
    End Property
    Public Property strPaymentSearch() As String
        Get
            strPaymentSearch = _strPaymentSearch
        End Get
        Set(ByVal value As String)
            _strPaymentSearch = value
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

    'Public Property CodePaymentRequest() As String
    '    Get
    '        CodePaymentRequest = _CodePaymentRequest
    '    End Get
    '    Set(ByVal value As String)
    '        _CodePaymentRequest = value
    '    End Set
    'End Property

    Public Property DatePaymentRequest() As DateTime
        Get
            DatePaymentRequest = _DatePaymentRequest
        End Get
        Set(ByVal value As DateTime)
            _DatePaymentRequest = value
        End Set
    End Property

    Public Property CodeBranch() As String
        Get
            CodeBranch = _CodeBranch
        End Get
        Set(ByVal value As String)
            _CodeBranch = value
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

    Public Property CodeApproverBranch() As String
        Get
            CodeApproverBranch = _CodeApproverBranch
        End Get
        Set(ByVal value As String)
            _CodeApproverBranch = value
        End Set
    End Property

    Public Property NameApproverBranch() As String
        Get
            NameApproverBranch = _NameApproverBranch
        End Get
        Set(ByVal value As String)
            _NameApproverBranch = value
        End Set
    End Property

    Public Property CodeApproverPosition() As String
        Get
            CodeApproverPosition = _CodeApproverPosition
        End Get
        Set(ByVal value As String)
            _CodeApproverPosition = value
        End Set
    End Property

    Public Property NameApproverPosition() As String
        Get
            NameApproverPosition = _NameApproverPosition
        End Get
        Set(ByVal value As String)
            _NameApproverPosition = value
        End Set
    End Property

    Public Property CodeAlternateBranch() As String
        Get
            CodeAlternateBranch = _CodeAlternateBranch
        End Get
        Set(ByVal value As String)
            _CodeAlternateBranch = value
        End Set
    End Property

    Public Property NameAlternateBranch() As String
        Get
            NameAlternateBranch = _NameAlternateBranch
        End Get
        Set(ByVal value As String)
            _NameAlternateBranch = value
        End Set
    End Property

    Public Property CodeAlternatePosition() As String
        Get
            CodeAlternatePosition = _CodeAlternatePosition
        End Get
        Set(ByVal value As String)
            _CodeAlternatePosition = value
        End Set
    End Property

    Public Property NameAlternatePosition() As String
        Get
            NameAlternatePosition = _NameAlternatePosition
        End Get
        Set(ByVal value As String)
            _NameAlternatePosition = value
        End Set
    End Property

    Public Property CodeTransferBank() As String
        Get
            CodeTransferBank = _CodeTransferBank
        End Get
        Set(ByVal value As String)
            _CodeTransferBank = value
        End Set
    End Property

    Public Property NameTransferBank() As String
        Get
            NameTransferBank = _NameTransferBank
        End Get
        Set(ByVal value As String)
            _NameTransferBank = value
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

    Public Property NameCurrency() As String
        Get
            NameCurrency = _NameCurrency
        End Get
        Set(ByVal value As String)
            _NameCurrency = value
        End Set
    End Property

    Public Property InvoiceNo() As String
        Get
            InvoiceNo = _InvoiceNo
        End Get
        Set(ByVal value As String)
            _InvoiceNo = value
        End Set
    End Property

    Public Property CodePaymentRequest() As String
        Get
            CodePaymentRequest = _CodePaymentRequest
        End Get
        Set(ByVal value As String)
            _CodePaymentRequest = value
        End Set
    End Property

    Public Property PaymentValuePaymentRequest() As String
        Get
            PaymentValuePaymentRequest = _PaymentValuePaymentRequest
        End Get
        Set(ByVal value As String)
            _PaymentValuePaymentRequest = value
        End Set
    End Property

    Public Property IsHeadOffice() As String
        Get
            IsHeadOffice = _isHeadOffice
        End Get
        Set(ByVal value As String)
            _isHeadOffice = value
        End Set
    End Property
#End Region

#Region "Retrieve"

    Public Function RetrieveUploadSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            'SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            'SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            'SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Report_Upload @Code, @Name"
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

    Public Function RetrieveTransactionListSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            'SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            'SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            'SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Report_TransactionList @Code, @Name"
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

    Public Function PaymentVoucherDocumentDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FKPaymentVoucherDocument", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "PaymentVoucherDocument_Retrieve @FKPaymentVoucherDocument"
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
    Public Function CheckPaymentVoucher(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Check @Code"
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

    Public Function RetrievePaymentVoucher(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_PaymentVoucher")) Then _Code = SqlDr("Code_PaymentVoucher")
                If Not IsDBNull(SqlDr("Date_PaymentVoucher")) Then _TDate = SqlDr("Date_PaymentVoucher")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_PaymentRequest")) Then _FkPaymentRequest = SqlDr("Fk_PaymentRequest")
                If Not IsDBNull(SqlDr("Description_PaymentVoucher")) Then _Description = SqlDr("Description_PaymentVoucher")
                If Not IsDBNull(SqlDr("Fk_Currency")) Then _FkCurrency = SqlDr("Fk_Currency")
                If Not IsDBNull(SqlDr("CurrencyRate_PaymentVoucher")) Then _CurrencyRate = SqlDr("CurrencyRate_PaymentVoucher")
                If Not IsDBNull(SqlDr("CashValue_PaymentVoucher")) Then _CashValue = SqlDr("CashValue_PaymentVoucher")
                If Not IsDBNull(SqlDr("ChequeValue_PaymentVoucher")) Then _ChequeValue = SqlDr("ChequeValue_PaymentVoucher")
                If Not IsDBNull(SqlDr("ChequeDueDate_PaymentVoucher")) Then _ChequeDueDate = SqlDr("ChequeDueDate_PaymentVoucher")
                If Not IsDBNull(SqlDr("ChequeNo_PaymentVoucher")) Then _ChequeNo = SqlDr("ChequeNo_PaymentVoucher")
                If Not IsDBNull(SqlDr("CreditAccountValue_PaymentVoucher")) Then _CreditAccountValue = SqlDr("CreditAccountValue_PaymentVoucher")
                If Not IsDBNull(SqlDr("CreditAccountNo_PaymentVoucher")) Then _CreditAccountNo = SqlDr("CreditAccountNo_PaymentVoucher")
                If Not IsDBNull(SqlDr("TransferValue_PaymentVoucher")) Then _TransferValue = SqlDr("TransferValue_PaymentVoucher")
                If Not IsDBNull(SqlDr("TransferDate_PaymentVoucher")) Then _TransferDate = SqlDr("TransferDate_PaymentVoucher")
                If Not IsDBNull(SqlDr("TransferNo_PaymentVoucher")) Then _TransferNo = SqlDr("TransferNo_PaymentVoucher")
                If Not IsDBNull(SqlDr("Name_Bank")) Then _TransferBank = SqlDr("Name_Bank")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_PaymentVoucher")) Then _ApprovalStatus = SqlDr("ApprovalStatus_PaymentVoucher")
                If Not IsDBNull(SqlDr("ApprovalRemarks_PaymentVoucher")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_PaymentVoucher")
                If Not IsDBNull(SqlDr("ApprovalLevel_PaymentVoucher")) Then _ApprovalLevel = SqlDr("ApprovalLevel_PaymentVoucher")
                If Not IsDBNull(SqlDr("ApproverBranch_PaymentVoucher")) Then _ApproverBranch = SqlDr("ApproverBranch_PaymentVoucher")
                If Not IsDBNull(SqlDr("ApproverPosition_PaymentVoucher")) Then _ApproverPosition = SqlDr("ApproverPosition_PaymentVoucher")
                If Not IsDBNull(SqlDr("AlternateBranch_PaymentVoucher")) Then _AlternateBranch = SqlDr("AlternateBranch_PaymentVoucher")
                If Not IsDBNull(SqlDr("AlternatePosition_PaymentVoucher")) Then _AlternatePosition = SqlDr("AlternatePosition_PaymentVoucher")
                If Not IsDBNull(SqlDr("Approval_by_Fincon")) Then _Approval_by_Fincon = SqlDr("Approval_by_Fincon")
                If Not IsDBNull(SqlDr("CodeApproverBranch")) Then _CodeApproverBranch = SqlDr("CodeApproverBranch")
                If Not IsDBNull(SqlDr("NameApproverBranch")) Then _NameApproverBranch = SqlDr("NameApproverBranch")
                If Not IsDBNull(SqlDr("CodeAlternateBranch")) Then _CodeAlternateBranch = SqlDr("CodeAlternateBranch")
                If Not IsDBNull(SqlDr("NameAlternateBranch")) Then _NameAlternateBranch = SqlDr("NameAlternateBranch")
                If Not IsDBNull(SqlDr("CodeApproverPosition")) Then _CodeApproverPosition = SqlDr("CodeApproverPosition")
                If Not IsDBNull(SqlDr("NameApproverPosition")) Then _NameApproverPosition = SqlDr("NameApproverPosition")
                If Not IsDBNull(SqlDr("CodeAlternatePosition")) Then _CodeAlternatePosition = SqlDr("CodeAlternatePosition")
                If Not IsDBNull(SqlDr("NameAlternatePosition")) Then _NameAlternatePosition = SqlDr("NameAlternatePosition")
                If Not IsDBNull(SqlDr("Name_Currency")) Then _NameCurrency = SqlDr("Name_Currency")
                If Not IsDBNull(SqlDr("InvoiceNo_PaymentRequest")) Then _InvoiceNo = SqlDr("InvoiceNo_PaymentRequest")
                If Not IsDBNull(SqlDr("Code_PaymentRequest")) Then _CodePaymentRequest = SqlDr("Code_PaymentRequest")
                If Not IsDBNull(SqlDr("paymentValue_PaymentRequest")) Then _PaymentValuePaymentRequest = SqlDr("paymentValue_PaymentRequest")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("TotalPaymentVoucher")) Then _TotalPaymentVoucher = SqlDr("TotalPaymentVoucher")
                If Not IsDBNull(SqlDr("ClaimCode")) Then _ClaimCode = SqlDr("ClaimCode")
                If Not IsDBNull(SqlDr("Fk_StaffClaim")) Then _FkStaffClaim = SqlDr("Fk_StaffClaim")
                If Not IsDBNull(SqlDr("Fk_Vendor")) Then _FkVendor = SqlDr("Fk_Vendor")
                If Not IsDBNull(SqlDr("Fk_Bank")) Then _FkBank = SqlDr("Fk_Bank")
                If Not IsDBNull(SqlDr("BankNamePV")) Then _BankNamePV = SqlDr("BankNamePV")
                If Not IsDBNull(SqlDr("AccountNoPV")) Then _AccountNoPV = SqlDr("AccountNoPV")
                If Not IsDBNull(SqlDr("AccountNamePV")) Then _AccountNamePV = SqlDr("AccountNamePV")
                If Not IsDBNull(SqlDr("CurrencyPV")) Then _CurrencyPV = SqlDr("CurrencyPV")
                If Not IsDBNull(SqlDr("ResidentTypePV")) Then _ResidentTypePV = SqlDr("ResidentTypePV")
                If Not IsDBNull(SqlDr("CountryPV")) Then _CountryPV = SqlDr("CountryPV")
                If Not IsDBNull(SqlDr("BranchPV")) Then _BranchBankPV = SqlDr("BranchPV")
                If Not IsDBNull(SqlDr("DescriptionBankPV")) Then _DescriptionBankPV = SqlDr("DescriptionBankPV")

                'If Not IsDBNull(SqlDr("CashAdvanceRequestCode")) Then _DescriptionBankPV = SqlDr("CashAdvanceRequestCode")
                If Not IsDBNull(SqlDr("Fk_CashAdvance")) Then _FkCashAdvance = SqlDr("Fk_CashAdvance")



                If Not IsDBNull(SqlDr("Fk_PettyCash")) Then _FkPettyCash = SqlDr("Fk_PettyCash")
                If Not IsDBNull(SqlDr("isDepreciation")) Then _ckDepre = SqlDr("isDepreciation")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePaymentVoucherSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@CodeStaff", SqlDbType.VarChar, 50).Value = _strStaffSearch
            SqlCmd.Parameters.Add("@CodeCash", SqlDbType.VarChar, 50).Value = _strCashSearch
            SqlCmd.Parameters.Add("@CodePetty", SqlDbType.VarChar, 50).Value = _strPettySearch
            SqlCmd.Parameters.Add("@CodePaymentRequest", SqlDbType.VarChar, 50).Value = _strPaymentSearch
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_RetrieveBySearch @Code,@CodeStaff,@CodeCash,@CodePetty,@CodePaymentRequest, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrievePaymentVoucherPOPUP(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_RetrieveAllPopUp @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePaymentVoucherSearchPOPUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            'SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_RetrieveBySearchPOPUp @Code,  @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CreatePaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _FkPaymentRequest
            SqlCmd.Parameters.Add("@FkStaffClaim", SqlDbType.BigInt).Value = _FkStaffClaim
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = ""
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 1
            SqlCmd.Parameters.Add("@CashValue", SqlDbType.Decimal).Value = _CashValue
            SqlCmd.Parameters.Add("@ChequeValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@ChequeDueDate", SqlDbType.DateTime).Value = "1900-01-01"
            SqlCmd.Parameters.Add("@ChequeNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@CreditAccountValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@CreditAccountNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@TransferValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@TransferDate", SqlDbType.DateTime).Value = "1900-01-01"
            SqlCmd.Parameters.Add("@TransferNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@TransferBank", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.Parameters.Add("@FkPettyCash", SqlDbType.BigInt).Value = _FkPettyCash
            SqlCmd.Parameters.Add("@FkCashAdvance", SqlDbType.BigInt).Value = _FkCashAdvance
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor

            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankNamePV", SqlDbType.VarChar, 100).Value = _BankNamePV
            SqlCmd.Parameters.Add("@AccountNoPV", SqlDbType.VarChar, 50).Value = _AccountNoPV
            SqlCmd.Parameters.Add("@AccountNamePV", SqlDbType.VarChar, 100).Value = _AccountNamePV
            SqlCmd.Parameters.Add("@CurrencyPV", SqlDbType.VarChar, 20).Value = _CurrencyPV
            SqlCmd.Parameters.Add("@ResidentTypePV", SqlDbType.VarChar, 5).Value = _ResidentTypePV
            SqlCmd.Parameters.Add("@CountryPV", SqlDbType.VarChar, 50).Value = _CountryPV
            SqlCmd.Parameters.Add("@BranchPV", SqlDbType.VarChar, 50).Value = _BranchBankPV
            SqlCmd.Parameters.Add("@DescriptionBankPV", SqlDbType.VarChar, 500).Value = _DescriptionBankPV
            SqlCmd.Parameters.Add("@ckDepre", SqlDbType.Bit).Value = _ckDepre




            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Insert @Code, @FkPaymentRequest,@FkStaffClaim, @FkBranch, @Description, @FkCurrency, " &
                                                    " @CurrencyRate, @CashValue, @ChequeValue, @ChequeDueDate, @ChequeNo, " &
                                                    " @CreditAccountValue, @CreditAccountNo, @TransferValue, @TransferDate, " &
                                                    " @TransferNo, @TransferBank, @PIC, @PICBranch, @PICPosition, @FkPettyCash, @FkCashAdvance, @InvoiceNo, @FkVendor, " &
                                                    " @FkBank,@BankNamePV,@AccountNoPV,@AccountNamePV,@CurrencyPV,@ResidentTypePV,@CountryPV,@BranchPV,@DescriptionBankPV, @ckDepre"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CodePaymentRequest", SqlDbType.BigInt).Value = _FkPaymentRequest
            SqlCmd.Parameters.Add("@CodeStaffClaim", SqlDbType.BigInt).Value = _FkStaffClaim
            SqlCmd.Parameters.Add("@CodeCashAdvance", SqlDbType.BigInt).Value = _FkCashAdvance
            SqlCmd.Parameters.Add("@CodePettyCash", SqlDbType.BigInt).Value = _FkPettyCash
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucherProposed_delete @CodePaymentRequest, @CodeStaffClaim, @CodeCashAdvance,@CodePettyCash"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtProposed.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _dtProposed.Rows(i).Item("ProposedJournalCode")
                    .Parameters.Add("@FkProposedJournal", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_ProposedJournal")
                    .Parameters.Add("@FkGLProposedJournalDetail", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_GLProposedJournalDetail")
                    .Parameters.Add("@GLNo", SqlDbType.VarChar, 50).Value = _dtProposed.Rows(i).Item("GLNo")
                    .Parameters.Add("@GLName", SqlDbType.VarChar, 255).Value = _dtProposed.Rows(i).Item("GLName")
                    .Parameters.Add("@FkTransactionCurrency", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_TransactionCurrency")
                    .Parameters.Add("@CodeCurrencyTrans", SqlDbType.VarChar, 30).Value = _dtProposed.Rows(i).Item("Code_CurrencyTrans")
                    .Parameters.Add("@TransactionRate", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("TransactionRate")
                    .Parameters.Add("@ValueProposedJournalDetail", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetail")

                    .Parameters.Add("@FkFunctionalCurrency", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_FunctionalCurrency")
                    .Parameters.Add("@CodeCurrencyFunctional", SqlDbType.VarChar, 30).Value = _dtProposed.Rows(i).Item("Code_CurrencyFunctional")
                    .Parameters.Add("@FunctionalRate", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("FunctionalRate")
                    .Parameters.Add("@ValueProposedJournalDetailFunctional", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetailFunctional")
                    .Parameters.Add("@AccountSide", SqlDbType.VarChar, 2).Value = _dtProposed.Rows(i).Item("AccountSide_ProposedJournalDetail")
                    .Parameters.Add("@CostCenter", SqlDbType.VarChar, 20).Value = _dtProposed.Rows(i).Item("Code_Branch")

                    If FkCurrency = 1 Then
                        .Parameters.Add("@ValueUpload", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("ValueUpload")
                    Else
                        .Parameters.Add("@ValueUpload", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetailFunctional")
                    End If



                    .CommandType = CommandType.Text
                    .CommandText = "PaymentVoucherProposed_Insert @Code,@FkProposedJournal, @FkGLProposedJournalDetail,@GLNo,@GLName,@FkTransactionCurrency," &
                    "@CodeCurrencyTrans,@TransactionRate,@ValueProposedJournalDetail,@FkFunctionalCurrency,@CodeCurrencyFunctional,@FunctionalRate,@ValueProposedJournalDetailFunctional,@AccountSide,@CostCenter,@ValueUpload"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next



            For i As Integer = 0 To _dtDocument.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtDocument.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentVoucherDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtDocument.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtDocument.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtDocument.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtDocument.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentVoucherDocument_insert" &
                                            " @Fk_PaymentVoucherDocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'If _isCheckList = True Then

            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            '    SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "UpdateStatusPV @Pk,@Approval_Remarks_Fincon"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()

            'End If



            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreatePaymentVoucherReject(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _FkPaymentRequest
            SqlCmd.Parameters.Add("@FkStaffClaim", SqlDbType.BigInt).Value = _FkStaffClaim
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = ""
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 1
            SqlCmd.Parameters.Add("@CashValue", SqlDbType.Decimal).Value = _CashValue
            SqlCmd.Parameters.Add("@ChequeValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@ChequeDueDate", SqlDbType.DateTime).Value = "1900-01-01"
            SqlCmd.Parameters.Add("@ChequeNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@CreditAccountValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@CreditAccountNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@TransferValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@TransferDate", SqlDbType.DateTime).Value = "1900-01-01"
            SqlCmd.Parameters.Add("@TransferNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@TransferBank", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.Parameters.Add("@FkPettyCash", SqlDbType.BigInt).Value = _FkPettyCash
            SqlCmd.Parameters.Add("@FkCashAdvance", SqlDbType.BigInt).Value = _FkCashAdvance
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor

            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankNamePV", SqlDbType.VarChar, 100).Value = _BankNamePV
            SqlCmd.Parameters.Add("@AccountNoPV", SqlDbType.VarChar, 50).Value = _AccountNoPV
            SqlCmd.Parameters.Add("@AccountNamePV", SqlDbType.VarChar, 100).Value = _AccountNamePV
            SqlCmd.Parameters.Add("@CurrencyPV", SqlDbType.VarChar, 20).Value = _CurrencyPV
            SqlCmd.Parameters.Add("@ResidentTypePV", SqlDbType.VarChar, 5).Value = _ResidentTypePV
            SqlCmd.Parameters.Add("@CountryPV", SqlDbType.VarChar, 50).Value = _CountryPV
            SqlCmd.Parameters.Add("@BranchPV", SqlDbType.VarChar, 50).Value = _BranchBankPV
            SqlCmd.Parameters.Add("@DescriptionBankPV", SqlDbType.VarChar, 500).Value = _DescriptionBankPV
            SqlCmd.Parameters.Add("@ckDepre", SqlDbType.Bit).Value = _ckDepre




            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Insert @Code, @FkPaymentRequest,@FkStaffClaim, @FkBranch, @Description, @FkCurrency, " &
                                                    " @CurrencyRate, @CashValue, @ChequeValue, @ChequeDueDate, @ChequeNo, " &
                                                    " @CreditAccountValue, @CreditAccountNo, @TransferValue, @TransferDate, " &
                                                    " @TransferNo, @TransferBank, @PIC, @PICBranch, @PICPosition, @FkPettyCash, @FkCashAdvance, @InvoiceNo, @FkVendor, " &
                                                    " @FkBank,@BankNamePV,@AccountNoPV,@AccountNamePV,@CurrencyPV,@ResidentTypePV,@CountryPV,@BranchPV,@DescriptionBankPV, @ckDepre"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CodePaymentRequest", SqlDbType.BigInt).Value = _FkPaymentRequest
            SqlCmd.Parameters.Add("@CodeStaffClaim", SqlDbType.BigInt).Value = _FkStaffClaim
            SqlCmd.Parameters.Add("@CodeCashAdvance", SqlDbType.BigInt).Value = _FkCashAdvance
            SqlCmd.Parameters.Add("@CodePettyCash", SqlDbType.BigInt).Value = _FkPettyCash
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucherProposed_delete @CodePaymentRequest, @CodeStaffClaim, @CodeCashAdvance,@CodePettyCash"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtProposed.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _dtProposed.Rows(i).Item("ProposedJournalCode")
                    .Parameters.Add("@FkProposedJournal", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_ProposedJournal")
                    .Parameters.Add("@FkGLProposedJournalDetail", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_GLProposedJournalDetail")
                    .Parameters.Add("@GLNo", SqlDbType.VarChar, 50).Value = _dtProposed.Rows(i).Item("GLNo")
                    .Parameters.Add("@GLName", SqlDbType.VarChar, 255).Value = _dtProposed.Rows(i).Item("GLName")
                    .Parameters.Add("@FkTransactionCurrency", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_TransactionCurrency")
                    .Parameters.Add("@CodeCurrencyTrans", SqlDbType.VarChar, 30).Value = _dtProposed.Rows(i).Item("Code_CurrencyTrans")
                    .Parameters.Add("@TransactionRate", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("TransactionRate")
                    .Parameters.Add("@ValueProposedJournalDetail", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetail")

                    .Parameters.Add("@FkFunctionalCurrency", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_FunctionalCurrency")
                    .Parameters.Add("@CodeCurrencyFunctional", SqlDbType.VarChar, 30).Value = _dtProposed.Rows(i).Item("Code_CurrencyFunctional")
                    .Parameters.Add("@FunctionalRate", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("FunctionalRate")
                    .Parameters.Add("@ValueProposedJournalDetailFunctional", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetailFunctional")
                    .Parameters.Add("@AccountSide", SqlDbType.VarChar, 2).Value = _dtProposed.Rows(i).Item("AccountSide_ProposedJournalDetail")
                    .Parameters.Add("@CostCenter", SqlDbType.VarChar, 20).Value = _dtProposed.Rows(i).Item("Code_Branch")

                    If FkCurrency = 1 Then
                        .Parameters.Add("@ValueUpload", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("ValueUpload")
                    Else
                        .Parameters.Add("@ValueUpload", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetailFunctional")
                    End If



                    .CommandType = CommandType.Text
                    .CommandText = "PaymentVoucherProposed_Insert @Code,@FkProposedJournal, @FkGLProposedJournalDetail,@GLNo,@GLName,@FkTransactionCurrency," &
                    "@CodeCurrencyTrans,@TransactionRate,@ValueProposedJournalDetail,@FkFunctionalCurrency,@CodeCurrencyFunctional,@FunctionalRate,@ValueProposedJournalDetailFunctional,@AccountSide,@CostCenter,@ValueUpload"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next



            For i As Integer = 0 To _dtDocument.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtDocument.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentVoucherDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtDocument.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtDocument.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtDocument.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtDocument.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentVoucherDocument_insert" &
                                            " @Fk_PaymentVoucherDocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'If _isCheckList = True Then

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateStatusPV @Pk,@Approval_Remarks_Fincon"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'End If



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

#Region "updatestaffclaim"
    Public Function UpdateStaffClaim(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _FkStaffClaim
            'SqlCmd.Parameters.Add("@isCheckList", SqlDbType.Bit).Value = _isCheckList
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateStaffClaimPV @Pk, @Approval_by_Fincon, @Approval_Remarks_Fincon"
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

#Region "updatecashadvance"
    Public Function UpdateCashAdvance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _FkCashAdvance
            'SqlCmd.Parameters.Add("@isCheckList", SqlDbType.Bit).Value = _isCheckList
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateCashAdvancePV @Pk, @Approval_by_Fincon, @Approval_Remarks_Fincon"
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

#Region "updatepettycase"
    Public Function UpdatePettyCash(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _FkPettyCash
            'SqlCmd.Parameters.Add("@isCheckList", SqlDbType.Bit).Value = _isCheckList
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdatePettyCashPV @Pk, @Approval_by_Fincon, @Approval_Remarks_Fincon"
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
    Public Function EditPaymentVoucher(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _FkPaymentRequest
            SqlCmd.Parameters.Add("@FkStaffClaim", SqlDbType.BigInt).Value = _FkStaffClaim
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = ""
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 1
            SqlCmd.Parameters.Add("@CashValue", SqlDbType.Decimal).Value = _CashValue
            SqlCmd.Parameters.Add("@ChequeValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@ChequeDueDate", SqlDbType.DateTime).Value = "1900-01-01"
            SqlCmd.Parameters.Add("@ChequeNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@CreditAccountValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@CreditAccountNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@TransferValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@TransferDate", SqlDbType.DateTime).Value = "1900-01-01"
            SqlCmd.Parameters.Add("@TransferNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@TransferBank", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition


            SqlCmd.Parameters.Add("@FkPettyCash", SqlDbType.BigInt).Value = _FkPettyCash
            SqlCmd.Parameters.Add("@FkCashAdvance", SqlDbType.BigInt).Value = _FkCashAdvance
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor

            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankNamePV", SqlDbType.VarChar, 100).Value = _BankNamePV
            SqlCmd.Parameters.Add("@AccountNoPV", SqlDbType.VarChar, 50).Value = _AccountNoPV
            SqlCmd.Parameters.Add("@AccountNamePV", SqlDbType.VarChar, 100).Value = _AccountNamePV
            SqlCmd.Parameters.Add("@CurrencyPV", SqlDbType.VarChar, 20).Value = _CurrencyPV
            SqlCmd.Parameters.Add("@ResidentTypePV", SqlDbType.VarChar, 5).Value = _ResidentTypePV
            SqlCmd.Parameters.Add("@CountryPV", SqlDbType.VarChar, 50).Value = _CountryPV
            SqlCmd.Parameters.Add("@BranchPV", SqlDbType.VarChar, 50).Value = _BranchBankPV
            SqlCmd.Parameters.Add("@DescriptionBankPV", SqlDbType.VarChar, 500).Value = _DescriptionBankPV
            SqlCmd.Parameters.Add("@ckDepre", SqlDbType.Bit).Value = _ckDepre

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Edit  @Pk, @Code, @FkPaymentRequest,@FkStaffClaim, @FkBranch, @Description, @FkCurrency, " &
                                 " @CurrencyRate, @CashValue, @ChequeValue, @ChequeDueDate, @ChequeNo," &
                                 " @CreditAccountValue, @CreditAccountNo, @TransferValue, @TransferDate," &
                                 " @TransferNo, @TransferBank, @PIC, @PICBranch, @PICPosition,@FkPettyCash,@FkCashAdvance,@InvoiceNo,@FkVendor, " &
                                 " @FkBank,@BankNamePV,@AccountNoPV,@AccountNamePV,@CurrencyPV,@ResidentTypePV,@CountryPV,@BranchPV,@DescriptionBankPV, @ckDepre"


            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CodePaymentRequest", SqlDbType.BigInt).Value = _FkPaymentRequest
            SqlCmd.Parameters.Add("@CodeStaffClaim", SqlDbType.BigInt).Value = _FkStaffClaim
            SqlCmd.Parameters.Add("@CodeCashAdvance", SqlDbType.BigInt).Value = _FkCashAdvance
            SqlCmd.Parameters.Add("@CodePettyCash", SqlDbType.BigInt).Value = _FkPettyCash

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucherProposed_delete @CodePaymentRequest, @CodeStaffClaim, @CodeCashAdvance,@CodePettyCash"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtProposed.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _dtProposed.Rows(i).Item("ProposedJournalCode")
                    .Parameters.Add("@FkProposedJournal", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_ProposedJournal")
                    .Parameters.Add("@FkGLProposedJournalDetail", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_GLProposedJournalDetail")
                    .Parameters.Add("@GLNo", SqlDbType.VarChar, 50).Value = _dtProposed.Rows(i).Item("GLNo")
                    .Parameters.Add("@GLName", SqlDbType.VarChar, 255).Value = _dtProposed.Rows(i).Item("GLName")
                    .Parameters.Add("@FkTransactionCurrency", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_TransactionCurrency")
                    .Parameters.Add("@CodeCurrencyTrans", SqlDbType.VarChar, 30).Value = _dtProposed.Rows(i).Item("Code_CurrencyTrans")
                    .Parameters.Add("@TransactionRate", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("TransactionRate")
                    .Parameters.Add("@ValueProposedJournalDetail", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetail")

                    .Parameters.Add("@FkFunctionalCurrency", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_FunctionalCurrency")
                    .Parameters.Add("@CodeCurrencyFunctional", SqlDbType.VarChar, 30).Value = _dtProposed.Rows(i).Item("Code_CurrencyFunctional")
                    .Parameters.Add("@FunctionalRate", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("FunctionalRate")
                    .Parameters.Add("@ValueProposedJournalDetailFunctional", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetailFunctional")
                    .Parameters.Add("@AccountSide", SqlDbType.VarChar, 2).Value = _dtProposed.Rows(i).Item("AccountSide_ProposedJournalDetail")
                    .Parameters.Add("@CostCenter", SqlDbType.VarChar, 20).Value = _dtProposed.Rows(i).Item("Code_Branch")

                    If FkCurrency = 1 Then
                        .Parameters.Add("@ValueUpload", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("ValueUpload")
                    Else
                        .Parameters.Add("@ValueUpload", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetailFunctional")
                    End If



                    .CommandType = CommandType.Text
                    .CommandText = "PaymentVoucherProposed_Insert @Code,@FkProposedJournal, @FkGLProposedJournalDetail,@GLNo,@GLName,@FkTransactionCurrency," &
                    "@CodeCurrencyTrans,@TransactionRate,@ValueProposedJournalDetail,@FkFunctionalCurrency,@CodeCurrencyFunctional,@FunctionalRate,@ValueProposedJournalDetailFunctional,@AccountSide,@CostCenter,@ValueUpload"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next

            SqlCmd = New SqlCommand

            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_PVDocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucherDocument_delete @Fk_PVDocument_Id"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            SqlDr.Close()



            For i As Integer = 0 To _dtDocument.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtDocument.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentVoucherDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtDocument.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtDocument.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtDocument.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtDocument.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentVoucherDocument_insert" &
                                            " @Fk_PaymentVoucherDocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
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
        End Try
    End Function
    Public Function EditPaymentVoucherReject(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _FkPaymentRequest
            SqlCmd.Parameters.Add("@FkStaffClaim", SqlDbType.BigInt).Value = _FkStaffClaim
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = ""
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 1
            SqlCmd.Parameters.Add("@CashValue", SqlDbType.Decimal).Value = _CashValue
            SqlCmd.Parameters.Add("@ChequeValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@ChequeDueDate", SqlDbType.DateTime).Value = "1900-01-01"
            SqlCmd.Parameters.Add("@ChequeNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@CreditAccountValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@CreditAccountNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@TransferValue", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@TransferDate", SqlDbType.DateTime).Value = "1900-01-01"
            SqlCmd.Parameters.Add("@TransferNo", SqlDbType.VarChar, 50).Value = 0
            SqlCmd.Parameters.Add("@TransferBank", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition


            SqlCmd.Parameters.Add("@FkPettyCash", SqlDbType.BigInt).Value = _FkPettyCash
            SqlCmd.Parameters.Add("@FkCashAdvance", SqlDbType.BigInt).Value = _FkCashAdvance
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor

            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankNamePV", SqlDbType.VarChar, 100).Value = _BankNamePV
            SqlCmd.Parameters.Add("@AccountNoPV", SqlDbType.VarChar, 50).Value = _AccountNoPV
            SqlCmd.Parameters.Add("@AccountNamePV", SqlDbType.VarChar, 100).Value = _AccountNamePV
            SqlCmd.Parameters.Add("@CurrencyPV", SqlDbType.VarChar, 20).Value = _CurrencyPV
            SqlCmd.Parameters.Add("@ResidentTypePV", SqlDbType.VarChar, 5).Value = _ResidentTypePV
            SqlCmd.Parameters.Add("@CountryPV", SqlDbType.VarChar, 50).Value = _CountryPV
            SqlCmd.Parameters.Add("@BranchPV", SqlDbType.VarChar, 50).Value = _BranchBankPV
            SqlCmd.Parameters.Add("@DescriptionBankPV", SqlDbType.VarChar, 500).Value = _DescriptionBankPV
            SqlCmd.Parameters.Add("@ckDepre", SqlDbType.Bit).Value = _ckDepre

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Edit  @Pk, @Code, @FkPaymentRequest,@FkStaffClaim, @FkBranch, @Description, @FkCurrency, " &
                                 " @CurrencyRate, @CashValue, @ChequeValue, @ChequeDueDate, @ChequeNo," &
                                 " @CreditAccountValue, @CreditAccountNo, @TransferValue, @TransferDate," &
                                 " @TransferNo, @TransferBank, @PIC, @PICBranch, @PICPosition,@FkPettyCash,@FkCashAdvance,@InvoiceNo,@FkVendor, " &
                                 " @FkBank,@BankNamePV,@AccountNoPV,@AccountNamePV,@CurrencyPV,@ResidentTypePV,@CountryPV,@BranchPV,@DescriptionBankPV, @ckDepre"


            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CodePaymentRequest", SqlDbType.BigInt).Value = _FkPaymentRequest
            SqlCmd.Parameters.Add("@CodeStaffClaim", SqlDbType.BigInt).Value = _FkStaffClaim
            SqlCmd.Parameters.Add("@CodeCashAdvance", SqlDbType.BigInt).Value = _FkCashAdvance
            SqlCmd.Parameters.Add("@CodePettyCash", SqlDbType.BigInt).Value = _FkPettyCash

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucherProposed_delete @CodePaymentRequest, @CodeStaffClaim, @CodeCashAdvance,@CodePettyCash"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtProposed.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _dtProposed.Rows(i).Item("ProposedJournalCode")
                    .Parameters.Add("@FkProposedJournal", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_ProposedJournal")
                    .Parameters.Add("@FkGLProposedJournalDetail", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_GLProposedJournalDetail")
                    .Parameters.Add("@GLNo", SqlDbType.VarChar, 50).Value = _dtProposed.Rows(i).Item("GLNo")
                    .Parameters.Add("@GLName", SqlDbType.VarChar, 255).Value = _dtProposed.Rows(i).Item("GLName")
                    .Parameters.Add("@FkTransactionCurrency", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_TransactionCurrency")
                    .Parameters.Add("@CodeCurrencyTrans", SqlDbType.VarChar, 30).Value = _dtProposed.Rows(i).Item("Code_CurrencyTrans")
                    .Parameters.Add("@TransactionRate", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("TransactionRate")
                    .Parameters.Add("@ValueProposedJournalDetail", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetail")

                    .Parameters.Add("@FkFunctionalCurrency", SqlDbType.BigInt).Value = _dtProposed.Rows(i).Item("Fk_FunctionalCurrency")
                    .Parameters.Add("@CodeCurrencyFunctional", SqlDbType.VarChar, 30).Value = _dtProposed.Rows(i).Item("Code_CurrencyFunctional")
                    .Parameters.Add("@FunctionalRate", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("FunctionalRate")
                    .Parameters.Add("@ValueProposedJournalDetailFunctional", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetailFunctional")
                    .Parameters.Add("@AccountSide", SqlDbType.VarChar, 2).Value = _dtProposed.Rows(i).Item("AccountSide_ProposedJournalDetail")
                    .Parameters.Add("@CostCenter", SqlDbType.VarChar, 20).Value = _dtProposed.Rows(i).Item("Code_Branch")

                    If FkCurrency = 1 Then
                        .Parameters.Add("@ValueUpload", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("ValueUpload")
                    Else
                        .Parameters.Add("@ValueUpload", SqlDbType.Decimal).Value = _dtProposed.Rows(i).Item("Value_ProposedJournalDetailFunctional")
                    End If



                    .CommandType = CommandType.Text
                    .CommandText = "PaymentVoucherProposed_Insert @Code,@FkProposedJournal, @FkGLProposedJournalDetail,@GLNo,@GLName,@FkTransactionCurrency," &
                    "@CodeCurrencyTrans,@TransactionRate,@ValueProposedJournalDetail,@FkFunctionalCurrency,@CodeCurrencyFunctional,@FunctionalRate,@ValueProposedJournalDetailFunctional,@AccountSide,@CostCenter,@ValueUpload"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next

            SqlCmd = New SqlCommand

            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_PVDocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucherDocument_delete @Fk_PVDocument_Id"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            SqlDr.Close()



            For i As Integer = 0 To _dtDocument.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtDocument.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentVoucherDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtDocument.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtDocument.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtDocument.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtDocument.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentVoucherDocument_insert" &
                                            " @Fk_PaymentVoucherDocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateStatusPV @Pk,@Approval_Remarks_Fincon"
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
    Public Function RemovePaymentVoucher(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PaymentVoucher_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
    Public Function ApprovePaymentVoucher(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PaymentVoucher_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function PendingPaymentVoucher(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectPaymentVoucher(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _FkBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentVoucher_GetLasRunningNumber @Branch"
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

#Region "updatestaffclaimapproval"
    Public Function UpdateStaffClaimApproval(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _FkStaffClaim
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateStaffClaimPVApproval @Pk, @Approval_by_Fincon, @Approval_Remarks_Fincon"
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

#Region "updatecashadvanceapproval"
    Public Function UpdateCashAdvanceApproval(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _FkCashAdvance
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateCashAdvancePVApproval @Pk, @Approval_by_Fincon, @Approval_Remarks_Fincon"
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

#Region "updatepettycashapproval"
    Public Function UpdatePettyCashApproval(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _FkPettyCash
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdatePettyCashPVApproval @Pk, @Approval_by_Fincon, @Approval_Remarks_Fincon"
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
