Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports MetroFramework.Forms

Public Class FS024_01Form
#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String

    Dim Mc As MessageCommon = New MessageCommon


    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS024_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS024_01"
        '画面名の設定
        Me.Text = "シンクピッキングリスト印刷"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '---検索条件：生産日の書式設定---
        Me.SeisanDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.SeisanDateTimePicker.CustomFormat = "yyyy/MM/dd"

        '---IMEモードを禁止する---
        '生産日
        Me.SeisanDateTimePicker.ImeMode = ImeMode.Disable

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

        Dim Lg As FS024_01Logic = New FS024_01Logic
        Dim fs024PDFPath As String = ConfigurationManager.AppSettings("FS024_WT_Sink_Picking_Report_PDF_FolderPath")
        Dim PDFfile As New System.Text.StringBuilder()

        'PDFファイル名の生成
        PDFfile.Append(DateTime.Now.ToString("yyyyMMdd_HHmmss") & "_")
        PDFfile.Append("WT_シンクピッキング" & "_")
        PDFfile.Append(Me.SeisanDateTimePicker.Value.ToString("yyyyMMdd"))
        PDFfile.Append(".pdf")
        Dim PDFfileName As String = PDFfile.ToString()

        '---検索処理---
        Try
            Dim FR028rpt As New FR028
            'データ取得
            Dim FR028Ds = Lg.CreateFR028Dataset(connection, Me.SeisanDateTimePicker.Value.ToShortDateString)

            '出力対象が0件の場合、印刷処理を止める
            If (FR028Ds.Tables("FR028Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR028rpt.SetDataSource(FR028Ds)
                '出力先プリンタ名を指定
                FR028rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR028rpt.PrintToPrinter(1, False, 0, 0)

                'PDF出力
                '変数宣言(クリスタルレポート)
                Dim fileOption As CrystalDecisions.Shared.DiskFileDestinationOptions
                fileOption = New CrystalDecisions.Shared.DiskFileDestinationOptions()
                '格納場所定義
                If Strings.Left(fs024PDFPath, 1) <> "\" Then
                    'ファイルパス設定
                    fs024PDFPath = fs024PDFPath & "\"
                End If
                '出力パスとファイル名代入
                fileOption.DiskFileName = System.IO.Path.Combine(fs024PDFPath, PDFfileName)
                If Not System.IO.Directory.Exists(fs024PDFPath) Then
                    System.IO.Directory.CreateDirectory(fs024PDFPath)
                End If
                '出力PDFファイル設定
                Dim optionc As CrystalDecisions.Shared.ExportOptions
                optionc = FR028rpt.ExportOptions
                optionc.ExportDestinationType = CrystalDecisions.Shared.ExportDestinationType.DiskFile
                optionc.ExportFormatType = CrystalDecisions.Shared.ExportFormatType.PortableDocFormat
                optionc.FormatOptions = New CrystalDecisions.Shared.PdfRtfWordFormatOptions()
                optionc.DestinationOptions = fileOption
                FR028rpt.Export()
            Else
                MessageBox.Show(
                String.Format(Mc.Messages("FI00009"), "FR028_シンクピッキングリスト"),
                "情報",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR028_シンクピッキングリスト")

                'エラーが発生した為、イベント処理を中断する
                Exit Sub

            End If

        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR028_シンクピッキングリスト"),
                                    ex,
                                    Me.[GetType]().Name)
            MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), "FR028_シンクピッキングリスト"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR028_シンクピッキングリスト")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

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
    Private Sub FS024_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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