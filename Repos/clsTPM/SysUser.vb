Imports System.Data.SqlClient
Imports System.DirectoryServices
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates
Imports System.Text

Public Class SysUser
#Region "Variable"
    Dim _TPMConnectionString As String = Configuration.ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString
    Dim _Pk As Int64
    Dim _Username As String
    Dim _Password As String
    Dim _PasswordSalt As String
    Dim _Domain As String
    Dim _Email As String
    Dim _IpAddress As String
    Dim _FkUserGroup As Int64
    Dim _FkBranch As Int64
    Dim _FkPosition As Int64
    Dim _isInUsed As Boolean
    Dim _isSysAdmin As Boolean
    Dim _isDisabled As Boolean
    Dim _LastLogin As DateTime
    Dim _LastChangePassword As DateTime
    Dim _FkEmployee As Int64
    Dim _FailedAttempt As Integer
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _isActive As Boolean

    Dim _Result As Integer
    Dim _CodeUserGroup As String
    Dim _NameUserGroup As String
    Dim _CodeBranch As String
    Dim _NameBranch As String
    Dim _CodePosition As String
    Dim _NamePosition As String
    Dim _FullName As String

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

    Public Property Username() As String
        Get
            Username = _Username
        End Get
        Set(ByVal value As String)
            _Username = value
        End Set
    End Property
    Public Property Fullname() As String
        Get
            Fullname = _FullName
        End Get
        Set(ByVal value As String)
            _FullName = value
        End Set
    End Property
    Public Property Password() As String
        Get
            Password = _Password
        End Get
        Set(ByVal value As String)
            _Password = value
        End Set
    End Property

    Public Property PasswordSalt() As String
        Get
            PasswordSalt = _PasswordSalt
        End Get
        Set(ByVal value As String)
            _PasswordSalt = value
        End Set
    End Property

    Public Property Domain() As String
        Get
            Domain = _Domain
        End Get
        Set(ByVal value As String)
            _Domain = value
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

    Public Property IpAddress() As String
        Get
            IpAddress = _IpAddress
        End Get
        Set(ByVal value As String)
            _IpAddress = value
        End Set
    End Property

    Public Property FkUserGroup() As Int64
        Get
            FkUserGroup = _FkUserGroup
        End Get
        Set(ByVal value As Int64)
            _FkUserGroup = value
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
    Public Property FkPosition() As Int64
        Get
            FkPosition = _FkPosition
        End Get
        Set(ByVal value As Int64)
            _FkPosition = value
        End Set
    End Property
    Public Property FkEmployee() As Int64
        Get
            FkEmployee = _FkEmployee
        End Get
        Set(ByVal value As Int64)
            _FkEmployee = value
        End Set
    End Property


    Public Property isInUsed() As Boolean
        Get
            isInUsed = _isInUsed
        End Get
        Set(ByVal value As Boolean)
            _isInUsed = value
        End Set
    End Property

    Public Property isSysAdmin() As Boolean
        Get
            isSysAdmin = _isSysAdmin
        End Get
        Set(ByVal value As Boolean)
            _isSysAdmin = value
        End Set
    End Property

    Public Property isDisabled() As Boolean
        Get
            isDisabled = _isDisabled
        End Get
        Set(ByVal value As Boolean)
            _isDisabled = value
        End Set
    End Property

    Public Property LastLogin() As DateTime
        Get
            LastLogin = _LastLogin
        End Get
        Set(ByVal value As DateTime)
            _LastLogin = value
        End Set
    End Property

    Public Property LastChangePassword() As DateTime
        Get
            LastChangePassword = _LastChangePassword
        End Get
        Set(ByVal value As DateTime)
            _LastChangePassword = value
        End Set
    End Property

    Public Property FailedAttempt() As Integer
        Get
            FailedAttempt = _FailedAttempt
        End Get
        Set(ByVal value As Integer)
            _FailedAttempt = value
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

    Public Property CodeUserGroup() As String
        Get
            CodeUserGroup = _CodeUserGroup
        End Get
        Set(ByVal value As String)
            _CodeUserGroup = value
        End Set
    End Property

    Public Property NameUserGroup() As String
        Get
            NameUserGroup = _NameUserGroup
        End Get
        Set(ByVal value As String)
            _NameUserGroup = value
        End Set
    End Property

    Public Property CodeBranch() As String
        Get
            CodeBranch = _CodeBranch
        End Get
        Set(ByVal value As String)
            _CodeBranch = value
        End Set
    End Property

    Public Property NameBranch() As String
        Get
            NameBranch = _NameBranch
        End Get
        Set(ByVal value As String)
            _NameBranch = value
        End Set
    End Property

    Public Property CodePosition() As String
        Get
            CodePosition = _CodePosition
        End Get
        Set(ByVal value As String)
            _CodePosition = value
        End Set
    End Property

    Public Property NamePosition() As String
        Get
            NamePosition = _NamePosition
        End Get
        Set(ByVal value As String)
            _NamePosition = value
        End Set
    End Property
#End Region

#Region "Retrieve"

    Public Function RetrieveGetIsInUsed(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 10).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Get_IsInUsed @Username"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("IsInUsed")) Then _isInUsed = SqlDr("IsInUsed")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveInformationList(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "InformationList_RetrieveAll "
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

    Public Function CheckLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_CheckLogin @Username"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            If Not SqlDr.HasRows Then
                Return False
            End If
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Password_User")) Then _Password = SqlDr("Password_User")
                If Not IsDBNull(SqlDr("PasswordSalt_User")) Then _PasswordSalt = SqlDr("PasswordSalt_User")
                If Not IsDBNull(SqlDr("LastLogin_User")) Then _LastLogin = SqlDr("LastLogin_User")
                If Not IsDBNull(SqlDr("LastPasswordChange_User")) Then _LastChangePassword = SqlDr("LastPasswordChange_User")
                If Not IsDBNull(SqlDr("IsInUsed")) Then _isInUsed = SqlDr("IsInUsed")
                If Not IsDBNull(SqlDr("IsDisabled")) Then _isDisabled = SqlDr("IsDisabled")
                If Not IsDBNull(SqlDr("FailedAttemp_User")) Then _FailedAttempt = SqlDr("FailedAttemp_User")
                If Not IsDBNull(SqlDr("IsSysAdmin")) Then _isSysAdmin = SqlDr("IsSysAdmin")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function CheckLoginForgot(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_CheckLoginForgot @Username"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            If Not SqlDr.HasRows Then
                Return False
            End If
            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_User")) Then _Pk = SqlDr("Pk_User")
                If Not IsDBNull(SqlDr("Password_User")) Then _Password = SqlDr("Password_User")
                If Not IsDBNull(SqlDr("PasswordSalt_User")) Then _PasswordSalt = SqlDr("PasswordSalt_User")
                If Not IsDBNull(SqlDr("LastLogin_User")) Then _LastLogin = SqlDr("LastLogin_User")
                If Not IsDBNull(SqlDr("LastPasswordChange_User")) Then _LastChangePassword = SqlDr("LastPasswordChange_User")
                If Not IsDBNull(SqlDr("IsInUsed")) Then _isInUsed = SqlDr("IsInUsed")
                If Not IsDBNull(SqlDr("IsDisabled")) Then _isDisabled = SqlDr("IsDisabled")
                If Not IsDBNull(SqlDr("FailedAttemp_User")) Then _FailedAttempt = SqlDr("FailedAttemp_User")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function UserLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.Parameters.Add("@IpAddress", SqlDbType.VarChar, 50).Value = _IpAddress
            SqlCmd.Parameters.Add("@LastLogin", SqlDbType.DateTime).Value = _LastLogin
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_Login @Username, @IpAddress, @LastLogin"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_User")) Then _Pk = SqlDr("Pk_User")
                If Not IsDBNull(SqlDr("Email_User")) Then _Email = SqlDr("Email_User")
                If Not IsDBNull(SqlDr("FullName")) Then _FullName = SqlDr("FullName")
                If Not IsDBNull(SqlDr("IpAddress_User")) Then _IpAddress = SqlDr("IpAddress_User")
                If Not IsDBNull(SqlDr("Fk_UserGroup")) Then _FkUserGroup = SqlDr("Fk_UserGroup")
                If Not IsDBNull(SqlDr("LastLogin_User")) Then _LastLogin = SqlDr("LastLogin_User")
                If Not IsDBNull(SqlDr("IsInUsed")) Then _isInUsed = SqlDr("IsInUsed")
                If Not IsDBNull(SqlDr("IsSysAdmin")) Then _isSysAdmin = SqlDr("IsSysAdmin")
                If Not IsDBNull(SqlDr("IsDisabled")) Then _isDisabled = SqlDr("IsDisabled")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("Fk_Position")) Then _FkPosition = SqlDr("Fk_Position")
                If Not IsDBNull(SqlDr("Fk_Branch")) Then _FkBranch = SqlDr("Fk_Branch")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveADUser(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim entry As DirectoryEntry = New DirectoryEntry(_TPMConnectionString, _Domain, _Password, AuthenticationTypes.Secure)
        Dim dssearch As DirectorySearcher = New DirectorySearcher(entry)
        dssearch.Filter = "(sAMAccountName=" + _Username + ")"
        Dim sresult As SearchResult = dssearch.FindOne()
        Dim dsresult As DirectoryEntry = sresult.GetDirectoryEntry()
        _Email = dsresult.Properties("mail")(0).ToString()
    End Function

    Public Function CheckUser(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_Check @Username"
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

    Public Function RetrieveUser(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_RetrieveAll"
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

    Public Function RetrieveUser(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_User")) Then _Pk = SqlDr("Pk_User")
                If Not IsDBNull(SqlDr("Username_User")) Then _Username = SqlDr("Username_User")
                If Not IsDBNull(SqlDr("Email_User")) Then _Email = SqlDr("Email_User")
                If Not IsDBNull(SqlDr("IpAddress_User")) Then _IpAddress = SqlDr("IpAddress_User")
                If Not IsDBNull(SqlDr("Fk_UserGroup")) Then _FkUserGroup = SqlDr("Fk_UserGroup")
                If Not IsDBNull(SqlDr("LastLogin_User")) Then _LastLogin = SqlDr("LastLogin_User")
                If Not IsDBNull(SqlDr("LastPasswordChange_User")) Then _LastChangePassword = SqlDr("LastPasswordChange_User")
                If Not IsDBNull(SqlDr("IsInUsed")) Then _isInUsed = SqlDr("IsInUsed")
                If Not IsDBNull(SqlDr("IsSysAdmin")) Then _isSysAdmin = SqlDr("IsSysAdmin")
                If Not IsDBNull(SqlDr("IsDisabled")) Then _isDisabled = SqlDr("IsDisabled")
                If Not IsDBNull(SqlDr("Code_UserGroup")) Then _CodeUserGroup = SqlDr("Code_UserGroup")
                If Not IsDBNull(SqlDr("Name_UserGroup")) Then _NameUserGroup = SqlDr("Name_UserGroup")
                If Not IsDBNull(SqlDr("Code_Branch")) Then _CodeBranch = SqlDr("Code_Branch")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _NameBranch = SqlDr("Name_Branch")
                If Not IsDBNull(SqlDr("Code_Position")) Then _CodePosition = SqlDr("Code_Position")
                If Not IsDBNull(SqlDr("Name_Position")) Then _NamePosition = SqlDr("Name_Position")
                If Not IsDBNull(SqlDr("Fk_EMployee")) Then _FkEmployee = SqlDr("Fk_EMployee")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveTaskList(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "TaskList_RetrieveAll @PICBranch, @PICPosition"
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

    Public Function CheckNewUser(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "CheckNewUser @Username"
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
#End Region

#Region "Insert"
    Public Function CreateUser(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.Parameters.Add("@Password", SqlDbType.VarChar, -1).Value = _Password
            SqlCmd.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, -1).Value = _PasswordSalt
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = _Email
            SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _FkUserGroup
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@isSysAdmin", SqlDbType.Bit).Value = _isSysAdmin
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_Insert @Username, @Password, @PasswordSalt, @Email, @FkUserGroup, @FkEmployee, @isSysAdmin, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditUser(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = _Email
            SqlCmd.Parameters.Add("@FkUserGroup", SqlDbType.BigInt).Value = _FkUserGroup
            SqlCmd.Parameters.Add("@isSysAdmin", SqlDbType.Bit).Value = _isSysAdmin
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_Edit @Pk, @Email, @FkUserGroup, @FkEmployee, @isSysAdmin, @PIC, @PICBranch, @PICPosition"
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

    Public Function EditUserLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Password", SqlDbType.VarChar, -1).Value = _Password
            SqlCmd.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, -1).Value = _PasswordSalt
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_EditLogin @Pk, @Password, @PasswordSalt, @PIC, @PICBranch, @PICPosition"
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

    Public Function EditExpiredLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.Parameters.Add("@Password", SqlDbType.VarChar, -1).Value = _Password
            SqlCmd.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, -1).Value = _PasswordSalt
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_ExpiredLogin @Username, @Password, @PasswordSalt"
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

    Public Function EditLockLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_LockLogin @Username"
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

    Public Function EditUnLockLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_UnLockLogin @Pk"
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

    Public Function EditFailedLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = _Username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_FailedLogin @Username"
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

    Public Function EditUserLogout(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_LogOut @Pk"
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

    Public Function EditUnUseLogin(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_UnUseLogin @Pk"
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
    Public Function EditIsInUse(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@IsNotUse", SqlDbType.Bit).Value = _isInUsed
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_IsInUseLogin @Pk, @IsNotUse"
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
    Public Function EditLockUnlock(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@IsDisabled", SqlDbType.Bit).Value = _isDisabled
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_LockUnlockLogin @Pk, @IsDisabled"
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
    Public Function RemoveUser(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "User_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
