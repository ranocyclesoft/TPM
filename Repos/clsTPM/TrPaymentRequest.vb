Imports System.Data.SqlClient

Public Class TrPaymentRequest
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _FkBranch As Int64
    Dim _FkVendor As Int64
    Dim _InvoiceNo As String
    Dim _FkPurchaseOrder As Int64
    Dim _FkServiceOrder As Int64
    Dim _FkPurchaseOrderTerm As Int64
    Dim _FkServiceOrderTerm As Int64
    Dim _FkCurrency As Int64
    Dim _CurrencyRate As Decimal
    Dim _PaymentValue As Decimal
    Dim _isFullPayed As Boolean
    Dim _Description As String
    Dim _Remaining As Decimal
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
    Dim _Version As Integer
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As String
    Dim _CodeBranch As String
    Dim _NameBranch As String
    Dim _CodePurchaseOrder As String
    Dim _DatePurchaseOrder As DateTime
    Dim _CodeServiceOrder As String
    Dim _DateServiceOrder As DateTime
    Dim _CodeCurrency As String
    Dim _NameCurrency As String
    Dim _CodeApproverBranch As String
    Dim _NameApproverBranch As String
    Dim _CodeApproverPosition As String
    Dim _NameApproverPosition As String
    Dim _CodeAlternateBranch As String
    Dim _NameAlternateBranch As String
    Dim _CodeAlternatePosition As String
    Dim _NameAlternatePosition As String
    Dim _isHeadOffice As String
    Dim _strSearch2 As String
    Dim _dtInventoryDocumentDetail As DataTable
    Dim _dtGLReverseDetail As DataTable
    Dim _dtGLAdvanceDetail As DataTable
    Dim _Approval_by_Fincon As String
    Dim _Approval_Remarks_Fincon As String
    Dim _RejectRemarks As String

    Dim _FkGLAdvance As Int64
    Dim _FkTransNonAsset As Int64

    Dim _FkGLOtherPayable As Int64
    Dim _CekOP As Integer

    Dim _GLAdvanceCode As String
    Dim _GLOtherPayableCode As String

    Dim _FullName As String
    Dim _ClaimType As String
    Dim _Fk_StaffClaim As Int64
    Dim _Fk_VendorClaim As Int64
    Dim _PaymentType As String
    Dim _ClaimCode As String
    Dim _VendorClaimCode As String
    Dim _FkVendorClaimTerm As Int64
    Dim _FkBank As Int64
    Dim _SubtotalPO As Decimal
    Dim _PPNRateUse As Decimal
    Dim _PPNAmount As Decimal
    Dim _PPHRateUse As Decimal
    Dim _PPHAmount As Decimal
    Dim _GrandTotalPO As Decimal
    Dim _LevelTerm As Integer
    Dim _FkTransactionPO As Int64
    Dim _AccountNo As String
    Dim _AccountName As String

    Dim _ckAssetAndPayed As Int64


#End Region

#Region "Property"
    Public Property ckAssetAndPayed() As Int64
        Get
            ckAssetAndPayed = _ckAssetAndPayed
        End Get
        Set(ByVal value As Int64)
            _ckAssetAndPayed = value
        End Set
    End Property
    Public Property CekOP() As Integer
        Get
            CekOP = _CekOP
        End Get
        Set(ByVal value As Integer)
            _CekOP = value
        End Set
    End Property

    Public Property AccountNo() As String
        Get
            AccountNo = _AccountNo
        End Get
        Set(ByVal value As String)
            _AccountNo = value
        End Set
    End Property
    Public Property AccountName() As String
        Get
            AccountName = _AccountName
        End Get
        Set(ByVal value As String)
            _AccountName = value
        End Set
    End Property
    Public Property LevelTerm() As Integer
        Get
            LevelTerm = _LevelTerm
        End Get
        Set(ByVal value As Integer)
            _LevelTerm = value
        End Set
    End Property
    Public Property GrandTotalPO() As Decimal
        Get
            GrandTotalPO = _GrandTotalPO
        End Get
        Set(ByVal value As Decimal)
            _GrandTotalPO = value
        End Set
    End Property
    Public Property PPHAmount() As Decimal
        Get
            PPHAmount = _PPHAmount
        End Get
        Set(ByVal value As Decimal)
            _PPHAmount = value
        End Set
    End Property
    Public Property PPHRateUse() As Decimal
        Get
            PPHRateUse = _PPHRateUse
        End Get
        Set(ByVal value As Decimal)
            _PPHRateUse = value
        End Set
    End Property
    Public Property PPNAmount() As Decimal
        Get
            PPNAmount = _PPNAmount
        End Get
        Set(ByVal value As Decimal)
            _PPNAmount = value
        End Set
    End Property
    Public Property PPNRateUse() As Decimal
        Get
            PPNRateUse = _PPNRateUse
        End Get
        Set(ByVal value As Decimal)
            _PPNRateUse = value
        End Set
    End Property
    Public Property SubtotalPO() As Decimal
        Get
            SubtotalPO = _SubtotalPO
        End Get
        Set(ByVal value As Decimal)
            _SubtotalPO = value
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
    Public Property FkTransactionPO() As Int64
        Get
            FkTransactionPO = _FkTransactionPO
        End Get
        Set(ByVal value As Int64)
            _FkTransactionPO = value
        End Set
    End Property
    Public Property FkVendorClaimTerm() As Int64
        Get
            FkVendorClaimTerm = _FkVendorClaimTerm
        End Get
        Set(ByVal value As Int64)
            _FkVendorClaimTerm = value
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

    Public Property ClaimType() As String
        Get
            ClaimType = _ClaimType
        End Get
        Set(ByVal value As String)
            _ClaimType = value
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
    Public Property VendorClaimCode() As String
        Get
            VendorClaimCode = _VendorClaimCode
        End Get
        Set(ByVal value As String)
            _VendorClaimCode = value
        End Set
    End Property


    Public Property Fk_StaffClaim() As Int64
        Get
            Fk_StaffClaim = _Fk_StaffClaim
        End Get
        Set(ByVal value As Int64)
            _Fk_StaffClaim = value
        End Set
    End Property

    Public Property PaymentType() As String
        Get
            PaymentType = _PaymentType
        End Get
        Set(ByVal value As String)
            _PaymentType = value
        End Set
    End Property

    Public Property Fk_VendorClaim() As Int64
        Get
            Fk_VendorClaim = _Fk_VendorClaim
        End Get
        Set(ByVal value As Int64)
            _Fk_VendorClaim = value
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
    Public Property dtGLReverseDetail() As DataTable
        Get

            dtGLReverseDetail = _dtGLReverseDetail
        End Get
        Set(ByVal value As DataTable)
            _dtGLReverseDetail = value

        End Set
    End Property
    Public Property dtGLAdvanceDetail() As DataTable
        Get

            dtGLAdvanceDetail = _dtGLAdvanceDetail
        End Get
        Set(ByVal value As DataTable)
            _dtGLAdvanceDetail = value

        End Set
    End Property
    Public Property FkGLAdvance() As Int64
        Get

            FkGLAdvance = _FkGLAdvance
        End Get
        Set(ByVal value As Int64)
            _FkGLAdvance = value

        End Set
    End Property

    Public Property FkTransNonAsset() As Int64
        Get

            FkTransNonAsset = _FkTransNonAsset
        End Get
        Set(ByVal value As Int64)
            _FkTransNonAsset = value

        End Set
    End Property
    Public Property FkGLOtherPayable() As Int64
        Get

            FkGLOtherPayable = _FkGLOtherPayable
        End Get
        Set(ByVal value As Int64)
            _FkGLOtherPayable = value

        End Set
    End Property
    Public Property GLAdvanceCode() As String
        Get

            GLAdvanceCode = _GLAdvanceCode
        End Get
        Set(ByVal value As String)
            _GLAdvanceCode = value

        End Set
    End Property
    Public Property GLOtherPayableCode() As String
        Get

            GLOtherPayableCode = _GLOtherPayableCode
        End Get
        Set(ByVal value As String)
            _GLOtherPayableCode = value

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

    Public Property FkBranch() As Int64
        Get
            FkBranch = _FkBranch
        End Get
        Set(ByVal value As Int64)
            _FkBranch = value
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

    Public Property InvoiceNo() As String
        Get
            InvoiceNo = _InvoiceNo
        End Get
        Set(ByVal value As String)
            _InvoiceNo = value
        End Set
    End Property

    Public Property FkPurchaseOrder() As Int64
        Get
            FkPurchaseOrder = _FkPurchaseOrder
        End Get
        Set(ByVal value As Int64)
            _FkPurchaseOrder = value
        End Set
    End Property

    Public Property FkServiceOrder() As Int64
        Get
            FkServiceOrder = _FkServiceOrder
        End Get
        Set(ByVal value As Int64)
            _FkServiceOrder = value
        End Set
    End Property

    Public Property FkPurchaseOrderTerm() As Int64
        Get
            FkPurchaseOrderTerm = _FkPurchaseOrderTerm
        End Get
        Set(ByVal value As Int64)
            _FkPurchaseOrderTerm = value
        End Set
    End Property

    Public Property FkServiceOrderTerm() As Int64
        Get
            FkServiceOrderTerm = _FkServiceOrderTerm
        End Get
        Set(ByVal value As Int64)
            _FkServiceOrderTerm = value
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

    Public Property PaymentValue() As Decimal
        Get
            PaymentValue = _PaymentValue
        End Get
        Set(ByVal value As Decimal)
            _PaymentValue = value
        End Set
    End Property

    Public Property isFullPayed() As Boolean
        Get
            isFullPayed = _isFullPayed
        End Get
        Set(ByVal value As Boolean)
            _isFullPayed = value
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

    Public ReadOnly Property Remaining() As Decimal
        Get
            Remaining = _Remaining
        End Get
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

    Public Property CodePurchaseOrder() As String
        Get
            CodePurchaseOrder = _CodePurchaseOrder
        End Get
        Set(ByVal value As String)
            _CodePurchaseOrder = value
        End Set
    End Property

    Public Property DatePurchaseOrder() As DateTime
        Get
            DatePurchaseOrder = _DatePurchaseOrder
        End Get
        Set(ByVal value As DateTime)
            _DatePurchaseOrder = value
        End Set
    End Property

    Public Property CodeServiceOrder() As String
        Get
            CodeServiceOrder = _CodeServiceOrder
        End Get
        Set(ByVal value As String)
            _CodeServiceOrder = value
        End Set
    End Property

    Public Property DateServiceOrder() As DateTime
        Get
            DateServiceOrder = _DateServiceOrder
        End Get
        Set(ByVal value As DateTime)
            _DateServiceOrder = value
        End Set
    End Property

    Public Property CodeCurrency() As String
        Get
            CodeCurrency = _CodeCurrency
        End Get
        Set(ByVal value As String)
            _CodeCurrency = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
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

    Public Property strSearch2() As String
        Get
            strSearch2 = _strSearch2
        End Get
        Set(ByVal value As String)
            _strSearch2 = value
        End Set
    End Property

#End Region

#Region "Retrieve"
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

    Public Function CheckPaymentRequest(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_Check @Code"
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

    Public Function RetrievePaymentRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePaymentRequestCheckAssetAndFullPayed(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_RetrieveCheckAssetAndPayed @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("ckAssetAndPayed")) Then _ckAssetAndPayed = SqlDr("ckAssetAndPayed")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrievePaymentRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_PaymentRequest")) Then _Code = SqlDr("Code_PaymentRequest")
                If Not IsDBNull(SqlDr("Date_PaymentRequest")) Then _TDate = SqlDr("Date_PaymentRequest")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Vendor")) Then _FkVendor = SqlDr("Fk_Vendor")
                If Not IsDBNull(SqlDr("InvoiceNo_PaymentRequest")) Then _InvoiceNo = SqlDr("InvoiceNo_PaymentRequest")
                If Not IsDBNull(SqlDr("Fk_PurchaseOrder")) Then _FkPurchaseOrder = SqlDr("Fk_PurchaseOrder")
                If Not IsDBNull(SqlDr("Fk_ServiceOrder")) Then _FkServiceOrder = SqlDr("Fk_ServiceOrder")
                If Not IsDBNull(SqlDr("Fk_PurchaseOrderTerm")) Then _FkPurchaseOrderTerm = SqlDr("Fk_PurchaseOrderTerm")
                If Not IsDBNull(SqlDr("Fk_ServiceOrderTerm")) Then _FkServiceOrderTerm = SqlDr("Fk_ServiceOrderTerm")
                If Not IsDBNull(SqlDr("Fk_Currency")) Then _FkCurrency = SqlDr("Fk_Currency")
                If Not IsDBNull(SqlDr("CurrencyRate_PaymentRequest")) Then _CurrencyRate = SqlDr("CurrencyRate_PaymentRequest")
                If Not IsDBNull(SqlDr("PaymentValue_PaymentRequest")) Then _PaymentValue = SqlDr("PaymentValue_PaymentRequest")
                If Not IsDBNull(SqlDr("Description_PaymentRequest")) Then _Description = SqlDr("Description_PaymentRequest")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("isFullPayed")) Then _isFullPayed = SqlDr("isFullPayed")
                If Not IsDBNull(SqlDr("ApprovalStatus_PaymentRequest")) Then _ApprovalStatus = SqlDr("ApprovalStatus_PaymentRequest")
                If Not IsDBNull(SqlDr("ApprovalRemarks_PaymentRequest")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_PaymentRequest")
                If Not IsDBNull(SqlDr("ApprovalLevel_PaymentRequest")) Then _ApprovalLevel = SqlDr("ApprovalLevel_PaymentRequest")
                If Not IsDBNull(SqlDr("ApproverBranch_PaymentRequest")) Then _ApproverBranch = SqlDr("ApproverBranch_PaymentRequest")
                If Not IsDBNull(SqlDr("ApproverPosition_PaymentRequest")) Then _ApproverPosition = SqlDr("ApproverPosition_PaymentRequest")
                If Not IsDBNull(SqlDr("AlternateBranch_PaymentRequest")) Then _AlternateBranch = SqlDr("AlternateBranch_PaymentRequest")
                If Not IsDBNull(SqlDr("AlternatePosition_PaymentRequest")) Then _AlternatePosition = SqlDr("AlternatePosition_PaymentRequest")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("Code_PurchaseOrder")) Then _CodePurchaseOrder = SqlDr("Code_PurchaseOrder")
                If Not IsDBNull(SqlDr("Date_PurchaseOrder")) Then _DatePurchaseOrder = SqlDr("Date_PurchaseOrder")
                If Not IsDBNull(SqlDr("Code_ServiceOrder")) Then _CodeServiceOrder = SqlDr("Code_ServiceOrder")
                If Not IsDBNull(SqlDr("Date_ServiceOrder")) Then _DateServiceOrder = SqlDr("Date_ServiceOrder")
                If Not IsDBNull(SqlDr("Code_Currency")) Then _CodeCurrency = SqlDr("Code_Currency")
                If Not IsDBNull(SqlDr("Name_Currency")) Then _NameCurrency = SqlDr("Name_Currency")
                If Not IsDBNull(SqlDr("CodeApproverBranch")) Then _CodeApproverBranch = SqlDr("CodeApproverBranch")
                If Not IsDBNull(SqlDr("NameApproverBranch")) Then _NameApproverBranch = SqlDr("NameApproverBranch")
                If Not IsDBNull(SqlDr("CodeAlternateBranch")) Then _CodeAlternateBranch = SqlDr("CodeAlternateBranch")
                If Not IsDBNull(SqlDr("NameAlternateBranch")) Then _NameAlternateBranch = SqlDr("NameAlternateBranch")
                If Not IsDBNull(SqlDr("CodeApproverPosition")) Then _CodeApproverPosition = SqlDr("CodeApproverPosition")
                If Not IsDBNull(SqlDr("NameApproverPosition")) Then _NameApproverPosition = SqlDr("NameApproverPosition")
                If Not IsDBNull(SqlDr("CodeAlternatePosition")) Then _CodeAlternatePosition = SqlDr("CodeAlternatePosition")
                If Not IsDBNull(SqlDr("NameAlternatePosition")) Then _NameAlternatePosition = SqlDr("NameAlternatePosition")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("ClaimCode")) Then _ClaimCode = SqlDr("ClaimCode")
                If Not IsDBNull(SqlDr("Fk_StaffClaim")) Then _Fk_StaffClaim = SqlDr("Fk_StaffClaim")
                If Not IsDBNull(SqlDr("ClaimType")) Then _ClaimType = SqlDr("ClaimType")
                If Not IsDBNull(SqlDr("Fk_VendorClaim")) Then _Fk_VendorClaim = SqlDr("Fk_vendorclaim")
                If Not IsDBNull(SqlDr("PaymentType")) Then _PaymentType = SqlDr("PaymentType")
                If Not IsDBNull(SqlDr("Code_VendorClaimRequest")) Then _VendorClaimCode = SqlDr("Code_VendorClaimRequest")
                If Not IsDBNull(SqlDr("Fk_VendorClaimTerm")) Then _FkVendorClaimTerm = SqlDr("Fk_VendorClaimTerm")
                If Not IsDBNull(SqlDr("Fk_Bank")) Then _FkBank = SqlDr("Fk_Bank")
                If Not IsDBNull(SqlDr("SubtotalPO")) Then _SubtotalPO = SqlDr("SubtotalPO")
                If Not IsDBNull(SqlDr("PPNRateUse")) Then _PPNRateUse = SqlDr("PPNRateUse")
                If Not IsDBNull(SqlDr("PPNAmount")) Then _PPNAmount = SqlDr("PPNAmount")
                If Not IsDBNull(SqlDr("PPHRateUse")) Then _PPHRateUse = SqlDr("PPHRateUse")
                If Not IsDBNull(SqlDr("PPHAmount")) Then _PPHAmount = SqlDr("PPHAmount")
                If Not IsDBNull(SqlDr("GrandTotalPO")) Then _GrandTotalPO = SqlDr("GrandTotalPO")
                If Not IsDBNull(SqlDr("isFullPayed")) Then _isFullPayed = SqlDr("isFullPayed")
                If Not IsDBNull(SqlDr("Pk_VendorGL")) Then _FkTransactionPO = SqlDr("Pk_VendorGL")

                If Not IsDBNull(SqlDr("AccountNo")) Then _AccountNo = SqlDr("AccountNo")
                If Not IsDBNull(SqlDr("AccountName")) Then _AccountName = SqlDr("AccountName")

                If Not IsDBNull(SqlDr("Fk_GLAdvance")) Then _FkGLAdvance = SqlDr("Fk_GLAdvance")
                If Not IsDBNull(SqlDr("Code_GeneralLedger")) Then _GLAdvanceCode = SqlDr("Code_GeneralLedger")

                If Not IsDBNull(SqlDr("Fk_GLOtherPayable")) Then _FkGLOtherPayable = SqlDr("Fk_GLOtherPayable")
                If Not IsDBNull(SqlDr("GLOtherPayable")) Then _GLOtherPayableCode = SqlDr("GLOtherPayable")

                If Not IsDBNull(SqlDr("Fk_TransactionNonAsset")) Then _FkTransNonAsset = SqlDr("Fk_TransactionNonAsset")






            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePaymentRequestSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PaymentRequest_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePaymentRequestProposedPO(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequestProposedPO_RetrieveAll @Code"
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


    Public Function RetrievePaymentRequestSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, -1).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_Search @BySearch, @TxtSearch"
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
    Public Function RetrieveGLReverseDetail(ByRef GLReverse As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnReverse As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdReverse As New SqlCommand

        Try
            o_sqlConnReverse.Open()

            With o_sqlCmdReverse
                .Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "PaymentRequest_RetrieveGLReverse @FkPaymentRequest"
                .Connection = o_sqlConnReverse
            End With

            Dim o_sqlDAVCTrans As New SqlDataAdapter(o_sqlCmdReverse)
            o_sqlDAVCTrans.Fill(GLReverse)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnReverse.Close()
        End Try
    End Function

    Public Function RetrieveGLAdvanceAndOtherPayable(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PkPO", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_GLAdvanceAndOtherPayable @PkPO"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_GLAdvance")) Then _FkGLAdvance = SqlDr("Fk_GLAdvance")
                If Not IsDBNull(SqlDr("Fk_GLOtherPayable")) Then _FkGLOtherPayable = SqlDr("Fk_GLOtherPayable")
                If Not IsDBNull(SqlDr("GLAdvanceNo")) Then _GLAdvanceCode = SqlDr("GLAdvanceNo")
                If Not IsDBNull(SqlDr("GLOtherPayableNo")) Then _GLOtherPayableCode = SqlDr("GLOtherPayableNo")



            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveGLAdvanceAndOtherPayableCheck(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PkPO", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_GLAdvanceAndOtherPayableCheck @PkPO"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("CekOP")) Then _CekOP = SqlDr("CekOP")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePaymentRemaining(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_CheckRemaining @FkPurchaseOrder, @FkVendorClaim"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Remaining")) Then _Remaining = SqlDr("Remaining")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function



    Public Function PaymentRequestDocumentDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FKPaymentRequestDocument", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "PaymentRequestDocument_Retrieve @FKPaymentRequestDocument"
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


#End Region

#Region "Insert"
    Public Function CreatePaymentRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkServiceOrder", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkPurchaseOrderTerm", SqlDbType.BigInt).Value = _FkPurchaseOrderTerm
            SqlCmd.Parameters.Add("@FkServiceOrderTerm", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _PaymentValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@ClaimType", SqlDbType.VarChar, 10).Value = _ClaimType
            SqlCmd.Parameters.Add("@Fk_StaffClaim", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Fk_VendorClaim", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.BigInt).Value = 0

            SqlCmd.Parameters.Add("@FkVendorClaimTerm", SqlDbType.BigInt).Value = _FkVendorClaimTerm
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _PPNRateUse
            SqlCmd.Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _PPNAmount
            SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _PPHRateUse
            SqlCmd.Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _PPHAmount
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkTransactionPO", SqlDbType.BigInt).Value = _FkTransactionPO

            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 100).Value = _AccountName

            SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _FkGLAdvance
            SqlCmd.Parameters.Add("@FkGLOtherPayable", SqlDbType.BigInt).Value = _FkGLOtherPayable

            SqlCmd.Parameters.Add("@FkTransNonAsset", SqlDbType.BigInt).Value = _FkTransNonAsset

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_Insert @Code, @FkBranch, @InvoiceNo, @FkPurchaseOrder," &
                                "@FkServiceOrder, @FkPurchaseOrderTerm, @FkServiceOrderTerm, @FkCurrency, @CurrencyRate," &
                                "@PaymentValue, @Description,@ClaimType,@Fk_StaffClaim,@Fk_VendorClaim,@PaymentType," &
                                "@FkVendorClaimTerm,@FkVendor,@FkBank,@SubtotalPO,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount," &
                                "@GrandTotalPO,@PIC,@PICBranch, @PICPosition,@FkTransactionPO,@AccountNo,@AccountName,@FkGLAdvance,@FkGLOtherPayable,@FkTransNonAsset"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If



            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestDocument_insert" &
                                            " @Fk_PaymentRequestDocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next



            For i As Integer = 0 To _dtGLReverseDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLReverse", SqlDbType.BigInt).Value = _dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLReverseDetail.Rows(i).Item("GLAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLReverse_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLReverse," &
                                            " @GLAmount"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next



            For i As Integer = 0 To _dtGLAdvanceDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLAdvanceDetail.Rows(i).Item("Fk_GLAdvance").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _dtGLAdvanceDetail.Rows(i).Item("Fk_GLAdvance").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLAdvanceDetail.Rows(i).Item("GLAdvanceAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLAdvance_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLAdvance," &
                                            " @GLAmount"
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
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function

    Public Function CreatePaymentRequestFullPayed(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkServiceOrder", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkPurchaseOrderTerm", SqlDbType.BigInt).Value = _FkPurchaseOrderTerm


            SqlCmd.Parameters.Add("@FkServiceOrderTerm", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _PaymentValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@ClaimType", SqlDbType.VarChar, 10).Value = _ClaimType
            SqlCmd.Parameters.Add("@Fk_StaffClaim", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Fk_VendorClaim", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.VarChar, 50).Value = 0

            SqlCmd.Parameters.Add("@FkVendorClaimTerm", SqlDbType.BigInt).Value = _FkVendorClaimTerm
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _PPNRateUse
            SqlCmd.Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _PPNAmount
            SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _PPHRateUse
            SqlCmd.Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _PPHAmount
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkTransactionPO", SqlDbType.BigInt).Value = _FkTransactionPO

            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 100).Value = _AccountName

            SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _FkGLAdvance
            SqlCmd.Parameters.Add("@FkGLOtherPayable", SqlDbType.BigInt).Value = _FkGLOtherPayable

            SqlCmd.Parameters.Add("@FkTransNonAsset", SqlDbType.BigInt).Value = _FkTransNonAsset


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_InsertFullPayed @Code, @FkBranch, @InvoiceNo, @FkPurchaseOrder," &
                                "@FkServiceOrder, @FkPurchaseOrderTerm, @FkServiceOrderTerm, @FkCurrency, @CurrencyRate," &
                                "@PaymentValue, @Description,@ClaimType,@Fk_StaffClaim,@Fk_VendorClaim,@PaymentType," &
                                "@FkVendorClaimTerm,@FKVendor,@FkBank,@SubtotalPO,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount," &
                                "@GrandTotalPO,@PIC,@PICBranch, @PICPosition,@FkTransactionPO,@AccountNo,@AccountName, @FkGLAdvance, @FkGLOtherPayable,@FkTransNonAsset"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestDocument_insert" &
                                            " @Fk_PaymentRequestDocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _dtGLReverseDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLReverse", SqlDbType.BigInt).Value = _dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLReverseDetail.Rows(i).Item("GLAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLReverse_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLReverse," &
                                            " @GLAmount"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next


            For i As Integer = 0 To _dtGLAdvanceDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLAdvanceDetail.Rows(i).Item("Fk_GLAdvance").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _dtGLAdvanceDetail.Rows(i).Item("Fk_GLAdvance").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLAdvanceDetail.Rows(i).Item("GLAdvanceAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLAdvance_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLAdvance," &
                                            " @GLAmount"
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
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function

    Public Function CreatePaymentRequestRejected(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkServiceOrder", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkPurchaseOrderTerm", SqlDbType.BigInt).Value = _FkPurchaseOrderTerm
            SqlCmd.Parameters.Add("@FkServiceOrderTerm", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _PaymentValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@ClaimType", SqlDbType.VarChar, 10).Value = _ClaimType
            SqlCmd.Parameters.Add("@Fk_StaffClaim", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Fk_VendorClaim", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.BigInt).Value = 0

            SqlCmd.Parameters.Add("@FkVendorClaimTerm", SqlDbType.BigInt).Value = _FkVendorClaimTerm
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _PPNRateUse
            SqlCmd.Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _PPNAmount
            SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _PPHRateUse
            SqlCmd.Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _PPHAmount
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkTransactionPO", SqlDbType.BigInt).Value = _FkTransactionPO

            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 100).Value = _AccountName

            SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _FkGLAdvance
            SqlCmd.Parameters.Add("@FkGLOtherPayable", SqlDbType.BigInt).Value = _FkGLOtherPayable

            SqlCmd.Parameters.Add("@FkTransNonAsset", SqlDbType.BigInt).Value = _FkTransNonAsset

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_Insert @Code, @FkBranch, @InvoiceNo, @FkPurchaseOrder," &
                                "@FkServiceOrder, @FkPurchaseOrderTerm, @FkServiceOrderTerm, @FkCurrency, @CurrencyRate," &
                                "@PaymentValue, @Description,@ClaimType,@Fk_StaffClaim,@Fk_VendorClaim,@PaymentType," &
                                "@FkVendorClaimTerm,@FkVendor,@FkBank,@SubtotalPO,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount," &
                                "@GrandTotalPO,@PIC,@PICBranch, @PICPosition,@FkTransactionPO,@AccountNo,@AccountName,@FkGLAdvance,@FkGLOtherPayable,@FkTransNonAsset"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If



            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestDocument_insert" &
                                            " @Fk_PaymentRequestDocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next



            For i As Integer = 0 To _dtGLReverseDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLReverse", SqlDbType.BigInt).Value = _dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLReverseDetail.Rows(i).Item("GLAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLReverse_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLReverse," &
                                            " @GLAmount"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next



            For i As Integer = 0 To _dtGLAdvanceDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLAdvanceDetail.Rows(i).Item("Fk_GLAdvance").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _dtGLAdvanceDetail.Rows(i).Item("Fk_GLAdvance").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLAdvanceDetail.Rows(i).Item("GLAdvanceAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLAdvance_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLAdvance," &
                                            " @GLAmount"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateStatusPR @Pk,@Approval_Remarks_Fincon"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally

            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function



    Public Function CreatePaymentRequestRejectedFullPayed(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkServiceOrder", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkPurchaseOrderTerm", SqlDbType.BigInt).Value = _FkPurchaseOrderTerm


            SqlCmd.Parameters.Add("@FkServiceOrderTerm", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _PaymentValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@ClaimType", SqlDbType.VarChar, 10).Value = _ClaimType
            SqlCmd.Parameters.Add("@Fk_StaffClaim", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Fk_VendorClaim", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.VarChar, 50).Value = 0

            SqlCmd.Parameters.Add("@FkVendorClaimTerm", SqlDbType.BigInt).Value = _FkVendorClaimTerm
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _PPNRateUse
            SqlCmd.Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _PPNAmount
            SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _PPHRateUse
            SqlCmd.Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _PPHAmount
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkTransactionPO", SqlDbType.BigInt).Value = _FkTransactionPO

            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 100).Value = _AccountName

            SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _FkGLAdvance
            SqlCmd.Parameters.Add("@FkGLOtherPayable", SqlDbType.BigInt).Value = _FkGLOtherPayable

            SqlCmd.Parameters.Add("@FkTransNonAsset", SqlDbType.BigInt).Value = _FkTransNonAsset


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_InsertFullPayed @Code, @FkBranch, @InvoiceNo, @FkPurchaseOrder," &
                                "@FkServiceOrder, @FkPurchaseOrderTerm, @FkServiceOrderTerm, @FkCurrency, @CurrencyRate," &
                                "@PaymentValue, @Description,@ClaimType,@Fk_StaffClaim,@Fk_VendorClaim,@PaymentType," &
                                "@FkVendorClaimTerm,@FKVendor,@FkBank,@SubtotalPO,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount," &
                                "@GrandTotalPO,@PIC,@PICBranch, @PICPosition,@FkTransactionPO,@AccountNo,@AccountName, @FkGLAdvance, @FkGLOtherPayable,@FkTransNonAsset"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestDocument_insert" &
                                            " @Fk_PaymentRequestDocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            For i As Integer = 0 To _dtGLReverseDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLReverse", SqlDbType.BigInt).Value = _dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLReverseDetail.Rows(i).Item("GLAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLReverse_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLReverse," &
                                            " @GLAmount"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next


            For i As Integer = 0 To _dtGLAdvanceDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLAdvanceDetail.Rows(i).Item("Fk_GLAdvance").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _dtGLAdvanceDetail.Rows(i).Item("Fk_GLAdvance").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLAdvanceDetail.Rows(i).Item("GLAdvanceAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLAdvance_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLAdvance," &
                                            " @GLAmount"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateStatusPR @Pk,@Approval_Remarks_Fincon"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditPaymentRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkServiceOrder", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _PaymentValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@ClaimType", SqlDbType.VarChar, 10).Value = _ClaimType
            SqlCmd.Parameters.Add("@Fk_StaffClaim", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Fk_VendorClaim", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.VarChar, 50).Value = 0


            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _PPNRateUse
            SqlCmd.Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _PPNAmount
            SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _PPHRateUse
            SqlCmd.Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _PPHAmount
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkTransactionPO", SqlDbType.BigInt).Value = _FkTransactionPO

            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 100).Value = _AccountName

            SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _FkGLAdvance
            SqlCmd.Parameters.Add("@FkGLOtherPayable", SqlDbType.BigInt).Value = _FkGLOtherPayable

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_Edit @Pk, @Code, @FkBranch, @InvoiceNo, @FkPurchaseOrder, @FkServiceOrder, @FkCurrency, @CurrencyRate, @PaymentValue, @Description,@ClaimType,@Fk_StaffClaim,@Fk_VendorClaim,@PaymentType,@FKVendor,@FkBank,@SubtotalPO,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount,@GrandTotalPO, @PIC, @PICBranch, @PICPosition,@FkTransactionPO,@AccountNo,@AccountName,@FkGLAdvance,@FkGLOtherPayable"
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
            SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequestDocument_delete @Fk_PaymentRequestDocument_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestDocument_insert" &
                                            " @Fk_PaymentRequestDocument_Id," &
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
            SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequestGLReverse_delete @FkPaymentRequest"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtGLReverseDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLReverse", SqlDbType.BigInt).Value = _dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLReverseDetail.Rows(i).Item("GLAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLReverse_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLReverse," &
                                            " @GLAmount"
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
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function
    Public Function EditPaymentRequestRejected(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkServiceOrder", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _PaymentValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@ClaimType", SqlDbType.VarChar, 10).Value = _ClaimType
            SqlCmd.Parameters.Add("@Fk_StaffClaim", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Fk_VendorClaim", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.VarChar, 50).Value = 0


            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _PPNRateUse
            SqlCmd.Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _PPNAmount
            SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _PPHRateUse
            SqlCmd.Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _PPHAmount
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkTransactionPO", SqlDbType.BigInt).Value = _FkTransactionPO

            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 100).Value = _AccountName

            SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _FkGLAdvance
            SqlCmd.Parameters.Add("@FkGLOtherPayable", SqlDbType.BigInt).Value = _FkGLOtherPayable

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_Edit @Pk, @Code, @FkBranch, @InvoiceNo, @FkPurchaseOrder, @FkServiceOrder, @FkCurrency, @CurrencyRate, @PaymentValue, @Description,@ClaimType,@Fk_StaffClaim,@Fk_VendorClaim,@PaymentType,@FKVendor,@FkBank,@SubtotalPO,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount,@GrandTotalPO, @PIC, @PICBranch, @PICPosition,@FkTransactionPO,@AccountNo,@AccountName,@FkGLAdvance,@FkGLOtherPayable"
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
            SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequestDocument_delete @Fk_PaymentRequestDocument_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestDocument_insert" &
                                            " @Fk_PaymentRequestDocument_Id," &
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
            SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequestGLReverse_delete @FkPaymentRequest"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtGLReverseDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLReverse", SqlDbType.BigInt).Value = _dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLReverseDetail.Rows(i).Item("GLAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLReverse_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLReverse," &
                                            " @GLAmount"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateStatusPR @Pk,@Approval_Remarks_Fincon"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function

    Public Function EditPaymentRequestFullPayed(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkServiceOrder", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _PaymentValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@ClaimType", SqlDbType.VarChar, 10).Value = _ClaimType
            SqlCmd.Parameters.Add("@Fk_StaffClaim", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Fk_VendorClaim", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.VarChar, 50).Value = 0

            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _PPNRateUse
            SqlCmd.Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _PPNAmount
            SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _PPHRateUse
            SqlCmd.Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _PPHAmount
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkTransactionPO", SqlDbType.BigInt).Value = _FkTransactionPO

            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 100).Value = _AccountName

            SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _FkGLAdvance
            SqlCmd.Parameters.Add("@FkGLOtherPayable", SqlDbType.BigInt).Value = _FkGLOtherPayable

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_EditFullPayed @Pk, @Code, @FkBranch, @InvoiceNo, @FkPurchaseOrder, @FkServiceOrder, @FkCurrency, @CurrencyRate, @PaymentValue, @Description,@ClaimType,@Fk_StaffClaim,@Fk_VendorClaim,@PaymentType,@FKVendor,@FkBank,@SubtotalPO,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount,@GrandTotalPO, @PIC, @PICBranch, @PICPosition,@FkTransactionPO, @AccountNo, @AccountName,@FkGLAdvance,@FKGLOtherPayable"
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
            SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequestDocument_delete @Fk_PaymentRequestDocument_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestDocument_insert" &
                                            " @Fk_PaymentRequestDocument_Id," &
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
            SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequestGLReverse_delete @FkPaymentRequest"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtGLReverseDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLReverse", SqlDbType.BigInt).Value = _dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLReverseDetail.Rows(i).Item("GLAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLReverse_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLReverse," &
                                            " @GLAmount"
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
            SqlTransc.Dispose()
            SqlCmd.Dispose()

        End Try
    End Function

    Public Function EditPaymentRequestFullPayedRejected(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkServiceOrder", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = 0
            SqlCmd.Parameters.Add("@PaymentValue", SqlDbType.Decimal).Value = _PaymentValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@ClaimType", SqlDbType.VarChar, 10).Value = _ClaimType
            SqlCmd.Parameters.Add("@Fk_StaffClaim", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Fk_VendorClaim", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@PaymentType", SqlDbType.VarChar, 50).Value = 0

            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@SubtotalPO", SqlDbType.Decimal).Value = _SubtotalPO
            SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _PPNRateUse
            SqlCmd.Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _PPNAmount
            SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _PPHRateUse
            SqlCmd.Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _PPHAmount
            SqlCmd.Parameters.Add("@GrandTotalPO", SqlDbType.Decimal).Value = _GrandTotalPO

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkTransactionPO", SqlDbType.BigInt).Value = _FkTransactionPO

            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 100).Value = _AccountName

            SqlCmd.Parameters.Add("@FkGLAdvance", SqlDbType.BigInt).Value = _FkGLAdvance
            SqlCmd.Parameters.Add("@FkGLOtherPayable", SqlDbType.BigInt).Value = _FkGLOtherPayable

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_EditFullPayed @Pk, @Code, @FkBranch, @InvoiceNo, @FkPurchaseOrder, @FkServiceOrder, @FkCurrency, @CurrencyRate, @PaymentValue, @Description,@ClaimType,@Fk_StaffClaim,@Fk_VendorClaim,@PaymentType,@FKVendor,@FkBank,@SubtotalPO,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount,@GrandTotalPO, @PIC, @PICBranch, @PICPosition,@FkTransactionPO, @AccountNo, @AccountName,@FkGLAdvance,@FKGLOtherPayable"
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
            SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequestDocument_delete @Fk_PaymentRequestDocument_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PaymentRequestDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestDocument_insert" &
                                            " @Fk_PaymentRequestDocument_Id," &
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
            SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequestGLReverse_delete @FkPaymentRequest"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtGLReverseDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc

                    SqlCmd.Parameters.Add("@FkPaymentRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkGLReverse", SqlDbType.BigInt).Value = _dtGLReverseDetail.Rows(i).Item("Fk_GLReverse").ToString
                    SqlCmd.Parameters.Add("@GLAmount", SqlDbType.Decimal).Value = _dtGLReverseDetail.Rows(i).Item("GLAmount")


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PaymentRequestGLReverse_insert" &
                                            " @FkPaymentRequest," &
                                            " @FkGLReverse," &
                                            " @GLAmount"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateStatusPR @Pk,@Approval_Remarks_Fincon"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()

        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemovePaymentRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@LevelTerm", SqlDbType.BigInt).Value = _LevelTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_Delete @Pk, @PIC, @PICBranch, @PICPosition,@LevelTerm"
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
    Public Function ApprovePaymentRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PaymentRequest_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    'Public Function ApprovePaymentRequestJournalReverseFullTerm(ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim SqlTransc As SqlTransaction
    '    Dim SqlCmd As New SqlCommand
    '    Dim SqlDr As SqlDataReader
    '    Try
    '        SqlConn.Open()
    '        SqlTransc = SqlConn.BeginTransaction
    '        SqlCmd.Transaction = SqlTransc
    '        SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk

    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "PaymentRequest_JournalReverseFullTerm @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
    '        SqlCmd.Connection = SqlConn
    '        SqlDr = SqlCmd.ExecuteReader

    '        While SqlDr.Read
    '            If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
    '        End While
    '        SqlDr.Close()

    '        If _Pk = 0 Then
    '            Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
    '        End If

    '        SqlTransc.Commit()
    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function


    Public Function PendingPaymentRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PaymentRequest_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectPaymentRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PaymentRequest_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _FkBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PaymentRequest_GetLasRunningNumber @Branch"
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
    Public Function UpdateVendorClaim(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateVendorClaim @Pk, @Approval_by_Fincon, @Approval_Remarks_Fincon"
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
    Public Function UpdateVendorClaimRejectedPR(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@PkPR", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateVendorClaimPR @Pk,@PkPR, @Approval_by_Fincon, @Approval_Remarks_Fincon"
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
    Public Function UpdateVendorClaimApproval_by_Fincon(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateVendorClaimPRSave @Pk, @Approval_by_Fincon"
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

    Public Function UpdateVendorClaimPRApproval(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Fk_VendorClaim
            SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _Approval_by_Fincon
            SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, -1).Value = _Approval_Remarks_Fincon
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UpdateVendorClaimPRApproval @Pk, @Approval_by_Fincon, @Approval_Remarks_Fincon"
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
End Class
