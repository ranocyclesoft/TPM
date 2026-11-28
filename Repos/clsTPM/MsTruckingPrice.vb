Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsTruckingPrice
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _FkCustomerFrom As Int64
    Dim _FkDestination As Int64
    Dim _FkCustomerTo As Int64
    Dim _CustomerToName As String
    Dim _Exim As String
    Dim _Size As String
    Dim _Price As Decimal
    Dim _IsNgepok As Boolean
    Dim _Description As String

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
    Public Property CustomerToName() As String
        Get
            CustomerToName = _CustomerToName
        End Get
        Set(ByVal value As String)
            _CustomerToName = value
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
    Public Property Exim() As String
        Get
            Exim = _Exim
        End Get
        Set(ByVal value As String)
            _Exim = value
        End Set
    End Property
    Public Property Size() As String
        Get
            Size = _Size
        End Get
        Set(ByVal value As String)
            _Size = value
        End Set
    End Property
    Public Property Price() As Decimal
        Get
            Price = _Price
        End Get
        Set(ByVal value As Decimal)
            _Price = value
        End Set
    End Property
    Public Property IsNgepok() As Boolean
        Get
            IsNgepok = _IsNgepok
        End Get
        Set(ByVal value As Boolean)
            _IsNgepok = value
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
    Public Function CheckTruckingPrice(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCustomerFrom", SqlDbType.BigInt).Value = _FkCustomerFrom
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.Parameters.Add("@FkCustomerTo", SqlDbType.BigInt).Value = _FkCustomerTo
            SqlCmd.Parameters.Add("@Exim", SqlDbType.VarChar, 6).Value = _Exim
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingPrice_Check @FkCustomerFrom, @FkDestination, @FkCustomerTo, @Exim, @Size"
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

    Public Function RetrieveTruckingPrice(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingPrice_RetrieveAll"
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

    Public Function RetrieveTruckingPrice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingPrice_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_TruckingPrice")) Then _Code = SqlDr("Code_TruckingPrice")
                If Not IsDBNull(SqlDr("Fk_CustomerFrom")) Then _FkCustomerFrom = SqlDr("Fk_CustomerFrom")
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _FkDestination = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Fk_CustomerTo")) Then _FkCustomerTo = SqlDr("Fk_CustomerTo")
                If Not IsDBNull(SqlDr("Name_Customer")) Then _CustomerToName = SqlDr("Name_Customer")
                If Not IsDBNull(SqlDr("Exim")) Then _Exim = SqlDr("Exim")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Price")) Then _Price = SqlDr("Price")
                If Not IsDBNull(SqlDr("IsNgepok")) Then _IsNgepok = SqlDr("IsNgepok")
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

    Public Function RetrieveTruckingPriceByFkCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomerFrom
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 10).Value = _Size
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingPrice_RetrieveByFkCustomer @FkCustomer, @Size, @FkDestination"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_TruckingPrice")) Then _Code = SqlDr("Code_TruckingPrice")
                If Not IsDBNull(SqlDr("Fk_CustomerFrom")) Then _FkCustomerFrom = SqlDr("Fk_CustomerFrom")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Price")) Then _Price = SqlDr("Price")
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

    Public Function RetrieveTruckingPriceByFkCustFromCustToDestEximSize(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCustomerFrom", SqlDbType.BigInt).Value = _FkCustomerFrom
            SqlCmd.Parameters.Add("@FkCustomerTo", SqlDbType.BigInt).Value = _FkCustomerTo
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.Parameters.Add("@Exim", SqlDbType.VarChar, 6).Value = _Exim
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 10).Value = _Size
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingPrice_RetrieveByFkCustFromCustToDestEximSize @FkCustomerFrom, @FkCustomerTo, @FkDestination, @Exim, @Size"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_TruckingPrice")) Then _Code = SqlDr("Code_TruckingPrice")
                If Not IsDBNull(SqlDr("Fk_CustomerFrom")) Then _FkCustomerFrom = SqlDr("Fk_CustomerFrom")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Price")) Then _Price = SqlDr("Price")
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
    Public Function CreateTruckingPrice(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@Exim", SqlDbType.VarChar, 6).Value = _Exim
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _Price
            SqlCmd.Parameters.Add("@IsNgepok", SqlDbType.Bit).Value = _IsNgepok
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingPrice_Insert @Code, @FkCustomerFrom, @FkDestination, @FkCustomerTo, @Exim, @Size, @Price, @IsNgepok, @Description, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditTruckingPrice(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@Exim", SqlDbType.VarChar, 6).Value = _Exim
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _Price
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.Parameters.Add("@IsNgepok", SqlDbType.Bit).Value = _IsNgepok
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingPrice_Edit @Pk, @Code, @FkCustomerFrom, @FkDestination, @FkCustomerTo, @Exim, @Size, @Price, @IsNgepok, @Description, @PIC, @PICBranch, @PICPosition"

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
    Public Function RemoveTruckingPrice(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "TruckingPrice_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
