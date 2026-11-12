Imports System.Configuration
Imports System.Data.SqlClient
Imports NPOI.SS.UserModel

Public Class MsCustomer

#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _CodeAlias As String
    Dim _Name As String
    Dim _Address As String
    Dim _Phone As String
    Dim _Email As String
    Dim _PICName As String
    Dim _LetterHead As String
    Dim _FkBankInvoice As Int64
    Dim _AccCompanyInvoice As String
    Dim _FkBankDebitNote1 As Int64
    Dim _AccCompanyDebitNote1 As String
    Dim _FkBankDebitNote2 As Int64
    Dim _AccCompanyDebitNote2 As String
    Dim _NPWPNo As String
    Dim _NPWPDoc As String
    Dim _PPh As Boolean

    Dim _PICBy As String
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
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

    Public Property CodeAlias() As String
        Get
            CodeAlias = _CodeAlias
        End Get
        Set(ByVal value As String)
            _CodeAlias = value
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

    Public Property Email() As String
        Get
            Email = _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property

    Public Property PICName() As String
        Get
            PICName = _PICName
        End Get
        Set(ByVal value As String)
            _PICName = value
        End Set
    End Property
    Public Property LetterHead() As String
        Get
            LetterHead = _LetterHead
        End Get
        Set(ByVal value As String)
            _LetterHead = value
        End Set
    End Property
    Public Property FkBankInvoice() As Int64
        Get
            FkBankInvoice = _FkBankInvoice
        End Get
        Set(ByVal value As Int64)
            _FkBankInvoice = value
        End Set
    End Property

    Public Property AccCompanyInvoice() As String
        Get
            AccCompanyInvoice = _AccCompanyInvoice
        End Get
        Set(ByVal value As String)
            _AccCompanyInvoice = value
        End Set
    End Property
    Public Property FkBankDebitNote1() As Int64
        Get
            FkBankDebitNote1 = _FkBankDebitNote1
        End Get
        Set(ByVal value As Int64)
            _FkBankDebitNote1 = value
        End Set
    End Property
    Public Property AccCompanyDebitNote1() As String
        Get
            AccCompanyDebitNote1 = _AccCompanyDebitNote1
        End Get
        Set(ByVal value As String)
            _AccCompanyDebitNote1 = value
        End Set
    End Property
    Public Property FkBankDebitNote2() As Int64
        Get
            FkBankDebitNote2 = _FkBankDebitNote2
        End Get
        Set(ByVal value As Int64)
            _FkBankDebitNote2 = value
        End Set
    End Property
    Public Property AccCompanyDebitNote2() As String
        Get
            AccCompanyDebitNote2 = _AccCompanyDebitNote2
        End Get
        Set(ByVal value As String)
            _AccCompanyDebitNote2 = value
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
    Public Property NPWPDoc() As String
        Get
            NPWPDoc = _NPWPDoc
        End Get
        Set(ByVal value As String)
            _NPWPDoc = value
        End Set
    End Property
    Public Property PPh() As Boolean
        Get
            PPh = _PPh
        End Get
        Set(ByVal value As Boolean)
            _PPh = value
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
    Public Property Result() As String
        Get
            Result = _Result
        End Get
        Set(ByVal value As String)
            _Result = value
        End Set
    End Property
#End Region

#Region "Retrieve"

    Public Function CheckCustomer(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_Check @Name"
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

    Public Function RetrieveCustomer(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_RetrieveAll"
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

    Public Function RetrieveCustomerByPk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Customer")) Then _Code = SqlDr("Code_Customer")
                If Not IsDBNull(SqlDr("Code_Alias")) Then _CodeAlias = SqlDr("Code_Alias")
                If Not IsDBNull(SqlDr("Name_Customer")) Then _Name = SqlDr("Name_Customer")
                If Not IsDBNull(SqlDr("Address_Customer")) Then _Address = SqlDr("Address_Customer")
                If Not IsDBNull(SqlDr("Phone")) Then _Phone = SqlDr("Phone")
                If Not IsDBNull(SqlDr("PIC_Name")) Then _PICName = SqlDr("PIC_Name")
                If Not IsDBNull(SqlDr("Letter_Head")) Then _LetterHead = SqlDr("Letter_Head")

                If Not IsDBNull(SqlDr("Fk_BankInvoice")) Then _FkBankInvoice = SqlDr("Fk_BankInvoice")
                If Not IsDBNull(SqlDr("AccCompanyInvoice")) Then _AccCompanyInvoice = SqlDr("AccCompanyInvoice")

                If Not IsDBNull(SqlDr("Fk_BankDebitNote1")) Then _FkBankDebitNote1 = SqlDr("Fk_BankDebitNote1")
                If Not IsDBNull(SqlDr("AccCompanyDebitNote1")) Then _AccCompanyDebitNote1 = SqlDr("AccCompanyDebitNote1")
                If Not IsDBNull(SqlDr("Fk_BankDebitNote2")) Then _FkBankDebitNote2 = SqlDr("Fk_BankDebitNote2")
                If Not IsDBNull(SqlDr("AccCompanyDebitNote2")) Then _AccCompanyDebitNote2 = SqlDr("AccCompanyDebitNote2")
                If Not IsDBNull(SqlDr("NPWPNo")) Then _NPWPNo = SqlDr("NPWPNo")
                If Not IsDBNull(SqlDr("NPWPDocument")) Then _NPWPDoc = SqlDr("NPWPDocument")
                If Not IsDBNull(SqlDr("PPH")) Then _PPh = SqlDr("PPH")
                If Not IsDBNull(SqlDr("Email")) Then _Email = SqlDr("Email")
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
    Public Function CreateCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@CodeAlias", SqlDbType.VarChar, 10).Value = _CodeAlias
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 15).Value = _Phone
            SqlCmd.Parameters.Add("@PIC_Name", SqlDbType.VarChar, 50).Value = _PICName

            SqlCmd.Parameters.Add("@Letter_Head", SqlDbType.VarChar, 3).Value = _LetterHead
            SqlCmd.Parameters.Add("@Fk_BankInvoice", SqlDbType.BigInt).Value = _FkBankInvoice
            SqlCmd.Parameters.Add("@AccCompanyInvoice", SqlDbType.VarChar, 20).Value = _AccCompanyInvoice
            SqlCmd.Parameters.Add("@Fk_BankDebitNote1", SqlDbType.BigInt).Value = _FkBankDebitNote1
            SqlCmd.Parameters.Add("@AccCompanyDebitNote1", SqlDbType.VarChar, 20).Value = _AccCompanyDebitNote1

            SqlCmd.Parameters.Add("@Fk_BankDebitNote2", SqlDbType.BigInt).Value = _FkBankDebitNote2
            SqlCmd.Parameters.Add("@AccCompanyDebitNote2", SqlDbType.VarChar, 20).Value = _AccCompanyDebitNote2
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 16).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NPWPDocument", SqlDbType.VarChar, 100).Value = _NPWPDoc
            SqlCmd.Parameters.Add("@PPh", SqlDbType.Bit).Value = _PPh
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_Insert @Code, @CodeAlias, @Name, @Address, @Phone, @PIC_Name, @Letter_Head, @Fk_BankInvoice, @AccCompanyInvoice, @Fk_BankDebitNote1, @AccCompanyDebitNote1, @Fk_BankDebitNote2, @AccCompanyDebitNote2, @NPWPNo, @NPWPDocument, @PPh, @Email, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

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
    Public Function EditCustomer(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 15).Value = _Phone

            SqlCmd.Parameters.Add("@PIC_Name", SqlDbType.VarChar, 50).Value = _PICName
            SqlCmd.Parameters.Add("@Letter_Head", SqlDbType.VarChar, 3).Value = _LetterHead
            SqlCmd.Parameters.Add("@Fk_BankInvoice", SqlDbType.BigInt).Value = _FkBankInvoice
            SqlCmd.Parameters.Add("@AccCompanyInvoice", SqlDbType.VarChar, 20).Value = _AccCompanyInvoice
            SqlCmd.Parameters.Add("@Fk_BankDebitNote1", SqlDbType.BigInt).Value = _FkBankDebitNote1
            SqlCmd.Parameters.Add("@AccCompanyDebitNote1", SqlDbType.VarChar, 20).Value = _AccCompanyDebitNote1

            SqlCmd.Parameters.Add("@Fk_BankDebitNote2", SqlDbType.BigInt).Value = _FkBankDebitNote2
            SqlCmd.Parameters.Add("@AccCompanyDebitNote2", SqlDbType.VarChar, 20).Value = _AccCompanyDebitNote2
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 16).Value = _NPWPNo
            SqlCmd.Parameters.Add("@NPWPDocument", SqlDbType.VarChar, 100).Value = _NPWPDoc
            SqlCmd.Parameters.Add("@PPh", SqlDbType.Bit).Value = _PPh
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Customer_Edit @Pk, @Code, @Name, @Address, @Phone, @PIC_Name, @Letter_Head, @Fk_BankInvoice, @AccCompanyInvoice, @Fk_BankDebitNote1, @AccCompanyDebitNote1, @Fk_BankDebitNote2, @AccCompanyDebitNote2, @NPWPNo, @NPWPDocument, @PPh, @Email, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveCustomer(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Customer_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
