Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsFixedAsset
    Implements IDisposable

#Region "Variable"
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())

    Dim _Pk As Int64
    Dim _FkPurchaseReceive As Int64
    Dim _FkAssetRegistration As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _DateFixedAsset As DateTime
    Dim _AssetType As String
    Dim _User As String
    Dim _FkItemGroup As Int64
    Dim _FkItem As Int64
    Dim _FkBranch As Int64
    Dim _FkLocation As Int64
    Dim _FkSection As Int64
    Dim _Status As Int64
    Dim _Acquisitionprice As Decimal
    Dim _BenefitPeriod As Integer
    Dim _Description As String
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
    Dim _strSearch5 As String
    Dim _strSearch6 As String
    Dim _strSearch7 As String


    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As String
    Dim _CodePurchaseReceive As String
    Dim _DatePurchaseReceive As DateTime
    Dim _CodeItem As String
    Dim _NameItem As String
    Dim _CodeBranch As String
    Dim _NameBranch As String
    Dim _CodeLocation As String
    Dim _NameLocation As String
    Dim _CodeSection As String
    Dim _NameSection As String
    Dim _CodeItemGroup As String
    Dim _NameItemGroup As String

    Dim _ApprovalStatus As String
    Dim _ApprovalRemarks As String
    Dim _CodeBranchAprover As Integer
    Dim _CodePositionAprover As Integer
    Dim _CodeAlternateBranchAprover As Integer
    Dim _CodeAlternatePositionAprover As Integer
    Dim _AprovalLevel As Integer
    Dim _CreateNextProcess As Integer

    Dim _CreatorBy As String
    Dim _CreatorBranch As String
    Dim _CreatorPosition As String
    Dim _CreatorDate As DateTime
    Dim _LastEditorBy As String
    Dim _LastEditorBranch As String
    Dim _LastEditorPosition As String
    Dim _LastEditorDate As DateTime

    Dim _Year As String
    Dim _FAStatusCode As String
    Dim _FAStatusName As String

    Dim _CodeAssetRegistration As String
    Dim _DateAssetRegistration As DateTime

    Dim _LastStatus As String
    Dim _ModifiedStatus As String
    Dim _FullName As String

    Dim _ResidueValueFA As Decimal
    Dim _TypeFA As String
    Dim _ActiveFA As Integer
    Dim _VersionPrinted As Integer


#End Region

#Region "Property"
    Public Property VersionPrinted() As Integer
        Get
            VersionPrinted = _VersionPrinted
        End Get
        Set(ByVal value As Integer)
            _VersionPrinted = value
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

    Public Property TypeFA() As String
        Get
            TypeFA = _TypeFA
        End Get
        Set(ByVal value As String)
            _TypeFA = value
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

    Public Property FkAssetRegistration() As Int64
        Get
            FkAssetRegistration = _FkAssetRegistration
        End Get
        Set(ByVal value As Int64)
            _FkAssetRegistration = value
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

    Public Property Name() As String
        Get
            Name = _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property DateFixedAsset() As DateTime
        Get
            DateFixedAsset = _DateFixedAsset
        End Get
        Set(ByVal value As DateTime)
            _DateFixedAsset = value
        End Set
    End Property

    Public Property AssetType() As String
        Get
            AssetType = _AssetType
        End Get
        Set(ByVal value As String)
            _AssetType = value
        End Set
    End Property

    Public Property User() As String
        Get
            User = _User
        End Get
        Set(ByVal value As String)
            _User = value
        End Set
    End Property

    Public Property FkItem() As Int64
        Get
            FkItem = _FkItem
        End Get
        Set(ByVal value As Int64)
            _FkItem = value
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

    Public Property FkLocation() As Int64
        Get
            FkLocation = _FkLocation
        End Get
        Set(ByVal value As Int64)
            _FkLocation = value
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

    Public Property Status() As Int64
        Get
            Status = _Status
        End Get
        Set(ByVal value As Int64)
            _Status = value
        End Set
    End Property

    Public Property Acquisitionprice() As Decimal
        Get
            Acquisitionprice = _Acquisitionprice
        End Get
        Set(ByVal value As Decimal)
            _Acquisitionprice = value
        End Set
    End Property

    Public Property BenefitPeriod() As Integer
        Get
            BenefitPeriod = _BenefitPeriod
        End Get
        Set(ByVal value As Integer)
            _BenefitPeriod = value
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
    Public Property strSearch5() As String
        Get
            strSearch5 = _strSearch5
        End Get
        Set(ByVal value As String)
            _strSearch5 = value
        End Set
    End Property
    Public Property strSearch6() As String
        Get
            strSearch6 = _strSearch6
        End Get
        Set(ByVal value As String)
            _strSearch6 = value
        End Set
    End Property
    Public Property strSearch7() As String
        Get
            strSearch7 = _strSearch7
        End Get
        Set(ByVal value As String)
            _strSearch7 = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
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

    Public Property DatePurchaseReceive() As DateTime
        Get
            DatePurchaseReceive = _DatePurchaseReceive
        End Get
        Set(ByVal value As DateTime)
            _DatePurchaseReceive = value
        End Set
    End Property

    Public Property CodeItem() As String
        Get
            CodeItem = _CodeItem
        End Get
        Set(ByVal value As String)
            _CodeItem = value
        End Set
    End Property

    Public Property NameItem() As String
        Get
            NameItem = _NameItem
        End Get
        Set(ByVal value As String)
            _NameItem = value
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

    Public Property CodeLocation() As String
        Get
            CodeLocation = _CodeLocation
        End Get
        Set(ByVal value As String)
            _CodeLocation = value
        End Set
    End Property

    Public Property NameLocation() As String
        Get
            NameLocation = _NameLocation
        End Get
        Set(ByVal value As String)
            _NameLocation = value
        End Set
    End Property

    Public Property CodeSection() As String
        Get
            CodeSection = _CodeSection
        End Get
        Set(ByVal value As String)
            _CodeSection = value
        End Set
    End Property

    Public Property NameSection() As String
        Get
            NameSection = _NameSection
        End Get
        Set(ByVal value As String)
            _NameSection = value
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

    Public Property CodeBranchAprover() As Integer
        Get
            CodeBranchAprover = _CodeBranchAprover
        End Get
        Set(ByVal value As Integer)
            _CodeBranchAprover = value
        End Set
    End Property

    Public Property CodePositionAprover() As Integer
        Get
            CodePositionAprover = _CodePositionAprover
        End Get
        Set(ByVal value As Integer)
            _CodePositionAprover = value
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

    Public Property CodeAlternateBranchAprover() As Integer
        Get
            CodeAlternateBranchAprover = _CodeAlternateBranchAprover
        End Get
        Set(ByVal value As Integer)
            _CodeAlternateBranchAprover = value
        End Set
    End Property

    Public Property CodeAlternatePositionAprover() As Integer
        Get
            CodeAlternatePositionAprover = _CodeAlternatePositionAprover
        End Get
        Set(ByVal value As Integer)
            _CodeAlternatePositionAprover = value
        End Set
    End Property

    Public Property AprovalLevel() As Integer
        Get
            AprovalLevel = _AprovalLevel
        End Get
        Set(ByVal value As Integer)
            _AprovalLevel = value
        End Set
    End Property

    Public Property CreateNextProcess() As Integer
        Get
            CreateNextProcess = _CreateNextProcess
        End Get
        Set(ByVal value As Integer)
            _CreateNextProcess = value
        End Set
    End Property

    Public Property Year() As String
        Get
            Year = _Year
        End Get
        Set(ByVal value As String)
            _Year = value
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

    Public Property CreatorBranch() As String
        Get
            CreatorBranch = _CreatorBranch
        End Get
        Set(ByVal value As String)
            _CreatorBranch = value
        End Set
    End Property

    Public Property CreatorPosition() As String
        Get
            CreatorPosition = _CreatorPosition
        End Get
        Set(ByVal value As String)
            _CreatorPosition = value
        End Set
    End Property

    Public Property CreatorDate() As DateTime
        Get
            CreatorDate = _CreatorDate
        End Get
        Set(ByVal value As DateTime)
            _CreatorDate = value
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

    Public Property LastEditorBranch() As String
        Get
            LastEditorBranch = _LastEditorBranch
        End Get
        Set(ByVal value As String)
            _LastEditorBranch = value
        End Set
    End Property

    Public Property LastEditorPosition() As String
        Get
            LastEditorPosition = _LastEditorPosition
        End Get
        Set(ByVal value As String)
            _LastEditorPosition = value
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

    Public Property FAStatusCode() As String
        Get
            FAStatusCode = _FAStatusCode
        End Get
        Set(ByVal value As String)
            _FAStatusCode = value
        End Set
    End Property

    Public Property FAStatusName() As String
        Get
            FAStatusName = _FAStatusName
        End Get
        Set(ByVal value As String)
            _FAStatusName = value
        End Set
    End Property

    Public Property DateAssetRegistration() As DateTime
        Get
            DateAssetRegistration = _DateAssetRegistration
        End Get
        Set(ByVal value As DateTime)
            _DateAssetRegistration = value
        End Set
    End Property

    Public Property CodeAssetRegistration() As String
        Get
            CodeAssetRegistration = _CodeAssetRegistration
        End Get
        Set(ByVal value As String)
            _CodeAssetRegistration = value
        End Set
    End Property

    Public Property LastStatus() As String
        Get
            LastStatus = _LastStatus
        End Get
        Set(ByVal value As String)
            _LastStatus = value
        End Set
    End Property

    Public Property ModifiedStatus() As String
        Get
            ModifiedStatus = _ModifiedStatus
        End Get
        Set(ByVal value As String)
            _ModifiedStatus = value
        End Set
    End Property

    Public Property ResidueValueFA() As Decimal
        Get
            ResidueValueFA = _ResidueValueFA
        End Get
        Set(ByVal value As Decimal)
            _ResidueValueFA = value
        End Set
    End Property

    Public Property ActiveFA() As Integer
        Get
            ActiveFA = _ActiveFA
        End Get
        Set(ByVal value As Integer)
            _ActiveFA = value
        End Set
    End Property


#End Region

#Region "Insert"
    Public Function CreateFixedAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _FkPurchaseReceive
            SqlCmd.Parameters.Add("@FkAssetRegistration", SqlDbType.BigInt).Value = _FkAssetRegistration

            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateFixedAsset
            SqlCmd.Parameters.Add("@AssetType", SqlDbType.VarChar, 10).Value = _AssetType
            SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _User
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _FkItem

            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _FkLocation
            SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = _FkLocation
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _Status

            SqlCmd.Parameters.Add("@AcquisitionPrice", SqlDbType.Decimal).Value = _Acquisitionprice
            SqlCmd.Parameters.Add("@BenefitPeriod", SqlDbType.Int).Value = _BenefitPeriod
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = _Description

            SqlCmd.Parameters.Add("@ApprovalStatus", SqlDbType.VarChar, 50).Value = _ApprovalStatus

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_Insert @FkPurchaseReceive, @FkAssetRegistration, @Code, " &
                                 "@Name, @Date, @AssetType, @User, @FkItemGroup, @FkItem, @FkBranch," &
                                 "@FkLocation, @FkSection, @Status, @AcquisitionPrice, @BenefitPeriod, @Description," &
                                 "@ApprovalStatus, @PIC, @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = Convert.ToInt32(SqlDr("Result"))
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
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditFixedAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc

            SqlCmd.Parameters.Add("@PK", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkAssetRegistration", SqlDbType.BigInt).Value = _FkAssetRegistration
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 100).Value = _DateFixedAsset
            SqlCmd.Parameters.Add("@AssetType", SqlDbType.VarChar, 10).Value = _AssetType
            SqlCmd.Parameters.Add("@User", SqlDbType.VarChar, 50).Value = _User
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup
            SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _FkItem

            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _FkLocation
            SqlCmd.Parameters.Add("@FkSection", SqlDbType.BigInt).Value = _FkSection
            SqlCmd.Parameters.Add("@Status", SqlDbType.BigInt).Value = _Status

            SqlCmd.Parameters.Add("@AcquisitionPrice", SqlDbType.Decimal).Value = _Acquisitionprice
            SqlCmd.Parameters.Add("@BenefitPeriod", SqlDbType.Int).Value = _BenefitPeriod
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_Edit @PK, @Code, @FkAssetRegistration, " &
                                 "@Name, @Date, @AssetType, @User, @FkItemGroup, @FkItem, @FkBranch, " &
                                 "@FkLocation, @FkSection, @Status, @AcquisitionPrice, @BenefitPeriod, " &
                                 "@Description, @PIC, @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = Convert.ToInt32(SqlDr("Result"))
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
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveFixedAsset(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "FixedAsset_Delete @Pk, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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

#Region "Retrieve"

    Public Function RetrieveAssetDetailSO(ByRef o_dsAsset As DataSet, ByRef s_strErrorMessage As String) As Boolean


        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
                .Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup

                .CommandType = CommandType.Text
                .CommandText = "SalesOrder_RetrieveAssetDetail @FkBranch,@FkItemGroup "
                .Connection = o_sqlConn
            End With

            Dim o_sqlDA As New SqlDataAdapter(o_sqlCmd)
            o_sqlDA.Fill(o_dsAsset)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try
    End Function

    Public Function RetrieveFAGSSearchXls(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@Asset", SqlDbType.VarChar, 10).Value = _strSearch3
            SqlCmd.Parameters.Add("@IT", SqlDbType.VarChar, 10).Value = _strSearch4

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Report_ListOfFixedAssetGS @Branch, @ItemGroup,@Asset,@IT, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveUploadFASearchXls(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()

            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _strSearch1
            SqlCmd.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Report_UploadNew @StartDate,@EndDate"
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

    Public Function CheckFixedAsset(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_Check @Code"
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

    Public Function RetrieveFixedAsset(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveFixedAssetTaggingXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAssetTagging_RetrieveAllXLS @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveFixedAssetStatusByPK(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAssetStatus_ByPKId @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("FAStatusCode")) Then _FAStatusCode = SqlDr("FAStatusCode")
                If Not IsDBNull(SqlDr("FAStatusName")) Then _FAStatusName = SqlDr("FAStatusName")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveFixedAsset(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_FixedAsset")) Then _Code = SqlDr("Code_FixedAsset")
                If Not IsDBNull(SqlDr("Name_FixedAsset")) Then _Name = SqlDr("Name_FixedAsset")
                If Not IsDBNull(SqlDr("Date_FixedAsset")) Then _DateFixedAsset = SqlDr("Date_FixedAsset")
                If Not IsDBNull(SqlDr("Fk_PurchaseReceive")) Then _FkPurchaseReceive = SqlDr("Fk_PurchaseReceive")
                If Not IsDBNull(SqlDr("Fk_AssetRegistration")) Then _FkAssetRegistration = SqlDr("Fk_AssetRegistration")
                If Not IsDBNull(SqlDr("AssetType_FixedAsset")) Then _AssetType = SqlDr("AssetType_FixedAsset")
                If Not IsDBNull(SqlDr("User_FixedAsset")) Then _User = SqlDr("User_FixedAsset")
                If Not IsDBNull(SqlDr("Fk_ItemGroup")) Then _FkItemGroup = SqlDr("Fk_ItemGroup")
                If Not IsDBNull(SqlDr("Fk_Item")) Then _FkItem = SqlDr("Fk_Item")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Location")) Then _FkLocation = SqlDr("Fk_Location")
                If Not IsDBNull(SqlDr("Fk_Section")) Then _FkSection = SqlDr("Fk_Section")
                If Not IsDBNull(SqlDr("Fk_MsFAStatus")) Then _Status = SqlDr("Fk_MsFAStatus")
                If Not IsDBNull(SqlDr("FAStatusName")) Then _FAStatusName = SqlDr("FAStatusName")
                If Not IsDBNull(SqlDr("AcquisitionPrice_FixedAsset")) Then _Acquisitionprice = SqlDr("AcquisitionPrice_FixedAsset")
                If Not IsDBNull(SqlDr("BenefitPeriod_FixedAsset")) Then _BenefitPeriod = SqlDr("BenefitPeriod_FixedAsset")
                If Not IsDBNull(SqlDr("Description_FixedAsset")) Then _Description = SqlDr("Description_FixedAsset")
                If Not IsDBNull(SqlDr("Code_PurchaseReceive")) Then _CodePurchaseReceive = SqlDr("Code_PurchaseReceive")
                If Not IsDBNull(SqlDr("Date_PurchaseReceive")) Then _DatePurchaseReceive = SqlDr("Date_PurchaseReceive")
                'If Not IsDBNull(SqlDr("Code_AssetRegistration")) Then _CodeAssetRegistration = SqlDr("Code_AssetRegistration")
                'If Not IsDBNull(SqlDr("Date_AssetRegistration")) Then _DateAssetRegistration = SqlDr("Date_AssetRegistration")
                'If Not IsDBNull(SqlDr("Date_FixedAsset")) Then _DateFixedAsset = SqlDr("Date_FixedAsset")
                If Not IsDBNull(SqlDr("Code_Item")) Then _CodeItem = SqlDr("Code_Item")
                If Not IsDBNull(SqlDr("Name_Item")) Then _NameItem = SqlDr("Name_Item")
                If Not IsDBNull(SqlDr("Name_ItemGroup")) Then _NameItemGroup = SqlDr("Name_ItemGroup")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("Code_Location")) Then _CodeLocation = SqlDr("Code_Location")
                If Not IsDBNull(SqlDr("Name_Location")) Then _NameLocation = SqlDr("Name_Location")
                If Not IsDBNull(SqlDr("Code_Section")) Then _CodeSection = SqlDr("Code_Section")
                If Not IsDBNull(SqlDr("Name_Section")) Then _NameSection = SqlDr("Name_Section")
                If Not IsDBNull(SqlDr("ApprovalStatus")) Then _ApprovalStatus = SqlDr("ApprovalStatus")
                If Not IsDBNull(SqlDr("ApprovalRemarks")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("LastStatus")) Then _LastStatus = SqlDr("LastStatus")
                If Not IsDBNull(SqlDr("ModifiedStatus")) Then _ModifiedStatus = SqlDr("ModifiedStatus")
                If Not IsDBNull(SqlDr("ResidueValue_AssetDepreciationHeader")) Then _ResidueValueFA = SqlDr("ResidueValue_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("Type_FixedAsset")) Then _TypeFA = SqlDr("Type_FixedAsset")
                If Not IsDBNull(SqlDr("Active_FixedAsset")) Then _ActiveFA = SqlDr("Active_FixedAsset")
                If Not IsDBNull(SqlDr("VersionPrinted")) Then _VersionPrinted = SqlDr("VersionPrinted")



            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveFixedAssetWriteOff(ByRef o_dsAsset As DataSet, ByRef s_strErrorMessage As String) As Boolean
        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@Branch", SqlDbType.BigInt).Value = _FkBranch
                .Parameters.Add("@ItemGroup", SqlDbType.BigInt).Value = _FkItemGroup

                .CommandType = CommandType.Text
                .CommandText = "Tr_WriteOff_RetrieveAssetDetail @Branch,@ItemGroup "
                .Connection = o_sqlConn
            End With

            Dim o_sqlDA As New SqlDataAdapter(o_sqlCmd)
            o_sqlDA.Fill(o_dsAsset)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try
    End Function

    Public Function RetrieveFixedAssetSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 11).Value = _strSearch3
            SqlCmd.Parameters.Add("@Asset", SqlDbType.VarChar, 10).Value = _strSearch4
            SqlCmd.Parameters.Add("@IT", SqlDbType.VarChar, 10).Value = _strSearch5

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_RetrieveBySearch @Code, @Name, @Date, @Asset,@IT, @SearchTerm, @CurrentPage, @OrderTerm"
            'SqlCmd.CommandText = "FixedAsset_RetrieveBySearchNoDate @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveFixedAssetSearch2(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@DateStart", SqlDbType.VarChar, 20).Value = _strSearch3
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.VarChar, 20).Value = _strSearch4
            SqlCmd.Parameters.Add("@Asset", SqlDbType.VarChar, 10).Value = _strSearch5
            SqlCmd.Parameters.Add("@IT", SqlDbType.VarChar, 10).Value = _strSearch6
            SqlCmd.Parameters.Add("@Printed", SqlDbType.VarChar, 10).Value = _strSearch7

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "FixedAsset_RetrieveBySearch @Code, @Name, @Date, @Branch, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.CommandText = "FixedAsset_RetrieveBySearchNoDate @Code, @Name,@DateStart,@DateEnd,@Asset,@IT,@Printed, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveFixedAssetTaggingSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@DateStart", SqlDbType.VarChar, 20).Value = _strSearch3
            SqlCmd.Parameters.Add("@DateEnd", SqlDbType.VarChar, 20).Value = _strSearch4
            SqlCmd.Parameters.Add("@Asset", SqlDbType.VarChar, 10).Value = _strSearch5
            SqlCmd.Parameters.Add("@IT", SqlDbType.VarChar, 10).Value = _strSearch6
            SqlCmd.Parameters.Add("@Printed", SqlDbType.VarChar, 10).Value = _strSearch7

            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "FixedAsset_RetrieveBySearch @Code, @Name, @Date, @Branch, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.CommandText = "FixedAssetTaggingXLS_RetrieveBySearch @Code, @Name,@DateStart,@DateEnd,@Asset,@IT,@Printed, @SearchTerm, @CurrentPage, @OrderTerm"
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

    'Pop Fixed Asset untuk WO
    Public Function RetrieveFixedAssetPopbyItemGroup(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAssetPopbyItemGroup_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveFixedAssetPopbyItemGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAssetPopbyItemGroup_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    'Pop Fixed Asset untuk Mutasi
    Public Function RetrieveFixedAssetPopCodeName(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAssetPopCodeName_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveFixedAssetPopCodeNameSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAssetPopCodeName_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    'Pop Fixed Asset untuk WO Sales
    Public Function RetrieveFixedAssetPopbyItemGroupSales(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAssetPopbyItemGroupSales_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function RetrieveFixedAssetPopbyItemGroupSearchSales(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAssetPopbyItemGroupSales_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePurchaseReceiveByBranch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReceiveDetail_RetrieveAll @Pk"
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

    'get Fixed Asset untuk grid di SO
    Public Function RetrieveFixedAssetSO(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkItemGroup", SqlDbType.BigInt).Value = _FkItemGroup

            'SqlCmd.Parameters.Add("@NameItemGroup", SqlDbType.VarChar).Value = _NameItemGroup
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "getFixedAssetForSO @Fk_Branch, @FkItemGroup"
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
#End Region

#Region "Approval"
    Public Function ApproveFixedAsset(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "FixedAsset_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
            SqlConn.Close()
        End Try
    End Function

    Public Function PendingFixedAsset(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "FixedAsset_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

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

    Public Function RejectFixedAsset(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "FixedAsset_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Year", SqlDbType.VarChar, 4).Value = _Year
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _FkBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAsset_GetLasRunningNumber @Year, @Branch"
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

    Public Sub Dispose() Implements IDisposable.Dispose
        Me.Dispose()
        GC.SuppressFinalize(Me)
    End Sub

    Public Sub InsertFixedAsset(ByVal faCode As String, ByVal userId As String, ByVal intJabatanId As Integer, ByVal intBranchId As Integer, ByVal name As String, ByVal receiveDate As String, ByVal location As String, ByVal section As String, ByVal acquisitionPrice As String, ByVal benefidPeriod As String, ByVal status As String, ByVal description As String)
        Try
            Dim PkMsApprovalId As Integer
            Dim dtApprovalOut As Nullable(Of DateTime) = Nothing
            Dim FkMsApprovalStatusId As Integer = 0
            Dim bolIsFinished As Boolean = False
            Dim intAppNextBranchId As Nullable(Of Integer)
            Dim intAppNextJabatanId As Nullable(Of Integer)
            Dim intAppNextAlternateJabatanId As Nullable(Of Integer)
            Dim intAppNextAlternateBranchId As Nullable(Of Integer)
            Dim intJenisLevel As Integer = 0

            Using ent As New QNBKEntities
                'cek approvernya
                Dim appTypes As List(Of Ms_ApprovalSchemaHeader) = New MsApprovalSchema().GetApprovalInfoByBranchAndApprovalType(ent, intBranchId, 7001, 1)
                If appTypes.Count = 0 Then
                    PkMsApprovalId = 0
                    dtApprovalOut = DateTime.Now
                    FkMsApprovalStatusId = 1
                    bolIsFinished = True
                    intAppNextBranchId = Nothing
                    intAppNextJabatanId = Nothing
                    intAppNextAlternateJabatanId = Nothing
                    intAppNextAlternateBranchId = Nothing
                    intJenisLevel = 0
                Else
                    'Baru cek apakah jabatan dan branch id ini masuk level berapa? kalau ga ada levelnya maka ambil level 1 jadinya
                    Dim obj As New MsApprovalSchema()
                    obj.GetApprovalInfoByBranchJabatanApprovalId(ent, intBranchId, intJabatanId, PkMsApprovalId, intJenisLevel, intAppNextBranchId, intAppNextJabatanId, intAppNextAlternateBranchId, intAppNextAlternateJabatanId, bolIsFinished, FkMsApprovalStatusId, 2, dtApprovalOut)
                End If
            End Using
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Public Sub UpdateFixedAsset(ByVal faCode As String, ByVal userId As String, ByVal intJabatanId As Integer, ByVal intBranchId As Integer, ByVal name As String, ByVal receiveDate As String, ByVal location As String, ByVal section As String, ByVal acquisitionPrice As String, ByVal benefidPeriod As String, ByVal status As String, ByVal description As String)
        Try
            Dim PkMsApprovalId As Integer
            Dim dtApprovalOut As Nullable(Of DateTime) = Nothing
            Dim FkMsApprovalStatusId As Integer = 0
            Dim bolIsFinished As Boolean = False
            Dim intAppNextBranchId As Nullable(Of Integer)
            Dim intAppNextJabatanId As Nullable(Of Integer)
            Dim intAppNextAlternateJabatanId As Nullable(Of Integer)
            Dim intAppNextAlternateBranchId As Nullable(Of Integer)
            Dim intJenisLevel As Integer = 0

            Using ent As New QNBKEntities
                'cek approvernya
                Dim appTypes As List(Of Ms_ApprovalSchemaHeader) = New MsApprovalSchema().GetApprovalInfoByBranchAndApprovalType(ent, intBranchId, 7001, 1)
                If appTypes.Count = 0 Then
                    PkMsApprovalId = 0
                    dtApprovalOut = DateTime.Now
                    FkMsApprovalStatusId = 1
                    bolIsFinished = True
                    intAppNextBranchId = Nothing
                    intAppNextJabatanId = Nothing
                    intAppNextAlternateJabatanId = Nothing
                    intAppNextAlternateBranchId = Nothing
                    intJenisLevel = 0
                Else
                    'Baru cek apakah jabatan dan branch id ini masuk level berapa? kalau ga ada levelnya maka ambil level 1 jadinya
                    Dim obj As New MsApprovalSchema()
                    obj.GetApprovalInfoByBranchJabatanApprovalId(ent, intBranchId, intJabatanId, PkMsApprovalId, intJenisLevel, intAppNextBranchId, intAppNextJabatanId, intAppNextAlternateBranchId, intAppNextAlternateJabatanId, bolIsFinished, FkMsApprovalStatusId, 2, dtApprovalOut)
                End If
            End Using
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Public Function RetrieveFixedAssetByPkId(ByVal pkId As String) As Ms_FixedAsset
        Using oEnt As New QNBKEntities
            Dim oFA As Ms_FixedAsset = (From fa In oEnt.Ms_FixedAssets Where fa.Pk_FixedAsset = pkId Select fa).FirstOrDefault()
            Return oFA
        End Using
    End Function

    Public Function GetAllMsFixedAsset() As List(Of Ms_FixedAsset)
        Using ent As New QNBKEntities
            Dim oAllFixedAsset As List(Of Ms_FixedAsset) = (From mb In ent.Ms_FixedAssets Select mb).ToList()
            Return oAllFixedAsset
        End Using
    End Function

    Public Function RetrieveFAStatus(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FixedAssetStatus_RetrieveAll"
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

    Public Function GetFixedAssetByFACode(ByVal faCode As String) As Long
        Using oEnt As New QNBKEntities
            Dim oFA As Ms_FixedAsset = (From fa In oEnt.Ms_FixedAssets Where fa.Code_FixedAsset = faCode Select fa).FirstOrDefault()
            Return oFA.Pk_FixedAsset
        End Using
    End Function

    Public Function fixedAsset_update_status(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc

            'update write off
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = _
            "update Ms_FixedAsset set" & _
                " Ms_FixedAsset.LastStatus = '" & _LastStatus & "'," & _
                " Ms_FixedAsset.ModifiedStatus = '" & _ModifiedStatus & "'," & _
                " Ms_FixedAsset.Description_FixedAsset = '" & _Description & "'" & _
            " where" & _
                " Ms_FixedAsset.Pk_FixedAsset = " & _Pk
            o_sqlCmd.Connection = o_sqlConn
            o_sqlCmd.ExecuteNonQuery()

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

End Class
