Imports System.Data.SqlClient

Public Class Tr_Asset_Status
    Implements IDisposable

#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk_FAStatus_Id As Int64
    Dim _Fk_FixedAsset_Id As Int64
    Dim _Fk_FACode As String
    Dim _TanggalPerubahan As DateTime
    Dim _Fk_StatusAkhir_Id As Integer
    Dim _StatusAkhir_Id As String
    Dim _Fk_StatusBerubah_Id As Integer
    Dim _StatusBerubah_Id As String
    Dim _Remarks As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _strSearch3 As String
    Dim _strSearch4 As String
    Dim _ItemName As String
    Dim _BranchName As String

#End Region

#Region "Property"

    Public Property Pk_FAStatus_Id() As Int64
        Get
            Pk_FAStatus_Id = _Pk_FAStatus_Id
        End Get
        Set(ByVal value As Int64)
            _Pk_FAStatus_Id = value
        End Set
    End Property

    Public Property Fk_FixedAsset_Id() As Int64
        Get
            Fk_FixedAsset_Id = _Fk_FixedAsset_Id
        End Get
        Set(ByVal value As Int64)
            _Fk_FixedAsset_Id = value
        End Set
    End Property

    Public Property Fk_FACode() As String
        Get
            Fk_FACode = _Fk_FACode
        End Get
        Set(ByVal value As String)
            _Fk_FACode = value
        End Set
    End Property

    Public Property TanggalPerubahan() As DateTime
        Get
            TanggalPerubahan = _TanggalPerubahan
        End Get
        Set(ByVal value As DateTime)
            _TanggalPerubahan = value
        End Set
    End Property

    Public Property Fk_StatusAkhir_Id() As Integer
        Get
            Fk_StatusAkhir_Id = _Fk_StatusAkhir_Id
        End Get
        Set(ByVal value As Integer)
            _Fk_StatusAkhir_Id = value
        End Set
    End Property

    Public Property Fk_StatusBerubah_Id() As Integer
        Get
            Fk_StatusBerubah_Id = _Fk_StatusBerubah_Id
        End Get
        Set(ByVal value As Integer)
            _Fk_StatusBerubah_Id = value
        End Set
    End Property

    Public Property Remarks() As String
        Get
            Remarks = _Remarks
        End Get
        Set(ByVal value As String)
            _Remarks = value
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

    Public Property strSearch3() As String
        Get
            strSearch3 = _strSearch3
        End Get
        Set(ByVal value As String)
            _strSearch3 = value
        End Set
    End Property

    Public Property strSearch4() As String
        Get
            strSearch4 = _strSearch4
        End Get
        Set(ByVal value As String)
            _strSearch4 = value
        End Set
    End Property

    Public Property StatusAkhir_Id() As String
        Get
            StatusAkhir_Id = _StatusAkhir_Id
        End Get
        Set(ByVal value As String)
            _StatusAkhir_Id = value
        End Set
    End Property

    Public Property StatusBerubah_Id() As String
        Get
            StatusBerubah_Id = _StatusBerubah_Id
        End Get
        Set(ByVal value As String)
            _StatusBerubah_Id = value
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

    Public Property BranchName() As String
        Get
            BranchName = _BranchName
        End Get
        Set(ByVal value As String)
            _BranchName = value
        End Set
    End Property
#End Region

#Region "Retrieve"

    Public Function RetrieveAssetStatus(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetStatus_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveAssetStatusSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "AssetStatus_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveStatus(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Status_Retrieve"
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

    Public Function RetrieveStatus(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk_FAStatus_Id
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetStatus_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_FACode")) Then _Fk_FACode = SqlDr("Fk_FACode")
                If Not IsDBNull(SqlDr("fk_FixedAsset_Id")) Then _Fk_FixedAsset_Id = SqlDr("fk_FixedAsset_Id")
                If Not IsDBNull(SqlDr("TanggalPerubahan")) Then _TanggalPerubahan = SqlDr("TanggalPerubahan")
                If Not IsDBNull(SqlDr("StatusAwal")) Then _StatusAkhir_Id = SqlDr("StatusAwal")
                If Not IsDBNull(SqlDr("StatusAkhir")) Then _StatusBerubah_Id = SqlDr("StatusAkhir")
                If Not IsDBNull(SqlDr("Remarks")) Then _Remarks = SqlDr("Remarks")
                If Not IsDBNull(SqlDr("ItemName")) Then _ItemName = SqlDr("ItemName")
                If Not IsDBNull(SqlDr("NameBranch")) Then _BranchName = SqlDr("NameBranch")
                If Not IsDBNull(SqlDr("Fk_StatusAkhir_Id")) Then _Fk_StatusAkhir_Id = SqlDr("Fk_StatusAkhir_Id")
                If Not IsDBNull(SqlDr("Fk_StatusBerubah_Id")) Then _Fk_StatusBerubah_Id = SqlDr("Fk_StatusBerubah_Id")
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
    Public Function InsertStatus(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Fk_FixedAsset_Id", SqlDbType.Int).Value = _Fk_FixedAsset_Id
            SqlCmd.Parameters.Add("@Fk_FACode", SqlDbType.VarChar, 50).Value = _Fk_FACode
            SqlCmd.Parameters.Add("@TanggalPerubahan", SqlDbType.DateTime).Value = _TanggalPerubahan
            SqlCmd.Parameters.Add("@Fk_StatusAkhir_Id", SqlDbType.BigInt).Value = _Fk_StatusAkhir_Id
            SqlCmd.Parameters.Add("@Fk_StatusBerubah_Id", SqlDbType.BigInt).Value = _Fk_StatusBerubah_Id
            SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar).Value = _Remarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetStatus_Insert @Fk_FixedAsset_Id,	@Fk_FACode, @TanggalPerubahan, @Fk_StatusAkhir_Id, @Fk_StatusBerubah_Id, @Remarks"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("PKAssetStatus")) Then _Pk_FAStatus_Id = SqlDr("PKAssetStatus")
            End While

            SqlDr.Close()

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

#Region "Update"
    Public Function EditAssetStatus(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.Int).Value = _Pk_FAStatus_Id
            SqlCmd.Parameters.Add("@Fk_StatusAkhir_Id", SqlDbType.BigInt).Value = _Fk_StatusAkhir_Id
            SqlCmd.Parameters.Add("@Fk_StatusBerubah_Id", SqlDbType.BigInt).Value = _Fk_StatusBerubah_Id
            SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 100).Value = _Remarks
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetStatus_Edit @Pk, @Fk_StatusAkhir_Id, @Fk_StatusBerubah_Id, @Remarks"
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

#Region "Dispose"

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
#End Region

End Class
