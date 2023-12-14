Imports System.Data.SqlClient

''' <summary>
''' FC006_カゴ番号採番クラス
''' </summary>
Public Class FC006
    ''' <summary>
    ''' カゴ番号採番メイン処理
    ''' ・受注残データ見出し.カゴ車Noにデータがある場合は一時置場（location_no）を更新する。
    ''' ・受注残データ見出し.カゴ車NoがNullの場合は、対象となる番号採番マスタから情報を取得し
    ''' 　マスタ更新、製造オーダー更新.一時置場、受注残見出し.カゴ車Noを更新する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns name="resultCode">処理結果(
    ''' "ZC00001"：正常
    ''' "ZE00024"：データ無し
    ''' "FE00004"：採番できませんでした
    ''' ）</returns>
    Public Function UpdateTOKLocationNo(
                     ByVal connection As SqlConnection,
                     ByVal tName As String,
                     ByVal orderNo As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        '戻り：処理結果
        Dim resultCode As String = "ZC00001"
        Dim ds As DataSet = New DataSet("FC006")
        Dim salesOrderNo As String = ""     '受注番号
        Dim bumonCode As String = ""        '部門コード
        Dim sfOrderNo As String = ""        '注文番号
        Dim meisaiCount As Integer = 0      '受注残データ明細の件数
        Dim cargoNo As String = ""          'カゴ車No
        Dim masterType As String = ""       '使用するマスタ指定（"T", "O", "K"）
        Dim locNo As String = ""            'マスタから取得したロケーション番号

        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '---オーダーNo、受注残データ情報取得---
        Try
            '入力：オーダーNo、戻り：データセット
            ds = GetSeizoOrder(connection, orderNo)
        Catch ex As Exception
            Throw ex
        End Try

        '取得したレコードをチェックする
        If ds.Tables("FC006").Rows.Count = 0 Then
            '取得したデータがない場合はエラーとして終了復帰する。
            message = "対象オーダーNoのレコードが見当たりません[" + orderNo + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Return "ZE00024"    '該当データが存在しません。
        End If

        '製造オーダー、受注残データの情報を取得する
        Dim dtRow As DataRow = ds.Tables("FC006").Rows(0)
        salesOrderNo = dtRow("sales_order_no")      '受注番号
        bumonCode = dtRow("bumon_code")             '部門コード
        sfOrderNo = dtRow("sf_order_no")            '注文番号
        cargoNo = dtRow("cargo_no")                 'カゴ車No

        '---受注残見出し.注文番号により、受注残データ明細の件数を取得---
        Try
            '入力：注文番号、戻り：データセット
            ds = GetSalesOrderMeisaiCount(connection, sfOrderNo)
        Catch ex As Exception
            Throw ex
        End Try

        '取得したレコードをチェックする
        dtRow = ds.Tables("FC006").Rows(0)
        meisaiCount = Integer.Parse(dtRow("meisai_count"))  '受注残データ明細件数を取得
        If meisaiCount = 0 Then
            '取得したデータがない場合はエラーとして終了復帰する。
            message = "受注残データ明細のレコードが見当たりません。注文番号[" + sfOrderNo + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Return "ZE00024"    '該当データが存在しません。
        End If

        '---取得したカゴ車Noによる一時置場の更新処理---
        If Not String.IsNullOrEmpty(cargoNo) Then
            '---カゴ車Noに値がある場合---
            Try
                '製造オーダー更新処理を行う。
                resultCode = UpdateLocationNo(connection, tName, orderNo, cargoNo)
            Catch ex As Exception
                Throw ex
            End Try
        Else
            '---カゴ車Noに値がない場合---
            If sfOrderNo.Substring(0, 3) = "135" Then
                '---注文番号の先頭3文字が"135"の場合---
                Try
                    'T番号ステータスマスタから、MIN:T番号を取得する
                    masterType = "T"
                    locNo = GetLocStatusTOK(connection, masterType)
                Catch ex As Exception
                    Throw ex
                End Try
                If locNo.Equals("NG") Then
                    'マスタから取得できなかった場合はエラーとして終了復帰する。
                    message = "T番号ステータスマスタで採番できませんでした。"
                    LogCommon.LogError(message, e, Me.[GetType]().Name)
                    Return "FE00004"        '採番できませんでした。
                End If
            Else
                '---それ以外の場合---
                If meisaiCount < 5 Then
                    '---処理の頭で取得した受注残明細データが5件以下の場合---
                    Try
                        'O番号ステータスマスタから、MIN:O番号を取得する
                        masterType = "O"
                        locNo = GetLocStatusTOK(connection, masterType)
                    Catch ex As Exception
                        Throw ex
                    End Try
                    If locNo.Equals("NG") Then
                        'マスタから取得できなかった場合はエラーとして終了復帰する。
                        message = "O番号ステータスマスタで採番できませんでした。"
                        LogCommon.LogError(message, e, Me.[GetType]().Name)
                        Return "FE00004"        '採番できませんでした。
                    End If
                Else
                    '---更にそれ以外の場合---
                    '(meisaiCount >= 5 の場合)
                    Dim result As String = ""
                    Try
                        '処理先頭で取得した部門コード(bumonCode)を条件に
                        '部門マスタから、キャビネットフラグ利用状態を取得する
                        result = GetBumonCabinet(connection, bumonCode)
                    Catch ex As Exception
                        Throw ex
                    End Try
                    If result.Equals("NO") Then
                        '--当該部門でキャビネット未使用なら、--
                        Try
                            'O番号ステータスマスタから、MIN:O番号を取得する
                            masterType = "O"
                            locNo = GetLocStatusTOK(connection, masterType)
                        Catch ex As Exception
                            Throw ex
                        End Try
                        If locNo.Equals("NG") Then
                            'マスタから取得できなかった場合はエラーとして終了復帰する。
                            message = "O番号ステータスマスタで採番できませんでした。"
                            LogCommon.LogError(message, e, Me.[GetType]().Name)
                            Return "FE00004"        '採番できませんでした。
                        End If
                    Else
                        '--当該部門でキャビネット使用なら、--
                        Try
                            'K番号ステータスマスタから、MIN:K番号を取得する
                            masterType = "K"
                            locNo = GetLocStatusTOK(connection, masterType)
                        Catch ex As Exception
                            Throw ex
                        End Try
                        If locNo.Equals("NG") Then
                            'マスタから取得できなかった場合はエラーとして終了復帰する。
                            message = "K番号ステータスマスタで採番できませんでした。"
                            LogCommon.LogError(message, e, Me.[GetType]().Name)
                            Return "FE00004"        '採番できませんでした。
                        End If
                    End If
                End If
            End If

            '---カゴ車Noに値がない場合の更新処理---
            Try
                '--取得対象マスタ、製造オーダー、受注残データ見出し更新処理--
                resultCode = UpdateSeizoOrderMasterTOK(connection,
                                                       tName,
                                                       orderNo,
                                                       salesOrderNo,
                                                       masterType,
                                                       locNo)
            Catch ex As Exception
                Throw ex
            End Try
        End If

        Return resultCode
    End Function

    ''' <summary>
    ''' 製造オーダー・受注残データ見出し情報取得処理
    ''' ・製造オーダー、受注残データ見出しから必要な情報を取得する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns name="aDataset">取得したデータセット</returns>
    Private Function GetSeizoOrder(
                        ByVal connection As SqlConnection,
                        ByVal orderNo As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC006_SeizoOrderQuery()
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")      'オーダーNo

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC006")

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC006")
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
    ''' 受注残データ明細件数取得処理
    ''' ・注文番号で、受注残データ明細の件数を取得する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="sfOrderNo">注文番号</param>
    ''' <returns name="aDataset">取得したデータセット</returns>
    Private Function GetSalesOrderMeisaiCount(
                     ByVal connection As SqlConnection,
                     ByVal sfOrderNo As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC006_SalesOrderMeisaiCountQuery()
        sqlQuery.Replace("@REPLACE0", "'" & sfOrderNo & "'") '注文番号

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC006")

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC006")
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
    ''' 製造オーダー更新処理（指定オーダNoの一時置場を更新する）
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="locationNo">一時置場</param>
    ''' <returns name="resultCode">処理結果</returns>
    Private Function UpdateLocationNo(
                     ByVal connection As SqlConnection,
                     ByVal tName As String,
                     ByVal orderNo As String,
                     ByVal locationNo As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '戻り：処理結果
        Dim resultCode As String = "ZC00001"
        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC006_UpdateLocationNoQuery()

        'SQL文のバインド変数箇所に値を設定する
        Dim dTime As String = DateTime.Now.ToString             '現在日付時刻取得
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")      'オーダーNo
        sqlQuery.Replace("@REPLACE1", "'" & locationNo & "'")   '一時置場
        sqlQuery.Replace("@REPLACE2", "'" & dTime & "'")        '更新日時
        sqlQuery.Replace("@REPLACE3", "'" & tName & "'")        '更新ユーザID（端末名）
        'データコマンドを作成する
        Dim command As SqlCommand = New SqlCommand(sqlQuery.ToString, connection)

        Try
            'コネクションを開く
            connection.Open()
            '---一時置場更新SQLを実行---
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
            command.Dispose()
            connection.Close()
        End Try

        '正常終了した場合は、データセットを返す
        Return resultCode
    End Function

    ''' <summary>
    ''' T番号orO番号orK番号ステータスマスタ取得処理
    ''' ・未使用で最小のものを取得する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="masterType">マスタ種別 "T"：T番号, "O"：O番号, "K"：K番号</param>
    ''' <returns name="aDataset">取得したデータセット</returns>
    Private Function GetLocStatusTOK(
                     ByVal connection As SqlConnection,
                     ByVal masterType As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '戻り：処理結果（初期値 NG：該当データなし）
        Dim resultCode As String = "NG"
        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery As Text.StringBuilder

        If masterType.Equals("T") Then
            '"T"
            sqlQuery = ScFC.CreateFC006_GetLocStatusTQuery()
        ElseIf masterType.Equals("O") Then
            '"O"
            sqlQuery = ScFC.CreateFC006_GetLocStatusOQuery()
        Else
            '"K"
            sqlQuery = ScFC.CreateFC006_GetLocStatusKQuery()
        End If

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC006")

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC006")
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
        If aDataset.Tables("FC006").Rows.Count = 0 Then
            '取得したデータがない場合はエラーとする。
            Return resultCode  'NG:該当データが存在しないを返す。
        End If

        '先頭行のレコードを取得し対象データを取得する
        Dim dtRow As DataRow = aDataset.Tables("FC006").Rows(0)
        resultCode = dtRow("loc_no")

        '取得した最小の番号を返す
        Return resultCode
    End Function

    ''' <summary>
    ''' 部門マスタキャビネット利用検索処理
    ''' ・部門コードを条件にキャビネット利用状態を確認する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="bumonCode">部門コード</param>
    ''' <returns name="resultCode">処理結果 "ZC00001：利用あり、"NO"：データなし"</returns>
    Private Function GetBumonCabinet(
                        ByVal connection As SqlConnection,
                        ByVal bumonCode As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '戻り：処理結果（初期値 NO：該当データなし）
        Dim resultCode As String = "NO"

        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC006_BumonCabinetQuery()
        sqlQuery.Replace("@REPLACE0", "'" & bumonCode & "'")        '部門コード

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC006")

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC006")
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

        '取得したレコードをチェックする
        Dim dtRow = aDataset.Tables("FC006").Rows(0)
        Dim count = Integer.Parse(dtRow("cabinet_count"))  'キャビネット利用件数を取得
        If count > 0 Then
            resultCode = "ZC00001"  'キャビネット利用あり
        End If

        Return resultCode
    End Function

    ''' <summary>
    ''' T,O,K番号ステータスマスタ、製造オーダー、
    ''' 受注残データ見出し.一時置場更新トランザクション処理
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="salesOrderNo">受注番号</param>
    ''' <param name="masterType">マスタ種別 "T"：T番号, "O"：O番号, "K"：K番号</param>
    ''' <param name="locNo">一時置場</param>
    ''' <returns name="resultCode">処理結果</returns>
    Private Function UpdateSeizoOrderMasterTOK(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal salesOrderNo As String,
                        ByVal masterType As String,
                        ByVal locNo As String) As String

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

        '---T or O or K 番号ステータスマスタ更新の準備---
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery0 As Text.StringBuilder

        'マスタ種別に合わせた更新SQLを取得する。
        If masterType.Equals("T") Then
            '"T"
            sqlQuery0 = ScFC.CreateFC006_UpdateLocStatusTQuery()
        ElseIf masterType.Equals("O") Then
            '"O"
            sqlQuery0 = ScFC.CreateFC006_UpdateLocStatusOQuery()
        Else
            '"K"
            sqlQuery0 = ScFC.CreateFC006_UpdateLocStatusKQuery()
        End If
        dTime = DateTime.Now.ToString                           '現在日付時刻取得
        sqlQuery0.Replace("@REPLACE0", "'" & locNo & "'")       '取得したT or O or K 番号
        sqlQuery0.Replace("@REPLACE1", "'" & dTime & "'")       '更新日時
        sqlQuery0.Replace("@REPLACE2", "'" & tName & "'")       '更新ユーザID（入力：端末名）

        '---製造オーダー.一時置場更新の準備---
        Dim sqlQuery1 = ScFC.CreateFC006_UpdateLocationNoQuery()
        sqlQuery1.Replace("@REPLACE0", "'" & orderNo & "'")     'オーダーNo
        sqlQuery1.Replace("@REPLACE1", "'" & locNo & "'")       '取得したT or O or K番号
        sqlQuery1.Replace("@REPLACE2", "'" & dTime & "'")       '更新日時
        sqlQuery1.Replace("@REPLACE3", "'" & tName & "'")       '更新ユーザID（入力：端末名）

        '---受注残データ見出し.カゴ車No更新の準備---
        Dim sqlQuery2 = ScFC.CreateFC006_UpdateSalesHeaderCargoQuery()
        sqlQuery2.Replace("@REPLACE0", "'" & salesOrderNo & "'") '受注番号
        sqlQuery2.Replace("@REPLACE1", "'" & locNo & "'")       '取得したT or O or K 番号
        sqlQuery2.Replace("@REPLACE2", "'" & dTime & "'")       '更新日時
        sqlQuery2.Replace("@REPLACE3", "'" & tName & "'")       '更新ユーザID（入力：端末名）

        'データコマンドを作成する
        command = New SqlCommand(sqlQuery0.ToString, connection)

        '--- SQL・トランザクション処理の実行
        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            tran = connection.BeginTransaction
            command.Transaction = tran

            '---T or O or K番号ステータスマスタ更新を実行---
            command.ExecuteNonQuery()
            '---製造オーダー.一時置場更新を実行---
            command.CommandText = sqlQuery1.ToString
            command.ExecuteNonQuery()
            '---受注残データ見出し.カゴ車No更新を実行---
            command.CommandText = sqlQuery2.ToString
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
