Imports System.Data.SqlClient
Imports System.Data.SqlDbType

Public Class MsVendor
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _Type As String
    Dim _FkBank As Int64
    Dim _BankAccountNo As String
    Dim _BankAccountName As String
    Dim _Address As String
    Dim _Phone As String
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
    Public Property Name() As String
        Get
            Name = _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property Address() As String
        Get
            Address = _Address
        End Get
        Set(ByVal value As String)
            _Address = value
        End Set
    End Property
    Public Property Phone() As String
        Get
            Phone = _Phone
        End Get
        Set(ByVal value As String)
            _Phone = value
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

    Public Property FkBank() As Int64
        Get
            FkBank = _FkBank
        End Get
        Set(ByVal value As Int64)
            _FkBank = value
        End Set
    End Property

    Public Property BankAccountNo() As String
        Get
            BankAccountNo = _BankAccountNo
        End Get
        Set(ByVal value As String)
            _BankAccountNo = value
        End Set
    End Property

    Public Property BankAccountName() As String
        Get
            BankAccountName = _BankAccountName
        End Get
        Set(ByVal value As String)
            _BankAccountName = value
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
    Public Function CheckVendor(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _Type
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_Check @Name, @Type"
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

    Public Function RetrieveVendor(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_RetrieveAll"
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
    Public Function RetrieveVendor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Vendor")) Then _Code = SqlDr("Code_Vendor")
                If Not IsDBNull(SqlDr("Name_Vendor")) Then _Name = SqlDr("Name_Vendor")
                If Not IsDBNull(SqlDr("Address")) Then _Address = SqlDr("Address")
                If Not IsDBNull(SqlDr("Type_Vendor")) Then _Type = SqlDr("Type_Vendor")
                If Not IsDBNull(SqlDr("Fk_Bank")) Then _FkBank = SqlDr("Fk_Bank")
                If Not IsDBNull(SqlDr("AccNo")) Then _BankAccountNo = SqlDr("AccNo")
                If Not IsDBNull(SqlDr("AccName")) Then _BankAccountName = SqlDr("AccName")
                If Not IsDBNull(SqlDr("Phone")) Then _Phone = SqlDr("Phone")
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
    Public Function CreateVendor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 20).Value = _Type
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankAccountNo", SqlDbType.VarChar, 20).Value = _BankAccountNo
            SqlCmd.Parameters.Add("@BankAccountName", SqlDbType.VarChar, 50).Value = _BankAccountName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_Insert @Code, @Name, @Type, @FkBank, @BankAccountNo, @BankAccountName, @Address, @Phone, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message

            Return False
        Finally
            SqlConn.Close()
            SqlConn.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function

#End Region

#Region "Edit"
    Public Function EditVendor(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 20).Value = _Type
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankAccountNo", SqlDbType.VarChar, 20).Value = _BankAccountNo
            SqlCmd.Parameters.Add("@BankAccountName", SqlDbType.VarChar, 50).Value = _BankAccountName
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vendor_Edit @Pk, @Code, @Name, @Type, @FkBank, @BankAccountNo, @BankAccountName, @Address, @Phone, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
            SqlConn.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveVendor(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Vendor_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
