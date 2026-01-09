Imports System.Data.SqlClient
Imports Dapper
Imports NPOI.Util.Collections

Public Class MsSetting
#Region "Variable"
    'agassia = Configuration.secure.Descrpty(ConfigurationManager.ConnectionStrings("TPMConnectionString").ToString()).ConnectionString
    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
#End Region

    Public Class MsSettingRet
        Public Property PK_Ms_Setting As Int64
        Public Property SettingName As String
        Public Property SettingValue As String
        Public Property IsActive As Boolean
        Public Property CreatorBy As String
        Public Property CreatorDate As DateTime

    End Class


#Region "SearchSettingName"
    Public Function SearchSettingName(ByVal Optional Pk As Int64 = 0, ByVal Optional SettingName As String = Nothing, ByVal Optional SettingValue As String = Nothing,
                                      ByVal Optional Isactive As Boolean = True, ByVal Optional CreateBy As String = Nothing) As List(Of MsSetting.MsSettingRet)
        Try
            Return ExecCommand(True, Pk, SettingName, SettingValue, Isactive, CreateBy)

        Catch ex As Exception
            logger.Error(ex.Message)
            Throw New Exception(ex.Message)
        End Try
    End Function
#End Region

#Region "Insert"
    Public Function ExecCommand(ByVal _isselect As Boolean, ByVal _Pk As Int64, ByVal _Name As String, ByVal _Value As String, ByVal _isActive As Boolean,
                                ByVal _PICBy As String) As List(Of MsSettingRet)
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim param As New DynamicParameters
        Dim insertstate As Int16 = 0
        Dim strErrorMessage As String = String.Empty
        Try
            If SqlConn.State <> ConnectionState.Open Then
                SqlConn.Open()
            End If
            Try
                param.Add("@PK", _Pk, DbType.Int64, ParameterDirection.Input, Nothing)
                param.Add("@1", _Name, DbType.String, ParameterDirection.Input, 90)
                param.Add("@2", _Value, DbType.String, ParameterDirection.Input, 8000)
                param.Add("@3", _isActive, DbType.Boolean, ParameterDirection.Input, Nothing)
                param.Add("@4", _PICBy, DbType.String, ParameterDirection.Input, 50)

                param.Add("@ErrorMessage", String.Empty, DbType.String, ParameterDirection.Output, 5000)
                param.Add("@ErrorSeverity", String.Empty, DbType.Int16, ParameterDirection.Output, Nothing)
                param.Add("@ErrorState", String.Empty, DbType.Int16, ParameterDirection.Output, Nothing)
                param.Add("@ErrorReturn", String.Empty, DbType.Int16, ParameterDirection.Output, Nothing)

            Catch ex As Exception
                logger.Error("Error Param Ms Setting : " & ex.Message)
                Throw New Exception(ex.Message)
            End Try

            Dim Query As String
            If _isselect Then
                Query = "SELECT PK_Ms_Setting,SettingName,SettingValue,IsActive,CreatorBy,CreatorDate 
                        FROM dbo.Ms_Setting
                        WHERE 
                        PK_MS_SETTING = ISNULL(NULLIF(@PK,0),PK_MS_SETTING) AND
                        SettingName = ISNULL(NULLIF(@1,''),SettingName) AND
                        SettingValue = ISNULL(NULLIF(@2,''),SettingValue) AND
                        IsActive = ISNULL(NULLIF(@3,''),IsActive) AND
                        CreatorBy = ISNULL(NULLIF(@4,''),CreatorBy );"
                Return SqlConn.Query(Of MsSettingRet)(Query, param, Nothing, True, 120, CommandType.Text).ToList()
            Else
                Query = "
                    BEGIN TRY
                    BEGIN TRAN
                        IF ((SELECt COUNT (PK_MS_Setting) FROM MS_Setting WHERE PK_MS_Setting = @PK)>1)
                        BEGIN
                            UPDATE MS_Setting SET SettingValue = @2,IsActive = @3 WHERE PK_MS_Setting = @PK;
                        END
                        ELSE
                        BEGIN
                            INSERT INTO MS_Setting (SettingName,SettingValue,IsActive,CreatorBy,CreatorDate) VALUES (@1,@2,@3,@4,CURRENT_TIMESTAMP);
                        END
                    COMMIT TRANSACTION;
                    END TRY
                    BEGIN CATCH
	                    ROLLBACK TRAN ;
                        DECLARE 
                        @ErrorMessage VARCHAR(2000) OUTPUT ,
                        @ErrorSeverity INT OUTPUT ,
                        @ErrorState INT OUTPUT,
                        @ErrorReturn INT OUTPUT
                        SET @ErrorMessage = ERROR_MESSAGE();
                        SET @ErrorSeverity = ERROR_SEVERITY();
                        SET @ErrorState = Error_STATE();
                        SET @ErrorReturn = 1;
                        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
                    END CATCH"
                SqlConn.Execute(Query, param, Nothing, 0, commandType:=CommandType.Text)
                insertstate = param.[Get](Of Integer)("@ErrorReturn")
                If insertstate > 0 Then
                    strErrorMessage = "MsSetting Insert Error : " & param.[Get](Of Integer)("@ErrorMessage")
                    logger.Error(strErrorMessage)
                Else
                    Return New List(Of MsSettingRet)
                End If

            End If
        Catch ex As Exception
            If insertstate > 0 Then
                Try
                    strErrorMessage = ex.Message & param.[Get](Of Integer)("@ErrorSeverity") & param.[Get](Of Integer)("@ErrorState")

                Catch ex33 As Exception
                    strErrorMessage = "Error Catch Ms Setting : " & ex.Message & " | " & ex33.Message
                End Try
                logger.Error(strErrorMessage)
            End If
            strErrorMessage = "Select Failed : " & ex.Message
            logger.Error(strErrorMessage)
            Throw New Exception(strErrorMessage)
        Finally
            SqlConn.Close()
        End Try

    End Function
#End Region

End Class
