Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports MetroFramework.Forms

Public Class FS999_01Form

#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String

    Dim Mc As MessageCommon = New MessageCommon

    Private Const OUTPUTCOMBOBOX_0 = "品揃"
    Private Const OUTPUTCOMBOBOX_1 = "Webオーダー品揃"

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS015_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS011_01"
        '画面名の設定
        Me.Text = "品揃着工指示書印刷"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '出力対象コンボボックスの初期設定
        'Dim outputComboBoxDataTable As New FS011_01Ds.OutputComboBoxDataTable
        'Dim DataRow = outputComboBoxDataTable.NewRow()
        'DataRow("ID") = 0
        'DataRow("Value") = OUTPUTCOMBOBOX_0
        'outputComboBoxDataTable.Rows.Add(DataRow)
        'Dim DataRow1 = outputComboBoxDataTable.NewRow()
        'DataRow1("ID") = 1
        'DataRow1("Value") = OUTPUTCOMBOBOX_1
        'outputComboBoxDataTable.Rows.Add(DataRow1)



    End Sub



    'Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click


    '    MessageBox.Show("FR020")


    '    '情報ログ出力
    '    LogCommon.LogInfo("実行ボタンを押下しました。",
    '                      Me.[GetType]().Name)

    '    'ステータスのメッセージ初期化
    '    Me.MessageLabel.Text = String.Empty


    '    'コンボボックスで選択されたDataRowを取得
    '    'Dim selOutputComboBoxRow = Me.OutputComboBox.SelectedItem

    '    'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
    '    Cursor.Current = Cursors.WaitCursor

    '    '---コンボボックスの値から分岐処理---
    '    Dim Lg As FS015_01Logic = New FS015_01Logic




    '    Dim ds As DataSet = New DataSet
    '    'Dim orderNoList As EnumerableRowCollection

    '    'ds = Lg.SelOrderNo(connection, Me.ShukkaDateTimePicker.Value.ToShortDateString)
    '    'orderNoList = From en In ds.Tables(0).AsEnumerable()
    '    'Select en



    '    '---FR020出力処理---
    '    Try
    '        Dim FR020rpt As New FR020
    '        Dim FR020subrpt As New FR020sub

    '        'データ取得
    '        Dim FR020Ds = Lg.CreateFR020Dataset(connection)

    '        Dim FR020subDs = Lg.CreateFR020subDataset(connection)


    '        '出力対象が0件の場合、印刷処理を止める
    '        If (FR020Ds.Tables("FR020Dt").Rows.Count > 0) Then
    '            'クリスタルレポートのデータソースにデータセット
    '            FR020rpt.SetDataSource(FR020Ds)

    '            FR020subrpt.SetDataSource(FR020subDs)


    '            '出力先プリンタ名を指定
    '            FR020rpt.PrintOptions.PrinterName = A4PrinterName
    '            'クリスタルレポートをプリンタに出力する
    '            FR020rpt.PrintToPrinter(1, False, 0, 0)
    '        Else
    '            MessageBox.Show(
    '            String.Format(Mc.Messages("FI00009"), "FR020_配送指図書"),
    '            "情報",
    '            MessageBoxButtons.OK,
    '            MessageBoxIcon.Information)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR020_配送指図書")

    '            'カーソルを通常状態とする
    '            Cursor.Current = Cursors.Default

    '            '戻り値が0件の為、処理を中断する
    '            Exit Sub
    '        End If
    '    Catch ex As Exception
    '        LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR020_配送指図書"),
    '                           ex,
    '                           Me.[GetType]().Name)
    '        MessageBox.Show(
    '                String.Format(Mc.Messages("FE00029"), "FR020_配送指図書"),
    '                "エラー",
    '                MessageBoxButtons.OK,
    '                MessageBoxIcon.Error)

    '        'メッセージを画面に出力する
    '        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR020_配送指図書")

    '        'カーソルを通常状態とする
    '        Cursor.Current = Cursors.Default

    '        'エラーが発生した為、イベント処理を中断する
    '        Exit Sub
    '    End Try

    '    'カーソルを待機状態とする
    '    Cursor.Current = Cursors.WaitCursor



    'End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        MessageBox.Show("FR016")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic

        '---FR016出力処理---
        Try
            Dim FR016rpt As New FR016
            'データ取得
            Dim FR016Ds = Lg.CreateFR016Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FR016Ds.Tables("FR016Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR016rpt.SetDataSource(FR016Ds)
                '出力先プリンタ名を指定
                FR016rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR016rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR016_納入案内書(機器貼付用)"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR016_納入案内書(機器貼付用)")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR016_納入案内書(機器貼付用)"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR016_納入案内書(機器貼付用)"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR016_納入案内書(機器貼付用)")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        MessageBox.Show("FR017")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic

        '---FR017出力処理---
        Try
            Dim FR017rpt As New FR017
            'データ取得
            Dim FR017Ds = Lg.CreateFR017Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FR017Ds.Tables("FR017Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR017rpt.SetDataSource(FR017Ds)
                '出力先プリンタ名を指定
                FR017rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR017rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR017_パネル積込リスト"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR017_パネル積込リスト")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR017_パネル積込リスト"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR017_パネル積込リスト"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR017_パネル積込リスト")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor


    End Sub

    'Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click


    '    MessageBox.Show("FR018")


    '    '情報ログ出力
    '    LogCommon.LogInfo("実行ボタンを押下しました。",
    '                      Me.[GetType]().Name)

    '    'ステータスのメッセージ初期化
    '    Me.MessageLabel.Text = String.Empty

    '    'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
    '    Cursor.Current = Cursors.WaitCursor

    '    Dim Lg As FS015_01Logic = New FS015_01Logic

    '    '---FR018出力処理---
    '    Try
    '        Dim FR018rpt As New FR018
    '        'データ取得
    '        Dim FR018Ds = Lg.CreateFR018Dataset(connection)
    '        '出力対象が0件の場合、印刷処理を止める
    '        If (FR018Ds.Tables("FR018Dt").Rows.Count > 0) Then
    '            'クリスタルレポートのデータソースにデータセット
    '            FR018rpt.SetDataSource(FR018Ds)
    '            '出力先プリンタ名を指定
    '            FR018rpt.PrintOptions.PrinterName = A4PrinterName
    '            'クリスタルレポートをプリンタに出力する
    '            FR018rpt.PrintToPrinter(1, False, 0, 0)
    '        Else
    '            MessageBox.Show(
    '            String.Format(Mc.Messages("FI00009"), "FR018_パネル積込リスト"),
    '            "情報",
    '            MessageBoxButtons.OK,
    '            MessageBoxIcon.Information)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR018_パネル積込リスト")

    '            'カーソルを通常状態とする
    '            Cursor.Current = Cursors.Default

    '            '戻り値が0件の為、処理を中断する
    '            Exit Sub
    '        End If
    '    Catch ex As Exception
    '        LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR018_パネル積込リスト"),
    '                   ex,
    '                   Me.[GetType]().Name)
    '        MessageBox.Show(
    '        String.Format(Mc.Messages("FE00029"), "FR018_パネル積込リスト"),
    '        "エラー",
    '        MessageBoxButtons.OK,
    '        MessageBoxIcon.Error)

    '        'メッセージを画面に出力する
    '        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR018_パネル積込リスト")

    '        'カーソルを通常状態とする
    '        Cursor.Current = Cursors.Default

    '        'エラーが発生した為、イベント処理を中断する
    '        Exit Sub
    '    End Try

    '    'カーソルを待機状態とする
    '    Cursor.Current = Cursors.WaitCursor

    'End Sub

    'Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click


    '    MessageBox.Show("FR019")


    '    '情報ログ出力
    '    LogCommon.LogInfo("実行ボタンを押下しました。",
    '                      Me.[GetType]().Name)

    '    'ステータスのメッセージ初期化
    '    Me.MessageLabel.Text = String.Empty

    '    'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
    '    Cursor.Current = Cursors.WaitCursor

    '    Dim Lg As FS015_01Logic = New FS015_01Logic

    '    '---FR019出力処理---
    '    Try
    '        Dim FR019rpt As New FR019
    '        'データ取得
    '        Dim FR019Ds = Lg.CreateFR019Dataset(connection)
    '        '出力対象が0件の場合、印刷処理を止める
    '        If (FR019Ds.Tables("FR019Dt").Rows.Count > 0) Then
    '            'クリスタルレポートのデータソースにデータセット
    '            FR019rpt.SetDataSource(FR019Ds)
    '            '出力先プリンタ名を指定
    '            FR019rpt.PrintOptions.PrinterName = A4PrinterName
    '            'クリスタルレポートをプリンタに出力する
    '            FR019rpt.PrintToPrinter(1, False, 0, 0)
    '        Else
    '            MessageBox.Show(
    '            String.Format(Mc.Messages("FI00009"), "FR019_特需用最終積込リスト"),
    '            "情報",
    '            MessageBoxButtons.OK,
    '            MessageBoxIcon.Information)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR019_特需用最終積込リスト")

    '            'カーソルを通常状態とする
    '            Cursor.Current = Cursors.Default

    '            '戻り値が0件の為、処理を中断する
    '            Exit Sub
    '        End If
    '    Catch ex As Exception
    '        LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR019_特需用最終積込リスト"),
    '                   ex,
    '                   Me.[GetType]().Name)
    '        MessageBox.Show(
    '        String.Format(Mc.Messages("FE00029"), "FR019_特需用最終積込リスト"),
    '        "エラー",
    '        MessageBoxButtons.OK,
    '        MessageBoxIcon.Error)

    '        'メッセージを画面に出力する
    '        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR019_特需用最終積込リスト")

    '        'カーソルを通常状態とする
    '        Cursor.Current = Cursors.Default

    '        'エラーが発生した為、イベント処理を中断する
    '        Exit Sub
    '    End Try

    '    'カーソルを待機状態とする
    '    Cursor.Current = Cursors.WaitCursor

    'End Sub

    'Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

    '    MessageBox.Show("FR020、FR020sub")


    '    '情報ログ出力
    '    LogCommon.LogInfo("実行ボタンを押下しました。",
    '                      Me.[GetType]().Name)

    '    'ステータスのメッセージ初期化
    '    Me.MessageLabel.Text = String.Empty

    '    'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
    '    Cursor.Current = Cursors.WaitCursor

    '    Dim Lg As FS015_01Logic = New FS015_01Logic

    '    '---FR020、FR020sub出力処理---
    '    Try
    '        Dim FR020rpt As New FR020
    '        Dim FR020subrpt As New FR020sub

    '        'データ取得
    '        Dim FR020Ds = Lg.CreateFR020Dataset(connection)
    '        Dim FR020subDs = Lg.CreateFR020subDataset(connection)

    '        '出力対象が0件の場合、印刷処理を止める
    '        If (FR020Ds.Tables("FR020Dt").Rows.Count > 0) Then


    '            'サブレポートにデータテーブルを渡す
    '            FR020rpt.OpenSubreport("FR020sub.rpt")
    '            FR020rpt.Subreports(0).SetDataSource(FR020subDs)


    '            'クリスタルレポートのデータソースにデータセット
    '            FR020rpt.SetDataSource(FR020Ds)


    '            '出力先プリンタ名を指定
    '            FR020rpt.PrintOptions.PrinterName = A4PrinterName
    '            'クリスタルレポートをプリンタに出力する
    '            FR020rpt.PrintToPrinter(1, False, 0, 0)
    '        Else
    '            MessageBox.Show(
    '            String.Format(Mc.Messages("FI00009"), "FR020_特需用最終積込リスト"),
    '            "情報",
    '            MessageBoxButtons.OK,
    '            MessageBoxIcon.Information)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR020_特需用最終積込リスト")

    '            'カーソルを通常状態とする
    '            Cursor.Current = Cursors.Default

    '            '戻り値が0件の為、処理を中断する
    '            Exit Sub
    '        End If
    '    Catch ex As Exception
    '        LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR020_特需用最終積込リスト"),
    '                   ex,
    '                   Me.[GetType]().Name)
    '        MessageBox.Show(
    '        String.Format(Mc.Messages("FE00029"), "FR020_特需用最終積込リスト"),
    '        "エラー",
    '        MessageBoxButtons.OK,
    '        MessageBoxIcon.Error)

    '        'メッセージを画面に出力する
    '        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR020_特需用最終積込リスト")

    '        'カーソルを通常状態とする
    '        Cursor.Current = Cursors.Default

    '        'エラーが発生した為、イベント処理を中断する
    '        Exit Sub
    '    End Try

    '    'カーソルを待機状態とする


    'End Sub

    'Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click


    '    MessageBox.Show("FR020sub")


    '    '情報ログ出力
    '    LogCommon.LogInfo("実行ボタンを押下しました。",
    '                      Me.[GetType]().Name)

    '    'ステータスのメッセージ初期化
    '    Me.MessageLabel.Text = String.Empty

    '    'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
    '    Cursor.Current = Cursors.WaitCursor

    '    Dim Lg As FS999_01Logic = New FS999_01Logic

    '    '---FR020sub出力処理---
    '    Try
    '        Dim FR020subrpt As New FR020sub
    '        'データ取得
    '        Dim FR020subDs = Lg.CreateFR020subDataset(connection)
    '        '出力対象が0件の場合、印刷処理を止める
    '        If (FR020subDs.Tables("FR020subDt").Rows.Count > 0) Then
    '            'クリスタルレポートのデータソースにデータセット
    '            FR020subrpt.SetDataSource(FR020subDs)
    '            '出力先プリンタ名を指定
    '            FR020subrpt.PrintOptions.PrinterName = A4PrinterName
    '            'クリスタルレポートをプリンタに出力する
    '            FR020subrpt.PrintToPrinter(1, False, 0, 0)
    '        Else
    '            MessageBox.Show(
    '            String.Format(Mc.Messages("FI00009"), "FR020sub_特需用最終積込リスト"),
    '            "情報",
    '            MessageBoxButtons.OK,
    '            MessageBoxIcon.Information)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR020sub_特需用最終積込リスト")

    '            'カーソルを通常状態とする
    '            Cursor.Current = Cursors.Default

    '            '戻り値が0件の為、処理を中断する
    '            Exit Sub
    '        End If
    '    Catch ex As Exception
    '        LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR020sub_特需用最終積込リスト"),
    '                   ex,
    '                   Me.[GetType]().Name)
    '        MessageBox.Show(
    '        String.Format(Mc.Messages("FE00029"), "FR020sub_特需用最終積込リスト"),
    '        "エラー",
    '        MessageBoxButtons.OK,
    '        MessageBoxIcon.Error)

    '        'メッセージを画面に出力する
    '        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR020sub_特需用最終積込リスト")

    '        'カーソルを通常状態とする
    '        Cursor.Current = Cursors.Default

    '        'エラーが発生した為、イベント処理を中断する
    '        Exit Sub
    '    End Try

    '    'カーソルを待機状態とする

    'End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click

        MessageBox.Show("FR021")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic

        '---FR021出力処理---
        Try
            Dim FR021rpt As New FR021
            'データ取得
            Dim FR021Ds = Lg.CreateFR021Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FR021Ds.Tables("FR021Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR021rpt.SetDataSource(FR021Ds)
                '出力先プリンタ名を指定
                FR021rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR021rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR021_入荷予定表（表紙）"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR021_入荷予定表（表紙）")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR021_入荷予定表（表紙）"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR021_入荷予定表（表紙）"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR021_入荷予定表（表紙）")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor


    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click

        MessageBox.Show("FR022")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic

        '---FR022出力処理---
        Try
            Dim FR022rpt As New FR022
            'データ取得
            Dim FR022Ds = Lg.CreateFR022Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FR022Ds.Tables("FR022Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR022rpt.SetDataSource(FR022Ds)
                '出力先プリンタ名を指定
                FR022rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR022rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR022_入荷予定表兼着工指示書(機器関係)"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR022_入荷予定表兼着工指示書(機器関係)")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR022_入荷予定表兼着工指示書(機器関係)"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR022_入荷予定表兼着工指示書(機器関係)"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR022_入荷予定表兼着工指示書(機器関係)")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor


    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click

        MessageBox.Show("FR023")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic

        '---FR023出力処理---
        Try
            Dim FR023rpt As New FR023
            'データ取得
            Dim FR023Ds = Lg.CreateFR023Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FR023Ds.Tables("FR023Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR023rpt.SetDataSource(FR023Ds)
                '出力先プリンタ名を指定
                FR023rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR023rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR023_着工作業指示書(補助組立)"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR023_着工作業指示書(補助組立)")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR023_着工作業指示書(補助組立)"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR023_着工作業指示書(補助組立)"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR023_着工作業指示書(補助組立)")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor


    End Sub

    'Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click


    '    MessageBox.Show("FR024")


    '    '情報ログ出力
    '    LogCommon.LogInfo("実行ボタンを押下しました。",
    '                      Me.[GetType]().Name)

    '    'ステータスのメッセージ初期化
    '    Me.MessageLabel.Text = String.Empty

    '    'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
    '    Cursor.Current = Cursors.WaitCursor

    '    Dim Lg As FS015_01Logic = New FS015_01Logic

    '    '---FR024出力処理---
    '    Try
    '        Dim FR024rpt As New FR024
    '        'データ取得
    '        Dim FR024Ds = Lg.CreateFR024Dataset(connection)
    '        '出力対象が0件の場合、印刷処理を止める
    '        If (FR024Ds.Tables("FR024Dt").Rows.Count > 0) Then
    '            'クリスタルレポートのデータソースにデータセット
    '            FR024rpt.SetDataSource(FR024Ds)
    '            '出力先プリンタ名を指定
    '            FR024rpt.PrintOptions.PrinterName = A4PrinterName
    '            'クリスタルレポートをプリンタに出力する
    '            FR024rpt.PrintToPrinter(1, False, 0, 0)
    '        Else
    '            MessageBox.Show(
    '            String.Format(Mc.Messages("FI00009"), "FR024_配送依頼書"),
    '            "情報",
    '            MessageBoxButtons.OK,
    '            MessageBoxIcon.Information)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR024_配送依頼書")

    '            'カーソルを通常状態とする
    '            Cursor.Current = Cursors.Default

    '            '戻り値が0件の為、処理を中断する
    '            Exit Sub
    '        End If
    '    Catch ex As Exception
    '        LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR024_配送依頼書"),
    '                   ex,
    '                   Me.[GetType]().Name)
    '        MessageBox.Show(
    '        String.Format(Mc.Messages("FE00029"), "FR024_配送依頼書"),
    '        "エラー",
    '        MessageBoxButtons.OK,
    '        MessageBoxIcon.Error)

    '        'メッセージを画面に出力する
    '        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR024_配送依頼書")

    '        'カーソルを通常状態とする
    '        Cursor.Current = Cursors.Default

    '        'エラーが発生した為、イベント処理を中断する
    '        Exit Sub
    '    End Try

    '    'カーソルを待機状態とする
    '    Cursor.Current = Cursors.WaitCursor


    'End Sub

    'Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click

    '    MessageBox.Show("FR025")


    '    '情報ログ出力
    '    LogCommon.LogInfo("実行ボタンを押下しました。",
    '                      Me.[GetType]().Name)

    '    'ステータスのメッセージ初期化
    '    Me.MessageLabel.Text = String.Empty

    '    'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
    '    Cursor.Current = Cursors.WaitCursor

    '    Dim Lg As FS999_01Logic = New FS999_01Logic

    '    '---FR025出力処理---
    '    Try
    '        Dim FR025rpt As New FR025
    '        'データ取得
    '        Dim FR025Ds = Lg.CreateFR025Dataset(connection)
    '        '出力対象が0件の場合、印刷処理を止める
    '        If (FR025Ds.Tables("FR025Dt").Rows.Count > 0) Then
    '            'クリスタルレポートのデータソースにデータセット
    '            FR025rpt.SetDataSource(FR025Ds)
    '            '出力先プリンタ名を指定
    '            FR025rpt.PrintOptions.PrinterName = A4PrinterName
    '            'クリスタルレポートをプリンタに出力する
    '            FR025rpt.PrintToPrinter(1, False, 0, 0)
    '        Else
    '            MessageBox.Show(
    '            String.Format(Mc.Messages("FI00009"), "FR025_配送検査書"),
    '            "情報",
    '            MessageBoxButtons.OK,
    '            MessageBoxIcon.Information)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR025_配送検査書")

    '            'カーソルを通常状態とする
    '            Cursor.Current = Cursors.Default

    '            '戻り値が0件の為、処理を中断する
    '            Exit Sub
    '        End If
    '    Catch ex As Exception
    '        LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR025_配送検査書"),
    '                   ex,
    '                   Me.[GetType]().Name)
    '        MessageBox.Show(
    '        String.Format(Mc.Messages("FE00029"), "FR025_配送検査書"),
    '        "エラー",
    '        MessageBoxButtons.OK,
    '        MessageBoxIcon.Error)

    '        'メッセージを画面に出力する
    '        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR025_配送検査書")

    '        'カーソルを通常状態とする
    '        Cursor.Current = Cursors.Default

    '        'エラーが発生した為、イベント処理を中断する
    '        Exit Sub
    '    End Try

    '    'カーソルを待機状態とする
    '    Cursor.Current = Cursors.WaitCursor

    'End Sub

    'Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click

    '    MessageBox.Show("FR026")


    '    '情報ログ出力
    '    LogCommon.LogInfo("実行ボタンを押下しました。",
    '                      Me.[GetType]().Name)

    '    'ステータスのメッセージ初期化
    '    Me.MessageLabel.Text = String.Empty

    '    'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
    '    Cursor.Current = Cursors.WaitCursor

    '    Dim Lg As FS999_01Logic = New FS999_01Logic

    '    '---FR026出力処理---
    '    Try
    '        Dim FR026rpt As New FR026
    '        'データ取得
    '        Dim FR026Ds = Lg.CreateFR026Dataset(connection)
    '        '出力対象が0件の場合、印刷処理を止める
    '        If (FR026Ds.Tables("FR026Dt").Rows.Count > 0) Then
    '            'クリスタルレポートのデータソースにデータセット
    '            FR026rpt.SetDataSource(FR026Ds)
    '            '出力先プリンタ名を指定
    '            FR026rpt.PrintOptions.PrinterName = A4PrinterName
    '            'クリスタルレポートをプリンタに出力する
    '            FR026rpt.PrintToPrinter(1, False, 0, 0)
    '        Else
    '            MessageBox.Show(
    '            String.Format(Mc.Messages("FI00009"), "FR026_配送検査書（兼受領書）"),
    '            "情報",
    '            MessageBoxButtons.OK,
    '            MessageBoxIcon.Information)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR026_配送検査書（兼受領書）")

    '            'カーソルを通常状態とする
    '            Cursor.Current = Cursors.Default

    '            '戻り値が0件の為、処理を中断する
    '            Exit Sub
    '        End If
    '    Catch ex As Exception
    '        LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR026_配送検査書（兼受領書）"),
    '                   ex,
    '                   Me.[GetType]().Name)
    '        MessageBox.Show(
    '        String.Format(Mc.Messages("FE00029"), "FR026_配送検査書（兼受領書）"),
    '        "エラー",
    '        MessageBoxButtons.OK,
    '        MessageBoxIcon.Error)

    '        'メッセージを画面に出力する
    '        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR026_配送検査書（兼受領書）")

    '        'カーソルを通常状態とする
    '        Cursor.Current = Cursors.Default

    '        'エラーが発生した為、イベント処理を中断する
    '        Exit Sub
    '    End Try

    '    'カーソルを待機状態とする
    '    Cursor.Current = Cursors.WaitCursor

    'End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click

        MessageBox.Show("FL007")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic

        '---FL007出力処理---
        Try
            Dim FL007rpt As New FL007
            'データ取得
            Dim FL007Ds = Lg.CreateFL007Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FL007Ds.Tables("FL007Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL007rpt.SetDataSource(FL007Ds)
                '出力先プリンタ名を指定
                'FL007rpt.PrintOptions.PrinterName = A4PrinterName
                FL007rpt.PrintOptions.PrinterName = Me.LabelPrinterNameLabel3.Text
                'クリスタルレポートをプリンタに出力する
                FL007rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FL007_配送票"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FL007_配送票")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL007_配送票"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FL007_配送票"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL007_配送票")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor


    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click

        MessageBox.Show("FL008")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic


        '---FL008出力処理---
        Try
            Dim FL008rpt As New FL008
            'データ取得
            Dim FL008Ds = Lg.CreateFL008Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FL008Ds.Tables("FL008Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL008rpt.SetDataSource(FL008Ds)
                '出力先プリンタ名を指定
                'FL008rpt.PrintOptions.PrinterName = A4PrinterName
                FL008rpt.PrintOptions.PrinterName = Me.LabelPrinterNameLabel3.Text
                'クリスタルレポートをプリンタに出力する
                FL008rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FL008_資材入庫ラベル"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FL008_資材入庫ラベル")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL008_資材入庫ラベル"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FL008_資材入庫ラベル"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL008_資材入庫ラベル")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor


    End Sub



    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click


        MessageBox.Show("FL009")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic


        '---FL009出力処理---
        Try
            Dim FL009rpt As New FL009
            'データ取得
            Dim FL009Ds = Lg.CreateFL009Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FL009Ds.Tables("FL009Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL009rpt.SetDataSource(FL009Ds)
                '出力先プリンタ名を指定
                'FL009rpt.PrintOptions.PrinterName = A4PrinterName
                FL009rpt.PrintOptions.PrinterName = Me.LabelPrinterNameLabel3.Text
                'クリスタルレポートをプリンタに出力する
                FL009rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FL009_西濃送り状"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FL009_西濃送り状")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL009_西濃送り状"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FL009_西濃送り状"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL009_西濃送り状")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click


        MessageBox.Show("FL010")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic


        '---FL010出力処理---
        Try
            Dim FL010rpt As New FL010
            'データ取得
            Dim FL010Ds = Lg.CreateFL010Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FL010Ds.Tables("FL010Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL010rpt.SetDataSource(FL010Ds)
                '出力先プリンタ名を指定
                'FL010rpt.PrintOptions.PrinterName = A4PrinterName
                FL010rpt.PrintOptions.PrinterName = Me.LabelPrinterNameLabel3.Text
                'クリスタルレポートをプリンタに出力する
                FL010rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FL010_ヤマト送り状"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FL010_ヤマト送り状")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL010_ヤマト送り状"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FL010_ヤマト送り状"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL010_ヤマト送り状")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click


        MessageBox.Show("FL011")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic


        '---FL011出力処理---
        Try
            Dim FL011rpt As New FL011
            'データ取得
            Dim FL011Ds = Lg.CreateFL011Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FL011Ds.Tables("FL011Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL011rpt.SetDataSource(FL011Ds)
                '出力先プリンタ名を指定
                'FL011rpt.PrintOptions.PrinterName = A4PrinterName
                FL011rpt.PrintOptions.PrinterName = Me.LabelPrinterNameLabel3.Text
                'クリスタルレポートをプリンタに出力する
                FL011rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FL011_作業指示書"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FL011_作業指示書")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL011_作業指示書"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FL011_作業指示書"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL011_作業指示書")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click

        MessageBox.Show("FL012")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic


        '---FL012出力処理---
        Try
            Dim FL012rpt As New FL012
            'データ取得
            Dim FL012Ds = Lg.CreateFL012Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FL012Ds.Tables("FL012Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL012rpt.SetDataSource(FL012Ds)
                '出力先プリンタ名を指定
                'FL012rpt.PrintOptions.PrinterName = A4PrinterName
                FL012rpt.PrintOptions.PrinterName = Me.LabelPrinterNameLabel3.Text
                'クリスタルレポートをプリンタに出力する
                FL012rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FL012_作業指示書（赤）"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FL012_作業指示書（赤）")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL012_作業指示書（赤）"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FL012_作業指示書（赤）"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL012_作業指示書（赤）")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

    End Sub

    Private Sub Button20_Click(sender As Object, e As EventArgs) Handles Button20.Click


        MessageBox.Show("FR018")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic


        '稼働日3日間取得
        Dim fc018 As FC018 = New FC018
        Dim x As Integer = 0
        Dim eigyoD As Integer = 0

        Do Until eigyoD = 2
            eigyoD = fc018.GetEigyoDays(connection, Today, Today.AddDays(x))
            x = x + 1
        Loop

        Dim Date1 As DateTime = DateTime.Today
        Dim Date2 As DateTime = DateTime.Today.AddDays(x - 1)


        '---FR018出力処理---
        Try
            Dim FR018rpt As New FR018
            'データ取得
            Dim FR018Ds = Lg.CreateFR018Dataset(connection, Date1, Date2)
            '出力対象が0件の場合、印刷処理を止める
            If (FR018Ds.Tables("FR018Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR018rpt.SetDataSource(FR018Ds)
                '出力先プリンタ名を指定
                FR018rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR018rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR018_パネル積込リスト"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR018_パネル積込リスト")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR018_パネル積込リスト"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR018_パネル積込リスト"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR018_パネル積込リスト")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor



    End Sub

    Private Sub Button21_Click(sender As Object, e As EventArgs) Handles Button21.Click

        MessageBox.Show("FR019")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic

        '稼働日3日間取得
        Dim fc018 As FC018 = New FC018
        Dim x As Integer = 0
        Dim eigyoD As Integer = 0

        Do Until eigyoD = 2
            eigyoD = fc018.GetEigyoDays(connection, Today, Today.AddDays(x))
            x = x + 1
        Loop

        Dim Date1 As DateTime = DateTime.Today
        Dim Date2 As DateTime = DateTime.Today.AddDays(x - 1)


        '---FR019出力処理---
        Try
            Dim FR019rpt As New FR019
            'データ取得
            Dim FR019Ds = Lg.CreateFR019Dataset(connection, Date1, Date2)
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
                String.Format(Mc.Messages("FI00009"), "FR019_特需用最終積込リスト"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR019_特需用最終積込リスト")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR019_特需用最終積込リスト"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR019_特需用最終積込リスト"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR019_特需用最終積込リスト")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor


    End Sub

    'Private Sub Button22_Click(sender As Object, e As EventArgs) Handles Button22.Click


    '    MessageBox.Show("FR020、FR020sub")


    '    '情報ログ出力
    '    LogCommon.LogInfo("実行ボタンを押下しました。",
    '                      Me.[GetType]().Name)

    '    'ステータスのメッセージ初期化
    '    Me.MessageLabel.Text = String.Empty

    '    'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
    '    Cursor.Current = Cursors.WaitCursor

    '    Dim Lg As FS999_01Logic = New FS999_01Logic

    '    '稼働日3日間取得
    '    Dim fc018 As FC018 = New FC018
    '    Dim x As Integer = 0
    '    Dim eigyoD As Integer = 0

    '    Do Until eigyoD = 2
    '        eigyoD = fc018.GetEigyoDays(connection, Today, Today.AddDays(x))
    '        x = x + 1
    '    Loop

    '    Dim Date1 As DateTime = DateTime.Today
    '    Dim Date2 As DateTime = DateTime.Today.AddDays(x - 1)


    '    '---FR020、FR020sub出力処理---
    '    Try
    '        Dim FR020rpt As New FR020
    '        Dim FR020subrpt As New FR020sub

    '        'データ取得
    '        Dim FR020Ds = Lg.CreateFR020Dataset(connection, Date1, Date2)
    '        Dim FR020subDs = Lg.CreateFR020subDataset(connection)

    '        '出力対象が0件の場合、印刷処理を止める
    '        If (FR020Ds.Tables("FR020Dt").Rows.Count > 0) Then


    '            'サブレポートにデータテーブルを渡す
    '            FR020rpt.OpenSubreport("FR020sub.rpt")
    '            FR020rpt.Subreports(0).SetDataSource(FR020subDs)


    '            'クリスタルレポートのデータソースにデータセット
    '            FR020rpt.SetDataSource(FR020Ds)


    '            '出力先プリンタ名を指定
    '            FR020rpt.PrintOptions.PrinterName = A4PrinterName
    '            'クリスタルレポートをプリンタに出力する
    '            FR020rpt.PrintToPrinter(1, False, 0, 0)
    '        Else
    '            MessageBox.Show(
    '            String.Format(Mc.Messages("FI00009"), "FR020_特需用最終積込リスト"),
    '            "情報",
    '            MessageBoxButtons.OK,
    '            MessageBoxIcon.Information)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR020_特需用最終積込リスト")

    '            'カーソルを通常状態とする
    '            Cursor.Current = Cursors.Default

    '            '戻り値が0件の為、処理を中断する
    '            Exit Sub
    '        End If
    '    Catch ex As Exception
    '        LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR020_特需用最終積込リスト"),
    '                   ex,
    '                   Me.[GetType]().Name)
    '        MessageBox.Show(
    '        String.Format(Mc.Messages("FE00029"), "FR020_特需用最終積込リスト"),
    '        "エラー",
    '        MessageBoxButtons.OK,
    '        MessageBoxIcon.Error)

    '        'メッセージを画面に出力する
    '        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR020_特需用最終積込リスト")

    '        'カーソルを通常状態とする
    '        Cursor.Current = Cursors.Default

    '        'エラーが発生した為、イベント処理を中断する
    '        Exit Sub
    '    End Try

    '    'カーソルを待機状態とする


    'End Sub

    Private Sub Button24_Click(sender As Object, e As EventArgs) Handles Button24.Click

        MessageBox.Show("FR024")


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic

        '稼働日3日間取得
        Dim fc018 As FC018 = New FC018
        Dim x As Integer = 0
        Dim eigyoD As Integer = 0

        Do Until eigyoD = 2
            eigyoD = fc018.GetEigyoDays(connection, Today, Today.AddDays(x))
            x = x + 1
        Loop

        Dim Date1 As DateTime = DateTime.Today
        Dim Date2 As DateTime = DateTime.Today.AddDays(x - 1)

        '---FR024出力処理---
        Try
            Dim FR024rpt As New FR024
            'データ取得
            Dim FR024Ds = Lg.CreateFR024Dataset(connection, Date1, Date2)
            '出力対象が0件の場合、印刷処理を止める
            If (FR024Ds.Tables("FR024Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR024rpt.SetDataSource(FR024Ds)
                '出力先プリンタ名を指定
                FR024rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR024rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR024_配送依頼書"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR024_配送依頼書")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR024_配送依頼書"),
                       ex,
                       Me.[GetType]().Name)
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FR024_配送依頼書"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR024_配送依頼書")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor


    End Sub

    Private Sub Button25_Click(sender As Object, e As EventArgs) Handles Button25.Click


        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        'ステータスのメッセージ初期化
        Me.MessageLabel.Text = String.Empty

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS999_01Logic = New FS999_01Logic


        '稼働日3日間取得
        Dim fc018 As FC018 = New FC018
        Dim x As Integer = 0
        Dim eigyoD As Integer = 0

        Do Until eigyoD = 3
            eigyoD = fc018.GetEigyoDays(connection, Today, Today.AddDays(x))
            x = x + 1
        Loop

        Dim dateBegin As DateTime = DateTime.Today
        Dim dateEnd As DateTime = DateTime.Today.AddDays(x - 1)

        ''---FR019出力処理---
        'Try
        '    Dim FR019rpt As New FR019
        '    'データ取得
        '    Dim FR019Ds = Lg.CreateFR019Dataset(connection, dateBegin, dateEnd)
        '    '出力対象が0件の場合、印刷処理を止める
        '    If (FR019Ds.Tables("FR019Dt").Rows.Count > 0) Then
        '        'クリスタルレポートのデータソースにデータセット
        '        FR019rpt.SetDataSource(FR019Ds)
        '        '出力先プリンタ名を指定
        '        FR019rpt.PrintOptions.PrinterName = A4PrinterName
        '        'クリスタルレポートをプリンタに出力する
        '        FR019rpt.PrintToPrinter(1, False, 0, 0)
        '    Else
        '        MessageBox.Show(
        '        String.Format(Mc.Messages("FI00009"), "FR019_特需用最終積込リスト"),
        '        "情報",
        '        MessageBoxButtons.OK,
        '        MessageBoxIcon.Information)

        '        'メッセージを画面に出力する
        '        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR019_特需用最終積込リスト")

        '        'カーソルを通常状態とする
        '        Cursor.Current = Cursors.Default

        '        '戻り値が0件の為、処理を中断する
        '        Exit Sub
        '    End If
        'Catch ex As Exception
        '    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR019_特需用最終積込リスト"),
        '               ex,
        '               Me.[GetType]().Name)
        '    MessageBox.Show(
        '    String.Format(Mc.Messages("FE00029"), "FR019_特需用最終積込リスト"),
        '    "エラー",
        '    MessageBoxButtons.OK,
        '    MessageBoxIcon.Error)

        '    'メッセージを画面に出力する
        '    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR019_特需用最終積込リスト")

        '    'カーソルを通常状態とする
        '    Cursor.Current = Cursors.Default

        '    'エラーが発生した為、イベント処理を中断する
        '    Exit Sub
        'End Try

        ''カーソルを待機状態とする
        'Cursor.Current = Cursors.WaitCursor


        ''---FR020、FR020sub出力処理---
        'Try
        '    Dim FR020rpt As New FR020
        '    Dim FR020subrpt As New FR020sub

        '    'データ取得
        '    Dim FR020Ds = Lg.CreateFR020Dataset(connection, dateBegin, dateEnd)
        '    Dim FR020subDs = Lg.CreateFR020subDataset(connection)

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
        '        String.Format(Mc.Messages("FI00009"), "FR020_特需用最終積込リスト"),
        '        "情報",
        '        MessageBoxButtons.OK,
        '        MessageBoxIcon.Information)

        '        'メッセージを画面に出力する
        '        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR020_特需用最終積込リスト")

        '        'カーソルを通常状態とする
        '        Cursor.Current = Cursors.Default

        '        '戻り値が0件の為、処理を中断する
        '        Exit Sub
        '    End If
        'Catch ex As Exception
        '    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR020_特需用最終積込リスト"),
        '               ex,
        '               Me.[GetType]().Name)
        '    MessageBox.Show(
        '    String.Format(Mc.Messages("FE00029"), "FR020_特需用最終積込リスト"),
        '    "エラー",
        '    MessageBoxButtons.OK,
        '    MessageBoxIcon.Error)

        '    'メッセージを画面に出力する
        '    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR020_特需用最終積込リスト")

        '    'カーソルを通常状態とする
        '    Cursor.Current = Cursors.Default

        '    'エラーが発生した為、イベント処理を中断する
        '    Exit Sub
        'End Try

        ''カーソルを待機状態とする
        'Cursor.Current = Cursors.WaitCursor




        '---FR025出力処理---
        Try
            Dim FR025rpt As New FR025
            'データ取得
            Dim FR025Ds = Lg.CreateFR025Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FR025Ds.Tables("FR025Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR025rpt.SetDataSource(FR025Ds)
                '出力先プリンタ名を指定
                FR025rpt.PrintOptions.PrinterName = A4PrinterName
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

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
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

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor



        '---FR026出力処理---
        Try
            Dim FR026rpt As New FR026
            'データ取得
            Dim FR026Ds = Lg.CreateFR026Dataset(connection)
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

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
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

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor






    End Sub

End Class
