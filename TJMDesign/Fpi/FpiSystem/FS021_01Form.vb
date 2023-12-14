Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Public Class FS021_01Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Dim connection As New SqlClient.SqlConnection
    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "　,受注日,出荷日,注文番号,邸名（摘要）,受注番号,オーダー番号（親）,品番,品目コード（親）,品名（親）,SW図面番号（親）,数量（親）,EK番号（親）,部門コード（親）,追記,オーダー番号（子）,品目コード（子）,品名（子）,SW図面番号（子）,部門コード（子）"
    Const HEADERNAMESTRcsv = "order_no,hinban,main_l,main_d,main_t1,main_t2,kizai_syu_1,kizai_syu_2,omote_color,ura_color,sink_1,sink_1_lw,sink_1_rw,sink_1_fd,sink_2,sink_2_lw,sink_2_rw,sink_2_fd"

    '複数のメソッドで同じDataSetを使用する
    Dim FS02101Ds As DataSet = New DataSet("FS021_01Ds")

    'フォームで扱うDataTable
    Dim inputStatusComboBoxDatatable As New FS021_01Ds.InputStatusComboBoxDataTable

    '件数の文字列
    Dim strKensu As String = "(全{0}件)"

    '「メニューへ戻る」を押下したかどうかの判断用
    Public backMenuFlg As Boolean

    ' 別画面呼び出し有無
    Public nextWindowFlg As Boolean

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS021_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS021_01"
        '画面名の設定
        Me.Text = "ワークトップ受注残 検索"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '---入力桁数制限---
        '受注番号　6文字
        Me.SalesOrderNoTextBox.MaxLength = 6
        '注文番号　10文字
        Me.TyuumonNoTextBox.MaxLength = 10
        '登録状態　2文字
        Me.InputStatusComboBox.MaxLength = 2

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
        '受注日
        Me.OrderDateTimePicker.ImeMode = ImeMode.Disable
        '出荷日
        Me.ShukkaDateTimePicker.ImeMode = ImeMode.Disable
        '登録状態
        Me.InputStatusComboBox.ImeMode = ImeMode.Disable

        '登録状態コンボボックスの初期設定
        Dim DataRow = Me.inputStatusComboBoxDatatable.NewRow()
        DataRow("ID") = 0
        DataRow("Value") = "未"
        Me.inputStatusComboBoxDatatable.Rows.Add(DataRow)
        Dim DataRow1 = Me.inputStatusComboBoxDatatable.NewRow()
        DataRow1("ID") = 1
        DataRow1("Value") = "済"
        Me.inputStatusComboBoxDatatable.Rows.Add(DataRow1)

        '追加分を反映する
        Me.inputStatusComboBoxDatatable.AcceptChanges()
        '表示される値はDataTableのValue列
        Me.InputStatusComboBox.DisplayMember = "Value"
        '対応する値はDataTableのID列
        Me.InputStatusComboBox.ValueMember = "ID"
        'コンボボックスのDataSourceにDataTableを割り当てる
        Me.InputStatusComboBox.DataSource = inputStatusComboBoxDatatable
        'コンボボックスの入力を不可とする
        Me.InputStatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        '未をデフォルト表示
        Me.InputStatusComboBox.SelectedIndex = 0
        Me.InputStatusComboBox.SelectedValue = "未"
        Me.InputStatusComboBox.Text = "未"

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
        'ヘッダの改行なし
        Me.DataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False

        '---レコード件数を更新する---
        Me.RecordCountLabel.Text = String.Format(strKensu, 0)
        DataGridView1.CurrentCell = Nothing

        Me.Activate()
        Me.SalesOrderNoTextBox.Focus()
    End Sub

    ''' <summary>
    ''' 「検索ボタン」押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub SearchButton_Click(sender As Object, e As EventArgs) Handles SearchButton.Click

        If Me.InputStatusComboBox.SelectedIndex <> 0 And Me.InputStatusComboBox.SelectedIndex <> 1 Then
            MessageBox.Show(
                        "登録状態が指定されていません。指定してください。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
            Exit Sub
        End If
        If Me.SalesOrderNoTextBox.Text <> "" Then
            If Me.SalesOrderNoTextBox.Text.Length = 6 Then
                Dim ll As Long
                If Long.TryParse(SalesOrderNoTextBox.Text, ll) Then
                    '変換できたら、llにその数値が入る
                    If ll < 0 Or ll > 999999 Then
                        MessageBox.Show(
                        "受注番号を正しく入力してください。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
                        Exit Sub
                    End If
                Else
                    MessageBox.Show(
                        "受注番号を正しく入力してください。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
                    Exit Sub
                End If
            Else
                MessageBox.Show(
                        "受注番号を正しく入力してください。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
                Exit Sub
            End If
        End If

        If Me.TyuumonNoTextBox.Text <> "" Then
            If ((Me.TyuumonNoTextBox.Text > " " And Me.TyuumonNoTextBox.Text < "a") Or
                (Me.TyuumonNoTextBox.Text > "z" And Me.TyuumonNoTextBox.Text <= "~")) Then
            Else
                MessageBox.Show(
                    "注文番号を正しく入力してください。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)
                Exit Sub
            End If
        End If

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '入力フォームの値を格納
        Dim Inputs As FS021_01Inputs = New FS021_01Inputs
        If Me.InputStatusComboBox.SelectedIndex = 1 Or Me.InputStatusComboBox.SelectedIndex = 0 Then
            Inputs.input_status = Me.InputStatusComboBox.SelectedIndex
        Else
        End If

        If (Me.OrderDateCheckBox.Checked) Then
            Inputs.order_date = OrderDateTimePicker.Value.ToString("yyyy-MM-dd") 'Me.OrderDateTimePicker.Value.ToShortDateString
        Else
            Inputs.order_date = ""
        End If
        If (Me.ShukkaDateCheckBox.Checked) Then
            Inputs.shukka_date = ShukkaDateTimePicker.Value.ToString("yyyy-MM-dd")
        Else
            Inputs.shukka_date = ""
        End If

        Inputs.sales_order_no = Me.SalesOrderNoTextBox.Text
        Inputs.sf_order_no = Me.TyuumonNoTextBox.Text

        Dim Lg As FS021_01Logic = New FS021_01Logic
        Dim intCnt As Integer

        Try
            '---検索処理---
            'max9999件を想定しているのでSELECT文に上限9999を設定している。
            FS02101Ds = Lg.CreateFS021_01Dataset(connection, Inputs)

            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = FS02101Ds.Tables("FS021_01Dt")

            'DataGridViewの見出し行をDataTable物理名から日本語に上書きする（ここでやり直さなくても大丈夫そう）
            ''Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
            ''For i = 0 To Me.DataGridView1.Columns.Count - 1
            ''    Me.DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
            ''Next i
            'ソートのマークが表示される場合があるのでそれを消す
            For i = 0 To Me.DataGridView1.Columns.Count - 1
                DataGridView1.Columns(i).HeaderCell.SortGlyphDirection = SortOrder.None
            Next i

            '---レコード件数を更新する---
            intCnt = GetCountRecords()
            Me.RecordCountLabel.Text = String.Format(strKensu, intCnt)
            If intCnt = 0 Then
                'DataGridViewのフォーカスを外す
                DataGridView1.CurrentCell = Nothing
            Else
                '1行目にフォーカスをあてる
                DataGridView1.CurrentCell = DataGridView1(1, 0)
            End If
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

    End Sub

    ''' <summary>
    ''' 登録・修正画面遷移ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellContentClick(ByVal sender As Object,
        ByVal e As DataGridViewCellEventArgs) _
        Handles DataGridView1.CellContentClick

        If e.ColumnIndex <> 0 Then
            '未/済のボタン以外は処理終了
            Exit Sub
        End If

        '情報ログ出力
        LogCommon.LogInfo("加工情報画面遷移ボタンを押下しました。",
                          Me.[GetType]().Name)

        'DataGridViewの並び順が変わっている可能性がある為、DataSetからではなく、
        '　DataGridViewから遷移先のオーダーNoを取得する
        Dim dgv As DataGridView = CType(sender, DataGridView)

        If Me.InputStatusComboBox.SelectedIndex = 0 Then
            '登録状態未
            '---画面遷移---
            'columnNameはFormデザイナのDataGridViewの列の編集から対象列のデザイン＞(Name)で確認できる
            'インスタンスを作成する
            Dim f2 As New FS021_02Form()

            '遷移先に(親)受注番号,注文番号,オーダー番号,(子)オーダー番号、品目コード、図面番号、品名、部門コードを反映する
            f2.SalesOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("sales_order_no").Value
            f2.SfOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("sf_order_no").Value
            f2.OyaOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("oya_order_no").Value
            f2.OyaZumennoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("oya_drawing_no").Value
            f2.OyaQtyTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("oya_order_qty").Value
            f2.OyaEknoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("oya_ek_no").Value
            f2.KoOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_order_no").Value
            f2.KoItemNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_item_no").Value
            f2.KoDrawingnoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_drawing_no").Value
            f2.KoItemnameTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_item_name").Value
            f2.KoBumoncodeTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_bumon_code").Value

            '親品目コード(カット属性を取得するために必要)
            f2.oyaItemno = DataGridView1.Rows(e.RowIndex).Cells("oya_item_no").Value

            '遷移先にログイン情報を引き渡し
            f2.TerminalIdLabel.Text = Me.TerminalIdLabel.Text
            f2.KouteiIdLabel.Text = Me.KouteiIdLabel.Text
            f2.AuthorityCodeLabel.Text = Me.AuthorityCodeLabel.Text
            f2.ListPrinterNameLabel.Text = Me.ListPrinterNameLabel.Text
            f2.LabelPrinterNameLabel1.Text = Me.LabelPrinterNameLabel1.Text
            f2.LabelPrinterNameLabel2.Text = Me.LabelPrinterNameLabel2.Text
            f2.LabelPrinterNameLabel3.Text = Me.LabelPrinterNameLabel3.Text
            f2.LabelPrinterNameLabel4.Text = Me.LabelPrinterNameLabel4.Text
            f2.LabelPrinterNameLabel5.Text = Me.LabelPrinterNameLabel5.Text
            f2.HEADERNAMESTRcsv = HEADERNAMESTRcsv

            '01画面非表示
            Me.Hide()
            '子画面を表示
            f2.ShowDialog(Me)
            '子画面インスタンスを開放する
            f2.Dispose()
            If Me.backMenuFlg Or Not nextWindowFlg Then
                'メニューへボタン押下時
                '01画面閉じる
                Me.Close()
            Else
                '01非表示を解除
                Me.Show()
                '検索ボタンのClickイベントを発生させ、再表示する
                SearchButton.PerformClick()
            End If
        Else
            '登録状態済
            '---画面遷移---
            'columnNameはFormデザイナのDataGridViewの列の編集から対象列のデザイン＞(Name)で確認できる
            'インスタンスを作成する
            Dim f3 As New FS021_03Form()

            '遷移先に(親)受注番号,注文番号,オーダー番号,(子)オーダー番号、品目コード、図面番号、品名、部門コードを反映する
            f3.SalesOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("sales_order_no").Value
            f3.SfOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("sf_order_no").Value
            f3.OyaOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("oya_order_no").Value
            f3.KoOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_order_no").Value
            f3.KoItemNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_item_no").Value
            f3.KoDrawingnoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_drawing_no").Value
            f3.KoItemnameTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_item_name").Value
            f3.KoBumoncodeTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("ko_bumon_code").Value
            f3.OyaZumennoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("oya_drawing_no").Value
            f3.OyaQtyTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("oya_order_qty").Value
            f3.OyaEknoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("oya_ek_no").Value

            '親品目コード(カット属性を取得するために必要)
            f3.oyaItemno = DataGridView1.Rows(e.RowIndex).Cells("oya_item_no").Value

            '遷移先にログイン情報を引き渡し
            f3.TerminalIdLabel.Text = Me.TerminalIdLabel.Text
            f3.KouteiIdLabel.Text = Me.KouteiIdLabel.Text
            f3.AuthorityCodeLabel.Text = Me.AuthorityCodeLabel.Text
            f3.ListPrinterNameLabel.Text = Me.ListPrinterNameLabel.Text
            f3.LabelPrinterNameLabel1.Text = Me.LabelPrinterNameLabel1.Text
            f3.LabelPrinterNameLabel2.Text = Me.LabelPrinterNameLabel2.Text
            f3.LabelPrinterNameLabel3.Text = Me.LabelPrinterNameLabel3.Text
            f3.LabelPrinterNameLabel4.Text = Me.LabelPrinterNameLabel4.Text
            f3.LabelPrinterNameLabel5.Text = Me.LabelPrinterNameLabel5.Text
            f3.HEADERNAMESTRcsv = HEADERNAMESTRcsv

            '01画面非表示
            Me.Hide()
            '子画面を表示
            f3.ShowDialog(Me)
            '子画面インスタンスを開放する
            f3.Dispose()
            If Me.backMenuFlg Or Not nextWindowFlg Then
                'メニューへボタン押下時
                '01画面閉じる
                Me.Close()
            Else
                '01非表示を解除
                Me.Show()
                '検索ボタンのClickイベントを発生させ、再表示する
                SearchButton.PerformClick()
            End If
        End If
    End Sub

    ''' <summary>
    ''' クリアボタン押下時イベント処理
    ''' 受注日、出荷日、登録状態を除く検索項目を空白にする
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ClearButton_Click(sender As Object, e As EventArgs) Handles ClearButton.Click

        'DataGridViewに表示しているデータを削除
        FS02101Ds.Clear()

        '検索項目-受注番号と注文番号-を初期化
        Me.SalesOrderNoTextBox.Clear()
        Me.TyuumonNoTextBox.Clear()

        'レコード件数を更新する
        '---レコード件数を更新する---
        Me.RecordCountLabel.Text = String.Format(strKensu, 0)
        DataGridView1.CurrentCell = Nothing

        'メッセージ初期化
        Me.MessageLabel.Text = ""

    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS021_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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
    ''' レコード件数を返す
    ''' </summary>
    ''' <returns>integer</returns>
    Private Function GetCountRecords() As Integer
        Dim intCnt As Integer = 0
        If Not (FS02101Ds.Tables("FS021_01Dt") Is Nothing) Then
            If Not (FS02101Ds.Tables("FS021_01Dt").Rows.Count = 0) Then
                intCnt = FS02101Ds.Tables("FS021_01Dt").Rows.Count
            End If
        End If
        Return intCnt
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

    Private Sub SalesOrderNoTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles SalesOrderNoTextBox.KeyPress

        ''    'キーが [0]～[9] または [BackSpace]等の制御キー以外の場合イベントをキャンセル
        ''    If Not (("0"c <= e.KeyChar And e.KeyChar <= "9"c) Or e.KeyChar = ControlChars.Back) Then
        ''        'コントロールの既定の処理を省略する場合は true
        ''        e.Handled = True
        ''    End If
        e.Handled = Char.IsNumber(e.KeyChar) = False AndAlso Char.IsControl(e.KeyChar) = False
    End Sub

    Private Sub TyuumonNoTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TyuumonNoTextBox.KeyPress

        'キーが [0]～[9] または [BackSpace] 等の制御キーまたは英大文字 または記号以外の場合イベントをキャンセル
        ''e.Handled = Char.IsUpper(e.KeyChar) = False AndAlso Char.IsNumber(e.KeyChar) = False AndAlso Char.IsControl(e.KeyChar) = False AndAlso Char.IsSymbol(e.KeyChar) = False
        e.Handled = Char.IsUpper(e.KeyChar) = False AndAlso Char.IsNumber(e.KeyChar) = False AndAlso Char.IsControl(e.KeyChar) = False AndAlso IsKigo(e.KeyChar) = False
    End Sub

    ''' <summary>
    ''' 指定された文字が記号か否かを判断する。記号ならtrueを返す
    ''' </summary>
    ''' <param name="inChar"></param>
    ''' <returns>boolean</returns>
    Private Function IsKigo(inChar As Char) As Boolean
        'Char.IsSymbol に似せて作成
        Dim wkRtn As Boolean = False
        If inChar = "!"c Or inChar = """"c Or inChar = "#"c Or inChar = "$"c Or inChar = "%"c Or inChar = "&"c Or inChar = "'"c Or
            inChar = "("c Or inChar = ")"c Or inChar = "*"c Or inChar = "+"c Or inChar = ","c Or inChar = "-"c Or inChar = "."c Or
            inChar = "/"c Or inChar = ":"c Or inChar = ";"c Or inChar = "<"c Or inChar = "="c Or inChar = ">"c Or inChar = "?"c Or
            inChar = "@"c Or inChar = "["c Or inChar = "\"c Or inChar = "]"c Or inChar = "^"c Or inChar = "_"c Or inChar = "'"c Or
            inChar = "{"c Or inChar = "|"c Or inChar = "}"c Or inChar = "~"c Then
            wkRtn = True
        End If
        Return wkRtn
    End Function

End Class
