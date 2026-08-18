
Public Class Global_asax
    Inherits HttpApplication

    Sub Application_Start(sender As Object, e As EventArgs)
        ' Fires when the application is started
    End Sub

    Sub Application_BeginRequest(ByVal sender As Object, ByVal e As EventArgs)
        ' Fires at the beginning of each request 
        Dim fullOrigionalpath As String = Request.Url.ToString()
        Dim sElements As String() = fullOrigionalpath.Split("/"c)
        Dim sFilePath As String() = sElements(sElements.Length - 1).Split("."c)

        If Not fullOrigionalpath.Contains(".aspx") AndAlso sFilePath.Length = 1 Then
            If Not String.IsNullOrEmpty(sFilePath(0).Trim()) Then
                Context.RewritePath(sFilePath(0) + ".aspx")
            End If
        End If

    End Sub
End Class