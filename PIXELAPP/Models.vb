Module Models
    Public Class User
        Public Property UserID As Integer
        Public Property Name As String
        Public Property Role As String
        Public Property Alamat As String
        Public Property Username As String
        Public Property CreatedAt As DateTime
        Public Property UpdateAt As DateTime
    End Class

    Public Class Product
        Public Property ProductID As Integer
        Public Property Name As String
        Public Property KategoriName As String
        Public Property Vendor As String
    End Class

    Public Class Kategori
        Public Property KategoriID As Integer
        Public Property Name As String
    End Class

    Public Class Tier
        Public Property ProductID As Integer
        Public Property Name As String
    End Class

    Public Class TierModelGet
        Public Property TierID As Integer
        Public Property NameProduct As String
        Public Property KategoriName As String
        Public Property minQty As Integer
        Public Property maxQty As Integer
        Public Property Modal As Integer
        Public Property Price As Integer
    End Class

    Public Class LoginResponse
        Public Property Role As String
    End Class

    Public Class TrxProduct
        Public Property ProductID As Integer
        Public Property ProductName As String
    End Class


    Public Class PriceProduct
        Public Property ProductID As Integer
        Public Property Quantity As Integer
    End Class

    Public Class Harga
        Public Property Price As Integer
    End Class

    Public Class TransactionDetail
        Public Property ProductID As Integer
        Public Property Quantity As Integer
        Public Property Price As Decimal
    End Class

    Public Class Transaction
        Public Property TransactionID As String
        Public Property NamaPelanggan As String
        Public Property Telepone As String
        Public Property DP As Integer
        Public Property Kurang As Integer
        Public Property Detail As List(Of TransactionDetail)
    End Class

    Public Class Balance
        Public Property MutasiID As Integer
        Public Property Nominal As Integer
        Public Property Action As String
        Public Property Description As String
        Public Property UpdateAt As DateTime
    End Class

    Public Class DeliveryList
        Public Property TransactionID As String
        Public Property NamaPelanggan As String
        Public Property Telpon As String
        Public Property Price As String
        Public Property DP As String
        Public Property Kurang As String
        Public Property Status As String
        Public Property CreatedAt As String
        Public Property UpdateAt As String
    End Class

    Public Class DetailList
        Public Property Name As String
        Public Property Quantity As Integer
    End Class


End Module
