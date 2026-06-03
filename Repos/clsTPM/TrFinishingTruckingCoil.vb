Imports System.Configuration
Imports System.Data.SqlClient

Public Class TrFinishingTruckingCoil
#Region "Variable"
    Dim _Pk As Int64
    Dim _Fk As Int64
    Dim _FkOrderTruckingCoil As Int64
    Dim _ContainerNo As String
    Dim _DateReturn As DateTime
    Dim _LiftOnOff As Decimal
    Dim _UnloadingPrice As Decimal
    Dim _LoadingPrice As Decimal
    Dim _ParkingPrice As Decimal
    Dim _RepairPrice As Decimal
    Dim _AdmPrice As Decimal
    Dim _TitipanPrice As Decimal
    Dim _SSLPrice As Decimal
    Dim _EscorterdPrice As Decimal
    Dim _EmptyPrice As Decimal
    Dim _DemurragePrice As Decimal
    Dim _TarpaulinPrice As Decimal
    Dim _OtherPrice1 As Decimal
    Dim _OtherPrice2 As Decimal
    Dim _OtherPrice3 As Decimal
    Dim _TotalPrice As Decimal
    Dim _GoodsDeliveryNote As Boolean
    Dim _SP2 As Boolean
    Dim _SPPB As Boolean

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
    Public Property Fk() As Int64
        Get
            Fk = _Fk
        End Get
        Set(ByVal value As Int64)
            _Fk = value
        End Set
    End Property
    Public Property FkOrderTruckingCoil() As Int64
        Get
            FkOrderTruckingCoil = _FkOrderTruckingCoil
        End Get
        Set(ByVal value As Int64)
            _FkOrderTruckingCoil = value
        End Set
    End Property
    Public Property DateReturn() As DateTime
        Get
            DateReturn = _DateReturn
        End Get
        Set(ByVal value As DateTime)
            _DateReturn = value
        End Set
    End Property

    Public Property ContainerNo() As String
        Get
            ContainerNo = _ContainerNo
        End Get
        Set(ByVal value As String)
            _ContainerNo = value
        End Set
    End Property

    Public Property LiftOnOff() As Decimal
        Get
            LiftOnOff = _LiftOnOff
        End Get
        Set(ByVal value As Decimal)
            _LiftOnOff = value
        End Set
    End Property
    Public Property UnloadingPrice() As Decimal
        Get
            UnloadingPrice = _UnloadingPrice
        End Get
        Set(ByVal value As Decimal)
            _UnloadingPrice = value
        End Set
    End Property

    Public Property LoadingPrice() As Decimal
        Get
            LoadingPrice = _LoadingPrice
        End Get
        Set(ByVal value As Decimal)
            _LoadingPrice = value
        End Set
    End Property
    Public Property ParkingPrice() As Decimal
        Get
            ParkingPrice = _ParkingPrice
        End Get
        Set(ByVal value As Decimal)
            _ParkingPrice = value
        End Set
    End Property
    Public Property RepairPrice() As Decimal
        Get
            RepairPrice = _RepairPrice
        End Get
        Set(ByVal value As Decimal)
            _RepairPrice = value
        End Set
    End Property
    Public Property AdmPrice() As Decimal
        Get
            AdmPrice = _AdmPrice
        End Get
        Set(ByVal value As Decimal)
            _AdmPrice = value
        End Set
    End Property

    Public Property TitipanPrice() As Decimal
        Get
            TitipanPrice = _TitipanPrice
        End Get
        Set(ByVal value As Decimal)
            _TitipanPrice = value
        End Set
    End Property
    Public Property SSLPrice() As Decimal
        Get
            SSLPrice = _SSLPrice
        End Get
        Set(ByVal value As Decimal)
            _SSLPrice = value
        End Set
    End Property
    Public Property EscorterdPrice() As Decimal
        Get
            EscorterdPrice = _EscorterdPrice
        End Get
        Set(ByVal value As Decimal)
            _EscorterdPrice = value
        End Set
    End Property
    Public Property EmptyPrice() As Decimal
        Get
            EmptyPrice = _EmptyPrice
        End Get
        Set(ByVal value As Decimal)
            _EmptyPrice = value
        End Set
    End Property
    Public Property DemurragePrice() As Decimal
        Get
            DemurragePrice = _DemurragePrice
        End Get
        Set(ByVal value As Decimal)
            _DemurragePrice = value
        End Set
    End Property
    Public Property TarpaulinPrice() As Decimal
        Get
            TarpaulinPrice = _TarpaulinPrice
        End Get
        Set(ByVal value As Decimal)
            _TarpaulinPrice = value
        End Set
    End Property
    Public Property OtherPrice1() As Decimal
        Get
            OtherPrice1 = _OtherPrice1
        End Get
        Set(ByVal value As Decimal)
            _OtherPrice1 = value
        End Set
    End Property
    Public Property OtherPrice2() As Decimal
        Get
            OtherPrice2 = _OtherPrice2
        End Get
        Set(ByVal value As Decimal)
            _OtherPrice2 = value
        End Set
    End Property
    Public Property OtherPrice3() As Decimal
        Get
            OtherPrice3 = _OtherPrice3
        End Get
        Set(ByVal value As Decimal)
            _OtherPrice3 = value
        End Set
    End Property
    Public Property TotalPrice() As Decimal
        Get
            TotalPrice = _TotalPrice
        End Get
        Set(ByVal value As Decimal)
            _TotalPrice = value
        End Set
    End Property
    Public Property GoodsDeliveryNote() As Boolean
        Get
            GoodsDeliveryNote = _GoodsDeliveryNote
        End Get
        Set(ByVal value As Boolean)
            _GoodsDeliveryNote = value
        End Set
    End Property
    Public Property SP2() As Boolean
        Get
            SP2 = _SP2
        End Get
        Set(ByVal value As Boolean)
            _SP2 = value
        End Set
    End Property
    Public Property SPPB() As Boolean
        Get
            SPPB = _SPPB
        End Get
        Set(ByVal value As Boolean)
            _SPPB = value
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
    Public Function RetrieveFinishingTruckingCoil(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = _StartDate
            SqlCmd.Parameters.Add("@FinishDate", SqlDbType.DateTime).Value = _FinishDate
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_RetrieveAll @StartDate, @FinishDate"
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

    Public Function RetrieveFinishingTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Fk_OrderTruckingCoil")) Then _FkOrderTruckingCoil = SqlDr("Fk_OrderTruckingCoil")
                If Not IsDBNull(SqlDr("Container_No")) Then _ContainerNo = SqlDr("Container_No")
                If Not IsDBNull(SqlDr("Date_Return")) Then _DateReturn = SqlDr("Date_Return")
                If Not IsDBNull(SqlDr("LiftOnOff")) Then _LiftOnOff = SqlDr("LiftOnOff")
                If Not IsDBNull(SqlDr("Unloading_Price")) Then _UnloadingPrice = SqlDr("Unloading_Price")
                If Not IsDBNull(SqlDr("Loading_Price")) Then _LoadingPrice = SqlDr("Loading_Price")
                If Not IsDBNull(SqlDr("Parking_Price")) Then _ParkingPrice = SqlDr("Parking_Price")
                If Not IsDBNull(SqlDr("Repair_Price")) Then _RepairPrice = SqlDr("Repair_Price")
                If Not IsDBNull(SqlDr("Adm_Price")) Then _AdmPrice = SqlDr("Adm_Price")
                If Not IsDBNull(SqlDr("Titipan_Price")) Then _TitipanPrice = SqlDr("Titipan_Price")
                If Not IsDBNull(SqlDr("SSL_Price")) Then _SSLPrice = SqlDr("SSL_Price")
                If Not IsDBNull(SqlDr("Escorterd_Price")) Then _EscorterdPrice = SqlDr("Escorterd_Price")
                If Not IsDBNull(SqlDr("Empty_Price")) Then _EmptyPrice = SqlDr("Empty_Price")
                If Not IsDBNull(SqlDr("Demurrage_Price")) Then _DemurragePrice = SqlDr("Demurrage_Price")
                If Not IsDBNull(SqlDr("Tarpaulin_Price")) Then _TarpaulinPrice = SqlDr("Tarpaulin_Price")
                If Not IsDBNull(SqlDr("Other_Price1")) Then _OtherPrice1 = SqlDr("Other_Price1")
                If Not IsDBNull(SqlDr("Other_Price2")) Then _OtherPrice2 = SqlDr("Other_Price2")
                If Not IsDBNull(SqlDr("Other_Price3")) Then _OtherPrice3 = SqlDr("Other_Price3")
                If Not IsDBNull(SqlDr("Total_Price")) Then _TotalPrice = SqlDr("Total_Price")
                If Not IsDBNull(SqlDr("GoodsDeliveryNote")) Then _GoodsDeliveryNote = SqlDr("GoodsDeliveryNote")
                If Not IsDBNull(SqlDr("SP2")) Then _SP2 = SqlDr("SP2")
                If Not IsDBNull(SqlDr("SPPB")) Then _SPPB = SqlDr("SPPB")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveFinishingTruckingCoilByFk(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Fk", SqlDbType.BigInt).Value = _Fk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_RetrieveByFk @Fk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Pk_FinishingTruckingCoil")) Then _Pk = SqlDr("Pk_FinishingTruckingCoil")
                If Not IsDBNull(SqlDr("Fk_OrderTruckingCoil")) Then _FkOrderTruckingCoil = SqlDr("Fk_OrderTruckingCoil")
                If Not IsDBNull(SqlDr("Container_No")) Then _ContainerNo = SqlDr("Container_No")
                If Not IsDBNull(SqlDr("Date_Return")) Then _DateReturn = SqlDr("Date_Return")
                If Not IsDBNull(SqlDr("LiftOnOff")) Then _LiftOnOff = SqlDr("LiftOnOff")
                If Not IsDBNull(SqlDr("Unloading_Price")) Then _UnloadingPrice = SqlDr("Unloading_Price")
                If Not IsDBNull(SqlDr("Loading_Price")) Then _LoadingPrice = SqlDr("Loading_Price")
                If Not IsDBNull(SqlDr("Parking_Price")) Then _ParkingPrice = SqlDr("Parking_Price")
                If Not IsDBNull(SqlDr("Repair_Price")) Then _RepairPrice = SqlDr("Repair_Price")
                If Not IsDBNull(SqlDr("Adm_Price")) Then _AdmPrice = SqlDr("Adm_Price")
                If Not IsDBNull(SqlDr("Titipan_Price")) Then _TitipanPrice = SqlDr("Titipan_Price")
                If Not IsDBNull(SqlDr("SSL_Price")) Then _SSLPrice = SqlDr("SSL_Price")
                If Not IsDBNull(SqlDr("Escorterd_Price")) Then _EscorterdPrice = SqlDr("Escorterd_Price")
                If Not IsDBNull(SqlDr("Empty_Price")) Then _EmptyPrice = SqlDr("Empty_Price")
                If Not IsDBNull(SqlDr("Demurrage_Price")) Then _DemurragePrice = SqlDr("Demurrage_Price")
                If Not IsDBNull(SqlDr("Tarpaulin_Price")) Then _TarpaulinPrice = SqlDr("Tarpaulin_Price")
                If Not IsDBNull(SqlDr("Other_Price1")) Then _OtherPrice1 = SqlDr("Other_Price1")
                If Not IsDBNull(SqlDr("Other_Price2")) Then _OtherPrice2 = SqlDr("Other_Price2")
                If Not IsDBNull(SqlDr("Other_Price3")) Then _OtherPrice3 = SqlDr("Other_Price3")
                If Not IsDBNull(SqlDr("Total_Price")) Then _TotalPrice = SqlDr("Total_Price")
                If Not IsDBNull(SqlDr("GoodsDeliveryNote")) Then _GoodsDeliveryNote = SqlDr("GoodsDeliveryNote")
                If Not IsDBNull(SqlDr("SP2")) Then _SP2 = SqlDr("SP2")
                If Not IsDBNull(SqlDr("SPPB")) Then _SPPB = SqlDr("SPPB")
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
    Public Function CreateFinishingTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand

        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@DateReturn", SqlDbType.DateTime).Value = _DateReturn
            SqlCmd.Parameters.Add("@FkOrderTruckingCoil", SqlDbType.BigInt).Value = _FkOrderTruckingCoil
            SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _ContainerNo

            SqlCmd.Parameters.Add("@LiftOnOff", SqlDbType.Decimal).Value = _LiftOnOff
            SqlCmd.Parameters.Add("@UnloadingPrice", SqlDbType.Decimal).Value = _UnloadingPrice
            SqlCmd.Parameters.Add("@LoadingPrice", SqlDbType.Decimal).Value = _LoadingPrice
            SqlCmd.Parameters.Add("@ParkingPrice", SqlDbType.Decimal).Value = _ParkingPrice
            SqlCmd.Parameters.Add("@RepairPrice", SqlDbType.Decimal).Value = _RepairPrice
            SqlCmd.Parameters.Add("@AdmPrice", SqlDbType.Decimal).Value = _AdmPrice

            SqlCmd.Parameters.Add("@TitipanPrice", SqlDbType.Decimal).Value = _TitipanPrice
            SqlCmd.Parameters.Add("@SSLPrice", SqlDbType.Decimal).Value = _SSLPrice
            SqlCmd.Parameters.Add("@EscorterdPrice", SqlDbType.Decimal).Value = _EscorterdPrice
            SqlCmd.Parameters.Add("@EmptyPrice", SqlDbType.Decimal).Value = _EmptyPrice
            SqlCmd.Parameters.Add("@DemurragePrice", SqlDbType.Decimal).Value = _DemurragePrice

            SqlCmd.Parameters.Add("@TarpaulinPrice", SqlDbType.Decimal).Value = _TarpaulinPrice
            SqlCmd.Parameters.Add("@OtherPrice1", SqlDbType.Decimal).Value = _OtherPrice1
            SqlCmd.Parameters.Add("@OtherPrice2", SqlDbType.Decimal).Value = _OtherPrice2
            SqlCmd.Parameters.Add("@OtherPrice3", SqlDbType.Decimal).Value = _OtherPrice3
            SqlCmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = _LiftOnOff + _UnloadingPrice + _LoadingPrice + _ParkingPrice + _RepairPrice + _AdmPrice + _TitipanPrice + _SSLPrice + _EscorterdPrice + _EmptyPrice + _DemurragePrice + _TarpaulinPrice + _OtherPrice1 + _OtherPrice2 + _OtherPrice3

            SqlCmd.Parameters.Add("@GoodsDeliveryNote", SqlDbType.Bit).Value = _GoodsDeliveryNote
            SqlCmd.Parameters.Add("@SP2", SqlDbType.Bit).Value = _SP2
            SqlCmd.Parameters.Add("@SPPB", SqlDbType.Bit).Value = _SPPB

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_Insert @FkOrderTruckingCoil, @ContainerNo, @DateReturn, @LiftOnOff, @UnloadingPrice, @LoadingPrice, @ParkingPrice, @RepairPrice, @AdmPrice, @TitipanPrice, @SSLPrice, @EscorterdPrice, @EmptyPrice, @DemurragePrice, @TarpaulinPrice, @OtherPrice1, @OtherPrice2, @OtherPrice3, @TotalPrice, @GoodsDeliveryNote, @SP2, @SPPB, @PIC, @PICBranch, @PICPosition"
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
    Public Function EditFinishingTruckingCoil(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@DateReturn", SqlDbType.DateTime).Value = _DateReturn
            SqlCmd.Parameters.Add("@FkOrderTruckingCoil", SqlDbType.BigInt).Value = _FkOrderTruckingCoil
            SqlCmd.Parameters.Add("@ContainerNo", SqlDbType.VarChar, 12).Value = _ContainerNo

            SqlCmd.Parameters.Add("@LiftOnOff", SqlDbType.Decimal).Value = _LiftOnOff
            SqlCmd.Parameters.Add("@UnloadingPrice", SqlDbType.Decimal).Value = _UnloadingPrice
            SqlCmd.Parameters.Add("@LoadingPrice", SqlDbType.Decimal).Value = _LoadingPrice
            SqlCmd.Parameters.Add("@ParkingPrice", SqlDbType.Decimal).Value = _ParkingPrice
            SqlCmd.Parameters.Add("@RepairPrice", SqlDbType.Decimal).Value = _RepairPrice
            SqlCmd.Parameters.Add("@AdmPrice", SqlDbType.Decimal).Value = _AdmPrice

            SqlCmd.Parameters.Add("@TitipanPrice", SqlDbType.Decimal).Value = _TitipanPrice
            SqlCmd.Parameters.Add("@SSLPrice", SqlDbType.Decimal).Value = _SSLPrice
            SqlCmd.Parameters.Add("@EscorterdPrice", SqlDbType.Decimal).Value = _EscorterdPrice
            SqlCmd.Parameters.Add("@EmptyPrice", SqlDbType.Decimal).Value = _EmptyPrice
            SqlCmd.Parameters.Add("@DemurragePrice", SqlDbType.Decimal).Value = _DemurragePrice

            SqlCmd.Parameters.Add("@TarpaulinPrice", SqlDbType.Decimal).Value = _TarpaulinPrice
            SqlCmd.Parameters.Add("@OtherPrice1", SqlDbType.Decimal).Value = _OtherPrice1
            SqlCmd.Parameters.Add("@OtherPrice2", SqlDbType.Decimal).Value = _OtherPrice2
            SqlCmd.Parameters.Add("@OtherPrice3", SqlDbType.Decimal).Value = _OtherPrice3
            SqlCmd.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Value = _LiftOnOff + _UnloadingPrice + _LoadingPrice + _ParkingPrice + _RepairPrice + _AdmPrice + _TitipanPrice + _SSLPrice + _EscorterdPrice + _EmptyPrice + _DemurragePrice + _TarpaulinPrice + _OtherPrice1 + _OtherPrice2 + _OtherPrice3

            SqlCmd.Parameters.Add("@GoodsDeliveryNote", SqlDbType.Bit).Value = _GoodsDeliveryNote
            SqlCmd.Parameters.Add("@SP2", SqlDbType.Bit).Value = _SP2
            SqlCmd.Parameters.Add("@SPPB", SqlDbType.Bit).Value = _SPPB

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "FinishingTruckingCoil_Edit @Pk, @FkOrderTruckingCoil, @ContainerNo, @DateReturn, @LiftOnOff, @UnloadingPrice, @LoadingPrice, @ParkingPrice, @RepairPrice, @AdmPrice, @TitipanPrice, @SSLPrice, @EscorterdPrice, @EmptyPrice, @DemurragePrice, @TarpaulinPrice, @OtherPrice1, @OtherPrice2, @OtherPrice3, @TotalPrice, @GoodsDeliveryNote, @SP2, @SPPB, @PIC, @PICBranch, @PICPosition"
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

#Region "Delete"
    Public Function RemoveFinishingTruckingCoil(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "FinishingTruckingCoil_Delete @Pk, @PIC, @PICBranch, @PICPosition"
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
