Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

Public Class Secure
    Public Shared Function Encrypt(ByVal toEncrypt As String) As String
        Return SEncrypt(toEncrypt)
    End Function

    Public Shared Function Decrypt(ByVal toDecrpty As String) As String
        Return SDecrypt(toDecrpty)
    End Function

    Protected Shared Function GetHash(ByVal inputString As String) As Byte()
        inputString = If(String.IsNullOrEmpty(inputString), "BANGKE!", inputString)

        Using algorithm As HashAlgorithm = SHA256.Create()
            Return algorithm.ComputeHash(Encoding.UTF8.GetBytes(inputString))
        End Using
    End Function

    Protected Shared Function GetHashString(ByVal inputString As String) As String
        Dim sb As StringBuilder = New StringBuilder()

        For Each b As Byte In GetHash(inputString)
            sb.Append(b.ToString("X2"))
        Next

        Return sb.ToString()
    End Function

    Protected Shared Function SEncrypt(ByVal toEncrypt As String) As String
        If String.IsNullOrEmpty(toEncrypt) Then
            Return String.Empty
        End If

        Dim keyArray As Byte()
        Dim toEncryptArray As Byte() = UTF8Encoding.UTF8.GetBytes(toEncrypt)
        Dim tdes As TripleDESCryptoServiceProvider = New TripleDESCryptoServiceProvider()
        Dim hashmd5 As MD5CryptoServiceProvider = New MD5CryptoServiceProvider()
        Dim hashmd51 As MD5CryptoServiceProvider = New MD5CryptoServiceProvider()
        keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(GetHashString("AgassiAGantengYekan")))
        hashmd5.Clear()
        tdes.Key = hashmd51.ComputeHash(AES_Encrypt(keyArray, SHA256.Create().ComputeHash(UTF8Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(AES_Decrypt(Convert.FromBase64String("suV8Fa5HpLKIi2RIR4ocbubgoYMVmRaGYpHInrCGIH4="), SHA256.Create().ComputeHash(UTF8Encoding.UTF8.GetBytes("AgassiAGantengYekan"))))))))
        hashmd51.Clear()
        tdes.Mode = CipherMode.ECB
        tdes.Padding = PaddingMode.PKCS7
        Dim cTransform As ICryptoTransform = tdes.CreateEncryptor()
        Dim resultArray As Byte() = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length)
        tdes.Clear()
        Return Convert.ToBase64String(resultArray, 0, resultArray.Length)
    End Function

    Protected Shared Function SDecrypt(ByVal toDecrpty As String) As String
        If String.IsNullOrEmpty(toDecrpty) Then
            Return String.Empty
        End If

        Dim hashmd5 As MD5CryptoServiceProvider = New MD5CryptoServiceProvider()
        Dim hashmd51 As MD5CryptoServiceProvider = New MD5CryptoServiceProvider()
        Dim tdes As TripleDESCryptoServiceProvider = New TripleDESCryptoServiceProvider()
        Dim keyArray As Byte()
        Dim toDecryptArray As Byte() = Convert.FromBase64String(toDecrpty)
        keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(GetHashString("AgassiAGantengYekan")))
        hashmd5.Clear()
        tdes.Key = hashmd51.ComputeHash(AES_Encrypt(keyArray, SHA256.Create().ComputeHash(UTF8Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(AES_Decrypt(Convert.FromBase64String("suV8Fa5HpLKIi2RIR4ocbubgoYMVmRaGYpHInrCGIH4="), SHA256.Create().ComputeHash(UTF8Encoding.UTF8.GetBytes("AgassiAGantengYekan"))))))))
        hashmd51.Clear()
        tdes.Mode = CipherMode.ECB
        tdes.Padding = PaddingMode.PKCS7
        Dim cTransform As ICryptoTransform = tdes.CreateDecryptor()
        Dim resultArray As Byte() = cTransform.TransformFinalBlock(toDecryptArray, 0, toDecryptArray.Length)
        tdes.Clear()
        Return UTF8Encoding.UTF8.GetString(resultArray)
    End Function

    Protected Shared Function AES_Encrypt(ByVal bytesToBeEncrypted As Byte(), ByVal passwordBytes As Byte()) As Byte()
        Dim encryptedBytes As Byte() = Nothing
        Dim saltBytes As Byte() = New Byte() {0, 4, 6, 4, 5, 5, 1, 0}

        Using ms As MemoryStream = New MemoryStream()

            Using AES As RijndaelManaged = New RijndaelManaged()
                AES.KeySize = 256
                AES.BlockSize = 128
                Dim key = New Rfc2898DeriveBytes(passwordBytes, saltBytes, 1000)
                AES.Key = key.GetBytes(AES.KeySize / 8)
                AES.IV = key.GetBytes(AES.BlockSize / 8)
                AES.Mode = CipherMode.CBC

                Using cs = New CryptoStream(ms, AES.CreateEncryptor(), CryptoStreamMode.Write)
                    cs.Write(bytesToBeEncrypted, 0, bytesToBeEncrypted.Length)
                    cs.Close()
                End Using

                encryptedBytes = ms.ToArray()
            End Using
        End Using

        Return encryptedBytes
    End Function

    Protected Shared Function AES_Decrypt(ByVal bytesToBeDecrypted As Byte(), ByVal passwordBytes As Byte()) As Byte()
        Dim decryptedBytes As Byte() = Nothing
        Dim saltBytes As Byte() = New Byte() {0, 4, 6, 4, 5, 5, 1, 0}

        Using ms As MemoryStream = New MemoryStream()

            Using AES As RijndaelManaged = New RijndaelManaged()
                AES.KeySize = 256
                AES.BlockSize = 128
                Dim key = New Rfc2898DeriveBytes(passwordBytes, saltBytes, 1000)
                AES.Key = key.GetBytes(AES.KeySize / 8)
                AES.IV = key.GetBytes(AES.BlockSize / 8)
                AES.Mode = CipherMode.CBC

                Using cs = New CryptoStream(ms, AES.CreateDecryptor(), CryptoStreamMode.Write)
                    cs.Write(bytesToBeDecrypted, 0, bytesToBeDecrypted.Length)
                    cs.Close()
                End Using

                decryptedBytes = ms.ToArray()
            End Using
        End Using

        Return decryptedBytes
    End Function
End Class
