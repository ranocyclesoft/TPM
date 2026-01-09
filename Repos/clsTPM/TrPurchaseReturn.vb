Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrPurchaseReturn
#Region "Variable"
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _FkPurchaseReceive As Int64
    Dim _UserRequest As String
    Dim _ItemName As String
    Dim _StatusPurchaseReturn As String
    'Dim _Permit As String
    'Dim _SubmittedBy As String
    'Dim _ReceivedBy As String
    'Dim _isAllReceived As Boolean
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
    Dim _DateReceive As DateTime
    Dim _CodeReceive As String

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

    Public Property TDate() As DateTime
        Get
            TDate = _TDate
        End Get
        Set(ByVal value As DateTime)
            _TDate = value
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

    Public Property UserRequest() As String
        Get
            UserRequest = _UserRequest
        End Get
        Set(ByVal Value As String)
            _UserRequest = Value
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

    Public Property StatusPurchaseReturn() As string
        Get
            StatusPurchaseReturn = _StatusPurchaseReturn
        End Get
        Set(ByVal value As String)
            _StatusPurchaseReturn = value
        End Set
    End Property

    'Public Property Permit() As String
    '    Get
    '        Permit = _Permit
    '    End Get
    '    Set(ByVal value As String)
    '        _Permit = value
    '    End Set
    'End Property

    'Public Property SubmittedBy() As String
    '    Get
    '        SubmittedBy = _SubmittedBy
    '    End Get
    '    Set(ByVal value As String)
    '        _SubmittedBy = value
    '    End Set
    'End Property

    'Public Property ReceivedBy() As String
    '    Get
    '        ReceivedBy = _ReceivedBy
    '    End Get
    '    Set(ByVal value As String)
    '        _ReceivedBy = value
    '    End Set
    'End Property

    'Public Property isAllReceived() As Boolean
    '    Get
    '        isAllReceived = _isAllReceived
    '    End Get
    '    Set(ByVal value As Boolean)
    '        _isAllReceived = value
    '    End Set
    'End Property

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

    Public Property CodeReceive() As String
        Get
            CodeReceive = _CodeReceive
        End Get
        Set(ByVal value As String)
            _CodeReceive = value
        End Set
    End Property

    Public Property DateReceive() As DateTime
        Get
            DateReceive = _DateReceive
        End Get
        Set(ByVal value As DateTime)
            _DateReceive = value
        End Set
    End Property
#End Region

#Region "Retreive"
    Public Function CheckPurchaseReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDR As SqlDataReader
        Try
            SqlConn.Open()
            With SqlCmd
                .Parameters.Add("@Code", SqlDbType.VarChar, 500).Value = _Code
                .CommandType = CommandType.Text
                .CommandText = "PurchaseReturn_Check @Code"
                .Connection = SqlConn
                SqlDR = .ExecuteReader
            End With
            While SqlDR.Read
                If Not IsDBNull(SqlDR("Result")) Then
                    _Result = SqlDR("Result")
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

    Public Function RetreivePurchaseReturn(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            With SqlCmd
                .Parameters.Add("SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
                .Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
                .Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
                .CommandType = CommandType.Text
                .CommandText = "PurchaseReturn_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
                .Connection = SqlConn
            End With
            Dim SqlDA As New SqlDataAdapter(SqlCmd)
            SqlDA.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False

        Finally
            SqlConn.Close()

        End Try
    End Function

    Public Function RetreivePurchaseReturnSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            With SqlCmd
                .Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
                .Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _dtSearch1
                .Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
                .Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
                .Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
                .CommandType = CommandType.Text
                .CommandText = "PurchaseReturn_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
                .Connection = SqlConn
            End With
            Dim SqlDA As New SqlDataAdapter(SqlCmd)
            SqlDA.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try

    End Function

    Public Function RetreivePurchaseReturnDetail(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDR As SqlDataReader
        Try
            SqlConn.Open()
            With SqlCmd
                .Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
                .CommandType = CommandType.Text
                .CommandText = "PurchaseReturn_RetrieveByPk @Pk"
                .Connection = SqlConn
                SqlDR = .ExecuteReader
                While SqlDR.Read
                    If Not IsDBNull(SqlDR("Code_PurchaseReturn")) Then _Code = SqlDR("Code_PurchaseReturn")
                    If Not IsDBNull(SqlDR("Date_PurchaseReturn")) Then _TDate = SqlDR("Date_PurchaseReturn")
                    If Not IsDBNull(SqlDR("Code_PurchaseReceive")) Then _CodeReceive = SqlDR("Code_PurchaseReceive")
                    If Not IsDBNull(SqlDR("Date_PurchaseReceive")) Then _DateReceive = SqlDR("Date_PurchaseReceive")
                    If Not IsDBNull(SqlDR("Description_PurchaseReturn")) Then _Description = SqlDR("Description_PurchaseReturn")
                    If Not IsDBNull(SqlDR("Status_PurchaseReturn")) Then _StatusPurchaseReturn = SqlDR("Status_PurchaseReturn")
                End While
            End With

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try

    End Function

    Public Function RetreivePurchaseReturnDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            With SqlCmd
                .Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
                .CommandType = CommandType.Text
                .CommandText = "PurchaseReturnDetail_Retreive @Pk"
                .Connection = SqlConn
            End With
            Dim SqlDA As New SqlDataAdapter(SqlCmd)
            SqlDA.Fill(dsData)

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
    Public Function CreatePurchaseReturn(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDR As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.Date, 10).Value = _TDate
            SqlCmd.Parameters.Add("@FkPurchaseReceive", SqlDbType.BigInt).Value = _FkPurchaseReceive
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _StatusPurchaseReturn
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReturn_Insert @Code,@Date,@FkPurchaseReceive,@Status,@Description,@PIC,@PICBranch,@PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDR = SqlCmd.ExecuteReader

            While SqlDR.Read
                If Not IsDBNull(SqlDR("Result")) Then _Pk = SqlDR("Result")
            End While
            SqlDR.Close()

            For i As Integer = 0 To _dtItem.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkPurchaseReturn", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtItem.Rows(i).Item("Fk_Item").ToString
                SqlCmd.Parameters.Add("@QtyPurchaseReturn", SqlDbType.Int).Value = _dtItem.Rows(i).Item("Qty_PurchaseReturnDetail").ToString
                SqlCmd.Parameters.Add("@DescriptionPurcahseReturnDetail", SqlDbType.VarChar, -1).Value = _dtItem.Rows(i).Item("Description_PurchaseReturnDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "PurchaseReturnDetail_Insert @FkPurchaseReturn,@FkItem,@QtyPurchaseReturn,@DescriptionPurcahseReturnDetail"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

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
    Public Function DeletePurchaseReturn(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "PurchaseReturn_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "GetLastRunningNumber"
    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseReturn_GetLastRunningNumber"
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

End Class
