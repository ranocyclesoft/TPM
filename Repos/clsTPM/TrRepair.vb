Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrRepair
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _DateRepair As DateTime
    Dim _isSparepartRequest As Boolean
    Dim _FkSparepartRequest As Int64
    Dim _FkVehicleChecker As Int64
    Dim _FkEmployee As Int64
    Dim _Location As String
    Dim _Description As String
    Dim _FkVehicle As Int64
    Dim _FkDriver As Int64
    Dim _dtDetail As DataTable

    Dim _StartDate As DateTime
    Dim _FinishDate As DateTime
    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _Result As Integer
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
    Public Property Code() As String
        Get
            Code = _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property
    Public Property DateRepair() As DateTime
        Get
            DateRepair = _DateRepair
        End Get
        Set(ByVal value As DateTime)
            _DateRepair = value
        End Set
    End Property
    Public Property isSparepartRequest() As Boolean
        Get
            isSparepartRequest = _isSparepartRequest
        End Get
        Set(ByVal value As Boolean)
            _isSparepartRequest = value
        End Set
    End Property
    Public Property FkSparepartRequest() As Int64
        Get
            FkSparepartRequest = _FkSparepartRequest
        End Get
        Set(ByVal value As Int64)
            _FkSparepartRequest = value
        End Set
    End Property
    Public Property FkVehicleChecker() As Int64
        Get
            FkVehicleChecker = _FkVehicleChecker
        End Get
        Set(ByVal value As Int64)
            _FkVehicleChecker = value
        End Set
    End Property
    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property
    Public Property FkEmployee() As Int64
        Get
            FkEmployee = _FkEmployee
        End Get
        Set(ByVal value As Int64)
            _FkEmployee = value
        End Set
    End Property
    Public Property Location() As String
        Get
            Location = _Location
        End Get
        Set(ByVal value As String)
            _Location = value
        End Set
    End Property
    Public Property FkVehicle() As Int64
        Get
            FkVehicle = _FkVehicle
        End Get
        Set(ByVal value As Int64)
            _FkVehicle = value
        End Set
    End Property
    Public Property FkDriver() As Int64
        Get
            FkDriver = _FkDriver
        End Get
        Set(ByVal value As Int64)
            _FkDriver = value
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
    Public Property StartDate() As DateTime
        Get
            StartDate = _StartDate
        End Get
        Set(ByVal value As DateTime)
            _StartDate = value
        End Set
    End Property
    Public Property FinishDate() As DateTime
        Get
            FinishDate = _FinishDate
        End Get
        Set(ByVal value As DateTime)
            _FinishDate = value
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

    Public Property Result() As Int64
        Get
            Result = _Result
        End Get
        Set(ByVal value As Int64)
            _Result = value
        End Set
    End Property

#End Region

#Region "Retrieve"
    Public Function CheckRepair(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@fkSparepartRequest", SqlDbType.BigInt).Value = _FkSparepartRequest
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Repair_Check @fkSparepartRequest"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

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
    Public Function RetrieveRepair(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Repair_RetrieveAll @StartDate, @FinishDate"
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

    Public Function RetrieveRepair(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Repair_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Repair")) Then _Code = SqlDr("Code_Repair")
                If Not IsDBNull(SqlDr("Date_Repair")) Then _DateRepair = SqlDr("Date_Repair")
                If Not IsDBNull(SqlDr("Fk_VehicleChecker")) Then _FkVehicleChecker = SqlDr("Fk_VehicleChecker")
                If Not IsDBNull(SqlDr("Fk_SparepartRequest")) Then _FkSparepartRequest = SqlDr("Fk_SparepartRequest")
                If Not IsDBNull(SqlDr("Fk_Employee")) Then _FkEmployee = SqlDr("Fk_Employee")
                If Not IsDBNull(SqlDr("Location")) Then _Location = SqlDr("Location")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
                If Not IsDBNull(SqlDr("Fk_Vehicle")) Then _FkVehicle = SqlDr("Fk_Vehicle")
                If Not IsDBNull(SqlDr("Fk_Driver")) Then _FkDriver = SqlDr("Fk_Driver")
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

#Region "Insert"
    Public Function CreateRepair(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateRepair
            If _FkSparepartRequest > 0 Then
                SqlCmd.Parameters.Add("@isSparepart", SqlDbType.Bit).Value = 1
            Else
                SqlCmd.Parameters.Add("@isSparepart", SqlDbType.Bit).Value = 0
            End If
            SqlCmd.Parameters.Add("@FkSparepartRequest", SqlDbType.BigInt).Value = _FkSparepartRequest
            SqlCmd.Parameters.Add("@FkVehicleChecker", SqlDbType.BigInt).Value = _FkVehicleChecker
            SqlCmd.Parameters.Add("@FkEmploye", SqlDbType.Int).Value = _FkEmployee
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 10).Value = _Location
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.Int).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.Int).Value = _FkDriver

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Repair_Insert @Code, @Date, @isSparepart, @FkSparepartRequest, @FkVehicleChecker, @FkEmploye, @Description, @Location, @FkVehicle, @FkDriver, @PIC, @PICBranch, @PICPosition"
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

#Region "Edit"
    Public Function EditRepair(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateRepair
            If _FkSparepartRequest > 0 Then
                SqlCmd.Parameters.Add("@isSparepart", SqlDbType.Bit).Value = 1
            Else
                SqlCmd.Parameters.Add("@isSparepart", SqlDbType.Bit).Value = 0
            End If
            SqlCmd.Parameters.Add("@FkSparepartRequest", SqlDbType.BigInt).Value = _FkSparepartRequest
            SqlCmd.Parameters.Add("@FkVehicleChecker", SqlDbType.BigInt).Value = _FkVehicleChecker
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.Int).Value = _FkEmployee
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 10).Value = _Location
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.Int).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.Int).Value = _FkDriver

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Repair_Edit @Pk, @Code, @Date, @isSparepart, @FkSparepartRequest, @FkVehicleChecker, @FkEmployee, @Description, @Location, @FkVehicle, @FkDriver, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_Item").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@PkSparepartRequestDetail", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Pk_SparepartRequestDetail").ToString
                    SqlCmd.Parameters.Add("@FkSparepartRequest", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Fk_SparepartRequest").ToString
                    SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Fk_Item").ToString
                    SqlCmd.Parameters.Add("@Qty", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("Qty").ToString
                    SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 200).Value = _dtDetail.Rows(i).Item("Remarks").ToString
                    SqlCmd.Parameters.Add("@isStoring", SqlDbType.Bit).Value = _dtDetail.Rows(i).Item("isStoring").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "SparepartRequestDetail_UpdateStoring @PkSparepartRequestDetail, @FkSparepartRequest, @FkItem, @Qty, @Remarks, @isStoring"
                    SqlCmd.Connection = SqlConn
                    SqlCmd.ExecuteNonQuery()
                End If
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
    Public Function RemoveRepair(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Repair_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
