Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Web

Public Class LoginStruct
    Partial Public Class Param
        Public Property Username As String
        Public Property Password As String
    End Class

    Partial Public Class Result
        Public Property PkLogin As Int64
        Public Property FullName As String
        Public Property Username As String
        Public Property Password As String
        Public Property PasswordSalt As String
        Public Property LastLogin As DateTime?
        Public Property FkUserGroup As Int64?
        Public Property FkBranch As Int64?
        Public Property BranchCode As String
        Public Property BrancName As String
        Public Property FkPosition As Int64?
        Public Property isSysAdmin As Boolean?
        Public Property LoginMenu As New DataSet
        Public Property Token As String
    End Class
    Partial Public Class Settingsparam
        Public Property PasswordExpired As Int64?
        Public Property LockDays As Int64?
        Public Property LockInvalid As Int64?
    End Class
End Class
