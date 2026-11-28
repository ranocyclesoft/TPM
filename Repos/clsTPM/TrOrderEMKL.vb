Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrOrderEMKL
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _DateOrderDocument As DateTime
    Dim _FkCustomerFrom As Int64
    Dim _NameCustomerPartners As String
    Dim _FkShip As Int64
    Dim _FkCustomerTo As Int64
    Dim _Track As String
    Dim _DateReceivedDocument As DateTime
    Dim _ETAShip As DateTime
    Dim _DateMessangerReport As DateTime
    Dim _FkEmployee As Int64
    Dim _TypeContainer As String
    Dim _AJUNo As String
    Dim _FkItemGoods As Int64
    Dim _BLNo As String
    Dim _InvoiceNo As String
    Dim _SPPB As String
    Dim _SPBL As String
    Dim _SPJM As String
    Dim _TotalTruckingPrice As Decimal
    Dim _TotalTruckingEMKLPrice As Decimal
    Dim _TotalCustomEMKLPrice As Decimal
    Dim _TotalBehandleEMKLPrice As Decimal
    Dim _Status As String
    Dim _COO As String
    Dim _isPIB As Boolean

    Dim _Description As String

    Dim _TaxInvoiceNo As String
    Dim _DateReceivedDoc As DateTime
    Dim _DateComplated As DateTime
    Dim _DateReportDO As DateTime
    Dim _Location As String
    Dim _BeacukaiStaff As Int64
    Dim _isDASI As Boolean
    Dim _isTaxInvoice As Boolean
    Dim _isInvoicePaidDO As Boolean

    Dim _VADO As String
    Dim _FileCOO As String
    Dim _FileDO As String
    Dim _FileTILA As String
    Dim _VABilling As String
    Dim _isCompleted As Boolean

    Dim _dtDetail As DataTable
    Dim _PkOrderContainer As Int64
    Dim _FkDestination As Int64
    Dim _Type As String
    Dim _Size As String
    Dim _ContainerNo As String
    Dim _TruckingPrice As Decimal
    Dim _TruckingEMKLPrice As Decimal
    Dim _CustomEMKLPrice As Decimal
    Dim _BehandleEMKLPrice As Decimal
    Dim _Volume As Decimal
    Dim _Uom As String
    Dim _FkVendor As Int64

    Dim _CodeStatus As String
    Dim _NameStatus As String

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

    Public Property DateOrderDocument() As DateTime
        Get
            DateOrderDocument = _DateOrderDocument
        End Get
        Set(ByVal value As DateTime)
            _DateOrderDocument = value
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
    Public Property NameCustomerPartners() As String
        Get
            NameCustomerPartners = _NameCustomerPartners
        End Get
        Set(ByVal value As String)
            _NameCustomerPartners = value
        End Set
    End Property
    Public Property FkShip() As Int64
        Get
            FkShip = _FkShip
        End Get
        Set(ByVal value As Int64)
            _FkShip = value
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
    Public Property Track() As String
        Get
            Track = _Track
        End Get
        Set(ByVal value As String)
            _Track = value
        End Set
    End Property
    Public Property DateReceivedDocument() As DateTime
        Get
            DateReceivedDocument = _DateReceivedDocument
        End Get
        Set(ByVal value As DateTime)
            _DateReceivedDocument = value
        End Set
    End Property
    Public Property ETAShip() As DateTime
        Get
            ETAShip = _ETAShip
        End Get
        Set(ByVal value As DateTime)
            _ETAShip = value
        End Set
    End Property
    Public Property DateMessangerReport() As DateTime
        Get
            DateMessangerReport = _DateMessangerReport
        End Get
        Set(ByVal value As DateTime)
            _DateMessangerReport = value
        End Set
    End Property
    Public Property FkEmployee() As Decimal
        Get
            FkEmployee = _FkEmployee
        End Get
        Set(ByVal value As Decimal)
            _FkEmployee = value
        End Set
    End Property
    Public Property TypeContainer() As String
        Get
            TypeContainer = _TypeContainer
        End Get
        Set(ByVal value As String)
            _TypeContainer = value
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
    Public Property FkItemGoods() As Int64
        Get
            FkItemGoods = _FkItemGoods
        End Get
        Set(ByVal value As Int64)
            _FkItemGoods = value
        End Set
    End Property
    Public Property BLNo() As String
        Get
            BLNo = _BLNo
        End Get
        Set(ByVal value As String)
            _BLNo = value
        End Set
    End Property
    Public Property InvoiceNo() As String
        Get
            InvoiceNo = _InvoiceNo
        End Get
        Set(ByVal value As String)
            _InvoiceNo = value
        End Set
    End Property
    Public Property SPPB() As String
        Get
            SPPB = _SPPB
        End Get
        Set(ByVal value As String)
            _SPPB = value
        End Set
    End Property
    Public Property SPBL() As String
        Get
            SPBL = _SPBL
        End Get
        Set(ByVal value As String)
            _SPBL = value
        End Set
    End Property
    Public Property SPJM() As String
        Get
            SPJM = _SPJM
        End Get
        Set(ByVal value As String)
            _SPJM = value
        End Set
    End Property
    Public Property TotalTruckingPrice() As Decimal
        Get
            TotalTruckingPrice = _TotalTruckingPrice
        End Get
        Set(ByVal value As Decimal)
            _TotalTruckingPrice = value
        End Set
    End Property
    Public Property TotalTruckingEMKLPrice() As Decimal
        Get
            TotalTruckingEMKLPrice = _TotalTruckingEMKLPrice
        End Get
        Set(ByVal value As Decimal)
            _TotalTruckingEMKLPrice = value
        End Set
    End Property
    Public Property TotalCustomEMKLPrice() As Decimal
        Get
            TotalCustomEMKLPrice = _TotalCustomEMKLPrice
        End Get
        Set(ByVal value As Decimal)
            _TotalCustomEMKLPrice = value
        End Set
    End Property
    Public Property TotalBehandleEMKLPrice() As Decimal
        Get
            TotalBehandleEMKLPrice = _TotalBehandleEMKLPrice
        End Get
        Set(ByVal value As Decimal)
            _TotalBehandleEMKLPrice = value
        End Set
    End Property
    Public Property Volume() As Decimal
        Get
            Volume = _Volume
        End Get
        Set(ByVal value As Decimal)
            _Volume = value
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

    Public Property VADO() As String
        Get
            VADO = _VADO
        End Get
        Set(ByVal value As String)
            _VADO = value
        End Set
    End Property
    Public Property FileDO() As String
        Get
            FileDO = _FileDO
        End Get
        Set(ByVal value As String)
            _FileDO = value
        End Set
    End Property

    Public Property FileTILA() As String
        Get
            FileTILA = _FileTILA
        End Get
        Set(ByVal value As String)
            _FileTILA = value
        End Set
    End Property
    Public Property VABilling() As String
        Get
            VABilling = _VABilling
        End Get
        Set(ByVal value As String)
            _VABilling = value
        End Set
    End Property
    Public Property FileCOO() As String
        Get
            FileCOO = _FileCOO
        End Get
        Set(ByVal value As String)
            _FileCOO = value
        End Set
    End Property
    Public Property isCompleted() As Boolean
        Get
            isCompleted = _isCompleted
        End Get
        Set(ByVal value As Boolean)
            _isCompleted = value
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

    Public Property COO() As String
        Get
            COO = _COO
        End Get
        Set(ByVal value As String)
            _COO = value
        End Set
    End Property

    Public Property isPIB() As Boolean
        Get
            isPIB = _isPIB
        End Get
        Set(ByVal value As Boolean)
            _isPIB = value
        End Set
    End Property

    Public Property TaxInvoiceNo() As String
        Get
            TaxInvoiceNo = _TaxInvoiceNo
        End Get
        Set(ByVal value As String)
            _TaxInvoiceNo = value
        End Set
    End Property
    Public Property DateReceivedDoc() As DateTime
        Get
            DateReceivedDoc = _DateReceivedDoc
        End Get
        Set(ByVal value As DateTime)
            _DateReceivedDoc = value
        End Set
    End Property
    Public Property DateComplated() As DateTime
        Get
            DateComplated = _DateComplated
        End Get
        Set(ByVal value As DateTime)
            _DateComplated = value
        End Set
    End Property
    Public Property DateReportDO() As DateTime
        Get
            DateReportDO = _DateReportDO
        End Get
        Set(ByVal value As DateTime)
            _DateReportDO = value
        End Set
    End Property
    Public Property Location() As String
        Get
            Location = _Location
        End Get
        Set(ByVal value As String)
            _Location = value
        End Set
    End Property
    Public Property Uom() As String
        Get
            Uom = _Uom
        End Get
        Set(ByVal value As String)
            _Uom = value
        End Set
    End Property
    Public Property BeacukaiStaff() As Int64
        Get
            BeacukaiStaff = _BeacukaiStaff
        End Get
        Set(ByVal value As Int64)
            _BeacukaiStaff = value
        End Set
    End Property
    Public Property isDASI() As Boolean
        Get
            isDASI = _isDASI
        End Get
        Set(ByVal value As Boolean)
            _isDASI = value
        End Set
    End Property
    Public Property isTaxInvoice() As Boolean
        Get
            isTaxInvoice = _isTaxInvoice
        End Get
        Set(ByVal value As Boolean)
            _isTaxInvoice = value
        End Set
    End Property
    Public Property isInvoicePaidDO() As Boolean
        Get
            isInvoicePaidDO = _isInvoicePaidDO
        End Get
        Set(ByVal value As Boolean)
            _isInvoicePaidDO = value
        End Set
    End Property
    Public Property PkOrderContainer() As Int64
        Get
            PkOrderContainer = _PkOrderContainer
        End Get
        Set(ByVal value As Int64)
            _PkOrderContainer = value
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
    Public Property Type() As String
        Get
            Type = _Type
        End Get
        Set(ByVal value As String)
            _Type = value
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

    Public Property Size() As String
        Get
            Size = _Size
        End Get
        Set(ByVal value As String)
            _Size = value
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
    Public Property TruckingPrice() As Decimal
        Get
            TruckingPrice = _TruckingPrice
        End Get
        Set(ByVal value As Decimal)
            _TruckingPrice = value
        End Set
    End Property
    Public Property TruckingEMKLPrice() As Decimal
        Get
            TruckingEMKLPrice = _TruckingEMKLPrice
        End Get
        Set(ByVal value As Decimal)
            _TruckingEMKLPrice = value
        End Set
    End Property
    Public Property CustomEMKLPrice() As Decimal
        Get
            CustomEMKLPrice = _CustomEMKLPrice
        End Get
        Set(ByVal value As Decimal)
            _CustomEMKLPrice = value
        End Set
    End Property
    Public Property BehandleEMKLPrice() As Decimal
        Get
            BehandleEMKLPrice = _BehandleEMKLPrice
        End Get
        Set(ByVal value As Decimal)
            _BehandleEMKLPrice = value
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
    Public Property dtDetail() As DataTable
        Get
            dtDetail = _dtDetail
        End Get
        Set(ByVal value As DataTable)
            _dtDetail = value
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

    Public Property CodeStatus() As String
        Get
            CodeStatus = _CodeStatus
        End Get
        Set(ByVal value As String)
            _CodeStatus = value
        End Set
    End Property

    Public Property NameStatus() As String
        Get
            NameStatus = _NameStatus
        End Get
        Set(ByVal value As String)
            _NameStatus = value
        End Set
    End Property

#End Region

#Region "Retrieve"
    Public Function RetrieveOrderEMKL(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderEMKL_RetrieveAll @StartDate, @FinishDate"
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

    Public Function RetrieveOrderEMKLDispatcher(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderEMKL_RetrieveAll_Dispatcher"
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

    Public Function RetrieveOrderEMKL(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderEMKL_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_OrderEMKL")) Then _Code = SqlDr("Code_OrderEMKL")
                If Not IsDBNull(SqlDr("Date_OrderDocument")) Then _DateOrderDocument = SqlDr("Date_OrderDocument")
                If Not IsDBNull(SqlDr("Fk_CustomerFrom")) Then _FkCustomerFrom = SqlDr("Fk_CustomerFrom")
                If Not IsDBNull(SqlDr("Name_CustomerPartners")) Then _NameCustomerPartners = SqlDr("Name_CustomerPartners")
                If Not IsDBNull(SqlDr("Fk_Ship")) Then _FkShip = SqlDr("Fk_Ship")

                If Not IsDBNull(SqlDr("Track")) Then _Track = SqlDr("Track")
                If Not IsDBNull(SqlDr("Date_ReceivedDocument")) Then _DateReceivedDocument = SqlDr("Date_ReceivedDocument")
                If Not IsDBNull(SqlDr("ETA_Ship")) Then _ETAShip = SqlDr("ETA_Ship")
                If Not IsDBNull(SqlDr("Date_MessangerReport")) Then _DateMessangerReport = SqlDr("Date_MessangerReport")
                If Not IsDBNull(SqlDr("Fk_Employee")) Then _FkEmployee = SqlDr("Fk_Employee")
                If Not IsDBNull(SqlDr("Type_Container")) Then _TypeContainer = SqlDr("Type_Container")
                If Not IsDBNull(SqlDr("AJU_No")) Then _AJUNo = SqlDr("AJU_No")
                If Not IsDBNull(SqlDr("Fk_Goods")) Then _FkItemGoods = SqlDr("Fk_Goods")
                If Not IsDBNull(SqlDr("BLNo")) Then _BLNo = SqlDr("BLNo")
                If Not IsDBNull(SqlDr("Invoice_No")) Then _InvoiceNo = SqlDr("Invoice_No")
                If Not IsDBNull(SqlDr("SPPB")) Then _SPPB = SqlDr("SPPB")
                If Not IsDBNull(SqlDr("SPBL")) Then _SPBL = SqlDr("SPBL")
                If Not IsDBNull(SqlDr("SPJM")) Then _SPJM = SqlDr("SPJM")
                If Not IsDBNull(SqlDr("TotalTrucking_Price")) Then _TotalTruckingPrice = SqlDr("TotalTrucking_Price")
                If Not IsDBNull(SqlDr("TotalTruckingEMKL_Price")) Then _TotalTruckingEMKLPrice = SqlDr("TotalTruckingEMKL_Price")
                If Not IsDBNull(SqlDr("TotalCustomEMKL_Price")) Then _TotalCustomEMKLPrice = SqlDr("TotalCustomEMKL_Price")
                If Not IsDBNull(SqlDr("TotalBehandleEMKL_Price")) Then _TotalBehandleEMKLPrice = SqlDr("TotalBehandleEMKL_Price")
                If Not IsDBNull(SqlDr("Status")) Then _Status = SqlDr("Status")
                If Not IsDBNull(SqlDr("VA_PIB")) Then _VABilling = SqlDr("VA_PIB")
                If Not IsDBNull(SqlDr("VA_DO")) Then _VADO = SqlDr("VA_DO")
                If Not IsDBNull(SqlDr("Receipt_DO")) Then _FileDO = SqlDr("Receipt_DO")
                If Not IsDBNull(SqlDr("COO_FileUpload")) Then _FileCOO = SqlDr("COO_FileUpload")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
                If Not IsDBNull(SqlDr("COO")) Then _COO = SqlDr("COO")
                If Not IsDBNull(SqlDr("IsPIB")) Then _isPIB = SqlDr("IsPIB")
                If Not IsDBNull(SqlDr("TILA")) Then _FileTILA = SqlDr("TILA")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveOrderDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@fkOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderContainerDetail_RetrieveByPk @fkOrder"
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

    Public Function RetrieveOrderDetailByContainer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 11).Value = _ContainerNo
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderContainerDetail_RetrieveByContainer @Pk, @ContainerNo"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _FkDestination = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Fk_Vendor")) Then _FkVendor = SqlDr("Fk_Vendor")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Trucking_Price")) Then _TruckingPrice = SqlDr("Trucking_Price")
                If Not IsDBNull(SqlDr("TruckingEMKL_Price")) Then _TruckingEMKLPrice = SqlDr("TruckingEMKL_Price")
                If Not IsDBNull(SqlDr("CustomEMKL_Price")) Then _CustomEMKLPrice = SqlDr("CustomEMKL_Price")
                If Not IsDBNull(SqlDr("BehandleEMKL_Price")) Then _BehandleEMKLPrice = SqlDr("BehandleEMKL_Price")
                If Not IsDBNull(SqlDr("Type")) Then _TypeContainer = SqlDr("Type")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveOrderDetailByOrderEMKL(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@OrderEMKL", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderContainerDetail_RetrieveByOrderEMKL @OrderEMKL"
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
    Public Function RetrieveOrderEMKLProgress(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean

        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@fkOrder", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderEMKL_Progress_Retrieve @fkOrder"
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
    Public Function CreateOrderEMKL(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@DateOrderDocument", SqlDbType.DateTime).Value = _DateOrderDocument
            SqlCmd.Parameters.Add("@FkCustomerFrom", SqlDbType.BigInt).Value = _FkCustomerFrom
            SqlCmd.Parameters.Add("@NameCustomerPartners", SqlDbType.VarChar, 50).Value = _NameCustomerPartners
            SqlCmd.Parameters.Add("@FkShip", SqlDbType.BigInt).Value = _FkShip
            SqlCmd.Parameters.Add("@Track", SqlDbType.VarChar, 20).Value = _Track
            ' Check if the nullable date has a value
            If _DateReceivedDocument.ToString("yyyy-MM-dd") = "0001-01-01" Then
                SqlCmd.Parameters.Add("@DateReceivedDocument", SqlDbType.DateTime2).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@DateReceivedDocument", SqlDbType.DateTime).Value = _DateReceivedDocument
            End If
            If _DateMessangerReport.ToString("yyyy-MM-dd") = "0001-01-01" Then
                SqlCmd.Parameters.Add("@DateMessangerReport", SqlDbType.DateTime2).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@DateMessangerReport", SqlDbType.DateTime).Value = _DateMessangerReport
            End If
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@TypeContainer", SqlDbType.VarChar, 50).Value = _TypeContainer
            SqlCmd.Parameters.Add("@AJUNo", SqlDbType.VarChar, 20).Value = _AJUNo
            SqlCmd.Parameters.Add("@FkGoods", SqlDbType.BigInt).Value = _FkItemGoods
            SqlCmd.Parameters.Add("@BLNo", SqlDbType.VarChar, 50).Value = _BLNo

            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@SPPB", SqlDbType.VarChar, 250).Value = _SPPB
            SqlCmd.Parameters.Add("@SPBL", SqlDbType.VarChar, 250).Value = _SPBL
            SqlCmd.Parameters.Add("@SPJM", SqlDbType.VarChar, 250).Value = _SPJM
            SqlCmd.Parameters.Add("@TotalTruckingPrice", SqlDbType.Decimal).Value = _TotalTruckingPrice

            SqlCmd.Parameters.Add("@TotalTruckingEMKLPrice", SqlDbType.Decimal).Value = _TotalTruckingEMKLPrice
            SqlCmd.Parameters.Add("@TotalCustomEMKLPrice", SqlDbType.Decimal).Value = _TotalCustomEMKLPrice
            SqlCmd.Parameters.Add("@TotalBehandleEMKLPrice", SqlDbType.Decimal).Value = _TotalBehandleEMKLPrice
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _Status
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderEMKL_Insert @Code, @DateOrderDocument, @FkCustomerFrom, @NameCustomerPartners, @FkShip, @Track, 
                                @DateReceivedDocument, @DateMessangerReport, @FkEmployee, @TypeContainer, @AJUNo, @FkGoods, @BLNo, 
                                @InvoiceNo, @SPPB, @SPBL,@SPJM, @TotalTruckingPrice, @TotalTruckingEMKLPrice, @TotalCustomEMKLPrice, @TotalBehandleEMKLPrice, 
                                @Status, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_Destination").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkOrderEMKL", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@FkDestination", SqlDbType.Int).Value = CInt(_dtDetail.Rows(i).Item("Fk_Destination").ToString)
                        SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("Type").ToString
                        SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _dtDetail.Rows(i).Item("Container_No").ToString
                        SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 5).Value = _dtDetail.Rows(i).Item("Size").ToString
                        SqlCmd.Parameters.Add("@Volume", SqlDbType.Decimal).Value = CDec(_dtDetail.Rows(i).Item("Volume").ToString)
                        SqlCmd.Parameters.Add("@Uom", SqlDbType.VarChar, 5).Value = _dtDetail.Rows(i).Item("Uom").ToString
                        SqlCmd.Parameters.Add("@FkVendor", SqlDbType.Decimal).Value = CDec(_dtDetail.Rows(i).Item("Fk_Vendor").ToString)
                        SqlCmd.Parameters.Add("@TruckingPrice", SqlDbType.Decimal).Value = CDec(_dtDetail.Rows(i).Item("Trucking_Price").ToString)
                        SqlCmd.Parameters.Add("@TruckingEMKLPrice", SqlDbType.Decimal).Value = CDec(_dtDetail.Rows(i).Item("TruckingEMKL_Price").ToString)
                        SqlCmd.Parameters.Add("@CustomEMKLPrice", SqlDbType.Decimal).Value = CDec(IIf(_dtDetail.Rows(i).Item("CustomEMKL_Price").ToString = "", 0, _dtDetail.Rows(i).Item("CustomEMKL_Price").ToString))
                        SqlCmd.Parameters.Add("@BehandleEMKLPrice", SqlDbType.Decimal).Value = CDec(IIf(_dtDetail.Rows(i).Item("BehandleEMKL_Price").ToString = "", 0, _dtDetail.Rows(i).Item("BehandleEMKL_Price").ToString))

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "OrderContainer_Insert @FkOrderEMKL, @FkDestination, @Type, @ContainerNo, @Size, @Volume, @Uom, @FkVendor, @TruckingPrice, @TruckingEMKLPrice, @CustomEMKLPrice, @BehandleEMKLPrice"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next

                SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@CodeStatus", SqlDbType.BigInt).Value = 1
                SqlCmd.Parameters.Add("@NameStatus", SqlDbType.VarChar, 25).Value = "BL"
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "OrderEMKL_Progress_Insert @Fk, @CodeStatus, @NameStatus"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()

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
    Public Function EditOrderEMKL(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@DateOrderDocument", SqlDbType.DateTime).Value = _DateOrderDocument
            SqlCmd.Parameters.Add("@FkCustomerFrom", SqlDbType.BigInt).Value = _FkCustomerFrom
            SqlCmd.Parameters.Add("@NameCustomerPartners", SqlDbType.VarChar, 50).Value = _NameCustomerPartners

            SqlCmd.Parameters.Add("@FkShip", SqlDbType.BigInt).Value = _FkShip
            SqlCmd.Parameters.Add("@Track", SqlDbType.VarChar, 20).Value = _Track

            If _DateReceivedDocument.ToString("yyyy-MM-dd") = "0001-01-01" Then
                SqlCmd.Parameters.Add("@DateReceivedDocument", SqlDbType.DateTime2).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@DateReceivedDocument", SqlDbType.DateTime).Value = _DateReceivedDocument
            End If

            If _DateMessangerReport.ToString("yyyy-MM-dd") = "0001-01-01" Then
                SqlCmd.Parameters.Add("@DateMessangerReport", SqlDbType.DateTime2).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@DateMessangerReport", SqlDbType.DateTime).Value = _DateMessangerReport
            End If
            If _ETAShip.ToString("yyyy-MM-dd") = "0001-01-01" Then
                SqlCmd.Parameters.Add("@ETAShip", SqlDbType.DateTime2).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@ETAShip", SqlDbType.DateTime).Value = _ETAShip
            End If

            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@TypeContainer", SqlDbType.VarChar, 50).Value = _TypeContainer
            SqlCmd.Parameters.Add("@AJUNo", SqlDbType.VarChar, 20).Value = _AJUNo
            SqlCmd.Parameters.Add("@FkGoods", SqlDbType.BigInt).Value = _FkItemGoods

            SqlCmd.Parameters.Add("@BLNo", SqlDbType.VarChar, 50).Value = _BLNo
            SqlCmd.Parameters.Add("@InvoiceNo", SqlDbType.VarChar, 50).Value = _InvoiceNo
            SqlCmd.Parameters.Add("@SPPB", SqlDbType.VarChar, 250).Value = _SPPB
            SqlCmd.Parameters.Add("@SPBL", SqlDbType.VarChar, 250).Value = _SPBL
            SqlCmd.Parameters.Add("@SPJM", SqlDbType.VarChar, 250).Value = _SPJM

            SqlCmd.Parameters.Add("@TotalTruckingPrice", SqlDbType.Decimal).Value = _TotalTruckingPrice
            SqlCmd.Parameters.Add("@TotalTruckingEMKLPrice", SqlDbType.Decimal).Value = _TotalTruckingEMKLPrice
            SqlCmd.Parameters.Add("@TotalCustomEMKLPrice", SqlDbType.Decimal).Value = _TotalCustomEMKLPrice
            SqlCmd.Parameters.Add("@TotalBehandleEMKLPrice", SqlDbType.Decimal).Value = _TotalBehandleEMKLPrice
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _Status

            SqlCmd.Parameters.Add("@COOFileUpload", SqlDbType.VarChar, 250).Value = _FileCOO
            SqlCmd.Parameters.Add("@VADO", SqlDbType.VarChar, 50).Value = _VADO
            SqlCmd.Parameters.Add("@ReceiptDO", SqlDbType.VarChar, 250).Value = _FileDO

            SqlCmd.Parameters.Add("@VAPIB", SqlDbType.VarChar, 50).Value = _VABilling
            SqlCmd.Parameters.Add("@COO", SqlDbType.VarChar, 10).Value = _COO
            SqlCmd.Parameters.Add("@isPIB", SqlDbType.Bit).Value = _isPIB
            SqlCmd.Parameters.Add("@Tila", SqlDbType.VarChar, 250).Value = _FileTILA

            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderEMKL_Edit @Pk, @Code, @DateOrderDocument, @FkCustomerFrom, @NameCustomerPartners, 
                                                @FkShip, @Track, @DateReceivedDocument, @ETAShip, @DateMessangerReport, 
                                                @FkEmployee, @TypeContainer, @AJUNo, @FkGoods, @BLNo,
                                                @InvoiceNo, @SPPB, @SPBL, @SPJM, @TotalTruckingPrice, 
                                                @TotalTruckingEMKLPrice, @TotalCustomEMKLPrice, @TotalBehandleEMKLPrice, @Status, @COOFileUpload,  
                                                @VADO, @ReceiptDO, @VAPIB, @COO, @isPIB, @Tila, @Description, 
                                                @PIC, @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_Destination").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkOrderEMKL", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@FkDestination", SqlDbType.Int).Value = CInt(_dtDetail.Rows(i).Item("Fk_Destination").ToString)
                    SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("Type").ToString
                    SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _dtDetail.Rows(i).Item("Container_No").ToString
                    SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 5).Value = _dtDetail.Rows(i).Item("Size").ToString
                    SqlCmd.Parameters.Add("@Volume", SqlDbType.Decimal).Value = CDec(_dtDetail.Rows(i).Item("Volume").ToString)
                    SqlCmd.Parameters.Add("@Uom", SqlDbType.VarChar, 5).Value = _dtDetail.Rows(i).Item("Uom").ToString
                    SqlCmd.Parameters.Add("@FkVendor", SqlDbType.Decimal).Value = CDec(_dtDetail.Rows(i).Item("Fk_Vendor").ToString)
                    SqlCmd.Parameters.Add("@TruckingPrice", SqlDbType.Decimal).Value = CDec(_dtDetail.Rows(i).Item("Trucking_Price").ToString)
                    SqlCmd.Parameters.Add("@TruckingEMKLPrice", SqlDbType.Decimal).Value = CDec(_dtDetail.Rows(i).Item("TruckingEMKL_Price").ToString)
                    SqlCmd.Parameters.Add("@CustomEMKLPrice", SqlDbType.Decimal).Value = CDec(IIf(_dtDetail.Rows(i).Item("CustomEMKL_Price").ToString = "", 0, _dtDetail.Rows(i).Item("CustomEMKL_Price").ToString))
                    SqlCmd.Parameters.Add("@BehandleEMKLPrice", SqlDbType.Decimal).Value = CDec(IIf(_dtDetail.Rows(i).Item("BehandleEMKL_Price").ToString = "", 0, _dtDetail.Rows(i).Item("BehandleEMKL_Price").ToString))


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "OrderContainer_Insert @FkOrderEMKL, @FkDestination, @Type, @ContainerNo, @Size, @Volume, @Uom, @FkVendor, @TruckingPrice, @TruckingEMKLPrice, @CustomEMKLPrice, @BehandleEMKLPrice"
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

#Region "Edit Admin EMKL"
    Public Function EditOrderAdminEMKL(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@TaxInvoiceNo", SqlDbType.VarChar, 50).Value = _TaxInvoiceNo
            SqlCmd.Parameters.Add("@DateReceivedDoc", SqlDbType.DateTime).Value = _DateReceivedDoc
            SqlCmd.Parameters.Add("@DateComplated", SqlDbType.DateTime).Value = _DateComplated
            SqlCmd.Parameters.Add("@DateReportDO", SqlDbType.DateTime).Value = _DateReportDO

            SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _Location
            SqlCmd.Parameters.Add("@BeacukaiStaff", SqlDbType.BigInt).Value = _BeacukaiStaff
            SqlCmd.Parameters.Add("@isDASI", SqlDbType.Bit).Value = _isDASI
            SqlCmd.Parameters.Add("@isTaxInvoice", SqlDbType.Bit).Value = _isTaxInvoice
            SqlCmd.Parameters.Add("@isInvoicePaidDO", SqlDbType.Bit).Value = _isInvoicePaidDO

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "OrderAdminEMKL_Edit @Pk, @TaxInvoiceNo, @DateReceivedDoc, @DateComplated, @DateReportDO, @Location, @BeacukaiStaff, @isDASI, @isTaxInvoice, @isInvoicePaidDO, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveOrderEMKL(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "OrderEMKL_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
