Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.Data.SqlClient

Public Class FS007_01Form
    Dim A4PrinterName As String
    Dim LabelPrinterName1 As String
    Dim LabelPrinterName3 As String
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
    Private Sub FS007_01Form_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS007_01"
        '画面名の設定
        Me.Text = "製造オーダー　ラベル印刷画面（バッチ出力）"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)
        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text
        LabelPrinterName1 = Me.LabelPrinterNameLabel1.Text
        LabelPrinterName3 = Me.LabelPrinterNameLabel3.Text

        'ログイン情報から工程IDを設定
        kouteiId = Me.KouteiIdLabel.Text

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '画面項目の初期化
        Me.FL001Label.Text = 0
        Me.FL003Label.Text = 0
        Me.FR013Label.Text = 0

    End Sub

    ''' <summary>
    ''' 実行ボタン押下時のイベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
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
    ''' 印刷実行処理
    ''' </summary>
    Private Sub ExecPrint()
        '情報ログ出力
        LogCommon.LogInfo("実行ボタンを押下しました。",
                          Me.[GetType]().Name)

        Dim Lg As FS007_01Logic = New FS007_01Logic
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

        '---FL001出力処理---
        '出力対象のオーダーNo（= 参照番号）の行を抽出する
        Dim FL001rpt As New FL001
        Try
            If (oyaOrderNoList.Cast(Of DataRow).Count() > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL001rpt.SetDataSource(Lg.CreateFL001Dataset(connection, oyaOrderNoList, kouteiId, Me.TerminalIdLabel.Text))
                '出力先プリンタ名を指定
                FL001rpt.PrintOptions.PrinterName = LabelPrinterName1
                'クリスタルレポートをプリンタに出力する
                FL001rpt.PrintToPrinter(1, False, 0, 0)
                '完了メッセージ設定
                exportReportName = "出荷ラベル"
            End If
        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), "FL001_出荷ラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL001_出荷ラベル")

            Return

        End Try
        FL001rpt.Close()
        FL001rpt.Dispose()
        GC.Collect()

        '---FL001出力件数表示---
        Me.FL001Label.Text = oyaOrderNoList.Cast(Of DataRow).Count()

        '---FL003出力処理---
        Dim FL003rpt As New FL003

        'FL003は複数同時出力に対応することができないため、一件ずつループする
        For Each koOrderNo As DataRow In koOrderNoList
            Try
                'データ取得
                Dim FL003Ds = Lg.CreateFL003Dataset(connection, koOrderNo.Field(Of String)("order_no"))
                'クリスタルレポートのデータソースにデータセット
                FL003rpt.SetDataSource(FL003Ds)
                '出力先プリンタ名を指定
                FL003rpt.PrintOptions.PrinterName = LabelPrinterName3
                'クリスタルレポートをプリンタに出力する
                FL003rpt.PrintToPrinter(1, False, 0, 0)
            Catch ex As Exception
                'エラーが発生した為、イベント処理を中断する
                MessageBox.Show(
                String.Format(Mc.Messages("FE00029"), "FL003_加工ラベル"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL003_加工ラベル")

                Return
            End Try
        Next

        '---FL003出力件数表示---
        Me.FL003Label.Text = koOrderNoList.Cast(Of DataRow).Count()

        '完了メッセージ設定
        If koOrderNoList.Cast(Of DataRow).Count() > 0 Then
            If String.IsNullOrWhiteSpace(exportReportName) Then
                exportReportName = "加工ラベル"
            Else
                exportReportName += "、加工ラベル"
            End If
        End If
        ''件数分呼び出し
        'FC002_オーダー状況ステータス変更クラスを呼び出す
        Dim fc002 As FC002 = New FC002
        Dim fc002result As String = ""
        For Each dataRow As DataRow In ds.Tables(0).Rows
            Try
                fc002result = fc002.UpdateStatus(connection, Me.TerminalIdLabel.Text, dataRow.Field(Of String)("orderNo"), "20", "20", "0")
            Catch ex As Exception
                LogCommon.LogError("FC002_オーダー状況ステータス変更クラスでエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
                MessageBox.Show(
                        "FC002_オーダー状況ステータス変更クラスでエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "FC002_オーダー状況ステータス変更クラスでエラーが発生しました。"

                Return
            End Try
        Next
        '戻り値が正常以外の場合、処理を中断する
        If (fc002result.Equals("ZE00024")) Then
            MessageBox.Show(
                String.Format("FC002:" & Mc.Messages("ZE00024")),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("FC002:" & Mc.Messages("ZE00024"))

            Return
        ElseIf (Mc.Messages(fc002result).Equals(ConstCommon.ZC00002)) Then
            MessageBox.Show(
                String.Format("FC002_オーダー状況ステータス変更クラス:パラメータ異常です。"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("FC002_オーダー状況ステータス変更クラス:パラメータ異常です。")

            Return
        End If

        '---FR0013出力処理---
        Dim FR013rpt As New FR013
        Dim FR013Ds As DataSet = New DataSet
        Try
            'データ取得
            FR013Ds = Lg.CreateFR013Dataset(connection)
            '出力対象が0件の場合、印刷処理を止める
            If (FR013Ds.Tables("FR013Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR013rpt.SetDataSource(FR013Ds)
                '出力先プリンタ名を指定
                FR013rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR013rpt.PrintToPrinter(1, False, 0, 0)
                '完了メッセージ設定
                If String.IsNullOrWhiteSpace(exportReportName) Then
                    exportReportName = "加工指示書（塗装加工検品）"
                Else
                    exportReportName += "、加工指示書（塗装加工検品）"
                End If
            End If
        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            MessageBox.Show(
                String.Format(Mc.Messages("FE00029"), "FR013_加工指示書（塗装加工検品）"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR013_加工指示書（塗装加工検品）")
            Exit Sub
        End Try

        '---FR013出力件数表示---
        Me.FR013Label.Text = From en In FR013Ds.Tables("FR013Dt").AsEnumerable()
                             Group By sales_order_no = en.Field(Of String)("sales_order_no")
                             Into Group.ToList().Count()
        '件数分呼び出し
        'オーダー状況ステータス変更
        For Each dataRow As DataRow In FR013Ds.Tables("FR013Dt").Rows
            Try
                fc002result = fc002.UpdateStatus(connection, Me.TerminalIdLabel.Text, dataRow.Field(Of String)("orderNo"), "20", "20", "0")
            Catch ex As Exception
                LogCommon.LogError("FC002_オーダー状況ステータス変更クラスでエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
                MessageBox.Show(
                        "FC002_オーダー状況ステータス変更クラスでエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "FC002_オーダー状況ステータス変更クラスでエラーが発生しました。"

                Return
            End Try
        Next

        '戻り値が正常以外の場合、処理を中断する
        If (fc002result.Equals("ZE00024")) Then
            MessageBox.Show(
                String.Format("FC002:" & Mc.Messages("ZE00024")),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("FC002:" & Mc.Messages("ZE00024"))

            Return
        ElseIf (Mc.Messages(fc002result).Equals(ConstCommon.ZC00002)) Then
            MessageBox.Show(
                String.Format("FC002_オーダー状況ステータス変更クラス:パラメータ異常です。"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("FC002_オーダー状況ステータス変更クラス:パラメータ異常です。")

            Return
        End If

        'メッセージを画面に出力する
        If String.IsNullOrWhiteSpace(exportReportName) Then
            Me.MessageLabel.Text = Mc.Messages("FE00015")
        Else
            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00007"), exportReportName)
        End If
    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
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
