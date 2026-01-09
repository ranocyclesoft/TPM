Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsItemGroup
#Region "Variable"
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())

    Dim _Pk As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _FkItemCategory As Int64
    Dim _FkMainGroup As Int64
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
    Dim _CodeItemCategory As String
    Dim _NameItemCategory As String
    Dim _NameMainGroup As String
    Dim _NonCapitalizedCOA As String
    Dim _CapitalizedCOA As String
    Dim _ProfitPNOCOA As String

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

    Public Property FkItemCategory() As Int64
        Get
            FkItemCategory = _FkItemCategory
        End Get
        Set(ByVal value As Int64)
            _FkItemCategory = value
        End Set
    End Property
    Public Property FkMainGroup() As Int64
        Get
            FkMainGroup = _FkMainGroup
        End Get
        Set(ByVal value As Int64)
            _FkMainGroup = value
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

    Public Property CodeItemCategory() As String
        Get
            CodeItemCategory = _CodeItemCategory
        End Get
        Set(ByVal value As String)
            _CodeItemCategory = value
        End Set
    End Property

    Public Property NameItemCategory() As String
        Get
            NameItemCategory = _NameItemCategory
        End Get
        Set(ByVal value As String)
            _NameItemCategory = value
        End Set
    End Property
    Public Property NameMainGroup() As String
        Get
            NameMainGroup = _NameMainGroup
        End Get
        Set(ByVal value As String)
            _NameMainGroup = value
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

    Public Property NonCapitalizedCOA() As String
        Get
            NonCapitalizedCOA = _NonCapitalizedCOA
        End Get
        Set(ByVal value As String)
            _NonCapitalizedCOA = value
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
#End Region

#Region "Retrieve"
    Public Function CheckItemGroup(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemGroup_Check @Code"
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

    Public Function RetrieveItemGroup(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemGroup_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveItemGroup(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemGroup_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_ItemGroup")) Then _Code = SqlDr("Code_ItemGroup")
                If Not IsDBNull(SqlDr("Name_ItemGroup")) Then _Name = SqlDr("Name_ItemGroup")
                If Not IsDBNull(SqlDr("Fk_ItemCategory")) Then _FkItemCategory = SqlDr("Fk_ItemCategory")
                If Not IsDBNull(SqlDr("Fk_TypeAssetReport")) Then _FkMainGroup = SqlDr("Fk_TypeAssetReport")
                If Not IsDBNull(SqlDr("Name_TypeAssetReport")) Then _NameMainGroup = SqlDr("Name_TypeAssetReport")
                If Not IsDBNull(SqlDr("Description_ItemGroup")) Then _Description = SqlDr("Description_ItemGroup")
                If Not IsDBNull(SqlDr("Code_ItemCategory")) Then _CodeItemCategory = SqlDr("Code_ItemCategory")
                If Not IsDBNull(SqlDr("Name_ItemCategory")) Then _NameItemCategory = SqlDr("Name_ItemCategory")
                If Not IsDBNull(SqlDr("NonCapitalizedCOA")) Then _NonCapitalizedCOA = SqlDr("NonCapitalizedCOA")
                If Not IsDBNull(SqlDr("CapitalizedCOA")) Then _CapitalizedCOA = SqlDr("CapitalizedCOA")
                If Not IsDBNull(SqlDr("ProfitPNOCOA")) Then _ProfitPNOCOA = SqlDr("ProfitPNOCOA")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveItemGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "ItemGroup_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveItemGroupSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemGroup_Search @BySearch, @TxtSearch"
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

    Public Function RetrieveItemGroupPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemGroup_RetreiveByCode @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_ItemGroup")) Then _Pk = SqlDr("Pk_ItemGroup")
                If Not IsDBNull(SqlDr("Name_ItemGroup")) Then _Name = SqlDr("Name_ItemGroup")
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
    Public Function CreateItemGroup(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@FkItemCategory", SqlDbType.BigInt).Value = _FkItemCategory
            SqlCmd.Parameters.Add("@FkMainGroup", SqlDbType.BigInt).Value = _FkMainGroup
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@NonCapitalizedCOA", SqlDbType.VarChar, 50).Value = _NonCapitalizedCOA
            SqlCmd.Parameters.Add("@CapitalizedCOA", SqlDbType.VarChar, 50).Value = _CapitalizedCOA
            SqlCmd.Parameters.Add("@ProfitPNOCOA", SqlDbType.VarChar, 50).Value = _ProfitPNOCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemGroup_Insert @Code, @Name, @FkItemCategory, @FkMainGroup, @Description, @PIC, @PICBranch, @PICPosition, @NonCapitalizedCOA, @CapitalizedCOA, @ProfitPNOCOA"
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
    Public Function EditItemGroup(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@FkItemCategory", SqlDbType.BigInt).Value = _FkItemCategory
            SqlCmd.Parameters.Add("@FkMainGroup", SqlDbType.BigInt).Value = _FkMainGroup
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.Parameters.Add("@NonCapitalizedCOA", SqlDbType.VarChar, 50).Value = _NonCapitalizedCOA
            SqlCmd.Parameters.Add("@CapitalizedCOA", SqlDbType.VarChar, 50).Value = _CapitalizedCOA
            SqlCmd.Parameters.Add("@ProfitPNOCOA", SqlDbType.VarChar, 50).Value = _ProfitPNOCOA
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ItemGroup_Edit @Pk, @Code, @Name, @FkItemCategory, @FkMainGroup, @Description, @PIC, @PICBranch, @PICPosition, @NonCapitalizedCOA, @CapitalizedCOA, @ProfitPNOCOA "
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
    Public Function RemoveItemGroup(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "ItemGroup_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
