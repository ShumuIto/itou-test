Imports System.Data.SqlClient

''' <summary>
''' FC002_オーダー状況ステータス変更クラス
''' </summary>
Public Class FC002
    ''' <summary>
    ''' オーダー状況ステータス変更メイン処理
    ''' ・入力パラメータに応じた情報で製造オーダーのオーダー状況ステータスを更新する。
    ''' ・出力対象オーダーが"0"：子オーダー更新、"1":子・親オーダーを更新する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="orderStatus">オーダー状況ステータス"20":印刷完了, "40":完了</param>
    ''' <param name="oyaOrderStatus">親オーダー状況ステータス"20":印刷完了, "40":完了</param>
    ''' <param name="outputTarget">出力対象オーダー</param>
    ''' <param name="asUpdateFlag">AS更新フラグ（TrueならASを更新）</param>
    ''' <returns name="resultCode">処理結果(
    ''' "ZC00001"：正常
    ''' "ZC00002"：パラメータ異常
    ''' "ZE00024"：データ無し
    ''' ）</returns>
    Public Function UpdateStatus(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal orderStatus As String,
                        ByVal oyaOrderStatus As String,
                        ByVal outputTarget As String,
                        Optional ByVal asUpdateFlag As Boolean = False) As String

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
                                                oyaOrderStatus,
                                                outputTarget,
                                                asUpdateFlag)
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
    ''' <param name="oyaOrderStatus">親オーダー状況ステータス</param>
    ''' <param name="outputTarget">出力対象オーダー</param>
    ''' <param name="outputTarget">AS更新フラグ（TrueならASを更新）</param>
    ''' <returns name="resultCode">処理結果</returns>
    Private Function UpdateSeizoOrderStatus(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal oyaOrderNo As String,
                        ByVal orderStatus As String,
                        ByVal oyaOrderStatus As String,
                        ByVal outputTarget As String,
                        ByVal asUpdateFlag As Boolean
        ) As String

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

        'データコマンドを定義
        Dim command As SqlCommand
        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing
        '現在日付時刻
        Dim dTime As String

        '---オーダー状況ステータスの更新---
        'オーダー状況ステータスに紐づいた対象SQLを取得する
        If orderStatus.Equals("20") Then
            sqlQuery0 = ScFC.CreateFC002_020_UpdateQuery()
        ElseIf orderStatus.Equals("40") Then
            sqlQuery0 = ScFC.CreateFC002_040_UpdateQuery()
        ElseIf orderStatus.Equals("42") Then '42の場合は指示日付と完了日付を同時に更新する（FS014)
            sqlQuery0 = ScFC.CreateFC002_042_UpdateQuery()
        ElseIf orderStatus.Equals("21") Then 'WT加工ラベル、木口ラベル専用ステータス。親加工ラベル発行までステータス更新させないため
            '更新日時、更新者IDのみ更新する
            sqlQuery0 = ScFC.CreateFC002_021_UpdateQuery()
        Else
            '"20","40"以外の場合、ステータスと更新日時、更新者IDのみ更新する
            sqlQuery0 = ScFC.CreateFC002_Other_Status_UpdateQuery()


            '"20","40"以外は、オーダー状況ステータスがパラメータ異常
            'エラーログを出力する
            'message = "オーダー状況ステータスの設定値が無効です。管理者にお問い合わせください。[" + orderStatus + "]"
            'LogCommon.LogError(message, e, Me.[GetType]().Name)
            'Return "ZC00002"
        End If

        '---オーダー状況ステータス更新の準備---
        'SQL文のバインド変数箇所に値を設定する
        dTime = DateTime.Now.ToString              　　　　　　　'現在日付時刻取得
        sqlQuery0.Replace("@REPLACE0", "'" & orderNo & "'")      '入力：オーダーNo
        sqlQuery0.Replace("@REPLACE1", "'" & orderStatus & "'")  '入力：オーダー状態ステータス
        sqlQuery0.Replace("@REPLACE2", "'" & dTime & "'")        '指示or完了日付
        sqlQuery0.Replace("@REPLACE3", "'" & tName & "'")        '指示or完了WSID（入力：端末名）
        sqlQuery0.Replace("@REPLACE4", "'" & dTime & "'")        '更新日時
        sqlQuery0.Replace("@REPLACE5", "'" & tName & "'")        '更新ユーザID（入力：端末名）
        'データコマンドを作成する
        command = New SqlCommand(sqlQuery0.ToString, connection)

        '--- SQL・トランザクション処理の実行
        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            'tran = connection.BeginTransaction(IsolationLevel.ReadUncommitted) 'ロックを回避するためReadUncommitedにする。ただし親と同時にコミットがよいのでTransactionは残す #11086
            'command.Transaction = tran
            command.CommandTimeout = 300 '#11086

            '---オーダー状況ステータス更新SQLを実行---
            command.ExecuteNonQuery()

            '---親オーダーを更新するSQLを作成---
            If outputTarget.Equals("1") Then
                'オーダー状況ステータスにより対象SQLを取得する
                If oyaOrderStatus.Equals("20") Then
                    sqlQuery1 = ScFC.CreateFC002_020_UpdateQuery()
                ElseIf oyaOrderStatus.Equals("40") Then
                    'orderStatus = "40"の場合を想定
                    sqlQuery1 = ScFC.CreateFC002_040_UpdateQuery()
                Else
                    sqlQuery1 = ScFC.CreateFC002_Other_Status_UpdateQuery()
                End If
                '---親オーダー状況ステータス更新の準備---
                'SQL文のバインド変数箇所に値を設定する
                sqlQuery1.Replace("@REPLACE0", "'" & oyaOrderNo & "'")  '親オーダーNoを指定
                sqlQuery1.Replace("@REPLACE1", "'" & oyaOrderStatus & "'") '親オーダー状態ステータス
                sqlQuery1.Replace("@REPLACE2", "'" & dTime & "'")       '指示or完了日付
                sqlQuery1.Replace("@REPLACE3", "'" & tName & "'")       '指示or完了WSID（入力：端末名）
                sqlQuery1.Replace("@REPLACE4", "'" & dTime & "'")       '更新日時
                sqlQuery1.Replace("@REPLACE5", "'" & tName & "'")       '更新ユーザID（入力：端末名）
                command.CommandText = sqlQuery1.ToString

                '---親オーダー状況ステータス更新SQLを実行---
                command.ExecuteNonQuery()
            End If

            'コミットする
            'tran.Commit()


            'AS/400更新 
            If asUpdateFlag Then
                '入力オーダー
                UpdateAS400Data(connection, tName, orderNo, orderStatus)
                If outputTarget = "1" Then
                    '親オーダー 　
                    '#12644対応　2023/11/24 松野　カウント不正対応
                    UpdateAs400Data(connection, tName, oyaOrderNo, oyaOrderStatus, True)
                End If
            End If

        Catch ex As Exception

            'If Not tran.Equals(Nothing) Then
            '    'トランザクションをロールバックする。
            '    tran.Rollback()
            'End If

            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            'tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

        Return resultCode
    End Function

    ''' <summary>
    ''' 子オーダーNo更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderStatus">オーダー状態ステータス</param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNoDt">更新対象のオーダーNoDt</param>
    Public Sub UpdateKoOrderDtStatus(ByVal connection As SqlConnection, ByVal orderStatus As String, ByVal tName As String, ByVal orderNoDt As DataTable)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文用の変数定義
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC002_koOrder_Status_UpdateQuery()

        '更新者設定
        sqlQuery.Replace("@REPLACE2", "'" & orderStatus & "'")   'オーダー状態ステータス
        Dim dTime As String = DateTime.Now.ToString         '現在日付時刻取得
        sqlQuery.Replace("@REPLACE3", "'" & dTime & "'")   '更新日時
        sqlQuery.Replace("@REPLACE4", "'" & tName & "'")   '更新ユーザID（入力：端末名）

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'テーブルパラメータに渡す値を紐付ける
        Dim sqlParam As SqlParameter = command.Parameters.AddWithValue("@REPLACE", orderNoDt)
        sqlParam.SqlDbType = SqlDbType.Structured

        'ユーザー定義型の設定
        sqlParam.TypeName = "dbo.order_no_tt"

        'トランザクションを定義
        'Dim tran As SqlTransaction = Nothing

        Try

            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            'tran = connection.BeginTransaction
            'command.Transaction = tran
            command.ExecuteNonQuery()
            'コミットする
            'tran.Commit()

        Catch ex As Exception
            'tran.Rollback()
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

    End Sub


    ''' <summary>
    ''' t_user_transaction_log更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="tableName">テーブル名</param>
    ''' <param name="fieldName">フィールド名</param>
    ''' <param name="fieldValue">フィールド値</param>
    ''' <param name="orderNoDt">更新対象のオーダーNoDt</param>
    Public Sub UpdateUserTransactionLogStatus(ByVal connection As SqlConnection, ByVal tName As String, ByVal tableName As String, ByVal fieldName As String, ByVal fieldValue As String, ByVal orderNoDt As DataTable)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文用の変数定義
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC002_User_Transaction_Log_UpdateQuery()

        Dim dTime As String = DateTime.Now.ToString            '現在日付時刻取得
        sqlQuery.Replace("@REPLACE2", "'" & dTime & "'")       '更新日時
        sqlQuery.Replace("@REPLACE3", "'" & tName & "'")       '更新ユーザID（入力：端末名）
        sqlQuery.Replace("@REPLACE4", "'" & tableName & "'")   'テーブル名
        sqlQuery.Replace("@REPLACE5", "'" & fieldName & "'")   'フィールド名
        sqlQuery.Replace("@REPLACE6", "'" & fieldValue & "'")  'フィールド値

        'データコマンドを作成
        Dim sqlQuerysv As String = sqlQuery.ToString()
        Dim command As SqlCommand = New SqlCommand()
        command.Connection = connection

        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing

        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'トランザクションの開始
            'tran = connection.BeginTransaction
            'command.Transaction = tran

            For Each row As DataRow In orderNoDt.Rows
                sqlQuery.Replace("@REPLACE1", "'" & row("order_no") & "'")
                command.CommandText = sqlQuery.ToString()
                command.ExecuteNonQuery()
                sqlQuery.Remove(0, sqlQuery.Length)
                sqlQuery.Append(sqlQuerysv)
            Next

            'コミットする
            'tran.Commit()

        Catch ex As Exception
            'tran.Rollback()
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

    End Sub

    ''' <summary>
    ''' t_user_transaction_log更新用の処理実装 ※オーバーロード
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="tableName">テーブル名</param>
    ''' <param name="fieldName">フィールド名</param>
    ''' <param name="fieldValue">フィールド値</param>
    ''' <param name="orderNo">更新対象のオーダーNo</param>
    Public Sub UpdateUserTransactionLogStatus(ByVal connection As SqlConnection, ByVal tName As String, ByVal tableName As String, ByVal fieldName As String, ByVal fieldValue As String, ByVal orderNo As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文用の変数定義
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC002_User_Transaction_Log_UpdateQuery()

        Dim dTime As String = DateTime.Now.ToString            '現在日付時刻取得
        sqlQuery.Replace("@REPLACE2", "'" & dTime & "'")       '更新日時
        sqlQuery.Replace("@REPLACE3", "'" & tName & "'")       '更新ユーザID（入力：端末名）
        sqlQuery.Replace("@REPLACE4", "'" & tableName & "'")   'テーブル名
        sqlQuery.Replace("@REPLACE5", "'" & fieldName & "'")   'フィールド名
        sqlQuery.Replace("@REPLACE6", "'" & fieldValue & "'")  'フィールド値

        'データコマンドを作成
        Dim sqlQuerysv As String = sqlQuery.ToString()
        Dim command As SqlCommand = New SqlCommand()
        command.Connection = connection

        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing

        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'トランザクションの開始
            'tran = connection.BeginTransaction
            'command.Transaction = tran

            sqlQuery.Replace("@REPLACE1", "'" & orderNo & "'")
            command.CommandText = sqlQuery.ToString()
            command.ExecuteNonQuery()

            'コミットする
            'tran.Commit()

        Catch ex As Exception
            'tran.Rollback()
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

    End Sub

    ''' <summary>
    ''' 在庫引落処理のためups_fs001_inventoryDebit実行
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNoDt">更新対象のオーダーNoDt</param>
    ''' <returns></returns>
    Public Function InventoryDebit(ByVal connection As SqlConnection, ByVal tName As String, ByVal orderNo As String) As String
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

            'connection.Open() 'connectionは参照渡ししているのでOpenしない
            connection.Open()
            '2023/11/08 田尻　AS400は存在しない為、一旦コメントアウト
            'command.Connection = connection
            'command.CommandType = CommandType.StoredProcedure
            'command.CommandText = "usp_as_fc002_zaiko_update"
            'command.CommandTimeout = 300

            'Dim param1 As New SqlParameter
            'param1.ParameterName = "@order_no"
            'param1.SqlDbType = SqlDbType.VarChar
            'param1.Direction = ParameterDirection.Input
            'param1.Value = orderNo
            'command.Parameters.Add(param1)

            'Dim param2 As New SqlParameter
            'param2.ParameterName = "@terminal_id"
            'param2.SqlDbType = SqlDbType.VarChar
            'param2.Direction = ParameterDirection.Input
            'param2.Value = tName
            'command.Parameters.Add(param2)

            'command.ExecuteNonQuery()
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

        Return resultCode

    End Function


    ''' <summary>
    ''' AS400データ更新処理のためups_as_fs005_update実行
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNoDt">更新対象のオーダーNoDt</param>
    ''' <returns></returns>
    Public Function UpdateAs400Data(ByVal connection As SqlConnection, ByVal tName As String, ByVal orderNoDt As DataTable, procName As String) As String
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

            'connection.Open() 'connectionは参照渡ししているのでOpenしない
            connection.Open()
            command.Connection = connection
            command.CommandType = CommandType.StoredProcedure
            command.CommandText = procName
            command.CommandTimeout = 300

            Dim param1 As New SqlParameter
            param1.ParameterName = "@order_no_t"
            param1.SqlDbType = SqlDbType.Structured
            param1.TypeName = "dbo.order_no_tt"
            param1.Direction = ParameterDirection.Input
            param1.Value = orderNoDt
            command.Parameters.Add(param1)

            Dim param2 As New SqlParameter
            param2.ParameterName = "@terminal_id"
            param2.SqlDbType = SqlDbType.VarChar
            param2.Direction = ParameterDirection.Input
            param2.Value = tName
            command.Parameters.Add(param2)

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

        Return resultCode

    End Function


    ''' <summary>
    ''' AS400データ更新処理のためw_fs001_ordernoに登録
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    ''' <returns></returns>
    Public Sub RegstW_Fs_001_Orderno(ByVal connection As SqlConnection, ByVal orderNoDt As DataTable, ByVal command As SqlCommand, ByVal tran As SqlTransaction)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Const TableName As String = "w_fs001_orderno"

        Try
            Dim bc As SqlBulkCopy
            bc = New SqlBulkCopy(connection, SqlBulkCopyOptions.Default, tran) With {
                    .DestinationTableName = TableName
                    }

            bc.WriteToServer(orderNoDt.DefaultView.ToTable(True))

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        End Try

    End Sub

    ''' <summary>
    ''' AS/400データの更新
    ''' 　by norotas
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="picPrintFlag">更新対象のピッキングリスト印刷フラグ</param>
    ''' <param name="koyuStoreFlag">固有ストアフラグ（AS/400の更新時に使用）</oaram>
    ''' <returns name="resultCode">処理結果</returns>
    ''' #12644対応 2023/11/24 松野　引数の変更
    Private Function UpdateAS400Data(
                        ByRef connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal orderStatus As String,
                        Optional ByVal shoriCntFlg As Boolean = False) As String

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
            'connection.Open() 'connectionは参照渡ししているのでOpenしない
            command.Connection = connection
            command.CommandType = CommandType.StoredProcedure
            command.CommandText = "usp_as_fc002_update"
            command.CommandTimeout = 300

            Dim param1 As New SqlParameter
            param1.ParameterName = "@order_no"
            param1.SqlDbType = SqlDbType.Char
            param1.Direction = ParameterDirection.Input
            param1.Value = orderNo
            command.Parameters.Add(param1)

            Dim param2 As New SqlParameter
            param2.ParameterName = "@terminal_id"
            param2.SqlDbType = SqlDbType.VarChar
            param2.Direction = ParameterDirection.Input
            param2.Value = tName
            command.Parameters.Add(param2)

            Dim param3 As New SqlParameter
            param3.ParameterName = "@order_status"
            param3.SqlDbType = SqlDbType.Char
            param3.Direction = ParameterDirection.Input
            param3.Value = orderStatus
            command.Parameters.Add(param3)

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

            'connection.Close()
        End Try

        Return resultCode
    End Function

    Public Function UpdateAs400Data_Scalar(ByVal connection As SqlConnection, ByVal procName As String, ByVal paramName As String, ByVal paramValue As String) As String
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

            connection.Open()
            command.Connection = connection
            command.CommandType = CommandType.StoredProcedure
            command.CommandText = procName
            command.CommandTimeout = 300

            Dim param1 As New SqlParameter
            param1.ParameterName = paramName
            param1.SqlDbType = SqlDbType.NVarChar
            param1.Direction = ParameterDirection.Input
            param1.Value = paramValue
            command.Parameters.Add(param1)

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

        Return resultCode

    End Function

End Class
