Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsItem
#Region "Variable"
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())

    Dim _Pk As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _FkBrand As Int64
    Dim _Type As String
    Dim _Model As String
    Dim _FkItemGroup As Int64
    Dim _FkItemUnit As Int64
    Dim _AssetType As String
    Dim _SafetyStock As Int64
    Dim _DepreciationPercentage As Integer
    Dim _DepreciationTrigger As String
    Dim _BenefitPeriod As Integer
    Dim _ResidualValue As Decimal
    Dim _Description As String
    Dim _AssetCOA As String
    Dim _OtherAssetCOA As String
    Dim _AccumulatedDepreciationCOA As String
    Dim _DepreciationCostCOA As String
    Dim _ServiceCostCOA As String
    Dim _InventoryCostCOA As String
    Dim _InventoryStockCOA As String
    Dim _AssetStockCOA As String
    Dim _StockCostCOA As String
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
    Dim _Result1 As String
    Dim _CodeBrand As String
    Dim _NameBrand As String
    Dim _CodeItemGroup As String
    Dim _NameItemGroup As String
    Dim _CodeItemUnit As String
    Dim _NameItemUnit As String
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

    Public Property Name() As String
        Get
            Name = _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property FkBrand() As Int64
        Get
            FkBrand = _FkBrand
        End Get
        Set(ByVal value As Int64)
            _FkBrand = value
        End Set
    End Property

    Public Property Type() As String
        Get
            Type = _Type
        End Get
        Set(ByVal value As String)
            _Type = value
        End Set
    End Property

    Public Property Model() As String
        Get
            Model = _Model
        End Get
        Set(ByVal value As String)
            _Model = value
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

    Public Property FkItemUnit() As Int64
        Get
            FkItemUnit = _FkItemUnit
        End Get
        Set(ByVal value As Int64)
            _FkItemUnit = value
        End Set
    End Property

    Public Property AssetType() As String
        Get
            AssetType = _AssetType
        End Get
        Set(ByVal value As String)
            _AssetType = value
        End Set
    End Property

    Public Property SafetyStock() As Int64
        Get
            SafetyStock = _SafetyStock
        End Get
        Set(ByVal value As Int64)
            _SafetyStock = value
        End Set
    End Property

    Public Property DepreciationPercentage() As Integer
        Get
            DepreciationPercentage = _DepreciationPercentage
        End Get
        Set(ByVal value As Integer)
            _DepreciationPercentage = value
        End Set
    End Property

    Public Property DepreciationTrigger() As String
        Get
            DepreciationTrigger = _DepreciationTrigger
        End Get
        Set(ByVal value As String)
            _DepreciationTrigger = value
        End Set
    End Property

    Public Property BenefitPeriod() As Integer
        Get
            BenefitPeriod = _BenefitPeriod
        End Get
        Set(ByVal value As Integer)
            _BenefitPeriod = value
        End Set
    End Property

    Public Property ResidualValue() As Decimal
        Get
            ResidualValue = _ResidualValue
        End Get
        Set(ByVal value As Decimal)
            _ResidualValue = value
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

    Public Property AssetCOA() As String
        Get
            AssetCOA = _AssetCOA
        End Get
        Set(ByVal value As String)
            _AssetCOA = value
        End Set
    End Property

    Public Property OtherAssetCOA() As String
        Get
            OtherAssetCOA = _OtherAssetCOA
        End Get
        Set(ByVal value As String)
            _OtherAssetCOA = value
        End Set
    End Property

    Public Property AccumulatedDepreciationCOA() As String
        Get
            AccumulatedDepreciationCOA = _AccumulatedDepreciationCOA
        End Get
        Set(ByVal value As String)
            _AccumulatedDepreciationCOA = value
        End Set
    End Property

    Public Property DepreciationCostCOA() As String
        Get
            DepreciationCostCOA = _DepreciationCostCOA
        End Get
        Set(ByVal value As String)
            _DepreciationCostCOA = value
        End Set
    End Property

    Public Property ServiceCostCOA() As String
        Get
            ServiceCostCOA = _ServiceCostCOA
        End Get
        Set(ByVal value As String)
            _ServiceCostCOA = value
        End Set
    End Property

    Public Property InventoryCostCOA() As String
        Get
            InventoryCostCOA = _InventoryCostCOA
        End Get
        Set(ByVal value As String)
            _InventoryCostCOA = value
        End Set
    End Property

    Public Property InventoryStockCOA() As String
        Get
            InventoryStockCOA = _InventoryStockCOA
        End Get
        Set(ByVal value As String)
            _InventoryStockCOA = value
        End Set
    End Property

    Public Property AssetStockCOA() As String
        Get
            AssetStockCOA = _AssetStockCOA
        End Get
        Set(ByVal value As String)
            _AssetStockCOA = value
        End Set
    End Property

    Public Property StockCostCOA() As String
        Get
            StockCostCOA = _StockCostCOA
        End Get
        Set(ByVal value As String)
            _StockCostCOA = value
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

    Public Property CodeBrand() As String
        Get
            CodeBrand = _CodeBrand
        End Get
        Set(ByVal value As String)
            _CodeBrand = value
        End Set
    End Property

    Public Property NameBrand() As String
        Get
            NameBrand = _NameBrand
        End Get
        Set(ByVal value As String)
            _NameBrand = value
        End Set
    End Property

    Public Property CodeItemGroup() As String
        Get
            CodeItemGroup = _CodeItemGroup
        End Get
        Set(ByVal value As String)
            _CodeItemGroup = value
        End Set
    End Property

    Public Property NameItemGroup() As String
        Get
            NameItemGroup = _NameItemGroup
        End Get
        Set(ByVal value As String)
            _NameItemGroup = value
        End Set
    End Property

    Public Property CodeItemUnit() As String
        Get
            CodeItemUnit = _CodeItemUnit
        End Get
        Set(ByVal value As String)
            _CodeItemUnit = value
        End Set
    End Property

    Public Property NameItemUnit() As String
        Get
            NameItemUnit = _NameItemUnit
        End Get
        Set(ByVal value As String)
            _NameItemUnit = value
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
    Public Function CheckItem(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_Check @Code"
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

    Public Function RetrieveItem(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePopItem(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Item")) Then _Code = SqlDr("Code_Item")
                If Not IsDBNull(SqlDr("Name_Item")) Then _Name = SqlDr("Name_Item")
                If Not IsDBNull(SqlDr("Fk_Brand")) Then _FkBrand = SqlDr("Fk_Brand")
                If Not IsDBNull(SqlDr("Type_Item")) Then _Type = SqlDr("Type_Item")
                If Not IsDBNull(SqlDr("Model_Item")) Then _Model = SqlDr("Model_Item")
                If Not IsDBNull(SqlDr("Fk_ItemGroup")) Then _FkItemGroup = SqlDr("Fk_ItemGroup")
                If Not IsDBNull(SqlDr("Fk_ItemUnit")) Then _FkItemUnit = SqlDr("Fk_ItemUnit")
                If Not IsDBNull(SqlDr("AssetType_Item")) Then _AssetType = SqlDr("AssetType_Item")
                If Not IsDBNull(SqlDr("SafetyStock_Item")) Then _SafetyStock = SqlDr("SafetyStock_Item")
                If Not IsDBNull(SqlDr("DepreciationPercentage_Item")) Then _DepreciationPercentage = SqlDr("DepreciationPercentage_Item")
                If Not IsDBNull(SqlDr("DepreciationTrigger_Item")) Then _DepreciationTrigger = SqlDr("DepreciationTrigger_Item")
                If Not IsDBNull(SqlDr("BenefitPeriod_Item")) Then _BenefitPeriod = SqlDr("BenefitPeriod_Item")
                If Not IsDBNull(SqlDr("ResidualValue_Item")) Then _ResidualValue = SqlDr("ResidualValue_Item")
                If Not IsDBNull(SqlDr("Description_Item")) Then _Description = SqlDr("Description_Item")
                If Not IsDBNull(SqlDr("AssetCOA_Item")) Then _AssetCOA = SqlDr("AssetCOA_Item")
                If Not IsDBNull(SqlDr("OtherAssetCOA_Item")) Then _OtherAssetCOA = SqlDr("OtherAssetCOA_Item")
                If Not IsDBNull(SqlDr("AccumulatedDepreciationCOA_Item")) Then _AccumulatedDepreciationCOA = SqlDr("AccumulatedDepreciationCOA_Item")
                If Not IsDBNull(SqlDr("DepreciationCostCOA_Item")) Then _DepreciationCostCOA = SqlDr("DepreciationCostCOA_Item")
                If Not IsDBNull(SqlDr("ServiceCostCOA_Item")) Then _ServiceCostCOA = SqlDr("ServiceCostCOA_Item")
                If Not IsDBNull(SqlDr("InventoryCostCOA_Item")) Then _InventoryCostCOA = SqlDr("InventoryCostCOA_Item")
                If Not IsDBNull(SqlDr("InventoryStockCOA_Item")) Then _InventoryStockCOA = SqlDr("InventoryStockCOA_Item")
                If Not IsDBNull(SqlDr("AssetStockCOA_Item")) Then _AssetStockCOA = SqlDr("AssetStockCOA_Item")
                If Not IsDBNull(SqlDr("StockCostCOA_Item")) Then _StockCostCOA = SqlDr("StockCostCOA_Item")
                If Not IsDBNull(SqlDr("Code_Brand")) Then _CodeBrand = SqlDr("Code_Brand")
                If Not IsDBNull(SqlDr("Name_Brand")) Then _NameBrand = SqlDr("Name_Brand")
                If Not IsDBNull(SqlDr("Code_ItemGroup")) Then _CodeItemGroup = SqlDr("Code_ItemGroup")
                If Not IsDBNull(SqlDr("Name_ItemGroup")) Then _NameItemGroup = SqlDr("Name_ItemGroup")
                If Not IsDBNull(SqlDr("Code_ItemUnit")) Then _CodeItemUnit = SqlDr("Code_ItemUnit")
                If Not IsDBNull(SqlDr("Name_ItemUnit")) Then _NameItemUnit = SqlDr("Name_ItemUnit")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveItemSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Item_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveItemSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, 500).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_Search @BySearch, @TxtSearch"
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



    Public Function RetrieveItemPopSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, 500).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemPop_Search @BySearch, @TxtSearch"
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
    Public Function CreateItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@FkBrand", SqlDbType.BigInt).Value = _FkBrand
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 100).Value = _Type
            SqlCmd.Parameters.Add("@Model", SqlDbType.VarChar, 100).Value = _Model
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@FkItemUnit", SqlDbType.BigInt).Value = _FkItemUnit
            SqlCmd.Parameters.Add("@AssetType", SqlDbType.VarChar, 100).Value = _AssetType
            SqlCmd.Parameters.Add("@SafetyStock", SqlDbType.VarChar, 100).Value = _SafetyStock
            SqlCmd.Parameters.Add("@DepreciationPercentage", SqlDbType.Int).Value = _DepreciationPercentage
            SqlCmd.Parameters.Add("@DepreciationTrigger", SqlDbType.VarChar, 100).Value = _DepreciationTrigger
            SqlCmd.Parameters.Add("@BenefitPeriod", SqlDbType.Int).Value = _BenefitPeriod
            SqlCmd.Parameters.Add("@ResidualValue", SqlDbType.Decimal).Value = _ResidualValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@AssetCOA", SqlDbType.VarChar, 25).Value = _AssetCOA
            SqlCmd.Parameters.Add("@OtherAssetCOA", SqlDbType.VarChar, 25).Value = _OtherAssetCOA
            SqlCmd.Parameters.Add("@AccumulatedDepreciationCOA", SqlDbType.VarChar, 25).Value = _AccumulatedDepreciationCOA
            SqlCmd.Parameters.Add("@DepreciationCostCOA", SqlDbType.VarChar, 25).Value = _DepreciationCostCOA
            SqlCmd.Parameters.Add("@ServiceCostCOA", SqlDbType.VarChar, 25).Value = _ServiceCostCOA
            SqlCmd.Parameters.Add("@InventoryCostCOA", SqlDbType.VarChar, 25).Value = _InventoryCostCOA
            SqlCmd.Parameters.Add("@InventoryStockCOA", SqlDbType.VarChar, 25).Value = _InventoryStockCOA
            SqlCmd.Parameters.Add("@AssetStockCOA", SqlDbType.VarChar, 25).Value = _AssetStockCOA
            SqlCmd.Parameters.Add("@StockCostCOA", SqlDbType.VarChar, 25).Value = _StockCostCOA
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_Insert @Code, @Name, @FkBrand, @Type, @Model, @FkItemGroup, @FkItemUnit, @AssetType, @SafetyStock " &
                                ", @DepreciationPercentage, @DepreciationTrigger, @BenefitPeriod, @ResidualValue, @Description, @AssetCOA " &
                                ", @OtherAssetCOA, @AccumulatedDepreciationCOA, @DepreciationCostCOA, @ServiceCostCOA, @InventoryCostCOA " &
                                ", @InventoryStockCOA, @AssetStockCOA, @StockCostCOA, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@FkBrand", SqlDbType.BigInt).Value = _FkBrand
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 100).Value = _Type
            SqlCmd.Parameters.Add("@Model", SqlDbType.VarChar, 100).Value = _Model
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@FkItemUnit", SqlDbType.BigInt).Value = _FkItemUnit
            SqlCmd.Parameters.Add("@AssetType", SqlDbType.VarChar, 100).Value = _AssetType
            SqlCmd.Parameters.Add("@SafetyStock", SqlDbType.VarChar, 100).Value = _SafetyStock
            SqlCmd.Parameters.Add("@DepreciationPercentage", SqlDbType.Int).Value = _DepreciationPercentage
            SqlCmd.Parameters.Add("@DepreciationTrigger", SqlDbType.VarChar, 100).Value = _DepreciationTrigger
            SqlCmd.Parameters.Add("@BenefitPeriod", SqlDbType.Int).Value = _BenefitPeriod
            SqlCmd.Parameters.Add("@ResidualValue", SqlDbType.Decimal).Value = _ResidualValue
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@AssetCOA", SqlDbType.VarChar, 25).Value = _AssetCOA
            SqlCmd.Parameters.Add("@OtherAssetCOA", SqlDbType.VarChar, 25).Value = _OtherAssetCOA
            SqlCmd.Parameters.Add("@AccumulatedDepreciationCOA", SqlDbType.VarChar, 25).Value = _AccumulatedDepreciationCOA
            SqlCmd.Parameters.Add("@DepreciationCostCOA", SqlDbType.VarChar, 25).Value = _DepreciationCostCOA
            SqlCmd.Parameters.Add("@ServiceCostCOA", SqlDbType.VarChar, 25).Value = _ServiceCostCOA
            SqlCmd.Parameters.Add("@InventoryCostCOA", SqlDbType.VarChar, 25).Value = _InventoryCostCOA
            SqlCmd.Parameters.Add("@InventoryStockCOA", SqlDbType.VarChar, 25).Value = _InventoryStockCOA
            SqlCmd.Parameters.Add("@AssetStockCOA", SqlDbType.VarChar, 25).Value = _AssetStockCOA
            SqlCmd.Parameters.Add("@StockCostCOA", SqlDbType.VarChar, 25).Value = _StockCostCOA
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_Edit @Pk, @Name, @FkBrand, @Type, @Model, @FkItemGroup, @FkItemUnit, @AssetType, @SafetyStock " &
                                ", @DepreciationPercentage, @DepreciationTrigger, @BenefitPeriod, @ResidualValue, @Description, @AssetCOA " &
                                ", @OtherAssetCOA, @AccumulatedDepreciationCOA, @DepreciationCostCOA, @ServiceCostCOA, @InventoryCostCOA " &
                                ", @InventoryStockCOA, @AssetStockCOA, @StockCostCOA, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveItem(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Item_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "RunningNumber"
    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_GetLasRunningNumber"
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
#End Region

#Region "Open Access"
    Public Function GetAllItem() As List(Of Ms_Item)
        Using ent As New QNBKEntities
            Dim oAllItem As New List(Of Ms_Item)
            oAllItem = (From mi In ent.Ms_Items Select mi).ToList()
            Return oAllItem
        End Using
    End Function
#End Region

    Public Function GetItemNameByPK(ByVal pkItemId As String) As String
        Using ent As New QNBKEntities
            Dim oItem As Ms_Item = (From ii In ent.Ms_Items Where ii.Pk_Item = pkItemId Select ii).FirstOrDefault()
            Return oItem.Code_Item & " - " & oItem.Name_Item
        End Using
    End Function

    Public Function GetItemPkByItemCode(ByVal itemCode As String) As Integer
        Using ent As New QNBKEntities
            Dim oItem As Ms_Item = (From ii In ent.Ms_Items Where ii.Code_Item = itemCode Select ii).FirstOrDefault()
            Return oItem.Pk_Item
        End Using
    End Function



End Class
