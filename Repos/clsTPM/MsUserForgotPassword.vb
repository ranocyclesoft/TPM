Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text
Imports System.Configuration

Public Class MsUserForgotPassword

    Dim xKey As String = "76*&%$#yuojHGT80"

    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Private c As New Commonly
    Private _RawAddress As String
    Property RawAddress() As String
        Get
            Return _RawAddress
        End Get
        Set(ByVal value As String)
            _RawAddress = value
        End Set
    End Property

    Public Function RetrieveUserByUserName(ByVal userName As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "EXEC Usp_GetUserLoginByUserName '" & userName & "'"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            If SqlDr.HasRows Then
                Return True
            End If
            SqlDr.Close()
        Catch ex As Exception
            Return False
        Finally
            SqlConn.Close()
        End Try

    End Function

    Public Function RetrieveUser(ByVal userName As String) As DataSet
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim ds As New DataSet

        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.StoredProcedure
            SqlCmd.Parameters.Add("@UserName", SqlDbType.VarChar, 50).Value = userName
            SqlCmd.CommandText = "Usp_GetUserLoginByUserName"
            SqlCmd.Connection = SqlConn

            Dim da As New SqlDataAdapter(SqlCmd)

            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            SqlConn.Close()
        End Try

        Return ds
    End Function

    Public Sub UpdateStatusUser(ByVal userName As String)
        Try
            Dim ds As DataSet = RetrieveUser(userName)
            If ds.Tables(0).Rows.Count > 0 Then

                Dim strSalt As String = Guid.NewGuid.ToString()

                Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
                Dim SqlTransc As SqlTransaction
                Dim SqlCmd As New SqlCommand
                SqlConn.Open()
                SqlTransc = SqlConn.BeginTransaction
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = ds.Tables(0).Rows(0)("Pk_User")
                SqlCmd.Parameters.Add("@Password", SqlDbType.VarChar, -1).Value = clsTPM.Commonly.Encrypt(GenerateRandomPassword(userName), strSalt)
                SqlCmd.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, -1).Value = strSalt
                SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = ""
                SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = 0
                SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = 0
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "User_EditLogin @Pk, @Password, @PasswordSalt, @PIC, @PICBranch, @PICPosition"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()

                SqlTransc.Commit()

                'Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
                'Dim SqlCmd As New SqlCommand
                'SqlConn.Open()
                'SqlCmd.CommandType = CommandType.Text
                'SqlCmd.CommandText = "EXEC Usp_InsertForgotUser " & ds.Tables(0).Rows(0)("Pk_User") & ",1,'" & GenerateRandomPassword(userName) & "'"
                'SqlCmd.Connection = SqlConn
                'SqlCmd.ExecuteNonQuery()
            End If
        Catch ex As Exception
            logger.Error(ex)
            Throw ex
        End Try
    End Sub

    Public Sub UpdateStatusUserForgot(ByVal userName As String)
        Try
            Dim ds As DataSet = RetrieveUser(userName)
            If ds.Tables(0).Rows.Count > 0 Then

                Dim strSalt As String = Guid.NewGuid.ToString()
                Dim Password As String = GenerateRandomPassword(userName)

                Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
                Dim SqlTransc As SqlTransaction
                Dim SqlCmd As New SqlCommand
                SqlConn.Open()
                SqlTransc = SqlConn.BeginTransaction
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = ds.Tables(0).Rows(0)("Pk_User")
                SqlCmd.Parameters.Add("@Password", SqlDbType.VarChar, -1).Value = clsTPM.Commonly.Encrypt(Password, strSalt)
                SqlCmd.Parameters.Add("@PasswordSalt", SqlDbType.VarChar, -1).Value = strSalt
                SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = ""
                SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = 0
                SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = 0
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "User_EditLogin @Pk, @Password, @PasswordSalt, @PIC, @PICBranch, @PICPosition"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()

                SqlTransc.Commit()



                Dim SqlConn3 As New SqlConnection(OverrideVariable._TPMConnectionString)
                Dim SqlCmd3 As New SqlCommand
                Dim SqlDr3 As SqlDataReader

                SqlConn3.Open()
                SqlCmd3.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = userName
                SqlCmd3.CommandType = CommandType.Text
                SqlCmd3.CommandText = "User_CheckisForgot @Username"
                SqlCmd3.Connection = SqlConn
                SqlDr3 = SqlCmd3.ExecuteReader

                If Not SqlDr3.HasRows Then

                    Dim SqlConn2 As New SqlConnection(OverrideVariable._TPMConnectionString)
                    Dim SqlCmd2 As New SqlCommand
                    SqlConn2.Open()
                    SqlCmd2.CommandType = CommandType.Text
                    SqlCmd2.CommandText = "EXEC Usp_InsertForgotUserNew " & ds.Tables(0).Rows(0)("Pk_User") & ",1,'" & Password & "'"
                    SqlCmd2.Connection = SqlConn2
                    SqlCmd2.ExecuteNonQuery()
                Else
                    Dim SqlConn4 As New SqlConnection(OverrideVariable._TPMConnectionString)
                    Dim SqlCmd4 As New SqlCommand
                    SqlConn4.Open()
                    SqlCmd4.CommandType = CommandType.Text
                    SqlCmd4.CommandText = "EXEC Usp_UpdateForgotUserNew " & ds.Tables(0).Rows(0)("Pk_User") & ",1,'" & Password & "'"
                    SqlCmd4.Connection = SqlConn4
                    SqlCmd4.ExecuteNonQuery()

                End If

                While SqlDr3.Read
                    If Not IsDBNull(SqlDr3("isForgotPassword")) Then _isForgot = SqlDr3("isForgotPassword")
                    If Not IsDBNull(SqlDr3("PasswordSend")) Then _Pass = SqlDr3("PasswordSend")

                End While




            End If
        Catch ex As Exception
            logger.Error(ex)
            Throw ex
        End Try
    End Sub


    'Public Sub InsertForgotPassword(ByVal userName As String)
    '    Try
    '        Dim ds As DataSet = RetrieveUser(userName)
    '        If ds.Tables(0).Rows.Count > 0 Then

    '            Dim strSalt As String = Guid.NewGuid.ToString()

    '            Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
    '            Dim SqlTransc As SqlTransaction
    '            Dim SqlCmd As New SqlCommand
    '            SqlConn.Open()
    '            SqlCmd.CommandType = CommandType.Text
    '            SqlCmd.CommandText = "EXEC Usp_InsertForgotUserNew " & ds.Tables(0).Rows(0)("Pk_User") & ",1,'" & GenerateRandomPassword(userName) & "'"
    '            SqlCmd.Connection = SqlConn
    '            SqlCmd.ExecuteNonQuery()


    '        End If
    '    Catch ex As Exception
    '        logger.Error(ex)
    '        Throw ex
    '    End Try
    'End Sub

    Public Sub UpdateStatusUser(ByVal userName As String, ByVal isForgotPassword As Boolean)
        Try
            Dim ds As DataSet = RetrieveUser(userName)
            If ds.Tables(0).Rows.Count > 0 Then
                Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
                Dim SqlCmd As New SqlCommand
                SqlConn.Open()
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "UPDATE MsUserForgotPassword SET IsForgotPassword = 0, PasswordSend = '' WHERE FK_User = " & ds.Tables(0).Rows(0)("Pk_User")
                SqlCmd.Connection = SqlConn

                SqlCmd.ExecuteNonQuery()
            End If
        Catch ex As Exception
            logger.Error(ex)
            Throw ex
        End Try
    End Sub

    Public Function GenerateRandomPassword(ByVal userName As String) As String
        'Dim chiperKey As String = Encrypt(userName, True).ToUpper()

        ''diambil hanya 15 karakter untuk new password
        'Dim newKey As String = chiperKey.Substring(0, 5) & chiperKey.Substring(17, 5) & chiperKey.Substring(8, 5)
        'Return newKey
        Dim s As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
        Dim r As New Random
        Dim sb As New StringBuilder
        For i As Integer = 1 To 15
            Dim idx As Integer = r.Next(0, 35)
            sb.Append(s.Substring(idx, 1))
        Next
        Return sb.ToString()



    End Function

    Private Function Encrypt(ByVal toEncrypt As String, ByVal useHashing As Boolean) As String
        Dim keyArray() As Byte
        Dim toEncryptArray() As Byte = UTF8Encoding.UTF8.GetBytes(toEncrypt)

        If useHashing Then
            Dim hashmd5 As New MD5CryptoServiceProvider()
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(xKey))

            hashmd5.Clear()
        Else
            keyArray = UTF8Encoding.UTF8.GetBytes(xKey)
        End If

        Dim tdes As New TripleDESCryptoServiceProvider()
        tdes.Key = keyArray
        tdes.Mode = CipherMode.ECB
        tdes.Padding = PaddingMode.PKCS7

        Dim iTransform As ICryptoTransform = tdes.CreateEncryptor()
        Dim resultArray() As Byte = iTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length)
        tdes.Clear()

        Return Convert.ToBase64String(resultArray, 0, resultArray.Length)

    End Function

    'Public Sub SendToEmail(ByVal userName As String)
    '    Try
    '        'c.InitializeSMTP()
    '    Catch ex As Exception
    '        logger.Error(ex)
    '        Throw ex
    '    End Try
    '    Dim emailAddress As String = ""
    '    Dim subject As String = "Forgot Password"
    '    Dim body As String = ""
    '    Try
    '        Dim ds As DataSet = RetrieveUser(userName)
    '        If ds.Tables(0).Rows.Count > 0 Then

    '            emailAddress = ds.Tables(0).Rows(0)("Email_User")
    '            body = CreateBodyEmail(userName, emailAddress)

    '            Dim emailNotify As New EMail
    '            With emailNotify
    '                .Sender = Commonly.EmailSender
    '                .Recipient = emailAddress
    '                .Subject = subject
    '                .IsBodyHtml = CBool(Commonly.IsBodyHtml)
    '                .Body = body
    '            End With

    '            emailNotify.SendEmail()
    '        End If
    '    Catch ex As Exception
    '        logger.Error(ex)
    '        Throw ex
    '    End Try

    'End Sub

    'Public Sub SendToAlternateEmail(ByVal emailAddress As String, ByVal userName As String)
    '    Dim subject As String = "Forgot Password"
    '    Dim body As String = ""

    '    Try
    '        Dim ds As DataSet = RetrieveUser(userName)
    '        If ds.Tables(0).Rows.Count > 0 Then
    '            emailAddress = ds.Tables(0).Rows(0)("Email_User")
    '            body = CreateBodyEmail(userName, emailAddress)

    '            Dim emailNotify As New EMail
    '            With emailNotify
    '                .Sender = ConfigurationManager.AppSettings("EmailSender").ToString()
    '                .Recipient = emailAddress
    '                .Subject = subject
    '                .IsBodyHtml = CBool(ConfigurationManager.AppSettings("IsBodyHtml").ToString())
    '                .Body = body
    '            End With

    '            emailNotify.SendEmail()
    '        End If
    '    Catch ex As Exception
    '        logger.Error(ex)
    '        Throw
    '    End Try
    'End Sub
    Private Function CreateBodyEmail(ByVal userName As String, ByVal emailAddress As String) As String
        Dim ForgotUrl As String = System.Configuration.ConfigurationManager.AppSettings("UrlForgotPass")
        Dim sBody As String = ""
        Dim sb As New StringBuilder
        sb.Append("Dear User <strong>" & userName & "</strong>")
        sb.Append("<br/>")
        sb.Append("<br/>")
        sb.Append("Your new password for Forgot Password Request is <strong>" & Pass & "</strong>.")
        sb.Append("<br/>")
        sb.Append("You have to change your password for security reason.")
        sb.Append("<br/>")
        sb.Append("<br/>")
        sb.Append("<br/>")
        sb.Append("<br/>")
        sb.Append("You can access the application at " & ForgotUrl + "ChangeForgotPassword.aspx?ID=" + userName)
        sb.Append("<br/>")
        sb.Append("Do not reply this email. This notification is autogenerate by system.")

        sBody = sb.ToString()

        Return sBody
    End Function

    Public Function UserRequestForForgotPassword(ByVal userName As String) As Boolean
        Dim ds As DataSet = RetrieveUser(userName)
        If ds.Tables(0).Rows.Count > 0 Then
            Dim sql As String
            sql = "SELECT * FROM MsUserForgotPassword mufp WHERE mufp.FK_User = " & ds.Tables(0).Rows(0)("Pk_User") & " AND mufp.IsForgotPassword = 1"

            Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
            Dim SqlCmd As New SqlCommand
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = sql
            SqlCmd.Connection = SqlConn

            Dim da As New SqlDataAdapter(SqlCmd)
            Dim dsData As New DataSet
            da.Fill(dsData)

            If dsData.Tables(0).Rows.Count > 0 Then
                Return True
            End If
        End If
        Return False
    End Function

    Public Function CheckForgotPasswordEquality(ByVal oldPassword As String, ByVal userName As String) As Integer
        '0: Match, -1: Un-Match
        Dim ds As DataSet = RetrieveUser(userName)
        If ds.Tables(0).Rows.Count > 0 Then
            Dim sql As String
            sql = "SELECT * FROM MsUserForgotPassword mufp WHERE mufp.FK_User = " & ds.Tables(0).Rows(0)("Pk_User") & " AND mufp.IsForgotPassword = 1"

            Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
            Dim SqlCmd As New SqlCommand
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = sql
            SqlCmd.Connection = SqlConn

            Dim da As New SqlDataAdapter(SqlCmd)
            Dim dsData As New DataSet
            da.Fill(dsData)

            If dsData.Tables(0).Rows.Count > 0 Then
                If dsData.Tables(0).Rows(0)("PasswordSend").ToString().Trim() <> oldPassword.Trim() Then
                    Return -1
                End If
            End If
        End If
        Return 0
    End Function

    Dim _isForgot As Integer
    Dim _Pass As String

    Public Property isForgot() As Integer
        Get
            isForgot = _isForgot
        End Get
        Set(ByVal value As Integer)
            _isForgot = value
        End Set
    End Property

    Public Property Pass() As String
        Get
            Pass = _Pass
        End Get
        Set(ByVal value As String)
            _Pass = value
        End Set
    End Property

    Public Function CheckisForgot(ByRef username As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "User_CheckisForgot @Username"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            If Not SqlDr.HasRows Then
                Return False
            End If
            While SqlDr.Read
                If Not IsDBNull(SqlDr("isForgotPassword")) Then _isForgot = SqlDr("isForgotPassword")
                If Not IsDBNull(SqlDr("PasswordSend")) Then _Pass = SqlDr("PasswordSend")

            End While

            Return True
        Catch ex As Exception

            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
End Class
