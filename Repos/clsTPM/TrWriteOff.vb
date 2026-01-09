Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrWriteOff

#Region "variable"
    'connection string
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())

    'tr write off
    Dim i_pk_writeOff As Int64
    Dim i_fk_ItemGroup As Int64
    Dim i_fk_fixedAsset As Int64
    Dim s_code_writeOff As String
    Dim d_date_writeOff As DateTime
    Dim s_Type_writeOff As String
    Dim i_fk_branch As Int64
    Dim i_fk_section As Int64
    Dim i_fk_location As Int64
    Dim s_user_writeOff As String
    Dim i_residualValue_writeOff As Decimal
    Dim i_residualPeriod_writeOff As Integer
    Dim s_assetStatus_writeOff As String
    Dim s_status_writeOff As String
    Dim s_description_writeOff As String

    'join column
    Dim s_ItemGroupName As String
    Dim s_branchCode As String
    Dim s_branchName As String
    Dim s_locationCode As String
    Dim s_locationName As String
    Dim s_sectionCode As String
    Dim s_sectionName As String
    Dim s_itemCode As String
    Dim s_itemName As String
    Dim s_fixedAssetCode As String
    Dim s_fixedAssetName As String

    'temp variable
    Dim s_result As String
    Dim s_searchTerm As String
    Dim s_orderTerm As String
    Dim i_currentPage As Integer
    Dim s_pic As String
    Dim i_picBranch As Int64
    Dim i_picPosition As Int64
    Dim d_picDate As DateTime
    Dim s_positionName As String
    Dim s_search_1 As String
    Dim s_search_2 As String
    Dim s_dtSearch_1 As String

    'approval and friends
    Dim s_creatorBy As String
    Dim s_approvalStatus As String
    Dim s_lastEditorBy As String
    Dim d_lastEditorDate As DateTime
    Dim s_approvalRemarks As String
    Dim _FullName As String

    'Data Table Detail Write Off
    Dim _dt_dtWriteOff As DataTable

#End Region

#Region "property"

    Public Property pk_writeOff() As Int64
        Get
            pk_writeOff = i_pk_writeOff
        End Get
        Set(ByVal value As Int64)
            i_pk_writeOff = value
        End Set
    End Property
    Public Property fk_ItemGroup() As Int64
        Get
            fk_ItemGroup = i_fk_ItemGroup
        End Get
        Set(ByVal value As Int64)
            i_fk_ItemGroup = value
        End Set
    End Property
    Public Property fk_fixedAsset() As Int64
        Get
            fk_fixedAsset = i_fk_fixedAsset
        End Get
        Set(ByVal value As Int64)
            i_fk_fixedAsset = value
        End Set
    End Property

    Public Property code_writeOff() As String
        Get
            code_writeOff = s_code_writeOff
        End Get
        Set(ByVal value As String)
            s_code_writeOff = value
        End Set
    End Property

    Public Property date_writeOff() As DateTime
        Get
            date_writeOff = d_date_writeOff
        End Get
        Set(ByVal value As DateTime)
            d_date_writeOff = value
        End Set
    End Property

    Public Property Type_writeOff() As String
        Get
            Type_writeOff = s_Type_writeOff
        End Get
        Set(ByVal value As String)
            s_Type_writeOff = value
        End Set
    End Property
    Public Property fk_branch() As Int64
        Get
            fk_branch = i_fk_branch
        End Get
        Set(ByVal value As Int64)
            i_fk_branch = value
        End Set
    End Property

    Public Property fk_section() As Int64
        Get
            fk_section = i_fk_section
        End Get
        Set(ByVal value As Int64)
            i_fk_section = value
        End Set
    End Property

    Public Property fk_location() As Int64
        Get
            fk_location = i_fk_location
        End Get
        Set(ByVal value As Int64)
            i_fk_location = value
        End Set
    End Property

    Public Property user_writeOff() As String
        Get
            user_writeOff = s_user_writeOff
        End Get
        Set(ByVal value As String)
            s_user_writeOff = value
        End Set
    End Property

    Public Property residualValue_writeOff() As Decimal
        Get
            residualValue_writeOff = i_residualValue_writeOff
        End Get
        Set(ByVal value As Decimal)
            i_residualValue_writeOff = value
        End Set
    End Property

    Public Property residualPeriod_writeOff() As Integer
        Get
            residualPeriod_writeOff = i_residualPeriod_writeOff
        End Get
        Set(ByVal value As Integer)
            i_residualPeriod_writeOff = value
        End Set
    End Property

    Public Property assetStatus_writeOff() As String
        Get
            assetStatus_writeOff = s_assetStatus_writeOff
        End Get
        Set(ByVal value As String)
            s_assetStatus_writeOff = value
        End Set
    End Property

    Public Property status_writeOff() As String
        Get
            status_writeOff = s_status_writeOff
        End Get
        Set(ByVal value As String)
            s_status_writeOff = value
        End Set
    End Property

    Public Property description_writeOff() As String
        Get
            description_writeOff = s_description_writeOff
        End Get
        Set(ByVal value As String)
            s_description_writeOff = value
        End Set
    End Property

    Public ReadOnly Property result() As String
        Get
            result = s_result
        End Get
    End Property

    Public Property searchTerm() As String
        Get
            searchTerm = s_searchTerm
        End Get
        Set(ByVal value As String)
            s_searchTerm = value
        End Set
    End Property

    Public Property orderTerm() As String
        Get
            orderTerm = s_orderTerm
        End Get
        Set(ByVal value As String)
            s_orderTerm = value
        End Set
    End Property

    Public Property currentPage() As Integer
        Get
            currentPage = i_currentPage
        End Get
        Set(ByVal value As Integer)
            i_currentPage = value
        End Set
    End Property

    Public Property pic() As String
        Get
            pic = s_pic
        End Get
        Set(ByVal value As String)
            s_pic = value
        End Set
    End Property

    Public Property picBranch() As Int64
        Get
            picBranch = i_picBranch
        End Get
        Set(ByVal value As Int64)
            i_picBranch = value
        End Set
    End Property

    Public Property picPosition() As Int64
        Get
            picPosition = i_picPosition
        End Get
        Set(ByVal value As Int64)
            i_picPosition = value
        End Set
    End Property

    Public Property picDate() As DateTime
        Get
            picDate = d_picDate
        End Get
        Set(ByVal value As DateTime)
            d_picDate = value
        End Set
    End Property

    Public Property positionName() As String
        Get
            positionName = s_positionName
        End Get
        Set(ByVal value As String)
            s_positionName = value
        End Set
    End Property

    Public Property creatorBy() As String
        Get
            creatorBy = s_creatorBy
        End Get
        Set(ByVal value As String)
            s_creatorBy = value
        End Set
    End Property

    Public Property approvalStatus() As String
        Get
            approvalStatus = s_approvalStatus
        End Get
        Set(ByVal value As String)
            s_approvalStatus = value
        End Set
    End Property

    Public Property lastEditorBy() As String
        Get
            lastEditorBy = s_lastEditorBy
        End Get
        Set(ByVal value As String)
            s_lastEditorBy = value
        End Set
    End Property

    Public Property lastEditorDate() As DateTime
        Get
            lastEditorDate = d_lastEditorDate
        End Get
        Set(ByVal value As DateTime)
            d_lastEditorDate = value
        End Set
    End Property

    Public Property approvalRemarks() As String
        Get
            approvalRemarks = s_approvalRemarks
        End Get
        Set(ByVal value As String)
            s_approvalRemarks = value
        End Set
    End Property

    Public Property dtSearch_1() As String
        Get
            dtSearch_1 = s_dtSearch_1
        End Get
        Set(ByVal value As String)
            s_dtSearch_1 = value
        End Set
    End Property

    Public Property search_1() As String
        Get
            search_1 = s_search_1
        End Get
        Set(ByVal value As String)
            s_search_1 = value
        End Set
    End Property

    Public Property search_2() As String
        Get
            search_2 = s_search_2
        End Get
        Set(ByVal value As String)
            s_search_2 = value
        End Set
    End Property
    Public Property ItemGroupName() As String
        Get
            ItemGroupName = s_ItemGroupName
        End Get
        Set(ByVal value As String)
            s_ItemGroupName = value
        End Set
    End Property
    Public Property branchCode() As String
        Get
            branchCode = s_branchCode
        End Get
        Set(ByVal value As String)
            s_branchCode = value
        End Set
    End Property

    Public Property branchName() As String
        Get
            branchName = s_branchName
        End Get
        Set(ByVal value As String)
            s_branchName = value
        End Set
    End Property

    Public Property locationCode() As String
        Get
            locationCode = s_locationCode
        End Get
        Set(ByVal value As String)
            s_locationCode = value
        End Set
    End Property

    Public Property locationName() As String
        Get
            locationName = s_locationName
        End Get
        Set(ByVal value As String)
            s_locationName = value
        End Set
    End Property

    Public Property sectionCode() As String
        Get
            sectionCode = s_sectionCode
        End Get
        Set(ByVal value As String)
            s_sectionCode = value
        End Set
    End Property

    Public Property sectionName() As String
        Get
            sectionName = s_sectionName
        End Get
        Set(ByVal value As String)
            s_sectionName = value
        End Set
    End Property

    Public Property itemCode() As String
        Get
            itemCode = s_itemCode
        End Get
        Set(ByVal value As String)
            s_itemCode = value
        End Set
    End Property

    Public Property itemName() As String
        Get
            itemName = s_itemName
        End Get
        Set(ByVal value As String)
            s_itemName = value
        End Set
    End Property

    Public Property fixedAssetCode() As String
        Get
            fixedAssetCode = s_fixedAssetCode
        End Get
        Set(ByVal value As String)
            s_fixedAssetCode = value
        End Set
    End Property
    Public Property fixedAssetName() As String
        Get
            fixedAssetName = s_fixedAssetName
        End Get
        Set(ByVal value As String)
            s_fixedAssetName = value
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

    Public Property dt_dtWriteOff() As DataTable
        Get
            dt_dtWriteOff = _dt_dtWriteOff
        End Get
        Set(ByVal value As DataTable)
            _dt_dtWriteOff = value
        End Set
    End Property

#End Region

#Region "get"

    Public Function getLastRunningNumber(ByRef strErrorMessage As String) As Integer

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_SqlCmd As New SqlCommand
        Dim o_sqlDR As SqlDataReader

        Try
            o_sqlConn.Open()

            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "tr_writeOff_get_lastrunningnumber"
            o_SqlCmd.Connection = o_sqlConn
            o_sqlDR = o_SqlCmd.ExecuteReader

            While o_sqlDR.Read
                If Not IsDBNull(o_sqlDR("Result")) Then s_result = o_sqlDR("Result")
            End While

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try

    End Function

    Public Function writeOff_check(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_SqlCmd As New SqlCommand
        Dim o_SqlDR As SqlDataReader

        Try
            o_sqlConn.Open()

            With o_SqlCmd
                .Parameters.Add("@code_writeOff", SqlDbType.VarChar).Value = s_code_writeOff
                .CommandType = CommandType.Text
                .CommandText = "tr_writeOff_check @documentNo"
                .Connection = o_sqlConn
                o_SqlDR = .ExecuteReader
            End With

            While o_SqlDR.Read
                If Not IsDBNull(o_SqlDR("Result")) Then
                    s_result = o_SqlDR("Result")
                End If
            End While

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try

    End Function

    Public Function writeOff_get_all(ByRef o_dsJournal As DataSet, ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try

            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@searchTerm", SqlDbType.VarChar, 500).Value = s_searchTerm
                .Parameters.Add("@currentPage", SqlDbType.Int).Value = i_currentPage
                .Parameters.Add("@orderTerm", SqlDbType.VarChar, 100).Value = s_orderTerm
                .CommandType = CommandType.Text
                .CommandText = "tr_writeOff_get_all @searchTerm, @currentPage, @orderTerm"
                .Connection = o_sqlConn
            End With

            Dim SqlDA As New SqlDataAdapter(o_sqlCmd)
            SqlDA.Fill(o_dsJournal)

            Return True
        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try

    End Function
    Public Function RetreiveWriteOffDetail(ByRef dsDataDetail As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkWriteOff", SqlDbType.BigInt).Value = i_pk_writeOff
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Tr_WriteOff_Detail_RetreiveAll @FkWriteOff"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsDataDetail)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function writeOff_get_by_pk(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDR As SqlDataReader

        Try

            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@pk", SqlDbType.BigInt).Value = i_pk_writeOff
                .CommandType = CommandType.Text
                .CommandText = "tr_writeOff_get_by_pk @pk"
                .Connection = o_sqlConn
                o_sqlDR = .ExecuteReader

                While o_sqlDR.Read
                    If Not IsDBNull(o_sqlDR("pk_writeOff")) Then i_pk_writeOff = o_sqlDR("pk_writeOff")
                    If Not IsDBNull(o_sqlDR("code_writeOff")) Then s_code_writeOff = o_sqlDR("code_writeOff")
                    If Not IsDBNull(o_sqlDR("date_writeOff")) Then d_date_writeOff = o_sqlDR("date_writeOff")
                    If Not IsDBNull(o_sqlDR("fk_ItemGroup")) Then i_fk_ItemGroup = o_sqlDR("fk_ItemGroup")
                    If Not IsDBNull(o_sqlDR("Name_ItemGroup")) Then s_ItemGroupName = o_sqlDR("Name_ItemGroup")
                    If Not IsDBNull(o_sqlDR("fk_branch")) Then i_fk_branch = o_sqlDR("fk_branch")
                    If Not IsDBNull(o_sqlDR("Code_Branch")) Then s_branchCode = o_sqlDR("Code_Branch")
                    If Not IsDBNull(o_sqlDR("Name_Branch")) Then s_branchName = o_sqlDR("Name_Branch")
                    If Not IsDBNull(o_sqlDR("status_writeOff")) Then s_status_writeOff = o_sqlDR("status_writeOff")
                    If Not IsDBNull(o_sqlDR("description_writeOff")) Then s_description_writeOff = o_sqlDR("description_writeOff")
                    If Not IsDBNull(o_sqlDR("creatorBy")) Then s_creatorBy = o_sqlDR("creatorBy")
                    If Not IsDBNull(o_sqlDR("lastEditorBy")) Then s_lastEditorBy = o_sqlDR("lastEditorBy")
                    If Not IsDBNull(o_sqlDR("lastEditorDate")) Then d_lastEditorDate = o_sqlDR("lastEditorDate")
                    If Not IsDBNull(o_sqlDR("approvalRemarks_writeOff")) Then s_approvalRemarks = o_sqlDR("approvalRemarks_writeOff")
                    If Not IsDBNull(o_sqlDR("approvalStatus_writeOff")) Then s_approvalStatus = o_sqlDR("approvalStatus_writeOff")
                    'If Not IsDBNull(o_sqlDR("FullName")) Then _FullName = o_sqlDR("FullName") 'comment by rano 02 Oct 2024
                End While

            End With

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try

    End Function



    Public Function writeOff_search(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlCmd.Parameters.Add("@code", SqlDbType.VarChar, 50).Value = search_1
            o_sqlCmd.Parameters.Add("@date", SqlDbType.VarChar, 10).Value = search_2
            o_sqlCmd.Parameters.Add("@searchTerm", SqlDbType.VarChar, 500).Value = searchTerm
            o_sqlCmd.Parameters.Add("@currentPage", SqlDbType.Int).Value = i_currentPage
            o_sqlCmd.Parameters.Add("@orderTerm", SqlDbType.VarChar, 100).Value = s_orderTerm
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_writeOff_search @code, @date, @searchTerm, @currentPage, @orderTerm"
            o_sqlCmd.Connection = o_sqlConn
            Dim o_sqlDa As New SqlDataAdapter(o_sqlCmd)
            o_sqlDa.Fill(dsData)

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try

    End Function

#End Region

#Region "insert"

    Public Function writeOff_insert(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDr As SqlDataReader

        Try

            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc

            'insert write off

            o_sqlCmd.Parameters.Add("@code_writeOff", SqlDbType.VarChar, 50).Value = s_code_writeOff
            o_sqlCmd.Parameters.Add("@date_writeOff", SqlDbType.DateTime).Value = d_date_writeOff
            o_sqlCmd.Parameters.Add("@fk_Branch", SqlDbType.BigInt).Value = i_fk_branch
            o_sqlCmd.Parameters.Add("@fk_ItemGroup", SqlDbType.BigInt).Value = i_fk_ItemGroup
            o_sqlCmd.Parameters.Add("@status_writeOff", SqlDbType.VarChar, 50).Value = s_status_writeOff
            o_sqlCmd.Parameters.Add("@user_writeOff", SqlDbType.VarChar, 50).Value = s_user_writeOff
            o_sqlCmd.Parameters.Add("@Description_writeOff", SqlDbType.VarChar, -1).Value = s_description_writeOff
            o_sqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = s_pic
            o_sqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_writeOff_insert @code_writeOff,@date_writeOff,@fk_Branch,@fk_ItemGroup,@status_writeOff,@user_writeOff,@Description_writeOff,@PIC,@PICBranch,@PICPosition"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlDr = o_sqlCmd.ExecuteReader

            While o_sqlDr.Read
                If Not IsDBNull(o_sqlDr("Result")) Then i_pk_writeOff = o_sqlDr("Result")
            End While

            o_sqlDr.Close()

            If i_pk_writeOff = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dt_dtWriteOff.Rows.Count - 1
                o_sqlCmd = New SqlCommand
                o_sqlCmd.Transaction = o_sqlTransc
                o_sqlCmd.Parameters.Add("@FkWriteOff", SqlDbType.BigInt).Value = i_pk_writeOff
                o_sqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _dt_dtWriteOff.Rows(i).Item("Pk_FixedAsset").ToString
                o_sqlCmd.CommandType = CommandType.Text
                o_sqlCmd.CommandText = "tr_WriteOff_Detail_Insert @FkWriteOff, @FkFixedAsset"
                o_sqlCmd.Connection = o_sqlConn
                o_sqlCmd.ExecuteNonQuery()
            Next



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



#End Region

#Region "update"

    Public Function writeOff_update(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDr As SqlDataReader

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc

            'update write off
            o_sqlCmd.Parameters.Add("@pk_writeOff", SqlDbType.Int).Value = i_pk_writeOff
            o_sqlCmd.Parameters.Add("@description_writeOff", SqlDbType.VarChar, -1).Value = s_description_writeOff
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_writeOff_update" &
                                    " @pk_writeOff," &
                                    " @description_writeOff," &
                                    " @pic," &
                                    " @picBranch," &
                                    " @picPosition"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlDr = o_sqlCmd.ExecuteReader

            While o_sqlDr.Read
                If Not IsDBNull(o_sqlDr("Result")) Then i_pk_writeOff = o_sqlDr("Result")
            End While

            o_sqlDr.Close()

            If i_pk_writeOff = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            o_sqlCmd = New SqlCommand
            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@FkWriteOff", SqlDbType.BigInt).Value = i_pk_writeOff
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_WriteOff_Detail_Delete @FkWriteOff"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dt_dtWriteOff.Rows.Count - 1
                o_sqlCmd = New SqlCommand
                o_sqlCmd.Transaction = o_sqlTransc
                o_sqlCmd.Parameters.Add("@FkWriteOff", SqlDbType.BigInt).Value = i_pk_writeOff
                o_sqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _dt_dtWriteOff.Rows(i).Item("fk_FixedAsset").ToString
                o_sqlCmd.CommandType = CommandType.Text
                o_sqlCmd.CommandText = "tr_WriteOff_Detail_Insert @FkWriteOff, @FkFixedAsset"
                o_sqlCmd.Connection = o_sqlConn
                o_sqlCmd.ExecuteNonQuery()
            Next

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

#End Region

#Region "delete"

    Public Function writeOff_delete(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction

            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@pk_writeOff", SqlDbType.BigInt).Value = i_pk_writeOff
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.Text).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_writeOff_delete @pk_writeOff, @pic, @picBranch, @picPosition"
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

#End Region

#Region "approval"

    Public Function writeOff_approve(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDr As SqlDataReader

        Try

            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@pk_writeOff", SqlDbType.BigInt).Value = i_pk_writeOff
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.Parameters.Add("@approvalRemarks", SqlDbType.VarChar, -1).Value = s_approvalRemarks
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_writeOff_approve @pk_writeOff, @pic, @picBranch, @picPosition, @approvalRemarks"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlCmd.CommandTimeout = 420
            o_sqlDr = o_sqlCmd.ExecuteReader

            While o_sqlDr.Read
                If Not IsDBNull(o_sqlDr("Result")) Then i_pk_writeOff = o_sqlDr("Result")
            End While

            o_sqlDr.Close()

            If i_pk_writeOff = 0 Then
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

    Public Function writeOff_pending(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_SqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_SqlCmd.Transaction = o_sqlTransc
            o_SqlCmd.Parameters.Add("@pk_writeOff", SqlDbType.BigInt).Value = i_pk_writeOff
            o_SqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = s_pic
            o_SqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_SqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_SqlCmd.Parameters.Add("@approvalRemarks", SqlDbType.VarChar, -1).Value = s_approvalRemarks
            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "tr_writeOff_pending @pk_writeOff, @pic, @picBranch, @picPosition, @approvalRemarks"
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

    Public Function writeOff_reject(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_SqlTransc As SqlTransaction = Nothing
        Dim o_SqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_SqlTransc = o_sqlConn.BeginTransaction
            o_SqlCmd.Transaction = o_SqlTransc
            o_SqlCmd.Parameters.Add("@pk_writeOff", SqlDbType.BigInt).Value = i_pk_writeOff
            o_SqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = s_pic
            o_SqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_SqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_SqlCmd.Parameters.Add("@approvalRemarks", SqlDbType.VarChar, -1).Value = s_approvalRemarks
            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "tr_writeOff_reject @pk_writeOff, @pic, @picBranch, @picPosition, @approvalRemarks"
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


End Class
