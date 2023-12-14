Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon

Public Class FS026_02Form
#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String
    Dim LabelPrinterName1 As String
    Dim targetRow As Integer = 0

    '複数のメソッドで同じDataSetを使用する
    Dim FS02602Ds As DataSet = New DataSet("FS026_02Ds")

    'ロジッククラス(トランザクションを維持する為、スコープをモジュールレベルとする)
    Dim Lg As FS026_02Logic = New FS026_02Logic

    'DataGridViewのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "受注番号,店舗名,SF受注番号,仕入先コード,仕入先名,出荷週,出荷日,物件名,ラインカラー名,納期,備考,工程分類,状況,行番号,品目コード,品名,寸法･仕様,数量,明細備考,単価,追記,EK番号,seq"
    'CSV出力のヘッダー（カンマ区切り）
    Const EXPORT_CSV_HEADER = "発注番号" & vbTab & "明細番号" & vbTab & "正味金額" & vbTab & "納入期日" & vbTab & "品目コード" & vbTab & "品名" & vbTab & "プラント" & vbTab & "保管場所" & vbTab & "明細テキスト(購買情報テキスト1)" & vbTab & "明細テキスト(購買情報テキスト2)" & vbTab & "明細テキスト(購買情報テキスト3)" & vbTab & "明細テキスト(購買情報テキスト4)" & vbTab & "明細テキスト(購買情報テキスト5)" & vbTab & "数量" & vbTab & "社内参照番号" & vbTab & "行削除" & vbTab & "行追加" & vbTab & "通貨コード" & vbTab & "価格条件単位"
    '仕入先･備考･工程分類の前回値
    Dim ShiiresakiComboBoxPrevValue As String = String.Empty
    Dim BikouTextBoxPrevValue As String = String.Empty
    Dim KouteiBunruiTextBoxPrevValue As String = String.Empty

    '画面表示が完了したかの判断用
    Dim displayFlg As Boolean = False

    'FS026_01へ復帰時、一覧を再表示するか？
    Public needRefresh As Boolean = False

    Dim r3_list_ary As New List(Of SetR3_list)

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS026_02Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS026_02"
        '画面名の設定
        Me.Text = "購買オーダー修正"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '画面上部各コントロールの表示を初期化
        Me.TenpoNameLabel.Text = String.Empty
        Me.SfOrderNoLabel.Text = String.Empty
        Me.ShukkaweekLabel.Text = String.Empty
        Me.ShukkabiLabel.Text = String.Empty
        Me.OrderSubjectLabel.Text = String.Empty
        Me.LineColorNameLabel.Text = String.Empty
        Me.ShiiresakiComboBox.SelectedValue = String.Empty
        Me.NoukiDateTimePicker.Value = CDate("1900/1/1")
        Me.BikouTextBox.Text = String.Empty
        Me.KouteiBunruiTextBox.Text = String.Empty

        '仕入先コンボのフォント設定(これでMetroと同じになるか？)
        Dim mf As MetroFramework.Fonts.FontResolver = New MetroFramework.Fonts.FontResolver
        Me.ShiiresakiComboBox.Font = mf.ResolveFont("Segoe UI 標準", 12.5, FontStyle.Regular, GraphicsUnit.Pixel)
        With Me.DataGridView1
            '---DataGridViewの設定を変更---
            'デフォルトのカラム横幅では、カラムヘッダの改行が発生する為、先に横幅を広げる
            For i As Integer = 13 To 20
                .Columns(i).Width = 200
            Next
            'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
            Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
            For i = 0 To headerNameArr.Length - 1
                DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
            Next i
            '行追加・削除不可
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            '行の幅の変更不可
            .AllowUserToResizeRows = False
            '行ヘッダ（左端）を非表示
            .RowHeadersVisible = False
            '列の幅の変更不可
            .AllowUserToResizeColumns = False
            '行の幅の変更不可
            .AllowUserToResizeRows = False
            '複数行選択不可
            .MultiSelect = False
            '一覧列非表示の設定

            .Columns("SalesordernoDataGridViewTextBoxColumn").Visible = False
            .Columns("TenponameDataGridViewTextBoxColumn").Visible = False
            .Columns("SfordernoDataGridViewTextBoxColumn").Visible = False
            .Columns("ShiiresakicodeDataGridViewTextBoxColumn").Visible = False
            .Columns("NameDataGridViewTextBoxColumn").Visible = False
            .Columns("ShukkaweekDataGridViewTextBoxColumn").Visible = False
            .Columns("ShukkadateDataGridViewTextBoxColumn").Visible = False
            .Columns("OrdersubjectDataGridViewTextBoxColumn").Visible = False
            .Columns("LinecolornameDataGridViewTextBoxColumn").Visible = False
            .Columns("NounyudateDataGridViewTextBoxColumn").Visible = False
            .Columns("HeaderbikouDataGridViewTextBoxColumn").Visible = False
            .Columns("KouteibunruicodeDataGridViewTextBoxColumn").Visible = False
            .Columns("JokyoDataGridViewTextBoxColumn").Visible = False
            .Columns("SeqDataGridViewTextBoxColumn").Visible = False
            'テキストアラインの設定
            .Columns("SalesordergyoDataGridViewTextBoxColumn").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("ItemnoDataGridViewTextBoxColumn").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("OrderqtyDataGridViewTextBoxColumn").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            .Columns("UnitpriceDataGridViewTextBoxColumn").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

            '入力桁数の設定
            CType(.Columns("SalesordergyoDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).MaxInputLength = 6
            CType(.Columns("ItemnoDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).MaxInputLength = 12
            CType(.Columns("ItemnameDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).MaxInputLength = 40
            CType(.Columns("SunpoushiyouDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).MaxInputLength = 32
            CType(.Columns("OrderqtyDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).MaxInputLength = 7
            CType(.Columns("MeisaibikouDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).MaxInputLength = 50
            CType(.Columns("UnitpriceDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).MaxInputLength = 7
            '入力不可に設定
            .Columns("CommentDataGridViewTextBoxColumn").ReadOnly = True
            .Columns("EknoDataGridViewTextBoxColumn").ReadOnly = True
            'コピーモード
            .ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable
            'セルの罫線
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
            .GridColor = Color.Silver
            'DataGridViewの横幅を自動調整
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        End With
        Try
            '---コンボボックス作成処理---
            Dim ds As DataSet = New DataSet("FS026_02Ds")
            Dim Lg1 As FS026_01Logic = New FS026_01Logic

            '---絞り込み条件：仕入先のコンボボックス作成処理---
            ds = Lg1.ReturnShiiresakiDt(connection, ds)
            With Me.ShiiresakiComboBox
                .DataSource = ds.Tables("FS026_01ShiiresakiDt")
                .DisplayMember = "code_name"
                .ValueMember = "code"
                'サジェスト機能を利用する
                .DropDownStyle = ComboBoxStyle.DropDown
                .AutoCompleteSource = AutoCompleteSource.ListItems
                .AutoCompleteMode = AutoCompleteMode.SuggestAppend
            End With
        Catch ex As Exception
            MessageBox.Show("コンボボックス生成時にエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "コンボボックス生成時にエラーが発生しました。"

        End Try

        '---画面初期表示---
        Try
            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor
            '---ヘッダ･明細検索処理---
            FS02602Ds = Lg.CreateFS026_02Dataset(connection, Me.SalesOrderNoLabel.Text)

        Catch ex As Exception
            Dim errNumber As String = DirectCast(ex, SqlClient.SqlException).Number.ToString()
            MessageBox.Show("検索時にエラー(" & errNumber & ")が発生しました。検索処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "検索時にエラー(" & errNumber & ")が発生しました。検索処理を中断します。"
            '処理続行不能の為、画面を閉じる
            Me.Close()
        Finally
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default
        End Try

        '結果をフォーム(上段の店舗名～工程分類)に設定
        Dim dataNotFound As Boolean = False
        If 1 <= FS02602Ds.Tables("FS026_02Dt").Rows.Count Then
            Dim dr As DataRow = FS02602Ds.Tables("FS026_02Dt").Rows(0)
            Me.TenpoNameLabel.Text = Lg.GetValueFromDt(dr, "tenpo_name")
            Me.SfOrderNoLabel.Text = Lg.GetValueFromDt(dr, "sf_order_no")
            Me.ShukkaweekLabel.Text = Lg.GetValueFromDt(dr, "shukka_week")
            Me.ShukkabiLabel.Text = Lg.GetValueFromDt(dr, "shukka_date", "yyyy/M/d")
            Me.OrderSubjectLabel.Text = Lg.GetValueFromDt(dr, "order_subject")
            Me.LineColorNameLabel.Text = Lg.GetValueFromDt(dr, "line_color_name")
            Me.ShiiresakiComboBox.SelectedValue = Lg.GetValueFromDt(dr, "shiiresaki_code")
            Me.NoukiDateTimePicker.Value = Lg.GetValueFromDt(dr, "nounyu_date",, "1900/1/1")
            Me.BikouTextBox.Text = Lg.GetValueFromDt(dr, "header_bikou")
            Me.KouteiBunruiTextBox.Text = Lg.GetValueFromDt(dr, "koutei_bunrui_code")
        Else
            dataNotFound = True
        End If

        '結果をDataGridViewに設定
        Me.DataGridView1.DataSource = FS02602Ds.Tables("FS026_02Dt")

        '---削除ボタンを設定---
        Dim delbutton = New DataGridViewButtonColumn()
        '列名
        delbutton.Name = "del"
        '列先頭
        delbutton.HeaderText = ""
        'ボタンに表示される文言
        delbutton.Text = "削除"
        delbutton.UseColumnTextForButtonValue = True
        '削除ボタンを追加
        Me.DataGridView1.Columns.Insert(Me.DataGridView1.ColumnCount - 1, delbutton)


        'メニューボタン非表示
        Me.MenuButton.Visible = False

        If dataNotFound Then
            MessageBox.Show("購買オーダー修正データが見つかりません",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End If

        '仕入先･備考･工程分類の前回値
        ShiiresakiComboBoxPrevValue = Me.ShiiresakiComboBox.SelectedValue
        BikouTextBoxPrevValue = Me.BikouTextBox.Text
        KouteiBunruiTextBoxPrevValue = Me.KouteiBunruiTextBox.Text

        '---画面表示の完了---
        displayFlg = True

    End Sub

    ''' <summary>
    ''' キャンセルボタン押下時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CancelButton_Click(sender As Object, e As EventArgs) Handles CancelButton.Click
        'キャンセル確認
        Dim result As DialogResult = MessageBox.Show("変更内容が保存されません。よろしいですか？",
                                                     "確認",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question,
                                                     MessageBoxDefaultButton.Button2)
        If result = DialogResult.No Then
            Exit Sub
        End If
        'トランザクションをロールバック
        Lg.RollbackTran()
        '画面を閉じる
        Me.Close()
    End Sub

    ''' <summary>
    ''' 保存ボタン押下時
    '''   受注番号の行番号の存在チェックをし問題なければ、トランザクションをコミットして画面を受注番号一覧に戻す
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub HozonButton_Click(sender As Object, e As EventArgs) Handles HozonButton.Click

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '受注番号の行番号存在チェック
        If IsExistsOrderNoGyo() = False Then
            Cursor.Current = Cursors.Default
            Exit Sub
        End If
        'CSV出力
        exporCSV_ary()
        'トランザクションをコミットする
        Lg.CommitTran()

        'カーソルを通常状態とする
        Cursor.Current = Cursors.Default

        'FS026_01の一覧を再表示する
        needRefresh = True

        '画面を閉じる
        Me.Close()

    End Sub

    ''' <summary>
    ''' 完了ボタン押下時
    '''   受注番号の行番号の存在チェックをし問題なければ、抽出されている行の状況に1を立て、トランザクションをコミットする。その後、画面を受注番号一覧に戻す
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub KanryoButton_Click(sender As Object, e As EventArgs) Handles KanryoButton.Click

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '受注番号の行番号存在チェック
        If IsExistsOrderNoGyo() = False Then
            Cursor.Current = Cursors.Default
            Exit Sub
        End If


        exporCSV_ary()

        '抽出されている行の状況に1を立てる
        UpdateKobaiOrderModifyAll("status", "1")

        'トランザクションをコミットする
        Lg.CommitTran()

        'カーソルを通常状態とする
        Cursor.Current = Cursors.Default

        'FS026_01の一覧を再表示する
        needRefresh = True

        '画面を閉じる
        Me.Close()

    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS026_02Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        'コネクションを閉じ、破棄する
        connection.Close()
        connection.Dispose()
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' 仕入先コンボボックスの選択値変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ShiiresakiComboBox_SelectedValueChanged(sender As Object, e As EventArgs) Handles ShiiresakiComboBox.SelectedValueChanged
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        If Not Me.ShiiresakiComboBox.SelectedValue.ToString().Equals(ShiiresakiComboBoxPrevValue) Then
            '値が変更された場合、購買オーダー修正データを更新する
            UpdateKobaiOrderModifyAll("shiiresaki_code", "'" & Me.ShiiresakiComboBox.SelectedValue.ToString() & "'")
            '新たに入力された値を保存する
            ShiiresakiComboBoxPrevValue = Me.ShiiresakiComboBox.SelectedValue.ToString()
        End If
    End Sub

    ''' <summary>
    ''' 納期(DateTimePicker)の選択値変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub NoukiDateTimePicker_ValueChanged(sender As Object, e As EventArgs) Handles NoukiDateTimePicker.ValueChanged
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        '値が変更された場合、購買オーダー修正データを更新する
        UpdateKobaiOrderModifyAll("nounyu_date", "'" & Me.NoukiDateTimePicker.Value.ToString("yyyy-MM-dd") & "'")
    End Sub

    ''' <summary>
    ''' 備考(画面上部項目)の変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub BikouTextBox_Validated(sender As Object, e As EventArgs) Handles BikouTextBox.Validated
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        If Not Me.BikouTextBox.Text.Equals(BikouTextBoxPrevValue) Then
            '値が変更された場合、購買オーダー修正データを更新する
            UpdateKobaiOrderModifyAll("header_bikou", "'" & Me.BikouTextBox.Text & "'")
            '新たに入力された値を保存する
            BikouTextBoxPrevValue = Me.BikouTextBox.Text
        End If
    End Sub

    ''' <summary>
    ''' 工程分類(画面上部項目)の変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub KouteiBunruiTextBox_Validated(sender As Object, e As EventArgs) Handles KouteiBunruiTextBox.Validated
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        If Not Me.KouteiBunruiTextBox.Text.Equals(KouteiBunruiTextBoxPrevValue) Then
            '値が変更された場合、購買オーダー修正データを更新する
            UpdateKobaiOrderModifyAll("koutei_bunrui_code", "'" & Me.KouteiBunruiTextBox.Text & "'")
            '新たに入力された値を保存する
            KouteiBunruiTextBoxPrevValue = Me.KouteiBunruiTextBox.Text
        End If
    End Sub

    ''' <summary>
    ''' グリッドの各項目変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellValueChanged
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        Dim dgv As DataGridView = CType(sender, DataGridView)
        Dim colName As String = String.Empty
        Dim colValue As String = String.Empty

        Select Case dgv.Columns(e.ColumnIndex).Name
            Case "SalesordergyoDataGridViewTextBoxColumn"
                colName = "sales_order_gyo"
                If dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString().Trim().Equals("") Then
                    '空白は不都合なので "0" に置き換える
                    dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = "0"
                End If
                colValue = dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString()
                If dgv.Rows(e.RowIndex).Cells("SalesordernoDataGridViewTextBoxColumn").Value.ToString().Equals(String.Empty) Then
                    'sales_order_no列が空は新規追加行(コメントとEK番号を設定する)
                    Dim comment As String = String.Empty
                    Dim ekNo As String = String.Empty
                    Lg.GetComment(connection, Me.SalesOrderNoLabel.Text, colValue, comment, ekNo)
                    dgv.Rows(e.RowIndex).Cells("CommentDataGridViewTextBoxColumn").Value = comment
                    dgv.Rows(e.RowIndex).Cells("EknoDataGridViewTextBoxColumn").Value = ekNo
                End If
            Case "ItemnoDataGridViewTextBoxColumn"
                colName = "item_no"
                colValue = "'" & dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString() & "'"
            Case "ItemnameDataGridViewTextBoxColumn"
                colName = "item_name"
                colValue = "'" & dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString() & "'"
            Case "SunpoushiyouDataGridViewTextBoxColumn"
                colName = "sunpou_shiyou"
                colValue = "'" & dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString() & "'"
            Case "OrderqtyDataGridViewTextBoxColumn"
                colName = "order_qty"
                If dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString().Trim().Equals("") Then
                    '空白は不都合なので "0" に置き換える
                    dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = "0"
                End If
                colValue = dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString()
            Case "MeisaibikouDataGridViewTextBoxColumn"
                colName = "meisai_bikou"
                colValue = "'" & dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString() & "'"
            Case "UnitpriceDataGridViewTextBoxColumn"
                colName = "unit_price"
                If dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString().Trim().Equals("") Then
                    '空白は不都合なので "0" に置き換える
                    dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = "0"
                End If
                colValue = dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString()
            Case Else
                Exit Sub
        End Select
        Dim seq As String = dgv.Rows(e.RowIndex).Cells("SeqDataGridViewTextBoxColumn").Value.ToString()
        '値が変更された場合、購買オーダー修正データを更新する
        UpdateKobaiOrderModify(colName, colValue, seq)
        Stock_list(e.RowIndex, False, False)
    End Sub

    ''' <summary>
    ''' 品目コードのチェック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellValidating(ByVal sender As Object, ByVal e As DataGridViewCellValidatingEventArgs) Handles DataGridView1.CellValidating
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        Dim dgv As DataGridView = CType(sender, DataGridView)
        If dgv.Columns(e.ColumnIndex).Name.Equals("ItemnoDataGridViewTextBoxColumn") Then
            Dim errMsg As String = String.Empty
            Dim itemNo As String = e.FormattedValue.ToString()
            Dim itemName As String = String.Empty
            Dim sunpouShiyou As String = String.Empty
            Select Case Lg.GetItemInfo(connection, itemNo, itemName, sunpouShiyou)
                Case 1
                    errMsg = "入力された品目コードは購入品ではありません"
                Case 2
                    errMsg = "入力された品目コードは品目マスタにありません"
            End Select
            If Not errMsg.Equals(String.Empty) Then
                MessageBox.Show(errMsg,
                                "入力エラー",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                DirectCast(dgv.EditingControl, DataGridViewTextBoxEditingControl).SelectAll()
                e.Cancel = True
            Else
                dgv.Rows(e.RowIndex).Cells("ItemnameDataGridViewTextBoxColumn").Value = itemName
                dgv.Rows(e.RowIndex).Cells("SunpoushiyouDataGridViewTextBoxColumn").Value = sunpouShiyou
            End If
        End If
    End Sub

    ''' <summary>
    ''' データグリッドビューデータエラー(エラーダイアログの上書き)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles DataGridView1.DataError
        If Not (e.Exception Is Nothing) Then
            Dim colName As String = Me.DataGridView1.Columns(e.ColumnIndex).HeaderCell.Value.ToString()
            MessageBox.Show(String.Format("「{0}」({1}行目)の入力値が不正です" & vbCrLf & "{2}",
                            colName, e.RowIndex + 1, e.Exception.Message),
                            "入力エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End If
    End Sub

    ''' <summary>
    ''' 入力された受注番号の行番号が存在するか？
    ''' </summary>
    ''' <returns></returns>
    Private Function IsExistsOrderNoGyo() As Boolean
        Dim ret As Boolean = True
        Dim salesOrderNo As String = Me.SalesOrderNoLabel.Text

        For i As Integer = 0 To Me.DataGridView1.Rows.Count - 1
            Dim salesOderGyo As String = Me.DataGridView1.Rows(i).Cells("SalesordergyoDataGridViewTextBoxColumn").Value.ToString()
            If Lg.IsExistSalesOrderMeisaiData(connection, salesOrderNo, salesOderGyo) = False Then
                MessageBox.Show("行番号: " & salesOderGyo & " (" & (i + 1).ToString() & "行目)は入力できません",
                                "入力エラー",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ret = False
                Exit For
            End If
        Next

        Return ret

    End Function

    ''' <summary>
    ''' 一覧.削除ボタンクリック時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim dgv As DataGridView = CType(sender, DataGridView)
        If dgv.Columns(e.ColumnIndex).Name = "del" Then
            '削除確認
            Dim result As DialogResult = MessageBox.Show("選択行を削除します。よろしいですか？",
                                                         "確認",
                                                         MessageBoxButtons.YesNo,
                                                         MessageBoxIcon.Question,
                                                         MessageBoxDefaultButton.Button2)
            If result = DialogResult.No Then
                Exit Sub
            End If

            Stock_list(e.RowIndex, True, False)

            '購買オーダー修正データの削除
            Dim seq As String = dgv.Rows(e.RowIndex).Cells("SeqDataGridViewTextBoxColumn").Value.ToString() 'DataGridViewから削除キー(seq)を取得する
            Dim ret As Boolean = DeleteKobaiOrderModify(seq)

            If ret Then
                '一覧の行を削除
                Dim dr As DataRow = FS02602Ds.Tables("FS026_02Dt").Select("seq = " & seq)(0)
                FS02602Ds.Tables("FS026_02Dt").Rows.Remove(dr)
            End If
        End If

    End Sub

    ''' <summary>
    ''' 挿入ボタンクリック時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub AddRowButton_Click(sender As Object, e As MouseEventArgs) Handles AddRowButton.Click
        '購買オーダー修正データの追加
        Dim rn As Long = Me.DataGridView1.CurrentCell.RowIndex
        Dim ret As Boolean = InsertKobaiOrderModify()
        If ret Then
            '一覧の行追加
            Dim seq As Integer = Lg.GetLastIdentity(connection)
            If 0 < seq Then
                Dim dr As DataRow = FS02602Ds.Tables("FS026_02Dt").NewRow()
                dr("sales_order_gyo") = "0"
                dr("order_qty") = "1"
                dr("unit_price") = "0"
                dr("seq") = seq.ToString()
                FS02602Ds.Tables("FS026_02Dt").Rows.InsertAt(dr, rn + 1) '現在の選択行の下に新規行を挿入
                Stock_list(rn + 1, False, True)
            End If

        End If
    End Sub

#Region "一覧 入力不可項目の表示色制御"
    Private Sub DataGridView1_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEnter
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        Dim dgv As DataGridView = CType(sender, DataGridView)
        '文字色を変更する
        If dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "CommentDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("CommentDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.DimGray
        ElseIf dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "EknoDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("EknoDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.DimGray
        End If
    End Sub

    Private Sub DataGridView1_CellLeave(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellLeave
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        Dim dgv As DataGridView = CType(sender, DataGridView)
        '文字色を変更する
        If dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "CommentDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("CommentDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.Black
        ElseIf dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "EknoDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("EknoDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.Black
        End If
    End Sub
#End Region

    ''' <summary>
    ''' 購買オーダー修正データの作成
    ''' </summary>
    ''' <param name="updJokyo"></param>
    ''' <param name="i"></param>
    Private Function InsertKobaiOrderModify() As Boolean
        Dim ret As Boolean = True
        '作成処理
        Try
            '入力パラメータの設定
            Dim inputs As New FS026_02Inputs
            inputs.order_no = String.Empty                                           '購買オーダーNo
            inputs.sales_order_no = Me.SalesOrderNoLabel.Text                        '受注番号
            inputs.sales_order_gyo = "0"                                             '行番号
            inputs.item_no = String.Empty                                            '品目コード
            inputs.item_name = String.Empty                                          '品名
            inputs.sunpou_shiyou = String.Empty                                      '寸法･仕様
            inputs.status = "0"                                                      '状況
            inputs.shiiresaki_code = Me.ShiiresakiComboBox.SelectedValue             '仕入先コード
            inputs.order_qty = "0"                                                   '発注数量
            inputs.nounyu_date = Me.NoukiDateTimePicker.Value.ToString("yyyy-MM-dd") '納期
            inputs.unit_price = "0"                                                  '単価
            inputs.meisai_bikou = String.Empty                                       '明細備考
            inputs.header_bikou = Me.BikouTextBox.Text                               'ヘッダー備考
            inputs.koutei_bunrui_code = Me.KouteiBunruiTextBox.Text                  '工程分類
            inputs.user_id = Me.TerminalIdLabel.Text                                 '作成･更新ユーザーID
            '購買オーダー修正データの作成
            Lg.InsertKoubaiOrderModify(connection, inputs)

        Catch ex As Exception
            ret = False
            MessageBox.Show("購買オーダー修正データの作成にてエラーが発生しました。処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "購買オーダー修正データの作成にてエラーが発生しました。処理を中断します。"

        Finally

        End Try

        Return ret

    End Function

    ''' <summary>
    ''' 購買オーダー修正データの対象行を全て更新
    ''' </summary>
    ''' <param name="colName"></param>
    ''' <param name="colValue"></param>
    ''' <returns></returns>
    Private Function UpdateKobaiOrderModifyAll(ByVal colName As String, ByVal colValue As String) As Boolean
        Dim ret As Boolean = True
        '更新処理
        Try
            '入力パラメータの設定
            Dim inputs As New FS026_02Inputs
            inputs.col_name = colName                '更新カラム名
            inputs.col_value = colValue              '更新値
            inputs.user_id = Me.TerminalIdLabel.Text '作成･更新ユーザーID
            For i As Integer = 0 To Me.DataGridView1.Rows.Count - 1
                inputs.seq = Me.DataGridView1.Rows(i).Cells("SeqDataGridViewTextBoxColumn").Value.ToString() '順序番号
                '購買オーダー修正データの更新
                Lg.UpdateKoubaiOrderModify(connection, inputs)
            Next

        Catch ex As Exception
            ret = False
            MessageBox.Show("購買オーダー修正データの更新にてエラーが発生しました。処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "購買オーダー修正データの更新にてエラーが発生しました。処理を中断します。"

        Finally

        End Try

        Return ret

    End Function

    ''' <summary>
    ''' 購買オーダー修正データの指定行のみ更新
    ''' </summary>
    ''' <param name="updJokyo"></param>
    ''' <param name="i"></param>
    Private Function UpdateKobaiOrderModify(ByVal colName As String, ByVal colValue As String, ByVal seq As String) As Boolean
        Dim ret As Boolean = True
        '更新処理
        Try
            '入力パラメータの設定
            Dim inputs As New FS026_02Inputs
            inputs.col_name = colName                '更新カラム名
            inputs.col_value = colValue              '更新値
            inputs.user_id = Me.TerminalIdLabel.Text '作成･更新ユーザーID
            inputs.seq = seq                         '順序番号
            '購買オーダー修正データの更新
            Lg.UpdateKoubaiOrderModify(connection, inputs)

        Catch ex As Exception
            ret = False
            MessageBox.Show("購買オーダー修正データの更新にてエラーが発生しました。処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "購買オーダー修正データの更新にてエラーが発生しました。処理を中断します。"

        Finally

        End Try

        Return ret

    End Function

    ''' <summary>
    ''' 購買オーダー修正データの削除
    ''' </summary>
    ''' <returns></returns>
    Private Function DeleteKobaiOrderModify(ByVal seq As String) As Boolean
        Dim ret As Boolean = True
        '削除処理
        Try
            '購買オーダー修正データの削除
            Lg.DeleteKoubaiOrderModify(connection, seq)

        Catch ex As Exception
            ret = False
            MessageBox.Show("購買オーダー修正データの削除にてエラーが発生しました。処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "購買オーダー修正データの削除にてエラーが発生しました。処理を中断します。"

        Finally

        End Try

        Return ret

    End Function

    ''' <summary>
    ''' CSVを出力する
    ''' </summary>
    Public Sub exporCSV_ary()
        For i = 0 To r3_list_ary.Count - 1
            '明細備考が40文字以内の場合を想定
            Dim meisai_bikou1 As String
            Dim meisai_bikou2 As String
            If r3_list_ary(i).meisai_bikou.Length < 40 Then
                meisai_bikou1 = r3_list_ary(i).meisai_bikou
                meisai_bikou2 = ""
            Else
                meisai_bikou1 = r3_list_ary(i).meisai_bikou.Substring(0, 39)
                meisai_bikou2 = r3_list_ary(i).meisai_bikou.Substring(40)
            End If

            '配列に出力内容を入れる
            Dim csvAry() As String = {
                r3_list_ary(i).r3_koubai_order_no,'
                r3_list_ary(i).r3_koubai_order_gyo,'
                r3_list_ary(i).order_qty * r3_list_ary(i).unit_price,'
                NoukiDateTimePicker.Value.ToString("yyyyMMdd"),
                r3_list_ary(i).item_no,'                
                r3_list_ary(i).item_name,'                
                "0001",'                
                "1810",'                
                meisai_bikou1,'                
                meisai_bikou2,'                
                "",'                
                "",'                
                "",'                
                r3_list_ary(i).order_qty,'                
                "",'                
                r3_list_ary(i).gyo_delete_flag,'                
                r3_list_ary(i).gyo_add_flag,'                
                "JPY",'                
                "1"'
            }
            'CSVファイルに書き込むときに使うEncoding
            Dim enc As System.Text.Encoding =
            System.Text.Encoding.GetEncoding("Shift_JIS")

            'ファイルパスの設定（コンフィグから取得）
            Dim csvPath As String = ConfigurationManager.AppSettings("FS026_2_R3Renkei_CSV_Export_FolderPass").ToString
            '出力ファイル名（固定値）
            Dim fileName As String = "ZPKHM001.txt"

            'ヘッダーの書き込みをファイルの存在で判定する
            Dim writeHeader_flg As Boolean = False
            If System.IO.File.Exists(csvPath & "\" & fileName) = False Then
                writeHeader_flg = True
            End If

            '書き込むファイルを開く
            Dim sr As New System.IO.StreamWriter(csvPath & "\" & fileName, True, enc)

            If writeHeader_flg Then
                sr.WriteLine(EXPORT_CSV_HEADER)
            End If

            For k = 0 To csvAry.Count - 1
                'フィールドの取得
                Dim field As String = csvAry(k).ToString()
                'フィールドを書き込む
                sr.Write(field)
                '【tab】を書き込む
                If csvAry.Count - 1 > k Then
                    sr.Write(vbTab)
                End If
            Next
            sr.WriteLine()
            sr.Close()
        Next

    End Sub

    ''' <summary>
    ''' 変更があった行を蓄積させる
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    ''' <param name="delete_flag">削除されたかの判定</param>
    ''' <param name="add_flag">追加されたかの判定</param>
    ''' <returns></returns>
    Public Function Stock_list(ByVal row_index As Integer, ByVal delete_flag As Boolean, ByVal add_flag As Boolean)
        Dim r3_list As SetR3_list = New SetR3_list()
        Dim r3_dr As DataRow = FS02602Ds.Tables("FS026_02Dt").Rows(row_index)
        Dim delete_str = "X"
        Dim add_str = "X"
        'seqの検索
        Dim find_ary_index = r3_list_ary.FindIndex(Function(s) s.seq = Lg.GetValueFromDt(r3_dr, "seq"))

        If find_ary_index > -1 And add_flag = False And delete_flag = False Then
            '項目変更時の検索で同じseqがあった場合
            With r3_list_ary.Item(find_ary_index)
                .r3_koubai_order_gyo = Lg.GetValueFromDt(r3_dr, "r3_koubai_order_gyo")
                .item_no = Lg.GetValueFromDt(r3_dr, "item_no")
                .item_name = Lg.GetValueFromDt(r3_dr, "item_name")
                .order_qty = Lg.GetValueFromDt(r3_dr, "order_qty")
                .unit_price = Lg.GetValueFromDt(r3_dr, "unit_price")
                .meisai_bikou = Lg.GetValueFromDt(r3_dr, "meisai_bikou")
            End With

        ElseIf ((find_ary_index > -1) = False) And add_flag = True And delete_flag = False Then
            '一行前の取得
            Dim pre_row_index As Integer
            pre_row_index = FS02602Ds.Tables("FS026_02Dt").Rows.IndexOf(r3_dr) - 1
            '行追加時（同一のseqはないと考えfalseの場合のみ）
            With r3_list
                .seq = Lg.GetValueFromDt(r3_dr, "seq")
                .r3_koubai_order_no = Lg.GetValueFromDt(FS02602Ds.Tables("FS026_02Dt").Rows(pre_row_index), "r3_koubai_order_no")
                .r3_koubai_order_gyo = ""
                .item_no = Lg.GetValueFromDt(r3_dr, "item_no")
                .item_name = Lg.GetValueFromDt(r3_dr, "item_name")
                .order_qty = Lg.GetValueFromDt(r3_dr, "order_qty")
                .unit_price = Lg.GetValueFromDt(r3_dr, "unit_price")
                .meisai_bikou = Lg.GetValueFromDt(r3_dr, "meisai_bikou")
                .gyo_delete_flag = ""
                .gyo_add_flag = add_str
            End With
            'テキストファイル出力用のデータを蓄積させる
            r3_list_ary.Add(r3_list)

        ElseIf find_ary_index > -1 And add_flag = False And delete_flag = True Then
            '項目を更新した行の削除した場合
            r3_list_ary.Item(find_ary_index).gyo_delete_flag = delete_str

        ElseIf find_ary_index = -1 Then
            '対象行の更新が初めての場合の初期値設定
            With r3_list
                .seq = Lg.GetValueFromDt(r3_dr, "seq")
                .r3_koubai_order_no = Lg.GetValueFromDt(r3_dr, "r3_koubai_order_no")
                .r3_koubai_order_gyo = Lg.GetValueFromDt(r3_dr, "r3_koubai_order_gyo")
                .item_no = Lg.GetValueFromDt(r3_dr, "item_no")
                .item_name = Lg.GetValueFromDt(r3_dr, "item_name")
                .order_qty = Lg.GetValueFromDt(r3_dr, "order_qty")
                .unit_price = Lg.GetValueFromDt(r3_dr, "unit_price")
                .meisai_bikou = Lg.GetValueFromDt(r3_dr, "meisai_bikou")
                If delete_flag Then
                    .gyo_delete_flag = delete_str
                Else
                    .gyo_delete_flag = ""
                End If
                If add_flag Then
                    .gyo_add_flag = add_str
                Else
                    .gyo_add_flag = ""
                End If

                'テキストファイル出力用のデータを蓄積させる
                r3_list_ary.Add(r3_list)
            End With
        End If

        '
        If find_ary_index > -1 Then
            If r3_list_ary.Item(find_ary_index).gyo_delete_flag = delete_str And r3_list_ary.Item(find_ary_index).gyo_add_flag = add_str Then
                r3_list_ary.RemoveAt(find_ary_index)
            End If
        End If

        Return r3_list_ary
    End Function

#Region "ヘッダー部ボーダーカラーの設定"
    Private Sub FS026_02Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        '上段横罫線(ラベル)の設定
        SetProp(Me.Silver01Label, New Size(898, 1), New Point(25, 89))
        SetProp(Me.Silver02Label, New Size(898, 1), New Point(25, 115))
        SetProp(Me.Silver03Label, New Size(898, 1), New Point(25, 141))
        '下段横罫線(ラベル)の設定
        SetProp(Me.Silver04Label, New Size(898, 1), New Point(25, 150))
        SetProp(Me.Silver05Label, New Size(898, 1), New Point(25, 176))
        SetProp(Me.Silver06Label, New Size(898, 1), New Point(25, 200))
        '上段縦罫線(ラベル)の設定
        SetProp(Me.Silver07Label, New Size(1, 53), New Point(25, 89))
        SetProp(Me.Silver08Label, New Size(1, 53), New Point(152, 89))
        SetProp(Me.Silver09Label, New Size(1, 53), New Point(279, 89))
        SetProp(Me.Silver10Label, New Size(1, 53), New Point(406, 89))
        SetProp(Me.Silver11Label, New Size(1, 53), New Point(533, 89))
        SetProp(Me.Silver12Label, New Size(1, 53), New Point(660, 89))
        SetProp(Me.Silver13Label, New Size(1, 53), New Point(787, 89))
        SetProp(Me.Silver14Label, New Size(1, 53), New Point(922, 89))
        '下段縦罫線(ラベル)の設定
        SetProp(Me.Silver15Label, New Size(1, 51), New Point(25, 150))
        SetProp(Me.Silver16Label, New Size(1, 51), New Point(279, 150))
        SetProp(Me.Silver17Label, New Size(1, 51), New Point(406, 150))
        SetProp(Me.Silver18Label, New Size(1, 51), New Point(787, 150))
        SetProp(Me.Silver19Label, New Size(1, 51), New Point(922, 150))
        '仕入先コンボ罫線(ラベル)の設定
        SetProp(Me.White01Label, New Size(255, 1), New Point(25, 177))
        'Paintイベントハンドラ追加
        AddHandler Me.Silver01Label.Paint, AddressOf LineLabelSH_Paint
        AddHandler Me.Silver02Label.Paint, AddressOf LineLabelSH_Paint
        AddHandler Me.Silver03Label.Paint, AddressOf LineLabelSH_Paint
        AddHandler Me.Silver04Label.Paint, AddressOf LineLabelSH_Paint
        AddHandler Me.Silver05Label.Paint, AddressOf LineLabelSH_Paint
        AddHandler Me.Silver06Label.Paint, AddressOf LineLabelSH_Paint
        AddHandler Me.Silver07Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver08Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver09Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver10Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver11Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver12Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver13Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver14Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver15Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver16Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver17Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver18Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.Silver19Label.Paint, AddressOf LineLabelSV_Paint
        AddHandler Me.White01Label.Paint, AddressOf LineLabelW_Paint
    End Sub
    Private Sub LineLabelSH_Paint(sender As Object, e As PaintEventArgs)
        Dim linePen As Pen = Pens.Silver
        '線を引く位置を計算する
        Dim x1 As Integer = e.ClipRectangle.Left
        Dim y1 As Integer = e.ClipRectangle.Top
        Dim x2 As Integer = x1 + e.ClipRectangle.Width
        'Dim y2 As Integer = y1 + e.ClipRectangle.Height
        '線を引く
        e.Graphics.DrawLine(linePen, x1, y1, x2, y1)
    End Sub
    Private Sub LineLabelSV_Paint(sender As Object, e As PaintEventArgs)
        Dim linePen As Pen = Pens.Silver
        '線を引く位置を計算する
        Dim x1 As Integer = e.ClipRectangle.Left
        Dim y1 As Integer = e.ClipRectangle.Top
        'Dim x2 As Integer = x1 + e.ClipRectangle.Width
        Dim y2 As Integer = y1 + e.ClipRectangle.Height
        '線を引く
        e.Graphics.DrawLine(linePen, x1, y1, x1, y2)
    End Sub
    Private Sub LineLabelW_Paint(sender As Object, e As PaintEventArgs)
        Dim linePen As Pen = New Pen(Me.BackColor)
        '線を引く位置を計算する
        Dim x1 As Integer = e.ClipRectangle.Left
        Dim y1 As Integer = e.ClipRectangle.Top
        Dim x2 As Integer = x1 + e.ClipRectangle.Width
        'Dim y2 As Integer = y1 + e.ClipRectangle.Height
        '線を引く
        e.Graphics.DrawLine(linePen, x1, y1, x2, y1)
    End Sub
    Private Sub SetProp(ByRef lbl As Label, ByVal sz As Size, ByVal loc As Point)
        lbl.Text = ""
        lbl.Size = sz
        lbl.BorderStyle = System.Windows.Forms.BorderStyle.None
        lbl.Location = loc
    End Sub

#End Region


End Class

Class SetR3_list
    Public seq As Integer
    Public r3_koubai_order_no As String
    Public r3_koubai_order_gyo As String
    Public item_no As String
    Public item_name As String
    Public order_qty As Integer
    Public unit_price As Integer
    Public meisai_bikou As String
    Public gyo_delete_flag As String
    Public gyo_add_flag As String
End Class