Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsItem
#Region "Variable"
    Dim _Pk As Int64
    Dim _CodeHuruf As String
    Dim _Code As String
    Dim _Name As String
    Dim _FkBrand As Int64
    Dim _FkUOM As Int64
    Dim _FkItemCategory As Int64
    Dim _FkLocation As Int64
    Dim _Description As String
    Dim _Counter As Int64
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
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
    Public Property Counter() As Int64
        Get
            Counter = _Counter
        End Get
        Set(ByVal value As Int64)
            _Counter = value
        End Set
    End Property
    Public Property CodeHuruf() As String
        Get
            CodeHuruf = _CodeHuruf
        End Get
        Set(ByVal value As String)
            _CodeHuruf = value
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

    Public Property FkBrand() As Int64
        Get
            FkBrand = _FkBrand
        End Get
        Set(ByVal value As Int64)
            _FkBrand = value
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

    Public Property FkUOM() As Int64
        Get
            FkUOM = _FkUOM
        End Get
        Set(ByVal value As Int64)
            _FkUOM = value
        End Set
    End Property
    Public Property FkLocation() As Int64
        Get
            FkLocation = _FkLocation
        End Get
        Set(ByVal value As Int64)
            _FkLocation = value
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

    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property

#End Region

#Region "Retrieve"
    Public Function CheckItem(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_Check @Name"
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

    Public Function ItemCounter(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@CodeHuruf", SqlDbType.VarChar, 3).Value = _CodeHuruf
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_Counter @CodeHuruf"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Counter")) Then _Counter = SqlDr("Counter")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveItem(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_RetrieveAll"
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

    Public Function RetrieveItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Huruf")) Then _CodeHuruf = SqlDr("Code_Huruf")
                If Not IsDBNull(SqlDr("Code_Item")) Then _Code = SqlDr("Code_Item")
                If Not IsDBNull(SqlDr("Name_Item")) Then _Name = SqlDr("Name_Item")
                If Not IsDBNull(SqlDr("Fk_Brand")) Then _FkBrand = SqlDr("Fk_Brand")
                If Not IsDBNull(SqlDr("Fk_ItemCategory")) Then _FkItemCategory = SqlDr("Fk_ItemCategory")
                If Not IsDBNull(SqlDr("Fk_UOM")) Then _FkUOM = SqlDr("Fk_UOM")
                If Not IsDBNull(SqlDr("Fk_Location")) Then _FkLocation = SqlDr("Fk_Location")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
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
    Public Function CreateItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@CodeHuruf", SqlDbType.VarChar, 3).Value = _CodeHuruf
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 6).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@FkBrand", SqlDbType.BigInt).Value = _FkBrand
            SqlCmd.Parameters.Add("@FkItemCategory", SqlDbType.Int).Value = _FkItemCategory
            SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _FkLocation
            SqlCmd.Parameters.Add("@FkUOM", SqlDbType.BigInt).Value = _FkUOM
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_Insert @CodeHuruf, @Code, @Name, @FkItemCategory, @FkBrand, @FkUOM, @FkLocation, @Description, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditItem(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@CodeHuruf", SqlDbType.VarChar, 3).Value = _CodeHuruf
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 6).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@FkBrand", SqlDbType.BigInt).Value = _FkBrand
            SqlCmd.Parameters.Add("@FkItemCategory", SqlDbType.BigInt).Value = _FkItemCategory
            SqlCmd.Parameters.Add("@FkUOM", SqlDbType.BigInt).Value = _FkUOM
            SqlCmd.Parameters.Add("@FkLocation", SqlDbType.BigInt).Value = _FkLocation
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_Edit @Pk, @CodeHuruf, @Code, @Name, @FkItemCategory, @FkBrand, @FkUOM, @FkLocation, @Description, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveItem(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Item_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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

#Region "RunningNumber"
    Public Function GetLastRunningNumber(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()


            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Item_GetLasRunningNumber"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader


            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result1")) Then _Result = SqlDr("Result1")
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

#Region "Open Access"
    Public Function GetAllItem() As List(Of Ms_Item)
        Using ent As New QNBKEntities
            Dim oAllItem As New List(Of Ms_Item)
            oAllItem = (From mi In ent.Ms_Items Select mi).ToList()
            Return oAllItem
        End Using
    End Function
#End Region

    Public Function GetItemNameByPK(ByVal pkItemId As String) As String
        Using ent As New QNBKEntities
            Dim oItem As Ms_Item = (From ii In ent.Ms_Items Where ii.Pk_Item = pkItemId Select ii).FirstOrDefault()
            Return oItem.Code_Item & " - " & oItem.Name_Item
        End Using
    End Function

    Public Function GetItemPkByItemCode(ByVal itemCode As String) As Integer
        Using ent As New QNBKEntities
            Dim oItem As Ms_Item = (From ii In ent.Ms_Items Where ii.Code_Item = itemCode Select ii).FirstOrDefault()
            Return oItem.Pk_Item
        End Using
    End Function



End Class
