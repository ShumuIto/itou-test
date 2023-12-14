Imports System.Data.SqlClient

''' <summary>
''' FC007_扉台車番号採番クラス
''' </summary>
Public Class FC007
    ''' <summary>
    ''' 扉台車番号採番メイン処理
    ''' ・扉台車番号ステータスマスタにおいて、子番号の空き番号を探し、
    ''' 　その空き番号でマスタに登録する。
    ''' 　その後、入力パラメータのオーダーNoで、製造オーダー.一時置場を更新する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="dNo">D番号</param>
    ''' <returns name="resultCode">処理結果(
    ''' "ZC00001"：正常
    ''' "FE00004"：採番できませんでした
    ''' ）</returns>
    Public Function InsertDoorLocationNo(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal dNo As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        '戻り：処理結果
        Dim resultCode As String = "ZC00001"
        Dim ds As DataSet = New DataSet("FC007")
        Dim dataCount As Integer = 0            '取得データカウント
        Dim koLocNo As String = ""              'データ取得の子番号
        Dim addKoLocNo As String = ""           'マスタに追加する子番号

        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '---扉台車番号ステータスマスタからデータを取得---
        Try
            '入力：D番号、戻り：データセット
            ds = GetStatusDoor(connection, dNo)
        Catch ex As Exception
            Throw ex
        End Try

        '取得したデータをチェックする
        dataCount = ds.Tables("FC007").Rows.Count
        If dataCount = 99 Then
            '01 - 99まで埋まっているので採番エラーとする。
            message = "扉台車番号ステータスマスタの子番号は上限（99）です、採番エラー：D番号[" + dNo + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Return "FE00004"
        End If

        '---子番号(ko_loc_no)データを採番する---
        If dataCount = 0 Then
            'データが一件もない場合は、先頭データを作成する
            addKoLocNo = "01"
        Else
            'データがある場合は順に比較し、一致しない値を追加データとする。
            Dim num As Integer = 1
            For i As Integer = 0 To dataCount - 1
                Dim dtRow As DataRow = ds.Tables("FC007").Rows(i)
                koLocNo = dtRow("ko_loc_no")
                If Not koLocNo.Equals(num.ToString("D2")) Then
                    '連番とならない空き番号があれば作成する
                    addKoLocNo = num.ToString("D2")
                    Exit For
                End If
                num += 1
            Next i

            '空き番号データ作成がなければ、次番号の子番号を作成する
            If addKoLocNo.Equals("") Then
                addKoLocNo = num.ToString("D2")

            End If
        End If

        '製造オーダー.一時置場に格納するデータを作成
        Dim locationNo As String = dNo + "-" + addKoLocNo

        '---扉台車番号ステータスマスタ挿入、製造オーダー更新トランザクション処理---
        Try
            resultCode = UpdateSeizoOrderMasterDoor(connection,
                                                    tName,
                                                    orderNo,
                                                    dNo,
                                                    addKoLocNo,
                                                    locationNo)
        Catch ex As Exception
            Throw ex
        End Try

        Return resultCode
    End Function

    ''' <summary>
    ''' 扉台車番号ステータスマスタ取得処理
    ''' ・D番号によりマスタデータを取得する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="dNo">D番号</param>
    ''' <returns name="aDataset">取得したデータセット</returns>
    Private Function GetStatusDoor(
                        ByVal connection As SqlConnection,
                        ByVal dNo As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC007_GetStatusDoorQuery()
        sqlQuery.Replace("@REPLACE0", "'" & dNo & "'")      'D番号

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC007")

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC007")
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
        Return aDataset
    End Function

    ''' <summary>
    '''扉台車番号ステータスマスタ挿入、製造オーダー更新トランザクション処理-
    ''' ・扉台車番号ステータスマスタに採番した子番号を挿入する
    ''' ・オーダーNo対象の製造オーダー.一時置場に採番した子番号で更新する
    ''' ・トランザクション処理が失敗した場合はロールバックする
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="dNo">D番号</param>
    ''' <param name="addKoLocNo">採番した子番号</param>
    ''' <param name="locationNo">一時置場更新データ</param>
    ''' <returns name="resultCode">処理結果</returns>
    Private Function UpdateSeizoOrderMasterDoor(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal dNo As String,
                        ByVal addKoLocNo As String,
                        ByVal locationNo As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '戻り：処理結果（初期値 正常）
        Dim resultCode As String = "ZC00001"

        'データコマンドを定義
        Dim command As SqlCommand
        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing
        '現在日付時刻
        Dim dTime As String

        '---扉台車番号ステータスマスタ挿入の準備---
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery0 = ScFC.CreateFC007_InsertStatusDoorQuery()
        dTime = DateTime.Now.ToString                           '現在日付時刻取得
        sqlQuery0.Replace("@REPLACE0", "'" & dNo & "'")         'D番号
        sqlQuery0.Replace("@REPLACE1", "'" & addKoLocNo & "'")  '採番した子番号
        sqlQuery0.Replace("@REPLACE2", "'" & dTime & "'")       '更新日時
        sqlQuery0.Replace("@REPLACE3", "'" & tName & "'")       '更新ユーザID（入力：端末名）

        '---製造オーダー.一時置場更新の準備---
        Dim sqlQuery1 = ScFC.CreateFC007_UpdateLocationNoQuery()
        sqlQuery1.Replace("@REPLACE0", "'" & orderNo & "'")     'オーダーNo
        sqlQuery1.Replace("@REPLACE1", "'" & locationNo & "'")  '作成した一時置場(D番号-子番号)
        sqlQuery1.Replace("@REPLACE2", "'" & dTime & "'")       '更新日時
        sqlQuery1.Replace("@REPLACE3", "'" & tName & "'")       '更新ユーザID（入力：端末名）

        'データコマンドを作成する
        command = New SqlCommand(sqlQuery0.ToString, connection)

        '--- SQL・トランザクション処理の実行
        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            tran = connection.BeginTransaction
            command.Transaction = tran

            '----扉台車番号ステータスマスタ挿入を実行---
            command.ExecuteNonQuery()

            '---製造オーダー.一時置場更新を実行---
            command.CommandText = sqlQuery1.ToString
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

        Return resultCode
    End Function

End Class
