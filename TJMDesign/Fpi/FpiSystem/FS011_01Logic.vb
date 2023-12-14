Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS011_01Logic

    ''' <summary>
    ''' 品揃対象オーダーNoの抽出
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="shukkaDate"></param>
    ''' <returns></returns>
    Public Function SelOrderNo(ByVal connection As SqlConnection, ByVal shukkaDate As String, ByVal orderTypeFlg As Integer) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS011_01Sql = New FS011_01Sql
        Dim query = Sc.CreateFS011_01SelOrderNoQuery(orderTypeFlg)

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        With paramQuery
            .Append(String.Concat("@ShukkaDate"))
        End With

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@ShukkaDate", shukkaDate))
        End With

        'データセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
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
    ''' Web品揃対象オーダーNoの抽出
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="salesOrderNo"></param>
    ''' <returns></returns>
    Public Function SelWebOrderNo(ByVal connection As SqlConnection, ByVal salesOrderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS011_01SelWebOrderNoQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        With paramQuery
            .Append(String.Concat("@SalesOrderNo"))
        End With

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@SalesOrderNo", salesOrderNo))
        End With

        'データセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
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
    ''' Web納品書対象注文番号の抽出
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="salesOrderNo"></param>
    ''' <returns></returns>
    Public Function SelSfOrderNo(ByVal connection As SqlConnection, ByVal salesOrderNo As String) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS011_01SelSfOrderNoQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        With paramQuery
            .Append(String.Concat("@SalesOrderNo"))
        End With

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@SalesOrderNo", salesOrderNo))
        End With

        'データセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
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

        Dim result = ""
        For Each dr As DataRow In rpDataset.Tables(0).Rows
            '戻り値がある場合は空文字以外を設定する
            result = dr("sf_order_no")
        Next

        Return result

    End Function

    ''' <summary>
    ''' FR006出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    ''' <returns></returns>
    Public Function CreateFR006Dataset(ByVal connection As SqlConnection, ByVal orderNoDt As DataTable, ByVal shinazoroeType As Integer) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS011_01Sql = New FS011_01Sql
        Dim query = Sc.CreateFR006Query(shinazoroeType)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'テーブルパラメータに渡す値を紐付ける
        Dim sqlParam As SqlParameter = command.Parameters.AddWithValue("@REPLACE", orderNoDt)
        sqlParam.SqlDbType = SqlDbType.Structured

        'ユーザー定義型の設定
        sqlParam.TypeName = "dbo.order_no_tt"

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR006Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR006Dt")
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
        For Each dr As DataRow In rpDataset.Tables("FR006Dt").Rows
            Try
                Dim fc018 As FC018 = New FC018
                ''dr("eigyo_days") = fc018.GetEigyoDays(connection, DateTime.Now.ToString("yyyy/MM/dd"), dr("shukka_date"))
                dr("eigyo_days_dsp") = fc018.GetEigyoDays(connection, DateTime.Now.ToString("yyyy/MM/dd"), dr("shukka_date"))
            Catch ex As Exception
                '呼び出し元にexceptionを返す
                Throw ex
            End Try
        Next

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FR006Dt", "sales_order_no", "sales_order_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FR014出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    ''' <returns></returns>
    Public Function CreateFR014Dataset(ByVal connection As SqlConnection, ByVal orderNoDt As DataTable) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS011_01Sql = New FS011_01Sql
        Dim query = Sc.CreateFR014Query()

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
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery = Sc.CreateFS011_01UpdateQuery()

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
    ''' AS400データ更新処理のためw_fs011_ordernoに登録
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    ''' <returns></returns>
    Public Sub UpdateAs400Data(ByVal connection As SqlConnection, ByVal orderNoDt As DataTable)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'データコマンドを作成
        Dim command As New SqlCommand

        Const TableName As String = "w_fs011_orderno"

        Try
            'コネクションを開く
            connection.Open()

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

    ''' <summary>
    ''' AS400データから最新のオーダー情報取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    ''' <returns></returns>
    Public Sub GetTodaysOrderAs400Data(ByVal connection As SqlConnection)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'データコマンドを作成
        Dim command As New SqlCommand

        Try
            'コネクションを開く
            connection.Open()
            command.Connection = connection
            'コマンドの種類をストアドに変更
            command.CommandType = CommandType.StoredProcedure
            '実行するストアドプロシージャ名を指定
            command.CommandText = "usp_todays_order_insert"
            'パラメータを設定
            'パラメータを初期化する
            command.Parameters.Clear()
            'テーブルパラメータに渡す値を紐付ける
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
            'リソース解放
            command.Dispose()
            connection.Close()
        End Try

    End Sub

End Class
