Imports System.Configuration

Public Class OverrideVariable
    Public Shared _TPMConnectionString As String = ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()
End Class
