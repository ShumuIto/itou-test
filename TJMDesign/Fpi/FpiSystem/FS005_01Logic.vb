Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS005_01Logic
    ''' <summary>
    ''' FS005_01 C1,C2出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="picList1">PicList用フィールド1</param>
    ''' <returns></returns>
    Public Function CreateFS005_01_1Dataset(ByVal connection As SqlConnection, ByVal seisanDate As String, seisanCycle As String, ByVal picList1 As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS005_01_1Query()

        'パラメータに渡す値を紐付ける
        Dim bumonCode As String = ""
        Dim bumonCodeAsm As String = ""
        If (picList1.Equals("01") Or picList1.Equals("03") Or picList1.Equals("0A") Or picList1.Equals("11") Or picList1.Equals("12")) Then
            '01,03,0A,11,12　の場合は着工順データ.PicList用フィールド1
            bumonCode = "0022"
            bumonCodeAsm = "0222"
            query.Replace("@REPLACE2", "AND cd.pic_list_1 = @REPLACE2")
            query.Replace("@REPLACE5", "AND cd.pic_list_1 = @REPLACE5")
            query.Replace("@REPLACE9", "AND c.pic_list_1 = @REPLACE9")
        ElseIf (picList1.Equals("07") Or picList1.Equals("09") Or picList1.Equals("0C") Or picList1.Equals("17") Or picList1.Equals("18")) Then
            '07,09,0C,17,18　の場合は着工順データ.PicList用フィールド3
            bumonCode = "0023"
            bumonCodeAsm = "0223"
            query.Replace("@REPLACE2", "AND cd.pic_list_3 = @REPLACE2")
            query.Replace("@REPLACE5", "AND cd.pic_list_3 = @REPLACE5")
            query.Replace("@REPLACE9", "AND c.pic_list_3 = @REPLACE9")
        End If

        '先にqueryに対してReplaceする為、データコマンド生成位置は他処理と異なる
        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", seisanDate))
            .Add(New SqlParameter("@REPLACE1", seisanCycle))
            .Add(New SqlParameter("@REPLACE2", picList1))
            .Add(New SqlParameter("@REPLACE3", seisanDate))
            .Add(New SqlParameter("@REPLACE4", seisanCycle))
            .Add(New SqlParameter("@REPLACE5", picList1))
            .Add(New SqlParameter("@REPLACE6", bumonCode))
            .Add(New SqlParameter("@REPLACE7", seisanDate))
            .Add(New SqlParameter("@REPLACE8", seisanCycle))
            .Add(New SqlParameter("@REPLACE9", picList1))
            .Add(New SqlParameter("@REPLACE10", bumonCode))
            .Add(New SqlParameter("@REPLACE11", bumonCode))
            .Add(New SqlParameter("@REPLACE12", bumonCodeAsm))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '正常終了した場合は、データセットを返す
        Return dataset

    End Function


    ''' <summary>
    ''' FS005_01扉番地リスト完了日時の更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="picList1">PicList用フィールド1</param>
    Public Sub UpdateFS005_01_KanryouDt(ByVal connection As SqlConnection, ByVal seisanDate As String, seisanCycle As String, ByVal picList1 As String, ByVal tName As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS005_01KanryouDtUpdateQuery()

        'パラメータに渡す値を紐付ける
        Dim bumonCode As String = ""

        Dim dTime As String = DateTime.Now.ToString         '現在日付時刻取得

        If (picList1.Equals("01") Or picList1.Equals("03") Or picList1.Equals("0A") Or picList1.Equals("11") Or picList1.Equals("12")) Then
            '04~06　の場合は着工順データ.PicList用フィールド2
            bumonCode = "0022"
            query.Replace("@REPLACE2", "AND c.pic_list_1 = @REPLACE2")
        ElseIf (picList1.Equals("07") Or picList1.Equals("09") Or picList1.Equals("0C") Or picList1.Equals("17") Or picList1.Equals("18")) Then
            '07~09　の場合は着工順データ.PicList用フィールド3
            bumonCode = "0023"
            query.Replace("@REPLACE2", "AND c.pic_list_3 = @REPLACE2")
        End If

        query.Replace("@REPLACE0", "'" & seisanDate & "'")
        query.Replace("@REPLACE1", "'" & seisanCycle & "'")
        query.Replace("@REPLACE2", "'" & picList1 & "'")
        query.Replace("@REPLACE3", "'" & bumonCode & "'")
        query.Replace("@REPLACE4", "'" & bumonCode & "'")
        query.Replace("@REPLACE5", "'" & dTime & "'")  '更新日時
        query.Replace("@REPLACE6", "'" & tName & "'")  '更新ユーザID（入力：端末名） 

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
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
            'tran.Rollback() 'for test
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

    End Sub

    ''' <summary>
    ''' FS005_01扉番地リスト印刷日時の更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    Public Sub UpdateFS005_01_PrintDt(ByVal connection As SqlConnection, ByVal orderNoList As EnumerableRowCollection, ByVal tName As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS005_01PrintDtUpdateQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        paramQuery = Lc.ReturnDBParam(orderNoList, "@OrderNo")

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE3", paramQuery.ToString)
        '更新者設定
        Dim dTime As String = DateTime.Now.ToString         '現在日付時刻取得
        query.Replace("@REPLACE1", "'" & dTime & "'")   '更新日時
        query.Replace("@REPLACE2", "'" & tName & "'")   '更新ユーザID（入力：端末名）

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'トランザクションを定義
        'Dim tran As SqlTransaction = Nothing

        'パラメータに渡す値を紐付ける
        command = Lc.ReturnDBParamValue(orderNoList, "@OrderNo", command, "order_no")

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
            ''リソース解放
            'tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

    End Sub


    ''' <summary>
    ''' FR010出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">生産サイクル　0：AM、1：PM</param>
    ''' <param name="picListNo">PicListフィールド番号（2桁）</param>
    ''' <param name="bumonCode">部門コード</param>
    ''' <param name="zanCount">数量（キャビネット対象残数）</param>
    ''' <param name="printCount">印刷回数</param>
    ''' <param name="taishou">対象項目</param>
    ''' <returns></returns>
    Public Function CreateFR010Dataset(
                              ByVal connection As SqlConnection,
                              ByVal seisanDate As String,
                              ByVal seisanCycle As String,
                              ByVal picListNo As String,
                              ByVal bumonCode As String,
                              ByVal zanCount As String,
                              ByVal printCount As String,
                              ByVal taishou As String,
                              ByVal bumonCodeAsm As String
                              ) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR010Query(picListNo)  'パラメータ：PicListフィールド番号（2桁）

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", seisanDate))     '生産日
            .Add(New SqlParameter("@REPLACE1", seisanCycle))    '生産サイクル
            .Add(New SqlParameter("@REPLACE2", bumonCode))      '部門コード
            .Add(New SqlParameter("@REPLACE3", bumonCodeAsm))      '部門コード（扉ASM）
        End With

        'データセットを定義
        Dim rpDataset As DataSet = New DataSet("FR010Ds")
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR010Dt")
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

        '--取得データがあれば、帳票出力に必要な情報を挿入する--
        If (rpDataset.Tables("FR010Dt").Rows.Count > 0) Then
            'バーコード用チェックデジット更新
            Lc.AddCheckDigit(rpDataset, "FR010Dt", "order_no", "oya_order_no_cd")

            printCount = printCount + 1

            'ヘッダ部情報を格納する
            For Each row As DataRow In rpDataset.Tables("FR010Dt").Rows
                'オブジェクトの編集開始
                row.BeginEdit()
                row("suuryo") = zanCount        'ヘッダ部：数量
                row("kaisuu") = printCount      'ヘッダ部：回数
                row("taishou") = taishou        'ヘッダ部：対象
                'オブジェクトの編集終了
                row.EndEdit()
            Next
            '反映
            rpDataset.Tables("FR010Dt").AcceptChanges()
            '正常終了した場合は、データセットを返す
        End If

        Return rpDataset

    End Function
    ''' <summary>
    ''' 子オーダーNoの印刷日時、完了日時更新
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoDt">更新対象のオーダーNoDt</param>
    Public Sub UpdateKoOrderPrintDt(ByVal connection As SqlConnection, ByVal orderNoDt As DataTable)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文用の変数定義
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery = Sc.CreateFS005_01PrintDtUpdateQuery()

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
End Class
