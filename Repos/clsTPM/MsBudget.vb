Imports System.Configuration
Imports System.Data.SqlClient
Imports System.IO
Imports NPOI.HSSF.UserModel
Imports OfficeOpenXml

Public Class MsBudget
    Implements IDisposable
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _Year As Integer
    Dim _Description As String
    Dim _dtDetail As DataTable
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
    Dim _Result As Integer
    Dim _FkBranch As Integer
    'Dim _TotalValue As Integer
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

    Public Property Year() As Int64
        Get
            Year = _Year
        End Get
        Set(ByVal value As Int64)
            _Year = value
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

    Public Property dtDetail() As DataTable
        Get
            dtDetail = _dtDetail
        End Get
        Set(ByVal value As DataTable)
            _dtDetail = value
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

    Public ReadOnly Property Result() As Integer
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

    Public Property FkBranch() As Integer
        Get
            FkBranch = _FkBranch
        End Get
        Set(ByVal value As Integer)
            _FkBranch = value
        End Set
    End Property
    'Public Property TotalValue() As Integer
    '    Get
    '        TotalValue = _TotalValue
    '    End Get
    '    Set(ByVal value As Integer)
    '        _TotalValue = value
    '    End Set
    'End Property
#End Region

#Region "Check Existing Budget"
    Public Function CheckBudgetExisting(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            For i = 0 To _dtDetail.Rows.Count - 1
                SqlConn.Open()
                SqlCmd.Parameters.Add("@YearBudget", SqlDbType.VarChar, 5).Value = _Year
                SqlCmd.Parameters.Add("@BranchBudget", SqlDbType.BigInt).Value = _FkBranch
                SqlCmd.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("Code Group").ToString
                'SqlCmd.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("Code_ItemGroup").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Budget_CheckExist @YearBudget, @BranchBudget, @ItemGroup"
                SqlCmd.Connection = SqlConn
                SqlDr = SqlCmd.ExecuteReader

                While SqlDr.Read
                    If Not IsDBNull(SqlDr("Result")) Then _Result = SqlDr("Result")
                End While

                SqlDr.Close()

                Return True
            Next
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


    'Cek Manual

    Public Function CheckBudgetExisting_Manual(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            For i = 0 To _dtDetail.Rows.Count - 1
                SqlConn.Open()
                SqlCmd.Parameters.Add("@YearBudget", SqlDbType.VarChar, 5).Value = _Year
                SqlCmd.Parameters.Add("@BranchBudget", SqlDbType.BigInt).Value = _FkBranch
                'SqlCmd.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("Code Group").ToString
                SqlCmd.Parameters.Add("@ItemGroup", SqlDbType.VarChar, 25).Value = _dtDetail.Rows(i).Item("Code_ItemGroup").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "Budget_CheckExist @YearBudget, @BranchBudget, @ItemGroup"
                SqlCmd.Connection = SqlConn
                SqlDr = SqlCmd.ExecuteReader

                While SqlDr.Read
                    If Not IsDBNull(SqlDr("Result")) Then _Result = SqlDr("Result")
                End While

                SqlDr.Close()

                Return True
            Next
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


#End Region

#Region "Retrieve"
    Public Function CheckBudget(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_Check @Code"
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
    Public Function RetrieveBudget(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    ''Tambahan haykal

    Public Function RetrieveBudgetDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetDetail_Retrieve @Pk"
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


    Public Function RetrieveBudget(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Budget")) Then _Code = SqlDr("Code_Budget")
                If Not IsDBNull(SqlDr("Date_Budget")) Then _TDate = SqlDr("Date_Budget")
                If Not IsDBNull(SqlDr("Year_BudgetHeader")) Then _Year = SqlDr("Year_BudgetHeader")
                If Not IsDBNull(SqlDr("Description_Budget")) Then _Description = SqlDr("Description_Budget")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBudgetSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 500).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 500).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetreiveNewBudgetItem(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemGroup_Retreive"
            SqlCmd.Connection = SqlConn
            Dim sqlDa As New SqlDataAdapter(SqlCmd)
            sqlDa.Fill(dsData)
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function ValidateBudgetHeader(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Year", SqlDbType.Int).Value = _Year
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_Validate @Year, @FkBranch"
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
    Public Function CreateBudget(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@Year", SqlDbType.Int).Value = _Year
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_Insert @Code, @Date, @Year, @Description, @PIC, @PICBranch, @PICPosition, @FkBranch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkBudget", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@CodeGroup", SqlDbType.VarChar, 50).Value = _dtDetail.Rows(i).Item("Code Group").ToString
                SqlCmd.Parameters.Add("@TypeBudget", SqlDbType.VarChar, 50).Value = "Purchase" '_dtDetail.Rows(i).Item("FkItem").ToString
                SqlCmd.Parameters.Add("@ValueBudget", SqlDbType.Decimal, 18, 2).Value = _dtDetail.Rows(i).Item("Price").ToString
                SqlCmd.Parameters.Add("@TotalValueBudget", SqlDbType.Decimal, 18, 2).Value = _dtDetail.Rows(i).Item("Total Price").ToString
                SqlCmd.Parameters.Add("@QtyBudget", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Qty").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BudgetDetail_Insert @CodeGroup, @FkBudget, @TypeBudget, @ValueBudget, @TotalValueBudget, @QtyBudget"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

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



    'Insert Manual

    Public Function CreateBudget_Manual(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        'Dim value As Integer = Integer.Parse(Text)

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TDate
            SqlCmd.Parameters.Add("@Year", SqlDbType.Int).Value = _Year
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_Insert @Code, @Date, @Year, @Description, @PIC, @PICBranch, @PICPosition, @FkBranch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            If _Pk = 0 Then
                Throw New Exception("Approval Schema Not Exist. Please Create Approval Schema First.")
            End If

            For i As Integer = 0 To _dtDetail.Rows.Count - 1

                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkBudget", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@CodeGroup", SqlDbType.VarChar, 50).Value = _dtDetail.Rows(i).Item("Code_ItemGroup").ToString
                Dim ab As String = _dtDetail.Rows(i).Item("Code_ItemGroup").ToString
                SqlCmd.Parameters.Add("@TypeBudget", SqlDbType.VarChar, 50).Value = "Purchase" '_dtDetail.Rows(i).Item("FkItem").ToString
                'SqlCmd.Parameters.Add("@ValueBudget", SqlDbType.Decimal, 18, 2).Value = "12" 'Convert.IsDBNull(_dtDetail.Rows(i).Item("Price").ToString)

                'If Integer.TryParse(_dtDetail.Rows(i).Item("TotalPriceItem").ToString, value) Then
                '    SqlCmd.Parameters.Add("@TotalValueBudget", SqlDbType.Decimal, 18, 2).Value = value
                'Else
                '    SqlCmd.Parameters.Add("@TotalValueBudget", SqlDbType.Decimal, 18, 2).Value = 0
                'End If
                Dim a As String = _dtDetail.Rows(i).Item("TotalPriceItem").ToString
                Dim c As String = _dtDetail.Rows(i).Item("QtyBudgetItem").ToString

                SqlCmd.Parameters.Add("@TotalValueBudget", SqlDbType.VarChar, 50).Value = a
                SqlCmd.Parameters.Add("@QtyBudget", SqlDbType.VarChar, 50).Value = c
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BudgetDetail_InsertManual @CodeGroup, @FkBudget, @TypeBudget, @TotalValueBudget, @QtyBudget"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()

            Next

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

#Region "Edit"
    Public Function EditBudget(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@Year", SqlDbType.Int).Value = _Year
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetHeader_Edit @Pk, @Code, @Date, @Year, @Description, @PIC, @PICBranch, @PICPosition"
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
            SqlCmd.Parameters.Add("@FkBudget", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetDetail_Delete @FkBudget"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkBudget", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("FkBranch").ToString
                SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("FkItem").ToString
                SqlCmd.Parameters.Add("@FkServiceCategory", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("FkServiceCategory").ToString
                SqlCmd.Parameters.Add("@Type", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Type").ToString
                SqlCmd.Parameters.Add("@Value", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Value").ToString
                SqlCmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Qty").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "BudgetDetail_Insert @FkBudget, @FkBranch, @FkItem, @FkServiceCategory, @Type, @Value, @Qty"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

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

#Region "Delete"
    Public Function RemoveBudget(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetHeader_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "OA"
    Public Function IsBudgetYearExist(ByVal budgetYear As String) As Boolean
        Using ent As New QNBKEntities
            Dim oBudget As Ms_BudgetHeader = (From bh In ent.Ms_BudgetHeaders Where bh.Year_BudgetHeader = budgetYear Select bh).FirstOrDefault()
            If oBudget IsNot Nothing Then
                Return True
            End If
        End Using
        Return False
    End Function

#End Region

    Public Sub Dispose() Implements IDisposable.Dispose
    End Sub

    Public Function GetRunningNo(ByRef strErrorMessage As String) As String
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            'SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 4).Value = ""

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.Parameters.Add("@Branch", SqlDbType.BigInt).Value = _FkBranch
            'SqlCmd.CommandText = "PurchaseRecieve_GetLasRunningNumber @Branch"
            SqlCmd.CommandText = "Budget_GetLasRunningNumber @Branch"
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
    'Public Function GetRunningNo(ByRef strErrorMessage As String) As String
    '    Dim strRunningNo = "0001"
    '    Dim sql As String
    '    sql = "SELECT ISNULL(MAX(RIGHT(mbh.Code_BudgetHeader, 4)), 0) + 1 " & vbCrLf _
    '        & "FROM   Ms_BudgetHeader mbh"
    '    Dim dsData As DataSet = Commonly.ExecuteDataSet(sql)
    '    If dsData.Tables(0).Rows.Count > 0 Then
    '        strRunningNo = dsData.Tables(0).Rows(0)(0).ToString().PadLeft(4, "0")
    '    End If
    '    Return strRunningNo
    'End Function

    Public Function GetBudgetHeader(ByVal budgetYear As String) As List(Of Ms_BudgetHeader)
        Dim oList As New List(Of Ms_BudgetHeader)

        Using ent As New QNBKEntities
            If budgetYear = "" Then
                'all data
                oList = ent.Ms_BudgetHeaders.ToList()
            Else
                'filtered data
                oList = (From mbh In ent.Ms_BudgetHeaders Where mbh.Year_BudgetHeader = CInt(budgetYear) Select mbh).ToList()
            End If
        End Using

        Return oList
    End Function

    Public Function GetBudgetHeader(ByVal pkid As Integer) As Ms_BudgetHeader
        Dim oBudget As New Ms_BudgetHeader

        Using ent As New QNBKEntities
            'filtered data
            oBudget = (From mbh In ent.Ms_BudgetHeaders Where mbh.Pk_BudgetHeader = pkid Select mbh).FirstOrDefault()
        End Using

        Return oBudget
    End Function

    Public Function GetBudgetDetails(ByVal pkHeaderid As Integer) As List(Of Ms_BudgetDetail)
        Using ent As New QNBKEntities
            Return (From mbd In ent.Ms_BudgetDetails Where mbd.Fk_BudgetHeader = pkHeaderid Select mbd).ToList()
        End Using
    End Function

    Public Function GetBudgetHeaderByPkId(ByVal pkId As String) As Ms_BudgetHeader
        Using ent As New QNBKEntities
            Return (From bh In ent.Ms_BudgetHeaders Where bh.Pk_BudgetHeader = pkId Select bh).FirstOrDefault()
        End Using
    End Function

    Public Function ExtractExcel2003(ByVal xlsPath As String) As List(Of BudgetHelperClass)
        Dim oList As New List(Of BudgetHelperClass)

        Dim fStream As New FileStream(xlsPath, FileMode.Open)
        Dim oWorkbook As New HSSFWorkbook(fStream)
        Dim oSheet As HSSFSheet = oWorkbook.GetSheet("Sheet1")

        Dim rowCount As Integer = oSheet.LastRowNum
        For i As Integer = 3 To rowCount
            Dim oRow As HSSFRow = oSheet.GetRow(i)
            Dim bhc As New BudgetHelperClass
            If oRow.Cells(1) IsNot Nothing Then
                If oRow.Cells(1).ToString() <> "" Then
                    With bhc
                        .Fk_MsBranch_Id = New MsBranch().GetBranchPkByBranchCode(oRow.Cells(0).ToString())
                        .BranchCodeName = oRow.Cells(1).ToString()
                        .BudgetType = oRow.Cells(2).ToString()
                        .ItemCodeName = oRow.Cells(3).ToString().Substring(oRow.Cells(3).ToString().IndexOf("-") + 1.ToString()).Trim()
                        .Fk_MsItem_Id = New MsItem().GetItemPkByItemCode(oRow.Cells(3).ToString().Substring(0, oRow.Cells(3).ToString().IndexOf("-")).Trim())
                        .BudgetQuantity = oRow.Cells(4).ToString()
                        .ServiceCodeName = oRow.Cells(5).ToString().Substring(oRow.Cells(5).ToString().IndexOf("-") + 1).Trim()
                        .Fk_MsKategoriServices_Id = New MsServiceCategory().GetServiceCategoryPKByCode(oRow.Cells(5).ToString().Substring(0, oRow.Cells(5).ToString().IndexOf("-")).Trim())
                    End With

                    oList.Add(bhc)
                End If
            End If
        Next

        Return oList
    End Function

    Public Function ExtractExcel2007(ByVal xlsxPath As String) As List(Of BudgetHelperClass)
        Dim oList As New List(Of BudgetHelperClass)

        Dim fi As New FileInfo(xlsxPath)
        Using xp As New ExcelPackage(fi)
            Dim oWorkbook As ExcelWorkbook = xp.Workbook
            Dim oWorksheet As ExcelWorksheet = oWorkbook.Worksheets.First()
            Dim rowCount As Integer = oWorksheet.Dimension.End.Row
            For i As Integer = 4 To rowCount
                Dim bhc As New BudgetHelperClass
                With bhc
                    .Fk_MsBranch_Id = New MsBranch().GetBranchPkByBranchCode(oWorksheet.Cells(i, 1).Value)
                    .BranchCodeName = oWorksheet.Cells(i, 2).Value
                    .BudgetType = oWorksheet.Cells(i, 3).Value
                    .ItemCodeName = oWorksheet.Cells(i, 4).Value.ToString().Substring(oWorksheet.Cells(i, 4).Value.IndexOf("-") + 1.ToString()).Trim()
                    .Fk_MsItem_Id = New MsItem().GetItemPkByItemCode(oWorksheet.Cells(i, 4).Value.Substring(0, oWorksheet.Cells(i, 4).Value.IndexOf("-")).Trim())
                    .BudgetQuantity = oWorksheet.Cells(i, 5).Value
                    .ServiceCodeName = oWorksheet.Cells(i, 6).Value.Substring(oWorksheet.Cells(i, 6).Value.IndexOf("-") + 1.ToString()).Trim()
                    .Fk_MsKategoriServices_Id = New MsServiceCategory().GetServiceCategoryPKByCode(oWorksheet.Cells(i, 6).Value.ToString().Substring(0, oWorksheet.Cells(i, 6).Value.ToString().IndexOf("-")))
                End With

                oList.Add(bhc)
            Next
        End Using
        Return oList
    End Function

    Public Function GetApprovalField(ByVal enumAppSchemaRetVal As EnumApprovalSchema, ByVal whereClause As String)
        Dim strFieldReturn As String = ""

        Dim sql As String
        sql = "SELECT Code_ApprovalSchemaHeader, " & vbCrLf _
            & "       Name_ApprovalSchemaHeader, " & vbCrLf _
            & "       Fk_ItemCategory, " & vbCrLf _
            & "       Fk_Branch, " & vbCrLf _
            & "       Fk_ApprovalType, " & vbCrLf _
            & "       Description_ApprovalSchemaHeader, " & vbCrLf _
            & "       Fk_ApprovalSchemaHeader, " & vbCrLf _
            & "       Level_ApprovalSchemaDetail, " & vbCrLf _
            & "       ApproverBranch_ApprovalSchemaDetail, " & vbCrLf _
            & "       ApproverPosition_ApprovalSchemaDetail, " & vbCrLf _
            & "       AlternateBranch_ApprovalSchemaDetail, " & vbCrLf _
            & "       AlternatePosition_ApprovalSchemaDetail, " & vbCrLf _
            & "       MaxPlafond_ApprovalSchemaDetail " & vbCrLf _
            & "FROM   Ms_ApprovalSchemaHeader  " & vbCrLf _
            & "       INNER JOIN Ms_ApprovalSchemaDetail  " & vbCrLf _
            & "            ON  Fk_ApprovalSchemaHeader = Pk_ApprovalSchemaHeader"
        If whereClause.Trim() <> String.Empty Then
            sql = sql & " WHERE " & whereClause
        End If

        Dim dsData As DataSet = Commonly.ExecuteDataSet(sql)
        If dsData.Tables(0).Rows.Count > 0 Then
            Select Case enumAppSchemaRetVal
                Case EnumApprovalSchema.Code_ApprovalSchemaHeader
                    strFieldReturn = dsData.Tables(0).Rows(0)("Code_ApprovalSchemaHeader")
                Case EnumApprovalSchema.Name_ApprovalSchemaHeader
                    strFieldReturn = dsData.Tables(0).Rows(0)("Name_ApprovalSchemaHeader")
                Case EnumApprovalSchema.Fk_ItemCategory
                    strFieldReturn = dsData.Tables(0).Rows(0)("Fk_ItemCategory")
                Case EnumApprovalSchema.Fk_Branch
                    strFieldReturn = dsData.Tables(0).Rows(0)("Fk_Branch")
                Case EnumApprovalSchema.Fk_ApprovalType
                    strFieldReturn = dsData.Tables(0).Rows(0)("Fk_ApprovalType")
                Case EnumApprovalSchema.Description_ApprovalSchemaHeader
                    strFieldReturn = dsData.Tables(0).Rows(0)("Description_ApprovalSchemaHeader")
                Case EnumApprovalSchema.Fk_ApprovalSchemaHeader
                    strFieldReturn = dsData.Tables(0).Rows(0)("Fk_ApprovalSchemaHeader")
                Case EnumApprovalSchema.Level_ApprovalSchemaDetail
                    strFieldReturn = dsData.Tables(0).Rows(0)("Level_ApprovalSchemaDetail")
                Case EnumApprovalSchema.ApproverBranch_ApprovalSchemaDetail
                    strFieldReturn = dsData.Tables(0).Rows(0)("ApproverBranch_ApprovalSchemaDetail")
                Case EnumApprovalSchema.ApproverPosition_ApprovalSchemaDetail
                    strFieldReturn = dsData.Tables(0).Rows(0)("ApproverPosition_ApprovalSchemaDetail")
                Case EnumApprovalSchema.AlternateBranch_ApprovalSchemaDetail
                    strFieldReturn = dsData.Tables(0).Rows(0)("AlternateBranch_ApprovalSchemaDetail")
                Case EnumApprovalSchema.AlternatePosition_ApprovalSchemaDetail
                    strFieldReturn = dsData.Tables(0).Rows(0)("AlternatePosition_ApprovalSchemaDetail")
                Case EnumApprovalSchema.MaxPlafond_ApprovalSchemaDetail
                    strFieldReturn = dsData.Tables(0).Rows(0)("MaxPlafond_ApprovalSchemaDetail")
            End Select
        End If
        Return strFieldReturn
    End Function
End Class

Public Enum EnumApprovalSchema
    Code_ApprovalSchemaHeader
    Name_ApprovalSchemaHeader
    Fk_ItemCategory
    Fk_Branch
    Fk_ApprovalType
    Description_ApprovalSchemaHeader
    Fk_ApprovalSchemaHeader
    Level_ApprovalSchemaDetail
    ApproverBranch_ApprovalSchemaDetail
    ApproverPosition_ApprovalSchemaDetail
    AlternateBranch_ApprovalSchemaDetail
    AlternatePosition_ApprovalSchemaDetail
    MaxPlafond_ApprovalSchemaDetail
End Enum

Public Class BudgetHelperClass
    Private _Fk_MsBranch_Id As Integer
    Property Fk_MsBranch_Id() As Integer
        Get
            Return _Fk_MsBranch_Id
        End Get
        Set(ByVal value As Integer)
            _Fk_MsBranch_Id = value
        End Set
    End Property

    Private _BranchCodeName As String
    Property BranchCodeName() As String
        Get
            Return _BranchCodeName
        End Get
        Set(ByVal value As String)
            _BranchCodeName = value
        End Set
    End Property

    Private _BudgetType As String
    Property BudgetType() As String
        Get
            Return _BudgetType
        End Get
        Set(ByVal value As String)
            _BudgetType = value
        End Set
    End Property

    Private _BudgetQuantity As Integer
    Property BudgetQuantity() As Integer
        Get
            Return _BudgetQuantity
        End Get
        Set(ByVal value As Integer)
            _BudgetQuantity = value
        End Set
    End Property

    Private _Fk_MsItem_Id As Integer
    Property Fk_MsItem_Id() As Integer
        Get
            Return _Fk_MsItem_Id
        End Get
        Set(ByVal value As Integer)
            _Fk_MsItem_Id = value
        End Set
    End Property

    Private _ItemCodeName As String
    Property ItemCodeName() As String
        Get
            Return _ItemCodeName
        End Get
        Set(ByVal value As String)
            _ItemCodeName = value
        End Set
    End Property

    Private _Fk_MsKategoriServices_Id As Integer
    Property Fk_MsKategoriServices_Id() As Integer
        Get
            Return _Fk_MsKategoriServices_Id
        End Get
        Set(ByVal value As Integer)
            _Fk_MsKategoriServices_Id = value
        End Set
    End Property

    Private _ServiceCodeName As String
    Property ServiceCodeName() As String
        Get
            Return _ServiceCodeName
        End Get
        Set(ByVal value As String)
            _ServiceCodeName = value
        End Set
    End Property

    Private _ValueBudgetDetail As Integer
    Property ValueBudgetDetail() As Integer
        Get
            Return _ValueBudgetDetail
        End Get
        Set(ByVal value As Integer)
            _ValueBudgetDetail = value
        End Set
    End Property

    Private _TotalValue As Integer
    Property TotalValue() As Integer
        Get
            Return _TotalValue
        End Get
        Set(ByVal value As Integer)
            _TotalValue = value
        End Set
    End Property
End Class