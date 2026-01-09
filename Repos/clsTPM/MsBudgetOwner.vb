Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsBudgetOwner

#Region "Variable"
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())

    Dim _Pk As Int64
    Dim _FkUserGroup As Int64
    Dim _BudgetOwner As String
    Dim _GL As String
    Dim _Account As String
    Dim _MappingDOHA As String
    Dim _Budget As Decimal
    Dim _ActualBudget As Decimal
    Dim _DescriptionBudget As String

    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _CreatorBy As String
    Dim _PICName As String
    Dim _LastEditorBy As String
    Dim _LastEditorDate As DateTime
    Dim _ApprovalStatus As String
    Dim _ApprovalRemarks As String
    Dim _ApprovalLevel As Integer
    Dim _AlternateBranch As Int64
    Dim _AlternatePosition As Int64
    Dim _NameUserGroup As String
    Dim _FullName As String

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

    Public Property NameUserGroup() As String
        Get
            NameUserGroup = _NameUserGroup
        End Get
        Set(ByVal value As String)
            _NameUserGroup = value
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
    Public Property BudgetOwner() As String
        Get
            BudgetOwner = _BudgetOwner
        End Get
        Set(ByVal value As String)
            _BudgetOwner = value
        End Set
    End Property

    Public Property FkUserGroup() As Int64
        Get
            FkUserGroup = _FkUserGroup
        End Get
        Set(ByVal value As Int64)
            _FkUserGroup = value
        End Set
    End Property

    Public Property GL() As String
        Get
            GL = _GL
        End Get
        Set(ByVal value As String)
            _GL = value
        End Set
    End Property
    Public Property DescriptionBudget() As String
        Get
            DescriptionBudget = _DescriptionBudget
        End Get
        Set(ByVal value As String)
            _DescriptionBudget = value
        End Set
    End Property

    Public Property Account() As String
        Get
            Account = _Account
        End Get
        Set(ByVal value As String)
            _Account = value
        End Set
    End Property

    Public Property MappingDOHA() As String
        Get
            MappingDOHA = _MappingDOHA
        End Get
        Set(ByVal value As String)
            _MappingDOHA = value
        End Set
    End Property


    Public Property Budget() As Decimal
        Get
            Budget = _Budget
        End Get
        Set(ByVal value As Decimal)
            _Budget = value
        End Set
    End Property


    Public Property ActualBudget() As Decimal
        Get
            ActualBudget = _ActualBudget
        End Get
        Set(ByVal value As Decimal)
            _ActualBudget = value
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

    Public Property PICDate() As DateTime
        Get
            PICDate = _PICDate
        End Get
        Set(ByVal value As DateTime)
            _PICDate = value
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



    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property

    Public Property CreatorBy() As String
        Get
            CreatorBy = _CreatorBy
        End Get
        Set(ByVal value As String)
            _CreatorBy = value
        End Set
    End Property
    Public Property PICName() As String
        Get
            PICName = _PICName
        End Get
        Set(ByVal value As String)
            _PICName = value
        End Set
    End Property
    Public Property LastEditorDate() As DateTime
        Get
            LastEditorDate = _LastEditorDate
        End Get
        Set(ByVal value As DateTime)
            _LastEditorDate = value
        End Set
    End Property
    Public Property LastEditorBy() As String
        Get
            LastEditorBy = _LastEditorBy
        End Get
        Set(ByVal value As String)
            _LastEditorBy = value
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
#End Region

#Region "Insert"
    Public Function CreateBudgetOwner(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@BudgetOwner", SqlDbType.VarChar, 20).Value = _BudgetOwner
            SqlCmd.Parameters.Add("@GL", SqlDbType.VarChar, 50).Value = _GL
            SqlCmd.Parameters.Add("@Account", SqlDbType.VarChar, 200).Value = _Account
            SqlCmd.Parameters.Add("@MappingDOHA", SqlDbType.VarChar, 200).Value = _MappingDOHA
            SqlCmd.Parameters.Add("@Budget", SqlDbType.Decimal).Value = _Budget
            SqlCmd.Parameters.Add("@ActualBudget", SqlDbType.Decimal).Value = _ActualBudget
            SqlCmd.Parameters.Add("@DescriptionBudget", SqlDbType.VarChar, -1).Value = _DescriptionBudget

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetOwner_Insert @BudgetOwner, @GL, @Account, @MappingDOHA, @Budget, @ActualBudget,@DescriptionBudget, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = Convert.ToInt64(SqlDr("Result"))
            End While
            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
            SqlConn.Dispose()
            SqlTransc.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditBudgetOwner(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@BudgetOwner", SqlDbType.VarChar, 20).Value = _BudgetOwner
            SqlCmd.Parameters.Add("@GL_Budget", SqlDbType.VarChar, 50).Value = _GL
            SqlCmd.Parameters.Add("@Account_Budget", SqlDbType.VarChar, 200).Value = _Account
            SqlCmd.Parameters.Add("@MappingDOHA", SqlDbType.VarChar, 200).Value = _MappingDOHA
            SqlCmd.Parameters.Add("@Budget", SqlDbType.Decimal).Value = _Budget
            SqlCmd.Parameters.Add("@Actual_Budget", SqlDbType.Decimal).Value = _ActualBudget
            SqlCmd.Parameters.Add("@Description_Budget", SqlDbType.VarChar, -1).Value = _DescriptionBudget

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetOwner_Edit @Pk, @BudgetOwner, @GL_Budget, @Account_Budget,@MappingDOHA,@Budget,@Actual_Budget,@Description_Budget, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlTransc.Dispose()
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveBudgetOwner(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetOwner_Delete @Pk, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlTransc.Dispose()
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Approval"

    Public Function ApproveBudgetOwner(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetOwner_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlTransc.Dispose()
            SqlConn.Close()
        End Try
    End Function

    Public Function PendingBudgetOwner(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetOwner_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlTransc.Dispose()
            SqlConn.Close()
        End Try
    End Function

    Public Function RejectBudgetOwner(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PaymentRequest_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlTransc.Dispose()
            SqlConn.Close()
        End Try
    End Function

#End Region

#Region "Retrieve"
    Public Function CheckBudgetOwner(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _FkUserGroup
            SqlCmd.Parameters.Add("@GL", SqlDbType.VarChar, 50).Value = _GL
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetOwner_Check @GL"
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

    Public Function RetrieveBudgetOwner(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetOwner_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrieveBudgetOwnerSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@GL", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Account", SqlDbType.VarChar, 200).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetOwner_RetrieveBySearch @GL, @Account, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveBudgetOwnerXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetOwner_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrieveBudgetOwnerPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetOwner_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("BudgetOwner")) Then _BudgetOwner = SqlDr("BudgetOwner")
                If Not IsDBNull(SqlDr("GL_Budget")) Then _GL = SqlDr("GL_Budget")
                If Not IsDBNull(SqlDr("Account_Budget")) Then _Account = SqlDr("Account_Budget")
                If Not IsDBNull(SqlDr("MappingDOHA")) Then _MappingDOHA = SqlDr("MappingDOHA")
                If Not IsDBNull(SqlDr("Budget")) Then _Budget = SqlDr("Budget")
                If Not IsDBNull(SqlDr("Actual_Budget")) Then _ActualBudget = SqlDr("Actual_Budget")
                If Not IsDBNull(SqlDr("Description_Budget")) Then _DescriptionBudget = SqlDr("Description_Budget")
                'If Not IsDBNull(SqlDr("Name_UserGroup")) Then _NameUserGroup = SqlDr("Name_UserGroup")
                'If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                'If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                'If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                'If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                'If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_BudgetOwner")) Then _ApprovalStatus = SqlDr("ApprovalStatus_BudgetOwner")
                If Not IsDBNull(SqlDr("ApprovalRemarks_BudgetOwner")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_BudgetOwner")
                If Not IsDBNull(SqlDr("ApprovalLevel_BudgetOwner")) Then _ApprovalLevel = SqlDr("ApprovalLevel_BudgetOwner")
                'If Not IsDBNull(SqlDr("ApproverBranch_PurchaseRequest")) Then _ApproverBranch = SqlDr("ApproverBranch_PurchaseRequest")
                'If Not IsDBNull(SqlDr("ApproverPosition_PurchaseRequest")) Then _ApproverPosition = SqlDr("ApproverPosition_PurchaseRequest")
                'If Not IsDBNull(SqlDr("AlternateBranch_PurchaseRequest")) Then _AlternateBranch = SqlDr("AlternateBranch_PurchaseRequest")
                'If Not IsDBNull(SqlDr("AlternatePosition_PurchaseRequest")) Then _AlternatePosition = SqlDr("AlternatePosition_PurchaseRequest")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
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

End Class
