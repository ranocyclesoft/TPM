Imports System.Data.SqlClient

Public Class rptReporting
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _dtSearch1 As String
    Dim _dtSearch2 As String
#End Region

#Region "Property"
    Public Property dtSearch1() As String
        Get
            dtSearch1 = _dtSearch1
        End Get
        Set(ByVal value As String)
            _dtSearch1 = value
        End Set
    End Property

    Public Property dtSearch2() As String
        Get
            dtSearch2 = _dtSearch2
        End Get
        Set(ByVal value As String)
            _dtSearch2 = value
        End Set
    End Property
#End Region

    Public Function RetrievePurchaseRequestReport(ByRef dsData As DataSet, ByVal strTableName As String, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.VarChar, 10).Value = _dtSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseRequest_Report @DateFrom, @DateTo"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData.Tables(strTableName))

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrievePurchaseOrderReport(ByRef dsData As DataSet, ByVal strTableName As String, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.VarChar, 10).Value = _dtSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "PurchaseOrder_Report @DateFrom, @DateTo"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData.Tables(strTableName))

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveServiceOrderReport(ByRef dsData As DataSet, ByVal strTableName As String, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.VarChar, 10).Value = _dtSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceOrder_Report @DateFrom, @DateTo"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData.Tables(strTableName))

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveServiceRequestReport(ByRef dsData As DataSet, ByVal strTableName As String, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.VarChar, 10).Value = _dtSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceRequest_Report @DateFrom, @DateTo"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData.Tables(strTableName))

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveListFixedAssetAndInventoryReport(ByRef dsData As DataSet, ByVal strTableName As String, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@DateFrom", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@DateTo", SqlDbType.VarChar, 10).Value = _dtSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ListFixedAssetAndInventory_Report @DateFrom, @DateTo"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData.Tables(strTableName))

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

End Class
