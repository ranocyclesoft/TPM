Imports System.Data.SqlClient

Public Class TrAssetMutation
    Implements IDisposable

#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _FkFixedAsset As Int64
    Dim _FkPurchaseReceive As Int64
    Dim _FkExpedition As Int64
    Dim _SourceBranch As Int64
    Dim _SourceBranchName As String
    Dim _DestinationBranch As Int64
    Dim _DestinationBranchName As String
    Dim _DestinationUser As String
    Dim _DestinationSection As Int64
    Dim _DestinationSectionName As String
    Dim _DestinationLocation As Int64
    Dim _DestinationLocationName As String
    Dim _SendDate As DateTime
    Dim _SendRemarks As String
    Dim _ReceiveDate As DateTime
    Dim _ReceiveRemarks As String
    Dim _Status As String
    Dim _Description As String
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _FixedAssetCode As String
    Dim _MutationBranchName As String
    Dim _MutationSectionName As String
    Dim _ItemName As String
    Dim _SisaNilaiBuku As Int64
    Dim _OriginBranchName As String
    Dim _ApprovalStatusDesc As String
    Dim _CreatedBy As String
    Dim _ApprovalRemarks As String
    Dim _ApprovedBy As String
    Dim _approvalStatus As String
    Dim _lastEditorBy As String
    Dim _lastEditorDate As DateTime
    Dim _ReturnDescription As String
    Dim _Result As String
    Dim _CodePurchaseReceive As String
    Dim _FullName As String
    Dim _FABranchCode As String
    Dim _FABranchName As String
    Dim _FkItemGroup As Int64
    Dim _ItemGroupName As String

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
    Public Property FullName() As String
        Get
            FullName = _FullName
        End Get
        Set(ByVal value As String)
            _FullName = value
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

    Public Property FkFixedAsset() As Int64
        Get
            FkFixedAsset = _FkFixedAsset
        End Get
        Set(ByVal value As Int64)
            _FkFixedAsset = value
        End Set
    End Property

    Public Property FkPurchaseReceive() As Int64
        Get
            FkPurchaseReceive = _FkPurchaseReceive
        End Get
        Set(ByVal value As Int64)
            _FkPurchaseReceive = value
        End Set
    End Property

    Public Property FkExpedition() As Int64
        Get
            FkExpedition = _FkExpedition
        End Get
        Set(ByVal value As Int64)
            _FkExpedition = value
        End Set
    End Property
    Public Property SourceBranch() As Int64
        Get
            SourceBranch = _SourceBranch
        End Get
        Set(ByVal value As Int64)
            _SourceBranch = value
        End Set
    End Property

    Public Property SourceBranchName() As String
        Get
            SourceBranchName = _SourceBranchName
        End Get
        Set(ByVal value As String)
            _SourceBranchName = value
        End Set
    End Property
    Public Property DestinationBranch() As Int64
        Get
            DestinationBranch = _DestinationBranch
        End Get
        Set(ByVal value As Int64)
            _DestinationBranch = value
        End Set
    End Property

    Public Property DestinationUser() As String
        Get
            DestinationUser = _DestinationUser
        End Get
        Set(ByVal value As String)
            _DestinationUser = value
        End Set
    End Property

    Public Property DestinationSection() As Int64
        Get
            DestinationSection = _DestinationSection
        End Get
        Set(ByVal value As Int64)
            _DestinationSection = value
        End Set
    End Property

    Public Property DestinationLocation() As Int64
        Get
            DestinationLocation = _DestinationLocation
        End Get
        Set(ByVal value As Int64)
            _DestinationLocation = value
        End Set
    End Property

    Public Property DestinationBranchName() As String
        Get
            DestinationBranchName = _DestinationBranchName
        End Get
        Set(ByVal value As String)
            _DestinationBranchName = value
        End Set
    End Property

    Public Property DestinationSectionName() As String
        Get
            DestinationSectionName = _DestinationSectionName
        End Get
        Set(ByVal value As String)
            _DestinationSectionName = value
        End Set
    End Property

    Public Property DestinationLocationName() As String
        Get
            DestinationLocationName = _DestinationLocationName
        End Get
        Set(ByVal value As String)
            _DestinationLocationName = value
        End Set
    End Property

    Public Property SendDate() As DateTime
        Get
            SendDate = _SendDate
        End Get
        Set(ByVal value As DateTime)
            _SendDate = value
        End Set
    End Property

    Public Property SendRemarks() As String
        Get
            SendRemarks = _SendRemarks
        End Get
        Set(ByVal value As String)
            _SendRemarks = value
        End Set
    End Property

    Public Property ReceiveDate() As DateTime
        Get
            ReceiveDate = _ReceiveDate
        End Get
        Set(ByVal value As DateTime)
            _ReceiveDate = value
        End Set
    End Property

    Public Property ReceiveRemarks() As String
        Get
            ReceiveRemarks = _ReceiveRemarks
        End Get
        Set(ByVal value As String)
            _ReceiveRemarks = value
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

    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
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

    Public Property ReturnDescription() As String
        Get
            ReturnDescription = _ReturnDescription
        End Get
        Set(ByVal value As String)
            _ReturnDescription = value
        End Set
    End Property

    Public Property Result() As String
        Get
            Result = _Result
        End Get
        Set(ByVal value As String)
            _Result = value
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

    Public Property MutationSectionName() As String
        Get
            MutationSectionName = _MutationSectionName
        End Get
        Set(ByVal value As String)
            _MutationSectionName = value
        End Set
    End Property

    Public Property MutationBranchName() As String
        Get
            MutationBranchName = _MutationBranchName
        End Get
        Set(ByVal value As String)
            _MutationBranchName = value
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

    Public Property SisaNilaiBuku() As Int64
        Get
            SisaNilaiBuku = _SisaNilaiBuku
        End Get
        Set(ByVal value As Int64)
            _SisaNilaiBuku = value
        End Set
    End Property

    Public Property OriginBranchName() As String
        Get
            OriginBranchName = _OriginBranchName
        End Get
        Set(ByVal value As String)
            _OriginBranchName = value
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

    Public Property CreatedBy() As String
        Get
            CreatedBy = _CreatedBy
        End Get
        Set(ByVal value As String)
            _CreatedBy = value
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

    Public Property CodePurchaseReceive() As String
        Get
            CodePurchaseReceive = _CodePurchaseReceive
        End Get
        Set(ByVal value As String)
            _CodePurchaseReceive = value
        End Set
    End Property
    Public Property FABranchCode() As String
        Get
            FABranchCode = _FABranchCode
        End Get
        Set(ByVal value As String)
            _FABranchCode = value
        End Set
    End Property
    Public Property FABranchName() As String
        Get
            FABranchName = _FABranchName
        End Get
        Set(ByVal value As String)
            _FABranchName = value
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
    Public Property ItemGroupName() As String
        Get
            ItemGroupName = _ItemGroupName
        End Get
        Set(ByVal value As String)
            _ItemGroupName = value
        End Set
    End Property

#End Region

#Region "Retrieve"
    Public Function RetrieveAssetMutation(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_AssetMutation")) Then _Code = SqlDr("Code_AssetMutation")
                If Not IsDBNull(SqlDr("Date_AssetMutation")) Then _TDate = SqlDr("Date_AssetMutation")

                If Not IsDBNull(SqlDr("Fk_ItemGroup")) Then _FkItemGroup = SqlDr("Fk_ItemGroup")
                If Not IsDBNull(SqlDr("Name_ItemGroup")) Then _ItemGroupName = SqlDr("Name_ItemGroup")

                If Not IsDBNull(SqlDr("Fk_FixedAsset")) Then _FkFixedAsset = SqlDr("Fk_FixedAsset")
                If Not IsDBNull(SqlDr("sourceBranchName")) Then _OriginBranchName = SqlDr("sourceBranchName")
                If Not IsDBNull(SqlDr("FACode")) Then _FixedAssetCode = SqlDr("FACode")
                If Not IsDBNull(SqlDr("Name_FixedAsset")) Then _ItemName = SqlDr("Name_FixedAsset")
                If Not IsDBNull(SqlDr("SourceBranch_AssetMutation")) Then _SourceBranch = SqlDr("SourceBranch_AssetMutation")
                If Not IsDBNull(SqlDr("FABranchCode")) Then _FABranchCode = SqlDr("FABranchCode")
                If Not IsDBNull(SqlDr("FABranchName")) Then _FABranchName = SqlDr("FABranchName")
                If Not IsDBNull(SqlDr("DestinationUser_AssetMutation")) Then _DestinationUser = SqlDr("DestinationUser_AssetMutation")
                If Not IsDBNull(SqlDr("Fk_Branch_AssetMutation")) Then _DestinationBranch = SqlDr("Fk_Branch_AssetMutation")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _DestinationBranchName = SqlDr("Name_Branch")

                '--Sebelum CR July 2019
                'If Not IsDBNull(SqlDr("Fk_Section_AssetMutation")) Then _DestinationSection = SqlDr("Fk_Section_AssetMutation")
                'If Not IsDBNull(SqlDr("Name_Section")) Then _DestinationSectionName = SqlDr("Name_Section")
                'If Not IsDBNull(SqlDr("Fk_Location_AssetMutation")) Then _DestinationLocation = SqlDr("Fk_Location_AssetMutation")
                'If Not IsDBNull(SqlDr("Name_Location")) Then _DestinationLocationName = SqlDr("Name_Location")

                If Not IsDBNull(SqlDr("SendDate_AssetMutation")) Then _SendDate = SqlDr("SendDate_AssetMutation")
                If Not IsDBNull(SqlDr("SendRemarks_AssetMutation")) Then _SendRemarks = SqlDr("SendRemarks_AssetMutation")
                If Not IsDBNull(SqlDr("ReceiveDate_AssetMutation")) Then _ReceiveDate = SqlDr("ReceiveDate_AssetMutation")
                If Not IsDBNull(SqlDr("ReceiveRemarks_AssetMutation")) Then _ReceiveRemarks = SqlDr("ReceiveRemarks_AssetMutation")

                If Not IsDBNull(SqlDr("creatorBy")) Then CreatedBy = SqlDr("creatorBy")
                If Not IsDBNull(SqlDr("lastEditorBy")) Then lastEditorBy = SqlDr("lastEditorBy")
                If Not IsDBNull(SqlDr("lastEditorDate")) Then lastEditorDate = SqlDr("lastEditorDate")
                If Not IsDBNull(SqlDr("ApprovalRemarks_AssetMutation")) Then ApprovalRemarks = SqlDr("ApprovalRemarks_AssetMutation")
                If Not IsDBNull(SqlDr("ApprovalStatus_AssetMutation")) Then approvalStatus = SqlDr("ApprovalStatus_AssetMutation")

                If Not IsDBNull(SqlDr("Description_AssetMutation")) Then _Description = SqlDr("Description_AssetMutation")
                If Not IsDBNull(SqlDr("Code_PurchaseReceive")) Then _CodePurchaseReceive = SqlDr("Code_PurchaseReceive")
                If Not IsDBNull(SqlDr("Fk_PurchaseReceive")) Then _FkPurchaseReceive = SqlDr("Fk_PurchaseReceive")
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

    Public Function RetrieveAssetMutationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "AssetMutation_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function GetLastNumberAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 50).Value = _PICBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_GetLasRunningNumber @Branch"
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
    Public Function CreateAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TDate
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _FkPurchaseReceive
            'SqlCmd.Parameters.Add("@FkExpedition", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@SourceBranch", SqlDbType.BigInt).Value = _SourceBranch
            SqlCmd.Parameters.Add("@DestinationBranch", SqlDbType.BigInt).Value = _DestinationBranch
            SqlCmd.Parameters.Add("@DestinationUser", SqlDbType.VarChar, 50).Value = _DestinationUser
            'SqlCmd.Parameters.Add("@DestinationSection", SqlDbType.BigInt).Value = 0
            'SqlCmd.Parameters.Add("@DestinationLocation", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetMutation_Insert @Code, @Date, @FkItemGroup, @FkFixedAsset,@FkPurchaseReceive, @SourceBranch,  @DestinationBranch, @DestinationUser, " & _
                                " @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If


            SqlDr.Close()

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
    Public Function EditAssetMutation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            If _Status = "OPEN" Then
                SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
                SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TDate
                'SqlCmd.Parameters.Add("@FkExpedition", SqlDbType.BigInt).Value = 0
                SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
                SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _FkFixedAsset
                SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _FkPurchaseReceive
                SqlCmd.Parameters.Add("@SourceBranch", SqlDbType.BigInt).Value = _SourceBranch
                SqlCmd.Parameters.Add("@DestinationBranch", SqlDbType.BigInt).Value = _DestinationBranch
                SqlCmd.Parameters.Add("@DestinationUser", SqlDbType.VarChar, 50).Value = _DestinationUser
                'SqlCmd.Parameters.Add("@DestinationSection", SqlDbType.BigInt).Value = _DestinationSection
                'SqlCmd.Parameters.Add("@DestinationLocation", SqlDbType.BigInt).Value = _DestinationLocation
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
                SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
                SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
                SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
                SqlCmd.Parameters.Add("@ApprovalStatus", SqlDbType.VarChar, 50).Value = _approvalStatus

                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetMutation_Edit @Pk, @Code, @Date, @FkItemGroup, @FkFixedAsset, @FkPurchaseReceive, @SourceBranch, @DestinationBranch, @DestinationUser " & _
                                ",@Description, @PIC, @PICBranch, @PICPosition, @ApprovalStatus"
            ElseIf _Status = "SEND" Then
                SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkExpedition", SqlDbType.BigInt).Value = _FkExpedition
                SqlCmd.Parameters.Add("@SendDate", SqlDbType.DateTime).Value = _SendDate
                SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = _Status
                SqlCmd.Parameters.Add("@SendRemarks", SqlDbType.VarChar, -1).Value = _SendRemarks
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetMutation_Send @Pk, @FkExpedition, @SendDate, @Status, @SendRemarks"
            ElseIf _Status = "RECEIVE" Then
                SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@ReceiveDate", SqlDbType.DateTime).Value = _ReceiveDate
                SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 10).Value = _Status
                SqlCmd.Parameters.Add("@ReceiveRemarks", SqlDbType.VarChar, -1).Value = _ReceiveRemarks
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetMutation_Receive @Pk, @ReceiveDate, @Status, @ReceiveRemarks"
            End If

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
    Public Function CancelAssetMutation(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "AssetMutation_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

    Public Function AssetMutation_approve(ByRef s_strErrorMessage As String) As Boolean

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
            o_sqlCmd.CommandText = "AssetMutation_approve @pk, @pic, @picBranch, @picPosition, @approvalRemarks"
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

    Public Function AssetMutation_pending(ByRef s_strErrorMessage As String) As Boolean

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
            o_SqlCmd.CommandText = "AssetMutation_pending @pk, @pic, @picBranch, @picPosition, @approvalRemarks"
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

    Public Function AssetMutation_reject(ByRef s_strErrorMessage As String) As Boolean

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
            o_SqlCmd.CommandText = "AssetMutation_reject @pk, @pic, @picBranch, @picPosition, @approvalRemarks"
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
