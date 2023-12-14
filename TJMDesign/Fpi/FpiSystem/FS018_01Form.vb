Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports MetroFramework.Forms

''' <summary>
''' FS011をベースに作成
''' </summary>
Public Class FS018_01Form
#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String

    Dim Mc As MessageCommon = New MessageCommon

    Private Const OUTPUTCOMBOBOX_0 = "品揃"

    Private Const orderTypeComboBox_0 = "全て"


    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS018_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS018_01"
        '画面名の設定
        Me.Text = "物流在庫ピッキングリスト印刷"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '---検索条件：出荷日の書式設定---
        Me.ShukkaDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.ShukkaDateTimePicker.CustomFormat = "yyyy/MM/dd"

        '---IMEモードを禁止する---
        '出荷日
        Me.ShukkaDateTimePicker.ImeMode = ImeMode.Disable
        '受注番号
        'Me.SalesOrderNoTextBox.ImeMode = ImeMode.Disable

    End Sub

    ''' <summary>
    ''' 「実行ボタン」押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ExecuteButton_Click(sender As Object, e As EventArgs) Handles ExecuteButton.Click
        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        Dim orderTypeFlg As Integer = 0

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS018_01Logic = New FS018_01Logic
        '情報ログ出力
        LogCommon.LogInfo(OUTPUTCOMBOBOX_0 & "を出力",
                          Me.[GetType]().Name)

        Dim ds As DataSet = New DataSet
        Dim orderNoList As EnumerableRowCollection

        '---検索処理---
        Try
            ds = Lg.SelOrderNo(connection, Me.ShukkaDateTimePicker.Value.ToShortDateString, Me.KouteiIdLabel.Text)
            orderNoList = From en In ds.Tables(0).AsEnumerable()
                          Select en

            '対象オーダー番号存在確認
            If orderNoList.Cast(Of DataRow).Count() <= 0 Then
                MessageBox.Show(
                        String.Format(Mc.Messages("FI00009"), "FR014_着工作業指示書（品揃え）"),
                        "情報",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR014_着工作業指示書（品揃え）")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                'イベント処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(OUTPUTCOMBOBOX_0 & ":" & "検索時にエラーが発生しました。検索処理を中断します。",
                                    ex,
                                    Me.[GetType]().Name)
            MessageBox.Show(
                        OUTPUTCOMBOBOX_0 & ":" & "検索時にエラーが発生しました。検索処理を中断します。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = OUTPUTCOMBOBOX_0 & ":" & "検索時にエラーが発生しました。検索処理を中断します。"

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '---FR014出力処理--- 　※「品揃」の時のみ
        Try
            Dim FR014rpt As New FR014
            'データ取得
            Dim FR014Ds = Lg.CreateFR014Dataset(connection, ds.Tables(0), Me.KouteiIdLabel.Text)
            '出力対象が0件の場合、印刷処理を止める
            If (FR014Ds.Tables("FR014Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR014rpt.SetDataSource(FR014Ds)
                '出力先プリンタ名を指定
                FR014rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR014rpt.PrintToPrinter(1, False, 0, 0)
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR014_着工作業指示書（品揃え）"),
                                    ex,
                                    Me.[GetType]().Name)
            MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), "FR014_着工作業指示書（品揃え）"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR014_着工作業指示書（品揃え）")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '---オーダー状況の更新---
        Try
            Lg.UpdateOrderNo(connection, Me.TerminalIdLabel.Text, ds.Tables(0))
        Catch ex As Exception
            LogCommon.LogError(OUTPUTCOMBOBOX_0 & ":" & "オーダー状況の更新でエラーが発生しました。",
                                    ex,
                                    Me.[GetType]().Name)
            MessageBox.Show(
                    OUTPUTCOMBOBOX_0 & ":" & "オーダー状況の更新でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = OUTPUTCOMBOBOX_0 & ":" & "オーダー状況の更新でエラーが発生しました。"

        End Try

        Try
            'AS400データ更新処理 
            Lg.UpdateAs400Data(connection, ds.Tables(0))
        Catch ex As Exception
            'LogCommon.LogError(OUTPUTCOMBOBOX_1 & ":" & "AS400データ更新処理でエラーが発生しました。",
            '                           ex,
            '                           Me.[GetType]().Name)
            'MessageBox.Show(
            '            OUTPUTCOMBOBOX_1 & ":" & "AS400データ更新処理でエラーが発生しました。",
            '            "エラー",
            '            MessageBoxButtons.OK,
            '            MessageBoxIcon.Error)

            ''メッセージを画面に出力する
            'Me.MessageLabel.Text = OUTPUTCOMBOBOX_1 & ":" & "オーダー状況の更新でエラーが発生しました。"

        End Try



        'メッセージを画面に出力する
        Me.MessageLabel.Text = "処理を終了しました"

        'カーソルを通常状態とする
        Cursor.Current = Cursors.Default

    End Sub


    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS018_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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