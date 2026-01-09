Public Class PrintBarcodeStruct
    Partial Public Class Param
        Public Property Where As String
        Public Property CurrentPage As Int64
        Public Property Order As String
    End Class

    Partial Public Class Result
        Public Property Pk_FixedAsset As String
        Public Property FACode As String
        Public Property Name_FixedAsset As String
        Public Property Date_FixedAsset As DateTime?
        Public Property Name_Branch As String
        Public Property BenefitPeriod_FixedAsset As Int64?
        Public Property AcquisitionPrice_FixedAsset As Decimal?
        Public Property isPrinted As Boolean?
        Public Property Name_ItemGroup As String
        Public Property Type_FixedAsset As String
        Public Property Active_FixedAsset As Int64?
    End Class

    Partial Public Class AfterPrintParam
        Public Property PK As String
        Public Property VersionPrinted As Integer
    End Class
    Partial Public Class AfterPrintResult
        Public Property Updated As Boolean
    End Class
End Class
