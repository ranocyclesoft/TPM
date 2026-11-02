Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsTruckingEMKLPrice
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _FkCustomer As Int64
    Dim _FkDestination
    Dim _Size As String
    Dim _Type As String
    Dim _Price As Decimal
    Dim _NextPrice As Decimal
    Dim _MinTonase As Int64
    Dim _MinVolume As Int64
    Dim _Uom As String
    Dim _Range As Int64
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

    Public Property FkCustomer() As Int64
        Get
            FkCustomer = _FkCustomer
        End Get
        Set(ByVal value As Int64)
            _FkCustomer = value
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
    Public Property Price() As Decimal
        Get
            Price = _Price
        End Get
        Set(ByVal value As Decimal)
            _Price = value
        End Set
    End Property
    Public Property NextPrice() As Decimal
        Get
            NextPrice = _NextPrice
        End Get
        Set(ByVal value As Decimal)
            _NextPrice = value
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
    Public Property Type() As String
        Get
            Type = _Type
        End Get
        Set(ByVal value As String)
            _Type = value
        End Set
    End Property
    Public Property MinTonase() As Decimal
        Get
            MinTonase = _MinTonase
        End Get
        Set(ByVal value As Decimal)
            _MinTonase = value
        End Set
    End Property
    Public Property MinVolume() As Int64
        Get
            MinVolume = _MinVolume
        End Get
        Set(ByVal value As Int64)
            _MinVolume = value
        End Set
    End Property
    Public Property Uom() As String
        Get
            Uom = _Uom
        End Get
        Set(ByVal value As String)
            _Uom = value
        End Set
    End Property
    Public Property Range() As Int64
        Get
            Range = _Range
        End Get
        Set(ByVal value As Int64)
            _Range = value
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
    Public Function CheckTruckingEMKLPrice(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 25).Value = _Size
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingEMKLPrice_Check @FkCustomer, @Size, @Type"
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

    Public Function RetrieveTruckingEMKLPrice(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingEMKLPrice_RetrieveAll"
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

    Public Function RetrieveTruckingEMKLPriceDestination(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingEMKLPriceDestinationRetreieve @FkCustomer"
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


    Public Function RetrieveTruckingEMKLPrice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingEMKLPrice_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_TruckingEMKLPrice")) Then _Code = SqlDr("Code_TruckingEMKLPrice")
                If Not IsDBNull(SqlDr("Fk_Customer")) Then _FkCustomer = SqlDr("Fk_Customer")
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _FkDestination = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Type")) Then _Type = SqlDr("Type")
                If Not IsDBNull(SqlDr("Price")) Then _Price = SqlDr("Price")
                If Not IsDBNull(SqlDr("Next_Price")) Then _NextPrice = SqlDr("Next_Price")

                If Not IsDBNull(SqlDr("MinTonase")) Then _MinTonase = SqlDr("MinTonase")
                If Not IsDBNull(SqlDr("MinVolume")) Then _MinVolume = SqlDr("MinVolume")
                If Not IsDBNull(SqlDr("Uom")) Then _Uom = SqlDr("Uom")
                If Not IsDBNull(SqlDr("Range")) Then _Range = SqlDr("Range")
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

    Public Function RetrieveTruckingEMKLPriceByFkCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 10).Value = _Size
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 25).Value = _Type
            SqlCmd.Parameters.Add("@Uom", SqlDbType.VarChar, 5).Value = _Uom
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingEMKLPrice_RetrieveByFkCustomer @FkCustomer, @Size, @FkDestination, @Type, @Uom"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_TruckingEMKLPrice")) Then _Code = SqlDr("Code_TruckingEMKLPrice")
                If Not IsDBNull(SqlDr("Fk_Customer")) Then _FkCustomer = SqlDr("Fk_Customer")
                If Not IsDBNull(SqlDr("Fk_Destination")) Then _FkDestination = SqlDr("Fk_Destination")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Type")) Then _Type = SqlDr("Type")
                If Not IsDBNull(SqlDr("Price")) Then _Price = SqlDr("Price")
                If Not IsDBNull(SqlDr("Next_Price")) Then _NextPrice = SqlDr("Next_Price")
                If Not IsDBNull(SqlDr("MinTonase")) Then _MinTonase = SqlDr("MinTonase")
                If Not IsDBNull(SqlDr("MinVolume")) Then _MinVolume = SqlDr("MinVolume")
                If Not IsDBNull(SqlDr("Uom")) Then _Uom = SqlDr("Uom")
                If Not IsDBNull(SqlDr("Range")) Then _Range = SqlDr("Range")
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
    Public Function CreateTruckingEMKLPrice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 25).Value = _Type

            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _Price
            SqlCmd.Parameters.Add("@NexPrice", SqlDbType.Decimal).Value = _NextPrice
            SqlCmd.Parameters.Add("@MinTonase", SqlDbType.Int).Value = _MinTonase
            SqlCmd.Parameters.Add("@MinVolume", SqlDbType.Int).Value = _MinVolume
            SqlCmd.Parameters.Add("@Uom", SqlDbType.VarChar, 5).Value = _Uom
            SqlCmd.Parameters.Add("@Range", SqlDbType.Int).Value = _Range
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingEMKLPrice_Insert @Code, @FkCustomer, @FkDestination, @Size, @type, @Price, @NexPrice, @MinTonase, @MinVolume, @Uom, @Range, @Description, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditTruckingEMKLPrice(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.Parameters.Add("@FkDestination", SqlDbType.BigInt).Value = _FkDestination
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 25).Value = _Type
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _Price
            SqlCmd.Parameters.Add("@NextPrice", SqlDbType.Decimal).Value = _NextPrice
            SqlCmd.Parameters.Add("@MinTonase", SqlDbType.Int).Value = _MinTonase
            SqlCmd.Parameters.Add("@MinVolume", SqlDbType.Int).Value = _MinVolume
            SqlCmd.Parameters.Add("@Uom", SqlDbType.VarChar, 5).Value = _Uom
            SqlCmd.Parameters.Add("@Range", SqlDbType.Int).Value = _Range
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TruckingEMKLPrice_Edit @Pk, @Code, @FkCustomer, @FkDestination, @Size, @type, @Price, @NextPrice, @MinTonase, @MinVolume, @Uom, @Range, @Description, @PIC, @PICBranch, @PICPosition"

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
    Public Function RemoveTruckingEMKLPrice(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "TruckingEMKLPrice_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
