Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS002_03Logic

    ''' <summary>
    ''' 工程IDより画面制御用PicListFlag取得
    ''' </summary>
    ''' <param name="connection">コネクション</param>
    ''' <param name="kouteiId">工程ID</param>
    ''' <returns></returns>
    Public Function GetPicListFlag(ByVal connection As SqlConnection, ByVal kouteiId As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.GetPicListFlagQuery()

        Dim picListFlag As String = String.Empty

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE1", kouteiId))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '工程なので取得できること前提
        picListFlag = dataset.Tables(0).Rows(0).Field(Of String)("pic_list_flag")

        '正常終了した場合は、picListFlagを返す
        Return picListFlag

    End Function

    ''' <summary>
    ''' FS002_03出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="terminalId">端末ID</param>
    ''' <param name="kubunName">区分名称</param>
    ''' <returns></returns>
    Public Function CreateFS002_03CountDataset(ByVal connection As SqlConnection,
                                               ByVal seisanDate As String,
                                               ByVal seisanCycle As String,
                                               ByVal terminalId As String,
                                               ByVal kubunName As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS002_03Sql = New FS002_03Sql
        Dim query = Sc.CreateFS002_03Query()

        Dim ec As EnumCommon = New EnumCommon
        Select Case kubunName
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '01' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '01' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '01' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE6 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '01' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '01' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '01' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE6 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_3 = '07' THEN pic_list_3 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_3 = '07' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_3 = '07' THEN  CASE WHEN so.pic_print_flag_3 = @REPLACE6 THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '03' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '03' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '03' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE6 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '03' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '03' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '03' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE6 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_3 = '09' THEN pic_list_3 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_3 = '09' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_3 = '09' THEN  CASE WHEN so.pic_print_flag_3 =  @REPLACE6 THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")

            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '0A' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '0A' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '0A' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE6 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '0A' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '0A' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '0A' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE6 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_3 = '0C' THEN pic_list_3 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_3 = '0C' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_3 = '0C' THEN  CASE WHEN so.pic_print_flag_3 = @REPLACE6 THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '11' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '11' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '11' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE6 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '11' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '11' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '11' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE6 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_3 = '17' THEN pic_list_3 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_3 = '17' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_3 = '17' THEN  CASE WHEN so.pic_print_flag_3 = @REPLACE6  THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '12' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '12' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '12' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE6 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_1 = '12' THEN pic_list_1 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_1 = '12' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_1 = '12' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE6 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN pic_list_3 = '18' THEN pic_list_3 ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN cd.pic_list_3 = '18' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")
                query.Replace("@REPLACE6", "  COUNT(CASE WHEN cd.pic_list_3 = '18' THEN  CASE WHEN so.pic_print_flag_3 =  @REPLACE6 THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C")

        End Select


        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE1", seisanDate))
            .Add(New SqlParameter("@REPLACE2", seisanCycle))
            .Add(New SqlParameter("@REPLACE4", seisanDate))
            .Add(New SqlParameter("@REPLACE5", seisanCycle))
            .Add(New SqlParameter("@REPLACE6", terminalId))
            .Add(New SqlParameter("@REPLACE7", seisanDate))
            .Add(New SqlParameter("@REPLACE8", seisanCycle))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '正常終了した場合は、データセットを返す
        Return dataset

    End Function

    ''' <summary>
    ''' FS002_03明細出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="kubun">区分</param>
    ''' <returns></returns>
    Public Function CreateFS002_03Dataset(ByVal connection As SqlConnection,
                                          ByVal seisanDate As String,
                                          ByVal seisanCycle As String,
                                          ByVal kubun As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS002_03Sql = New FS002_03Sql
        Dim query = Sc.CreateFS002_03MeisaiQuery()

        Dim ec As EnumCommon = New EnumCommon
        Select Case kubun
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1)
                query.Replace("@REPLACE0", "so.pic_print_flag_1")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '01'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2)
                query.Replace("@REPLACE0", "so.pic_print_flag_2")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '01'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3)
                query.Replace("@REPLACE0", "so.pic_print_flag_3")
                query.Replace("@REPLACE3", "AND cd.pic_list_3 = '07'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4)
                query.Replace("@REPLACE0", "so.pic_print_flag_1")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '03'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5)
                query.Replace("@REPLACE0", "so.pic_print_flag_2")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '03'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6)
                query.Replace("@REPLACE0", "so.pic_print_flag_3")
                query.Replace("@REPLACE3", "AND cd.pic_list_3 = '09'")

            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7)
                query.Replace("@REPLACE0", "so.pic_print_flag_1")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '0A'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8)
                query.Replace("@REPLACE0", "so.pic_print_flag_2")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '0A'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9)
                query.Replace("@REPLACE0", "so.pic_print_flag_3")
                query.Replace("@REPLACE3", "AND cd.pic_list_3 = '0C'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10)
                query.Replace("@REPLACE0", "so.pic_print_flag_1")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '11'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11)
                query.Replace("@REPLACE0", "so.pic_print_flag_2")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '11'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12)
                query.Replace("@REPLACE0", "so.pic_print_flag_3")
                query.Replace("@REPLACE3", "AND cd.pic_list_3 = '17'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)
                query.Replace("@REPLACE0", "so.pic_print_flag_1")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '12'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)
                query.Replace("@REPLACE0", "so.pic_print_flag_2")
                query.Replace("@REPLACE3", "AND cd.pic_list_1 = '12'")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)
                query.Replace("@REPLACE0", "so.pic_print_flag_3")
                query.Replace("@REPLACE3", "AND cd.pic_list_3 = '18'")

        End Select


        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE1", seisanDate))
            .Add(New SqlParameter("@REPLACE2", seisanCycle))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet("FS002_03Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset, "FS002_03Dt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '正常終了した場合は、データセットを返す
        Return dataset

    End Function

    ''' <summary>
    ''' FS002_02担当者コンボボックス用のDataSet実装
    ''' </summary>
    ''' <param name="connection">DB接続</param>
    ''' <returns></returns>
    Public Function CreateFS002_03TantoshaDataset(ByVal connection As SqlConnection) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS002_02TantoshaQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet("FS002_02Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset, "TantoshaComboBox")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '正常終了した場合は、データセットを返す
        Return dataset

    End Function
End Class

