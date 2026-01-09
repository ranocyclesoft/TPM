Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class TrStaffClaimRequest
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _ClaimCode As String
    Dim _ClaimDate As DateTime
    Dim _FkBranch As Int64
    Dim _FkPKS As Int64
    'Dim _PKS As String
    'Dim _EmployeeName As String
    Dim _Fkbank As Int64
    Dim _BankName As String
    'Dim _AccountNo As String
    'Dim _AccountName As String
    Dim _Remark As String
    Dim _CADAccess As Integer
    Dim _CADValue As Decimal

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
    Dim _ApprovalbyFincon As String
    Dim _ApprovalRemarksFincon As String
    Dim _ApprovalLevel As Integer
    Dim _ApproverBranch As Int64
    Dim _ApproverPosition As Int64
    Dim _AlternateBranch As Int64
    Dim _AlternatePosition As Int64


    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _strSearch3 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _Result1 As String
    Dim _CodeItemGroup As String
    Dim _NameItemGroup As String
    Dim _CodeBranch As String
    Dim _NameBranch As String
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
    Dim _AmountStaffClaim As Decimal
    Dim _InvoiceNo_StaffClaim As String
    Dim _InvoiceDate_StaffClaim As Date
    Dim _TotalAmount As Decimal
    Dim _dtEntertainment As DataTable
    Dim _PKSStaffEmplpoyee As String
    Dim _AccountNoStaffEcmployee As String
    Dim _AccountNameStaffEmployee As String
    Dim _FkCurrency As Int64
    Dim _CurrencyName As String
    Dim _isHeadOffice As String
    Dim _FkGL As Int64
    Dim _ApproveName As String
    Dim _FkClaim As Int64
    Dim _StartDate As DateTime
    Dim _EndDate As DateTime
    Dim _UpdateBy As String
    Dim _UpdateDate As DateTime
#End Region

#Region "Property"
    Public Property CADValue() As Decimal
        Get
            CADValue = _CADValue
        End Get
        Set(ByVal value As Decimal)
            _CADValue = value
        End Set
    End Property
    Public Property CADAccess() As Integer
        Get
            CADAccess = _CADAccess
        End Get
        Set(ByVal value As Integer)
            _CADAccess = value
        End Set
    End Property

    Public Property IsHeadOffice() As String
        Get
            IsHeadOffice = _isHeadOffice
        End Get
        Set(ByVal value As String)
            _isHeadOffice = value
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
    Public Property FkGL() As Int64
        Get
            FkGL = _FkGL
        End Get
        Set(ByVal value As Int64)
            _FkGL = value
        End Set
    End Property
    Public Property FkPKS() As Int64
        Get
            FkPKS = _FkPKS
        End Get
        Set(ByVal value As Int64)
            _FkPKS = value
        End Set
    End Property
    Public Property FkCurrency() As Int64
        Get
            FkCurrency = _FkCurrency
        End Get
        Set(ByVal value As Int64)
            _FkCurrency = value
        End Set
    End Property
    Public Property FkBank() As Int64
        Get
            FkBank = _Fkbank
        End Get
        Set(ByVal value As Int64)
            _Fkbank = value
        End Set
    End Property
    Public Property AmountStaffClaim() As Decimal
        Get
            AmountStaffClaim = _AmountStaffClaim
        End Get
        Set(ByVal value As Decimal)
            _AmountStaffClaim = value
        End Set
    End Property
    Public Property TotalAmount() As Decimal
        Get
            TotalAmount = _TotalAmount
        End Get
        Set(ByVal value As Decimal)
            _TotalAmount = value
        End Set
    End Property

    Public Property BankName() As String
        Get
            BankName = _BankName
        End Get
        Set(ByVal value As String)
            _BankName = value
        End Set
    End Property
    Public Property CurrencyName() As String
        Get
            CurrencyName = _CurrencyName
        End Get
        Set(ByVal value As String)
            _CurrencyName = value
        End Set
    End Property
    Public Property AccNameStaffEmployee() As String
        Get
            AccNameStaffEmployee = _AccountNameStaffEmployee
        End Get
        Set(ByVal value As String)
            _AccountNameStaffEmployee = value
        End Set
    End Property
    Public Property AccNoStaffEmployee() As String
        Get
            AccNoStaffEmployee = _AccountNoStaffEcmployee
        End Get
        Set(ByVal value As String)
            _AccountNoStaffEcmployee = value
        End Set
    End Property
    Public Property PKS_StaffClaim() As String
        Get
            PKS_StaffClaim = _PKSStaffEmplpoyee
        End Get
        Set(ByVal value As String)
            _PKSStaffEmplpoyee = value
        End Set
    End Property
    Public Property InvoiceDate_StaffClaim() As String
        Get
            InvoiceDate_StaffClaim = _InvoiceDate_StaffClaim
        End Get
        Set(ByVal value As String)
            _InvoiceDate_StaffClaim = value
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

    Public Property dtStaff() As DataTable
        Get
            dtStaff = _dtStaff
        End Get
        Set(ByVal value As DataTable)
            _dtStaff = value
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
    Public Property dtEntertainment() As DataTable
        Get
            dtEntertainment = _dtEntertainment
        End Get
        Set(ByVal value As DataTable)
            _dtEntertainment = value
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
    Public Property FkClaim() As Int64
        Get
            FkClaim = _FkClaim
        End Get
        Set(ByVal value As Int64)
            _FkClaim = value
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

    Public Property Remark() As String
        Get
            Remark = _Remark
        End Get
        Set(ByVal value As String)
            _Remark = value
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
    'Public Property FkBudgetOwner() As Int64
    '    Get
    '        FkBudgetOwner = _FkBudgetOwner
    '    End Get
    '    Set(ByVal value As Int64)
    '        _FkBudgetOwner = value
    '    End Set
    'End Property
    'Public Property PaymentTo() As Int64
    '    Get
    '        PaymentTo = _PaymentTo
    '    End Get
    '    Set(ByVal value As Int64)
    '        _PaymentTo = value
    '    End Set
    'End Property



    Public ReadOnly Property CreatorBranch() As Int64
        Get
            CreatorBranch = _CreatorBranch
        End Get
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
    Public Property ApprovalbyFincon() As String
        Get
            ApprovalbyFincon = _ApprovalbyFincon
        End Get
        Set(ByVal value As String)
            _ApprovalbyFincon = value
        End Set
    End Property
    Public Property ApprovalRemarksFincon() As String
        Get
            ApprovalRemarksFincon = _ApprovalRemarksFincon
        End Get
        Set(ByVal value As String)
            _ApprovalRemarksFincon = value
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
    Public Property strSearch3() As String
        Get
            strSearch3 = _strSearch3
        End Get
        Set(ByVal value As String)
            _strSearch3 = value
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

    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property
    Public ReadOnly Property Result1() As String
        Get
            Result1 = _Result1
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

    Public Property ApproveName() As String
        Get
            ApproveName = _ApproveName
        End Get
        Set(ByVal value As String)
            _ApproveName = value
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
    Public Property EndDate() As DateTime
        Get
            EndDate = _EndDate
        End Get
        Set(ByVal value As DateTime)
            _EndDate = value
        End Set
    End Property

    Public Property UpdateBy() As String
        Get
            UpdateBy = _UpdateBy
        End Get
        Set(ByVal value As String)
            _UpdateBy = value
        End Set
    End Property
    Public Property UpdateDate() As DateTime
        Get
            UpdateDate = _UpdateDate
        End Get
        Set(ByVal value As DateTime)
            _UpdateDate = value
        End Set
    End Property

#End Region

#Region "Insert"
    Public Function CreateStaffClaimRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ClaimCode", SqlDbType.VarChar, 50).Value = _ClaimCode
            'SqlCmd.Parameters.Add("@ClaimDate", SqlDbType.DateTime).Value = _ClaimDate
            SqlCmd.Parameters.Add("@Remark", SqlDbType.VarChar, 200).Value = _Remark
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            'SqlCmd.Parameters.Add("@FkBudgetOwner", SqlDbType.BigInt).Value = _FkBudgetOwner
            SqlCmd.Parameters.Add("@FkPKS", SqlDbType.BigInt).Value = _FkPKS
            SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 20).Value = _PKSStaffEmplpoyee
            SqlCmd.Parameters.Add("@EmpName", SqlDbType.VarChar, 50).Value = _NameEmployee
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _Fkbank
            SqlCmd.Parameters.Add("@BankName", SqlDbType.VarChar, 100).Value = _BankName
            SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 20).Value = _AccountNoStaffEcmployee
            SqlCmd.Parameters.Add("@AccName", SqlDbType.VarChar, 100).Value = _AccountNameStaffEmployee
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _TotalAmount

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequest_Insert @ClaimCode, @Remark,@FkBranch,@FkPKS, @PKS,@EmpName,@FkBank,@BankName,@AccNo,@AccName,@FkCurrency, @Total, @PIC, @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtStaff.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_StaffClaimRequest", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@TransactionType_StaffClaim", SqlDbType.VarChar, 50).Value = _dtStaff.Rows(i).Item("TransactionType").ToString
                SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtStaff.Rows(i).Item("TransactionDate").ToString
                SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _dtStaff.Rows(i).Item("Location").ToString
                'SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtStaff.Rows(i).Item("FkCurrency").ToString
                SqlCmd.Parameters.Add("@Amount_StaffClaim", SqlDbType.Decimal).Value = _dtStaff.Rows(i).Item("Amount").ToString
                SqlCmd.Parameters.Add("@Description_StaffClaim", SqlDbType.VarChar, 50).Value = _dtStaff.Rows(i).Item("Purpose").ToString
                SqlCmd.Parameters.Add("@Comment", SqlDbType.VarChar, -1).Value = _dtStaff.Rows(i).Item("Comment").ToString
                SqlCmd.Parameters.Add("@NoGl", SqlDbType.VarChar, 20).Value = _dtStaff.Rows(i).Item("No_GL").ToString
                SqlCmd.Parameters.Add("@FkGl", SqlDbType.BigInt).Value = _dtStaff.Rows(i).Item("Fk_GL").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "StaffClaimRequestDetail_Insert @Fk_StaffClaimRequest, @TransactionType_StaffClaim, @Date, @Location,@Amount_StaffClaim, @Description_StaffClaim, @Comment, @NoGl, @FkGl"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            For i As Integer = 0 To _dtEntertainment.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtEntertainment.Rows(i).Item("Detail_Name").ToString) Then


                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_StaffClaimRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@Detail", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("Detail_Name").ToString
                    SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("Position_Name").ToString
                    SqlCmd.Parameters.Add("@FkCompany", SqlDbType.BigInt).Value = _dtEntertainment.Rows(i).Item("Fk_Company").ToString
                    SqlCmd.Parameters.Add("@Business", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("Business_Type").ToString
                    SqlCmd.Parameters.Add("@Venue", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("Venue").ToString
                    SqlCmd.Parameters.Add("@Entertainment", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("EntertainmentType").ToString


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "StaffClaimRequestEntertainment_Insert @Fk_StaffClaimRequest, @Detail, @Position, @FkCompany, @Business,@Venue,@Entertainment"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next



            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_StaffClaimRequest_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "StaffClaimRequestDocument_insert" &
                                            " @Fk_StaffClaimRequest_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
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
            SqlConn.Dispose()

            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditStaffClaimRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.Parameters.Add("@ClaimCode", SqlDbType.VarChar, 50).Value = _ClaimCode
            SqlCmd.Parameters.Add("@Remark", SqlDbType.VarChar, 200).Value = _Remark
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            'SqlCmd.Parameters.Add("@FkBudgetOwner", SqlDbType.BigInt).Value = _FkBudgetOwner
            SqlCmd.Parameters.Add("@FkPKS", SqlDbType.BigInt).Value = _FkPKS
            SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 20).Value = _PKSStaffEmplpoyee
            SqlCmd.Parameters.Add("@EmpName", SqlDbType.VarChar, 50).Value = _NameEmployee
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _Fkbank
            SqlCmd.Parameters.Add("@BankName", SqlDbType.VarChar, 100).Value = _BankName
            SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 20).Value = _AccountNoStaffEcmployee
            SqlCmd.Parameters.Add("@AccName", SqlDbType.VarChar, 100).Value = _AccountNameStaffEmployee
            SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _FkCurrency
            SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _TotalAmount
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequest_Edit @Pk, @Remark,@FkBranch,@FkPKS, @PKS,@EmpName,@FkBank,@BankName,@AccNo,@AccName,@FkCurrency, @Total, @PIC, @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_StaffClaimRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequestDetail_Delete @Fk_StaffClaimRequest"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtStaff.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_StaffClaimRequest", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@TransactionType_StaffClaim", SqlDbType.VarChar, 100).Value = _dtStaff.Rows(i).Item("TransactionType_StaffClaim").ToString
                SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtStaff.Rows(i).Item("TransactionDate").ToString
                SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 50).Value = _dtStaff.Rows(i).Item("Location").ToString
                'SqlCmd.Parameters.Add("@FkCurrency", SqlDbType.BigInt).Value = _dtStaff.Rows(i).Item("FkCurrency").ToString
                SqlCmd.Parameters.Add("@Amount_StaffClaim", SqlDbType.Decimal).Value = _dtStaff.Rows(i).Item("Amount_StaffClaim").ToString
                SqlCmd.Parameters.Add("@Description_StaffClaim", SqlDbType.VarChar, 50).Value = _dtStaff.Rows(i).Item("Purpose").ToString
                SqlCmd.Parameters.Add("@Comment", SqlDbType.VarChar, -1).Value = _dtStaff.Rows(i).Item("Comment").ToString
                SqlCmd.Parameters.Add("@NoGl", SqlDbType.VarChar, 20).Value = _dtStaff.Rows(i).Item("No_GL").ToString
                SqlCmd.Parameters.Add("@FkGl", SqlDbType.BigInt).Value = _dtStaff.Rows(i).Item("Fk_GL").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "StaffClaimRequestDetail_Insert @Fk_StaffClaimRequest, @TransactionType_StaffClaim, @Date, @Location,@Amount_StaffClaim, @Description_StaffClaim, @Comment,@NoGl, @FkGl"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_StaffClaimRequest_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequestEntertainment_Delete @Fk_StaffClaimRequest_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtEntertainment.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtEntertainment.Rows(i).Item("Detail_Name").ToString) Then


                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_StaffClaimRequest", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@Detail", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("Detail_Name").ToString
                    SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("Position_Name").ToString
                    SqlCmd.Parameters.Add("@FkCompany", SqlDbType.BigInt).Value = _dtEntertainment.Rows(i).Item("Fk_Company").ToString
                    SqlCmd.Parameters.Add("@Business", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("Business_Type").ToString

                    SqlCmd.Parameters.Add("@Venue", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("Venue").ToString
                    SqlCmd.Parameters.Add("@Entertainment", SqlDbType.VarChar, 50).Value = _dtEntertainment.Rows(i).Item("Entertainment_Type").ToString


                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "StaffClaimRequestEntertainment_Insert @Fk_StaffClaimRequest, @Detail, @Position, @FkCompany, @Business,@Venue,@Entertainment"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If

            Next

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_StaffClaimRequest_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequestDocument_delete @Fk_StaffClaimRequest_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_StaffClaimRequest_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "StaffClaimRequestDocument_insert" &
                                            " @Fk_StaffClaimRequest_Id," &
                                            " @documentNo," &
                                            " @fileName," &
                                            " @contentType," &
                                            " @isiFile," &
                                            " @FileSize"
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
            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()
            'SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveStaffClaimRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "StaffClaimRequest_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
    Public Function RetreiveDate(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ParameterWindow_Retrieve"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_ParameterWindow")) Then _Pk = SqlDr("Pk_ParameterWindow")
                If Not IsDBNull(SqlDr("StartDate_ParameterWindow")) Then _StartDate = SqlDr("StartDate_ParameterWindow")
                If Not IsDBNull(SqlDr("EndDate_ParameterWindow")) Then _EndDate = SqlDr("EndDate_ParameterWindow")
                If Not IsDBNull(SqlDr("Last_UpdateBy")) Then _UpdateBy = SqlDr("Last_UpdateBy")
                If Not IsDBNull(SqlDr("Last_UpdateDate")) Then _UpdateDate = SqlDr("Last_UpdateDate")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckIsHeadOffice(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckIsHeadOffice @FkBranch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("IsHeadOffice")) Then _isHeadOffice = SqlDr("IsHeadOffice")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckStaffClaim(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _ClaimCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequest_Check @Code"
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
    Public Function RetrieveStaffClaimEmployee(ByRef DsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaim_RetrieveEmployee @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("PKS")) Then _PKSStaffEmplpoyee = SqlDr("PKS")
                'If Not IsDBNull(SqlDr("Name_Employee")) Then _NameEmployee = SqlDr("Name_Employee")
                'If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                'If Not IsDBNull(SqlDr("Level_Employee")) Then _LevelEmployee = SqlDr("Level_Employee")
                'If Not IsDBNull(SqlDr("PositionEnglish")) Then _PositionEnglish = SqlDr("PositionEnglish")
                ' If Not IsDBNull(SqlDr("PositionIndonesia")) Then _PositionIndonesia = SqlDr("PositionIndonesia")
                'If Not IsDBNull(SqlDr("OfficeEmail")) Then _OfficeEmail = SqlDr("OfficeEmail")
                'If Not IsDBNull(SqlDr("OfficeAddress")) Then _OfficeAddress = SqlDr("OfficeAddress")
                'If Not IsDBNull(SqlDr("Phone")) Then _Phone = SqlDr("Phone")
                'If Not IsDBNull(SqlDr("Ext")) Then _Ext = SqlDr("Ext")
                'If Not IsDBNull(SqlDr("Fax")) Then _Fax = SqlDr("Fax")
                'If Not IsDBNull(SqlDr("MobilePhone")) Then _MobilePhone = SqlDr("MobilePhone")
                'If Not IsDBNull(SqlDr("CardType")) Then _CardType = SqlDr("CardType")
                'If Not IsDBNull(SqlDr("QNBBankAccount")) Then _QNBBankAccount = SqlDr("QNBBankAccount")
                If Not IsDBNull(SqlDr("AccountNo")) Then _AccountNoStaffEcmployee = SqlDr("AccountNo")
                If Not IsDBNull(SqlDr("AccountName")) Then _AccountNameStaffEmployee = SqlDr("AccountName")
                If Not IsDBNull(SqlDr("CADAccess")) Then _CADAccess = SqlDr("CADAccess")
                If Not IsDBNull(SqlDr("CADValue")) Then _CADValue = SqlDr("CADValue")
                'If Not IsDBNull(SqlDr("Grade")) Then _Grade = SqlDr("Grade")
                'If Not IsDBNull(SqlDr("GradeValue")) Then _GradeValue = SqlDr("GradeValue")
                'If Not IsDBNull(SqlDr("Description_Employee")) Then _DescriptionEmployee = SqlDr("Description_Employee")
                'If Not IsDBNull(SqlDr("Fk_LevelHead")) Then _FkLevelHead = SqlDr("Fk_LevelHead")
                'If Not IsDBNull(SqlDr("LevelHead")) Then _LevelHead = SqlDr("LevelHead")

                'If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveStaffClaimRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequest_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveStaffClaimRequestPOPUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequestPOPUp_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveStaffClaimRealizationPOPUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRealizationPOPUp_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveStaffClaimRequestPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequest_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("ClaimCode")) Then _ClaimCode = SqlDr("ClaimCode")
                If Not IsDBNull(SqlDr("ClaimDate")) Then _ClaimDate = SqlDr("ClaimDate")
                If Not IsDBNull(SqlDr("FkBranch")) Then _FkBranch = SqlDr("FkBranch")
                If Not IsDBNull(SqlDr("Remark")) Then _Remark = SqlDr("Remark")

                'If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("FkBranch")) Then _FkBranch = SqlDr("FkBranch")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")

                'If Not IsDBNull(SqlDr("Account_Budget")) Then _AccountBudget = SqlDr("Account_Budget")

                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")

                If Not IsDBNull(SqlDr("ApprovalStatus_StaffClaim")) Then _ApprovalStatus = SqlDr("ApprovalStatus_StaffClaim")

                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")

                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")

                If Not IsDBNull(SqlDr("ApprovalRemarks_StaffClaim")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_StaffClaim")

                If Not IsDBNull(SqlDr("Amount_StaffClaim")) Then _AmountStaffClaim = SqlDr("Amount_StaffClaim")

                If Not IsDBNull(SqlDr("TotalAmount")) Then _TotalAmount = SqlDr("TotalAmount")

                If Not IsDBNull(SqlDr("FkEmp")) Then _FkPKS = SqlDr("FkEmp")
                If Not IsDBNull(SqlDr("PKS")) Then _PKSStaffEmplpoyee = SqlDr("PKS")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _NameEmployee = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("FkBank")) Then _Fkbank = SqlDr("FkBank")
                If Not IsDBNull(SqlDr("BankName")) Then _BankName = SqlDr("BankName")
                If Not IsDBNull(SqlDr("AccountNo")) Then _AccountNoStaffEcmployee = SqlDr("AccountNo")
                If Not IsDBNull(SqlDr("AccountName")) Then _AccountNameStaffEmployee = SqlDr("AccountName")
                If Not IsDBNull(SqlDr("FkCurrency")) Then _FkCurrency = SqlDr("FkCurrency")
                If Not IsDBNull(SqlDr("Name_Currency")) Then _CurrencyName = SqlDr("Name_Currency")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("ApproveName")) Then _ApproveName = SqlDr("ApproveName")
                If Not IsDBNull(SqlDr("Approval_by_Fincon")) Then _ApprovalbyFincon = SqlDr("Approval_by_Fincon")
                If Not IsDBNull(SqlDr("Approval_Remarks_Fincon")) Then _ApprovalRemarksFincon = SqlDr("Approval_Remarks_Fincon")
                'If Not IsDBNull(SqlDr("Fk_StaffClaimRequest")) Then _FkClaim = SqlDr("Fk_StaffClaimRequest")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveStaffClaimRequestDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_StaffClaimRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequestDetail_RetrieveAll @Fk_StaffClaimRequest"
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
    Public Function RetrieveStaffClaimRequestEntertainment(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_StaffClaimRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequestEntertainment_RetrieveAll @Fk_StaffClaimRequest"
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
    Public Function StaffClaimDocumentDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@Fk_StaffClaimRequest_Id", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "StaffClaimRequestDocument_Retrieve @Fk_StaffClaimRequest_Id"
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


    Public Function RetrieveStaffClaimRequestSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "StaffClaimRequest_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    'Public Function RetrieveStaffClaimRequestSearchPOPUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
    '        SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _strSearch2
    '        SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _strSearch3
    '        SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
    '        SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
    '        SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "StaffClaimRequestPOPUp_RetrieveBySearch @Code, @Date, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveStaffClaimSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            'SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            'SqlCmd.Parameters.Add("@Name2", SqlDbType.VarChar, 100).Value = _strSearch3

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequestPOPUp_RetrieveBySearch @Code, @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrieveStaffClaimRealizationSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            'SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            'SqlCmd.Parameters.Add("@Name2", SqlDbType.VarChar, 100).Value = _strSearch3

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRealizationPOPUp_RetrieveBySearch @Code, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function ApproveBFStaffClaimRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            'SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            'SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            'SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequest_ApproveBF @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#Region "Approval"
    Public Function ApproveStaffClaimRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "StaffClaimRequest_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function PendingStaffClaimRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "StaffClaimRequest_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectStaffClaimRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "StaffClaimRequest_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 5).Value = _FkBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "StaffClaimRequest_GetLasRunningNumber @Branch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Result1 = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditGridTransaction(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        'Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            For i As Integer = 0 To _dtStaff.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_StaffClaimRequest", SqlDbType.BigInt).Value = _dtStaff.Rows(i).Item("Fk_StaffClaimRequest").ToString
                SqlCmd.Parameters.Add("@Approval_by_Fincon", SqlDbType.VarChar, 50).Value = _dtStaff.Rows(i).Item("Approval_by_Fincon").ToString
                SqlCmd.Parameters.Add("@Approval_Remarks_Fincon", SqlDbType.VarChar, 1000).Value = _ApprovalRemarksFincon & _dtStaff.Rows(i).Item("Approval_Remarks_Fincon").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "StaffClaimRequest_UpdateApprovalFincon @Fk_StaffClaimRequest,@Approval_by_Fincon,@Approval_Remarks_Fincon"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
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

End Class