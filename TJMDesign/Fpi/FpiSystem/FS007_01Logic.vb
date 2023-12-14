Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS007_01Logic
    Public Function GetOrderNo(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS007_01GetOrderNoQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開くs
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
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FL001出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="row"></param>
    ''' <param name="kouteiId">ログイン時指定の工程ID</param>
    ''' <returns></returns>
    Public Function CreateFL001Dataset(ByVal connection As SqlConnection, ByVal orderNoList As EnumerableRowCollection, ByVal kouteiId As String, ByVal tName As String) As DataSet
        ''Public Function CreateFL001Dataset(
        ''                              ByVal connection As SqlConnection,
        ''                              ByVal orderNo As String,
        ''                              ByVal reprintCheck As Int32,
        ''                              ByVal kouteiId As String,
        ''                              ByVal tName As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS007_01Sql = New FS007_01Sql
        Dim query = Sc.CreateFL001Query(True)

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        paramQuery = Lc.ReturnDBParam(orderNoList, "@OrderNo")

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE2", paramQuery.ToString)
        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        '再印刷はしないので、再発行マークは空のまま
        Dim reprintStr As String = ""

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", kouteiId))
            .Add(New SqlParameter("@REPLACE1", reprintStr))
        End With

        command = Lc.ReturnDBParamValue(orderNoList, "@OrderNo", command, "order_no")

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

            '透かし文字取得
            Lc.GetFL001WaterMark(command, rpDataset, connection)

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

        If (rpDataset.Tables("FL001Dt").Rows.Count > 0) Then
            For Each row As DataRow In rpDataset.Tables("FL001Dt").Rows
                'キャビネットグループを確認する
                Dim cgrpNo As Int32 = row.Field(Of Int32)("cabinet_group_no")
                If cgrpNo = -1 Then
                    Dim tshoSalesOrderno As String = row.Field(Of String)("tsho_sales_order_no")

                    'キャビネットグループを設定する
                    Dim Sc2 As SqlCommon = New SqlCommon
                    Dim sqlQuery2 = Sc2.CreateFL001_grpnocQuery()
                    Dim dToday As String = DateTime.Today.ToString       '現在日付
                    sqlQuery2.Replace("@REPLACE1", "'" & dToday & "'")   '更新日

                    'トランザクションを定義
                    Dim tran As SqlTransaction = Nothing
                    'データコマンドを作成
                    Dim command2 As New SqlCommand(sqlQuery2.ToString, connection)

                    'データセットを定義
                    Dim dataset2 As DataSet = New DataSet()

                    'SQLデータアダプターを定義
                    Dim sDataAdapter2 As New SqlDataAdapter
                    Try
                        'コネクションを開く
                        connection.Open()
                        'トランザクションの開始
                        tran = connection.BeginTransaction
                        command2.Transaction = tran
                        'データアダプターにデータコマンドを格納（SQL）
                        sDataAdapter2.SelectCommand = command2
                        'データ読込（データセットに格納する）
                        sDataAdapter2.Fill(dataset2)

                        '該当なし、の場合はゼロ
                        Dim cgrpNo1 As Int32 = dataset2.Tables(0).Rows(0).Field(Of Int32)("max_group_no") + 1

                        'キャビネットグループ番号を設定
                        Dim sqlQuery3 = Sc2.CreateFL001_grpnocInsertNoQuery()
                        sqlQuery3.Replace("@REPLACE1", "'" & dToday & "'")                '処理日
                        sqlQuery3.Replace("@REPLACE2", cgrpNo1)                            'キャビネットグループ番号
                        sqlQuery3.Replace("@REPLACE3", "'" & DateTime.Now.ToString & "'") '更新日時刻
                        sqlQuery3.Replace("@REPLACE4", "'" & tName & "'")                 '更新ユーザID（入力：端末名）
                        sqlQuery3.Replace("@REPLACE5", "'" & tshoSalesOrderno & "'")      'sales_order_no

                        command2.CommandText = sqlQuery3.ToString
                        command2.ExecuteNonQuery()

                        'コミットする
                        tran.Commit()
                        'オブジェクトの編集開始
                        row.BeginEdit()
                        row("cabinet_group_nos") = Microsoft.VisualBasic.Strings.Right("000" & cgrpNo1.ToString(), 3)
                        'オブジェクトの編集終了
                        row.EndEdit()

                    Catch ex As Exception
                        'エラー時SQL出力
                        LogCommon.LogError(Lc.createSqlErrorString(command2).ToString,
                               ex,
                               Me.[GetType]().Name)
                        '呼び出し元にexceptionを返す
                        Throw ex
                    Finally
                        'リソース解放
                        command2.Dispose()
                        sDataAdapter2.Dispose()
                        connection.Close()
                    End Try
                Else
                    If cgrpNo > 0 Then
                        'オブジェクトの編集開始
                        row.BeginEdit()
                        row("cabinet_group_nos") = Microsoft.VisualBasic.Strings.Right("000" & cgrpNo.ToString(), 3)
                        'オブジェクトの編集終了
                        row.EndEdit()
                    End If
                End If
            Next
        End If

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    Public Function CreateFL001Dataset_旧(ByVal connection As SqlConnection, ByVal orderNoList As EnumerableRowCollection, ByVal kouteiId As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS007_01Sql = New FS007_01Sql
        Dim query = Sc.CreateFL001Query(True)

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        paramQuery = Lc.ReturnDBParam(orderNoList, "@OrderNo")

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE2", paramQuery.ToString)
        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        '再印刷はしないので、再発行マークは空のまま
        Dim reprintStr As String = ""

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", kouteiId))
            .Add(New SqlParameter("@REPLACE1", reprintStr))
        End With

        command = Lc.ReturnDBParamValue(orderNoList, "@OrderNo", command, "order_no")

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
            '実行した SQL コマンドを破棄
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
    ''' FL003出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFL003Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS007_01Sql = New FS007_01Sql
        Dim query = Sc.CreateFL003Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        '再印刷はしないので、再発行マークは空のまま
        Dim reprintStr As String = ""

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", orderNo))
            .Add(New SqlParameter("@REPLACE1", reprintStr))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL003Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL003Dt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FL003Dt", "order_no", "order_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function

    ''' <summary>
    ''' FR013出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="Inputs"></param>
    ''' <returns></returns>
    Public Function CreateFR013Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR013Query()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'TODO_DataSetの作成方法は？
        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR013Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR013Dt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        'TODO_バーコードが２カ所ある場合は２回呼び出すのでOK？
        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FR013Dt", "order_no", "order_no_cd")
        Lc.AddCheckDigit(rpDataset, "FR013Dt", "sales_order_no", "sales_order_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function
End Class
