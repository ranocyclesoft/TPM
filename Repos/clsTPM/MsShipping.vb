Imports System.Data.SqlClient
Imports System.Data.SqlDbType

Public Class MsShipping
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _Name As String
    Dim _Address As String
    Dim _Village As String
    Dim _SubDistrict As String
    Dim _City As String
    Dim _ZipCode As String
    Dim _Phone As String
    Dim _Fax As String
    Dim _Reference As String
    Dim _Website As String
    Dim _Description As String
    Dim _FkBank As Int64
    Dim _BankAccountNo As String
    Dim _BankAccountName As String
    Dim _BankBranch As String
    Dim _NPWPNo As String
    Dim _NPWPDate As String
    Dim _NPWPAddress As String
    Dim _isBlackList As Boolean
    Dim _dtContact As DataTable
    Dim _dtScore As DataTable
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _strSearch2 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _Result As Integer
    Dim _DateScore As DateTime
    Dim _Score As Integer
    Dim _CodeBank As String
    Dim _NameBank As String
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

    Public Property Village() As String
        Get
            Village = _Village
        End Get
        Set(ByVal value As String)
            _Village = value
        End Set
    End Property

    Public Property SubDistrict() As String
        Get
            SubDistrict = _SubDistrict
        End Get
        Set(ByVal value As String)
            _SubDistrict = value
        End Set
    End Property

    Public Property City() As String
        Get
            City = _City
        End Get
        Set(ByVal value As String)
            _City = value
        End Set
    End Property

    Public Property ZipCode() As String
        Get
            ZipCode = _ZipCode
        End Get
        Set(ByVal value As String)
            _ZipCode = value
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

    Public Property Fax() As String
        Get
            Fax = _Fax
        End Get
        Set(ByVal value As String)
            _Fax = value
        End Set
    End Property

    Public Property Reference() As String
        Get
            Reference = _Reference
        End Get
        Set(ByVal value As String)
            _Reference = value
        End Set
    End Property

    Public Property Website() As String
        Get
            Website = _Website
        End Get
        Set(ByVal value As String)
            _Website = value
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

    Public Property BankBranch() As String
        Get
            BankBranch = _BankBranch
        End Get
        Set(ByVal value As String)
            _BankBranch = value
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

    Public Property NPWPDate() As String
        Get
            NPWPDate = _NPWPDate
        End Get
        Set(ByVal value As String)
            _NPWPDate = value
        End Set
    End Property

    Public Property NPWPAddress() As String
        Get
            NPWPAddress = _NPWPAddress
        End Get
        Set(ByVal value As String)
            _NPWPAddress = value
        End Set
    End Property

    Public Property isBlackList() As Boolean
        Get
            isBlackList = _isBlackList
        End Get
        Set(ByVal value As Boolean)
            _isBlackList = value
        End Set
    End Property

    Public Property dtContact() As DataTable
        Get
            dtContact = _dtContact
        End Get
        Set(ByVal value As DataTable)
            _dtContact = value
        End Set
    End Property

    Public Property dtScore() As DataTable
        Get
            dtScore = _dtScore
        End Get
        Set(ByVal value As DataTable)
            _dtScore = value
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

    Public Property SearchCount() As Integer
        Get
            SearchCount = _SearchCount
        End Get
        Set(ByVal value As Integer)
            _SearchCount = value
        End Set
    End Property

    Public Property strSearch1() As String
        Get
            strSearch1 = _strSearch1
        End Get
        Set(ByVal value As String)
            _strSearch1 = value
        End Set
    End Property

    Public Property strSearch2() As String
        Get
            strSearch2 = _strSearch2
        End Get
        Set(ByVal value As String)
            _strSearch2 = value
        End Set
    End Property

    Public Property SearchTerm() As String
        Get
            SearchTerm = _SearchTerm
        End Get
        Set(ByVal value As String)
            _SearchTerm = value
        End Set
    End Property

    Public Property CurrentPage() As Integer
        Get
            CurrentPage = _CurrentPage
        End Get
        Set(ByVal value As Integer)
            _CurrentPage = value
        End Set
    End Property

    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property

    Public Property DateScore() As DateTime
        Get
            DateScore = _DateScore
        End Get
        Set(ByVal value As DateTime)
            _DateScore = value
        End Set
    End Property

    Public Property Score() As Integer
        Get
            Score = _Score
        End Get
        Set(ByVal value As Integer)
            _Score = value
        End Set
    End Property

    Public Property CodeBank() As String
        Get
            CodeBank = _CodeBank
        End Get
        Set(ByVal value As String)
            _CodeBank = value
        End Set
    End Property

    Public Property NameBank() As String
        Get
            NameBank = _NameBank
        End Get
        Set(ByVal value As String)
            _NameBank = value
        End Set
    End Property

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property
#End Region

#Region "Retrieve"
    Public Function CheckShipping(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shipping_Check @Code"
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

    Public Function RetrieveShipping(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shipping_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveShipping(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shipping_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Shipping")) Then _Code = SqlDr("Code_Shipping")
                If Not IsDBNull(SqlDr("Name_Shipping")) Then _Name = SqlDr("Name_Shipping")
                If Not IsDBNull(SqlDr("Address_Shipping")) Then _Address = SqlDr("Address_Shipping")
                If Not IsDBNull(SqlDr("Village_Shipping")) Then _Village = SqlDr("Village_Shipping")
                If Not IsDBNull(SqlDr("SubDistrict_Shipping")) Then _SubDistrict = SqlDr("SubDistrict_Shipping")
                If Not IsDBNull(SqlDr("City_Shipping")) Then _City = SqlDr("City_Shipping")
                If Not IsDBNull(SqlDr("ZipCode_Shipping")) Then _ZipCode = SqlDr("ZipCode_Shipping")
                If Not IsDBNull(SqlDr("Phone_Shipping")) Then _Phone = SqlDr("Phone_Shipping")
                If Not IsDBNull(SqlDr("Fax_Shipping")) Then _Fax = SqlDr("Fax_Shipping")
                If Not IsDBNull(SqlDr("Reference_Shipping")) Then _Reference = SqlDr("Reference_Shipping")
                If Not IsDBNull(SqlDr("Website_Shipping")) Then _Website = SqlDr("Website_Shipping")
                If Not IsDBNull(SqlDr("Description_Shipping")) Then _Description = SqlDr("Description_Shipping")
                If Not IsDBNull(SqlDr("isBlackList")) Then _isBlackList = SqlDr("isBlackList")
                If Not IsDBNull(SqlDr("Fk_Bank")) Then _FkBank = SqlDr("Fk_Bank")
                If Not IsDBNull(SqlDr("BankAccountNo_Shipping")) Then _BankAccountNo = SqlDr("BankAccountNo_Shipping")
                If Not IsDBNull(SqlDr("BankAccountName_Shipping")) Then _BankAccountName = SqlDr("BankAccountName_Shipping")
                If Not IsDBNull(SqlDr("BankBranch_Shipping")) Then _BankBranch = SqlDr("BankBranch_Shipping")
                If Not IsDBNull(SqlDr("NPWPNo_Shipping")) Then _NPWPNo = SqlDr("NPWPNo_Shipping")
                If Not IsDBNull(SqlDr("NPWPDate_Shipping")) Then _NPWPDate = SqlDr("NPWPDate_Shipping")
                If Not IsDBNull(SqlDr("NPWPAddress_Shipping")) Then _NPWPAddress = SqlDr("NPWPAddress_Shipping")
                If Not IsDBNull(SqlDr("Code_Bank")) Then _CodeBank = SqlDr("Code_Bank")
                If Not IsDBNull(SqlDr("Name_Bank")) Then _NameBank = SqlDr("Name_Bank")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveShippingDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shipping_RetrieveByPk @Pk"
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

    Public Function RetrieveShippingSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _strSearch2
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shipping_RetrieveBySearch @Code, @Name, @SearchTerm, @CurrentPage, @OrderTerm"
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

    Public Function RetrieveShippingSearchPopUp(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@BySearch", SqlDbType.VarChar, -1).Value = _strSearch1
            SqlCmd.Parameters.Add("@TxtSearch", SqlDbType.VarChar, -1).Value = _strSearch2
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shipping_Search @BySearch, @TxtSearch"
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
    Public Function CreateShipping(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _Name
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 200).Value = _Address
            SqlCmd.Parameters.Add("@Village", SqlDbType.VarChar, 100).Value = _Village
            SqlCmd.Parameters.Add("@SubDistrict", SqlDbType.VarChar, 100).Value = _SubDistrict
            SqlCmd.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = _City
            SqlCmd.Parameters.Add("@ZipCode", SqlDbType.VarChar, 10).Value = _ZipCode
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _Fax
            SqlCmd.Parameters.Add("@Reference", SqlDbType.VarChar, 100).Value = _Reference
            SqlCmd.Parameters.Add("@Website", SqlDbType.VarChar, 50).Value = _Website
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankAccountNo", SqlDbType.VarChar, 50).Value = _BankAccountNo
            SqlCmd.Parameters.Add("@BankAccountName", SqlDbType.VarChar, 100).Value = _BankAccountName
            SqlCmd.Parameters.Add("@BankBranch", SqlDbType.VarChar, 100).Value = _BankBranch
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 50).Value = _NPWPNo
            If String.IsNullOrEmpty(_NPWPDate) Then
                SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.DateTime).Value = _NPWPDate
            End If
            SqlCmd.Parameters.Add("@NPWPAddress", SqlDbType.VarChar, 100).Value = _NPWPAddress
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shipping_Insert @Code, @Name, @Address, @Village, @SubDistrict, @City, @ZipCode, @Phone, @Fax, @Reference, @Website, @Description " & _
                                ", @FkBank, @BankAccountNo, @BankAccountName, @BankBranch, @NPWPNo, @NPWPDate, @NPWPAddress, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtContact.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("Name").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtContact.Rows(i).Item("Name").ToString
                    SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Position").ToString
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Phone").ToString
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Fax").ToString
                    SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString
                    SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Email").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ShippingContact_Insert @FkShipping, @Name, @Position, @Phone, @Fax, @Mobile, @Email"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'For i As Integer = 0 To _dtScore.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _Pk
            '    SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 100).Value = _dtScore.Rows(i).Item("Date").ToString
            '    SqlCmd.Parameters.Add("@Value", SqlDbType.VarChar, 50).Value = _dtScore.Rows(i).Item("Value").ToString
            '    SqlCmd.Parameters.Add("@Grade", SqlDbType.VarChar, 20).Value = _dtScore.Rows(i).Item("Grade").ToString
            '    SqlCmd.Parameters.Add("@Scorer", SqlDbType.VarChar, 20).Value = _dtScore.Rows(i).Item("Scorer").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "ShippingScore_Insert @FkShipping, @Date, @Value, @Grade, @Scorer"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CreateShippingScore(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateScore
            SqlCmd.Parameters.Add("@Value", SqlDbType.BigInt).Value = _Score
            SqlCmd.Parameters.Add("@Scorer", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ShippingScore_Insert @FkShipping, @Date, @Value, @Scorer"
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
    Public Function EditShipping(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.Parameters.Add("@Address", SqlDbType.VarChar, 200).Value = _Address
            SqlCmd.Parameters.Add("@Village", SqlDbType.VarChar, 100).Value = _Village
            SqlCmd.Parameters.Add("@SubDistrict", SqlDbType.VarChar, 100).Value = _SubDistrict
            SqlCmd.Parameters.Add("@City", SqlDbType.VarChar, 100).Value = _City
            SqlCmd.Parameters.Add("@ZipCode", SqlDbType.VarChar, 10).Value = _ZipCode
            SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _Phone
            SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _Fax
            SqlCmd.Parameters.Add("@Reference", SqlDbType.VarChar, 100).Value = _Reference
            SqlCmd.Parameters.Add("@Website", SqlDbType.VarChar, 50).Value = _Website
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description
            SqlCmd.Parameters.Add("@FkBank", SqlDbType.BigInt).Value = _FkBank
            SqlCmd.Parameters.Add("@BankAccountNo", SqlDbType.VarChar, 50).Value = _BankAccountNo
            SqlCmd.Parameters.Add("@BankAccountName", SqlDbType.VarChar, 100).Value = _BankAccountName
            SqlCmd.Parameters.Add("@BankBranch", SqlDbType.VarChar, 100).Value = _BankBranch
            SqlCmd.Parameters.Add("@NPWPNo", SqlDbType.VarChar, 50).Value = _NPWPNo
            If String.IsNullOrEmpty(_NPWPDate) Then
                SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@NPWPDate", SqlDbType.DateTime).Value = _NPWPDate
            End If
            SqlCmd.Parameters.Add("@NPWPAddress", SqlDbType.VarChar, 100).Value = _NPWPAddress
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shipping_Edit @Pk, @Code, @Name, @Address, @Village, @SubDistrict, @City, @ZipCode, @Phone, @Fax, @Reference, @Website, @Description " & _
                                ", @FkBank, @BankAccountNo, @BankAccountName, @BankBranch, @NPWPNo, @NPWPDate, @NPWPAddress, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ShippingContact_Delete @FkShipping"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtContact.Rows.Count - 1
                If Not String.IsNullOrEmpty(_dtContact.Rows(i).Item("Name").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = _dtContact.Rows(i).Item("Name").ToString
                    SqlCmd.Parameters.Add("@Position", SqlDbType.VarChar, 50).Value = _dtContact.Rows(i).Item("Position").ToString
                    SqlCmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Phone").ToString
                    SqlCmd.Parameters.Add("@Fax", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Fax").ToString
                    SqlCmd.Parameters.Add("@Mobile", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Mobile").ToString
                    SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 20).Value = _dtContact.Rows(i).Item("Email").ToString
                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "ShippingContact_Insert @FkShipping, @Name, @Position, @Phone, @Fax, @Mobile, @Email"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
            Next

            'SqlCmd = New SqlCommand
            'SqlCmd.Transaction = SqlTransc
            'SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _Pk
            'SqlCmd.CommandType = CommandType.Text
            'SqlCmd.CommandText = "ShippingScore_Delete @FkShipping"
            'SqlCmd.Connection = SqlConn
            'SqlCmd.ExecuteNonQuery()

            'For i As Integer = 0 To _dtScore.Rows.Count - 1
            '    SqlCmd = New SqlCommand
            '    SqlCmd.Transaction = SqlTransc
            '    SqlCmd.Parameters.Add("@FkShipping", SqlDbType.BigInt).Value = _Pk
            '    SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 100).Value = _dtScore.Rows(i).Item("Date").ToString
            '    SqlCmd.Parameters.Add("@Value", SqlDbType.VarChar, 50).Value = _dtScore.Rows(i).Item("Value").ToString
            '    SqlCmd.Parameters.Add("@Grade", SqlDbType.VarChar, 20).Value = _dtScore.Rows(i).Item("Grade").ToString
            '    SqlCmd.Parameters.Add("@Scorer", SqlDbType.VarChar, 20).Value = _dtScore.Rows(i).Item("Scorer").ToString
            '    SqlCmd.CommandType = CommandType.Text
            '    SqlCmd.CommandText = "ShippingScore_Insert @FkShipping, @Date, @Value, @Grade, @Scorer"
            '    SqlCmd.Connection = SqlConn
            '    SqlCmd.ExecuteNonQuery()
            'Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function EditShippingBlackList(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@isBlackList", SqlDbType.Bit).Value = _isBlackList
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Shipping_Edit @Pk, @isBlackList, @PIC, @PICBranch, @PICPosition"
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
    Public Function RemoveShipping(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Shipping_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
