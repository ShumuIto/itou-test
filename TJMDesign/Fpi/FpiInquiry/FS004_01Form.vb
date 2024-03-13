Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Public Class FS004_01Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Dim connection As New SqlClient.SqlConnection
    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "受注番号,注文番号,店舗名,出荷日,物件名,ｶｺﾞ車No.,一時置場,オーダー状況"

    '複数のメソッドで同じDataSetを使用する
    Dim FS00401Ds As DataSet = New DataSet("FS004_01Ds")

    '再検索用フラグ
    Dim researchFlg As Boolean

    '再検索用注文番号
    Dim researchTyuumonNo As String = ""

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

#End Region
#Region "他画面(メニュー以外)からの呼び出し対応"
    Public Referrer As String     '参照元画面ID
    Public salesOrderNo As String '検索を行う受注番号
    Public sfOrderNo As String    '検索を行う注文番号
#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS004_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS004_01"
        '画面名の設定
        Me.Text = "受注残 検索"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '再検索フラグを初期化
        researchFlg = False

        '---入力桁数制限---
        '受注番号　6文字
        Me.SalesOrderNoTextBox.MaxLength = 6
        '注文番号　10文字
        Me.TyuumonNoTextBox.MaxLength = 10
        '店舗コード　5文字
        Me.TenpoCodeTextBox.MaxLength = 5
        '店舗名　20文字
        Me.TenpoNameTextBox.MaxLength = 20
        'オーダー状況　2文字
        Me.OrderStatusTextBox.MaxLength = 2
        '商品コード 12文字
        Me.ItemNoTextBox.MaxLength = 12
        '品番　15文字
        Me.OrderItemCodeTextBox.MaxLength = 12
        '品名　20文字
        Me.ItemNameTextBox.MaxLength = 12
        'ライン　2文字
        Me.LineCodeTextBox.MaxLength = 2
        'ラインカラー名称　50文字
        Me.LineColorNameTextBox.MaxLength = 50
        '規格外番号　6文字
        Me.EkNoTextBox.MaxLength = 6
        '一時置場　20文字
        Me.LocationNoTextBox.MaxLength = 20
        '物件名　50文字
        Me.OrderSubjectTextBox.MaxLength = 50
        '出荷情報　20文字
        Me.DeliveryNoteTextBox.MaxLength = 20
        '担当者コード　5文字
        Me.SalesTantouCodeTextBox.MaxLength = 5
        '担当者名　40文字
        Me.SalesTantouNameTextBox.MaxLength = 40
        'カゴ車No.　5文字
        Me.CargoNoTextBox.MaxLength = 5

        '---検索条件：受注日の書式設定---
        Me.OrderDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.OrderDateTimePicker.CustomFormat = "yyyy/MM/dd"

        '---検索条件：受注日のDateTimePickerを非活性とする---
        Me.OrderDateTimePicker.Checked = False
        Me.OrderDateTimePicker.Enabled = False

        '---検索条件：出荷日の書式設定---
        Me.ShukkaDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.ShukkaDateTimePicker.CustomFormat = "yyyy/MM/dd"

        '---検索条件：出荷日のDateTimePickerを非活性とする---
        Me.ShukkaDateCheckBox.Checked = False
        Me.ShukkaDateTimePicker.Enabled = False

        '---IMEモードを禁止する---
        '受注番号
        Me.SalesOrderNoTextBox.ImeMode = ImeMode.Disable
        '注文番号
        Me.TyuumonNoTextBox.ImeMode = ImeMode.Disable
        ''店舗コード
        'Me.TenpoCodeTextBox.ImeMode = ImeMode.Disable
        ''店舗名
        'Me.TenpoNameTextBox.ImeMode = ImeMode.Disable
        '受注日
        Me.OrderDateTimePicker.ImeMode = ImeMode.Disable
        '出荷日
        Me.ShukkaDateTimePicker.ImeMode = ImeMode.Disable
        'オーダー状況
        Me.OrderStatusTextBox.ImeMode = ImeMode.Disable
        '商品コード
        Me.ItemNoTextBox.ImeMode = ImeMode.Disable
        '品番
        Me.OrderItemCodeTextBox.ImeMode = ImeMode.Disable
        ''品名
        'Me.ItemNameTextBox.ImeMode = ImeMode.Disable
        'ライン
        Me.LineCodeTextBox.ImeMode = ImeMode.Disable
        ''ラインカラー名称
        'Me.LineColorNameTextBox.ImeMode = ImeMode.Disable
        '規格外番号
        Me.EkNoTextBox.ImeMode = ImeMode.Disable
        ''一時置場
        'Me.LocationNoTextBox.ImeMode = ImeMode.Disable
        ''物件名
        'Me.OrderSubjectTextBox.ImeMode = ImeMode.Disable
        '出荷情報
        Me.DeliveryNoteTextBox.ImeMode = ImeMode.Disable
        '担当者コード
        Me.SalesTantouCodeTextBox.ImeMode = ImeMode.Disable
        ''担当者名
        'Me.SalesTantouNameTextBox.ImeMode = ImeMode.Disable
        'カゴ車No.
        Me.CargoNoTextBox.ImeMode = ImeMode.Disable

        '---DataGridViewの設定を変更---
        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
        For i = 0 To DataGridView1.Columns.Count - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i
        'DataGridViewの横幅を自動調整（処理が重くなる要因）
        Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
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

        '↓他画面(メニュー以外)からの呼び出し対応
        If Not (Referrer Is Nothing) Then
            Select Case Referrer
                Case "FS019"
                    '配車処理画面から渡された注文番号をセットする
                    Me.TyuumonNoTextBox.Text = sfOrderNo
                Case "FS023"
                    '出荷積込チェック画面から渡された受注番号をセットする
                    Me.SalesOrderNoTextBox.Text = salesOrderNo
            End Select
            '終了時メニューへ戻らない
            backMenuFlg = True
            'メニューへ戻るボタンのキャプション書き換え
            Me.MenuButton.Text = "閉じる"
            '検索処理を行う
            Me.SearchButton.PerformClick()
        End If
        '↑他画面(メニュー以外)からの呼び出し対応

        '---レコード件数を更新する---
        Me.RecordCountLabel.Text = CreateCountRecords()

    End Sub

    ''' <summary>
    ''' 「検索ボタン」押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub SearchButton_Click(sender As Object, e As EventArgs) Handles SearchButton.Click

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '入力フォームの値を格納
        Dim Inputs As FS004_01Inputs = New FS004_01Inputs

        Inputs.sales_order_no = Me.SalesOrderNoTextBox.Text
        If (researchFlg) Then
            Inputs.tyuumon_no = researchTyuumonNo

        Else
            Inputs.tyuumon_no = Me.TyuumonNoTextBox.Text
        End If

        Inputs.tenpo_code = Me.TenpoCodeTextBox.Text
        Inputs.tenpo_name = Me.TenpoNameTextBox.Text
        Inputs.order_status = Me.OrderStatusTextBox.Text
        If (Me.OrderDateCheckBox.Checked) Then
            Inputs.order_date = Me.OrderDateTimePicker.Value.ToShortDateString
        Else
            Inputs.order_date = ""
        End If
        If (Me.ShukkaDateCheckBox.Checked) Then
            Inputs.shukka_date = Me.ShukkaDateTimePicker.Value.ToShortDateString
        Else
            Inputs.shukka_date = ""
        End If
        Inputs.item_no = Me.ItemNoTextBox.Text
        Inputs.order_item_code = Me.OrderItemCodeTextBox.Text
        Inputs.item_name = Me.ItemNameTextBox.Text
        Inputs.line_code = Me.LineCodeTextBox.Text
        Inputs.line_color_name = Me.LineColorNameTextBox.Text
        Inputs.ek_no = Me.EkNoTextBox.Text
        Inputs.location_no = Me.LocationNoTextBox.Text
        Inputs.order_subject = Me.OrderSubjectTextBox.Text
        Inputs.delivery_note = Me.DeliveryNoteTextBox.Text
        Inputs.sales_tantou_code = Me.SalesTantouCodeTextBox.Text
        Inputs.sales_tantou_name = Me.SalesTantouNameTextBox.Text
        Inputs.cargo_no = Me.CargoNoTextBox.Text

        '検索時に照会ボタンがある場合は、DataGridViewに残る為、削除
        If (Me.DataGridView1.Columns.Contains("detail")) Then
            Me.DataGridView1.Columns.Remove("detail")
        End If
        If (Me.DataGridView1.Columns.Contains("research")) Then
            Me.DataGridView1.Columns.Remove("research")
        End If

        Dim Lg As FS004_01Logic = New FS004_01Logic

        If ((Inputs.tyuumon_no.Equals("") And Inputs.location_no.Equals("")) Or researchFlg) Then
            '注文番号　=　NULL　且つ　一時置場　=　NULL　の場合
            Try
                '---検索処理---
                FS00401Ds = Lg.CreateFS004_01_1Dataset(connection, Inputs, researchFlg)

                '結果をDataGridViewに設定
                Me.DataGridView1.DataSource = FS00401Ds.Tables("FS004_01Dt")

                'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
                Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
                For i = 0 To Me.DataGridView1.Columns.Count - 1
                    Me.DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
                Next i

                '---照会ボタンを設定---
                Dim detailbutton = New DataGridViewButtonColumn()
                '列名
                detailbutton.Name = "detail"
                '列先頭
                detailbutton.HeaderText = ""
                'ボタンに表示される文言
                detailbutton.Text = "照会"
                detailbutton.UseColumnTextForButtonValue = True
                '照会ボタンを追加
                Me.DataGridView1.Columns.Insert(0, detailbutton)

                '---一部列を表示にする---
                DataGridView1.Columns("SalesordernoDataGridViewTextBoxColumn").Visible = True
                DataGridView1.Columns("ShukkadateDataGridViewTextBoxColumn").Visible = True
                DataGridView1.Columns("OrderstatusDataGridViewTextBoxColumn").Visible = True

                '---レコード件数を更新する---
                Me.RecordCountLabel.Text = CreateCountRecords()

                '再検索フラグを初期化（再検索後、検索ボタンを押下した場合に備え）
                researchFlg = False

                'DataGridViewのフォーカスを外す（再検索時、削除されるボタンにフォーカスが残る為動きが不自然）
                DataGridView1.CurrentCell = Nothing

            Catch ex As Exception
                MessageBox.Show(
                    "検索時にエラーが発生しました。検索処理を中断します。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "検索時にエラーが発生しました。検索処理を中断します。"

            Finally
                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default
            End Try
        Else
            '注文番号　!=　NULL　又は　一時置場　!=　NULL　の場合
            Try
                '---検索処理---
                FS00401Ds = Lg.CreateFS004_01_2Dataset(connection, Inputs)

                '結果をDataGridViewに設定
                Me.DataGridView1.DataSource = FS00401Ds.Tables("FS004_01Dt")

                'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
                Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
                For i = 0 To Me.DataGridView1.Columns.Count - 1
                    Me.DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
                Next i

                '---照会(再検索)ボタンを設定---
                Dim detailbutton = New DataGridViewButtonColumn()
                '列名
                detailbutton.Name = "research"
                '列先頭
                detailbutton.HeaderText = ""
                'ボタンに表示される文言
                detailbutton.Text = "照会"
                detailbutton.UseColumnTextForButtonValue = True
                '照会ボタンを追加
                Me.DataGridView1.Columns.Insert(0, detailbutton)

                '---一部列を非表示にする---
                DataGridView1.Columns("SalesordernoDataGridViewTextBoxColumn").Visible = False
                DataGridView1.Columns("ShukkadateDataGridViewTextBoxColumn").Visible = False
                DataGridView1.Columns("OrderstatusDataGridViewTextBoxColumn").Visible = False

                '---レコード件数を更新する---
                Me.RecordCountLabel.Text = CreateCountRecords()

            Catch ex As Exception
                MessageBox.Show(
                    "検索時にエラーが発生しました。検索処理を中断します。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "検索時にエラーが発生しました。検索処理を中断します。"
            Finally
                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default
            End Try
        End If

    End Sub

    ''' <summary>
    ''' 照会ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellContentClick(ByVal sender As Object,
        ByVal e As DataGridViewCellEventArgs) _
        Handles DataGridView1.CellContentClick

        '情報ログ出力
        LogCommon.LogInfo("照会ボタンを押下しました。",
                          Me.[GetType]().Name)

        'DataGridViewの並び順が変わっている可能性がある為、DataSetからではなく、
        '　DataGridViewから遷移先のオーダーNoを取得する
        Dim dgv As DataGridView = CType(sender, DataGridView)

        If dgv.Columns(e.ColumnIndex).Name = "detail" Then

            '---画面遷移---
            'columnNameはFormデザイナのDataGridViewの列の編集から対象列のデザイン＞(Name)で確認できる
            'インスタンスを作成する
            Dim f As New FS004_02Form()

            '遷移先に受注番号を反映する
            f.SalesOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("SalesordernoDataGridViewTextBoxColumn").Value
            '遷移先にログイン情報を引き渡し
            f.TerminalIdLabel.Text = Me.TerminalIdLabel.Text
            f.KouteiIdLabel.Text = Me.KouteiIdLabel.Text
            f.AuthorityCodeLabel.Text = Me.AuthorityCodeLabel.Text
            f.ListPrinterNameLabel.Text = Me.ListPrinterNameLabel.Text
            f.LabelPrinterNameLabel1.Text = Me.LabelPrinterNameLabel1.Text
            f.LabelPrinterNameLabel2.Text = Me.LabelPrinterNameLabel2.Text
            f.LabelPrinterNameLabel3.Text = Me.LabelPrinterNameLabel3.Text
            f.LabelPrinterNameLabel4.Text = Me.LabelPrinterNameLabel4.Text
            f.LabelPrinterNameLabel5.Text = Me.LabelPrinterNameLabel5.Text

            f.ShowDialog()
        ElseIf dgv.Columns(e.ColumnIndex).Name = "research" Then

            '注文番号を変数に格納する
            researchTyuumonNo = DataGridView1.Rows(e.RowIndex).Cells("SfordernoDataGridViewTextBoxColumn").Value
            '再検索フラグを有効化
            researchFlg = True

            '検索ボタンのClickイベントを発生させ、再表示する
            SearchButton.PerformClick()

        End If
    End Sub

    ''' <summary>
    ''' CSVダウンロードボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CsvDownloadButton_Click(sender As Object, e As EventArgs) Handles CsvDownloadButton.Click
        If Not (FS00401Ds.Tables("FS004_01Dt") Is Nothing) Then
            If Not (FS00401Ds.Tables("FS004_01Dt").Rows.Count = 0) Then
                Try
                    '共通処理を使用する
                    Dim Lc As LogicCommon = New LogicCommon
                    'チェックデジットのカラムをCSV出力対象外とする
                    Dim excludedList As Integer() = New Integer() {}
                    '出力先はファイルダイアログで選択可能とする
                    Dim sfd = Lc.createSaveFileDialog()
                    '「保存する」を押下した場合のみ、CSV出力する
                    If sfd.ShowDialog() = DialogResult.OK Then
                        Lc.ConvertDataTableToCsv(FS00401Ds.Tables("FS004_01Dt"),
                                             sfd.FileName,
                                             HEADERNAMESTR,
                                             excludedList,
                                             True)
                        Exit Sub
                    Else
                        '何もせず終了
                        Exit Sub
                    End If
                Catch ex As Exception
                    'エラー時SQL出力
                    LogCommon.LogError("CSVダウンロードボタン押下時エラー",
                                       ex,
                                       Me.[GetType]().Name)
                    MessageBox.Show(
                        "CSVダウンロードボタン押下時エラー",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "CSVダウンロードボタン押下時エラー"

                End Try

            End If
        End If
        'DataGridViewに表示しているテーブルレコードが未検索、または0件の場合にエラーとする
        MessageBox.Show(
                    "データが表示されていません。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

        'メッセージを画面に出力する
        Me.MessageLabel.Text = "データが表示されていません。"

    End Sub

    ''' <summary>
    ''' クリアボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click

        'クリア時に照会ボタンがある場合は、DataGridViewに残る為、削除
        If (Me.DataGridView1.Columns.Contains("detail")) Then
            Me.DataGridView1.Columns.Remove("detail")
        End If
        If (Me.DataGridView1.Columns.Contains("research")) Then
            Me.DataGridView1.Columns.Remove("research")
        End If

        'DataGridViewに表示しているデータを削除
        FS00401Ds.Clear()

        '---一部列を表示にする---
        DataGridView1.Columns("SalesordernoDataGridViewTextBoxColumn").Visible = True
        DataGridView1.Columns("ShukkadateDataGridViewTextBoxColumn").Visible = True
        DataGridView1.Columns("OrderstatusDataGridViewTextBoxColumn").Visible = True

        '入力フォームを初期化
        Me.SalesOrderNoTextBox.Clear()
        Me.TyuumonNoTextBox.Clear()
        Me.TenpoCodeTextBox.Clear()
        Me.TenpoNameTextBox.Clear()
        Me.OrderStatusTextBox.Clear()
        Me.OrderDateTimePicker.Value = Today
        Me.OrderDateCheckBox.Checked = False
        Me.OrderDateTimePicker.Enabled = False
        Me.ShukkaDateTimePicker.Value = Today
        Me.ShukkaDateCheckBox.Checked = False
        Me.ShukkaDateTimePicker.Enabled = False
        Me.ItemNoTextBox.Clear()
        Me.OrderItemCodeTextBox.Clear()
        Me.ItemNameTextBox.Clear()
        Me.LineCodeTextBox.Clear()
        Me.LineColorNameTextBox.Clear()
        Me.EkNoTextBox.Clear()
        Me.LocationNoTextBox.Clear()
        Me.OrderSubjectTextBox.Clear()
        Me.DeliveryNoteTextBox.Clear()
        Me.SalesTantouCodeTextBox.Clear()
        Me.SalesTantouNameTextBox.Clear()
        Me.CargoNoTextBox.Clear()

        '再検索フラグを初期化
        researchFlg = False

        '再検索用注文番号を初期化
        researchTyuumonNo = ""

        'レコード件数を更新する
        Me.RecordCountLabel.Text = CreateCountRecords()

        'メッセージ初期化
        Me.MessageLabel.Text = ""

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
    ''' 受注日横のチェックボックス押下時のイベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub OrderDateCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles OrderDateCheckBox.CheckedChanged
        If (Me.OrderDateCheckBox.Checked) Then
            'チェックがある場合、DateTimePickerを有効にする
            Me.OrderDateTimePicker.Enabled = True
        Else
            'チェックが無い場合、DateTimePickerを無効にする
            Me.OrderDateTimePicker.Enabled = False
        End If
    End Sub

    ''' <summary>
    ''' 出荷日横のチェックボックス押下時のイベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ShukkaDateCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles ShukkaDateCheckBox.CheckedChanged
        If (Me.ShukkaDateCheckBox.Checked) Then
            'チェックがある場合、DateTimePickerを有効にする
            Me.ShukkaDateTimePicker.Enabled = True
        Else
            'チェックが無い場合、DateTimePickerを無効にする
            Me.ShukkaDateTimePicker.Enabled = False
        End If
    End Sub

    ''' <summary>
    ''' レコード件数文字列を返す
    ''' </summary>
    ''' <returns></returns>
    Private Function CreateCountRecords() As String
        Dim str As String = "(全{0}件)"
        If Not (FS00401Ds.Tables("FS004_01Dt") Is Nothing) Then
            If Not (FS00401Ds.Tables("FS004_01Dt").Rows.Count = 0) Then
                str = String.Format(str, FS00401Ds.Tables("FS004_01Dt").Rows.Count)
                Return str
            End If
        End If
        str = String.Format(str, 0)
        Return str
    End Function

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
