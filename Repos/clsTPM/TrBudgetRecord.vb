Imports System.Data.SqlClient
Public Class TrBudgetRecord
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TransDate As DateTime
    Dim _ValFrom As DateTime
    Dim _ValTo As DateTime
    Dim _FkGL As Int64
    Dim _GLName As String
    Dim _FkBranch As Int64
    Dim _BranchName As String
    Dim _Category As String
    Dim _Project As String
    Dim _Qty As Integer
    Dim _EstimatedPrice As Decimal
    Dim _Total As Decimal
    Dim _Complete As Boolean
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
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _Result1 As String
    Dim _CreatorBranch As Int64
    Dim _GLNo As String
    Dim _BranchCode As String
    Dim _FkProject As Int64
    Dim _TotalBudgetRecord As Decimal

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
    Public Property FkProject() As Int64
        Get
            FkProject = _FkProject
        End Get
        Set(ByVal value As Int64)
            _FkProject = value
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
    Public Property TotalBudgetRecord() As Decimal
        Get
            TotalBudgetRecord = _TotalBudgetRecord
        End Get
        Set(ByVal value As Decimal)
            _TotalBudgetRecord = value
        End Set
    End Property

    Public Property TransDate() As DateTime
        Get
            TransDate = _TransDate
        End Get
        Set(ByVal value As DateTime)
            _TransDate = value
        End Set
    End Property
    Public Property ValidityFrom() As DateTime
        Get
            ValidityFrom = _ValFrom
        End Get
        Set(ByVal value As DateTime)
            _ValFrom = value
        End Set
    End Property
    Public Property ValidityTo() As DateTime
        Get
            ValidityTo = _ValTo
        End Get
        Set(ByVal value As DateTime)
            _ValTo = value
        End Set
    End Property
    Public Property FkGL() As Int64
        Get
            FkGL = _FkGL
        End Get
        Set(ByVal value As Int64)
            _FkGL = value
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
    Public Property CreatorBranch() As Int64
        Get
            CreatorBranch = _CreatorBranch
        End Get
        Set(ByVal value As Int64)
            _CreatorBranch = value
        End Set
    End Property
    Public Property GLName() As String
        Get
            GLName = _GLName
        End Get
        Set(ByVal value As String)
            _GLName = value
        End Set
    End Property
    Public Property BranchName() As String
        Get
            BranchName = _BranchName
        End Get
        Set(ByVal value As String)
            _BranchName = value
        End Set
    End Property
    Public Property ProjectName() As String
        Get
            ProjectName = _Project
        End Get
        Set(ByVal value As String)
            _Project = value
        End Set
    End Property
    Public Property CategoryBudget() As String
        Get
            CategoryBudget = _Category
        End Get
        Set(ByVal value As String)
            _Category = value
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
    Public Property EstimatedPrice() As Decimal
        Get
            EstimatedPrice = _EstimatedPrice
        End Get
        Set(ByVal value As Decimal)
            _EstimatedPrice = value
        End Set
    End Property
    Public Property Total() As Decimal
        Get
            Total = _Total
        End Get
        Set(ByVal value As Decimal)
            _Total = value
        End Set
    End Property
    Public Property Complete() As Boolean
        Get
            Complete = _Complete
        End Get
        Set(ByVal value As Boolean)
            _Complete = value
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
    Public ReadOnly Property Result1() As String
        Get
            Result1 = _Result1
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
    Public Property GLNo() As String
        Get
            GLNo = _GLNo
        End Get
        Set(ByVal value As String)
            _GLNo = value
        End Set
    End Property
    Public Property BranchCode() As String
        Get
            BranchCode = _BranchCode
        End Get
        Set(ByVal value As String)
            _BranchCode = value
        End Set
    End Property
#End Region

#Region "Retrieve"
    Public Function CheckBudgetRecord(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetRecord_Check @Code"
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

    Public Function RetrieveBudgetRecord(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetRecord_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveBudgetRecordPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetRecordPop_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveBudgetRecord(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetRecord_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_BudgetRecord")) Then _Code = SqlDr("Code_BudgetRecord")
                If Not IsDBNull(SqlDr("TransactionDate")) Then _TransDate = SqlDr("TransactionDate")
                If Not IsDBNull(SqlDr("ValidityDateFrom")) Then _ValFrom = SqlDr("ValidityDateFrom")
                If Not IsDBNull(SqlDr("ValidityDateTo")) Then _ValTo = SqlDr("ValidityDateTo")
                If Not IsDBNull(SqlDr("Fk_GL")) Then _FkGL = SqlDr("Fk_GL")
                If Not IsDBNull(SqlDr("Code_GeneralLedger")) Then _GLNo = SqlDr("Code_GeneralLedger")
                If Not IsDBNull(SqlDr("GL_Name")) Then _GLName = SqlDr("GL_Name")
                If Not IsDBNull(SqlDr("Category_Budget")) Then _Category = SqlDr("Category_Budget")
                If Not IsDBNull(SqlDr("ProjectName")) Then _Project = SqlDr("ProjectName")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _BranchCode = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Branch_Name")) Then _BranchName = SqlDr("Branch_Name")
                If Not IsDBNull(SqlDr("Qty")) Then _Qty = SqlDr("Qty")
                If Not IsDBNull(SqlDr("Estimated_Price")) Then _EstimatedPrice = SqlDr("Estimated_Price")
                If Not IsDBNull(SqlDr("Total_Budget")) Then _Total = SqlDr("Total_Budget")
                If Not IsDBNull(SqlDr("Complete")) Then _Complete = SqlDr("Complete")
                If Not IsDBNull(SqlDr("Description_BudgetRecord")) Then _Description = SqlDr("Description_BudgetRecord")
                If Not IsDBNull(SqlDr("Fk_Project")) Then _FkProject = SqlDr("Fk_Project")
                If Not IsDBNull(SqlDr("Total_BudgetRecord")) Then _TotalBudgetRecord = SqlDr("Total_BudgetRecord")


            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBudgetRecordSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 10).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetRecord_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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


    Public Function RetrieveBudgetRecordPopSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 10).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetRecordPop_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CreateBudgetRecord(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TransDate
            SqlCmd.Parameters.Add("@ValFrom", SqlDbType.DateTime).Value = _ValFrom
            SqlCmd.Parameters.Add("@ValTo", SqlDbType.DateTime).Value = _ValTo
            SqlCmd.Parameters.Add("@GLNo", SqlDbType.BigInt).Value = _FkGL
            SqlCmd.Parameters.Add("@GLName", SqlDbType.VarChar, 100).Value = _GLName
            SqlCmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = _Category

            SqlCmd.Parameters.Add("@FkProject", SqlDbType.BigInt, 100).Value = _FkProject

            SqlCmd.Parameters.Add("@Project", SqlDbType.VarChar, 100).Value = _Project
            SqlCmd.Parameters.Add("@BranchNo", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@BranchName", SqlDbType.VarChar, 100).Value = _BranchName
            SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _Qty
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _EstimatedPrice
            SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _Total
            SqlCmd.Parameters.Add("@Complete", SqlDbType.Bit).Value = _Complete
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetRecord_Insert @Code, @Date, @ValFrom,@ValTo,@GLNo, @GLName, @Category,@FkProject, @Project, @BranchNo, @BranchName, @Qty, @Price, @Total, @Complete, @Description, @PIC, @PICBranch, @PICPosition"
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

#Region "Edit"
    Public Function EditBudgetRecord(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TransDate
            SqlCmd.Parameters.Add("@ValFrom", SqlDbType.DateTime).Value = _ValFrom
            SqlCmd.Parameters.Add("@ValTo", SqlDbType.DateTime).Value = _ValTo
            SqlCmd.Parameters.Add("@GLNo", SqlDbType.BigInt).Value = _FkGL
            SqlCmd.Parameters.Add("@GLName", SqlDbType.VarChar, 100).Value = _GLName
            SqlCmd.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = _Category

            SqlCmd.Parameters.Add("@FkProject", SqlDbType.BigInt).Value = _FkProject

            SqlCmd.Parameters.Add("@Project", SqlDbType.VarChar, 100).Value = _Project
            SqlCmd.Parameters.Add("@BranchNo", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@BranchName", SqlDbType.VarChar, 100).Value = _BranchName
            SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = _Qty
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _EstimatedPrice
            SqlCmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = _Total
            SqlCmd.Parameters.Add("@Complete", SqlDbType.Bit).Value = _Complete
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetRecord_Edit @Pk, @Date, @ValFrom,@ValTo,@GLNo, @GLName, @Category,@FkProject, @Project, @BranchNo, @BranchName, @Qty, @Price, @Total, @Complete, @Description, @PIC, @PICBranch, @PICPosition"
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

#Region "Delete"
    Public Function RemoveBudgetRecord(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "BudgetRecord_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
            SqlCmd.Parameters.Add("@Branch", SqlDbType.VarChar, 5).Value = _CreatorBranch

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "BudgetRecord_GetLasRunningNumber @Branch"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result1")) Then _Result1 = SqlDr("Result1")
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
