Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Imports System.IO

Public Class FS014_02Logic

    ''' <summary>
    ''' FS014_02出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="terminalId">端末ID</param>
    ''' <param name="kubunName">区分名称</param>
    ''' <returns></returns>
    Public Function CreateFS014_02CountDataset(ByVal connection As SqlConnection,
                                               ByVal seisanDate As String,
                                               ByVal seisanCycle As String,
                                               ByVal terminalId As String,
                                               ByVal kubunName As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS014_02Sql = New FS014_02Sql
        Dim query = Sc.CreateFS014_02Query()

        Dim ec As EnumCommon = New EnumCommon
        Select Case kubunName
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F1)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun = '1' THEN mb.FS014_kubun ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun = '1' THEN mb.FS014_kubun ELSE NULL END) AS C")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F2)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun = '2' THEN mb.FS014_kubun ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun = '2' THEN mb.FS014_kubun ELSE NULL END) AS C")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F3)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun = '3' THEN mb.FS014_kubun ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun = '3' THEN mb.FS014_kubun ELSE NULL END) AS C")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F4)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun = '4' AND NOT (fs014_kubun3 = '9' AND s.parts_group_code = 'PSEH')  THEN mb.FS014_kubun ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun = '4' AND NOT (fs014_kubun3 = '9' AND s.parts_group_code = 'PSEH')  THEN mb.FS014_kubun ELSE NULL END) AS C")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F5)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun = '5' THEN mb.FS014_kubun ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun = '5' THEN mb.FS014_kubun ELSE NULL END) AS C")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F6)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun = '6' THEN mb.FS014_kubun ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun = '6' THEN mb.FS014_kubun ELSE NULL END) AS C")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F7)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun = '7' AND NOT(fs014_kubun3 = '10' AND s.parts_group_code = 'PSEH')  THEN (CASE WHEN mb.ko_bumon_code IN ('1819','0210')  THEN mb.FS014_kubun ELSE (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16'  THEN NULL ELSE mb.FS014_kubun END) END) ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun = '7' AND NOT(fs014_kubun3 = '10' AND s.parts_group_code = 'PSEH')  THEN (CASE WHEN mb.ko_bumon_code IN ('1819','0210')  THEN mb.FS014_kubun ELSE (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16'  THEN NULL ELSE mb.FS014_kubun END) END) ELSE NULL END) AS C")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F8)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun2 = '8' AND mb.FS014_kubun3 <> '10' THEN (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN mb.FS014_kubun ELSE NULL END) ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun2 = '8' AND mb.FS014_kubun3 <> '10' THEN (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN mb.FS014_kubun ELSE NULL END) ELSE NULL END) AS C")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F9)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun = '4' AND mb.FS014_kubun3 = '9' AND s.parts_group_code = 'PSEH' THEN mb.FS014_kubun ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun = '4' AND mb.FS014_kubun3 = '9' AND s.parts_group_code = 'PSEH' THEN mb.FS014_kubun ELSE NULL END) AS C")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F10)
                query.Replace("@REPLACE0", "  COUNT(CASE WHEN mb.FS014_kubun = '7' AND mb.FS014_kubun2 = '8' AND mb.FS014_kubun3 = '10' AND s.parts_group_code = 'PSEH' THEN mb.FS014_kubun ELSE NULL END) AS C")
                query.Replace("@REPLACE3", "  COUNT(CASE WHEN mb.FS014_kubun = '7' AND mb.FS014_kubun2 = '8' AND mb.FS014_kubun3 = '10' AND s.parts_group_code = 'PSEH' THEN mb.FS014_kubun ELSE NULL END) AS C")

        End Select

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE1", seisanDate))
            .Add(New SqlParameter("@REPLACE2", seisanCycle))
            .Add(New SqlParameter("@REPLACE4", seisanDate))
            .Add(New SqlParameter("@REPLACE5", seisanCycle))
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
    ''' FS014_02明細出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="kubun">区分</param>
    ''' <returns></returns>
    Public Function CreateFS014_02Dataset(ByVal connection As SqlConnection,
                                          ByVal seisanDate As String,
                                          ByVal seisanCycle As String,
                                          ByVal kubun As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS014_02Sql = New FS014_02Sql
        Dim query = Sc.CreateFS014_02MeisaiQuery()

        Dim ec As EnumCommon = New EnumCommon
        Select Case kubun
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F1)
                query.Replace("@REPLACE2", "AND fs014_kubun = '1'")
                query.Replace("@REPLACE3", "AND s.order_status = '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F2)
                query.Replace("@REPLACE2", "AND fs014_kubun = '2'")
                query.Replace("@REPLACE3", "AND s.order_status = '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F3)
                query.Replace("@REPLACE2", "AND fs014_kubun = '3'")
                query.Replace("@REPLACE3", "AND s.order_status = '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F4)
                'query.Replace("@REPLACE2", "AND (fs014_kubun = '4' AND fs014_kubun3 <> '9')")
                'query.Replace("@REPLACE3", "AND s.order_status = '10' AND s.parts_group_code <> 'PSEH' ")
                query.Replace("@REPLACE2", "AND (fs014_kubun = '4' AND NOT (fs014_kubun3 = '9' AND s.parts_group_code = 'PSEH'))")
                query.Replace("@REPLACE3", "AND s.order_status = '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F5)
                query.Replace("@REPLACE2", "AND fs014_kubun = '5'")
                query.Replace("@REPLACE3", "AND s.order_status = '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F6)
                query.Replace("@REPLACE2", "AND fs014_kubun = '6'")
                query.Replace("@REPLACE3", "AND s.order_status = '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F7)
                'query.Replace("@REPLACE2", "AND (fs014_kubun = '7' AND fs014_kubun3 <> '10') AND (ko_bumon_code IN ('1819','0210') OR (NOT(ko_bumon_code IN('1819','0210')) AND RIGHT(s.sunpou_shiyou,3)<>'X16'))")
                'query.Replace("@REPLACE3", "AND s.order_status = '10' AND s.parts_group_code <> 'PSEH' ")
                query.Replace("@REPLACE2", "AND (fs014_kubun = '7' AND NOT(fs014_kubun3 = '10' AND s.parts_group_code = 'PSEH')) AND (ko_bumon_code IN ('1819','0210') OR (NOT(ko_bumon_code IN('1819','0210')) AND RIGHT(s.sunpou_shiyou,3)<>'X16'))")
                query.Replace("@REPLACE3", "AND s.order_status = '10' ")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F8)
                query.Replace("@REPLACE2", "AND (fs014_kubun2 = '8' AND fs014_kubun3 <> '10') AND RIGHT(s.sunpou_shiyou,3)='X16'")
                query.Replace("@REPLACE3", "AND s.order_status = '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F9)
                query.Replace("@REPLACE2", "AND (fs014_kubun = '4' AND fs014_kubun3 = '9')")
                query.Replace("@REPLACE3", "AND s.order_status = '10' AND s.parts_group_code = 'PSEH' ")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F10)
                query.Replace("@REPLACE2", "AND (fs014_kubun = '7' AND fs014_kubun2 = '8' AND fs014_kubun3 = '10')")
                query.Replace("@REPLACE3", "AND s.order_status = '10' AND s.parts_group_code = 'PSEH' ")
        End Select

        If seisanCycle = "0" Then
            query.Replace("@REPLACE0", "(cd.seisan_date<'" & seisanDate & "' OR (cd.seisan_date='" & seisanDate & "' AND cd.seisan_cycle='0'))")
        Else
            query.Replace("@REPLACE0", "cd.seisan_date<='" & seisanDate & "'")
        End If

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet("FS014_02Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset, "FS014_02Dt")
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
    ''' FL003出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="connectionInfoForCamDB">CAMDabaseコネクション</param>
    ''' <param name="reprintCheck">再印刷チェックフラグ</param>
    ''' <param name="marunakaCSVPath1">マルナカボーリングCSVフォルダパス1</param>
    ''' <param name="marunakaCSVPath2">マルナカボーリングCSVフォルダパス2</param>
    ''' <returns></returns>
    Public Function CreateFL003Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String,
                                  ByVal connectionInfoForCamDB As SqlConnection,
                                  ByVal reprintCheck As Int32,
                                  ByVal marunakaCSVPath1 As String,
                                  ByVal marunakaCSVPath2 As String) As DataSet

        Dim start3 As DateTime = Now

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS014_02Sql = New FS014_02Sql
        Dim query = Sc.CreateFL003Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        Dim reprintStr As String = ""
        If (reprintCheck = 1) Then
            reprintStr = "再"
        End If


        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", orderNo))
            .Add(New SqlParameter("@REPLACE1", reprintStr))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL003Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL003Dt")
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

        '---FL003帳票用のデータセット作成---
        'FL003帳票用のデータセット・データテーブルを定義
        Dim ds As DataSet = New DataSet("FL003Ds")
        Dim dt As DataTable = New FL003Ds.FL003DtDataTable

        Dim str1 As String = ""
        Dim str2 As String = ""
        Dim strR As String = ""
        Dim LowerSize As Decimal = 0.0
        Dim UpperSize As Decimal = 0.0
        Dim LowerCut As Decimal = 0.0
        Dim UpperCut As Decimal = 0.0
        Dim LowerMensu As Integer = 0
        Dim UpperMensu As Integer = 0
        Dim TypeNo As Integer = 0

        'FL003の先頭行を取得する。
        If rpDataset.Tables("FL003Dt").Rows.Count > 0 Then
            LogCommon.LogInfo(String.Format("[FS014] FL003(その1) {0}件です。(オーダー番号{1})", rpDataset.Tables("FL003Dt").Rows.Count, orderNo), Me.[GetType]().Name)
            Dim hdtRow = rpDataset.Tables("FL003Dt").Rows(0)
            If hdtRow("sunpou") <> "" Then
                str1 = Strings.Left(hdtRow("sunpou"), InStr(hdtRow("sunpou"), "X") - 1)
                strR = hdtRow("sunpou").Substring(hdtRow("sunpou").IndexOf("X") + 1)
                str2 = Strings.Left(strR, InStr(strR, "X") - 1)

                If Convert.ToDecimal(str1) > Convert.ToDecimal(str2) Then
                    LowerSize = Convert.ToDecimal(str2)
                    UpperSize = Convert.ToDecimal(str1)
                Else
                    LowerSize = Convert.ToDecimal(str1)
                    UpperSize = Convert.ToDecimal(str2)
                End If

                '別DB用クエリーを定義する
                Dim hQuery2 = Sc.CreateFL003Query2()            'ヘッダ取得SQL             
                hQuery2.Replace("@REPLACE1", "'" & hdtRow("cad_drawing_no") & "'")     '画面番号（品番）
                '別DB用データセットを定義する
                Dim hDataset2 As DataSet = New DataSet()    'ヘッダ用
                '別DB用データコマンドを作成（
                command = New SqlCommand(hQuery2.ToString, connectionInfoForCamDB)
                'SQLデータアダプターを定義
                sDataAdapter = New SqlDataAdapter

                'FL003帳票用のデータを外部DBから取得する。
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
                    Dim hdtRow2 As DataRow = hDataset2.Tables(0).Rows(0)

                    If hdtRow2("Xsize") > hdtRow2("Ysize") Then
                        LowerCut = hdtRow2("Ysize")
                        UpperCut = hdtRow2("Xsize")
                    Else
                        LowerCut = hdtRow2("Xsize")
                        UpperCut = hdtRow2("Ysize")
                    End If

                    UpperMensu = (LowerSize - LowerCut) / 0.5
                    LowerMensu = (UpperSize - UpperCut) / 0.5

                    Select Case LowerMensu
                        Case 0
                            Select Case UpperMensu
                                Case 1
                                    TypeNo = 5
                                Case 2
                                    TypeNo = 6
                                Case Else
                                    TypeNo = 0
                            End Select
                        Case 1
                            Select Case UpperMensu
                                Case 0
                                    TypeNo = 1
                                Case 1
                                    TypeNo = 8
                                Case 2
                                    TypeNo = 7
                                Case Else
                                    TypeNo = 0
                            End Select
                        Case 2
                            Select Case UpperMensu
                                Case 0
                                    TypeNo = 2
                                Case 1
                                    TypeNo = 3
                                Case 2
                                    TypeNo = 4
                                Case Else
                                    TypeNo = 0
                            End Select

                        Case Else
                            TypeNo = 0

                    End Select

                    If TypeNo > 0 Then
                        hdtRow("TypeNo") = TypeNo
                        hdtRow("LowerSize") = LowerSize
                    End If

                End If

            End If

            Dim span As TimeSpan = Now - start3
            LogCommon.LogDebug(String.Format("[FS014] 「・内訳　CreateFL003Dataset開始　＞　マルナカ存在チェック前まで」 は{0}秒です。", span.TotalSeconds))

            'Dim start31 As DateTime = Now
            'マルナカ存在チェック
            Dim marunakaStr As String = ""
            Dim marunakaFilePath1_1 As String = marunakaCSVPath1 & hdtRow("cad_drawing_no") & "_OMOTE.csv"
            Dim marunakaFilePath1_2 As String = marunakaCSVPath1 & hdtRow("cad_drawing_no") & "_URA.csv"
            Dim marunakaFilePath2_1 As String = marunakaCSVPath2 & hdtRow("cad_drawing_no") & "_OMOTE.csv"
            Dim marunakaFilePath2_2 As String = marunakaCSVPath2 & hdtRow("cad_drawing_no") & "_URA.csv"
            Dim files1 As String = ""
            Dim files2 As String = ""

            Dim start32 As DateTime = Now
            ' ファイル一覧取得
            If File.Exists(marunakaFilePath1_1) OrElse File.Exists(marunakaFilePath1_2) Then

                Dim span32 As TimeSpan = Now - start32
                LogCommon.LogDebug(String.Format("[FS014] 「・内訳　マルナカ存在チェック　files1 = Dir(marunakaFilePath1)所要時間」 は{0}秒です。", span32.TotalSeconds))



                'If files1 <> "" Then
                marunakaStr = "B"

            Else
                Dim start34 As DateTime = Now
                If File.Exists(marunakaFilePath2_1) OrElse File.Exists(marunakaFilePath2_2) Then
                    'files2 = Dir(marunakaFilePath2)

                    Dim span34 As TimeSpan = Now - start34
                    LogCommon.LogDebug(String.Format("[FS014] 「・内訳　マルナカ存在チェック　files2 = Dir(marunakaFilePath2)所要時間」 は{0}秒です。", span34.TotalSeconds))

                    'If files2 <> "" Then
                    marunakaStr = "B"
                End If
            End If

            Dim start33 As DateTime = Now

            hdtRow("marunaka") = marunakaStr

            '変更を反映する
            dt.AcceptChanges()

            '--DatatableをDetaSetに追加--
            ds.Tables.Add(dt)

            '反映
            ds.Tables("FL003Dt").AcceptChanges()

            'バーコード用チェックデジット更新
            Lc.AddCheckDigit(rpDataset, "FL003Dt", "order_no", "order_no_cd")
            Lc.AddCheckDigit(rpDataset, "FL003Dt", "cad_drawing_no", "cad_drawing_no_cd")
            Lc.AddCheckDigit(rpDataset, "FL003Dt", "door_kako_code", "door_kako_code_cd")

            Dim span33 As TimeSpan = Now - start33
            LogCommon.LogDebug(String.Format("[FS014] 「・内訳　マルナカ存在チェック　files2 = Dir(marunakaFilePath2)以降の所要時間」 は{0}秒です。", span33.TotalSeconds))

            'Dim span31 As TimeSpan = Now - start31
            'LogCommon.LogDebug(String.Format("[FS014] 「マルナカ存在チェック全体　所要時間」 は{0}秒です。", span31.TotalSeconds))

            LogCommon.LogInfo(String.Format("[FS014] FL003(その2) {0}件です。(オーダー番号{1})", rpDataset.Tables("FL003Dt").Rows.Count, orderNo), Me.[GetType]().Name)
        Else
            LogCommon.LogInfo(String.Format("[FS014] FL003(その3) {0}件です。(オーダー番号{1})", rpDataset.Tables("FL003Dt").Rows.Count, orderNo), Me.[GetType]().Name)
            LogCommon.LogInfo(query.ToString, Me.[GetType]().Name)
        End If
        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function


    '''' <summary>
    '''' 更新処理(FC002踏襲、オーダー状況他複数テーブルを一度のトラン内で更新)
    '''' ・入力パラメータに応じた情報で製造オーダーのオーダー状況ステータスを更新する。
    '''' ・出力対象オーダーが"0"：子オーダー更新、"1":子・親オーダーを更新する。
    '''' </summary>
    '''' <param name="connection"></param>
    '''' <param name="tName">端末名</param>
    '''' <param name="orderNo">オーダーNo</param>
    '''' <param name="orderStatus">オーダー状況ステータス"20":印刷完了, "40":完了</param>
    '''' <param name="outputTarget">出力対象オーダー</param>
    '''' <param name="picPrintFlag">更新対象のピッキングリスト印刷フラグ</param>
    '''' <returns name="resultCode">処理結果(
    '''' "ZC00001"：正常
    '''' "ZC00002"：パラメータ異常
    '''' "ZE00024"：データ無し
    '''' ）</returns>
    'Public Function UpdateSeizoOrder(
    '                    ByVal connection As SqlConnection,
    '                    ByVal tName As String,
    '                    ByVal orderNo As String,
    '                    ByVal orderStatus As String,
    '                    ByVal outputTarget As String,
    '                    ByVal picPrintFlag As String) As String

    '    '共通処理を使用する
    '    Dim Lc As LogicCommon = New LogicCommon
    '    Dim Mc As MessageCommon = New MessageCommon

    '    '戻り：処理結果
    '    Dim resultCode As String = "ZC00001"
    '    Dim retOrderNo As String = ""           '入力パラメータ対象のオーダーNo
    '    Dim retSanshoNo As String = ""          '入力パラメータに紐付く参照番号
    '    Dim retOyaOrderNo As String = ""        '参照番号から導いた、親オーダーNo

    '    'エラー時のメッセージ
    '    Dim message As String = ""
    '    Dim e As Exception = New Exception

    '    '---更新対象のオーダーNoレコードのチェック---
    '    '出力対象オーダーが、"0":入力オーダー、"1":親オーダーの場合の処理
    '    If outputTarget.Equals("0") Or outputTarget.Equals("1") Then
    '        Try
    '            '--製造オーダー情報取得処理--
    '            '指定オーダーNoレコードがあるか取得する
    '            '入力：オーダーNo、取得情報指定は"0":オーダーNo
    '            retOrderNo = GetSeizoOrder(connection, orderNo, "0")
    '        Catch ex As Exception
    '            Throw ex
    '        End Try
    '    Else
    '        '"0","1"以外は出力対象オーダーがパラメータ異常
    '        message = "出力対象オーダーの設定値が無効です。管理者にお問い合わせください。[" + outputTarget + "]"
    '        LogCommon.LogError(message, e, Me.[GetType]().Name)
    '        Return "ZC00002"
    '    End If

    '    '対象のオーダーNoレコードが無い場合はエラー
    '    If retOrderNo.Equals("NG") Then
    '        message = "対象オーダーNoのレコードが見当たりません[" + orderNo + "]"
    '        LogCommon.LogError(message, e, Me.[GetType]().Name)
    '        Return "ZE00024"  '該当データが存在しません。
    '    End If

    '    '---更新対象の親オーダーNoレコードのチェック---
    '    '出力対象オーダーが"1":親オーダーの場合のレコードを取得する
    '    If outputTarget.Equals("1") Then
    '        Try
    '            '--製造オーダー情報取得処理--
    '            '入力：オーダーNo、取得情報指定は"1":参照番号
    '            retSanshoNo = GetSeizoOrder(connection, orderNo, "1")
    '        Catch ex As Exception
    '            Throw ex
    '        End Try
    '        '参照番号が取得できないときはエラー
    '        If retSanshoNo.Equals("NG") Then
    '            message = "参照番号のデータが見つかりません[" + orderNo + "]"
    '            LogCommon.LogError(message, e, Me.[GetType]().Name)
    '            Return "ZE00024"  '該当データが存在しません。
    '        End If

    '        '--取得した参照番号から親オーダーNoレコードを取得--
    '        Try
    '            '--製造オーダー情報取得処理--
    '            '入力：参照番号、取得情報指定は"0":オーダーNo
    '            retOyaOrderNo = GetSeizoOrder(connection, retSanshoNo, "0")
    '        Catch ex As Exception
    '            Throw ex
    '        End Try
    '        '親オーダーNoレコードがない場合はエラー
    '        If retOyaOrderNo.Equals("NG") Then
    '            message = "親オーダーのデータが見つかりません[" + retSanshoNo + "]"
    '            LogCommon.LogError(message, e, Me.[GetType]().Name)
    '            Return "ZE00024"  '該当データが存在しません。
    '        End If
    '    End If

    '    '---オーダー状態更新---
    '    Try
    '        '製造オーダー.オーダー状態ステータス更新処理（トランザクションあり）
    '        resultCode = UpdateSeizoOrderStatus(connection,
    '                                            tName,
    '                                            orderNo,
    '                                            retOyaOrderNo,
    '                                            orderStatus,
    '                                            picPrintFlag,
    '                                            outputTarget)
    '    Catch ex As Exception
    '        Throw ex
    '    End Try

    '    Return resultCode
    'End Function

    '''' <summary>
    '''' 製造オーダー情報取得処理
    '''' ・子オーダー（オーダーNo、参照番号）、参照番号による親オーダーのデータを取得する
    '''' </summary>
    '''' <param name="connection"></param>
    '''' <param name="orderNo">オーダーNoまたは参照番号</param>
    '''' <param name="outputTarget">取得情報指定（"0":オーダーNoを取得, "1":参照番号を取得）</param>
    '''' <returns name="resultOrderNo">取得したオーダーNo or 参照番号 or NG</returns>
    'Private Function GetSeizoOrder(
    '                    ByVal connection As SqlConnection,
    '                    ByVal orderNo As String,
    '                    ByVal outputTarget As String) As String

    '    '共通処理を使用する
    '    Dim Lc As LogicCommon = New LogicCommon
    '    '戻り：処理結果（初期値 NG：該当データなし）
    '    Dim resultCode As String = "NG"

    '    'SQL本文を取得する
    '    Dim ScFC As SqlCommonFC = New SqlCommonFC
    '    Dim sqlQuery = ScFC.CreateFC002_SeizoOrderQuery()
    '    sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")  'オーダーNo or 参照番号

    '    'データコマンドを作成
    '    Dim command As New SqlCommand(sqlQuery.ToString, connection)
    '    'SQLデータアダプターを定義
    '    Dim sDataAdapter As New SqlDataAdapter
    '    'データセットを定義
    '    Dim aDataset As DataSet = New DataSet("FC002")

    '    Try
    '        'コネクションを開く
    '        connection.Open()
    '        'データアダプターにデータコマンドを格納（SQL）
    '        sDataAdapter.SelectCommand = command
    '        'データ読込（データセットに格納する）
    '        sDataAdapter.Fill(aDataset, "FC002")
    '    Catch ex As Exception
    '        'エラー時SQL出力
    '        LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
    '                           ex,
    '                           Me.[GetType]().Name)
    '        '呼び出し元にexceptionを返す
    '        Throw ex
    '    Finally
    '        'リソース解放
    '        command.Dispose()
    '        sDataAdapter.Dispose()
    '        connection.Close()
    '    End Try

    '    '---取得したレコードの中身を確認---。
    '    If aDataset.Tables("FC002").Rows.Count = 0 Then
    '        '取得したデータがない場合はエラーとする。
    '        Return resultCode  'NG:該当データが存在しないを返す。
    '    End If

    '    '先頭行のレコードを取得し対象データを取得する
    '    Dim dtRow As DataRow = aDataset.Tables("FC002").Rows(0)

    '    If outputTarget.Equals("0") Then
    '        '出力対象オーダー:0なら、オーダーNoを取得
    '        resultCode = dtRow("order_no")
    '    Else
    '        'outputTarget.Equals("1") を想定
    '        '出力対象オーダー:1なら、参照番号を取得
    '        resultCode = dtRow("oya_order_no")
    '    End If

    '    Return resultCode
    'End Function

    '''' <summary>
    '''' 製造オーダー.オーダー状態ステータス更新処理（トランザクションあり）
    '''' ・子オーダーまたは親オーダーを更新する
    '''' </summary>
    '''' <param name="connection"></param>
    '''' <param name="tName">端末名</param>
    '''' <param name="orderNo">オーダーNo</param>
    '''' <param name="oyaOrderNo">親オーダーNo</param>
    '''' <param name="orderStatus">オーダー状況ステータス</param>
    '''' <param name="outputTarget">出力対象オーダー</param>
    '''' <param name="picPrintFlag">更新対象のピッキングリスト印刷フラグ</param>
    '''' <returns name="resultCode">処理結果</returns>
    'Private Function UpdateSeizoOrderStatus(
    '                    ByVal connection As SqlConnection,
    '                    ByVal tName As String,
    '                    ByVal orderNo As String,
    '                    ByVal oyaOrderNo As String,
    '                    ByVal orderStatus As String,
    '                    ByVal picPrintFlag As String,
    '                    ByVal outputTarget As String) As String

    '    '共通処理を使用する
    '    Dim Lc As LogicCommon = New LogicCommon
    '    'エラー時のメッセージ
    '    Dim message As String = ""
    '    Dim e As Exception = New Exception

    '    '戻り：処理結果（初期値 正常）
    '    Dim resultCode As String = "ZC00001"

    '    'SQL本文用の変数定義
    '    Dim ScFC As SqlCommonFC = New SqlCommonFC
    '    Dim sqlQuery0 As Text.StringBuilder
    '    Dim sqlQuery1 As Text.StringBuilder
    '    'Dim sqlQuery2 As Text.StringBuilder
    '    'Dim sqlQuery3 As Text.StringBuilder
    '    'Dim sqlQuery4 As Text.StringBuilder

    '    'データコマンドを定義
    '    Dim command As SqlCommand
    '    'トランザクションを定義
    '    Dim tran As SqlTransaction = Nothing
    '    '現在日付時刻
    '    Dim dTime As String

    '    '---オーダー状況ステータスの更新---
    '    'オーダー状況ステータスに紐づいた対象SQLを取得する
    '    If orderStatus.Equals("20") Then
    '        sqlQuery0 = ScFC.CreateFC002_020_UpdateQueryFS014()

    '        '---オーダー状況ステータス更新の準備---
    '        'SQL文のバインド変数箇所に値を設定する
    '        dTime = DateTime.Now.ToString                     '現在日付時刻取得
    '        sqlQuery0.Replace("@REPLACE0", "'" & orderNo & "'")      '入力：オーダーNo
    '        sqlQuery0.Replace("@REPLACE1", "'" & orderStatus & "'")  '入力：オーダー状態ステータス
    '        sqlQuery0.Replace("@REPLACE2", "'" & dTime & "'")        '更新日時
    '        sqlQuery0.Replace("@REPLACE3", "'" & tName & "'")        '更新ユーザID（入力：端末名）
    '        'データコマンドを作成する
    '        command = New SqlCommand(sqlQuery0.ToString, connection)

    '        '--- SQL・トランザクション処理の実行
    '        Try
    '            'コネクションを開く
    '            connection.Open()
    '            'トランザクションの開始
    '            tran = connection.BeginTransaction
    '            command.Transaction = tran

    '            '---オーダー状況ステータス更新SQLを実行---
    '            command.ExecuteNonQuery()

    '            '---親オーダーを更新するSQLを作成---
    '            If outputTarget.Equals("1") Then
    '                'オーダー状況ステータスにより対象SQLを取得する
    '                sqlQuery1 = ScFC.CreateFC002_020_UpdateQueryFS014()

    '                '---親オーダー状況ステータス更新の準備---
    '                'SQL文のバインド変数箇所に値を設定する
    '                sqlQuery1.Replace("@REPLACE0", "'" & oyaOrderNo & "'")  '親オーダーNoを指定
    '                sqlQuery1.Replace("@REPLACE1", "'" & orderStatus & "'") 'オーダー状態ステータス
    '                sqlQuery1.Replace("@REPLACE2", "'" & dTime & "'")       '更新日時
    '                sqlQuery1.Replace("@REPLACE3", "'" & tName & "'")       '更新ユーザID（入力：端末名）
    '                command.CommandText = sqlQuery1.ToString

    '                '---親オーダー状況ステータス更新SQLを実行---
    '                command.ExecuteNonQuery()
    '            End If

    '            'Dim Sc As SqlCommon = New SqlCommon
    '            ''---ピッキングリスト印刷フラグ更新---
    '            'sqlQuery2 = Sc.CreateFS005_01PicFlagsUpdateQuery()
    '            'sqlQuery2.Replace("@REPLACE0", "'" & tName & "'")
    '            'sqlQuery2.Replace("@REPLACE1", "'" & orderNo & "'")
    '            'sqlQuery2.Replace("@REPLACE2", "'" & dTime & "'")   '更新日時
    '            'sqlQuery2.Replace("@REPLACE3", "'" & tName & "'")   '更新ユーザID（入力：端末名）
    '            'sqlQuery2.Replace("@REPLACE4", picPrintFlag)   '印刷フラグ pic_print_flag_1,2,3
    '            'command.CommandText = sqlQuery2.ToString
    '            'command.ExecuteNonQuery()

    '            ''---M番号解放処理---
    '            'sqlQuery3 = Sc.CreateFS005_01LocStatusMUpdateQuery()
    '            'sqlQuery3.Replace("@REPLACE0", "'" & DateTime.Now.ToString & "'")
    '            'sqlQuery3.Replace("@REPLACE1", "'" & tName & "'")
    '            'sqlQuery3.Replace("@REPLACE2", "'" & orderNo & "'")
    '            'command.CommandText = sqlQuery3.ToString
    '            'command.ExecuteNonQuery()

    '            ''---CM番号解放処理---
    '            'sqlQuery4 = Sc.CreateFS005_01LocStatusCMUpdateQuery()
    '            'sqlQuery4.Replace("@REPLACE0", "'" & DateTime.Now.ToString & "'")
    '            'sqlQuery4.Replace("@REPLACE1", "'" & tName & "'")
    '            'sqlQuery4.Replace("@REPLACE2", "'" & orderNo & "'")
    '            'command.CommandText = sqlQuery4.ToString
    '            'command.ExecuteNonQuery()


    '            'コミットする
    '            tran.Commit()

    '        Catch ex As Exception
    '            'トランザクションをロールバックする。
    '            tran.Rollback()
    '            'エラー時SQL出力
    '            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
    '                           ex,
    '                           Me.[GetType]().Name)
    '            '呼び出し元にexceptionを返す
    '            Throw ex
    '        Finally
    '            'リソース解放
    '            tran.Dispose()
    '            command.Dispose()
    '            connection.Close()
    '        End Try
    '    Else
    '        '"20"以外は、オーダー状況ステータスがパラメータ異常
    '        'エラーログを出力する
    '        message = "オーダー状況ステータスの設定値が無効です。管理者にお問い合わせください。[" + orderStatus + "]"
    '        LogCommon.LogError(message, e, Me.[GetType]().Name)
    '        Return "ZC00002"
    '    End If

    '    Return resultCode

    'End Function

    ''' <summary>
    ''' FS014_02 fs014_draw_flag取得用クエリ
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="kouteiId">工程ID</param>
    ''' <returns>Integer</returns>
    Public Function CreateFS014_02drawflag(ByVal connection As SqlConnection,
                                               ByVal kouteiId As String) As Integer
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '取得するフラグfs014_draw_flag
        Dim drawFlag As Integer = 0

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery = Sc.CreateFS014_02drawflagQuery()
        sqlQuery.Replace("@REPLACE0", "'" & kouteiId & "'")       '工程ID

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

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

        '工程なので取得できるはずだが、取得できなければゼロ(なにもせずこの処理終了)を設定
        If dataset.Tables(0).Rows.Count = 1 Then
            If (dataset.Tables(0).Rows(0).Field(Of Boolean)("fs014_draw_flag")) Then
                drawFlag = 1
            Else
                drawFlag = 0
            End If
        Else
            drawFlag = 0
        End If

        '正常終了した場合は、fs014_draw_flagを返す
        Return drawFlag


    End Function

    ''' <summary>
    ''' FS014_02 CAD図面番号取得用クエリ
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダー番号</param>
    ''' <returns>String</returns>
    Public Function CreateFS014_02zumenNo(ByVal connection As SqlConnection,
                                               ByVal orderNo As String) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '取得する図面番号
        Dim zumenNo As String = ""

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery = Sc.CreateFS014_02zumenNo()
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")       'オーダー番号

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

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

        '工程なので取得できるはずだが、取得できなければゼロ(なにもせずこの処理終了)を設定
        If dataset.Tables(0).Rows.Count = 1 Then
            zumenNo = dataset.Tables(0).Rows(0).Field(Of String)("cad_drawing_no")
        Else
            zumenNo = ""
        End If

        '正常終了した場合は、cad_drawing_noを返す
        Return zumenNo


    End Function

End Class
