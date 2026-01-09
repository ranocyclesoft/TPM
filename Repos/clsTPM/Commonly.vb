Imports System.Globalization
Imports clsTPM.Encryption
Imports System.Configuration
Imports System.Data.SqlClient
Imports NPOI.Util.Collections
Imports System.Web.UI.WebControls
Imports System.Windows.Forms
Imports System.Web
Imports System.Net.Mail
Imports System.Security.Principal
Imports System.DirectoryServices

Public Class Commonly
    Private ReadOnly logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Private ReadOnly MsSet As New MsSetting
    Private Shared _ConnString As String = OverrideVariable._TPMConnectionString
    Shared ReadOnly Property GetConnectionString() As String
        Get
            Return _ConnString
        End Get
    End Property

    Private Shared _BarcodeFont As String
    Shared ReadOnly Property BarcodeFont() As String
        Get
            Return _BarcodeFont
        End Get
    End Property

    Private Shared _UdcSMTP As Boolean
    Shared ReadOnly Property UseDefaultCredentialSMTP() As Boolean
        Get
            Return _UdcSMTP
        End Get
    End Property

    Private Shared _EmailSender As String
    Shared ReadOnly Property EmailSender() As String
        Get
            Return _EmailSender
        End Get
    End Property

    Private Shared _EmailSenderPassword As String
    Shared ReadOnly Property EmailSenderPassword() As String
        Get
            Return _EmailSenderPassword
        End Get
    End Property

    Private Shared _SmtpServer As String
    Shared ReadOnly Property SmtpServer() As String
        Get
            Return _SmtpServer
        End Get
    End Property

    Private Shared _SmtpPort As String
    Shared ReadOnly Property SmtpPort() As String
        Get
            Return _SmtpPort
        End Get
    End Property

    Private Shared _IsBodyHtml As String
    Shared ReadOnly Property IsBodyHtml() As String
        Get
            Return _IsBodyHtml
        End Get
    End Property

    Private Shared _TesterEmail As String
    Shared ReadOnly Property TesterEmail() As String
        Get
            Return _TesterEmail
        End Get
    End Property

    Private Shared _SMTPEnableSSL As Boolean
    Shared ReadOnly Property SMTPEnableSSL() As Boolean
        Get
            Return _SMTPEnableSSL
        End Get
    End Property

    Private Shared _SMTPDelivMet As SmtpDeliveryMethod
    Shared ReadOnly Property SMTPDelivMet() As SmtpDeliveryMethod
        Get
            Return _SMTPDelivMet
        End Get
    End Property





    Private Shared _UncPrinterPath As String
    Shared ReadOnly Property UncPrinterPath() As String
        Get
            Return _UncPrinterPath
        End Get
    End Property

    Private Shared _UncPrinterUser As String
    Shared ReadOnly Property UncPrinterUser() As String
        Get
            Return _UncPrinterUser
        End Get
    End Property

    Private Shared _UncPrinterPassword As String
    Shared ReadOnly Property UncPrinterPassword() As String
        Get
            Return _UncPrinterPassword
        End Get
    End Property

    Private Shared _UncPrinterDomain As String
    Shared ReadOnly Property UncPrinterDomain() As String
        Get
            Return _UncPrinterDomain
        End Get
    End Property

    Private Shared _UncRScope As String
    Shared ReadOnly Property UncRScope() As String
        Get
            Return _UncRScope
        End Get
    End Property

    Private Shared _UncRType As String
    Shared ReadOnly Property UncRType() As String
        Get
            Return _UncRType
        End Get
    End Property

    Private Shared _UncRDtype As String
    Shared ReadOnly Property UncRDtype() As String
        Get
            Return _UncRDtype
        End Get
    End Property

    Private Shared _DiskExplorerTest As Boolean
    Shared ReadOnly Property DiskExplorerTest() As Boolean
        Get
            Return _DiskExplorerTest
        End Get
    End Property


    Private Shared _BatPath As String
    Shared ReadOnly Property BatPath() As String
        Get
            Return _BatPath
        End Get
    End Property

    Private Shared _BridgingPath As String
    Shared ReadOnly Property BridgingPath() As String
        Get
            Return _BridgingPath
        End Get
    End Property









    Private Shared _CountDownToNextLoginSessionMinute As Decimal
    Shared ReadOnly Property CountDownToNextLoginSessionMinute() As Decimal
        Get
            Return _CountDownToNextLoginSessionMinute
        End Get
    End Property

    Private Shared _IsUseLDAP As Boolean
    Shared ReadOnly Property IsUseLDAP() As Boolean
        Get
            Return _IsUseLDAP
        End Get
    End Property

    Private Shared _PrintFromServer As Boolean
    Shared ReadOnly Property PrintFromServer() As Boolean
        Get
            Return _PrintFromServer
        End Get
    End Property

    Public Function StartConnectPrinter() As Boolean
        Try
            Dim Paths = HttpContext.Current.Server.MapPath(_BatPath)
            logger.Info("_batpath : " & Paths)
            Dim Runb = System.Diagnostics.Process.Start(Paths)
            logger.Info(Runb.Id)
            Return True
        Catch ex As Exception
            logger.Error("Start Connect Client Printer : " & ex.Message)
            Return False
        End Try
    End Function

    Public Function InitializeDefault() As Boolean

        Try
            _CountDownToNextLoginSessionMinute = CDec(MsSet.SearchSettingName(SettingName:="CountDownToNextLoginSessionMinute").Select(Function(a) a.SettingValue).DefaultIfEmpty(128).FirstOrDefault())

            Return True
        Catch ex As Exception
            logger.Error("Initialize : " & ex.Message)
            Throw New Exception("Failed Initialize " & ex.Message)
        End Try
    End Function
    Public Function InitializeViewBarcode() As Boolean

        Try
            _BarcodeFont = MsSet.SearchSettingName(SettingName:="BFont").Select(Function(a) a.SettingValue).DefaultIfEmpty("Arial").FirstOrDefault()
            _BatPath = MsSet.SearchSettingName(SettingName:="BatPath").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _BridgingPath = MsSet.SearchSettingName(SettingName:="BridgingPath").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()

            Return True
        Catch ex As Exception
            logger.Error("Initialize : " & ex.Message)
            Throw New Exception("Failed Initialize " & ex.Message)
        End Try
    End Function
    Public Function InitializeSMTP() As Boolean

        Try
            Dim UdcSMTP = MsSet.SearchSettingName(SettingName:="EmailSender").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            If String.IsNullOrEmpty(UdcSMTP) Then
                _UdcSMTP = True
                _EmailSender = "Anonymous"
            Else
                If Not UdcSMTP.Contains("@") Then
                    _UdcSMTP = True
                    _EmailSender = "Anonymous"
                Else
                    _UdcSMTP = False
                    _EmailSender = UdcSMTP
                End If
            End If

            _EmailSenderPassword = MsSet.SearchSettingName(SettingName:="EmailSenderPass").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _SmtpServer = MsSet.SearchSettingName(SettingName:="SMTPServer").Select(Function(a) a.SettingValue).DefaultIfEmpty("smtp.google.com").FirstOrDefault()
            _SmtpPort = MsSet.SearchSettingName(SettingName:="SMTPPort").Select(Function(a) a.SettingValue).DefaultIfEmpty("587").FirstOrDefault()
            _IsBodyHtml = CBool(MsSet.SearchSettingName(SettingName:="IsBodyHtml").Select(Function(a) a.SettingValue).DefaultIfEmpty(1).FirstOrDefault())
            _TesterEmail = MsSet.SearchSettingName(SettingName:="TesterEmail").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _SMTPEnableSSL = CBool(MsSet.SearchSettingName(SettingName:="SMTPESSL").Select(Function(a) a.SettingValue).DefaultIfEmpty(1).FirstOrDefault())
            _SMTPDelivMet = DirectCast([Enum].Parse(GetType(SmtpDeliveryMethod), MsSet.SearchSettingName(SettingName:="SMTPDM").Select(Function(a) a.SettingValue).DefaultIfEmpty("Network").FirstOrDefault(), True), SmtpDeliveryMethod)
            logger.Info(_SMTPDelivMet)
            Return True
        Catch ex As Exception
            logger.Error("Initialize SMTP : " & ex.Message)
            Throw New Exception("Failed InitializeSMTP " & ex.Message)
        End Try
    End Function
    Public Function InitializePrintBarcode() As Boolean

        Try
            _UncPrinterPath = MsSet.SearchSettingName(SettingName:="UncPrinterPath").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _UncPrinterUser = MsSet.SearchSettingName(SettingName:="UncPrinterUser").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _UncPrinterPassword = MsSet.SearchSettingName(SettingName:="UncPrinterPassword").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _UncPrinterDomain = MsSet.SearchSettingName(SettingName:="UncPrinterDomain").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _UncRScope = MsSet.SearchSettingName(SettingName:="UncScope").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _UncRType = MsSet.SearchSettingName(SettingName:="UncType").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _UncRDtype = MsSet.SearchSettingName(SettingName:="UncDT").Select(Function(a) a.SettingValue).DefaultIfEmpty(String.Empty).FirstOrDefault()
            _DiskExplorerTest = CBool(MsSet.SearchSettingName(SettingName:="DiskExplorerTest").Select(Function(a) a.SettingValue).DefaultIfEmpty(0).FirstOrDefault())
            _PrintFromServer = CBool(MsSet.SearchSettingName(SettingName:="PrintFromServer").Select(Function(a) a.SettingValue).DefaultIfEmpty(0).FirstOrDefault())
            If _PrintFromServer Then
                StartConnectPrinter()
            End If

            Return True
        Catch ex As Exception
            logger.Error("Initialize Print Barcode : " & ex.Message)
            Throw New Exception("Failed InitializePrintBarcode " & ex.Message)
        End Try
    End Function
    Public Enum ResourceScope As Integer
        Connected = 1
        GlobalNetwork
        Remembered
        Recent
        Context
    End Enum
    Public Enum ResourceType As Integer
        Any = 0
        Disk = 1
        Print = 2
        Reserved = 8
    End Enum

    Public Enum ResourceDisplaytype As Integer
        Generic = &H0
        Domain = &H1
        Server = &H2
        Share = &H3
        File = &H4
        Group = &H5
        Network = &H6
        Root = &H7
        Shareadmin = &H8
        Directory = &H9
        Tree = &HA
        Ndscontainer = &HB
    End Enum

    Public Shared Function Encrypt(ByVal cleanString As String, ByVal cleansalt As String) As String
        Dim h As New Hash(Hash.Provider.SHA1)
        Dim d As New Data(cleanString)
        Dim salt As New Data(cleansalt)
        h.Calculate(d, salt)
        Return h.Value.ToBase64
    End Function

    Public Shared Function ConvertToDate(ByVal strFormat As String, ByVal strDate As String) As DateTime
        Dim formats(0) As String
        formats(0) = strFormat
        Try
            Return DateTime.ParseExact(strDate, formats, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal)
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Shared Function ExecuteDataSet(ByVal sqlCmd As String) As DataSet
        Dim ds As New DataSet
        Try
            Using SqlConn As New SqlConnection(GetConnectionString)
                If SqlConn.State = ConnectionState.Closed Then
                    SqlConn.Open()
                End If

                Dim da As New SqlDataAdapter(sqlCmd, SqlConn)
                da.Fill(ds)
            End Using
        Catch ex As Exception
            Throw
        End Try
        Return ds
    End Function

    Public Function CekLastLoginUser(ByVal userName As String) As Dictionary(Of Integer, Dictionary(Of String, DateTime))

        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlReader As SqlDataReader
        Dim Result As New Dictionary(Of Integer, Dictionary(Of String, DateTime))
        Dim ResultChild As New Dictionary(Of String, DateTime)
        Try
            Dim SqlCmd As New SqlCommand

            If SqlConn.State <> ConnectionState.Open Then
                SqlConn.Open()
            End If

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.Parameters.Add("@UserName", SqlDbType.VarChar, 50).Value = Trim(userName)
            SqlCmd.CommandText = "select TOP 1 Pk_User,IpAddress_User, LastLogin_User from Sys_User where Username_User =@UserName;"
            SqlCmd.Connection = SqlConn
            SqlReader = SqlCmd.ExecuteReader
            Do While SqlReader.Read()
                ResultChild.Add(SqlReader.GetString(1), SqlReader.GetDateTime(2))
                Result.Add(SqlReader.GetInt64(0), ResultChild)
            Loop


        Catch ex As Exception

        Finally
            SqlReader.Close()
            SqlConn.Close()

        End Try
        Return Result
    End Function

    Public Function AfterPrint(ByVal PkAsset As String, ByVal isVersion As String) As Boolean
        Try

            Dim constr As String = OverrideVariable._TPMConnectionString
            Dim con As New SqlConnection(constr)
            Dim cmd As New SqlCommand()
            Try
                If con.State <> ConnectionState.Open Then
                    con.Open()
                End If
                cmd.CommandType = CommandType.Text
                cmd.CommandText = "update Ms_FixedAsset set isPrinted = 1, VersionPrinted = 1 + " + isVersion.ToString + " where Pk_FixedAsset = " + PkAsset
                cmd.Connection = con
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                Throw New Exception("Error Update After Print : " & ex.Message)
            Finally
                con.Close()
            End Try
            Return True
        Catch ex As Exception
            Throw New Exception(ex.Message)
            Return False
        End Try
    End Function

End Class


Public Class Impersonate
    Private ReadOnly logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Private ReadOnly MsSet As New MsSetting
    Private Shared _ConnString As String = OverrideVariable._TPMConnectionString

    Private ReadOnly LOGON32_LOGON_INTERACTIVE As Integer = 2
    Private ReadOnly LOGON32_PROVIDER_DEFAULT As Integer = 0
    Private impersonationContext As WindowsImpersonationContext

    Declare Function LogonUserA Lib "advapi32.dll" (ByVal lpszUsername As String,
                            ByVal lpszDomain As String,
                            ByVal lpszPassword As String,
                            ByVal dwLogonType As Integer,
                            ByVal dwLogonProvider As Integer,
                            ByRef phToken As IntPtr) As Integer

    Declare Auto Function DuplicateToken Lib "advapi32.dll" (
                            ByVal ExistingTokenHandle As IntPtr,
                            ByVal ImpersonationLevel As Integer,
                            ByRef DuplicateTokenHandle As IntPtr) As Integer

    Declare Auto Function RevertToSelf Lib "advapi32.dll" () As Long
    Declare Auto Function CloseHandle Lib "kernel32.dll" (ByVal handle As IntPtr) As Long

    Public Function impersonateValidUser(ByVal userName As String,
    ByVal domain As String, ByVal password As String) As Boolean

        Dim tempWindowsIdentity As WindowsIdentity
        Dim token As IntPtr = IntPtr.Zero
        Dim tokenDuplicate As IntPtr = IntPtr.Zero
        impersonateValidUser = False

        If RevertToSelf() Then
            If LogonUserA(userName, domain, password, LOGON32_LOGON_INTERACTIVE,
                        LOGON32_PROVIDER_DEFAULT, token) <> 0 Then
                If DuplicateToken(token, 2, tokenDuplicate) <> 0 Then
                    tempWindowsIdentity = New WindowsIdentity(tokenDuplicate)
                    impersonationContext = tempWindowsIdentity.Impersonate()
                    If Not impersonationContext Is Nothing Then
                        impersonateValidUser = True
                    End If
                End If
            End If
        End If
        If Not tokenDuplicate.Equals(IntPtr.Zero) Then
            CloseHandle(tokenDuplicate)
        End If
        If Not token.Equals(IntPtr.Zero) Then
            CloseHandle(token)
        End If
    End Function

    Public Sub undoImpersonation()
        impersonationContext.Undo()
    End Sub
End Class

