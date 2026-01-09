Imports System.Threading.Tasks
Imports System.Web
Imports Microsoft.VisualBasic

Public Class CLoginController

    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Private c As New Commonly
    Private cUser As New SysUser
    Private cUserGroup As New SysUserGroup
    Private cSystem As New SysSystem
    Private TryIpaddress As String = String.Empty
    Private Nextloginsessiontime As Decimal = -1
    Private CookieHeaders As String = String.Empty
    Private differ As String
    Private MessageDiffer As String
    Private strErrorMessage As String
    Private Returnresult As LoginStruct.Result

    Public Function ITryLogin(ByVal APILogin As Boolean, ByVal APISession As String, ByVal Usernames As String, ByVal Passwords As String) As (RRoute As Integer, Result As LoginStruct.Result, Message As String)
        Try
            Returnresult = New LoginStruct.Result()
            Dim paramSetting As New LoginStruct.Settingsparam()
            Dim Routes As Integer = 0 '0 Error,1 Home,2 ChangeForgotPassword ,3 Change Password ,4 Change Expired Password
            Try
                Nextloginsessiontime = Commonly.CountDownToNextLoginSessionMinute
            Catch ex As Exception

            End Try
            Try
                If APILogin Then
                    TryIpaddress = APISession
                Else
                    TryIpaddress = System.Web.HttpContext.Current.Request.UserHostAddress + "|" + HttpContext.Current.Request.Cookies("LoginSession").Value
                End If

            Catch ex As Exception
                Throw New Exception("Please ReOpen Web Browser And Try Again")
            End Try
            Dim UserlastIpAddress As String = String.Empty
            HttpContext.Current.Response.Cookies.Add(New HttpCookie("LoginTry", Secure.Encrypt(Usernames)))

            Try
                UserlastIpAddress = c.CekLastLoginUser(Usernames).FirstOrDefault().Value.FirstOrDefault().Key
                Dim test As String = HttpContext.Current.Request.Cookies("LoginTry").Value
            Catch ex As Exception

            End Try
            If cSystem.RetrieveLogin(strErrorMessage) Then
                paramSetting.PasswordExpired = cSystem.PasswordExpired
                paramSetting.LockDays = cSystem.LockDays
                paramSetting.LockInvalid = cSystem.LockInvalid
            Else
                Throw New Exception(strErrorMessage)
            End If

            cUser.Username = Usernames

            If cUser.CheckLogin(strErrorMessage) Then
                If cUser.isDisabled Then
                    If cUser.EditLockLogin(strErrorMessage) Then
                        Throw New Exception("User Disabled. Please Contact Administrator.")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                ElseIf cUser.FailedAttempt >= paramSetting.LockInvalid Then
                    If cUser.EditLockLogin(strErrorMessage) Then
                        Throw New Exception("User Locked. User Already Exceed Failed Attempts.")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                ElseIf Not APILogin AndAlso cUser.isInUsed AndAlso UserlastIpAddress <> TryIpaddress Then

                    Try
                        CookieHeaders = HttpContext.Current.Request.Cookies("LoginTry").Value
                        Dim UserTryFromDb = c.CekLastLoginUser(CookieHeaders)
                        differ = Math.Ceiling((UserTryFromDb.FirstOrDefault().Value.FirstOrDefault().Value.AddMinutes(Nextloginsessiontime) - Now).TotalMinutes).ToString()
                    Catch ex As Exception
                        MessageDiffer = "Error Match Last Login Time : " & ex.Message
                    End Try

                    If (differ > Nextloginsessiontime) Or (differ < 0) Then
                        MessageDiffer = "Please Try Login Again"
                    Else
                        MessageDiffer = "User Is In Use. Login Attempt Not Allowed. ETL : " & differ & " More Minute(s)"
                    End If

                    Throw New Exception(MessageDiffer)

                Else

                    cUser.LastLogin = Date.Now()
                    cUser.IpAddress = TryIpaddress
                    If cUser.UserLogin(strErrorMessage) Then
                        'If cUserGroup.RetrieveGroupAccess(cUser.FkUserGroup, Returnresult.LoginMenu, strErrorMessage) Then
                        Returnresult.PkLogin = cUser.Pk
                            Returnresult.FullName = cUser.FullName
                            Returnresult.FkUserGroup = cUser.FkUserGroup
                            Returnresult.Username = cUser.Username
                            Returnresult.FkBranch = cUser.FkBranch
                            Returnresult.BranchCode = cUser.CodeBranch
                            Returnresult.BrancName = cUser.NameBranch
                            Returnresult.FkPosition = cUser.FkPosition
                            Returnresult.isSysAdmin = cUser.isSysAdmin
                            Returnresult.LastLogin = cUser.LastLogin
                            Routes = 1
                        'Else
                        '    Throw New Exception(strErrorMessage)
                        'End If
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                End If

            End If

            Dim oForgot As New MsUserForgotPassword
            If oForgot.UserRequestForForgotPassword(Usernames.Trim()) = True Then
                Routes = 2
            Else
                If String.IsNullOrEmpty(Usernames) Or String.IsNullOrEmpty(Passwords) Then
                    Throw New Exception("Username and Password must be filled in.")
                Else
                    If cUser.CheckLogin(strErrorMessage) Then
                        If cUser.isDisabled Then
                            If cUser.EditLockLogin(strErrorMessage) Then
                                Throw New Exception("User Disabled. Please Contact Administrator.")
                            Else
                                Throw New Exception(strErrorMessage)
                            End If
                        ElseIf cUser.FailedAttempt >= paramSetting.LockInvalid Then
                            If cUser.EditLockLogin(strErrorMessage) Then
                                Throw New Exception("User Locked. User Already Exceed Failed Attempts.")
                            Else
                                Throw New Exception(strErrorMessage)
                            End If
                        ElseIf Not APILogin AndAlso cUser.isInUsed AndAlso UserlastIpAddress <> TryIpaddress Then

                            Try
                                CookieHeaders = HttpContext.Current.Request.Cookies("LoginTry").Value
                                Dim UserTryFromDb = c.CekLastLoginUser(CookieHeaders)
                                differ = Math.Ceiling((UserTryFromDb.FirstOrDefault().Value.FirstOrDefault().Value.AddMinutes(Nextloginsessiontime) - Now).TotalMinutes).ToString()
                            Catch ex As Exception
                                MessageDiffer = "Error Match Last Login Time : " & ex.Message
                            End Try

                            If (differ > Nextloginsessiontime) Or (differ < 0) Then
                                MessageDiffer = "Please Try Login Again"
                            Else
                                MessageDiffer = "User Is In Use. Login Attempt Not Allowed. ETL : " & differ & " More Minute(s)"
                            End If

                            Throw New Exception(MessageDiffer)
                        Else

                            Dim pswd As String
                            pswd = clsTPM.Commonly.Encrypt(Passwords, cUser.PasswordSalt)

                            If cUser.Password = pswd Then

                                If String.IsNullOrEmpty(cUser.LastLogin) And String.IsNullOrEmpty(cUser.LastChangePassword) Then
                                    Routes = 3
                                End If

                                If DateDiff(DateInterval.Day, cUser.LastLogin, Date.Now) > paramSetting.LockDays Then
                                    If cUser.EditLockLogin(strErrorMessage) Then
                                        Throw New Exception("User Locked. User Already Exceed Last Login Period.")
                                    Else
                                        Throw New Exception(strErrorMessage)
                                    End If
                                End If
                                If DateDiff(DateInterval.Day, cUser.LastChangePassword, Date.Now) > paramSetting.PasswordExpired Then
                                    Returnresult.PasswordSalt = cUser.PasswordSalt
                                    Routes = 4
                                End If
                            Else
                                If cUser.EditFailedLogin(strErrorMessage) Then
                                    Throw New Exception("Access Denied")
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    Else
                        Throw New Exception("Acess Denied")
                    End If

                End If
            End If
            Return (Routes, Returnresult, String.Empty)
        Catch ex As Exception
            logger.Error(ex)
            Return (0, New LoginStruct.Result(), ex.Message)
        End Try
    End Function
End Class
