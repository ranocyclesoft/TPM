Imports System
Imports System.Web
Imports Neodynamic.SDK.Web


Public Class WebClientPrintAPI : Implements IHttpHandler


    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        Dim sessionID As String = ""
        If (context.Request("sid") IsNot Nothing) Then
            sessionID = context.Request("sid")
        End If
        Dim queryString As String = context.Request.Url.Query

        Try
            Dim prType As RequestType = WebClientPrint.GetProcessRequestType(queryString)

            If prType = RequestType.GenPrintScript OrElse prType = RequestType.GenWcppDetectScript Then
                Dim script As Byte() = WebClientPrint.GenerateScript(context.Request.Url.AbsoluteUri.Replace(queryString, ""), queryString)

                context.Response.ContentType = "text/javascript"
                context.Response.BinaryWrite(script)
            ElseIf prType = RequestType.ClientSetWcppVersion Then
                Dim wcppVersion As String = context.Request("wcppVer")
                If String.IsNullOrEmpty(wcppVersion) Then
                    wcppVersion = "1.0.0.0"
                End If

                context.Application.Set(sessionID & "wcppInstalled", wcppVersion)
            ElseIf prType = RequestType.ClientSetInstalledPrinters Then
                Dim printers As String = context.Request("printers")
                If Not String.IsNullOrEmpty(printers) Then
                    printers = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(printers))
                End If

                context.Application.Set(sessionID & "printers", printers)

            ElseIf prType = RequestType.ClientSetInstalledPrintersInfo Then
                Dim printersInfo As String = context.Request.Form("printersInfoContent")
                If Not String.IsNullOrEmpty(printersInfo) Then
                    printersInfo = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(printersInfo))
                End If

                context.Application.Set(sessionID & "printersInfo", printersInfo)

            ElseIf prType = RequestType.ClientGetWcppVersion Then
                Dim sidWcppVersion As Boolean = (context.Application(sessionID & "wcppInstalled") IsNot Nothing)

                context.Response.ContentType = "text/plain"
                If (sidWcppVersion) Then
                    context.Response.Write(context.Application(sessionID & "wcppInstalled").ToString())
                End If

            ElseIf prType = RequestType.ClientGetInstalledPrinters Then
                Dim sidHasPrinters As Boolean = (context.Application(sessionID & "printers") IsNot Nothing)

                context.Response.ContentType = "text/plain"

                If (sidHasPrinters) Then
                    context.Response.Write(context.Application(sessionID & "printers").ToString())
                End If

            ElseIf prType = RequestType.ClientGetInstalledPrintersInfo Then
                Dim sidHasPrinters As Boolean = (context.Application(sessionID & "printersInfo") IsNot Nothing)

                context.Response.ContentType = "text/plain"

                If (sidHasPrinters) Then
                    context.Response.Write(context.Application(sessionID & "printersInfo").ToString())
                End If
            End If
        Catch ex As Exception
            context.Response.StatusCode = 500
            context.Response.ContentType = "text/plain"
            context.Response.Write(ex.Message + " - " + ex.StackTrace)
        End Try



    End Sub


    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class


Public Class StoreImageFileHandler : Implements IHttpHandler

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest

        Dim randFileName As String = "QNB-BCODEP-" + Guid.NewGuid().ToString()
        System.Web.HttpContext.Current.Application(randFileName) = System.Web.HttpContext.Current.Request.Form("base64ImageContent")
        context.Response.ContentType = "text/plain"
        context.Response.Write(randFileName)

    End Sub


    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class

Public Class PrintHtmlCardHandler : Implements IHttpHandler

    Public Sub ProcessRequest(ByVal context As HttpContext) Implements IHttpHandler.ProcessRequest
        If WebClientPrint.ProcessPrintJob(context.Request.Url.Query) Then

            Dim imageFileName As String = context.Server.UrlDecode(context.Request("imageFileName"))
            Dim useDefaultPrinter As Boolean = (context.Request("useDefaultPrinter") = "checked")
            Dim printerName As String = context.Server.UrlDecode(context.Request("printerName"))
            Dim fileName As String = imageFileName + "-PW=3.125-PH=4.17" + ".png"
            Dim file As New PrintFile(Convert.FromBase64String(DirectCast(context.Application(imageFileName), String)), fileName)
            Dim cpj As New ClientPrintJob()
            cpj.PrintFile = file
            If (useDefaultPrinter OrElse printerName = "null") Then
                cpj.ClientPrinter = New DefaultPrinter()
            Else
                cpj.ClientPrinter = New InstalledPrinter(System.Web.HttpUtility.UrlDecode(printerName))
            End If

            context.Response.ContentType = "application/octet-stream"
            context.Response.BinaryWrite(cpj.GetContent())
            context.Response.End()
        End If

    End Sub


    Public ReadOnly Property IsReusable() As Boolean Implements IHttpHandler.IsReusable
        Get
            Return False
        End Get
    End Property

End Class