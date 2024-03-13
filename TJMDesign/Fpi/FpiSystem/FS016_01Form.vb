Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.Data.SqlClient

Public Class FS016_01Form


#Region "固定値、クラス内ローカル関数"
    '固定値
    Private Const OUTPUTRADIOBUTTON_0 = ""
    Private Const OUTPUTRADIOBUTTON_1 = "品揃部品出庫リスト"
    Private Const OUTPUTRADIOBUTTON_2 = "キャビネット付属部品別梱明細表"

    Private Const INPUTNUMBERTYPE_0 = "受注番号"
    Private Const INPUTNUMBERTYPE_1 = "品目番号"

    'フォームで扱うDataTable
    Dim outputComboBoxDataTable As New FS009_01Ds.OutputComboBoxDataTable
    Dim deliveryComboBoxDatatable As New FS009_01Ds.DeliveryComboBoxDataTable

    Dim connection As New SqlClient.SqlConnection
    Dim connectionInfoForCamDB As New SqlClient.SqlConnection
    Dim A4PrinterName As String
    Dim LabelPrinterName1 As String

    Dim Mc As MessageCommon = New MessageCommon

    '出荷日
    Dim shukkaDate As String = ""

    'オーダー区分
    Dim orderTypeFlg As Integer = 0

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

    'QR案内書用画像ファイル
    Dim qrGazofile As String

#End Region


#Region "画面イベント"

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS016_01Form_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI Ver." & My.Application.Info.Version.ToString()

        '画面名の設定
        Me.Text = "資材出庫リスト一括印刷"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)


        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text
        LabelPrinterName1 = Me.LabelPrinterNameLabel1.Text

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
        connectionInfoForCamDB = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfoForCAMDatabase").ConnectionString)

        '【App.Config】からQR案内書用画像ファイルを得る
        qrGazofile = ConfigurationManager.AppSettings("QRGUIDE_GazoFile")

        '画面初期化
        Me.Init()
    End Sub

    ''' <summary>
    ''' 出荷日変更イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ShukkaDateTimePicker_ValueChanged(sender As Object, e As EventArgs) Handles ShukkaDateTimePicker.ValueChanged
        Try
            'Dim Lg As FS016_01Logic = New FS016_01Logic
            'Dim Mc As MessageCommon = New MessageCommon

            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor

            '画面情報取得
            shukkaDate = Me.ShukkaDateTimePicker.Value.ToString("yyyy-MM-dd")

            Return

        Catch ex As Exception
            LogCommon.LogError("画面表示でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
            "画面表示でエラーが発生しました。",
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "画面表示でエラーが発生しました。"
        Finally
            Me.Cursor = Cursors.Default
        End Try

    End Sub

#End Region

    ''' <summary>
    ''' 画面初期化処理
    ''' </summary>
    Private Sub Init()
        '出荷日
        Me.ShukkaDateTimePicker.Value = Date.Now

        '出力対象
        Me.OutputRadioButton1.Checked = False
        Me.OutputRadioButton1.Enabled = True
        Me.OutputRadioButton2.Checked = True
        Me.OutputRadioButton2.Enabled = True

        '商品区分
        Me.ShohinRadioButton1.Checked = True
        Me.ShohinRadioButton2.Checked = False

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

        'ラジオボタンで選択された値を取得
        Dim selOutputRadioButton = 0

        If Me.OutputRadioButton1.Checked Then
            '出力対象「品揃」選択
            selOutputRadioButton = 1
        Else
            '出力対象「別梱パーツ」選択
            selOutputRadioButton = 2
        End If

        If Me.ShohinRadioButton1.Checked Then
            '商品区分「キッチン」選択
            orderTypeFlg = 1
        Else
            '商品区分「収納」選択
            orderTypeFlg = 2
        End If


        '印刷日時
        Dim dTime As String = DateTime.Now.ToString
        Dim salesOrderNoList As EnumerableRowCollection

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        '---ラジオボタンの値から分岐処理---
        Dim Lg As FS016_01Logic = New FS016_01Logic
        Select Case selOutputRadioButton
            '出力対象「品揃」選択時
            Case 1

                '情報ログ出力
                LogCommon.LogInfo("品揃" & "を出力",
                          Me.[GetType]().Name)

                Dim ds As DataSet = New DataSet
                Dim orderNoList As EnumerableRowCollection


                '---検索処理---
                Try
                    ds = Lg.SelOrderNo(connection, Me.ShukkaDateTimePicker.Value.ToShortDateString, orderTypeFlg)
                    orderNoList = From en In ds.Tables(0).AsEnumerable()
                                  Select en

                    '対象オーダー番号存在確認
                    If orderNoList.Cast(Of DataRow).Count() <= 0 Then
                        MessageBox.Show(
                            String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書")

                        'カーソルを通常状態とする
                        Cursor.Current = Cursors.Default

                        'イベント処理を中断する
                        Exit Sub
                    End If
                Catch ex As Exception
                    LogCommon.LogError("品揃" & ":" & "検索時にエラーが発生しました。検索処理を中断します。",
                                       ex,
                                       Me.[GetType]().Name)
                    MessageBox.Show(
                            "品揃" & ":" & "検索時にエラーが発生しました。検索処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "品揃" & ":" & "検索時にエラーが発生しました。検索処理を中断します。"

                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default

                    'エラーが発生した為、イベント処理を中断する
                    Exit Sub
                End Try

                '---FR006出力処理---
                Try
                    Dim FR006rpt As New FR006
                    'データ取得
                    'パラメータ shinazoroeType=0で設定
                    Dim FR006Ds = Lg.CreateFR006Dataset(connection, ds.Tables(0), 0)
                    '出力対象が0件の場合、印刷処理を止める
                    If (FR006Ds.Tables("FR006Dt").Rows.Count > 0) Then
                        'クリスタルレポートのデータソースにデータセット
                        FR006rpt.SetDataSource(FR006Ds)
                        '出力先プリンタ名を指定
                        FR006rpt.PrintOptions.PrinterName = A4PrinterName
                        'クリスタルレポートをプリンタに出力する
                        FR006rpt.PrintToPrinter(1, False, 0, 0)
                    Else
                        MessageBox.Show(
                            String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書")

                        'カーソルを通常状態とする
                        Cursor.Current = Cursors.Default

                        '戻り値が0件の為、処理を中断する
                        Exit Sub
                    End If
                Catch ex As Exception
                    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR006_品揃え部品出庫リスト発行指示書"),
                                       ex,
                                       Me.[GetType]().Name)
                    MessageBox.Show(
                            String.Format(Mc.Messages("FE00029"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR006_品揃え部品出庫リスト発行指示書")

                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default

                    'エラーが発生した為、イベント処理を中断する
                    Exit Sub
                End Try

                'カーソルを待機状態とする
                Cursor.Current = Cursors.WaitCursor


                'カーソルを待機状態とする
                Cursor.Current = Cursors.WaitCursor

                '---オーダー状況の更新---
                Try
                    Lg.UpdateOrderNo(connection, Me.TerminalIdLabel.Text, ds.Tables(0))
                Catch ex As Exception
                    LogCommon.LogError("品揃" & ":" & "オーダー状況の更新でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
                    MessageBox.Show(
                        "品揃" & ":" & "オーダー状況の更新でエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "品揃" & ":" & "オーダー状況の更新でエラーが発生しました。"

                End Try

                'FC002_オーダー状況ステータス変更クラスを呼び出す
                Dim fc002 As FC002 = New FC002

                Try
                    't_user_taransaction_logの更新
                    fc002.UpdateUserTransactionLogStatus(connection, Me.TerminalIdLabel.Text, "t_seizo_order", "order_status", 15, ds.Tables(0))
                Catch ex As Exception
                    Throw ex
                End Try


                Try
                    'AS400データ更新処理 
                    Lg.UpdateAs400Data(connection, ds.Tables(0))
                Catch ex As Exception
                    LogCommon.LogError("品揃" & ":" & "AS400データ更新処理でエラーが発生しました。",
                                               ex,
                                               Me.[GetType]().Name)
                    MessageBox.Show(
                                "品揃" & ":" & "AS400データ更新処理でエラーが発生しました。",
                                "エラー",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "品揃" & ":" & "オーダー状況の更新でエラーが発生しました。"

                End Try



            '出力対象「別梱パーツ」選択時
            Case 2
                '情報ログ出力
                LogCommon.LogInfo(OUTPUTRADIOBUTTON_2 & "を出力",
                          Me.[GetType]().Name)

                '---FR011出力処理---
                Dim FR011rpt As New FR011
                Try

                    'FC002_オーダー状況ステータス変更クラスを呼び出す
                    Dim fc002 As FC002 = New FC002

                    Dim FS016_02Ds As DataSet = New DataSet

                    '対象のsales_order_no取得
                    FS016_02Ds = Lg.CreateFS016_02SelOrderNoQuery(connection, shukkaDate, orderTypeFlg)

                    If FS016_02Ds.Tables(0).Rows.Count = 0 Then
                        Me.MessageLabel.Text = OUTPUTRADIOBUTTON_1 & String.Format(Mc.Messages("FI00009"), "FR011_キャビネット付属部品梱包明細表")
                        'カーソルを通常状態とする
                        Cursor.Current = Cursors.Default
                        Exit Sub
                    End If

                    salesOrderNoList = From en In FS016_02Ds.Tables(0).AsEnumerable()
                                       Select en

                    '受注番号を1件づつFR011+FR027で印刷
                    For Each salesOrderNo As System.Data.DataRow In salesOrderNoList

                        'FR027カウント取得
                        Dim cntFR027Ds = Lg.CreateFR027Dataset(connection, salesOrderNo)
                        'QRページ判定フラグ
                        Dim QRPrintFlg As Boolean = False
                        'FR027の出力対象がある場合、
                        If (cntFR027Ds.Tables("FR027Dt").Rows.Count > 0) Then
                            QRPrintFlg = True
                            '暫定対応　QRコード取得API向き先変更※向き先を変えても表示されないため、一旦DLしてからファイルパスにて表示
                            Dim strOrdno As String
                            strOrdno = cntFR027Ds.Tables("FR027Dt").Rows(0)("sf_order_no")
                            My.Computer.Network.DownloadFile("https://image-charts.com/chart?chs=150x150&cht=qr&chl=https://www.kitchenhouse.jp/customer/qrlogin.php?user_id=" & strOrdno, "C:\FPI\FR027temp_" & strOrdno & ".png", "", "", False, 60000, True)
                        End If

                        'データ取得
                        Dim FR011Ds = Lg.CreateFR011Dataset(connection, salesOrderNo, QRPrintFlg)
                        '出力対象が0件の場合、印刷処理を止める
                        If (FR011Ds.Tables("FR011Dt").Rows.Count > 0) Then
                            'クリスタルレポートのデータソースにデータセット
                            FR011rpt.SetDataSource(FR011Ds)
                            '出力先プリンタ名を指定
                            FR011rpt.PrintOptions.PrinterName = A4PrinterName
                            'クリスタルレポートをプリンタに出力する
                            FR011rpt.PrintToPrinter(1, False, 0, 0)

                            Dim orderNo9999 As String
                            Dim orderStatusDs As DataSet = New DataSet
                            Dim orderStatusUpdate As Boolean = False

                            For i As Integer = 9 To 5 Step -1

                                'オーダー番号 + '9999'
                                orderNo9999 = salesOrderNo("sales_order_no") & "99" & i.ToString() & "9"


                                'オーダーステータス取得
                                orderStatusDs = Lg.GeOrderStatus(connection, orderNo9999)

                                If orderStatusDs.Tables(0).Rows.Count > 0 Then

                                    ''AS400プロシージャ用DS作成
                                    'Dim ds As DataSet = New DataSet
                                    'Dim Dt As DataTable = New DataTable("order_no_tt")
                                    'Dt.Columns.Add("order_no")
                                    'Dt.Rows.Add(orderNo9999)
                                    'ds.Tables.Add(Dt)


                                    'オーダーステータス更新判定 '10'→'20'
                                    If orderStatusDs.Tables(0).Rows(0).Field(Of String)("order_status") = "10" Then
                                        orderStatusUpdate = True
                                    End If

                                    Try
                                        'オーダーの更新 （印刷日時,オーダーステータス）
                                        Lg.UpdateOrderFR011(connection, orderNo9999, dTime, Me.TerminalIdLabel.Text, orderStatusUpdate)
                                    Catch ex As Exception
                                        Throw ex
                                    End Try

                                    Try
                                        't_user_taransaction_logの更新
                                        fc002.UpdateUserTransactionLogStatus(connection, Me.TerminalIdLabel.Text, "t_seizo_order", "shukko_list_print_dt", dTime, orderNo9999)
                                    Catch ex As Exception
                                        Throw ex
                                    End Try

                                    Try
                                        'AS400データ更新処理　（ASのワークテーブルにオーダー番号を挿入）
                                        fc002.UpdateAs400Data_Scalar(connection, "usp_fs016_fr011_insert", "@order_no", orderNo9999)
                                    Catch ex As Exception
                                        Throw ex
                                    End Try

                                    'Dt = Nothing
                                    'ds = Nothing

                                End If

                                orderStatusDs = Nothing
                            Next i

                            '---FR027出力処理---
                            Dim FR027rpt As New FR027

                            Try

                                'データ取得
                                Dim FR027Ds = Lg.CreateFR027Dataset(connection, salesOrderNo)
                                '出力対象が0件の場合、印刷処理を止める
                                If (FR027Ds.Tables("FR027Dt").Rows.Count > 0) Then
                                    'クリスタルレポートのデータソースにデータセット
                                    FR027rpt.SetDataSource(FR027Ds)
                                    'Refreshの後にパラメタに値を設定する。
                                    FR027rpt.Refresh()
                                    FR027rpt.SetParameterValue("qrGazoFile", qrGazofile)
                                    '出力先プリンタ名を指定
                                    FR027rpt.PrintOptions.PrinterName = A4PrinterName
                                    'クリスタルレポートをプリンタに出力する
                                    FR027rpt.PrintToPrinter(1, False, 0, 0)
                                    'Me.MessageLabel.Text = OUTPUTRADIOBUTTON_2 & "FR027_お客様Webページ案内書の出力を終了しました。"

                                    'Else
                                    'メッセージ出力なり、ログ出力なりを実装する
                                    'Me.MessageLabel.Text = OUTPUTRADIOBUTTON_2 & String.Format(Mc.Messages("FI00009"), "FR027_お客様Webページ案内書")
                                End If

                                FR027rpt.Close()
                                FR027rpt.Dispose()
                                GC.Collect()

                            Catch ex As Exception
                                'エラーが発生した為、イベント処理を中断する
                                'メッセージ出力なり、ログ出力なりを実装する
                                LogCommon.LogError(OUTPUTRADIOBUTTON_2 & String.Format(Mc.Messages("FE00029"), "FR027_お客様Webページ案内書"),
                                       ex,
                                       Me.[GetType]().Name)
                                Me.MessageLabel.Text = OUTPUTRADIOBUTTON_2 & String.Format(Mc.Messages("FE00029"), "FR027_お客様Webページ案内書")
                                'カーソルを通常状態とする
                                Cursor.Current = Cursors.Default
                                Exit Sub 'Sub を抜けるか、次のループに進むか
                            End Try

                        Else
                            'メッセージ出力なり、ログ出力なりを実装する
                            Me.MessageLabel.Text = OUTPUTRADIOBUTTON_2 & String.Format(Mc.Messages("FI00009"), "FR011_キャビネット付属部品梱包明細表")
                            LogCommon.LogInfo(Me.MessageLabel.Text, Me.[GetType]().Name)
                            'カーソルを通常状態とする
                            'Cursor.Current = Cursors.Default

                        End If
                    Next

                    Try
                        'AS400データ更新処理　（ASのワークテーブルを元ににオーダーを更新）
                        fc002.UpdateAs400Data_Scalar(connection, "usp_fs016_fr011_update", "@terminal_id", Me.TerminalIdLabel.Text)
                    Catch ex As Exception
                        Throw ex
                    End Try

                    Me.MessageLabel.Text = OUTPUTRADIOBUTTON_2 & "FR011_キャビネット付属部品梱包明細表の出力を終了しました。"

                Catch ex As Exception
                    'エラーが発生した為、イベント処理を中断する
                    'メッセージ出力なり、ログ出力なりを実装する
                    LogCommon.LogError(OUTPUTRADIOBUTTON_2 & String.Format(Mc.Messages("FE00029"), "FR011_キャビネット付属部品梱包明細表"),
                                       ex,
                                       Me.[GetType]().Name)
                    Me.MessageLabel.Text = OUTPUTRADIOBUTTON_2 & String.Format(Mc.Messages("FE00029"), "FR011_キャビネット付属部品梱包明細表")

                    Exit Sub 'Sub を抜けるか、次のループに進むか
                Finally
                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default
                End Try

                FR011rpt.Close()
                FR011rpt.Dispose()
                GC.Collect()



        End Select

    End Sub


End Class
