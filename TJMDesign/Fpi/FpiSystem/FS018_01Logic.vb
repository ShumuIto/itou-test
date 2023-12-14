Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS018_01Logic

    ''' <summary>
    ''' 品揃対象オーダーNoの抽出
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="shukkaDate"></param>
    ''' <param name="kouteiLabel"></param>
    ''' <returns></returns>
    Public Function SelOrderNo(ByVal connection As SqlConnection, ByVal shukkaDate As String, ByVal kouteiLabel As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS018_01Sql = New FS018_01Sql
        Dim query = Sc.CreateFS018_01SelOrderNoQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        If kouteiLabel = "00031" Then
            query.Replace("@REPLACE1", "")
            query.Replace("@REPLACE2", "   WHERE storage_no = '48100'")
        Else
            query.Replace("@REPLACE1", "   AND (h.haisha_no <> '' AND h.haisha_no <> '9999')")
            query.Replace("@REPLACE2", "   WHERE storage_no IN ('48000', 'RANGE', '43000', '44000', '43100', '44100')")
        End If


        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", shukkaDate))
        End With


        'データセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset)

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

        Return rpDataset

    End Function

    ''' <summary>
    ''' FR014出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    ''' <param name="kouteiLabel"></param>
    ''' <returns></returns>
    Public Function CreateFR014Dataset(ByVal connection As SqlConnection, ByVal orderNoDt As DataTable, ByVal kouteiLabel As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS018_01Sql = New FS018_01Sql
        Dim query = Sc.CreateFR014Query()

        If kouteiLabel = "00031" Then
            query.Replace("@REPLACE1", "   WHERE EXISTS (SELECT tanaban  FROM m_tanaban_control TC where TC.tanaban = I2.storage_no and TC.list_kubun = '2')  ")
        ElseIf kouteiLabel = "00030" Then
            query.Replace("@REPLACE1", "   WHERE EXISTS (SELECT tanaban  FROM m_tanaban_control TC where TC.tanaban = I2.storage_no and TC.list_kubun = '3')  ")
        Else
            query.Replace("@REPLACE1", "   WHERE EXISTS (SELECT tanaban  FROM m_tanaban_control TC where TC.tanaban = I2.storage_no and TC.list_kubun = '1')  ")
        End If

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'テーブルパラメータに渡す値を紐付ける
        Dim sqlParam As SqlParameter = command.Parameters.AddWithValue("@REPLACE", orderNoDt)
        sqlParam.SqlDbType = SqlDbType.Structured

        'ユーザー定義型の設定
        sqlParam.TypeName = "dbo.order_no_tt"

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR014Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR014Dt")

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

        '出荷日から残日数を設定する
        For Each dr As DataRow In rpDataset.Tables("FR014Dt").Rows
            Try
                Dim fc018 As FC018 = New FC018
                dr("eigyo_days") = fc018.GetEigyoDays(connection, DateTime.Now.ToString("yyyy/MM/dd"), dr("shukka_date"))
            Catch ex As Exception
                '呼び出し元にexceptionを返す
                Throw ex
            End Try
        Next

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FR014Dt", "order_no", "order_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' オーダーNo更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList">更新対象のオーダーNo</param>
    Public Sub UpdateOrderNo(ByVal connection As SqlConnection, ByVal tName As String, ByVal orderNoDt As DataTable)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS018_01Sql = New FS018_01Sql
        Dim sqlQuery = Sc.CreateFS018_01UpdateQuery()

        '更新者設定
        Dim dTime As String = DateTime.Now.ToString         '現在日付時刻取得
        sqlQuery.Replace("@REPLACE1", "'" & dTime & "'")   '更新日時
        sqlQuery.Replace("@REPLACE2", "'" & tName & "'")   '更新ユーザID（入力：端末名）

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'テーブルパラメータに渡す値を紐付ける
        Dim sqlParam As SqlParameter = command.Parameters.AddWithValue("@REPLACE", orderNoDt)
        sqlParam.SqlDbType = SqlDbType.Structured

        'ユーザー定義型の設定
        sqlParam.TypeName = "dbo.order_no_tt"

        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            command.ExecuteNonQuery()

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            command.Dispose()
            connection.Close()
        End Try

    End Sub


    ''' <summary>
    ''' AS400データ更新処理のためw_FS018_ordernoに登録
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    ''' <returns></returns>
    Public Sub UpdateAs400Data(ByVal connection As SqlConnection, ByVal orderNoDt As DataTable)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'データコマンドを作成
        Dim command As New SqlCommand

        Const TableName As String = "w_FS018_orderno"

        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            Dim bc As SqlBulkCopy
            bc = New SqlBulkCopy(connection) With {
                    .DestinationTableName = TableName}

            bc.WriteToServer(orderNoDt.DefaultView.ToTable(True))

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

    End Sub



End Class
