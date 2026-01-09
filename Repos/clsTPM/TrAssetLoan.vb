Imports System.Data.SqlClient

Public Class TrAssetLoan
    Implements IDisposable

#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _FkFixedAsset As Int64
    Dim _FkItemGroup As Int64
    Dim _FixedAssetCode As String
    Dim _Status As String
    Dim _FkBranch As Int64
    Dim _LoanBranchName As String
    Dim _FkSection As Int64
    Dim _LoanSectionName As String
    Dim _FkLocation As Int64
    Dim _LoanLocationName As String
    Dim _LoanUser As String
    Dim _DeliverDate As DateTime
    Dim _AcceptBy As String
    Dim _PlanReturnDate As DateTime
    Dim _ActualReturnDate As DateTime
    Dim _ReturnBy As String
    Dim _RestoreBy As String
    Dim _Description As String
    Dim _DeliverDescription As String
    Dim _ReturnDescription As String
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _strSearch3 As String
    Dim _strSearch4 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Month As DateTime
    Dim _Year As DateTime
    Dim _LastNumber As Integer
    Dim _ItemName As String
    Dim _IsFinished As Int64
    Dim _CreatedBy As String
    Dim _ApprovalStatusDesc As String
    Dim _ApprovalIn As DateTime
    Dim _ApprovedBy As String
    Dim _ApprovalRemarks As String
    Dim _Result As String
    Dim _receivedBy As String
    Dim _approvalStatus As String
    Dim _lastEditorBy As String
    Dim _lastEditorDate As DateTime
    Dim _FullName As String


#End Region

#Region "Property"
    Public Property FullName() As String
        Get
            FullName = _FullName
        End Get
        Set(ByVal value As String)
            _FullName = value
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

    Public Property Code() As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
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

    Public ReadOnly Property Result() As String
        Get
            Result = _Result
        End Get
    End Property

    Public Property FkFixedAsset() As Int64
        Get
            FkFixedAsset = _FkFixedAsset
        End Get
        Set(ByVal value As Int64)
            _FkFixedAsset = value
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

    Public Property FixedAssetCode() As String
        Get
            FixedAssetCode = _FixedAssetCode
        End Get
        Set(ByVal value As String)
            _FixedAssetCode = value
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

    Public Property FkBranch() As Int64
        Get
            FkBranch = _FkBranch
        End Get
        Set(ByVal value As Int64)
            _FkBranch = value
        End Set
    End Property

    Public Property LoanBranchName() As String
        Get
            LoanBranchName = _LoanBranchName
        End Get
        Set(ByVal value As String)
            _LoanBranchName = value
        End Set
    End Property

    Public Property FkSection() As Int64
        Get
            FkSection = _FkSection
        End Get
        Set(ByVal value As Int64)
            _FkSection = value
        End Set
    End Property

    Public Property LoanSectionName() As String
        Get
            LoanSectionName = _LoanSectionName
        End Get
        Set(ByVal value As String)
            _LoanSectionName = value
        End Set
    End Property

    Public Property FkLocation() As Int64
        Get
            FkLocation = _FkLocation
        End Get
        Set(ByVal value As Int64)
            _FkLocation = value
        End Set
    End Property

    Public Property LoanLocationName() As String
        Get
            LoanLocationName = _LoanLocationName
        End Get
        Set(ByVal value As String)
            _LoanLocationName = value
        End Set
    End Property

    Public Property LoanUser() As String
        Get
            LoanUser = _LoanUser
        End Get
        Set(ByVal value As String)
            _LoanUser = value
        End Set
    End Property

    Public Property DeliverDate() As DateTime
        Get
            DeliverDate = _DeliverDate
        End Get
        Set(ByVal value As DateTime)
            _DeliverDate = value
        End Set
    End Property

    Public Property AcceptBy() As String
        Get
            AcceptBy = _AcceptBy
        End Get
        Set(ByVal value As String)
            _AcceptBy = value
        End Set
    End Property

    Public Property PlanReturnDate() As DateTime
        Get
            PlanReturnDate = _PlanReturnDate
        End Get
        Set(ByVal value As DateTime)
            _PlanReturnDate = value
        End Set
    End Property

    Public Property ActualReturnDate() As DateTime
        Get
            ActualReturnDate = _ActualReturnDate
        End Get
        Set(ByVal value As DateTime)
            _ActualReturnDate = value
        End Set
    End Property

    Public Property ReturnBy() As String
        Get
            ReturnBy = _ReturnBy
        End Get
        Set(ByVal value As String)
            _ReturnBy = value
        End Set
    End Property

    Public Property RestoreBy() As String
        Get
            RestoreBy = _RestoreBy
        End Get
        Set(ByVal value As String)
            _RestoreBy = value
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

    Public Property DeliverDescription() As String
        Get
            DeliverDescription = _DeliverDescription
        End Get
        Set(ByVal value As String)
            _DeliverDescription = value
        End Set
    End Property

    Public Property ReturnDescription() As String
        Get
            ReturnDescription = _ReturnDescription
        End Get
        Set(ByVal value As String)
            _ReturnDescription = value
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

    Public Property strSearch3() As String
        Get
            strSearch3 = _strSearch3
        End Get
        Set(ByVal value As String)
            _strSearch3 = value
        End Set
    End Property

    Public Property strSearch4() As String
        Get
            strSearch4 = _strSearch4
        End Get
        Set(ByVal value As String)
            _strSearch4 = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property

    Public Property Month() As DateTime
        Get
            Month = _Month
        End Get
        Set(ByVal value As DateTime)
            _Month = value
        End Set
    End Property

    Public Property Year() As DateTime
        Get
            Year = _Year
        End Get
        Set(ByVal value As DateTime)
            _Year = value
        End Set
    End Property

    Public Property LastNumber() As Integer
        Get
            LastNumber = _LastNumber
        End Get
        Set(ByVal value As Integer)
            _LastNumber = value
        End Set
    End Property

    Public Property ItemName() As String
        Get
            ItemName = _ItemName
        End Get
        Set(ByVal value As String)
            _ItemName = value
        End Set
    End Property

    Public Property IsFinished() As Int64
        Get
            IsFinished = _IsFinished
        End Get
        Set(ByVal value As Int64)
            _IsFinished = value
        End Set
    End Property

    Public Property CreatedBy() As String
        Get
            CreatedBy = _CreatedBy
        End Get
        Set(ByVal value As String)
            _CreatedBy = value
        End Set
    End Property

    Public Property ApprovalStatusDesc() As String
        Get
            ApprovalStatusDesc = _ApprovalStatusDesc
        End Get
        Set(ByVal value As String)
            _ApprovalStatusDesc = value
        End Set
    End Property

    Public Property ApprovalIn() As DateTime
        Get
            ApprovalIn = _ApprovalIn
        End Get
        Set(ByVal value As DateTime)
            _ApprovalIn = value
        End Set
    End Property

    Public Property ApprovedBy() As String
        Get
            ApprovedBy = _ApprovedBy
        End Get
        Set(ByVal value As String)
            _ApprovedBy = value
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

    Public Property approvalStatus() As String
        Get
            approvalStatus = _approvalStatus
        End Get
        Set(ByVal value As String)
            _approvalStatus = value
        End Set
    End Property

    Public Property lastEditorBy() As String
        Get
            lastEditorBy = _lastEditorBy
        End Get
        Set(ByVal value As String)
            _lastEditorBy = value
        End Set
    End Property

    Public Property lastEditorDate() As DateTime
        Get
            lastEditorDate = _lastEditorDate
        End Get
        Set(ByVal value As DateTime)
            _lastEditorDate = value
        End Set
    End Property

    Public Property receivedBy() As String
        Get
            receivedBy = _receivedBy
        End Get
        Set(ByVal value As String)
            _receivedBy = value
        End Set
    End Property

#End Region

#Region "Retrieve"

    Public Function RetrieveAssetLoan(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetLoan_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveAssetLoan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetLoan_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_AssetLoan")) Then _Pk = SqlDr("Pk_AssetLoan")
                If Not IsDBNull(SqlDr("Fk_FixedAsset")) Then _FkFixedAsset = SqlDr("Fk_FixedAsset")
                If Not IsDBNull(SqlDr("Code_FixedAsset")) Then _FixedAssetCode = SqlDr("Code_FixedAsset")
                If Not IsDBNull(SqlDr("Description_FixedAsset")) Then _ItemName = SqlDr("Description_FixedAsset")
                If Not IsDBNull(SqlDr("Code_AssetLoan")) Then _Code = SqlDr("Code_AssetLoan")
                If Not IsDBNull(SqlDr("Date_AssetLoan")) Then _TDate = SqlDr("Date_AssetLoan")
                If Not IsDBNull(SqlDr("Fk_Branch_AssetLoan")) Then _FkBranch = SqlDr("Fk_Branch_AssetLoan")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _LoanBranchName = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("Fk_Section_AssetLoan")) Then _FkSection = SqlDr("Fk_Section_AssetLoan")
                If Not IsDBNull(SqlDr("Name_Section")) Then _LoanSectionName = SqlDr("Name_Section")
                If Not IsDBNull(SqlDr("Fk_Location_AssetLoan")) Then _FkLocation = SqlDr("Fk_Location_AssetLoan")
                If Not IsDBNull(SqlDr("Name_Location")) Then _LoanLocationName = SqlDr("Name_Location")
                If Not IsDBNull(SqlDr("DeliverDate_AssetLoan")) Then _DeliverDate = SqlDr("DeliverDate_AssetLoan")
                If Not IsDBNull(SqlDr("PlanReturnDate_AssetLoan")) Then _PlanReturnDate = SqlDr("PlanReturnDate_AssetLoan")
                If Not IsDBNull(SqlDr("ActualReturnDate_AssetLoan")) Then _ActualReturnDate = SqlDr("ActualReturnDate_AssetLoan")
                If Not IsDBNull(SqlDr("Description_AssetLoan")) Then _Description = SqlDr("Description_AssetLoan")
                If Not IsDBNull(SqlDr("Status_AssetLoan")) Then _Status = SqlDr("Status_AssetLoan")
                If Not IsDBNull(SqlDr("IsFinished")) Then _IsFinished = SqlDr("IsFinished")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatedBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _PICBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("LoanUser_AssetLoan")) Then _LoanUser = SqlDr("LoanUser_AssetLoan")

                If Not IsDBNull(SqlDr("DeliverDescription_AssetLoan")) Then _DeliverDescription = SqlDr("DeliverDescription_AssetLoan")
                If Not IsDBNull(SqlDr("ReturnDescription_AssetLoan")) Then _ReturnDescription = SqlDr("ReturnDescription_AssetLoan")
                If Not IsDBNull(SqlDr("AcceptBy_AssetLoan")) Then _AcceptBy = SqlDr("AcceptBy_AssetLoan")
                If Not IsDBNull(SqlDr("ReturnBy_AssetLoan")) Then _ReturnBy = SqlDr("ReturnBy_AssetLoan")
                If Not IsDBNull(SqlDr("ReceivedBy_AssetLoan")) Then _RestoreBy = SqlDr("ReceivedBy_AssetLoan")
                If Not IsDBNull(SqlDr("DeliverDate_AssetLoan")) Then
                    _DeliverDate = SqlDr("DeliverDate_AssetLoan")
                Else
                    _DeliverDate = DateTime.Today.ToString("dd-MMM-yyyy")
                End If

                If Not IsDBNull(SqlDr("ActualReturnDate_AssetLoan")) Then
                    _ActualReturnDate = SqlDr("ActualReturnDate_AssetLoan")
                Else
                    _ActualReturnDate = DateTime.Today.ToString("dd-MMM-yyyy")
                End If

                If Not IsDBNull(SqlDr("creatorBy")) Then CreatedBy = SqlDr("creatorBy")
                If Not IsDBNull(SqlDr("lastEditorBy")) Then lastEditorBy = SqlDr("lastEditorBy")
                If Not IsDBNull(SqlDr("lastEditorDate")) Then lastEditorDate = SqlDr("lastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_AssetLoan")) Then ApprovalRemarks = SqlDr("ApprovalRemarks_AssetLoan")
                If Not IsDBNull(SqlDr("ApprovalStatus_AssetLoan")) Then approvalStatus = SqlDr("ApprovalStatus_AssetLoan")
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

    Public Function RetrieveAssetLoanSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetLoan_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _FkBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetLoan_GetLasRunningNumber @Branch"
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
#End Region

#Region "Insert"
    Public Function CreateAssetLoan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TDate
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = _Status
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = _FkSection
            SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _FkLocation
            SqlCmd.Parameters.Add("@LoanUser", SqlDbType.VarChar, 50).Value = _LoanUser
            SqlCmd.Parameters.Add("@PlanReturnDate", SqlDbType.DateTime).Value = _PlanReturnDate
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = " AssetLoan_Insert @FkFixedAsset, @FkItemGroup, @Code, @Date, @Status, @FkBranch, " & _
                                 " @FkSection, @FkLocation, @LoanUser, @PlanReturnDate, @Description, " & _
                                 " @PIC, @PICBranch, @PICPosition"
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
#End Region

#Region "Edit"
    Public Function EditAssetLoan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            If _Status = "OPEN" Then

                SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _FkFixedAsset
                SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
                SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
                SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = _Status
                SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
                SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = _FkSection
                SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _FkLocation
                SqlCmd.Parameters.Add("@LoanUser", SqlDbType.VarChar, 50).Value = _LoanUser
                SqlCmd.Parameters.Add("@PlanReturnDate", SqlDbType.DateTime).Value = _PlanReturnDate
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
                SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
                SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
                SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
                SqlCmd.Parameters.Add("@approvalStatus", SqlDbType.VarChar, 50).Value = _approvalStatus
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetLoan_Edit @Pk, @FkFixedAsset, @FkItemGroup, @Code, @Status, @FkBranch, " & _
                                                   " @FkSection, @FkLocation, @LoanUser, @PlanReturnDate, " & _
                                                   " @Description, @PIC, @PICBranch, @PICPosition, @approvalStatus"

            ElseIf _Status = "TRANSFER" Then
                SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@AcceptBy", SqlDbType.VarChar, 50).Value = _AcceptBy
                SqlCmd.Parameters.Add("@DeliverDate", SqlDbType.DateTime).Value = _DeliverDate
                SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = _Status
                SqlCmd.Parameters.Add("@DeliverDescription", SqlDbType.VarChar, -1).Value = _DeliverDescription
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetLoan_Transfer @Pk, @AcceptBy, @DeliverDate, @Status, @DeliverDescription"
            ElseIf _Status = "RETURN" Then
                SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@ReceivedBy", SqlDbType.VarChar, 50).Value = _RestoreBy
                SqlCmd.Parameters.Add("@ReturnBy", SqlDbType.VarChar, 50).Value = _ReturnBy
                SqlCmd.Parameters.Add("@ActualReturn", SqlDbType.DateTime).Value = _ActualReturnDate
                SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = _Status
                SqlCmd.Parameters.Add("@ReturnDescription", SqlDbType.VarChar, -1).Value = _ReturnDescription
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetLoan_Return @Pk, @ReceivedBy, @ReturnBy, @ActualReturn, @Status, @ReturnDescription"
            End If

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

    Public Function RejectAssetLoan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.Parameters.Add("@ApprovedBy", SqlDbType.VarChar, 100).Value = _ApprovedBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalAssetLoan_Reject @Pk, @ApprovalRemarks, @ApprovedBy, @PICBranch"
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

    Public Function PendingAssetLoan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.Parameters.Add("@ApprovedBy", SqlDbType.VarChar, 100).Value = _ApprovedBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalAssetLoan_Pending @Pk, @ApprovalRemarks, @ApprovedBy, @PICBranch"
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

    Public Function ApproveAssetLoan(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = _ApprovalRemarks
            SqlCmd.Parameters.Add("@ApprovedBy", SqlDbType.VarChar, 100).Value = _ApprovedBy
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalAssetLoan_Approve @Pk, @ApprovalRemarks, @ApprovedBy, @PICBranch, @PICPosition"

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
#End Region

#Region "Delete"
    Public Function CancelAssetLoan(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "AssetLoan_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "approval"

    Public Function AssetLoan_approve(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDr As SqlDataReader

        Try

            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = Pk
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = PICBy
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = PICBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = PICPosition
            o_sqlCmd.Parameters.Add("@approvalRemarks", SqlDbType.VarChar, -1).Value = ApprovalRemarks
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "AssetLoan_approve @pk, @pic, @picBranch, @picPosition, @approvalRemarks"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlDr = o_sqlCmd.ExecuteReader

            While o_sqlDr.Read
                If Not IsDBNull(o_sqlDr("Result")) Then Pk = o_sqlDr("Result")
            End While

            o_sqlDr.Close()

            If Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            o_sqlTransc.Commit()

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            o_sqlTransc.Rollback()
            Return False
        Finally
            o_sqlConn.Close()
            o_sqlConn.Dispose()
            o_sqlTransc.Dispose()
            o_sqlCmd.Dispose()
        End Try

    End Function

    Public Function AssetLoan_pending(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_SqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_SqlCmd.Transaction = o_sqlTransc
            o_SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = Pk
            o_SqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = PICBy
            o_SqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = PICBranch
            o_SqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = PICPosition
            o_SqlCmd.Parameters.Add("@approvalRemarks", SqlDbType.VarChar, -1).Value = ApprovalRemarks
            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "AssetLoan_pending @pk, @pic, @picBranch, @picPosition, @approvalRemarks"
            o_SqlCmd.Connection = o_sqlConn
            o_SqlCmd.ExecuteNonQuery()

            o_sqlTransc.Commit()

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            o_sqlTransc.Rollback()
            Return False
        Finally
            o_sqlConn.Close()
            o_sqlConn.Dispose()
            o_sqlTransc.Dispose()
            o_SqlCmd.Dispose()
        End Try

    End Function

    Public Function AssetLoan_reject(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_SqlTransc As SqlTransaction = Nothing
        Dim o_SqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_SqlTransc = o_sqlConn.BeginTransaction
            o_SqlCmd.Transaction = o_SqlTransc
            o_SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = Pk
            o_SqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = PICBy
            o_SqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = PICBranch
            o_SqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = PICPosition
            o_SqlCmd.Parameters.Add("@approvalRemarks", SqlDbType.VarChar, -1).Value = ApprovalRemarks
            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "AssetLoan_reject @pk, @pic, @picBranch, @picPosition, @approvalRemarks"
            o_SqlCmd.Connection = o_sqlConn
            o_SqlCmd.ExecuteNonQuery()

            o_SqlTransc.Commit()

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            o_SqlTransc.Rollback()
            Return False
        Finally
            o_sqlConn.Close()
            o_sqlConn.Dispose()
            o_SqlTransc.Dispose()
            o_SqlCmd.Dispose()
        End Try

    End Function

#End Region

    Private disposedValue As Boolean = False        ' To detect redundant calls
    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: free other state (managed objects).
            End If

            ' TODO: free your own state (unmanaged objects).
            ' TODO: set large fields to null.
        End If
        Me.disposedValue = True
    End Sub

#Region " IDisposable Support "
    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

End Class
