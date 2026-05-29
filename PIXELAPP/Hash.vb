
Module Hash
    Public Function Hashing(password As String) As String
        Using sha As System.Security.Cryptography.SHA256 =
        System.Security.Cryptography.SHA256.Create()

            Dim bytes As Byte() = System.Text.Encoding.UTF8.GetBytes(password)
            Dim hash As Byte() = sha.ComputeHash(bytes)

            Return Convert.ToBase64String(hash)
        End Using
    End Function

End Module
