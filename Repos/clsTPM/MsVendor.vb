Imports System.Data.SqlClient
Imports System.Data.SqlDbType

Public Class MsVendor
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _Address As String
    Dim _Village As String
    Dim _SubDistrict As String
    Dim _City As String
    Dim _ZipCode As String
    Dim _Phone As String
    Dim _Fax As String
    Dim _Reference As String
    Dim _Email As String
    Dim _Website As String
    Dim _Description As String
    Dim _FkBank As Int64
    Dim _BankAccountNo As String
    Dim _BankAccountName As String
    Dim _BankBranch As String

    Dim _FkBankCurrency As Int64

    Dim _FkBankOther As Int64
    Dim _BankAccountOtherNo As String
    Dim _BankAccountOtherName As String
    Dim _BankBranchOther As String
    Dim _FkBankCurrencyOther As Int64

    Dim _NPWPNo As String
    Dim _NPWPName As String
    Dim _NPWPDate As String
    Dim _NPWPAddress As String
    Dim _AccountCOA As String
    Dim _PPHCOA As String
    Dim _isBlackList As Boolean
    Dim _dtContact As DataTable
    Dim _dtScore As DataTable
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
    Dim _DateScore As DateTime
    Dim _Score As Integer
    Dim _CodeBank As String
    Dim _NameBank As String
    Dim _Currency As String
    Dim _NameBankOther As String
    Dim _CurrencyOther As String
    Dim _VendorType As Integer

    Dim _CreatorBy As String
    Dim _PICName As String
    Dim _LastEditorBy As String
    Dim _LastEditorDate As DateTime
    Dim _ApprovalStatus As String
    Dim _ApprovalRemarks As String
    Dim _ApprovalLevel As Integer
    Dim _AlternateBranch As Int64
    Dim _AlternatePosition As Int64
    Dim _dtInventoryDocumentDetail As DataTable
    Dim _AggrementLetter As DataTable
    Dim _FullName As String
    Dim _CreatorBranch As Int64
    Dim _Result1 As String
    Dim _ApproveName As String


    Dim _TransactionTypeVendor As String
    Dim _GLNo As String
    Dim _GLName As String
    Dim _PPHName As String
    Dim _PPHRateOriginal As Decimal
    Dim _PPHRateUse As Decimal
    Dim _PPNRateOriginal As Decimal
    Dim _PPNRateUse As Decimal

    Dim _dtVendorGL As DataTable
    Dim _dtBank As DataTable
    Dim _DPPRate As Decimal

    Dim _ResidentType As String
    Dim _Country As String
    Dim _BankDescription As String
    Dim _NIK As String

#End Region

#Region "Property"
    Public Property DPPRate() As Decimal
        Get
            DPPRate = _DPPRate
        End Get
        Set(ByVal value As Decimal)
            _DPPRate = value
        End Set
    End Property

    Public Property TransactionTypeVendor() As String
        Get
            TransactionTypeVendor = _TransactionTypeVendor
        End Get
        Set(ByVal value As String)
            _TransactionTypeVendor = value
        End Set
    End Property

    Public Property ResidentType() As String
        Get
            ResidentType = _ResidentType
        End Get
        Set(ByVal value As String)
            _ResidentType = value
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
    Public Property Country() As String
        Get
            Country = _Country
        End Get
        Set(ByVal value As String)
            _Country = value
        End Set
    End Property
    Public Property BankDescription() As String
        Get
            BankDescription = _BankDescription
        End Get
        Set(ByVal value As String)
            _BankDescription = value
        End Set
    End Property
    Public Property GLNo() As String
        Get
            GLNo = _GLNo
        End Get
        Set(ByVal value As String)
            _GLNo = value
        End Set
    End Property
    Public Property GLName() As String
        Get
            GLName = _GLName
        End Get
        Set(ByVal value As String)
            _GLName = value
        End Set
    End Property

    Public Property PPHName() As String
        Get
            PPHName = _PPHName
        End Get
        Set(ByVal value As String)
            _PPHName = value
        End Set
    End Property

    Public Property PPHRateOriginal() As Decimal
        Get
            PPHRateOriginal = _PPHRateOriginal
        End Get
        Set(ByVal value As Decimal)
            _PPHRateOriginal = value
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

    Public Property PPNRateOriginal() As Decimal
        Get
            PPNRateOriginal = _PPNRateOriginal
        End Get
        Set(ByVal value As Decimal)
            _PPNRateOriginal = value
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
    Public Property CreatorBranch() As Int64
        Get
            CreatorBranch = _CreatorBranch
        End Get
        Set(ByVal value As Int64)
            _CreatorBranch = value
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
    Public Property dtVendorGL() As DataTable
        Get

            dtVendorGL = _dtVendorGL
        End Get
        Set(ByVal value As DataTable)
            _dtVendorGL = value

        End Set
    End Property
    Public Property dtBank() As DataTable
        Get

            dtBank = _dtBank
        End Get
        Set(ByVal value As DataTable)
            _dtBank = value

        End Set
    End Property
    Public Property AggrementLetter() As DataTable
        Get

            AggrementLetter = _AggrementLetter
        End Get
        Set(ByVal value As DataTable)
            _AggrementLetter = value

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

    Public Property Name() As String
        Get
            Name = _Name
        End Get
        Set(ByVal value As String)
            _Name = value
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

    Public Property Village() As String
        Get
            Village = _Village
        End Get
        Set(ByVal value As String)
            _Village = value
        End Set
    End Property

    Public Property SubDistrict() As String
        Get
            SubDistrict = _SubDistrict
        End Get
        Set(ByVal value As String)
            _SubDistrict = value
        End Set
    End Property

    Public Property City() As String
        Get
            City = _City
        End Get
        Set(ByVal value As String)
            _City = value
        End Set
    End Property

    Public Property ZipCode() As String
        Get
            ZipCode = _ZipCode
        End Get
        Set(ByVal value As String)
            _ZipCode = value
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

    Public Property Fax() As String
        Get
            Fax = _Fax
        End Get
        Set(ByVal value As String)
            _Fax = value
        End Set
    End Property

    Public Property Reference() As String
        Get
            Reference = _Reference
        End Get
        Set(ByVal value As String)
            _Reference = value
        End Set
    End Property

    Public Property Email() As String
        Get
            Email = _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property

    Public Property Website() As String
        Get
            Website = _Website
        End Get
        Set(ByVal value As String)
            _Website = value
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

    Public Property FkBank() As Int64
        Get
            FkBank = _FkBank
        End Get
        Set(ByVal value As Int64)
            _FkBank = value
        End Set
    End Property

    Public Property BankAccountNo() As String
        Get
            BankAccountNo = _BankAccountNo
        End Get
        Set(ByVal value As String)
            _BankAccountNo = value
        End Set
    End Property

    Public Property BankAccountName() As String
        Get
            BankAccountName = _BankAccountName
        End Get
        Set(ByVal value As String)
            _BankAccountName = value
        End Set
    End Property

    Public Property BankBranch() As String
        Get
            BankBranch = _BankBranch
        End Get
        Set(ByVal value As String)
            _BankBranch = value
        End Set
    End Property
    Public Property FkBankCurrency() As Int64
        Get
            FkBankCurrency = _FkBankCurrency
        End Get
        Set(ByVal value As Int64)
            _FkBankCurrency = value
        End Set
    End Property

    Public Property FkBankOther() As Int64
        Get
            FkBankOther = _FkBankOther
        End Get
        Set(ByVal value As Int64)
            _FkBankOther = value
        End Set
    End Property

    Public Property BankAccountOtherNo() As String
        Get
            BankAccountOtherNo = _BankAccountOtherNo
        End Get
        Set(ByVal value As String)
            _BankAccountOtherNo = value
        End Set
    End Property

    Public Property BankAccountOtherName() As String
        Get
            BankAccountOtherName = _BankAccountOtherName
        End Get
        Set(ByVal value As String)
            _BankAccountOtherName = value
        End Set
    End Property

    Public Property BankBranchOther() As String
        Get
            BankBranchOther = _BankBranchOther
        End Get
        Set(ByVal value As String)
            _BankBranchOther = value
        End Set
    End Property
    Public Property FkBankCurrencyOther() As Int64
        Get
            FkBankCurrencyOther = _FkBankCurrencyOther
        End Get
        Set(ByVal value As Int64)
            _FkBankCurrencyOther = value
        End Set
    End Property

    Public Property NPWPNo() As String
        Get
            NPWPNo = _NPWPNo
        End Get
        Set(ByVal value As String)
            _NPWPNo = value
        End Set
    End Property
    Public Property NPWPName() As String
        Get
            NPWPName = _NPWPName
        End Get
        Set(ByVal value As String)
            _NPWPName = value
        End Set
    End Property

    Public Property NPWPDate() As String
        Get
            NPWPDate = _NPWPDate
        End Get
        Set(ByVal value As String)
            _NPWPDate = value
        End Set
    End Property

    Public Property NPWPAddress() As String
        Get
            NPWPAddress = _NPWPAddress
        End Get
        Set(ByVal value As String)
            _NPWPAddress = value
        End Set
    End Property

    Public Property AccountCOA() As String
        Get
            AccountCOA = _AccountCOA
        End Get
        Set(ByVal value As String)
            _AccountCOA = value
        End Set
    End Property

    Public Property PPHCOA() As String
        Get
            PPHCOA = _PPHCOA
        End Get
        Set(ByVal value As String)
            _PPHCOA = value
        End Set
    End Property

    Public Property isBlackList() As Boolean
        Get
            isBlackList = _isBlackList
        End Get
        Set(ByVal value As Boolean)
            _isBlackList = value
        End Set
    End Property

    Public Property dtContact() As DataTable
        Get
            dtContact = _dtContact
        End Get
        Set(ByVal value As DataTable)
            _dtContact = value
        End Set
    End Property

    Public Property dtScore() As DataTable
        Get
            dtScore = _dtScore
        End Get
        Set(ByVal value As DataTable)
            _dtScore = value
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
    Public ReadOnly Property Result1() As String
        Get
            Result1 = _Result1
        End Get
    End Property

    Public Property DateScore() As DateTime
        Get
            DateScore = _DateScore
        End Get
        Set(ByVal value As DateTime)
            _DateScore = value
        End Set
    End Property

    Public Property Score() As Integer
        Get
            Score = _Score
        End Get
        Set(ByVal value As Integer)
            _Score = value
        End Set
    End Property

    Public Property CodeBank() As String
        Get
            CodeBank = _CodeBank
        End Get
        Set(ByVal value As String)
            _CodeBank = value
        End Set
    End Property

    Public Property NameBank() As String
        Get
            NameBank = _NameBank
        End Get
        Set(ByVal value As String)
            _NameBank = value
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
    Public Property NameBankOther() As String
        Get
            NameBankOther = _NameBankOther
        End Get
        Set(ByVal value As String)
            _NameBankOther = value
        End Set
    End Property
    Public Property CurrencyOther() As String
        Get
            CurrencyOther = _CurrencyOther
        End Get
        Set(ByVal value As String)
            _CurrencyOther = value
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
    Public Property VendorType() As Integer
        Get
            VendorType = _VendorType
        End Get
        Set(ByVal value As Integer)
            _VendorType = value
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
    Public Function CheckVendor(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_Check @Code"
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

    Public Function RetrieveVendor(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveVendorXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_RetrieveAllXLSNew @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveVendor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Vendor")) Then _Code = SqlDr("Code_Vendor")
                If Not IsDBNull(SqlDr("Name_Vendor")) Then _Name = SqlDr("Name_Vendor")
                If Not IsDBNull(SqlDr("Address_Vendor")) Then _Address = SqlDr("Address_Vendor")
                If Not IsDBNull(SqlDr("Village_Vendor")) Then _Village = SqlDr("Village_Vendor")
                If Not IsDBNull(SqlDr("SubDistrict_Vendor")) Then _SubDistrict = SqlDr("SubDistrict_Vendor")
                If Not IsDBNull(SqlDr("City_Vendor")) Then _City = SqlDr("City_Vendor")
                If Not IsDBNull(SqlDr("ZipCode_Vendor")) Then _ZipCode = SqlDr("ZipCode_Vendor")
                If Not IsDBNull(SqlDr("Phone_Vendor")) Then _Phone = SqlDr("Phone_Vendor")
                If Not IsDBNull(SqlDr("Fax_Vendor")) Then _Fax = SqlDr("Fax_Vendor")
                If Not IsDBNull(SqlDr("Reference_Vendor")) Then _Reference = SqlDr("Reference_Vendor")
                If Not IsDBNull(SqlDr("Email_Vendor")) Then _Email = SqlDr("Email_Vendor")
                If Not IsDBNull(SqlDr("Website_Vendor")) Then _Website = SqlDr("Website_Vendor")
                If Not IsDBNull(SqlDr("Description_Vendor")) Then _Description = SqlDr("Description_Vendor")
                If Not IsDBNull(SqlDr("isBlackList")) Then _isBlackList = SqlDr("isBlackList")
                If Not IsDBNull(SqlDr("Fk_Bank")) Then _FkBank = SqlDr("Fk_Bank")
                If Not IsDBNull(SqlDr("BankAccountNo_Vendor")) Then _BankAccountNo = SqlDr("BankAccountNo_Vendor")
                If Not IsDBNull(SqlDr("BankAccountName_Vendor")) Then _BankAccountName = SqlDr("BankAccountName_Vendor")
                If Not IsDBNull(SqlDr("BankBranch_Vendor")) Then _BankBranch = SqlDr("BankBranch_Vendor")

                If Not IsDBNull(SqlDr("FkBankCurrency_Vendor")) Then _FkBankCurrency = SqlDr("FkBankCurrency_Vendor")

                If Not IsDBNull(SqlDr("Fk_BankOther")) Then _FkBankOther = SqlDr("Fk_BankOther")
                If Not IsDBNull(SqlDr("BankAccountOtherNo_Vendor")) Then _BankAccountOtherNo = SqlDr("BankAccountOtherNo_Vendor")
                If Not IsDBNull(SqlDr("BankAccountOtherName_Vendor")) Then _BankAccountOtherName = SqlDr("BankAccountOtherName_Vendor")
                If Not IsDBNull(SqlDr("BankBranchOther_Vendor")) Then _BankBranchOther = SqlDr("BankBranchOther_Vendor")
                If Not IsDBNull(SqlDr("FkBankCurrencyOther_Vendor")) Then _FkBankCurrencyOther = SqlDr("FkBankCurrencyOther_Vendor")

                If Not IsDBNull(SqlDr("NPWPNo_Vendor")) Then _NPWPNo = SqlDr("NPWPNo_Vendor")
                If Not IsDBNull(SqlDr("NPWPName_Vendor")) Then _NPWPName = SqlDr("NPWPName_Vendor")
                'If Not IsDBNull(SqlDr("NPWPDate_Vendor")) Then _NPWPDate = SqlDr("NPWPDate_Vendor")
                If Not IsDBNull(SqlDr("NPWPAddress_Vendor")) Then _NPWPAddress = SqlDr("NPWPAddress_Vendor")
                If Not IsDBNull(SqlDr("AccountCOA_Vendor")) Then _AccountCOA = SqlDr("AccountCOA_Vendor")
                If Not IsDBNull(SqlDr("PPHCOA_Vendor")) Then _PPHCOA = SqlDr("PPHCOA_Vendor")

                If Not IsDBNull(SqlDr("DPPRate")) Then _DPPRate = SqlDr("DPPRate")
                If Not IsDBNull(SqlDr("NIK")) Then _NIK = SqlDr("NIK")

                If Not IsDBNull(SqlDr("Code_Bank")) Then _CodeBank = SqlDr("Code_Bank")
                If Not IsDBNull(SqlDr("Name_Bank")) Then _NameBank = SqlDr("Name_Bank")
                If Not IsDBNull(SqlDr("currency")) Then _Currency = SqlDr("currency")
                If Not IsDBNull(SqlDr("Name_BankOther")) Then _NameBankOther = SqlDr("Name_BankOther")
                If Not IsDBNull(SqlDr("Currency_Other")) Then _CurrencyOther = SqlDr("Currency_Other")
                If Not IsDBNull(SqlDr("Vendor_Type")) Then _VendorType = SqlDr("Vendor_Type")

                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                'If Not IsDBNull(SqlDr("PICName")) Then _PICName = SqlDr("PICName")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_Vendor")) Then _ApprovalStatus = SqlDr("ApprovalStatus_Vendor")
                If Not IsDBNull(SqlDr("ApprovalRemarks_Vendor")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_Vendor")
                If Not IsDBNull(SqlDr("ApprovalLevel_Vendor")) Then _ApprovalLevel = SqlDr("ApprovalLevel_Vendor")
                If Not IsDBNull(SqlDr("ApproverBranch_Vendor")) Then _PICBranch = SqlDr("ApproverBranch_Vendor")
                If Not IsDBNull(SqlDr("ApproverPosition_Vendor")) Then _PICPosition = SqlDr("ApproverPosition_Vendor")
                If Not IsDBNull(SqlDr("AlternateBranch_Vendor")) Then _AlternateBranch = SqlDr("AlternateBranch_Vendor")
                If Not IsDBNull(SqlDr("AlternatePosition_Vendor")) Then _AlternatePosition = SqlDr("AlternatePosition_Vendor")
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

    Public Function RetrieveVendorGL(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorGL_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("TransactionType_Vendor")) Then _TransactionTypeVendor = SqlDr("TransactionType_Vendor")
                If Not IsDBNull(SqlDr("GLNo")) Then _GLNo = SqlDr("GLNo")
                If Not IsDBNull(SqlDr("GLName")) Then _GLName = SqlDr("GLName")
                If Not IsDBNull(SqlDr("PPHName")) Then _PPHName = SqlDr("PPHName")
                If Not IsDBNull(SqlDr("PPHRateOriginal")) Then _PPHRateOriginal = SqlDr("PPHRateOriginal")
                If Not IsDBNull(SqlDr("PPHRateUse")) Then _PPHRateUse = SqlDr("PPHRateUse")
                If Not IsDBNull(SqlDr("PPNRateOriginal")) Then _PPNRateOriginal = SqlDr("PPNRateOriginal")
                If Not IsDBNull(SqlDr("PPNRateUse")) Then _PPNRateUse = SqlDr("PPNRateUse")
                
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveVendorBankByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorBank_RetrieveByPk @Pk,@FkBank"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Name_Bank")) Then _NameBank = SqlDr("Name_Bank")
                If Not IsDBNull(SqlDr("BankAccountNo_Vendor")) Then _BankAccountNo = SqlDr("BankAccountNo_Vendor")
                If Not IsDBNull(SqlDr("BankAccountName_Vendor")) Then _BankAccountName = SqlDr("BankAccountName_Vendor")
                If Not IsDBNull(SqlDr("BankBranch_Vendor")) Then _BankBranch = SqlDr("BankBranch_Vendor")
                If Not IsDBNull(SqlDr("ResidentType")) Then _ResidentType = SqlDr("ResidentType")
                If Not IsDBNull(SqlDr("Name_Currency")) Then _Currency = SqlDr("Name_Currency")
                If Not IsDBNull(SqlDr("Name_Country")) Then _Country = SqlDr("Name_Country")
                If Not IsDBNull(SqlDr("BankDescription_Vendor")) Then _BankDescription = SqlDr("BankDescription_Vendor")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveVendorDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_RetrieveByPk @Pk"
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

    Public Function RetrieveVendorDetailGL(ByRef dsVendorGL As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorGL_RetrieveAll @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsVendorGL)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveVendorDetailBank(ByRef dsBank As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorBank_RetrieveAll @Pk"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsBank)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveVendorSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Vendor_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveVendorSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Vendor_RetrieveBySearchXLS @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function VendorDocumentDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FKVendorDocument", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "VendorDocument_Retrieve @FKVendorDocument"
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
    Public Function VendorAggrement(ByRef AggrementDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FKVendor", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "VendorAggrement_Retrieve @FKVendor"
                .Connection = o_sqlConn
            End With

            Dim o_sqlDA As New SqlDataAdapter(o_sqlCmd)
            o_sqlDA.Fill(AggrementDetail)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try
    End Function


    Public Function RetrieveVendorSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_Search @BySearch, @TxtSearch"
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

    Public Function RetrievePopVendorGL(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorGLPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrieveVendorGLPopSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, 500).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorGLPop_Search @BySearch, @TxtSearch"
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
    Public Function CreateVendor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 200).Value = _Address
            SqlCmd.Parameters.Add("@Village", SqlDbType.VarChar, 100).Value = _Village
            SqlCmd.Parameters.Add("@SubDistrict", SqlDbType.VarChar, 100).Value = _SubDistrict
            SqlCmd.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = _City
            SqlCmd.Parameters.Add("@ZipCode", SqlDbType.VarChar, 10).Value = _ZipCode
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _Fax
            SqlCmd.Parameters.Add("@Reference", SqlDbType.VarChar, 100).Value = _Reference
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@Website", SqlDbType.VarChar, 50).Value = _Website
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            
            'SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            'SqlCmd.Parameters.Add("@BankAccountNo", SqlDbType.VarChar, 50).Value = _BankAccountNo
            'SqlCmd.Parameters.Add("@BankAccountName", SqlDbType.VarChar, 100).Value = _BankAccountName
            'SqlCmd.Parameters.Add("@BankBranch", SqlDbType.VarChar, 100).Value = _BankBranch

            'SqlCmd.Parameters.Add("@FkBankCurrency", SqlDbType.BigInt).Value = _FkBankCurrency

            'SqlCmd.Parameters.Add("@FkBankOther", SqlDbType.BigInt).Value = _FkBankOther
            'SqlCmd.Parameters.Add("@BankAccountOtherNo", SqlDbType.VarChar, 50).Value = _BankAccountOtherNo
            'SqlCmd.Parameters.Add("@BankAccountOtherName", SqlDbType.VarChar, 100).Value = _BankAccountOtherName
            'SqlCmd.Parameters.Add("@BankBranchOther", SqlDbType.VarChar, 100).Value = _BankBranchOther

            'SqlCmd.Parameters.Add("@FkBankCurrencyOther", SqlDbType.BigInt).Value = _FkBankCurrencyOther

            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 50).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NPWPName", SqlDbType.VarChar, 50).Value = _NPWPName
            If String.IsNullOrEmpty(_NPWPDate) Then
                SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.Date).Value = _NPWPDate
            End If
            SqlCmd.Parameters.Add("@NPWPAddress", SqlDbType.VarChar, 100).Value = _NPWPAddress
            SqlCmd.Parameters.Add("@AccountCOA", SqlDbType.VarChar, 25).Value = _AccountCOA
            SqlCmd.Parameters.Add("@PPHCOA", SqlDbType.VarChar, 25).Value = _PPHCOA
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@VendorType", SqlDbType.Int).Value = _VendorType
            SqlCmd.Parameters.Add("@DPPRate", SqlDbType.Decimal).Value = _DPPRate
            SqlCmd.Parameters.Add("@NIK", SqlDbType.VarChar, 20).Value = _NIK

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_Insert @Code, @Name, @Address, @Village, @SubDistrict, @City, @ZipCode, @Phone, @Fax, @Reference, @Email, @Website, @Description " & _
                                ", @NPWPNo,@NPWPName, @NPWPDate, @NPWPAddress, @AccountCOA, @PPHCOA, @PIC, @PICBranch, @PICPosition, @VendorType,@DPPRate,@NIK"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If



            For i As Integer = 0 To _dtVendorGL.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtVendorGL.Rows(i).Item("TransactionType_Vendor").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@TransactionType", SqlDbType.VarChar, 500).Value = _dtVendorGL.Rows(i).Item("TransactionType_Vendor").ToString
                    SqlCmd.Parameters.Add("@GLNo", SqlDbType.VarChar, 20).Value = _dtVendorGL.Rows(i).Item("GLNo").ToString
                    SqlCmd.Parameters.Add("@GLName", SqlDbType.VarChar, 200).Value = _dtVendorGL.Rows(i).Item("GLName").ToString
                    SqlCmd.Parameters.Add("@PPHName", SqlDbType.VarChar, 100).Value = _dtVendorGL.Rows(i).Item("PPHName").ToString
                    SqlCmd.Parameters.Add("@PPHGL", SqlDbType.VarChar, 50).Value = _dtVendorGL.Rows(i).Item("PPHGL").ToString
                    SqlCmd.Parameters.Add("@PPHRateOriginal", SqlDbType.Decimal).Value = _dtVendorGL.Rows(i).Item("PPHRateOriginal")
                    SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _dtVendorGL.Rows(i).Item("PPHRateUse")
                    SqlCmd.Parameters.Add("@PPNRateOriginal", SqlDbType.Decimal).Value = _dtVendorGL.Rows(i).Item("PPNRateOriginal")
                    SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _dtVendorGL.Rows(i).Item("PPNRateUse")
                    SqlCmd.Parameters.Add("@FkGeneralLedger", SqlDbType.BigInt).Value = _dtVendorGL.Rows(i).Item("Fk_GeneralLedger")
                    SqlCmd.Parameters.Add("@FkGeneralLedgerPPH", SqlDbType.BigInt).Value = _dtVendorGL.Rows(i).Item("Fk_GeneralLedgerPPH")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorGL_Insert @FkVendor, @TransactionType,@GLNo, @GLName, @PPHName, @PPHGL, @PPHRateOriginal,@PPHRateUse,@PPNRateOriginal,@PPNRateUse,@FkGeneralLedger,@FkGeneralLedgerPPH"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next




            For i As Integer = 0 To _dtBank.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtBank.Rows(i).Item("Name_Bank").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
                    'SqlCmd.Parameters.Add("@BankName", SqlDbType.VarChar, 100).Value = _dtBank.Rows(i).Item("Name_Bank").ToString
                    SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _dtBank.Rows(i).Item("Fk_Bank")
                    SqlCmd.Parameters.Add("@BankAccountNo", SqlDbType.VarChar, 100).Value = _dtBank.Rows(i).Item("BankAccountNo_Vendor").ToString
                    SqlCmd.Parameters.Add("@BankAccountName", SqlDbType.VarChar, 100).Value = _dtBank.Rows(i).Item("BankAccountName_Vendor").ToString
                    SqlCmd.Parameters.Add("@BankBranch", SqlDbType.VarChar, 100).Value = _dtBank.Rows(i).Item("BankBranch_Vendor").ToString
                    'SqlCmd.Parameters.Add("@CurrencyName", SqlDbType.VarChar, 50).Value = _dtBank.Rows(i).Item("Name_Currency").ToString
                    SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtBank.Rows(i).Item("Fk_Currency")
                    SqlCmd.Parameters.Add("@ResidentType", VarChar, 10).Value = _dtBank.Rows(i).Item("ResidentType").ToString
                    'SqlCmd.Parameters.Add("@CountryCode", VarChar, 25).Value = _dtBank.Rows(i).Item("Code_Country").ToString
                    SqlCmd.Parameters.Add("@FkCountry", SqlDbType.BigInt).Value = _dtBank.Rows(i).Item("Fk_Country")
                    SqlCmd.Parameters.Add("@BankDescription", VarChar, 250).Value = _dtBank.Rows(i).Item("BankDescription_Vendor").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorBank_Insert @FkVendor, @FkBank, @BankAccountNo, @BankAccountName, @BankBranch, @FkCurrency,@ResidentType,@FkCountry,@BankDescription"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

             For i As Integer = 0 To _dtContact.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("Name").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtContact.Rows(i).Item("Name").ToString
                    SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Position").ToString
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Phone").ToString
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Fax").ToString
                    SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString
                    SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Email").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorContact_Insert @FkVendor, @Name, @Position, @Phone, @Fax, @Mobile, @Email"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next


            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_VendorDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("ContentType").ToString
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorDocument_insert" & _
                                            " @Fk_VendorDocument_Id," & _
                                            " @documentNo," & _
                                            " @fileName," & _
                                            " @contentType," & _
                                            " @isiFile," & _
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'For i As Integer = 0 To _AggrementLetter.Rows.Count - 1
            '    If Not String.IsNullOrEmpty(_AggrementLetter.Rows(i).Item("AggrementName").ToString) Then
            '        SqlCmd = New SqlCommand
            '        SqlCmd.Transaction = SqlTransc
            '        SqlCmd.Parameters.Add("@Fk_VendorAggrement_Id", SqlDbType.BigInt).Value = _Pk
            '        SqlCmd.Parameters.Add("@AggrementNo", SqlDbType.VarChar).Value = _AggrementLetter.Rows(i).Item("AggrementNo").ToString
            '        SqlCmd.Parameters.Add("@AggrementName", SqlDbType.VarChar).Value = _AggrementLetter.Rows(i).Item("AggrementName").ToString
            '        SqlCmd.Parameters.Add("@Aggrementcontent", SqlDbType.VarChar).Value = String.Empty
            '        SqlCmd.Parameters.Add("@AggrementFile", SqlDbType.Binary).Value = _AggrementLetter.Rows(i).Item("AggrementFile")
            '        SqlCmd.Parameters.Add("@AggrementSize", SqlDbType.Int).Value = _AggrementLetter.Rows(i).Item("AggrementSize")

            '        SqlCmd.CommandType = CommandType.Text
            '        SqlCmd.CommandText = "VendorAggrement_insert" & _
            '                                " @Fk_VendorAggrement_Id," & _
            '                                " @AggrementNo," & _
            '                                " @AggrementName," & _
            '                                " @Aggrementcontent," & _
            '                                " @AggrementFile," & _
            '                                " @AggrementSize"
            '        SqlCmd.Connection = SqlConn
            '        SqlCmd.ExecuteNonQuery()
            '    End If
            'Next


            'For i As Integer = 0 To _dtScore.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
            '    SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 100).Value = _dtScore.Rows(i).Item("Date").ToString
            '    SqlCmd.Parameters.Add("@Value", SqlDbType.VarChar, 50).Value = _dtScore.Rows(i).Item("Value").ToString
            '    SqlCmd.Parameters.Add("@Grade", SqlDbType.VarChar, 20).Value = _dtScore.Rows(i).Item("Grade").ToString
            '    SqlCmd.Parameters.Add("@Scorer", SqlDbType.VarChar, 20).Value = _dtScore.Rows(i).Item("Scorer").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "VendorScore_Insert @FkVendor, @Date, @Value, @Grade, @Scorer"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message

            Return False
        Finally
            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            sqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function

    Public Function CreateVendorScore(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateScore
            SqlCmd.Parameters.Add("@Value", SqlDbType.BigInt).Value = _Score
            SqlCmd.Parameters.Add("@Scorer", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorScore_Insert @FkShipping, @Date, @Value, @Scorer"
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
    Public Function EditVendor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 200).Value = _Address
            SqlCmd.Parameters.Add("@Village", SqlDbType.VarChar, 100).Value = _Village
            SqlCmd.Parameters.Add("@SubDistrict", SqlDbType.VarChar, 100).Value = _SubDistrict
            SqlCmd.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = _City
            SqlCmd.Parameters.Add("@ZipCode", SqlDbType.VarChar, 10).Value = _ZipCode
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _Fax
            SqlCmd.Parameters.Add("@Reference", SqlDbType.VarChar, 100).Value = _Reference
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@Website", SqlDbType.VarChar, 50).Value = _Website
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            'SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            'SqlCmd.Parameters.Add("@BankAccountNo", SqlDbType.VarChar, 50).Value = _BankAccountNo
            'SqlCmd.Parameters.Add("@BankAccountName", SqlDbType.VarChar, 100).Value = _BankAccountName
            'SqlCmd.Parameters.Add("@BankBranch", SqlDbType.VarChar, 100).Value = _BankBranch
            'SqlCmd.Parameters.Add("@FkBankCurrency", SqlDbType.BigInt).Value = _FkBankCurrency

            'SqlCmd.Parameters.Add("@FkBankOther", SqlDbType.BigInt).Value = _FkBankOther
            'SqlCmd.Parameters.Add("@BankAccountOtherNo", SqlDbType.VarChar, 50).Value = _BankAccountOtherNo
            'SqlCmd.Parameters.Add("@BankAccountOtherName", SqlDbType.VarChar, 100).Value = _BankAccountOtherName
            'SqlCmd.Parameters.Add("@BankBranchOther", SqlDbType.VarChar, 100).Value = _BankBranchOther
            'SqlCmd.Parameters.Add("@FkBankCurrencyOther", SqlDbType.BigInt).Value = _FkBankCurrencyOther



            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 50).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NPWPName", SqlDbType.VarChar, 50).Value = _NPWPName
            If String.IsNullOrEmpty(_NPWPDate) Then
                SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.DateTime).Value = _NPWPDate
            End If
            SqlCmd.Parameters.Add("@NPWPAddress", SqlDbType.VarChar, 100).Value = _NPWPAddress
            SqlCmd.Parameters.Add("@AccountCOA", SqlDbType.VarChar, 25).Value = _AccountCOA
            SqlCmd.Parameters.Add("@PPHCOA", SqlDbType.VarChar, 25).Value = _PPHCOA
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@VendorType", SqlDbType.Int).Value = _VendorType
            SqlCmd.Parameters.Add("@DPPRate", SqlDbType.Decimal).Value = _DPPRate
            SqlCmd.Parameters.Add("@NIK", SqlDbType.VarChar, 20).Value = _NIK

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_Edit @Pk, @Code, @Name, @Address, @Village, @SubDistrict, @City, @ZipCode, @Phone, @Fax, @Reference, @Email, @Website, @Description " & _
                                ", @NPWPNo,@NPWPName, @NPWPDate, @NPWPAddress, @AccountCOA, @PPHCOA, @PIC, @PICBranch, @PICPosition, @VendorType, @DPPRate,@NIK"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()





            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorGL_Delete @FkVendor"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            For i As Integer = 0 To _dtVendorGL.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtVendorGL.Rows(i).Item("TransactionType_Vendor").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@TransactionType", SqlDbType.VarChar, 500).Value = _dtVendorGL.Rows(i).Item("TransactionType_Vendor").ToString
                    SqlCmd.Parameters.Add("@GLNo", SqlDbType.VarChar, 20).Value = _dtVendorGL.Rows(i).Item("GLNo").ToString
                    SqlCmd.Parameters.Add("@GLName", SqlDbType.VarChar, 200).Value = _dtVendorGL.Rows(i).Item("GLName").ToString
                    SqlCmd.Parameters.Add("@PPHName", SqlDbType.VarChar, 100).Value = _dtVendorGL.Rows(i).Item("PPHName").ToString
                    SqlCmd.Parameters.Add("@PPHGL", SqlDbType.VarChar, 50).Value = _dtVendorGL.Rows(i).Item("PPHGL").ToString
                    SqlCmd.Parameters.Add("@PPHRateOriginal", SqlDbType.Decimal).Value = _dtVendorGL.Rows(i).Item("PPHRateOriginal")
                    SqlCmd.Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _dtVendorGL.Rows(i).Item("PPHRateUse")
                    SqlCmd.Parameters.Add("@PPNRateOriginal", SqlDbType.Decimal).Value = _dtVendorGL.Rows(i).Item("PPNRateOriginal")
                    SqlCmd.Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _dtVendorGL.Rows(i).Item("PPNRateUse")
                    SqlCmd.Parameters.Add("@FkGeneralLedger", SqlDbType.BigInt).Value = _dtVendorGL.Rows(i).Item("Fk_GeneralLedger")
                    SqlCmd.Parameters.Add("@FkGeneralLedgerPPH", SqlDbType.BigInt).Value = _dtVendorGL.Rows(i).Item("Fk_GeneralLedgerPPH")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorGL_Insert @FkVendor, @TransactionType,@GLNo, @GLName, @PPHName, @PPHGL, @PPHRateOriginal,@PPHRateUse,@PPNRateOriginal,@PPNRateUse,@FkGeneralLedger,@FkGeneralLedgerPPH"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next




            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorBank_Delete @FkVendor"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()



            For i As Integer = 0 To _dtBank.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtBank.Rows(i).Item("Name_Bank").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
                    'SqlCmd.Parameters.Add("@BankName", SqlDbType.VarChar, 100).Value = _dtBank.Rows(i).Item("Name_Bank").ToString
                    SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _dtBank.Rows(i).Item("Fk_Bank")
                    SqlCmd.Parameters.Add("@BankAccountNo", SqlDbType.VarChar, 100).Value = _dtBank.Rows(i).Item("BankAccountNo_Vendor").ToString
                    SqlCmd.Parameters.Add("@BankAccountName", SqlDbType.VarChar, 100).Value = _dtBank.Rows(i).Item("BankAccountName_Vendor").ToString
                    SqlCmd.Parameters.Add("@BankBranch", SqlDbType.VarChar, 100).Value = _dtBank.Rows(i).Item("BankBranch_Vendor").ToString
                    'SqlCmd.Parameters.Add("@CurrencyName", SqlDbType.VarChar, 50).Value = _dtBank.Rows(i).Item("Name_Currency").ToString
                    SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtBank.Rows(i).Item("Fk_Currency")
                    SqlCmd.Parameters.Add("@ResidentType", VarChar, 10).Value = _dtBank.Rows(i).Item("ResidentType").ToString
                    'SqlCmd.Parameters.Add("@CountryCode", VarChar, 25).Value = _dtBank.Rows(i).Item("Code_Country").ToString
                    SqlCmd.Parameters.Add("@FkCountry", SqlDbType.BigInt).Value = _dtBank.Rows(i).Item("Fk_Country")
                    SqlCmd.Parameters.Add("@BankDescription", VarChar, 250).Value = _dtBank.Rows(i).Item("BankDescription_Vendor").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorBank_Insert @FkVendor, @FkBank, @BankAccountNo, @BankAccountName, @BankBranch, @FkCurrency,@ResidentType,@FkCountry,@BankDescription"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next



            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorContact_Delete @FkVendor"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtContact.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("Name").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtContact.Rows(i).Item("Name").ToString
                    SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Position").ToString
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Phone").ToString
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Fax").ToString
                    SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString
                    SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Email").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorContact_Insert @FkVendor, @Name, @Position, @Phone, @Fax, @Mobile, @Email"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next



            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_VendorDocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorDocument_delete @Fk_VendorDocument_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_VendorDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("ContentType").ToString
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorDocument_insert" & _
                                            " @Fk_VendorDocument_Id," & _
                                            " @documentNo," & _
                                            " @fileName," & _
                                            " @contentType," & _
                                            " @isiFile," & _
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'SqlCmd = New SqlCommand
            'SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "VendorScore_Delete @FkVendor"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtScore.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _Pk
            '    SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 100).Value = _dtScore.Rows(i).Item("Date").ToString
            '    SqlCmd.Parameters.Add("@Value", SqlDbType.VarChar, 50).Value = _dtScore.Rows(i).Item("Value").ToString
            '    SqlCmd.Parameters.Add("@Grade", SqlDbType.VarChar, 20).Value = _dtScore.Rows(i).Item("Grade").ToString
            '    SqlCmd.Parameters.Add("@Scorer", SqlDbType.VarChar, 20).Value = _dtScore.Rows(i).Item("Scorer").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "VendorScore_Insert @FkVendor, @Date, @Value, @Grade, @Scorer"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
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

    Public Function EditVendorBlackList(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@isBlackList", SqlDbType.Bit).Value = _isBlackList
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_Edit @Pk, @isBlackList, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveVendor(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Vendor_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

    Public Function ApproveVendor(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Vendor_Approval @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function PendingVendor(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Vendor_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectVendor(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Vendor_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _CreatorBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_GetLasRunningNumber @Branch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result1")) Then _Result1 = SqlDr("Result1")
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
