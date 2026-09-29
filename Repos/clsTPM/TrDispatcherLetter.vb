Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrDispatcherLetter
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _DateDispatcherLetter As DateTime
    Dim _Subject As String
    Dim _Garage As String
    Dim _FkDepo As Int64
    Dim _Reason As String
    Dim _NomorBL As String
    Dim _FkCustomer As Int64
    Dim _Price As Decimal
    Dim _AccountNo As String
    Dim _AccountName As String
    Dim _FkBank As String
    Dim _Email As String
    Dim _Applicant As Int64
    Dim _RefundDate As String
    Dim _NameofPrincipal As String
    Dim _CompanyNameofPrincipal As String
    Dim _AddressofPrincipal As String
    Dim _Name As String
    Dim _Address As String
    Dim _FkVehicle As Int64
    Dim _Status As String
    Dim _Description As String

    Dim _dtDetail As DataTable
    Dim _FkDispatcherLetter As Int64
    Dim _ContainerNo As String
    Dim _Size As String

    Dim _StartDate As DateTime
    Dim _FinishDate As DateTime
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

    Public Property DateDispatcherLetter() As DateTime
        Get
            DateDispatcherLetter = _DateDispatcherLetter
        End Get
        Set(ByVal value As DateTime)
            _DateDispatcherLetter = value
        End Set
    End Property

    Public Property Subject() As String
        Get
            Subject = _Subject
        End Get
        Set(ByVal value As String)
            _Subject = value
        End Set
    End Property
    Public Property Garage() As String
        Get
            Garage = _Garage
        End Get
        Set(ByVal value As String)
            _Garage = value
        End Set
    End Property
    Public Property FkDepo() As Int64
        Get
            FkDepo = _FkDepo
        End Get
        Set(ByVal value As Int64)
            _FkDepo = value
        End Set
    End Property

    Public Property Reason() As String
        Get
            Reason = _Reason
        End Get
        Set(ByVal value As String)
            _Reason = value
        End Set
    End Property
    Public Property NomorBL() As String
        Get
            NomorBL = _NomorBL
        End Get
        Set(ByVal value As String)
            _NomorBL = value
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
    Public Property Price() As Decimal
        Get
            Price = _Price
        End Get
        Set(ByVal value As Decimal)
            _Price = value
        End Set
    End Property
    Public Property AccountNo() As String
        Get
            AccountNo = _AccountNo
        End Get
        Set(ByVal value As String)
            _AccountNo = value
        End Set
    End Property
    Public Property AccountName() As String
        Get
            AccountName = _AccountName
        End Get
        Set(ByVal value As String)
            _AccountName = value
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
    Public Property Email() As String
        Get
            Email = _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property
    Public Property Applicant() As Int64
        Get
            Applicant = _Applicant
        End Get
        Set(ByVal value As Int64)
            _Applicant = value
        End Set
    End Property
    Public Property RefundDate() As DateTime
        Get
            RefundDate = _RefundDate
        End Get
        Set(ByVal value As DateTime)
            _RefundDate = value
        End Set
    End Property
    Public Property NameofPrincipal() As String
        Get
            NameofPrincipal = _NameofPrincipal
        End Get
        Set(ByVal value As String)
            _NameofPrincipal = value
        End Set
    End Property
    Public Property CompanyNameofPrincipal() As String
        Get
            CompanyNameofPrincipal = _CompanyNameofPrincipal
        End Get
        Set(ByVal value As String)
            _CompanyNameofPrincipal = value
        End Set
    End Property
    Public Property AddressofPrincipal() As String
        Get
            AddressofPrincipal = _AddressofPrincipal
        End Get
        Set(ByVal value As String)
            _AddressofPrincipal = value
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
    Public Property FkVehicle() As Int64
        Get
            FkVehicle = _FkVehicle
        End Get
        Set(ByVal value As Int64)
            _FkVehicle = value
        End Set
    End Property
    Public Property Status() As String
        Get
            Status = _Status
        End Get
        Set(ByVal value As String)
            _Status = value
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
    Public Property StartDate() As DateTime
        Get
            StartDate = _StartDate
        End Get
        Set(ByVal value As DateTime)
            _StartDate = value
        End Set
    End Property
    Public Property FinishDate() As DateTime
        Get
            FinishDate = _FinishDate
        End Get
        Set(ByVal value As DateTime)
            _FinishDate = value
        End Set
    End Property
    Public Property dtDetail() As DataTable
        Get
            dtDetail = _dtDetail
        End Get
        Set(ByVal value As DataTable)
            _dtDetail = value
        End Set
    End Property

    Public Property FkDispatcherLetter() As Int64
        Get
            FkDispatcherLetter = _FkDispatcherLetter
        End Get
        Set(ByVal value As Int64)
            _FkDispatcherLetter = value
        End Set
    End Property
    Public Property ContainerNo() As String
        Get
            ContainerNo = _ContainerNo
        End Get
        Set(ByVal value As String)
            _ContainerNo = value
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
    Public Function RetrieveDispatcherLetter(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DispatcherLetter_RetrieveAll @StartDate, @FinishDate"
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

    Public Function RetrieveDispatcherLetter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DispatcherLetter_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_DispatcherLetter")) Then _Code = SqlDr("Code_DispatcherLetter")
                If Not IsDBNull(SqlDr("Date_DispatcherLetter")) Then _DateDispatcherLetter = SqlDr("Date_DispatcherLetter")
                If Not IsDBNull(SqlDr("Subject")) Then _Subject = SqlDr("Subject")
                If Not IsDBNull(SqlDr("Garage")) Then _Garage = SqlDr("Garage")
                If Not IsDBNull(SqlDr("Fk_Depo")) Then _FkDepo = SqlDr("Fk_Depo")
                If Not IsDBNull(SqlDr("Reason")) Then _Reason = SqlDr("Reason")
                If Not IsDBNull(SqlDr("NomorBL")) Then _NomorBL = SqlDr("NomorBL")
                If Not IsDBNull(SqlDr("Fk_Customer")) Then _FkCustomer = SqlDr("Fk_Customer")
                If Not IsDBNull(SqlDr("Price")) Then _Price = SqlDr("Price")

                If Not IsDBNull(SqlDr("AccountNo")) Then _AccountNo = SqlDr("AccountNo")
                If Not IsDBNull(SqlDr("AccountName")) Then _AccountName = SqlDr("AccountName")
                If Not IsDBNull(SqlDr("Fk_Bank")) Then _FkBank = SqlDr("Fk_Bank")
                If Not IsDBNull(SqlDr("Email")) Then _Email = SqlDr("Email")
                If Not IsDBNull(SqlDr("Applicant")) Then _Applicant = SqlDr("Applicant")
                If Not IsDBNull(SqlDr("RefundDate")) Then _RefundDate = SqlDr("RefundDate")
                If Not IsDBNull(SqlDr("NameofPrincipal")) Then _NameofPrincipal = SqlDr("NameofPrincipal")
                If Not IsDBNull(SqlDr("CompanyNameofPrincipal")) Then _CompanyNameofPrincipal = SqlDr("CompanyNameofPrincipal")

                If Not IsDBNull(SqlDr("AddressofPrincipal")) Then _AddressofPrincipal = SqlDr("AddressofPrincipal")
                If Not IsDBNull(SqlDr("Name")) Then _Name = SqlDr("Name")
                If Not IsDBNull(SqlDr("Address")) Then _Address = SqlDr("Address")
                If Not IsDBNull(SqlDr("Fk_Vehicle")) Then _FkVehicle = SqlDr("Fk_Vehicle")
                If Not IsDBNull(SqlDr("Status")) Then _Status = SqlDr("Status")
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
    Public Function RetrieveDispatcherLetterDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@fkDispatcherLetter", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DispatcherLetterDetail_RetrieveByFk @fkDispatcherLetter"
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

#End Region

#Region "Insert"
    Public Function CreateDispatcherLetter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateDispatcherLetter
            SqlCmd.Parameters.Add("@Subject", SqlDbType.VarChar, 25).Value = _Subject
            SqlCmd.Parameters.Add("@Garage", SqlDbType.VarChar, 5).Value = _Garage
            SqlCmd.Parameters.Add("@FkDepo", SqlDbType.Int).Value = _FkDepo

            SqlCmd.Parameters.Add("@Reason", SqlDbType.VarChar, 250).Value = _Reason
            SqlCmd.Parameters.Add("@NomorBL", SqlDbType.VarChar, 50).Value = _NomorBL
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.Int).Value = _FkCustomer
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _Price
            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 50).Value = _AccountName

            SqlCmd.Parameters.Add("@FkBank", SqlDbType.Int).Value = _FkBank
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@Applicant", SqlDbType.Int).Value = _Applicant
            SqlCmd.Parameters.Add("@RefundDate", SqlDbType.DateTime).Value = _RefundDate
            SqlCmd.Parameters.Add("@NameofPrincipal", SqlDbType.VarChar, 50).Value = _NameofPrincipal


            SqlCmd.Parameters.Add("@CompanyNameofPrincipal", SqlDbType.VarChar, 50).Value = _CompanyNameofPrincipal
            SqlCmd.Parameters.Add("@AddressofPrincipal", SqlDbType.VarChar, 250).Value = _AddressofPrincipal
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.Int).Value = _FkVehicle
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DispatcherLetter_Insert @Code, @Date, @Subject, @Garage, @FkDepo, @Reason, @NomorBL, @FkCustomer, @Price, @AccountNo, @AccountName, @FkBank, @Email, @Applicant, @RefundDate, @NameofPrincipal, @CompanyNameofPrincipal, @AddressofPrincipal, @Name, @Address, @FkVehicle, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Container_No").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkDispatcherLetter", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _dtDetail.Rows(i).Item("Container_No").ToString
                        SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 6).Value = _dtDetail.Rows(i).Item("Size").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "DispatcherLetterDetail_Insert @FkDispatcherLetter, @ContainerNo, @Size"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            End If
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
    Public Function EditDispatcherLetter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateDispatcherLetter
            SqlCmd.Parameters.Add("@Subject", SqlDbType.VarChar, 25).Value = _Subject
            SqlCmd.Parameters.Add("@Garage", SqlDbType.VarChar, 5).Value = _Garage
            SqlCmd.Parameters.Add("@FkDepo", SqlDbType.Int).Value = _FkDepo

            SqlCmd.Parameters.Add("@Reason", SqlDbType.VarChar, 250).Value = _Reason
            SqlCmd.Parameters.Add("@NomorBL", SqlDbType.VarChar, 50).Value = _NomorBL
            SqlCmd.Parameters.Add("@FkCustomer", SqlDbType.Int).Value = _FkCustomer
            SqlCmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = _Price
            SqlCmd.Parameters.Add("@AccountNo", SqlDbType.VarChar, 50).Value = _AccountNo
            SqlCmd.Parameters.Add("@AccountName", SqlDbType.VarChar, 50).Value = _AccountName

            SqlCmd.Parameters.Add("@FkBank", SqlDbType.Int).Value = _FkBank
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = _Email
            SqlCmd.Parameters.Add("@Applicant", SqlDbType.Int).Value = _Applicant
            If _RefundDate.ToString("yyyy-MM-dd") = "0001-01-01" Then
                SqlCmd.Parameters.Add("@ETAShip", SqlDbType.DateTime2).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@ETAShip", SqlDbType.DateTime).Value = _RefundDate
            End If
            SqlCmd.Parameters.Add("@NameofPrincipal", SqlDbType.VarChar, 50).Value = _NameofPrincipal

            SqlCmd.Parameters.Add("@CompanyNameofPrincipal", SqlDbType.VarChar, 50).Value = _CompanyNameofPrincipal
            SqlCmd.Parameters.Add("@AddressofPrincipal", SqlDbType.VarChar, 250).Value = _AddressofPrincipal
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = _Name
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 250).Value = _Address
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.Int).Value = _FkVehicle
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "DispatcherLetter_Edit @Pk, @Date, @Subject, @Garage, @FkDepo, @Reason, @NomorBL, @FkCustomer, @Price, @AccountNo, @AccountName, @FkBank, @Email, @Applicant, @RefundDate, @NameofPrincipal, @CompanyNameofPrincipal, @AddressofPrincipal, @Name, @Address, @FkVehicle, @Description, @PIC, @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Container_No").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkDispatcherLetter", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _dtDetail.Rows(i).Item("Container_No").ToString
                    SqlCmd.Parameters.Add("@Size", SqlDbType.VarChar, 6).Value = _dtDetail.Rows(i).Item("Size").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "DispatcherLetterDetail_Insert @FkDispatcherLetter, @ContainerNo, @Size"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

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
    Public Function RemoveDispatcherLetter(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "DispatcherLetter_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
