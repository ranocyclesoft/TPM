Imports System.Configuration
Imports System.Data.SqlClient
Public Class TrStockSparepart
#Region "Variable"
    Dim _Pk As Int64
    Dim _FkItem As Int64
    Dim _NameItem As String
    Dim _Price As Decimal
    Dim _Qty As Int64

    Dim _FkStockSparepart As Int64
    Dim _DateIn As DateTime
    Dim _QtyIn As Int64
    Dim _FkIncomingGoods As Int64
    Dim _DateOut As DateTime
    Dim _QtyOut As Int64
    Dim _FkSparepartRequest As Int64

    Dim _Search As String

    Dim _StartDate As DateTime
    Dim _FinishDate As DateTime
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _Result As Integer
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
    Public Property FkItem() As Int64
        Get
            FkItem = _FkItem
        End Get
        Set(ByVal value As Int64)
            _FkItem = value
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
    Public Property Qty() As Int64
        Get
            Qty = _Qty
        End Get
        Set(ByVal value As Int64)
            _Qty = value
        End Set
    End Property
    Public Property Price() As Decimal
        Get
            Price = _Price
        End Get
        Set(ByVal value As Decimal)
            _Price = value
        End Set
    End Property

    Public Property FkStockSparepart() As Int64
        Get
            FkStockSparepart = _FkStockSparepart
        End Get
        Set(ByVal value As Int64)
            _FkStockSparepart = value
        End Set
    End Property
    Public Property DateIn() As DateTime
        Get
            DateIn = _DateIn
        End Get
        Set(ByVal value As DateTime)
            _DateIn = value
        End Set
    End Property
    Public Property QtyIn() As Int64
        Get
            QtyIn = _QtyIn
        End Get
        Set(ByVal value As Int64)
            _QtyIn = value
        End Set
    End Property
    Public Property FkIncomingGoods() As Int64
        Get
            FkIncomingGoods = _FkIncomingGoods
        End Get
        Set(ByVal value As Int64)
            _FkIncomingGoods = value
        End Set
    End Property
    Public Property DateOut() As DateTime
        Get
            DateOut = _DateOut
        End Get
        Set(ByVal value As DateTime)
            _DateOut = value
        End Set
    End Property
    Public Property QtyOut() As Int64
        Get
            QtyOut = _QtyOut
        End Get
        Set(ByVal value As Int64)
            _QtyOut = value
        End Set
    End Property
    Public Property FkSparepartRequest() As Int64
        Get
            FkSparepartRequest = _FkSparepartRequest
        End Get
        Set(ByVal value As Int64)
            _FkSparepartRequest = value
        End Set
    End Property
    Public Property Search() As String
        Get
            Search = _Search
        End Get
        Set(ByVal value As String)
            _Search = value
        End Set
    End Property
    Public Property StartDate() As DateTime
        Get
            StartDate = _StartDate
        End Get
        Set(ByVal value As DateTime)
            _StartDate = value
        End Set
    End Property
    Public Property FinishDate() As DateTime
        Get
            FinishDate = _FinishDate
        End Get
        Set(ByVal value As DateTime)
            _FinishDate = value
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
    Public Property Result() As Int64
        Get
            Result = _Result
        End Get
        Set(ByVal value As Int64)
            _Result = value
        End Set
    End Property

#End Region

#Region "Retrieve"

    Public Function CheckStockSparepart(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _FkItem
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockSparepart_Check @FkItem"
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
    Public Function RetrieveStockSparepart(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Search", SqlDbType.VarChar, 50).Value = _Search
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockSparepart_RetrieveAll @Search"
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

    Public Function RetrieveStockSparepart(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockSparepart_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_Item")) Then _FkItem = SqlDr("Fk_Item")
                If Not IsDBNull(SqlDr("Price")) Then _Price = SqlDr("Price")
                If Not IsDBNull(SqlDr("Name_Item")) Then _NameItem = SqlDr("Name_Item")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveStockSparepartDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockSparepartDetail_RetrieveByPk @Pk"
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
    Public Function CreateStockSparepart(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _FkItem
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal, 18.2).Value = _Price
            SqlCmd.Parameters.Add("@Qty", SqlDbType.BigInt).Value = _Qty

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockSparepart_Insert @FkItem, @Price, @Qty, @PIC, @PICBranch, @PICPosition"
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
    Public Function CreateStockSparepartIn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkStockSparepart", SqlDbType.BigInt).Value = _FkStockSparepart
            SqlCmd.Parameters.Add("@DateIn", SqlDbType.DateTime).Value = _DateIn
            SqlCmd.Parameters.Add("@QtyIn", SqlDbType.BigInt).Value = _QtyIn
            SqlCmd.Parameters.Add("@FkIncomingGoods", SqlDbType.BigInt).Value = _FkIncomingGoods
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockSparepart_In_Insert @FkStockSparepart, @DateIn, @QtyIn, @FkIncomingGoods"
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
    Public Function CreateStockSparepartOut(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkStockSparepart", SqlDbType.BigInt).Value = _FkStockSparepart
            SqlCmd.Parameters.Add("@DateOut", SqlDbType.DateTime).Value = _DateOut
            SqlCmd.Parameters.Add("@QtyOut", SqlDbType.BigInt).Value = _QtyOut
            SqlCmd.Parameters.Add("@FkSparepartRequest", SqlDbType.BigInt).Value = _FkSparepartRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockSparepart_Out_Insert @FkStockSparepart, @DateOut, @QtyOut, @FkSparepartRequest"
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
    Public Function EditStockSparepart(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _FkItem
            SqlCmd.Parameters.Add("@Qty", SqlDbType.BigInt).Value = _Qty
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal, 18.2).Value = _Price

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StockSparepart_Edit @Pk, @FkItem, @Price, @Qty, @PIC, @PICBranch, @PICPosition"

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
    Public Function RemoveStockSparepart(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "StockSparepart_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
