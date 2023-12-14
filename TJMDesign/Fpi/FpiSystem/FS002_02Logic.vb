Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS002_02Logic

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
    ''' FS002_02出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="terminalId">端末ID</param>
    ''' <param name="kubunName">区分名称</param>
    ''' <returns></returns>
    Public Function CreateFS002_02CountDataset(ByVal connection As SqlConnection,
                                               ByVal seisanDate As String,
                                               ByVal seisanCycle As String,
                                               ByVal terminalId As String,
                                               ByVal kubunName As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS002_02Sql = New FS002_02Sql
        Dim query = Sc.CreateFS002_02Query()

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
    ''' FS002_02明細出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="kubun">区分</param>
    ''' <returns></returns>
    Public Function CreateFS002_02Dataset(ByVal connection As SqlConnection,
                                          ByVal seisanDate As String,
                                          ByVal seisanCycle As String,
                                          ByVal kubun As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS002_02Sql = New FS002_02Sql
        Dim query = Sc.CreateFS002_02MeisaiQuery()

        Dim ec As EnumCommon = New EnumCommon
        Select Case kubun
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '01'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_1")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '01'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_2")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3)
                query.Replace("@REPLACE2", "AND cd.pic_list_3 = '07'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_3")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '03'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_1")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '03'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_2")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6)
                query.Replace("@REPLACE2", "AND cd.pic_list_3 = '09'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_3")

            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '0A'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_1")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '0A'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_2")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9)
                query.Replace("@REPLACE2", "AND cd.pic_list_3 = '0C'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_3")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '11'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_1")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '11'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_2")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12)
                query.Replace("@REPLACE2", "AND cd.pic_list_3 = '17'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_3")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '12'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_1")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)
                query.Replace("@REPLACE2", "AND cd.pic_list_1 = '12'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_2")
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)
                query.Replace("@REPLACE2", "AND cd.pic_list_3 = '18'")
                query.Replace("@REPLACE3", "AND (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X')")
                query.Replace("@REPLACE4", "so.pic_print_flag_3")

        End Select


        If seisanCycle = "0" Then
            query.Replace("@REPLACE1", "(cd.seisan_date<'" & seisanDate & "' OR (cd.seisan_date='" & seisanDate & "' AND cd.seisan_cycle='0'))")
        Else
            query.Replace("@REPLACE1", "cd.seisan_date<='" & seisanDate & "'")
        End If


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
            sDataAdapter.Fill(dataset, "FS002_02Dt")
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
    ''' FR004出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="dataKind">データ種別　
    ''' "1":明細全て（製造オーダー、ピッキングリスト）
    ''' "2":明細ピッキングリストのみ
    ''' </param>
    ''' <returns>FR004帳票用のデータセット</returns>
    Public Function CreateFR004Dataset(
                              ByVal connection As SqlConnection,
                              ByVal orderNo As String,
                              ByVal dataKind As String
                              ) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Sc As SqlCommon = New SqlCommon

        'データセットを定義する
        Dim rptDataset As DataSet = New DataSet("FR004Dt")  'FR004用

        'SQL本文を取得する
        Dim query As Text.StringBuilder = Nothing
        'パラメータのデータ種別により、取得SQLを選択する
        Select Case dataKind
            Case "1"
                query = Sc.CreateFR004_1Query()                 'FR004未完了リスト情報１（全て）
            Case "2"
                query = Sc.CreateFR004_2Query()                 'FR004未完了リスト情報２（ピッキングリストのみ）
            Case "3"
                query = Sc.CreateFR004_3Query()                 'FR004未完了リスト情報３（引出）
        End Select
        query.Replace("@REPLACE", "'" & orderNo & "'")      'オーダーNo

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込
            sDataAdapter.Fill(rptDataset, "FR004Dt")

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

        Return rptDataset

    End Function

    ''' <summary>
    ''' 未完了リスト印刷日時更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    Public Sub UpdateMikanryouListDatetime(ByVal connection As SqlConnection, ByVal tName As String, ByVal orderNo As String, ByVal printFlagName As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        Dim dTime As String = DateTime.Now.ToString         '現在日付時刻取得

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS002_02UpdateMikanryouListDatetimeQuery()
        query.Replace("@REPLACE0", "'" & orderNo & "'")
        query.Replace("@REPLACE1", "'" & dTime & "'")  '更新日時
        query.Replace("@REPLACE2", "'" & tName & "'")  '更新ユーザID（入力：端末名） 
        query.Replace("@REPLACE3", printFlagName) 'プリントフラグ

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing

        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            tran = connection.BeginTransaction
            command.Transaction = tran
            '---未完了リスト印刷日付とプリントフラグ更新SQLを実行---
            command.ExecuteNonQuery()
            'コミットする
            tran.Commit()

        Catch ex As Exception

            If Not tran.Equals(Nothing) Then
                'トランザクションをロールバックする。
                tran.Rollback()
            End If

            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

    End Sub

    ''' <summary>
    ''' 更新処理(FC002踏襲、オーダー状況他複数テーブルを一度のトラン内で更新)
    ''' ・入力パラメータに応じた情報で製造オーダーのオーダー状況ステータスを更新する。
    ''' ・出力対象オーダーが"0"：子オーダー更新、"1":子・親オーダーを更新する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="orderStatus">オーダー状況ステータス"20":印刷完了, "40":完了</param>
    ''' <param name="outputTarget">出力対象オーダー</param>
    ''' <param name="picPrintFlag">更新対象のピッキングリスト印刷フラグ</param>
    ''' <param name="koyuStoreFlag">固有ストアフラグ（AS/400の更新時に使用）</param>
    ''' <returns name="resultCode">処理結果(
    ''' "ZC00001"：正常
    ''' "ZC00002"：パラメータ異常
    ''' "ZE00024"：データ無し
    ''' ）</returns>
    Public Function UpdatePickingList(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal orderStatus As String,
                        ByVal outputTarget As String,
                        ByVal picPrintFlag As String,
                        ByVal koyuStoreFlag As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Mc As MessageCommon = New MessageCommon

        '戻り：処理結果
        Dim resultCode As String = "ZC00001"
        Dim retOrderNo As String = ""           '入力パラメータ対象のオーダーNo
        Dim retSanshoNo As String = ""          '入力パラメータに紐付く参照番号
        Dim retOyaOrderNo As String = ""        '参照番号から導いた、親オーダーNo

        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '---更新対象のオーダーNoレコードのチェック---
        '出力対象オーダーが、"0":入力オーダー、"1":親オーダーの場合の処理
        If outputTarget.Equals("0") Or outputTarget.Equals("1") Then
            Try
                '--製造オーダー情報取得処理--
                '指定オーダーNoレコードがあるか取得する
                '入力：オーダーNo、取得情報指定は"0":オーダーNo
                retOrderNo = GetSeizoOrder(connection, orderNo, "0")
            Catch ex As Exception
                Throw ex
            End Try
        Else
            '"0","1"以外は出力対象オーダーがパラメータ異常
            message = "出力対象オーダーの設定値が無効です。管理者にお問い合わせください。[" + outputTarget + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Return "ZC00002"
        End If

        '対象のオーダーNoレコードが無い場合はエラー
        If retOrderNo.Equals("NG") Then
            message = "対象オーダーNoのレコードが見当たりません[" + orderNo + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Return "ZE00024"  '該当データが存在しません。
        End If

        '---更新対象の親オーダーNoレコードのチェック---
        '出力対象オーダーが"1":親オーダーの場合のレコードを取得する
        If outputTarget.Equals("1") Then
            Try
                '--製造オーダー情報取得処理--
                '入力：オーダーNo、取得情報指定は"1":参照番号
                retSanshoNo = GetSeizoOrder(connection, orderNo, "1")
            Catch ex As Exception
                Throw ex
            End Try
            '参照番号が取得できないときはエラー
            If retSanshoNo.Equals("NG") Then
                message = "参照番号のデータが見つかりません[" + orderNo + "]"
                LogCommon.LogError(message, e, Me.[GetType]().Name)
                Return "ZE00024"  '該当データが存在しません。
            End If

            '--取得した参照番号から親オーダーNoレコードを取得--
            Try
                '--製造オーダー情報取得処理--
                '入力：参照番号、取得情報指定は"0":オーダーNo
                retOyaOrderNo = GetSeizoOrder(connection, retSanshoNo, "0")
            Catch ex As Exception
                Throw ex
            End Try
            '親オーダーNoレコードがない場合はエラー
            If retOyaOrderNo.Equals("NG") Then
                message = "親オーダーのデータが見つかりません[" + retSanshoNo + "]"
                LogCommon.LogError(message, e, Me.[GetType]().Name)
                Return "ZE00024"  '該当データが存在しません。
            End If
        End If

        '---オーダー状態更新---
        Try
            '製造オーダー.オーダー状態ステータス更新処理（トランザクションあり）
            resultCode = UpdateSeizoOrderStatus(connection,
                                                tName,
                                                orderNo,
                                                retOyaOrderNo,
                                                orderStatus,
                                                picPrintFlag,
                                                outputTarget)
        Catch ex As Exception
            Throw ex
        End Try

        '---AS400データ更新---
        Try
            '製造オーダー.オーダー状態ステータス更新処理
            resultCode = UpdateAS400Data(connection,
                                                tName,
                                                orderNo,
                                                picPrintFlag,
                                                koyuStoreFlag)
        Catch ex As Exception
            Throw ex
        End Try


        Return resultCode
    End Function
    ''' <summary>
    ''' 製造オーダー情報取得処理
    ''' ・子オーダー（オーダーNo、参照番号）、参照番号による親オーダーのデータを取得する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNoまたは参照番号</param>
    ''' <param name="outputTarget">取得情報指定（"0":オーダーNoを取得, "1":参照番号を取得）</param>
    ''' <returns name="resultOrderNo">取得したオーダーNo or 参照番号 or NG</returns>
    Private Function GetSeizoOrder(
                        ByVal connection As SqlConnection,
                        ByVal orderNo As String,
                        ByVal outputTarget As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '戻り：処理結果（初期値 NG：該当データなし）
        Dim resultCode As String = "NG"

        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC002_SeizoOrderQuery()
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")  'オーダーNo or 参照番号

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC002")

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC002")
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

        '---取得したレコードの中身を確認---。
        If aDataset.Tables("FC002").Rows.Count = 0 Then
            '取得したデータがない場合はエラーとする。
            Return resultCode  'NG:該当データが存在しないを返す。
        End If

        '先頭行のレコードを取得し対象データを取得する
        Dim dtRow As DataRow = aDataset.Tables("FC002").Rows(0)

        If outputTarget.Equals("0") Then
            '出力対象オーダー:0なら、オーダーNoを取得
            resultCode = dtRow("order_no")
        Else
            'outputTarget.Equals("1") を想定
            '出力対象オーダー:1なら、参照番号を取得
            resultCode = dtRow("oya_order_no")
        End If

        Return resultCode
    End Function

    ''' <summary>
    ''' 製造オーダー.オーダー状態ステータス更新処理（トランザクションあり）
    ''' ・子オーダーまたは親オーダーを更新する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="oyaOrderNo">親オーダーNo</param>
    ''' <param name="orderStatus">オーダー状況ステータス</param>
    ''' <param name="outputTarget">出力対象オーダー</param>
    ''' <param name="picPrintFlag">更新対象のピッキングリスト印刷フラグ</param>
    ''' <returns name="resultCode">処理結果</returns>
    Private Function UpdateSeizoOrderStatus(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal oyaOrderNo As String,
                        ByVal orderStatus As String,
                        ByVal picPrintFlag As String,
                        ByVal outputTarget As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '戻り：処理結果（初期値 正常）
        Dim resultCode As String = "ZC00001"

        'SQL本文用の変数定義
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery0 As Text.StringBuilder
        Dim sqlQuery1 As Text.StringBuilder
        Dim sqlQuery2 As Text.StringBuilder

        'データコマンドを定義
        Dim command As New SqlCommand
        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing
        '現在日付時刻
        Dim dTime As String
        dTime = DateTime.Now.ToString                     '現在日付時刻取得

        '--- SQL・トランザクション処理の実行
        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            tran = connection.BeginTransaction

            'データコマンドを作成する
            command.Connection = connection
            command.Transaction = tran
            command.CommandTimeout = 120

            '---オーダー状況ステータスの更新---
            'オーダー状況ステータスに紐づいた対象SQLを取得する

            '10以外
            If Not orderStatus.Equals("10") Then

                If orderStatus.Equals("20") Then
                    sqlQuery0 = ScFC.CreateFC002_020_UpdateQuery()
                ElseIf orderStatus.Equals("40") Then
                    sqlQuery0 = ScFC.CreateFC002_040_UpdateQuery()
                Else
                    '"20","40"以外は、オーダー状況ステータスがパラメータ異常
                    'エラーログを出力する
                    message = "オーダー状況ステータスの設定値が無効です。管理者にお問い合わせください。[" + orderStatus + "]"
                    LogCommon.LogError(message, e, Me.[GetType]().Name)
                    Return "ZC00002"
                End If

                '---オーダー状況ステータス更新の準備---
                'SQL文のバインド変数箇所に値を設定する

                sqlQuery0.Replace("@REPLACE0", "'" & orderNo & "'")      '入力：オーダーNo
                sqlQuery0.Replace("@REPLACE1", "'" & orderStatus & "'")  '入力：オーダー状態ステータス
                sqlQuery0.Replace("@REPLACE2", "'" & dTime & "'")        '指示or完了日付
                sqlQuery0.Replace("@REPLACE3", "'" & tName & "'")        '指示or完了WSID（入力：端末名）
                sqlQuery0.Replace("@REPLACE4", "'" & dTime & "'")        '更新日時
                sqlQuery0.Replace("@REPLACE5", "'" & tName & "'")        '更新ユーザID（入力：端末名）

                '---オーダー状況ステータス更新SQLを実行---
                command.CommandText = sqlQuery0.ToString
                command.ExecuteNonQuery()

                '---親オーダーを更新するSQLを作成---
                If outputTarget.Equals("1") Then
                    'オーダー状況ステータスにより対象SQLを取得する
                    If orderStatus.Equals("20") Then
                        sqlQuery1 = ScFC.CreateFC002_020_UpdateQuery()
                    Else
                        'orderStatus = "40"の場合を想定
                        sqlQuery1 = ScFC.CreateFC002_040_UpdateQuery()
                    End If
                    '---親オーダー状況ステータス更新の準備---
                    'SQL文のバインド変数箇所に値を設定する
                    sqlQuery1.Replace("@REPLACE0", "'" & oyaOrderNo & "'")  '親オーダーNoを指定
                    sqlQuery1.Replace("@REPLACE1", "'" & orderStatus & "'") 'オーダー状態ステータス
                    sqlQuery1.Replace("@REPLACE2", "'" & dTime & "'")       '指示or完了日付
                    sqlQuery1.Replace("@REPLACE3", "'" & tName & "'")       '指示or完了WSID（入力：端末名）
                    sqlQuery1.Replace("@REPLACE4", "'" & dTime & "'")       '更新日時
                    sqlQuery1.Replace("@REPLACE5", "'" & tName & "'")       '更新ユーザID（入力：端末名）
                    command.CommandText = sqlQuery1.ToString

                    '---親オーダー状況ステータス更新SQLを実行---
                    command.ExecuteNonQuery()
                End If
            End If

            Dim Sc As SqlCommon = New SqlCommon
            '---ピッキングリスト印刷フラグ更新---
            sqlQuery2 = Sc.CreateFS005_01PicFlagsUpdateQuery()
            sqlQuery2.Replace("@REPLACE0", "'" & tName & "'")
            sqlQuery2.Replace("@REPLACE1", "'" & orderNo & "'")
            sqlQuery2.Replace("@REPLACE2", "'" & dTime & "'")   '更新日時
            sqlQuery2.Replace("@REPLACE3", "'" & tName & "'")   '更新ユーザID（入力：端末名）
            sqlQuery2.Replace("@REPLACE4", picPrintFlag)   '印刷フラグ pic_print_flag_1,2,3
            command.CommandText = sqlQuery2.ToString
            command.ExecuteNonQuery()

            'M番号解放処理はまだ使用していないので一旦コメントアウトしておく
            '

            '---M番号解放処理---
            'sqlQuery3 = Sc.CreateFS005_01LocStatusMUpdateQuery()
            'sqlQuery3.Replace("@REPLACE0", "'" & DateTime.Now.ToString & "'")
            'sqlQuery3.Replace("@REPLACE1", "'" & tName & "'")
            'sqlQuery3.Replace("@REPLACE2", "'" & orderNo & "'")
            'command.CommandText = sqlQuery3.ToString
            'command.ExecuteNonQuery()

            '---CM番号解放処理---
            'sqlQuery4 = Sc.CreateFS005_01LocStatusCMUpdateQuery()
            'sqlQuery4.Replace("@REPLACE0", "'" & DateTime.Now.ToString & "'")
            'sqlQuery4.Replace("@REPLACE1", "'" & tName & "'")
            'sqlQuery4.Replace("@REPLACE2", "'" & orderNo & "'")
            'command.CommandText = sqlQuery4.ToString
            'command.ExecuteNonQuery()


            'コミットする
            tran.Commit()

        Catch ex As Exception

            If Not tran.Equals(Nothing) Then
                'トランザクションをロールバックする。
                tran.Rollback()
            End If

            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

        Return resultCode
    End Function

    ''' <summary>
    ''' AS/400データの更新
    ''' 　by norotas
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="picPrintFlag">更新対象のピッキングリスト印刷フラグ</param>
    ''' <param name="koyuStoreFlag">固有ストアフラグ（AS/400の更新時に使用）</param>
    ''' <returns name="resultCode">処理結果</returns>
    Private Function UpdateAS400Data(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal picPrintFlag As String,
                        ByVal koyuStoreFlag As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '戻り：処理結果（初期値 正常）
        Dim resultCode As String = "ZC00001"

        'データコマンドを作成する

        Dim command As New SqlCommand()

        '--- SQL・トランザクション処理の実行
        Try
            'ピッキングリスト印刷フラグの更新
            connection.Open()
            command.Connection = connection
            command.CommandType = CommandType.StoredProcedure
            command.CommandText = "usp_as_fs002_update"
            command.CommandTimeout = 300

            Dim param1 As New SqlParameter
            param1.ParameterName = "@order_no"
            param1.SqlDbType = SqlDbType.Char
            param1.Direction = ParameterDirection.Input
            param1.Value = orderNo
            command.Parameters.Add(param1)

            Dim param2 As New SqlParameter
            param2.ParameterName = "@pic_print_flag"
            param2.SqlDbType = SqlDbType.VarChar
            param2.Direction = ParameterDirection.Input
            param2.Value = picPrintFlag
            command.Parameters.Add(param2)

            Dim param3 As New SqlParameter
            param3.ParameterName = "@terminal_id"
            param3.SqlDbType = SqlDbType.VarChar
            param3.Direction = ParameterDirection.Input
            param3.Value = tName
            command.Parameters.Add(param3)

            Dim param4 As New SqlParameter
            param4.ParameterName = "@koyu_store_flag"
            param4.SqlDbType = SqlDbType.Char
            param4.Direction = ParameterDirection.Input
            param4.Value = koyuStoreFlag
            command.Parameters.Add(param4)

            command.ExecuteNonQuery()
        Catch ex As Exception

            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放

            connection.Close()
        End Try

        Return resultCode
    End Function


    ''' <summary>
    ''' FR005出力用のDataSet実装
    ''' ・FR005帳票用のデータを作成するにあたり、ヘッダ、領域Ａ～Ｃでデータ取得を分ける
    ''' 　最終的に一つにする。（空行の挿入があるため）
    ''' ・ヘッダのデータがない場合は、そのDataSetを指定し、終了復帰する。
    ''' ・領域Ａ～Ｃがない場合は、領域ＣのDataSetを指定し、終了復帰する。
    ''' ・領域Ａ～Ｃのデータがあれば、帳票用のDataSetを作成し、戻すようにする。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="chakkoujuncard()">着工順カード（出力フラグ、生産日、着工順）</param>
    ''' <returns>FR005帳票用のデータセット</returns>
    Public Function CreateFR005Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String,
                                  ByVal tantoshaName As String,
                                  ByRef chakkoujuncard() As String,
                                  ByVal seizonoPrintFlag As Integer) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Sc As FS002_02Sql = New FS002_02Sql
        'データセットを定義する
        Dim hDataset As DataSet = New DataSet("FR005Dt")    'ヘッダ用
        Dim hDataset2 As DataSet = New DataSet("FR005Dt")    'Sマーク用
        Dim dDataset As DataSet = New DataSet("FR005Dt")    '領域分けなし

        '処理用クエリーを定義する
        Dim hQuery = Sc.CreateFR005HeaderQuery()            'ヘッダ取得SQL             
        hQuery.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo
        Dim dQuery = Sc.CreateFR005meisaiD_Query()          '領域分けなし取得SQL
        dQuery.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo
        Dim hQuery2 = Sc.CreateFR005HeaderQuery2()          'Sマーク用SQL             
        hQuery2.Replace("@REPLACE", "'" & orderNo & "'")    'オーダーNo

        'データコマンドを作成（初回はヘッダ取得SQLを指定）
        Dim command As New SqlCommand(hQuery.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        '明細行とバーコード行が頁をまたいで分かれないようにする
        Dim pLines As Integer = 48 '1頁の行数
        Dim cntLines As Integer '出力明細数をカウント

        Dim cntLines2 As Integer 'select文で取得した明細数
        Dim dtLines As Integer '有意なデータ行max
        Dim addLines As Integer '追加行

        'FR005帳票用のデータをDBから取得する。
        Try
            'コネクションを開く
            connection.Open()

            'データ読込（ヘッダ取得）
            sDataAdapter.SelectCommand = command
            sDataAdapter.Fill(hDataset, "FR005Dt")
            'データ読込（領域分けなし取得）
            command.CommandText = dQuery.ToString       'SQLを差し替える
            sDataAdapter.Fill(dDataset, "FR005Dt")
            'データ読込（Sマーク用取得）
            command.CommandText = hQuery2.ToString       'SQLを差し替える
            sDataAdapter.Fill(hDataset2, "FR005Dt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '---取得したデータをチェック---
        If hDataset.Tables("FR005Dt").Rows.Count = 0 Then
            Return hDataset             'ヘッダ情報該当データなし。
        End If

        If dDataset.Tables("FR005Dt").Rows.Count = 0 Then
            Return dDataset             '明細情報該当データなし。
        End If

        '---FR005帳票用のデータセット作成---
        'FR005帳票用のデータセット・データテーブルを定義
        Dim ds As DataSet = New DataSet("FR005Ds")
        Dim dt As DataTable = New FR005Ds.FR005DtDataTable

        'FR005ヘッダーの先頭行を取得する。
        Dim hdtRow = hDataset.Tables("FR005Dt").Rows(0)

        '--フッタ情報--
        hdtRow("tantosha") = tantoshaName  '担当者名

        '--領域分けなし情報があれば、ヘッダ情報含め帳票用データを格納する--
        If dDataset.Tables("FR005Dt").Rows.Count > 0 Then

            If hDataset2.Tables("FR005Dt").Rows.Count = 0 Then
                hdtRow("s_mark") = ""
            Else
                hdtRow("s_mark") = "S"  '透かし文字
                chakkoujuncard = {"1", hdtRow("seisan_date"), hdtRow("chakkoujun")}  '着工順カード出力対象
            End If

            dtLines = 0 'データが存在するmax行
            cntLines2 = 0 '出力明細数をカウント
            For Each row As DataRow In dDataset.Tables("FR005Dt").Rows

                cntLines2 = cntLines2 + 1
                If row("store_no") = "" And row("item_no") = "" And
                   row("sunpou_shiyou") = "" And row("qty") Is DBNull.Value And
                   row("color") = "" Then

                Else
                    dtLines = cntLines2
                End If
            Next
            cntLines2 = 0 '全体の出力明細数をカウント
            cntLines = 0 '１頁の出力明細数をカウント

            Dim fc016 As FC016 = New FC016
            For Each row As DataRow In dDataset.Tables("FR005Dt").Rows
                '印刷条件追加　
                If row("oya_fo_no") = "" Or (row("oya_fo_no") = "1" And hdtRow("koguchi_color") = row("fo_no")) Or (row("oya_fo_no") = "10" And hdtRow("cabinet_color") = row("fo_no")) Then

                    cntLines2 = cntLines2 + 1
                    If cntLines2 > dtLines Then
                        Exit For
                    End If
                    Dim dtRow As DataRow

                    '必要なのは1行か2行か3行か
                    addLines = 0
                    ''If Left(row("store_no"), 2) = "52" Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                    If (Left(row("store_no"), 2) = "52" And Len(row("store_no")) >= 6) Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                        addLines += 1
                    End If
                    If row("ko_item_no") <> "" Then
                        addLines += 2
                    End If
                    If addLines = 0 Then
                        '改頁の考慮不要
                    ElseIf pLines - cntLines > addLines Then
                        '今まで通り
                    Else
                        For i As Integer = 1 To pLines - cntLines
                            dtRow = dt.NewRow
                            'オブジェクトの編集開始
                            dtRow.BeginEdit()
                            'FR005帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                            SetFR005HeaderRow(0, hdtRow, dtRow, seizonoPrintFlag)
                            dtRow("item_no_barcd") = ""
                            dtRow("item_no_barcd_num") = ""
                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                        Next
                        cntLines = 0
                    End If

                    dtRow = dt.NewRow
                    'オブジェクトの編集開始
                    dtRow.BeginEdit()
                    '--ヘッダ部--
                    'FR005帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                    SetFR005HeaderRow(1, hdtRow, dtRow, seizonoPrintFlag)

                    '--明細_領域分けなし--
                    dtRow("store_no") = row("store_no")
                    dtRow("qty") = row("qty")
                    dtRow("item_no") = row("item_no")
                    dtRow("item_name") = row("item_name")
                    dtRow("color") = row("color")
                    dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                    dtRow("store_no_dsp2") = row("store_no_dsp2")
                    'オブジェクトの編集終了
                    dtRow.EndEdit()
                    dt.Rows.Add(dtRow)  'Datatableに追加
                    cntLines = cntLines + 1

                    ''If Left(row("store_no"), 2) = "52" Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                    If (Left(row("store_no"), 2) = "52" And Len(row("store_no")) >= 6) Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                        dtRow = dt.NewRow
                        dtRow.BeginEdit()
                        SetFR005HeaderRow(1, hdtRow, dtRow, seizonoPrintFlag)
                        If (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                            dtRow("item_no_barcd") = fc016.BcrEdit(row("store_no_barcd").ToString)
                            dtRow("item_no_barcd_num") = row("store_no_barcd")
                        Else
                            dtRow("item_no_barcd") = fc016.BcrEdit(row("item_no_barcd").ToString)
                            dtRow("item_no_barcd_num") = row("item_no_barcd")
                        End If
                        dtRow("store_no") = ""
                        dtRow("qty") = ""
                        dtRow("item_no") = ""
                        dtRow("item_name") = ""
                        dtRow("color") = ""
                        dtRow("sunpou_shiyou") = ""
                        dtRow("store_no_dsp2") = ""
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1
                    End If
                    If row("ko_item_no") <> "" Then
                        'リストに印刷する部品が、m_picking_parts_bomのoya_item_noに該当する場合は、ko_item_no も その部品の直下に印字する
                        dtRow = dt.NewRow
                        'オブジェクトの編集開始
                        dtRow.BeginEdit()
                        'FR005帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                        SetFR005HeaderRow(1, hdtRow, dtRow, seizonoPrintFlag)
                        dtRow("store_no") = row("ko_storage_no") & "-" & row("ko_shelf_no")
                        dtRow("qty") = ""
                        dtRow("item_no") = row("ko_item_no")
                        dtRow("item_name") = row("ko_item_name")
                        dtRow("color") = ""
                        dtRow("sunpou_shiyou") = row("ko_sunpou_shiyou")
                        dtRow("store_no_dsp2") = row("ko_storage_no") & "-" & row("ko_shelf_no")
                        'オブジェクトの編集終了
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1

                        dtRow = dt.NewRow
                        dtRow.BeginEdit()
                        SetFR005HeaderRow(1, hdtRow, dtRow, seizonoPrintFlag)
                        dtRow("item_no_barcd") = fc016.BcrEdit(row("ko_item_no").ToString)
                        dtRow("item_no_barcd_num") = row("ko_item_no")
                        dtRow("store_no") = ""
                        dtRow("qty") = ""
                        dtRow("item_no") = ""
                        dtRow("item_name") = ""
                        dtRow("color") = ""
                        dtRow("sunpou_shiyou") = ""
                        dtRow("store_no_dsp2") = ""
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1
                    End If
                    If cntLines >= pLines Then
                        cntLines = 0
                    End If
                End If
            Next
        End If

        '変更を反映する
        dt.AcceptChanges()

        '--DatatableをDetaSetに追加--
        ds.Tables.Add(dt)

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(ds, "FR005Dt", "order_no", "order_no_cd")                      'オーダーNo


        Return ds   'FR005帳票用のデータセットを返す。

    End Function

    ''' <summary>
    ''' FR015出力用のDataSet実装
    ''' <param name="chakkoujuncard()">着工順カード（出力フラグ、生産日、着工順）</param>
    ''' <returns>FR015帳票用のデータセット</returns>
    Public Function CreateFR015Dataset(
                                  ByVal chakkoujuncard() As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Sc As SqlCommon = New SqlCommon
        'データセットを定義する
        Dim hDataset As DataSet = New DataSet("FR015Dt")    'ヘッダ用

        '---FR015帳票用のデータセット作成---
        'FR015帳票用のデータセット・データテーブルを定義
        Dim ds As DataSet = New DataSet("FR015Ds")
        Dim dt As DataTable = New FR015Ds.FR015DtDataTable

        'FR015ヘッダーの先頭行を取得する。
        Dim dtRow As DataRow = dt.NewRow
        'オブジェクトの編集開始
        dtRow.BeginEdit()
        dtRow("seisan_date") = chakkoujuncard(1)
        dtRow("chakkoujun") = chakkoujuncard(2)
        dtRow.EndEdit()
        dt.Rows.Add(dtRow)  'Datatableに追加

        '変更を反映する
        dt.AcceptChanges()

        '--DatatableをDetaSetに追加--
        ds.Tables.Add(dt)

        Return ds   'FR015帳票用のデータセットを返す。

    End Function


    ''' <summary>
    ''' FR005帳票用ヘッダ情報設定処理
    ''' ・パラメータ情報をもとにFR005帳票用のデータレコード行に情報を書き込む。
    ''' ・ヘッダ情報をセットする
    ''' ・rowKind：0なら、空行扱いとして明細部はクリアする
    ''' ・rowKind：1なら、呼び出し元で明細情報をセットするため、明細部はセットしない。
    ''' </summary>
    ''' <param name="rowKind">行設定種別 0:空行、1:明細あり</param>
    ''' <param name="hdtrow">ヘッダ情報</param>
    ''' <param name="dtRow">書き込み行</param>

    Private Sub SetFR005HeaderRow(
                              ByVal rowKind As Integer,
                              ByVal hdtrow As DataRow,
                              ByRef dtRow As DataRow,
                              ByVal seizonoPrintFlag As Integer)
        '--ヘッダ部--
        dtRow("item_name_h") = hdtrow("item_name")
        dtRow("order_subject") = hdtrow("order_subject")
        dtRow("order_no") = hdtrow("order_no")
        dtRow("line_color_name") = hdtrow("line_color_name")
        dtRow("ek_no") = hdtrow("ek_no")
        dtRow("s_mark") = hdtrow("s_mark")
        dtRow("order_no_cd") = hdtrow("order_no_cd")
        dtRow("seisan_date") = hdtrow("seisan_date")
        dtRow("chakkoujun") = hdtrow("chakkoujun")

        '区分12,15の場合
        If seizonoPrintFlag = 1 Then
            dtRow("seizo_no_print_flag") = hdtrow("seizo_no_print_flag")
        End If

        '--フッタ部--
        dtRow("tantosha") = hdtrow("tantosha")

        '--明細部--
        '空行指定なら明細部をクリアする。
        If rowKind = 0 Then
            dtRow("store_no") = ""
            dtRow("qty") = ""
            dtRow("item_no") = ""
            dtRow("item_name") = ""
            dtRow("color") = ""
            dtRow("sunpou_shiyou") = ""
            dtRow("store_no_dsp2") = ""
        End If

    End Sub

    ''' <summary>
    ''' FR001出力用のDataSet実装
    ''' ・FR001帳票用のデータを作成するにあたり、ヘッダ、領域Ａ～Ｃでデータ取得を分ける
    ''' 　最終的に一つにする。（空行の挿入があるため）
    ''' ・ヘッダのデータがない場合は、そのDataSetを指定し、終了復帰する。
    ''' ・領域Ａ～Ｃがない場合は、領域ＣのDataSetを指定し、終了復帰する。
    ''' ・領域Ａ～Ｃのデータがあれば、帳票用のDataSetを作成し、戻すようにする。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="floorNo">フロアNo</param>
    ''' <param name="floorNo">担当者</param>
    ''' <param name="connectionInfoForCamDB">CAMDabaseコネクション</param>
    ''' <param name="chakkoujuncard()">着工順カード（出力フラグ、生産日、着工順）</param>
    ''' <returns>FR001帳票用のデータセット</returns>
    Public Function CreateFR001Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String,
                                  ByVal floorNo As String,
                                  ByVal tantosha As String,
                                  ByVal connectionInfoForCamDB As SqlConnection,
                                  ByRef chakkoujuncard() As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Sc As FS002_02Sql = New FS002_02Sql
        'データセットを定義する
        Dim hDataset As DataSet = New DataSet("FR001Dt")    'ヘッダ用
        Dim aDataset As DataSet = New DataSet("FR001Dt")    '領域Ａ
        Dim bDataset As DataSet = New DataSet("FR001Dt")    '領域Ｂ
        Dim cDataset As DataSet = New DataSet("FR001Dt")    '領域Ｃ
        Dim hDataset3 As DataSet = New DataSet("FR001Dt")   'Sマーク用


        '処理用クエリーを定義する
        Dim hQuery = Sc.CreateFR001HeaderQuery()            'ヘッダ取得SQL             
        hQuery.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo
        Dim aQuery = Sc.CreateFR001meisaiA_Query()          '領域Ａ取得SQL
        aQuery.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo
        Dim bQuery = Sc.CreateFR001meisaiB_Query()          '領域Ｂ取得SQL
        bQuery.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo
        Dim cQuery = Sc.CreateFR001meisaiC_Query()          '領域Ｃ取得SQL
        cQuery.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNoS 
        Dim hQuery3 = Sc.CreateFR001HeaderQuery3()          'マーク用SQL             
        hQuery3.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo


        'データコマンドを作成（初回はヘッダ取得SQLを指定）
        Dim command As New SqlCommand(hQuery.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        '明細行とバーコード行が頁をまたいで分かれないようにする
        Dim pLines As Integer = 32 '1頁の行数
        Dim cntLines As Integer '出力明細数をカウント
        Dim addLines As Integer '追加行 

        'FR001帳票用のデータをDBから取得する。
        Try
            'コネクションを開く
            connection.Open()

            'データ読込（ヘッダ取得）
            sDataAdapter.SelectCommand = command
            sDataAdapter.Fill(hDataset, "FR001Dt")
            'データ読込（領域Ａ取得）
            command.CommandText = aQuery.ToString       'SQLを差し替える
            sDataAdapter.Fill(aDataset, "FR001Dt")
            'データ読込（領域Ｂ取得）
            command.CommandText = bQuery.ToString       'SQLを差し替える
            sDataAdapter.Fill(bDataset, "FR001Dt")
            'データ読込（領域Ｃ取得）
            command.CommandText = cQuery.ToString       'SQLを差し替える
            sDataAdapter.Fill(cDataset, "FR001Dt")
            'データ読込（Sマーク用取得）
            command.CommandText = hQuery3.ToString       'SQLを差し替える
            sDataAdapter.Fill(hDataset3, "FR001Dt")


        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '---取得したデータをチェック---
        If hDataset.Tables("FR001Dt").Rows.Count = 0 Then
            Return hDataset             'ヘッダ情報該当データなし。
        End If

        If aDataset.Tables("FR001Dt").Rows.Count = 0 And
            bDataset.Tables("FR001Dt").Rows.Count = 0 And
             cDataset.Tables("FR001Dt").Rows.Count = 0 Then
            Return cDataset             '明細情報該当データなし。
        End If

        '---FR001帳票用のデータセット作成---
        'FR001帳票用のデータセット・データテーブルを定義
        Dim ds As DataSet = New DataSet("FR001Ds")
        Dim dt As DataTable = New FR001Ds.FR001DtDataTable

        'FR001ヘッダーの先頭行を取得する。
        Dim hdtRow = hDataset.Tables("FR001Dt").Rows(0)

        '図面番号の設定
        If hdtRow("ek_no") = "" Then
            '特注番号（ek_no)がブランクの時は図面番号（カーケース）のバーコードを印字する。
            hdtRow("cad_drawing_no_sub") = hdtRow("cad_drawing_no_sub")
        Else
            '特注番号（ek_no)がブランクでない時は、図面番号（品番） のCAD図面番号と図面番号（カーケース）のCAD図面番号のうち
            '外部サーバーのテーブルINJECTIONに存在する方をバーコード印字する。両方存在するときは図面番号（品番）を印字する。
            '別DB用クエリーを定義する
            Dim hQuery2 = Sc.CreateFR001HeaderQuery2()            'ヘッダ取得SQL             
            hQuery2.Replace("@REPLACE1", "'" & hdtRow("cad_drawing_no") & "'")     '画面番号（品番）
            hQuery2.Replace("@REPLACE2", "'" & hdtRow("cad_drawing_no_sub") & "'")     '画面番号（カーケース）
            '別DB用データセットを定義する
            Dim hDataset2 As DataSet = New DataSet()    'ヘッダ用
            '別DB用データコマンドを作成（
            command = New SqlCommand(hQuery2.ToString, connectionInfoForCamDB)
            'SQLデータアダプターを定義
            sDataAdapter = New SqlDataAdapter

            'FR001帳票用のデータを外部DBから取得する。
            Try
                'コネクションを開く
                connectionInfoForCamDB.Open()
                'データ読込（領域Ａ取得）
                sDataAdapter.SelectCommand = command
                sDataAdapter.Fill(hDataset2)
            Catch ex As Exception
                'エラー時SQL出力
                LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                                   ex,
                                   Me.[GetType]().Name)
                '呼び出し元にexceptionを返す
                Throw ex
            Finally
                '実行した SQL コマンドを破棄
                command.Dispose()
                sDataAdapter.Dispose()
                connectionInfoForCamDB.Close()
            End Try
            If hDataset2.Tables(0).Rows.Count > 0 Then
                Dim hdtRow21 As DataRow = hDataset2.Tables(0).Rows(0)
                If hDataset2.Tables(0).Rows.Count > 1 Then
                    Dim hdtRow22 As DataRow = hDataset2.Tables(0).Rows(1)
                    If hdtRow21.Field(Of String)("DrawingNo") = hdtRow("cad_drawing_no") Then
                        hdtRow("cad_drawing_no_sub") = hdtRow21.Field(Of String)("DrawingNo")
                    Else
                        hdtRow("cad_drawing_no_sub") = hdtRow22.Field(Of String)("DrawingNo")
                    End If
                Else
                    hdtRow("cad_drawing_no_sub") = hdtRow21.Field(Of String)("DrawingNo")
                End If
            Else '図面番号（品番）、図面番号（カーケース）ともに外部サーバに登録がない場合
                '図面番号の先頭がNの場合先頭を「N##」に置き換えて再検索
                Dim cadDrawingNo As String = hdtRow("cad_drawing_no")
                Dim cadDrawingNoSub As String = hdtRow("cad_drawing_no_sub")

                '先頭がNの場合先頭を「N##」に置き換えて再検索
                If Strings.Left(cadDrawingNo, 1) = "N" Then
                    cadDrawingNo = "N##" & cadDrawingNo.Substring(3)
                End If

                If Strings.Left(cadDrawingNoSub, 1) = "N" Then
                    cadDrawingNoSub = "N##" & cadDrawingNoSub.Substring(3)
                End If

                hQuery2 = Sc.CreateFR001HeaderQuery2()            'ヘッダ取得SQL             
                hQuery2.Replace("@REPLACE1", "'" & cadDrawingNo & "'")     '画面番号（品番）
                hQuery2.Replace("@REPLACE2", "'" & cadDrawingNoSub & "'")     '画面番号（カーケース）
                '別DB用データセットを定義する
                hDataset2 = New DataSet()    'ヘッダ用
                '別DB用データコマンドを作成（
                command = New SqlCommand(hQuery2.ToString, connectionInfoForCamDB)
                'SQLデータアダプターを定義
                sDataAdapter = New SqlDataAdapter

                Try
                    'コネクションを開く
                    connectionInfoForCamDB.Open()
                    'データ読込（領域Ａ取得）
                    sDataAdapter.SelectCommand = command
                    sDataAdapter.Fill(hDataset2)
                Catch ex As Exception
                    'エラー時SQL出力
                    LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                                   ex,
                                   Me.[GetType]().Name)
                    '呼び出し元にexceptionを返す
                    Throw ex
                Finally
                    '実行した SQL コマンドを破棄
                    command.Dispose()
                    sDataAdapter.Dispose()
                    connectionInfoForCamDB.Close()
                End Try

                If hDataset2.Tables(0).Rows.Count > 0 Then
                    Dim hdtRow21 As DataRow = hDataset2.Tables(0).Rows(0)
                    If hDataset2.Tables(0).Rows.Count > 1 Then
                        Dim hdtRow22 As DataRow = hDataset2.Tables(0).Rows(1)
                        If hdtRow21.Field(Of String)("DrawingNo") = hdtRow("cad_drawing_no") Then
                            hdtRow("cad_drawing_no_sub") = hdtRow21.Field(Of String)("DrawingNo")
                        Else
                            hdtRow("cad_drawing_no_sub") = hdtRow22.Field(Of String)("DrawingNo")
                        End If
                    Else
                        hdtRow("cad_drawing_no_sub") = hdtRow21.Field(Of String)("DrawingNo")
                    End If
                Else

                    hdtRow("cad_drawing_no_sub") = ""

                End If
            End If
        End If

        If floorNo = "2" Then
            hdtRow("sukashi2F") = "2F"  '2Fの場合に透かし文字（明細：透かし文字）
            If hDataset3.Tables("FR001Dt").Rows.Count = 0 Then
                hdtRow("s_mark") = ""
            Else
                hdtRow("s_mark") = "S"  '2Fの場合に透かし文字S（明細情報を取得しヘッダに設定：透かし文字）
                chakkoujuncard = {"1", hdtRow("seisan_date"), hdtRow("chakkoujun")}  '着工順カード出力対象
            End If

        End If

        '--フッタ情報--
        hdtRow("tantosha") = tantosha  '担当者名

        addLines = 0
        cntLines = 0 '出力明細数をカウント
        Dim fc016 As FC016 = New FC016
        '--領域Ａ情報があれば、ヘッダ情報含め帳票用データを格納する--
        If aDataset.Tables("FR001Dt").Rows.Count > 0 Then

            For Each row As DataRow In aDataset.Tables("FR001Dt").Rows
                '印刷条件追加　
                If row("oya_fo_no") = "" Or (row("oya_fo_no") = "1" And hdtRow("koguchi_color") = row("fo_no")) Or (row("oya_fo_no") = "10" And hdtRow("cabinet_color") = row("fo_no")) Then

                    Dim dtRow As DataRow
                    '必要なのは1行か2行か3行か
                    addLines = 0
                    If floorNo = "2" Then
                        ''If Left(row("store_no"), 2) = "52" Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                        If (Left(row("store_no"), 2) = "52" And Len(row("store_no")) >= 6) Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                            addLines += 1
                        End If
                    End If
                    If row("ko_item_no") <> "" Then
                        addLines += 2 '子品目は常にバーコードあり
                    End If
                    If addLines = 0 Then
                        '改頁の考慮不要
                    ElseIf pLines - cntLines > addLines Then
                        '今まで通り
                    Else
                        For i As Integer = 1 To pLines - cntLines
                            dtRow = dt.NewRow
                            'オブジェクトの編集開始
                            dtRow.BeginEdit()
                            'FR001帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                            SetFR001HeaderRow(0, hdtRow, floorNo, dtRow)
                            dtRow("item_no_barcd") = ""
                            dtRow("item_no_barcd_num") = ""
                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                        Next
                        cntLines = 0
                    End If

                    dtRow = dt.NewRow
                    'オブジェクトの編集開始
                    dtRow.BeginEdit()
                    '--ヘッダ部--
                    'FR001帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                    SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)
                    If floorNo = "2" Then
                        ''If Left(row("store_no"), 2) = "52" Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                        If (Left(row("store_no"), 2) = "52" And Len(row("store_no")) >= 6) Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                            '2F --明細_領域Ａ--(1行目)
                            dtRow("store_no") = row("store_no")
                            dtRow("qty") = row("picking_qty")
                            dtRow("store_no_dsp2") = row("store_no_dsp2")

                            '品目コードバーコード設定
                            If (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                                dtRow("item_no_barcd") = fc016.BcrEdit(row("store_no").ToString)
                                dtRow("item_no_barcd_num") = row("store_no")
                            Else
                                dtRow("item_no_barcd") = fc016.BcrEdit(row("item_no_barcd").ToString)
                                dtRow("item_no_barcd_num") = row("item_no_barcd")
                            End If

                            dtRow("item_name") = row("item_name")
                            dtRow("color") = row("color")
                            dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                            dtRow("tegumi_hantei") = row("tegumi_hantei")
                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                            cntLines = cntLines + 1

                            'バーコード有2行目-品目コードのみ表示
                            dtRow = dt.NewRow
                            dtRow.BeginEdit()
                            SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)
                            dtRow("store_no") = ""
                            dtRow("qty") = ""
                            dtRow("item_no") = row("item_no")
                            dtRow("item_name") = ""
                            dtRow("color") = ""
                            dtRow("sunpou_shiyou") = ""
                            dtRow("store_no_dsp2") = ""
                            dtRow("tegumi_hantei") = 0
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                            cntLines = cntLines + 1

                        Else
                            '2F --明細_領域Ａ--(1行目)
                            dtRow("store_no") = row("store_no")
                            dtRow("qty") = row("picking_qty")
                            dtRow("item_no") = row("item_no")
                            dtRow("item_name") = row("item_name")
                            dtRow("color") = row("color")
                            dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                            dtRow("store_no_dsp2") = row("store_no_dsp2")
                            dtRow("tegumi_hantei") = row("tegumi_hantei")
                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                            cntLines = cntLines + 1
                        End If
                    Else
                        '1F --明細_領域Ａ--(1行目)
                        dtRow("store_no") = row("store_no")
                        dtRow("qty") = row("picking_qty")
                        dtRow("item_no") = row("item_no")
                        dtRow("item_name") = row("item_name")
                        dtRow("color") = row("color")
                        dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                        dtRow("store_no_dsp2") = row("store_no_dsp2")
                        dtRow("tegumi_hantei") = row("tegumi_hantei")
                        'オブジェクトの編集終了
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1
                    End If

                    If row("ko_item_no") <> "" Then
                        'リストに印刷する部品が、m_picking_parts_bomのoya_item_noに該当する場合は、ko_item_no も その部品の直下に印字する
                        'かつバーコード印字
                        '--明細_領域Ａ--(1行目)子品目
                        dtRow = dt.NewRow
                        'オブジェクトの編集開始
                        dtRow.BeginEdit()
                        'FR001帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                        SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)
                        dtRow("store_no") = row("ko_storage_no") & "-" & row("ko_shelf_no")
                        dtRow("qty") = ""
                        dtRow("store_no_dsp2") = row("ko_storage_no") & "-" & row("ko_shelf_no")

                        '品目コードバーコード設定
                        dtRow("item_no_barcd") = fc016.BcrEdit(row("ko_item_no").ToString)
                        dtRow("item_no_barcd_num") = row("ko_item_no")

                        dtRow("item_name") = row("ko_item_name")
                        dtRow("color") = ""
                        dtRow("sunpou_shiyou") = row("ko_sunpou_shiyou")
                        dtRow("tegumi_hantei") = row("ko_tegumi_hantei")
                        'オブジェクトの編集終了
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1

                        'バーコード有2行目-子品目コードのみ表示
                        dtRow = dt.NewRow
                        dtRow.BeginEdit()
                        SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)
                        dtRow("store_no") = ""
                        dtRow("qty") = ""
                        dtRow("item_no") = row("ko_item_no")
                        dtRow("item_name") = ""
                        dtRow("color") = ""
                        dtRow("sunpou_shiyou") = ""
                        dtRow("store_no_dsp2") = ""
                        dtRow("tegumi_hantei") = 0
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1
                    End If
                    If cntLines >= pLines Then
                        cntLines = 0
                    End If
                End If
            Next

            If bDataset.Tables("FR001Dt").Rows.Count > 0 Or cDataset.Tables("FR001Dt").Rows.Count > 0 Then
                If floorNo = "2" Then
                    '--領域Ａの最後に空行をセット--
                    Dim dtKara As DataRow = dt.NewRow
                    dtKara.BeginEdit()
                    '--ヘッダ部--
                    'FR001帳票用ヘッダ情報設定処理を呼び出す（dtKaraに書込む）
                    SetFR001HeaderRow(0, hdtRow, floorNo, dtKara)
                    'オブジェクトの編集終了
                    dtKara.EndEdit()
                    dt.Rows.Add(dtKara)  'Datatableに追加
                    cntLines = cntLines + 1

                Else
                    '--領域Ａの最後に空行をセット--
                    Dim dtKara As DataRow = dt.NewRow
                    dtKara.BeginEdit()
                    '--ヘッダ部--
                    'FR001帳票用ヘッダ情報設定処理を呼び出す（dtKaraに書込む）
                    SetFR001HeaderRow(0, hdtRow, floorNo, dtKara)
                    'オブジェクトの編集終了
                    dtKara.EndEdit()
                    dt.Rows.Add(dtKara)  'Datatableに追加
                    cntLines = cntLines + 1
                End If
                If cntLines >= pLines Then
                    cntLines = 0
                End If
            End If
        End If

        '--領域Ｂ情報があれば、ヘッダ情報含め帳票用データを格納する--
        If bDataset.Tables("FR001Dt").Rows.Count > 0 Then
            Dim i As Integer = 0    '製造オーダーレコードのカウンタ
            For Each row As DataRow In bDataset.Tables("FR001Dt").Rows
                '印刷条件追加　
                If row("oya_fo_no") = "" Or (row("oya_fo_no") = "1" And hdtRow("koguchi_color") = row("fo_no")) Or (row("oya_fo_no") = "10" And hdtRow("cabinet_color") = row("fo_no")) Then


                    '--空行挿入チェック処理--
                    '２回目以降の製造オーダーレコード時なら空行を入れる。
                    '領域Ｂは製造オーダーレコード、ピッキングデータレコード、最後は空行の順で
                    'データを詰めるためここで処理する。

                    'データ識別の情報を取得
                    Dim karaCheck As String = row("sort1").ToString
                    'sort1="1"なら製造オーダーのレコード
                    If karaCheck.Equals("1") Then
                        '製造オーダーレコードのカウントアップ
                        i += 1
                        '1以上なら、ピッキングデータレコード処理済みとみなし空行を追加する
                        If i > 1 And cntLines > 0 Then

                            If floorNo = "2" Then
                                '--領域Ｂに空行をセット--
                                Dim dtKaraB As DataRow = dt.NewRow
                                dtKaraB.BeginEdit()
                                '--ヘッダ部--
                                'FR001帳票用ヘッダ情報設定処理を呼び出す（dtKaraBに書込む）
                                SetFR001HeaderRow(0, hdtRow, floorNo, dtKaraB)
                                dtKaraB.EndEdit()
                                dt.Rows.Add(dtKaraB)  'Datatableに追加
                                cntLines = cntLines + 1

                            Else
                                '--領域Ｂに空行をセット--
                                Dim dtKaraB As DataRow = dt.NewRow
                                dtKaraB.BeginEdit()
                                '--ヘッダ部--
                                'FR001帳票用ヘッダ情報設定処理を呼び出す（dtKaraBに書込む）
                                SetFR001HeaderRow(0, hdtRow, floorNo, dtKaraB)
                                dtKaraB.EndEdit()
                                dt.Rows.Add(dtKaraB)  'Datatableに追加
                                cntLines = cntLines + 1
                            End If

                            If cntLines >= pLines Then
                                cntLines = 0
                            End If


                        End If
                    End If


                    '--領域Ｂ情報--
                    Dim dtRow As DataRow
                    '必要なのは1行か2行か3行か
                    addLines = 0
                    If floorNo = "2" Then
                        ''If Left(row("store_no"), 2) = "52" Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                        If (Left(row("store_no"), 2) = "52" And Len(row("store_no")) >= 6) Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                            addLines += 1
                        End If
                    End If
                    If row("ko_item_no") <> "" Then
                        addLines += 2  '子品目は常にバーコードあり
                    End If
                    If addLines = 0 Then
                        '改頁の考慮不要
                    ElseIf pLines - cntLines > addLines Then
                        '今まで通り
                    Else
                        For ii As Integer = 1 To pLines - cntLines
                            dtRow = dt.NewRow
                            'オブジェクトの編集開始
                            dtRow.BeginEdit()
                            'FR001帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                            SetFR001HeaderRow(0, hdtRow, floorNo, dtRow)
                            dtRow("item_no_barcd") = ""
                            dtRow("item_no_barcd_num") = ""
                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                        Next
                        cntLines = 0
                    End If

                    '--領域Ｂ情報--
                    dtRow = dt.NewRow

                    'オブジェクトの編集開始
                    dtRow.BeginEdit()
                    '--ヘッダ部--
                    'FR001帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                    SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)
                    If floorNo = "2" Then
                        ''If Left(row("store_no"), 2) = "52" Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                        If (Left(row("store_no"), 2) = "52" And Len(row("store_no")) >= 6) Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                            '2F --明細_領域Ｂ--(1行目)
                            dtRow("store_no") = row("store_no")
                            dtRow("qty") = row("qty")
                            dtRow("store_no_dsp2") = row("store_no_dsp2")

                            '品目コードバーコード設定
                            If (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                                dtRow("item_no_barcd") = fc016.BcrEdit(row("store_no").ToString)
                                dtRow("item_no_barcd_num") = row("store_no")
                            Else
                                dtRow("item_no_barcd") = fc016.BcrEdit(row("item_no_barcd").ToString)
                                dtRow("item_no_barcd_num") = row("item_no_barcd")
                            End If

                            dtRow("item_name") = row("item_name")
                            dtRow("color") = row("color")
                            dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                            dtRow("tegumi_hantei") = row("tegumi_hantei")

                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                            cntLines = cntLines + 1

                            'バーコード有2行目-品目コードのみ表示
                            dtRow = dt.NewRow
                            dtRow.BeginEdit()
                            SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)

                            dtRow("store_no") = ""
                            dtRow("qty") = ""
                            dtRow("item_no") = row("item_no")
                            dtRow("item_name") = ""
                            dtRow("color") = ""
                            dtRow("sunpou_shiyou") = ""
                            dtRow("store_no_dsp2") = ""
                            dtRow("tegumi_hantei") = 0
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                            cntLines = cntLines + 1
                        Else
                            '2F --明細_領域Ｂ--(1行目)
                            dtRow("store_no") = row("store_no")
                            dtRow("qty") = row("qty")
                            dtRow("item_no") = row("item_no")
                            dtRow("item_name") = row("item_name")
                            dtRow("color") = row("color")
                            dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                            dtRow("store_no_dsp2") = row("store_no_dsp2")
                            dtRow("tegumi_hantei") = row("tegumi_hantei")

                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                            cntLines = cntLines + 1

                        End If
                    Else
                        '1F --明細_領域Ｂ--(1行目)
                        dtRow("store_no") = row("store_no")
                        dtRow("qty") = row("qty")
                        dtRow("item_no") = row("item_no")
                        dtRow("item_name") = row("item_name")
                        dtRow("color") = row("color")
                        dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                        dtRow("store_no_dsp2") = row("store_no_dsp2")
                        dtRow("tegumi_hantei") = row("tegumi_hantei")

                        'オブジェクトの編集終了
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1
                    End If
                    If row("ko_item_no") <> "" Then
                        'リストに印刷する部品が、m_picking_parts_bomのoya_item_noに該当する場合は、ko_item_no も その部品の直下に印字する
                        'かつバーコード印字
                        '2F --明細_領域Ｂ--(1行目)
                        dtRow = dt.NewRow
                        'オブジェクトの編集開始
                        dtRow.BeginEdit()
                        'FR001帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                        SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)
                        dtRow("store_no") = row("ko_storage_no") & "-" & row("ko_shelf_no")
                        dtRow("qty") = ""
                        dtRow("store_no_dsp2") = row("ko_storage_no") & "-" & row("ko_shelf_no")

                        '品目コードバーコード設定
                        dtRow("item_no_barcd") = fc016.BcrEdit(row("ko_item_no").ToString)
                        dtRow("item_no_barcd_num") = row("ko_item_no")

                        dtRow("item_name") = row("ko_item_name")
                        dtRow("color") = ""
                        dtRow("sunpou_shiyou") = row("ko_sunpou_shiyou")
                        dtRow("tegumi_hantei") = row("ko_tegumi_hantei")

                        'オブジェクトの編集終了
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1

                        'バーコード有2行目-品目コードのみ表示
                        dtRow = dt.NewRow
                        dtRow.BeginEdit()
                        SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)

                        dtRow("store_no") = ""
                        dtRow("qty") = ""
                        dtRow("item_no") = row("ko_item_no")
                        dtRow("item_name") = ""
                        dtRow("color") = ""
                        dtRow("sunpou_shiyou") = ""
                        dtRow("store_no_dsp2") = ""
                        dtRow("tegumi_hantei") = 0
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1


                    End If

                    If cntLines >= pLines Then
                        cntLines = 0
                    End If
                End If
            Next

            If cDataset.Tables("FR001Dt").Rows.Count > 0 Then

                If floorNo = "2" Then
                    '--領域Ｂの最後に空行をセット--
                    Dim dtKara As DataRow = dt.NewRow
                    dtKara.BeginEdit()
                    '--ヘッダ部--
                    'FR001帳票用ヘッダ情報設定処理を呼び出す（dtKaraに書込む）
                    SetFR001HeaderRow(0, hdtRow, floorNo, dtKara)
                    'オブジェクトの編集終了
                    dtKara.EndEdit()
                    dt.Rows.Add(dtKara)  'Datatableに追加
                    cntLines = cntLines + 1

                Else
                    '--領域Ｂの最後に空行をセット--
                    Dim dtKara As DataRow = dt.NewRow
                    dtKara.BeginEdit()
                    '--ヘッダ部--
                    'FR001帳票用ヘッダ情報設定処理を呼び出す（dtKaraに書込む）
                    SetFR001HeaderRow(0, hdtRow, floorNo, dtKara)
                    'オブジェクトの編集終了
                    dtKara.EndEdit()
                    dt.Rows.Add(dtKara)  'Datatableに追加
                    cntLines = cntLines + 1
                End If
                If cntLines >= pLines Then
                    cntLines = 0
                End If

            End If
        End If

        '--領域Ｃ情報があれば、ヘッダ情報含め帳票用データセットにを格納する--
        If cDataset.Tables("FR001Dt").Rows.Count > 0 Then
            Dim i As Integer = 0    '最終空白行チェックのためのカウンタ
            For Each row As DataRow In cDataset.Tables("FR001Dt").Rows
                '印刷条件追加　
                If row("oya_fo_no") = "" Or (row("oya_fo_no") = "1" And hdtRow("koguchi_color") = row("fo_no")) Or (row("oya_fo_no") = "10" And hdtRow("cabinet_color") = row("fo_no")) Then

                    Dim dtRow As DataRow

                    '必要なのは1行か2行か3行か
                    addLines = 0
                    If floorNo = "2" Then
                        ''If Left(row("store_no"), 2) = "52" Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                        If (Left(row("store_no"), 2) = "52" And Len(row("store_no")) >= 6) Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                            addLines += 1
                        End If
                    End If
                    If row("ko_item_no") <> "" Then
                        addLines += 2  '子品目は常にバーコードあり
                    End If
                    If addLines = 0 Then
                        '改頁の考慮不要
                    ElseIf pLines - cntLines > addLines Then
                        '今まで通り
                    Else
                        For ii As Integer = 1 To pLines - cntLines
                            dtRow = dt.NewRow
                            'オブジェクトの編集開始
                            dtRow.BeginEdit()
                            'FR001帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                            SetFR001HeaderRow(0, hdtRow, floorNo, dtRow)
                            dtRow("item_no_barcd") = ""
                            dtRow("item_no_barcd_num") = ""
                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                        Next
                        cntLines = 0
                    End If

                    dtRow = dt.NewRow
                    'オブジェクトの編集開始
                    dtRow.BeginEdit()
                    '--ヘッダ部--
                    'FR001帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                    SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)
                    If floorNo = "2" Then
                        ''If Left(row("store_no"), 2) = "52" Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                        If (Left(row("store_no"), 2) = "52" And Len(row("store_no")) >= 6) Or Left(row("store_no"), 2) = "X-" Or (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                            '2F --明細_領域Ｃ--(1行目)
                            dtRow("store_no") = row("store_no")
                            dtRow("qty") = row("qty")
                            dtRow("store_no_dsp2") = row("store_no_dsp2")

                            '品目コードバーコード設定
                            If (Left(row("store_no"), 1) = "P" And Len(row("store_no")) = 4) Then
                                dtRow("item_no_barcd") = fc016.BcrEdit(row("store_no").ToString)
                                dtRow("item_no_barcd_num") = row("store_no")
                            Else
                                dtRow("item_no_barcd") = fc016.BcrEdit(row("item_no_barcd").ToString)
                                dtRow("item_no_barcd_num") = row("item_no_barcd")
                            End If

                            dtRow("item_name") = row("item_name")
                            dtRow("color") = row("color")
                            dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                            dtRow("tegumi_hantei") = row("tegumi_hantei")

                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                            cntLines = cntLines + 1

                            'バーコード有2行目-品目コードのみ表示
                            dtRow = dt.NewRow
                            dtRow.BeginEdit()
                            SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)

                            dtRow("store_no") = ""
                            dtRow("qty") = ""
                            dtRow("item_no") = row("item_no")
                            dtRow("item_name") = ""
                            dtRow("color") = ""
                            dtRow("sunpou_shiyou") = ""
                            dtRow("store_no_dsp2") = ""
                            dtRow("tegumi_hantei") = 0
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                            cntLines = cntLines + 1
                        Else
                            '2F --明細_領域Ｃ--(1行目)
                            dtRow("store_no") = row("store_no")
                            dtRow("qty") = row("qty")
                            dtRow("item_no") = row("item_no")
                            dtRow("item_name") = row("item_name")
                            dtRow("color") = row("color")
                            dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                            dtRow("store_no_dsp2") = row("store_no_dsp2")
                            dtRow("tegumi_hantei") = row("tegumi_hantei")

                            'オブジェクトの編集終了
                            dtRow.EndEdit()
                            dt.Rows.Add(dtRow)  'Datatableに追加
                            cntLines = cntLines + 1

                        End If
                    Else
                        '1F --明細_領域Ｃ--(1行目)
                        dtRow("store_no") = row("store_no")
                        dtRow("qty") = row("qty")
                        dtRow("item_no") = row("item_no")
                        dtRow("item_name") = row("item_name")
                        dtRow("color") = row("color")
                        dtRow("sunpou_shiyou") = row("sunpou_shiyou")
                        dtRow("store_no_dsp2") = row("store_no_dsp2")
                        dtRow("tegumi_hantei") = row("tegumi_hantei")

                        'オブジェクトの編集終了
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1
                    End If
                    If row("ko_item_no") <> "" Then
                        'リストに印刷する部品が、m_picking_parts_bomのoya_item_noに該当する場合は、ko_item_no も その部品の直下に印字する
                        'かつバーコード印字
                        '--明細_領域Ｃ--(1行目)
                        dtRow = dt.NewRow
                        'オブジェクトの編集開始
                        dtRow.BeginEdit()
                        'FR001帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                        SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)
                        dtRow("store_no") = row("ko_storage_no") & "-" & row("ko_shelf_no")
                        dtRow("qty") = ""
                        dtRow("store_no_dsp2") = row("ko_storage_no") & "-" & row("ko_shelf_no")

                        '品目コードバーコード設定
                        dtRow("item_no_barcd") = fc016.BcrEdit(row("ko_item_no").ToString)
                        dtRow("item_no_barcd_num") = row("ko_item_no")

                        dtRow("item_name") = row("ko_item_name")
                        dtRow("color") = ""
                        dtRow("sunpou_shiyou") = row("ko_sunpou_shiyou")
                        dtRow("tegumi_hantei") = row("ko_tegumi_hantei")

                        'オブジェクトの編集終了
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1

                        'バーコード有2行目-品目コードのみ表示
                        dtRow = dt.NewRow
                        dtRow.BeginEdit()
                        SetFR001HeaderRow(1, hdtRow, floorNo, dtRow)

                        dtRow("store_no") = ""
                        dtRow("qty") = ""
                        dtRow("item_no") = row("ko_item_no")
                        dtRow("item_name") = ""
                        dtRow("color") = ""
                        dtRow("sunpou_shiyou") = ""
                        dtRow("store_no_dsp2") = ""
                        dtRow("tegumi_hantei") = 0
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = cntLines + 1
                    End If

                    If cntLines >= pLines Then
                        cntLines = 0
                    End If

                    '---空行の追加---
                    '最終明細行の場合は空行を含めないようにする。
                    If i < cDataset.Tables("FR001Dt").Rows.Count - 1 Then

                        If floorNo = "2" Then
                            Dim dtKara As DataRow = dt.NewRow
                            'オブジェクトの編集開始
                            dtKara.BeginEdit()
                            '--ヘッダ部--
                            'FR001帳票用ヘッダ情報設定処理を呼び出す（dtKaraに書込む）
                            SetFR001HeaderRow(0, hdtRow, floorNo, dtKara)
                            'オブジェクトの編集終了
                            dtKara.EndEdit()
                            dt.Rows.Add(dtKara)  'Datatableに追加
                            cntLines = cntLines + 1

                        Else
                            Dim dtKara As DataRow = dt.NewRow
                            'オブジェクトの編集開始
                            dtKara.BeginEdit()
                            '--ヘッダ部--
                            'FR001帳票用ヘッダ情報設定処理を呼び出す（dtKaraに書込む）
                            SetFR001HeaderRow(0, hdtRow, floorNo, dtKara)
                            'オブジェクトの編集終了
                            dtKara.EndEdit()
                            dt.Rows.Add(dtKara)  'Datatableに追加
                            cntLines = cntLines + 1
                        End If
                        If cntLines >= pLines Then
                            cntLines = 0
                        End If

                    End If
                    i += 1  '処理レコードカウントアップ
                End If
            Next
        End If

        '変更を反映する
        dt.AcceptChanges()

        '--DatatableをDetaSetに追加--
        ds.Tables.Add(dt)

        '--ストアNoの右詰対応を行う--
        For Each row As DataRow In ds.Tables("FR001Dt").Rows
            ''Dim storeRow As String = row("store_no").ToString   'ストアNo
            Dim storeRow As String = row("store_no_dsp2").ToString   'ストアNo
            Dim nameRow As String = row("item_name").ToString   '品名

            'ストアNoにデータがあれば処理をする
            If storeRow.Length > 0 Then
                '次の条件の文字が含まれていなければ右詰め処理をする
                If Not (storeRow.Substring(0, 1) = "M" Or storeRow.Substring(0, 2) = "CM" Or
                        storeRow.Substring(0, 2) = "DM" Or storeRow.Substring(0, 2) = "EM" Or
                        (storeRow.Substring(0, 1) = "P" And storeRow.Length = 4) Or
                    nameRow.Contains("ｽﾃﾝﾚｽｿｺｲﾀ") Or nameRow.Contains("ﾀﾅｲﾀ") Or nameRow.Contains("ｴﾝﾌﾞﾚﾑ")) Then

                    'ストアNo文字列右側のスペースを除去する
                    storeRow = storeRow.TrimEnd()
                    'ストアNo文字列最大値を定義
                    '（帳票レイアウトで文字列幅を調整した場合は値の調整が必要）
                    Dim storeNoMax = 16

                    '16文字以内なら左側を最大値までスペースで埋める
                    If storeRow.Length < storeNoMax Then
                        storeRow = storeRow.PadLeft(storeNoMax) '左スペース埋め
                        '--データカラムに格納--
                        'オブジェクトの編集開始
                        row.BeginEdit()
                        ''row("store_no") = storeRow
                        row("store_no_dsp2") = storeRow
                        'オブジェクトの編集終了
                        row.EndEdit()
                    End If
                End If
            End If
        Next
        '反映
        ds.Tables("FR001Dt").AcceptChanges()

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(ds, "FR001Dt", "order_no", "order_no_cd")                      'オーダーNo
        Lc.AddCheckDigit(ds, "FR001Dt", "cad_drawing_no", "cad_drawing_no_cd")          'CAD図面番号
        Lc.AddCheckDigit(ds, "FR001Dt", "cad_drawing_no_sub", "cad_drawing_no_sub_cd")  'CAD図面番号Sub

        Return ds   'FR001帳票用のデータセットを返す。

    End Function

    ''' <summary>
    ''' FR001帳票用ヘッダ情報設定処理
    ''' ・パラメータ情報をもとにFR001帳票用のデータレコード行に情報を書き込む。
    ''' ・ヘッダ情報をセットする
    ''' ・rowKind：0なら、空行扱いとして明細部はクリアする
    ''' ・rowKind：1なら、呼び出し元で明細情報をセットするため、明細部はセットしない。
    ''' </summary>
    ''' <param name="rowKind">行設定種別 0:空行、1:明細あり</param>
    ''' <param name="hdtrow">ヘッダ情報</param>
    ''' <param name="floorNo">フロアNo</param>
    ''' <param name="dtRow">書き込み行</param>

    Private Sub SetFR001HeaderRow(
                              ByVal rowKind As Integer,
                              ByVal hdtrow As DataRow,
                              ByVal floorNo As String,
                              ByRef dtRow As DataRow)

        '--ヘッダ部--
        dtRow("floor_no") = floorNo
        dtRow("konpou_keitai") = hdtrow("konpou_keitai")
        dtRow("seisan_date") = hdtrow("seisan_date")
        dtRow("order_no") = hdtrow("order_no")
        dtRow("order_no_cd") = hdtrow("order_no_cd")
        dtRow("item_name_h") = hdtrow("item_name_h")
        dtRow("sunpou_shiyou_h") = hdtrow("sunpou_shiyou_h")
        dtRow("order_subject") = hdtrow("order_subject")
        dtRow("ek_no") = hdtrow("ek_no")
        dtRow("option_name") = hdtrow("option_name")
        dtRow("sales_order_no") = hdtrow("sales_order_no")
        dtRow("shukka_date") = hdtrow("shukka_date")
        dtRow("line_color_name") = hdtrow("line_color_name")
        dtRow("cad_drawing_no") = hdtrow("cad_drawing_no")
        dtRow("cad_drawing_no_cd") = hdtrow("cad_drawing_no_cd")
        dtRow("cad_drawing_no_sub") = hdtrow("cad_drawing_no_sub")
        dtRow("cad_drawing_no_sub_cd") = hdtrow("cad_drawing_no_sub_cd")
        dtRow("chakkoujun") = hdtrow("chakkoujun")              '着工順（ヘッダ：透かし文字）
        dtRow("seizo_no_label") = hdtrow("seizo_no_label")      '製造ナンバーラベルマーク（明細：透かし文字）
        dtRow("touchup_pen_code") = hdtrow("touchup_pen_code")  'タッチアップペン品番（明細：透かし文字）
        dtRow("sukashi2F") = hdtrow("sukashi2F")                '透かし文字2F（明細：透かし文字）
        dtRow("s_mark") = hdtrow("s_mark")                      '透かし文字S（明細情報を取得しヘッダに設定：透かし文字）
        dtRow("tantosha") = hdtrow("tantosha")

        '--明細部--
        '空行指定なら明細部をクリアする。
        If rowKind = 0 Then
            dtRow("store_no") = ""
            dtRow("qty") = ""
            dtRow("item_no") = ""
            dtRow("item_name") = ""
            dtRow("color") = ""
            dtRow("sunpou_shiyou") = ""
            dtRow("store_no_dsp2") = ""
            dtRow("tegumi_hantei") = 0
        End If

    End Sub

    ''' <summary>
    ''' FS002_02担当者コンボボックス用のDataSet実装
    ''' </summary>
    ''' <param name="connection">DB接続</param>
    ''' <returns></returns>
    Public Function CreateFS002_02TantoshaDataset(ByVal connection As SqlConnection) As DataSet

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
