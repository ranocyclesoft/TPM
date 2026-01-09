Imports System.Data.SqlClient

Public Class TrRevalue

#Region "variable"
    'connection string
    'tr write off
    Dim i_pk_revalue As Int64
    Dim i_fk_fixedAsset As Int64
    Dim s_code_revalue As String
    Dim d_date_revalue As DateTime
    Dim i_fk_branch As Int64
    Dim i_fk_section As Int64
    Dim i_fk_location As Int64
    Dim s_user_revalue As String
    Dim i_residualValue_revalue As Int64
    Dim i_residualPeriod_revalue As Int64
    Dim i_value_revalue As Int64
    Dim i_period_revalue As Int64
    Dim i_tax_revalue As Int64
    Dim s_description_revalue As String

    'join column
    Dim s_branchCode As String
    Dim s_branchName As String
    Dim s_locationCode As String
    Dim s_locationName As String
    Dim s_sectionCode As String
    Dim s_sectionName As String
    Dim s_itemCode As String
    Dim s_itemName As String
    Dim s_fixedAssetCode As String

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

#End Region

#Region "property"

    Public Property pk_revalue() As Int64
        Get
            pk_revalue = i_pk_revalue
        End Get
        Set(ByVal value As Int64)
            i_pk_revalue = value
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

    Public Property code_revalue() As String
        Get
            code_revalue = s_code_revalue
        End Get
        Set(ByVal value As String)
            s_code_revalue = value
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

    Public Property date_revalue() As DateTime
        Get
            date_revalue = d_date_revalue
        End Get
        Set(ByVal value As DateTime)
            d_date_revalue = value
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

    Public Property user_revalue() As String
        Get
            user_revalue = s_user_revalue
        End Get
        Set(ByVal value As String)
            s_user_revalue = value
        End Set
    End Property

    Public Property residualValue_revalue() As Int64
        Get
            residualValue_revalue = i_residualValue_revalue
        End Get
        Set(ByVal value As Int64)
            i_residualValue_revalue = value
        End Set
    End Property

    Public Property residualPeriod_revalue() As Int64
        Get
            residualPeriod_revalue = i_residualPeriod_revalue
        End Get
        Set(ByVal value As Int64)
            i_residualPeriod_revalue = value
        End Set
    End Property

    Public Property value_revalue() As Int64
        Get
            value_revalue = i_value_revalue
        End Get
        Set(ByVal value As Int64)
            i_value_revalue = value
        End Set
    End Property

    Public Property period_revalue() As Int64
        Get
            period_revalue = i_period_revalue
        End Get
        Set(ByVal value As Int64)
            i_period_revalue = value
        End Set
    End Property

    Public Property tax_revalue() As Int64
        Get
            tax_revalue = i_tax_revalue
        End Get
        Set(ByVal value As Int64)
            i_tax_revalue = value
        End Set
    End Property

    Public Property description_revalue() As String
        Get
            description_revalue = s_description_revalue
        End Get
        Set(ByVal value As String)
            s_description_revalue = value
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

#End Region

#Region "get"

    Public Function getLastRunningNumber(ByRef strErrorMessage As String) As Integer

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_SqlCmd As New SqlCommand
        Dim o_sqlDR As SqlDataReader

        Try
            o_sqlConn.Open()

            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "tr_revalue_get_lastrunningnumber"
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

    Public Function revalue_check(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_SqlCmd As New SqlCommand
        Dim o_SqlDR As SqlDataReader

        Try
            o_sqlConn.Open()

            With o_SqlCmd
                .Parameters.Add("@code_revalue", SqlDbType.VarChar).Value = s_code_revalue
                .CommandType = CommandType.Text
                .CommandText = "tr_revalue_check @documentNo"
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

    Public Function revalue_get_all(ByRef o_dsJournal As DataSet, ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_sqlCmd As New SqlCommand

        Try

            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@searchTerm", SqlDbType.VarChar, 500).Value = s_searchTerm
                .Parameters.Add("@currentPage", SqlDbType.Int).Value = i_currentPage
                .Parameters.Add("@orderTerm", SqlDbType.VarChar, 100).Value = s_orderTerm
                .CommandType = CommandType.Text
                .CommandText = "tr_revalue_get_all @searchTerm, @currentPage, @orderTerm"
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

    Public Function revalue_get_by_pk(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDR As SqlDataReader

        Try

            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@pk", SqlDbType.BigInt).Value = i_pk_revalue
                .CommandType = CommandType.Text
                .CommandText = "tr_revalue_get_by_pk @pk"
                .Connection = o_sqlConn
                o_sqlDR = .ExecuteReader

                While o_sqlDR.Read
                    If Not IsDBNull(o_sqlDR("pk_revalue")) Then pk_revalue = o_sqlDR("pk_revalue")
                    If Not IsDBNull(o_sqlDR("fk_fixedAsset")) Then fk_fixedAsset = o_sqlDR("fk_fixedAsset")
                    If Not IsDBNull(o_sqlDR("code_revalue")) Then code_revalue = o_sqlDR("code_revalue")
                    If Not IsDBNull(o_sqlDR("date_revalue")) Then date_revalue = o_sqlDR("date_revalue")
                    If Not IsDBNull(o_sqlDR("fk_branch")) Then fk_branch = o_sqlDR("fk_branch")
                    If Not IsDBNull(o_sqlDR("branchCode")) Then branchCode = o_sqlDR("branchCode")
                    If Not IsDBNull(o_sqlDR("branchName")) Then branchName = o_sqlDR("branchName")
                    If Not IsDBNull(o_sqlDR("fk_section")) Then fk_section = o_sqlDR("fk_section")
                    If Not IsDBNull(o_sqlDR("sectionCode")) Then sectionCode = o_sqlDR("sectionCode")
                    If Not IsDBNull(o_sqlDR("sectionName")) Then sectionName = o_sqlDR("sectionName")
                    If Not IsDBNull(o_sqlDR("fk_location")) Then fk_location = o_sqlDR("fk_location")
                    If Not IsDBNull(o_sqlDR("locationCode")) Then locationCode = o_sqlDR("locationCode")
                    If Not IsDBNull(o_sqlDR("locationName")) Then locationName = o_sqlDR("locationName")
                    If Not IsDBNull(o_sqlDR("itemCode")) Then itemCode = o_sqlDR("itemCode")
                    If Not IsDBNull(o_sqlDR("itemName")) Then itemName = o_sqlDR("itemName")
                    If Not IsDBNull(o_sqlDR("fixedAssetCode")) Then fixedAssetCode = o_sqlDR("fixedAssetCode")
                    If Not IsDBNull(o_sqlDR("residualValue_revalue")) Then residualValue_revalue = o_sqlDR("residualValue_revalue")
                    If Not IsDBNull(o_sqlDR("residualPeriod_revalue")) Then residualPeriod_revalue = o_sqlDR("residualPeriod_revalue")
                    If Not IsDBNull(o_sqlDR("value_revalue")) Then value_revalue = o_sqlDR("value_revalue")
                    If Not IsDBNull(o_sqlDR("period_revalue")) Then period_revalue = o_sqlDR("period_revalue")
                    If Not IsDBNull(o_sqlDR("tax_revalue")) Then tax_revalue = o_sqlDR("tax_revalue")
                    If Not IsDBNull(o_sqlDR("description_revalue")) Then description_revalue = o_sqlDR("description_revalue")
                    If Not IsDBNull(o_sqlDR("creatorBy")) Then s_creatorBy = o_sqlDR("creatorBy")
                    If Not IsDBNull(o_sqlDR("lastEditorBy")) Then s_lastEditorBy = o_sqlDR("lastEditorBy")
                    If Not IsDBNull(o_sqlDR("lastEditorDate")) Then d_lastEditorDate = o_sqlDR("lastEditorDate")
                    If Not IsDBNull(o_sqlDR("approvalRemarks_revalue")) Then s_approvalRemarks = o_sqlDR("approvalRemarks_revalue")
                    If Not IsDBNull(o_sqlDR("approvalStatus_revalue")) Then s_approvalStatus = o_sqlDR("approvalStatus_revalue")
                    If Not IsDBNull(o_sqlDR("FullName")) Then _FullName = o_sqlDR("FullName")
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

    Public Function revalue_search(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlCmd.Parameters.Add("@code", SqlDbType.VarChar, 50).Value = search_1
            o_sqlCmd.Parameters.Add("@date", SqlDbType.VarChar, 10).Value = search_2
            o_sqlCmd.Parameters.Add("@searchTerm", SqlDbType.VarChar, 500).Value = searchTerm
            o_sqlCmd.Parameters.Add("@currentPage", SqlDbType.Int).Value = i_currentPage
            o_sqlCmd.Parameters.Add("@orderTerm", SqlDbType.VarChar, 100).Value = s_orderTerm
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_revalue_search @code, @date, @searchTerm, @currentPage, @orderTerm"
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

    Public Function revalue_insert(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDr As SqlDataReader

        Try

            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc

            'insert write off
            o_sqlCmd.Parameters.Add("@fk_fixedAsset", SqlDbType.Int).Value = i_fk_fixedAsset
            o_sqlCmd.Parameters.Add("@code_revalue", SqlDbType.VarChar, 50).Value = s_code_revalue
            o_sqlCmd.Parameters.Add("@date_revalue", SqlDbType.DateTime).Value = d_date_revalue
            o_sqlCmd.Parameters.Add("@fk_branch", SqlDbType.Int).Value = i_fk_branch
            o_sqlCmd.Parameters.Add("@fk_section", SqlDbType.Int).Value = i_fk_section
            o_sqlCmd.Parameters.Add("@fk_location", SqlDbType.Int).Value = i_fk_location
            o_sqlCmd.Parameters.Add("@user_revalue", SqlDbType.VarChar, 50).Value = s_user_revalue
            o_sqlCmd.Parameters.Add("@residualValue_revalue", SqlDbType.Int).Value = i_residualValue_revalue
            o_sqlCmd.Parameters.Add("@residualPeriod_revalue", SqlDbType.Int).Value = i_residualPeriod_revalue
            o_sqlCmd.Parameters.Add("@value_revalue", SqlDbType.BigInt).Value = i_value_revalue
            o_sqlCmd.Parameters.Add("@period_revalue", SqlDbType.BigInt).Value = i_period_revalue
            o_sqlCmd.Parameters.Add("@tax_revalue", SqlDbType.BigInt).Value = i_tax_revalue
            o_sqlCmd.Parameters.Add("@description_revalue", SqlDbType.VarChar, -1).Value = s_description_revalue
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_revalue_insert" & _
                                    " @fk_fixedAsset," & _
                                    " @code_revalue," & _
                                    " @date_revalue," & _
                                    " @fk_branch," & _
                                    " @fk_section," & _
                                    " @fk_location," & _
                                    " @user_revalue," & _
                                    " @residualValue_revalue," & _
                                    " @residualPeriod_revalue," & _
                                    " @value_revalue," & _
                                    " @period_revalue," & _
                                    " @tax_revalue," & _
                                    " @description_revalue," & _
                                    " @pic," & _
                                    " @picBranch," & _
                                    " @picPosition"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlDr = o_sqlCmd.ExecuteReader

            While o_sqlDr.Read
                If Not IsDBNull(o_sqlDr("Result")) Then i_pk_revalue = o_sqlDr("Result")
            End While

            If i_pk_revalue = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            o_sqlDr.Close()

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

    Public Function revalue_update(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc

            'update write off
            o_sqlCmd.Parameters.Add("@pk_revalue", SqlDbType.Int).Value = i_pk_revalue
            o_sqlCmd.Parameters.Add("@fk_fixedAsset", SqlDbType.Int).Value = i_fk_fixedAsset
            o_sqlCmd.Parameters.Add("@code_revalue", SqlDbType.VarChar, 50).Value = s_code_revalue
            o_sqlCmd.Parameters.Add("@date_revalue", SqlDbType.DateTime).Value = d_date_revalue
            o_sqlCmd.Parameters.Add("@fk_branch", SqlDbType.Int).Value = i_fk_branch
            o_sqlCmd.Parameters.Add("@fk_section", SqlDbType.Int).Value = i_fk_section
            o_sqlCmd.Parameters.Add("@fk_location", SqlDbType.Int).Value = i_fk_location
            o_sqlCmd.Parameters.Add("@user_revalue", SqlDbType.VarChar, 50).Value = s_user_revalue
            o_sqlCmd.Parameters.Add("@residualValue_revalue", SqlDbType.Int).Value = i_residualValue_revalue
            o_sqlCmd.Parameters.Add("@residualPeriod_revalue", SqlDbType.Int).Value = i_residualPeriod_revalue
            o_sqlCmd.Parameters.Add("@value_revalue", SqlDbType.BigInt).Value = value_revalue
            o_sqlCmd.Parameters.Add("@period_revalue", SqlDbType.BigInt).Value = period_revalue
            o_sqlCmd.Parameters.Add("@tax_revalue", SqlDbType.BigInt).Value = tax_revalue
            o_sqlCmd.Parameters.Add("@description_revalue", SqlDbType.VarChar, -1).Value = s_description_revalue
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.Parameters.Add("@approvalStatus", SqlDbType.VarChar, 50).Value = s_approvalStatus
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_revalue_update" & _
                                    " @pk_revalue," & _
                                    " @fk_fixedAsset," & _
                                    " @code_revalue," & _
                                    " @date_revalue," & _
                                    " @fk_branch," & _
                                    " @fk_section," & _
                                    " @fk_location," & _
                                    " @user_revalue," & _
                                    " @residualValue_revalue," & _
                                    " @residualPeriod_revalue," & _
                                    " @value_revalue," & _
                                    " @period_revalue," & _
                                    " @tax_revalue," & _
                                    " @description_revalue," & _
                                    " @pic," & _
                                    " @picBranch," & _
                                    " @picPosition," & _
                                    " @approvalStatus"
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

#Region "delete"

    Public Function revalue_delete(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction

            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@pk_revalue", SqlDbType.BigInt).Value = i_pk_revalue
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.Text).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_revalue_delete @pk_revalue, @pic, @picBranch, @picPosition"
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

    Public Function revalue_approve(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDr As SqlDataReader

        Try

            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@pk_revalue", SqlDbType.BigInt).Value = i_pk_revalue
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.Parameters.Add("@approvalRemarks", SqlDbType.VarChar, -1).Value = s_approvalRemarks
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_revalue_approve @pk_revalue, @pic, @picBranch, @picPosition, @approvalRemarks"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlDr = o_sqlCmd.ExecuteReader

            While o_sqlDr.Read
                If Not IsDBNull(o_sqlDr("Result")) Then i_pk_revalue = o_sqlDr("Result")
            End While

            o_sqlDr.Close()

            If i_pk_revalue = 0 Then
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

    Public Function revalue_pending(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_SqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_SqlCmd.Transaction = o_sqlTransc
            o_SqlCmd.Parameters.Add("@pk_revalue", SqlDbType.BigInt).Value = i_pk_revalue
            o_SqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = s_pic
            o_SqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_SqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_SqlCmd.Parameters.Add("@approvalRemarks", SqlDbType.VarChar, -1).Value = s_approvalRemarks
            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "tr_revalue_pending @pk_revalue, @pic, @picBranch, @picPosition, @approvalRemarks"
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

    Public Function revalue_reject(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable ._TPMConnectionString )
        Dim o_SqlTransc As SqlTransaction = Nothing
        Dim o_SqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_SqlTransc = o_sqlConn.BeginTransaction
            o_SqlCmd.Transaction = o_SqlTransc
            o_SqlCmd.Parameters.Add("@pk_revalue", SqlDbType.BigInt).Value = i_pk_revalue
            o_SqlCmd.Parameters.Add("@pic", SqlDbType.VarChar, 50).Value = s_pic
            o_SqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_SqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_SqlCmd.Parameters.Add("@approvalRemarks", SqlDbType.VarChar, -1).Value = s_approvalRemarks
            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "tr_revalue_reject @pk_revalue, @pic, @picBranch, @picPosition, @approvalRemarks"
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
