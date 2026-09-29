Imports System.IO
Public Class FileViewer
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Try
            ' Define the name/path of the file you want to view
            Dim fileName As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("FileName"))
            Dim filePath As String = Server.MapPath("~/dist/uploadfile/" & fileName)

            ' Verify if the file exists on the server
            If File.Exists(filePath) Then
                Dim fileInf As New FileInfo(filePath)

                ' Clean the response buffer
                Response.Clear()
                Response.ClearHeaders()
                Response.ClearContent()

                ' Inform the browser to try displaying the file inline instead of downloading it
                Response.AddHeader("Content-Disposition", "inline; filename=" & fileInf.Name)
                Response.AddHeader("Content-Length", fileInf.Length.ToString())

                ' Map extension to proper ContentType (MIME type)
                Response.ContentType = GetMimeType(fileInf.Extension)

                ' Write the file directly to the HTTP stream and finish the response
                Response.WriteFile(fileInf.FullName)
                Response.Flush()
                Response.End()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = "File not found."
            End If

        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

    ' Helper function to match file extensions to browser-friendly MIME types
    Private Function GetMimeType(ByVal extension As String) As String
        Select Case extension.ToLower()
            Case ".pdf"
                Return "application/pdf"
            Case ".txt"
                Return "text/plain"
            Case ".jpg", ".jpeg"
                Return "image/jpeg"
            Case ".png"
                Return "image/png"
            Case ".gif"
                Return "image/gif"
            Case Else
                ' Fallback for unknown file types (forces a download)
                Return "application/octet-stream"
        End Select
    End Function

End Class