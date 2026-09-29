Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrDashboard
#Region "Variable"
    Dim _EMKLOrder As Int64
    Dim _OrderTrucking As Int64
    Dim _FinishingTrucking As Int64
    Dim _dispatcherLetter As Int64
#End Region

#Region "Property"
    Public Property EMKLOrder() As Int64
        Get
            EMKLOrder = _EMKLOrder
        End Get
        Set(ByVal value As Int64)
            _EMKLOrder = value
        End Set
    End Property
    Public Property OrderTrucking() As Int64
        Get
            OrderTrucking = _OrderTrucking
        End Get
        Set(ByVal value As Int64)
            _OrderTrucking = value
        End Set
    End Property
    Public Property FinishingOrderTrucking() As Int64
        Get
            FinishingOrderTrucking = _FinishingTrucking
        End Get
        Set(ByVal value As Int64)
            _FinishingTrucking = value
        End Set
    End Property
    Public Property DispatcherLetter() As Int64
        Get
            DispatcherLetter = _dispatcherLetter
        End Get
        Set(ByVal value As Int64)
            _dispatcherLetter = value
        End Set
    End Property

#End Region

#Region "EMKLOrderRetrieve"
    Public Function EMKLOrderRetrieve(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "dashboard_emkl_order"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("EMKLOrder")) Then _EMKLOrder = SqlDr("EMKLOrder")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = "EMKL Order Retrieve : " + ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

#End Region

#Region "OrderTruckingRetrieve"
    Public Function OrderTruckingRetrieve(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "dashboard_trucking_order"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("TruckingOrder")) Then _OrderTrucking = SqlDr("TruckingOrder")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = "Order Trucking Retrieve : " + ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

#End Region

#Region "FinishingOrderTruckingRetrieve"
    Public Function FinishingOrderTruckingRetrieve(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "dashboard_finishingtrucking_order"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("FinishingTruckingOrder")) Then _FinishingTrucking = SqlDr("FinishingTruckingOrder")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = "Finishing Order Trucking Retrieve : " + ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

#End Region
#Region "Dispatcher Letter"
    Public Function DispatcherLetterRetrieve(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "dashboard_DispatcherLetter"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("DispatcherLetter")) Then _dispatcherLetter = SqlDr("DispatcherLetter")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = "Dispatcher Letter Trucking Retrieve : " + ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

#End Region

End Class
