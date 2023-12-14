Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.Data.SqlClient


Public Class FS015_01Form

    Dim A4PrinterName As String

    'FL001用工程ID
    Dim kouteiId As String

    Dim connection As New SqlClient.SqlConnection

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS015_01Form_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS015_01"
        '画面名の設定
        Me.Text = "積込関連指示書印刷"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)
        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text

        'ログイン情報から工程IDを設定
        kouteiId = Me.KouteiIdLabel.Text

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

    End Sub

    Private Sub ExecuteButton_Click(sender As Object, e As EventArgs) Handles ExecuteButton.Click

        Try
            '印刷実行
            Me.Cursor = Cursors.WaitCursor
            ExecPrint()
        Catch ex As Exception
            MessageBox.Show(
            "印刷処理でエラーが発生しました。",
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "印刷処理でエラーが発生しました。"
        Finally
            Me.Cursor = Cursors.Default
        End Try

    End Sub

    ''' <summary>
    ''' バックグラウンドでの実行処理
    ''' </summary>
    Public Sub ExecuteBackgroundPrint()
        'コネクション指定
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '稼働日でなければすぐに終了する
        Dim fc018 As FC018 = New FC018
        If Not fc018.IsEigyoDay(connection, Date.Now()) Then
            Exit Sub
        End If

        '端末名
        Dim terminal_id As String = Environment.MachineName

        'プリンター指定
        Dim ds As DataSet = New DataSet("FpiLoginDs")
        Dim LC As New LogicCommon
        ds = LC.ReturnTerminalId(connection, ds)
        Dim tRow = From en In ds.Tables(0).AsEnumerable()
                   Where en.Field(Of String)("terminal_id") = terminal_id
                   Select en
        A4PrinterName = tRow(0)("list_printer_name")

        '印刷実行
        ExecPrint()

    End Sub

    '''<summary>
    '''印刷実行処理
    '''</summary>
    Private Sub ExecPrint()
        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        Dim Lg As FS015_01Logic = New FS015_01Logic
        Dim Mc As MessageCommon = New MessageCommon
        Dim ds As DataSet = New DataSet
        Dim koOrderNoList As EnumerableRowCollection
        Dim oyaOrderNoList As EnumerableRowCollection
        Dim exportReportName As String = String.Empty

        '対象オーダーNo取得
        ds = Lg.GetOrderNo(connection)
        oyaOrderNoList = From en In ds.Tables(0).AsEnumerable()
                         Where en.Field(Of String)("order_no") = en.Field(Of String)("oya_order_no")
                         Select en
                         Order By en.Field(Of String)("bumon_code"),
                             en.Field(Of String)("oya_order_no"),
                             en.Field(Of String)("order_no")

        koOrderNoList = From en In ds.Tables(0).AsEnumerable()
                        Where en.Field(Of String)("order_no") <> en.Field(Of String)("oya_order_no")
                        Select en
                        Order By en.Field(Of String)("bumon_code"),
                             en.Field(Of String)("oya_order_no"),
                             en.Field(Of String)("order_no")

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        '稼働日 今日を含めて2日間
        Dim fc018 As FC018 = New FC018
        Dim x As Integer = 0
        Dim eigyoD As Integer = 0

        Do Until eigyoD = 1
            eigyoD = fc018.GetEigyoDays(connection, Today, Today.AddDays(x))
            x = x + 1
        Loop

        Dim dateBegin As DateTime = DateTime.Today
        Dim dateEnd As DateTime = DateTime.Today.AddDays(x - 1)

        '---FR019出力処理---
        Try
            Dim FR019rpt As New FR019
            'データ取得
            Dim FR019Ds = Lg.CreateFR019Dataset(connection, dateBegin, dateEnd)
            '出力対象が0件の場合、印刷処理を止める
            If (FR019Ds.Tables("FR019Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR019rpt.SetDataSource(FR019Ds)
                '出力先プリンタ名を指定
                FR019rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR019rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR019_ワークトップ最終積込リスト"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR019_ワークトップ最終積込リスト")

            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR019_ワークトップ最終積込リスト"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR019_ワークトップ最終積込リスト"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR019_ワークトップ最終積込リスト")

        End Try

        ''---FR020、FR020sub出力処理---
        'Try
        '    Dim FR020rpt As New FR020
        '    Dim FR020subrpt As New FR020sub

        '    'データ取得
        '    Dim FR020Ds = Lg.CreateFR020Dataset(connection, dateBegin, dateEnd)
        '    Dim FR020subDs = Lg.CreateFR020subDataset(connection, dateBegin, dateEnd)

        '    '出力対象が0件の場合、印刷処理を止める
        '    If (FR020Ds.Tables("FR020Dt").Rows.Count > 0) Then

        '        'サブレポートにデータテーブルを渡す
        '        FR020rpt.OpenSubreport("FR020sub.rpt")
        '        FR020rpt.Subreports(0).SetDataSource(FR020subDs)

        '        'クリスタルレポートのデータソースにデータセット
        '        FR020rpt.SetDataSource(FR020Ds)

        '        '出力先プリンタ名を指定
        '        FR020rpt.PrintOptions.PrinterName = A4PrinterName
        '        'クリスタルレポートをプリンタに出力する
        '        FR020rpt.PrintToPrinter(1, False, 0, 0)
        '    Else
        '        MessageBox.Show(
        '        String.Format(Mc.Messages("FI00009"), "FR020_配送指図書"),
        '        "情報",
        '        MessageBoxButtons.OK,
        '        MessageBoxIcon.Information)

        '        'メッセージを画面に出力する
        '        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR020_配送指図書")

        '    End If
        'Catch ex As Exception
        '    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR020_配送指図書"),
        '               ex,
        '               Me.[GetType]().Name)
        '    MessageBox.Show(
        '    String.Format(Mc.Messages("FE00029"), "FR020_配送指図書"),
        '    "エラー",
        '    MessageBoxButtons.OK,
        '    MessageBoxIcon.Error)

        '    'メッセージを画面に出力する
        '    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR020_配送指図書")

        'End Try

        ''---FR025出力処理---
        'Try
        '    Dim FR025rpt As New FR025
        '    'データ取得
        '    Dim FR025Ds = Lg.CreateFR025Dataset(connection, dateBegin, dateEnd)
        '    '出力対象が0件の場合、印刷処理を止める
        '    If (FR025Ds.Tables("FR025Dt").Rows.Count > 0) Then
        '        'クリスタルレポートのデータソースにデータセット
        '        FR025rpt.SetDataSource(FR025Ds)
        '        '出力先プリンタ名を指定
        '        FR025rpt.PrintOptions.PrinterName = A4PrinterName
        '        'クリスタルレポートをプリンタに出力する
        '        FR025rpt.PrintToPrinter(1, False, 0, 0)
        '    Else
        '        MessageBox.Show(
        '        String.Format(Mc.Messages("FI00009"), "FR025_配送検査書"),
        '        "情報",
        '        MessageBoxButtons.OK,
        '        MessageBoxIcon.Information)

        '        'メッセージを画面に出力する
        '        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR025_配送検査書")


        '    End If
        'Catch ex As Exception
        '    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR025_配送検査書"),
        '               ex,
        '               Me.[GetType]().Name)
        '    MessageBox.Show(
        '    String.Format(Mc.Messages("FE00029"), "FR025_配送検査書"),
        '    "エラー",
        '    MessageBoxButtons.OK,
        '    MessageBoxIcon.Error)

        '    'メッセージを画面に出力する
        '    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR025_配送検査書")

        'End Try

        ''---FR026出力処理---
        'Try
        '    Dim FR026rpt As New FR026
        '    'データ取得
        '    Dim FR026Ds = Lg.CreateFR026Dataset(connection, dateBegin, dateEnd)
        '    '出力対象が0件の場合、印刷処理を止める
        '    If (FR026Ds.Tables("FR026Dt").Rows.Count > 0) Then
        '        'クリスタルレポートのデータソースにデータセット
        '        FR026rpt.SetDataSource(FR026Ds)
        '        '出力先プリンタ名を指定
        '        FR026rpt.PrintOptions.PrinterName = A4PrinterName
        '        'クリスタルレポートをプリンタに出力する
        '        FR026rpt.PrintToPrinter(1, False, 0, 0)
        '    Else
        '        MessageBox.Show(
        '        String.Format(Mc.Messages("FI00009"), "FR026_配送検査書（兼受領書）"),
        '        "情報",
        '        MessageBoxButtons.OK,
        '        MessageBoxIcon.Information)

        '        'メッセージを画面に出力する
        '        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR026_配送検査書（兼受領書）")


        '    End If
        'Catch ex As Exception
        '    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR026_配送検査書（兼受領書）"),
        '               ex,
        '               Me.[GetType]().Name)
        '    MessageBox.Show(
        '    String.Format(Mc.Messages("FE00029"), "FR026_配送検査書（兼受領書）"),
        '    "エラー",
        '    MessageBoxButtons.OK,
        '    MessageBoxIcon.Error)

        '    'メッセージを画面に出力する
        '    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR026_配送検査書（兼受領書）")


        'End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '印刷終了後、エラーがなければ、「印刷を終了しました。」というメッセージ
        If Me.MessageLabel.Text = "" Then
            Me.MessageLabel.Text = "印刷を終了しました。"
        End If


    End Sub

    '' <summary>
    '' 画面終了時の処理
    '' </summary>
    '' <param name="sender"></param>
    '' <param name="e"></param>
    Private Sub FS004_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        '【App.Config】からのコネクションを閉じる
        'connection.Dispose()
        If Not backMenuFlg Then
            'メニューへ戻る場合はアプリケーションを終了しない
            Application.Exit()
        End If
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' 「メニューへ戻る」ボタン押下時処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MenuButton_Click(sender As Object, e As EventArgs) Handles MenuButton.Click
        'フラグをオン
        backMenuFlg = True
        '【App.Config】からのコネクションを閉じる
        connection.Dispose()
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub


End Class
