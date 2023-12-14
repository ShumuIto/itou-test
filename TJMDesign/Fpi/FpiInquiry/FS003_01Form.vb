Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Public Class FS003_01Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Dim connection As New SqlClient.SqlConnection

    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "オーダーNo,注文番号,受注番号,出荷日,数量,品目番号,品名,寸法・仕様,部門,参照番号,オーダー番号,一時置場,規格外番号"

    '複数のメソッドで同じDataSetを使用する
    Dim FS00301Ds As DataSet = New DataSet("FS003_01Ds")

    '照会ボタンを押下した際の行数を格納
    Dim detailOrderNo As String

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS003_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS003_01"
        '画面名の設定
        Me.Text = "製造オーダー　照会メンテナンス 検索"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '---入力桁数制限---
        'オーダーNo　10文字
        Me.OrderNoTextBox.MaxLength = 10
        '品目番号　12文字
        Me.ItemNoTextBox.MaxLength = 12
        '注文番号　10文字
        Me.TyuumonNoTextBox.MaxLength = 10
        '品名　20文字
        Me.ItemNameTextBox.MaxLength = 20
        '参照番号　10文字
        Me.OyaOrderNoTextBox.MaxLength = 10
        '一時置場　10文字
        Me.LocationNoTextBox.MaxLength = 10
        '規格外番号　6文字
        Me.EkNoTextBox.MaxLength = 6
        '受注番号　6文字
        Me.SalesOrderNoTextBox.MaxLength = 6
        'オーダー状態　2文字
        Me.OrderStatusTextBox.MaxLength = 2

        '---検索条件：出荷日の書式設定---
        Me.ShukkaDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.ShukkaDateTimePicker.CustomFormat = "yyyy/MM/dd"

        '---検索条件：出荷日のDateTimePickerを非活性とする---
        Me.ShukkaDateCheckBox.Checked = False
        Me.ShukkaDateTimePicker.Enabled = False

        '---IMEモードを禁止する---
        'オーダーNo
        Me.OrderNoTextBox.ImeMode = ImeMode.Disable
        '品目番号
        Me.ItemNoTextBox.ImeMode = ImeMode.Disable
        '注文番号
        Me.TyuumonNoTextBox.ImeMode = ImeMode.Disable
        '参照番号
        Me.OyaOrderNoTextBox.ImeMode = ImeMode.Disable
        '出荷日
        Me.ShukkaDateTimePicker.ImeMode = ImeMode.Disable
        '規格外番号
        Me.EkNoTextBox.ImeMode = ImeMode.Disable
        '受注番号
        Me.SalesOrderNoTextBox.ImeMode = ImeMode.Disable
        'オーダー状態
        Me.OrderStatusTextBox.ImeMode = ImeMode.Disable

        Try
            '---検索条件：部門コードのコンボボックス作成処理---
            Dim ds As DataSet = New DataSet("FS003_01Ds")
            Dim Lg As FS003_01Logic = New FS003_01Logic

            ds = Lg.ReturnBumonCode(connection, ds)
            BumonCodeComboBox.DataSource = ds.Tables("FS003_01BumonDt")
            BumonCodeComboBox.DisplayMember = "bumon_code"
            BumonCodeComboBox.ValueMember = "bumon_code"
            'テキスト編集不可とする
            BumonCodeComboBox.DropDownStyle = ComboBoxStyle.DropDownList

            '---検索条件：部門コードのコンボボックス作成処理---
            ds = Lg.ReturnLineColor(connection, ds)
            LineColorComboBox.DataSource = ds.Tables("FS003_01LineDt")
            LineColorComboBox.DisplayMember = "line_color_name"
            LineColorComboBox.ValueMember = "line_data"
            'テキスト編集不可とする
            LineColorComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        Catch ex As Exception
            MessageBox.Show(
                "コンボボックス生成時にエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "コンボボックス生成時にエラーが発生しました。"

        End Try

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

        '---レコード件数を更新する---
        Me.RecordCountLabel.Text = CreateCountRecords()

    End Sub

    ''' <summary>
    ''' 「検索ボタン」押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub SearchButton_Click(sender As Object, e As EventArgs) Handles SearchButton.Click
        '情報ログ出力
        LogCommon.LogInfo("検索ボタンを押下しました。",
                          Me.[GetType]().Name)

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '入力フォームの値を格納
        Dim Inputs As FS003_01Inputs = New FS003_01Inputs
        Inputs.order_no = Me.OrderNoTextBox.Text
        Inputs.tyuumon_no = Me.TyuumonNoTextBox.Text
        If (Me.ShukkaDateCheckBox.Checked) Then
            Inputs.shukka_date = Me.ShukkaDateTimePicker.Value.ToShortDateString
        Else
            Inputs.shukka_date = ""
        End If
        Inputs.sales_order_no = Me.SalesOrderNoTextBox.Text
        Inputs.item_no = Me.ItemNoTextBox.Text
        Inputs.item_name = Me.ItemNameTextBox.Text
        Inputs.location_no = Me.LocationNoTextBox.Text
        Inputs.order_status = Me.OrderStatusTextBox.Text
        Inputs.bumon_code = Me.BumonCodeComboBox.SelectedItem("bumon_code").ToString
        Inputs.oya_order_no = Me.OyaOrderNoTextBox.Text
        Inputs.ek_no = Me.EkNoTextBox.Text
        If Not (Me.LineColorComboBox.SelectedItem("line_data").ToString.Equals("")) Then
            Inputs.LineCode = Me.LineColorComboBox.SelectedItem("line_data").ToString.Substring(0, 2)
            Inputs.LineColorNo = Me.LineColorComboBox.SelectedItem("line_data").ToString.Substring(2)
        Else
            Inputs.LineCode = ""
            Inputs.LineColorNo = ""
        End If

        '検索時に照会ボタンがある場合は、DataGridViewに残る為、削除
        If (Me.DataGridView1.Columns.Contains("detail")) Then
            Me.DataGridView1.Columns.Remove("detail")
        End If

        Try
            '---検索処理---
            Dim Lg As FS003_01Logic = New FS003_01Logic
            FS00301Ds = Lg.CreateFS003_01Dataset(connection, Inputs)

            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = FS00301Ds.Tables("FS003_01Dt")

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

    End Sub

    ''' <summary>
    ''' 照会ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellContentClick(ByVal sender As Object,
        ByVal e As DataGridViewCellEventArgs) _
        Handles DataGridView1.CellContentClick
        'DataGridViewの並び順が変わっている可能性がある為、DataSetからではなく、
        '　DataGridViewから遷移先のオーダーNoを取得する
        Dim dgv As DataGridView = CType(sender, DataGridView)


        If dgv.Columns(e.ColumnIndex).Name = "detail" Then
            '情報ログ出力
            LogCommon.LogInfo("照会ボタンを押下しました。",
                          Me.[GetType]().Name)

            '---画面遷移---
            'columnNameはFormデザイナのDataGridViewの列の編集から対象列のデザイン＞(Name)で確認できる
            'インスタンスを作成する
            Dim f As New FS003_02Form()

            '詳細画面が閉じられた時のイベント処理用にオーダーNoを格納する
            detailOrderNo = DataGridView1.Rows(e.RowIndex).Cells("OrdernoDataGridViewTextBoxColumn").Value

            '遷移先にオーダーNoを反映する
            f.OrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("OrdernoDataGridViewTextBoxColumn").Value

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

            '子画面終了時再検索「はい」が選択された場合
            If System.Windows.Forms.DialogResult.OK = f.ShowDialog() Then
                '検索ボタンのClickイベントを発生させ、再表示する
                SearchButton.PerformClick()

                'フォーカスを押下した照会ボタン列・行に移動
                For i As Integer = 0 To Me.DataGridView1.RowCount - 1
                    Dim value As String = DataGridView1.Rows(i).Cells("OrdernoDataGridViewTextBoxColumn").Value
                    If (Equals(value, detailOrderNo)) Then
                        'DataGridViewの先頭行を押下した照会ボタンに合わせる
                        DataGridView1.FirstDisplayedScrollingRowIndex = i
                        'DataGridViewのフォーカスを該当行の先頭列に合わせる
                        DataGridView1.CurrentCell = DataGridView1(0, i)
                        Exit For
                    End If
                Next
            End If
        End If
    End Sub

    ''' <summary>
    ''' CSVダウンロードボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CsvDownloadButton_Click(sender As Object, e As EventArgs) Handles CsvDownloadButton.Click

        If Not (FS00301Ds.Tables("FS003_01Dt") Is Nothing) Then
            If Not (FS00301Ds.Tables("FS003_01Dt").Rows.Count = 0) Then
                Try
                    '共通処理を使用する
                    Dim Lc As LogicCommon = New LogicCommon
                    'チェックデジットのカラムをCSV出力対象外とする
                    Dim excludedList As Integer() = New Integer() {}
                    '出力先はファイルダイアログで選択可能とする
                    Dim sfd = Lc.createSaveFileDialog()
                    '「保存する」を押下した場合のみ、CSV出力する
                    If sfd.ShowDialog() = DialogResult.OK Then
                        Lc.ConvertDataTableToCsv(FS00301Ds.Tables("FS003_01Dt"),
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

        'DataGridViewに表示しているデータを削除
        FS00301Ds.Clear()

        '入力フォームを初期化
        Me.OrderNoTextBox.Clear()
        Me.TyuumonNoTextBox.Clear()
        Me.ShukkaDateTimePicker.Value = Today
        Me.ShukkaDateCheckBox.Checked = False
        Me.ShukkaDateTimePicker.Enabled = False
        Me.SalesOrderNoTextBox.Clear()
        Me.ItemNoTextBox.Clear()
        Me.ItemNameTextBox.Clear()
        Me.LocationNoTextBox.Clear()
        Me.OrderStatusTextBox.Clear()
        Me.BumonCodeComboBox.SelectedIndex = 0
        Me.OyaOrderNoTextBox.Clear()
        Me.EkNoTextBox.Clear()
        Me.LineColorComboBox.SelectedIndex = 0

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
    Private Sub FS003_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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
        If Not (FS00301Ds.Tables("FS003_01Dt") Is Nothing) Then
            If Not (FS00301Ds.Tables("FS003_01Dt").Rows.Count = 0) Then
                str = String.Format(str, FS00301Ds.Tables("FS003_01Dt").Rows.Count)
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
