Imports System
Imports System.Net
Imports System.Runtime.InteropServices
Imports DWORD = System.UInt32
Imports LPWSTR = System.String
Imports NET_API_STATUS = System.UInt32

Public Class NetworkUploadFile
    Implements IDisposable
    Private _networkName As String
    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Public Function NUF(ByVal networkName As String, ByVal credentials As NetworkCredential, ByVal ReScope As Commonly.ResourceScope,
                        ByVal ResType As Commonly.ResourceType, ByVal ResDisplayType As Commonly.ResourceDisplaytype) As Integer
        _networkName = networkName

        Dim netResource = New NetResource With {
.Scope = ReScope,
.ResourceType = ResType,
.DisplayType = ResDisplayType,
.RemoteName = networkName
}

        Dim userName = If(String.IsNullOrEmpty(credentials.Domain), credentials.UserName, String.Format("{0}\{1}", credentials.Domain, credentials.UserName))

        Return WNetAddConnection2(netResource, credentials.Password, userName, 0)
    End Function

    Protected Overrides Sub Finalize()
        Dispose(False)
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub

    Protected Overridable Sub Dispose(ByVal disposing As Boolean)
        WNetCancelConnection2(_networkName, 0, True)
    End Sub

    <DllImport("mpr.dll")>
    Private Shared Function WNetAddConnection2(ByVal netResource As NetResource, ByVal password As String, ByVal username As String, ByVal flags As Integer) As Integer
    End Function

    <DllImport("mpr.dll")>
    Private Shared Function WNetCancelConnection2(ByVal name As String, ByVal flags As Integer, ByVal force As Boolean) As Integer
    End Function

    <StructLayout(LayoutKind.Sequential)>
    Public Class NetResource
        Public Scope As Commonly.ResourceScope
        Public ResourceType As Commonly.ResourceType
        Public DisplayType As Commonly.ResourceDisplaytype
        Public Usage As Integer
        <MarshalAs(UnmanagedType.LPWStr)>
        Public LocalName As String
        <MarshalAs(UnmanagedType.LPWStr)>
        Public RemoteName As String
        <MarshalAs(UnmanagedType.LPWStr)>
        Public Comment As String
        <MarshalAs(UnmanagedType.LPWStr)>
        Public Provider As String
    End Class


End Class

Public Class UNCAccess
    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Friend Structure USE_INFO_2
        Friend ui2_local As LPWSTR
        Friend ui2_remote As LPWSTR
        Friend ui2_password As LPWSTR
        Friend ui2_status As DWORD
        Friend ui2_asg_type As DWORD
        Friend ui2_refcount As DWORD
        Friend ui2_usecount As DWORD
        Friend ui2_username As LPWSTR
        Friend ui2_domainname As LPWSTR
    End Structure

    <DllImport("NetApi32.dll", SetLastError:=True, CharSet:=CharSet.Unicode)>
    Friend Shared Function NetUseAdd(ByVal UncServerName As LPWSTR, ByVal Level As DWORD, ByRef Buf As USE_INFO_2, <Out> ByRef ParmError As DWORD) As NET_API_STATUS
    End Function

    <DllImport("NetApi32.dll", SetLastError:=True, CharSet:=CharSet.Unicode)>
    Friend Shared Function NetUseDel(ByVal UncServerName As LPWSTR, ByVal UseName As LPWSTR, ByVal ForceCond As DWORD) As NET_API_STATUS
    End Function

    Private sUNCPath As String
    Private sUser As String
    Private sPassword As String
    Private sDomain As String
    Private iLastError As Integer
    Public Sub New()
    End Sub
    Public Sub New(ByVal UNCPath As String, ByVal User As String, ByVal Domain As String, ByVal Password As String)
        login(UNCPath, User, Domain, Password)
    End Sub
    Public ReadOnly Property LastError As Integer
        Get
            Return iLastError
        End Get
    End Property
    Public Function login(ByVal UNCPath As String, ByVal User As String, ByVal Domain As String, ByVal Password As String) As Boolean
        Try
            sUNCPath = UNCPath
            sUser = User
            sPassword = Password
            sDomain = Domain
            Return NetUseWithCredentials()
        Catch ex As Exception
            logger.Error("Net login : " & ex.Message)
            Return False
        End Try

    End Function
    Private Function NetUseWithCredentials() As Boolean
        Dim returncode As UInteger
        Try
            Dim useinfo As USE_INFO_2 = New USE_INFO_2 With {
                .ui2_remote = sUNCPath,
                .ui2_username = sUser,
                .ui2_domainname = sDomain,
                .ui2_password = sPassword,
                .ui2_asg_type = 0,
                .ui2_usecount = 1
            }
            Dim paramErrorIndex As UInteger
            returncode = NetUseAdd(Nothing, 2, useinfo, paramErrorIndex)
            iLastError = CInt(returncode)
            Return True
        Catch ex As Exception
            logger.Error(ex.Message)
            iLastError = Marshal.GetLastWin32Error()
            Return False
        End Try
    End Function

    Public Function NetUseDelete() As Boolean
        Dim returncode As UInteger
        Try
            returncode = NetUseDel(Nothing, sUNCPath, 2)
            iLastError = CInt(returncode)
            Return returncode = 0
        Catch ex As Exception
            logger.Error("Net DEL : " & ex.Message)
            iLastError = Marshal.GetLastWin32Error()
            Return False
        End Try
    End Function

End Class

Public Class UNCAccessWithCredentials
    Implements IDisposable
    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Friend Structure USE_INFO_2
        Friend ui2_local As LPWSTR
        Friend ui2_remote As LPWSTR
        Friend ui2_password As LPWSTR
        Friend ui2_status As DWORD
        Friend ui2_asg_type As DWORD
        Friend ui2_refcount As DWORD
        Friend ui2_usecount As DWORD
        Friend ui2_username As LPWSTR
        Friend ui2_domainname As LPWSTR
    End Structure

    <DllImport("NetApi32.dll", SetLastError:=True, CharSet:=CharSet.Unicode)>
    Friend Shared Function NetUseAdd(ByVal UncServerName As LPWSTR, ByVal Level As DWORD, ByRef Buf As USE_INFO_2, <Out> ByRef ParmError As DWORD) As NET_API_STATUS
    End Function

    <DllImport("NetApi32.dll", SetLastError:=True, CharSet:=CharSet.Unicode)>
    Friend Shared Function NetUseDel(ByVal UncServerName As LPWSTR, ByVal UseName As LPWSTR, ByVal ForceCond As DWORD) As NET_API_STATUS
    End Function

    Private disposed As Boolean = False
    Private sUNCPath As String = "\\"
    Private sUser As String
    Private sPassword As String
    Private sDomain As String
    Private iLastError As Integer

    Public ReadOnly Property LastError As Integer
        Get
            Return iLastError
        End Get
    End Property

    Public Sub Dispose() Implements IDisposable.Dispose
        Try
            If Not disposed Then
                NetUseDelete()
            End If
        Catch ex As Exception
            logger.Error("Net Dispose : " & ex.Message)
        Finally
            disposed = True
            GC.SuppressFinalize(Me)
        End Try

    End Sub

    Public Function VerifyAccessWithCredentials(ByVal UNCPath As String, ByVal user As String, ByVal domain As String, ByVal password As String) As Boolean
        sUNCPath = UNCPath
        sUser = user
        sPassword = password
        sDomain = domain
        Return NetUseWithCredentials()
    End Function

    Public Function NetUseWithCredentials(ByVal UNCPath As String, ByVal user As String, ByVal domain As String, ByVal password As String) As Boolean
        Try
            UNCPath = UNCPath.Replace("/", "\")
            UNCPath.Split("\"c).Where(Function(a) a.Length > 0).ToList.ForEach(Function(a)
                                                                                   sUNCPath += a & "\"
                                                                               End Function)

            sUser = user
            sPassword = password
            sDomain = domain
            Return NetUseWithCredentials()
        Catch ex As Exception
            logger.Error("Wrong Path : " & sUNCPath & " | W/Error : " & ex.Message)
            Return False
        End Try

    End Function

    Private Function NetUseWithCredentials() As Boolean
        Dim returncode As UInteger
        Try
            Dim useinfo As New USE_INFO_2 With {
                .ui2_remote = sUNCPath,
                .ui2_username = sUser,
                .ui2_domainname = sDomain,
                .ui2_password = sPassword,
                .ui2_asg_type = 2,
                .ui2_usecount = 1
            }
            Dim paramErrorIndex As UInteger
            returncode = NetUseAdd(Nothing, 2, useinfo, paramErrorIndex)
            iLastError = CInt(returncode)
            logger.Error("Return Code : " & returncode)
            Return returncode = CBool(1)
        Catch ex As Exception
            logger.Error("Net UseWCre : " & ex.Message)
            iLastError = Marshal.GetLastWin32Error()
            Return False
        End Try
    End Function

    Public Function NetUseDelete() As Boolean
        Dim returncode As UInteger
        Try
            returncode = NetUseDel(Nothing, sUNCPath, 2)
            iLastError = CInt(returncode)
            Return returncode = 0
        Catch ex As Exception
            logger.Error("Net Del : " & ex.Message)
            iLastError = Marshal.GetLastWin32Error()
            Return False
        End Try
    End Function

    Protected Overrides Sub Finalize()
        Dispose()
    End Sub
End Class


