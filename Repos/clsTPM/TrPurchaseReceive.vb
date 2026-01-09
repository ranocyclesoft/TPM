Imports System.Data.SqlClient

Public Class TrPurchaseReceive
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _FkPurchaseOrder As Int64
    Dim _FkShipping As Int64
    Dim _Permit As String
    Dim _SubmittedBy As String
    Dim _ReceivedBy As String
    Dim _isAllReceived As Boolean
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
    Dim _Version As Integer
    Dim _dtItem As DataTable
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As String
    Dim _CodePurchaseOrder As String
    Dim _DatePurchaseOrder As DateTime
    Dim _CodeShipping As String
    Dim _NameShipping As String
    Dim _FKItem As Integer
    Dim _strSearch2 As String
    Dim _Qty As Integer
    Dim _ReceivedLabel As Boolean
    Dim _LabelDate As DateTime

#End Region

#Region "Property"
    Public Property LabelDate() As DateTime
        Get
            LabelDate = _LabelDate
        End Get
        Set(ByVal value As DateTime)
            _LabelDate = value
        End Set
    End Property
    Public Property ReceivedLabel() As Boolean
        Get
            ReceivedLabel = _ReceivedLabel
        End Get
        Set(ByVal value As Boolean)
            _ReceivedLabel = value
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

    Public Property FkPurchaseOrder() As Int64
        Get
            FkPurchaseOrder = _FkPurchaseOrder
        End Get
        Set(ByVal value As Int64)
            _FkPurchaseOrder = value
        End Set
    End Property

    Public Property FkShipping() As Int64
        Get
            FkShipping = _FkShipping
        End Get
        Set(ByVal value As Int64)
            _FkShipping = value
        End Set
    End Property

    Public Property Permit() As String
        Get
            Permit = _Permit
        End Get
        Set(ByVal value As String)
            _Permit = value
        End Set
    End Property

    Public Property SubmittedBy() As String
        Get
            SubmittedBy = _SubmittedBy
        End Get
        Set(ByVal value As String)
            _SubmittedBy = value
        End Set
    End Property

    Public Property ReceivedBy() As String
        Get
            ReceivedBy = _ReceivedBy
        End Get
        Set(ByVal value As String)
            _ReceivedBy = value
        End Set
    End Property

    Public Property isAllReceived() As Boolean
        Get
            isAllReceived = _isAllReceived
        End Get
        Set(ByVal value As Boolean)
            _isAllReceived = value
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

    Public Property CodePurchaseOrder() As String
        Get
            CodePurchaseOrder = _CodePurchaseOrder
        End Get
        Set(ByVal value As String)
            _CodePurchaseOrder = value
        End Set
    End Property

    Public Property DatePurchaseOrder() As DateTime
        Get
            DatePurchaseOrder = _DatePurchaseOrder
        End Get
        Set(ByVal value As DateTime)
            _DatePurchaseOrder = value
        End Set
    End Property

    Public Property CodeShipping() As String
        Get
            CodeShipping = _CodeShipping
        End Get
        Set(ByVal value As String)
            _CodeShipping = value
        End Set
    End Property

    Public Property NameShipping() As String
        Get
            NameShipping = _NameShipping
        End Get
        Set(ByVal value As String)
            _NameShipping = value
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

    Public Property FKItem() As Integer
        Get
            FKItem = _FKItem
        End Get
        Set(ByVal value As Integer)
            _FKItem = value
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

    Public Property Qty() As Integer
        Get
            Qty = _Qty
        End Get
        Set(ByVal value As Integer)
            _Qty = value
        End Set
    End Property

#End Region

#Region "Retrieve"
    Public Function CheckPurchaseReceive(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReceive_Check @Code"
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

    Public Function RetrievePurchaseReceive(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReceive_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePurchaseReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReceive_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_PurchaseReceive")) Then _Code = SqlDr("Code_PurchaseReceive")
                If Not IsDBNull(SqlDr("Date_PurchaseReceive")) Then _TDate = SqlDr("Date_PurchaseReceive")
                If Not IsDBNull(SqlDr("Fk_PurchaseOrder")) Then _FkPurchaseOrder = SqlDr("Fk_PurchaseOrder")
                If Not IsDBNull(SqlDr("Fk_Shipping")) Then _FkShipping = SqlDr("Fk_Shipping")
                If Not IsDBNull(SqlDr("Permit_PurchaseReceive")) Then _Permit = SqlDr("Permit_PurchaseReceive")
                If Not IsDBNull(SqlDr("SubmittedBy_PurchaseReceive")) Then _SubmittedBy = SqlDr("SubmittedBy_PurchaseReceive")
                If Not IsDBNull(SqlDr("ReceivedBy_PurchaseReceive")) Then _ReceivedBy = SqlDr("ReceivedBy_PurchaseReceive")
                If Not IsDBNull(SqlDr("isAllReceived")) Then _isAllReceived = SqlDr("isAllReceived")
                If Not IsDBNull(SqlDr("Description_PurchaseReceive")) Then _Description = SqlDr("Description_PurchaseReceive")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _LastEditorBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _LastEditorPosition = SqlDr("LastEditorPosition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _LastEditorBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _LastEditorDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("Code_PurchaseOrder")) Then _CodePurchaseOrder = SqlDr("Code_PurchaseOrder")
                If Not IsDBNull(SqlDr("Date_PurchaseOrder")) Then _DatePurchaseOrder = SqlDr("Date_PurchaseOrder")
                If Not IsDBNull(SqlDr("Code_Shipping")) Then _CodeShipping = SqlDr("Code_Shipping")
                If Not IsDBNull(SqlDr("Name_Shipping")) Then _NameShipping = SqlDr("Name_Shipping")
                If Not IsDBNull(SqlDr("ReceivedLabel")) Then _ReceivedLabel = SqlDr("ReceivedLabel")
                If Not IsDBNull(SqlDr("LabelDate")) Then _LabelDate = SqlDr("LabelDate")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePurchaseReceiveSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseReceive_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrievePurchaseReceiveSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, -1).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReceive_Search @BySearch, @TxtSearch"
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

    Public Function RetrievePurchaseReceiveDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
#End Region

#Region "Insert"
    Public Function CreatePurchaseReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction = Nothing
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FKItem", SqlDbType.BigInt).Value = _FKItem
            SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _FkShipping
            SqlCmd.Parameters.Add("@Permit", SqlDbType.VarChar, 50).Value = _Permit
            SqlCmd.Parameters.Add("@SubmittedBy", SqlDbType.VarChar, 50).Value = _SubmittedBy
            SqlCmd.Parameters.Add("@ReceivedBy", SqlDbType.VarChar, 50).Value = _ReceivedBy
            SqlCmd.Parameters.Add("@isAllReceived", SqlDbType.Bit).Value = _isAllReceived
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReceive_Insert @Code, @FkPurchaseOrder, @FkShipping, @Permit, @SubmittedBy, @ReceivedBy, @isAllReceived, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.CommandTimeout = 420
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While
            SqlDr.Close()

            For i As Integer = 0 To _dtItem.Rows.Count - 1
                'Qty = _dtItem.Rows(i).Item("Qty_PurchaseReceiveDetail").ToString
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_PurchaseRequest").ToString
                SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Item").ToString
                SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtItem.Rows(i).Item("Name_PurchaseReceiveDetail").ToString
                SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Qty_PurchaseReceiveDetail").ToString '_Qty
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("Description_PurchaseReceiveDetail").ToString
                SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseReceiveDetail_Insert @FkPurchaseReceive, @FkPurchaseRequest, @FkItem, @Name, @Qty, @Description, @PICBranch"
                SqlCmd.Connection = SqlConn
                SqlCmd.CommandTimeout = 420
                SqlCmd.ExecuteNonQuery()
            Next

            'SqlCmd = New SqlCommand
            'SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = 0
            'SqlCmd.Parameters.Add("@code", SqlDbType.VarChar, 100).Value = _Code
            'SqlCmd.Parameters.Add("@transactionType", SqlDbType.VarChar, 100).Value = "purchaseReceive"
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "tr_journal_insert @pk, @code, @transactionType"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()


            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@pk", SqlDbType.BigInt).Value = 0
            SqlCmd.Parameters.Add("@code", SqlDbType.VarChar, 100).Value = _Code
            SqlCmd.Parameters.Add("@transactionType", SqlDbType.VarChar, 100).Value = "purchaseReceive"
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "tr_ProposedJournalReceive_insert @pk, @code, @transactionType"
            SqlCmd.Connection = SqlConn
            SqlCmd.CommandTimeout = 420
            SqlCmd.ExecuteNonQuery()



            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            SqlTransc.Rollback()
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditPurchaseReceive(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkPurchaseOrder", SqlDbType.BigInt).Value = _FkPurchaseOrder
            SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _FkShipping
            SqlCmd.Parameters.Add("@Permit", SqlDbType.VarChar, 50).Value = _Permit
            SqlCmd.Parameters.Add("@SubmittedBy", SqlDbType.VarChar, 50).Value = _SubmittedBy
            SqlCmd.Parameters.Add("@ReceivedBy", SqlDbType.VarChar, 50).Value = _ReceivedBy
            SqlCmd.Parameters.Add("@isAllReceived", SqlDbType.Bit).Value = _isAllReceived
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReceive_Edit @Pk, @Code, @FkPurchaseOrder, @FkShipping, @Permit, @SubmittedBy, @ReceivedBy, @isAllReceived, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'SqlCmd = New SqlCommand
            'SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "PurchaseReceiveDetail_Delete @FkPurchaseReceive"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtItem.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _Pk
            '    SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_PurchaseRequest").ToString
            '    SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Item").ToString
            '    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtItem.Rows(i).Item("Name_PurchaseReceiveDetail").ToString
            '    SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Qty_PurchaseReceiveDetail").ToString
            '    SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("Description_PurchaseReceiveDetail").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "PurchaseReceiveDetail_Insert @FkPurchaseReceive, @FkPurchaseRequest, @FkItem, @Name, @Qty, @Description"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    Public Function EditPurchaseReceiveLabel(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@ReceivedLabel", SqlDbType.Bit).Value = _ReceivedLabel
            SqlCmd.Parameters.Add("@LabelDate", SqlDbType.DateTime).Value = _LabelDate
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReceive_EditLabel @Pk, @ReceivedLabel, @LabelDate, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'SqlCmd = New SqlCommand
            'SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "PurchaseReceiveDetail_Delete @FkPurchaseReceive"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtItem.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _Pk
            '    SqlCmd.Parameters.Add("@FkPurchaseRequest", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_PurchaseRequest").ToString
            '    SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Item").ToString
            '    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtItem.Rows(i).Item("Name_PurchaseReceiveDetail").ToString
            '    SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Qty_PurchaseReceiveDetail").ToString
            '    SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("Description_PurchaseReceiveDetail").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "PurchaseReceiveDetail_Insert @FkPurchaseReceive, @FkPurchaseRequest, @FkItem, @Name, @Qty, @Description"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next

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
    Public Function RemovePurchaseReceive(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseReceive_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
            'SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = ""

            SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "PurchaseRecieve_GetLasRunningNumber @Branch"
            SqlCmd.CommandText = "PurchaseRecieve_GetLasRunningNumber "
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
End Class
