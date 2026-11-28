Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrVehicleChecker
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _DateVehicleChecker As DateTime
    Dim _FkVehicle As Int64
    Dim _FkDriver As Int64
    Dim _Description As String
    Dim _Garasi As String

    Dim _dtDetail As DataTable
    Dim _FkVehicleChecker As Int64
    Dim _Nomor As String
    Dim _ItemCertified As String
    Dim _QualificationRequirement As String
    Dim _Judgment As Boolean
    Dim _isChecked As Boolean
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

    Public Property DateVehicleChecker() As DateTime
        Get
            DateVehicleChecker = _DateVehicleChecker
        End Get
        Set(ByVal value As DateTime)
            _DateVehicleChecker = value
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
    Public Property Description() As String
        Get
            Description = _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property
    Public Property Nomor() As String
        Get
            Nomor = _Nomor
        End Get
        Set(ByVal value As String)
            _Nomor = value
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
    Public Property ItemCertified() As String
        Get
            ItemCertified = _ItemCertified
        End Get
        Set(ByVal value As String)
            _ItemCertified = value
        End Set
    End Property
    Public Property QualificationRequirement() As String
        Get
            QualificationRequirement = _QualificationRequirement
        End Get
        Set(ByVal value As String)
            _QualificationRequirement = value
        End Set
    End Property
    Public Property Judgment() As Boolean
        Get
            Judgment = _Judgment
        End Get
        Set(ByVal value As Boolean)
            _Judgment = value
        End Set
    End Property
    Public Property isChecked() As Boolean
        Get
            isChecked = _isChecked
        End Get
        Set(ByVal value As Boolean)
            _isChecked = value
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
    Public Property Garasi() As String
        Get
            Garasi = _Garasi
        End Get
        Set(ByVal value As String)
            _Garasi = value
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
    Public Function RetrieveVehicleChecker(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleChecker_RetrieveAll @StartDate, @FinishDate"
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

    Public Function RetrieveVehicleChecker(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleChecker_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_VehicleChecker")) Then _Code = SqlDr("Code_VehicleChecker")
                If Not IsDBNull(SqlDr("Date_VehicleChecker")) Then _DateVehicleChecker = SqlDr("Date_VehicleChecker")
                If Not IsDBNull(SqlDr("Fk_Vehicle")) Then _FkVehicle = SqlDr("Fk_Vehicle")
                If Not IsDBNull(SqlDr("Fk_Driver")) Then _FkDriver = SqlDr("Fk_Driver")
                If Not IsDBNull(SqlDr("Garage")) Then _Garasi = SqlDr("Garage")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function RetrieveVehicleCheckerDetail(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@fkVehicleChecker", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleCheckerDetail_RetrieveByPk @fkVehicleChecker"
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
    Public Function RetrieveVehicleCheckerDetailSparepart(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@fkVehicleChecker", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleCheckerDetailSparePart_RetrieveByPk @fkVehicleChecker"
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
    Public Function RetrieveVehicleCheckerApproved(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleChecker_ApprovedRetrieveAll"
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
    Public Function CreateVehicleChecker(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateVehicleChecker
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.BigInt).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleChecker_Insert @Code, @Date, @FkVehicle, @FkDriver, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Result")) Then _Pk = SqlDr("Result")
            End While

            SqlDr.Close()
            If _Pk > 0 Then
                For i As Integer = 0 To _dtDetail.Rows.Count - 1
                    If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("No").ToString) Then
                        SqlCmd = New SqlCommand
                        SqlCmd.Transaction = SqlTransc
                        SqlCmd.Parameters.Add("@FkVehicleChecker", SqlDbType.BigInt).Value = _Pk
                        SqlCmd.Parameters.Add("@Nomor", SqlDbType.VarChar, 5).Value = _dtDetail.Rows(i).Item("No").ToString
                        SqlCmd.Parameters.Add("@ItemCertified", SqlDbType.VarChar, 100).Value = _dtDetail.Rows(i).Item("ItemCertified").ToString
                        SqlCmd.Parameters.Add("@QualificationRequirement", SqlDbType.VarChar, 250).Value = _dtDetail.Rows(i).Item("QualificationRequirement").ToString
                        SqlCmd.Parameters.Add("@Judgment", SqlDbType.VarChar, 15).Value = _dtDetail.Rows(i).Item("Judgment").ToString
                        SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 250).Value = _dtDetail.Rows(i).Item("Remarks").ToString
                        SqlCmd.Parameters.Add("@isChecked", SqlDbType.Bit).Value = CBool(_dtDetail.Rows(i).Item("isChecked").ToString)
                        SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("FkItem").ToString
                        SqlCmd.Parameters.Add("@Checker", SqlDbType.VarChar, 50).Value = _PICBy
                        SqlCmd.Parameters.Add("@isSparepart", SqlDbType.Bit).Value = CBool(_dtDetail.Rows(i).Item("isSparepart").ToString)

                        SqlCmd.CommandType = CommandType.Text
                        SqlCmd.CommandText = "VehicleCheckerDetail_Insert @FkVehicleChecker, @Nomor, @ItemCertified, @QualificationRequirement, @Judgment, @Remarks, @isChecked, @Checker, @isSparepart, @FkItem"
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
    Public Function EditVehicleChecker(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = _DateVehicleChecker
            SqlCmd.Parameters.Add("@FkVehicle", SqlDbType.BigInt).Value = _FkVehicle
            SqlCmd.Parameters.Add("@FkDriver", SqlDbType.BigInt).Value = _FkDriver
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "VehicleChecker_Edit @Pk, @Code, @Date, @FkVehicle, @FkDriver, @Description, @PIC, @PICBranch, @PICPosition"

            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            For i As Integer = 0 To _dtDetail.Rows.Count - 1
                If Not String.IsNullOrWhiteSpace(_dtDetail.Rows(i).Item("No").ToString) Then
                    SqlCmd = New SqlCommand
                    SqlCmd.Transaction = SqlTransc
                    SqlCmd.Parameters.Add("@FkVehicleChecker", SqlDbType.BigInt).Value = _Pk
                    SqlCmd.Parameters.Add("@Nomor", SqlDbType.VarChar, 5).Value = _dtDetail.Rows(i).Item("No").ToString
                    SqlCmd.Parameters.Add("@ItemCertified", SqlDbType.VarChar, 100).Value = _dtDetail.Rows(i).Item("ItemCertified").ToString
                    SqlCmd.Parameters.Add("@QualificationRequirement", SqlDbType.VarChar, 250).Value = _dtDetail.Rows(i).Item("QualificationRequirement").ToString
                    SqlCmd.Parameters.Add("@Judgment", SqlDbType.VarChar, 15).Value = _dtDetail.Rows(i).Item("Judgment").ToString
                    SqlCmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 250).Value = _dtDetail.Rows(i).Item("Remarks").ToString
                    SqlCmd.Parameters.Add("@isChecked", SqlDbType.Bit).Value = CBool(_dtDetail.Rows(i).Item("isChecked").ToString)
                    SqlCmd.Parameters.Add("@Checker", SqlDbType.VarChar, 50).Value = _PICBy
                    SqlCmd.Parameters.Add("@isSparepart", SqlDbType.Bit).Value = CBool(_dtDetail.Rows(i).Item("isSparepart").ToString)
                    SqlCmd.Parameters.Add("@FkItem", SqlDbType.BigInt).Value = _dtDetail.Rows(i).Item("FkItem").ToString

                    SqlCmd.CommandType = CommandType.Text
                    SqlCmd.CommandText = "VehicleCheckerDetail_Insert @FkVehicleChecker, @Nomor, @ItemCertified, @QualificationRequirement, @Judgment, @Remarks, @isChecked, @Checker, @isSparepart, @FkItem"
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
    Public Function RemoveVehicleChecker(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "VehicleChecker_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
