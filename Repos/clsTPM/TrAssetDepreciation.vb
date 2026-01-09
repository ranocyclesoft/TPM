Imports System.Data.SqlClient

Public Class TrAssetDepreciation
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Int64
    Dim _Code As String
    Dim _TDate As DateTime
    Dim _FkFixedAsset As Int64
    Dim _AssetType As String
    Dim _DepreciationMethod As String
    Dim _AcquisitionPrice As Decimal
    Dim _AcquisitionValue As Decimal
    Dim _ResidualValue As Decimal
    Dim _BenefitPeriod As Integer
    Dim _ResidualPeriod As Integer
    Dim _ResidueValue As Decimal
    Dim _MonthlyDepreciationValue As Decimal
    Dim _dtDetail As DataTable
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _Name As String
    Dim _DateAsset As DateTime
    Dim _isActive As Boolean
    Dim _SearchCount As Integer
    Dim _OrderTerm As String
    Dim _strSearch1 As String
    Dim _dtSearch1 As String
    Dim _SearchTerm As String
    Dim _CurrentPage As Integer
    Dim _UserFixedAsset As String
    Dim _FaStatusName As String
    Dim _LastStatus As String
    Dim _DescriptionFixedAsset As String
    Dim _Branch As String
    Dim _FixedAssetCode As String

#End Region

#Region "Property"
    Public Property Pk() As Int64
        Get
            Pk = _Pk
        End Get
        Set(ByVal value As Int64)
            _Pk = value
        End Set
    End Property

    Public Property FixedAssetCode() As String
        Get
            FixedAssetCode = _FixedAssetCode
        End Get
        Set(ByVal value As String)
            _FixedAssetCode = value
        End Set
    End Property


    Public Property Code() As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property
    Public Property Name() As String
        Get
            Name = _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property
    Public Property DateAsset() As String
        Get
            DateAsset = _DateAsset
        End Get
        Set(ByVal value As String)
            _DateAsset = value
        End Set
    End Property

    Public Property TDate() As DateTime
        Get
            TDate = _TDate
        End Get
        Set(ByVal value As DateTime)
            _TDate = value
        End Set
    End Property

    Public Property FkFixedAsset() As Int64
        Get
            FkFixedAsset = _FkFixedAsset
        End Get
        Set(ByVal value As Int64)
            _FkFixedAsset = value
        End Set
    End Property

    Public Property AssetType() As String
        Get
            AssetType = _AssetType
        End Get
        Set(ByVal value As String)
            _AssetType = value
        End Set
    End Property

    Public Property DepreciationMethod() As String
        Get
            DepreciationMethod = _DepreciationMethod
        End Get
        Set(ByVal value As String)
            _DepreciationMethod = value
        End Set
    End Property

    Public Property AcquisitionPrice() As String
        Get
            AcquisitionPrice = _AcquisitionPrice
        End Get
        Set(ByVal value As String)
            _AcquisitionPrice = value
        End Set
    End Property

    Public Property AcquisitionValue() As String
        Get
            AcquisitionValue = _AcquisitionValue
        End Get
        Set(ByVal value As String)
            _AcquisitionValue = value
        End Set
    End Property

    Public Property ResidualValue() As String
        Get
            ResidualValue = _ResidualValue
        End Get
        Set(ByVal value As String)
            _ResidualValue = value
        End Set
    End Property

    Public Property ResidualPeriod() As String
        Get
            ResidualPeriod = _ResidualPeriod
        End Get
        Set(ByVal value As String)
            _ResidualPeriod = value
        End Set
    End Property

    Public Property ResidueValue() As String
        Get
            ResidueValue = _ResidueValue
        End Get
        Set(ByVal value As String)
            _ResidueValue = value
        End Set
    End Property

    Public Property BenefitPeriod() As Integer
        Get
            BenefitPeriod = _BenefitPeriod
        End Get
        Set(ByVal value As Integer)
            _BenefitPeriod = value
        End Set
    End Property

    Public Property MonthlyDepreciationValue() As String
        Get
            MonthlyDepreciationValue = _MonthlyDepreciationValue
        End Get
        Set(ByVal value As String)
            _MonthlyDepreciationValue = value
        End Set
    End Property

    Public Property dtDetail() As DataTable
        Get
            dtDetail = _dtDetail
        End Get
        Set(ByVal value As DataTable)
            _dtDetail = value
        End Set
    End Property

    Public Property PICBranch() As Int64
        Get
            PICBranch = _PICBranch
        End Get
        Set(ByVal value As Int64)
            _PICBranch = value
        End Set
    End Property

    Public Property PICPosition() As Int64
        Get
            PICPosition = _PICPosition
        End Get
        Set(ByVal value As Int64)
            _PICPosition = value
        End Set
    End Property

    Public Property PICBy() As String
        Get
            PICBy = _PICBy
        End Get
        Set(ByVal value As String)
            _PICBy = value
        End Set
    End Property

    Public Property PICDate() As DateTime
        Get
            PICDate = _PICDate
        End Get
        Set(ByVal value As DateTime)
            _PICDate = value
        End Set
    End Property

    Public Property SearchCount() As Integer
        Get
            SearchCount = _SearchCount
        End Get
        Set(ByVal value As Integer)
            _SearchCount = value
        End Set
    End Property

    Public Property strSearch1() As String
        Get
            strSearch1 = _strSearch1
        End Get
        Set(ByVal value As String)
            _strSearch1 = value
        End Set
    End Property

    Public Property dtSearch1() As String
        Get
            dtSearch1 = _dtSearch1
        End Get
        Set(ByVal value As String)
            _dtSearch1 = value
        End Set
    End Property

    Public Property SearchTerm() As String
        Get
            SearchTerm = _SearchTerm
        End Get
        Set(ByVal value As String)
            _SearchTerm = value
        End Set
    End Property

    Public Property CurrentPage() As Integer
        Get
            CurrentPage = _CurrentPage
        End Get
        Set(ByVal value As Integer)
            _CurrentPage = value
        End Set
    End Property

    Public Property OrderTerm() As String
        Get
            OrderTerm = _OrderTerm
        End Get
        Set(ByVal value As String)
            _OrderTerm = value
        End Set
    End Property

    Public Property UserFixedAsset() As String
        Get
            UserFixedAsset = _UserFixedAsset
        End Get
        Set(ByVal value As String)
            _UserFixedAsset = value
        End Set
    End Property

    Public Property FaStatusName() As String
        Get
            FaStatusName = _FaStatusName
        End Get
        Set(ByVal value As String)
            _FaStatusName = value
        End Set
    End Property

    Public Property LastStatus() As String
        Get
            LastStatus = _LastStatus
        End Get
        Set(ByVal value As String)
            _LastStatus = value
        End Set
    End Property

    Public Property DescriptionFixedAsset() As String
        Get
            DescriptionFixedAsset = _DescriptionFixedAsset
        End Get
        Set(ByVal value As String)
            _DescriptionFixedAsset = value
        End Set
    End Property

    Public Property Branch() As String
        Get
            Branch = _Branch
        End Get
        Set(ByVal value As String)
            _Branch = value
        End Set
    End Property

#End Region

#Region "Retrieve"
    Public Function RetrieveAssetDepreciation(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDepreciationHeader_RetrieveAll @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveAssetDepreciation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDepreciationHeader_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_AssetDepreciation")) Then _Code = SqlDr("Code_AssetDepreciation")
                If Not IsDBNull(SqlDr("Name_FixedAsset")) Then _Name = SqlDr("Name_FixedAsset")
                If Not IsDBNull(SqlDr("Date_FixedAsset")) Then _DateAsset = SqlDr("Date_FixedAsset")
                If Not IsDBNull(SqlDr("Date_AssetDepreciationHeader")) Then _TDate = SqlDr("Date_AssetDepreciationHeader")
                'If Not IsDBNull(SqlDr("Fk_FixedAsset")) Then _FkFixedAsset = SqlDr("Fk_FixedAsset")
                If Not IsDBNull(SqlDr("AssetType_AssetDepreciationHeader")) Then _AssetType = SqlDr("AssetType_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("DepreciationMethod_AssetDepreciationHeader")) Then _DepreciationMethod = SqlDr("DepreciationMethod_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("AcquisitionPrice_AssetDepreciationHeader")) Then _AcquisitionPrice = SqlDr("AcquisitionPrice_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("AcquisitionValue_AssetDepreciationHeader")) Then _AcquisitionValue = SqlDr("AcquisitionValue_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("ResidualValue_AssetDepreciationHeader")) Then _ResidualValue = SqlDr("ResidualValue_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("BenefitPeriod_AssetDepreciationHeader")) Then _BenefitPeriod = SqlDr("BenefitPeriod_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("ResidualPeriod_AssetDepreciationHeader")) Then _ResidualPeriod = SqlDr("ResidualPeriod_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("ResidueValue_AssetDepreciationHeader")) Then _ResidueValue = SqlDr("ResidueValue_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("MonthlyDepreciationValue_AssetDepreciationHeader")) Then _MonthlyDepreciationValue = SqlDr("MonthlyDepreciationValue_AssetDepreciationHeader")

                If Not IsDBNull(SqlDr("User_FixedAsset")) Then _UserFixedAsset = SqlDr("User_FixedAsset")
                If Not IsDBNull(SqlDr("FAStatusName")) Then _FaStatusName = SqlDr("FAStatusName")
                If Not IsDBNull(SqlDr("LastStatus")) Then _LastStatus = SqlDr("LastStatus")
                If Not IsDBNull(SqlDr("Description_FixedAsset")) Then _DescriptionFixedAsset = SqlDr("Description_FixedAsset")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _Branch = SqlDr("Name_Branch")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveAssetDepreciationFaCode(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = _FixedAssetCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDepreciationHeader_RetrieveByFaCode @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_AssetDepreciationHeader")) Then _Code = SqlDr("Code_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("Name_FixedAsset")) Then _Name = SqlDr("Name_FixedAsset")
                If Not IsDBNull(SqlDr("Date_FixedAsset")) Then _DateAsset = SqlDr("Date_FixedAsset")
                If Not IsDBNull(SqlDr("Date_AssetDepreciationHeader")) Then _TDate = SqlDr("Date_AssetDepreciationHeader")
                'If Not IsDBNull(SqlDr("Fk_FixedAsset")) Then _FkFixedAsset = SqlDr("Fk_FixedAsset")
                If Not IsDBNull(SqlDr("AssetType_AssetDepreciationHeader")) Then _AssetType = SqlDr("AssetType_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("DepreciationMethod_AssetDepreciationHeader")) Then _DepreciationMethod = SqlDr("DepreciationMethod_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("AcquisitionPrice_AssetDepreciationHeader")) Then _AcquisitionPrice = SqlDr("AcquisitionPrice_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("AcquisitionValue_AssetDepreciationHeader")) Then _AcquisitionValue = SqlDr("AcquisitionValue_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("ResidualValue_AssetDepreciationHeader")) Then _ResidualValue = SqlDr("ResidualValue_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("BenefitPeriod_AssetDepreciationHeader")) Then _BenefitPeriod = SqlDr("BenefitPeriod_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("ResidualPeriod_AssetDepreciationHeader")) Then _ResidualPeriod = SqlDr("ResidualPeriod_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("ResidueValue_AssetDepreciationHeader")) Then _ResidueValue = SqlDr("ResidueValue_AssetDepreciationHeader")
                If Not IsDBNull(SqlDr("MonthlyDepreciationValue_AssetDepreciationHeader")) Then _MonthlyDepreciationValue = SqlDr("MonthlyDepreciationValue_AssetDepreciationHeader")

                If Not IsDBNull(SqlDr("User_FixedAsset")) Then _UserFixedAsset = SqlDr("User_FixedAsset")
                If Not IsDBNull(SqlDr("FAStatusName")) Then _FaStatusName = SqlDr("FAStatusName")
                If Not IsDBNull(SqlDr("LastStatus")) Then _LastStatus = SqlDr("LastStatus")
                If Not IsDBNull(SqlDr("Description_FixedAsset")) Then _DescriptionFixedAsset = SqlDr("Description_FixedAsset")
                If Not IsDBNull(SqlDr("Name_Branch")) Then _Branch = SqlDr("Name_Branch")

            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveAssetDepreciationSearch(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _strSearch1
            SqlCmd.Parameters.Add("@Date", SqlDbType.VarChar, 10).Value = _dtSearch1
            SqlCmd.Parameters.Add("@SearchTerm", SqlDbType.VarChar, 500).Value = _SearchTerm
            SqlCmd.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = _CurrentPage
            SqlCmd.Parameters.Add("@OrderTerm", SqlDbType.VarChar, 100).Value = _OrderTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDepreciationHeader_RetrieveBySearch @Code, @Date, @SearchTerm, @CurrentPage, @OrderTerm"
            SqlCmd.Connection = SqlConn
            Dim SqlDa As New SqlDataAdapter(SqlCmd)
            SqlDa.Fill(dsData)

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

#End Region

#Region "Insert"
    Public Function CreateAssetDepreciation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TDate
            SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@AssetType", SqlDbType.VarChar, 10).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@DepreciationMethod", SqlDbType.VarChar, 50).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@AcquisitionPrice", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@AcquisitionValue", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@ResidualValue", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@BenefitPeriod", SqlDbType.Int).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@ResidualPeriod", SqlDbType.Int).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@ResidueValue", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@MonthlyDepreciationValue", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDepreciationHeader_Insert @Code, @Date, @FkFixedAsset, @AssetType, @DepreciationMethod, @AcquisitionPrice, @AcquisitionValue, @ResidualValue, @BenefitPeriod, @ResidualPeriod, @ResidueValue, @MonthlyDepreciationValue"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkAssetDepreciationHeader", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _dtDetail.Rows(i).Item("Code").ToString
                SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtDetail.Rows(i).Item("Date").ToString
                SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Value").ToString
                SqlCmd.Parameters.Add("@isDepreciation", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isDepreciation").ToString
                SqlCmd.Parameters.Add("@isReValue", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isReValue").ToString
                SqlCmd.Parameters.Add("@isSales", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isSales").ToString
                SqlCmd.Parameters.Add("@isWriteOff", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isWriteOff").ToString
                SqlCmd.Parameters.Add("@isCancel", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isCancel").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetDepreciationDetail_Insert @FkAssetDepreciationHeader, @Code, @Date, @isDepreciation, @isReValue, @isSales, @isWriteOff, @isCancel"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditAssetDepreciation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _TDate
            SqlCmd.Parameters.Add("@FkFixedAsset", SqlDbType.BigInt).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@AssetType", SqlDbType.VarChar, 10).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@DepreciationMethod", SqlDbType.VarChar, 50).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@AcquisitionPrice", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@AcquisitionValue", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@ResidualValue", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@BenefitPeriod", SqlDbType.Int).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@ResidualPeriod", SqlDbType.Int).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@ResidueValue", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.Parameters.Add("@MonthlyDepreciationValue", SqlDbType.Decimal).Value = _FkFixedAsset
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDepreciationHeader_Edit @Pk, @Code, @Date, @FkFixedAsset, @AssetType, @DepreciationMethod, @AcquisitionPrice, @AcquisitionValue, @ResidualValue, @BenefitPeriod, @ResidualPeriod, @ResidueValue, @MonthlyDepreciationValue"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlCmd = New SqlCommand
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@FkAssetDepreciationHeader", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDepreciationDetail_Delete @FkAssetDepreciationHeader"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                SqlCmd = New SqlCommand
                SqlCmd.Transaction = SqlTransc
                SqlCmd.Parameters.Add("@FkAssetDepreciationHeader", SqlDbType.BigInt).Value = _Pk
                SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _dtDetail.Rows(i).Item("Code").ToString
                SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _dtDetail.Rows(i).Item("Date").ToString
                SqlCmd.Parameters.Add("@Value", SqlDbType.Decimal).Value = _dtDetail.Rows(i).Item("Value").ToString
                SqlCmd.Parameters.Add("@isDepreciation", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isDepreciation").ToString
                SqlCmd.Parameters.Add("@isReValue", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isReValue").ToString
                SqlCmd.Parameters.Add("@isSales", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isSales").ToString
                SqlCmd.Parameters.Add("@isWriteOff", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isWriteOff").ToString
                SqlCmd.Parameters.Add("@isCancel", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isCancel").ToString
                SqlCmd.CommandType = CommandType.Text
                SqlCmd.CommandText = "AssetDepreciationDetail_Insert @FkAssetDepreciationHeader, @Code, @Date, @isDepreciation, @isReValue, @isSales, @isWriteOff, @isCancel"
                SqlCmd.Connection = SqlConn
                SqlCmd.ExecuteNonQuery()
            Next

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveAssetDepreciation(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "AssetDepreciationHeader_Delete @Pk, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
#End Region
End Class
