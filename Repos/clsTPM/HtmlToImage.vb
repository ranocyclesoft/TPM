Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.Windows.Forms
Imports System.Drawing.Drawing2D
Imports System.IO

Partial Public Class HtmlToImage
    Public Function GenerateBarcodeItemImage(ByVal BarcodeFACode As String, ByVal FACode As String, ByVal FAName As String,
                                             ByVal FALocation As String, ByVal CurrentUser As String) As Web.UI.WebControls.Image
        Try
            If IsFontInstalled(Commonly.BarcodeFont) Then
                Dim imgBarCode As New System.Web.UI.WebControls.Image()
                Using bitMap As New Bitmap(BarcodeFACode.Length * 40, 40)

                    Using graphics_1 As Graphics = Graphics.FromImage(bitMap)
                        Dim oFont As New Font(Commonly.BarcodeFont, 35)
                        Dim point As New PointF(2.0F, 2.0F)
                        Dim blackBrush As New SolidBrush(Color.Black)
                        Dim whiteBrush As New SolidBrush(Color.White)
                        graphics_1.FillRectangle(whiteBrush, 0, 0, bitMap.Width, bitMap.Height)
                        graphics_1.DrawString(BarcodeFACode, oFont, blackBrush, point)
                    End Using

                    Using ms As New MemoryStream()
                        bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                        Dim byteImage As Byte() = ms.ToArray()
                        imgBarCode.ImageUrl = "data:image/png;base64," & Convert.ToBase64String(byteImage)
                    End Using

                End Using
                Return imgBarCode
            Else
                Throw New Exception("Font Not Installed")
            End If
        Catch ex As Exception
            Throw New Exception("Generate Image Failure : " & ex.Message)
        End Try
    End Function
    Public Shared Function IsFontInstalled(ByVal FontName As String) As Boolean
        Using TestFont As Font = New Font(FontName, 10)
            Return CBool(String.Compare(FontName, TestFont.Name, StringComparison.InvariantCultureIgnoreCase) = 0)
        End Using
    End Function
End Class
