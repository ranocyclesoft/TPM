Imports System.Data.SqlClient
Imports System.DirectoryServices
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates
Imports System.Text

Public Class TrPurchaseOrder
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _FkItemGroup As Int64
    Dim _TDate As DateTime
    Dim _QuoteNo As String
    Dim _FkBranch As Int64
    Dim _FkVendor As Int64
    Dim _FkCurrency As Int64
    Dim _CurrencyRate As Decimal
    Dim _PPN As Integer
    Dim _PPNValue As Decimal
    Dim _PPH As Integer
    Dim _PPHValue As Decimal
    Dim _ServiceFeePODetail As Decimal
    Dim _Discount As Integer
    Dim _DiscountValue As Decimal
    Dim _GrandTotal As Decimal
    Dim _isStartPayed As Boolean
    Dim _isFullPayed As Boolean
    Dim _isStartReceive As Boolean
    Dim _isFinishReceive As Boolean
    Dim _Description As String

    Dim _AdditionalNotes As String
    Dim _AddressDeliveredTo As String
    Dim _ProcurementType As String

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
    Dim _dtHeader As DataTable
    Dim _dtItem As DataTable
    Dim _dtDocument As DataTable
    Dim _dtCard As DataTable
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As String
    Dim _CodeVendor As String
    Dim _NameVendor As String
    Dim _CodeCurrency As String
    Dim _NameCurrency As String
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
    Dim _PurchaseSite As Int64
    Dim _PurchasePayment As Int64
    Dim _DeliveredTo As Int64

    Dim _CheckAsset As Integer
    Dim _GroupAsset As String
    Dim _LevelTermLeaseHold As Integer

    Dim _DeliveredInvoiceTo As Int64
    Dim _AssetType As Int64
    Dim _DeliveredToName As String
    Dim _DeliveredInvoiceToName As String
    Dim _dtTerm As DataTable
    Dim _isTermIn As Boolean
    Dim _LevelTerm As Integer
    Dim _ValueTerm As Decimal
    Dim _DescTerm As String
    Dim _isHeadOffice As String
    Dim _TotalQty As Integer
    Dim _BudgetStatus As Integer
    Dim _dtInventoryDocumentDetail As DataTable
    Dim _DocumentPO As DataTable
    Dim _FullName As String
    Dim _EmailVendor As String
    Dim _ApproveName As String
    Dim _Enkripsi As String
    Dim _ValidationUpdate As String
    Dim _ValidationUpdateSalt As String


    Dim _DatePO As DateTime
    Dim _CodePO As String
    Dim _CreatePO As String
    Dim _CreateBranch As String
    Dim _CreateAddress As String
    Dim _CreatePhone As String
    Dim _CreateFax As String
    Dim _CreateEmail As String
    Dim _VendorPO As String
    Dim _VendorAddress As String
    Dim _VendorPhone As String
    Dim _VendorFax As String
    Dim _VendorEmail As String

    Dim _AddNote As String
    Dim _BranchCP As String
    Dim _PhoneCP As String
    Dim _FaxCP As String
    Dim _EmailCP As String
    Dim _SubtotalPO As Decimal
    Dim _DiscountPO As Decimal
    Dim _PPNPO As Decimal
    Dim _GrandPO As Decimal
    Dim _VendorName As String
    Dim _PeriodOtherStart As Date
    Dim _PeriodOtherEnd As Date
    Dim _AddressInvoice As String
    Dim _BudgetPO As Decimal

    Dim _dtBudget As DataTable

#End Region

#Region "Property"
    Public Property AddressInvoice() As String
        Get
            AddressInvoice = _AddressInvoice
        End Get
        Set(ByVal value As String)
            _AddressInvoice = value
        End Set
    End Property
    Public Property BudgetPO() As Decimal
        Get
            BudgetPO = _BudgetPO
        End Get
        Set(ByVal value As Decimal)
            _BudgetPO = value
        End Set
    End Property
    Public Property PeriodOtherStart() As Date
        Get
            PeriodOtherStart = _PeriodOtherStart
        End Get
        Set(ByVal value As Date)
            _PeriodOtherStart = value
        End Set
    End Property
    Public Property PeriodOtherEnd() As Date
        Get
            PeriodOtherEnd = _PeriodOtherEnd
        End Get
        Set(ByVal value As Date)
            _PeriodOtherEnd = value
        End Set
    End Property
    Public Property DatePO() As DateTime
        Get
            DatePO = _DatePO
        End Get
        Set(ByVal value As DateTime)
            _DatePO = value
        End Set
    End Property
    Public Property VendorName() As String
        Get
            VendorName = _VendorName
        End Get
        Set(ByVal value As String)
            _VendorName = value
        End Set
    End Property

    Public Property CodePO() As String
        Get
            CodePO = _CodePO
        End Get
        Set(ByVal value As String)
            _CodePO = value
        End Set
    End Property

    Public Property CreatePO() As String
        Get
            CreatePO = _CreatePO
        End Get
        Set(ByVal value As String)
            _CreatePO = value
        End Set
    End Property
    Public Property CreateBranch() As String
        Get
            CreateBranch = _CreateBranch
        End Get
        Set(ByVal value As String)
            _CreateBranch = value
        End Set
    End Property
    Public Property CreateAddress() As String
        Get
            CreateAddress = _CreateAddress
        End Get
        Set(ByVal value As String)
            _CreateAddress = value
        End Set
    End Property

    Public Property CreatePhone() As String
        Get
            CreatePhone = _CreatePhone
        End Get
        Set(ByVal value As String)
            _CreatePhone = value
        End Set
    End Property

    Public Property CreateFax() As String
        Get
            CreateFax = _CreateFax
        End Get
        Set(ByVal value As String)
            _CreateFax = value
        End Set
    End Property
    Public Property CreateEmail() As String
        Get
            CreateEmail = _CreateEmail
        End Get
        Set(ByVal value As String)
            _CreateEmail = value
        End Set
    End Property

    Public Property VendorPO() As String
        Get
            VendorPO = _VendorPO
        End Get
        Set(ByVal value As String)
            _VendorPO = value
        End Set
    End Property
    Public Property VendorAddress() As String
        Get
            VendorAddress = _VendorAddress
        End Get
        Set(ByVal value As String)
            _VendorAddress = value
        End Set
    End Property
    Public Property VendorPhone() As String
        Get
            VendorPhone = _VendorPhone
        End Get
        Set(ByVal value As String)
            _VendorPhone = value
        End Set
    End Property
    Public Property VendorFax() As String
        Get
            VendorFax = _VendorFax
        End Get
        Set(ByVal value As String)
            _VendorFax = value
        End Set
    End Property
    Public Property VendorEmail() As String
        Get
            VendorEmail = _VendorEmail
        End Get
        Set(ByVal value As String)
            _VendorEmail = value
        End Set
    End Property

    Public Property AddNote() As String
        Get
            AddNote = _AddNote
        End Get
        Set(ByVal value As String)
            _AddNote = value
        End Set
    End Property
    Public Property BranchCP() As String
        Get
            BranchCP = _BranchCP
        End Get
        Set(ByVal value As String)
            _BranchCP = value
        End Set
    End Property
    Public Property PhoneCP() As String
        Get
            PhoneCP = _PhoneCP
        End Get
        Set(ByVal value As String)
            _PhoneCP = value
        End Set
    End Property

    Public Property FaxCP() As String
        Get
            FaxCP = _FaxCP
        End Get
        Set(ByVal value As String)
            _FaxCP = value
        End Set
    End Property
    Public Property EmailCP() As String
        Get
            EmailCP = _EmailCP
        End Get
        Set(ByVal value As String)
            _EmailCP = value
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
    Public Property DiscountPO() As Decimal
        Get
            DiscountPO = _DiscountPO
        End Get
        Set(ByVal value As Decimal)
            _DiscountPO = value
        End Set
    End Property
    Public Property PPNPO() As Decimal
        Get
            PPNPO = _PPNPO
        End Get
        Set(ByVal value As Decimal)
            _PPNPO = value
        End Set
    End Property
    Public Property GrandPO() As Decimal
        Get
            GrandPO = _GrandPO
        End Get
        Set(ByVal value As Decimal)
            _GrandPO = value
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
    Public Property ApproveName() As String
        Get
            ApproveName = _ApproveName
        End Get
        Set(ByVal value As String)
            _ApproveName = value
        End Set
    End Property
    Public Property Enkripsi() As String
        Get
            Enkripsi = _Enkripsi
        End Get
        Set(ByVal value As String)
            _Enkripsi = value
        End Set
    End Property
    Public Property ValidationUpdate() As String
        Get
            ValidationUpdate = _ValidationUpdate
        End Get
        Set(ByVal value As String)
            _ValidationUpdate = value
        End Set
    End Property
    Public Property ValidationUpdateSalt() As String
        Get
            ValidationUpdateSalt = _ValidationUpdateSalt
        End Get
        Set(ByVal value As String)
            _ValidationUpdateSalt = value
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
    Public Property DocumentPO() As DataTable
        Get

            DocumentPO = _DocumentPO
        End Get
        Set(ByVal value As DataTable)
            _DocumentPO = value

        End Set
    End Property
    Public Property dtBudget() As DataTable
        Get

            dtBudget = _dtBudget
        End Get
        Set(ByVal value As DataTable)
            _dtBudget = value

        End Set
    End Property

    Public Property EmailVendor() As String
        Get
            EmailVendor = _EmailVendor
        End Get
        Set(ByVal value As String)
            _EmailVendor = value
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
    Public Property ProcurementType() As String
        Get
            ProcurementType = _ProcurementType
        End Get
        Set(ByVal value As String)
            _ProcurementType = value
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

    Public Property TDate() As DateTime
        Get
            TDate = _TDate
        End Get
        Set(ByVal value As DateTime)
            _TDate = value
        End Set
    End Property

    Public Property QuoteNo() As String
        Get
            QuoteNo = _QuoteNo
        End Get
        Set(ByVal value As String)
            _QuoteNo = value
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

    Public Property PPN() As Integer
        Get
            PPN = _PPN
        End Get
        Set(ByVal value As Integer)
            _PPN = value
        End Set
    End Property

    Public Property PPNValue() As Decimal
        Get
            PPNValue = _PPNValue
        End Get
        Set(ByVal value As Decimal)
            _PPNValue = value
        End Set
    End Property

    Public Property PPH() As Integer
        Get
            PPH = _PPH
        End Get
        Set(ByVal value As Integer)
            _PPH = value
        End Set
    End Property

    Public Property PPHValue() As Decimal
        Get
            PPHValue = _PPHValue
        End Get
        Set(ByVal value As Decimal)
            _PPHValue = value
        End Set
    End Property

    Public Property ServiceFeePODetail() As Decimal
        Get
            ServiceFeePODetail = _ServiceFeePODetail
        End Get
        Set(ByVal value As Decimal)
            _ServiceFeePODetail = value
        End Set
    End Property

    Public Property Discount() As Integer
        Get
            Discount = _Discount
        End Get
        Set(ByVal value As Integer)
            _Discount = value
        End Set
    End Property

    Public Property DiscountValue() As Decimal
        Get
            DiscountValue = _DiscountValue
        End Get
        Set(ByVal value As Decimal)
            _DiscountValue = value
        End Set
    End Property

    Public Property GrandTotal() As Decimal
        Get
            GrandTotal = _GrandTotal
        End Get
        Set(ByVal value As Decimal)
            _GrandTotal = value
        End Set
    End Property

    Public Property isStartPayed() As Boolean
        Get
            isStartPayed = _isStartPayed
        End Get
        Set(ByVal value As Boolean)
            _isStartPayed = value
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

    Public Property isStartReceive() As Boolean
        Get
            isStartReceive = _isStartReceive
        End Get
        Set(ByVal value As Boolean)
            _isStartReceive = value
        End Set
    End Property

    Public Property isFinishReceive() As Boolean
        Get
            isFinishReceive = _isFinishReceive
        End Get
        Set(ByVal value As Boolean)
            _isFinishReceive = value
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
    Public Property AdditionalNotes() As String
        Get
            AdditionalNotes = _AdditionalNotes
        End Get
        Set(ByVal value As String)
            _AdditionalNotes = value
        End Set
    End Property
    Public Property AddressDeliveredTo() As String
        Get
            AddressDeliveredTo = _AddressDeliveredTo
        End Get
        Set(ByVal value As String)
            _AddressDeliveredTo = value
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

    Public Property dtHeader() As DataTable
        Get
            dtHeader = _dtHeader
        End Get
        Set(ByVal value As DataTable)
            _dtHeader = value
        End Set
    End Property

    Public Property dtItem() As DataTable
        Get
            dtItem = _dtItem
        End Get
        Set(ByVal value As DataTable)
            _dtItem = value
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
    Public Property dtCard() As DataTable
        Get
            dtCard = _dtCard
        End Get
        Set(ByVal value As DataTable)
            _dtCard = value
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

    Public Property CodeVendor() As String
        Get
            CodeVendor = _CodeVendor
        End Get
        Set(ByVal value As String)
            _CodeVendor = value
        End Set
    End Property

    Public Property NameVendor() As String
        Get
            NameVendor = _NameVendor
        End Get
        Set(ByVal value As String)
            _NameVendor = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property

    Public Property PurchaseSite() As Int64
        Get
            PurchaseSite = _PurchaseSite
        End Get
        Set(ByVal value As Int64)
            _PurchaseSite = value
        End Set
    End Property

    Public Property PurchasePayment() As Int64
        Get
            PurchasePayment = _PurchasePayment
        End Get
        Set(ByVal value As Int64)
            _PurchasePayment = value
        End Set
    End Property

    Public Property DeliveredTo() As Int64
        Get
            DeliveredTo = _DeliveredTo
        End Get
        Set(ByVal value As Int64)
            _DeliveredTo = value
        End Set
    End Property
    Public Property CheckAsset() As Integer
        Get
            CheckAsset = _CheckAsset
        End Get
        Set(ByVal value As Integer)
            _CheckAsset = value
        End Set
    End Property
    Public Property LevelTermLeaseHold() As Integer
        Get
            LevelTermLeaseHold = _LevelTermLeaseHold
        End Get
        Set(ByVal value As Integer)
            _LevelTermLeaseHold = value
        End Set
    End Property
    Public Property GroupAsset() As String
        Get
            GroupAsset = _GroupAsset
        End Get
        Set(ByVal value As String)
            _GroupAsset = value
        End Set
    End Property

    Public Property DeliveredInvoiceTo() As Int64
        Get
            DeliveredInvoiceTo = _DeliveredInvoiceTo
        End Get
        Set(ByVal value As Int64)
            _DeliveredInvoiceTo = value
        End Set
    End Property

    Public Property AssetType() As Int64
        Get
            AssetType = _AssetType
        End Get
        Set(ByVal value As Int64)
            _AssetType = value
        End Set
    End Property

    Public Property DeliveredToName() As String
        Get
            DeliveredToName = _DeliveredToName
        End Get
        Set(ByVal value As String)
            _DeliveredToName = value
        End Set
    End Property

    Public Property DeliveredInvoiceToName() As String
        Get
            DeliveredInvoiceToName = _DeliveredInvoiceToName
        End Get
        Set(ByVal value As String)
            _DeliveredInvoiceToName = value
        End Set
    End Property

    Public Property dtTerm() As DataTable
        Get
            dtTerm = _dtTerm
        End Get
        Set(ByVal value As DataTable)
            _dtTerm = value
        End Set
    End Property

    Public Property isTermIn() As Boolean
        Get
            isTermIn = _isTermIn
        End Get
        Set(ByVal value As Boolean)
            _isTermIn = value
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

    Public Property ValueTerm() As Decimal
        Get
            ValueTerm = _ValueTerm
        End Get
        Set(ByVal value As Decimal)
            _ValueTerm = value
        End Set
    End Property

    Public Property DescTerm() As String
        Get
            DescTerm = _DescTerm
        End Get
        Set(ByVal value As String)
            _DescTerm = value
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

    Public Property TotalQty() As Integer
        Get
            TotalQty = _TotalQty
        End Get
        Set(ByVal value As Integer)
            _TotalQty = value
        End Set
    End Property

    Public Property BudgetStatus() As Integer
        Get
            BudgetStatus = _BudgetStatus
        End Get
        Set(ByVal value As Integer)
            _BudgetStatus = value
        End Set
    End Property
#End Region

#Region "Retrieve"

    Public Function RetrievePurchaseOrderDetailPRCardExport(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetailPRCardExport_Retrieve @FkPurchaseOrder"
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

    Public Function RetrieveDownloadPOSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseOrderDownload_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveDownloadPO(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDownload_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function CheckPurchaseOrder(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Check @Code"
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

    Public Function RetrievePurchaseOrder(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePurchaseOrderPopReceive(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_RetrieveAllPop @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePurchaseOrderPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_PurchaseOrder")) Then _Code = SqlDr("Code_PurchaseOrder")
                If Not IsDBNull(SqlDr("Date_PurchaseOrder")) Then _TDate = SqlDr("Date_PurchaseOrder")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Vendor")) Then _FkVendor = SqlDr("Fk_Vendor")
                If Not IsDBNull(SqlDr("QuoteNo_PurchaseOrder")) Then _QuoteNo = SqlDr("QuoteNo_PurchaseOrder")
                If Not IsDBNull(SqlDr("Fk_Currency")) Then _FkCurrency = SqlDr("Fk_Currency")
                If Not IsDBNull(SqlDr("Description_PurchaseOrder")) Then _Description = SqlDr("Description_PurchaseOrder")

                If Not IsDBNull(SqlDr("Additional_Notes")) Then _AdditionalNotes = SqlDr("Additional_Notes")

                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("PPN_PurchaseOrder")) Then _PPN = SqlDr("PPN_PurchaseOrder")
                If Not IsDBNull(SqlDr("PPNValue_PurchaseOrder")) Then _PPNValue = SqlDr("PPNValue_PurchaseOrder")
                If Not IsDBNull(SqlDr("PPH_PurchaseOrder")) Then _PPH = SqlDr("PPH_PurchaseOrder")
                If Not IsDBNull(SqlDr("PPHValue_PurchaseOrder")) Then _PPHValue = SqlDr("PPHValue_PurchaseOrder")

                If Not IsDBNull(SqlDr("ServiceFee_PurchaseOrderDetail")) Then _ServiceFeePODetail = SqlDr("ServiceFee_PurchaseOrderDetail")

                If Not IsDBNull(SqlDr("Discount_PurchaseOrder")) Then _Discount = SqlDr("Discount_PurchaseOrder")
                If Not IsDBNull(SqlDr("DiscountValue_PurchaseOrder")) Then _DiscountValue = SqlDr("DiscountValue_PurchaseOrder")
                If Not IsDBNull(SqlDr("GrandTotal_PurchaseOrder")) Then _GrandTotal = SqlDr("GrandTotal_PurchaseOrder")
                If Not IsDBNull(SqlDr("isStartPayed")) Then _isStartPayed = SqlDr("isStartPayed")
                If Not IsDBNull(SqlDr("isFullPayed")) Then _isFullPayed = SqlDr("isFullPayed")
                If Not IsDBNull(SqlDr("isStartReceive")) Then _isStartReceive = SqlDr("isStartReceive")
                If Not IsDBNull(SqlDr("isFinishReceive")) Then _isFinishReceive = SqlDr("isFinishReceive")
                If Not IsDBNull(SqlDr("ApprovalStatus_PurchaseOrder")) Then _ApprovalStatus = SqlDr("ApprovalStatus_PurchaseOrder")
                If Not IsDBNull(SqlDr("ApprovalRemarks_PurchaseOrder")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_PurchaseOrder")
                If Not IsDBNull(SqlDr("ApprovalLevel_PurchaseOrder")) Then _ApprovalLevel = SqlDr("ApprovalLevel_PurchaseOrder")
                If Not IsDBNull(SqlDr("ApproverBranch_PurchaseOrder")) Then _ApproverBranch = SqlDr("ApproverBranch_PurchaseOrder")
                If Not IsDBNull(SqlDr("ApproverPosition_PurchaseOrder")) Then _ApproverPosition = SqlDr("ApproverPosition_PurchaseOrder")
                If Not IsDBNull(SqlDr("AlternateBranch_PurchaseOrder")) Then _AlternateBranch = SqlDr("AlternateBranch_PurchaseOrder")
                If Not IsDBNull(SqlDr("AlternatePosition_PurchaseOrder")) Then _AlternatePosition = SqlDr("AlternatePosition_PurchaseOrder")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("Code_Vendor")) Then _CodeVendor = SqlDr("Code_Vendor")
                If Not IsDBNull(SqlDr("Name_Vendor")) Then _NameVendor = SqlDr("Name_Vendor")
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

                If Not IsDBNull(SqlDr("DeliveredTo")) Then _DeliveredTo = SqlDr("DeliveredTo")
                If Not IsDBNull(SqlDr("Address_DeliveredTo")) Then _AddressDeliveredTo = SqlDr("Address_DeliveredTo")
                If Not IsDBNull(SqlDr("ProcurementType")) Then _ProcurementType = SqlDr("ProcurementType")
                If Not IsDBNull(SqlDr("PeriodOtherStart")) Then _PeriodOtherStart = SqlDr("PeriodOtherStart")
                If Not IsDBNull(SqlDr("PeriodOtherEnd")) Then _PeriodOtherEnd = SqlDr("PeriodOtherEnd")
                If Not IsDBNull(SqlDr("BudgetPO")) Then _BudgetPO = SqlDr("BudgetPO")


                If Not IsDBNull(SqlDr("DeliveredInvoiceTo")) Then _DeliveredInvoiceTo = SqlDr("DeliveredInvoiceTo")
                If Not IsDBNull(SqlDr("DeliverToName")) Then _DeliveredToName = SqlDr("DeliverToName")
                If Not IsDBNull(SqlDr("DeliverInvoiceToName")) Then _DeliveredInvoiceToName = SqlDr("DeliverInvoiceToName")
                If Not IsDBNull(SqlDr("Purchase_Site")) Then _PurchaseSite = SqlDr("Purchase_Site")
                If Not IsDBNull(SqlDr("Purchase_Payment")) Then _PurchasePayment = SqlDr("Purchase_Payment")
                If Not IsDBNull(SqlDr("AssetType")) Then _AssetType = SqlDr("AssetType")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("Value_Currency")) Then _CurrencyRate = SqlDr("Value_Currency")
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


    Public Function RetrievePurchaseOrderBranchAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_BranchAsset @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("DeliveredTo")) Then _DeliveredTo = SqlDr("DeliveredTo")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePurchaseOrderCheckAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_CheckAsset @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("CheckAsset")) Then _CheckAsset = SqlDr("CheckAsset")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrievePurchaseOrderAssetGroup(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_AssetGroup @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("ItemGroupAsset")) Then _GroupAsset = SqlDr("ItemGroupAsset")
                If Not IsDBNull(SqlDr("LevelPOLeasehold")) Then _LevelTermLeaseHold = SqlDr("LevelPOLeasehold")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveReportPurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PkPO", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Report_PrintPurchaseOrder @PkPO"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read

                If Not IsDBNull(SqlDr("Date_PurchaseOrder")) Then _DatePO = SqlDr("Date_PurchaseOrder")
                If Not IsDBNull(SqlDr("Code_PurchaseOrder")) Then _CodePO = SqlDr("Code_PurchaseOrder")
                If Not IsDBNull(SqlDr("PembuatPO")) Then _CreatePO = SqlDr("PembuatPO")
                If Not IsDBNull(SqlDr("BranchPembuatPO")) Then _CreateBranch = SqlDr("BranchPembuatPO")
                If Not IsDBNull(SqlDr("AddressPembuatPO")) Then _CreateAddress = SqlDr("AddressPembuatPO")
                If Not IsDBNull(SqlDr("PhonePembuatPO")) Then _CreatePhone = SqlDr("PhonePembuatPO")
                If Not IsDBNull(SqlDr("FaxPembuatPO")) Then _CreateFax = SqlDr("FaxPembuatPO")
                If Not IsDBNull(SqlDr("EmailPembuatPO")) Then _CreateEmail = SqlDr("EmailPembuatPO")
                If Not IsDBNull(SqlDr("Name_VendorContact")) Then _VendorPO = SqlDr("Name_VendorContact")
                If Not IsDBNull(SqlDr("Name_Vendor")) Then _VendorName = SqlDr("Name_Vendor")

                If Not IsDBNull(SqlDr("Address_Vendor")) Then _VendorAddress = SqlDr("Address_Vendor")
                If Not IsDBNull(SqlDr("Phone_Vendor")) Then _VendorPhone = SqlDr("Phone_Vendor")
                If Not IsDBNull(SqlDr("Fax_Vendor")) Then _VendorFax = SqlDr("Fax_Vendor")
                If Not IsDBNull(SqlDr("Email_Vendor")) Then _VendorEmail = SqlDr("Email_Vendor")

                If Not IsDBNull(SqlDr("Additional_Notes")) Then _AddNote = SqlDr("Additional_Notes")
                'If Not IsDBNull(SqlDr("Name_BranchContact")) Then _BranchCP = SqlDr("Name_BranchContact")
                'If Not IsDBNull(SqlDr("Phone_BranchContact")) Then _PhoneCP = SqlDr("Phone_BranchContact")
                'If Not IsDBNull(SqlDr("Fax_BranchContact")) Then _FaxCP = SqlDr("Fax_BranchContact")
                'If Not IsDBNull(SqlDr("Email_BranchContact")) Then _EmailCP = SqlDr("Email_BranchContact")
                If Not IsDBNull(SqlDr("Subtotal")) Then _SubtotalPO = SqlDr("Subtotal")
                If Not IsDBNull(SqlDr("Discount_PurchaseOrder")) Then _DiscountPO = SqlDr("Discount_PurchaseOrder")
                If Not IsDBNull(SqlDr("PPNValue_PurchaseOrder")) Then _PPNPO = SqlDr("PPNValue_PurchaseOrder")
                If Not IsDBNull(SqlDr("GrandTotal_PurchaseOrder")) Then _GrandPO = SqlDr("GrandTotal_PurchaseOrder")
                If Not IsDBNull(SqlDr("QuoteNo")) Then _QuoteNo = SqlDr("QuoteNo")
                If Not IsDBNull(SqlDr("DeliveredInvoice")) Then _AddressInvoice = SqlDr("DeliveredInvoice")


















            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePurchaseOrderSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseOrder_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePurchaseOrderSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, -1).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Search @BySearch, @TxtSearch"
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

    Public Function RetrievePurchaseOrderSearchPopUpReceive(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, -1).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_SearchPop @BySearch, @TxtSearch"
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

    Public Function RetrievePurchaseOrderDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetail_RetrieveAll @Pk"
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

    Public Function RetrievePurchaseOrderDetailReceive(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetail_RetrieveAllReceive @Pk"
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

    Public Function RetrievePurchaseOrderDetailView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetail_Retrieve @FkPurchaseOrder"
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

    Public Function RetrievePurchaseOrderDetailViewReport(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PkPO", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Report_PrintPurchaseOrder @PkPO"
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

    Public Function RetrievePurchaseOrderDetailPRDocView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetailPRDoc_Retrieve @FkPurchaseOrder"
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
    Public Function RetrievePurchaseOrderDetailPRDocView2(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PODocument_Retrieve @FkPurchaseOrder"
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



    Public Function RetrievePurchaseOrderDetailPRCardView(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetailPRCard_Retrieve @FkPurchaseOrder"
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

    Public Function RetrievePurchaseOrderHeader(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderHeader_RetrieveAll @Pk"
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
    'Public Function RetrievePurchaseOrderBudget(ByRef POBudget As DataSet, ByRef s_strErrorMessage As String) As Boolean


    '    Dim o_sqlConnPOBudget As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim o_sqlCmdPOBudget As New SqlCommand

    '    Try
    '        o_sqlConnPOBudget.Open()

    '        With o_sqlCmdPOBudget
    '            .Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk

    '            .CommandType = CommandType.Text
    '            .CommandText = "PurchaseOrderBudget_Retrieve @FkPurchaseOrder"
    '            .Connection = o_sqlConnPOBudget
    '        End With

    '        Dim o_sqlDAPOBudget As New SqlDataAdapter(o_sqlCmdPOBudget)
    '        o_sqlDAPOBudget.Fill(POBudget)

    '        Return True

    '    Catch ex As Exception
    '        s_strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        o_sqlConnPOBudget.Close()
    '    End Try
    'End Function
    Public Function RetrievePurchaseOrderBudgetPR(ByRef POBudget As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnPOBudget As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdPOBudget As New SqlCommand

        Try
            o_sqlConnPOBudget.Open()

            With o_sqlCmdPOBudget
                .Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "PurchaseOrderBudgetPR_Retrieve @FkPurchaseOrder"
                .Connection = o_sqlConnPOBudget
            End With

            Dim o_sqlDAPOBudget As New SqlDataAdapter(o_sqlCmdPOBudget)
            o_sqlDAPOBudget.Fill(POBudget)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnPOBudget.Close()
        End Try
    End Function

    Public Function RetrievePurchaseOrderHeader(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderHeader_RetrieveAll @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("BudgetStatus")) Then _BudgetStatus = SqlDr("BudgetStatus")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function PODocumentDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FKPODocument", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "PurchaseOrderDocument_Retrieve @FKPODocument"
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

    'Public Function RetreivePurchaseOrderTerm(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "PurchaseOrderTerm_RetreiveByPk @Pk"
    '        SqlCmd.Connection = SqlConn
    '        Dim sqlDa As New SqlDataAdapter(SqlCmd)
    '        sqlDa.Fill(dsData)
    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function

    'Public Function RetreivePurchaseOrderTerm(ByRef strErrorMessage As String) As Boolean

    '    Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Dim SqlDr As SqlDataReader
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "PurchaseOrderTerm_RetreiveByPk @Pk"
    '        SqlCmd.Connection = SqlConn
    '        SqlDr = SqlCmd.ExecuteReader
    '        While SqlDr.Read
    '            'If Not IsDBNull(SqlDr("Code_PurchaseOrder")) Then _Code = SqlDr("Code_PurchaseOrder")
    '            If Not IsDBNull(SqlDr("Level_PurchaseOrderTerm")) Then _LevelTerm = SqlDr("Level_PurchaseOrderTerm")
    '            If Not IsDBNull(SqlDr("PaymentValue_PurchaseOrderTerm")) Then _ValueTerm = SqlDr("PaymentValue_PurchaseOrderTerm")
    '            If Not IsDBNull(SqlDr("Description_PurchaseOrderTerm")) Then _DescTerm = SqlDr("Description_PurchaseOrderTerm")
    '        End While
    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    End Try
    'End Function

    Public Function PODownloadDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FKPOUpload", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "PurchaseOrderDocumentUpload_Retrieve @FKPOUpload"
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
    Public Function CreatePurchaseOrder(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@QuoteNo", SqlDbType.VarChar, 50).Value = _QuoteNo
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency

            SqlCmd.Parameters.Add("@PurchaseSite", SqlDbType.BigInt).Value = _PurchaseSite
            SqlCmd.Parameters.Add("@PurchasePayment", SqlDbType.BigInt).Value = _PurchasePayment

            SqlCmd.Parameters.Add("@DeliveredTo", SqlDbType.BigInt).Value = _DeliveredTo
            SqlCmd.Parameters.Add("@AddressDeliveredTo", SqlDbType.VarChar, -1).Value = _AddressDeliveredTo
            SqlCmd.Parameters.Add("@DeliveredInvoiceTo", SqlDbType.BigInt).Value = _DeliveredInvoiceTo
            SqlCmd.Parameters.Add("@AssetType", SqlDbType.BigInt).Value = _AssetType

            SqlCmd.Parameters.Add("@PPN", SqlDbType.Int).Value = _PPN
            SqlCmd.Parameters.Add("@PPNValue", SqlDbType.Decimal).Value = _PPNValue
            SqlCmd.Parameters.Add("@PPH", SqlDbType.Int).Value = _PPH
            SqlCmd.Parameters.Add("@PPHValue", SqlDbType.Decimal).Value = _PPHValue
            SqlCmd.Parameters.Add("@Discount", SqlDbType.Int).Value = _Discount
            SqlCmd.Parameters.Add("@DiscountValue", SqlDbType.Decimal).Value = _DiscountValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@AdditionalNotes", SqlDbType.VarChar, -1).Value = _AdditionalNotes

            SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _GrandTotal
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@isTermIn", SqlDbType.Bit).Value = _isTermIn
            SqlCmd.Parameters.Add("@TotalQty", SqlDbType.Int).Value = _TotalQty

            SqlCmd.Parameters.Add("@ProcurementType", SqlDbType.VarChar, 20).Value = _ProcurementType
            SqlCmd.Parameters.Add("@PeriodOtherStart", SqlDbType.Date).Value = _PeriodOtherStart
            SqlCmd.Parameters.Add("@PeriodOtherEnd", SqlDbType.Date).Value = _PeriodOtherEnd
            SqlCmd.Parameters.Add("@BudgetPO", SqlDbType.Decimal).Value = _BudgetPO



            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Insert @Code, @FkItemGroup, @QuoteNo, @FkBranch, @FkVendor, @FkCurrency, " &
                                  " @PurchaseSite, @PurchasePayment, @DeliveredTo,@AddressDeliveredTo, @DeliveredInvoiceTo, @AssetType, " &
                                  " @PPN, @PPNValue, @PPH, @PPHValue, @Discount, @DiscountValue, @Description,@AdditionalNotes, " &
                                  " @GrandTotal, @PIC, @PICBranch, @PICPosition, @isTermIn, @TotalQty, @ProcurementType, @PeriodOtherStart,@PeriodOtherEnd,@BudgetPO"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
                If Not IsDBNull(SqlDr("BudgetStatus")) Then _BudgetStatus = SqlDr("BudgetStatus") 'Else Throw New Exception("Budget For " & _NameBranch & " Not Exist. Please Create Budget First.")
            End While
            SqlDr.Close()

            If _BudgetStatus = -1 Then
                Throw New Exception("Budget Not Exist. Please Create Budget First.")
            End If

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = dtHeader.Rows(i).Item("Fk_PurchaseRequest").ToString
                SqlCmd.Parameters.Add("@BudgetStatus", SqlDbType.VarChar, 50).Value = _BudgetStatus
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderHeader_Insert @FkPurchaseOrder, @FkPurchaseRequest, @BudgetStatus"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_PurchaseRequest").ToString
                SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Item").ToString
                SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtItem.Rows(i).Item("Name_PurchaseOrderDetail").ToString
                If _dtItem.Rows(i).Item("NeedDate_PurchaseOrderDetail").ToString = "" Then
                    SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = "2000-01-01 00:00:00"
                Else
                    SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = _dtItem.Rows(i).Item("NeedDate_PurchaseOrderDetail").ToString
                End If


                SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _dtItem.Rows(i).Item("User_PurchaseOrderDetail").ToString
                If _dtItem.Rows(i).Item("Fk_Section").ToString = "" Then
                    SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = 0
                Else
                    SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Section").ToString
                End If


                SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Location").ToString
                SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Qty_PurchaseOrderDetail").ToString
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("Price_PurchaseOrderDetail").ToString

                If _dtItem.Rows(i).Item("OtherExpense_PurchaseOrderDetail").ToString = "" Then
                    SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("OtherExpense_PurchaseOrderDetail").ToString
                End If

                If _dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail").ToString = "" Then
                    SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail").ToString
                End If


                SqlCmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail").ToString
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("Description_PurchaseOrderDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderDetail_Insert @FkPurchaseOrder, @FkPurchaseRequest, @FkItem, @Name, @NeedDate, @User, @FkSection, @FkLocation, @Qty, @Price, @OtherExpense,@ServiceFee, @SubTotal, @Description"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next





            For i As Integer = 0 To _dtDocument.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Fk_PRDocument_Id", SqlDbType.BigInt).Value = _dtDocument.Rows(i).Item("Fk_PRDocument_Id").ToString
                SqlCmd.Parameters.Add("@DocumentNo", SqlDbType.VarChar, 255).Value = _dtDocument.Rows(i).Item("DocumentNo").ToString
                SqlCmd.Parameters.Add("@FileName", SqlDbType.VarChar, 255).Value = _dtDocument.Rows(i).Item("FileName").ToString
                SqlCmd.Parameters.Add("@ContentType", SqlDbType.VarChar, 255).Value = String.Empty
                SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtDocument.Rows(i).Item("isiFile")

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderDetailPRDoc_Insert @FkPurchaseOrder, @Fk_PRDocument_Id, @DocumentNo, @FileName, @ContentType, @isiFile"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next



            For i As Integer = 0 To _dtCard.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_PurchaseOrder", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Pk_PurchaseRequest", SqlDbType.BigInt).Value = _dtCard.Rows(i).Item("Pk_PurchaseRequest").ToString
                SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _dtCard.Rows(i).Item("Fk_Employee").ToString
                SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("PKS").ToString
                SqlCmd.Parameters.Add("@Name_Employee", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("Name_Employee").ToString
                SqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.BigInt).Value = _dtCard.Rows(i).Item("Fk_Branch").ToString
                SqlCmd.Parameters.Add("@PositionEnglish", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("PositionEnglish").ToString
                'SqlCmd.Parameters.Add("@PositionIndonesia", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("PositionIndonesia").ToString
                SqlCmd.Parameters.Add("@OfficeEmail", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("OfficeEmail").ToString
                SqlCmd.Parameters.Add("@OfficeAddress", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("OfficeAddress").ToString
                SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("Phone").ToString
                SqlCmd.Parameters.Add("@Ext", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("Ext").ToString
                SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("Fax").ToString
                SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("MobilePhone").ToString
                SqlCmd.Parameters.Add("@CardType", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("CardType").ToString
                SqlCmd.Parameters.Add("@QtyCard", SqlDbType.Int).Value = _dtCard.Rows(i).Item("QtyCard").ToString
                SqlCmd.Parameters.Add("@PriceCard", SqlDbType.Decimal).Value = _dtCard.Rows(i).Item("PriceCard").ToString



                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderDetailPRCard_Insert @Fk_PurchaseOrder, @Pk_PurchaseRequest,@Fk_Employee, @PKS, @Name_Employee, @Fk_Branch, @PositionEnglish, @OfficeEmail, @OfficeAddress, @Phone,@Ext, @Fax, @MobilePhone, @CardType, @QtyCard, @PriceCard"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next







            For i As Integer = 0 To _dtTerm.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkPO", SqlDbType.BigInt).Value = _Pk
                    .Parameters.Add("@LevelPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(1).ToString
                    .Parameters.Add("@DueDatePOTerm", SqlDbType.DateTime).Value = _dtTerm.Rows(i).Item(0).ToString
                    .Parameters.Add("@DescriptionPOTerm", SqlDbType.VarChar, -1).Value = _dtTerm.Rows(i).Item(2).ToString
                    .Parameters.Add("@PercentPaymentPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(3).ToString
                    .Parameters.Add("@ValuePaymentPOTerm", SqlDbType.Decimal).Value = _dtTerm.Rows(i).Item(4).ToString
                    .CommandType = CommandType.Text
                    .CommandText = "PurchaseOrderTerm_Insert @FkPO, @LevelPOTerm, @DueDatePOTerm, @PercentPaymentPOTerm, @ValuePaymentPOTerm, @DescriptionPOTerm"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next


            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PODocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PurchaseOrderDocument_insert" &
                                            " @Fk_PODocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'Dim TotalBudget As Decimal = 0
            'For i As Integer = 0 To _dtBudget.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    With SqlCmd
            '        .Transaction = SqlTransc
            '        .Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            '        .Parameters.Add("@FkBudgetRecord", SqlDbType.BigInt).Value = _dtBudget.Rows(i).Item(0)
            '        TotalBudget = TotalBudget + _dtBudget.Rows(i).Item(2)

            '        .Parameters.Add("@BudgetAmount", SqlDbType.Decimal).Value = _dtBudget.Rows(i).Item(2)
            '        .Parameters.Add("@BudgetTotal", SqlDbType.Decimal).Value = TotalBudget
            '        .Parameters.Add("@Price", SqlDbType.Decimal).Value = _GrandTotal

            '        .CommandType = CommandType.Text
            '        .CommandText = "PurchaseOrderBudget_Insert @FkPurchaseOrder,@FkBudgetRecord, @BudgetAmount,@budgettotal,@price"
            '        .Connection = SqlConn
            '        .ExecuteNonQuery()
            '    End With
            'Next



            SqlTransc.Commit()

            If _Pk <> 0 Then
                Dim SqlConn4 As New SqlConnection(OverrideVariable._TPMConnectionString)
                Dim SqlCmd4 As New SqlCommand
                SqlConn4.Open()
                SqlCmd4.CommandType = CommandType.Text
                SqlCmd4.CommandText = "EXEC sp_Mail_SendAlert " & "'PODCreate'," & "'" & Code & "'," & Pk & ",0,0"
                SqlCmd4.Connection = SqlConn4
                SqlCmd4.ExecuteNonQuery()
            End If




            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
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

    Public Function CreateUploadDocumentPO(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@NameVendor", SqlDbType.VarChar, 50).Value = _NameVendor
            SqlCmd.Parameters.Add("@Email_Vendor", SqlDbType.VarChar, 50).Value = _EmailVendor
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDocumentUploadHeader_insert @FkVendor, @NameVendor, @Email_Vendor, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            'If _Pk = 0 Then
            '    Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            'End If

            For i As Integer = 0 To _DocumentPO.Rows.Count - 1
                If Not String.IsNullOrEmpty(_DocumentPO.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkPurchaseOrderUploadHeader", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _DocumentPO.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _DocumentPO.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _DocumentPO.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _DocumentPO.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PurchaseOrderDocumentUpload_insert" &
                                            " @FkPurchaseOrderUploadHeader," &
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
            _DocumentPO.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()

            SqlCmd.Dispose()
        End Try
    End Function


#End Region

#Region "Edit"
    Public Function EditPurchaseOrder(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@QuoteNo", SqlDbType.VarChar, 50).Value = _QuoteNo
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency

            SqlCmd.Parameters.Add("@PurchaseSite", SqlDbType.BigInt).Value = _PurchaseSite
            SqlCmd.Parameters.Add("@PurchasePayment", SqlDbType.BigInt).Value = _PurchasePayment
            SqlCmd.Parameters.Add("@DeliveredTo", SqlDbType.BigInt).Value = _DeliveredTo

            SqlCmd.Parameters.Add("@AddressDeliveredTo", SqlDbType.VarChar, -1).Value = _AddressDeliveredTo

            SqlCmd.Parameters.Add("@DeliveredInvoiceTo", SqlDbType.BigInt).Value = _DeliveredInvoiceTo
            SqlCmd.Parameters.Add("@AssetType", SqlDbType.BigInt).Value = _AssetType

            SqlCmd.Parameters.Add("@PPN", SqlDbType.Int).Value = _PPN
            SqlCmd.Parameters.Add("@PPNValue", SqlDbType.Decimal).Value = _PPNValue
            SqlCmd.Parameters.Add("@PPH", SqlDbType.Int).Value = _PPH
            SqlCmd.Parameters.Add("@PPHValue", SqlDbType.Decimal).Value = _PPHValue
            SqlCmd.Parameters.Add("@Discount", SqlDbType.Int).Value = _Discount
            SqlCmd.Parameters.Add("@DiscountValue", SqlDbType.Decimal).Value = _DiscountValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@AdditionalNotes", SqlDbType.VarChar, -1).Value = _AdditionalNotes

            SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _GrandTotal
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@isTermin", SqlDbType.Bit).Value = _isTermIn

            SqlCmd.Parameters.Add("@ProcurementType", SqlDbType.VarChar, 20).Value = _ProcurementType
            SqlCmd.Parameters.Add("@PeriodOtherStart", SqlDbType.Date).Value = _PeriodOtherStart
            SqlCmd.Parameters.Add("@PeriodOtherEnd", SqlDbType.Date).Value = _PeriodOtherEnd
            SqlCmd.Parameters.Add("@BudgetPO", SqlDbType.Decimal).Value = _BudgetPO


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Edit @Pk, @Code, @FkItemGroup, @QuoteNo,	@FkBranch, @FkVendor, " &
                                    " @FkCurrency, @PurchaseSite, @PurchasePayment, @DeliveredTo, @AddressDeliveredTo, @DeliveredInvoiceTo, " &
                                    " @AssetType, @PPN, @PPNValue, @PPH, @PPHValue,	@Discount, @DiscountValue, @Description, @AdditionalNotes, " &
                                    " @GrandTotal, @PIC, @PICBranch, @PICPosition, @isTermin, @ProcurementType, @PeriodOtherStart,@PeriodOtherEnd,@BudgetPO "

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

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderHeader_Delete @FkPurchaseOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = dtHeader.Rows(i).Item("Fk_PurchaseRequest").ToString
                SqlCmd.Parameters.Add("@BudgetStatus", SqlDbType.VarChar, 50).Value = _BudgetStatus
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderHeader_Insert @FkPurchaseOrder, @FkPurchaseRequest, @BudgetStatus"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next


            'If _dtCard Is Nothing Then
            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDetail_Delete @FkPurchaseOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_PurchaseRequest").ToString
                SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Item").ToString
                SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtItem.Rows(i).Item("Name_PurchaseOrderDetail").ToString
                If _dtItem.Rows(i).Item("NeedDate_PurchaseOrderDetail").ToString = "" Then
                    SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = "2000-01-01 00:00:00"
                Else

                    SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = _dtItem.Rows(i).Item("NeedDate_PurchaseOrderDetail").ToString
                End If

                SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _dtItem.Rows(i).Item("User_PurchaseOrderDetail").ToString
                If _dtItem.Rows(i).Item("Fk_Section").ToString = "" Then
                    SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = 0
                Else
                    SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Section").ToString
                End If


                SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Location").ToString
                SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Qty_PurchaseOrderDetail").ToString
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("Price_PurchaseOrderDetail").ToString
                If _dtItem.Rows(i).Item("OtherExpense_PurchaseOrderDetail").ToString = "" Then
                    SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@OtherExpense", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("OtherExpense_PurchaseOrderDetail").ToString
                End If

                If _dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail").ToString = "" Then
                    SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = 0
                Else
                    SqlCmd.Parameters.Add("@ServiceFee", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail").ToString
                End If


                SqlCmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = _dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail").ToString
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("Description_PurchaseOrderDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderDetail_Insert @FkPurchaseOrder, @FkPurchaseRequest, @FkItem, @Name, @NeedDate, @User, @FkSection, @FkLocation, @Qty, @Price, @OtherExpense, @ServiceFee, @SubTotal, @Description"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            'Else


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderPRCard_delete @FkPurchaseOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtCard.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_PurchaseOrder", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Pk_PurchaseRequest", SqlDbType.BigInt).Value = _dtCard.Rows(i).Item("Pk_PurchaseRequest").ToString
                SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _dtCard.Rows(i).Item("Fk_Employee").ToString
                SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("PKS").ToString
                SqlCmd.Parameters.Add("@Name_Employee", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("Name_Employee").ToString
                SqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.BigInt).Value = _dtCard.Rows(i).Item("Fk_Branch").ToString
                SqlCmd.Parameters.Add("@PositionEnglish", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("PositionEnglish").ToString
                'SqlCmd.Parameters.Add("@PositionIndonesia", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("PositionIndonesia").ToString
                SqlCmd.Parameters.Add("@OfficeEmail", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("OfficeEmail").ToString
                SqlCmd.Parameters.Add("@OfficeAddress", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("OfficeAddress").ToString
                SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("Phone").ToString
                SqlCmd.Parameters.Add("@Ext", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("Ext").ToString
                SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("Fax").ToString
                SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("MobilePhone").ToString
                SqlCmd.Parameters.Add("@CardType", SqlDbType.VarChar, 50).Value = _dtCard.Rows(i).Item("CardType").ToString
                SqlCmd.Parameters.Add("@QtyCard", SqlDbType.Int).Value = _dtCard.Rows(i).Item("QtyCard").ToString
                SqlCmd.Parameters.Add("@PriceCard", SqlDbType.Decimal).Value = _dtCard.Rows(i).Item("PriceCard").ToString



                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderDetailPRCard_Insert @Fk_PurchaseOrder, @Pk_PurchaseRequest,@Fk_Employee, @PKS, @Name_Employee, @Fk_Branch, @PositionEnglish, @OfficeEmail, @OfficeAddress, @Phone,@Ext, @Fax, @MobilePhone, @CardType, @QtyCard, @PriceCard"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            'End If



            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderPRDoc_delete @FkPurchaseOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            For i As Integer = 0 To _dtDocument.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Fk_PRDocument_Id", SqlDbType.BigInt).Value = _dtDocument.Rows(i).Item("Fk_PRDocument_Id").ToString
                SqlCmd.Parameters.Add("@DocumentNo", SqlDbType.VarChar, 255).Value = _dtDocument.Rows(i).Item("DocumentNo").ToString
                SqlCmd.Parameters.Add("@FileName", SqlDbType.VarChar, 255).Value = _dtDocument.Rows(i).Item("FileName").ToString
                SqlCmd.Parameters.Add("@ContentType", SqlDbType.VarChar, 255).Value = String.Empty
                SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtDocument.Rows(i).Item("isiFile")

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseOrderDetailPRDoc_Insert @FkPurchaseOrder, @Fk_PRDocument_Id, @DocumentNo, @FileName, @ContentType, @isiFile"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next











            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderTerm_Delete @FkPurchaseOrder"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtTerm.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkPO", SqlDbType.BigInt).Value = _Pk
                    .Parameters.Add("@LevelPOTerm", SqlDbType.Int).Value = i + 1
                    .Parameters.Add("@DueDatePOTerm", SqlDbType.DateTime).Value = _dtTerm.Rows(i).Item("DueDate_PurchaseOrderTerm").ToString
                    .Parameters.Add("@DescriptionPOTerm", SqlDbType.VarChar, -1).Value = _dtTerm.Rows(i).Item("Description_PurchaseOrderTerm").ToString
                    .Parameters.Add("@PercentPaymentPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item("PaymentPercent_PurchaseOrderTerm").ToString
                    .Parameters.Add("@ValuePaymentPOTerm", SqlDbType.Decimal).Value = _dtTerm.Rows(i).Item("PaymentValue_PurchaseOrderTerm").ToString
                    .CommandType = CommandType.Text
                    .CommandText = "PurchaseOrderTerm_Insert @FkPO, @LevelPOTerm, @DueDatePOTerm, @PercentPaymentPOTerm, @ValuePaymentPOTerm, @DescriptionPOTerm"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_PODocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrderDocument_delete @Fk_PODocument_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PODocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PurchaseOrderDocument_insert" &
                                            " @Fk_PODocument_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"

                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next



            'SqlCmd = New SqlCommand

            'SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "PurchaseOrderBudget_Delete @FkPurchaseOrder"
            'SqlCmd.Connection = SqlConn
            'SqlDr = SqlCmd.ExecuteReader
            'SqlDr.Close()


            'Dim TotalBudget As Decimal = 0
            'For i As Integer = 0 To _dtBudget.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    With SqlCmd
            '        .Transaction = SqlTransc
            '        .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
            '        .Parameters.Add("@FkBudgetRecord", SqlDbType.BigInt).Value = _dtBudget.Rows(i).Item("Fk_BudgetRecord")
            '        TotalBudget = TotalBudget + _dtBudget.Rows(i).Item("Total_BudgetAmount")
            '        .Parameters.Add("@BudgetAmount", SqlDbType.Decimal).Value = _dtBudget.Rows(i).Item("Total_BudgetAmount")
            '        .Parameters.Add("@BudgetTotal", SqlDbType.Decimal).Value = TotalBudget
            '        .Parameters.Add("@Price", SqlDbType.Decimal).Value = _GrandTotal
            '        .CommandType = CommandType.Text
            '        .CommandText = "PurchaseOrderBudget_Insert @FkVendorClaim,@FkBudgetRecord, @BudgetAmount,@budgettotal,@price"
            '        .Connection = SqlConn
            '        .ExecuteNonQuery()
            '    End With
            'Next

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
    Public Function RemovePurchaseOrder(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseOrder_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
    Public Function ApprovePurchaseOrder(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@Enkripsi", SqlDbType.VarChar, -1).Value = _Enkripsi
            SqlCmd.Parameters.Add("@ValidationUpdate", SqlDbType.VarChar, -1).Value = _ValidationUpdate
            SqlCmd.Parameters.Add("@ValidationUpdateSalt", SqlDbType.VarChar, -1).Value = _ValidationUpdateSalt


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks, @Enkripsi,@ValidationUpdate,@ValidationUpdateSalt"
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

    Public Function PendingPurchaseOrder(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseOrder_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectPurchaseOrder(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseOrder_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
            SqlCmd.CommandText = "PurchaseOrder_GetLasRunningNumber @Branch"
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
