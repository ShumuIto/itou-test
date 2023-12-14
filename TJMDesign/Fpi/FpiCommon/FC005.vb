Imports System.Data.SqlClient

''' <summary>
''' FC005_CM番号採番クラス
''' </summary>
Public Class FC005
    ''' <summary>
    ''' CM番号採番メイン処理
    ''' ・親オーダーの一時置場があれば、その値で子オーダーの一時置場を更新する。
    ''' ・親オーダーの一時置場がなければ、CM番号を採番し、子・親オーダーの一時置場を更新する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns name="resultCode">処理結果(
    ''' "ZC00001"：正常
    ''' "ZE00024"：データ無し
    ''' "FE00003"：入力は親オーダー
    ''' "FE00004"：採番できませんでした(CM番号採番)
    ''' ）</returns>
    Public Function UpdateCMLocationNo(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        '戻り：処理結果
        Dim resultCode As String = "ZC00001"
        Dim ds As DataSet = New DataSet("FC005")
        Dim orderNoCheck As String = ""     '親オーダーチェック情報
        Dim sanshoNo As String = ""         '参照番号
        Dim locationNo1 As String = ""      '一時置場（子オーダー）
        Dim locationNo2 As String = ""      '一時置場（親オーダー）

        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '---オーダーNo情報取得---
        Try
            '入力：オーダーNo、"0":子オーダー情報　戻り：データセット
            ds = GetSeizoOrder(connection, orderNo, "0")
        Catch ex As Exception
            Throw ex
        End Try

        '取得したデータをチェックする
        If ds.Tables("FC005").Rows.Count = 0 Then
            '取得したデータがない場合はエラーとして終了復帰する。
            message = "対象オーダーNoのレコードが見当たりません[" + orderNo + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Return "ZE00024"    '該当データが存在しません。
        End If

        '---親オーダーチェック(SQL内でチェック情報を取得)---
        '先頭行のレコードを取得する
        Dim dtRow As DataRow = ds.Tables("FC005").Rows(0)
        orderNoCheck = dtRow("order_no_check")
        If orderNoCheck.Equals("T") Then
            '取得したデータが親オーダーの場合はエラーとして終了復帰する。
            Return "FE00003"    '入力した製造オーダーは親オーダーです
        End If

        '子オーダーであるため情報を取得する
        sanshoNo = dtRow("oya_order_no")        '参照番号
        locationNo1 = dtRow("location_no")      '一時置場

        '---参照番号から親オーダー情報を取得---
        Try
            '入力：オーダーNo、"1":親オーダー情報　戻り：データセット
            ds = GetSeizoOrder(connection, sanshoNo, "1")
        Catch ex As Exception
            Throw ex
        End Try

        '取得したデータをチェックする
        If ds.Tables("FC005").Rows.Count = 0 Then
            '取得したデータがない場合はエラーとして終了復帰する。
            message = "対象オーダーNoのレコードが見当たりません[" + sanshoNo + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Return "ZE00024"    '該当データが存在しません。
        End If

        '親オーダー情報を取得する
        dtRow = ds.Tables("FC005").Rows(0)
        locationNo2 = dtRow("location_no")      '親オーダーの一時置場

        '---親オーダーの一時置場をチェックする---
        If Not String.IsNullOrEmpty(locationNo2) Then
            '---親オーダーの一時置場がある場合---
            Try
                '--子オーダー更新処理を行う--
                resultCode = UpdateLocationNo(connection, tName, orderNo, locationNo2)
            Catch ex As Exception
                Throw ex
            End Try
        Else
            '---親オーダーの一時置場がない場合---
            'CM番号ステータスマスタからの取得、更新
            '子オーダー・親オーダーの更新を行う
            Try
                'CM番号ステータスマスタから、CM番号（MIN）を取得する
                Dim locNo = GetLocStatusCM(connection)
                If locNo.Equals("NG") Then
                    'マスタから取得できなかった場合はエラーとして終了復帰する。
                    message = "CM番号ステータスマスタで採番できませんでした。"
                    LogCommon.LogError(message, e, Me.[GetType]().Name)
                    Return "FE00004"        '採番できませんでした。
                End If

                '--M番号マスタ、子・親オーダー更新処理を行う--
                resultCode = UpdateSeizoOrderMasterCM(connection,
                                                      tName,
                                                      orderNo,
                                                      sanshoNo,
                                                      locNo)
            Catch ex As Exception
                Throw ex
            End Try
        End If

        Return resultCode
    End Function

    ''' <summary>
    ''' 製造オーダー情報取得処理
    ''' ・出力対象オーダーが、"0":子オーダー情報　の時、orderNoは、オーダーNoを指定
    ''' ・出力対象オーダーが、"1":親オーダー情報　の時、orderNoは、参照番号を指定
    ''' ・0:子オーダー情報のときは「オーダーNoと参照番号のチェック情報」,「参照番号」,「一時置場」を取得。
    ''' ・1:親オーダー情報のときは「一時置場」を取得する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo(オーダーNoまたは参照番号)</param>
    ''' <param name="outputTarget">出力対象オーダー0:子オーダー情報、1:親オーダー情報</param>
    ''' <returns name="aDataset">取得したデータセット</returns>
    Private Function GetSeizoOrder(
                        ByVal connection As SqlConnection,
                        ByVal orderNo As String,
                        ByVal outputTarget As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery As Text.StringBuilder

        If outputTarget.Equals("0") Then
            '子オーダー情報取得のSQLを作成
            sqlQuery = ScFC.CreateFC005_SeizoOrderQuery()
        Else
            '親オーダー情報取得のSQLを作成
            sqlQuery = ScFC.CreateFC005_OyaSeizoOrderQuery()
        End If
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")      'オーダーNoまたは参照番号

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC005")

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC005")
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
        Dim sqlQuery = ScFC.CreateFC005_UpdateLocationNoQuery()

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
            '---子オーダー一時置場更新SQLを実行---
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
    ''' CM番号ステータスマスタ取得処理
    ''' ・CM番号採番用のM番号を取得する。
    ''' ・未使用で最小のものを取得する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns name="aDataset">取得したデータセット</returns>
    Private Function GetLocStatusCM(
                        ByVal connection As SqlConnection) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        '戻り：処理結果（初期値 NG：該当データなし）
        Dim resultCode As String = "NG"

        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC005_GetLocStatusCMQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC005")

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC005")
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
        If aDataset.Tables("FC005").Rows.Count = 0 Then
            '取得したデータがない場合はエラーとする。
            Return resultCode  'NG:該当データが存在しないを返す。
        End If

        '先頭行のレコードを取得し対象データを取得する
        Dim dtRow As DataRow = aDataset.Tables("FC005").Rows(0)
        resultCode = dtRow("loc_no")

        '取得した最小のCM番号を返す
        Return resultCode
    End Function

    ''' <summary>
    ''' CM番号マスタ、製造オーダー（子・親）更新処理（トランザクションあり）
    ''' ・採番したM番号マスタ、子オーダー、親オーダーの一時置場を更新する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="sanshoNo">参照番号</param>
    ''' <param name="locNo">一時置場</param>
    ''' <returns name="resultCode">処理結果</returns>
    Private Function UpdateSeizoOrderMasterCM(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal sanshoNo As String,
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

        '---CM番号ステータスマスタ更新の準備---
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery0 = ScFC.CreateFC005_UpdateLocStatusCMQuery()
        dTime = DateTime.Now.ToString                       '現在日付時刻取得
        sqlQuery0.Replace("@REPLACE0", "'" & locNo & "'")   '取得したM番号
        sqlQuery0.Replace("@REPLACE1", "'" & dTime & "'")   '更新日時
        sqlQuery0.Replace("@REPLACE2", "'" & tName & "'")   '更新ユーザID（入力：端末名）

        '---子オーダー.一時置場更新の準備---
        Dim sqlQuery1 = ScFC.CreateFC005_UpdateLocationNoQuery()
        sqlQuery1.Replace("@REPLACE0", "'" & orderNo & "'") 'オーダーNo
        sqlQuery1.Replace("@REPLACE1", "'" & locNo & "'")   '取得したM番号
        sqlQuery1.Replace("@REPLACE2", "'" & dTime & "'")   '更新日時
        sqlQuery1.Replace("@REPLACE3", "'" & tName & "'")   '更新ユーザID（入力：端末名）

        '---親オーダー.一時置場更新の準備---
        Dim sqlQuery2 = ScFC.CreateFC005_UpdateLocationNoQuery()
        sqlQuery2.Replace("@REPLACE0", "'" & sanshoNo & "'") '参照番号
        sqlQuery2.Replace("@REPLACE1", "'" & locNo & "'")   '取得したM番号
        sqlQuery2.Replace("@REPLACE2", "'" & dTime & "'")   '更新日時
        sqlQuery2.Replace("@REPLACE3", "'" & tName & "'")   '更新ユーザID（入力：端末名）

        'データコマンドを作成する
        command = New SqlCommand(sqlQuery0.ToString, connection)

        '--- SQL・トランザクション処理の実行
        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            tran = connection.BeginTransaction
            command.Transaction = tran

            '---M番号ステータスマスタ更新を実行---
            command.ExecuteNonQuery()

            '---子オーダー.一時置場更新を実行---
            command.CommandText = sqlQuery1.ToString
            command.ExecuteNonQuery()

            '---親オーダー.一時置場更新を実行---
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
