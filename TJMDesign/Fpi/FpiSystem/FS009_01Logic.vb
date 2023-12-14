Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS009_01Logic
    ''' <summary>
    ''' FR011出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="Inputs"></param>
    ''' <param name="RePrintCheck"></param>
    ''' <param name="QRPrintFlg"></param>
    ''' <returns></returns>
    Public Function CreateFR011Dataset(ByVal connection As SqlConnection, ByVal Inputs As EnumerableRowCollection, ByVal RePrintCheck As Boolean, ByVal QRPrintFlg As Boolean) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS009_01Sql = New FS009_01Sql
        Dim query = Sc.CreateFR011Query()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        paramQuery = Lc.ReturnDBParam(Inputs, "@ReceiveNo")

        If RePrintCheck Then
            query.Replace("@REPLACE1", "  AND S.shukko_list_print_dt > '1900-01-01 00:00:00'")
        Else
            query.Replace("@REPLACE1", "  AND S.shukko_list_print_dt = '1900-01-01 00:00:00'")
        End If

        'QRページ有りか判定
        If QRPrintFlg Then
            query.Replace("@REPLACE2", "  , '1' AS qr_print_flg")
        Else
            query.Replace("@REPLACE2", "  , '' AS qr_print_flg")
        End If


        'SQL文のバインド変数箇所に値を設定するC:\Users\arait2\Documents\fpi_src\TJMDesign\Fpi\FpiSystem\FS009_01Logic.vb
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        command = Lc.ReturnDBParamValue(Inputs, "@ReceiveNo", command, "Number")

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
    ''' FR007出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="Inputs"></param>
    ''' <param name="RePrintCheck"></param>
    ''' <returns></returns>
    Public Function CreateFR007Dataset(ByVal connection As SqlConnection, ByVal Inputs As EnumerableRowCollection, ByVal RePrintCheck As Boolean) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR007Query()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        paramQuery = Lc.ReturnDBParam(Inputs, "@ReceiveNo")

        If RePrintCheck Then
            query.Replace("@REPLACE1", "  AND S.shukko_list_print_dt > '1900-01-01 00:00:00'")
        Else
            query.Replace("@REPLACE1", "  AND S.shukko_list_print_dt = '1900-01-01 00:00:00'")
        End If

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        command = Lc.ReturnDBParamValue(Inputs, "@ReceiveNo", command, "Number")

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR007Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR007Dt")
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
        Lc.AddCheckDigit(rpDataset, "FR007Dt", "ko_item_no", "ko_item_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FR027出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="Inputs"></param>
    ''' <returns></returns>
    Public Function CreateFR027Dataset(ByVal connection As SqlConnection, ByVal Inputs As EnumerableRowCollection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS009_01Sql = New FS009_01Sql
        Dim query = Sc.CreateFR027Query()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        paramQuery = Lc.ReturnDBParam(Inputs, "@ReceiveNo")

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        command = Lc.ReturnDBParamValue(Inputs, "@ReceiveNo", command, "Number")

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
    ''' FR008出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="Inputs"></param>
    ''' <param name="RePrintCheck"></param>
    ''' <returns></returns>
    Public Function CreateFR008Dataset(ByVal connection As SqlConnection, ByVal Inputs As EnumerableRowCollection, ByVal RePrintCheck As Boolean) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS009_01Sql = New FS009_01Sql
        Dim query = Sc.CreateFR008_FS009Query()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        paramQuery = Lc.ReturnDBParam(Inputs, "@ReceiveNo")

        If RePrintCheck Then
            query.Replace("@REPLACE1", "  AND B.shukko_list_print_dt > '1900-01-01 00:00:00'")
        Else
            query.Replace("@REPLACE1", "  AND B.shukko_list_print_dt = '1900-01-01 00:00:00'")
        End If

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        command = Lc.ReturnDBParamValue(Inputs, "@ReceiveNo", command, "Number")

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
    ''' FR009出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="Inputs"></param>
    ''' <param name="selDeliveryComboBoxRow"></param>
    ''' <returns></returns>
    Public Function CreateFR009Dataset(ByVal connection As SqlConnection, ByVal Inputs As EnumerableRowCollection, ByVal selDeliveryComboBoxRow As Object) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query As System.Text.StringBuilder = Sc.CreateFR009Query()

        Dim command As SqlCommand = Nothing
        Dim rd As SqlDataReader = Nothing
        Dim dtRow As DataRow

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR009Ds")
        'データテーブル作成
        Dim rpDatatbl As DataTable = New DataTable("FR009Dt")
        Dim item_no As DataColumn = New DataColumn("item_no", Type.GetType("System.String"))
        Dim item_no_cd As DataColumn = New DataColumn("item_no_cd", Type.GetType("System.String"))
        Dim item_name As DataColumn = New DataColumn("item_name", Type.GetType("System.String"))
        Dim sunpou_shiyou As DataColumn = New DataColumn("sunpou_shiyou", Type.GetType("System.String"))
        Dim storage_no As DataColumn = New DataColumn("storage_no", Type.GetType("System.String"))
        Dim shelf_no As DataColumn = New DataColumn("shelf_no", Type.GetType("System.String"))
        Dim measure_memo As DataColumn = New DataColumn("measure_memo", Type.GetType("System.String"))
        Dim hoju_lot As DataColumn = New DataColumn("hoju_lot", Type.GetType("System.String"))
        Dim DeliveryComboBoxValue As DataColumn = New DataColumn("DeliveryComboBoxValue", Type.GetType("System.String"))
        rpDatatbl.Columns.Add(item_no)
        rpDatatbl.Columns.Add(item_no_cd)
        rpDatatbl.Columns.Add(item_name)
        rpDatatbl.Columns.Add(sunpou_shiyou)
        rpDatatbl.Columns.Add(storage_no)
        rpDatatbl.Columns.Add(shelf_no)
        rpDatatbl.Columns.Add(measure_memo)
        rpDatatbl.Columns.Add(hoju_lot)
        rpDatatbl.Columns.Add(DeliveryComboBoxValue)
        rpDataset.Tables.Add(rpDatatbl)
        Try
            'コネクションを開く
            connection.Open()

            For Each row As DataRow In Inputs
                Try
                    query = Sc.CreateFR009Query()
                    query.Replace("@REPLACE", "'" & row("Number") & "'")
                    'データコマンドを作成
                    command = New SqlCommand(query.ToString(), connection)
                    rd = command.ExecuteReader()
                    If rd.Read() Then
                        dtRow = rpDatatbl.NewRow()
                        For i = 0 To 8
                            dtRow(i) = rd.GetString(i)
                        Next i
                        rpDatatbl.Rows.Add(dtRow)
                    End If
                Finally
                    rd.Close()
                    command.Dispose()
                    rd = Nothing
                    command = Nothing
                    query = Nothing
                End Try
            Next


        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            'command.Dispose()
            connection.Close()
        End Try

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FR009Dt", "item_no", "item_no_cd")

        For Each row As DataRow In rpDataset.Tables("FR009Dt").Rows
            'オブジェクトの編集開始
            row.BeginEdit()
            row("DeliveryComboBoxValue") = selDeliveryComboBoxRow("Value").ToString
            'オブジェクトの編集終了
            row.EndEdit()
        Next
        '反映
        rpDataset.Tables("FR009Dt").AcceptChanges()

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    Public Function CreateFR009Dataset_退避(ByVal connection As SqlConnection, ByVal Inputs As EnumerableRowCollection, ByVal selDeliveryComboBoxRow As Object) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR009Query()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        paramQuery = Lc.ReturnDBParam(Inputs, "@HinmokuNo")

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        command = Lc.ReturnDBParamValue(Inputs, "@HinmokuNo", command, "Number")

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR009Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR009Dt")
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
        Lc.AddCheckDigit(rpDataset, "FR009Dt", "item_no", "item_no_cd")

        For Each row As DataRow In rpDataset.Tables("FR009Dt").Rows
            'オブジェクトの編集開始
            row.BeginEdit()
            row("DeliveryComboBoxValue") = selDeliveryComboBoxRow("Value").ToString
            'オブジェクトの編集終了
            row.EndEdit()
        Next
        '反映
        rpDataset.Tables("FR009Dt").AcceptChanges()

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FL001出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="row"></param>
    ''' <param name="kouteiId">ログイン時指定の工程ID</param>
    ''' <returns></returns>
    Public Function CreateFL001Dataset(ByVal connection As SqlConnection, ByVal row As DataRow, ByVal kouteiId As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS009_01Sql = New FS009_01Sql
        Dim query = Sc.CreateFL001Query()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", kouteiId))
            .Add(New SqlParameter("@REPLACE1", ""))
            .Add(New SqlParameter("@REPLACE2", row("order_no")))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL001Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL001Dt")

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
        Lc.AddCheckDigit(rpDataset, "FL001Dt", "order_no", "order_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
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
        Dim Sc As FS009_01Sql = New FS009_01Sql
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
    ''' FR011 オーダー番号の取得(DataSet実装）
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoDt">更新対象のオーダーNoDt</param>
    Public Function getOrderNo(ByVal connection As SqlConnection, ByVal salesOrderNoDt As DataTable) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon


        'SQL本文用の変数定義
        Dim Sc As FS009_01Sql = New FS009_01Sql
        Dim sqlQuery = Sc.CreateFS009_01SelectOrderNoQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        Dim sqlParam As SqlParameter = command.Parameters.AddWithValue("@REPLACE", salesOrderNoDt)

        sqlParam.SqlDbType = SqlDbType.Structured

        'ユーザー定義型の設定
        sqlParam.TypeName = "dbo.order_no_tt"

        'データセットを定義
        Dim dataset As DataSet = New DataSet()
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try

            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'command.ExecuteNonQuery()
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
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '正常終了した場合は、データセットを返す
        Return dataset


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
        Dim Sc As FS009_01Sql = New FS009_01Sql
        Dim sqlQuery = Sc.CreateFS009_01PrintDtUpdateQuery(orderStatusUpdate)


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


End Class
