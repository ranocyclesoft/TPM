Imports System.Data.SqlClient

Public Class TrJournal

#Region "variable"


    'journalHeader
    Dim i_pk_journal As Int64
    Dim s_code_journal As String
    Dim d_date_journal As DateTime
    Dim i_fk_branch As Int64
    Dim s_description_journal As String
    Dim i_fk_reference As Int64
    Dim s_referenceType As String

    'journalDetail
    Dim o_dtJurnalDetail As DataTable

    'temp variable
    Dim s_result As String
    Dim s_searchTerm As String
    Dim s_orderTerm As String
    Dim i_currentPage As Integer
    Dim d_date1 As DateTime
    Dim d_date2 As DateTime
#End Region

#Region "property"

    Public Property pk_journal() As Int64
        Get
            pk_journal = i_pk_journal
        End Get
        Set(ByVal value As Int64)
            i_pk_journal = value
        End Set
    End Property

    Public Property code_journal() As String
        Get
            code_journal = s_code_journal
        End Get
        Set(ByVal value As String)
            s_code_journal = value
        End Set
    End Property

    Public Property date_journal() As DateTime
        Get
            date_journal = d_date_journal
        End Get
        Set(ByVal value As DateTime)
            d_date_journal = value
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

    Public Property description_journal() As String
        Get
            description_journal = s_description_journal
        End Get
        Set(ByVal value As String)
            s_description_journal = value
        End Set
    End Property

    Public Property fk_reference() As Int64
        Get
            fk_reference = i_fk_reference
        End Get
        Set(ByVal value As Int64)
            i_fk_reference = value
        End Set
    End Property

    Public Property referenceType() As String
        Get
            referenceType = s_referenceType
        End Get
        Set(ByVal value As String)
            s_referenceType = value
        End Set
    End Property

    Public Property dtJurnalDetail() As DataTable
        Get
            dtJurnalDetail = o_dtJurnalDetail
        End Get
        Set(ByVal value As DataTable)
            o_dtJurnalDetail = value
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

    Public Property date1() As DateTime
        Get
            date1 = d_date1
        End Get
        Set(ByVal value As DateTime)
            d_date1 = value
        End Set
    End Property

    Public Property date2() As DateTime
        Get
            date2 = d_date2
        End Get
        Set(ByVal value As DateTime)
            d_date2 = value
        End Set
    End Property

#End Region

#Region "get"

    Public Function journal_create(ByRef o_dsJournal As DataSet, ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_SqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_SqlCmd
                .Parameters.Add("@prmFkBranch", SqlDbType.VarChar).Value = i_fk_branch
                .Parameters.Add("@prmDate1", SqlDbType.DateTime).Value = d_date1
                .Parameters.Add("@prmDate2", SqlDbType.DateTime).Value = d_date2
                .CommandType = CommandType.Text
                .CommandText = "tr_jurnal_create @prmFkBranch, @prmDate1, @prmDate2"
                .Connection = o_sqlConn
            End With

            Dim SqlDA As New SqlDataAdapter(o_SqlCmd)
            SqlDA.Fill(o_dsJournal)

            Return True

        Catch ex As Exception
            s_strErrorMessage = ex.Message
            Return False
        Finally
            o_sqlConn.Close()
        End Try

    End Function

    Public Function journal_check(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_SqlCmd As New SqlCommand
        Dim o_SqlDR As SqlDataReader

        Try
            o_sqlConn.Open()

            With o_SqlCmd
                .Parameters.Add("@code", SqlDbType.VarChar).Value = s_code_journal
                .CommandType = CommandType.Text
                .CommandText = "tr_jurnal_check @code"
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

    Public Function journal_get_all(ByRef o_dsJournal As DataSet, ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try

            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@searchTerm", SqlDbType.VarChar, 500).Value = s_searchTerm
                .Parameters.Add("@currentPage", SqlDbType.Int).Value = i_currentPage
                .Parameters.Add("@orderTerm", SqlDbType.VarChar, 100).Value = s_orderTerm
                .CommandType = CommandType.Text
                .CommandText = "tr_journal_get_all @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function journal_get_by_pk(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDR As SqlDataReader

        Try

            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@pk", SqlDbType.BigInt).Value = i_pk_journal
                .CommandType = CommandType.Text
                .CommandText = "tr_journal_get_by_pk @pk"
                .Connection = o_sqlConn
                o_sqlDR = .ExecuteReader

                While o_sqlDR.Read
                    If Not IsDBNull(o_sqlDR("Pk_Journal")) Then i_pk_journal = o_sqlDR("Pk_Journal")
                    If Not IsDBNull(o_sqlDR("Code_Journal")) Then s_code_journal = o_sqlDR("Code_Journal")
                    If Not IsDBNull(o_sqlDR("Date_Journal")) Then d_date_journal = o_sqlDR("Date_Journal")
                    If Not IsDBNull(o_sqlDR("Fk_Branch")) Then i_fk_branch = o_sqlDR("Fk_Branch")
                    If Not IsDBNull(o_sqlDR("Description_Journal")) Then s_description_journal = o_sqlDR("Description_Journal")
                    If Not IsDBNull(o_sqlDR("Fk_Reference")) Then i_fk_reference = o_sqlDR("Fk_Reference")
                    If Not IsDBNull(o_sqlDR("ReferenceType")) Then s_referenceType = o_sqlDR("ReferenceType")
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

    Public Function journalDetail_get_by_pk(ByRef o_dsJournalDetail As DataSet, ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()

            With o_sqlCmd
                .Parameters.Add("@pk", SqlDbType.BigInt).Value = i_pk_journal
                .CommandType = CommandType.Text
                .CommandText = "tr_journalDetail_get_by_pk @pk"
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

#End Region

#Region "insert"

    Public Function journal_insert(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand
        Dim o_sqlDr As SqlDataReader

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc

            'insert header
            o_sqlCmd.Parameters.Add("@Code_Journal", SqlDbType.VarChar, 50).Value = s_code_journal
            o_sqlCmd.Parameters.Add("@Date_Journal", SqlDbType.BigInt).Value = d_date_journal
            o_sqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.VarChar, 50).Value = i_fk_branch
            o_sqlCmd.Parameters.Add("@Description_Journal", SqlDbType.BigInt).Value = s_description_journal
            o_sqlCmd.Parameters.Add("@Fk_Reference", SqlDbType.BigInt).Value = i_fk_reference
            o_sqlCmd.Parameters.Add("@ReferenceType", SqlDbType.BigInt).Value = s_referenceType
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_jurnal_insert" &
                                    " @Code_Journal," &
                                    " @Date_Journal," &
                                    " @Fk_Branch," &
                                    " @Description_Journal," &
                                    " @Fk_Reference," &
                                    " @ReferenceType"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlDr = o_sqlCmd.ExecuteReader

            While o_sqlDr.Read
                If Not IsDBNull(o_sqlDr("Result")) Then i_pk_journal = o_sqlDr("Result")
            End While

            o_sqlDr.Close()

            'insert detail
            For i As Integer = 0 To o_dtJurnalDetail.Rows.Count - 1
                o_sqlCmd = New SqlCommand
                o_sqlCmd.Transaction = o_sqlTransc
                o_sqlCmd.Parameters.Add("@Fk_Journal", SqlDbType.BigInt).Value = i_pk_journal
                o_sqlCmd.Parameters.Add("@COA_JournalDetail", SqlDbType.VarChar).Value = o_dtJurnalDetail.Rows(i).Item("COA_JournalDetail").ToString
                o_sqlCmd.Parameters.Add("@AccountSide_JournalDetail", SqlDbType.VarChar).Value = o_dtJurnalDetail.Rows(i).Item("AccountSide_JournalDetail").ToString
                o_sqlCmd.Parameters.Add("@Value_JournalDetail", SqlDbType.Decimal).Value = o_dtJurnalDetail.Rows(i).Item("Value_JournalDetail")
                o_sqlCmd.CommandType = CommandType.Text
                o_sqlCmd.CommandText = "tr_jurnalDetail_insert" &
                                        " @Fk_Journal," &
                                        " @COA_JournalDetail," &
                                        " @AccountSide_JournalDetail," &
                                        " @Value_JournalDetail"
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
            o_dtJurnalDetail.Dispose()
            o_sqlConn.Close()
            o_sqlConn.Dispose()
            o_sqlTransc.Dispose()
            o_sqlCmd.Dispose()
        End Try

    End Function

#End Region

#Region "update"

    Public Function journal_update(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction
            o_sqlCmd.Transaction = o_sqlTransc

            'update header
            o_sqlCmd.Parameters.Add("@Pk_Journal", SqlDbType.BigInt).Value = i_pk_journal
            o_sqlCmd.Parameters.Add("@Code_Journal", SqlDbType.VarChar, 50).Value = s_code_journal
            o_sqlCmd.Parameters.Add("@Date_Journal", SqlDbType.BigInt).Value = d_date_journal
            o_sqlCmd.Parameters.Add("@Fk_Branch", SqlDbType.VarChar, 50).Value = i_fk_branch
            o_sqlCmd.Parameters.Add("@Description_Journal", SqlDbType.BigInt).Value = s_description_journal
            o_sqlCmd.Parameters.Add("@Fk_Reference", SqlDbType.BigInt).Value = i_fk_reference
            o_sqlCmd.Parameters.Add("@ReferenceType", SqlDbType.BigInt).Value = s_referenceType
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_jurnal_update" &
                                    " @Pk_Journal," &
                                    " @Code_Journal," &
                                    " @Date_Journal," &
                                    " @Fk_Branch," &
                                    " @Description_Journal," &
                                    " @Fk_Reference," &
                                    " @ReferenceType"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlCmd.ExecuteNonQuery()

            'delete detail
            o_sqlCmd = New SqlCommand
            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@Fk_Journal", SqlDbType.BigInt).Value = i_pk_journal
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_jurnal_detail_delete @Fk_Journal"
            o_sqlCmd.Connection = o_sqlConn
            o_sqlCmd.ExecuteNonQuery()

            'insert detail
            For i As Integer = 0 To o_dtJurnalDetail.Rows.Count - 1
                o_sqlCmd = New SqlCommand
                o_sqlCmd.Transaction = o_sqlTransc
                o_sqlCmd.Parameters.Add("@Fk_Journal", SqlDbType.BigInt).Value = i_pk_journal
                o_sqlCmd.Parameters.Add("@COA_JournalDetail", SqlDbType.VarChar).Value = o_dtJurnalDetail.Rows(i).Item("COA_JournalDetail").ToString
                o_sqlCmd.Parameters.Add("@AccountSide_JournalDetail", SqlDbType.VarChar).Value = o_dtJurnalDetail.Rows(i).Item("AccountSide_JournalDetail").ToString
                o_sqlCmd.Parameters.Add("@Value_JournalDetail", SqlDbType.Decimal).Value = o_dtJurnalDetail.Rows(i).Item("Value_JournalDetail")
                o_sqlCmd.CommandType = CommandType.Text
                o_sqlCmd.CommandText = "tr_jurnalDetail_insert" &
                                        " @Fk_Journal," &
                                        " @COA_JournalDetail," &
                                        " @AccountSide_JournalDetail," &
                                        " @Value_JournalDetail"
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
            o_dtJurnalDetail.Dispose()
            o_sqlConn.Close()
            o_sqlConn.Dispose()
            o_sqlTransc.Dispose()
            o_sqlCmd.Dispose()
        End Try

    End Function

#End Region

#Region "delete"

    Public Function journal_delete(ByRef s_strErrorMessage As String) As Boolean

        Dim o_sqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim o_sqlTransc As SqlTransaction = Nothing
        Dim o_sqlCmd As New SqlCommand

        Try
            o_sqlConn.Open()
            o_sqlTransc = o_sqlConn.BeginTransaction

            o_sqlCmd.Transaction = o_sqlTransc
            o_sqlCmd.Parameters.Add("@Pk_Journal", SqlDbType.BigInt).Value = i_pk_journal
            o_sqlCmd.CommandType = CommandType.Text
            o_sqlCmd.CommandText = "tr_jurnalDetail_delete @Pk_Journal"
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

End Class
