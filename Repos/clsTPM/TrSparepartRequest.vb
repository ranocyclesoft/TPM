Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrSparepartRequest
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _DateSparepartRequest As DateTime
    Dim _FkVehicleChecker As Int64
    Dim _FkEmployee As Int64
    Dim _FkDriver As Int64
    Dim _Description As String
    Dim _Location As String
    Dim _FkVehicle As Int64
    Dim _Garasi As String

    Dim _dtDetail As DataTable
    Dim _FkItem As Int64
    Dim _Qty As Int64
    Dim _Remarks As String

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

    Public Property DateSparepartRequest() As DateTime
        Get
            DateSparepartRequest = _DateSparepartRequest
        End Get
        Set(ByVal value As DateTime)
            _DateSparepartRequest = value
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
    Public Property FkEmployee() As Int64
        Get
            FkEmployee = _FkEmployee
        End Get
        Set(ByVal value As Int64)
            _FkEmployee = value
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
    Public Property FkVehicle() As Int64
        Get
            FkVehicle = _FkVehicle
        End Get
        Set(ByVal value As Int64)
            _FkVehicle = value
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
    Public Property Location() As String
        Get
            Location = _Location
        End Get
        Set(ByVal value As String)
            _Location = value
        End Set
    End Property
    Public Property Garasi() As String
        Get
            Garasi = _Garasi
        End Get
        Set(ByVal value As String)
            _Garasi = value
        End Set
    End Property

    Public Property FkItem() As Int64
        Get
            FkItem = _FkItem
        End Get
        Set(ByVal value As Int64)
            _FkItem = value
        End Set
    End Property
    Public Property Qty() As Int64
        Get
            Qty = _Qty
        End Get
        Set(ByVal value As Int64)
            _Qty = value
        End Set
    End Property
    Public Property Remarks() As String
        Get
            Remarks = _Remarks
        End Get
        Set(ByVal value As String)
            _Remarks = value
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

    Public Function CheckSparepartRequest(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@FkVehicleChecker", SqlDbType.BigInt).Value = _FkVehicleChecker
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SparepartRequest_Check @FkVehicleChecker"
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
    Public Function RetrieveSparepartRequest(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SparepartRequest_RetrieveAll @StartDate, @FinishDate"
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

    Public Function RetrieveSparepartRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SparepartRequest_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_SparepartRequest")) Then _Code = SqlDr("Code_SparepartRequest")
                If Not IsDBNull(SqlDr("Date_SparepartRequest")) Then _DateSparepartRequest = SqlDr("Date_SparepartRequest")
                If Not IsDBNull(SqlDr("Fk_VehicleChecker")) Then _FkVehicleChecker = SqlDr("Fk_VehicleChecker")
                If Not IsDBNull(SqlDr("Fk_Employee")) Then _FkEmployee = SqlDr("Fk_Employee")
                If Not IsDBNull(SqlDr("Fk_Driver")) Then _FkDriver = SqlDr("Fk_Driver")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
                If Not IsDBNull(SqlDr("Location")) Then _Location = SqlDr("Location")
                If Not IsDBNull(SqlDr("Fk_Vehicle")) Then _FkVehicle = SqlDr("Fk_Vehicle")
                If Not IsDBNull(SqlDr("Garage")) Then _Garasi = SqlDr("Garage")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveSparepartRequestRepair(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SparepartRequest_RetrieveAllRepair"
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
    Public Function RetrieveSparepartRequestDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@fkSparepartRequest", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SparepartRequestDetail_RetrieveByPk @fkSparepartRequest"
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
    Public Function CreateSparepartRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateSparepartRequest
            SqlCmd.Parameters.Add("@FkVehicleChecker", SqlDbType.BigInt).Value = _FkVehicleChecker
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.BigInt).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 20).Value = _Location

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SparepartRequest_Insert @Code, @Date, @FkVehicleChecker, @FkVehicle, @FkEmployee, @FkDriver, @Location, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("Fk_Item").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkSparepartRequest", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@FkItem", SqlDbType.Int).Value = _dtDetail.Rows(i).Item("Fk_Item").ToString
                        SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = IIf(_dtDetail.Rows(i).Item("Qty").ToString = "", 0, _dtDetail.Rows(i).Item("Qty").ToString)
                        SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 250).Value = _dtDetail.Rows(i).Item("Remarks").ToString

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "SparepartRequestDetail_Insert @FkSparepartRequest, @FkItem, @Qty, @Remarks"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
                Next
            End If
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
    Public Function EditSparepartRequest(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateSparepartRequest
            SqlCmd.Parameters.Add("@FkVehicleChecker", SqlDbType.BigInt).Value = _FkVehicleChecker
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.BigInt).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkEmployee", SqlDbType.BigInt).Value = _FkEmployee
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description
            SqlCmd.Parameters.Add("@Location", SqlDbType.VarChar, 20).Value = _Location

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "SparepartRequest_Edit @Pk, @Code, @Date, @FkVehicleChecker, @FkVehicle, @FkEmployee, @FkDriver, @Location, @Description, @PIC, @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            For Each row As DataRow In _dtDetail.Rows
                ' Check if the row has been deleted before accessing data
                If row.RowState <> DataRowState.Deleted Then
                    ' It is safe to read data here 
                    If Not String.IsNullOrWhiteSpace(row("Fk_Item").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkSparepartRequest", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@FkItem", SqlDbType.Int).Value = CInt(row("Fk_Item").ToString)
                        SqlCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = CInt(IIf(row("Qty").ToString = "", 0, row("Qty").ToString))
                        SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 250).Value = row("Remarks").ToString


                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "SparepartRequestDetail_Insert @FkSparepartRequest, @FkItem, @Qty, @Remarks"
                        SqlCmd.Connection = SqlConn
                        SqlCmd.ExecuteNonQuery()
                    End If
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
    Public Function RemoveSparepartRequest(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "SparepartRequest_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
