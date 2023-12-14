Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.IO
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices


Public Class FS035_01Form
#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String
    Dim LabelPrinterName1 As String
    Dim LabelPrinterName2 As String
    Dim LabelPrinterName3 As String
    Dim LabelPrinterName4 As String
    Dim LabelPrinterName5 As String

    'DataGridViewのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "出荷日,出荷先名,個数口"

    '画面内で同じDataSetを使用する
    Dim FS03501Ds As DataSet = New DataSet("FS035_01Ds")

    Dim Mc As MessageCommon = New MessageCommon

    'ログイン情報に紐づくマスタ情報
    Dim masterValue As FS035_01master = New FS035_01master

    '完了文言
    Dim completeMessage As String = String.Empty

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS035_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS035_01"
        '画面名の設定
        Me.Text = "パパネッツ用ラベル発行"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text
        LabelPrinterName1 = Me.LabelPrinterNameLabel1.Text
        LabelPrinterName2 = Me.LabelPrinterNameLabel2.Text
        LabelPrinterName3 = Me.LabelPrinterNameLabel3.Text
        LabelPrinterName4 = Me.LabelPrinterNameLabel4.Text
        LabelPrinterName5 = Me.LabelPrinterNameLabel5.Text

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '初期状態
        'マスターテーブル情報取得
        Dim Lg As FS035_01Logic = New FS035_01Logic
        Try
            masterValue = Lg.SelTerminalId(connection, Me.TerminalIdLabel.Text, Me.KouteiIdLabel.Text)
        Catch ex As Exception
            LogCommon.LogError("マスターテーブル情報検索時にエラーが発生しました。検索処理を中断します。",
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                "マスターテーブル情報検索時にエラーが発生しました。検索処理を中断します。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "マスターテーブル情報検索時にエラーが発生しました。検索処理を中断します。"

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        '---IMEモードを禁止する---
        '配車No.
        Me.HaishaNoTextBox.ImeMode = ImeMode.Disable

        '--工程情報を設定--
        Me.OrderStatusLabel.Text = masterValue.koutei_name
        Me.LocationNoTypeLabel.Text = masterValue.location_no_type
        Me.DrawingFileTypeLabel.Text = masterValue.drawing_file_type
        Me.PrintReportTypeLabel.Text = masterValue.print_report_type
        Me.PrintOrderTypeLabel.Text = masterValue.print_order_type

        '---DataGridViewの設定を変更---
        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
        For i = 0 To DataGridView1.Columns.Count - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i
        'DataGridViewの横幅を自動調整（処理が重くなる要因）
        'Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        '行ヘッダ（左端）を非表示
        Me.DataGridView1.RowHeadersVisible = False
        '行追加・削除・編集不可
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.ReadOnly = True
        '列の幅の変更不可
        Me.DataGridView1.AllowUserToResizeColumns = False
        '行の幅の変更不可
        Me.DataGridView1.AllowUserToResizeRows = False

        '空のデータテーブルを追加
        FS03501Ds.Tables.Add("FS035_01Dt")

        'フォーカスを移動する
        Me.Activate()
        Me.HaishaNoTextBoxPre.Focus()


    End Sub

    ''' <summary>
    ''' 初期化処理（正常終了時に実行）
    ''' </summary>
    Private Sub execRefresh()

        '画面は初期状態に戻す
        Me.HaishaNoTextBox.Text = ""
        Me.HaishaNoTextBoxPre.Text = ""
        Me.HaishaNoTextBoxPre.Focus()
    End Sub

    ''' テキストボックスのフォントサイズ対応
    Private Sub OrderNoTextBoxPre_TextChanged(sender As Object, e As EventArgs) Handles HaishaNoTextBoxPre.TextChanged
        HaishaNoTextBox.Text = HaishaNoTextBoxPre.Text
    End Sub

    ''' <summary>
    ''' 配車NoテキストボックスENTER時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub HaishaNoTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles HaishaNoTextBox.KeyPress
        'エンターキー押下時
        If (e.KeyChar = Chr(13)) Then
            ExecEnterProccess()
        End If
    End Sub

    ''' <summary>
    ''' 配車Noテキストボックステキストチェンジ処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>

    Private Sub HaishaNoTextBox_TextChanged(sender As Object, e As EventArgs) Handles HaishaNoTextBox.TextChanged

        If Me.HaishaNoTextBox.Text.Length = 4 Then
            '入力が4でエンターイベント発生
            LogCommon.LogDebug(Now() + "ExecEnterProccess Start")
            Dim tmpCursor As Cursor
            tmpCursor = Cursor.Current
            Cursor.Current = Cursors.WaitCursor
            Me.ExecEnterProccess()
            Cursor.Current = tmpCursor
            LogCommon.LogDebug(Now() + "ExecEnterProccess End")
        End If

    End Sub

    ''' <summary>
    ''' 詳細明細へ行追加
    ''' </summary>
    ''' <param name="orderNo">製造オーダーNo</param>
    Private Sub SearchAndOutput(ByVal orderNo As String)
        Dim tempDataSet As DataSet = New DataSet("FS035_01Ds")

        '検索処理
        Try
            Dim Lg As FS035_01Logic = New FS035_01Logic
            tempDataSet = Lg.GetOrderNoMeisai(connection, orderNo)
        Catch ex As Exception
            MessageBox.Show(
                "詳細明細検索時にエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "詳細明細検索時にエラーが発生しました。"

            Exit Sub
        End Try

        'DataGridViewに行追加（画面側DataSetに検索結果から行を抽出して追加する）
        '同一のデータテーブル定義AからBへ行を複製する
        FS03501Ds.Tables("FS035_01Dt").Merge(tempDataSet.Tables("FS035_01Dt"))

        Me.DataGridView1.DataSource = FS03501Ds.Tables("FS035_01Dt")

        'フォーカスを一番下に合わせる
        Me.DataGridView1.Focus()
        Me.DataGridView1.CurrentCell = DataGridView1(0, Me.DataGridView1.RowCount - 1)

        Me.HaishaNoTextBoxPre.Text = ""
        Me.HaishaNoTextBoxPre.Focus()

    End Sub

    ''' <summary>
    ''' 配車No入力時処理
    ''' </summary>
    ''' <param></param>
    ''' <returns></returns>
    Private Sub ExecEnterProccess()
        '事前チェック

        'メッセージラベル背景色初期化

        Me.MessageLabel.BackColor = Color.White
        'メッセージラベルクリア
        Me.MessageLabel.Text = String.Empty


        If Not (System.Text.RegularExpressions.Regex.IsMatch(Me.HaishaNoTextBox.Text, "^[a-zA-Z0-9]+$")) Then
            '全角の文字が含まれていた場合
            MessageBox.Show(
                String.Format(Mc.Messages("ZE00021"), "オーダー番号"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00021"), "オーダー番号")

            Exit Sub
        End If

        '入力値ログ出力
        Dim sb As New System.Text.StringBuilder()
        sb.AppendLine("実行されました")
        sb.AppendLine("【入力値】")
        sb.AppendFormat("配車No：{0}", Me.HaishaNoTextBox.Text)
        LogCommon.LogInfo(sb.ToString(),
                          Me.[GetType]().Name)

        If (Me.HaishaNoTextBox.Text.Equals("")) Then
            MessageBox.Show(
                String.Format(Mc.Messages("ZE00001"), "配車No."),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00001"), "配車No.")

            Exit Sub
        End If


        Dim Lg As FS001_01Logic = New FS001_01Logic
        Dim FS035_01Ds As DataSet = New DataSet

        '帳票出力処理実行
        Try
            LogCommon.LogDebug(Now() + "ExecPrintProccess Start")
            If Not (ExecPrintProccess(Me.HaishaNoTextBox.Text)) Then
                '処理途中で異常が発生した場合は処理を中断する
                Exit Sub
            End If
            LogCommon.LogDebug(Now() + "ExecPrintProccess End")
        Catch ex As Exception
            LogCommon.LogError("帳票出力処理でエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
            MessageBox.Show(
                    "帳票出力処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "帳票出力処理でエラーが発生しました。"

            Exit Sub
        End Try

        '詳細明細グリッドの末尾に一行追加
        SearchAndOutput(Me.HaishaNoTextBox.Text)

        '出力完了メッセージ
        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00007"), "FL015_パパネッツ用ラベル")

        'クリア処理
        execRefresh()


    End Sub

    ''' <summary>
    ''' 帳票出力処理処理実行
    ''' </summary>
    ''' <param name="HaishaNoPrm">処理対象の配車No</param>
    ''' <returns>true/false</returns>異常終了時はその時点でfalseを返す
    Private Function ExecPrintProccess(ByVal HaishaNoPrm As String) As Boolean

        Dim Lg As FS035_01Logic = New FS035_01Logic

        '完了文言を初期化
        completeMessage = ""

        'クリスタルレポートオプション:プリンター名用（共通）
        Dim printerOptions As CrystalDecisions.ReportAppServer.Controllers.PrintReportOptions = New CrystalDecisions.ReportAppServer.Controllers.PrintReportOptions

        '---FL015出力処理---
        Dim FL015rpt As New FL015
        Try
            'データ取得
            Dim FL015Ds = Lg.CreateFL015Dataset(connection, HaishaNoPrm)

            '出力対象が0件の場合、印刷処理を止める
            If (FL015Ds.Tables("FL015Dt").Rows.Count > 0) Then

                'クリスタルレポートのデータソースにデータセット
                FL015rpt.SetDataSource(FL015Ds)
                '出力先プリンタ名を指定
                FL015rpt.PrintOptions.PrinterName = LabelPrinterName3
                'printerOptions.PrinterName = LabelPrinterName3
                'クリスタルレポートをプリンタに出力する
                FL015rpt.PrintToPrinter(1, False, 0, 0)
                'FL003rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)

                '完了文言を設定
                completeMessage = "パパネッツ用ラベル"

            Else
                MessageBox.Show(
                    String.Format(Mc.Messages("FE00015")),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FE00015"))
                FL015rpt.Close()
                FL015rpt.Dispose()
                GC.Collect()
                Try
                    'ログにエラーメッセージを出力する
                    LogCommon.LogError("FL015_パパネッツ用ラベル " + String.Format(Mc.Messages("FE00015")) + " (配車No" + HaishaNoPrm + ")",
                                    New Exception(),
                                    Me.[GetType]().Name)
                Catch ex As Exception
                End Try
                Return False
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL015_パパネッツ用ラベル"),
                                ex,
                                Me.[GetType]().Name)

            'エラーが発生した為、イベント処理を中断する
            MessageBox.Show(
                String.Format(Mc.Messages("FE00029"), "FL015_パパネッツ用ラベル"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL015_パパネッツ用ラベル")

            Return False
        Finally
            FL015rpt.Close()
            FL015rpt.Dispose()
            GC.Collect()
        End Try

        '配車番号入力へフォーカス移動
        Me.HaishaNoTextBoxPre.Focus()

        '正常終了時にTrueを返す
        Return True

    End Function

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS035_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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

    Declare Auto Function GetForegroundWindow Lib "user32.dll" () As IntPtr
    Declare Auto Function GetWindowThreadProcessId Lib "user32.dll" (hWnd As IntPtr, lpdwProcessId As Int32) As IntPtr
    Declare Auto Function AttachThreadInput Lib "user32.dll" (idAttach As Int32, idAttachTo As Int32, fAttach As Boolean) As Boolean
    Declare Auto Function SetForegroundWindow Lib "user32.dll" (hWnd As IntPtr) As Boolean
    Declare Auto Function SetWindowPos Lib "user32.dll" (hWnd As IntPtr, hWndInsertAfter As Integer, x As Integer, y As Integer, cx As Integer, cy As Integer, uFlags As Integer) As Boolean
    Declare Auto Function BringWindowToTop Lib "user32.dll" (hWnd As IntPtr) As Boolean
    Declare Auto Function SetFocus Lib "user32.dll" (hWnd As IntPtr) As IntPtr
    Declare Auto Function ShowWindowAsync Lib "user32.dll" (hWnd As IntPtr, nCmdShow As Integer) As Boolean

    <DllImport("user32.dll", EntryPoint:="SystemParametersInfo", SetLastError:=True)>
    Private Shared Function SystemParametersInfoGet(action As UInteger, param As UInteger, ByRef vparam As UInteger, init As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("user32.dll", EntryPoint:="SystemParametersInfo", SetLastError:=True)>
    Private Shared Function SystemParametersInfoSet(action As UInteger, param As UInteger, vparam As UInteger, init As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    Private Const SWP_NOSIZE As Integer = &H1
    Private Const SWP_NOMOVE As Integer = &H2
    Private Const SWP_SHOWWINDOW As Integer = &H40
    Private Const SWP_ASYNCWINDOWPOS As Integer = &H4000
    Private Const HWND_TOP As Integer = 0
    Private Const SW_SHOW As Integer = 5
    Private Const SPI_GETFOREGROUNDLOCKTIMEOUT As UInteger = &H2000
    Private Const SPI_SETFOREGROUNDLOCKTIMEOUT As UInteger = &H2001
    Private Const HWND_TOPMOST As Integer = -1
    Private Const HWND_NOTOPMOST As Integer = -2

    Private Sub ReprintCheckBox_CheckedChanged(sender As Object, e As EventArgs)
        HaishaNoTextBoxPre.Focus()
    End Sub
End Class


