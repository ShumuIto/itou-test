Imports System.Data.SqlClient

''' <summary>
''' FC018_稼働日クラス
''' </summary>
Public Class FC018

    ''' <summary>
    '''　稼働日数取得処理
    ''' ・開始日と終了日の入力値から、その間の稼働日数を計算して返す。
    ''' 　開始日は日数に含めないことにする。
    ''' 　帳票出力の残日数の取得に対応。
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="startDay"></param>
    ''' <param name="endDay"></param>
    ''' <returns>salesDayCount</returns>
    Public Function GetEigyoDays(
                                ByVal connection As SqlConnection,
                                startDay As String,
                                endDay As String) As Integer

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        Dim salesDayCount As Integer = 0    '戻り：稼働日数

        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim query = ScFC.CreateFC018Query()

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE1", "'" & startDay & "'")    '開始日
        query.Replace("@REPLACE2", "'" & endDay & "'")      '終了日

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'データセットを定義
        Dim rpDataset As DataSet = New DataSet("FC018")
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FC018")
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

        '取得データ先頭テーブルから稼働日数を取得する。
        Dim dtRow As DataRow = rpDataset.Tables("FC018").Rows(0)
        salesDayCount = dtRow("salesDayCount")

        Return salesDayCount    '稼働日数を返す

    End Function

    ''' <summary>
    ''' 稼働日確認処理
    ''' ・入力値が稼働日ならTrue、非稼働日ならFalse
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="targetDay"></param>
    ''' <returns>salesDayCount</returns>
    Public Function IsEigyoDay(
                                ByVal connection As SqlConnection,
                                targetDay As Date) As Boolean

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim query = ScFC.CreateFC018_IsEigyoDay_Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE1", targetDay))
        End With

        'データセットを定義
        Dim rpDataset As DataSet = New DataSet("FC018")
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FC018")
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

        Dim dtRow As DataRow
        Dim holidayFlag As String
        Try
            dtRow = rpDataset.Tables("FC018").Rows(0)
            holidayFlag = dtRow(0)
        Catch
            Return True 'カレンダーに存在しない場合は、、、、稼働日にしておく(カレンダーメンテ不足で稼働できないことを避けるため）

        End Try

        If holidayFlag = "1" Then
            Return False
        End If

        Return True

    End Function
End Class
