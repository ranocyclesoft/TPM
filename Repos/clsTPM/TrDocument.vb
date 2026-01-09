Imports System.Data.SqlClient

Public Class TrDocument

#Region "variable"


    'inventoryDocumentHeader
    Dim i_pk_inventoryDocument_id As Int64
    Dim s_documentNo As String
    Dim d_documentDate As DateTime
    Dim s_documentName As String
    Dim i_fk_reminderTo_id As Int64
    Dim d_documentDueDate As DateTime
    Dim s_remarks As String

    'inventoryDocumentDetail
    Dim o_dtInventoryDocumentDetail As DataTable

    'temp variable
    Dim s_positionName As String

    Dim s_result As String
    Dim s_searchTerm As String
    Dim s_orderTerm As String
    Dim i_currentPage As Integer
    Dim s_pic As String
    Dim i_picBranch As Int64
    Dim i_picPosition As Int64
    Dim d_picDate As DateTime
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

    Public Property pk_inventoryDocument_id() As Int64
        Get
            pk_inventoryDocument_id = i_pk_inventoryDocument_id
        End Get
        Set(ByVal value As Int64)
            i_pk_inventoryDocument_id = value
        End Set
    End Property

    Public Property documentNo() As String
        Get
            documentNo = s_documentNo
        End Get
        Set(ByVal value As String)
            s_documentNo = value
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

    Public Property documentDate() As DateTime
        Get
            documentDate = d_documentDate
        End Get
        Set(ByVal value As DateTime)
            d_documentDate = value
        End Set
    End Property

    Public Property documentName() As String
        Get
            documentName = s_documentName
        End Get
        Set(ByVal value As String)
            s_documentName = value
        End Set
    End Property

    Public Property fk_reminderTo_id() As Int64
        Get
            fk_reminderTo_id = i_fk_reminderTo_id
        End Get
        Set(ByVal value As Int64)
            i_fk_reminderTo_id = value
        End Set
    End Property

    Public Property documentDueDate() As DateTime
        Get
            documentDueDate = d_documentDueDate
        End Get
        Set(ByVal value As DateTime)
            d_documentDueDate = value
        End Set
    End Property

    Public Property remarks() As String
        Get
            remarks = s_remarks
        End Get
        Set(ByVal value As String)
            s_remarks = value
        End Set
    End Property

    Public Property dtInventoryDocumentDetail() As DataTable
        Get
            dtInventoryDocumentDetail = o_dtInventoryDocumentDetail
        End Get
        Set(ByVal value As DataTable)
            o_dtInventoryDocumentDetail = value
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

#End Region

#Region "get"

    Public Function getLastRunningNumber(ByRef strErrorMessage As String) As Integer

        Dim o_SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_SqlCmd As New SqlCommand
        Dim o_sqlDR As SqlDataReader

        Try
            o_SqlConn.Open()

            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "tr_inventoryDocument_get_lastrunningnumber"
            o_SqlCmd.Connection = o_SqlConn
            o_sqlDR = o_SqlCmd.ExecuteReader

            While o_sqlDR.Read
                If Not IsDBNull(o_sqlDR("Result")) Then s_result = o_sqlDR("Result")
            End While

            Return True

        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            o_SqlConn.Close()
        End Try

    End Function

    Public Function inventoryDocument_check(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_SqlCmd As New SqlCommand
        Dim o_SqlDR As SqlDataReader

        Try
            o_sqlConn.Open()

            With o_SqlCmd
                .Parameters.Add("@documentNo", SqlDbType.VarChar).Value = s_documentNo
                .CommandType = CommandType.Text
                .CommandText = "tr_inventoryDocument_check @documentNo"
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

    Public Function inventoryDocument_get_all(ByRef o_dsJournal As DataSet, ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try

            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@searchTerm", SqlDbType.VarChar, 500).Value = s_searchTerm
                .Parameters.Add("@currentPage", SqlDbType.Int).Value = i_currentPage
                .Parameters.Add("@orderTerm", SqlDbType.VarChar, 100).Value = s_orderTerm
                .CommandType = CommandType.Text
                .CommandText = "tr_inventoryDocument_get_all @searchTerm, @currentPage, @orderTerm"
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

    Public Function inventoryDocument_get_by_pk(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDR As SqlDataReader

        Try

            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@pk", SqlDbType.BigInt).Value = i_pk_inventoryDocument_id
                .CommandType = CommandType.Text
                .CommandText = "tr_inventoryDocument_get_by_pk @pk"
                .Connection = o_sqlConn
                o_sqlDR = .ExecuteReader

                While o_sqlDR.Read
                    If Not IsDBNull(o_sqlDR("pk_inventoryDocument_id")) Then i_pk_inventoryDocument_id = o_sqlDR("pk_inventoryDocument_id")
                    If Not IsDBNull(o_sqlDR("documentNo")) Then s_documentNo = o_sqlDR("documentNo")
                    If Not IsDBNull(o_sqlDR("documentDate")) Then d_documentDate = o_sqlDR("documentDate")
                    If Not IsDBNull(o_sqlDR("documentName")) Then s_documentName = o_sqlDR("documentName")
                    If Not IsDBNull(o_sqlDR("fk_reminderTo_id")) Then i_fk_reminderTo_id = o_sqlDR("fk_reminderTo_id")
                    If Not IsDBNull(o_sqlDR("positionName")) Then s_positionName = o_sqlDR("positionName")
                    If Not IsDBNull(o_sqlDR("documentDueDate")) Then d_documentDueDate = o_sqlDR("documentDueDate")
                    If Not IsDBNull(o_sqlDR("remarks")) Then s_remarks = o_sqlDR("remarks")
                    If Not IsDBNull(o_sqlDR("creatorBy")) Then s_creatorBy = o_sqlDR("creatorBy")
                    If Not IsDBNull(o_sqlDR("lastEditorBy")) Then s_lastEditorBy = o_sqlDR("lastEditorBy")
                    If Not IsDBNull(o_sqlDR("lastEditorDate")) Then d_lastEditorDate = o_sqlDR("lastEditorDate")
                    If Not IsDBNull(o_sqlDR("approvalRemarks_inventoryDocument")) Then s_approvalRemarks = o_sqlDR("approvalRemarks_inventoryDocument")
                    If Not IsDBNull(o_sqlDR("approvalStatus_InventoryDocument")) Then s_approvalStatus = o_sqlDR("approvalStatus_InventoryDocument")
                    If Not IsDBNull(o_sqlDR("FullName")) Then FullName = o_sqlDR("FullName")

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

    Public Function inventoryDocument_search(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean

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
            o_sqlCmd.CommandText = "tr_inventoryDocument_search @code, @date, @searchTerm, @currentPage, @orderTerm"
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

    Public Function inventoryDocumentDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@pk", SqlDbType.BigInt).Value = i_pk_inventoryDocument_id
                .CommandType = CommandType.Text
                .CommandText = "tr_inventoryDocumentDetail_get_by_fkHeader @pk"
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

    Public Function inventoryDocument_Reminder(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlCmd.Parameters.Add("@PICBranch", SqlDbType.VarChar, 50).Value = picBranch
            o_sqlCmd.Parameters.Add("@PICPosition", SqlDbType.VarChar, 10).Value = picPosition
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "Tr_InventoryDocument_GetReminder @PICBranch, @PICPosition"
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

    Public Function inventoryDocument_insert(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDr As SqlDataReader

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc

            'insert header
            o_sqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar, 50).Value = s_documentNo
            o_sqlCmd.Parameters.Add("@documentDate", SqlDbType.DateTime).Value = d_documentDate
            o_sqlCmd.Parameters.Add("@documentName", SqlDbType.VarChar, 50).Value = s_documentName
            o_sqlCmd.Parameters.Add("@fk_reminderTo_id", SqlDbType.BigInt).Value = i_fk_reminderTo_id
            o_sqlCmd.Parameters.Add("@documentDueDate", SqlDbType.DateTime).Value = d_documentDueDate
            o_sqlCmd.Parameters.Add("@remaks", SqlDbType.Text).Value = s_remarks
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.Text).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_inventoryDocument_insert" &
                                    " @documentNo," &
                                    " @documentDate," &
                                    " @documentName," &
                                    " @fk_reminderTo_id," &
                                    " @documentDueDate," &
                                    " @remaks," &
                                    " @pic," &
                                    " @picBranch," &
                                    " @picPosition"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlDr = o_sqlCmd.ExecuteReader

            While o_sqlDr.Read
                If Not IsDBNull(o_sqlDr("Result")) Then i_pk_inventoryDocument_id = o_sqlDr("Result")
            End While

            If i_pk_inventoryDocument_id = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            o_sqlDr.Close()

            'insert detail
            For i As Integer = 0 To o_dtInventoryDocumentDetail.Rows.Count - 1
                o_sqlCmd = New SqlCommand
                o_sqlCmd.Transaction = o_sqlTransc
                o_sqlCmd.Parameters.Add("@fk_InventoryDocument_Id", SqlDbType.BigInt).Value = i_pk_inventoryDocument_id
                o_sqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = o_dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                o_sqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = o_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                o_sqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                o_sqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = o_dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                o_sqlCmd.CommandType = CommandType.Text
                o_sqlCmd.CommandText = "tr_inventoryDocumentDetail_insert" &
                                        " @fk_InventoryDocument_Id," &
                                        " @documentNo," &
                                        " @fileName," &
                                        " @contentType," &
                                        " @isiFile"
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
            o_dtInventoryDocumentDetail.Dispose()
            o_sqlConn.Close()
            o_sqlConn.Dispose()
            o_sqlTransc.Dispose()
            o_sqlCmd.Dispose()
        End Try

    End Function

#End Region

#Region "update"

    Public Function inventoryDocument_update(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc

            'update header
            o_sqlCmd.Parameters.Add("@pk", SqlDbType.VarChar, 50).Value = i_pk_inventoryDocument_id
            o_sqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar, 50).Value = s_documentNo
            o_sqlCmd.Parameters.Add("@documentDate", SqlDbType.DateTime).Value = d_documentDate
            o_sqlCmd.Parameters.Add("@documentName", SqlDbType.VarChar, 50).Value = s_documentName
            o_sqlCmd.Parameters.Add("@fk_reminderTo_id", SqlDbType.BigInt).Value = i_fk_reminderTo_id
            o_sqlCmd.Parameters.Add("@documentDueDate", SqlDbType.DateTime).Value = d_documentDueDate
            o_sqlCmd.Parameters.Add("@remaks", SqlDbType.Text).Value = s_remarks
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.Text).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.Parameters.Add("@approvalStatus", SqlDbType.VarChar, 50).Value = s_approvalStatus
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_inventoryDocument_update" &
                                    " @pk," &
                                    " @documentNo," &
                                    " @documentDate," &
                                    " @documentName," &
                                    " @fk_reminderTo_id," &
                                    " @documentDueDate," &
                                    " @remaks," &
                                    " @pic," &
                                    " @picBranch," &
                                    " @picPosition," &
                                    " @approvalStatus"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlCmd.ExecuteNonQuery()

            'delete detail
            o_sqlCmd = New SqlCommand
            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@fk_inventoryDocument_id", SqlDbType.BigInt).Value = i_pk_inventoryDocument_id
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_inventoryDocumentDetail_delete @fk_inventoryDocument_id"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlCmd.ExecuteNonQuery()

            'insert detail
            For i As Integer = 0 To o_dtInventoryDocumentDetail.Rows.Count - 1
                o_sqlCmd = New SqlCommand
                o_sqlCmd.Transaction = o_sqlTransc
                o_sqlCmd.Parameters.Add("@fk_InventoryDocument_Id", SqlDbType.BigInt).Value = i_pk_inventoryDocument_id
                o_sqlCmd.Parameters.Add("@documentNo", SqlDbType.VarChar).Value = o_dtInventoryDocumentDetail.Rows(i).Item("documentNo").ToString
                o_sqlCmd.Parameters.Add("@fileName", SqlDbType.VarChar).Value = o_dtInventoryDocumentDetail.Rows(i).Item("fileName").ToString
                o_sqlCmd.Parameters.Add("@contentType", SqlDbType.VarChar).Value = String.Empty
                o_sqlCmd.Parameters.Add("@isiFile", SqlDbType.Binary).Value = o_dtInventoryDocumentDetail.Rows(i).Item("isiFile")
                o_sqlCmd.CommandType = CommandType.Text
                o_sqlCmd.CommandText = "tr_inventoryDocumentDetail_insert" &
                                        " @fk_InventoryDocument_Id," &
                                        " @documentNo," &
                                        " @fileName," &
                                        " @contentType," &
                                        " @isiFile"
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
            o_dtInventoryDocumentDetail.Dispose()
            o_sqlConn.Close()
            o_sqlConn.Dispose()
            o_sqlTransc.Dispose()
            o_sqlCmd.Dispose()
        End Try

    End Function

#End Region

#Region "delete"

    Public Function inventoryDocument_delete(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction

            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = i_pk_inventoryDocument_id
            o_sqlCmd.Parameters.Add("@pic", SqlDbType.Text).Value = s_pic
            o_sqlCmd.Parameters.Add("@picBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@picPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_inventoryDocument_delete @pk, @pic, @picBranch, @picPosition"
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

    Public Function inventoryDocument_approve(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDr As SqlDataReader

        Try

            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = i_pk_inventoryDocument_id
            o_sqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = s_pic
            o_sqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = i_picBranch
            o_sqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = i_picPosition
            o_sqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = s_approvalRemarks
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_inventoryDocument_approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlDr = o_sqlCmd.ExecuteReader

            While o_sqlDr.Read
                If Not IsDBNull(o_sqlDr("Result")) Then i_pk_inventoryDocument_id = o_sqlDr("Result")
            End While

            o_sqlDr.Close()

            If i_pk_inventoryDocument_id = 0 Then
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

    Public Function inventoryDocument_pending(ByRef s_strErrorMessage As String) As Boolean

        Dim o_SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_SqlCmd As New SqlCommand

        Try
            o_SqlConn.Open()
            o_sqlTransc = o_SqlConn.BeginTransaction
            o_SqlCmd.Transaction = o_sqlTransc
            o_SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = i_pk_inventoryDocument_id
            o_SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = s_pic
            o_SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = i_picBranch
            o_SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = i_picPosition
            o_SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = s_approvalRemarks
            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "tr_inventoryDocument_pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
            o_SqlCmd.Connection = o_SqlConn
            o_SqlCmd.ExecuteNonQuery()

            o_sqlTransc.Commit()

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            o_sqlTransc.Rollback()
            Return False
        Finally
            o_SqlConn.Close()
            o_SqlConn.Dispose()
            o_sqlTransc.Dispose()
            o_SqlCmd.Dispose()
        End Try

    End Function

    Public Function inventoryDocument_reject(ByRef s_strErrorMessage As String) As Boolean

        Dim o_SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_SqlTransc As SqlTransaction = Nothing
        Dim o_SqlCmd As New SqlCommand

        Try
            o_SqlConn.Open()
            o_SqlTransc = o_SqlConn.BeginTransaction
            o_SqlCmd.Transaction = o_SqlTransc
            o_SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = i_pk_inventoryDocument_id
            o_SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = s_pic
            o_SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = i_picBranch
            o_SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = i_picPosition
            o_SqlCmd.Parameters.Add("@ApprovalRemarks", SqlDbType.VarChar, -1).Value = s_approvalRemarks
            o_SqlCmd.CommandType = CommandType.Text
            o_SqlCmd.CommandText = "tr_inventoryDocument_reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
            o_SqlCmd.Connection = o_SqlConn
            o_SqlCmd.ExecuteNonQuery()

            o_SqlTransc.Commit()

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            o_SqlTransc.Rollback()
            Return False
        Finally
            o_SqlConn.Close()
            o_SqlConn.Dispose()
            o_SqlTransc.Dispose()
            o_SqlCmd.Dispose()
        End Try

    End Function

#End Region

End Class
