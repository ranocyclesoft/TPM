Imports System.Data.SqlClient
Imports System.Data.SqlDbType

Public Class MsVehicle
#Region "Variable"
    Dim _Pk As Int64
    Dim _Code As String
    Dim _RegisteredName As String
    Dim _STNKNo As String
    Dim _STNKExpiredDate As DateTime
    Dim _KIRNo As String
    Dim _KIRExpiredDate As DateTime
    Dim _FkBrand As Int64
    Dim _Year As String
    Dim _Garage As String
    Dim _FkTrailer As Int64
    Dim _FkContainer As Int64
    Dim _MachineNo As String
    Dim _FrameNo As String
    Dim _Type As String
    Dim _STID As String
    Dim _STIDExpiredDate As DateTime
    Dim _Status As Boolean
    Dim _Description As String
    Dim _Size As String

    Dim _PICBranch As Int64
    Dim _PICPosition As Int64
    Dim _PICBy As String
    Dim _PICDate As DateTime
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
    Public Property RegisteredName() As String
        Get
            RegisteredName = _RegisteredName
        End Get
        Set(ByVal value As String)
            _RegisteredName = value
        End Set
    End Property
    Public Property STNKNo() As String
        Get
            STNKNo = _STNKNo
        End Get
        Set(ByVal value As String)
            _STNKNo = value
        End Set
    End Property
    Public Property STNKExpiredDate() As DateTime
        Get
            STNKExpiredDate = _STNKExpiredDate
        End Get
        Set(ByVal value As DateTime)
            _STNKExpiredDate = value
        End Set
    End Property
    Public Property KIRNo() As String
        Get
            KIRNo = _KIRNo
        End Get
        Set(ByVal value As String)
            _KIRNo = value
        End Set
    End Property
    Public Property KIRExpiredDate() As DateTime
        Get
            KIRExpiredDate = _KIRExpiredDate
        End Get
        Set(ByVal value As DateTime)
            _KIRExpiredDate = value
        End Set
    End Property
    Public Property FkBrand() As Int64
        Get
            FkBrand = _FkBrand
        End Get
        Set(ByVal value As Int64)
            _FkBrand = value
        End Set
    End Property
    Public Property Year() As String
        Get
            Year = _Year
        End Get
        Set(ByVal value As String)
            _Year = value
        End Set
    End Property
    Public Property Garage() As String
        Get
            Garage = _Garage
        End Get
        Set(ByVal value As String)
            _Garage = value
        End Set
    End Property
    Public Property FkTailer() As Int64
        Get
            FkTailer = _FkTrailer
        End Get
        Set(ByVal value As Int64)
            _FkTrailer = value
        End Set
    End Property
    Public Property FkContainer() As Int64
        Get
            FkContainer = _FkContainer
        End Get
        Set(ByVal value As Int64)
            _FkContainer = value
        End Set
    End Property
    Public Property MachineNo() As String
        Get
            MachineNo = _MachineNo
        End Get
        Set(ByVal value As String)
            _MachineNo = value
        End Set
    End Property
    Public Property FrameNo() As String
        Get
            FrameNo = _FrameNo
        End Get
        Set(ByVal value As String)
            _FrameNo = value
        End Set
    End Property
    Public Property Type() As String
        Get
            Type = _Type
        End Get
        Set(ByVal value As String)
            _Type = value
        End Set
    End Property
    Public Property STID() As String
        Get
            STID = _STID
        End Get
        Set(ByVal value As String)
            _STID = value
        End Set
    End Property
    Public Property STIDExpiredDate() As DateTime
        Get
            STIDExpiredDate = _STIDExpiredDate
        End Get
        Set(ByVal value As DateTime)
            _STIDExpiredDate = value
        End Set
    End Property
    Public Property Status() As Boolean
        Get
            Status = _Status
        End Get
        Set(ByVal value As Boolean)
            _Status = value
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
    Public Property Size() As String
        Get
            Size = _Size
        End Get
        Set(ByVal value As String)
            _Size = value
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

    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property

#End Region

#Region "Retrieve"
    Public Function CheckVehicle(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 50).Value = _Code
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_Check @Code"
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

    Public Function RetrieveVehicle(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_RetrieveAll"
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
    Public Function RetrieveVehicle(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Code_Vehicle")) Then _Code = SqlDr("Code_Vehicle")
                If Not IsDBNull(SqlDr("Registered_Name")) Then _RegisteredName = SqlDr("Registered_Name")
                If Not IsDBNull(SqlDr("STNK_No")) Then _STNKNo = SqlDr("STNK_No")
                If Not IsDBNull(SqlDr("STNK_ExpiredDate")) Then _STNKExpiredDate = SqlDr("STNK_ExpiredDate")
                If Not IsDBNull(SqlDr("KIRNo")) Then _KIRNo = SqlDr("KIRNo")
                If Not IsDBNull(SqlDr("KIR_ExpiredDate")) Then _KIRExpiredDate = SqlDr("KIR_ExpiredDate")
                If Not IsDBNull(SqlDr("Fk_Brand")) Then _FkBrand = SqlDr("Fk_Brand")
                If Not IsDBNull(SqlDr("Year")) Then _Year = SqlDr("Year")
                If Not IsDBNull(SqlDr("Garage")) Then _Garage = SqlDr("Garage")
                If Not IsDBNull(SqlDr("Fk_Trailer")) Then _FkTrailer = SqlDr("Fk_Trailer")
                If Not IsDBNull(SqlDr("Fk_Container")) Then _FkContainer = SqlDr("Fk_Container")
                If Not IsDBNull(SqlDr("MachineNo")) Then _MachineNo = SqlDr("MachineNo")
                If Not IsDBNull(SqlDr("FrameNo")) Then _FrameNo = SqlDr("FrameNo")
                If Not IsDBNull(SqlDr("Type")) Then _Type = SqlDr("Type")
                If Not IsDBNull(SqlDr("STID")) Then _STID = SqlDr("STID")
                If Not IsDBNull(SqlDr("STID_ExpiredDate")) Then _STIDExpiredDate = SqlDr("STID_ExpiredDate")
                If Not IsDBNull(SqlDr("Status")) Then _Status = SqlDr("Status")
                If Not IsDBNull(SqlDr("Description")) Then _Description = SqlDr("Description")
                If Not IsDBNull(SqlDr("Size")) Then _Size = SqlDr("Size")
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
    Public Function CreateVehicle(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@RegisteredName", SqlDbType.VarChar, 20).Value = _RegisteredName
            SqlCmd.Parameters.Add("@STNKNo", SqlDbType.VarChar, 50).Value = _STNKNo
            SqlCmd.Parameters.Add("@STNKExpiredDate", SqlDbType.DateTime).Value = _STNKExpiredDate
            SqlCmd.Parameters.Add("@KIRNo", SqlDbType.VarChar, 50).Value = _KIRNo
            If _KIRExpiredDate.ToString("yyyy-MM-dd") = "0001-01-01" Then
                SqlCmd.Parameters.Add("@KIRExpiredDate", SqlDbType.DateTime2).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@KIRExpiredDate", SqlDbType.DateTime).Value = _KIRExpiredDate
            End If
            SqlCmd.Parameters.Add("@FkBrand", SqlDbType.BigInt).Value = _FkBrand
            SqlCmd.Parameters.Add("@Year", SqlDbType.VarChar, 4).Value = _Year
            SqlCmd.Parameters.Add("@Garage", SqlDbType.VarChar, 10).Value = _Garage
            SqlCmd.Parameters.Add("@FkTrailer", SqlDbType.BigInt).Value = _FkTrailer
            SqlCmd.Parameters.Add("@FkContainer", SqlDbType.BigInt).Value = _FkContainer
            SqlCmd.Parameters.Add("@MachineNo", SqlDbType.VarChar, 50).Value = _MachineNo
            SqlCmd.Parameters.Add("@FrameNo", SqlDbType.VarChar, 50).Value = _FrameNo
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _Type
            SqlCmd.Parameters.Add("@STID", SqlDbType.VarChar, 20).Value = _STID
            SqlCmd.Parameters.Add("@STIDExpiredDate", SqlDbType.DateTime).Value = _STIDExpiredDate
            SqlCmd.Parameters.Add("@Status", SqlDbType.Bit).Value = _Status
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, -1).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_Insert @Code, @RegisteredName, @STNKNo, @STNKExpiredDate, @KIRNo, @KIRExpiredDate, @FkBrand, @Year, @Garage , @FkTrailer, @FkContainer, @MachineNo, @FrameNo, @Type, @STID, @STIDExpiredDate, @Status, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message

            Return False
        Finally
            SqlConn.Close()
            SqlConn.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function

#End Region

#Region "Edit"
    Public Function EditVehicle(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Code", SqlDbType.VarChar, 25).Value = _Code
            SqlCmd.Parameters.Add("@RegisteredName", SqlDbType.VarChar, 20).Value = _RegisteredName
            SqlCmd.Parameters.Add("@STNKNo", SqlDbType.VarChar, 50).Value = _STNKNo
            SqlCmd.Parameters.Add("@STNKExpiredDate", SqlDbType.DateTime).Value = _STNKExpiredDate
            SqlCmd.Parameters.Add("@KIRNo", SqlDbType.VarChar, 50).Value = _KIRNo
            If _KIRExpiredDate.ToString("yyyy-MM-dd") = "0001-01-01" Then
                SqlCmd.Parameters.Add("@KIRExpiredDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@KIRExpiredDate", SqlDbType.DateTime).Value = _KIRExpiredDate
            End If
            SqlCmd.Parameters.Add("@FkBrand", SqlDbType.BigInt).Value = _FkBrand
            SqlCmd.Parameters.Add("@Year", SqlDbType.VarChar, 4).Value = _Year
            SqlCmd.Parameters.Add("@Garage", SqlDbType.VarChar, 10).Value = _Garage
            SqlCmd.Parameters.Add("@FkTrailer", SqlDbType.BigInt).Value = _FkTrailer
            SqlCmd.Parameters.Add("@FkContainer", SqlDbType.BigInt).Value = _FkContainer
            SqlCmd.Parameters.Add("@MachineNo", SqlDbType.VarChar, 50).Value = _MachineNo
            SqlCmd.Parameters.Add("@FrameNo", SqlDbType.VarChar, 50).Value = _FrameNo
            SqlCmd.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value = _Type
            SqlCmd.Parameters.Add("@STID", SqlDbType.VarChar, 20).Value = _STID
            If _STIDExpiredDate.ToString("yyyy-MM-dd") = "0001-01-01" Then
                SqlCmd.Parameters.Add("@STIDExpiredDate", SqlDbType.DateTime).Value = DBNull.Value
            Else
                SqlCmd.Parameters.Add("@STIDExpiredDate", SqlDbType.DateTime).Value = _STIDExpiredDate
            End If
            SqlCmd.Parameters.Add("@Status", SqlDbType.Bit).Value = _Status
            SqlCmd.Parameters.Add("@Description", SqlDbType.VarChar, 250).Value = _Description

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition

            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Vehicle_Edit @Pk, @Code, @RegisteredName, @STNKNo, @STNKExpiredDate, @KIRNo, @KIRExpiredDate, @FkBrand, @Year, @Garage, @FkTrailer, @FkContainer, @MachineNo, @FrameNo, @Type, @STID, @STIDExpiredDate, @Status, @Description, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
            SqlConn.Dispose()
            SqlCmd.Dispose()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveVehicle(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Vehicle_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
