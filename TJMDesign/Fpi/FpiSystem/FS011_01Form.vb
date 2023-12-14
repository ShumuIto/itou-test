Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports MetroFramework.Forms
Public Class FS011_01Form
#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String

    Dim Mc As MessageCommon = New MessageCommon

    Private Const OUTPUTCOMBOBOX_0 = "品揃"
    Private Const OUTPUTCOMBOBOX_1 = "Webオーダー品揃"

    Private Const orderTypeComboBox_0 = "全て"
    Private Const orderTypeComboBox_1 = "キッチン"
    Private Const orderTypeComboBox_2 = "収納"


    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS011_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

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
        Dim outputComboBoxDataTable As New FS011_01Ds.OutputComboBoxDataTable
        Dim DataRow = outputComboBoxDataTable.NewRow()
        DataRow("ID") = 0
        DataRow("Value") = OUTPUTCOMBOBOX_0
        outputComboBoxDataTable.Rows.Add(DataRow)
        Dim DataRow1 = outputComboBoxDataTable.NewRow()
        DataRow1("ID") = 1
        DataRow1("Value") = OUTPUTCOMBOBOX_1
        outputComboBoxDataTable.Rows.Add(DataRow1)

        '出力対象コンボボックスを反映する
        outputComboBoxDataTable.AcceptChanges()
        '表示される値はDataTableのValue列
        Me.OutputComboBox.DisplayMember = "Value"
        '対応する値はDataTableのID列
        Me.OutputComboBox.ValueMember = "ID"
        'コンボボックスのDataSourceにDataTableを割り当てる
        Me.OutputComboBox.DataSource = outputComboBoxDataTable
        'コンボボックスの入力を不可とする
        Me.OutputComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        '受注形態コンボボックスの初期設定
        Dim orderTypeComboBoxDataTable As New FS011_01Ds.orderTypeComboBoxDataTable
        Dim DataRow2 = orderTypeComboBoxDataTable.NewRow()
        DataRow2("ID") = 0
        DataRow2("Value") = orderTypeComboBox_0
        orderTypeComboBoxDataTable.Rows.Add(DataRow2)
        Dim DataRow3 = orderTypeComboBoxDataTable.NewRow()
        DataRow3("ID") = 1
        DataRow3("Value") = orderTypeComboBox_1
        orderTypeComboBoxDataTable.Rows.Add(DataRow3)
        Dim DataRow4 = orderTypeComboBoxDataTable.NewRow()
        DataRow4("ID") = 2
        DataRow4("Value") = orderTypeComboBox_2
        orderTypeComboBoxDataTable.Rows.Add(DataRow4)

        '受注形態コンボボックスを反映する
        orderTypeComboBoxDataTable.AcceptChanges()
        '表示される値はDataTableのValue列
        Me.orderTypeComboBox.DisplayMember = "Value"
        '対応する値はDataTableのID列
        Me.orderTypeComboBox.ValueMember = "ID"
        'コンボボックスのDataSourceにDataTableを割り当てる
        Me.orderTypeComboBox.DataSource = orderTypeComboBoxDataTable
        'コンボボックスの入力を不可とする
        Me.orderTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        '---検索条件：出荷日の書式設定---
        Me.ShukkaDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.ShukkaDateTimePicker.CustomFormat = "yyyy/MM/dd"

        '---入力桁数制限---
        '受注番号　6文字
        Me.SalesOrderNoTextBox.MaxLength = 6

        '---IMEモードを禁止する---
        '出荷日
        Me.ShukkaDateTimePicker.ImeMode = ImeMode.Disable
        '受注番号
        Me.SalesOrderNoTextBox.ImeMode = ImeMode.Disable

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

        '出力対象コンボボックスで選択されたDataRowを取得
        Dim selOutputComboBoxRow = Me.OutputComboBox.SelectedItem

        '受注形態コンボボックスで選択されたDataRowを取得
        Dim selorderTypeComboBoxRow = Me.orderTypeComboBox.SelectedItem
        '選択されているIDの値をorderTypeFlgに格納
        Dim orderTypeFlg As Integer = selorderTypeComboBoxRow("ID")

        '---入力チェック処理---
        '受注番号未入力
        If selOutputComboBoxRow("Value").Equals(OUTPUTCOMBOBOX_1) And
            Me.SalesOrderNoTextBox.Text.Length = 0 Then
            MessageBox.Show(
                "受注番号が未入力です",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "受注番号が未入力です"

            Exit Sub
        End If

        'カーソルを待機状態とする（以降、印刷処理実行時にカーソルが通常状態に戻る為、適時再指定する）
        Cursor.Current = Cursors.WaitCursor

        '---コンボボックスの値から分岐処理---
        Dim Lg As FS011_01Logic = New FS011_01Logic
        Select Case selOutputComboBoxRow("Value")
            Case OUTPUTCOMBOBOX_0
                '情報ログ出力
                LogCommon.LogInfo(OUTPUTCOMBOBOX_0 & "を出力",
                          Me.[GetType]().Name)

                Dim ds As DataSet = New DataSet
                Dim orderNoList As EnumerableRowCollection

                '---最新オーダー取り込み---
                Try
                    'Lg.GetTodaysOrderAs400Data(connection)
                Catch ex As Exception
                    LogCommon.LogError(OUTPUTCOMBOBOX_0 & ":" & "最新オーダー取り込み時にエラーが発生しました。取り込みを中断します。",
                                       ex,
                                       Me.[GetType]().Name)
                    MessageBox.Show(
                            OUTPUTCOMBOBOX_0 & ":" & "最新オーダー取り込み時にエラーが発生しました。取り込みを中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = OUTPUTCOMBOBOX_0 & ":" & "最新オーダー取り込み時にエラーが発生しました。取り込みを中断します。"

                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default

                    'エラーが発生した為、イベント処理を中断する
                    Exit Sub
                End Try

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

                '---FR006出力処理---
                Try
                    Dim FR006rpt As New FR006
                    'データ取得
                    Dim FR006Ds = Lg.CreateFR006Dataset(connection, ds.Tables(0), selOutputComboBoxRow("ID"))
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
                        'Exit Sub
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

                '---FR014出力処理--- 　※「品揃」の時のみ
                Try
                    Dim FR014rpt As New FR014
                    'データ取得
                    Dim FR014Ds = Lg.CreateFR014Dataset(connection, ds.Tables(0))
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
                    LogCommon.LogError(OUTPUTCOMBOBOX_1 & ":" & "AS400データ更新処理でエラーが発生しました。",
                                               ex,
                                               Me.[GetType]().Name)
                    MessageBox.Show(
                                OUTPUTCOMBOBOX_1 & ":" & "AS400データ更新処理でエラーが発生しました。",
                                "エラー",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = OUTPUTCOMBOBOX_1 & ":" & "オーダー状況の更新でエラーが発生しました。"

                End Try

            Case OUTPUTCOMBOBOX_1
                '情報ログ出力
                LogCommon.LogInfo(OUTPUTCOMBOBOX_1 & "を出力",
                          Me.[GetType]().Name)

                Dim ds As DataSet = New DataSet
                Dim orderNoList As EnumerableRowCollection

                '---検索処理---
                Try
                    ds = Lg.SelWebOrderNo(connection, Me.SalesOrderNoTextBox.Text)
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
                    End If
                Catch ex As Exception
                    LogCommon.LogError(OUTPUTCOMBOBOX_1 & ":" & "検索時にエラーが発生しました。検索処理を中断します。",
                                       ex,
                                       Me.[GetType]().Name)
                    MessageBox.Show(
                            OUTPUTCOMBOBOX_1 & ":" & "検索時にエラーが発生しました。検索処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = OUTPUTCOMBOBOX_1 & ":" & "検索時にエラーが発生しました。検索処理を中断します。"

                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default

                    'エラーが発生した為、イベント処理を中断する
                    Exit Sub
                End Try

                'Try
                '    'AS400データ更新処理
                '    Lg.UpdateAs400Data(connection, ds.Tables(0))
                'Catch ex As Exception
                '    LogCommon.LogError(OUTPUTCOMBOBOX_1 & ":" & "AS400データ更新処理でエラーが発生しました。",
                '                               ex,
                '                               Me.[GetType]().Name)
                '    MessageBox.Show(
                '                OUTPUTCOMBOBOX_1 & ":" & "AS400データ更新処理でエラーが発生しました。",
                '                "エラー",
                '                MessageBoxButtons.OK,
                '                MessageBoxIcon.Error)

                '    'メッセージを画面に出力する
                '    Me.MessageLabel.Text = OUTPUTCOMBOBOX_1 & ":" & "オーダー状況の更新でエラーが発生しました。"

                'End Try
                'Return

                '---FR006出力処理--
                Try
                    If orderNoList.Cast(Of DataRow).Count() > 0 Then
                        Dim FR006rpt As New FR006
                        'データ取得
                        Dim FR006Ds = Lg.CreateFR006Dataset(connection, ds.Tables(0), selOutputComboBoxRow("ID"))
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
                        End If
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

                '---Web納品書---
                Dim sfOrderNo As String = ""
                '検索処理
                Try
                    sfOrderNo = Lg.SelSfOrderNo(connection, Me.SalesOrderNoTextBox.Text)

                    If (sfOrderNo = "") Then
                        MessageBox.Show(
                            String.Format(Mc.Messages("FI00009"), "Web納品書"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "Web納品書")

                        'カーソルを通常状態とする
                        Cursor.Current = Cursors.Default

                        '戻り値が0件の為、処理を中断する
                        Exit Sub
                    End If
                Catch ex As Exception
                    LogCommon.LogError("Web納品書出力対象検索でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
                    MessageBox.Show(
                            "Web納品書出力対象検索でエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "Web納品書出力対象検索でエラーが発生しました。"

                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default

                    'エラーが発生した為、イベント処理を中断する
                    Exit Sub
                End Try

                'ファイル印刷処理
                Try
                    'ファイル名リスト取得
                    Dim fileName As String = sfOrderNo.Substring(4, 5)

                    Dim dir As New System.IO.DirectoryInfo(
                        System.Configuration.ConfigurationManager.AppSettings("FS011_01NetworkFolderPass"))

                    Dim fileList As IEnumerable(Of System.IO.FileInfo) =
                    dir.EnumerateFiles(fileName & "*", System.IO.SearchOption.TopDirectoryOnly)

                    '共通処理を使用する
                    Dim Lc As LogicCommon = New LogicCommon

                    'PDF印刷用のexe存在チェック実行済みフラグ
                    Dim pdfxcvCheckFlg As Boolean = False

                    '設定値マスタからビューワのパスを取得する
                    Dim viewerPass As String = Lc.GetSettingsValue(connection, 2).Replace("""", "")

                    For Each f As System.IO.FileInfo In fileList
                        Select Case System.IO.Path.GetExtension(f.FullName)
                            Case ".pdf", ".PDF"
                                '---拡張子がPDFの場合---
                                '一度のみPDF印刷用のexe存在チェック
                                If Not (pdfxcvCheckFlg) Then
                                    If Not System.IO.File.Exists(viewerPass) Then
                                        MessageBox.Show(
                                            String.Format(Mc.Messages("FE00026"), "PDF-XChange Viewer"),
                                            "エラー",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Error)

                                        'メッセージを画面に出力する
                                        Me.MessageLabel.Text = String.Format(Mc.Messages("FE00026"), "PDF-XChange Viewer")

                                        'カーソルを通常状態とする
                                        Cursor.Current = Cursors.Default

                                        'exeが存在していない場合は処理を終了する
                                        Exit Sub
                                    End If
                                    pdfxcvCheckFlg = True
                                End If
                                'exe実行
                                Dim p As System.Diagnostics.Process =
                                System.Diagnostics.Process.Start(
                                viewerPass,
                                " /print:printer=""" & A4PrinterName & """ " & """" & f.FullName & """")
                                'exeが終了するまで待機
                                p.WaitForExit()

                            Case ".xls", ".XLS"
                                '---拡張子がXLSの場合---
                                Lc.PrintExcelFile(f.FullName, A4PrinterName)
                        End Select
                        'カーソルを待機状態とする
                        Cursor.Current = Cursors.WaitCursor
                    Next
                Catch ex As Exception
                    LogCommon.LogError("Web納品書印刷処理でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
                    MessageBox.Show(
                        "Web納品書印刷処理でエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "Web納品書印刷処理でエラーが発生しました。"

                    'カーソルを通常状態とする
                    Cursor.Current = Cursors.Default

                    'エラーが発生した為、イベント処理を中断する
                    Exit Sub
                End Try

                'オーダー状況の更新
                Try
                    Lg.UpdateOrderNo(connection, Me.TerminalIdLabel.Text, ds.Tables(0))
                Catch ex As Exception
                    LogCommon.LogError(OUTPUTCOMBOBOX_1 & ":" & "オーダー状況の更新でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
                    MessageBox.Show(
                        OUTPUTCOMBOBOX_1 & ":" & "オーダー状況の更新でエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = OUTPUTCOMBOBOX_1 & ":" & "オーダー状況の更新でエラーが発生しました。"

                End Try

                Try
                    'AS400データ更新処理
                    If orderNoList.Cast(Of DataRow).Count() > 0 Then
                        Lg.UpdateAs400Data(connection, ds.Tables(0))
                    End If
                Catch ex As Exception
                    LogCommon.LogError(OUTPUTCOMBOBOX_1 & ":" & "AS400データ更新処理でエラーが発生しました。",
                                               ex,
                                               Me.[GetType]().Name)
                    MessageBox.Show(
                                OUTPUTCOMBOBOX_1 & ":" & "AS400データ更新処理でエラーが発生しました。",
                                "エラー",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = OUTPUTCOMBOBOX_1 & ":" & "オーダー状況の更新でエラーが発生しました。"

                End Try

        End Select

        'メッセージを画面に出力する
        Me.MessageLabel.Text = "処理を終了しました"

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
            '検索項目：出力対象「品揃」の場合
            Case OUTPUTCOMBOBOX_0
                '出荷日DateTimePickerを表示にする
                Me.ShukkaDateTimePicker.Visible = True
                '受注番号テキストボックスを非表示にする
                Me.SalesOrderNoTextBox.Visible = False
                '値を初期化する
                Me.SalesOrderNoTextBox.Clear()
                '受注形態コンボボックスを表示する
                Me.orderTypeComboBox.Visible = True

            '検索項目：出力対象「Webオーダー品揃」の場合
            Case OUTPUTCOMBOBOX_1
                '出荷日DateTimePickerを非表示にする
                Me.ShukkaDateTimePicker.Visible = False
                '値を初期化する
                Me.ShukkaDateTimePicker.Value = Today.ToString
                '受注番号テキストボックスを表示にする
                Me.SalesOrderNoTextBox.Visible = True
                '受注形態コンボボックスを非表示にする
                Me.orderTypeComboBox.Visible = False
        End Select
    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS011_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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