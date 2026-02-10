Imports System.Configuration
Imports System.Data.SqlClient
Imports NPOI.SS.UserModel

Public Class MsBranch
    Implements IDisposable

#Region "Variable"

    Dim _Pk As Int64
    Dim _Code As String
    Dim _FkMainBranch As Int64
    Dim _FkMainBranchShowDetail As String
    Dim _Name As String
    Dim _AreaRegion As String
    Dim _Address As String
    Dim _Village As String
    Dim _SubDistrict As String
    Dim _District As String
    Dim _City As String
    Dim _ZipCode As String
    Dim _Description As String
    Dim _isHeadOffice As Boolean
    Dim _CashCOA As String
    Dim _AccountCOA As String
    Dim _PPNCOA As String
    Dim _NonCapitalizedCOA As String
    Dim _RevalueDeviationCOA As String
    Dim _CapitalizedCOA As String
    Dim _ProfitPNOCOA As String
    Dim _LossPNOCOA As String
    Dim _OtherPNOCOA As String
    Dim _GeneralABCOA As String
    Dim _RevalueTaxCOA As String
    Dim _PrepaidCOA As String
    Dim _dtBank As DataTable
    Dim _dtContact As DataTable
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
    Dim _SundryCOA As String
    Dim _CostBNOCOA As String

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

    Public Property Name() As String
        Get
            Name = _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property AreaRegion() As String
        Get
            AreaRegion = _AreaRegion
        End Get
        Set(ByVal value As String)
            _AreaRegion = value
        End Set
    End Property

    Public Property FkMainBranch() As Int64
        Get
            FkMainBranch = _FkMainBranch
        End Get
        Set(ByVal value As Int64)
            _FkMainBranch = value
        End Set
    End Property
    Public Property FkMainBranchShowDetail() As String
        Get
            FkMainBranchShowDetail = _FkMainBranchShowDetail
        End Get
        Set(ByVal value As String)
            _FkMainBranchShowDetail = value
        End Set
    End Property

    Public Property Address() As String
        Get
            Address = _Address
        End Get
        Set(ByVal value As String)
            _Address = value
        End Set
    End Property

    Public Property Village() As String
        Get
            Village = _Village
        End Get
        Set(ByVal value As String)
            _Village = value
        End Set
    End Property

    Public Property SubDistrict() As String
        Get
            SubDistrict = _SubDistrict
        End Get
        Set(ByVal value As String)
            _SubDistrict = value
        End Set
    End Property
    Public Property District() As String
        Get
            District = _District
        End Get
        Set(ByVal value As String)
            _District = value
        End Set
    End Property

    Public Property City() As String
        Get
            City = _City
        End Get
        Set(ByVal value As String)
            _City = value
        End Set
    End Property

    Public Property ZipCode() As String
        Get
            ZipCode = _ZipCode
        End Get
        Set(ByVal value As String)
            _ZipCode = value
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

    Public Property isHeadOffice() As Boolean
        Get
            isHeadOffice = _isHeadOffice
        End Get
        Set(ByVal value As Boolean)
            _isHeadOffice = value
        End Set
    End Property

    Public Property CashCOA() As String
        Get
            CashCOA = _CashCOA
        End Get
        Set(ByVal value As String)
            _CashCOA = value
        End Set
    End Property

    Public Property AccountCOA() As String
        Get
            AccountCOA = _AccountCOA
        End Get
        Set(ByVal value As String)
            _AccountCOA = value
        End Set
    End Property

    Public Property PPNCOA() As String
        Get
            PPNCOA = _PPNCOA
        End Get
        Set(ByVal value As String)
            _PPNCOA = value
        End Set
    End Property

    Public Property NonCapitalizedCOA() As String
        Get
            NonCapitalizedCOA = _NonCapitalizedCOA
        End Get
        Set(ByVal value As String)
            _NonCapitalizedCOA = value
        End Set
    End Property

    Public Property RevalueDeviationCOA() As String
        Get
            RevalueDeviationCOA = _RevalueDeviationCOA
        End Get
        Set(ByVal value As String)
            _RevalueDeviationCOA = value
        End Set
    End Property

    Public Property CapitalizedCOA() As String
        Get
            CapitalizedCOA = _CapitalizedCOA
        End Get
        Set(ByVal value As String)
            _CapitalizedCOA = value
        End Set
    End Property

    Public Property ProfitPNOCOA() As String
        Get
            ProfitPNOCOA = _ProfitPNOCOA
        End Get
        Set(ByVal value As String)
            _ProfitPNOCOA = value
        End Set
    End Property

    Public Property LossPNOCOA() As String
        Get
            LossPNOCOA = _LossPNOCOA
        End Get
        Set(ByVal value As String)
            _LossPNOCOA = value
        End Set
    End Property

    Public Property OtherPNOCOA() As String
        Get
            OtherPNOCOA = _OtherPNOCOA
        End Get
        Set(ByVal value As String)
            _OtherPNOCOA = value
        End Set
    End Property

    Public Property GeneralABCOA() As String
        Get
            GeneralABCOA = _GeneralABCOA
        End Get
        Set(ByVal value As String)
            _GeneralABCOA = value
        End Set
    End Property

    Public Property RevalueTaxCOA() As String
        Get
            RevalueTaxCOA = _RevalueTaxCOA
        End Get
        Set(ByVal value As String)
            _RevalueTaxCOA = value
        End Set
    End Property

    Public Property PrepaidCOA() As String
        Get
            PrepaidCOA = _PrepaidCOA
        End Get
        Set(ByVal value As String)
            _PrepaidCOA = value
        End Set
    End Property

    Public Property dtBank() As DataTable
        Get
            dtBank = _dtBank
        End Get
        Set(ByVal value As DataTable)
            _dtBank = value
        End Set
    End Property

    Public Property dtContact() As DataTable
        Get
            dtContact = _dtContact
        End Get
        Set(ByVal value As DataTable)
            _dtContact = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property

    Public Property SundryCOA() As String
        Get
            SundryCOA = _SundryCOA
        End Get
        Set(ByVal value As String)
            _SundryCOA = value
        End Set
    End Property

    Public Property CostBNOCOA() As String
        Get
            CostBNOCOA = _CostBNOCOA
        End Get
        Set(ByVal value As String)
            _CostBNOCOA = value
        End Set
    End Property

#End Region

#Region "Retrieve"

    Public Function CheckBranch(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_Check @Code"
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

    Public Function RetrieveBranch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveAll"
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

    'Public Function RetrieveBranchReport(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
    '    Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '    Dim SqlCmd As New SqlCommand
    '    Try
    '        SqlConn.Open()
    '        SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
    '        SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
    '        SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
    '        SqlCmd.CommandType = CommandType.Text
    '        SqlCmd.CommandText = "Branch_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
    '        SqlCmd.Connection = SqlConn
    '        Dim SqlDa As New SqlDataAdapter(SqlCmd)
    '        SqlDa.Fill(dsData)

    '        Return True
    '    Catch ex As Exception
    '        strErrorMessage = ex.Message
    '        Return False
    '    Finally
    '        SqlConn.Close()
    '    End Try
    'End Function

    Public Function RetrieveBranch(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Branch")) Then _Code = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _Name = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("Address_Branch")) Then _Address = SqlDr("Address_Branch")
                If Not IsDBNull(SqlDr("SubDistrict_Branch")) Then _SubDistrict = SqlDr("SubDistrict_Branch")
                If Not IsDBNull(SqlDr("District_Branch")) Then _District = SqlDr("District_Branch")
                If Not IsDBNull(SqlDr("City_Branch")) Then _City = SqlDr("City_Branch")
                If Not IsDBNull(SqlDr("ZipCode_Branch")) Then _ZipCode = SqlDr("ZipCode_Branch")
                If Not IsDBNull(SqlDr("isHeadOffice")) Then _isHeadOffice = SqlDr("isHeadOffice")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveBranchDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveByPk @Pk"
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

    Public Function RetrieveBranchSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Branch_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveBranchSearchXLS(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Branch_RetrieveBySearchXLS @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveBranchSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_Search @BySearch, @TxtSearch"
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

    Public Function RetrieveBranchDDL(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_Retrieve"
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

    Public Function RetreiveBranchPk(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetreiveByCode @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_Branch")) Then _Pk = SqlDr("Pk_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _Name = SqlDr("Name_Branch")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveMainBranch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_RetrieveAllNotReport @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveMainBranchPop(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MainBranch_RetrieveForPop @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveMainBranchSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "MainBranch_Search @BySearch, @TxtSearch"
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
    Public Function CreateBranch(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 200).Value = _Address
            SqlCmd.Parameters.Add("@SubDistrict", SqlDbType.VarChar, 100).Value = _SubDistrict

            SqlCmd.Parameters.Add("@District", SqlDbType.VarChar, 100).Value = _District
            SqlCmd.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = _City
            SqlCmd.Parameters.Add("@ZipCode", SqlDbType.VarChar, 10).Value = _ZipCode
            SqlCmd.Parameters.Add("@isHeadOffice", SqlDbType.Bit).Value = _isHeadOffice

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_Insert @Code, @Name, @Address, @SubDistrict, @District, @City, @ZipCode, @isHeadOffice, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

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
    Public Function EditBranch(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 200).Value = _Address

            SqlCmd.Parameters.Add("@SubDistrict", SqlDbType.VarChar, 100).Value = _SubDistrict
            SqlCmd.Parameters.Add("@District", SqlDbType.VarChar, 100).Value = _District
            SqlCmd.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = _City
            SqlCmd.Parameters.Add("@ZipCode", SqlDbType.VarChar, 10).Value = _ZipCode

            SqlCmd.Parameters.Add("@isHeadOffice", SqlDbType.Bit).Value = _isHeadOffice
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Branch_Edit @Pk, @Code, @Name, @Address, @SubDistrict, @District, @City, @ZipCode, @isHeadOffice, @PIC, @PICBranch, @PICPosition"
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

#Region "Delete"
    Public Function RemoveBranch(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Branch_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "By Open Access"
    Public Function GetAllMsBranch() As List(Of Ms_Branch)
        Using ent As New QNBKEntities
            Dim oAllBranch As List(Of Ms_Branch) = (From mb In ent.Ms_Branches Select mb).ToList()
            Return oAllBranch
        End Using
    End Function
#End Region

    Public Function GetBranchNameByPK(ByVal pkBranchId As String) As String
        Using ent As New QNBKEntities
            Dim oAllBranch As Ms_Branch = (From mb In ent.Ms_Branches Where mb.Pk_Branch = pkBranchId Select mb).FirstOrDefault()
            Return oAllBranch.Code_Branch & " - " & oAllBranch.Name_Branch
        End Using
    End Function

    Private disposedValue As Boolean = False        ' To detect redundant calls

    ' IDisposable
    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        If Not Me.disposedValue Then
            If disposing Then
                ' TODO: free other state (managed objects).
            End If

            ' TODO: free your own state (unmanaged objects).
            ' TODO: set large fields to null.
        End If
        Me.disposedValue = True
    End Sub

#Region " IDisposable Support "
    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

    Public Function GetBranchByPK(ByVal intBranchId As Integer) As Ms_Branch
        Using ent As New QNBKEntities
            Dim oAllBranch As Ms_Branch = (From mb In ent.Ms_Branches Where mb.Pk_Branch = intBranchId Select mb).FirstOrDefault()
            Return oAllBranch
        End Using
    End Function

    Public Function GetBranchPkByBranchCode(ByVal brCode As String) As Integer
        Using ent As New QNBKEntities
            Dim oAllBranch As Ms_Branch = (From mb In ent.Ms_Branches Where mb.Code_Branch = brCode Select mb).FirstOrDefault()
            Return oAllBranch.Pk_Branch
        End Using
    End Function
End Class
