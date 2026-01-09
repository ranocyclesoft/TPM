Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class TrPettyCashRequest


#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _RequestCode As String
    'Dim _ClaimDate As DateTime
    Dim _FkBranch As Int64
    Dim _FkPKS As Int64
    'Dim _PKS As String
    'Dim _EmployeeName As String
    Dim _Fkbank As Int64
    Dim _BankName As String
    'Dim _AccountNo As String
    'Dim _AccountName As String
    Dim _Remark As String
    Dim _FkClaim As Int64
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
    Dim _NameEmployee As String
    Dim _AmountRequest As Decimal
    Dim _TotalAmount As Decimal
    Dim _PKSRequestEmplpoyee As String
    Dim _AccountNoRequestEcmployee As String
    Dim _AccountNameRequestEmployee As String
    Dim _FkCurrency As Int64
    Dim _CurrencyName As String
    Dim _TransferTo As String
    Dim _RekQNB As String
    Dim _ClaimCode As String
    Dim _ApproveName As String
    Dim _RequestDate As DateTime

#End Region


#Region "Property"
    Public Property RequestDate() As DateTime
        Get
            RequestDate = _RequestDate
        End Get
        Set(ByVal value As DateTime)
            _RequestDate = value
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
    Public Property FkClaim() As Int64
        Get
            FkClaim = _FkClaim
        End Get
        Set(ByVal value As Int64)
            _FkClaim = value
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
    Public Property AmountRequest() As Decimal
        Get
            AmountRequest = _AmountRequest
        End Get
        Set(ByVal value As Decimal)
            _AmountRequest = value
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
    Public Property RekQNB() As String
        Get
            RekQNB = _RekQNB
        End Get
        Set(ByVal value As String)
            _RekQNB = value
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
    Public Property ClaimCode() As String
        Get
            ClaimCode = _ClaimCode
        End Get
        Set(ByVal value As String)
            _ClaimCode = value
        End Set
    End Property
    Public Property AccNameRequestEmployee() As String
        Get
            AccNameRequestEmployee = _AccountNameRequestEmployee
        End Get
        Set(ByVal value As String)
            _AccountNameRequestEmployee = value
        End Set
    End Property
    Public Property AccNoRequestEmployee() As String
        Get
            AccNoRequestEmployee = _AccountNoRequestEcmployee
        End Get
        Set(ByVal value As String)
            _AccountNoRequestEcmployee = value
        End Set
    End Property
    Public Property PKS_RequestClaim() As String
        Get
            PKS_RequestClaim = _PKSRequestEmplpoyee
        End Get
        Set(ByVal value As String)
            _PKSRequestEmplpoyee = value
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
    Public Property ApproveName() As String
        Get
            ApproveName = _ApproveName
        End Get
        Set(ByVal value As String)
            _ApproveName = value
        End Set
    End Property
    Public Property dtRequest() As DataTable
        Get
            dtRequest = _dtStaff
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

    Public Property RequestCode() As String
        Get
            RequestCode = _RequestCode
        End Get
        Set(ByVal value As String)
            _RequestCode = value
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
    Public Property TransferTo() As String
        Get
            TransferTo = _TransferTo
        End Get
        Set(ByVal value As String)
            _TransferTo = value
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


#End Region


#Region "Insert"

    Public Function CreatePettyCashRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@ClaimCode", SqlDbType.VarChar, 50).Value = _RequestCode
            SqlCmd.Parameters.Add("@FkPettyCashRealization", SqlDbType.BigInt).Value = _FkClaim
            SqlCmd.Parameters.Add("@FkPKS", SqlDbType.BigInt).Value = _FkPKS
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 20).Value = _PKSRequestEmplpoyee
            SqlCmd.Parameters.Add("@EmpName", SqlDbType.VarChar, 50).Value = _NameEmployee
            SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _TotalAmount
            SqlCmd.Parameters.Add("@DescriptionPettyCash", SqlDbType.VarChar, 500).Value = _Remark

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PettyCashRequest_Insert @ClaimCode,@FkPettyCashRealization,@FkPKS, @FkBranch, @PKS,@EmpName, @Total,@DescriptionPettyCash, @PIC, @PICBranch, @PICPosition"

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
    Public Function EditPettyCashRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@ClaimCode", SqlDbType.VarChar, 50).Value = _RequestCode
            SqlCmd.Parameters.Add("@ClaimDate", SqlDbType.DateTime).Value = _RequestDate

            SqlCmd.Parameters.Add("@FkPettyCashRealization", SqlDbType.BigInt).Value = _FkClaim
            SqlCmd.Parameters.Add("@FkPKS", SqlDbType.BigInt).Value = _FkPKS
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@PKS", SqlDbType.VarChar, 20).Value = _PKSRequestEmplpoyee
            SqlCmd.Parameters.Add("@EmpName", SqlDbType.VarChar, 50).Value = _NameEmployee
            SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _TotalAmount
            SqlCmd.Parameters.Add("@DescriptionPettyCash", SqlDbType.VarChar, 500).Value = _Remark
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PettyCashRequest_Edit @Pk, @ClaimCode,@ClaimDate, @FkPettyCashRealization, @FkPKS, @FkBranch,@PKS,@EmpName,@Total,@DescriptionPettyCash, @PIC, @PICBranch, @PICPosition"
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
    
#End Region


#Region "Retrieve"
    Public Function RetrievePettyCashRequestByPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PettyCashRequest_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("PettyCashRequestCode")) Then _RequestCode = SqlDr("PettyCashRequestCode")
                If Not IsDBNull(SqlDr("PettyCashRequestDate")) Then _RequestDate = SqlDr("PettyCashRequestDate")
                If Not IsDBNull(SqlDr("FkPettyCashRealization")) Then _FkClaim = SqlDr("FkPettyCashRealization")
                If Not IsDBNull(SqlDr("PettyCashRealizationCode")) Then _ClaimCode = SqlDr("PettyCashRealizationCode")

                If Not IsDBNull(SqlDr("FkEmp")) Then _FkPKS = SqlDr("FkEmp")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")

                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("PKS")) Then _PKSRequestEmplpoyee = SqlDr("PKS")
                If Not IsDBNull(SqlDr("EmployeeName")) Then _NameEmployee = SqlDr("EmployeeName")
                If Not IsDBNull(SqlDr("TotalAmount")) Then _TotalAmount = SqlDr("TotalAmount")
                If Not IsDBNull(SqlDr("DescriptionPettyCash")) Then _Remark = SqlDr("DescriptionPettyCash")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePettyCashRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PettyCashRequest_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrievePettyCashRequestSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 50).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PettyCashRequest_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 5).Value = _FkBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PettyCashRequest_GetLasRunningNumber @Branch"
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

End Class
