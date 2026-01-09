Imports System.Data.SqlClient

Public Class TrBudget
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _FkItemGroup As Int64
    Dim _TDate As DateTime
    Dim _FkBranch As Int64
    Dim _FkVendor As Int64
    Dim _FkCurrency As Int64
    Dim _CurrencyRate As Decimal
    Dim _CostType As String
    Dim _PPHType As String
    Dim _PPN As Integer
    Dim _PPNValue As Decimal
    Dim _PPH As Integer
    Dim _PPHValue As Decimal
    Dim _Discount As Integer
    Dim _DiscountValue As Decimal
    Dim _GrandTotal As Decimal
    Dim _isStartPayed As Boolean
    Dim _isFullPayed As Boolean
    Dim _Description As String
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
    Dim _dtFixedAsset As DataTable
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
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

    Public Property CostType() As String
        Get
            CostType = _CostType
        End Get
        Set(ByVal value As String)
            _CostType = value
        End Set
    End Property

    Public Property PPHType() As String
        Get
            PPHType = _PPHType
        End Get
        Set(ByVal value As String)
            _PPHType = value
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

    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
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

    Public Property dtFixedAsset() As DataTable
        Get
            dtFixedAsset = _dtFixedAsset
        End Get
        Set(ByVal value As DataTable)
            _dtFixedAsset = value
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

    Public ReadOnly Property Result() As Integer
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
#End Region

#Region "Retrieve"
    Public Function CheckBudgetHeader(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_Check @Code"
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

    Public Function RetrieveBudgetHeader(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveBudgetHeader(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_BudgetHeader")) Then _Code = SqlDr("Code_BudgetHeader")
                If Not IsDBNull(SqlDr("Date_BudgetHeader")) Then _TDate = SqlDr("Date_BudgetHeader")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Vendor")) Then _FkVendor = SqlDr("Fk_Vendor")
                If Not IsDBNull(SqlDr("Fk_Currency")) Then _FkCurrency = SqlDr("Fk_Currency")
                If Not IsDBNull(SqlDr("CurrencyRate_BudgetHeader")) Then _CurrencyRate = SqlDr("CurrencyRate_BudgetHeader")
                If Not IsDBNull(SqlDr("Description_BudgetHeader")) Then _Description = SqlDr("Description_BudgetHeader")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("CostType_BudgetHeader")) Then _CostType = SqlDr("CostType_BudgetHeader")
                If Not IsDBNull(SqlDr("PPHType_BudgetHeader")) Then _PPHType = SqlDr("PPHType_BudgetHeader")
                If Not IsDBNull(SqlDr("PPN_BudgetHeader")) Then _PPN = SqlDr("PPN_BudgetHeader")
                If Not IsDBNull(SqlDr("PPNValue_BudgetHeader")) Then _PPNValue = SqlDr("PPNValue_BudgetHeader")
                If Not IsDBNull(SqlDr("PPH_BudgetHeader")) Then _PPH = SqlDr("PPH_BudgetHeader")
                If Not IsDBNull(SqlDr("PPHValue_BudgetHeader")) Then _PPHValue = SqlDr("PPHValue_BudgetHeader")
                If Not IsDBNull(SqlDr("Discount_BudgetHeader")) Then _Discount = SqlDr("Discount_BudgetHeader")
                If Not IsDBNull(SqlDr("DiscountValue_BudgetHeader")) Then _DiscountValue = SqlDr("DiscountValue_BudgetHeader")
                If Not IsDBNull(SqlDr("GrandTotal_BudgetHeader")) Then _GrandTotal = SqlDr("GrandTotal_BudgetHeader")
                If Not IsDBNull(SqlDr("isStartPayed")) Then _isStartPayed = SqlDr("isStartPayed")
                If Not IsDBNull(SqlDr("isFullPayed")) Then _isFullPayed = SqlDr("isFullPayed")
                If Not IsDBNull(SqlDr("ApprovalStatus_BudgetHeader")) Then _ApprovalStatus = SqlDr("ApprovalStatus_BudgetHeader")
                If Not IsDBNull(SqlDr("ApprovalRemarks_BudgetHeader")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_BudgetHeader")
                If Not IsDBNull(SqlDr("ApprovalLevel_BudgetHeader")) Then _ApprovalLevel = SqlDr("ApprovalLevel_BudgetHeader")
                If Not IsDBNull(SqlDr("ApproverBranch_BudgetHeader")) Then _ApproverBranch = SqlDr("ApproverBranch_BudgetHeader")
                If Not IsDBNull(SqlDr("ApproverPosition_BudgetHeader")) Then _ApproverPosition = SqlDr("ApproverPosition_BudgetHeader")
                If Not IsDBNull(SqlDr("AlternateBranch_BudgetHeader")) Then _AlternateBranch = SqlDr("AlternateBranch_BudgetHeader")
                If Not IsDBNull(SqlDr("AlternatePosition_BudgetHeader")) Then _AlternatePosition = SqlDr("AlternatePosition_BudgetHeader")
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
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBudgetHeaderSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetHeader_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveBudgetHeaderDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeaderDetail_RetrieveAll @Pk"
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

    Public Function RetrieveBudgetHeaderHeader(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeaderHeader_RetrieveAll @Pk"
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
    Public Function CreateBudgetHeader(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = _CurrencyRate
            SqlCmd.Parameters.Add("@CostType", SqlDbType.VarChar, 50).Value = _CostType
            SqlCmd.Parameters.Add("@PPHType", SqlDbType.VarChar, 50).Value = _PPHType
            SqlCmd.Parameters.Add("@PPN", SqlDbType.Int).Value = _PPN
            SqlCmd.Parameters.Add("@PPNValue", SqlDbType.Decimal).Value = _PPNValue
            SqlCmd.Parameters.Add("@PPH", SqlDbType.Int).Value = _PPH
            SqlCmd.Parameters.Add("@PPHValue", SqlDbType.Decimal).Value = _PPHValue
            SqlCmd.Parameters.Add("@Discount", SqlDbType.Int).Value = _Discount
            SqlCmd.Parameters.Add("@DiscountValue", SqlDbType.Decimal).Value = _DiscountValue
            SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _GrandTotal
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_Insert @FkItemGroup, @FkBranch, @FkVendor, @FkCurrency, @CurrencyRate, @CostType, @PPHType, @PPN, @PPNValue, @PPH, @PPHValue, @Discount, @DiscountValue, @GrandTotal, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkBudgetHeader", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkServiceRequest", SqlDbType.BigInt).Value = dtHeader.Rows(i).Item("Fk_ServiceRequest").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BudgetHeaderHeader_Insert @FkBudgetHeader, @FkServiceRequest"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtFixedAsset.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkBudgetHeader", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkServiceRequest", SqlDbType.BigInt).Value = _dtFixedAsset.Rows(i).Item("Fk_ServiceRequest").ToString
                SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _dtFixedAsset.Rows(i).Item("Fk_FixedAsset").ToString
                SqlCmd.Parameters.Add("@ServiceCost", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCost_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostDiscount", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostDiscount_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostDPP", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostDPP_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostPPH", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostPPH_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostPPN", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostPPN_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostSubTotal", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostSubTotal_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCost", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCost_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCostDiscount", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCostDiscount_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCostDPP", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCostDPP_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCostPPN", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCostPPN_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCostSubTotal", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCostSubTotal_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SubTotal_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtFixedAsset.Rows(i).Item("Description_BudgetHeaderDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BudgetHeaderDetail_Insert @FkBudgetHeader, @FkServiceRequest, @FkFixedAsset, @ServiceCost, @ServiceCostDiscount, @ServiceCostDPP, @ServiceCostPPH, @ServiceCostPPN, @ServiceCostSubTotal, @SparePartCost, @SparePartCostDiscount, @SparePartCostDPP, @SparePartCostPPN, @SparePartCostSubTotal, @SubTotal, @Description"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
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
#End Region

#Region "Edit"
    Public Function EditBudgetHeader(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = _CurrencyRate
            SqlCmd.Parameters.Add("@CostType", SqlDbType.VarChar, 50).Value = _CostType
            SqlCmd.Parameters.Add("@PPHType", SqlDbType.VarChar, 50).Value = _PPHType
            SqlCmd.Parameters.Add("@PPN", SqlDbType.Int).Value = _PPN
            SqlCmd.Parameters.Add("@PPNValue", SqlDbType.Decimal).Value = _PPNValue
            SqlCmd.Parameters.Add("@PPH", SqlDbType.Int).Value = _PPH
            SqlCmd.Parameters.Add("@PPHValue", SqlDbType.Decimal).Value = _PPHValue
            SqlCmd.Parameters.Add("@Discount", SqlDbType.Int).Value = _Discount
            SqlCmd.Parameters.Add("@DiscountValue", SqlDbType.Decimal).Value = _DiscountValue
            SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _GrandTotal
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_Edit @Pk, @FkItemGroup, @FkBranch, @FkVendor, @FkCurrency, @CurrencyRate, @CostType, @PPHType, @PPN, @PPNValue, @PPH, @PPHValue, @Discount, @DiscountValue, @GrandTotal, @Description, @PIC, @PICBranch, @PICPosition"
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
            SqlCmd.Parameters.Add("@FkBudgetHeader", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeaderHeader_Delete @FkBudgetHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkBudgetHeader", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkServiceRequest", SqlDbType.BigInt).Value = dtHeader.Rows(i).Item("Fk_ServiceRequest").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BudgetHeaderHeader_Insert @FkBudgetHeader, @FkServiceRequest"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkBudgetHeader", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeaderDetail_Delete @FkBudgetHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtFixedAsset.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkBudgetHeader", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkServiceRequest", SqlDbType.BigInt).Value = _dtFixedAsset.Rows(i).Item("Fk_ServiceRequest").ToString
                SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _dtFixedAsset.Rows(i).Item("Fk_FixedAsset").ToString
                SqlCmd.Parameters.Add("@ServiceCost", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCost_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostDiscount", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostDiscount_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostDPP", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostDPP_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostPPH", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostPPH_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostPPN", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostPPN_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@ServiceCostSubTotal", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("ServiceCostSubTotal_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCost", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCost_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCostDiscount", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCostDiscount_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCostDPP", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCostDPP_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCostPPN", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCostPPN_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SparePartCostSubTotal", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SparePartCostSubTotal_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@SubTotal", SqlDbType.Decimal).Value = _dtFixedAsset.Rows(i).Item("SubTotal_BudgetHeaderDetail").ToString
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtFixedAsset.Rows(i).Item("Description_BudgetHeaderDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BudgetHeaderDetail_Insert @FkBudgetHeader, @FkServiceRequest, @FkFixedAsset, @ServiceCost, @ServiceCostDiscount, @ServiceCostDPP, @ServiceCostPPH, @ServiceCostPPN, @ServiceCostSubTotal, @SparePartCost, @SparePartCostDiscount, @SparePartCostDPP, @SparePartCostPPN, @SparePartCostSubTotal, @SubTotal, @Description"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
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
#End Region

#Region "Delete"
    Public Function RemoveBudgetHeader(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetHeader_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
    Public Function ApproveBudgetHeader(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetHeader_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function PendingBudgetHeader(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetHeader_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectBudgetHeader(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetHeader_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
