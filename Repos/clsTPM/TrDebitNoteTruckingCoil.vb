Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrDebitNoteTruckingCoil
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _DateInv As DateTime

    Dim _FkCustOrder As Int64
    Dim _TotalPrice As Decimal

    Dim _dtDetail As DataTable
    Dim _FkDebitNoteTruckingCoil As Int64
    Dim _Price As Decimal

    Dim _StartDate As DateTime
    Dim _FinishDate As DateTime
    Dim _ContainerSearch As String
    Dim _DriverSearch As String
    Dim _VehicleSearch As String
    Dim _OrderSearch As String
    Dim _ToSearch As String
    Dim _DebitNoteSearch As String
    Dim _BankSearch As Int64
    Dim _TypeBillSearch As String
    Dim _AjuSearch As String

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
    Public Property Code() As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property
    Public Property DateInv() As DateTime
        Get
            DateInv = _DateInv
        End Get
        Set(ByVal value As DateTime)
            _DateInv = value
        End Set
    End Property
    Public Property FkCustOrder() As Int64
        Get
            FkCustOrder = _FkCustOrder
        End Get
        Set(ByVal value As Int64)
            _FkCustOrder = value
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
    Public Property dtDetail() As DataTable
        Get
            dtDetail = _dtDetail
        End Get
        Set(ByVal value As DataTable)
            _dtDetail = value
        End Set
    End Property
    Public Property FkDebitNoteTruckingCoil() As Int64
        Get
            FkDebitNoteTruckingCoil = _FkDebitNoteTruckingCoil
        End Get
        Set(ByVal value As Int64)
            _FkDebitNoteTruckingCoil = value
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
    Public Property ContainerSearch() As String
        Get
            ContainerSearch = _ContainerSearch
        End Get
        Set(ByVal value As String)
            _ContainerSearch = value
        End Set
    End Property
    Public Property DriverSearch() As String
        Get
            DriverSearch = _DriverSearch
        End Get
        Set(ByVal value As String)
            _DriverSearch = value
        End Set
    End Property
    Public Property VehicleSearch() As String
        Get
            VehicleSearch = _VehicleSearch
        End Get
        Set(ByVal value As String)
            _VehicleSearch = value
        End Set
    End Property
    Public Property OrderSearch() As String
        Get
            OrderSearch = _OrderSearch
        End Get
        Set(ByVal value As String)
            _OrderSearch = value
        End Set
    End Property
    Public Property ToSearch() As String
        Get
            ToSearch = _ToSearch
        End Get
        Set(ByVal value As String)
            _ToSearch = value
        End Set
    End Property
    Public Property DebitNoteSearch() As String
        Get
            DebitNoteSearch = _DebitNoteSearch
        End Get
        Set(ByVal value As String)
            _DebitNoteSearch = value
        End Set
    End Property
    Public Property TypeBillSearch() As String
        Get
            TypeBillSearch = _TypeBillSearch
        End Get
        Set(ByVal value As String)
            _TypeBillSearch = value
        End Set
    End Property
    Public Property AjuSearch() As String
        Get
            AjuSearch = _AjuSearch
        End Get
        Set(ByVal value As String)
            _AjuSearch = value
        End Set
    End Property
    Public Property BankSearch() As Int64
        Get
            BankSearch = _BankSearch
        End Get
        Set(ByVal value As Int64)
            _BankSearch = value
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
    Public Function RetrieveDebitNoteTruckingCoilCreate(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 11).Value = _ContainerSearch
            SqlCmd.Parameters.Add("@Driver", SqlDbType.VarChar, 10).Value = _DriverSearch
            SqlCmd.Parameters.Add("@Vehicle", SqlDbType.VarChar, 10).Value = _VehicleSearch
            SqlCmd.Parameters.Add("@Order", SqlDbType.VarChar, 10).Value = _OrderSearch
            SqlCmd.Parameters.Add("@To", SqlDbType.VarChar, 10).Value = _ToSearch
            SqlCmd.Parameters.Add("@Bill", SqlDbType.VarChar, 15).Value = _TypeBillSearch
            SqlCmd.Parameters.Add("@AjuNo", SqlDbType.VarChar, 50).Value = _AjuSearch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "InvoiceTruckingCoilCreate_RetrieveAll @StartDate, @FinishDate, @ContainerNo, @Driver, @Vehicle, @Order, @To, @Bill, @AjuNo"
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

    Public Function RetrieveDebitNoteTruckingCoil(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.Parameters.Add("@DebitNoteNo", SqlDbType.VarChar, 50).Value = _DebitNoteSearch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DebitNoteTruckingCoil_RetrieveAll @StartDate, @FinishDate, @DebitNoteNo"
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
    Public Function RetrieveDebitNoteTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DebitNoteTruckingCoil_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Date_DebitNote")) Then _DateInv = SqlDr("Date_DebitNote")
                If Not IsDBNull(SqlDr("Code_DebitNote")) Then _Code = SqlDr("Code_DebitNote")
                If Not IsDBNull(SqlDr("Fk_CustomerOrder")) Then _FkCustOrder = SqlDr("Fk_CustomerOrder")
                If Not IsDBNull(SqlDr("Total_Price")) Then _TotalPrice = SqlDr("Total_Price")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveDebitNoteTruckingCoilDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkDebitNoteTruckingCoil", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DebitNoteTruckingCoil_Detail_RetrieveByPk @FkDebitNoteTruckingCoil"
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
    Public Function InvoiceTruckingCoilBillRetrieve(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkFinishingTruckingCoil", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DebitNoteTruckingCoil_Bill_Retrieve @FkFinishingTruckingCoil"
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
    Public Function CreateDebitNoteTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@DateDebitNote", SqlDbType.DateTime).Value = _DateInv
            SqlCmd.Parameters.Add("@FkCustomerCode", SqlDbType.BigInt).Value = _FkCustOrder
            SqlCmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = _TotalPrice

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DebitNoteTruckingCoil_Insert @Code, @DateDebitNote, @FkCustomerCode, @TotalPrice, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_FinishingTruckingCoil").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkDebitNoteTruckingCoil", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@FkFinishingTruckingCoil", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Fk_FinishingTruckingCoil").ToString
                        SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Price").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "DebitNoteTruckingCoil_Detail_Insert @FkDebitNoteTruckingCoil, @FkFinishingTruckingCoil, @Price"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            End If
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditDebitNoteTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@DateDebitNote", SqlDbType.DateTime).Value = _DateInv
            SqlCmd.Parameters.Add("@FkCustomerCode", SqlDbType.BigInt).Value = _FkCustOrder
            SqlCmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = _TotalPrice

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DebitNoteTruckingCoil_Edit @Pk, @DateDebitNote, @FkCustomerCode, @TotalPrice, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_FinishingTruckingCoil").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkDebitNoteTruckingCoil", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@FkFinishingTruckingCoil", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Fk_FinishingTruckingCoil").ToString
                        SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Price").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "DebitNoteTruckingCoil_Detail_Insert @FkDebitNoteTruckingCoil, @FkFinishingTruckingCoil, @Price"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            End If
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveDebitNoteTruckingCoil(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "DebitNoteTruckingCoil_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
