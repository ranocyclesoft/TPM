Imports System.Data.SqlClient

Public Class TrServiceOrderTerm
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ToString
    Dim _Pk As Integer
    Dim _CodeSO As String
    Dim _DateTerm As Date
    Dim _LevelTerm As Integer
    Dim _DescriptionTerm As String
    Dim _PercentTerm As Double
    Dim _ValueTerm As Decimal
    Dim _Result As String
    Dim _PkTerm As Integer

#End Region

#Region "Property"
    Public Property Pk() As Integer
        Get
            Pk = _Pk
        End Get
        Set(ByVal value As Integer)
            _Pk = value
        End Set
    End Property

    Public Property DateTerm() As Date
        Get
            DateTerm = _DateTerm
        End Get
        Set(ByVal value As Date)
            _DateTerm = value
        End Set
    End Property

    Public Property LevelTerm() As Integer
        Get
            LevelTerm = _LevelTerm
        End Get
        Set(ByVal value As Integer)
            _LevelTerm = value
        End Set
    End Property

    Public Property DescriptionTerm() As String
        Get
            DescriptionTerm = _DescriptionTerm
        End Get
        Set(ByVal value As String)
            _DescriptionTerm = value
        End Set
    End Property

    Public Property PercentTerm() As Double
        Get
            PercentTerm = _PercentTerm
        End Get
        Set(ByVal value As Double)
            _PercentTerm = value
        End Set
    End Property

    Public Property ValueTerm() As Decimal
        Get
            ValueTerm = _ValueTerm
        End Get
        Set(ByVal value As Decimal)
            _ValueTerm = value
        End Set
    End Property

    Public Property Result() As String
        Get
            Result = _Result
        End Get
        Set(ByVal value As String)
            _Result = value
        End Set
    End Property

    Public Property PkTerm() As Integer
        Get
            PkTerm = _PkTerm
        End Get
        Set(ByVal value As Integer)
            _PkTerm = value
        End Set
    End Property

    Public Property CodeSO() As String
        Get
            CodeSO = _CodeSO
        End Get
        Set(ByVal value As String)
            _CodeSO = value
        End Set
    End Property
#End Region

#Region "Retreive"
    Public Function CheckServiceOrderTerm(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceOrderTerm_Check @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader()

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Result = SqlDr("Result")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetreiveServiceOrderTerm(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkSO", SqlDbType.VarChar, 50).Value = _CodeSO
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceOrderTerm_RetreiveByPO @FkSO"
            SqlCmd.Connection = SqlConn
            Dim sqlDa As New SqlDataAdapter(SqlCmd)
            sqlDa.Fill(dsData)
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetreiveServiceOrderTerm(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _PkTerm
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "ServiceOrderTerm_RetreiveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader
            While SqlDr.Read
                'If Not IsDBNull(SqlDr("Code_PurchaseOrder")) Then _Code = SqlDr("Code_PurchaseOrder")
                If Not IsDBNull(SqlDr("DueDate_ServiceOrderTerm")) Then _DateTerm = SqlDr("DueDate_ServiceOrderTerm")
                If Not IsDBNull(SqlDr("Level_ServiceOrderTerm")) Then _LevelTerm = SqlDr("Level_ServiceOrderTerm")
                If Not IsDBNull(SqlDr("PaymentValue_ServiceOrderTerm")) Then _ValueTerm = SqlDr("PaymentValue_ServiceOrderTerm")
                If Not IsDBNull(SqlDr("PaymentPercent_ServiceOrderTerm")) Then _PercentTerm = SqlDr("PaymentPercent_ServiceOrderTerm")
                If Not IsDBNull(SqlDr("Description_ServiceOrderTerm")) Then _DescriptionTerm = SqlDr("Description_ServiceOrderTerm")
            End While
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

