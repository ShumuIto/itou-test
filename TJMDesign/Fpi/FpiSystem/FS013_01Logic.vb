Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Imports System.Configuration

Public Class FS013_01Logic
    Dim Mc As MessageCommon = New MessageCommon
    '固定値
    Dim connection As New SqlClient.SqlConnection
    Dim ds As DataSet = New DataSet("FpiLoginDs")

    Function ExportFL006() As Boolean
        'Dim result As Boolean
        '---FL006出力処理---
        Dim FL006rpt As New FL006
        Dim labelPrinterName5 As String
        Dim terminal_id As String = Environment.MachineName
        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        Dim FL006Dt As DataTable
        Try
            FL006Dt = Me.CreateFL006Dataset(connection)
            Dim LC As New LogicCommon
            ds = LC.ReturnTerminalId(connection, ds)

            Dim tRow = From en In ds.Tables(0).AsEnumerable()
                       Where en.Field(Of String)("terminal_id") = terminal_id
                       Select en
            labelPrinterName5 = tRow(0)("label_printer_name_5")

            '実行ログ
            Dim sb As New System.Text.StringBuilder()
            With sb
                .AppendLine("FS013　仕入先用部材番号バッチ印刷を起動しました")
                .AppendLine("----------------------")
                .AppendLine("【FS013　仕入先用部材番号バッチ印刷】")
                .AppendLine("端末ID　　　　　　：" & tRow(0)("terminal_id"))
                .AppendLine("権限コード　　　　：" & tRow(0)("authority_code"))
                .AppendLine("帳票プリンタ名　　：" & tRow(0)("list_printer_name"))
                .AppendLine("ラベルプリンタ名1 ：" & tRow(0)("label_printer_name_1"))
                .AppendLine("ラベルプリンタ名2 ：" & tRow(0)("label_printer_name_2"))
                .AppendLine("ラベルプリンタ名3 ：" & tRow(0)("label_printer_name_3"))
                .AppendLine("ラベルプリンタ名4 ：" & tRow(0)("label_printer_name_4"))
                .AppendLine("ラベルプリンタ名5 ：" & tRow(0)("label_printer_name_5"))
                .Append("----------------------")
            End With

            LogCommon.LogInfo(sb.ToString,
                          Me.[GetType]().Name)

            '対象オーダーデータ取得

            '出力対象が0件の場合、印刷処理を止める
            If (FL006Dt.Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL006rpt.SetDataSource(FL006Dt)
                '出力先プリンタ名を指定
                FL006rpt.PrintOptions.PrinterName = labelPrinterName5
                'クリスタルレポートをプリンタに出力する
                FL006rpt.PrintToPrinter(1, False, 0, 0)

                '完了文言を設定
                'completeMessage = "部材ナンバーラベル"
            Else
                'FL006の件数が0件の場合は正常扱いとする
            End If
        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            'エラーメッセージをログに出力する
            LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), "FL006_部材ナンバーラベル"),
                          Me.[GetType]().Name)

            Return False
        End Try

        'FC002_オーダー状況ステータス変更クラスを呼び出す
        Dim fc002 As FC002 = New FC002
        Dim fc002result As String = "ZC00001"

        For Each dataRow As DataRow In FL006Dt.Rows
            Try
                fc002result = fc002.UpdateStatus(connection, terminal_id, dataRow.Field(Of String)("order_No"), "15", "15", "0")
                UpdateFS013_01UpdatebatchPrintFlag(connection, dataRow.Field(Of String)("order_No"), terminal_id)
            Catch ex As Exception
                LogCommon.LogError("FC002_オーダー状況ステータス変更クラスでエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)

                Return False
            End Try
        Next

        '戻り値が正常以外の場合、処理を中断する
        If (fc002result.Equals("ZE00024")) Then

            LogCommon.LogInfo(String.Format("FC002:" & Mc.Messages("ZE00024")))

            Return False
        ElseIf (Mc.Messages(fc002result).Equals(ConstCommon.ZC00002)) Then

            LogCommon.LogInfo("C002_オーダー状況ステータス変更クラス:パラメータ異常です。")
            Return False
        End If
        Return True
    End Function

    ''' <summary>
    ''' FL006出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="oyaOrderNo">親オーダーNo</param>
    ''' <returns></returns>
    Private Function CreateFL006Dataset(
                                  ByVal connection As SqlConnection) As DataTable
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Mc As MessageCommon = New MessageCommon
        Dim FL006rpt As New FL006

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim query = Sc.CreateFL006Query(True)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL006Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL006Dt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            Throw ex
        Finally
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FL006Dt", "order_no", "order_no_cd")

        'TEST
        'Dim testCnt As Integer = 1
        'For Each row As DataRow In rpDataset.Tables("FL006Dt").Rows
        '    If row("ek_no").ToString = "FM0257" Then
        '        row("order_qty") = Integer.Parse(row("order_qty").ToString) + testCnt
        '        testCnt = testCnt + 1
        '    End If
        'Next
        '反映
        'rpDataset.Tables("FL006Dt").AcceptChanges()

        Dim dt = rpDataset.Tables("FL006Dt").Clone
        'オーダー数量(order_qty）分出力のため行を追加する
        For Each row As DataRow In rpDataset.Tables("FL006Dt").Rows
            dt.ImportRow(row)
            If Integer.Parse(row("order_qty").ToString) > 1 Then
                'オーダー数量(order_qty）-1(既にあるレコード)分ループ
                For index = 1 To Integer.Parse(row("order_qty").ToString) - 1
                    dt.ImportRow(row)
                Next
            End If
        Next

        Dim dv = New DataView(dt)
        '念のため再ソート
        dv.Sort = "siiresaki_cd asc , order_no desc "
        Return dv.ToTable

    End Function

    ''' <summary>
    ''' 端末IDのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns></returns>
    'Private Function ReturnTerminalId(ByVal connection As SqlConnection, ByRef ds As DataSet) As DataSet
    '    '共通処理を使用する
    '    Dim Lc As LogicCommon = New LogicCommon

    '    'SQL本文を取得する
    '    Dim Sc As SqlCommon = New SqlCommon
    '    Dim query = Sc.CreateFpiLoginTerminalIdQuery()

    '    'データコマンドを作成
    '    Dim command As New SqlCommand(query.ToString, connection)

    '    'SQLデータアダプターを定義
    '    Dim sDataAdapter As New SqlDataAdapter

    '    Try
    '        'コネクションを開く
    '        connection.Open()

    '        'データアダプターにデータコマンドを格納（SQL）
    '        sDataAdapter.SelectCommand = command

    '        'データ読込（データセットに格納する）
    '        sDataAdapter.Fill(ds)

    '    Catch ex As Exception
    '        'エラー時SQL出力
    '        LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
    '                           ex,
    '                           Me.[GetType]().Name)
    '        '呼び出し元にexceptionを返す
    '        Throw ex
    '    Finally
    '        'リソース解放
    '        command.Dispose()
    '        sDataAdapter.Dispose()
    '        connection.Close()
    '    End Try

    '    'データの先頭に空白を追加する。
    '    Dim InsertRow As DataRow = ds.Tables(0).NewRow
    '    ds.Tables(0).Rows.InsertAt(InsertRow, 0)

    '    Return ds

    'End Function

    ''' <summary>
    ''' FS005_01扉番地リスト印刷日時の更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    Public Sub UpdateFS013_01UpdatebatchPrintFlag(ByVal connection As SqlConnection, ByVal orderNo As String, ByVal tName As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS013_01UpdateBatchPrintFlagQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            '取得したSQL文にパラメータを追加する

            'SQL文のバインド変数箇所に値を設定する
            '更新者設定
            Dim dTime As String = DateTime.Now.ToString         '現在日付時刻取得
            query.Replace("@REPLACE0", "'" & orderNo & "'")   'オーダーNo
            query.Replace("@REPLACE1", "'" & dTime & "'")   '更
            query.Replace("@REPLACE2", "'" & tName & "'")   '更新ユーザID（入力：端末名）

            command.CommandText = query.ToString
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
