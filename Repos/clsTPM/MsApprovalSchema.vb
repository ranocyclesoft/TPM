Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsApprovalSchema
    Implements IDisposable

#Region "Variable"
    'agassia = Secure.Decrypt(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString())

    Dim _Pk As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _AliasName As String
    Dim _FkItemCategory As Int64
    Dim _FkBranch As Int64
    Dim _FkApprovalType As Int64
    Dim _Description As String
    Dim _dtDetail As DataTable
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _OrderTerm As String
    Dim _Result As Integer
    Dim _CodeBranch As String
    Dim _NameBranch As String
    Dim _CodeItemCategory As String
    Dim _NameItemCategory As String
    Dim _NameApprovalType As String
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

    Public Property AliasName() As String
        Get
            AliasName = _AliasName
        End Get
        Set(ByVal value As String)
            _AliasName = value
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

    Public Property FkBranch() As Int64
        Get
            FkBranch = _FkBranch
        End Get
        Set(ByVal value As Int64)
            _FkBranch = value
        End Set
    End Property

    Public Property FkApprovalType() As Int64
        Get
            FkApprovalType = _FkApprovalType
        End Get
        Set(ByVal value As Int64)
            _FkApprovalType = value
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

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property

    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property

    Public Property CodeBranch() As String
        Get
            CodeBranch = _CodeBranch
        End Get
        Set(ByVal value As String)
            _CodeBranch = value
        End Set
    End Property

    Public Property NameBranch() As String
        Get
            NameBranch = _NameBranch
        End Get
        Set(ByVal value As String)
            _NameBranch = value
        End Set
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

    Public Property NameApprovalType() As String
        Get
            NameApprovalType = _NameApprovalType
        End Get
        Set(ByVal value As String)
            _NameApprovalType = value
        End Set
    End Property
#End Region

#Region "Retrieve"
    Public Function CheckApprovalSchema(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkItemCategory", SqlDbType.BigInt).Value = _FkItemCategory
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkApprovalType", SqlDbType.BigInt).Value = _FkApprovalType
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalSchemaHeader_Check @Code, @FkItemCategory, @FkBranch, @FkApprovalType"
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

    Public Function RetrieveApprovalType(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalType_RetrieveAll"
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

    Public Function RetrieveApprovalTypeCode(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 5).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalType_RetrieveByCode @Code"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("alias_name")) Then _AliasName = SqlDr("alias_name")
                If Not IsDBNull(SqlDr("Name_ApprovalType")) Then _Name = SqlDr("Name_ApprovalType")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try

    End Function

    Public Function RetrieveApprovalSchema(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalSchemaHeader_RetrieveAll"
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

    Public Function RetrieveApprovalSchema(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalSchemaHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_ApprovalSchemaHeader")) Then _Code = SqlDr("Code_ApprovalSchemaHeader")
                If Not IsDBNull(SqlDr("Name_ApprovalSchemaHeader")) Then _Name = SqlDr("Name_ApprovalSchemaHeader")
                If Not IsDBNull(SqlDr("Fk_ItemCategory")) Then _FkItemCategory = SqlDr("Fk_ItemCategory")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_ApprovalType")) Then _FkApprovalType = SqlDr("Fk_ApprovalType")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("Code_ItemCategory")) Then _CodeItemCategory = SqlDr("Code_ItemCategory")
                If Not IsDBNull(SqlDr("Name_ItemCategory")) Then _NameItemCategory = SqlDr("Name_ItemCategory")
                If Not IsDBNull(SqlDr("Name_ApprovalType")) Then _NameApprovalType = SqlDr("Name_ApprovalType")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveApprovalSchemaDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkApprovalSchemaHeader", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalSchemaDetail_RetrieveAll @FkApprovalSchemaHeader"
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

    Public Function RetrieveApprovalSchemaSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "ApprovalSchemaHeader_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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
    Public Function CreateApprovalSchema(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@FkItemCategory", SqlDbType.BigInt).Value = _FkItemCategory
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkApprovalType", SqlDbType.BigInt).Value = _FkApprovalType
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalSchemaHeader_Insert @Code, @Name, @FkItemCategory, @FkBranch, @FkApprovalType, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Level_ApprovalSchemaDetail").ToString) Or Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("ApproverBranch_ApprovalSchemaDetail").ToString) Or String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("ApproverPosition_ApprovalSchemaDetail").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkApprovalSchema", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@Level", SqlDbType.Int).Value = _dtDetail.Rows(i).Item("Level_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@ApproverBranch", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("ApproverBranch_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@ApproverPosition", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("ApproverPosition_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@AlternateBranch", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("AlternateBranch_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@AlternatePosition", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("AlternatePosition_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@MaxPlafond", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("MaxPlafond_ApprovalSchemaDetail").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ApprovalSchemaDetail_Insert @FkApprovalSchema, @Level, @ApproverBranch, @ApproverPosition, @AlternateBranch, @AlternatePosition, @MaxPlafond"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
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
    Public Function EditApprovalSchema(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkApprovalType", SqlDbType.BigInt).Value = _FkApprovalType
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalSchemaHeader_Edit @Pk, @Code, @Name, @FkItemCategory, @FkBranch, @FkApprovalType, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkApprovalSchema", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ApprovalSchemaDetail_Delete @FkApprovalSchema"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("ApproverBranch_ApprovalSchemaDetail").ToString) Or Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("ApproverPosition_ApprovalSchemaDetail").ToString) Then

                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkApprovalSchema", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@Level", SqlDbType.Int).Value = _dtDetail.Rows(i).Item("Level_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@ApproverBranch", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("ApproverBranch_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@ApproverPosition", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("ApproverPosition_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@AlternateBranch", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("AlternateBranch_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@AlternatePosition", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("AlternatePosition_ApprovalSchemaDetail").ToString
                    SqlCmd.Parameters.Add("@MaxPlafond", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("MaxPlafond_ApprovalSchemaDetail").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ApprovalSchemaDetail_Insert @FkApprovalSchema, @Level, @ApproverBranch, @ApproverPosition, @AlternateBranch, @AlternatePosition, @MaxPlafond"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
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
    Public Function RemoveApprovalSchema(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "ApprovalSchemaHeader_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

    Public Function GetApprovalInfoByBranchAndApprovalType(ByVal ent As QNBKEntities, ByVal intBranchId As Integer, ByVal intApprovalId As Integer, ByVal intJenisBarang As Integer) As List(Of Ms_ApprovalSchemaHeader)
        Dim oApp As List(Of Ms_ApprovalSchemaHeader) = (From map In ent.Ms_ApprovalSchemaHeaders Where map.Fk_ApprovalType = intApprovalId And map.Fk_ItemCategory = intJenisBarang And map.Fk_Branch = intBranchId Select map).ToList()
        If oApp.Count = 0 Then
            Throw New Exception("Approval schema does not exist. Please contact administrator to create approval schema first.")
        End If
        Return oApp
    End Function

    Public Sub GetApprovalInfoByBranchJabatanApprovalId(ByVal ent As QNBKEntities, ByVal creatorBranch As Integer, ByVal intJabatanId As Integer, ByVal pkMsApprovalId As Integer, ByVal intJenisLevel As Integer, ByRef intAppNextBranchId As Integer?, ByRef intAppNextJabatanId As Integer?, ByRef intAppNextAlternateBranchId As Integer?, ByRef intAppNextAlternateJabatanId As Integer?, ByRef bolIsFinished As Boolean, ByRef fkMsApprovalStatusId As Integer, ByRef intJenisApprovalId As Integer, ByRef dtApprovalOut As Date?)
        Dim ObjMsApprovalSchemaApproverLevel1 As List(Of Ms_ApprovalSchemaHeader) = Nothing
        Dim MaksimumJenisLevelApproval As Integer

        Dim objAppSchema As List(Of Ms_ApprovalSchemaHeader) = (From aps In ent.Ms_ApprovalSchemaHeaders Where aps.CreatorBranch = creatorBranch And aps.CreatorPosition = intJabatanId And aps.Pk_ApprovalSchemaHeader = pkMsApprovalId Select aps).ToList()
        If objAppSchema.Count = 0 Then
            'Throw New Exception("Approval schema does not exist. Please contact administrator to create approval schema first.")
            Dim totalSchema As Integer = (From msh In ent.Ms_ApprovalSchemaHeaders Where FkApprovalType = 1001 Select msh).Count()
            If totalSchema = 0 Then
                Throw New Exception("Approval schema does not exist. Please contact administrator to create approval schema first.")
            Else
                ObjMsApprovalSchemaApproverLevel1 = (From apl1 In ent.Ms_ApprovalSchemaHeaders Where apl1.Fk_ApprovalType = 1001 And apl1.Ms_ApprovalSchemaDetails(0).Level_ApprovalSchemaDetail = 1)
                If (ObjMsApprovalSchemaApproverLevel1.Count > 0) Then
                    intAppNextBranchId = ObjMsApprovalSchemaApproverLevel1(0).Ms_ApprovalSchemaDetails(0).ApproverBranch_ApprovalSchemaDetail
                    intAppNextJabatanId = ObjMsApprovalSchemaApproverLevel1(0).Ms_ApprovalSchemaDetails(0).ApproverPosition_ApprovalSchemaDetail
                    intAppNextAlternateBranchId = ObjMsApprovalSchemaApproverLevel1(0).Ms_ApprovalSchemaDetails(0).AlternateBranch_ApprovalSchemaDetail
                    intAppNextAlternateJabatanId = ObjMsApprovalSchemaApproverLevel1(0).Ms_ApprovalSchemaDetails(0).AlternatePosition_ApprovalSchemaDetail

                    bolIsFinished = False
                    fkMsApprovalStatusId = 4
                    dtApprovalOut = Nothing
                End If
            End If
        Else
            'cek apakah dia level maksimum atau tidak
            'get data base on jenis approval dan branch
            MaksimumJenisLevelApproval = GetMaximumLevelApproval(ent, intJenisApprovalId, creatorBranch)
            ObjMsApprovalSchemaApproverLevel1 = (From apl1 In ent.Ms_ApprovalSchemaDetails Where apl1.Level_ApprovalSchemaDetail = 1 And apl1.Ms_ApprovalSchemaHeader.Fk_ApprovalType = 1001)
            If MaksimumJenisLevelApproval = ObjMsApprovalSchemaApproverLevel1.Count Then
                intAppNextBranchId = Nothing
                intAppNextJabatanId = Nothing

                intAppNextAlternateBranchId = Nothing
                intAppNextAlternateJabatanId = Nothing

                bolIsFinished = True
                fkMsApprovalStatusId = 1
                dtApprovalOut = DateTime.Now
            Else
                intAppNextBranchId = ObjMsApprovalSchemaApproverLevel1(0).Ms_ApprovalSchemaDetails(0).ApproverBranch_ApprovalSchemaDetail
                intAppNextJabatanId = ObjMsApprovalSchemaApproverLevel1(0).Ms_ApprovalSchemaDetails(0).ApproverPosition_ApprovalSchemaDetail

                intAppNextAlternateBranchId = ObjMsApprovalSchemaApproverLevel1(0).Ms_ApprovalSchemaDetails(0).AlternateBranch_ApprovalSchemaDetail
                intAppNextAlternateJabatanId = ObjMsApprovalSchemaApproverLevel1(0).Ms_ApprovalSchemaDetails(0).AlternatePosition_ApprovalSchemaDetail

                bolIsFinished = False
                fkMsApprovalStatusId = 4
                dtApprovalOut = Nothing
            End If
        End If
    End Sub

    Public Function GetApprovalInfoByBranchJabatanApprovalId(ByVal ent As QNBKEntities, ByVal intPkBranchId As Integer, ByVal intJenisApprovalId As Integer, ByVal intJenisBarangId As Integer) As Integer
        Dim ObjMsApprovalSchemaApproverLevel1 As List(Of Ms_ApprovalSchemaHeader) = Nothing
        Dim PkMsApprovalId As Integer = 0

        Dim objAppSchema As List(Of Ms_ApprovalSchemaHeader) = (From aps In ent.Ms_ApprovalSchemaHeaders Where aps.CreatorBranch = intPkBranchId And aps.Fk_ApprovalType = intJenisApprovalId And aps.Fk_ItemCategory = intJenisBarangId Select aps).ToList()
        If objAppSchema.Count = 0 Then
            PkMsApprovalId = 0
            Throw New Exception("Approval schema does not exist. Please contact administrator to create approval schema first.")
        Else
            PkMsApprovalId = objAppSchema.Item(0).Pk_ApprovalSchemaHeader
        End If
        Return PkMsApprovalId

    End Function

    Private Function GetMaximumLevelApproval(ByVal ent As QNBKEntities, ByVal approvalType As Integer, ByVal creatorBranch As Integer) As Integer
        Dim maks As Integer = (From mm In ent.Ms_ApprovalSchemaHeaders Where mm.Fk_ApprovalType = approvalType And mm.CreatorBranch = creatorBranch Select mm).Count()
        Return maks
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
    ' This code added by Visual Basic to correctly implement the disposable pattern.
    Public Sub Dispose() Implements IDisposable.Dispose
        ' Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

End Class
