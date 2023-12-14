Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports TJMDesign.Fpi.FpiInquiry

Public Class FS026_01Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Dim connection As New SqlClient.SqlConnection
    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "状況,受注番号,店舗名,SF受注番号,仕入先名,出荷週,出荷日,物件名,ラインカラー名"

    '複数のメソッドで同じDataSetを使用する
    Dim FS02601Ds As DataSet = New DataSet("FS026_01Ds")

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

    '画面表示が完了したかの判断用
    Dim displayFlg As Boolean
    '検索処理中かの判断用
    Dim nowSearching As Boolean

    'FS026_02から復帰時の一覧表示行･選択行
    Dim firstDispRow As Integer = 0
    Dim selectedRow As Integer = 0

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS026_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS026_01"
        '画面名の設定
        Me.Text = "購買オーダー修正（受注番号一覧）"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        Try
            '---コンボボックス作成処理---
            Dim ds As DataSet = New DataSet("FS026_01Ds")
            Dim Lg As FS026_01Logic = New FS026_01Logic

            '---絞り込み条件：仕入先のコンボボックス作成処理---
            ds = Lg.ReturnShiiresakiDt(connection, ds)

            Me.ShiiresakiComboBox.DataSource = ds.Tables("FS026_01ShiiresakiDt")
            Me.ShiiresakiComboBox.DisplayMember = "code_name"
            Me.ShiiresakiComboBox.ValueMember = "code"
            'サジェスト機能を利用する
            Me.ShiiresakiComboBox.DropDownStyle = ComboBoxStyle.DropDown
            Me.ShiiresakiComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
            Me.ShiiresakiComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend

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
        For i = 0 To headerNameArr.Length - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i
        '行追加・削除不可
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        '行の幅の変更不可
        Me.DataGridView1.AllowUserToResizeRows = False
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
        'テキストアラインの設定
        Me.DataGridView1.Columns("SalesordernoDataGridViewTextBoxColumn").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.DataGridView1.Columns("ShukkaweekDataGridViewTextBoxColumn").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Me.DataGridView1.Columns("ShukkadateDataGridViewTextBoxColumn").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        'セルの罫線
        Me.DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        Me.DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        Me.DataGridView1.GridColor = Color.Silver

        '一覧を再表示する
        Call DispIchiran()

        '---画面表示の完了---
        displayFlg = True

    End Sub

    ''' <summary>
    ''' 「メニューへ戻る」ボタン押下時処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MenuButton_Click(sender As Object, e As EventArgs) Handles MenuButton.Click
        'フラグをオン
        backMenuFlg = True
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS026_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        'コネクションを破棄する
        connection.Dispose()
        If Not backMenuFlg Then
            'メニューへ戻る場合はアプリケーションを終了しない
            Application.Exit()
        End If
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' 検索条件「出荷先」変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ShiiresakiComboBox_SelectedValueChanged(sender As Object, e As EventArgs) Handles ShiiresakiComboBox.SelectedValueChanged
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        '一覧を再表示する
        Call DispIchiran()
    End Sub

    ''' <summary>
    ''' 一覧.選択ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        '情報ログ出力
        LogCommon.LogInfo("選択ボタンを押下しました。",
                          Me.[GetType]().Name)

        'DataGridViewの並び順が変わっている可能性がある為、DataSetからではなく、DataGridViewから遷移先へ引き渡す情報を取得する
        Dim dgv As DataGridView = CType(sender, DataGridView)

        If dgv.Columns(e.ColumnIndex).Name = "select" Then

            '---画面遷移---
            'インスタンスを作成する
            Dim f As New FS026_02Form()

            '遷移先に受注番号を反映する
            f.SalesOrderNoLabel.Text = Me.DataGridView1.Rows(e.RowIndex).Cells("SalesordernoDataGridViewTextBoxColumn").Value.ToString()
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

            'FS026_02にて保存ボタン･完了ボタンクリック時、一覧を再表示する
            If f.needRefresh Then
                firstDispRow = DataGridView1.FirstDisplayedScrollingRowIndex
                selectedRow = Me.DataGridView1.CurrentCell.RowIndex
                DispIchiran()
                Me.Timer1.Interval = 50
                Me.Timer1.Enabled = True
            End If
            f.Dispose()

        End If
    End Sub

    ''' <summary>
    ''' 一覧の表示行位置・選択行の復帰
    ''' 　タイマーで繰り返し処理しないと正しい位置に戻らない？
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If DataGridView1.FirstDisplayedScrollingRowIndex = firstDispRow Then Me.Timer1.Enabled = False
        DataGridView1.Rows(selectedRow).Selected = True
        DataGridView1.FirstDisplayedScrollingRowIndex = firstDispRow
    End Sub

    ''' <summary>
    ''' 絞り込み条件に合致するデータを検索し、一覧に表示する
    ''' </summary>
    Private Sub DispIchiran()

        If nowSearching Then Exit Sub
        nowSearching = True

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '絞り込み条件(仕入先コード)を格納
        Dim Shiiresaki As String = Me.ShiiresakiComboBox.SelectedValue.ToString()

        Dim Lg As FS026_01Logic = New FS026_01Logic
        Try
            '---検索処理---
            FS02601Ds = Lg.CreateFS026_01Dataset(connection, Shiiresaki)

            '検索時に照会ボタンがある場合は、DataGridViewに残る為、削除
            If (Me.DataGridView1.Columns.Contains("select")) Then
                Me.DataGridView1.Columns.Remove("select")
            End If

            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = FS02601Ds.Tables("FS026_01Dt")

            '---照会ボタンを設定---
            Dim detailbutton = New DataGridViewButtonColumn()
            '列名
            detailbutton.Name = "select"
            '列先頭
            detailbutton.HeaderText = ""
            'ボタンに表示される文言
            detailbutton.Text = "選択"
            detailbutton.UseColumnTextForButtonValue = True
            '照会ボタンを追加
            Me.DataGridView1.Columns.Insert(0, detailbutton)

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
            nowSearching = False
        End Try

    End Sub

End Class
