Imports System.Data.SqlClient

Public Class TrPurchaseRequest
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _FkBranch As Int64
    Dim _FkItemGroup As Int64

    Dim _FkEmployee As Int64
    Dim _PKS As String
    Dim _NameEmployee As String

    Dim _Description As String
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
    Dim _Version As Integer
    Dim _dtItem As DataTable
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _strSearch3 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As String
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
    Dim _isHeadOffice As String
    Dim _ProcurementType As String
    Dim _dtInventoryDocumentDetail As DataTable
    Dim _OtherBranch As Boolean
    Dim _FullName As String
    Dim _dtPKS As DataTable
    Dim _ApproveName As String
    Dim _StartDate As Date
    Dim _EndDate As Date
    Dim _BatasMin As String
    Dim _BatasMax As String

    Dim _dtBudget As DataTable
    Dim _TotalPR As Decimal





#End Region

#Region "Property"
    Public Property dtBudget() As DataTable
        Get
            dtBudget = _dtBudget
        End Get
        Set(ByVal value As DataTable)
            _dtBudget = value
        End Set
    End Property
    Public Property TotalPR() As Decimal
        Get
            TotalPR = _TotalPR
        End Get
        Set(ByVal value As Decimal)
            _TotalPR = value
        End Set
    End Property

    Public Property StartDate() As Date
        Get
            StartDate = _StartDate
        End Get
        Set(ByVal value As Date)
            _StartDate = value
        End Set
    End Property


    Public Property EndDate() As Date
        Get
            EndDate = _EndDate
        End Get
        Set(ByVal value As Date)
            _EndDate = value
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
    Public Property OtherBranch() As Boolean
        Get
            OtherBranch = _OtherBranch
        End Get
        Set(ByVal value As Boolean)
            _OtherBranch = value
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
    Public Property dtPKS() As DataTable
        Get

            dtPKS = _dtPKS
        End Get
        Set(ByVal value As DataTable)
            _dtPKS = value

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
    Public Property ApproveName() As String
        Get
            ApproveName = _ApproveName
        End Get
        Set(ByVal value As String)
            _ApproveName = value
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
    Public Property ProcurementType() As String
        Get
            ProcurementType = _ProcurementType
        End Get
        Set(ByVal value As String)
            _ProcurementType = value
        End Set
    End Property

    Public Property TDate() As DateTime
        Get
            TDate = _TDate
        End Get
        Set(ByVal value As DateTime)
            _TDate = value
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

    Public Property FkItemGroup() As Int64
        Get
            FkItemGroup = _FkItemGroup
        End Get
        Set(ByVal value As Int64)
            _FkItemGroup = value
        End Set
    End Property
    Public Property FkEmployee() As Int64
        Get
            FkEmployee = _FkEmployee
        End Get
        Set(ByVal value As Int64)
            _FkEmployee = value
        End Set
    End Property

    Public Property PKS() As String
        Get
            PKS = _PKS
        End Get
        Set(ByVal value As String)
            _PKS = value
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

    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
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

    Public Property dtItem() As DataTable
        Get
            dtItem = _dtItem
        End Get
        Set(ByVal value As DataTable)
            _dtItem = value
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

    Public Property IsHeadOffice() As String
        Get
            IsHeadOffice = _isHeadOffice
        End Get
        Set(ByVal value As String)
            _isHeadOffice = value
        End Set
    End Property

    Public Property BatasMin() As String
        Get
            BatasMin = _BatasMin
        End Get
        Set(ByVal value As String)
            _BatasMin = value
        End Set
    End Property
    Public Property BatasMax() As String
        Get
            BatasMax = _BatasMax
        End Get
        Set(ByVal value As String)
            _BatasMax = value
        End Set
    End Property
#End Region

#Region "Retrieve"


    Public Function CheckStock(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_CheckStock @Pk"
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

    Public Function RetrieveReportPRDetail(ByRef dsDataReport As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = _StartDate
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = _EndDate

            'SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            'SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ReportPRDetail_RetrieveAll @StartDate,@EndDate"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataReport)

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
    Public Function CheckPurchaseRequestReceive(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_CheckReceive @PkBranch"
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

    Public Function CheckPurchaseRequest(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Check @Code"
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

    Public Function RetrievePurchaseRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrievePurchaseRequestPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_RetrieveAllPop @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_PurchaseRequest")) Then _Code = SqlDr("Code_PurchaseRequest")
                If Not IsDBNull(SqlDr("Date_PurchaseRequest")) Then _TDate = SqlDr("Date_PurchaseRequest")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_ItemGroup")) Then _FkItemGroup = SqlDr("Fk_ItemGroup")

                If Not IsDBNull(SqlDr("Fk_Employee")) Then _FkEmployee = SqlDr("Fk_Employee")
                If Not IsDBNull(SqlDr("PKS")) Then _PKS = SqlDr("PKS")
                If Not IsDBNull(SqlDr("Name_Employee")) Then _NameEmployee = SqlDr("Name_Employee")


                If Not IsDBNull(SqlDr("ProcurementType")) Then _ProcurementType = SqlDr("ProcurementType")
                If Not IsDBNull(SqlDr("OtherBranch")) Then _OtherBranch = SqlDr("OtherBranch")

                If Not IsDBNull(SqlDr("Description_PurchaseRequest")) Then _Description = SqlDr("Description_PurchaseRequest")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_PurchaseRequest")) Then _ApprovalStatus = SqlDr("ApprovalStatus_PurchaseRequest")
                If Not IsDBNull(SqlDr("ApprovalRemarks_PurchaseRequest")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_PurchaseRequest")
                If Not IsDBNull(SqlDr("ApprovalLevel_PurchaseRequest")) Then _ApprovalLevel = SqlDr("ApprovalLevel_PurchaseRequest")
                If Not IsDBNull(SqlDr("ApproverBranch_PurchaseRequest")) Then _ApproverBranch = SqlDr("ApproverBranch_PurchaseRequest")
                If Not IsDBNull(SqlDr("ApproverPosition_PurchaseRequest")) Then _ApproverPosition = SqlDr("ApproverPosition_PurchaseRequest")
                If Not IsDBNull(SqlDr("AlternateBranch_PurchaseRequest")) Then _AlternateBranch = SqlDr("AlternateBranch_PurchaseRequest")
                If Not IsDBNull(SqlDr("AlternatePosition_PurchaseRequest")) Then _AlternatePosition = SqlDr("AlternatePosition_PurchaseRequest")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("Code_ItemGroup")) Then _CodeItemGroup = SqlDr("Code_ItemGroup")
                If Not IsDBNull(SqlDr("Name_ItemGroup")) Then _NameItemGroup = SqlDr("Name_ItemGroup")
                If Not IsDBNull(SqlDr("CodeApproverBranch")) Then _CodeApproverBranch = SqlDr("CodeApproverBranch")
                If Not IsDBNull(SqlDr("NameApproverBranch")) Then _NameApproverBranch = SqlDr("NameApproverBranch")
                If Not IsDBNull(SqlDr("CodeAlternateBranch")) Then _CodeAlternateBranch = SqlDr("CodeAlternateBranch")
                If Not IsDBNull(SqlDr("NameAlternateBranch")) Then _NameAlternateBranch = SqlDr("NameAlternateBranch")
                If Not IsDBNull(SqlDr("CodeApproverPosition")) Then _CodeApproverPosition = SqlDr("CodeApproverPosition")
                If Not IsDBNull(SqlDr("NameApproverPosition")) Then _NameApproverPosition = SqlDr("NameApproverPosition")
                If Not IsDBNull(SqlDr("CodeAlternatePosition")) Then _CodeAlternatePosition = SqlDr("CodeAlternatePosition")
                If Not IsDBNull(SqlDr("NameAlternatePosition")) Then _NameAlternatePosition = SqlDr("NameAlternatePosition")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("ApproveName")) Then _ApproveName = SqlDr("ApproveName")
                If Not IsDBNull(SqlDr("TotalPR")) Then _TotalPR = SqlDr("TotalPR")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePurchaseRequestSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseRequest_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrievePRSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@Name2", SqlDbType.VarChar, 100).Value = _strSearch3

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Search @Code, @Name,@Name2, @SearchTerm, @CurrentPage, @OrderTerm"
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



    Public Function RetrievePurchaseRequestSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, -1).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Search @BySearch, @TxtSearch"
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


    Public Function PRDocumentDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FKPRDocument", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "PurchaseRequestDocument_Retrieve @FKPRDocument"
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



    Public Function RetrievePurchaseRequestBudget(ByRef PRBudget As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConnPRBudget As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmdPRBudget As New SqlCommand

        Try
            o_sqlConnPRBudget.Open()

            With o_sqlCmdPRBudget
                .Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk

                .CommandType = CommandType.Text
                .CommandText = "PurchaseRequestBudget_Retrieve @FkPurchaseRequest"
                .Connection = o_sqlConnPRBudget
            End With

            Dim o_sqlDAPRBudget As New SqlDataAdapter(o_sqlCmdPRBudget)
            o_sqlDAPRBudget.Fill(PRBudget)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConnPRBudget.Close()
        End Try
    End Function

    Public Function RetrievePurchaseRequestDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestDetail_RetrieveAll @Pk"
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

    Public Function RetrievePurchaseRequestCardRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_PurchaseRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestCardRequest_RetrieveAll @Fk_PurchaseRequest"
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


    Public Function RetrievePurchaseRequestEmployeeDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PkPurchaseRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestEmployeeDetail_RetrieveAll @PkPurchaseRequest"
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
    Public Function CreatePurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup

            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@ProcurementType", SqlDbType.VarChar, 20).Value = _ProcurementType

            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@OtherBranch", SqlDbType.Bit).Value = _OtherBranch

            SqlCmd.Parameters.Add("@TotalPR", SqlDbType.Decimal).Value = _TotalPR

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Insert @Code, @FkBranch, @FkItemGroup,@FkEmployee,@ProcurementType, @Description, @PIC, @PICBranch, @PICPosition,@OtherBranch,@TotalPR"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Item").ToString
                SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtItem.Rows(i).Item("Name_PurchaseRequestDetail").ToString
                SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = _dtItem.Rows(i).Item("NeedDate_PurchaseRequestDetail").ToString
                SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _dtItem.Rows(i).Item("User_PurchaseRequestDetail").ToString
                SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Section").ToString
                SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Location").ToString
                SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Qty_PurchaseRequestDetail").ToString
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("Description_PurchaseRequestDetail").ToString

               
                SqlCmd.Parameters.Add("@AssetNonAsset", SqlDbType.VarChar, 15).Value = _dtItem.Rows(i).Item("AssetNonAsset").ToString

               
                SqlCmd.Parameters.Add("@ITNonIT", SqlDbType.VarChar, 15).Value = _dtItem.Rows(i).Item("ITNonIT").ToString

                SqlCmd.Parameters.Add("@ItemGroupAsset", SqlDbType.VarChar, 50).Value = _dtItem.Rows(i).Item("ItemGroupAsset").ToString




                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseRequestDetail_Insert @FkPurchaseRequest, @FkItem, @Name, @NeedDate, @User, @FkSection, @FkLocation, @Qty, @Description, @AssetNonAsset,@ITNonIT,@ItemGroupAsset"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next


            For i As Integer = 0 To _dtPKS.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_PurchaseRequest", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _dtPKS.Rows(i).Item("Fk_Employee").ToString
                SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 50).Value = _dtPKS.Rows(i).Item("MobilePhone").ToString
                SqlCmd.Parameters.Add("@QtyCard", SqlDbType.Int).Value = _dtPKS.Rows(i).Item("QtyCard").ToString
                SqlCmd.Parameters.Add("@Ext", SqlDbType.VarChar, 10).Value = _dtPKS.Rows(i).Item("Ext").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseRequest_CardInsert @Fk_PurchaseRequest, @Fk_Employee, @MobilePhone, @QtyCard,@Ext"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next


            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PRDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PurchaseRequestDocument_insert" & _
                                            " @Fk_PRDocument_Id," & _
                                            " @documentNo," & _
                                            " @fileName," & _
                                            " @contentType," & _
                                            " @isiFile," & _
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'Dim TotalBudget As Decimal = 0
            For i As Integer = 0 To _dtBudget.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtBudget.Rows(i).Item(0).ToString) Then
                    SqlCmd = New SqlCommand
                    With SqlCmd
                        .Transaction = SqlTransc
                        .Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk
                        .Parameters.Add("@FkBudgetRecord", SqlDbType.BigInt).Value = _dtBudget.Rows(i).Item(0)
                        'TotalBudget = TotalBudget + _dtBudget.Rows(i).Item(2)

                        .Parameters.Add("@BudgetAmount", SqlDbType.Decimal).Value = _dtBudget.Rows(i).Item(2)

                        '.Parameters.Add("@BudgetTotal", SqlDbType.Decimal).Value = TotalBudget
                        '.Parameters.Add("@Price", SqlDbType.Decimal).Value = _TotalPR

                        .CommandType = CommandType.Text
                        .CommandText = "PurchaseRequestBudget_Insert @FkPurchaseRequest,@FkBudgetRecord, @BudgetAmount" ',@budgettotal,@price"
                        .Connection = SqlConn


                        .ExecuteNonQuery()
                    End With
                End If
            Next

            'idupin lagi klo finance ok
            'If Not String.IsNullOrEmpty(_dtBudget.Rows.Item(0).ToString) Then

            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@isPR", SqlDbType.BigInt).Value = _Pk

            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "PurchaseRequest_Reduction @isPR"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'End If


            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditPurchaseRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try

            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup

            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@ProcurementType", SqlDbType.VarChar, 20).Value = _ProcurementType

            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@OtherBranch", SqlDbType.Bit).Value = _OtherBranch

            SqlCmd.Parameters.Add("@TotalPR", SqlDbType.Decimal).Value = _TotalPR

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Edit @Pk, @Code, @FkBranch, @FkItemGroup,@FkEmployee,@ProcurementType, @Description, @PIC, @PICBranch, @PICPosition,@OtherBranch,@TotalPR"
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
            SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestDetail_Delete @FkPurchaseRequest"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Item").ToString
                SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtItem.Rows(i).Item("Name_PurchaseRequestDetail").ToString
                SqlCmd.Parameters.Add("@NeedDate", SqlDbType.DateTime).Value = _dtItem.Rows(i).Item("NeedDate_PurchaseRequestDetail").ToString
                SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _dtItem.Rows(i).Item("User_PurchaseRequestDetail").ToString
                SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Section").ToString
                SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Location").ToString
                SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Qty_PurchaseRequestDetail").ToString
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("Description_PurchaseRequestDetail").ToString

                SqlCmd.Parameters.Add("@AssetNonAsset", SqlDbType.VarChar, 15).Value = _dtItem.Rows(i).Item("AssetNonAsset").ToString


                SqlCmd.Parameters.Add("@ITNonIT", SqlDbType.VarChar, 15).Value = _dtItem.Rows(i).Item("ITNonIT").ToString

                SqlCmd.Parameters.Add("@ItemGroupAsset", SqlDbType.VarChar, 50).Value = _dtItem.Rows(i).Item("ItemGroupAsset").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseRequestDetail_Insert @FkPurchaseRequest, @FkItem, @Name, @NeedDate, @User, @FkSection, @FkLocation, @Qty, @Description, @AssetNonAsset,@ITNonIT,@ItemGroupAsset"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_PurchaseRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_CardDELETE @Fk_PurchaseRequest"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()


            For i As Integer = 0 To _dtPKS.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Fk_PurchaseRequest", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Fk_Employee", SqlDbType.BigInt).Value = _dtPKS.Rows(i).Item("Fk_Employee").ToString
                SqlCmd.Parameters.Add("@MobilePhone", SqlDbType.VarChar, 50).Value = _dtPKS.Rows(i).Item("MobilePhone").ToString
                SqlCmd.Parameters.Add("@QtyCard", SqlDbType.Int).Value = _dtPKS.Rows(i).Item("QtyCard").ToString
                SqlCmd.Parameters.Add("@Ext", SqlDbType.VarChar, 10).Value = _dtPKS.Rows(i).Item("Ext").ToString

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseRequest_CardInsert @Fk_PurchaseRequest, @Fk_Employee, @MobilePhone, @QtyCard, @Ext"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next



            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_PRDocument_Id", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestDocument_delete @Fk_PRDocument_Id"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()




            For i As Integer = 0 To _dtInventoryDocumentDetail.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@Fk_PRDocument_Id", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                    SqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = _dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                    SqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                    SqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = _dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                    SqlCmd.Parameters.Add("@FileSize", SqlDbType.Int).Value = _dtInventoryDocumentDetail.Rows(i).Item("FileSize")

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "PurchaseRequestDocument_insert" & _
                                            " @Fk_PRDocument_Id," & _
                                            " @documentNo," & _
                                            " @fileName," & _
                                            " @contentType," & _
                                            " @isiFile," & _
                                            " @FileSize"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestBudget_Delete @FkPurchaseRequest"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            SqlDr.Close()

            'Dim TotalBudget As Decimal = 0
            For i As Integer = 0 To _dtBudget.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtBudget.Rows(i).Item("Fk_BudgetRecord").ToString) Then
                    SqlCmd = New SqlCommand
                    With SqlCmd
                        .Transaction = SqlTransc
                        .Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _Pk
                        .Parameters.Add("@FkBudgetRecord", SqlDbType.BigInt).Value = _dtBudget.Rows(i).Item("Fk_BudgetRecord")
                        'TotalBudget = TotalBudget + _dtBudget.Rows(i).Item("Total_BudgetAmount")
                        .Parameters.Add("@BudgetAmount", SqlDbType.Decimal).Value = _dtBudget.Rows(i).Item("Total_BudgetAmount")
                        '.Parameters.Add("@BudgetTotal", SqlDbType.Decimal).Value = TotalBudget
                        '.Parameters.Add("@Price", SqlDbType.Decimal).Value = _TotalPR
                        .CommandType = CommandType.Text
                        .CommandText = "PurchaseRequestBudget_Insert @FkPurchaseRequest,@FkBudgetRecord, @BudgetAmount" ',@budgettotal,@price"
                        .Connection = SqlConn
                        .ExecuteNonQuery()
                    End With
                End If
            Next


            'idupin lagi klo finance ok
            'SqlCmd = New SqlCommand
            'SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@isPR", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "PurchaseRequest_ReductionDelete @isPR"
            'SqlCmd.Connection = SqlConn
            'SqlDr = SqlCmd.ExecuteReader
            'SqlDr.Close()

            'If Not String.IsNullOrEmpty(_dtBudget.Rows.Item("Fk_BudgetRecord").ToString) Then
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@isPR", SqlDbType.BigInt).Value = _Pk

            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "PurchaseRequest_Reduction @isPR"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'End If

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            _dtInventoryDocumentDetail.Dispose()

            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemovePurchaseRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseRequest_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "Approval"
    Public Function ApprovePurchaseRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseRequest_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function PendingPurchaseRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseRequest_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectPurchaseRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseRequest_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
            SqlCmd.CommandText = "PurchaseRequest_GetLasRunningNumber @Branch"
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

    Public Function GetPurhaseRequestDateOrder(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequestDateOrder"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("BatasMin")) And Not IsDBNull(SqlDr("BatasMax")) Then
                    _BatasMin = SqlDr("BatasMin")
                    _BatasMax = SqlDr("BatasMax")
                End If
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
