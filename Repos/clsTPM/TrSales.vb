Imports System.Data.SqlClient

Public Class TrSales

#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _PkSales As Int64
    Dim _CodeSales As String
    Dim _DateSales As DateTime
    Dim _FkBranch As Int64
    Dim _FkItemGroup As Int64
    Dim _BuyerSales As String
    Dim _FkCurrency As Int64
    Dim _CurrencyRate As Decimal
    Dim _DescriptionSales As String
    Dim _PPNSales As Integer
    Dim _PPNValueSales As Decimal
    Dim _DiscountSales As Integer
    Dim _DiscountValueSales As Decimal
    Dim _GrandTotalSales As Decimal
    Dim _CreatorBranch As Int64
    Dim _CreatorPosition As Int64
    Dim _CreatorBy As String
    Dim _CreatorDate As DateTime
    Dim _LastEditorBranch As Int64
    Dim _LastEditorPosition As Int64
    Dim _LastEditorBy As String
    Dim _LastEditorDate As DateTime
    Dim _isActive As Boolean
    Dim _ApprovalStatusSales As String
    Dim _ApprovalRemarksSales As String
    Dim _ApprovalLevelSales As Integer
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _FkSales As Int64
    Dim _FkFixedAsset As Int64
    Dim _PriceSales As Decimal
    Dim _StatusFixedAsset As String
    Dim _dtData As DataTable
    Dim _Result As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _OrderTerm As String
    Dim _AlternateBranch As Int64
    Dim _AlternatePosition As Int64
    Dim _Year As String
    Dim _Month As String
    Dim _isHeadOffice As String
    Dim _FullName As String
    Dim _SalesType As String

    Dim _strSearch1 As String
    Dim _strSearch2 As String


#End Region

#Region "Property"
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


    Public Property PkSales() As Int64
        Get
            PkSales = _PkSales
        End Get
        Set(ByVal value As Int64)
            _PkSales = value
        End Set
    End Property

    Public Property CodeSales() As String
        Get
            CodeSales = _CodeSales
        End Get
        Set(ByVal value As String)
            _CodeSales = value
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

    Public Property DateSales() As DateTime
        Get
            DateSales = _DateSales
        End Get
        Set(ByVal value As DateTime)
            _DateSales = value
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

    Public Property FkItemGroup() As Int64
        Get
            FkItemGroup = _FkItemGroup
        End Get
        Set(ByVal value As Int64)
            _FkItemGroup = value
        End Set
    End Property

    Public Property BuyerSales() As String
        Get
            BuyerSales = _BuyerSales
        End Get
        Set(ByVal value As String)
            _BuyerSales = value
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

    Public Property DescriptionSales() As String
        Get
            DescriptionSales = _DescriptionSales
        End Get
        Set(ByVal value As String)
            _DescriptionSales = value
        End Set
    End Property

    Public Property PPNSales() As Integer
        Get
            PPNSales = _PPNSales
        End Get
        Set(ByVal value As Integer)
            _PPNSales = value
        End Set
    End Property

    Public Property PPNSalesValue() As Decimal
        Get
            PPNSalesValue = _PPNValueSales
        End Get
        Set(ByVal value As Decimal)
            _PPNValueSales = value
        End Set
    End Property

    Public Property DiscountSales() As Integer
        Get
            DiscountSales = _DiscountSales
        End Get
        Set(ByVal value As Integer)
            _DiscountSales = value
        End Set
    End Property

    Public Property DiscountValueSales() As Decimal
        Get
            DiscountValueSales = _DiscountValueSales
        End Get
        Set(ByVal value As Decimal)
            _DiscountValueSales = value
        End Set
    End Property

    Public Property GrandTotalSales() As Decimal
        Get
            GrandTotalSales = _GrandTotalSales
        End Get
        Set(ByVal value As Decimal)
            _GrandTotalSales = value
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

    Public Property isActive() As Boolean
        Get
            isActive = _isActive
        End Get
        Set(ByVal value As Boolean)
            _isActive = value
        End Set
    End Property

    Public Property ApprovalStatusSales() As String
        Get
            ApprovalStatusSales = _ApprovalStatusSales
        End Get
        Set(ByVal value As String)
            _ApprovalStatusSales = value
        End Set
    End Property

    Public Property ApprovalRemarksSales() As String
        Get
            ApprovalRemarksSales = _ApprovalRemarksSales
        End Get
        Set(ByVal value As String)
            _ApprovalRemarksSales = value
        End Set
    End Property

    Public Property ApprovalLevelSales() As Integer
        Get
            ApprovalLevelSales = _ApprovalLevelSales
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevelSales = value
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

    Public Property FkSales() As Int64
        Get
            FkSales = _FkSales
        End Get
        Set(ByVal value As Int64)
            _FkSales = value
        End Set
    End Property

    Public Property FkFixedAsset() As Int64
        Get
            FkFixedAsset = _FkFixedAsset
        End Get
        Set(ByVal value As Int64)
            _FkFixedAsset = value
        End Set
    End Property

    Public Property PriceSales() As Decimal
        Get
            PriceSales = _PriceSales
        End Get
        Set(ByVal value As Decimal)
            _PriceSales = value
        End Set
    End Property

    Public Property StatusFixedAsset() As String
        Get
            StatusFixedAsset = _StatusFixedAsset
        End Get
        Set(ByVal value As String)
            _StatusFixedAsset = value
        End Set
    End Property

    Public Property dtData() As DataTable
        Get
            dtData = _dtData
        End Get
        Set(ByVal value As DataTable)
            _dtData = value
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

    Public Property IsHeadOffice() As String
        Get
            IsHeadOffice = _isHeadOffice
        End Get
        Set(ByVal value As String)
            _isHeadOffice = value
        End Set
    End Property

    Public Property SalesType() As String
        Get
            SalesType = _SalesType
        End Get
        Set(ByVal value As String)
            _SalesType = value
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

    Public Function CheckSales(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _CodeSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_Check @Code"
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

    Public Function RetreiveSales(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveSalesOrderSearchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "SalesOrder_RetrieveBySearchPop @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveSalesOrderSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesOrder_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetreiveSales(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Sales")) Then _CodeSales = SqlDr("Code_Sales")
                If Not IsDBNull(SqlDr("Date_Sales")) Then _DateSales = SqlDr("Date_Sales")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_ItemGroup")) Then _FkItemGroup = SqlDr("Fk_ItemGroup")
                If Not IsDBNull(SqlDr("Buyer_Sales")) Then _BuyerSales = SqlDr("Buyer_Sales")
                If Not IsDBNull(SqlDr("Fk_Currency")) Then _FkCurrency = SqlDr("Fk_Currency")
                If Not IsDBNull(SqlDr("CurrencyRate_Sales")) Then _CurrencyRate = SqlDr("CurrencyRate_Sales")
                If Not IsDBNull(SqlDr("Description_Sales")) Then _DescriptionSales = SqlDr("Description_Sales")
                If Not IsDBNull(SqlDr("PPN_Sales")) Then _PPNSales = SqlDr("PPN_Sales")
                If Not IsDBNull(SqlDr("PPNValue_Sales")) Then _PPNValueSales = SqlDr("PPNValue_Sales")
                If Not IsDBNull(SqlDr("Discount_Sales")) Then _DiscountSales = SqlDr("Discount_Sales")
                If Not IsDBNull(SqlDr("DiscountValue_Sales")) Then _DiscountValueSales = SqlDr("DiscountValue_Sales")
                If Not IsDBNull(SqlDr("GrandTotal_Sales")) Then _GrandTotalSales = SqlDr("GrandTotal_Sales")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("IsActive")) Then _isActive = SqlDr("IsActive")
                If Not IsDBNull(SqlDr("ApprovalStatus_Sales")) Then _ApprovalStatusSales = SqlDr("ApprovalStatus_Sales")
                If Not IsDBNull(SqlDr("ApprovalRemarks_Sales")) Then _ApprovalRemarksSales = SqlDr("ApprovalRemarks_Sales")
                If Not IsDBNull(SqlDr("ApprovalLevel_Sales")) Then _ApprovalLevelSales = SqlDr("ApprovalLevel_Sales")
                If Not IsDBNull(SqlDr("ApproverBranch_Sales")) Then _PICBranch = SqlDr("ApproverBranch_Sales")
                If Not IsDBNull(SqlDr("ApproverPosition_Sales")) Then _PICPosition = SqlDr("ApproverPosition_Sales")
                If Not IsDBNull(SqlDr("AlternateBranch_Sales")) Then _AlternateBranch = SqlDr("AlternateBranch_Sales")
                If Not IsDBNull(SqlDr("AlternatePosition_Sales")) Then _AlternatePosition = SqlDr("AlternatePosition_Sales")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("Sales_Type")) Then _SalesType = SqlDr("Sales_Type")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetreiveSalesDetail(ByRef dsDataDetail As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkSales", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesDetail_RetreiveAll @FkSales"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataDetail)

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
    Public Function CreateSales(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _CodeSales
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateSales
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@Buyer", SqlDbType.VarChar, 50).Value = _BuyerSales
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = _CurrencyRate
            SqlCmd.Parameters.Add("@PPN", SqlDbType.Int).Value = _PPNSales
            SqlCmd.Parameters.Add("@PPNValue", SqlDbType.Decimal).Value = _PPNValueSales
            SqlCmd.Parameters.Add("@Discount", SqlDbType.Int).Value = _DiscountSales
            SqlCmd.Parameters.Add("@DiscountValue", SqlDbType.Decimal).Value = _DiscountValueSales
            SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _GrandTotalSales
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSales
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@SalesType", SqlDbType.BigInt).Value = _SalesType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_Insert @Code, @Date, @FkBranch, @FkItemGroup, @Buyer, @FkCurrency, @CurrencyRate, @PPN, @PPNValue, @Discount, @DiscountValue, @GrandTotal, @Description, @PIC, @PICBranch, @PICPosition, @SalesType"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSales = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkSales = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To dtData.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkSales", SqlDbType.BigInt).Value = _PkSales
                SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = dtData.Rows(i).Item("Fk_FixedAsset").ToString
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = dtData.Rows(i).Item("Price_SalesDetail").ToString
                SqlCmd.Parameters.Add("@StatusFixedAsset", SqlDbType.VarChar, 50).Value = dtData.Rows(i).Item("Status_FixedAsset").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SalesDetail_Insert @FkSales, @FkFixedAsset, @Price, @StatusFixedAsset"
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
    Public Function EditSales(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _CodeSales
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateSales
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@Buyer", SqlDbType.VarChar, 50).Value = _BuyerSales
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@CurrencyRate", SqlDbType.Decimal).Value = _CurrencyRate
            SqlCmd.Parameters.Add("@PPN", SqlDbType.Int).Value = _PPNSales
            SqlCmd.Parameters.Add("@PPNValue", SqlDbType.Decimal).Value = _PPNValueSales
            SqlCmd.Parameters.Add("@Discount", SqlDbType.Int).Value = _DiscountSales
            SqlCmd.Parameters.Add("@DiscountValue", SqlDbType.Decimal).Value = _DiscountValueSales
            SqlCmd.Parameters.Add("@GrandTotal", SqlDbType.Decimal).Value = _GrandTotalSales
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _DescriptionSales
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_Edit @Pk, @Code, @Date, @FkBranch, @FkItemGroup, @Buyer, @FkCurrency, @CurrencyRate, @PPN, @PPNValue, @Discount, @DiscountValue, @GrandTotal, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSales = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkSales = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkSales", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SalesDetail_Delete @FkSales"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To dtData.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkSales", SqlDbType.BigInt).Value = _PkSales
                SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = dtData.Rows(i).Item("Fk_FixedAsset").ToString
                SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = dtData.Rows(i).Item("Price_SalesDetail").ToString
                SqlCmd.Parameters.Add("@StatusFixedAsset", SqlDbType.VarChar, 50).Value = dtData.Rows(i).Item("Status_FixedAsset").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "SalesDetail_Insert @FkSales, @FkFixedAsset, @Price, @StatusFixedAsset"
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
    Public Function DeleteSales(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
    Public Function ApproveSales(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSales = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkSales = 0 Then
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

    Public Function PendingSales(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSales = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkSales = 0 Then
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

    Public Function RejectSales(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkSales
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarksSales
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _PkSales = SqlDr("Result")
            End While
            SqlDr.Close()

            If _PkSales = 0 Then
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
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _FkBranch
            SqlCmd.Parameters.Add("@Month", SqlDbType.VarChar, 2).Value = _Month

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Sales_GetLastRunningNumber @Year, @Month, @Branch"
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
