Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsCustomEMKLPrice
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _FkCustomer As Int64
    Dim _Size As String
    Dim _CustomFirst As Decimal
    Dim _CustomNext As Decimal

    Dim _LCLFirst As Decimal
    Dim _LCLTo As Decimal
    Dim _MinTonase As Int16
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
    Public Property CustomFirst() As Decimal
        Get
            CustomFirst = _CustomFirst
        End Get
        Set(ByVal value As Decimal)
            _CustomFirst = value
        End Set
    End Property
    Public Property CustomNext() As Decimal
        Get
            CustomNext = _CustomNext
        End Get
        Set(ByVal value As Decimal)
            _CustomNext = value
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
    Public Property MinTonase() As Int16
        Get
            MinTonase = _MinTonase
        End Get
        Set(ByVal value As Int16)
            _MinTonase = value
        End Set
    End Property
    Public Property LCLFirst() As Decimal
        Get
            LCLFirst = _LCLFirst
        End Get
        Set(ByVal value As Decimal)
            _LCLFirst = value
        End Set
    End Property
    Public Property LCLTo() As Decimal
        Get
            LCLTo = _LCLTo
        End Get
        Set(ByVal value As Decimal)
            _LCLTo = value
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
    Public Function CheckCustomEMKL(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomEMKL_Check @FkCustomer, @Size"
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

    Public Function RetrieveCustomEMKL(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomEMKL_RetrieveAll"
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
    Public Function RetrieveCustomEMKL(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomEMKL_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_CustomEMKL")) Then _Code = SqlDr("Code_CustomEMKL")
                If Not IsDBNull(SqlDr("Fk_Customer")) Then _FkCustomer = SqlDr("Fk_Customer")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Custom_First")) Then _CustomFirst = SqlDr("Custom_First")
                If Not IsDBNull(SqlDr("Custom_Next")) Then _CustomNext = SqlDr("Custom_Next")

                If Not IsDBNull(SqlDr("LCL_First")) Then _LCLFirst = SqlDr("LCL_First")
                If Not IsDBNull(SqlDr("LCL_To")) Then _LCLTo = SqlDr("LCL_to")
                If Not IsDBNull(SqlDr("MinTonase")) Then _MinTonase = SqlDr("MinTonase")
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
    Public Function RetrieveCustomEMKLByFkCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 10).Value = _Size
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomEMKL_RetrieveByFkCustomer @FkCustomer, @Size"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_CustomEMKL")) Then _Code = SqlDr("Code_CustomEMKL")
                If Not IsDBNull(SqlDr("Fk_Customer")) Then _FkCustomer = SqlDr("Fk_Customer")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
                If Not IsDBNull(SqlDr("Custom_First")) Then _CustomFirst = SqlDr("Custom_First")
                If Not IsDBNull(SqlDr("Custom_Next")) Then _CustomNext = SqlDr("Custom_Next")

                If Not IsDBNull(SqlDr("LCL_First")) Then _LCLFirst = SqlDr("LCL_First")
                If Not IsDBNull(SqlDr("LCL_To")) Then _LCLTo = SqlDr("LCL_to")
                If Not IsDBNull(SqlDr("MinTonase")) Then _MinTonase = SqlDr("MinTonase")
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
    Public Function CreateCustomEMKL(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.BigInt).Value = _FkCustomer
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size

            SqlCmd.Parameters.Add("@CustomFirst", SqlDbType.Decimal).Value = _CustomFirst
            SqlCmd.Parameters.Add("@CustomNext", SqlDbType.Decimal).Value = _CustomNext
            SqlCmd.Parameters.Add("@LCLFirst", SqlDbType.Decimal).Value = _LCLFirst
            SqlCmd.Parameters.Add("@LCLTo", SqlDbType.Decimal).Value = _LCLTo
            SqlCmd.Parameters.Add("@MinTonase", SqlDbType.Decimal).Value = _MinTonase
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomEMKL_Insert @Code, @FkCustomer, @Size, @CustomFirst, @CustomNext, @LCLFirst, @LCLTo, @MinTonase, @Description, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditCustomEMKL(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 3).Value = _Size

            SqlCmd.Parameters.Add("@CustomFirst", SqlDbType.Decimal).Value = _CustomFirst
            SqlCmd.Parameters.Add("@CustomNext", SqlDbType.Decimal).Value = _CustomNext
            SqlCmd.Parameters.Add("@LCLFirst", SqlDbType.Decimal).Value = _LCLFirst
            SqlCmd.Parameters.Add("@LCLTo", SqlDbType.Decimal).Value = _LCLTo
            SqlCmd.Parameters.Add("@MinTonase", SqlDbType.Decimal).Value = _MinTonase
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CustomEMKL_Edit @Pk, @Code, @FkCustomer, @Size, @CustomFirst, @CustomNext, @LCLFirst, @LCLTo, @MinTonase, @Description, @PIC, @PICBranch, @PICPosition"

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
    Public Function RemoveCustomEMKL(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CustomEMKL_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
