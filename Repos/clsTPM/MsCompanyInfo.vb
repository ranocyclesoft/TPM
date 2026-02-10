Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsCompanyInfo

#Region "Variable"

    Dim _Pk As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _Address As String
    Dim _CodeZip As String
    Dim _Phone As String
    Dim _Email As String
    Dim _FkBranch As Int64
    Dim _FkBank As Int64
    Dim _AccNo As String
    Dim _NPWPNo As String
    Dim _NPWPDate As DateTime
    Dim _NPWPSigning As String
    Dim _COACode As String
    Dim _PICBy As String
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _isActive As Boolean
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

    Public Property CodeZip() As String
        Get
            CodeZip = _CodeZip
        End Get
        Set(ByVal value As String)
            _CodeZip = value
        End Set
    End Property

    Public Property Phone() As Int64
        Get
            Phone = _Phone
        End Get
        Set(ByVal value As Int64)
            _Phone = value
        End Set
    End Property

    Public Property Email() As String
        Get
            Email = _Email
        End Get
        Set(ByVal value As String)
            _Email = value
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
    Public Property FkBank() As Int64
        Get
            FkBank = _FkBank
        End Get
        Set(ByVal value As Int64)
            _FkBank = value
        End Set
    End Property

    Public Property Accno() As String
        Get
            Accno = _AccNo
        End Get
        Set(ByVal value As String)
            _AccNo = value
        End Set
    End Property

    Public Property NPWPNo() As String
        Get
            NPWPNo = _NPWPNo
        End Get
        Set(ByVal value As String)
            _NPWPNo = value
        End Set
    End Property

    Public Property NPWPDate() As DateTime
        Get
            NPWPDate = _NPWPDate
        End Get
        Set(ByVal value As DateTime)
            _NPWPDate = value
        End Set
    End Property

    Public Property COACode() As String
        Get
            COACode = _COACode
        End Get
        Set(ByVal value As String)
            _COACode = value
        End Set
    End Property
    Public Property NPWPSigning() As String
        Get
            NPWPSigning = _NPWPSigning
        End Get
        Set(ByVal value As String)
            _NPWPSigning = value
        End Set
    End Property
    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property
    Public Property PICBy() As String
        Get
            PICBy = _PICBy
        End Get
        Set(ByVal value As String)
            _PICBy = value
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
#End Region

#Region "Retrieve"
    Public Function CheckCompanyInfo(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CompanyInfo_Check @Name"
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

    Public Function RetrieveCompanyInfo(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CompanyInfo_RetrieveAll"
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
    Public Function RetrieveCompanyInfoByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CompanyInfo_RetrievebyPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_CompanyProfile")) Then _Pk = SqlDr("Pk_CompanyProfile")
                If Not IsDBNull(SqlDr("Code_Company")) Then _Code = SqlDr("Code_Company")
                If Not IsDBNull(SqlDr("Name_Company")) Then _Name = SqlDr("Name_Company")
                If Not IsDBNull(SqlDr("Address")) Then _Address = SqlDr("Address")
                If Not IsDBNull(SqlDr("Code_Zip")) Then _CodeZip = SqlDr("Code_Zip")
                If Not IsDBNull(SqlDr("Phone")) Then _Phone = SqlDr("Phone")
                If Not IsDBNull(SqlDr("Email")) Then _Email = SqlDr("Email")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")
                If Not IsDBNull(SqlDr("Fk_Bank")) Then _FkBank = SqlDr("Fk_Bank")
                If Not IsDBNull(SqlDr("Acc_No")) Then _AccNo = SqlDr("Acc_No")
                If Not IsDBNull(SqlDr("NPWP_No")) Then _NPWPNo = SqlDr("NPWP_No")
                If Not IsDBNull(SqlDr("NPWP_Date")) Then _NPWPDate = SqlDr("NPWP_Date")
                If Not IsDBNull(SqlDr("NPWP_Signing")) Then _NPWPSigning = SqlDr("NPWP_Signing")
                If Not IsDBNull(SqlDr("COA_Code")) Then _COACode = SqlDr("COA_Code")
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
    Public Function CreateCompanyInfo(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 5).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Addess", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@CodeZip", SqlDbType.VarChar, 5).Value = _CodeZip
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 15).Value = _Phone
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 20).Value = _AccNo
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 16).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.DateTime).Value = _NPWPDate
            SqlCmd.Parameters.Add("@NPWPSigning", SqlDbType.VarChar, 50).Value = _NPWPSigning
            SqlCmd.Parameters.Add("@CodeCOA", SqlDbType.VarChar, 10).Value = _COACode
            SqlCmd.Parameters.Add("@PICBy", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CompanyInfo_Insert @Code, @Name, @Addess, @CodeZip, @Phone, @Email, @FkBranch, @FkBank, @AccNo, @NPWPNo, @NPWPDate, @NPWPSigning, @CodeCOA, @PICBy, @PICBranch, @PICPosition"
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

#Region "Edit"
    Public Function EditCompanyInfo(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 5).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Addess", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@CodeZip", SqlDbType.VarChar, 5).Value = _CodeZip
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 15).Value = _Phone
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@FkBranch", SqlDbType.BigInt).Value = _FkBranch
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@AccNo", SqlDbType.VarChar, 20).Value = _AccNo
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 16).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.DateTime).Value = _NPWPDate
            SqlCmd.Parameters.Add("@NPWPSigning", SqlDbType.VarChar, 50).Value = _NPWPSigning
            SqlCmd.Parameters.Add("@CodeCOA", SqlDbType.VarChar, 10).Value = _COACode
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CompanyInfo_Edit @Pk, @Code, @Name, @Addess, @CodeZip, @Phone, @Email, @FkBranch, @FkBank, @AccNo, @NPWPNo, @NPWPDate, @NPWPSigning, @CodeCOA, @PIC, @PICBranch, @PICPosition"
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

#Region "Delete"
    Public Function RemoveCompanyInfo(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "CompanyInfo_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
End Class
