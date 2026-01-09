Imports System.Data.SqlClient

Public Class TrDemolition

#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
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
    Dim _TDate As DateTime
    Dim _FkBranch As Int64
    Dim _Executor As String
    Dim _Status As String
    Dim _Description As String
    Dim _dtData As DataTable
    Dim _Year As String
    Dim _Month As String
    Dim _Branch As Int64
    Dim _Result As String
    Dim _CreatorBranch As Int64
    Dim _CreatorPosition As Int64
    Dim _CreatorBy As String
    Dim _CreatorDate As DateTime
    Dim _ApprovalRemarks As String
    Dim _ApprovalStatus As String
    Dim _ApprovalLevel As Integer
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
    Public Property FullName() As String
        Get
            FullName = _FullName
        End Get
        Set(ByVal value As String)
            _FullName = value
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

    Public Property FkBranch() As Int64
        Get
            FkBranch = _FkBranch
        End Get
        Set(ByVal value As Int64)
            _FkBranch = value
        End Set
    End Property

    Public Property Executor() As String
        Get
            Executor = _Executor
        End Get
        Set(ByVal value As String)
            _Executor = value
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

    Public Property dtData() As DataTable
        Get
            dtData = _dtData
        End Get
        Set(ByVal value As DataTable)
            _dtData = value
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

    Public Property Month() As String
        Get
            Month = _Month
        End Get
        Set(ByVal value As String)
            _Month = value
        End Set
    End Property

    Public Property Branch() As Int64
        Get
            Branch = _Branch
        End Get
        Set(ByVal value As Int64)
            _Branch = value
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

    Public Property CreatorBranch() As Int64
        Get
            CreatorBranch = _CreatorBranch
        End Get
        Set(ByVal value As Int64)
            _CreatorBranch = value
        End Set
    End Property

    Public Property CreatorPosition() As Int64
        Get
            CreatorPosition = _CreatorPosition
        End Get
        Set(ByVal value As Int64)
            _CreatorPosition = value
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

    Public Property CreatorDate() As DateTime
        Get
            CreatorDate = _CreatorDate
        End Get
        Set(ByVal value As DateTime)
            _CreatorDate = value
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

    Public Property ApprovalStatus() As String
        Get
            ApprovalStatus = _ApprovalStatus
        End Get
        Set(ByVal value As String)
            _ApprovalStatus = value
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
#End Region

#Region "Retrieve"
    Public Function RetrieveSuppliesDemolition(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Demolition_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveSuppliesDemolition(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Demolition_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Demolition")) Then _Code = SqlDr("Code_Demolition")
                If Not IsDBNull(SqlDr("Date_Demolition")) Then _TDate = SqlDr("Date_Demolition")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _Branch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Executor_Demolition")) Then _Executor = SqlDr("Executor_Demolition")
                If Not IsDBNull(SqlDr("Status_Demolition")) Then _Status = SqlDr("Status_Demolition")
                If Not IsDBNull(SqlDr("Description_Demolition")) Then _Description = SqlDr("Description_Demolition")
                If Not IsDBNull(SqlDr("CreatorBranch")) Then _CreatorBranch = SqlDr("CreatorBranch")
                If Not IsDBNull(SqlDr("CreatorPosition")) Then _CreatorPosition = SqlDr("CreatorPosition")
                If Not IsDBNull(SqlDr("CreatorBy")) Then _CreatorBy = SqlDr("CreatorBy")
                If Not IsDBNull(SqlDr("CreatorDate")) Then _CreatorDate = SqlDr("CreatorDate")
                If Not IsDBNull(SqlDr("ApprovalStatus_Demolition")) Then _ApprovalStatus = SqlDr("ApprovalStatus_Demolition")
                If Not IsDBNull(SqlDr("ApprovalRemarks_Demolition")) Then _ApprovalRemarks = SqlDr("ApprovalRemarks_Demolition")
                If Not IsDBNull(SqlDr("ApprovalLevel_Demolition")) Then _ApprovalLevel = SqlDr("ApprovalLevel_Demolition")
                If Not IsDBNull(SqlDr("LastEditorBy")) Then _PICBy = SqlDr("LastEditorBy")
                If Not IsDBNull(SqlDr("LastEditorBranch")) Then _PICBranch = SqlDr("LastEditorBranch")
                If Not IsDBNull(SqlDr("LastEditorDate")) Then _PICDate = SqlDr("LastEditorDate")
                If Not IsDBNull(SqlDr("LastEditorPosition")) Then _PICPosition = SqlDr("LastEditorPosition")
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

    Public Function RetrieveSuppliesDemolitionSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = " @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetreiveSuppliesDemolitionDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DemolitionDetail_RetrieveByPk @Fk"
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
    Public Function CreateDemolition(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@Executor", SqlDbType.VarChar, 50).Value = _Executor
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _Status
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Demolition_Insert @Code, @Date, @FkBranch, @Executor, @Status, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtData.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkDemolition", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkInventoryIn", SqlDbType.BigInt).Value = _dtData.Rows(i).Item("Pk_InventoryIn").ToString
                SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtData.Rows(i).Item("Qty_Item").ToString
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtData.Rows(i).Item("Description").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DemolitionDetail_Insert @FkDemolition, @FkInventoryIn, @Qty, @Description"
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

#Region "Edit"
    Public Function EditSuppliesDemolition(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TDate
            SqlCmd.Parameters.Add("@Executor", SqlDbType.VarChar, 50).Value = _Executor
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _Branch
            SqlCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = _Status
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Demolition_Edit @Pk, @Code, @Date, @FkBranch, @Executor, @Status, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkDemolition", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DemolitionDetail_Delete @FkDemolition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtData.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkDemolition", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkInventoryIn", SqlDbType.BigInt).Value = _dtData.Rows(i).Item("Fk_InventoryIn").ToString
                SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _dtData.Rows(i).Item("Qty_DemolitionDetail").ToString
                SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _dtData.Rows(i).Item("Description_DemolitionDetail").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "DemolitionDetail_Insert @FkDemolition, @FkInventoryIn, @Qty, @Description"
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

#Region "GetLastRunningNumber"
    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Year", SqlDbType.VarChar, 4).Value = _Year
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = _Branch
            SqlCmd.Parameters.Add("@Month", SqlDbType.VarChar, 2).Value = _Month

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Demolition_GetLastRunningNumber @Year, @Month, @Branch"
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

#Region "Approval"
    Public Function ApproveSuppliesDemolition(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Demolition_Approve @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function PendingSuppliesDemolition(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Demolition_Pending @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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

    Public Function RejectSuppliesDemolition(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Demolition_Reject @Pk, @PIC, @PICBranch, @PICPosition, @ApprovalRemarks"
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
End Class
