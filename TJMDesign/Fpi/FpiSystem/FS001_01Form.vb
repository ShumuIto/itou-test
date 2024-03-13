Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.IO
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Threading.Thread
Imports System.ComponentModel


Public Class FS001_01Form
#Region "固定値、クラス内ローカル関数"
    '通常コネクション
    Dim connection As New SqlClient.SqlConnection
    '印刷用コネクション #12030対応
    Dim connectionPrint As New SqlClient.SqlConnection
    '外部DB用コネクション
    Dim connectionInfoForCamDB As New SqlClient.SqlConnection

    Dim A4PrinterName As String
    Dim LabelPrinterName1 As String
    Dim LabelPrinterName2 As String
    Dim LabelPrinterName3 As String
    Dim LabelPrinterName4 As String
    Dim LabelPrinterName5 As String

    'DataGridViewのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "オーダーNo.,品目コード,品名,仕様寸法,数量,状況,番地"

    '画面内で同じDataSetを使用する
    Dim FS00101Ds As DataSet = New DataSet("FS001_01Ds")

    'メッセージファイル
    Dim Mc As MessageCommon = New MessageCommon

    'FL003 マルナカボーリングCSVパス
    Dim marunakaCSVPath1 As String = ""
    Dim marunakaCSVPath2 As String = ""

    'CCBバッチパス
    Dim CCBBatchPath As String = ""
    'CCBバッチ アクセス実行待機秒数
    Dim CCBBatchWait As Integer = 0

    '図面待機秒数
    Dim ZumenWait As Integer = 0
    '図面PDFフォルダパス（標準ST）
    Dim ZumenPDFPathST As String = ""
    '図面PDFフォルダパス（特注EK）
    Dim ZumenPDFPathEK As String = ""
    '図面PDFフォルダパス（DEF）
    Dim ZumenPDFPathDEF As String = ""

    '図面PDFフォルダパス配列
    Dim zumenPDFPath() As String = {"", "", ""}

    'FormActivate時にバッチ実行を行うか否か
    Dim FormActivateBat As Boolean = False

    'ログイン情報に紐づくマスタ情報
    Dim masterValue As FS001_01master = New FS001_01master

    '完了文言
    Dim completeMessage As String = String.Empty

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

    '非同期実行用 #12030対応
    Dim fs001hidokiFlag As Boolean      '非同期実行フラグ
    Dim ordernosu As Integer            'オーダーNoの処理番号
    Dim ordernoinfo(-1) As Ordnoinfo    '非同期処理の情報管理クラス
    Dim process_num As Integer          '処理数

    'スレッドタイマ #12030対応
    Private mtimer As System.Threading.Timer

    'マルチスレッド処理管理フラグ #12030対応
    Dim threadFlg As Boolean = False

    'MessageLabelに関する変数 #12030対応
    Dim processed_Orderno As String = String.Empty
    Dim others_Orderno As String = String.Empty
    'MessageLabelに表示する処理済 or その他エラー定数
    ' ↓ 指摘(2022.11.14分)の対応 「処理済みのオーダー」欄は廃止、「エラーがあったオーダー」欄に統合する
    Dim processed_Msg As String = "エラーがあったオーダー："
    Dim others_Msg As String = ""
    'Dim processed_Msg As String = "処理済みのオーダー　　　　　："
    'Dim others_Msg As String = "その他エラーがあったオーダー："
    ' ↑ 指摘(2022.11.14分)の対応
    Dim msg_Byte As Integer = 164


#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS001_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS001_01"
        '画面名の設定
        Me.Text = "製造オーダー　処理画面（バーコード入力）"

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
        connectionInfoForCamDB = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfoForCAMDatabase").ConnectionString)
        '#12030対応 
        connectionPrint = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '【App.Config】からマルナカボーリングCSVフォルダパスを取得する。
        marunakaCSVPath1 = ConfigurationManager.AppSettings("FL003_01_CSV_FolderPass1")
        marunakaCSVPath2 = ConfigurationManager.AppSettings("FL003_01_CSV_FolderPass2")

        '【App.Config】からCCBバッチファイルパスを取得する。
        CCBBatchPath = ConfigurationManager.AppSettings("FS001_CCB_FolderPass")
        'FS001 CCBバッチ アクセス実行待機秒数 x 1000
        CCBBatchWait = ConfigurationManager.AppSettings("FS001_CCB_Wait") * 1000

        '【App.Config】から図面PDFフォルダパスを取得する。
        'FS001 図面待機秒数 x 1000
        ZumenWait = ConfigurationManager.AppSettings("Zumen_Wait") * 1000
        'FS001 図面PDFフォルダパス（標準）
        zumenPDFPath(0) = ConfigurationManager.AppSettings("Zumen_PDF_FolderPass_ST")
        'FS001 図面PDFフォルダパス（特注）
        zumenPDFPath(1) = ConfigurationManager.AppSettings("Zumen_PDF_FolderPass_EK")
        'FS001 図面PDFフォルダパス（KZU）
        zumenPDFPath(2) = ConfigurationManager.AppSettings("Zumen_PDF_FolderPass_KZU")

        'FormActivate時にバッチ実行を行うか否か
        Dim FormActivateBatStr = ConfigurationManager.AppSettings("FormActivate_BAT")
        FormActivateBat = (Strings.UCase(FormActivateBatStr) = "YES")


        '初期状態
        'マスターテーブル情報取得
        Dim Lg As FS001_01Logic = New FS001_01Logic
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

        '扉台車番号・扉台車番号ラベル・一時置場手動採番・一時置場手動採番ラベルの表示切り替え
        If Not (masterValue.location_no_type.Equals("4")) Then
            Me.DNoTextBox.Visible = False
            Me.DNoTextBoxLabel.Visible = False
        End If
        If Not (masterValue.location_no_type.Equals("5")) Then
            Me.LocationNoTextBox.Visible = False
            Me.LocationNoTextBoxLabel.Visible = False
        End If

        '非同期のフラグを判定  #12030対応
        '扉台車番号・扉台車番号ラベル・一時置場手動採番・一時置場手動採番ラベルの表示切り替え
        If masterValue.Fs001_hidoki_flag.Equals("True") Then
            fs001hidokiFlag = True
            Me.DNoTextBox.Visible = False
            Me.DNoTextBoxLabel.Visible = False
            Me.LocationNoTextBox.Visible = False
            Me.LocationNoTextBoxLabel.Visible = False

            '処理結果更新欄の作成
            Me.MessageLabel.Text = processed_Msg & vbCrLf & others_Msg
        Else
            fs001hidokiFlag = False
        End If

        '非同期用の変数初期化 #12030対応
        ordernosu = -1
        process_num = -1

        '---入力桁数制限---
        '扉台車番号　2文字
        Me.DNoTextBox.MaxLength = 2
        '扉台車番号　2文字
        Me.LocationNoTextBox.MaxLength = 5

        '---IMEモードを禁止する---
        'オーダーNo.
        Me.OrderNoTextBox.ImeMode = ImeMode.Disable
        '扉台車番号
        Me.DNoTextBox.ImeMode = ImeMode.Disable
        '一時置場手動採番
        Me.LocationNoTextBox.ImeMode = ImeMode.Disable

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
        FS00101Ds.Tables.Add("FS001_01Dt")

        '本日の処理数 編集不可
        Me.TranCountTextBox.ReadOnly = True

        '工程が「品揃・別梱」の場合、
        If Me.KouteiIdLabel.Text = "00028" Then
            Me.OrderStatusLabel.BackColor = Color.LemonChiffon
        Else
            Me.OrderStatusLabel.BackColor = Color.White
        End If

        Try
            '本日の処理数セット
            Dim FS0010101Ds As DataSet = Lg.GetTranCount(connection, Me.TerminalIdLabel.Text, masterValue.order_status, masterValue.count_reset_time)
            Me.TranCountTextBox.Text = DistinctTransactionLog(FS0010101Ds.Tables(0), "key_value").Rows.Count
        Catch ex As Exception
            Throw ex
        End Try

        'フォーカスを移動する
        Me.Activate()
        Me.OrderNoTextBoxPre.Focus()

        'マルチスレッドによりコネクションの整合性を保つため、コネクションを開いておく #12030対応 
        connection.Open()
        connectionPrint.Open()
        connectionInfoForCamDB.Open()




    End Sub

    ''' <summary>
    ''' 初期化処理（正常終了時に実行）
    ''' </summary>
    Private Sub execRefresh()
        'FPIメニューをアクティブにする
        ForceActiveWindow()

        '画面は初期状態に戻す
        '※扉台車番号はクリアしない
        Me.LocationNoTextBox.Text = ""
        Me.OrderNoTextBox.Text = ""
        Me.OrderNoTextBoxPre.Text = ""
        Me.OrderNoTextBoxPre.Focus()
    End Sub

    ''' テキストボックスのフォントサイズ対応
    ''' #12636対応 2023/11/17 田尻　文字数制限の追記
    Private Sub OrderNoTextBoxPre_TextChanged(sender As Object, e As EventArgs) Handles OrderNoTextBoxPre.TextChanged
        If (Me.OrderNoTextBoxPre.Text.Length = 10) Or (Me.OrderNoTextBoxPre.Text.Length = 6 And Me.KouteiIdLabel.Text = "00028" And Me.ReprintCheckBox.Checked = False) Then
            OrderNoTextBox.Text = OrderNoTextBoxPre.Text
        End If
    End Sub

    ''' <summary>
    ''' オーダーNoテキストボックスENTER時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub OrderNoTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles OrderNoTextBox.KeyPress
        'エンターキー押下時
        If (e.KeyChar = Chr(13)) Then
            '#12030対応
            'オーダーNoテキストボックステキストチェンジ処理を呼び出す
            Call OrderNoTextBox_TextChanged(OrderNoTextBox, e)
            'ExecEnterProccess()
        End If
    End Sub

    ''' <summary>
    ''' オーダーNoテキストボックステキストチェンジ処理 #12030対応
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>

    Private Sub OrderNoTextBox_TextChanged(sender As Object, e As EventArgs) Handles OrderNoTextBox.TextChanged

        Dim ordnoinfo As Ordnoinfo = New Ordnoinfo()
        Dim Add_Result As Boolean = False

        If Me.fs001hidokiFlag Then

            '工程が「品揃・別梱」で、再印刷で無い場合、入力6桁で処理する
            If Me.KouteiIdLabel.Text = "00028" And Me.ReprintCheckBox.Checked = False Then
                If Me.OrderNoTextBox.Text.Length = 6 Then
                    '入力文字数が6の場合、エンターイベント発生
                    '印刷用情報退避処理
                    ordnoinfo.SetOrdnoinfo(Me.OrderNoTextBox.Text, "1", Me.ReprintCheckBox.Checked)
                    'オーダーNoの処理番号をカウントアップ
                    ordernosu = ordernosu + 1 '0,1,2,,,
                    ReDim Preserve ordernoinfo(ordernosu)
                    '非同期処理の情報管理クラスにセット
                    ordernoinfo(ordernosu) = ordnoinfo
                    '初期化処理
                    execRefresh()
                End If
            Else
                If Me.OrderNoTextBox.Text.Length = 10 Then
                    '入力文字数が10の場合、エンターイベント発生

                    '印刷用情報退避処理
                    ordnoinfo.SetOrdnoinfo(Me.OrderNoTextBox.Text, "2", Me.ReprintCheckBox.Checked)
                    'オーダーNoの処理番号をカウントアップ
                    ordernosu = ordernosu + 1 '0,1,2,,,
                    ReDim Preserve ordernoinfo(ordernosu)
                    '非同期処理の情報管理クラスにセット
                    ordernoinfo(ordernosu) = ordnoinfo
                    '初期化処理
                    execRefresh()
                End If
            End If
        Else
            '工程が「品揃・別梱」で、再印刷で無い場合、入力6桁で処理する
            If Me.KouteiIdLabel.Text = "00028" And Me.ReprintCheckBox.Checked = False Then
                If Me.OrderNoTextBox.Text.Length = 6 Then
                    '入力が６でエンターイベント発生
                    LogCommon.LogDebug(Now() + "ExecEnterProccess Start")
                    'カーソルを待機状態とする
                    Dim tmpCursor As Cursor
                    tmpCursor = Cursor.Current
                    Cursor.Current = Cursors.WaitCursor
                    'チェック処理 & 印刷処理
                    Me.ExecEnterProccessShinazoroe()
                    'カーソルを通常状態とする
                    Cursor.Current = tmpCursor
                    LogCommon.LogDebug(Now() + "ExecEnterProccess End")
                End If
            Else
                If Me.OrderNoTextBox.Text.Length = 10 Then
                    'カーソルを待機状態とする
                    Dim tmpCursor As Cursor
                    tmpCursor = Cursor.Current
                    Cursor.Current = Cursors.WaitCursor
                    '入力が１０の場合エンターイベント発生
                    LogCommon.LogDebug(Now() + "ExecEnterProccess Start")
                    'チェック処理 & 印刷処理
                    Me.ExecEnterProccess()
                    'カーソルを通常状態とする
                    Cursor.Current = tmpCursor
                    LogCommon.LogDebug(Now() + "ExecEnterProccess End")
                End If
            End If

        End If
    End Sub

    ''' <summary>
    ''' 詳細明細へ行追加
    ''' </summary>
    ''' <param name="orderNo">製造オーダーNo</param>
    ''' <param name="msg_Display">メッセージの表示管理フラグ</param>
    'Private Sub SearchAndOutput(ByVal orderNo As String) '#12030対応
    Private Sub SearchAndOutput(ByVal orderNo As String, ByVal msg_Display As Boolean)
        Dim tempDataSet As DataSet = New DataSet("FS001_01Ds")
        Dim Lg As FS001_01Logic = New FS001_01Logic

        '呼び出しスレッドとスレッドIDが異なる場合  #12030対応
        If Me.MessageLabel.InvokeRequired Then
            Invoke(New SearchAndOutputDelegate(AddressOf SearchAndOutput),
                   New Object() {orderNo, msg_Display})
        Else
            '検索処理
            Try
                tempDataSet = Lg.GetOrderNoMeisai(connection, orderNo)
            Catch ex As Exception
                If msg_Display Then
                    MessageBox.Show(
                    "詳細明細検索時にエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "詳細明細検索時にエラーが発生しました。"
                Else
                    'メッセージボックスは表示しない
                End If

                Exit Sub
            End Try

            'DataGridViewに行追加（画面側DataSetに検索結果から行を抽出して追加する）
            '同一のデータテーブル定義AからBへ行を複製する
            FS00101Ds.Tables("FS001_01Dt").Merge(tempDataSet.Tables("FS001_01Dt"))

            Me.DataGridView1.DataSource = FS00101Ds.Tables("FS001_01Dt")

            'フォーカスを一番下に合わせる
            ' Me.DataGridView1.Focus() '#12030対応
            Me.DataGridView1.CurrentCell = DataGridView1(0, Me.DataGridView1.RowCount - 1)

            'Me.OrderNoTextBoxPre.Text = "" '#12030対応
            'Me.OrderNoTextBoxPre.Focus() '#12030対応
        End If
    End Sub

    '詳細明細へ行追加 デリゲート宣言 #12030対応
    Private Delegate Sub SearchAndOutputDelegate(ByVal orderno As String, ByVal error_flg As Boolean)

    ''' <summary>
    ''' オーダー番号入力時処理（工程：品揃・別梱）
    ''' </summary>
    ''' <param></param>
    ''' <returns></returns>
    Private Sub ExecEnterProccessShinazoroe()
        '事前チェック

        If Not (System.Text.RegularExpressions.Regex.IsMatch(Me.OrderNoTextBox.Text, "^[a-zA-Z0-9]+$")) Then
            '全角の文字が含まれていた場合
            MessageBox.Show(
                String.Format(Mc.Messages("ZE00021"), "オーダー番号(" & Me.OrderNoTextBox.Text & ")"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00021"), "オーダー番号(" & Me.OrderNoTextBox.Text & ")")

            Exit Sub
        End If

        '入力値ログ出力
        Dim sb As New System.Text.StringBuilder()
        sb.AppendLine("実行されました")
        sb.AppendLine("【入力値】")
        sb.AppendFormat("オーダーNo：{0}", Me.OrderNoTextBox.Text)
        LogCommon.LogInfo(sb.ToString(),
                          Me.[GetType]().Name)

        If (masterValue.location_no_type.Equals("4")) Then
            If Me.DNoTextBox.Text.Equals("") Then
                MessageBox.Show(
                    String.Format(Mc.Messages("FI00002")),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00002"))

                Exit Sub
            ElseIf (Me.OrderNoTextBox.Text.Equals("")) Then
                MessageBox.Show(
                    String.Format(Mc.Messages("ZE00001"), "製造オーダNo."),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00001"), "製造オーダNo.")

                Exit Sub
            End If
        ElseIf (masterValue.location_no_type.Equals("5")) Then
            If Me.LocationNoTextBox.Text.Equals("") Then
                MessageBox.Show(
                    String.Format(Mc.Messages("FI00003")),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00003"))

                Exit Sub
            ElseIf (Me.OrderNoTextBox.Text.Equals("")) Then
                MessageBox.Show(
                    String.Format(Mc.Messages("ZE00001"), "製造オーダNo."),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00001"), "製造オーダNo.")

                Exit Sub
            End If
        Else
            If (Me.OrderNoTextBox.Text.Equals("")) Then
                MessageBox.Show(
                    String.Format(Mc.Messages("ZE00001"), "製造オーダNo."),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00001"), "製造オーダNo.")

                Exit Sub
            End If
        End If

        Dim Lg As FS001_01Logic = New FS001_01Logic
        Dim FS001_01Ds As DataSet = New DataSet
        Dim orderNoList As EnumerableRowCollection

        '対象のorder_no取得
        'FS001_01Ds = Lg.GetOrderNosShinazoroe(connection, Me.OrderNoTextBox.Text)
        FS001_01Ds = Lg.GetOrderNosShinazoroe(connectionPrint, Me.OrderNoTextBox.Text) '#12030対応
        If FS001_01Ds.Tables(0).Rows.Count > 0 Then


            orderNoList = From en In FS001_01Ds.Tables(0).AsEnumerable()
                          Select en

            'オーダー番号を1件づつ処理する
            For Each orderNoLoop As System.Data.DataRow In orderNoList
                ''execEnterProcessSub(orderNoLoop("order_no"), Lg) '#12030
                Dim err_flg As Boolean = ExecEnterProcess(orderNoLoop("order_no"), Lg)
                '処理結果を追記 #12030対応
                If err_flg Then
                    '詳細明細グリッドビューに追加
                    SearchAndOutput(orderNoLoop("order_no"), True)
                Else
                    '詳細明細グリッドビューには追加しない
                End If

            Next

        End If

        'クリア処理
        execRefresh()

    End Sub

    ''' <summary>
    ''' オーダー番号入力時処理
    ''' </summary>
    ''' <param></param>
    ''' <returns></returns>
    Private Sub ExecEnterProccess()
        '事前チェック

        'メッセージラベル背景色初期化

        Me.MessageLabel.BackColor = Color.White
        'メッセージラベルクリア
        Me.MessageLabel.Text = String.Empty


        If Not (System.Text.RegularExpressions.Regex.IsMatch(Me.OrderNoTextBox.Text, "^[a-zA-Z0-9]+$")) Then
            '全角の文字が含まれていた場合
            MessageBox.Show(
            String.Format(Mc.Messages("ZE00021"), "オーダー番号(" & Me.OrderNoTextBox.Text & ")"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00021"), "オーダー番号(" & Me.OrderNoTextBox.Text & ")")

            Exit Sub
        End If



        '入力値ログ出力
        Dim sb As New System.Text.StringBuilder()
        sb.AppendLine("実行されました")
        sb.AppendLine("【入力値】")
        sb.AppendFormat("オーダーNo：{0}", Me.OrderNoTextBox.Text)
        LogCommon.LogInfo(sb.ToString(),
                          Me.[GetType]().Name)

        If (masterValue.location_no_type.Equals("4")) Then
            If Me.DNoTextBox.Text.Equals("") Then
                MessageBox.Show(
                    String.Format(Mc.Messages("FI00002")),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00002"))

                Exit Sub
            ElseIf (Me.OrderNoTextBox.Text.Equals("")) Then
                MessageBox.Show(
                    String.Format(Mc.Messages("ZE00001"), "製造オーダNo."),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00001"), "製造オーダNo.")

                Exit Sub
            End If
        ElseIf (masterValue.location_no_type.Equals("5")) Then
            If Me.LocationNoTextBox.Text.Equals("") Then
                MessageBox.Show(
                    String.Format(Mc.Messages("FI00003")),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00003"))

                Exit Sub
            ElseIf (Me.OrderNoTextBox.Text.Equals("")) Then
                MessageBox.Show(
                    String.Format(Mc.Messages("ZE00001"), "製造オーダNo."),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00001"), "製造オーダNo.")

                Exit Sub
            End If
        Else
            If (Me.OrderNoTextBox.Text.Equals("")) Then
                MessageBox.Show(
                    String.Format(Mc.Messages("ZE00001"), "製造オーダNo."),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00001"), "製造オーダNo.")

                Exit Sub
            End If
        End If

        Dim Lg As FS001_01Logic = New FS001_01Logic
        Dim LoopFlg As Boolean = False
        Dim FS001_01Ds As DataSet = New DataSet
        Dim orderNoList As EnumerableRowCollection
        '1.入力されたオーダー番号が'E'で始まらない
        '2.入力されたオーダー番号の末尾が'9999'
        If Not Me.OrderNoTextBox.Text.StartsWith("E") And Me.OrderNoTextBox.Text.EndsWith("9999") Then
            '対象のorder_no取得
            'FS001_01Ds = Lg.GetOrderNos(connection, Me.OrderNoTextBox.Text)
            FS001_01Ds = Lg.GetOrderNos(connectionPrint, Me.OrderNoTextBox.Text) '#12030対応
            LoopFlg = True
        Else
            LoopFlg = False
        End If

        If LoopFlg Then
            'データソースより取得した項目「order_no」をリストに格納する
            orderNoList = From order_no In FS001_01Ds.Tables(0).AsEnumerable()
                          Select order_no
            'オーダー番号を1件づつ処理する
            For Each orderNoLoop As System.Data.DataRow In orderNoList
                '#12030対応
                'ExecEnterProcessSub(orderNoLoop("order_no"), Lg)
                Dim err_flg As Boolean = ExecEnterProcess(orderNoLoop("order_no"), Lg)
                '処理結果を追記
                If err_flg Then
                    '詳細明細グリッドビューに追加
                    SearchAndOutput(orderNoLoop("order_no"), True)
                Else
                    '詳細明細グリッドビューには追加しない
                End If
            Next
        Else
            '画面入力されたオーダー番号を処理する
            LogCommon.LogDebug(Now() + "execEnterProcessSub Start")
            '#12030対応
            'ExecEnterProcessSub(Me.OrderNoTextBox.Text, Lg)
            Dim err_flg As Boolean = ExecEnterProcess(Me.OrderNoTextBox.Text, Lg)
            '処理結果を追記
            If err_flg Then
                '詳細明細グリッドビューに追加
                SearchAndOutput(Me.OrderNoTextBox.Text, True)
            Else
                '詳細明細グリッドビューには追加しない
            End If
            LogCommon.LogDebug(Now() + "execEnterProcessSub End")
        End If
        'クリア処理
        execRefresh()

    End Sub

    ''' <summary>
    ''' 指定されたオーダーNoについて処理を行う(元はexecEnterProcess内に記述されていた)同期処理内
    ''' </summary>
    ''' <param name="orderNoPrm">処理対象のオーダーNo</param>
    ''' <param name="Lg"></param>
    ''' <returns>true/false</returns>異常終了時はその時点でfalseを返す #12030対応
    Private Function ExecEnterProcess(ByVal orderNoPrm As String, ByVal Lg As FS001_01Logic) As Boolean
        '【メイン処理】
        'オーダーNo存在チェック
        Dim orderNoInfo As FS001_01Inputs = Lg.GetOrderNoInfo(connectionPrint, orderNoPrm)
        If (orderNoInfo.order_no Is Nothing) Then
            MessageBox.Show(
                String.Format(Mc.Messages("FI00004")),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00004"))

            'エラーありでFalseを返す
            Return False
        End If

        'オーダー状況を比較
        If (masterValue.order_status <= orderNoInfo.order_status) Then
            If (Me.ReprintCheckBox.CheckState = 0) Then
                'FE00001：｛「既に処理済みのオーダーNoです。｝のメッセージを表示する
                'MessageBox.Show(
                '    String.Format(Mc.Messages("FE00001")),
                '    "",
                '    MessageBoxButtons.OK,
                '    MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(String.Format(Mc.Messages("FE00001")))
                'メッセージの背景色を変更
                Me.MessageLabel.BackColor = Color.LightPink

                '入力オーダー番号クリア #12030対応
                'Me.OrderNoTextBoxPre.Text = ""

                'エラーありでFalseを返す
                Return False
            ElseIf (Me.ReprintCheckBox.CheckState = 1) Then
                '共通処理は実行せず、再印刷実行
                '帳票出力処理
                Try
                    If Not (ExecPrintProccess(orderNoPrm, False)) Then
                        '処理途中で異常が発生した場合は処理を中断する
                        'エラーありでFalseを返す
                        Return False
                    End If

                    '再出力時も詳細表示する　 #12030対応
                    'SearchAndOutput(orderNoPrm)
                Catch ex As Exception
                    LogCommon.LogError(orderNoPrm & "の帳票出力処理でエラーが発生しました。",
                               ex,
                               Me.[GetType]().Name)
                    MessageBox.Show(
                        orderNoPrm & "の帳票出力処理でエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(orderNoPrm & "の帳票出力処理でエラーが発生しました。")

                    'エラーありでFalseを返す
                    Return False
                End Try

            End If
        Else
            If (Me.ReprintCheckBox.CheckState = 0) Then
                '共通処理（実行中に帳票出力処理）
                LogCommon.LogDebug(Now() + "ExecCommonProccess Start")

                If Not (ExecCommonProccess(orderNoPrm)) Then
                    '処理途中で異常が発生した場合は処理を中断する
                    'エラーありでFalseを返す
                    Return False
                End If
                LogCommon.LogDebug(Now() + "ExecCommonProccess End")

                '詳細明細グリッドの末尾に一行追加　 #12030対応
                ''SearchAndOutput(Me.OrderNoTextBox.Text)
                'SearchAndOutput(orderNoPrm)

                'CCBバッチ処理
                '工程マスタ.door_sign_f=trueの場合
                If masterValue.door_sign_flag Then

                    'バッチファイルパスが存在する
                    If CCBBatchPath <> "" And System.IO.File.Exists(CCBBatchPath) Then
                        'バッチを実行するか否か、SQL文の結果で判断する
                        If Lg.GetCCBbatexInfo(connectionPrint, orderNoPrm, Me.TerminalIdLabel.Text) Then
                            Dim ccbBatInfo As ProcessStartInfo = New ProcessStartInfo()
                            ccbBatInfo.FileName = CCBBatchPath
                            ccbBatInfo.Arguments = orderNoInfo.sales_order_no
                            'バッチファイルを実行する。
                            System.Diagnostics.Process.Start(ccbBatInfo)
                            '指定秒数 停止する(ミリ秒単位にしてSleep実行)
                            System.Threading.Thread.Sleep(CCBBatchWait)
                        End If
                    End If
                End If


            ElseIf (Me.ReprintCheckBox.CheckState = 1) Then
                'FE00002：｛「未処理の製造オーダーNoです。｝のメッセージを表示する
                MessageBox.Show(
                    String.Format(Mc.Messages("FE00002")),
                    "",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(String.Format(Mc.Messages("FE00002")))

                'エラーありでFalseを返す
                Return False
            End If

        End If

        '完了文言を表示
        If (completeMessage.Equals("")) Then
            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("ZI00019"), orderNoPrm & "の処理")

        Else
            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FI00007"), completeMessage & "(" & orderNoPrm & ")")
        End If

        orderNoInfo = Nothing

        '---本日の処理数表示---
        Dim FS0010101Ds As DataSet = Lg.GetTranCount(connectionPrint, Me.TerminalIdLabel.Text, masterValue.order_status, masterValue.count_reset_time)
        SetShoriNum(DistinctTransactionLog(FS0010101Ds.Tables(0), "key_value").Rows.Count)
        'Me.TranCountTextBox.Text = FS0010101Ds.Tables(0).Rows.Count

        '正常終了時にTrueを返す
        Return True
    End Function

    ''' <summary>
    ''' 共通処理実行 同期処理内 
    ''' </summary>
    ''' <param name="orderNoPrm">処理対象のオーダーNo</param>
    ''' <returns>true/false</returns>異常終了時はその時点でfalseを返す #12030対応
    Private Function ExecCommonProccess(ByVal orderNoPrm As String) As Boolean
        Dim tmpDNo As String

        '工程マスタ.一時置場採番=4の場合
        If (masterValue.location_no_type.Equals("4")) Then
            If (System.Text.RegularExpressions.Regex.IsMatch(Me.DNoTextBox.Text, "[^0-9]")) Then
                '0~9以外の文字が含まれていた場合
                MessageBox.Show(
                    String.Format(Mc.Messages("FE00024")),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FE00024"))

            Else
                If (Integer.Parse(Me.DNoTextBox.Text) >= 1 And Integer.Parse(Me.DNoTextBox.Text) <= 99) Then
                    '1～99の数値である場合、D00の書式とする
                    tmpDNo = "D" & Strings.Right("0" & Me.DNoTextBox.Text, 2)
                Else
                    MessageBox.Show(
                        String.Format(Mc.Messages("FE00024")),
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00024"))

                    Return False
                End If
            End If
        End If
        '工程マスタ.一時置場採番=5の場合
        If (masterValue.location_no_type.Equals("5")) Then
            If Not (System.Text.RegularExpressions.Regex.IsMatch(Me.LocationNoTextBox.Text, "^[a-zA-Z0-9!-/:-@¥[-`{-~]+$")) Then
                '0~9以外の文字が含まれていた場合
                MessageBox.Show(
                    String.Format(Mc.Messages("ZE00021"), "一時置場手動採番"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00021"), "一時置場手動採番")

                Return False
            End If
        End If

        '【共通処理呼び出し】
        '工程マスタ.図面ファイル起動が0の場合は処理なし
        If (masterValue.drawing_file_type = 0) Then
            '処理なし
        Else
            'FC009_図面ファイル起動クラスを呼び出す
            Dim fc009 As FC009 = New FC009
            Dim fc009result As String = ""
            Try

                Dim tmpCursor As Cursor
                tmpCursor = Cursor.Current

                '#12030対応 2022.11.18
                Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
                fc009result = fc009.ZumenKidou(tempConnection, orderNoPrm, masterValue.drawing_file_type, zumenPDFPath)
                'fc009result = fc009.ZumenKidou(connectionPrint, orderNoPrm, masterValue.Drawing_file_type, zumenPDFPath)

                'app.config指定秒数を待機する
                Cursor.Current = Cursors.WaitCursor
                System.Threading.Thread.Sleep(ZumenWait)
                Cursor.Current = tmpCursor
                'FPIメニューをアクティブにする
                ForceActiveWindow()

            Catch ex As Exception
                LogCommon.LogError("FC009_図面ファイル起動クラスでエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
                MessageBox.Show(
                    "FC009_図面ファイル起動クラスでエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "FC009_図面ファイル起動クラスでエラーが発生しました。"

                Return False
            End Try
            '戻り値が正常以外の場合、処理を中断する
            If (Mc.Messages(fc009result).Equals(ConstCommon.ZC00002)) Then
                MessageBox.Show(
                    String.Format(Mc.Messages("FE00011"), "工程マスタ", "図面ファイル起動", "[工程ID=" & Me.KouteiIdLabel.Text & "]"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FE00011"), "工程マスタ", "図面ファイル起動", "[工程ID=" & Me.KouteiIdLabel.Text & "]")

                Return False
            End If
        End If

        'FC002_オーダー状況ステータス変更クラスを呼び出す
        Dim fc002 As FC002 = New FC002
        Dim fc002result As String = "ZC00001"
        Try
            'WT工程かつオーダーがキャビネット部門の場合ステータスの更新はしない
            Dim logic As FS001_01Logic = New FS001_01Logic
            Dim wtOyaOrderNoInfo As FS001_01InputsOya = New FS001_01InputsOya
            wtOyaOrderNoInfo = logic.GetOyaOrderNoInfo(connection, orderNoPrm)
            If Not (wtOyaOrderNoInfo.oya_bumon_code = "0014" And Me.OrderStatusLabel.Text.Substring(0, 2) = "WT") Then
                LogCommon.LogDebug(Now() + "fc002.UpdateStatus Start")
                '#12030対応
                Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
                fc002result = fc002.UpdateStatus(tempConnection, Me.TerminalIdLabel.Text, orderNoPrm, masterValue.order_status, masterValue.oya_order_status, masterValue.print_order_type, True)
                LogCommon.LogDebug(Now() + "fc002.UpdateStatus End")
            Else
                'WT仕上げ張り工程かつオーダーがキャビネット部門の場合は親ステータスの更新はしない(子オーダーのみ更新)
                If wtOyaOrderNoInfo.oya_bumon_code = "0014" And Me.KouteiIdLabel.Text = "00036" Then
                    LogCommon.LogDebug(Now() + "fc002.UpdateStatus Start")
                    '#12030対応
                    Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
                    fc002result = fc002.UpdateStatus(tempConnection, Me.TerminalIdLabel.Text, orderNoPrm, masterValue.order_status, "15", masterValue.print_order_type, True)
                    LogCommon.LogDebug(Now() + "fc002.UpdateStatus End")
                End If
            End If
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

            Return False
        End Try

        '戻り値が正常以外の場合、処理を中断する
        If (fc002result.Equals("ZE00024")) Then
            MessageBox.Show(
                    String.Format("FC002:" & Mc.Messages("ZE00024")),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("FC002:" & Mc.Messages("ZE00024"))

            Return False
        ElseIf (Mc.Messages(fc002result).Equals(ConstCommon.ZC00002)) Then
            MessageBox.Show(
                    String.Format("FC002_オーダー状況ステータス変更クラス:パラメータ異常です。"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("FC002_オーダー状況ステータス変更クラス:パラメータ異常です。")

            Return False
        End If

        '工程マスタ.出力帳票=6（扉引出ピッキングリスト（ASM用）の時で再印刷でない時
        If masterValue.print_report_type = 6 And Me.ReprintCheckBox.Checked = False Then

            'FC002_在庫引落処理を呼び出す
            Try
                LogCommon.LogDebug(Now() + "fc002.InventoryDebit Start")
                Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
                fc002result = fc002.InventoryDebit(tempConnection, Me.TerminalIdLabel.Text, orderNoPrm)
                LogCommon.LogDebug(Now() + "fc002.InventoryDebit End")
            Catch ex As Exception
                LogCommon.LogError("FC002_在庫引落処理でエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
                MessageBox.Show(
                    "FC002_在庫引落処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "FC002_在庫引落処理でエラーが発生しました。"

                Return False
            End Try

        End If


        '帳票出力処理実行
        Try
            LogCommon.LogDebug(Now() + "ExecPrintProccess Start")
            If Not (ExecPrintProccess(orderNoPrm, False)) Then
                '処理途中で異常が発生した場合は処理を中断する
                Return False
            End If
            LogCommon.LogDebug(Now() + "ExecPrintProccess End")

        Catch ex As Exception
            LogCommon.LogError(orderNoPrm & "の帳票出力処理でエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
            MessageBox.Show(
                    orderNoPrm & "の帳票出力処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = orderNoPrm & "の帳票出力処理でエラーが発生しました。"

            Return False
        End Try

        'FC003_一時置場採番クラスを呼び出す
        Dim fc003 As FC003 = New FC003
        Dim fc003result As String = ""
        Try
            '#12030対応 2022.11.18
            Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
            fc003result = fc003.IchijiOkiba(tempConnection, Me.TerminalIdLabel.Text, orderNoPrm, masterValue.location_no_type, Me.DNoTextBox.Text, Me.LocationNoTextBox.Text)
            'fc003result = fc003.IchijiOkiba(connection, Me.TerminalIdLabel.Text, orderNoPrm, masterValue.Location_no_type, Me.DNoTextBox.Text, Me.LocationNoTextBox.Text)
        Catch ex As Exception
            LogCommon.LogError("FC003_一時置場採番クラスでエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
            MessageBox.Show(
                    "FC003_一時置場採番クラスでエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "FC003_一時置場採番クラスでエラーが発生しました。"

            Return False
        End Try

        '#12664対応　2023/11/08 田尻　print_order_type が 1の場合はfc003resultの値が親オーダー番号とオーダー番号が同じ(エラーコード:FE00003)であっても、異常終了しない
        If masterValue.print_order_type.Equals("1") And fc003result.Equals("FE00003") Then
            fc003result = "ZC00001"
        End If

        '戻り値が正常以外の場合、処理を中断する
        If (Mc.Messages(fc003result).Equals(ConstCommon.ZC00001)) Then
            '何もしない
        ElseIf (Mc.Messages(fc003result).Equals(ConstCommon.ZC00002)) Then
            MessageBox.Show(
                    String.Format(Mc.Messages("FE00011"), "工程マスタ", "一時置場手動採番", "[工程ID=" & Me.KouteiIdLabel.Text & "]"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00011"), "工程マスタ", "一時置場手動採番", "[工程ID=" & Me.KouteiIdLabel.Text & "]")

            Return False
        Else
            MessageBox.Show(
                    Mc.Messages(fc003result),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = Mc.Messages(fc003result)

            Return False
        End If

        Dim Lg As FS001_01Logic = New FS001_01Logic
        '---本日の処理数表示---
        Dim FS0010101Ds As DataSet = Lg.GetTranCount(connectionPrint, Me.TerminalIdLabel.Text, masterValue.order_status, masterValue.count_reset_time)
        SetShoriNum(DistinctTransactionLog(FS0010101Ds.Tables(0), "key_value").Rows.Count)
        'Me.TranCountTextBox.Text = FS0010101Ds.Tables(0).Rows.Count

        '正常終了時にTrueを返す
        Return True
    End Function

    ''' <summary>
    ''' 指定されたオーダーNoについてチェック処理を行う(元はExecEnterProccessShinazoroe内に記述されていた) 非同期処理内 #12030対応
    ''' </summary>
    ''' <param name="orderNoPrm">処理対象のオーダーNo</param>
    ''' <returns>true/false</returns>異常終了時はその時点でfalseを返す
    Private Function ExecEnterProccessCheck(ByVal orderNoPrm As String) As Boolean

        '工程マスタ.一時置場採番=4の場合
        If (masterValue.location_no_type.Equals("4")) Then
            '扉台車番号の必須入力チェック
            If Me.DNoTextBox.Text.Equals("") Then
                '非同期処理のため、メッセージボックスの表示は行わない
                'エラーありでFalseを返す
                Return False

                '製造オーダーNoの必須入力チェック
            ElseIf (orderNoPrm.Equals("")) Then
                '非同期処理のため、メッセージボックスの表示は行わない
                'エラーありでFalseを返す
                Return False
            End If

            '工程マスタ.一時置場採番=5の場合
        ElseIf (masterValue.location_no_type.Equals("5")) Then
            '一時置場手動採番の必須チェック
            If Me.LocationNoTextBox.Text.Equals("") Then
                '非同期処理のため、メッセージボックスの表示は行わない
                'エラーありでFalseを返す
                Return False

                '製造オーダーNoの必須入力チェック
            ElseIf (orderNoPrm.Equals("")) Then
                '非同期処理のため、メッセージボックスの表示は行わない
                'エラーありでFalseを返す
                Return False
            End If
        Else
            '製造オーダーNoの必須入力チェック
            If (orderNoPrm.Equals("")) Then
                '非同期処理のため、メッセージボックスの表示は行わない
                'エラーありでFalseを返す
                Return False
            End If
        End If

        '正常の場合
        Return True

    End Function

    ''' <summary>
    ''' 指定されたオーダーNoについて処理を行う(元はexecEnterProcess内に記述されていた) 非同期処理内 #12030対応
    ''' </summary>
    ''' <param name="ordinfo">処理対象の配列</param>
    ''' <param name="orderNoPrm">処理対象のオーダーNo</param>
    ''' <param name="Lg"></param>
    ''' <param name="iiarrayin">処理対象の配列インデクス</param>
    ''' <returns>0：正常終了、1：処理済のエラー、2：その他のエラーを返却</returns>
    Private Function ExecEnterProcessSub(ByVal ordinfo As Ordnoinfo, ByVal orderNoPrm As String, ByVal Lg As FS001_01Logic, ByVal iiarrayin As Integer) As String
        '【メイン処理】
        'エラーコード
        Dim success As String = "0"
        Dim processed_error As String = "1"
        Dim others_error As String = "2"

        'オーダーNo存在チェック
        Dim orderNoInfo As FS001_01Inputs = Lg.GetOrderNoInfo(connectionPrint, orderNoPrm)
        If (orderNoInfo.order_no Is Nothing) Then
            '非同期処理のため、メッセージボックスの表示は行わない
            'その他のエラーを返す
            Return others_error
        End If

        'オーダー状況を比較
        If (masterValue.order_status <= orderNoInfo.order_status) Then
            If (Not ordinfo.Prt_chk) Then
                'ログにメッセージを出力する
                LogCommon.LogInfo(String.Format(Mc.Messages("FE00001")),
                                   Me.[GetType]().Name)
                '処理済のエラーを返す
                Return processed_error
            ElseIf (ordinfo.Prt_chk) Then
                '共通処理は実行せず、再印刷実行
                '帳票出力処理
                Try
                    If Not (ExecPrintProccess(orderNoPrm, True)) Then
                        '処理途中で異常が発生した場合は処理を中断する
                        'その他のエラーを返す
                        Return others_error
                    End If

                Catch ex As Exception
                    LogCommon.LogError(orderNoPrm & "の帳票出力処理でエラーが発生しました。",
                               ex,
                               Me.[GetType]().Name)
                    '非同期処理のため、メッセージボックスの表示は行わない
                    'その他のエラーを返す
                    Return others_error
                End Try

            End If
        Else
            If (Not ordinfo.Prt_chk) Then
                '共通処理（実行中に帳票出力処理）
                LogCommon.LogDebug(Now() + "ExecCommonProccess Start")

                If Not (ExecCommonProccessSub(orderNoPrm, iiarrayin)) Then
                    '処理途中で異常が発生した場合は処理を中断する
                    'その他のエラーを返す
                    Return others_error
                End If
                LogCommon.LogDebug(Now() + "ExecCommonProccess End")

                'CCBバッチ処理
                '工程マスタ.door_sign_f=trueの場合
                If masterValue.door_sign_flag Then

                    'バッチファイルパスが存在する
                    If CCBBatchPath <> "" And System.IO.File.Exists(CCBBatchPath) Then
                        'バッチを実行するか否か、SQL文の結果で判断する
                        If Lg.GetCCBbatexInfo(connectionPrint, orderNoPrm, Me.TerminalIdLabel.Text) Then
                            Dim ccbBatInfo As ProcessStartInfo = New ProcessStartInfo()
                            ccbBatInfo.FileName = CCBBatchPath
                            ccbBatInfo.Arguments = orderNoInfo.sales_order_no
                            'バッチファイルを実行する。
                            System.Diagnostics.Process.Start(ccbBatInfo)
                            '指定秒数 停止する(ミリ秒単位にしてSleep実行)
                            System.Threading.Thread.Sleep(CCBBatchWait)
                        End If
                    End If
                End If

            ElseIf (ordinfo.Prt_chk) Then
                'FE00002：｛「未処理の製造オーダーNoです。｝に該当するかのチェック
                '非同期処理のため、メッセージボックスの表示は行わない
                'その他のエラーを返す
                'ログにメッセージを出力する
                LogCommon.LogInfo(String.Format(Mc.Messages("FE00002")),
                                   Me.[GetType]().Name)
                Return others_error
            End If

        End If

        orderNoInfo = Nothing

        '---本日の処理数表示---
        Dim FS0010101Ds As DataSet = Lg.GetTranCount(connectionPrint, Me.TerminalIdLabel.Text, masterValue.order_status, masterValue.count_reset_time)
        SetShoriNum(DistinctTransactionLog(FS0010101Ds.Tables(0), "key_value").Rows.Count)
        'Me.TranCountTextBox.Text = FS0010101Ds.Tables(0).Rows.Count

        '正常終了を返す
        Return success
    End Function

    ''' <summary>
    ''' 共通処理実行 非同期処理内 #12030対応
    ''' </summary>
    ''' <param name="orderNoPrm">処理対象のオーダーNo</param>
    ''' <returns>true/false</returns>異常終了時はその時点でfalseを返す
    Private Function ExecCommonProccessSub(ByVal orderNoPrm As String, ByVal iiarrayin As Integer) As Boolean
        Dim tmpDNo As String



        '工程マスタ.一時置場採番=4の場合
        If (masterValue.location_no_type.Equals("4")) Then
            If (System.Text.RegularExpressions.Regex.IsMatch(Me.DNoTextBox.Text, "[^0-9]")) Then
                '0~9以外の文字が含まれていた場合
                '非同期処理のため、メッセージボックスの表示は行わない
                Return False
            Else
                If (Integer.Parse(Me.DNoTextBox.Text) >= 1 And Integer.Parse(Me.DNoTextBox.Text) <= 99) Then
                    '1～99の数値である場合、D00の書式とする
                    tmpDNo = "D" & Strings.Right("0" & Me.DNoTextBox.Text, 2)
                Else
                    '非同期処理のため、メッセージボックスの表示は行わない
                    Return False
                End If
            End If
        End If
        '工程マスタ.一時置場採番=5の場合
        If (masterValue.location_no_type.Equals("5")) Then
            If Not (System.Text.RegularExpressions.Regex.IsMatch(Me.LocationNoTextBox.Text, "^[a-zA-Z0-9!-/:-@¥[-`{-~]+$")) Then
                '0~9以外の文字が含まれていた場合
                '非同期処理のため、メッセージボックスの表示は行わない
                Return False
            End If
        End If

        '【共通処理呼び出し】
        '工程マスタ.図面ファイル起動が0の場合は処理なし
        If (masterValue.drawing_file_type = 0) Then
            '処理なし
        Else
            'FC009_図面ファイル起動クラスを呼び出す
            Dim fc009 As FC009 = New FC009
            Dim fc009result As String = ""
            Try

                Dim tmpCursor As Cursor
                tmpCursor = Cursor.Current

                '#12030対応 2022.11.18
                Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
                fc009result = fc009.ZumenKidou(tempConnection, orderNoPrm, masterValue.drawing_file_type, zumenPDFPath)
                'fc009result = fc009.ZumenKidou(connectionPrint, orderNoPrm, masterValue.Drawing_file_type, zumenPDFPath)

                'app.config指定秒数を待機する
                Cursor.Current = Cursors.WaitCursor
                System.Threading.Thread.Sleep(ZumenWait)
                Cursor.Current = tmpCursor
                'FPIメニューをアクティブにする
                ForceActiveWindow()

            Catch ex As Exception
                LogCommon.LogError("FC009_図面ファイル起動クラスでエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
                '非同期処理のため、メッセージボックスの表示は行わない
                Return False
            End Try
            '戻り値が正常以外の場合、処理を中断する
            If (Mc.Messages(fc009result).Equals(ConstCommon.ZC00002)) Then
                '非同期処理のため、メッセージボックスの表示は行わない
                Return False
            End If
        End If

        'FC002_オーダー状況ステータス変更クラスを呼び出す
        Dim fc002 As FC002 = New FC002
        Dim fc002result As String = "ZC00001"
        Try
            'WT工程かつオーダーがキャビネット部門の場合ステータスの更新はしない
            Dim logic As FS001_01Logic = New FS001_01Logic
            Dim wtOyaOrderNoInfo As FS001_01InputsOya = New FS001_01InputsOya
            wtOyaOrderNoInfo = logic.GetOyaOrderNoInfo(connection, orderNoPrm)
            If Not (wtOyaOrderNoInfo.oya_bumon_code = "0014" And Me.OrderStatusLabel.Text.Substring(0, 2) = "WT") Then
                LogCommon.LogDebug(Now() + "fc002.UpdateStatus Start")
                '#12030対応
                Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
                fc002result = fc002.UpdateStatus(tempConnection, Me.TerminalIdLabel.Text, orderNoPrm, masterValue.order_status, masterValue.oya_order_status, masterValue.print_order_type, True)
                LogCommon.LogDebug(Now() + "fc002.UpdateStatus End")
            Else
                'WT仕上げ張り工程かつオーダーがキャビネット部門の場合は親ステータスの更新はしない(子オーダーのみ更新)
                If wtOyaOrderNoInfo.oya_bumon_code = "0014" And Me.KouteiIdLabel.Text = "00036" Then
                    LogCommon.LogDebug(Now() + "fc002.UpdateStatus Start")
                    '#12030対応
                    Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
                    fc002result = fc002.UpdateStatus(tempConnection, Me.TerminalIdLabel.Text, orderNoPrm, masterValue.order_status, masterValue.oya_order_status, masterValue.print_order_type, True)
                    LogCommon.LogDebug(Now() + "fc002.UpdateStatus End")
                End If
            End If
        Catch ex As Exception
            LogCommon.LogError("FC002_オーダー状況ステータス変更クラスでエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
            '非同期処理のため、メッセージボックスの表示は行わない

            Return False
        End Try

        '戻り値が正常以外の場合、処理を中断する
        If (fc002result.Equals("ZE00024")) Then
            '非同期処理のため、メッセージボックスの表示は行わない
            Return False
        ElseIf (Mc.Messages(fc002result).Equals(ConstCommon.ZC00002)) Then
            '非同期処理のため、メッセージボックスの表示は行わない
            Return False
        End If

        '工程マスタ.出力帳票=6（扉引出ピッキングリスト（ASM用）の時で再印刷でない時
        If masterValue.print_report_type = 6 And Me.ReprintCheckBox.Checked = False Then

            'FC002_在庫引落処理を呼び出す
            Try
                LogCommon.LogDebug(Now() + "fc002.InventoryDebit Start")
                Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
                fc002result = fc002.InventoryDebit(tempConnection, Me.TerminalIdLabel.Text, orderNoPrm)
                LogCommon.LogDebug(Now() + "fc002.InventoryDebit End")
            Catch ex As Exception
                LogCommon.LogError("FC002_在庫引落処理でエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
                '非同期処理のため、メッセージボックスの表示は行わない
                Return False
            End Try

        End If


        '帳票出力処理実行
        Try
            LogCommon.LogDebug(Now() + "ExecPrintProccess Start")
            If Not (ExecPrintProccess(orderNoPrm, True)) Then
                '処理途中で異常が発生した場合は処理を中断する
                Return False
            End If
            LogCommon.LogDebug(Now() + "ExecPrintProccess End")

        Catch ex As Exception
            LogCommon.LogError(orderNoPrm & "の帳票出力処理でエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
            '非同期処理のため、メッセージボックスの表示は行わない
            Return False
        End Try

        'FC003_一時置場採番クラスを呼び出す
        Dim fc003 As FC003 = New FC003
        Dim fc003result As String = ""
        Try
            '#12030対応 2022.11.18
            Dim tempConnection As SqlClient.SqlConnection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
            fc003result = fc003.IchijiOkiba(tempConnection, Me.TerminalIdLabel.Text, orderNoPrm, masterValue.location_no_type, Me.DNoTextBox.Text, Me.LocationNoTextBox.Text)
            'fc003result = fc003.IchijiOkiba(connection, Me.TerminalIdLabel.Text, orderNoPrm, masterValue.Location_no_type, Me.DNoTextBox.Text, Me.LocationNoTextBox.Text)
        Catch ex As Exception
            LogCommon.LogError("FC003_一時置場採番クラスでエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
            '非同期処理のため、メッセージボックスの表示は行わない
            Return False
        End Try

        '#12664対応　2023/11/08 田尻　print_order_type が 1の場合はfc003resultの値が親オーダー番号とオーダー番号が同じ(エラーコード:FE00003)であっても、異常終了しない
        If masterValue.print_order_type.Equals("1") And fc003result.Equals("FE00003") Then
            fc003result = "ZC00001"
        End If
        '戻り値が正常以外の場合、処理を中断する
        If (Mc.Messages(fc003result).Equals(ConstCommon.ZC00001)) Then
            '何もしない
        ElseIf (Mc.Messages(fc003result).Equals(ConstCommon.ZC00002)) Then
            '非同期処理のため、メッセージボックスの表示は行わない
            Return False
        Else
            '非同期処理のため、メッセージボックスの表示は行わない
            Return False
        End If

        Dim Lg As FS001_01Logic = New FS001_01Logic
        '---本日の処理数表示---
        Dim FS0010101Ds As DataSet = Lg.GetTranCount(connectionPrint, Me.TerminalIdLabel.Text, masterValue.order_status, masterValue.count_reset_time)
        '#12644 重複削除対応
        SetShoriNum(DistinctTransactionLog(FS0010101Ds.Tables(0), "key_value").Rows.Count)
        'Me.TranCountTextBox.Text = FS0010101Ds.Tables(0).Rows.Count

        '正常終了時にTrueを返す
        Return True
    End Function

    ''' <summary>
    ''' 帳票出力処理処理実行
    ''' </summary>
    ''' <param name="orderNoPrm">処理対象のオーダーNo</param>
    ''' <param name="hidoki_flag">True：非同期、False：同期</param> #12030対応
    ''' <returns>true/false</returns>異常終了時はその時点でfalseを返す #12030対応
    Private Function ExecPrintProccess(ByVal orderNoPrm As String, ByVal hidoki_flag As Boolean) As Boolean
        '出力対象オーダーNo
        Dim outputOrderNo As String = ""
        Dim Lg As FS001_01Logic = New FS001_01Logic

        Dim orderNoInfo As FS001_01Inputs = New FS001_01Inputs
        Dim wtOyaOrderNoInfo As FS001_01InputsOya = New FS001_01InputsOya
        'orderNoInfo = Lg.GetOrderNoInfo(connection, orderNoPrm)
        orderNoInfo = Lg.GetOrderNoInfo(connectionPrint, orderNoPrm) '#12030対応
        'wtOyaOrderNoInfo = Lg.GetOyaOrderNoInfo(connection, orderNoPrm)
        wtOyaOrderNoInfo = Lg.GetOyaOrderNoInfo(connectionPrint, orderNoPrm) '#12030対応

        '前処理
        If (masterValue.print_order_type.Equals("0")) Then
            outputOrderNo = orderNoPrm
        ElseIf (masterValue.print_order_type.Equals("1")) Then


            If (orderNoInfo.order_no Is Nothing) Then
                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    'ログにエラーメッセージを出力する
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00015")),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    MessageBox.Show(
                        String.Format(Mc.Messages("FE00015")),
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00015"))
                End If

                Return False
            End If
            outputOrderNo = orderNoInfo.oya_order_no

        ElseIf (masterValue.print_order_type.Equals("2")) Then
            '何もしない
            Return True
        End If

        '完了文言を初期化
        completeMessage = ""

        'クリスタルレポートオプション:プリンター名用（共通）
        Dim printerOptions As CrystalDecisions.ReportAppServer.Controllers.PrintReportOptions = New CrystalDecisions.ReportAppServer.Controllers.PrintReportOptions

        '工程マスタ.出力帳票=1（加工ラベル）の場合
        If (masterValue.print_report_type.Equals("1")) Then
            '#12664対応　2023/11/08 田尻　print_order_typeが1の場合、オーダー番号と親オーダー番号が一致してもエラー処理は行わない
            If Not masterValue.print_order_type.Equals("1") Then

                '入力エラーチェック
                '画面.オーダーNo　＝　参照番号 の場合
                ''If (Me.OrderNoTextBox.Text.Equals(orderNoInfo.oya_order_no)) Then
                If (orderNoPrm.Equals(orderNoInfo.oya_order_no)) Then
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00003")),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                            String.Format(Mc.Messages("FE00003")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00003"))
                    End If
                    Return False
                End If

                '出力エラーチェック
                '出力対象オーダーNo = 参照番号 の場合
                If (outputOrderNo.Equals(orderNoInfo.oya_order_no)) Then
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00027")),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                        String.Format(Mc.Messages("FE00027")),
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00027"))

                    End If
                    Return False
                End If
            End If

            '---FL003出力処理---
            Dim FL003rpt As New FL003
                Try

                    'データ取得
                    'Dim FL003Ds = Lg.CreateFL003Dataset(connection, outputOrderNo, connectionInfoForCamDB, Me.ReprintCheckBox.CheckState, marunakaCSVPath1, marunakaCSVPath2)
                    Dim FL003Ds = Lg.CreateFL003Dataset(connectionPrint, outputOrderNo, connectionInfoForCamDB, Me.ReprintCheckBox.CheckState, marunakaCSVPath1, marunakaCSVPath2) '#12030対応
                    '出力対象が0件の場合、印刷処理を止める
                    If (FL003Ds.Tables("FL003Dt").Rows.Count > 0) Then
                        'クリスタルレポートのデータソースにデータセット
                        FL003rpt.SetDataSource(FL003Ds)
                        '出力先プリンタ名を指定
                        FL003rpt.PrintOptions.PrinterName = LabelPrinterName3
                        'printerOptions.PrinterName = LabelPrinterName3
                        'クリスタルレポートをプリンタに出力する
                        FL003rpt.PrintToPrinter(1, False, 0, 0)
                        'FL003rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)

                        '完了文言を設定
                        completeMessage = "加工ラベル"

                    Else
                        '#12030対応
                        If hidoki_flag Then
                            '非同期の場合は、メッセージボックスの表示は行わない
                            LogCommon.LogInfo(String.Format(Mc.Messages("FE00015")),
                                       Me.[GetType]().Name)
                        Else
                            '同期の場合
                            MessageBox.Show(
                            String.Format(Mc.Messages("FE00015")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                            'メッセージを画面に出力する
                            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00015"))
                        End If
                        FL003rpt.Close()
                        FL003rpt.Dispose()
                        GC.Collect()
                        Try
                            'ログにエラーメッセージを出力する
                            LogCommon.LogError("FL003_加工ラベル " + String.Format(Mc.Messages("FE00015")) + " (オーダー番号" + outputOrderNo + ")",
                                       New Exception(),
                                       Me.[GetType]().Name)
                        Catch ex As Exception
                        End Try
                        Return False
                    End If
                Catch ex As Exception
                    'LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL003_加工ラベル"),
                    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL003_加工ラベル"),
                                    ex,
                                    Me.[GetType]().Name)

                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL003_加工ラベル"),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        'エラーが発生した為、イベント処理を中断する
                        MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL003_加工ラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL003_加工ラベル")
                    End If
                    Return False
                Finally
                    FL003rpt.Close()
                    FL003rpt.Dispose()
                    GC.Collect()
                End Try
            End If
            '工程マスタ.出力帳票=2（出荷ラベル）の場合

            If (masterValue.print_report_type.Equals("2")) Then
            '出力エラーチェック
            '出力対象オーダーNo = 参照番号 の場合
            'If Not (outputOrderNo.Equals(orderNoInfo.oya_order_no)) Then
            '    MessageBox.Show(
            '        String.Format(Mc.Messages("FE00028")),
            '        "エラー",
            '        MessageBoxButtons.OK,
            '        MessageBoxIcon.Error)

            '    'メッセージを画面に出力する
            '    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00028"))

            '    Return False
            'End If

            'WT工程かつオーダーがキャビネット部門の場合発行しない
            If wtOyaOrderNoInfo.oya_bumon_code = "0014" And Me.OrderStatusLabel.Text.Substring(0, 2) = "WT" Then
                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00031")),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    MessageBox.Show(
                            String.Format(Mc.Messages("FE00031")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00031"))
                End If
                Return False
            End If

            '---FL001出力処理---
            Dim FL001rpt As New FL001
            Try
                'データ取得
                LogCommon.LogDebug(Now() + "Lg.CreateFL001Dataset Start")
                'Dim FL001Ds = Lg.CreateFL001Dataset(connection, outputOrderNo, Me.ReprintCheckBox.CheckState, Me.KouteiIdLabel.Text, Me.TerminalIdLabel.Text)
                Dim FL001Ds = Lg.CreateFL001Dataset(connectionPrint, outputOrderNo, Me.ReprintCheckBox.CheckState, Me.KouteiIdLabel.Text, Me.TerminalIdLabel.Text) '#12030対応
                LogCommon.LogDebug(Now() + "Lg.CreateFL001Dataset End")
                '出力対象が0件の場合、印刷処理を止める
                If (FL001Ds.Tables("FL001Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    LogCommon.LogDebug(Now() + "FL001rpt.SetDataSource Start")
                    FL001rpt.SetDataSource(FL001Ds)
                    LogCommon.LogDebug(Now() + "FL001rpt.SetDataSource End")

                    '出力先プリンタ名を指定
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintOptions.PrinterName Start")
                    printerOptions.PrinterName = LabelPrinterName1
                    'FL001rpt.PrintOptions.PrinterName = LabelPrinterName1
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintOptions.PrinterName End")

                    'クリスタルレポートをプリンタに出力する
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintToPrinter Start")
                    FL001rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)
                    'FL001rpt.PrintToPrinter(1, False, 0, 0)
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintToPrinter End")

                    '完了文言を設定
                    completeMessage = "出荷ラベル"

                Else
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00015")),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                            String.Format(Mc.Messages("FE00015")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00015"))
                    End If
                    Return False
                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL001_出荷ラベル"),
                                    ex,
                                    Me.[GetType]().Name)

                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL001_出荷ラベル"),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL001_出荷ラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL001_出荷ラベル")
                End If
                Return False
            Finally
                FL001rpt.Close()
                FL001rpt.Dispose()
                GC.Collect()
            End Try

            '---FL004出力処理---
            Dim FL004rpt As New FL004
            Try
                'データ取得
                'Dim FL004Ds = Lg.CreateFL004Dataset(connection, outputOrderNo)
                Dim FL004Ds = Lg.CreateFL004Dataset(connectionPrint, outputOrderNo) '#12030対応
                '出力対象が0件の場合、印刷処理を止める
                If (FL004Ds.Tables("FL004Dt").Rows.Count > 0) Then

                    'sf_order_noからQRコードを取得できることを確認してから印刷処理に進む
                    Dim dtRow As DataRow = FL004Ds.Tables("FL004Dt").Rows(0)
                    Dim strOrdno As String = dtRow("sf_order_no") 'sf_order_no
                    Dim qr_print_flag As Integer = dtRow("qr_print_flag")
                    If qr_print_flag = 1 Then
                        My.Computer.Network.DownloadFile("http://chart.apis.google.com/chart?chs=240x240&cht=qr&chl=https://www.kitchenhouse.jp/customer/qrlogin.php?user_id=" & strOrdno, ".\dummy.gif", "", "", False, 60000, True)
                    End If

                    'クリスタルレポートのデータソースにデータセット
                    FL004rpt.SetDataSource(FL004Ds)
                    '出力先プリンタ名を指定
                    printerOptions.PrinterName = LabelPrinterName4
                    'クリスタルレポートをプリンタに出力する
                    FL004rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)

                    'FL004rpt.PrintOptions.PrinterName = LabelPrinterName4
                    ''クリスタルレポートをプリンタに出力する
                    'FL004rpt.PrintToPrinter(1, False, 0, 0)

                    '完了文言を設定
                    completeMessage = "出荷ラベル、製造Noラベル"
                Else
                    'FL004の件数が0件の場合は正常扱いとする
                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL004_製造Noラベル"),
                                    ex,
                                    Me.[GetType]().Name)

                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL004_製造Noラベル"),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL004_製造Noラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL004_製造Noラベル")
                End If
                Return False
            Finally
                FL004rpt.Close()
                FL004rpt.Dispose()
                GC.Collect()
            End Try

            'FL004扉台車番号解放処理
            Try
                Lg.DeleteDoorMasterUpdateLocationNo(connection, Me.TerminalIdLabel.Text, outputOrderNo)
            Catch ex As Exception
                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo("FL004扉台車番号解放処理でエラーが発生しました。",
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    "FL004扉台車番号解放処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "FL004扉台車番号解放処理でエラーが発生しました。"
                End If
                Return False
            End Try

        End If

        '工程マスタ.出力帳票=3（収納用出荷ラベル）
        If (masterValue.print_report_type.Equals("3")) Then

            '#12664対応　2023/11/08 田尻　print_order_typeが1の場合、オーダー番号と親オーダー番号が一致してもエラー処理は行わない
            If Not masterValue.print_order_type.Equals("1") Then


                '入力エラーチェック
                '画面.オーダーNo　＝　参照番号 の場合
                If (orderNoPrm.Equals(orderNoInfo.oya_order_no)) Then
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00003")),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                            String.Format(Mc.Messages("FE00003")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00003"))
                    End If
                    Return False
                End If

                '出力エラーチェック
                '出力対象オーダーNo = 参照番号 の場合
                If Not (outputOrderNo.Equals(orderNoInfo.oya_order_no)) Then
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00028")),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                        String.Format(Mc.Messages("FE00028")),
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00028"))
                    End If
                    Return False
                End If

            End If

            '---FL002出力処理---
            Dim FL002rpt As New FL002
                Try
                    'データ取得
                    'Dim FL002Ds = Lg.CreateFL002Dataset(connection, outputOrderNo)
                    Dim FL002Ds = Lg.CreateFL002Dataset(connectionPrint, outputOrderNo) '#12030対応
                    '出力対象が0件の場合、印刷処理を止める
                    If (FL002Ds.Tables("FL002Dt").Rows.Count > 0) Then
                        'クリスタルレポートのデータソースにデータセット
                        FL002rpt.SetDataSource(FL002Ds)
                        '出力先プリンタ名を指定
                        FL002rpt.PrintOptions.PrinterName = LabelPrinterName2
                        'クリスタルレポートをプリンタに出力する
                        FL002rpt.PrintToPrinter(1, False, 0, 0)

                        '完了文言を設定
                        completeMessage = "収納用出荷ラベル"
                    Else
                        '#12030対応
                        If hidoki_flag Then
                            '非同期の場合は、メッセージボックスの表示は行わない
                            LogCommon.LogInfo(String.Format(Mc.Messages("FE00015")),
                                       Me.[GetType]().Name)
                        Else
                            '同期の場合
                            MessageBox.Show(
                            String.Format(Mc.Messages("FE00015")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                            'メッセージを画面に出力する
                            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00015"))
                        End If
                        Return False
                    End If
                Catch ex As Exception
                    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL002_収納用出荷ラベル"),
                                    ex,
                                    Me.[GetType]().Name)

                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL002_収納用出荷ラベル"),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        'エラーが発生した為、イベント処理を中断する
                        MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL002_収納用出荷ラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL002_収納用出荷ラベル")
                    End If
                    Return False
                Finally
                    FL002rpt.Close()
                    FL002rpt.Dispose()
                    GC.Collect()
                End Try

                'FL002扉台車番号解放処理
                Try
                    Lg.DeleteDoorMasterUpdateLocationNo(connection, Me.TerminalIdLabel.Text, outputOrderNo)
                Catch ex As Exception
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo("FL002扉台車番号解放処理でエラーが発生しました。",
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        'エラーが発生した為、イベント処理を中断する
                        MessageBox.Show(
                    "FL002扉台車番号解放処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = "FL002扉台車番号解放処理でエラーが発生しました。"
                    End If
                    Return False
                End Try

                '---FL005出力処理---
                Dim FL005rpt As New FL005
                Try
                    'データ取得
                    'Dim FL005Ds = Lg.CreateFL005Dataset(connection, orderNoPrm)
                    Dim FL005Ds = Lg.CreateFL005Dataset(connectionPrint, orderNoPrm) '#12030対応
                    '出力対象が0件の場合、印刷処理を止める
                    If (FL005Ds.Tables("FL005Dt").Rows.Count > 0) Then
                        'クリスタルレポートのデータソースにデータセット
                        FL005rpt.SetDataSource(FL005Ds)
                        ''出力先プリンタ名を指定
                        'FL005rpt.PrintOptions.PrinterName = LabelPrinterName5
                        ''クリスタルレポートをプリンタに出力する
                        'FL005rpt.PrintToPrinter(1, False, 0, 0)


                        '出力先プリンタ名を指定
                        printerOptions.PrinterName = LabelPrinterName5

                        'クリスタルレポートをプリンタに出力する
                        FL005rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)


                        '完了文言を設定
                        completeMessage = "収納用出荷ラベル、収納寸法ラベル"
                    Else
                        'FL005の件数が0件の場合は正常扱いとする
                    End If
                Catch ex As Exception
                    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL005_収納寸法ラベル"),
                                    ex,
                                    Me.[GetType]().Name)

                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL005_収納寸法ラベル"),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        'エラーが発生した為、イベント処理を中断する
                        MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL005_収納寸法ラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL005_収納寸法ラベル")
                    End If
                    Return False
                Finally
                    FL005rpt.Close()
                    FL005rpt.Dispose()
                    GC.Collect()
                End Try
            End If

            '工程マスタ.出力帳票=6（扉引出ピッキングリスト(ASM用）
            If (masterValue.print_report_type.Equals("6")) Then
            '---FR003出力処理---
            Dim FR003rpt As New FR003
            Try
                'データ取得
                'Dim FR003Ds = Lg.CreateFR003Dataset(connection, outputOrderNo)
                Dim FR003Ds = Lg.CreateFR003Dataset(connectionPrint, outputOrderNo) '#12030対応
                '出力対象が0件の場合、印刷処理を止める
                If (FR003Ds.Tables("FR003Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    FR003rpt.SetDataSource(FR003Ds)
                    '出力先プリンタ名を指定
                    FR003rpt.PrintOptions.PrinterName = A4PrinterName
                    'クリスタルレポートをプリンタに出力する
                    FR003rpt.PrintToPrinter(1, False, 0, 0)

                    '完了文言を設定
                    completeMessage = "扉引出ピッキングリスト(ASM用)"
                Else
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00015")),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                            String.Format(Mc.Messages("FE00015")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00015"))
                    End If
                    Return False
                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFR003_扉引出ピッキングリスト(単品ASM用)"),
                                    ex,
                                    Me.[GetType]().Name)

                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFR003_扉引出ピッキングリスト(単品ASM用)"),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFR003_扉引出ピッキングリスト(単品ASM用)"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFR003_扉引出ピッキングリスト(単品ASM用)")
                End If
                Return False
            Finally
                FR003rpt.Close()
                FR003rpt.Dispose()
                GC.Collect()
            End Try
        End If

        '工程マスタ.出力帳票=7（かご車積込リスト）
        If (masterValue.print_report_type.Equals("7")) Then
            '---FR012出力処理---
            Dim FR012rpt As New FR012
            Try
                'データ取得
                'Dim FR012Ds = Lg.CreateFR012Dataset(connection, outputOrderNo)
                Dim FR012Ds = Lg.CreateFR012Dataset(connectionPrint, outputOrderNo) '#12030対応
                '出力対象が0件の場合、印刷処理を止める
                If (FR012Ds.Tables("FR012Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    FR012rpt.SetDataSource(FR012Ds)
                    '出力先プリンタ名を指定
                    FR012rpt.PrintOptions.PrinterName = LabelPrinterName5
                    'クリスタルレポートをプリンタに出力する
                    FR012rpt.PrintToPrinter(1, False, 0, 0)

                    '完了文言を設定
                    completeMessage = "かご車積込リスト"
                Else
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00015")),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                            String.Format(Mc.Messages("FE00015")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00015"))
                    End If
                    Return False
                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFR012_かご車積込リスト"),
                                    ex,
                                    Me.[GetType]().Name)

                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFR012_かご車積込リスト"),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFR012_かご車積込リスト"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFR012_かご車積込リスト")
                End If
                Return False
            Finally
                FR012rpt.Close()
                FR012rpt.Dispose()
                GC.Collect()
            End Try
        End If

        '工程マスタ.出力帳票=8（WT加工ラベル）
        If (masterValue.print_report_type.Equals("8")) Then
            '---FL013出力処理---
            Dim FL013rpt As FL013 = New FL013

            '帳票データの取得
            Try
                'Dim FL013Ds = Lg.CreateFL013Dataset(connection, orderNoPrm, Me.ReprintCheckBox.CheckState, masterValue.print_order_type)
                Dim FL013Ds = Lg.CreateFL013Dataset(connectionPrint, orderNoPrm, Me.ReprintCheckBox.CheckState, masterValue.print_order_type) '#12030対応

                '出力対象が0件の場合、印刷処理を止める
                If (FL013Ds.Tables("FL013Dt").Rows.Count > 0) Then
                    'サイトにアクセスできずにQRコードを印刷できなかった、ということがあったので念のため、アクセスしてみる。
                    'アクセスを確認するだけなので、既知のorderNoを指定する。
                    My.Computer.Network.DownloadFile("http://chart.apis.google.com/chart?chs=240x240&cht=qr&chl=" & orderNoPrm, ".\dummyfl13.gif", "", "", False, 60000, True)
                    'クリスタルレポートのデータソースにデータセット
                    FL013rpt.SetDataSource(FL013Ds)
                    '出力先プリンタ名を指定
                    'printerOptions.PrinterName = LabelPrinterName3
                    FL013rpt.PrintOptions.PrinterName = LabelPrinterName3
                    'クリスタルレポートをプリンタに出力する
                    FL013rpt.PrintToPrinter(1, False, 0, 0)
                    'FL013rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)

                    '完了文言を設定
                    '                completeMessage = "加工ラベル"
                Else
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(orderNoPrm & "のFL013の帳票出力でエラーが発生しました。",
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                            orderNoPrm & "のFL013の帳票出力でエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = orderNoPrm & "のFL013の帳票出力でエラーが発生しました。"
                    End If
                    Return False
                End If
            Catch ex As Exception
                LogCommon.LogError(orderNoPrm & "のFL013_加工ラベルの出力でエラーが発生しました。",
                                    ex,
                                    Me.[GetType]().Name)

                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(orderNoPrm & "のFL013_加工ラベルの出力でエラーが発生しました。",
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    String.Format(orderNoPrm & "のFL013_加工ラベルの出力でエラーが発生しました。"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(orderNoPrm & "のFL013_加工ラベルの出力でエラーが発生しました。")
                End If
                Return False
            Finally
                FL013rpt.Close()
                FL013rpt.Dispose()
                GC.Collect()
            End Try
        End If

        '工程マスタ.出力帳票=9（WT木口ラベル）
        If (masterValue.print_report_type.Equals("9")) Then
            '---FL014出力処理---
            Dim FL014rpt As FL014 = New FL014

            '帳票データの取得
            Try
                'Dim FL014Ds = Lg.CreateFL014Dataset(connection, orderNoPrm)
                Dim FL014Ds = Lg.CreateFL014Dataset(connectionPrint, orderNoPrm) '#12030対応

                '出力対象が0件の場合、印刷処理を止める
                If (FL014Ds.Tables("FL014Dt").Rows.Count > 0) Then
                    'サイトにアクセスできずにQRコードを印刷できなかった、ということがあったので念のため、アクセスしてみる。
                    'アクセスを確認するだけなので、既知のorderNoを指定する。
                    My.Computer.Network.DownloadFile("http://chart.apis.google.com/chart?chs=240x240&cht=qr&chl=" & orderNoPrm, ".\dummyfl14.gif", "", "", False, 60000, True)
                    'クリスタルレポートのデータソースにデータセット
                    FL014rpt.SetDataSource(FL014Ds)
                    '出力先プリンタ名を指定
                    'printerOptions.PrinterName = LabelPrinterName3
                    FL014rpt.PrintOptions.PrinterName = LabelPrinterName3
                    'クリスタルレポートをプリンタに出力する
                    FL014rpt.PrintToPrinter(1, False, 0, 0)
                    'FL014rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)

                    '完了文言を設定
                    '                completeMessage = "木口ラベル"
                Else
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(orderNoPrm & "のFL014の帳票出力でエラーが発生しました。",
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                            orderNoPrm & "のFL014の帳票出力でエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = orderNoPrm & "のFL014の帳票出力でエラーが発生しました。"
                    End If
                    Return False
                End If
            Catch ex As Exception
                LogCommon.LogError(orderNoPrm & "のFL014_木口ラベルの出力でエラーが発生しました。",
                                    ex,
                                    Me.[GetType]().Name)

                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(orderNoPrm & "のFL014_木口ラベルの出力でエラーが発生しました。",
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    String.Format(orderNoPrm & "のFL014_木口ラベルの出力でエラーが発生しました。"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(orderNoPrm & "のFL014_木口ラベルの出力でエラーが発生しました。")
                End If
                Return False
            Finally
                FL014rpt.Close()
                FL014rpt.Dispose()
                GC.Collect()
            End Try
        End If

        '工程マスタ.出力帳票=10（部材Noラベルのみ）の場合
        If (masterValue.print_report_type.Equals("10")) Then
            '---FL004出力処理---
            Dim FL004rpt As New FL004
            Try
                'データ取得
                'Dim FL004Ds = Lg.CreateFL004Dataset(connection, outputOrderNo)
                Dim FL004Ds = Lg.CreateFL004Dataset(connectionPrint, outputOrderNo) '#12030対応
                '出力対象が0件の場合、印刷処理を止める
                If (FL004Ds.Tables("FL004Dt").Rows.Count > 0) Then

                    'sf_order_noからQRコードを取得できることを確認してから印刷処理に進む
                    Dim dtRow As DataRow = FL004Ds.Tables("FL004Dt").Rows(0)
                    Dim strOrdno As String = dtRow("sf_order_no") 'sf_order_no
                    Dim qr_print_flag As Integer = dtRow("qr_print_flag")
                    If qr_print_flag = 1 Then
                        My.Computer.Network.DownloadFile("http://chart.apis.google.com/chart?chs=240x240&cht=qr&chl=https://www.kitchenhouse.jp/customer/qrlogin.php?user_id=" & strOrdno, ".\dummy.gif", "", "", False, 60000, True)
                    End If

                    'クリスタルレポートのデータソースにデータセット
                    FL004rpt.SetDataSource(FL004Ds)
                    '出力先プリンタ名を指定
                    printerOptions.PrinterName = LabelPrinterName4
                    'クリスタルレポートをプリンタに出力する
                    FL004rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)

                    'FL004rpt.PrintOptions.PrinterName = LabelPrinterName4
                    ''クリスタルレポートをプリンタに出力する
                    'FL004rpt.PrintToPrinter(1, False, 0, 0)

                    '完了文言を設定
                    completeMessage = "出荷ラベル、製造Noラベル"
                Else
                    'FL004の件数が0件の場合は正常扱いとする
                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL004_製造Noラベル"),
                                    ex,
                                    Me.[GetType]().Name)

                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL004_製造Noラベル"),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL004_製造Noラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL004_製造Noラベル")
                End If
                Return False
            Finally
                FL004rpt.Close()
                FL004rpt.Dispose()
                GC.Collect()
            End Try

            'FL004扉台車番号解放処理
            Try
                Lg.DeleteDoorMasterUpdateLocationNo(connection, Me.TerminalIdLabel.Text, outputOrderNo)
            Catch ex As Exception
                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo("FL004扉台車番号解放処理でエラーが発生しました。",
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    "FL004扉台車番号解放処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "FL004扉台車番号解放処理でエラーが発生しました。"
                End If
                Return False
            End Try

        End If

        '工程マスタ.出力帳票=11（出荷ラベルのみ）の場合
        If (masterValue.print_report_type.Equals("11")) Then
            'WT工程かつオーダーがキャビネット部門の場合発行しない
            If wtOyaOrderNoInfo.oya_bumon_code = "0014" And Me.OrderStatusLabel.Text.Substring(0, 2) = "WT" Then
                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00031")),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    MessageBox.Show(
                            String.Format(Mc.Messages("FE00031")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00031"))
                End If
                Return False
            End If

            '---FL001出力処理---
            Dim FL001rpt As New FL001
            Try
                'データ取得
                LogCommon.LogDebug(Now() + "Lg.CreateFL001Dataset Start")
                'Dim FL001Ds = Lg.CreateFL001Dataset(connection, outputOrderNo, Me.ReprintCheckBox.CheckState, Me.KouteiIdLabel.Text, Me.TerminalIdLabel.Text)
                Dim FL001Ds = Lg.CreateFL001Dataset(connectionPrint, outputOrderNo, Me.ReprintCheckBox.CheckState, Me.KouteiIdLabel.Text, Me.TerminalIdLabel.Text) '#12030対応
                LogCommon.LogDebug(Now() + "Lg.CreateFL001Dataset End")
                '出力対象が0件の場合、印刷処理を止める
                If (FL001Ds.Tables("FL001Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    LogCommon.LogDebug(Now() + "FL001rpt.SetDataSource Start")
                    FL001rpt.SetDataSource(FL001Ds)
                    LogCommon.LogDebug(Now() + "FL001rpt.SetDataSource End")

                    '出力先プリンタ名を指定
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintOptions.PrinterName Start")
                    printerOptions.PrinterName = LabelPrinterName1
                    'FL001rpt.PrintOptions.PrinterName = LabelPrinterName1
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintOptions.PrinterName End")

                    'クリスタルレポートをプリンタに出力する
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintToPrinter Start")
                    FL001rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)
                    'FL001rpt.PrintToPrinter(1, False, 0, 0)
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintToPrinter End")

                    '完了文言を設定
                    completeMessage = "出荷ラベル"

                Else
                    '#12030対応
                    If hidoki_flag Then
                        '非同期の場合は、メッセージボックスの表示は行わない
                        LogCommon.LogInfo(String.Format(Mc.Messages("FE00015")),
                                       Me.[GetType]().Name)
                    Else
                        '同期の場合
                        MessageBox.Show(
                            String.Format(Mc.Messages("FE00015")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00015"))
                    End If
                    Return False
                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL001_出荷ラベル"),
                                    ex,
                                    Me.[GetType]().Name)

                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL001_出荷ラベル"),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL001_出荷ラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL001_出荷ラベル")
                End If
                Return False
            Finally
                FL001rpt.Close()
                FL001rpt.Dispose()
                GC.Collect()
            End Try

            'FL004扉台車番号解放処理
            Try
                Lg.DeleteDoorMasterUpdateLocationNo(connection, Me.TerminalIdLabel.Text, outputOrderNo)
            Catch ex As Exception
                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo("FL004扉台車番号解放処理でエラーが発生しました。",
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    "FL004扉台車番号解放処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "FL004扉台車番号解放処理でエラーが発生しました。"
                End If
                Return False
            End Try

        End If

        '工程マスタ.部材Noラベルフラグ1の場合は部材Noラベル出力
        If masterValue.parts_no_label_flag.Equals("1") Then
            'WT工程かつオーダーがキャビネット部門の場合発行しない
            If wtOyaOrderNoInfo.oya_bumon_code = "0014" And Me.OrderStatusLabel.Text.Substring(0, 2) = "WT" Then
                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00031")),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    MessageBox.Show(
                            String.Format(Mc.Messages("FE00031")),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00031"))
                End If
                Return False
            End If

            '---FL006出力処理---
            Dim FL006rpt As New FL006
            Try
                '親オーダーデータ取得
                outputOrderNo = orderNoInfo.oya_order_no
                LogCommon.LogDebug(Now() + "Lg.CreateFL006Dataset Start")
                'Dim FL006Ds = Lg.CreateFL006Dataset(connection, orderNoInfo.oya_order_no, Me.KouteiIdLabel.Text)
                Dim FL006Ds = Lg.CreateFL006Dataset(connectionPrint, orderNoInfo.oya_order_no, Me.KouteiIdLabel.Text) '#12030対応
                LogCommon.LogDebug(Now() + "Lg.CreateFL006Dataset End")
                '出力対象が0件の場合、印刷処理を止める
                If (FL006Ds.Tables("FL006Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    FL006rpt.SetDataSource(FL006Ds)

                    '出力先プリンタ名を指定
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintOptions.PrinterName Start")
                    printerOptions.PrinterName = LabelPrinterName5
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintOptions.PrinterName End")

                    'クリスタルレポートをプリンタに出力する
                    LogCommon.LogDebug(Now() + "FL001rpt.PrintToPrinter Start")

                    FL006rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)
                    LogCommon.LogDebug(Now() + "FL006rpt.PrintToPrinter End")

                    '完了文言を設定
                    completeMessage = "部材ナンバーラベル"
                Else
                    'FL006の件数が0件の場合は正常扱いとする
                End If
            Catch ex As Exception
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL006_部材ナンバーラベル"),
                                    ex,
                                    Me.[GetType]().Name)

                '#12030対応
                If hidoki_flag Then
                    '非同期の場合は、メッセージボックスの表示は行わない
                    LogCommon.LogInfo(String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL006_部材ナンバーラベル"),
                                       Me.[GetType]().Name)
                Else
                    '同期の場合
                    'エラーが発生した為、イベント処理を中断する
                    MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL006_部材ナンバーラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), outputOrderNo & "のFL006_部材ナンバーラベル")
                End If
                Return False
            Finally
                FL006rpt.Close()
                FL006rpt.Dispose()
                GC.Collect()
            End Try
        End If

        '#12030対応
        If Not fs001hidokiFlag Then
            'オーダー番号入力へフォーカス移動
            Me.OrderNoTextBoxPre.Focus()
        End If

        '正常終了時にTrueを返す
        Return True

    End Function
    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS001_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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
    ''' 処理中は画面をクローズできないように制御 #12030対応
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub Form_Closing(ByVal sender As Object, ByVal e As FormClosingEventArgs) Handles MyBase.FormClosing

        '非同期処理の
        '　①オーダーNoの処理番号の数 > 処理数（印刷待ちのオーダー番号がある場合）
        '　②または、スレッド処理が実行中（True）
        If ordernosu > process_num Or threadFlg Then
            e.Cancel = True
        Else
            'マルチスレッドによりコネクションの整合性を保つため、画面を閉じる際にコネクションを閉じる 
            connection.Close()
            connectionPrint.Close()
            connectionInfoForCamDB.Close()
            '【App.Config】からのコネクションを閉じる
            connection.Dispose()
            connectionPrint.Dispose()
            connectionInfoForCamDB.Dispose()
        End If

    End Sub

    ''' <summary>
    ''' 「メニューへ戻る」ボタン押下時処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MenuButton_Click(sender As Object, e As EventArgs) Handles MenuButton.Click
        '非同期処理の
        '　①オーダーNoの処理番号の数 > 処理数（印刷待ちのオーダー番号がある場合）
        '　②または、スレッド処理が実行中（True）
        If ordernosu > process_num Or threadFlg Then
            '処理なし
        Else
            'フラグをオン
            backMenuFlg = True
            '【App.Config】からのコネクションを閉じる -->#12030対応 Form_Closingへ
            'connection.Dispose()
            '情報ログ出力
            LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                              Me.[GetType]().Name)
        End If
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


    ''' <summary>
    ''' Windowフォームアクティブ化処理
    ''' </summary>
    Private Sub ForceActiveWindow()
        If FormActivateBat Then
            '実行しているファイルのパス を取得する。ファイル名は固定
            Dim executionAsm As Reflection.Assembly = Reflection.Assembly.GetExecutingAssembly
            Dim executingPath As String = IO.Path.GetDirectoryName(New Uri(executionAsm.CodeBase).LocalPath)
            'バッチファイルを実行する。終了を待たない
            Dim oProcInfo As New ProcessStartInfo
            Dim oProc As New Process

            With oProcInfo
                .FileName = executingPath & "\ActivateMe.bat"
                .Arguments = Me.Text
                .CreateNoWindow = False
                .WindowStyle = ProcessWindowStyle.Hidden
            End With
            oProc.StartInfo = oProcInfo
            oProc.Start()
        Else
            AppActivate(Me.Text) 'Me.Activate()ではなく、batchに合わせた
            'フォアグラウンドウィンドウを作成したスレッドのIDを取得
            Dim forePid As Int32 = GetWindowThreadProcessId(GetForegroundWindow(), IntPtr.Zero.ToInt32)
            '目的のウィンドウを作成したスレッドのIDを取得
            Dim targetPid As Int32 = GetWindowThreadProcessId(Me.Handle, 0&)
            If forePid = targetPid Then Exit Sub
            Dim timeout As UInteger = 200000
            'ForegroundLockTimeoutの現在の設定を取得
            SystemParametersInfoGet(SPI_GETFOREGROUNDLOCKTIMEOUT, 0, timeout, 0)
            'ForegroundLockTimeoutの値を0にする
            SystemParametersInfoSet(SPI_SETFOREGROUNDLOCKTIMEOUT, 0, 0, 0)
            '入力処理機構にアタッチする
            AttachThreadInput(targetPid, forePid, True)
            'ウィンドウをフォアグラウンドに持ってくる
            SetForegroundWindow(Me.Handle)
            SetWindowPos(Me.Handle, HWND_TOP, 0, 0, 0, 0, SWP_NOMOVE Or SWP_NOSIZE Or SWP_SHOWWINDOW Or SWP_ASYNCWINDOWPOS)
            BringWindowToTop(Me.Handle)
            ShowWindowAsync(Me.Handle, SW_SHOW)
            SetFocus(Me.Handle)
            'ForegroundLockTimeoutの値を元に戻す
            SystemParametersInfoSet(SPI_SETFOREGROUNDLOCKTIMEOUT, 0, timeout, 0)
            'デタッチ
            AttachThreadInput(targetPid, forePid, False)
        End If
    End Sub

    Private Sub ReprintCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles ReprintCheckBox.CheckedChanged
        OrderNoTextBoxPre.Focus()
    End Sub

    ''' <summary>
    ''' 非同期処理用のクラス  #12030対応
    ''' </summary>
    Public Class Ordnoinfo
        Private orderNo As String
        Private shoriKbn As String
        Private reprtChk As Boolean

        Public Sub SetOrdnoinfo(ByVal item1 As String, ByVal item2 As String, ByVal item3 As Boolean)
            orderNo = item1
            shoriKbn = item2
            reprtChk = item3
        End Sub

        Public Property Order_No() As String
            Get
                Return orderNo
            End Get
            Set(ByVal value As String)
                orderNo = value
            End Set
        End Property

        Public Property Shori_Kbn() As String
            Get
                Return shoriKbn
            End Get
            Set(ByVal value As String)
                shoriKbn = value
            End Set
        End Property

        Public Property Prt_chk() As Boolean
            Get
                Return reprtChk
            End Get
            Set(ByVal value As Boolean)
                reprtChk = value
            End Set
        End Property

    End Class


    ''' <summary>
    ''' フォームロードイベント #12030対応
    ''' </summary>
    Private Sub FS001_01Form_Load(sender As Object, e As EventArgs) Handles Me.Load

        'タイマコールバック関数
        'TimerEventを実行するタイマを生成
        Dim timerDelegate As TimerCallback = New TimerCallback(AddressOf TimerEvent)
        '待機時間：0msec、呼び出し間隔時間：1000*1msecのタイマ生成（コールバック関数の設定）
        '開発時は処理確認のため、30などに指定
        mtimer = New Timer(timerDelegate, Nothing, 0, 1000 * 1)

    End Sub

    ''' <summary>
    ''' System.Threading.Timer からの呼び出しを処理するメソッド #12030対応
    ''' </summary>
    ''' <param name="state">このデリゲートで呼び出されたメソッドに関連するアプリケーション固有の情報を格納するオブジェクト</param>
    Private Sub TimerEvent(ByVal state As Object)

        Dim strArrays As String = "-1"
        Dim strOrdno As String = ""
        Dim strShorikbn As String = ""

        'Logic.vbの整合性を保つため、マルチスレッド処理中ではない場合のみ実行
        If Not threadFlg Then
            'オーダーNoの処理番号の数 > 処理数（印刷待ちのオーダー番号がある場合） 
            If ordernosu > process_num Then
                '処理数（処理済）をカウントアップ
                process_num = process_num + 1
                '処理対象の情報として格納
                strOrdno = ordernoinfo(process_num).Order_No
                strArrays = process_num.ToString()
                strShorikbn = ordernoinfo(process_num).Shori_Kbn
            Else
                '処理対象がないため処理を行わない
                Exit Sub
            End If

            '印刷処理
            Invoke(New SetMeisaiTextDelegate(AddressOf SetMeisaiText),
                   New Object() {strOrdno, strArrays, strShorikbn})
        End If
    End Sub

    ' ラベル表示デリゲート宣言 #12030対応
    Private Delegate Sub SetMeisaiTextDelegate(ByVal strText As String, ByVal iiarray As String, ByVal kbn As String)

    ''' <summary>
    ''' 明細表示 #12030対応
    ''' </summary>
    ''' <param name="strText">表示対象のオーダー番号</param>
    Private Sub SetMeisaiText(ByVal strText As String, ByVal iiarray As String, ByVal kbn As String)
        ''Me.MessageLabel.Text = strText
        Dim intArrays = Integer.Parse(iiarray)
        If intArrays > -1 Then

            '工程が「品揃・別梱」で、再印刷で無い場合の処理
            If kbn.Equals("1") Then
                'マルチスレッド処理管理フラグをON（マルチスレッド処理開始）
                threadFlg = True
                'オーダー番号の処理を非同期にする(待たずに先に進む)
                LogCommon.LogDebug(Now() + "ShoriAsync1 Start " + strText + " " + iiarray)
                Dim task1 As Task = ShoriAsync1(strText, intArrays)
                LogCommon.LogDebug(Now() + "ShoriAsync1 End")

                '上記以外の処理
            ElseIf kbn.Equals("2") Then
                'マルチスレッド処理管理フラグをON（マルチスレッド処理開始）
                threadFlg = True
                'オーダー番号の処理を非同期にする(待たずに先に進む)
                LogCommon.LogDebug(Now() + "ShoriAsync2 Start " + strText + " " + iiarray)
                Dim task1 As Task = ShoriAsync2(strText, intArrays)
                LogCommon.LogDebug(Now() + "ShoriAsync2 End")
            End If

        End If

    End Sub

    ''' <summary>
    ''' 非同期印刷処理 ExecEnterProccessShinazoroe  #12030対応
    ''' </summary>
    ''' <param name="ordernoin">処理対象のオーダー番号</param>
    ''' <param name="iiarrayin">オーダー番号の処理番号</param>
    Public Async Function ShoriAsync1(ByVal ordernoin As String, ByVal iiarrayin As Integer) As Task
        Dim task As Task = task.Run(
                Sub()
                    Try
                        '全角文字の入力チェック
                        If Not (System.Text.RegularExpressions.Regex.IsMatch(ordernoin, "^[a-zA-Z0-9]+$")) Then
                            '非同期処理のため、メッセージボックスの表示は行わない
                            'その他のエラーとして処理結果を追記
                            SetResultMsg(ordernoin, "2")
                            '詳細明細グリッドビューには追加しない
                            Exit Sub
                        End If

                        '入力値ログ出力
                        Dim sb As New System.Text.StringBuilder()
                        sb.AppendLine("実行されました")
                        sb.AppendLine("【入力値】")
                        sb.AppendFormat("オーダーNo：{0}", ordernoin)
                        LogCommon.LogInfo(sb.ToString(),
                              Me.[GetType]().Name)

                        LogCommon.LogDebug(Now() + "ExecEnterProccessCheck Start")

                        If Not (ExecEnterProccessCheck(ordernoin)) Then
                            '処理途中で異常が発生した場合は処理を中断する
                            'その他のエラーとして処理結果を追記
                            SetResultMsg(ordernoin, "2")
                            '詳細明細グリッドビューには追加しない
                            Exit Sub
                        End If
                        LogCommon.LogDebug(Now() + "ExecEnterProccessCheck End")

                        Dim Lg As FS001_01Logic = New FS001_01Logic
                        Dim FS001_01Ds As DataSet = New DataSet
                        Dim orderNoList As EnumerableRowCollection
                        '対象のorder_no取得
                        FS001_01Ds = Lg.GetOrderNosShinazoroe(connectionPrint, ordernoin)
                        If FS001_01Ds.Tables(0).Rows.Count > 0 Then

                            Dim elmordinfo As Ordnoinfo = Nothing
                            Dim loopordinfo(-1) As Ordnoinfo
                            Dim loopordernosu As Integer = -1

                            If iiarrayin > -1 Then
                                elmordinfo = ordernoinfo(iiarrayin)
                            Else
                                'その他のエラーとして処理結果を追記
                                SetResultMsg(ordernoin, "2")
                                '詳細明細グリッドビューには追加しない
                                Exit Sub
                            End If

                            orderNoList = From en In FS001_01Ds.Tables(0).AsEnumerable()
                                          Select en
                            'オーダー番号を1件づつ処理する
                            For Each orderNoLoop As System.Data.DataRow In orderNoList
                                LogCommon.LogDebug(Now() + "execEnterProcessSub 1 Start " + orderNoLoop("order_no"))

                                Dim ordnoin As Ordnoinfo = New Ordnoinfo()
                                Dim wprtchk As Boolean = elmordinfo.Prt_chk
                                ordnoin.SetOrdnoinfo(orderNoLoop("order_no"), "0", wprtchk)
                                'オーダーNoの処理番号をカウントアップ
                                loopordernosu = loopordernosu + 1 '0,1,2,,,
                                ReDim Preserve loopordinfo(loopordernosu)
                                '非同期処理の情報管理クラスにセット
                                loopordinfo(loopordernosu) = ordnoin

                                Dim Result As String = execEnterProcessSub(loopordinfo(loopordernosu), orderNoLoop("order_no"), Lg, loopordernosu)
                                '処理結果を追記
                                If Result.Equals("0") Then
                                    '詳細明細グリッドビューに追加
                                    SearchAndOutput(orderNoLoop("order_no"), False)
                                    '正常終了の場合は、処理結果に追記しない
                                Else
                                    'エラーとして処理結果を追記
                                    SetResultMsg(orderNoLoop("order_no"), Result)
                                    '詳細明細グリッドビューに追加しない
                                End If
                                LogCommon.LogDebug(Now() + "execEnterProcessSub 1 End")
                            Next
                        End If

                    Catch ex As Exception
                        'その他のエラーとして処理結果を追記
                        SetResultMsg(ordernoin, "2")
                    Finally
                        'マルチスレッド処理管理フラグをOFF（マルチスレッド処理終了）
                        threadFlg = False
                    End Try
                End Sub
            )
        Await task

    End Function

    ''' <summary>
    ''' 非同期印刷処理 ExecEnterProccess  #12030対応
    ''' </summary>
    ''' <param name="ordernoin">処理対象のオーダー番号</param>
    ''' <param name="iiarrayin">オーダー番号の処理番号</param>
    Public Async Function ShoriAsync2(ByVal ordernoin As String, ByVal iiarrayin As Integer) As Task
        Dim task As Task = task.Run(
                Sub()
                    Try
                        '全角文字の入力チェック
                        If Not (System.Text.RegularExpressions.Regex.IsMatch(ordernoin, "^[a-zA-Z0-9]+$")) Then
                            '非同期処理のため、メッセージボックスの表示は行わない
                            'その他のエラーとして処理結果を追記
                            SetResultMsg(ordernoin, "2")
                            '詳細明細グリッドビューには追加しない
                            Exit Sub
                        End If

                        '入力値ログ出力
                        Dim sb As New System.Text.StringBuilder()
                        sb.AppendLine("実行されました")
                        sb.AppendLine("【入力値】")
                        sb.AppendFormat("オーダーNo：{0}", ordernoin)
                        LogCommon.LogInfo(sb.ToString(),
                              Me.[GetType]().Name)

                        LogCommon.LogDebug(Now() + "ExecEnterProccessCheck Start")

                        If Not (ExecEnterProccessCheck(ordernoin)) Then
                            '処理途中で異常が発生した場合は処理を中断する
                            'その他のエラーとして処理結果を追記
                            SetResultMsg(ordernoin, "2")
                            '詳細明細グリッドビューには追加しない
                            Exit Sub
                        End If
                        LogCommon.LogDebug(Now() + "ExecEnterProccessCheck End")

                        Dim Lg As FS001_01Logic = New FS001_01Logic
                        Dim LoopFlg As Boolean = False
                        Dim FS001_01Ds As DataSet = New DataSet
                        Dim orderNoList As EnumerableRowCollection

                        '1.入力されたオーダー番号が'E'で始まらない
                        '2.入力されたオーダー番号の末尾が'9999'
                        If Not ordernoin.StartsWith("E") And ordernoin.EndsWith("9999") Then
                            '対象のorder_no取得
                            FS001_01Ds = Lg.GetOrderNos(connectionPrint, ordernoin)
                            LoopFlg = True
                        Else
                            LoopFlg = False
                        End If

                        If LoopFlg Then
                            Dim elmordinfo As Ordnoinfo = Nothing
                            Dim loopordinfo(-1) As Ordnoinfo
                            Dim loopordernosu As Integer = -1

                            If iiarrayin > -1 Then
                                elmordinfo = ordernoinfo(iiarrayin)
                            Else
                                'その他のエラーとして処理結果を追記
                                SetResultMsg(ordernoin, "2")
                                '詳細明細グリッドビューには追加しない
                                Exit Sub
                            End If

                            'データソースより取得した項目「order_no」をリストに格納する
                            orderNoList = From en In FS001_01Ds.Tables(0).AsEnumerable()
                                          Select en
                            'オーダー番号を1件づつ処理する
                            For Each orderNoLoop As System.Data.DataRow In orderNoList
                                LogCommon.LogDebug(Now() + "execEnterProcessSub 1 Start " + orderNoLoop("order_no"))

                                Dim ordnoin As Ordnoinfo = New Ordnoinfo()
                                Dim wprtchk As Boolean = elmordinfo.Prt_chk
                                ordnoin.SetOrdnoinfo(orderNoLoop("order_no"), "0", wprtchk)
                                'オーダーNoの処理番号をカウントアップ
                                loopordernosu = loopordernosu + 1 '0,1,2,,,
                                ReDim Preserve loopordinfo(loopordernosu)
                                '非同期処理の情報管理クラスにセット
                                loopordinfo(loopordernosu) = ordnoin

                                Dim Result As String = execEnterProcessSub(loopordinfo(loopordernosu), orderNoLoop("order_no"), Lg, loopordernosu)
                                '処理結果を追記
                                If Result.Equals("0") Then
                                    '詳細明細グリッドビューに追加
                                    SearchAndOutput(orderNoLoop("order_no"), False)
                                    '正常終了の場合は、処理結果に追記しない
                                Else
                                    'エラーとして処理結果を追記
                                    SetResultMsg(orderNoLoop("order_no"), Result)
                                    '詳細明細グリッドビューには追加しない
                                End If

                                LogCommon.LogDebug(Now() + "execEnterProcessSub 1 End")
                            Next

                        Else
                            '画面入力されたオーダー番号を処理する
                            LogCommon.LogDebug(Now() + "execEnterProcessSub 2 Start " + ordernoin)

                            Dim Result As String = execEnterProcessSub(ordernoinfo(iiarrayin), ordernoin, Lg, iiarrayin)
                            '処理結果を追記
                            If Result.Equals("0") Then
                                '詳細明細グリッドビューに追加
                                SearchAndOutput(ordernoin, False)
                                '正常終了の場合は、処理結果に追記しない
                            Else
                                'その他のエラーとして処理結果を追記
                                SetResultMsg(ordernoin, Result)
                                '詳細明細グリッドビューには追加しない
                            End If

                            LogCommon.LogDebug(Now() + "execEnterProcessSub 2 End")
                        End If

                    Catch ex As Exception
                        'その他のエラーとして処理結果を追記
                        SetResultMsg(ordernoin, "2")
                    Finally
                        'マルチスレッド処理管理フラグをOFF（マルチスレッド処理終了）
                        threadFlg = False
                    End Try
                End Sub
            )
        Await task

    End Function

    ''' <summary>
    ''' 処理結果の更新 #12030対応
    ''' ''' </summary>
    ''' <param name="orderno">オーダーNo</param>
    ''' <param name="error_kbn">エラー区分 1：処理済、2：その他のエラー</param>
    Private Sub SetResultMsg(ByVal orderno As String, ByVal error_kbn As String)

        error_kbn = "1" '指摘(2022.11.14分)の対応
        Try
            '呼び出しスレッドとスレッドIDが異なる場合
            If Me.MessageLabel.InvokeRequired Then
                Invoke(New SetResultMsgDelegate(AddressOf SetResultMsg),
                   New Object() {orderno, error_kbn})
            Else
                'エラー（False）の場合
                If error_kbn.Equals("1") Then
                    '正常終了の場合
                    '1個目の場合
                    If processed_Orderno.Equals("") Then
                        processed_Orderno = orderno
                    Else
                        'カンマ区切りで追記
                        processed_Orderno = processed_Orderno & "," & orderno
                        'MessageLabelに表示可能なオーダー番号のバイト数(164)まで整える
                        'バイト数超える場合は古いオーダー番号（先頭）を削除
                        processed_Orderno = Str_Remove(processed_Orderno, ",", 0, msg_Byte)
                    End If
                ElseIf error_kbn.Equals("2") Then
                    '1個目の場合
                    If others_Orderno.Equals("") Then
                        others_Orderno = orderno
                    Else
                        'カンマ区切りで追記
                        others_Orderno = others_Orderno & "," & orderno
                        'MessageLabelに表示可能なオーダー番号のバイト数(164)まで整える
                        'バイト数超える場合は古いオーダー番号（先頭）を削除
                        others_Orderno = Str_Remove(others_Orderno, ",", 0, msg_Byte)
                    End If
                End If
                '処理結果の更新
                Me.MessageLabel.Text = processed_Msg & processed_Orderno & vbCrLf & others_Msg & others_Orderno
            End If

        Catch ex As Exception
            LogCommon.LogError(orderno & "の処理結果の追記でエラーが発生しました。",
                                    ex,
                                    Me.[GetType]().Name)
            '非同期処理のため、メッセージボックスの表示は行わない

        End Try

    End Sub

    '処理結果の更新デリゲート宣言 #12030対応
    Private Delegate Sub SetResultMsgDelegate(ByVal orderno As String, ByVal error_kbn As String)

    ''' <summary>
    ''' バイト数指定の特定文字切り取り #12030対応
    ''' </summary>
    ''' <param name="iiarrayin">対象の文字列</param>
    ''' <param name="iiarrayin">区切り文字</param>
    ''' <param name="iiarrayin">削除開始位置</param>
    ''' <param name="iiarrayin">表示上限バイト数</param>
    Private Function Str_Remove(ByVal str As String, ByVal Remove_str As String, ByVal startIndex As Integer, ByVal byte_int As Integer) As String

        Dim len_Str As Integer = 0
        Dim end_for As Integer = 0
        Dim result_str As String = String.Empty

        'バイト数を取得
        len_Str = System.Text.Encoding.GetEncoding("UTF-8").GetByteCount(str)
        '区切り文字の数を取得（処理エラーを防ぐため、Forの条件とする）
        end_for = str.Length - str.Replace(Remove_str, "").Length

        '表示可能なバイト数になるまで、先頭から削除
        If len_Str > byte_int Then
            '変換対象を格納
            result_str = str
            '区切り文字の数分繰り返し処理
            For i = 0 To end_for
                '最初の区切り文字の位置を取得
                Dim index As Integer = result_str.IndexOf(Remove_str)
                '先頭から区切り文字の位置までを削除
                result_str = result_str.Remove(0, index + 1)
                'バイト数を取得
                len_Str = System.Text.Encoding.GetEncoding("UTF-8").GetByteCount(result_str)

                'バイト数に収まらない場合、処理終了
                If len_Str > byte_int Then
                    '次の先頭オーダー番号削除へ
                Else
                    'バイト数以内に収まる場合、処理終了
                    Exit For
                End If
            Next
        Else
            'バイト数以内であれば、何もしない
            result_str = str
        End If

        Return result_str

    End Function

    '処理件数の表示 #12030 2022.11.18
    Private Sub SetShoriNum(ByVal shoriNum As Integer)
        Try
            '呼び出しスレッドとスレッドIDが異なる場合
            If Me.MessageLabel.InvokeRequired Then
                Invoke(New SetShoriNumDelegate(AddressOf SetShoriNum), New Object() {shoriNum})
            Else
                '処理結果の更新
                Me.TranCountTextBox.Text = shoriNum.ToString()
            End If

        Catch ex As Exception
            LogCommon.LogError("処理結果件数の表示でエラーが発生しました。", ex, Me.[GetType]().Name)
            '非同期処理のため、メッセージボックスの表示は行わない

        End Try
    End Sub

    ''' <summary>
    ''' データテーブルの重複削除
    ''' </summary>
    ''' <param name="dt">対象のデータテーブル</param>
    ''' <param name="col">重複削除対象カラム</param>
    ''' <returns></returns>
    Private Function DistinctTransactionLog(ByVal dt As DataTable, ByVal col As String) As DataTable

        ' DataViewへいったん格納
        Dim dvDist As DataView = New DataView(dt)
        ' dataviewをテーブルに変換することで重複削除
        Dim dtDist As DataTable = dvDist.ToTable(True, col)

        Return dtDist
    End Function

    '処理件数の更新デリゲート宣言 #12030 2022.11.18
    Private Delegate Sub SetShoriNumDelegate(ByVal shoriNum As Integer)
End Class


