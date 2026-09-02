Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrFinishingTruckingCoil
#Region "Variable"
    Dim _Pk As Int64
    Dim _Fk As Int64
    Dim _FkOrderTruckingCoil As Int64
    Dim _ContainerNo As String
    Dim _DateReturn As DateTime
    Dim _LiftOnOff As Decimal
    Dim _BillLiftOnOff As String
    Dim _ReceiptLiftOnOff As Boolean
    Dim _UnloadingPrice As Decimal
    Dim _BillUnloading As String
    Dim _ReceiptUnloading As Boolean
    Dim _LoadingPrice As Decimal
    Dim _BillLoading As String
    Dim _ReceiptLoading As Boolean
    Dim _ParkingPrice As Decimal
    Dim _BillParking As String
    Dim _ReceiptParking As Boolean
    Dim _RepairPrice As Decimal
    Dim _BillRepair As String
    Dim _ReceiptRepair As Boolean
    Dim _AdmPrice As Decimal
    Dim _BillAdm As String
    Dim _ReceiptAdm As Boolean
    Dim _TitipanPrice As Decimal
    Dim _BillTitipan As String
    Dim _ReceiptTitipan As Boolean
    Dim _SSLPrice As Decimal
    Dim _BillSSL As String
    Dim _ReceiptSSL As Boolean
    Dim _EscorterdPrice As Decimal
    Dim _BillEscorterd As String
    Dim _ReceiptEscorterd As Boolean
    Dim _EmptyPrice As Decimal
    Dim _BillEmpty As String
    Dim _ReceiptEmpty As Boolean
    Dim _DemurragePrice As Decimal
    Dim _BillDemurrage As String
    Dim _ReceiptDemurrage As Boolean
    Dim _TarpaulinPrice As Decimal
    Dim _BillTarpaulin As String
    Dim _ReceiptTarpaulin As Boolean
    Dim _TotalPrice As Decimal
    Dim _GoodsDeliveryNote As Boolean
    Dim _SP2 As Boolean
    Dim _SPPB As Boolean
    Dim _isKwitansi As Boolean
    Dim _isReadyBill As Boolean
    Dim _BillOption As String

    Dim _dtDetail As DataTable
    Dim _FkFinishingTruckingCoil As Int64
    Dim _TransactionName As String
    Dim _Price As Decimal
    Dim _Bill As String
    Dim _Receipt As Boolean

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
    Public Property Fk() As Int64
        Get
            Fk = _Fk
        End Get
        Set(ByVal value As Int64)
            _Fk = value
        End Set
    End Property
    Public Property FkOrderTruckingCoil() As Int64
        Get
            FkOrderTruckingCoil = _FkOrderTruckingCoil
        End Get
        Set(ByVal value As Int64)
            _FkOrderTruckingCoil = value
        End Set
    End Property
    Public Property DateReturn() As DateTime
        Get
            DateReturn = _DateReturn
        End Get
        Set(ByVal value As DateTime)
            _DateReturn = value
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

    Public Property LiftOnOff() As Decimal
        Get
            LiftOnOff = _LiftOnOff
        End Get
        Set(ByVal value As Decimal)
            _LiftOnOff = value
        End Set
    End Property
    Public Property BillLiftOnOff() As String
        Get
            BillLiftOnOff = _BillLiftOnOff
        End Get
        Set(ByVal value As String)
            _BillLiftOnOff = value
        End Set
    End Property
    Public Property ReceiptLiftOnOff() As Boolean
        Get
            ReceiptLiftOnOff = _ReceiptLiftOnOff
        End Get
        Set(ByVal value As Boolean)
            _ReceiptLiftOnOff = value
        End Set
    End Property
    Public Property UnloadingPrice() As Decimal
        Get
            UnloadingPrice = _UnloadingPrice
        End Get
        Set(ByVal value As Decimal)
            _UnloadingPrice = value
        End Set
    End Property
    Public Property BillUnloading() As String
        Get
            BillUnloading = _BillUnloading
        End Get
        Set(ByVal value As String)
            _BillUnloading = value
        End Set
    End Property
    Public Property ReceiptUnloading() As Boolean
        Get
            ReceiptUnloading = _ReceiptUnloading
        End Get
        Set(ByVal value As Boolean)
            _ReceiptUnloading = value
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
    Public Property Billloading() As String
        Get
            Billloading = _Billloading
        End Get
        Set(ByVal value As String)
            _Billloading = value
        End Set
    End Property
    Public Property ReceiptLoading() As Boolean
        Get
            ReceiptLoading = _Receiptloading
        End Get
        Set(ByVal value As Boolean)
            _Receiptloading = value
        End Set
    End Property
    Public Property ParkingPrice() As Decimal
        Get
            ParkingPrice = _ParkingPrice
        End Get
        Set(ByVal value As Decimal)
            _ParkingPrice = value
        End Set
    End Property
    Public Property BillParking() As String
        Get
            BillParking = _BillParking
        End Get
        Set(ByVal value As String)
            _BillParking = value
        End Set
    End Property
    Public Property ReceiptParking() As Boolean
        Get
            ReceiptParking = _Receiptloading
        End Get
        Set(ByVal value As Boolean)
            _ReceiptParking = value
        End Set
    End Property
    Public Property RepairPrice() As Decimal
        Get
            RepairPrice = _RepairPrice
        End Get
        Set(ByVal value As Decimal)
            _RepairPrice = value
        End Set
    End Property
    Public Property BillRepair() As String
        Get
            BillRepair = _BillRepair
        End Get
        Set(ByVal value As String)
            _BillRepair = value
        End Set
    End Property
    Public Property ReceiptRepair() As Boolean
        Get
            ReceiptRepair = _ReceiptRepair
        End Get
        Set(ByVal value As Boolean)
            _ReceiptRepair = value
        End Set
    End Property
    Public Property AdmPrice() As Decimal
        Get
            AdmPrice = _AdmPrice
        End Get
        Set(ByVal value As Decimal)
            _AdmPrice = value
        End Set
    End Property
    Public Property BillAdm() As String
        Get
            BillAdm = _BillAdm
        End Get
        Set(ByVal value As String)
            _BillAdm = value
        End Set
    End Property
    Public Property ReceiptAdm() As Boolean
        Get
            ReceiptAdm = _ReceiptAdm
        End Get
        Set(ByVal value As Boolean)
            _ReceiptAdm = value
        End Set
    End Property
    Public Property TitipanPrice() As Decimal
        Get
            TitipanPrice = _TitipanPrice
        End Get
        Set(ByVal value As Decimal)
            _TitipanPrice = value
        End Set
    End Property
    Public Property BillTitipan() As String
        Get
            BillTitipan = _BillTitipan
        End Get
        Set(ByVal value As String)
            _BillTitipan = value
        End Set
    End Property
    Public Property ReceiptTitipan() As Boolean
        Get
            ReceiptTitipan = _ReceiptTitipan
        End Get
        Set(ByVal value As Boolean)
            _ReceiptTitipan = value
        End Set
    End Property
    Public Property SSLPrice() As Decimal
        Get
            SSLPrice = _SSLPrice
        End Get
        Set(ByVal value As Decimal)
            _SSLPrice = value
        End Set
    End Property
    Public Property BillSSL() As String
        Get
            BillSSL = _BillSSL
        End Get
        Set(ByVal value As String)
            _BillSSL = value
        End Set
    End Property
    Public Property ReceiptSSL() As Boolean
        Get
            ReceiptSSL = _ReceiptSSL
        End Get
        Set(ByVal value As Boolean)
            _ReceiptSSL = value
        End Set
    End Property
    Public Property EscorterdPrice() As Decimal
        Get
            EscorterdPrice = _EscorterdPrice
        End Get
        Set(ByVal value As Decimal)
            _EscorterdPrice = value
        End Set
    End Property
    Public Property BillEscorterd() As String
        Get
            BillEscorterd = _BillEscorterd
        End Get
        Set(ByVal value As String)
            _BillEscorterd = value
        End Set
    End Property
    Public Property ReceiptEscorterd() As Boolean
        Get
            ReceiptEscorterd = _ReceiptEscorterd
        End Get
        Set(ByVal value As Boolean)
            _ReceiptEscorterd = value
        End Set
    End Property
    Public Property EmptyPrice() As Decimal
        Get
            EmptyPrice = _EmptyPrice
        End Get
        Set(ByVal value As Decimal)
            _EmptyPrice = value
        End Set
    End Property
    Public Property BillEmpty() As String
        Get
            BillEmpty = _BillEmpty
        End Get
        Set(ByVal value As String)
            _BillEmpty = value
        End Set
    End Property
    Public Property ReceiptEmpty() As Boolean
        Get
            ReceiptEmpty = _ReceiptEmpty
        End Get
        Set(ByVal value As Boolean)
            _ReceiptEmpty = value
        End Set
    End Property
    Public Property DemurragePrice() As Decimal
        Get
            DemurragePrice = _DemurragePrice
        End Get
        Set(ByVal value As Decimal)
            _DemurragePrice = value
        End Set
    End Property
    Public Property BillDemurrage() As String
        Get
            BillDemurrage = _BillDemurrage
        End Get
        Set(ByVal value As String)
            _BillDemurrage = value
        End Set
    End Property
    Public Property ReceiptDemurrage() As Boolean
        Get
            ReceiptDemurrage = _ReceiptDemurrage
        End Get
        Set(ByVal value As Boolean)
            _ReceiptDemurrage = value
        End Set
    End Property
    Public Property TarpaulinPrice() As Decimal
        Get
            TarpaulinPrice = _TarpaulinPrice
        End Get
        Set(ByVal value As Decimal)
            _TarpaulinPrice = value
        End Set
    End Property
    Public Property BillTarpaulin() As String
        Get
            BillTarpaulin = _BillTarpaulin
        End Get
        Set(ByVal value As String)
            _BillTarpaulin = value
        End Set
    End Property
    Public Property ReceiptTarpaulin() As Boolean
        Get
            ReceiptTarpaulin = _ReceiptTarpaulin
        End Get
        Set(ByVal value As Boolean)
            _ReceiptTarpaulin = value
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
    Public Property GoodsDeliveryNote() As Boolean
        Get
            GoodsDeliveryNote = _GoodsDeliveryNote
        End Get
        Set(ByVal value As Boolean)
            _GoodsDeliveryNote = value
        End Set
    End Property
    Public Property SP2() As Boolean
        Get
            SP2 = _SP2
        End Get
        Set(ByVal value As Boolean)
            _SP2 = value
        End Set
    End Property
    Public Property SPPB() As Boolean
        Get
            SPPB = _SPPB
        End Get
        Set(ByVal value As Boolean)
            _SPPB = value
        End Set
    End Property
    Public Property isKwitansi() As Boolean
        Get
            isKwitansi = _isKwitansi
        End Get
        Set(ByVal value As Boolean)
            _isKwitansi = value
        End Set
    End Property
    Public Property isReadyBill() As Boolean
        Get
            isReadyBill = _isReadyBill
        End Get
        Set(ByVal value As Boolean)
            _isReadyBill = value
        End Set
    End Property
    Public Property BillOption() As String
        Get
            BillOption = _BillOption
        End Get
        Set(ByVal value As String)
            _BillOption = value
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
    Public Property FkFinishingTruckingCoil() As Int64
        Get
            FkFinishingTruckingCoil = _FkFinishingTruckingCoil
        End Get
        Set(ByVal value As Int64)
            _FkFinishingTruckingCoil = value
        End Set
    End Property
    Public Property TransactionName() As String
        Get
            TransactionName = _TransactionName
        End Get
        Set(ByVal value As String)
            _TransactionName = value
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
    Public Property Bill() As String
        Get
            Bill = _Bill
        End Get
        Set(ByVal value As String)
            _Bill = value
        End Set
    End Property
    Public Property Receipt() As Boolean
        Get
            Receipt = _Receipt
        End Get
        Set(ByVal value As Boolean)
            _Receipt = value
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
    Public Function RetrieveFinishingTruckingCoil(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_RetrieveAll @StartDate, @FinishDate"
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
    Public Function RetrieveAdminFinishingTruckingCoil(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingAdminTruckingCoil_RetrieveAll @StartDate, @FinishDate"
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

    Public Function RetrieveFinishingTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_OrderTruckingCoil")) Then _FkOrderTruckingCoil = SqlDr("Fk_OrderTruckingCoil")
                If Not IsDBNull(SqlDr("Container_No")) Then _ContainerNo = SqlDr("Container_No")
                If Not IsDBNull(SqlDr("Date_Return")) Then _DateReturn = SqlDr("Date_Return")
                If Not IsDBNull(SqlDr("LiftOnOff")) Then _LiftOnOff = SqlDr("LiftOnOff")
                If Not IsDBNull(SqlDr("Bill_LiftOnOff")) Then _BillLiftOnOff = SqlDr("Bill_LiftOnOff")
                If Not IsDBNull(SqlDr("Receipt_LiftOnOff")) Then _ReceiptLiftOnOff = SqlDr("Receipt_LiftOnOff")

                If Not IsDBNull(SqlDr("Unloading_Price")) Then _UnloadingPrice = SqlDr("Unloading_Price")
                If Not IsDBNull(SqlDr("Bill_Unloading")) Then _BillUnloading = SqlDr("Bill_Unloading")
                If Not IsDBNull(SqlDr("Receipt_Unloading")) Then _ReceiptUnloading = SqlDr("Receipt_Unloading")

                If Not IsDBNull(SqlDr("Loading_Price")) Then _LoadingPrice = SqlDr("Loading_Price")
                If Not IsDBNull(SqlDr("Bill_Loading")) Then _BillLoading = SqlDr("Bill_Loading")
                If Not IsDBNull(SqlDr("Receipt_Loading")) Then _ReceiptLoading = SqlDr("Receipt_Loading")

                If Not IsDBNull(SqlDr("Parking_Price")) Then _ParkingPrice = SqlDr("Parking_Price")
                If Not IsDBNull(SqlDr("Bill_Parking")) Then _BillParking = SqlDr("Bill_Parking")
                If Not IsDBNull(SqlDr("Receipt_Parking")) Then _ReceiptParking = SqlDr("Receipt_Parking")

                If Not IsDBNull(SqlDr("Repair_Price")) Then _RepairPrice = SqlDr("Repair_Price")
                If Not IsDBNull(SqlDr("Bill_Repair")) Then _BillRepair = SqlDr("Bill_Repair")
                If Not IsDBNull(SqlDr("Receipt_Repair")) Then _ReceiptRepair = SqlDr("Receipt_Repair")

                If Not IsDBNull(SqlDr("Adm_Price")) Then _AdmPrice = SqlDr("Adm_Price")
                If Not IsDBNull(SqlDr("Bill_Adm")) Then _BillAdm = SqlDr("Bill_Adm")
                If Not IsDBNull(SqlDr("Receipt_Adm")) Then _ReceiptAdm = SqlDr("Receipt_Adm")

                If Not IsDBNull(SqlDr("Titipan_Price")) Then _TitipanPrice = SqlDr("Titipan_Price")
                If Not IsDBNull(SqlDr("Bill_Titipan")) Then _BillTitipan = SqlDr("Bill_Titipan")
                If Not IsDBNull(SqlDr("Receipt_Titipan")) Then _ReceiptTitipan = SqlDr("Receipt_Titipan")

                If Not IsDBNull(SqlDr("SSL_Price")) Then _SSLPrice = SqlDr("SSL_Price")
                If Not IsDBNull(SqlDr("Bill_SSL")) Then _BillSSL = SqlDr("Bill_SSL")
                If Not IsDBNull(SqlDr("Receipt_SSL")) Then _ReceiptSSL = SqlDr("Receipt_SSL")

                If Not IsDBNull(SqlDr("Escorterd_Price")) Then _EscorterdPrice = SqlDr("Escorterd_Price")
                If Not IsDBNull(SqlDr("Bill_Escorterd")) Then _BillEscorterd = SqlDr("Bill_Escorterd")
                If Not IsDBNull(SqlDr("Receipt_Escorterd")) Then _ReceiptEscorterd = SqlDr("Receipt_Escorterd")

                If Not IsDBNull(SqlDr("Empity_Price")) Then _EmptyPrice = SqlDr("Empity_Price")
                If Not IsDBNull(SqlDr("Bill_Empity")) Then _BillEmpty = SqlDr("Bill_Empity")
                If Not IsDBNull(SqlDr("Receipt_Empity")) Then _ReceiptEmpty = SqlDr("Receipt_Empity")

                If Not IsDBNull(SqlDr("Demurrage_Price")) Then _DemurragePrice = SqlDr("Demurrage_Price")
                If Not IsDBNull(SqlDr("Bill_Demurrage")) Then _BillDemurrage = SqlDr("Bill_Demurrage")
                If Not IsDBNull(SqlDr("Receipt_Demurage")) Then _ReceiptDemurrage = SqlDr("Receipt_Demurage")

                If Not IsDBNull(SqlDr("Tarpaulin_Price")) Then _TarpaulinPrice = SqlDr("Tarpaulin_Price")
                If Not IsDBNull(SqlDr("Bill_Tarpaulin")) Then _BillTarpaulin = SqlDr("Bill_Tarpaulin")
                If Not IsDBNull(SqlDr("Receipt_Tarpaulin")) Then _ReceiptTarpaulin = SqlDr("Receipt_Tarpaulin")

                If Not IsDBNull(SqlDr("Total_Price")) Then _TotalPrice = SqlDr("Total_Price")
                If Not IsDBNull(SqlDr("GoodsDeliveryNote")) Then _GoodsDeliveryNote = SqlDr("GoodsDeliveryNote")
                If Not IsDBNull(SqlDr("SP2")) Then _SP2 = SqlDr("SP2")
                If Not IsDBNull(SqlDr("SPPB")) Then _SPPB = SqlDr("SPPB")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveFinishingTruckingCoilByFk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Fk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_RetrieveByFk @Fk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_FinishingTruckingCoil")) Then _Pk = SqlDr("Pk_FinishingTruckingCoil")
                If Not IsDBNull(SqlDr("Fk_OrderTruckingCoil")) Then _FkOrderTruckingCoil = SqlDr("Fk_OrderTruckingCoil")
                If Not IsDBNull(SqlDr("Container_No")) Then _ContainerNo = SqlDr("Container_No")
                If Not IsDBNull(SqlDr("Date_Return")) Then _DateReturn = SqlDr("Date_Return")
                If Not IsDBNull(SqlDr("LiftOnOff")) Then _LiftOnOff = SqlDr("LiftOnOff")
                If Not IsDBNull(SqlDr("Bill_LiftOnOff")) Then _BillLiftOnOff = SqlDr("Bill_LiftOnOff")
                If Not IsDBNull(SqlDr("Receipt_LiftOnOff")) Then _ReceiptLiftOnOff = SqlDr("Receipt_LiftOnOff")

                If Not IsDBNull(SqlDr("Unloading_Price")) Then _UnloadingPrice = SqlDr("Unloading_Price")
                If Not IsDBNull(SqlDr("Bill_Unloading")) Then _BillUnloading = SqlDr("Bill_Unloading")
                If Not IsDBNull(SqlDr("Receipt_Unloading")) Then _ReceiptUnloading = SqlDr("Receipt_Unloading")

                If Not IsDBNull(SqlDr("Loading_Price")) Then _LoadingPrice = SqlDr("Loading_Price")
                If Not IsDBNull(SqlDr("Bill_Loading")) Then _BillLoading = SqlDr("Bill_Loading")
                If Not IsDBNull(SqlDr("Receipt_Loading")) Then _ReceiptLoading = SqlDr("Receipt_Loading")

                If Not IsDBNull(SqlDr("Parking_Price")) Then _ParkingPrice = SqlDr("Parking_Price")
                If Not IsDBNull(SqlDr("Bill_Parking")) Then _BillParking = SqlDr("Bill_Parking")
                If Not IsDBNull(SqlDr("Receipt_Parking")) Then _ReceiptParking = SqlDr("Receipt_Parking")

                If Not IsDBNull(SqlDr("Repair_Price")) Then _RepairPrice = SqlDr("Repair_Price")
                If Not IsDBNull(SqlDr("Bill_Repair")) Then _BillRepair = SqlDr("Bill_Repair")
                If Not IsDBNull(SqlDr("Receipt_Repair")) Then _ReceiptRepair = SqlDr("Receipt_Repair")

                If Not IsDBNull(SqlDr("Adm_Price")) Then _AdmPrice = SqlDr("Adm_Price")
                If Not IsDBNull(SqlDr("Bill_Adm")) Then _BillAdm = SqlDr("Bill_Adm")
                If Not IsDBNull(SqlDr("Receipt_Adm")) Then _ReceiptAdm = SqlDr("Receipt_Adm")

                If Not IsDBNull(SqlDr("Titipan_Price")) Then _TitipanPrice = SqlDr("Titipan_Price")
                If Not IsDBNull(SqlDr("Bill_Titipan")) Then _BillTitipan = SqlDr("Bill_Titipan")
                If Not IsDBNull(SqlDr("Receipt_Titipan")) Then _ReceiptTitipan = SqlDr("Receipt_Titipan")

                If Not IsDBNull(SqlDr("SSL_Price")) Then _SSLPrice = SqlDr("SSL_Price")
                If Not IsDBNull(SqlDr("Bill_SSL")) Then _BillSSL = SqlDr("Bill_SSL")
                If Not IsDBNull(SqlDr("Receipt_SSL")) Then _ReceiptSSL = SqlDr("Receipt_SSL")

                If Not IsDBNull(SqlDr("Escorterd_Price")) Then _EscorterdPrice = SqlDr("Escorterd_Price")
                If Not IsDBNull(SqlDr("Bill_SSL")) Then _BillSSL = SqlDr("Bill_SSL")
                If Not IsDBNull(SqlDr("Receipt_SSL")) Then _ReceiptSSL = SqlDr("Receipt_SSL")

                If Not IsDBNull(SqlDr("Empty_Price")) Then _EmptyPrice = SqlDr("Empty_Price")
                If Not IsDBNull(SqlDr("Bill_SSL")) Then _BillSSL = SqlDr("Bill_SSL")
                If Not IsDBNull(SqlDr("Receipt_SSL")) Then _ReceiptSSL = SqlDr("Receipt_SSL")

                If Not IsDBNull(SqlDr("Demurrage_Price")) Then _DemurragePrice = SqlDr("Demurrage_Price")
                If Not IsDBNull(SqlDr("Bill_Demurrage")) Then _BillDemurrage = SqlDr("Bill_Demurrage")
                If Not IsDBNull(SqlDr("Receipt_Demurrage")) Then _ReceiptDemurrage = SqlDr("Receipt_Demurrage")

                If Not IsDBNull(SqlDr("Tarpaulin_Price")) Then _TarpaulinPrice = SqlDr("Tarpaulin_Price")
                If Not IsDBNull(SqlDr("Bill_Tarpaulin")) Then _BillTarpaulin = SqlDr("Bill_Tarpaulin")
                If Not IsDBNull(SqlDr("Receipt_Tarpaulin")) Then _ReceiptTarpaulin = SqlDr("Receipt_Tarpaulin")

                If Not IsDBNull(SqlDr("Total_Price")) Then _TotalPrice = SqlDr("Total_Price")
                If Not IsDBNull(SqlDr("GoodsDeliveryNote")) Then _GoodsDeliveryNote = SqlDr("GoodsDeliveryNote")
                If Not IsDBNull(SqlDr("SP2")) Then _SP2 = SqlDr("SP2")
                If Not IsDBNull(SqlDr("SPPB")) Then _SPPB = SqlDr("SPPB")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveFinishingTruckingCoilDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkFinishingTruckingCoil", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_Detail_RetrieveByPk @FkFinishingTruckingCoil"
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
    Public Function CreateFinishingTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@DateReturn", SqlDbType.DateTime).Value = _DateReturn
            SqlCmd.Parameters.Add("@FkOrderTruckingCoil", SqlDbType.BigInt).Value = _FkOrderTruckingCoil
            SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _ContainerNo

            SqlCmd.Parameters.Add("@LiftOnOff", SqlDbType.Decimal).Value = _LiftOnOff
            SqlCmd.Parameters.Add("@BillLiftOnOff", SqlDbType.VarChar, 25).Value = _BillLiftOnOff
            SqlCmd.Parameters.Add("@ReceiptLiftOnOff", SqlDbType.Bit).Value = _ReceiptLiftOnOff

            SqlCmd.Parameters.Add("@UnloadingPrice", SqlDbType.Decimal).Value = _UnloadingPrice
            SqlCmd.Parameters.Add("@BillUnloading", SqlDbType.VarChar, 25).Value = _BillUnloading
            SqlCmd.Parameters.Add("@ReceiptUnloading", SqlDbType.Bit).Value = _ReceiptUnloading

            SqlCmd.Parameters.Add("@LoadingPrice", SqlDbType.Decimal).Value = _LoadingPrice
            SqlCmd.Parameters.Add("@BillLoading", SqlDbType.VarChar, 25).Value = _BillLoading
            SqlCmd.Parameters.Add("@ReceiptLoading", SqlDbType.Bit).Value = _ReceiptLoading

            SqlCmd.Parameters.Add("@ParkingPrice", SqlDbType.Decimal).Value = _ParkingPrice
            SqlCmd.Parameters.Add("@BillParking", SqlDbType.VarChar, 25).Value = _BillParking
            SqlCmd.Parameters.Add("@ReceiptParking", SqlDbType.Bit).Value = _ReceiptParking

            SqlCmd.Parameters.Add("@RepairPrice", SqlDbType.Decimal).Value = _RepairPrice
            SqlCmd.Parameters.Add("@BillRepair", SqlDbType.VarChar, 25).Value = _BillRepair
            SqlCmd.Parameters.Add("@ReceiptRepair", SqlDbType.Bit).Value = _ReceiptRepair

            SqlCmd.Parameters.Add("@AdmPrice", SqlDbType.Decimal).Value = _AdmPrice
            SqlCmd.Parameters.Add("@BillAdm", SqlDbType.VarChar, 25).Value = _BillAdm
            SqlCmd.Parameters.Add("@ReceiptAdm", SqlDbType.Bit).Value = _ReceiptAdm

            SqlCmd.Parameters.Add("@TitipanPrice", SqlDbType.Decimal).Value = _TitipanPrice
            SqlCmd.Parameters.Add("@BillTitipan", SqlDbType.VarChar, 25).Value = _BillTitipan
            SqlCmd.Parameters.Add("@ReceiptTitipan", SqlDbType.Bit).Value = _ReceiptTitipan

            SqlCmd.Parameters.Add("@SSLPrice", SqlDbType.Decimal).Value = _SSLPrice
            SqlCmd.Parameters.Add("@BillSSL", SqlDbType.VarChar, 25).Value = _BillSSL
            SqlCmd.Parameters.Add("@ReceiptSSL", SqlDbType.Bit).Value = _ReceiptSSL

            SqlCmd.Parameters.Add("@EscorterdPrice", SqlDbType.Decimal).Value = _EscorterdPrice
            SqlCmd.Parameters.Add("@BillEscorterd", SqlDbType.VarChar, 25).Value = _BillEscorterd
            SqlCmd.Parameters.Add("@ReceiptEscorterd", SqlDbType.Bit).Value = _ReceiptEscorterd

            SqlCmd.Parameters.Add("@EmpityPrice", SqlDbType.Decimal).Value = _EmptyPrice
            SqlCmd.Parameters.Add("@BillEmpity", SqlDbType.VarChar, 25).Value = _BillEmpty
            SqlCmd.Parameters.Add("@ReceiptEmpity", SqlDbType.Bit).Value = _ReceiptEmpty

            SqlCmd.Parameters.Add("@DemurragePrice", SqlDbType.Decimal).Value = _DemurragePrice
            SqlCmd.Parameters.Add("@BillDemurrage", SqlDbType.VarChar, 25).Value = _BillDemurrage
            SqlCmd.Parameters.Add("@ReceiptDemurrage", SqlDbType.Bit).Value = _ReceiptDemurrage

            SqlCmd.Parameters.Add("@TarpaulinPrice", SqlDbType.Decimal).Value = _TarpaulinPrice
            SqlCmd.Parameters.Add("@BillTarpaulin", SqlDbType.VarChar, 25).Value = _BillTarpaulin
            SqlCmd.Parameters.Add("@ReceiptTarpaulin", SqlDbType.Bit).Value = _ReceiptTarpaulin

            SqlCmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = _TotalPrice

            SqlCmd.Parameters.Add("@GoodsDeliveryNote", SqlDbType.Bit).Value = _GoodsDeliveryNote
            SqlCmd.Parameters.Add("@SP2", SqlDbType.Bit).Value = _SP2
            SqlCmd.Parameters.Add("@SPPB", SqlDbType.Bit).Value = _SPPB

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_Insert @FkOrderTruckingCoil, @ContainerNo, @DateReturn, @LiftOnOff, @BillLiftOnOff, @ReceiptLiftOnOff, @UnloadingPrice, @BillUnloading, @ReceiptUnloading,
                                @LoadingPrice, @BillLoading, @ReceiptLoading, @ParkingPrice, @BillParking, @ReceiptParking, @RepairPrice, @BillRepair, @ReceiptRepair, @AdmPrice, @BillAdm, @ReceiptAdm, @TitipanPrice, @BillTitipan, @ReceiptTitipan,
                                @SSLPrice, @BillSSL, @ReceiptSSL, @EscorterdPrice, @BillEscorterd, @ReceiptEscorterd, @EmpityPrice, @BillEmpity, @ReceiptEmpity, @DemurragePrice, @BillDemurrage, @ReceiptDemurrage, @TarpaulinPrice, @BillTarpaulin, @ReceiptTarpaulin,
                                @TotalPrice, @GoodsDeliveryNote, @SP2, @SPPB, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Name").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkFinishingTruckingCoil", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@TransactionName", SqlDbType.VarChar, 100).Value = _dtDetail.Rows(i).Item("Name").ToString
                        SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Price").ToString
                        SqlCmd.Parameters.Add("@Bill", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("Bill").ToString
                        SqlCmd.Parameters.Add("@Receipt", SqlDbType.Bit).Value = CBool(_dtDetail.Rows(i).Item("Receipt").ToString)
                        SqlCmd.Parameters.Add("@isOther", SqlDbType.Bit).Value = CBool(_dtDetail.Rows(i).Item("isOther").ToString)

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "FinishingTruckingCoil_Detail_Insert @FkFinishingTruckingCoil, @TransactionName, @Price, @Bill, @Receipt, @isOther"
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
    Public Function EditFinishingTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@DateReturn", SqlDbType.DateTime).Value = _DateReturn
            SqlCmd.Parameters.Add("@FkOrderTruckingCoil", SqlDbType.BigInt).Value = _FkOrderTruckingCoil
            SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _ContainerNo


            SqlCmd.Parameters.Add("@LiftOnOff", SqlDbType.Decimal).Value = _LiftOnOff
            SqlCmd.Parameters.Add("@BillLiftOnOff", SqlDbType.VarChar, 25).Value = _BillLiftOnOff
            SqlCmd.Parameters.Add("@ReceiptLiftOnOff", SqlDbType.Bit).Value = _ReceiptLiftOnOff

            SqlCmd.Parameters.Add("@UnloadingPrice", SqlDbType.Decimal).Value = _UnloadingPrice
            SqlCmd.Parameters.Add("@BillUnloading", SqlDbType.VarChar, 25).Value = _BillUnloading
            SqlCmd.Parameters.Add("@ReceiptUnloading", SqlDbType.Bit).Value = _ReceiptUnloading

            SqlCmd.Parameters.Add("@LoadingPrice", SqlDbType.Decimal).Value = _LoadingPrice
            SqlCmd.Parameters.Add("@BillLoading", SqlDbType.VarChar, 25).Value = _BillLoading
            SqlCmd.Parameters.Add("@ReceiptLoading", SqlDbType.Bit).Value = _ReceiptLoading

            SqlCmd.Parameters.Add("@ParkingPrice", SqlDbType.Decimal).Value = _ParkingPrice
            SqlCmd.Parameters.Add("@BillParking", SqlDbType.VarChar, 25).Value = _BillParking
            SqlCmd.Parameters.Add("@ReceiptParking", SqlDbType.Bit).Value = _ReceiptParking

            SqlCmd.Parameters.Add("@RepairPrice", SqlDbType.Decimal).Value = _RepairPrice
            SqlCmd.Parameters.Add("@BillRepair", SqlDbType.VarChar, 25).Value = _BillRepair
            SqlCmd.Parameters.Add("@ReceiptRepair", SqlDbType.Bit).Value = _ReceiptRepair

            SqlCmd.Parameters.Add("@AdmPrice", SqlDbType.Decimal).Value = _AdmPrice
            SqlCmd.Parameters.Add("@BillAdm", SqlDbType.VarChar, 25).Value = _BillAdm
            SqlCmd.Parameters.Add("@ReceiptAdm", SqlDbType.Bit).Value = _ReceiptAdm

            SqlCmd.Parameters.Add("@TitipanPrice", SqlDbType.Decimal).Value = _TitipanPrice
            SqlCmd.Parameters.Add("@BillTitipan", SqlDbType.VarChar, 25).Value = _BillTitipan
            SqlCmd.Parameters.Add("@ReceiptTitipan", SqlDbType.Bit).Value = _ReceiptTitipan

            SqlCmd.Parameters.Add("@SSLPrice", SqlDbType.Decimal).Value = _SSLPrice
            SqlCmd.Parameters.Add("@BillSSL", SqlDbType.VarChar, 25).Value = _BillSSL
            SqlCmd.Parameters.Add("@ReceiptSSL", SqlDbType.Bit).Value = _ReceiptSSL

            SqlCmd.Parameters.Add("@EscorterdPrice", SqlDbType.Decimal).Value = _EscorterdPrice
            SqlCmd.Parameters.Add("@BillEscorterd", SqlDbType.VarChar, 25).Value = _BillEscorterd
            SqlCmd.Parameters.Add("@ReceiptEscorterd", SqlDbType.Bit).Value = _ReceiptEscorterd

            SqlCmd.Parameters.Add("@EmpityPrice", SqlDbType.Decimal).Value = _EmptyPrice
            SqlCmd.Parameters.Add("@BillEmpity", SqlDbType.VarChar, 25).Value = _BillEmpty
            SqlCmd.Parameters.Add("@ReceiptEmpity", SqlDbType.Bit).Value = _ReceiptEmpty

            SqlCmd.Parameters.Add("@DemurragePrice", SqlDbType.Decimal).Value = _DemurragePrice
            SqlCmd.Parameters.Add("@BillDemurrage", SqlDbType.VarChar, 25).Value = _BillDemurrage
            SqlCmd.Parameters.Add("@ReceiptDemurrage", SqlDbType.Bit).Value = _ReceiptDemurrage

            SqlCmd.Parameters.Add("@TarpaulinPrice", SqlDbType.Decimal).Value = _TarpaulinPrice
            SqlCmd.Parameters.Add("@BillTarpaulin", SqlDbType.VarChar, 25).Value = _BillTarpaulin
            SqlCmd.Parameters.Add("@ReceiptTarpaulin", SqlDbType.Bit).Value = _ReceiptTarpaulin

            SqlCmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = _TotalPrice
            SqlCmd.Parameters.Add("@GoodsDeliveryNote", SqlDbType.Bit).Value = _GoodsDeliveryNote
            SqlCmd.Parameters.Add("@SP2", SqlDbType.Bit).Value = _SP2
            SqlCmd.Parameters.Add("@SPPB", SqlDbType.Bit).Value = _SPPB

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_Edit @Pk, @FkOrderTruckingCoil, @ContainerNo, @DateReturn, @LiftOnOff, @BillLiftOnOff, @ReceiptLiftOnOff, @UnloadingPrice, @BillUnloading, @ReceiptUnloading,
                                @LoadingPrice, @BillLoading, @ReceiptLoading, @ParkingPrice, @BillParking, @ReceiptParking, @RepairPrice, @BillRepair, @ReceiptRepair, @AdmPrice, @BillAdm, @ReceiptAdm, @TitipanPrice, @BillTitipan, @ReceiptTitipan,
                                @SSLPrice, @BillSSL, @ReceiptSSL, @EscorterdPrice, @BillEscorterd, @ReceiptEscorterd, @EmpityPrice, @BillEmpity, @ReceiptEmpity, @DemurragePrice, @BillDemurrage, @ReceiptDemurrage, @TarpaulinPrice, @BillTarpaulin, @ReceiptTarpaulin,
                                @TotalPrice, @GoodsDeliveryNote, @SP2, @SPPB, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Name").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkFinishingTruckingCoil", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@TransactionName", SqlDbType.VarChar, 100).Value = _dtDetail.Rows(i).Item("Name").ToString
                        SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Price").ToString
                        SqlCmd.Parameters.Add("@Bill", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("Bill").ToString
                        SqlCmd.Parameters.Add("@Receipt", SqlDbType.Bit).Value = CBool(_dtDetail.Rows(i).Item("Receipt").ToString)
                        SqlCmd.Parameters.Add("@isOther", SqlDbType.Bit).Value = CBool(_dtDetail.Rows(i).Item("isOther").ToString)

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "FinishingTruckingCoil_Detail_Insert @FkFinishingTruckingCoil, @TransactionName, @Price, @Bill, @Receipt, @isOther"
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
    Public Function RemoveFinishingTruckingCoil(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "FinishingTruckingCoil_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
