Imports System.Data.SqlClient
Public Class TrStockInventory

#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk_StockInventory As Int64
    Dim _StockInventoryCode As String
    Dim _StockInventoryDate As DateTime
    Dim _Fk_item As Int64
    Dim _ItemCode As String
    Dim _ItemName As String
    Dim _Balance As Integer
    Dim _BegBalance As Integer
    Dim _PricePerUnit As Decimal
    Dim _PONumber As String
    Dim _PurchaseDate As DateTime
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
    Dim _CreatorUser As String
    Dim _SumBegBalance As Integer

#End Region

#Region "Property"
    Public Property SumBegBalance() As Integer
        Get
            SumBegBalance = _SumBegBalance
        End Get
        Set(ByVal value As Integer)
            _SumBegBalance = value
        End Set
    End Property
    Public Property Pk_StockInventory() As Int64
        Get
            Pk_StockInventory = _Pk_StockInventory
        End Get
        Set(ByVal value As Int64)
            _Pk_StockInventory = value
        End Set
    End Property
    Public Property StockInventoryCode() As String
        Get
            StockInventoryCode = _StockInventoryCode
        End Get
        Set(ByVal value As String)
            _StockInventoryCode = value
        End Set
    End Property
    Public Property StockInventoryDate() As DateTime
        Get
            StockInventoryDate = _StockInventoryDate
        End Get
        Set(ByVal value As DateTime)
            _StockInventoryDate = value
        End Set
    End Property
    Public Property Fk_Item() As Int64
        Get
            Fk_Item = _Fk_item
        End Get
        Set(ByVal value As Int64)
            _Fk_item = value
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
    Public Property ItemName() As String
        Get
            ItemName = _ItemName
        End Get
        Set(ByVal value As String)
            _ItemName = value
        End Set
    End Property
    Public Property Balance() As Integer
        Get
            Balance = _Balance
        End Get
        Set(ByVal value As Integer)
            _Balance = value
        End Set
    End Property
    Public Property BegBalance() As Integer
        Get
            BegBalance = _BegBalance
        End Get
        Set(ByVal value As Integer)
            _BegBalance = value
        End Set
    End Property
    Public Property PricePerUnit() As Decimal
        Get
            PricePerUnit = _PricePerUnit
        End Get
        Set(ByVal value As Decimal)
            _PricePerUnit = value
        End Set
    End Property
    Public Property PONumber() As String
        Get
            PONumber = _PONumber
        End Get
        Set(ByVal value As String)
            _PONumber = value
        End Set
    End Property
    Public Property PurchaseDate() As DateTime
        Get
            PurchaseDate = _PurchaseDate
        End Get
        Set(ByVal value As DateTime)
            _PurchaseDate = value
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
#End Region

#Region "Retrieve"
    Public Function RetrieveYear(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Year_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CheckStockInventory(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _StockInventoryCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockInventory_Check @Code"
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

    Public Function RetrieveStockInventory(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockInventory_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveStockInventorybypk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_StockInventory
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockInventory_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("StockInventoryCode")) Then _StockInventoryCode = SqlDr("StockInventoryCode")
                If Not IsDBNull(SqlDr("StockInventoryDate")) Then _StockInventoryDate = SqlDr("StockInventoryDate")
                If Not IsDBNull(SqlDr("Fk_Item")) Then _Fk_item = SqlDr("Fk_Item")
                If Not IsDBNull(SqlDr("Code_Item")) Then _ItemCode = SqlDr("Code_Item")
                If Not IsDBNull(SqlDr("Name_Item")) Then _ItemName = SqlDr("Name_Item")
                If Not IsDBNull(SqlDr("Balance")) Then _Balance = SqlDr("Balance")
                If Not IsDBNull(SqlDr("BegBalance")) Then _BegBalance = SqlDr("BegBalance")
                If Not IsDBNull(SqlDr("PricePerUnit")) Then _PricePerUnit = SqlDr("PricePerUnit")
                If Not IsDBNull(SqlDr("PONumber")) Then _PONumber = SqlDr("PONumber")
                If Not IsDBNull(SqlDr("PurchaseDate")) Then _PurchaseDate = SqlDr("PurchaseDate")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function RetrieveStockBegBalance(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _Fk_item
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockInventory_RetrieveBegBalance @FkItem"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("SumBegBalance")) Then _SumBegBalance = SqlDr("SumBegBalance")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveStockInventorySearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "StockInventory_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CreateStockInventory(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@StockInventoryCode", SqlDbType.VarChar, 50).Value = _StockInventoryCode
            SqlCmd.Parameters.Add("@StockInventoryDate", SqlDbType.DateTime).Value = _StockInventoryDate
            SqlCmd.Parameters.Add("@Item", SqlDbType.BigInt).Value = _Fk_item
            SqlCmd.Parameters.Add("@Balance", SqlDbType.Decimal).Value = _Balance
            SqlCmd.Parameters.Add("@PricePerUnit", SqlDbType.Decimal).Value = _PricePerUnit
            SqlCmd.Parameters.Add("@PONumber", SqlDbType.VarChar, 50).Value = _PONumber
            SqlCmd.Parameters.Add("@PurchaseDate", SqlDbType.DateTime).Value = _PurchaseDate
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockInventory_Insert @StockInventoryCode ,@StockInventoryDate, @Item, @Balance, @PricePerUnit, @PONumber, @PurchaseDate, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditStockInventory(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_StockInventory
            SqlCmd.Parameters.Add("@StockInventoryDate", SqlDbType.DateTime).Value = _StockInventoryDate
            SqlCmd.Parameters.Add("@Item", SqlDbType.BigInt).Value = _Fk_item
            SqlCmd.Parameters.Add("@Balance", SqlDbType.Decimal).Value = _Balance
            SqlCmd.Parameters.Add("@PricePerUnit", SqlDbType.Decimal).Value = _PricePerUnit
            SqlCmd.Parameters.Add("@PONumber", SqlDbType.VarChar, 50).Value = _PONumber
            SqlCmd.Parameters.Add("@PurchaseDate", SqlDbType.DateTime).Value = _PurchaseDate
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockInventory_Edit @Pk, @StockInventoryDate, @Item, @Balance, @PricePerUnit, @PONumber,@PurchaseDate, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveStockInventory(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_StockInventory
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockInventory_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "GetLastRunningNumber"
    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@StockInventory", SqlDbType.VarChar, 50).Value = _CreatorUser

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockInventory_GetLastRunningNumber"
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
