Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.Data.SqlClient


Public Class FS017_01Form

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
    Private Sub FS017_01Form_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS017_01"
        '画面名の設定
        Me.Text = "積込関連指示書印刷（選択）"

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

    '''<summary>
    '''印刷実行処理
    '''</summary>
    Private Sub ExecPrint()
        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        Dim Lg As FS015_01Logic = New FS015_01Logic
        Dim Lg017 As FS017_01Logic = New FS017_01Logic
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

        '開始日付・終了日付
        Dim dateBegin As DateTime = DateTimePickerBegin.Value.ToShortDateString()
        Dim dateEnd As DateTime = DateTimePickerEnd.Value.ToShortDateString()

        '---FR019出力処理---
        If CheckBoxFR019.Checked = True Then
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
        End If

        '---FR020、FR020sub出力処理---
        If CheckBoxFR020.Checked = True Then
            Try
                Dim FR020rpt As New FR020
                Dim FR020subrpt As New FR020sub

                'データ取得
                Dim FR020Ds = Lg.CreateFR020Dataset(connection, dateBegin, dateEnd)
                Dim FR020subDs = Lg.CreateFR020subDataset(connection, dateBegin, dateEnd)

                '出力対象が0件の場合、印刷処理を止める
                If (FR020Ds.Tables("FR020Dt").Rows.Count > 0) Then

                    'サブレポートにデータテーブルを渡す
                    FR020rpt.OpenSubreport("FR020sub.rpt")
                    FR020rpt.Subreports(0).SetDataSource(FR020subDs)

                    'クリスタルレポートのデータソースにデータセット
                    FR020rpt.SetDataSource(FR020Ds)

                    '出力先プリンタ名を指定
                    FR020rpt.PrintOptions.PrinterName = A4PrinterName
                    'クリスタルレポートをプリンタに出力する
                    FR020rpt.PrintToPrinter(1, False, 0, 0)
                Else
                    MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR020_配送指図書"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR020_配送指図書")

                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR020_配送指図書"),
                       ex,
                       Me.[GetType]().Name)
                MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR020_配送指図書"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR020_配送指図書")

            End Try
        End If

        '---FR025出力処理---
        If CheckBoxFR025.Checked = True Then
            Try
                Dim FR025rpt As New FR025
                'データ取得
                Dim FR025Ds = Lg.CreateFR025Dataset(connection, dateBegin, dateEnd)
                '出力対象が0件の場合、印刷処理を止める
                If (FR025Ds.Tables("FR025Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    FR025rpt.SetDataSource(FR025Ds)
                    '出力先プリンタ名を指定
                    FR025rpt.PrintOptions.PrinterName = A4PrinterName
                    'A4横、両面、短辺とじ
                    FR025rpt.PrintOptions.PrinterDuplex = CrystalDecisions.Shared.PrinterDuplex.Horizontal

                    'クリスタルレポートをプリンタに出力する
                    FR025rpt.PrintToPrinter(1, False, 0, 0)
                Else
                    MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR025_配送検査書"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR025_配送検査書")


                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR025_配送検査書"),
                       ex,
                       Me.[GetType]().Name)
                MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR025_配送検査書"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR025_配送検査書")

            End Try
        End If

        '---FR026出力処理---
        If CheckBoxFR026.Checked = True Then
            Try
                Dim FR026rpt As New FR026
                'データ取得
                Dim FR026Ds = Lg.CreateFR026Dataset(connection, dateBegin, dateEnd)
                '出力対象が0件の場合、印刷処理を止める
                If (FR026Ds.Tables("FR026Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    FR026rpt.SetDataSource(FR026Ds)
                    '出力先プリンタ名を指定
                    FR026rpt.PrintOptions.PrinterName = A4PrinterName
                    'クリスタルレポートをプリンタに出力する
                    FR026rpt.PrintToPrinter(1, False, 0, 0)
                Else
                    MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR026_配送検査書（兼受領書）"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR026_配送検査書（兼受領書）")


                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR026_配送検査書（兼受領書）"),
                       ex,
                       Me.[GetType]().Name)
                MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR026_配送検査書（兼受領書）"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR026_配送検査書（兼受領書）")


            End Try
        End If

        '---FR030出力処理---
        If CheckBoxFR030.Checked = True Then
            Try
                Dim FR030rpt As New FR030
                'データ取得
                Dim FR030Ds = Lg017.CreateFR030Dataset(connection, dateBegin, dateEnd)
                '出力対象が0件の場合、印刷処理を止める
                If (FR030Ds.Tables("FR030Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    FR030rpt.SetDataSource(FR030Ds)
                    '出力先プリンタ名を指定
                    FR030rpt.PrintOptions.PrinterName = A4PrinterName
                    'クリスタルレポートをプリンタに出力する
                    FR030rpt.PrintToPrinter(1, False, 0, 0)
                Else
                    MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR030_西濃ラベル発行指示書"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR030_西濃ラベル発行指示書")


                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR030_西濃ラベル発行指示書"),
                       ex,
                       Me.[GetType]().Name)
                MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR030_西濃ラベル発行指示書"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR030_西濃ラベル発行指示書")


            End Try
        End If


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
    Private Sub FS004_01Form_Closing(sender As Object, e As EventArgs) Handles MyBase.Closed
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
