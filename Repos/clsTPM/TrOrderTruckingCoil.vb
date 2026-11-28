Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrOrderTruckingCoil
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _DateOrder As DateTime
    Dim _ExecuteDateOrder As DateTime
    Dim _ImportOrderNo As Int64
    Dim _CodeOrderEMKL As String
    Dim _ContainerNo As String
    Dim _TypeServiceOrder As String
    Dim _TypeEMKL As String
    Dim _Garasi As String
    Dim _FkDriver As String
    Dim _isConductor As Boolean
    Dim _FkVehicle As String
    Dim _FkCustomerFrom As Int64
    Dim _FkCustomerTo As Int64
    Dim _NgepokType As String
    Dim _FkDestination As Int64
    Dim _Size As String
    Dim _Heavy As Int64
    Dim _TypeCoil As String
    Dim _AJUNo As String
    Dim _OrderNo As String
    Dim _FkDepo As Int64
    Dim _LoadingPrice As Decimal
    Dim _isRounduse As Boolean
    Dim _Rounduse As Decimal
    Dim _isOvertime As Boolean
    Dim _Overtime As Decimal
    Dim _isChargeStay As Boolean
    Dim _ChargeStay As Decimal
    Dim _Escorterd As Decimal
    Dim _Mel As Decimal
    Dim _PocketMoney As Decimal
    Dim _UJPrice As Decimal
    Dim _UJRefundPrice As Decimal
    Dim _VendorPrice As Decimal
    Dim _Price As Decimal
    Dim _Status As String
    Dim _Exim As String
    Dim _Description As String
    Dim _dtDetail As DataTable

    Dim _TotalLUJ As Decimal
    Dim _BPJSketenagakerjaan As Decimal

    Dim _Driver As String
    Dim _Vehicle As String
    Dim _CustomerOrder As String
    Dim _CustomerTo As String
    Dim _Destination As String
    Dim _DeliveryStatus As String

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

    Public Property Code() As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property

    Public Property DateOrder() As DateTime
        Get
            DateOrder = _DateOrder
        End Get
        Set(ByVal value As DateTime)
            _DateOrder = value
        End Set
    End Property
    Public Property ExecuteDateOrder() As DateTime
        Get
            ExecuteDateOrder = _ExecuteDateOrder
        End Get
        Set(ByVal value As DateTime)
            _ExecuteDateOrder = value
        End Set
    End Property
    Public Property ImportOrderNo() As Int64
        Get
            ImportOrderNo = _ImportOrderNo
        End Get
        Set(ByVal value As Int64)
            _ImportOrderNo = value
        End Set
    End Property
    Public Property CodeOrderEMKL() As String
        Get
            CodeOrderEMKL = _CodeOrderEMKL
        End Get
        Set(ByVal value As String)
            _CodeOrderEMKL = value
        End Set
    End Property
    Public Property ContainerNo() As String
        Get
            ContainerNo = _ContainerNo
        End Get
        Set(ByVal value As String)
            _ContainerNo = value
        End Set
    End Property
    Public Property TypeServiceOrder() As String
        Get
            TypeServiceOrder = _TypeServiceOrder
        End Get
        Set(ByVal value As String)
            _TypeServiceOrder = value
        End Set
    End Property
    Public Property TypeEMKL() As String
        Get
            TypeEMKL = _TypeEMKL
        End Get
        Set(ByVal value As String)
            _TypeEMKL = value
        End Set
    End Property
    Public Property Garasi() As String
        Get
            Garasi = _Garasi
        End Get
        Set(ByVal value As String)
            _Garasi = value
        End Set
    End Property
    Public Property FkDriver() As Int64
        Get
            FkDriver = _FkDriver
        End Get
        Set(ByVal value As Int64)
            _FkDriver = value
        End Set
    End Property
    Public Property isConductor() As Boolean
        Get
            isConductor = _isConductor
        End Get
        Set(ByVal value As Boolean)
            _isConductor = value
        End Set
    End Property
    Public Property FkVehicle() As Int64
        Get
            FkVehicle = _FkVehicle
        End Get
        Set(ByVal value As Int64)
            _FkVehicle = value
        End Set
    End Property
    Public Property FkCustomerFrom() As Int64
        Get
            FkCustomerFrom = _FkCustomerFrom
        End Get
        Set(ByVal value As Int64)
            _FkCustomerFrom = value
        End Set
    End Property
    Public Property FkCustomerTo() As Int64
        Get
            FkCustomerTo = _FkCustomerTo
        End Get
        Set(ByVal value As Int64)
            _FkCustomerTo = value
        End Set
    End Property
    Public Property NgepokType() As String
        Get
            NgepokType = _NgepokType
        End Get
        Set(ByVal value As String)
            _NgepokType = value
        End Set
    End Property
    Public Property FkDestination() As Int64
        Get
            FkDestination = _FkDestination
        End Get
        Set(ByVal value As Int64)
            _FkDestination = value
        End Set
    End Property
    Public Property Size() As String
        Get
            Size = _Size
        End Get
        Set(ByVal value As String)
            _Size = value
        End Set
    End Property
    Public Property Heavy() As Int64
        Get
            Heavy = _Heavy
        End Get
        Set(ByVal value As Int64)
            _Heavy = value
        End Set
    End Property
    Public Property TypeCoil() As String
        Get
            TypeCoil = _TypeCoil
        End Get
        Set(ByVal value As String)
            _TypeCoil = value
        End Set
    End Property
    Public Property AJUNo() As String
        Get
            AJUNo = _AJUNo
        End Get
        Set(ByVal value As String)
            _AJUNo = value
        End Set
    End Property
    Public Property OrderNo() As String
        Get
            OrderNo = _OrderNo
        End Get
        Set(ByVal value As String)
            _OrderNo = value
        End Set
    End Property
    Public Property FkDepo() As Int64
        Get
            FkDepo = _FkDepo
        End Get
        Set(ByVal value As Int64)
            _FkDepo = value
        End Set
    End Property
    Public Property LoadingPrice() As Decimal
        Get
            LoadingPrice = _LoadingPrice
        End Get
        Set(ByVal value As Decimal)
            _LoadingPrice = value
        End Set
    End Property
    Public Property isRounduse() As Boolean
        Get
            isRounduse = _isRounduse
        End Get
        Set(ByVal value As Boolean)
            _isRounduse = value
        End Set
    End Property
    Public Property Rounduse() As Decimal
        Get
            Rounduse = _Rounduse
        End Get
        Set(ByVal value As Decimal)
            _Rounduse = value
        End Set
    End Property
    Public Property isOvertime() As Boolean
        Get
            isOvertime = _isOvertime
        End Get
        Set(ByVal value As Boolean)
            _isOvertime = value
        End Set
    End Property
    Public Property Overtime() As Decimal
        Get
            Overtime = _Overtime
        End Get
        Set(ByVal value As Decimal)
            _Overtime = value
        End Set
    End Property
    Public Property isChargeStay() As Boolean
        Get
            isChargeStay = _isChargeStay
        End Get
        Set(ByVal value As Boolean)
            _isChargeStay = value
        End Set
    End Property
    Public Property ChargeStay() As Decimal
        Get
            ChargeStay = _ChargeStay
        End Get
        Set(ByVal value As Decimal)
            _ChargeStay = value
        End Set
    End Property

    Public Property Escorterd() As Decimal
        Get
            Escorterd = _Escorterd
        End Get
        Set(ByVal value As Decimal)
            _Escorterd = value
        End Set
    End Property
    Public Property Mel() As Decimal
        Get
            Mel = _Mel
        End Get
        Set(ByVal value As Decimal)
            _Mel = value
        End Set
    End Property
    Public Property PocketMoney() As Decimal
        Get
            PocketMoney = _PocketMoney
        End Get
        Set(ByVal value As Decimal)
            _PocketMoney = value
        End Set
    End Property
    Public Property UJPrice() As Decimal
        Get
            UJPrice = _UJPrice
        End Get
        Set(ByVal value As Decimal)
            _UJPrice = value
        End Set
    End Property
    Public Property UJRefundPrice() As Decimal
        Get
            UJRefundPrice = _UJRefundPrice
        End Get
        Set(ByVal value As Decimal)
            _UJRefundPrice = value
        End Set
    End Property
    Public Property VendorPrice() As Decimal
        Get
            VendorPrice = _VendorPrice
        End Get
        Set(ByVal value As Decimal)
            _VendorPrice = value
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
    Public Property BPJSketenagakerjaan() As Decimal
        Get
            BPJSketenagakerjaan = _BPJSketenagakerjaan
        End Get
        Set(ByVal value As Decimal)
            _BPJSketenagakerjaan = value
        End Set
    End Property
    Public Property Status() As String
        Get
            Status = _Status
        End Get
        Set(ByVal value As String)
            _Status = value
        End Set
    End Property
    Public Property DeliveryStatus() As String
        Get
            DeliveryStatus = _DeliveryStatus
        End Get
        Set(ByVal value As String)
            _DeliveryStatus = value
        End Set
    End Property
    Public Property Exim() As String
        Get
            Exim = _Exim
        End Get
        Set(ByVal value As String)
            _Exim = value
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
    Public Property Driver() As String
        Get
            Driver = _Driver
        End Get
        Set(ByVal value As String)
            _Driver = value
        End Set
    End Property

    Public Property Vehicle() As String
        Get
            Vehicle = _Vehicle
        End Get
        Set(ByVal value As String)
            _Vehicle = value
        End Set
    End Property
    Public Property CustomerOrder() As String
        Get
            CustomerOrder = _CustomerOrder
        End Get
        Set(ByVal value As String)
            _CustomerOrder = value
        End Set
    End Property
    Public Property CustomerTo() As String
        Get
            CustomerTo = _CustomerTo
        End Get
        Set(ByVal value As String)
            _CustomerTo = value
        End Set
    End Property
    Public Property Destination() As String
        Get
            Destination = _Destination
        End Get
        Set(ByVal value As String)
            _Destination = value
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

    Public Property TotalLUJ() As Decimal
        Get
            TotalLUJ = _TotalLUJ
        End Get
        Set(ByVal value As Decimal)
            _TotalLUJ = value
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

    Public Function CheckOrderTruckingCoil(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@ImportOrderNo", SqlDbType.BigInt).Value = _ImportOrderNo
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoil_Check @ImportOrderNo"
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
    Public Function RetrieveOrderTruckingCoil(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoil_RetrieveAll @StartDate, @FinishDate"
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
    Public Function RetrieveOrderTruckingCoilFinishing(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoil_RetrieveAll_Finishing"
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
    Public Function RetrieveOrderTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoil_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Order")) Then _Code = SqlDr("Code_Order")
                If Not IsDBNull(SqlDr("Date_Order")) Then _DateOrder = SqlDr("Date_Order")
                If Not IsDBNull(SqlDr("ExecuteDate_Order")) Then _ExecuteDateOrder = SqlDr("ExecuteDate_Order")
                If Not IsDBNull(SqlDr("ImportOrder_No")) Then _ImportOrderNo = SqlDr("ImportOrder_No")
                If Not IsDBNull(SqlDr("Code_OrderEMKL")) Then _CodeOrderEMKL = SqlDr("Code_OrderEMKL")
                If Not IsDBNull(SqlDr("Type_ServiceOrder")) Then _TypeServiceOrder = SqlDr("Type_ServiceOrder")
                If Not IsDBNull(SqlDr("Type_EMKL")) Then _TypeEMKL = SqlDr("Type_EMKL")
                If Not IsDBNull(SqlDr("Garasi")) Then _Garasi = SqlDr("Garasi")
                If Not IsDBNull(SqlDr("Fk_Driver")) Then _FkDriver = SqlDr("Fk_Driver")
                If Not IsDBNull(SqlDr("isConductor")) Then _isConductor = SqlDr("isConductor")
                If Not IsDBNull(SqlDr("Fk_Vehicle")) Then _FkVehicle = SqlDr("Fk_Vehicle")
                If Not IsDBNull(SqlDr("Fk_CustomerFrom")) Then _FkCustomerFrom = SqlDr("Fk_CustomerFrom")
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _FkDestination = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Fk_CustomerTo")) Then _FkCustomerTo = SqlDr("Fk_CustomerTo")

                If Not IsDBNull(SqlDr("Ngepok_Type")) Then _NgepokType = SqlDr("Ngepok_Type")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Heavy")) Then _Heavy = SqlDr("Heavy")
                If Not IsDBNull(SqlDr("Type_Coil")) Then _TypeCoil = SqlDr("Type_Coil")
                If Not IsDBNull(SqlDr("AJU_No")) Then _AJUNo = SqlDr("AJU_No")
                If Not IsDBNull(SqlDr("Order_No")) Then _OrderNo = SqlDr("Order_No")
                If Not IsDBNull(SqlDr("Fk_Depo")) Then _FkDepo = SqlDr("Fk_Depo")
                If Not IsDBNull(SqlDr("Loading_Price")) Then _LoadingPrice = SqlDr("Loading_Price")
                If Not IsDBNull(SqlDr("isRounduse")) Then _isRounduse = SqlDr("isRounduse")
                If Not IsDBNull(SqlDr("Rounduse")) Then _Rounduse = SqlDr("Rounduse")
                If Not IsDBNull(SqlDr("isOvertime")) Then _isOvertime = SqlDr("isOvertime")
                If Not IsDBNull(SqlDr("Overtime")) Then _Overtime = SqlDr("Overtime")
                If Not IsDBNull(SqlDr("isChargeStay")) Then _isChargeStay = SqlDr("isChargeStay")
                If Not IsDBNull(SqlDr("ChargeStay")) Then _ChargeStay = SqlDr("ChargeStay")
                If Not IsDBNull(SqlDr("Escorterd")) Then _Escorterd = SqlDr("Escorterd")
                If Not IsDBNull(SqlDr("Mel")) Then _Mel = SqlDr("Mel")
                If Not IsDBNull(SqlDr("Pocket_Money")) Then _PocketMoney = SqlDr("Pocket_Money")
                If Not IsDBNull(SqlDr("UJ_Price")) Then _UJPrice = SqlDr("UJ_Price")
                If Not IsDBNull(SqlDr("UJ_RefundPrice")) Then _UJRefundPrice = SqlDr("UJ_RefundPrice")
                If Not IsDBNull(SqlDr("Vendor_Price")) Then _VendorPrice = SqlDr("Vendor_Price")
                If Not IsDBNull(SqlDr("Price")) Then _Price = SqlDr("Price")
                If Not IsDBNull(SqlDr("Status")) Then _Status = SqlDr("Status")
                If Not IsDBNull(SqlDr("Exim")) Then _Exim = SqlDr("Exim")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
                If Not IsDBNull(SqlDr("Delivery_Status")) Then _DeliveryStatus = SqlDr("Delivery_Status")

                If Not IsDBNull(SqlDr("Driver")) Then _Driver = SqlDr("Driver")
                If Not IsDBNull(SqlDr("Vehicle")) Then _Vehicle = SqlDr("Vehicle")
                If Not IsDBNull(SqlDr("CustomerOrder")) Then _CustomerOrder = SqlDr("CustomerOrder")
                If Not IsDBNull(SqlDr("CustomerTo")) Then _CustomerTo = SqlDr("CustomerTo")
                If Not IsDBNull(SqlDr("Destination")) Then _Destination = SqlDr("Destination")
                If Not IsDBNull(SqlDr("Container_No")) Then _ContainerNo = SqlDr("Container_No")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveOrderTruckingCoilLUJ(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoil_RetrieveLUJ @FkDriver, @DateFrom, @DateTo"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Total_LUJ")) Then _TotalLUJ = SqlDr("Total_LUJ")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveOrderTruckingCoilDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@fkOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoilDetail_RetrieveByPk @fkOrder"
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

    Public Function OrderTruckingCoilHistory(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoilHistory_RetrieveByPk @Pk"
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

    Public Function RetrieveBPJSketenagakerjaan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "retrieve_value_BPJSketenagakerjaan_driver"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("BPJSketenagakerjaan")) Then _BPJSketenagakerjaan = SqlDr("BPJSketenagakerjaan")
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

#Region "Insert"
    Public Function CreateOrderTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateOrder
            SqlCmd.Parameters.Add("@ExecuteDate", SqlDbType.DateTime).Value = _ExecuteDateOrder
            SqlCmd.Parameters.Add("@ImportOrderNo", SqlDbType.BigInt).Value = _ImportOrderNo
            SqlCmd.Parameters.Add("@TypeServiceOrder", SqlDbType.VarChar, 25).Value = _TypeServiceOrder

            SqlCmd.Parameters.Add("@TypeEMKL", SqlDbType.VarChar, 25).Value = _TypeEMKL
            SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 10).Value = _Garasi
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.Int).Value = _FkDriver
            SqlCmd.Parameters.Add("@isConductor", SqlDbType.Bit).Value = _isConductor

            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.BigInt).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkCustomerFrom", SqlDbType.BigInt).Value = _FkCustomerFrom
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.Parameters.Add("@NgepokType", SqlDbType.VarChar, 10).Value = _NgepokType
            SqlCmd.Parameters.Add("@FkCustomerTo", SqlDbType.BigInt).Value = _FkCustomerTo

            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.Parameters.Add("@Heavy", SqlDbType.BigInt).Value = _Heavy
            SqlCmd.Parameters.Add("@TypeCoil", SqlDbType.VarChar, 10).Value = _TypeCoil
            SqlCmd.Parameters.Add("@AJUNo", SqlDbType.VarChar, 50).Value = _AJUNo
            SqlCmd.Parameters.Add("@OrderNo", SqlDbType.VarChar, 50).Value = _OrderNo

            SqlCmd.Parameters.Add("@FkDepo", SqlDbType.Int).Value = _FkDepo
            SqlCmd.Parameters.Add("@LoadingPrice", SqlDbType.Decimal).Value = _LoadingPrice
            SqlCmd.Parameters.Add("@isRounduse", SqlDbType.Bit).Value = _isRounduse
            SqlCmd.Parameters.Add("@Rounduse", SqlDbType.Decimal).Value = _Rounduse
            SqlCmd.Parameters.Add("@isOvertime", SqlDbType.Bit).Value = _isOvertime
            SqlCmd.Parameters.Add("@Overtime", SqlDbType.Decimal).Value = _Overtime
            SqlCmd.Parameters.Add("@isChargeStay", SqlDbType.Bit).Value = _isChargeStay
            SqlCmd.Parameters.Add("@ChargeStay", SqlDbType.Decimal).Value = _ChargeStay

            SqlCmd.Parameters.Add("@Escorterd", SqlDbType.Decimal).Value = _Escorterd
            SqlCmd.Parameters.Add("@Mel", SqlDbType.Decimal).Value = _Mel
            SqlCmd.Parameters.Add("@PocketMoney", SqlDbType.Decimal).Value = _PocketMoney
            SqlCmd.Parameters.Add("@UJPrice", SqlDbType.Decimal).Value = _UJPrice
            SqlCmd.Parameters.Add("@UJRefundPrice", SqlDbType.Decimal).Value = _UJRefundPrice

            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _Status
            SqlCmd.Parameters.Add("@Exim", SqlDbType.VarChar, 6).Value = _Exim
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoil_Insert @Code, @Date, @ExecuteDate, @ImportOrderNo, @TypeServiceOrder, @TypeEMKL, @Garasi, @FkDriver, @isConductor, @FkVehicle, @FkCustomerFrom, @FkCustomerTo, 
                                        @NgepokType, @FkDestination, @Size, @Heavy, @TypeCoil, @AJUNo, @OrderNo, @FkDepo, @LoadingPrice, @isRounduse, @Rounduse, @isOvertime, @Overtime, @isChargeStay, @ChargeStay, @Escorterd, @Mel, @PocketMoney, @UJPrice, @UJRefundPrice, 
                                        @Status, @Exim, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Container_No").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkOrderTruckingCoil", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _dtDetail.Rows(i).Item("Container_No").ToString
                        SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 5).Value = _dtDetail.Rows(i).Item("Size").ToString
                        SqlCmd.CommandType = CommandType.Text

                        SqlCmd.CommandText = "OrderTruckingCoilDetail_Insert @FkOrderTruckingCoil, @ContainerNo, @Size"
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
    Public Function EditOrderTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateOrder
            SqlCmd.Parameters.Add("@ExecuteDate", SqlDbType.DateTime).Value = _ExecuteDateOrder
            SqlCmd.Parameters.Add("@ImportOrderNo", SqlDbType.BigInt).Value = _ImportOrderNo
            SqlCmd.Parameters.Add("@TypeServiceOrder", SqlDbType.VarChar, 25).Value = _TypeServiceOrder

            SqlCmd.Parameters.Add("@TypeEMKL", SqlDbType.VarChar, 25).Value = _TypeEMKL
            SqlCmd.Parameters.Add("@Garasi", SqlDbType.VarChar, 10).Value = _Garasi
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.Int).Value = _FkDriver
            SqlCmd.Parameters.Add("@isConductor", SqlDbType.Bit).Value = _isConductor

            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.BigInt).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkCustomerFrom", SqlDbType.BigInt).Value = _FkCustomerFrom
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.Parameters.Add("@NgepokType", SqlDbType.VarChar, 10).Value = _NgepokType
            SqlCmd.Parameters.Add("@FkCustomerTo", SqlDbType.BigInt).Value = _FkCustomerTo

            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.Parameters.Add("@Heavy", SqlDbType.BigInt).Value = _Heavy
            SqlCmd.Parameters.Add("@TypeCoil", SqlDbType.VarChar, 10).Value = _TypeCoil
            SqlCmd.Parameters.Add("@AJUNo", SqlDbType.VarChar, 50).Value = _AJUNo
            SqlCmd.Parameters.Add("@OrderNo", SqlDbType.VarChar, 50).Value = _OrderNo

            SqlCmd.Parameters.Add("@FkDepo", SqlDbType.Int).Value = _FkDepo
            SqlCmd.Parameters.Add("@LoadingPrice", SqlDbType.Decimal).Value = _LoadingPrice
            SqlCmd.Parameters.Add("@isRounduse", SqlDbType.Bit).Value = _isRounduse
            SqlCmd.Parameters.Add("@Rounduse", SqlDbType.Decimal).Value = _Rounduse
            SqlCmd.Parameters.Add("@isOvertime", SqlDbType.Bit).Value = _isOvertime
            SqlCmd.Parameters.Add("@Overtime", SqlDbType.Decimal).Value = _Overtime
            SqlCmd.Parameters.Add("@isChargeStay", SqlDbType.Bit).Value = _isChargeStay
            SqlCmd.Parameters.Add("@ChargeStay", SqlDbType.Decimal).Value = _ChargeStay

            SqlCmd.Parameters.Add("@Escorterd", SqlDbType.Decimal).Value = _Escorterd
            SqlCmd.Parameters.Add("@Mel", SqlDbType.Decimal).Value = _Mel
            SqlCmd.Parameters.Add("@PocketMoney", SqlDbType.Decimal).Value = _PocketMoney
            SqlCmd.Parameters.Add("@UJPrice", SqlDbType.Decimal).Value = _UJPrice
            SqlCmd.Parameters.Add("@UJRefundPrice", SqlDbType.Decimal).Value = _UJRefundPrice

            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _Status
            SqlCmd.Parameters.Add("@Exim", SqlDbType.VarChar, 6).Value = _Exim
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoil_Edit @Pk, @Code, @Date, @ExecuteDate, @ImportOrderNo, @TypeServiceOrder, @TypeEMKL, @Garasi, @FkDriver, @isConductor, @FkVehicle, @FkCustomerFrom, @FkCustomerTo, 
                                        @NgepokType, @FkDestination, @Size, @Heavy, @TypeCoil, @AJUNo, @OrderNo, @FkDepo, @LoadingPrice, @isRounduse, @Rounduse, @isOvertime, @Overtime, @isChargeStay, @ChargeStay, @Escorterd, @Mel, @PocketMoney, @UJPrice, @UJRefundPrice,
                                        @Status, @Exim, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn

            SqlCmd.ExecuteNonQuery()

            If Not _dtDetail Is Nothing Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Container_No").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkOrderTruckingCoil", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _dtDetail.Rows(i).Item("Container_No").ToString
                        SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 5).Value = _dtDetail.Rows(i).Item("Size").ToString
                        SqlCmd.CommandType = CommandType.Text

                        SqlCmd.CommandText = "OrderTruckingCoilDetail_Insert @FkOrderTruckingCoil, @ContainerNo, @Size"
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
    Public Function EditOrderAdminTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@RoundusePrice", SqlDbType.Decimal).Value = _Rounduse
            SqlCmd.Parameters.Add("@OverTimePrice", SqlDbType.Decimal).Value = _Overtime
            SqlCmd.Parameters.Add("@ChargeStayPrice", SqlDbType.Decimal).Value = _ChargeStay
            SqlCmd.Parameters.Add("@VendorPrice", SqlDbType.Decimal).Value = _VendorPrice
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _Price

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderAdminTruckingCoil_Edit @Pk, @RoundusePrice, @OverTimePrice, @ChargeStayPrice, @VendorPrice, @Price, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn

            SqlCmd.ExecuteNonQuery()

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

    Public Function EditOrderTruckingCoilDeliveryStatus(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@DeliveryStatus", SqlDbType.VarChar, 1).Value = _DeliveryStatus
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderTruckingCoil_DeliveryStatus @Pk, @DeliveryStatus, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveOrderTruckingCoil(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "OrderTruckingCoil_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
