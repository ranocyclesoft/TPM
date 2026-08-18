Imports System.Configuration
Imports System.Data.SqlClient

Public Class MsCounter
#Region "Variable"

    Dim _Pk As Int64
    Dim _Last As String
    Dim _Module As String
    Dim _Example As String
    Dim _Counter As Integer
    Dim _First As String
    Dim _Middle As String
    Dim _CustCode As String = ""
    Dim _Digit As Integer

    Dim _PICBranch As Integer
    Dim _PICPosition As Integer
    Dim _PICBy As String
    Dim _PICDate As DateTime
    Dim _AutoNumber As String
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

    Public Property Module_() As String
        Get
            Module_ = _Module
        End Get
        Set(ByVal value As String)
            _Module = value
        End Set
    End Property
    Public Property Example() As String
        Get
            Example = _Example
        End Get
        Set(ByVal value As String)
            _Example = value
        End Set
    End Property

    Public Property Counter() As Integer
        Get
            Counter = _Counter
        End Get
        Set(ByVal value As Integer)
            _Counter = value
        End Set
    End Property

    Public Property First() As String
        Get
            First = _First
        End Get
        Set(ByVal value As String)
            _First = value
        End Set
    End Property

    Public Property Middle() As String
        Get
            Middle = _Middle
        End Get
        Set(ByVal value As String)
            _Middle = value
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

    Public Property CustCode() As String
        Get
            CustCode = _CustCode
        End Get
        Set(ByVal value As String)
            _CustCode = value
        End Set
    End Property
    Public Property Last() As String
        Get
            Last = _Last
        End Get
        Set(ByVal value As String)
            _Last = value
        End Set
    End Property
    Public Property Digit() As Integer
        Get
            Digit = _Digit
        End Get
        Set(ByVal value As Integer)
            _Digit = value
        End Set
    End Property
    Public ReadOnly Property Result() As Integer
        Get
            Result = _Result
        End Get
    End Property

    Public Property AutoNumber() As String
        Get
            AutoNumber = _AutoNumber
        End Get
        Set(ByVal value As String)
            _AutoNumber = value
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

#End Region

#Region "Retrieve"
    Public Function RunningNumber(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim sqldr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "sp_RunningNumber @Module"
            SqlCmd.Connection = SqlConn
            sqldr = SqlCmd.ExecuteReader


            While sqldr.Read
                If Not IsDBNull(sqldr("Result")) Then _AutoNumber = sqldr("Result")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RunningNumberRoman(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim sqldr As SqlDataReader

        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.Parameters.Add("@CustCode", SqlDbType.VarChar, 20).Value = _CustCode
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "sp_RunningNumber_Roman @Module, @CustCode"
            SqlCmd.Connection = SqlConn
            sqldr = SqlCmd.ExecuteReader


            While sqldr.Read
                If Not IsDBNull(sqldr("Result")) Then _AutoNumber = sqldr("Result")
            End While
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function
    Public Function CheckCounter(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Counter_Check @Module"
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

    Public Function RetrieveCounter(ByRef dsData As DataSet, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Counter_RetrieveAll"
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
    Public Function RetrieveCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Counter_RetrieveByPk @Pk"
            SqlCmd.Connection = SqlConn
            SqlDr = SqlCmd.ExecuteReader

            While SqlDr.Read
                If Not IsDBNull(SqlDr("Module")) Then _Module = SqlDr("Module")
                If Not IsDBNull(SqlDr("Counter")) Then _Counter = SqlDr("Counter")
                If Not IsDBNull(SqlDr("First")) Then _First = SqlDr("First")
                If Not IsDBNull(SqlDr("Middle")) Then _Middle = SqlDr("Middle")
                If Not IsDBNull(SqlDr("Last")) Then _Last = SqlDr("Last")
                If Not IsDBNull(SqlDr("digit")) Then _Digit = SqlDr("digit")
                If Not IsDBNull(SqlDr("Example")) Then _Example = SqlDr("Example")
            End While

            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function

    Public Function RetrieveModule(ByRef dsData As DataTable, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlCmd.CommandType = CommandType.Text

            SqlCmd.CommandText = "Module_retrieveAll"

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
    Public Function SetCounter(ByRef strErrorMessage As String) As Integer
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Dim SqlDr As SqlDataReader
        Try
            SqlConn.Open()
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Set_Counter @Module"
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
#End Region

#Region "Insert"
    Public Function CreateCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.Parameters.Add("@Counter", SqlDbType.BigInt).Value = _Counter
            SqlCmd.Parameters.Add("@First", SqlDbType.VarChar, 25).Value = _First
            SqlCmd.Parameters.Add("@Middle", SqlDbType.VarChar, 25).Value = _Middle
            SqlCmd.Parameters.Add("@Last", SqlDbType.VarChar, 25).Value = _Last

            SqlCmd.Parameters.Add("@digit", SqlDbType.BigInt).Value = _Digit
            SqlCmd.Parameters.Add("@Example", SqlDbType.VarChar, 50).Value = _Example

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = "Counter_Insert @Module, @Counter, @First, @Middle, @Last, @digit, @Example, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlTransc.Dispose()
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Edit"
    Public Function EditCounter(ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlTransc As SqlTransaction
        Dim SqlCmd As New SqlCommand
        Try
            SqlConn.Open()
            SqlTransc = SqlConn.BeginTransaction
            SqlCmd.Transaction = SqlTransc
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = _Pk
            SqlCmd.Parameters.Add("@Module", SqlDbType.VarChar, 50).Value = _Module
            SqlCmd.Parameters.Add("@Counter", SqlDbType.BigInt).Value = _Counter
            SqlCmd.Parameters.Add("@First", SqlDbType.VarChar, 25).Value = _First
            SqlCmd.Parameters.Add("@Middle", SqlDbType.VarChar, 25).Value = _Middle
            SqlCmd.Parameters.Add("@Last", SqlDbType.VarChar, 25).Value = _Last

            SqlCmd.Parameters.Add("@digit", SqlDbType.BigInt).Value = _Digit
            SqlCmd.Parameters.Add("@Example", SqlDbType.VarChar, 50).Value = _Example

            SqlCmd.Parameters.Add("@PIC", SqlDbType.VarChar, 50).Value = _PICBy
            SqlCmd.Parameters.Add("@PICBranch", SqlDbType.BigInt).Value = _PICBranch
            SqlCmd.Parameters.Add("@PICPosition", SqlDbType.BigInt).Value = _PICPosition
            SqlCmd.CommandText = "Counter_Edit @Pk, @Module, @Counter, @First, @Middle, @Last, @digit, @Example, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlTransc.Dispose()
            SqlConn.Close()
        End Try
    End Function
#End Region

#Region "Delete"
    Public Function RemoveCounter(ByRef strErrorMessage As String) As Boolean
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
            SqlCmd.CommandText = "Counter_Delete @Pk, @PIC, @PICBranch, @PICPosition"
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()

            SqlTransc.Commit()
            Return True
        Catch ex As Exception
            SqlTransc.Rollback()
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlTransc.Dispose()
            SqlConn.Close()
        End Try
    End Function
#End Region
End Class
