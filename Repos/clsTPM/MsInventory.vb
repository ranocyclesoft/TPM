Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsInventory
#Region "Variable"
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())

    Dim _Pk As Int64
    Dim _ItemCode As String
    Dim _FkItem As Int64
    Dim _FkBranch As Int64
    Dim _Stock As Integer
    Dim _CodeItem As String
    Dim _NameItem As String
    Dim _QtyItem As Integer
    Dim _SearchTerm As String
    Dim _OrderTerm As String
    Dim _CurrentPage As Integer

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

    Public Property ItemCode() As String
        Get
            ItemCode = _ItemCode
        End Get
        Set(ByVal value As String)
            _ItemCode = value
        End Set
    End Property

    Public Property FkItem() As Int64
        Get
            FkItem = _FkItem
        End Get
        Set(ByVal value As Int64)
            _FkItem = value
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

    Public Property Stock() As Integer
        Get
            Stock = _Stock
        End Get
        Set(ByVal value As Integer)
            _Stock = value
        End Set
    End Property

    Public Property CodeItem() As String
        Get
            CodeItem = _CodeItem
        End Get
        Set(ByVal value As String)
            _CodeItem = value
        End Set
    End Property

    Public Property NameItem() As String
        Get
            NameItem = _NameItem
        End Get
        Set(ByVal value As String)
            _NameItem = value
        End Set
    End Property

    Public Property QtyItem() As Integer
        Get
            QtyItem = _QtyItem
        End Get
        Set(ByVal value As Integer)
            _QtyItem = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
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
#End Region

#Region "Retrieve"
    Public Function CheckStock(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _FkItem
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Inventory_CheckStock @FkItem, @FkBranch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Stock")) Then _Stock = SqlDr("Stock")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetreiveInventory(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Inventory_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetreiveInventory(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Inventory_RetreiveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Item")) Then _CodeItem = SqlDr("Code_Item")
                If Not IsDBNull(SqlDr("Name_Item")) Then _NameItem = SqlDr("Name_Item")
                If Not IsDBNull(SqlDr("Qty_InventoryIn")) Then _QtyItem = SqlDr("Qty_InventoryIn")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    'Public Function RetrieveItem(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
    '        SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
    '        SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "Item_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
    '        SqlCmd.Connection = SqlConn
    '        Dim SqlDa As New SqlDataAdapter(SqlCmd)
    '        SqlDa.Fill(dsData)

    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function

    'Public Function RetrieveItem(ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Dim SqlDr As SqlDataReader
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "Item_RetrieveByPk @Pk"
    '        SqlCmd.Connection = SqlConn
    '        SqlDr = SqlCmd.ExecuteReader

    '        While SqlDr.Read
    '            If Not IsDBNull(SqlDr("Code_Item")) Then _Code = SqlDr("Code_Item")
    '            If Not IsDBNull(SqlDr("Name_Item")) Then _Name = SqlDr("Name_Item")
    '            If Not IsDBNull(SqlDr("Fk_Brand")) Then _FkBrand = SqlDr("Fk_Brand")
    '            If Not IsDBNull(SqlDr("Type_Item")) Then _Type = SqlDr("Type_Item")
    '            If Not IsDBNull(SqlDr("Model_Item")) Then _Model = SqlDr("Model_Item")
    '            If Not IsDBNull(SqlDr("Fk_ItemGroup")) Then _FkItemGroup = SqlDr("Fk_ItemGroup")
    '            If Not IsDBNull(SqlDr("Fk_ItemUnit")) Then _FkItemUnit = SqlDr("Fk_ItemUnit")
    '            If Not IsDBNull(SqlDr("AssetType_Item")) Then _AssetType = SqlDr("AssetType_Item")
    '            If Not IsDBNull(SqlDr("SafetyStock_Item")) Then _SafetyStock = SqlDr("SafetyStock_Item")
    '            If Not IsDBNull(SqlDr("DepreciationPercentage_Item")) Then _DepreciationPercentage = SqlDr("DepreciationPercentage_Item")
    '            If Not IsDBNull(SqlDr("DepreciationTrigger_Item")) Then _DepreciationTrigger = SqlDr("DepreciationTrigger_Item")
    '            If Not IsDBNull(SqlDr("BenefitPeriod_Item")) Then _BenefitPeriod = SqlDr("BenefitPeriod_Item")
    '            If Not IsDBNull(SqlDr("ResidualValue_Item")) Then _ResidualValue = SqlDr("ResidualValue_Item")
    '            If Not IsDBNull(SqlDr("Description_Item")) Then _Description = SqlDr("Description_Item")
    '            If Not IsDBNull(SqlDr("AssetCOA_Item")) Then _AssetCOA = SqlDr("AssetCOA_Item")
    '            If Not IsDBNull(SqlDr("OtherAssetCOA_Item")) Then _OtherAssetCOA = SqlDr("OtherAssetCOA_Item")
    '            If Not IsDBNull(SqlDr("AccumulatedDepreciationCOA_Item")) Then _AccumulatedDepreciationCOA = SqlDr("AccumulatedDepreciationCOA_Item")
    '            If Not IsDBNull(SqlDr("DepreciationCostCOA_Item")) Then _DepreciationCostCOA = SqlDr("DepreciationCostCOA_Item")
    '            If Not IsDBNull(SqlDr("ServiceCostCOA_Item")) Then _ServiceCostCOA = SqlDr("ServiceCostCOA_Item")
    '            If Not IsDBNull(SqlDr("InventoryCostCOA_Item")) Then _InventoryCostCOA = SqlDr("InventoryCostCOA_Item")
    '            If Not IsDBNull(SqlDr("InventoryStockCOA_Item")) Then _InventoryStockCOA = SqlDr("InventoryStockCOA_Item")
    '            If Not IsDBNull(SqlDr("AssetStockCOA_Item")) Then _AssetStockCOA = SqlDr("AssetStockCOA_Item")
    '            If Not IsDBNull(SqlDr("StockCostCOA_Item")) Then _StockCostCOA = SqlDr("StockCostCOA_Item")
    '            If Not IsDBNull(SqlDr("Code_Brand")) Then _CodeBrand = SqlDr("Code_Brand")
    '            If Not IsDBNull(SqlDr("Name_Brand")) Then _NameBrand = SqlDr("Name_Brand")
    '            If Not IsDBNull(SqlDr("Code_ItemGroup")) Then _CodeItemGroup = SqlDr("Code_ItemGroup")
    '            If Not IsDBNull(SqlDr("Name_ItemGroup")) Then _NameItemGroup = SqlDr("Name_ItemGroup")
    '            If Not IsDBNull(SqlDr("Code_ItemUnit")) Then _CodeItemUnit = SqlDr("Code_ItemUnit")
    '            If Not IsDBNull(SqlDr("Name_ItemUnit")) Then _NameItemUnit = SqlDr("Name_ItemUnit")
    '        End While

    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function

    'Public Function RetrieveItemSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
    '        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
    '        SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
    '        SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
    '        SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "Item_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
    '        SqlCmd.Connection = SqlConn
    '        Dim SqlDa As New SqlDataAdapter(SqlCmd)
    '        SqlDa.Fill(dsData)

    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function

    'Public Function RetrieveItemSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, 50).Value = _strSearch1
    '        SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "Item_Search @BySearch, @TxtSearch"
    '        SqlCmd.Connection = SqlConn
    '        Dim SqlDa As New SqlDataAdapter(SqlCmd)
    '        SqlDa.Fill(dsData)

    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function

#End Region

    '#Region "Insert"
    '    Public Function CreateItem(ByRef strErrorMessage As String) As Boolean
    '        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '        Dim SqlTransc As SqlTransaction
    '        Dim SqlCmd As New SqlCommand
    '        Try
    '            SqlConn.Open()
    '            SqlTransc = SqlConn.BeginTransaction
    '            SqlCmd.Transaction = SqlTransc
    '            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
    '            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
    '            SqlCmd.Parameters.Add("@FkBrand", SqlDbType.BigInt).Value = _FkBrand
    '            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 100).Value = _Type
    '            SqlCmd.Parameters.Add("@Model", SqlDbType.VarChar, 100).Value = _Model
    '            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
    '            SqlCmd.Parameters.Add("@FkItemUnit", SqlDbType.BigInt).Value = _FkItemUnit
    '            SqlCmd.Parameters.Add("@AssetType", SqlDbType.VarChar, 100).Value = _AssetType
    '            SqlCmd.Parameters.Add("@SafetyStock", SqlDbType.VarChar, 100).Value = _SafetyStock
    '            SqlCmd.Parameters.Add("@DepreciationPercentage", SqlDbType.Int).Value = _DepreciationPercentage
    '            SqlCmd.Parameters.Add("@DepreciationTrigger", SqlDbType.VarChar, 100).Value = _DepreciationTrigger
    '            SqlCmd.Parameters.Add("@BenefitPeriod", SqlDbType.Int).Value = _BenefitPeriod
    '            SqlCmd.Parameters.Add("@ResidualValue", SqlDbType.Decimal).Value = _ResidualValue
    '            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
    '            SqlCmd.Parameters.Add("@AssetCOA", SqlDbType.VarChar, 25).Value = _AssetCOA
    '            SqlCmd.Parameters.Add("@OtherAssetCOA", SqlDbType.VarChar, 25).Value = _OtherAssetCOA
    '            SqlCmd.Parameters.Add("@AccumulatedDepreciationCOA", SqlDbType.VarChar, 25).Value = _AccumulatedDepreciationCOA
    '            SqlCmd.Parameters.Add("@DepreciationCostCOA", SqlDbType.VarChar, 25).Value = _DepreciationCostCOA
    '            SqlCmd.Parameters.Add("@ServiceCostCOA", SqlDbType.VarChar, 25).Value = _ServiceCostCOA
    '            SqlCmd.Parameters.Add("@InventoryCostCOA", SqlDbType.VarChar, 25).Value = _InventoryCostCOA
    '            SqlCmd.Parameters.Add("@InventoryStockCOA", SqlDbType.VarChar, 25).Value = _InventoryStockCOA
    '            SqlCmd.Parameters.Add("@AssetStockCOA", SqlDbType.VarChar, 25).Value = _AssetStockCOA
    '            SqlCmd.Parameters.Add("@StockCostCOA", SqlDbType.VarChar, 25).Value = _StockCostCOA
    '            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
    '            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
    '            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "Item_Insert @Code, @Name, @FkBrand, @Type, @Model, @FkItemGroup, @FkItemUnit, @AssetType, @SafetyStock " & _
    '                                ", @DepreciationPercentage, @DepreciationTrigger, @BenefitPeriod, @ResidualValue, @Description, @AssetCOA " & _
    '                                ", @OtherAssetCOA, @AccumulatedDepreciationCOA, @DepreciationCostCOA, @ServiceCostCOA, @InventoryCostCOA " & _
    '                                ", @InventoryStockCOA, @AssetStockCOA, @StockCostCOA, @PIC, @PICBranch, @PICPosition"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()

    '            SqlTransc.Commit()
    '            Return True
    '        Catch ex As Exception
    '            strErrorMessage = ex.Message
    '            Return False
    '        Finally
    '            SqlConn.Close()
    '        End Try
    '    End Function
    '#End Region

    '#Region "Edit"
    '    Public Function EditItem(ByRef strErrorMessage As String) As Boolean
    '        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '        Dim SqlTransc As SqlTransaction
    '        Dim SqlCmd As New SqlCommand
    '        Try
    '            SqlConn.Open()
    '            SqlTransc = SqlConn.BeginTransaction
    '            SqlCmd.Transaction = SqlTransc
    '            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
    '            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
    '            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
    '            SqlCmd.Parameters.Add("@FkBrand", SqlDbType.BigInt).Value = _FkBrand
    '            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 100).Value = _Type
    '            SqlCmd.Parameters.Add("@Model", SqlDbType.VarChar, 100).Value = _Model
    '            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
    '            SqlCmd.Parameters.Add("@FkItemUnit", SqlDbType.BigInt).Value = _FkItemUnit
    '            SqlCmd.Parameters.Add("@AssetType", SqlDbType.VarChar, 100).Value = _AssetType
    '            SqlCmd.Parameters.Add("@SafetyStock", SqlDbType.VarChar, 100).Value = _SafetyStock
    '            SqlCmd.Parameters.Add("@DepreciationPercentage", SqlDbType.Int).Value = _DepreciationPercentage
    '            SqlCmd.Parameters.Add("@DepreciationTrigger", SqlDbType.VarChar, 100).Value = _DepreciationTrigger
    '            SqlCmd.Parameters.Add("@BenefitPeriod", SqlDbType.Int).Value = _BenefitPeriod
    '            SqlCmd.Parameters.Add("@ResidualValue", SqlDbType.Decimal).Value = _ResidualValue
    '            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
    '            SqlCmd.Parameters.Add("@AssetCOA", SqlDbType.VarChar, 25).Value = _AssetCOA
    '            SqlCmd.Parameters.Add("@OtherAssetCOA", SqlDbType.VarChar, 25).Value = _OtherAssetCOA
    '            SqlCmd.Parameters.Add("@AccumulatedDepreciationCOA", SqlDbType.VarChar, 25).Value = _AccumulatedDepreciationCOA
    '            SqlCmd.Parameters.Add("@DepreciationCostCOA", SqlDbType.VarChar, 25).Value = _DepreciationCostCOA
    '            SqlCmd.Parameters.Add("@ServiceCostCOA", SqlDbType.VarChar, 25).Value = _ServiceCostCOA
    '            SqlCmd.Parameters.Add("@InventoryCostCOA", SqlDbType.VarChar, 25).Value = _InventoryCostCOA
    '            SqlCmd.Parameters.Add("@InventoryStockCOA", SqlDbType.VarChar, 25).Value = _InventoryStockCOA
    '            SqlCmd.Parameters.Add("@AssetStockCOA", SqlDbType.VarChar, 25).Value = _AssetStockCOA
    '            SqlCmd.Parameters.Add("@StockCostCOA", SqlDbType.VarChar, 25).Value = _StockCostCOA
    '            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
    '            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
    '            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "Item_Edit @Pk, @Code, @Name, @FkBrand, @Type, @Model, @FkItemGroup, @FkItemUnit, @AssetType, @SafetyStock " & _
    '                                ", @DepreciationPercentage, @DepreciationTrigger, @BenefitPeriod, @ResidualValue, @Description, @AssetCOA " & _
    '                                ", @OtherAssetCOA, @AccumulatedDepreciationCOA, @DepreciationCostCOA, @ServiceCostCOA, @InventoryCostCOA " & _
    '                                ", @InventoryStockCOA, @AssetStockCOA, @StockCostCOA, @PIC, @PICBranch, @PICPosition"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()

    '            SqlTransc.Commit()
    '            Return True
    '        Catch ex As Exception
    '            strErrorMessage = ex.Message
    '            Return False
    '        Finally
    '            SqlConn.Close()
    '        End Try
    '    End Function
    '#End Region

    '#Region "Delete"
    '    Public Function RemoveItem(ByRef strErrorMessage As String) As Boolean
    '        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '        Dim SqlTransc As SqlTransaction
    '        Dim SqlCmd As New SqlCommand
    '        Try
    '            SqlConn.Open()
    '            SqlTransc = SqlConn.BeginTransaction
    '            SqlCmd.Transaction = SqlTransc
    '            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
    '            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
    '            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
    '            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "Item_Delete @Pk, @PIC, @PICBranch, @PICPosition"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()

    '            SqlTransc.Commit()
    '            Return True
    '        Catch ex As Exception
    '            strErrorMessage = ex.Message
    '            Return False
    '        Finally
    '            SqlConn.Close()
    '        End Try
    '    End Function
    '#End Region

    '#Region "Open Access"
    '    Public Function GetAllItem() As List(Of Ms_Item)
    '        Using ent As New QNBKEntities
    '            Dim oAllItem As New List(Of Ms_Item)
    '            oAllItem = (From mi In ent.Ms_Items Select mi).ToList()
    '            Return oAllItem
    '        End Using
    '    End Function
    '#End Region

    '    Public Function GetItemNameByPK(ByVal pkItemId As String) As String
    '        Using ent As New QNBKEntities
    '            Dim oItem As Ms_Item = (From ii In ent.Ms_Items Where ii.Pk_Item = pkItemId Select ii).FirstOrDefault()
    '            Return oItem.Code_Item & " - " & oItem.Name_Item
    '        End Using
    '    End Function

    '    Public Function GetItemPkByItemCode(ByVal itemCode As String) As Integer
    '        Using ent As New QNBKEntities
    '            Dim oItem As Ms_Item = (From ii In ent.Ms_Items Where ii.Code_Item = itemCode Select ii).FirstOrDefault()
    '            Return oItem.Pk_Item
    '        End Using
    '    End Function
End Class
