Imports System.Data.SqlClient
Imports System.Globalization
Public Class TrVendorClaimRequest
#Region "Variable"

    Dim _Pk As Int64
    Dim _ClaimCode As String
    Dim _ClaimDate As DateTime
    Dim _FkBranch As Int64
    Dim _FkVendor As Int64
    Dim _TransactionType As String
    Dim _ProcurementType As String
    Dim _PaymentType As String
    Dim _Amount As Decimal

    Dim _CreatorBranch As Int64
    Dim _CreatorPosition As Int64
    Dim _CreatorBy As String
    Dim _CreatorDate As DateTime
    Dim _LastEditorBranch As Int64
    Dim _LastEditorPosition As Int64
    Dim _LastEditorBy As String
    Dim _LastEditorDate As DateTime
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _isCreatedNextProcess As Boolean
    Dim _ApprovalStatus As String
    Dim _ApprovalRemarks As String
    Dim _ApprovalLevel As Integer
    Dim _ApproverBranch As Int64
    Dim _ApproverPosition As Int64
    Dim _AlternateBranch As Int64
    Dim _AlternatePosition As Int64

    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As String
    Dim _CodeItemGroup As String
    Dim _NameItemGroup As String
    Dim _CodeBranch As String
    Dim _NameBranch As String
    Dim _NameVendor As String
    Dim _CodeApproverBranch As String
    Dim _NameApproverBranch As String
    Dim _CodeApproverPosition As String
    Dim _NameApproverPosition As String
    Dim _CodeAlternateBranch As String
    Dim _NameAlternateBranch As String
    Dim _CodeAlternatePosition As String
    Dim _NameAlternatePosition As String
    Dim _FullName As String
    Dim _dtStaff As DataTable
    Dim _dtInventoryDocumentDetail As DataTable
    Dim _AccountBudget As String
    Dim _NameEmployee As String
    Dim _dtTerm As DataTable
    Dim _FkBudgetOwner As Int64

    Dim _dtBudget As DataTable
    Dim _dtTrans As DataTable
    Dim _dtCostCenter As DataTable

    Dim _FkCurrencyVC As Int64
    Dim _NameCurrency As String
    Dim _CodeCurrency As String
    Dim _LevelTerm As Integer


#End Region

#Region "Property"
    Public Property LevelTerm() As Integer
        Get
            LevelTerm = _LevelTerm
        End Get
        Set(ByVal value As Integer)
            _LevelTerm = value
        End Set
    End Property
    Public Property CodeCurrency() As String
        Get
            CodeCurrency = _CodeCurrency
        End Get
        Set(ByVal value As String)
            _CodeCurrency = value
        End Set
    End Property
    Public Property NameCurrency() As String
        Get
            NameCurrency = _NameCurrency
        End Get
        Set(ByVal value As String)
            _NameCurrency = value
        End Set
    End Property
    Public Property FkCurrencyVC() As Int64
        Get
            FkCurrencyVC = _FkCurrencyVC
        End Get
        Set(ByVal value As Int64)
            _FkCurrencyVC = value
        End Set
    End Property
    Public Property Pk() As Int64
        Get
            Pk = _Pk
        End Get
        Set(ByVal value As Int64)
            _Pk = value
        End Set
    End Property
    Public Property FkBudgetOwner() As Int64
        Get
            FkBudgetOwner = _FkBudgetOwner
        End Get
        Set(ByVal value As Int64)
            _FkBudgetOwner = value
        End Set
    End Property
    Public Property AccountBudget() As String
        Get
            AccountBudget = _AccountBudget
        End Get
        Set(ByVal value As String)
            _AccountBudget = value
        End Set
    End Property
    Public Property NameEmployee() As String
        Get
            NameEmployee = _NameEmployee
        End Get
        Set(ByVal value As String)
            _NameEmployee = value
        End Set
    End Property
    Public Property dtInventoryDocumentDetail() As DataTable
        Get
            dtInventoryDocumentDetail = _dtInventoryDocumentDetail
        End Get
        Set(ByVal value As DataTable)
            _dtInventoryDocumentDetail = value
        End Set
    End Property
    Public Property ClaimCode() As String
        Get
            ClaimCode = _ClaimCode
        End Get
        Set(ByVal value As String)
            _ClaimCode = value
        End Set
    End Property
    Public Property ClaimDate() As DateTime
        Get
            ClaimDate = _ClaimDate
        End Get
        Set(ByVal value As DateTime)
            _ClaimDate = value
        End Set
    End Property
    Public Property FullName() As String
        Get
            FullName = _FullName
        End Get
        Set(ByVal value As String)
            _FullName = value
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
    Public Property FkVendor() As Int64
        Get
            FkVendor = _FkVendor
        End Get
        Set(ByVal value As Int64)
            _FkVendor = value
        End Set
    End Property
    Public ReadOnly Property CreatorBranch() As Int64
        Get
            CreatorBranch = _CreatorBranch
        End Get
    End Property
    Public Property TransactionType() As String
        Get
            TransactionType = _TransactionType
        End Get
        Set(ByVal value As String)
            _TransactionType = value
        End Set
    End Property
    Public Property ProcurementType() As String
        Get
            ProcurementType = _ProcurementType
        End Get
        Set(ByVal value As String)
            _ProcurementType = value
        End Set
    End Property
    Public Property PaymentType() As String
        Get
            PaymentType = _PaymentType
        End Get
        Set(ByVal value As String)
            _PaymentType = value
        End Set
    End Property
    Public Property Amount() As Decimal
        Get
            Amount = _Amount
        End Get
        Set(ByVal value As Decimal)
            _Amount = value
        End Set
    End Property
    Public ReadOnly Property CreatorPosition() As Int64
        Get
            CreatorPosition = _CreatorPosition
        End Get
    End Property
    Public ReadOnly Property CreatorBy() As String
        Get
            CreatorBy = _CreatorBy
        End Get
    End Property
    Public ReadOnly Property CreatorDate() As DateTime
        Get
            CreatorDate = _CreatorDate
        End Get
    End Property
    Public ReadOnly Property LastEditorBranch() As Int64
        Get
            LastEditorBranch = _LastEditorBranch
        End Get
    End Property
    Public ReadOnly Property LastEditorPosition() As Int64
        Get
            LastEditorPosition = _LastEditorPosition
        End Get
    End Property
    Public ReadOnly Property LastEditorBy() As String
        Get
            LastEditorBy = _LastEditorBy
        End Get
    End Property
    Public ReadOnly Property LastEditorDate() As DateTime
        Get
            LastEditorDate = _LastEditorDate
        End Get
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
    Public Property isActive() As Boolean
        Get
            isActive = _isActive
        End Get
        Set(ByVal value As Boolean)
            _isActive = value
        End Set
    End Property
    Public Property isCreatedNextProcess() As Boolean
        Get
            isCreatedNextProcess = _isCreatedNextProcess
        End Get
        Set(ByVal value As Boolean)
            _isCreatedNextProcess = value
        End Set
    End Property
    Public Property ApprovalStatus() As String
        Get
            ApprovalStatus = _ApprovalStatus
        End Get
        Set(ByVal value As String)
            _ApprovalStatus = value
        End Set
    End Property
    Public Property ApprovalRemarks() As String
        Get
            ApprovalRemarks = _ApprovalRemarks
        End Get
        Set(ByVal value As String)
            _ApprovalRemarks = value
        End Set
    End Property
    Public Property ApprovalLevel() As Integer
        Get
            ApprovalLevel = _ApprovalLevel
        End Get
        Set(ByVal value As Integer)
            _ApprovalLevel = value
        End Set
    End Property
    Public Property ApproverBranch() As Int64
        Get
            ApproverBranch = _ApproverBranch
        End Get
        Set(ByVal value As Int64)
            _ApproverBranch = value
        End Set
    End Property
    Public Property ApproverPosition() As Int64
        Get
            ApproverPosition = _ApproverPosition
        End Get
        Set(ByVal value As Int64)
            _ApproverPosition = value
        End Set
    End Property
    Public Property AlternateBranch() As Int64
        Get
            AlternateBranch = _AlternateBranch
        End Get
        Set(ByVal value As Int64)
            _AlternateBranch = value
        End Set
    End Property
    Public Property AlternatePosition() As Int64
        Get
            AlternatePosition = _AlternatePosition
        End Get
        Set(ByVal value As Int64)
            _AlternatePosition = value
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
    Public Property dtSearch1() As String
        Get
            dtSearch1 = _dtSearch1
        End Get
        Set(ByVal value As String)
            _dtSearch1 = value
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
    Public Property CodeBranch() As String
        Get
            CodeBranch = _CodeBranch
        End Get
        Set(ByVal value As String)
            _CodeBranch = value
        End Set
    End Property
    Public Property NameBranch() As String
        Get
            NameBranch = _NameBranch
        End Get
        Set(ByVal value As String)
            _NameBranch = value
        End Set
    End Property
    Public Property NameVendor() As String
        Get
            NameVendor = _NameVendor
        End Get
        Set(ByVal value As String)
            _NameVendor = value
        End Set
    End Property
    Public Property CodeApproverBranch() As String
        Get
            CodeApproverBranch = _CodeApproverBranch
        End Get
        Set(ByVal value As String)
            _CodeApproverBranch = value
        End Set
    End Property
    Public Property NameApproverBranch() As String
        Get
            NameApproverBranch = _NameApproverBranch
        End Get
        Set(ByVal value As String)
            _NameApproverBranch = value
        End Set
    End Property
    Public Property CodeApproverPosition() As String
        Get
            CodeApproverPosition = _CodeApproverPosition
        End Get
        Set(ByVal value As String)
            _CodeApproverPosition = value
        End Set
    End Property
    Public Property NameApproverPosition() As String
        Get
            NameApproverPosition = _NameApproverPosition
        End Get
        Set(ByVal value As String)
            _NameApproverPosition = value
        End Set
    End Property
    Public Property CodeAlternateBranch() As String
        Get
            CodeAlternateBranch = _CodeAlternateBranch
        End Get
        Set(ByVal value As String)
            _CodeAlternateBranch = value
        End Set
    End Property
    Public Property NameAlternateBranch() As String
        Get
            NameAlternateBranch = _NameAlternateBranch
        End Get
        Set(ByVal value As String)
            _NameAlternateBranch = value
        End Set
    End Property
    Public Property CodeAlternatePosition() As String
        Get
            CodeAlternatePosition = _CodeAlternatePosition
        End Get
        Set(ByVal value As String)
            _CodeAlternatePosition = value
        End Set
    End Property
    Public Property NameAlternatePosition() As String
        Get
            NameAlternatePosition = _NameAlternatePosition
        End Get
        Set(ByVal value As String)
            _NameAlternatePosition = value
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
    Public Property dtTerm() As DataTable
        Get
            dtTerm = _dtTerm
        End Get
        Set(ByVal value As DataTable)
            _dtTerm = value
        End Set
    End Property

    Public Property dtBudget() As DataTable
        Get
            dtBudget = _dtBudget
        End Get
        Set(ByVal value As DataTable)
            _dtBudget = value
        End Set
    End Property

    Public Property dtTrans() As DataTable
        Get
            dtTrans = _dtTrans
        End Get
        Set(ByVal value As DataTable)
            _dtTrans = value
        End Set
    End Property

    Public Property dtCostCenter() As DataTable
        Get
            dtCostCenter = _dtCostCenter
        End Get
        Set(ByVal value As DataTable)
            _dtCostCenter = value
        End Set
    End Property

#End Region

#Region "Insert"
    Public Function CreateVendorClaimRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ClaimCode", SqlDbType.VarChar, 50).Value = _ClaimCode
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = _Amount

            SqlCmd.Parameters.Add("@FkCurrencyVC", SqlDbType.BigInt).Value = _FkCurrencyVC

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_Insert @ClaimCode, @FkBranch, @FkVendor, @Amount,@FkCurrencyVC, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            'If _Pk = 0 Then
            '    Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            'End If

            'Dim TotalBudget As Decimal = 0
            For i As Integer = 0 To _dtBudget.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
                    .Parameters.Add("@FkBudgetRecord", SqlDbType.BigInt).Value = _dtBudget.Rows(i).Item(0)
                    'TotalBudget = TotalBudget + _dtBudget.Rows(i).Item(2)

                    .Parameters.Add("@BudgetAmount", SqlDbType.Decimal).Value = _dtBudget.Rows(i).Item(2)

                    '.Parameters.Add("@BudgetTotal", SqlDbType.Decimal).Value = TotalBudget
                    '.Parameters.Add("@Price", SqlDbType.Decimal).Value = _Amount

                    .CommandType = CommandType.Text
                    .CommandText = "VendorClaimRequestBudget_Insert @FkVendorClaim,@FkBudgetRecord, @BudgetAmount" ',@budgettotal,@price"
                    .Connection = SqlConn


                    .ExecuteNonQuery()
                End With
            Next


            For i As Integer = 0 To _dtTrans.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkVendorClaimTrans", SqlDbType.BigInt).Value = _Pk
                    .Parameters.Add("@FkVendorGL", SqlDbType.BigInt).Value = _dtTrans.Rows(i).Item(1)
                    .Parameters.Add("@DescriptionTransaction", SqlDbType.VarChar, 500).Value = _dtTrans.Rows(i).Item(2).ToString
                    .Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = 0 '_dtTrans.Rows(i).Item(4)
                    .Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item(5)
                    .Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item(6)
                    .Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item(7)
                    .Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item(8)
                    .Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item(9)
                    .Parameters.Add("@TotalTransaction", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item(10)
                    .CommandType = CommandType.Text
                    .CommandText = "VendorClaimRequestTransaction_Insert @FkVendorClaimTrans, @FkVendorGL,@DescriptionTransaction,@FkCurrency,@Subtotal,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount,@TotalTransaction"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next



            For i As Integer = 0 To _dtTerm.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkPO", SqlDbType.BigInt).Value = _Pk
                    .Parameters.Add("@LevelPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(1).ToString
                    .Parameters.Add("@DueDatePOTerm", SqlDbType.DateTime).Value = DateTime.ParseExact(_dtTerm.Rows(i).Item(0), "dd-MMM-yyyy", CultureInfo.InvariantCulture)
                    .Parameters.Add("@DescriptionPOTerm", SqlDbType.VarChar, -1).Value = _dtTerm.Rows(i).Item(2).ToString
                    .Parameters.Add("@PercentPaymentPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(3).ToString
                    .Parameters.Add("@ValuePaymentPOTerm", SqlDbType.Decimal).Value = _dtTerm.Rows(i).Item(4).ToString
                    .CommandType = CommandType.Text
                    .CommandText = "VendorClaimRequestTerm_Insert @FkPO, @LevelPOTerm, @DueDatePOTerm, @PercentPaymentPOTerm, @ValuePaymentPOTerm, @DescriptionPOTerm"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next


            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_VendorClaimRequest_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorClaimRequestDocument_insert" &
                                            " @Fk_VendorClaimRequest_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            If Not _dtCostCenter Is Nothing Then

                For i As Integer = 0 To _dtCostCenter.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtCostCenter.Rows(i).Item("CostCenter").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@CostCenter", SqlDbType.VarChar).Value = _dtCostCenter.Rows(i).Item("CostCenter")
                        SqlCmd.Parameters.Add("@AmountCostCenter", SqlDbType.Decimal).Value = _dtCostCenter.Rows(i).Item("AmountCostCenter")

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "VendorClaimRequestCostCenter_insert" &
                                                " @FkVendorClaim," &
                                                " @CostCenter," &
                                                " @AmountCostCenter"

                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next

            End If



            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@isVendorClaim", SqlDbType.BigInt).Value = _Pk

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_Reduction @isVendorClaim"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally

            SqlConn.Close()
            SqlConn.Dispose()

            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditVendorClaimRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@PkClaim", SqlDbType.VarChar, 50).Value = _Pk
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkVendor", SqlDbType.BigInt).Value = _FkVendor
            SqlCmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = _Amount
            SqlCmd.Parameters.Add("@FkCurrencyVC", SqlDbType.BigInt).Value = _FkCurrencyVC

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_Edit @PkClaim, @FkBranch, @FkVendor, @Amount,@FkCurrencyVC, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            'If _Pk = 0 Then
            '    Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            'End If


            SqlCmd = New SqlCommand

            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkVendorClaimRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestBudget_Delete @FkVendorClaimRequest"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            SqlDr.Close()

            'Dim TotalBudget As Decimal = 0
            For i As Integer = 0 To _dtBudget.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
                    .Parameters.Add("@FkBudgetRecord", SqlDbType.BigInt).Value = _dtBudget.Rows(i).Item("Fk_BudgetRecord")
                    'TotalBudget = TotalBudget + _dtBudget.Rows(i).Item("Total_BudgetAmount")
                    .Parameters.Add("@BudgetAmount", SqlDbType.Decimal).Value = _dtBudget.Rows(i).Item("Total_BudgetAmount")
                    '.Parameters.Add("@BudgetTotal", SqlDbType.Decimal).Value = TotalBudget
                    '.Parameters.Add("@Price", SqlDbType.Decimal).Value = _Amount
                    .CommandType = CommandType.Text
                    .CommandText = "VendorClaimRequestBudget_Insert @FkVendorClaim,@FkBudgetRecord, @BudgetAmount" ',@budgettotal,@price"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next

            SqlCmd = New SqlCommand

            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkVendorClaimRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestTransaction_Delete @FkVendorClaimRequest"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            SqlDr.Close()



            For i As Integer = 0 To _dtTrans.Rows.Count - 1
                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkVendorClaimTrans", SqlDbType.BigInt).Value = _Pk
                    .Parameters.Add("@FkVendorGL", SqlDbType.BigInt).Value = _dtTrans.Rows(i).Item("Fk_TransactionType")
                    .Parameters.Add("@DescriptionTransaction", SqlDbType.VarChar, 500).Value = _dtTrans.Rows(i).Item("DescriptionTransaction").ToString
                    .Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = 0 '_dtTrans.Rows(i).Item("Fk_Currency")
                    .Parameters.Add("@Subtotal", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item("Subtotal")
                    .Parameters.Add("@PPNRateUse", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item("PPNRateUse")
                    .Parameters.Add("@PPNAmount", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item("PPNAmount")
                    .Parameters.Add("@PPHRateUse", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item("PPHRateUse")
                    .Parameters.Add("@PPHAmount", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item("PPHAmount")
                    .Parameters.Add("@TotalTransaction", SqlDbType.Decimal).Value = _dtTrans.Rows(i).Item("TotalTransaction")
                    .CommandType = CommandType.Text
                    .CommandText = "VendorClaimRequestTransaction_Insert @FkVendorClaimTrans, @FkVendorGL,@DescriptionTransaction,@FkCurrency,@Subtotal,@PPNRateUse,@PPNAmount,@PPHRateUse,@PPHAmount,@TotalTransaction"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next



            SqlCmd = New SqlCommand

            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkVendorClaimRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestTerm_Delete @FkVendorClaimRequest"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            SqlDr.Close()



            For i As Integer = 0 To _dtTerm.Rows.Count - 1
                Dim DueDate As New DateTime

                Try
                    DueDate = DateTime.ParseExact(_dtTerm.Rows(i).Item(0), "dd/MM/yyyy", CultureInfo.CurrentCulture)
                Catch ex As Exception
                    DueDate = Convert.ToDateTime(_dtTerm.Rows(i).Item(0))
                End Try

                SqlCmd = New SqlCommand
                With SqlCmd
                    .Transaction = SqlTransc
                    .Parameters.Add("@FkPO", SqlDbType.BigInt).Value = _Pk
                    .Parameters.Add("@LevelPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(1).ToString
                    .Parameters.Add("@DueDatePOTerm", SqlDbType.DateTime).Value = DueDate
                    .Parameters.Add("@DescriptionPOTerm", SqlDbType.VarChar, -1).Value = _dtTerm.Rows(i).Item(2).ToString
                    .Parameters.Add("@PercentPaymentPOTerm", SqlDbType.Int).Value = _dtTerm.Rows(i).Item(3).ToString
                    .Parameters.Add("@ValuePaymentPOTerm", SqlDbType.Decimal).Value = _dtTerm.Rows(i).Item(4).ToString
                    .CommandType = CommandType.Text
                    .CommandText = "VendorClaimRequestTerm_Insert @FkPO, @LevelPOTerm, @DueDatePOTerm, @PercentPaymentPOTerm, @ValuePaymentPOTerm, @DescriptionPOTerm"
                    .Connection = SqlConn
                    .ExecuteNonQuery()
                End With
            Next


            SqlCmd = New SqlCommand

            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_VCRDocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestDocument_delete @Fk_VCRDocument_Id"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            SqlDr.Close()


            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_VendorClaimRequest_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VendorClaimRequestDocument_insert" &
                                            " @Fk_VendorClaimRequest_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next


            SqlCmd = New SqlCommand

            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestCostCenter_delete @FkVendorClaim"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            SqlDr.Close()



            If Not _dtCostCenter Is Nothing Then

                For i As Integer = 0 To _dtCostCenter.Rows.Count - 1
                    If Not String.IsNullOrEmpty(_dtCostCenter.Rows(i).Item("CostCenter").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@CostCenter", SqlDbType.VarChar).Value = _dtCostCenter.Rows(i).Item("CostCenter")
                        SqlCmd.Parameters.Add("@AmountCostCenter", SqlDbType.Decimal).Value = _dtCostCenter.Rows(i).Item("AmountCostCenter")

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "VendorClaimRequestCostCenter_insert" &
                                                " @FkVendorClaim," &
                                                " @CostCenter," &
                                                " @AmountCostCenter"

                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next

            End If


            SqlCmd = New SqlCommand

            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@isVendorClaim", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_ReductionDelete @isVendorClaim"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            SqlDr.Close()


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@isVendorClaim", SqlDbType.BigInt).Value = _Pk

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_Reduction @isVendorClaim"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally

            SqlConn.Close()
            SqlConn.Dispose()

            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveVendorClaimRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "VendorClaimRequest_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "Retrieve"
    Public Function RetrieveCostCenterData(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AttendanceFormDetail_RetrieveAllNew @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveVendorClaimRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveVendorClaimFinconRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimFinconRequest_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveVendorClaimRequestPOPUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestPOPUp_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveVendorClaimFinconRequestPOPUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimFinconRequestPOPUp_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetreiveVendorClaimRequestTerm(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkVCR", SqlDbType.VarChar, 50).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestTerm_RetreiveByVCR @FkVCR"
            SqlCmd.Connection = SqlConn
            Dim sqlDa As New SqlDataAdapter(SqlCmd)
            sqlDa.Fill(dsData)
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetreiveVendorClaimFinconRequestTerm(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkVCR", SqlDbType.VarChar, 50).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestTerm_RetreiveByVCR @FkVCR"
            SqlCmd.Connection = SqlConn
            Dim sqlDa As New SqlDataAdapter(SqlCmd)
            sqlDa.Fill(dsData)
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveVendorClaimRequestPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_VendorClaimRequest")) Then _ClaimCode = SqlDr("Code_VendorClaimRequest")
                If Not IsDBNull(SqlDr("Date_VendorClaimRequest")) Then _ClaimDate = SqlDr("Date_VendorClaimRequest")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Vendor")) Then _FkVendor = SqlDr("Fk_Vendor")
                If Not IsDBNull(SqlDr("Amount")) Then _Amount = SqlDr("Amount")

                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")

                If Not IsDBNull(SqlDr("Name_Vendor")) Then _NameVendor = SqlDr("Name_Vendor")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")

                If Not IsDBNull(SqlDr("FkCurrencyVC")) Then _FkCurrencyVC = SqlDr("FkCurrencyVC")
                If Not IsDBNull(SqlDr("Name_Currency")) Then _NameCurrency = SqlDr("Name_Currency")
                If Not IsDBNull(SqlDr("Code_Currency")) Then _CodeCurrency = SqlDr("Code_Currency")

                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                'If Not IsDBNull(SqlDr("ApprovalStatus_VendorClaimRequest")) Then _ApprovalStatus = SqlDr("ApprovalStatus_VendorClaimRequest")

                'If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")

                'If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")

                'If Not IsDBNull(SqlDr("ApprovalRemarks_VendorClaimRequest")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_VendorClaimRequest")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveVendorClaimFinconRequestPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimFinconRequest_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_VendorClaimRequest")) Then _ClaimCode = SqlDr("Code_VendorClaimRequest")
                If Not IsDBNull(SqlDr("Date_VendorClaimRequest")) Then _ClaimDate = SqlDr("Date_VendorClaimRequest")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Vendor")) Then _FkVendor = SqlDr("Fk_Vendor")
                If Not IsDBNull(SqlDr("Amount")) Then _Amount = SqlDr("Amount")

                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")

                If Not IsDBNull(SqlDr("Name_Vendor")) Then _NameVendor = SqlDr("Name_Vendor")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")

                If Not IsDBNull(SqlDr("FkCurrencyVC")) Then _FkCurrencyVC = SqlDr("FkCurrencyVC")
                If Not IsDBNull(SqlDr("Name_Currency")) Then _NameCurrency = SqlDr("Name_Currency")
                If Not IsDBNull(SqlDr("Code_Currency")) Then _CodeCurrency = SqlDr("Code_Currency")

                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                'If Not IsDBNull(SqlDr("ApprovalStatus_VendorClaimRequest")) Then _ApprovalStatus = SqlDr("ApprovalStatus_VendorClaimRequest")

                'If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")

                'If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")

                'If Not IsDBNull(SqlDr("ApprovalRemarks_VendorClaimRequest")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_VendorClaimRequest")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveVendorClaimRequestDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_VendorClaimRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestDetail_RetrieveAll @Fk_VendorClaimRequest"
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

    Public Function VendorClaimDocumentDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@Fk_VendorClaimRequest_Id", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "VendorClaimRequestDocument_Retrieve @Fk_VendorClaimRequest_Id"
                .Connection = o_sqlConn
            End With

            Dim o_sqlDA As New SqlDataAdapter(o_sqlCmd)
            o_sqlDA.Fill(o_dsJournalDetail)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try
    End Function
    Public Function VendorClaimCostCenterDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "VendorClaimRequestCostCenter_Retrieve @FkVendorClaim"
                .Connection = o_sqlConn
            End With

            Dim o_sqlDA As New SqlDataAdapter(o_sqlCmd)
            o_sqlDA.Fill(o_dsJournalDetail)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try
    End Function

    Public Function RetrieveVendorClaimBudget(ByRef VCBudget As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnVCBudget As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdVCBudget As New SqlCommand

        Try
            o_sqlConnVCBudget.Open()

            With o_sqlCmdVCBudget
                .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "VendorClaimRequestBudget_Retrieve @FkVendorClaim"
                .Connection = o_sqlConnVCBudget
            End With

            Dim o_sqlDAVCBudget As New SqlDataAdapter(o_sqlCmdVCBudget)
            o_sqlDAVCBudget.Fill(VCBudget)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnVCBudget.Close()
        End Try
    End Function
    Public Function RetrieveVendorClaimTrans(ByRef VCTrans As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnVCTrans As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdVCTrans As New SqlCommand

        Try
            o_sqlConnVCTrans.Open()

            With o_sqlCmdVCTrans
                .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "VendorClaimRequestTransaction_Retrieve @FkVendorClaim"
                .Connection = o_sqlConnVCTrans
            End With

            Dim o_sqlDAVCTrans As New SqlDataAdapter(o_sqlCmdVCTrans)
            o_sqlDAVCTrans.Fill(VCTrans)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnVCTrans.Close()
        End Try
    End Function

    Public Function RetrieveVendorClaimFinconTrans(ByRef VCTrans As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnVCTrans As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdVCTrans As New SqlCommand

        Try
            o_sqlConnVCTrans.Open()

            With o_sqlCmdVCTrans
                .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "VendorClaimFinconRequestTransaction_Retrieve @FkVendorClaim"
                .Connection = o_sqlConnVCTrans
            End With

            Dim o_sqlDAVCTrans As New SqlDataAdapter(o_sqlCmdVCTrans)
            o_sqlDAVCTrans.Fill(VCTrans)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnVCTrans.Close()
        End Try
    End Function
    Public Function RetrieveVendorClaimTransTerm(ByRef VCTrans As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnVCTrans As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdVCTrans As New SqlCommand

        Try
            o_sqlConnVCTrans.Open()

            With o_sqlCmdVCTrans
                .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
                .Parameters.Add("@LevelTerm", SqlDbType.Int).Value = _LevelTerm
                .CommandType = CommandType.Text
                .CommandText = "VendorClaimRequestTransaction_RetrieveTerm @FkVendorClaim, @LevelTerm"
                .Connection = o_sqlConnVCTrans
            End With

            Dim o_sqlDAVCTrans As New SqlDataAdapter(o_sqlCmdVCTrans)
            o_sqlDAVCTrans.Fill(VCTrans)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnVCTrans.Close()
        End Try
    End Function
    Public Function RetrieveVendorClaimFinconTransTerm(ByRef VCTrans As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnVCTrans As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdVCTrans As New SqlCommand

        Try
            o_sqlConnVCTrans.Open()

            With o_sqlCmdVCTrans
                .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
                .Parameters.Add("@LevelTerm", SqlDbType.Int).Value = _LevelTerm
                .CommandType = CommandType.Text
                .CommandText = "VendorClaimFinconRequestTransaction_RetrieveTerm @FkVendorClaim, @LevelTerm"
                .Connection = o_sqlConnVCTrans
            End With

            Dim o_sqlDAVCTrans As New SqlDataAdapter(o_sqlCmdVCTrans)
            o_sqlDAVCTrans.Fill(VCTrans)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnVCTrans.Close()
        End Try
    End Function
    Public Function RetrieveVendorClaimTransTermGL(ByRef VCTrans As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnVCTrans As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdVCTrans As New SqlCommand

        Try
            o_sqlConnVCTrans.Open()

            With o_sqlCmdVCTrans
                .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
                .Parameters.Add("@LevelTerm", SqlDbType.Int).Value = _LevelTerm
                .CommandType = CommandType.Text
                .CommandText = "VendorClaimRequestTransactionGL_RetrieveTerm @FkVendorClaim, @LevelTerm"
                .Connection = o_sqlConnVCTrans
            End With

            Dim o_sqlDAVCTrans As New SqlDataAdapter(o_sqlCmdVCTrans)
            o_sqlDAVCTrans.Fill(VCTrans)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnVCTrans.Close()
        End Try
    End Function
    Public Function RetrieveVendorClaimFinconTransTermGL(ByRef VCTrans As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnVCTrans As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdVCTrans As New SqlCommand

        Try
            o_sqlConnVCTrans.Open()

            With o_sqlCmdVCTrans
                .Parameters.Add("@FkVendorClaim", SqlDbType.BigInt).Value = _Pk
                .Parameters.Add("@LevelTerm", SqlDbType.Int).Value = _LevelTerm
                .CommandType = CommandType.Text
                .CommandText = "VendorClaimFinconRequestTransactionGL_RetrieveTerm @FkVendorClaim, @LevelTerm"
                .Connection = o_sqlConnVCTrans
            End With

            Dim o_sqlDAVCTrans As New SqlDataAdapter(o_sqlCmdVCTrans)
            o_sqlDAVCTrans.Fill(VCTrans)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnVCTrans.Close()
        End Try
    End Function


    Public Function RetrieveVendorClaimRequestSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveVendorClaimFinconRequestSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimFinconRequest_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveVendorClaimRequestSearchPOPUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequestPOPUp_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveVendorClaimFinconRequestSearchPOPUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimFinconRequestPOPUp_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

#Region "Approval"
    Public Function ApproveVendorClaimRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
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

    Public Function PendingVendorClaimRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectVendorClaimRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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


    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _FkBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VendorClaimRequest_GetLastRunningNumber @Branch"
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

End Class
