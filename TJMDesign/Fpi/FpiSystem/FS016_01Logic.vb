Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS016_01Logic

    ''' <summary>
    ''' FR008出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="shukkaDate"></param>
    ''' <param name="orderTypeFlg"></param>
    ''' <returns></returns>
    Public Function CreateFR008Dataset(ByVal connection As SqlConnection, ByVal shukkaDate As String, ByVal orderTypeFlg As Integer) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS016_01Sql = New FS016_01Sql
        Dim query = Sc.CreateFR008_FS016Query(orderTypeFlg)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'テーブルパラメータに渡す値を紐付ける
        Dim sqlParam As SqlParameter = command.Parameters.AddWithValue("@REPLACE", shukkaDate)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR008Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR008Dt")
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

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FR008Dt", "order_no", "order_no_cd")
        Lc.AddCheckDigit(rpDataset, "FR008Dt", "G_item_no", "G_item_no_cd")
        Lc.AddCheckDigit(rpDataset, "FR008Dt", "sales_order_no", "sales_order_no_cd")
        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FR011出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="Inputs"></param>
    ''' <param name="QRPrintFlg"></param>
    ''' <returns></returns>
    Public Function CreateFR011Dataset(ByVal connection As SqlConnection, ByVal Inputs As System.Data.DataRow, ByVal QRPrintFlg As Boolean) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS016_01Sql = New FS016_01Sql
        Dim query = Sc.CreateFR011Query()

        query.Replace("@REPLACE1", "  AND S.shukko_list_print_dt = '1900-01-01 00:00:00'")

        'QRページ有りか判定
        If QRPrintFlg Then
            query.Replace("@REPLACE2", "  , '1' AS qr_print_flg")
        Else
            query.Replace("@REPLACE2", "  , '' AS qr_print_flg")
        End If

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", "'" & Inputs("sales_order_no") & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR011Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR011Dt")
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

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FR011Dt", "sales_order_no9999", "sales_order_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function
    ''' <summary>
    ''' FR027出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="Inputs"></param>
    ''' <returns></returns>
    Public Function CreateFR027Dataset(ByVal connection As SqlConnection, ByVal Inputs As System.Data.DataRow) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS016_01Sql = New FS016_01Sql
        Dim query = Sc.CreateFR027Query()

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", "'" & Inputs("sales_order_no") & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR027Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR027Dt")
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

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FS016_03 orderStatus取得
    ''' </summary>
    ''' <returns></returns>
    Public Function GeOrderStatus(ByVal connection As SqlConnection, ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS016_01Sql = New FS016_01Sql
        Dim sqlQuery = Sc.CreateFS016_03GetOrderStatus()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'SQL文のバインド変数箇所に値を設定する
        sqlQuery.Replace("@REPLACE", "'" & orderNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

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
    ''' オーダーNoの印刷日時更新
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoDt">更新対象のオーダーNoDt</param>
    ''' <param name="dTime">印刷日時</param>
    ''' <param name="tName">更新者 ターミナルID</param>
    Public Sub UpdateOrderPrintDt(ByVal connection As SqlConnection, ByVal orderNoDt As DataTable, ByVal dTime As String, ByVal tName As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文用の変数定義
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery = Sc.CreateFS009_01PrintDtUpdateQuery()


        '印刷日、更新日、更新者設定
        sqlQuery.Replace("@REPLACE1", "'" & dTime & "'")   '印刷日時
        sqlQuery.Replace("@REPLACE2", "'" & dTime & "'")   '更新日時
        sqlQuery.Replace("@REPLACE3", "'" & tName & "'")   '更新ユーザID（入力：端末名）

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        Dim sqlParam As SqlParameter = command.Parameters.AddWithValue("@REPLACE", orderNoDt)


        sqlParam.SqlDbType = SqlDbType.Structured

        'ユーザー定義型の設定
        sqlParam.TypeName = "dbo.order_no_tt"

        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing

        Try

            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'トランザクションの開始
            tran = connection.BeginTransaction
            command.Transaction = tran
            command.ExecuteNonQuery()
            'コミットする
            tran.Commit()

        Catch ex As Exception
            tran.Rollback()
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

    End Sub

    ''' <summary>
    ''' FR011出力時のオーダーNoの更新
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">更新対象のオーダーNo</param>
    ''' <param name="dTime">印刷日時</param>
    ''' <param name="tName">更新者 ターミナルID</param>
    ''' <param name="orderStatusUpdate">"オーダーステータス更新"</param>
    Public Sub UpdateOrderFR011(ByVal connection As SqlConnection, ByVal orderNo As String, ByVal dTime As String, ByVal tName As String, ByVal orderStatusUpdate As Boolean)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文用の変数定義
        Dim Sc As FS016_01Sql = New FS016_01Sql
        Dim sqlQuery = Sc.CreateFS016_01PrintDtUpdateQuery(orderStatusUpdate)


        '印刷日、更新日、更新者設定
        sqlQuery.Replace("@REPLACE1", "'" & dTime & "'")   '印刷日時
        sqlQuery.Replace("@REPLACE2", "'" & dTime & "'")   '更新日時
        sqlQuery.Replace("@REPLACE3", "'" & tName & "'")   '更新ユーザID（入力：端末名）

        'SQL文のバインド変数箇所に値を設定する
        sqlQuery.Replace("@REPLACE", "'" & orderNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)


        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing

        Try

            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'トランザクションの開始
            tran = connection.BeginTransaction
            command.Transaction = tran
            command.ExecuteNonQuery()
            'コミットする
            tran.Commit()

        Catch ex As Exception
            tran.Rollback()
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

    End Sub


    ''' <summary>
    ''' FR011 オーダー番号の取得(DataSet実装）
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoDt">更新対象のオーダーNoDt</param>
    Public Function CreateFS016_02SelOrderNoQuery(ByVal connection As SqlConnection, ByVal shukkaDate As String, ByVal orderTypeFlg As Integer) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS016_01Sql = New FS016_01Sql
        Dim query = Sc.CreateFS016_02SelOrderNoQuery(orderTypeFlg)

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
    ''' 品揃対象オーダーNoの抽出
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="shukkaDate"></param>
    ''' <returns></returns>
    Public Function SelOrderNo(ByVal connection As SqlConnection, ByVal shukkaDate As String, ByVal orderTypeFlg As Integer) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS016_01Sql = New FS016_01Sql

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
    ''' FR006出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    ''' <returns></returns>
    Public Function CreateFR006Dataset(ByVal connection As SqlConnection, ByVal orderNoDt As DataTable, ByVal shinazoroeType As Integer) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS016_01Sql = New FS016_01Sql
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

End Class
