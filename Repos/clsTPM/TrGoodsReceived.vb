Imports System.Configuration
Imports System.Data.SqlClient
Public Class TrGoodsReceived
#Region "Variable"
    Dim _Pk As Int64
    Dim _DateGR As DateTime
    Dim _FkVendor As Int64
    Dim _CodeNote As String
    Dim _TotalQty As Int64
    Dim _TotalPrice As Decimal

    Dim _FkItem As Int64
    Dim _Qty As Int64
    Dim _UnitPrice As Decimal
    Dim _ItemPrice As Decimal

    Dim _dtDetail As DataTable

    Dim _StartDate As DateTime
    Dim _FinishDate As DateTime
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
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
    Public Property DateGR() As DateTime
        Get
            DateGR = _DateGR
        End Get
        Set(ByVal value As DateTime)
            _DateGR = value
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
    Public Property CodeNote() As String
        Get
            CodeNote = _CodeNote
        End Get
        Set(ByVal value As String)
            _CodeNote = value
        End Set
    End Property
    Public Property TotalQty() As Int64
        Get
            TotalQty = _TotalQty
        End Get
        Set(ByVal value As Int64)
            _TotalQty = value
        End Set
    End Property
    Public Property TotalPrice() As Decimal
        Get
            TotalPrice = _TotalPrice
        End Get
        Set(ByVal value As Decimal)
            _TotalPrice = value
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
    Public Property Qty() As Int64
        Get
            Qty = _Qty
        End Get
        Set(ByVal value As Int64)
            _Qty = value
        End Set
    End Property
    Public Property UnitPrice() As Decimal
        Get
            UnitPrice = _UnitPrice
        End Get
        Set(ByVal value As Decimal)
            _UnitPrice = value
        End Set
    End Property
    Public Property ItemPrice() As Decimal
        Get
            ItemPrice = _ItemPrice
        End Get
        Set(ByVal value As Decimal)
            _ItemPrice = value
        End Set
    End Property
    Public Property dtDetail() As DataTable
        Get
            dtDetail = _dtDetail
        End Get
        Set(ByVal value As DataTable)
            _dtDetail = value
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
#End Region

#Region "Retrieve"
    Public Function RetrieveGoodsReceived(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodsReceived_RetrieveAll @StartDate, @FinishDate"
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

    Public Function RetrieveGoodsReceived(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodsReceived_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Date_GoodsReceived")) Then _DateGR = SqlDr("Date_GoodsReceived")
                If Not IsDBNull(SqlDr("Fk_Vendor")) Then _FkVendor = SqlDr("Fk_Vendor")
                If Not IsDBNull(SqlDr("Code_Note")) Then _CodeNote = SqlDr("Code_Note")
                If Not IsDBNull(SqlDr("TotalQty")) Then _TotalQty = SqlDr("TotalQty")
                If Not IsDBNull(SqlDr("TotalPrice")) Then _TotalPrice = SqlDr("TotalPrice")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveGoodsReceivedDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodsReceivedDetail_RetrieveByFk @Fk"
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
    Public Function CreateGoodsReceived(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateGR
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@Code_Note", SqlDbType.VarChar, 50).Value = _CodeNote
            SqlCmd.Parameters.Add("@TotalQty", SqlDbType.Int).Value = _TotalQty
            SqlCmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = _TotalPrice

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodsReceived_Insert @Date, @FkVendor, @Code_Note, @TotalQty, @TotalPrice, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_Item").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkGoodsReceived", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@FkItem", SqlDbType.Int).Value = _dtDetail.Rows(i).Item("Fk_Item").ToString
                        SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtDetail.Rows(i).Item("Qty").ToString
                        SqlCmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("UnitPrice").ToString
                        SqlCmd.Parameters.Add("@ItemPrice", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("ItemPrice").ToString
                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "GoodsReceivedDetail_Insert @FkGoodsReceived, @FkItem, @Qty, @UnitPrice, @ItemPrice"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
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

#Region "Edit"
    Public Function EditGoodsReceived(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateGR
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@Code_Note", SqlDbType.VarChar, 50).Value = _CodeNote
            SqlCmd.Parameters.Add("@TotalQty", SqlDbType.Int).Value = _TotalQty
            SqlCmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = _TotalPrice

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GoodsReceived_Edit @Pk, @Date, @FkVendor, @Code_Note, @TotalQty, @TotalPrice, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_Item").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkGoodsReceived", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkItem", SqlDbType.Int).Value = _dtDetail.Rows(i).Item("Fk_Item").ToString
                    SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtDetail.Rows(i).Item("Qty").ToString
                    SqlCmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("UnitPrice").ToString
                    SqlCmd.Parameters.Add("@ItemPrice", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("ItemPrice").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "GoodsReceivedDetail_Insert @FkGoodsReceived, @FkItem, @Qty, @UnitPrice, @ItemPrice"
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
#End Region

#Region "Delete"
    Public Function RemoveGoodsReceived(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "GoodsReceived_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
