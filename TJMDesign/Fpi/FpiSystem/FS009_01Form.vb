Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon

Public Class FS009_01Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Private Const OUTPUTCOMBOBOX_0 = ""
    Private Const OUTPUTCOMBOBOX_1 = "別梱パーツ出庫リスト"
    Private Const OUTPUTCOMBOBOX_2 = "品揃部品出庫リスト"
    Private Const OUTPUTCOMBOBOX_3 = "かんばん部品出庫リスト"

    Private Const DELIVERYCOMBOBOX_0 = ""
    Private Const DELIVERYCOMBOBOX_1 = "ｷｬﾋﾞﾈｯﾄ組立"
    Private Const DELIVERYCOMBOBOX_2 = "扉・パネル"
    Private Const DELIVERYCOMBOBOX_3 = "ﾜｰｸﾄｯﾌﾟ"
    Private Const DELIVERYCOMBOBOX_4 = "2F組立ﾋﾟｯｷﾝｸﾞ"

    Private Const INPUTNUMBERTYPE_0 = "受注番号"
    Private Const INPUTNUMBERTYPE_1 = "品目番号"



    'フォームで扱うDataTable
    Dim outputComboBoxDataTable As New FS009_01Ds.OutputComboBoxDataTable
    Dim deliveryComboBoxDatatable As New FS009_01Ds.DeliveryComboBoxDataTable

    Dim connection As New SqlClient.SqlConnection
    Dim A4PrinterName As String
    Dim LabelPrinterName1 As String

    '出力対象コンボボックスの変更前の値
    Dim outputComboBoxNowStr As String

    'FL001用工程ID
    Dim kouteiId As String

    Dim Mc As MessageCommon = New MessageCommon

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

    'QR案内書用画像ファイル
    Dim qrGazofile As String

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS009_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS009_01"
        '画面名の設定
        Me.Text = "資材出庫リスト印刷画面"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text
        LabelPrinterName1 = Me.LabelPrinterNameLabel1.Text

        '出力対象コンボボックスの初期設定
        Dim DataRow = outputComboBoxDataTable.NewRow()
        DataRow("ID") = 0
        DataRow("Value") = OUTPUTCOMBOBOX_0
        outputComboBoxDataTable.Rows.Add(DataRow)
        Dim DataRow1 = outputComboBoxDataTable.NewRow()
        DataRow1("ID") = 1
        DataRow1("Value") = OUTPUTCOMBOBOX_1
        outputComboBoxDataTable.Rows.Add(DataRow1)
        Dim DataRow2 = outputComboBoxDataTable.NewRow()
        DataRow2("ID") = 2
        DataRow2("Value") = OUTPUTCOMBOBOX_2
        outputComboBoxDataTable.Rows.Add(DataRow2)
        Dim DataRow3 = outputComboBoxDataTable.NewRow()
        DataRow3("ID") = 3
        DataRow3("Value") = OUTPUTCOMBOBOX_3
        outputComboBoxDataTable.Rows.Add(DataRow3)
        '追加分を反映する
        outputComboBoxDataTable.AcceptChanges()
        '表示される値はDataTableのValue列
        Me.OutputComboBox.DisplayMember = "Value"
        '対応する値はDataTableのID列
        Me.OutputComboBox.ValueMember = "ID"
        'コンボボックスのDataSourceにDataTableを割り当てる
        Me.OutputComboBox.DataSource = outputComboBoxDataTable
        'コンボボックスの入力を不可とする
        Me.OutputComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        '配達先コンボボックスの初期設定
        Dim DataRow4 = deliveryComboBoxDatatable.NewRow()
        DataRow4("ID") = 0
        DataRow4("Value") = DELIVERYCOMBOBOX_0
        deliveryComboBoxDatatable.Rows.Add(DataRow4)
        Dim DataRow5 = deliveryComboBoxDatatable.NewRow()
        DataRow5("ID") = 1
        DataRow5("Value") = DELIVERYCOMBOBOX_1
        deliveryComboBoxDatatable.Rows.Add(DataRow5)
        Dim DataRow6 = deliveryComboBoxDatatable.NewRow()
        DataRow6("ID") = 2
        DataRow6("Value") = DELIVERYCOMBOBOX_2
        deliveryComboBoxDatatable.Rows.Add(DataRow6)
        Dim DataRow7 = deliveryComboBoxDatatable.NewRow()
        DataRow7("ID") = 3
        DataRow7("Value") = DELIVERYCOMBOBOX_3
        deliveryComboBoxDatatable.Rows.Add(DataRow7)
        Dim DataRow8 = deliveryComboBoxDatatable.NewRow()
        DataRow8("ID") = 4
        DataRow8("Value") = DELIVERYCOMBOBOX_4
        deliveryComboBoxDatatable.Rows.Add(DataRow8)
        '追加分を反映する
        deliveryComboBoxDatatable.AcceptChanges()
        '表示される値はDataTableのValue列
        Me.DeliveryComboBox.DisplayMember = "Value"
        '対応する値はDataTableのID列
        Me.DeliveryComboBox.ValueMember = "ID"
        'コンボボックスのDataSourceにDataTableを割り当てる
        Me.DeliveryComboBox.DataSource = deliveryComboBoxDatatable
        'コンボボックスの入力を不可とする
        Me.DeliveryComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        'メッセージエリアのタブ切り替えを禁止
        Me.MessageTextBox.TabStop = False

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '【App.Config】からQR案内書用画像ファイルを得る
        qrGazofile = ConfigurationManager.AppSettings("QRGUIDE_GazoFile")

        'ログイン情報から工程IDを設定
        kouteiId = Me.KouteiIdLabel.Text

    End Sub

    ''' <summary>
    ''' 「印刷ボタン」押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub PrintButton_Click(sender As Object, e As EventArgs) Handles PrintButton.Click
        '情報ログ出力
        LogCommon.LogInfo("印刷ボタンを押下しました。",
                          Me.[GetType]().Name)

        'コンボボックスで選択されたDataRowを取得
        Dim selOutputComboBoxRow = Me.OutputComboBox.SelectedItem

        Dim selDeliveryComboBoxRow = Me.DeliveryComboBox.SelectedItem

        '入力フォームから値を受ける
        Dim Inputs = From en In FS009_01Ds.InputNumber.AsEnumerable()
                     Select en

        '印刷日時
        Dim dTime As String = DateTime.Now.ToString

        'メッセージクリア
        MessageTextBox.Clear()

        '---入力チェック処理---
        '出力対象未入力
        If selOutputComboBoxRow("Value").Equals(OUTPUTCOMBOBOX_0) Then
            'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
            '                             ":" & "出力対象が未選択の為、処理を中止します。" & vbCrLf)
            Me.MessageTextBox.Text = "出力対象が未選択の為、処理を中止します。"
            Exit Sub
        End If

        '受注・品目番号未入力
        If Inputs.Count = 0 Then
            'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
            '                             ":" & "受注・品目番号が未入力の為、処理を中止します。" & vbCrLf)
            Me.MessageTextBox.Text = "受注・品目番号が未入力の為、処理を中止します。"
            Exit Sub
        End If

        '受注番号5以上（対象=別梱パーツ出庫リスト）
        If selOutputComboBoxRow("Value").Equals(OUTPUTCOMBOBOX_1) And
            Inputs.Count >= 5 Then
            MessageBox.Show(
                "別梱パーツ出庫リストの受注番号は5件以上入力できません。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
            '                             ":" & "別梱パーツ出庫リストの受注番号は5件以上入力できません。" & vbCrLf)
            Me.MessageTextBox.Text = "別梱パーツ出庫リストの受注番号は5件以上入力できません。"
            Exit Sub
        End If

        '配達先未入力（対象=かんばん部品出庫リスト）
        If selOutputComboBoxRow("Value").Equals(OUTPUTCOMBOBOX_3) And
            selDeliveryComboBoxRow("Value").Equals(DELIVERYCOMBOBOX_0) Then
            'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
            '                             ":" & "配達先が未選択の為、処理を中止します。" & vbCrLf)
            Me.MessageTextBox.Text = "配達先が未選択の為、処理を中止します。"
            Exit Sub
        End If

        '桁数チェック処理
        '未入力時はDataTableカラムデフォルト値DBNullの場合、ToStringで空文字扱い
        For Each input As DataRow In Inputs
            Select Case selOutputComboBoxRow("Value")
                Case OUTPUTCOMBOBOX_1
                    'FR011,FR007　t_sales_order_header.sales_order_no 6桁
                    If (input("Number").ToString().Length > 6) Then
                        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                        '                 ":" & OUTPUTCOMBOBOX_1 & "の" &
                        '                   INPUTNUMBERTYPE_0 & "は7桁以上入力できません。" & vbCrLf)
                        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & "の" & INPUTNUMBERTYPE_0 & "は7桁以上入力できません。"

                        Exit Sub
                    End If
                Case OUTPUTCOMBOBOX_2
                    'FR008 t_sales_order_header.sales_order_no 6桁
                    If (input("Number").ToString().Length > 6) Then
                        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                        '                 ":" & OUTPUTCOMBOBOX_2 & "の" &
                        '               INPUTNUMBERTYPE_0 & "は7桁以上入力できません。" & vbCrLf)
                        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_2 & "の" & INPUTNUMBERTYPE_0 & "は7桁以上入力できません。"
                        Exit Sub
                    End If
                Case OUTPUTCOMBOBOX_3
                    'FR009 m_item.item_no  12桁
                    If (input("Number").ToString().Length > 12) Then
                        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                        '                 ":" & OUTPUTCOMBOBOX_3 & "の" &
                        '               INPUTNUMBERTYPE_1 & "は13桁以上入力できません。" & vbCrLf)
                        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_3 & "の" & INPUTNUMBERTYPE_1 & "は13桁以上入力できません。"
                        Exit Sub
                    End If
            End Select
        Next


        'カーソルを待ち状態とする
        Cursor.Current = Cursors.WaitCursor

        '---コンボボックスの値から分岐処理---
        Dim Lg As FS009_01Logic = New FS009_01Logic
        Select Case selOutputComboBoxRow("Value")
            '別梱パーツ出庫リスト選択時
            Case OUTPUTCOMBOBOX_1
                '情報ログ出力
                LogCommon.LogInfo(OUTPUTCOMBOBOX_1 & "を出力",
                          Me.[GetType]().Name)
                'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '                             ":" & OUTPUTCOMBOBOX_1 & "を出力します。" & vbCrLf)

                'FR027データ取得
                Dim cntFR027Ds = Lg.CreateFR027Dataset(connection, Inputs)
                'QRページ判定フラグ
                Dim QRPrintFlg As Boolean = False
                'FR027の出力対象がある場合、
                If (cntFR027Ds.Tables("FR027Dt").Rows.Count > 0) Then
                    QRPrintFlg = True
                End If

                '---FR011出力処理---
                Dim FR011rpt As New FR011
                Try
                    'データ取得
                    Dim FR011Ds = Lg.CreateFR011Dataset(connection, Inputs, Me.rePrintCheckBox.Checked, QRPrintFlg)
                    '出力対象が0件の場合、印刷処理を止める
                    If (FR011Ds.Tables("FR011Dt").Rows.Count > 0) Then
                        'クリスタルレポートのデータソースにデータセット
                        FR011rpt.SetDataSource(FR011Ds)
                        '出力先プリンタ名を指定
                        FR011rpt.PrintOptions.PrinterName = A4PrinterName
                        'クリスタルレポートをプリンタに出力する
                        FR011rpt.PrintToPrinter(1, False, 0, 0)
                        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                        '                             ":" & OUTPUTCOMBOBOX_1 & "FR011_キャビネット付属部品梱包明細表の出力を終了しました。" & vbCrLf)
                        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & "FR011_キャビネット付属部品梱包明細表の出力を終了しました。"
                    Else
                        'メッセージ出力なり、ログ出力なりを実装する
                        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                        '                         ":" & OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FI00009"), "FR011_キャビネット付属部品梱包明細表") & vbCrLf)
                        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FI00009"), "FR011_キャビネット付属部品梱包明細表")

                        'カーソルを通常状態とする
                        Cursor.Current = Cursors.Default
                        Exit Sub
                    End If


                    'FC002_オーダー状況ステータス変更クラスを呼び出す
                    Dim fc002 As FC002 = New FC002

                    Dim salesOrderNoDs As DataSet = New DataSet
                    Dim orderNoDs As DataSet = New DataSet
                    Dim orderNoDt As DataTable = New DataTable("order_no_tt")
                    Dim dv As DataView = Nothing
                    Dim dtDis As DataTable = Nothing

                    orderNoDt.Columns.Add("sales_order_no")

                    'データセットからレコードを取り出す
                    Dim SalesOrderNoList As EnumerableRowCollection
                    SalesOrderNoList = From en In FR011Ds.Tables("FR011Dt").AsEnumerable()
                                       Select en

                    Dim salesOrderNoBef As String = ""

                    '受注番号を1件づつ更新
                    For Each salesOrderNo As System.Data.DataRow In SalesOrderNoList

                        Dim orderNo9999 As String
                        Dim orderStatusDs As DataSet = New DataSet
                        Dim orderStatusUpdate As Boolean = False
                        Dim ds As DataSet = New DataSet
                        Dim Dt As DataTable = New DataTable("order_no_tt")

                        If salesOrderNoBef <> salesOrderNo("sales_order_no") Then
                            'オーダー番号 + '9999'
                            orderNo9999 = salesOrderNo("sales_order_no") & "9999"

                            'オーダーステータス取得
                            orderStatusDs = Lg.GeOrderStatus(connection, orderNo9999)

                            If orderStatusDs.Tables(0).Rows.Count > 0 Then

                                'AS400プロシージャ用DS作成
                                Dt.Columns.Add("order_no")
                                Dt.Rows.Add(orderNo9999)
                                ds.Tables.Add(Dt)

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
                                    fc002.UpdateUserTransactionLogStatus(connection, Me.TerminalIdLabel.Text, "t_seizo_order", "shukko_list_print_dt", dTime, ds.Tables(0))
                                Catch ex As Exception
                                    Throw ex
                                End Try

                                Try
                                    'AS400データ更新処理　（ASのワークテーブルにオーダー番号を挿入）
                                    fc002.UpdateAs400Data_Scalar(connection, "usp_fs016_fr011_insert", "@order_no", orderNo9999)
                                Catch ex As Exception
                                    Throw ex
                                End Try

                                Dt = Nothing
                                ds = Nothing

                            End If

                            orderStatusDs = Nothing

                            salesOrderNoBef = salesOrderNo("sales_order_no")

                        End If

                    Next

                    Try
                        'AS400データ更新処理　（ASのワークテーブルを元ににオーダーを更新）
                        fc002.UpdateAs400Data_Scalar(connection, "usp_fs016_fr011_update", "@terminal_id", Me.TerminalIdLabel.Text)
                    Catch ex As Exception
                        Throw ex
                    End Try

                Catch ex As Exception
                    'エラーが発生した為、イベント処理を中断する
                    'メッセージ出力なり、ログ出力なりを実装する
                    LogCommon.LogError(OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FE00029"), "FR011_キャビネット付属部品梱包明細表"),
                                       ex,
                                       Me.[GetType]().Name)
                    'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                    '                             ":" & OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FE00029"), "FR011_キャビネット付属部品梱包明細表") & vbCrLf)
                    Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FE00029"), "FR011_キャビネット付属部品梱包明細表")

                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default

                    Exit Sub
                End Try


                FR011rpt.Close()
                FR011rpt.Dispose()
                GC.Collect()

                ''---FR007出力処理---
                'Dim FR007rpt As New FR007
                'Try

                '    'データ取得
                '    Dim FR007Ds = Lg.CreateFR007Dataset(connection, Inputs, Me.rePrintCheckBox.Checked)
                '    '出力対象が0件の場合、印刷処理を止める
                '    If (FR007Ds.Tables("FR007Dt").Rows.Count > 0) Then
                '        'クリスタルレポートのデータソースにデータセット
                '        FR007rpt.SetDataSource(FR007Ds)
                '        '出力先プリンタ名を指定
                '        FR007rpt.PrintOptions.PrinterName = A4PrinterName
                '        'クリスタルレポートをプリンタに出力する
                '        FR007rpt.PrintToPrinter(1, False, 0, 0)
                '        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '        '                             ":" & OUTPUTCOMBOBOX_1 & "FR007_別梱パーツ出庫リストの出力を終了しました。" & vbCrLf)
                '        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & "FR007_別梱パーツ出庫リストの出力を終了しました。"

                '        'FC002_オーダー状況ステータス変更クラスを呼び出す
                '        Dim fc002 As FC002 = New FC002

                '        Dim salesOrderNoDs As DataSet = New DataSet
                '        Dim orderNoDs As DataSet = New DataSet
                '        Dim Dt As DataTable = New DataTable("order_no_tt")
                '        Dim dv As DataView = Nothing
                '        Dim dtDis As DataTable = Nothing

                '        Dt.Columns.Add("sales_order_no")

                '        'データセットからレコードを取り出す
                '        Dim SalesOrderNoList As EnumerableRowCollection
                '        SalesOrderNoList = From en In FR007Ds.Tables("FR007Dt").AsEnumerable()
                '                           Select en

                '        For Each row As DataRow In SalesOrderNoList
                '            Dt.Rows.Add(row("sales_order_no"))
                '        Next

                '        '重複したsales_order_noをまとめる
                '        dv = New DataView(Dt)
                '        dtDis = dv.ToTable(True, "sales_order_no")
                '        salesOrderNoDs.Tables.Add(dtDis)

                '        Try
                '            'sales_order_noからorder_noの取得
                '            orderNoDs = Lg.getOrderNo(connection, salesOrderNoDs.Tables(0))

                '            'オーダーの更新 （印刷日時）
                '            Lg.UpdateOrderPrintDt(connection, orderNoDs.Tables(0), dTime, Me.TerminalIdLabel.Text)
                '        Catch ex As Exception
                '            Throw ex
                '        End Try

                '        Try
                '            't_user_taransaction_logの更新
                '            fc002.UpdateUserTransactionLogStatus(connection, Me.TerminalIdLabel.Text, "t_seizo_order", "shukko_list_print_dt", dTime, orderNoDs.Tables(0))
                '        Catch ex As Exception
                '            Throw ex
                '        End Try


                '        Try
                '            'AS400データ更新処理
                '            fc002.UpdateAs400Data(connection, Me.TerminalIdLabel.Text, salesOrderNoDs.Tables(0), "usp_as_fs009_fr007_update")
                '        Catch ex As Exception
                '            Throw ex
                '        End Try

                '    Else
                '        'メッセージ出力なり、ログ出力なりを実装する
                '        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '        '                         ":" & OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FI00009"), "FR007_別梱パーツ出庫リスト") & vbCrLf)
                '        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FI00009"), "FR007_別梱パーツ出庫リスト")
                '        Exit Sub
                '    End If

                '    FR007rpt.Close()
                '    FR007rpt.Dispose()
                '    GC.Collect()

                'Catch ex As Exception
                '    'エラーが発生した為、イベント処理を中断する
                '    'メッセージ出力なり、ログ出力なりを実装する
                '    LogCommon.LogError(OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FE00029"), "FR007_別梱パーツ出庫リスト"),
                '                       ex,
                '                       Me.[GetType]().Name)
                '    'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '    '                             ":" & OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FE00029"), "FR007_別梱パーツ出庫リスト") & vbCrLf)
                '    Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FE00029"), "FR007_別梱パーツ出庫リスト")
                '    Exit Sub
                'End Try


                '---FR027出力処理---
                Dim FR027rpt As New FR027
                Try

                    'データ取得
                    Dim FR027Ds = Lg.CreateFR027Dataset(connection, Inputs)

                    '暫定対応　QRコード取得API向き先変更※向き先を変えても表示されないため、一旦DLしてからファイルパスにて表示
                    For Each row As DataRow In FR027Ds.Tables("FR027Dt").Rows
                        Dim strOrdno As String
                        strOrdno = row("sf_order_no")
                        My.Computer.Network.DownloadFile("https://image-charts.com/chart?chs=150x150&cht=qr&chl=https://www.kitchenhouse.jp/customer/qrlogin.php?user_id=" & strOrdno, "C:\FPI\FR027temp_" & strOrdno & ".png", "", "", False, 60000, True)
                    Next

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
                        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & "FR027_お客様Webページ案内書の出力を終了しました。"

                    Else
                        'メッセージ出力なり、ログ出力なりを実装する
                        'Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FI00009"), "FR027_お客様Webページ案内書")
                        Exit Sub
                    End If

                    FR027rpt.Close()
                    FR027rpt.Dispose()
                    GC.Collect()

                Catch ex As Exception
                    'エラーが発生した為、イベント処理を中断する
                    'メッセージ出力なり、ログ出力なりを実装する
                    LogCommon.LogError(OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FE00029"), "FR027_お客様Webページ案内書"),
                                       ex,
                                       Me.[GetType]().Name)
                    Me.MessageTextBox.Text = OUTPUTCOMBOBOX_1 & String.Format(Mc.Messages("FE00029"), "FR027_お客様Webページ案内書")
                    Exit Sub
                End Try

            '品揃部品出庫リスト選択時
            Case OUTPUTCOMBOBOX_2
                '情報ログ出力
                LogCommon.LogInfo(OUTPUTCOMBOBOX_2 & "を出力",
                          Me.[GetType]().Name)
                'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '                             ":" & OUTPUTCOMBOBOX_2 & "を出力します。" & vbCrLf)

                '---FR008出力処理---
                Dim FR008rpt As New FR008
                'FL001でも使用する為、この位置で定義
                Dim FR008Ds As New DataSet
                Try
                    'データ取得
                    FR008Ds = Lg.CreateFR008Dataset(connection, Inputs, Me.rePrintCheckBox.Checked)
                    '出力対象が0件の場合、印刷処理を止める
                    If (FR008Ds.Tables("FR008Dt").Rows.Count > 0) Then
                        'クリスタルレポートのデータソースにデータセット
                        FR008rpt.SetDataSource(FR008Ds)
                        '出力先プリンタ名を指定
                        FR008rpt.PrintOptions.PrinterName = A4PrinterName
                        'クリスタルレポートをプリンタに出力する
                        FR008rpt.PrintToPrinter(1, False, 0, 0)
                        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                        '                             ":" & OUTPUTCOMBOBOX_2 & "FR008_品揃部品出庫リストの出力を終了しました。" & vbCrLf)
                        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_2 & "FR008_品揃部品出庫リストの出力を終了しました。"

                        'FC002_オーダー状況ステータス変更クラスを呼び出す
                        Dim fc002 As FC002 = New FC002

                        Dim ds As DataSet = New DataSet
                        Dim Dt As DataTable = New DataTable("order_no_tt")
                        Dt.Columns.Add("order_no")

                        'データセットからレコードを取り出す
                        Dim OrderNoList As EnumerableRowCollection
                        OrderNoList = From en In FR008Ds.Tables("FR008Dt").AsEnumerable()
                                      Select en

                        For Each row As DataRow In OrderNoList
                            Dt.Rows.Add(row("order_no"))
                        Next
                        ds.Tables.Add(Dt)

                        Try

                            'オーダーの更新 （印刷日時）
                            Lg.UpdateOrderPrintDt(connection, ds.Tables(0), dTime, Me.TerminalIdLabel.Text)
                        Catch ex As Exception
                            Throw ex
                        End Try

                        Try
                            't_user_taransaction_logの更新
                            fc002.UpdateUserTransactionLogStatus(connection, Me.TerminalIdLabel.Text, "t_seizo_order", "shukko_list_print_dt", dTime, ds.Tables(0))
                        Catch ex As Exception
                            Throw ex
                        End Try


                        Try
                            'AS400データ更新処理
                            fc002.UpdateAs400Data(connection, Me.TerminalIdLabel.Text, ds.Tables(0), "usp_as_fs009_fr008_update")
                        Catch ex As Exception
                            Throw ex
                        End Try

                    Else
                        'メッセージ出力なり、ログ出力なりを実装する
                        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                        '                         ":" & OUTPUTCOMBOBOX_2 & String.Format(Mc.Messages("FI00009"), "FR008_品揃部品出庫リスト") & vbCrLf)
                        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_2 & String.Format(Mc.Messages("FI00009"), "FR008_品揃部品出庫リスト")
                        Exit Sub
                    End If

                    FR008rpt.Close()
                    FR008rpt.Dispose()
                    GC.Collect()

                Catch ex As Exception
                    'エラーが発生した為、イベント処理を中断する
                    'メッセージ出力なり、ログ出力なりを実装する
                    LogCommon.LogError(OUTPUTCOMBOBOX_2 & String.Format(Mc.Messages("FE00029"), "FR008_品揃部品出庫リスト"),
                                       ex,
                                       Me.[GetType]().Name)
                    'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                    '                             ":" & OUTPUTCOMBOBOX_2 & String.Format(Mc.Messages("FE00029"), "FR008_品揃部品出庫リスト") & vbCrLf)
                    Me.MessageTextBox.Text = OUTPUTCOMBOBOX_2 & String.Format(Mc.Messages("FE00029"), "FR008_品揃部品出庫リスト")
                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default

                    Exit Sub
                End Try

                ''FR008出力対象の内、小オーダーのものはメッセージエリアにメッセージ出力する
                'Dim outputList = From en In FR008Ds.Tables("FR008Dt").AsEnumerable()
                '                 Where en.Field(Of String)("order_no") <> en.Field(Of String)("oya_order_no")
                '                 Select en
                'For Each row As DataRow In outputList
                '    Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '                                 ":" & String.Format("製造オーダー<{0}>は子オーダーです。",
                '                                                     row("order_no")) & vbCrLf)
                'Next

                '---FL001出力処理---
                ''出力対象のオーダーNo（= 参照番号）の行を抽出する
                'Dim FL001rows = From en In FR008Ds.Tables("FR008Dt").AsEnumerable()
                '                Where en.Field(Of String)("print_check") = "T"
                '                Select en
                'Dim FL001rpt As New FL001
                'For Each row As DataRow In FL001rows
                '    Try
                '        'クリスタルレポートのデータソースにデータセット
                '        FL001rpt.SetDataSource(Lg.CreateFL001Dataset(connection, row, kouteiId))
                '        '出力先プリンタ名を指定
                '        FL001rpt.PrintOptions.PrinterName = LabelPrinterName1
                '        'クリスタルレポートをプリンタに出力する
                '        FL001rpt.PrintToPrinter(1, False, 0, 0)
                '        Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '             ":" & OUTPUTCOMBOBOX_2 & "FL001_出荷ラベルの出力を終了しました。" & " orderNo=" & row("order_no") & vbCrLf)
                '    Catch ex As Exception
                '        'エラーが発生した為、イベント処理を中断する
                '        'メッセージ出力なり、ログ出力なりを実装する
                '        Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '                                     ":" & OUTPUTCOMBOBOX_2 &
                '                                     String.Format(Mc.Messages("FE00029"), "FL001_出荷ラベル") & vbCrLf)
                '        Exit Sub
                '    End Try

                '    'オーダー状況ステータス変更
                '    Dim Fc002 As FC002 = New FC002
                '    Try
                '        Dim fcResult = Fc002.UpdateStatus(connection, Me.TerminalIdLabel.Text, row("order_no"), "20", "0")
                '        If Not (fcResult.Equals("ZC00001")) Then
                '            Me.MessageTextBox.AppendText("FC002_オーダー状況ステータス変更クラスでエラーが発生しました。" &
                '                                         ":" & Mc.Messages(fcResult) & vbCrLf)
                '            Exit Sub
                '        End If
                '    Catch ex As Exception
                '        LogCommon.LogError("FC002_オーダー状況ステータス変更クラスでエラーが発生しました。",
                '                   ex,
                '                   Me.[GetType]().Name)
                '        Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '                                     "FC002_オーダー状況ステータス変更クラスでエラーが発生しました。" & vbCrLf)
                '        Exit Sub
                '    End Try

                'Next

            'かんばん部品出庫リスト選択時
            Case OUTPUTCOMBOBOX_3
                '情報ログ出力
                LogCommon.LogInfo(OUTPUTCOMBOBOX_3 & "を出力",
                          Me.[GetType]().Name)
                'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                '                             ":" & OUTPUTCOMBOBOX_3 & "を出力します。" & vbCrLf)
                '---FR009出力処理---
                Dim FR009rpt As New FR009
                Try
                    'データ取得
                    Dim FR009Ds = Lg.CreateFR009Dataset(connection, Inputs, selDeliveryComboBoxRow)
                    '出力対象が0件の場合、印刷処理を止める
                    If (FR009Ds.Tables("FR009Dt").Rows.Count > 0) Then
                        'クリスタルレポートのデータソースにデータセット
                        FR009rpt.SetDataSource(FR009Ds)
                        '出力先プリンタ名を指定
                        FR009rpt.PrintOptions.PrinterName = A4PrinterName
                        'クリスタルレポートをプリンタに出力する
                        FR009rpt.PrintToPrinter(1, False, 0, 0)
                        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                        '                             ":" & OUTPUTCOMBOBOX_3 & "FR009_かんばん部品出庫リストの出力を終了しました。" & vbCrLf)
                        Me.MessageTextBox.Text = "FR009_かんばん部品出庫リストの出力を終了しました。"
                    Else
                        'メッセージ出力なり、ログ出力なりを実装する
                        'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                        '                         ":" & OUTPUTCOMBOBOX_3 & String.Format(Mc.Messages("FI00009"), "FR009_かんばん部品出庫リスト") & vbCrLf)
                        Me.MessageTextBox.Text = OUTPUTCOMBOBOX_3 & String.Format(Mc.Messages("FI00009"), "FR009_かんばん部品出庫リスト")
                        'カーソルを通常状態とする
                        Cursor.Current = Cursors.Default

                        Exit Sub
                    End If

                    FR009rpt.Close()
                    FR009rpt.Dispose()
                    GC.Collect()

                Catch ex As Exception
                    'エラーが発生した為、イベント処理を中断する
                    'メッセージ出力なり、ログ出力なりを実装する
                    LogCommon.LogError(OUTPUTCOMBOBOX_3 & String.Format(Mc.Messages("FE00029"), "FR009_かんばん部品出庫リスト"),
                                       ex,
                                       Me.[GetType]().Name)
                    'Me.MessageTextBox.AppendText(DateTime.Now.ToString() &
                    '                             ":" & OUTPUTCOMBOBOX_3 & String.Format(Mc.Messages("FE00029"), "FR009_かんばん部品出庫リスト") & vbCrLf)
                    Me.MessageTextBox.Text = OUTPUTCOMBOBOX_3 & String.Format(Mc.Messages("FE00029"), "FR009_かんばん部品出庫リスト")
                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default

                    Exit Sub
                End Try
        End Select

        'カーソルを通常状態とする
        Cursor.Current = Cursors.Default

    End Sub


    ''' <summary>
    ''' 出力対象コンボボックス_変更時（初期設定時含む）イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub OutputComboBox_TextChanged(sender As Object, e As EventArgs) Handles OutputComboBox.TextChanged
        'コンボボックスで選択されたDataRowを取得
        Dim selOutputComboBoxRow = Me.OutputComboBox.SelectedItem

        'コンボボックスの値から分岐処理
        Select Case selOutputComboBoxRow("Value")
            'かんばん部品出庫リストの場合
            Case OUTPUTCOMBOBOX_0
                '配達先ラベルを非表示にする
                Me.Label2.Visible = False
                '配達先コンボボックスを非表示にする
                Me.DeliveryComboBox.Visible = False
                'データグリッド上部のテキストを変更
                Me.InputNumberType.Text = "※" & INPUTNUMBERTYPE_0
                'コンボボックスで選択された値を保存
                outputComboBoxNowStr = selOutputComboBoxRow("Value")

            Case OUTPUTCOMBOBOX_3
                '配達先ラベルを表示にする
                Me.Label2.Visible = True
                '配達先コンボボックスを表示にする
                Me.DeliveryComboBox.Visible = True
                'データグリッド上部のテキストを変更
                Me.InputNumberType.Text = "※" & INPUTNUMBERTYPE_1

                '出力対象コンボボックスが変更された場合
                If Not (outputComboBoxNowStr.Equals(selOutputComboBoxRow("Value"))) Then
                    '受注番号⇒品目番号の場合にDataGrid初期化
                    If (outputComboBoxNowStr.Equals(OUTPUTCOMBOBOX_1) Or
                        outputComboBoxNowStr.Equals(OUTPUTCOMBOBOX_2)) Then
                        FS009_01Ds.InputNumber.Clear()
                    End If
                End If
                'コンボボックスで選択された値を保存
                outputComboBoxNowStr = selOutputComboBoxRow("Value")

            Case Else
                '配達先ラベルを非表示にする
                Me.Label2.Visible = False
                '配達先コンボボックスを非表示にする
                Me.DeliveryComboBox.Visible = False
                'データグリッド上部のテキストを変更
                Me.InputNumberType.Text = "※" & INPUTNUMBERTYPE_0

                '出力対象コンボボックスが変更された場合
                If Not (outputComboBoxNowStr.Equals(selOutputComboBoxRow("Value"))) Then
                    '品目番号⇒受注番号の場合にDataGrid初期化
                    If (outputComboBoxNowStr.Equals(OUTPUTCOMBOBOX_3)) Then
                        FS009_01Ds.InputNumber.Clear()
                    End If
                End If
                'コンボボックスで選択された値を保存
                outputComboBoxNowStr = selOutputComboBoxRow("Value")

        End Select

        ' 選択後、フォーカスを入力データグリッド先頭に
        Me.NumberDataGrid.Focus()
        Me.NumberDataGrid.CurrentCell = NumberDataGrid(0, 0)


        'DataGrid初期化の分岐実装について
        'From OUTPUTCOMBOBOX_0 = ""                                DataGrid初期化
        '    1    TO    OUTPUTCOMBOBOX_0 = ""                        イベント発生せず
        '    2    TO    OUTPUTCOMBOBOX_1 = "別梱パーツ出庫リスト"    しない
        '    3    TO    OUTPUTCOMBOBOX_2 = "品揃部品出庫リスト"      しない
        '    4    TO    OUTPUTCOMBOBOX_3 = "かんばん部品出庫リスト"  しない
        'From OUTPUTCOMBOBOX_1 = "別梱パーツ出庫リスト"        
        '    5    TO    OUTPUTCOMBOBOX_0 = ""                        しない
        '    6    TO    OUTPUTCOMBOBOX_1 = "別梱パーツ出庫リスト"    イベント発生せず
        '    7    TO    OUTPUTCOMBOBOX_2 = "品揃部品出庫リスト"      しない
        '    8    TO    OUTPUTCOMBOBOX_3 = "かんばん部品出庫リスト"  する
        'From OUTPUTCOMBOBOX_2 = "品揃部品出庫リスト"        
        '    9    TO    OUTPUTCOMBOBOX_0 = ""                        しない
        '    10   TO    OUTPUTCOMBOBOX_1 = "別梱パーツ出庫リスト"    しない
        '    11   TO    OUTPUTCOMBOBOX_2 = "品揃部品出庫リスト"      イベント発生せず
        '    12   TO    OUTPUTCOMBOBOX_3 = "かんばん部品出庫リスト"  する
        'From OUTPUTCOMBOBOX_3 = "かんばん部品出庫リスト"        
        '    13   TO    OUTPUTCOMBOBOX_0 = ""                        しない
        '    14   TO    OUTPUTCOMBOBOX_1 = "別梱パーツ出庫リスト"    する
        '    15   TO    OUTPUTCOMBOBOX_2 = "品揃部品出庫リスト"      する
        '    16   TO    OUTPUTCOMBOBOX_3 = "かんばん部品出庫リスト"  イベント発生せず
    End Sub

    ''' <summary>
    ''' クリアボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click
        '入力フォームをクリアする
        FS009_01Ds.InputNumber.Clear()
        MessageTextBox.Clear()

        ' 選択後、フォーカスを入力データグリッド先頭に
        Me.NumberDataGrid.Focus()
        Me.NumberDataGrid.CurrentCell = NumberDataGrid(0, 0)
    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS009_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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
    ''' 出力対象コンボボックスに対し、マウスホイールで発生するイベント
    ''' </summary>
    Private Sub OutputComboBox_MouseWheel(ByVal sender As Object, ByVal e As Windows.Forms.MouseEventArgs) Handles OutputComboBox.MouseWheel
        '値切り替え時にイベントを発生させる為、マウスホイールによる動きを止める
        Dim eventArgs As HandledMouseEventArgs = DirectCast(e, HandledMouseEventArgs)
        eventArgs.Handled = True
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

    Private Sub DeliveryComboBox_TextChanged(sender As Object, e As EventArgs) Handles DeliveryComboBox.TextChanged
        ' 選択後、フォーカスを入力データグリッド先頭に
        Me.NumberDataGrid.Focus()
        Me.NumberDataGrid.CurrentCell = NumberDataGrid(0, 0)
    End Sub
End Class
