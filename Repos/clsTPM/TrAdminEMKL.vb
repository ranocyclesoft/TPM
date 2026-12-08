Imports System.Configuration
Imports System.Data.SqlClient
Public Class TrAdminEMKL
#Region "Variable"
    Dim _Pk As Int64
    Dim _TaxInoviceNo As String
    Dim _DateOutFinish As DateTime
    Dim _DateReceived As DateTime
    Dim _DateDOReport As DateTime
    Dim _DropLocation As String
    Dim _FkEmployeeStaffBeaCukai As Int64
    Dim _UploadEIR As String
    Dim _isDASI As Boolean
    Dim _isTaxInvoice As Boolean
    Dim _isDebitNotes As Boolean
    Dim _isDeliveryNotes As Boolean
    Dim _isSP2 As Boolean
    Dim _isReceipt As Boolean
    Dim _isDocumentReceipt As Boolean

    'for AdminEMKL Fee
    Dim _FkOrderEMKL As Int64
    Dim _FeeName As String
    Dim _Description As String
    Dim _BillType As String
    Dim _HPIIDRPrice As Decimal
    Dim _HPIUSDPrice As Decimal
    Dim _InvoiceIDRPrice As Decimal
    Dim _InvoiceUSDPrice As Decimal
    Dim _IncomeIDRPrice As Decimal
    Dim _IncomeUSDPrice As Decimal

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
    Public Property TaxInoviceNo() As String
        Get
            TaxInoviceNo = _TaxInoviceNo
        End Get
        Set(ByVal value As String)
            _TaxInoviceNo = value
        End Set
    End Property
    Public Property DateOutFinish() As DateTime
        Get
            DateOutFinish = _DateOutFinish
        End Get
        Set(ByVal value As DateTime)
            _DateOutFinish = value
        End Set
    End Property
    Public Property DateReceived() As DateTime
        Get
            DateReceived = _DateReceived
        End Get
        Set(ByVal value As DateTime)
            _DateReceived = value
        End Set
    End Property
    Public Property DateDOReport() As DateTime
        Get
            DateDOReport = _DateDOReport
        End Get
        Set(ByVal value As DateTime)
            _DateDOReport = value
        End Set
    End Property
    Public Property DropLocation() As String
        Get
            DropLocation = _DropLocation
        End Get
        Set(ByVal value As String)
            _DropLocation = value
        End Set
    End Property
    Public Property FkEmployeeStaffBeaCukai() As Int64
        Get
            FkEmployeeStaffBeaCukai = _FkEmployeeStaffBeaCukai
        End Get
        Set(ByVal value As Int64)
            _FkEmployeeStaffBeaCukai = value
        End Set
    End Property
    Public Property UploadEIR() As String
        Get
            UploadEIR = _UploadEIR
        End Get
        Set(ByVal value As String)
            _UploadEIR = value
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
    Public Property isDebitNotes() As Boolean
        Get
            isDebitNotes = _isDebitNotes
        End Get
        Set(ByVal value As Boolean)
            _isDebitNotes = value
        End Set
    End Property
    Public Property isDeliveryNotes() As Boolean
        Get
            isDeliveryNotes = _isDeliveryNotes
        End Get
        Set(ByVal value As Boolean)
            _isDeliveryNotes = value
        End Set
    End Property
    Public Property isSP2() As Boolean
        Get
            isSP2 = _isSP2
        End Get
        Set(ByVal value As Boolean)
            _isSP2 = value
        End Set
    End Property
    Public Property isReceipt() As Boolean
        Get
            isReceipt = _isReceipt
        End Get
        Set(ByVal value As Boolean)
            _isReceipt = value
        End Set
    End Property
    Public Property isDocumentReceipt() As Boolean
        Get
            isDocumentReceipt = _isDocumentReceipt
        End Get
        Set(ByVal value As Boolean)
            _isDocumentReceipt = value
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

    Public Property FkOrderEMKL() As String
        Get
            FkOrderEMKL = _FkOrderEMKL
        End Get
        Set(ByVal value As String)
            _FkOrderEMKL = value
        End Set
    End Property
    Public Property FeeName() As String
        Get
            FeeName = _FeeName
        End Get
        Set(ByVal value As String)
            _FeeName = value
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
    Public Property BillType() As String
        Get
            BillType = _BillType
        End Get
        Set(ByVal value As String)
            _BillType = value
        End Set
    End Property
    Public Property HPIIDRPrice() As Decimal
        Get
            HPIIDRPrice = _HPIIDRPrice
        End Get
        Set(ByVal value As Decimal)
            _HPIIDRPrice = value
        End Set
    End Property
    Public Property HPIUSDPrice() As Decimal
        Get
            HPIUSDPrice = _HPIUSDPrice
        End Get
        Set(ByVal value As Decimal)
            _HPIUSDPrice = value
        End Set
    End Property
    Public Property InvoiceIDRPrice() As Decimal
        Get
            InvoiceIDRPrice = _InvoiceIDRPrice
        End Get
        Set(ByVal value As Decimal)
            _InvoiceIDRPrice = value
        End Set
    End Property
    Public Property InvoiceUSDPrice() As Decimal
        Get
            InvoiceUSDPrice = _InvoiceUSDPrice
        End Get
        Set(ByVal value As Decimal)
            _InvoiceUSDPrice = value
        End Set
    End Property
    Public Property IncomeIDRPrice() As Decimal
        Get
            IncomeIDRPrice = _IncomeIDRPrice
        End Get
        Set(ByVal value As Decimal)
            _IncomeIDRPrice = value
        End Set
    End Property
    Public Property IncomeUSDPrice() As Decimal
        Get
            IncomeUSDPrice = _IncomeUSDPrice
        End Get
        Set(ByVal value As Decimal)
            _IncomeUSDPrice = value
        End Set
    End Property
#End Region

#Region "Retrieve"
    Public Function RetrieveDocumentEMKL(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentEMKL_RetrieveAll @StartDate, @FinishDate"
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

    Public Function RetrieveDocumentEMKL(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentEMKL_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("TaxInovice_No")) Then _TaxInoviceNo = SqlDr("TaxInovice_No")
                If Not IsDBNull(SqlDr("DateOut_Finish")) Then _DateOutFinish = SqlDr("DateOut_Finish")
                If Not IsDBNull(SqlDr("DateReceived")) Then _DateReceived = SqlDr("DateReceived")
                If Not IsDBNull(SqlDr("DateDO_Report")) Then _DateDOReport = SqlDr("DateDO_Report")
                If Not IsDBNull(SqlDr("Drop_Location")) Then _DropLocation = SqlDr("Drop_Location")

                If Not IsDBNull(SqlDr("Fk_EmployeeStaffBeaCukai")) Then _FkEmployeeStaffBeaCukai = SqlDr("Fk_EmployeeStaffBeaCukai")
                If Not IsDBNull(SqlDr("UploadEIR")) Then _UploadEIR = SqlDr("UploadEIR")
                If Not IsDBNull(SqlDr("isDASI")) Then _isDASI = SqlDr("isDASI")
                If Not IsDBNull(SqlDr("isTaxInvoice")) Then _isTaxInvoice = SqlDr("isTaxInvoice")
                If Not IsDBNull(SqlDr("isDebitNotes")) Then _isDebitNotes = SqlDr("isDebitNotes")

                If Not IsDBNull(SqlDr("isDeliveryNotes")) Then _isDeliveryNotes = SqlDr("isDeliveryNotes")
                If Not IsDBNull(SqlDr("isSP2")) Then _isSP2 = SqlDr("isSP2")
                If Not IsDBNull(SqlDr("isReceipt")) Then _isReceipt = SqlDr("isReceipt")
                If Not IsDBNull(SqlDr("isDocumentReceipt")) Then _isDocumentReceipt = SqlDr("isDocumentReceipt")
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

#Region "Edit Admin EMKL"
    Public Function EditDocumentEMKL(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@TaxInvoiceNo", SqlDbType.VarChar, 50).Value = _TaxInoviceNo
            SqlCmd.Parameters.Add("@DateOutFinish", SqlDbType.DateTime).Value = _DateOutFinish
            SqlCmd.Parameters.Add("@DateReceived", SqlDbType.DateTime).Value = _DateReceived
            SqlCmd.Parameters.Add("@DateDOReport", SqlDbType.DateTime).Value = _DateDOReport

            SqlCmd.Parameters.Add("@DropLocation", SqlDbType.VarChar, 50).Value = _DropLocation
            SqlCmd.Parameters.Add("@FkEmployeeStaffBeaCukai", SqlDbType.BigInt).Value = _FkEmployeeStaffBeaCukai
            SqlCmd.Parameters.Add("@UploadEIR", SqlDbType.VarChar, 50).Value = _UploadEIR
            SqlCmd.Parameters.Add("@isDASI", SqlDbType.Bit).Value = _isDASI
            SqlCmd.Parameters.Add("@isTaxInvoice", SqlDbType.Bit).Value = _isTaxInvoice

            SqlCmd.Parameters.Add("@isDebitNotes", SqlDbType.Bit).Value = _isDebitNotes
            SqlCmd.Parameters.Add("@isDeliveryNotes", SqlDbType.Bit).Value = _isDeliveryNotes
            SqlCmd.Parameters.Add("@isSP2", SqlDbType.Bit).Value = _isSP2
            SqlCmd.Parameters.Add("@isReceipt", SqlDbType.Bit).Value = _isReceipt
            SqlCmd.Parameters.Add("@isDocumentReceipt", SqlDbType.Bit).Value = _isDocumentReceipt

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DocumentEMKL_Update @Pk, @TaxInvoiceNo, @DateOutFinish, @DateReceived, @DateDOReport, @DropLocation, @FkEmployeeStaffBeaCukai, @UploadEIR, @isDASI, @isTaxInvoice, @isDebitNotes, @isDeliveryNotes, @isSP2, @isReceipt, @isDocumentReceipt, @PIC, @PICBranch, @PICPosition"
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

#Region "Create Admin EMKL Fee"
    Public Function CreateEMKLFee(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@FkOrderEMKL", SqlDbType.BigInt).Value = _FkOrderEMKL
            SqlCmd.Parameters.Add("@FeeName", SqlDbType.VarChar, 50).Value = _FeeName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@BillType", SqlDbType.VarChar, 20).Value = _BillType
            SqlCmd.Parameters.Add("@HPIIDRPrice", SqlDbType.Decimal).Value = _HPIIDRPrice
            SqlCmd.Parameters.Add("@HPIUSDPrice", SqlDbType.Decimal).Value = _HPIUSDPrice

            SqlCmd.Parameters.Add("@InvoiceIDRPrice", SqlDbType.Decimal).Value = _InvoiceIDRPrice
            SqlCmd.Parameters.Add("@InvoiceUSDPrice", SqlDbType.Decimal).Value = _InvoiceUSDPrice
            SqlCmd.Parameters.Add("@IncomeIDRPrice", SqlDbType.Decimal).Value = _IncomeIDRPrice
            SqlCmd.Parameters.Add("@IncomeUSDPrice", SqlDbType.Decimal).Value = _IncomeUSDPrice

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AdminEMKLFee_Create @Pk, @FkOrderEMKL, @FeeName, @Description, @BillType, @HPIIDRPrice, @HPIUSDPrice, @InvoiceIDRPrice, @InvoiceUSDPrice, @IncomeIDRPrice, @IncomeUSDPrice"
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
