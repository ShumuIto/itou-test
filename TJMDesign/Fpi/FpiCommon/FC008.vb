Imports System.Data.SqlClient

''' <summary>
''' FC008_一時置場手動採番クラス
''' </summary>
Public Class FC008
    ''' <summary>
    ''' 一時置場手動採番メイン処理
    ''' ・入力された手動採番番号の桁数チェックをし、5桁以上ならエラーとする。
    ''' 　その後、入力パラメータのオーダーNoで、製造オーダー.一時置場を更新する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="locNo">手動採番番号</param>
    ''' <returns name="resultCode">処理結果(
    ''' "ZC00001"：正常
    ''' "FE00006"：手動採番番号は5桁以下の番号を入力してください。
    ''' ）</returns>
    Public Function UpdateManualLocationNo(
                     ByVal connection As SqlConnection,
                     ByVal tName As String,
                     ByVal orderNo As String,
                     ByVal locNo As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '戻り：処理結果
        Dim resultCode As String = "ZC00001"
        Dim ds As DataSet = New DataSet("FC008")

        '---手動採番番号の5桁以上チェック---
        If locNo.Length > 5 Then
            Return "FE00006"        '手動採番番号は5桁以下の番号を入力してください。
        End If

        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '---オーダーNo情報取得---
        Try
            '入力：オーダーNo、戻り：データセット
            ds = GetSeizoOrder(connection, orderNo)
        Catch ex As Exception
            Throw ex
        End Try

        '取得したデータをチェックする
        If ds.Tables("FC008").Rows.Count = 0 Then
            '取得したデータがない場合はエラーとして終了復帰する。
            message = "対象オーダーNoのレコードが見当たりません[" + orderNo + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Return "ZE00024"    '該当データが存在しません。
        End If

        '---製造オーダー.一時置場更新処理---
        Try
            resultCode = UpdateLocationNo(connection, tName, orderNo, locNo)
        Catch ex As Exception
            Throw ex
        End Try

        Return resultCode
    End Function

    ''' <summary>
    ''' オーダーNo情報取得処理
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
        Dim sqlQuery = ScFC.CreateFC008_SeizoOrderQuery()
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")      'オーダーNo

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC008")

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC008")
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
    ''' オーダーNo対象の製造オーダー.一時置場を手動採番番号で更新する。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="locationNo">手動採番番号</param>
    ''' <returns name="resultCode">処理結果</returns>
    Private Function UpdateLocationNo(
                        ByVal connection As SqlConnection,
                        ByVal tName As String,
                        ByVal orderNo As String,
                        ByVal locationNo As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '戻り：処理結果（初期値 正常）
        Dim resultCode As String = "ZC00001"

        'SQL文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC008_UpdateLocationNoQuery()

        'SQL文のバインド変数箇所に値を設定する
        Dim dTime As String = DateTime.Now.ToString             '現在日付時刻取得
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")      'オーダーNo
        sqlQuery.Replace("@REPLACE1", "'" & locationNo & "'")   '一時置場
        sqlQuery.Replace("@REPLACE2", "'" & dTime & "'")        '更新日時
        sqlQuery.Replace("@REPLACE3", "'" & tName & "'")        '更新ユーザID（端末名）

        'データコマンドを作成する
        Dim command As SqlCommand = New SqlCommand(sqlQuery.ToString, connection)

        '---SQL実行---
        Try
            'コネクションを開く
            connection.Open()
            '--製造オーダー.一時置場更新を実行--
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
