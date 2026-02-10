Imports System.Data.SqlClient

Public Class SysUserGroup
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _Description As String
    Dim _dtMenu As DataTable
    Dim _dtGroupAccess As DataTable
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

    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property

    Public Property dtMenu() As DataTable
        Get
            dtMenu = _dtMenu
        End Get
        Set(ByVal value As DataTable)
            _dtMenu = value
        End Set
    End Property

    Public Property dtGroupAccess() As DataTable
        Get
            dtGroupAccess = _dtGroupAccess
        End Get
        Set(ByVal value As DataTable)
            _dtGroupAccess = value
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
#End Region

#Region "Retrieve"
    Public Function CheckUserGroup(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_Check @Code"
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

    Public Function RetrieveMenu(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Menu_RetrieveAll"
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

    Public Function RetrieveGroupAccess(ByVal PK As Integer, ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = PK
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "GroupAccess_RetrieveAll @Pk"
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

    Public Function RetrieveUserGroup(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_RetrieveAll"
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

    Public Function RetrieveUserGroup(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_UserGroup")) Then _Code = SqlDr("Code_UserGroup")
                If Not IsDBNull(SqlDr("Name_UserGroup")) Then _Name = SqlDr("Name_UserGroup")
                If Not IsDBNull(SqlDr("Description_UserGroup")) Then _Description = SqlDr("Description_UserGroup")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveUserGroupSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "UserGroup_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveUserGroupSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_Search @BySearch, @TxtSearch"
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
    Public Function CreateUserGroup(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_Insert @Code, @Name, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            'For i As Integer = 0 To _dtGroupAccess.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _Pk
            '    SqlCmd.Parameters.Add("@FkMenu", SqlDbType.BigInt).Value = _dtGroupAccess.Rows(i).Item("Pk_Menu").ToString
            '    SqlCmd.Parameters.Add("@isView", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isView").ToString
            '    SqlCmd.Parameters.Add("@isAdd", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isAdd").ToString
            '    SqlCmd.Parameters.Add("@isEdit", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isEdit").ToString
            '    SqlCmd.Parameters.Add("@isDelete", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isDelete").ToString
            '    SqlCmd.Parameters.Add("@isPrint", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isPrint").ToString
            '    SqlCmd.Parameters.Add("@isApprove", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isApprove").ToString
            '    SqlCmd.Parameters.Add("@isUnApprove", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isUnApprove").ToString
            '    SqlCmd.Parameters.Add("@isCancel", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isCancel").ToString
            '    'SqlCmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isActive").ToString
            '    'SqlCmd.Parameters.Add("@isAdmin", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isAdmin").ToString
            '    SqlCmd.Parameters.Add("@isScore", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isScoring").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "GroupAccess_Insert @FkUserGroup, @FkMenu, @isView, @isAdd, @isEdit, @isDelete, @isPrint, @isApprove, @isUnApprove, @isCancel, @isScore"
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

#Region "Edit"
    Public Function EditUserGroup(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_Edit @Pk, @Code, @Name, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            'SqlCmd = New SqlCommand
            'SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "GroupAccess_Delete @FkUserGroup"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtGroupAccess.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _Pk
            '    SqlCmd.Parameters.Add("@FkMenu", SqlDbType.BigInt).Value = _dtGroupAccess.Rows(i).Item("Pk_Menu").ToString
            '    SqlCmd.Parameters.Add("@isView", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isView").ToString
            '    SqlCmd.Parameters.Add("@isAdd", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isAdd").ToString
            '    SqlCmd.Parameters.Add("@isEdit", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isEdit").ToString
            '    SqlCmd.Parameters.Add("@isDelete", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isDelete").ToString
            '    SqlCmd.Parameters.Add("@isPrint", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isPrint").ToString
            '    SqlCmd.Parameters.Add("@isApprove", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isApprove").ToString
            '    SqlCmd.Parameters.Add("@isUnApprove", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isUnApprove").ToString
            '    SqlCmd.Parameters.Add("@isCancel", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isCancel").ToString
            '    'SqlCmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isActive").ToString
            '    'SqlCmd.Parameters.Add("@isAdmin", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isAdmin").ToString
            '    SqlCmd.Parameters.Add("@isScore", SqlDbType.Bit).Value = _dtGroupAccess.Rows(i).Item("isScoring").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "GroupAccess_Insert @FkUserGroup, @FkMenu, @isView, @isAdd, @isEdit, @isDelete, @isPrint, @isApprove, @isUnApprove, @isCancel, @isScore"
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
    Public Function RemoveUserGroup(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "UserGroup_Delete @Pk, @PIC"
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
