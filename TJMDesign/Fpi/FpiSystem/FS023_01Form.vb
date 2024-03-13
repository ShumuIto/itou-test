Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon

Public Class FS023_01Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Dim connection As New SqlClient.SqlConnection
    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "配車No,運送会社,車型,配送形態,配車情報,ST"

    '複数のメソッドで同じDataSetを使用する
    Dim FS02301Ds As DataSet = New DataSet("FS023_01Ds")

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

    '画面表示が完了したかの判断用
    Dim displayFlg As Boolean
    '検索処理中かの判断用
    Dim nowSearching As Boolean
#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS023_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS023_01"
        '画面名の設定
        Me.Text = "出荷積込チェック"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '---カレンダーの初期値隠しラベルの設定---
        Me.BlankLabel.BackColor = Me.ShukkaDateTimePicker.CalendarMonthBackground
        Me.BlankLabel.BorderStyle = System.Windows.Forms.BorderStyle.None

        '---検索条件：受注日の書式設定---
        Me.ShukkaDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.ShukkaDateTimePicker.CustomFormat = "yyyy/MM/dd"
        Me.ShukkaDateTimePicker.Value = Today '設計書では"初期値は空白"となっているが...

        '---検索条件：受注日(DateTimePicker)の設定---
        Me.ShukkaDateTimePicker.Checked = False
        Me.ShukkaDateTimePicker.Enabled = True
        Me.ShukkaDateTimePicker.ImeMode = ImeMode.Disable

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
        'ヘッダ行の高さを固定する
        Me.DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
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
        '非表示列の設定
        Me.DataGridView1.Columns("NameDataGridViewTextBoxColumn").Visible = False
        'セルの罫線
        Me.DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        Me.DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        Me.DataGridView1.GridColor = Color.Silver

        '---画面表示の完了---
        displayFlg = True

    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS023_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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

    ''' <summary>
    ''' 一覧.照会ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        '情報ログ出力
        LogCommon.LogInfo("照会ボタンを押下しました。",
                          Me.[GetType]().Name)

        'DataGridViewの並び順が変わっている可能性がある為、DataSetからではなく、
        '　DataGridViewから遷移先の配車№を取得する
        Dim dgv As DataGridView = CType(sender, DataGridView)

        If dgv.Columns(e.ColumnIndex).Name = "detail" Then

            ''---画面遷移---
            ''columnNameはFormデザイナのDataGridViewの列の編集から対象列のデザイン＞(Name)で確認できる
            'インスタンスを作成する
            Dim f As New FS023_02Form()

            ''遷移先に配車№を反映する
            Dim sHaishaNo As String = Me.DataGridView1.Rows(e.RowIndex).Cells("HaishanoDataGridViewTextBoxColumn").Value.ToString()
            'MessageBox.Show("配車№:" & sHaishaNo & " 子画面を起動します")
            f.HaishaNoLabel.Text = sHaishaNo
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

        End If
    End Sub

    ''' <summary>
    ''' カレンダードロップダウン及びキー入力時
    '''   空白ラベル(カレンダーの目隠し)を非表示にする
    ''' </summary>
    ''' <param name="sender"></param>
    Private Sub ShukkaDateTimePicker_DropDown(sender As Object, e As EventArgs) Handles ShukkaDateTimePicker.DropDown
        Me.BlankLabel.Visible = False
    End Sub
    Private Sub ShukkaDateTimePicker_KeyDown(sender As Object, e As KeyEventArgs) Handles ShukkaDateTimePicker.KeyDown
        Me.BlankLabel.Visible = False
    End Sub
    Private Sub BlankLabel_Click(sender As Object, e As EventArgs) Handles BlankLabel.Click
        Me.ShukkaDateTimePicker.Focus()
    End Sub

    ''' <summary>
    ''' 検索条件「出荷日」変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ShukkaDateTimePicker_ValueChanged(sender As Object, e As EventArgs) Handles ShukkaDateTimePicker.ValueChanged
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        '一覧を再表示する
        Call DispIchiran()
    End Sub

    ''' <summary>
    ''' 検索条件に合致するデータを検索し、一覧に表示する
    ''' </summary>
    ''' <param name="initFlg"></param>
    Private Sub DispIchiran()

        If nowSearching Then Exit Sub
        nowSearching = True

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '入力フォームの値を格納
        Dim Inputs As FS023_01Inputs = New FS023_01Inputs
        '出荷日
        Inputs.shukka_date = Me.ShukkaDateTimePicker.Value.ToShortDateString

        Dim Lg As FS023_01Logic = New FS023_01Logic
        Try
            '---検索処理---
            FS02301Ds = Lg.CreateFS023_01Dataset(connection, Inputs)

            '検索時に照会ボタンがある場合は、DataGridViewに残る為、削除
            If (Me.DataGridView1.Columns.Contains("detail")) Then
                Me.DataGridView1.Columns.Remove("detail")
            End If

            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = FS02301Ds.Tables("FS023_01Dt")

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
