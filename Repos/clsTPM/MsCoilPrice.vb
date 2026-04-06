Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsCoilPrice
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _FkCustomerFrom As Int64
    Dim _FkDestination As Int64
    Dim _FkCustomerTo As Int64
    Dim _TonasePrice As Decimal
    Dim _RitasePrice As String
    Dim _Description As String

    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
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

    Public Property FkCustomerFrom() As Int64
        Get
            FkCustomerFrom = _FkCustomerFrom
        End Get
        Set(ByVal value As Int64)
            _FkCustomerFrom = value
        End Set
    End Property
    Public Property FkCustomerTo() As Int64
        Get
            FkCustomerTo = _FkCustomerTo
        End Get
        Set(ByVal value As Int64)
            _FkCustomerTo = value
        End Set
    End Property
    Public Property FkDestination() As Int64
        Get
            FkDestination = _FkDestination
        End Get
        Set(ByVal value As Int64)
            _FkDestination = value
        End Set
    End Property
    Public Property RitasePrice() As Decimal
        Get
            RitasePrice = _RitasePrice
        End Get
        Set(ByVal value As Decimal)
            _RitasePrice = value
        End Set
    End Property
    Public Property TonasePrice() As Decimal
        Get
            TonasePrice = _TonasePrice
        End Get
        Set(ByVal value As Decimal)
            _TonasePrice = value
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
    Public Property Result() As Int64
        Get
            Result = _Result
        End Get
        Set(ByVal value As Int64)
            _Result = value
        End Set
    End Property

#End Region

#Region "Retrieve"
    Public Function CheckCoilPrice(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CoilPrice_Check @Code"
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

    Public Function RetrieveCoilPrice(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CoilPrice_RetrieveAll"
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

    Public Function RetrieveCoilPrice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CoilPrice_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_CoilPrice")) Then _Code = SqlDr("Code_CoilPrice")
                If Not IsDBNull(SqlDr("Fk_CustomerFrom")) Then _FkCustomerFrom = SqlDr("Fk_CustomerFrom")
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _FkDestination = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Fk_CustomerTo")) Then _FkCustomerTo = SqlDr("Fk_CustomerTo")
                If Not IsDBNull(SqlDr("RitasePrice")) Then _RitasePrice = SqlDr("RitasePrice")
                If Not IsDBNull(SqlDr("TonasePrice")) Then _TonasePrice = SqlDr("TonasePrice")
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
    Public Function CreateCoilPrice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@FkCustomerFrom", SqlDbType.BigInt).Value = _FkCustomerFrom
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.Parameters.Add("@FkCustomerTo", SqlDbType.BigInt).Value = _FkCustomerTo
            SqlCmd.Parameters.Add("@RitasePrice", SqlDbType.Decimal).Value = _RitasePrice
            SqlCmd.Parameters.Add("@TonasePrice", SqlDbType.Decimal).Value = _TonasePrice
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CoilPrice_Insert @Code, @FkCustomerFrom, @FkDestination, @FkCustomerTo, @TonasePrice, @RitasePrice, @Description, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditCoilPrice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@FkCustomerFrom", SqlDbType.BigInt).Value = _FkCustomerFrom
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.Parameters.Add("@FkCustomerTo", SqlDbType.BigInt).Value = _FkCustomerTo
            SqlCmd.Parameters.Add("@RitasePrice", SqlDbType.Decimal).Value = _RitasePrice
            SqlCmd.Parameters.Add("@TonasePrice", SqlDbType.Decimal).Value = _TonasePrice
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CoilPrice_Edit @Pk, @Code, @FkCustomerFrom, @FkDestination, @FkCustomerTo, @TonasePrice, @RitasePrice, @Description, @PIC, @PICBranch, @PICPosition"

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
    Public Function RemoveCoilPrice(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CoilPrice_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
