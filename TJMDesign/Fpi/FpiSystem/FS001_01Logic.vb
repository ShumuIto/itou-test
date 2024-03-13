Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS001_01Logic

    ''' <summary>
    ''' FL001出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFL001Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String,
                                  ByVal reprintCheck As Int32,
                                  ByVal kouteiId As String,
                                  ByVal tName As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim query = Sc.CreateFL001Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        Dim reprintStr As String = ""
        If (reprintCheck = 1) Then
            reprintStr = "再"
        End If

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", kouteiId))
            .Add(New SqlParameter("@REPLACE1", reprintStr))
            .Add(New SqlParameter("@REPLACE2", orderNo))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL001Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL001Dt")

            '透かし文字取得
            Lc.GetFL001WaterMark(command, rpDataset, connection)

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
            'connection.Close() #12030対応
        End Try

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FL001Dt", "order_no", "order_no_cd")

        If (rpDataset.Tables("FL001Dt").Rows.Count > 0) Then
            For Each row As DataRow In rpDataset.Tables("FL001Dt").Rows
                'キャビネットグループを確認する
                Dim cgrpNo As Int32 = row.Field(Of Int32)("cabinet_group_no")
                If cgrpNo = -1 Then
                    Dim tshoSalesOrderno As String = row.Field(Of String)("tsho_sales_order_no")

                    'キャビネットグループを設定する
                    Dim Sc2 As SqlCommon = New SqlCommon
                    Dim sqlQuery2 = Sc2.CreateFL001_grpnocQuery()
                    Dim dToday As String = DateTime.Today.ToString       '現在日付
                    sqlQuery2.Replace("@REPLACE1", "'" & dToday & "'")   '更新日

                    'トランザクションを定義
                    Dim tran As SqlTransaction = Nothing
                    'データコマンドを作成
                    Dim command2 As New SqlCommand(sqlQuery2.ToString, connection)

                    'データセットを定義
                    Dim dataset2 As DataSet = New DataSet()

                    'SQLデータアダプターを定義
                    Dim sDataAdapter2 As New SqlDataAdapter
                    Try
                        'コネクションを開く
                        'connection.Open() #12030対応
                        'トランザクションの開始
                        tran = connection.BeginTransaction
                        command2.Transaction = tran
                        'データアダプターにデータコマンドを格納（SQL）
                        sDataAdapter2.SelectCommand = command2
                        'データ読込（データセットに格納する）
                        sDataAdapter2.Fill(dataset2)

                        '該当なし、の場合はゼロ
                        Dim cgrpNo1 As Int32 = dataset2.Tables(0).Rows(0).Field(Of Int32)("max_group_no") + 1

                        'キャビネットグループ番号を設定
                        Dim sqlQuery3 = Sc2.CreateFL001_grpnocInsertNoQuery()
                        sqlQuery3.Replace("@REPLACE1", "'" & dToday & "'")                '処理日
                        sqlQuery3.Replace("@REPLACE2", cgrpNo1)                            'キャビネットグループ番号
                        sqlQuery3.Replace("@REPLACE3", "'" & DateTime.Now.ToString & "'") '更新日時刻
                        sqlQuery3.Replace("@REPLACE4", "'" & tName & "'")                 '更新ユーザID（入力：端末名）
                        sqlQuery3.Replace("@REPLACE5", "'" & tshoSalesOrderno & "'")      'sales_order_no

                        command2.CommandText = sqlQuery3.ToString
                        command2.ExecuteNonQuery()

                        'コミットする
                        tran.Commit()
                        'オブジェクトの編集開始
                        row.BeginEdit()
                        row("cabinet_group_nos") = Microsoft.VisualBasic.Strings.Right("000" & cgrpNo1.ToString(), 3)
                        'オブジェクトの編集終了
                        row.EndEdit()

                    Catch ex As Exception
                        'エラー時SQL出力
                        LogCommon.LogError(Lc.createSqlErrorString(command2).ToString,
                               ex,
                               Me.[GetType]().Name)
                        '呼び出し元にexceptionを返す
                        Throw ex
                    Finally
                        'リソース解放
                        command2.Dispose()
                        sDataAdapter2.Dispose()
                        'connection.Close() #12030対応
                    End Try
                Else
                    If cgrpNo > 0 Then
                        'オブジェクトの編集開始
                        row.BeginEdit()
                        row("cabinet_group_nos") = Microsoft.VisualBasic.Strings.Right("000" & cgrpNo.ToString(), 3)
                        'オブジェクトの編集終了
                        row.EndEdit()
                    End If
                End If
            Next
        End If

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FL002出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFL002Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL002Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", orderNo))
            .Add(New SqlParameter("@REPLACE1", orderNo))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL002Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL002Dt")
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
            'connection.Close() #12030対応
        End Try

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FL002Dt", "order_no", "order_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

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

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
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
            'connection.Open() #12030対応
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
            'connection.Close() #12030対応
        End Try

        '印字対象件数を確認する
        If rpDataset.Tables("FL003Dt").Rows.Count > 0 Then
            LogCommon.LogInfo(String.Format("[FS001] FL003(その1) {0}件です。(オーダー番号{1})", rpDataset.Tables("FL003Dt").Rows.Count, orderNo), Me.[GetType]().Name)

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
            Dim hdtRow = rpDataset.Tables("FL003Dt").Rows(0)

            If hdtRow("sunpou") <> "" And InStr(hdtRow("sunpou"), "X") > 0 Then
                str1 = Strings.Left(hdtRow("sunpou"), InStr(hdtRow("sunpou"), "X") - 1)
                strR = hdtRow("sunpou").Substring(hdtRow("sunpou").IndexOf("X") + 1)
                If InStr(strR, "X") > 0 Then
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
                        'connectionInfoForCamDB.Open() '#12030対応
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
                        'connectionInfoForCamDB.Close() '#12030対応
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
            End If

            'マルナカ存在チェック
            Dim marunakaStr As String = ""
            Dim marunakaFilePath1 As String = marunakaCSVPath1 & hdtRow("cad_drawing_no") & "*.csv"
            Dim marunakaFilePath2 As String = marunakaCSVPath2 & hdtRow("cad_drawing_no") & "*.csv"
            Dim files1 As String = ""
            Dim files2 As String = ""

            ' ファイル一覧取得
            files1 = Dir(marunakaFilePath1)

            If files1 <> "" Then
                marunakaStr = "B"
            Else
                files2 = Dir(marunakaFilePath2)
                If files2 <> "" Then
                    marunakaStr = "B"
                End If
            End If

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

            LogCommon.LogInfo(String.Format("[FS001] FL003(その2) {0}件です。(オーダー番号{1})", rpDataset.Tables("FL003Dt").Rows.Count, orderNo), Me.[GetType]().Name)
        Else
            LogCommon.LogInfo(String.Format("[FS001] FL003(その3) {0}件です。(オーダー番号{1})", rpDataset.Tables("FL003Dt").Rows.Count, orderNo), Me.[GetType]().Name)
            LogCommon.LogInfo(query.ToString, Me.[GetType]().Name)
        End If
        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FL004出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFL004Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL004Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", orderNo))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL004Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL004Dt")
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
            'connection.Close() #12030対応
        End Try

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FL005出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFL005Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL005Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", orderNo))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL005Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL005Dt")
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
            'connection.Close() #12030対応
        End Try

        If (rpDataset.Tables("FL005Dt").Rows.Count > 0) Then
            '品名から数字・ハイフンを抜き出し
            Dim itemName = ExtractionString(rpDataset.Tables("FL005Dt").Rows(0).Field(Of String)("item_name"))
            '品目番号の文字数
            Dim itemNoLength = rpDataset.Tables("FL005Dt").Rows(0).Field(Of String)("item_no").Length

            If (itemNoLength = 6) Then
                '品目番号が6文字の場合
                rpDataset.Tables("FL005Dt").Rows(0).SetField("item_name", itemName)

            ElseIf (itemNoLength = 12) Then
                '品名から数字・ハイフンを抜き出し
                Dim itemName2 = ExtractionString(rpDataset.Tables("FL005Dt").Rows(0).Field(Of String)("item_name2"))

                If Not (itemName2.Equals("")) Then
                    '品目番号が12文字且つ品名マスタ.品名が空以外の場合
                    If (itemName.Equals(itemName2)) Then
                        rpDataset.Tables("FL005Dt").Rows(0).SetField("item_name", itemName)
                    Else
                        rpDataset.Tables("FL005Dt").Rows(0).SetField("item_name", "ORDER SIZE")
                    End If
                Else
                    '品目番号が12文字且つ品名マスタ.品名が空の場合
                    rpDataset.Tables("FL005Dt").Rows(0).SetField("item_name", "ORDER SIZE")
                End If
            Else
                '品目番号が上記以外の場合
                rpDataset.Tables("FL005Dt").Rows(0).SetField("item_name", "ORDER SIZE")
            End If
        End If

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FL006出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="oyaOrderNo">親オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFL006Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal oyaOrderNo As String,
                                  Optional ByVal kouteiID As String = "") As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Mc As MessageCommon = New MessageCommon
        Dim FL006rpt As New FL006

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim query = Sc.CreateFL006Query(False, kouteiID)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", oyaOrderNo))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL006Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL006Dt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
        Finally
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            'connection.Close() #12030対応
        End Try

        '印字対象件数を確認する
        If rpDataset.Tables("FL006Dt").Rows.Count > 0 Then
            'バーコード用チェックデジット更新
            Lc.AddCheckDigit(rpDataset, "FL006Dt", "order_no", "order_no_cd")
        End If

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' 数字ハイフン抽出処理
    ''' </summary>
    ''' <param name="str">抽出元文字列</param>
    ''' <returns></returns>
    Private Function ExtractionString(ByVal str As String) As String
        Dim resultStr As System.Text.StringBuilder = New System.Text.StringBuilder()

        '抽出対象の文字
        Dim ckeckStr As String = "01234567890-"

        Dim i As Integer = 0
        '抽出元文字列の文字数分ループし、文字が一致した場合、戻り値の文字列に追加する
        While (i < str.Length)
            If (ckeckStr.IndexOf(str.Substring(i, 1)) >= 0) Then
                resultStr.Append(str.Substring(i, 1))
            End If
            i = i + 1
        End While
        Return resultStr.ToString()
    End Function

    ''' <summary>
    ''' FR012出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFR012Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR012Query()
        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", "'" & orderNo & "'")      'オーダーNo

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR012Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR012Dt")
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
            'connection.Close() #12030対応
        End Try

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FR003出力用のDataSet実装
    ''' ・FR003帳票用のデータを作成するにあたり、ヘッダ、領域Ａ～Ｃでデータ取得を分ける
    ''' 　最終的に一つにする。（空行の挿入があるため）
    ''' ・ヘッダのデータがない場合は、そのDataSetを指定し、終了復帰する。
    ''' ・領域Ａ～Ｃがない場合は、領域ＣのDataSetを指定し、終了復帰する。
    ''' ・領域Ａ～Ｃのデータがあれば、帳票用のDataSetを作成し、戻すようにする。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns>FR003帳票用のデータセット</returns>
    Public Function CreateFR003Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Sc As FS001_01Sql = New FS001_01Sql

        '明細行と子部品行が頁をまたいで分かれないようにする
        Dim pLines As Integer = 32 '1頁の行数
        Dim cntLines As Integer '出力明細数をカウント

        'データセットを定義する
        Dim hDataset As DataSet = New DataSet("FR003Dt")    'ヘッダ用
        Dim aDataset As DataSet = New DataSet("FR003Dt")    '領域Ａ

        '処理用クエリーを定義する
        Dim hQuery = Sc.CreateFR003HeaderQuery()            'ヘッダ取得SQL             
        hQuery.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo
        Dim aQuery = Sc.CreateFR003meisaiA_Query()          '領域Ａ取得SQL
        aQuery.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo

        'データコマンドを作成（初回はヘッダ取得SQLを指定）
        Dim command As New SqlCommand(hQuery.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        'FR003帳票用のデータをDBから取得する。
        Try
            'コネクションを開く
            'connection.Open() #12030対応

            'データ読込（ヘッダ取得）
            sDataAdapter.SelectCommand = command
            sDataAdapter.Fill(hDataset, "FR003Dt")
            'データ読込（領域Ａ取得）
            command.CommandText = aQuery.ToString       'SQLを差し替える
            sDataAdapter.Fill(aDataset, "FR003Dt")
            'データ読込（領域Ｂ取得）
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
            'connection.Close() #12030対応
        End Try

        '---取得したデータをチェック---
        If hDataset.Tables("FR003Dt").Rows.Count = 0 Then
            Return hDataset             'ヘッダ情報該当データなし。
        End If

        If aDataset.Tables("FR003Dt").Rows.Count = 0 Then
            Return aDataset             '明細情報該当データなし。
        End If

        '---FR003帳票用のデータセット作成---
        'FR003帳票用のデータセット・データテーブルを定義
        Dim ds As DataSet = New DataSet("FR003Ds")
        Dim dt As DataTable = New FR003Ds.FR003DtDataTable

        cntLines = 0 '出力明細数をカウント
        'FR003ヘッダーの先頭行を取得する。
        Dim hdtRow = hDataset.Tables("FR003Dt").Rows(0)

        '--領域Ａ情報があれば、ヘッダ情報含め帳票用データを格納する--
        If aDataset.Tables("FR003Dt").Rows.Count > 0 Then
            For Each row As DataRow In aDataset.Tables("FR003Dt").Rows
                Dim dtRow As DataRow
                If pLines - cntLines > 1 Then
                    '今まで通り
                Else
                    '必要なのは1行か2行か
                    If row("ko_item_no") <> "" Then
                        dtRow = dt.NewRow
                        'オブジェクトの編集開始
                        dtRow.BeginEdit()
                        'FR003帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                        SetFR003HeaderRow(0, hdtRow, dtRow)
                        'オブジェクトの編集終了
                        dtRow.EndEdit()
                        dt.Rows.Add(dtRow)  'Datatableに追加
                        cntLines = 0
                    Else
                        '1行明細なのでOK
                    End If
                End If

                dtRow = dt.NewRow
                'オブジェクトの編集開始
                dtRow.BeginEdit()
                '--ヘッダ部--
                'FR003帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                SetFR003HeaderRow(1, hdtRow, dtRow)
                '--明細_領域Ａ--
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


                If row("ko_item_no") <> "" Then
                    'リストに印刷する部品が、m_picking_parts_bomのoya_item_noに該当する場合は、ko_item_no も その部品の直下に印字する
                    dtRow = dt.NewRow
                    'オブジェクトの編集開始
                    dtRow.BeginEdit()
                    'FR003帳票用ヘッダ情報設定処理を呼び出す（dtRowに書込む）
                    SetFR003HeaderRow(1, hdtRow, dtRow)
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
                End If
                If cntLines >= pLines Then
                    cntLines = 0
                End If
            Next
        End If



        '変更を反映する
        dt.AcceptChanges()

        '--DatatableをDetaSetに追加--
        ds.Tables.Add(dt)

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(ds, "FR003Dt", "order_no", "order_no_cd")              'オーダーNo
        Lc.AddCheckDigit(ds, "FR003Dt", "cad_drawing_no", "cad_drawing_no_cd")  'CAD図面番号

        Return ds   'FR003帳票用のデータセットを返す。

    End Function

    ''' <summary>
    ''' FR003帳票用ヘッダ情報設定処理
    ''' ・パラメータ情報をもとにFR003帳票用のデータレコード行に情報を書き込む。
    ''' ・ヘッダ情報をセットする
    ''' ・rowKind：0なら、空行扱いとして明細部はクリアする
    ''' ・rowKind：1なら、呼び出し元で明細情報をセットするため、明細部はセットしない。
    ''' </summary>
    ''' <param name="rowKind">行設定種別 0:空行、1:明細あり</param>
    ''' <param name="hdtrow">ヘッダ情報</param>
    ''' <param name="dtRow">書き込み行</param>

    Private Sub SetFR003HeaderRow(
                              ByVal rowKind As Integer,
                              ByVal hdtrow As DataRow,
                              ByRef dtRow As DataRow)
        '--ヘッダ部--
        dtRow("order_no") = hdtrow("order_no")
        dtRow("order_no_cd") = hdtrow("order_no_cd")
        dtRow("item_name_h") = hdtrow("item_name_h")
        dtRow("order_subject") = hdtrow("order_subject")
        dtRow("ek_no") = hdtrow("ek_no")
        dtRow("cad_drawing_no") = hdtrow("cad_drawing_no")
        dtRow("cad_drawing_no_cd") = hdtrow("cad_drawing_no_cd")
        dtRow("sales_order_no") = hdtrow("sales_order_no")
        dtRow("comment1_2") = hdtrow("comment1_2")
        dtRow("shukka_date") = hdtrow("shukka_date")
        dtRow("line_color_name") = hdtrow("line_color_name")
        dtRow("memo1_2") = hdtrow("memo1_2")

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
    ''' 端末ID・工程IDに紐づくマスターテーブル情報を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="terminalId">端末ID</param>
    ''' <param name="kouteiId">工程ID</param>
    ''' <returns></returns>
    Public Function SelTerminalId(ByVal connection As SqlConnection, ByVal terminalId As String, ByVal kouteiId As String) As FS001_01master
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim query = Sc.CreateFS001_01SelTerminalIdQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", terminalId))
            .Add(New SqlParameter("@REPLACE1", kouteiId))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            'connection.Open() #12030対応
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
            'connection.Close() #12030対応
        End Try

        Dim result As FS001_01master = New FS001_01master
        If (dataset.Tables(0).Rows.Count > 0) Then
            '戻り値がある場合は空文字以外を設定する
            result.list_printer_name = dataset.Tables(0).Rows(0).Field(Of String)("list_printer_name")
            result.label_printer_name_1 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_1")
            result.label_printer_name_2 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_2")
            result.label_printer_name_3 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_3")
            result.label_printer_name_4 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_4")
            result.label_printer_name_5 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_5")
            result.order_status = dataset.Tables(0).Rows(0).Field(Of String)("order_status")
            result.oya_order_status = dataset.Tables(0).Rows(0).Field(Of String)("oya_order_status")
            result.location_no_type = dataset.Tables(0).Rows(0).Field(Of String)("location_no_type")
            result.drawing_file_type = dataset.Tables(0).Rows(0).Field(Of String)("drawing_file_type")
            result.print_report_type = dataset.Tables(0).Rows(0).Field(Of String)("print_report_type")
            result.parts_no_label_flag = dataset.Tables(0).Rows(0).Field(Of String)("parts_no_label_flag")
            result.print_order_type = dataset.Tables(0).Rows(0).Field(Of String)("print_order_type")
            result.koutei_name = dataset.Tables(0).Rows(0).Field(Of String)("koutei_name")
            result.door_sign_flag = dataset.Tables(0).Rows(0).Field(Of Boolean)("door_sign_flag")
            result.count_reset_time = dataset.Tables(0).Rows(0).Field(Of String)("count_reset_time")
            result.Fs001_hidoki_flag = dataset.Tables(0).Rows(0).Field(Of Boolean)("fs001_hidouki_flag")
        End If

        Return result

    End Function

    ''' <summary>
    ''' 入力されたオーダーNo.に関する情報を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function GetOrderNoInfo(ByVal connection As SqlConnection, ByVal orderNo As String) As FS001_01Inputs
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim query = Sc.CreateFS001_01GetOrderNoQuery()


        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            'connection.Open() #12030対応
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
            'connection.Close() #12030対応
        End Try

        Dim result As FS001_01Inputs = New FS001_01Inputs
        If (dataset.Tables(0).Rows.Count > 0) Then
            '戻り値がある場合は空文字以外を設定する
            result.order_no = dataset.Tables(0).Rows(0).Field(Of String)("order_no")
            result.oya_order_no = dataset.Tables(0).Rows(0).Field(Of String)("oya_order_no")
            result.order_status = dataset.Tables(0).Rows(0).Field(Of String)("order_status")
            result.last_update_time = dataset.Tables(0).Rows(0).Field(Of DateTime)("last_update_time")
            result.last_update_user_id = dataset.Tables(0).Rows(0).Field(Of String)("last_update_user_id")
            result.sales_order_no = dataset.Tables(0).Rows(0).Field(Of String)("sales_order_no")
            result.ek_no = dataset.Tables(0).Rows(0).Field(Of String)("ek_no")
        End If

        Return result

    End Function

    ''' <summary>
    ''' 入力されたオーダーNo.に関する親情報を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function GetOyaOrderNoInfo(ByVal connection As SqlConnection, ByVal orderNo As String) As FS001_01InputsOya
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim query = Sc.CreateFS001_01GetOyaOrderNoQuery()


        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            'connection.Open() #12030対応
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
            'connection.Close() #12030対応
        End Try

        Dim result As FS001_01InputsOya = New FS001_01InputsOya
        If (dataset.Tables(0).Rows.Count > 0) Then
            '戻り値がある場合は空文字以外を設定する
            result.order_no = dataset.Tables(0).Rows(0).Field(Of String)("order_no")
            result.oya_order_no = dataset.Tables(0).Rows(0).Field(Of String)("oya_order_no")
            result.order_status = dataset.Tables(0).Rows(0).Field(Of String)("order_status")
            result.oya_order_status = dataset.Tables(0).Rows(0).Field(Of String)("oya_order_status")
            result.bumon_code = dataset.Tables(0).Rows(0).Field(Of String)("bumon_code")
            result.oya_bumon_code = dataset.Tables(0).Rows(0).Field(Of String)("oya_bumon_code")
        End If

        Return result

    End Function

    ''' <summary>
    '''扉台車番号解放処理
    ''' ・入力オーダーNoより、親・子オーダーのオーダーNo、一時置場、
    ''' 　扉台車ステータスマスタ情報を取得する。
    ''' ・取得した情報から、扉台車ステータスマスタの該当データを削除する。
    ''' ・扉台車ステータスマスタに紐づく製造オーダーの一時置場をクリアする
    ''' ・トランザクション処理が失敗した場合はロールバックする
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns name="resultCode">処理結果</returns>
    Public Function DeleteDoorMasterUpdateLocationNo(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '戻り：処理結果（初期値 正常）
        Dim resultCode As String = "ZC00001"
        'データコマンドを定義
        Dim command As SqlCommand
        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing

        '扉台車番号解放対象オーダーNo情報取得SQL作成
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery0 = Sc.CreateFS001_01Fc_OrderNoQuery()
        sqlQuery0.Replace("@REPLACE0", "'" & orderNo & "'")     '入力：オーダーNo

        'データコマンドを作成する（初回は解放対象オーダーNo情報取得SQLを指定）
        command = New SqlCommand(sqlQuery0.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim ds As DataSet = New DataSet

        '---SQL・トランザクション処理の実行---
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'トランザクションの開始
            tran = connection.BeginTransaction
            command.Transaction = tran

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            '--扉台車番号解放対象オーダーNo情報取得--
            sDataAdapter.Fill(ds)

            'オーダーNo情報があれば、
            '扉台車番号ステータスマスタ削除、製造オーダー.一時置場クリアを行う
            If ds.Tables(0).Rows.Count > 0 Then

                Dim orderNoSet As String = ""   'オーダーNo条件まとめ

                For Each row As DataRow In ds.Tables(0).Rows
                    '一時置場クリア用にオーダーNoを足し込む
                    '(製造オーダー.一時置場のクリア時のパラメータに使用）
                    orderNoSet += "'" & row("order_no") & "',"

                    '扉台車番号ステータスマスタ削除SQLの取得
                    Dim sqlQuery1 = Sc.CreateFS001_01Fc_DeleteDoorMasterQuery()
                    sqlQuery1.Replace("@REPLACE0", "'" & row("loc_no") & "'")       'D番号
                    sqlQuery1.Replace("@REPLACE1", "'" & row("ko_loc_no") & "'")    '子番号

                    '--扉台車番号ステータスマスタ削除を実行--
                    command.CommandText = sqlQuery1.ToString    '削除SQLをセット
                    command.ExecuteNonQuery()
                Next

                '--製造オーダー.一時置場のクリアを実行--
                '製造オーダー.一時置場更新（クリア）SQLの取得
                Dim sqlQuery2 = Sc.CreateFS001_01Fc_UpdateLocationNoQuery()
                orderNoSet = orderNoSet.TrimEnd(CType(",", Char))   '最後の","文字を削除し、入れなおす
                sqlQuery2.Replace("@REPLACE0", orderNoSet)          'オーダーNo条件まとめを指定
                Dim dTime As String = DateTime.Now.ToString         '現在日付時刻取得
                sqlQuery2.Replace("@REPLACE1", "'" & dTime & "'")   '更新日時
                sqlQuery2.Replace("@REPLACE2", "'" & tName & "'")   '更新ユーザID（入力：端末名）

                command.CommandText = sqlQuery2.ToString        '一時置場クリア更新SQLセット
                command.ExecuteNonQuery()

                'コミットする
                tran.Commit()
            End If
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
            'connection.Close() #12030対応
        End Try

        Return resultCode

    End Function

    ''' <summary>
    ''' 詳細明細に関する情報を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function GetOrderNoMeisai(ByVal connection As SqlConnection, ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS001_01GetOrderNoMeisaiQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        With paramQuery
            .Append(String.Concat("@OrderNo"))
        End With

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@OrderNo", orderNo))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet("FS001_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset, "FS001_01Dt")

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
            'connection.Close() #12030対応
        End Try

        Return dataset

    End Function

    ''' <summary>
    ''' 入力されたオーダーNoの、頭8桁が同じオーダー番号を取得する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function GetOrderNos(ByVal connection As SqlConnection, ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim sqlquery = Sc.CreateFS001_01GetOrderNos()

        '入力オーダー番号の頭8桁
        sqlquery.Replace("@REPLACE", "'" & orderNo.Substring(0, 8) & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlquery.ToString, connection)

        'データセットを定義
        Dim lpdataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(lpdataset)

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
            'connection.Close() #12030対応
        End Try

        Return lpdataset

    End Function


    ''' <summary>
    ''' 入力された受注番号を取得する（工程：品揃・別梱）
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function GetOrderNosShinazoroe(ByVal connection As SqlConnection, ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim sqlquery = Sc.CreateFS001_01GetOrderNosShinazoroe()

        '入力受注番号
        sqlquery.Replace("@REPLACE", orderNo)

        'データコマンドを作成
        Dim command As New SqlCommand(sqlquery.ToString, connection)

        'データセットを定義
        Dim lpdataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            'connection.Open() #12030対応
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(lpdataset)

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
            'connection.Close() #12030対応
        End Try

        Return lpdataset

    End Function



    ''' <summary>
    ''' 本日の処理数取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="terminalId">端末ID</param>
    ''' <param name="orderStatus">オーダーステータスID</param>
    ''' <returns></returns>
    Public Function GetTranCount(ByVal connection As SqlConnection,
                                          ByVal terminalId As String,
                                          orderStatus As String,
                                          count_reset_time As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim query = Sc.CreateFS001_01GetTranCount()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        Dim dStart As String = ""
        Dim dEnd As String = ""

        Dim hReset As Integer = Integer.Parse(count_reset_time.Substring(0, 2))
        Dim mReset As Integer = Integer.Parse(count_reset_time.Substring(3, 2))
        Dim sReset As Integer = Integer.Parse(count_reset_time.Substring(6, 2))
        If TimeSpan.Compare(DateTime.Now.TimeOfDay, New TimeSpan(hReset, mReset, sReset)) = -1 Then
            dStart = DateTime.Today.AddDays(-1).ToString("yyyy/MM/dd") & " " & count_reset_time
            dEnd = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
        Else
            dStart = DateTime.Today.ToString("yyyy/MM/dd") & " " & count_reset_time
            dEnd = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
        End If


        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", terminalId))
            .Add(New SqlParameter("@REPLACE1", orderStatus))
            .Add(New SqlParameter("@REPLACE2", dStart))
            .Add(New SqlParameter("@REPLACE3", dEnd))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            command.CommandTimeout = 300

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
            'connection.Close() #12030対応
        End Try

        '正常終了した場合は、データセットを返す
        Return dataset

    End Function


    ''' <summary>
    ''' CCBバッチを起動するか否かを判断するSQL文を実行する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <param name="inputTerminalId"></param>
    ''' <returns></returns>
    Public Function GetCCBbatexInfo(ByVal connection As SqlConnection, ByVal orderNo As String, ByVal inputTerminalId As String) As Boolean
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim query = Sc.CreateFS001_01GetCCBexQuery()

        '戻り値
        Dim rtnVal As Boolean = False

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE1", "'" & orderNo & "'")
        query.Replace("@REPLACE2", "'" & inputTerminalId & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            'connection.Open() #12030対応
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
            'connection.Close() #12030対応
        End Try

        If (dataset.Tables(0).Rows.Count > 0) Then
            rtnVal = False 'バッチを実行しない。
        Else
            rtnVal = True 'バッチを実行する。
        End If

        Return rtnVal

    End Function

    ''' <summary>
    ''' FL013出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="reprintCheck">再印刷チェックフラグ</param>
    ''' <returns></returns>
    Public Function CreateFL013Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String,
                                  ByVal reprintCheck As Int32,
                                  ByVal printOrderType As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim sqlQuery = Sc.CreateFL013Query(printOrderType)

        'パラメータに渡す値を紐付ける
        Dim reprintStr As String = ""
        If (reprintCheck = 1) Then
            reprintStr = "再"
        End If

        'SQL文のバインド変数箇所に値を設定する
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")
        sqlQuery.Replace("@REPLACE1", "'" & reprintStr & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL013Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            command.CommandTimeout = 300
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL013Dt")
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
            'connection.Close() #12030対応
        End Try

        '印字対象件数を確認する
        If rpDataset.Tables("FL013Dt").Rows.Count > 0 Then
            'バーコード用チェックデジット更新
            Lc.AddCheckDigit(rpDataset, "FL013Dt", "order_no", "order_no_cd")
        End If
        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FL014出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFL014Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim sqlQuery = Sc.CreateFL014Query()

        'SQL文のバインド変数箇所に値を設定する
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL014Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            'connection.Open() #12030対応
            command.CommandTimeout = 300
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL014Dt")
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
            'connection.Close() #12030対応
        End Try

        '印字対象件数を確認する
        If rpDataset.Tables("FL014Dt").Rows.Count > 0 Then
            'バーコード用チェックデジット更新
            Lc.AddCheckDigit(rpDataset, "FL014Dt", "order_no", "order_no_cd")
        End If
        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function
End Class


''' <summary>
''' 入力情報用クラス
''' </summary>
Public Class FS001_01Inputs
    ''' <summary>
    ''' オーダーNo
    ''' </summary>
    Public Property order_no As String
    ''' <summary>
    ''' 参照番号
    ''' </summary>
    Public Property oya_order_no As String
    ''' <summary>
    ''' オーダー状態
    ''' </summary>
    Public Property order_status As String
    ''' 更新日時
    ''' </summary>
    Public Property last_update_time As String
    ''' 更新ユーザー
    ''' </summary>
    Public Property last_update_user_id As String
    ''' <summary>
    ''' 受注番号
    ''' </summary>
    Public Property sales_order_no As String
    ''' <summary>
    ''' EK番号
    ''' </summary>
    Public Property ek_no As String

End Class


''' <summary>
''' 入力情報親用クラス
''' </summary>
Public Class FS001_01InputsOya
    ''' <summary>
    ''' オーダーNo
    ''' </summary>
    Public Property order_no As String
    ''' <summary>
    ''' 参照番号
    ''' </summary>
    Public Property oya_order_no As String
    ''' <summary>
    ''' オーダー状態
    ''' </summary>
    Public Property order_status As String
    ''' <summary>
    ''' 親オーダー状態
    ''' </summary>
    Public Property oya_order_status As String
    ''' <summary>
    ''' 部門コード
    ''' </summary>
    Public Property bumon_code As String
    ''' <summary>
    ''' 親部門コード
    ''' </summary>
    Public Property oya_bumon_code As String
End Class


''' <summary>
''' 端末・工程マスタ情報用クラス
''' </summary>
Public Class FS001_01master
    ''' <summary>
    ''' 帳票プリンタ名
    ''' </summary>
    Public Property list_printer_name As String
    ''' <summary>
    ''' ラベルプリンタ名1
    ''' </summary>
    Public Property label_printer_name_1 As String
    ''' <summary>
    ''' ラベルプリンタ名2
    ''' </summary>
    Public Property label_printer_name_2 As String
    ''' <summary>
    ''' ラベルプリンタ名3
    ''' </summary>
    Public Property label_printer_name_3 As String
    ''' <summary>
    ''' ラベルプリンタ名4
    ''' </summary>
    Public Property label_printer_name_4 As String
    ''' <summary>
    ''' ラベルプリンタ名5
    ''' </summary>
    Public Property label_printer_name_5 As String
    ''' <summary>
    ''' オーダー状況（ステータス）
    ''' </summary>
    Public Property order_status As String
    ''' 親オーダー状況（ステータス）
    ''' </summary>
    Public Property oya_order_status As String
    ''' <summary>
    ''' 一時置場採番
    ''' </summary>
    Public Property location_no_type As String
    ''' <summary>
    ''' 図面ファイル起動
    ''' </summary>
    Public Property drawing_file_type As String
    ''' <summary>
    ''' 出力帳票
    ''' </summary>
    Public Property print_report_type As String
    ''' <summary>
    ''' 部材番号ラベル出力フラグ
    ''' </summary>
    ''' <returns></returns>
    Public Property parts_no_label_flag As String
    ''' <summary>
    ''' 出力対象オーダー
    ''' </summary>
    Public Property print_order_type As String
    ''' <summary>
    ''' 工程名（koutei_name）
    ''' </summary>
    Public Property koutei_name As String
    ''' <summary>
    ''' （door_sign_flag）
    ''' </summary>
    Public Property door_sign_flag As String
    ''' <summary>
    ''' （count_reset_time）
    ''' </summary>
    Public Property count_reset_time As String
    ''' <summary>
    ''' （fs001_hidoki_flag）#12030
    ''' </summary>
    Public Property Fs001_hidoki_flag As String


End Class