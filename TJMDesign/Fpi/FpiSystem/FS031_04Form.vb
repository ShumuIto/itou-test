Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports TJMDesign.Fpi.FpiInquiry

Public Class FS031_04Form
#Region "固定値、クラス内ローカル関数"
    'ＤＢコネクション
    Dim connection As New SqlClient.SqlConnection

    '複数のメソッドで同じDataSetを使用する
    Dim FS03104Ds As DataSet = New DataSet("FS031_04Ds")

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

    '画面表示が完了したかの判断用
    Dim displayFlg As Boolean

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS031_04Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS031_04"
        '画面名の設定
        Me.Text = "出庫依頼（ブック単位）"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        Try
            '-- 各コンボボックスの設定 --
            Dim ds As DataSet
            Dim Lg As FS031_04Logic = New FS031_04Logic

            '工程コンボボックスの設定
            ds = Lg.ReturnKouteiDt(connection)
            Me.KouteiComboBox.DataSource = ds.Tables("FS031_04KouteiDt")
            Me.KouteiComboBox.DisplayMember = "koutei_name"
            Me.KouteiComboBox.ValueMember = "koutei_id"
            Me.KouteiComboBox.DropDownStyle = ComboBoxStyle.DropDownList

            '商材コンボボックスの設定
            ds = Lg.ReturnShouzaiDt(connection)
            Me.ShouzaiComboBox.DataSource = ds.Tables("FS031_04ShouzaiDt")
            Me.ShouzaiComboBox.DisplayMember = "shouzai_name"
            Me.ShouzaiComboBox.ValueMember = "shouzai_code"
            Me.ShouzaiComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        Catch ex As Exception
            MessageBox.Show("コンボボックス生成時にエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "コンボボックス生成時にエラーが発生しました。"

        End Try

        '納品日DatetimePickerの設定(初期値：空白)
        Me.NouhinDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.NouhinDateTimePicker.CustomFormat = " "

        '納品日AM/PMコンボボックスの初期設定
        Dim NouhinAmPmDt As New FS031_04Ds.MeridianDtDataTable
        Dim dr = NouhinAmPmDt.NewRow()
        dr("ID") = -1
        dr("Value") = ""
        NouhinAmPmDt.Rows.Add(dr)
        dr = NouhinAmPmDt.NewRow()
        dr("ID") = 0
        dr("Value") = "AM"
        NouhinAmPmDt.Rows.Add(dr)
        dr = NouhinAmPmDt.NewRow()
        dr("ID") = 1
        dr("Value") = "PM"
        NouhinAmPmDt.Rows.Add(dr)
        Me.NouhinCycleComboBox.ValueMember = "ID"
        Me.NouhinCycleComboBox.DisplayMember = "Value"
        Me.NouhinCycleComboBox.DataSource = NouhinAmPmDt
        Me.NouhinCycleComboBox.DropDownStyle = ComboBoxStyle.DropDownList
        Me.NouhinCycleComboBox.SelectedValue = -1

        '-- DataGridViewの設定
        '列ヘッダを非表示
        Me.DataGridView1.ColumnHeadersVisible = False
        Me.DataGridView2.ColumnHeadersVisible = False
        Me.DataGridView3.ColumnHeadersVisible = False
        '行ヘッダ（左端）を非表示
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView2.RowHeadersVisible = False
        Me.DataGridView3.RowHeadersVisible = False
        '行追加・削除・編集不可
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.ReadOnly = False
        Me.DataGridView2.AllowUserToAddRows = False
        Me.DataGridView2.AllowUserToDeleteRows = False
        Me.DataGridView2.ReadOnly = True
        Me.DataGridView3.AllowUserToAddRows = False
        Me.DataGridView3.AllowUserToDeleteRows = False
        Me.DataGridView3.ReadOnly = True
        '列の幅の変更不可
        Me.DataGridView1.AllowUserToResizeColumns = False
        Me.DataGridView2.AllowUserToResizeColumns = False
        Me.DataGridView3.AllowUserToResizeColumns = False
        '行の高さの変更不可
        Me.DataGridView1.AllowUserToResizeRows = False
        Me.DataGridView2.AllowUserToResizeRows = False
        Me.DataGridView3.AllowUserToResizeRows = False
        '列幅
        Me.DataGridView1.Columns("ItemnoDataGridViewTextBoxColumn").Width = 59
        Me.DataGridView1.Columns("ItemnameDataGridViewTextBoxColumn").Width = 377 '393
        Me.DataGridView1.Columns("QtyDataGridViewTextBoxColumn").Width = 60
        Me.DataGridView1.Columns("TanniDataGridViewTextBoxColumn").Width = 63 '47
        Me.DataGridView2.Columns("ItemnoDataGridViewTextBoxColumn1").Width = 59
        Me.DataGridView2.Columns("ItemnameDataGridViewTextBoxColumn1").Width = 500
        Me.DataGridView3.Columns("ShouzainameDataGridViewTextBoxColumn").Width = 167
        Me.DataGridView3.Columns("QtyDataGridViewTextBoxColumn1").Width = 82

        '入力桁数
        CType(Me.DataGridView1.Columns("QtyDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).MaxInputLength = 5
        '入力不可
        Me.DataGridView1.Columns("ItemnoDataGridViewTextBoxColumn").ReadOnly = True
        Me.DataGridView1.Columns("ItemnameDataGridViewTextBoxColumn").ReadOnly = True
        Me.DataGridView1.Columns("TanniDataGridViewTextBoxColumn").ReadOnly = True
        '非表示列
        ''''Me.DataGridView1.Columns("YusenjunDataGridViewTextBoxColumn").Visible = False
        Me.DataGridView2.Columns("TDataGridViewTextBoxColumn").Visible = False
        Me.DataGridView2.Columns("QtypaletteDataGridViewTextBoxColumn").Visible = False
        Me.DataGridView2.Columns("ShouzaicodeDataGridViewTextBoxColumn").Visible = False
        Me.DataGridView2.Columns("YusenjunDataGridViewTextBoxColumn").Visible = False
        Me.DataGridView2.Columns("Yusenjun1DataGridViewTextBoxColumn").Visible = False
        'セルの罫線
        Me.DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        Me.DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        Me.DataGridView1.GridColor = Color.Silver
        Me.DataGridView2.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        Me.DataGridView2.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        Me.DataGridView2.GridColor = Color.Silver
        Me.DataGridView3.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        Me.DataGridView3.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        Me.DataGridView3.GridColor = Color.Silver
        'スクロールバー
        Me.DataGridView1.ScrollBars = ScrollBars.Vertical
        Me.DataGridView2.ScrollBars = ScrollBars.Vertical
        Me.DataGridView3.ScrollBars = ScrollBars.Vertical

        ''ボタンの設定
        'Me.SelButton.Enabled = False
        'Me.DelButton.Enabled = False

        '---画面表示の完了---
        displayFlg = True

    End Sub

    ''' <summary>
    ''' 納品日DateTimePickerの選択時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub NouhinDateTimePicker_CloseUp(sender As Object, e As EventArgs) Handles NouhinDateTimePicker.CloseUp
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        Me.NouhinDateTimePicker.Format = DateTimePickerFormat.Long
        Me.NouhinDateTimePicker.CustomFormat = ""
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
    Private Sub FS031_04Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        'コネクションを破棄する
        connection.Close()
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
    ''' 決定ボタン押下時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub KetteiButton_Click(sender As Object, e As EventArgs) Handles KetteiButton.Click

        Me.MessageLabel.Text = ""

        '[入力チェック]１つでも条件指定がされていない場合は処理を行わない
        If Me.KouteiComboBox.SelectedValue.ToString.Equals(String.Empty) OrElse
           Me.NouhinDateTimePicker.CustomFormat.Equals(" ") OrElse
           Me.NouhinCycleComboBox.SelectedValue = -1 OrElse
           Me.ShouzaiComboBox.SelectedValue.ToString.Equals(String.Empty) Then
            MessageBox.Show("未入力の項目があります。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        Try

            '入力フォームの値を格納
            Dim Inputs As FS031_04Inputs = New FS031_04Inputs
            Inputs.koutei_id = Me.KouteiComboBox.SelectedValue.ToString()           '工程
            Inputs.nouhin_date = Me.NouhinDateTimePicker.Value.ToShortDateString()  '納品日
            Inputs.nouhin_cycle = Me.NouhinCycleComboBox.Text                       '納品日サイクル
            Inputs.shouzai_code = Me.ShouzaiComboBox.SelectedValue.ToString()       '商材
            Inputs.genban_master_cond = IIf(Me.AllCheckBox.Checked, "IN ('1','2')", "= '1'") '原板マスタ表示区分

            If Not FS03104Ds.Tables("FS031_041Dt") Is Nothing Then FS03104Ds.Tables("FS031_041Dt").Rows.Clear()
            If Not FS03104Ds.Tables("FS031_042Dt") Is Nothing Then FS03104Ds.Tables("FS031_042Dt").Rows.Clear()
            If Not FS03104Ds.Tables("FS031_043Dt") Is Nothing Then FS03104Ds.Tables("FS031_043Dt").Rows.Clear()

            Dim Lg As FS031_04Logic = New FS031_04Logic
            '[一覧表示]選択済み一覧
            Lg.CreateFS031_04SentakuSumiDataset(connection, FS03104Ds, Inputs)
            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = Nothing
            Me.DataGridView1.ScrollBars = ScrollBars.None
            Me.DataGridView1.DataSource = FS03104Ds.Tables("FS031_041Dt")
            Me.DataGridView1.ScrollBars = IIf(FS03104Ds.Tables("FS031_041Dt").Rows.Count <= 17, ScrollBars.None, ScrollBars.Vertical)

            '[一覧表示]原板マスタ一覧
            Lg.CreateFS031_04GenbanMasterDataset(connection, FS03104Ds, Inputs)
            '結果をDataGridViewに設定
            Me.DataGridView2.DataSource = FS03104Ds.Tables("FS031_042Dt")

            '[一覧表示]原板マスタ一覧
            Lg.CreateFS031_04SentakuShozaiDataset(connection, FS03104Ds, Inputs)
            '結果をDataGridViewに設定
            Me.DataGridView3.DataSource = FS03104Ds.Tables("FS031_043Dt")

            '条件入力エリアを全て非活性に
            KouteiComboBox.Enabled = False
            NouhinDateTimePicker.Enabled = False
            NouhinCycleComboBox.Enabled = False
            ShouzaiComboBox.Enabled = False
            KetteiButton.Enabled = False

        Catch ex As Exception
            MessageBox.Show("検索時にエラーが発生しました。検索処理を中断します。",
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
    ''' リセットボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ResetButton_Click(sender As Object, e As EventArgs) Handles ResetButton.Click
        '確認メッセージ
        Dim ret As DialogResult = MessageBox.Show("選択済みの一覧を全て削除します", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
        If ret = DialogResult.No Then
            Exit Sub
        End If
        'はいの場合、選択済み一覧を全て削除
        FS03104Ds.Tables("FS031_041Dt").Rows.Clear()
    End Sub

    ''' <summary>
    ''' キャンセルボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CancelButton_Click(sender As Object, e As EventArgs) Handles CancelButton.Click
        '確認メッセージ表示
        Dim ret As DialogResult = MessageBox.Show("保存せずにキャンセルしますか？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
        If ret = DialogResult.No Then
            Exit Sub
        End If
        'はいの場合、画面を未検索状態へ戻す(入力した検索項目はそのまま)
        FS03104Ds.Tables("FS031_041Dt").Rows.Clear()
        FS03104Ds.Tables("FS031_042Dt").Rows.Clear()
        FS03104Ds.Tables("FS031_043Dt").Rows.Clear()

        '条件入力コントロールを全て使用可能に設定
        KouteiComboBox.Enabled = True
        ShouzaiComboBox.Enabled = True
        NouhinDateTimePicker.Enabled = True
        NouhinCycleComboBox.Enabled = True
        KetteiButton.Enabled = True

    End Sub

    ''' <summary>
    ''' 全て表示チェックボックスクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub AllCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles AllCheckBox.CheckedChanged
        If FS03104Ds.Tables("FS031_042Dt") Is Nothing Then
            Exit Sub
        End If
        Dim Lg As FS031_04Logic = New FS031_04Logic
        FS03104Ds.Tables("FS031_042Dt").Rows.Clear()
        '原板マスタ一覧の再表示
        '　チェックがない場合、WHERE GDK.disp_kbn = '1'
        '　チェックがある場合、WHERE GDK.disp_kbn = '1' OR GDK.disp_kbn = '2'
        Dim Inputs As FS031_04Inputs = New FS031_04Inputs
        Inputs.koutei_id = Me.KouteiComboBox.SelectedValue.ToString()                    '工程
        Inputs.genban_master_cond = IIf(Me.AllCheckBox.Checked, "IN ('1','2')", "= '1'") '原板マスタ表示区分
        Inputs.shouzai_code = Me.ShouzaiComboBox.SelectedValue.ToString()                '商材
        Lg.CreateFS031_04GenbanMasterDataset(connection, FS03104Ds, Inputs)
        '結果をDataGridViewに設定
        Me.DataGridView2.DataSource = FS03104Ds.Tables("FS031_042Dt")
    End Sub

    ''' <summary>
    ''' 保存ボタンクリック
    '''   選択済みエリアにある一覧を登録する
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub HozonButton_Click(sender As Object, e As EventArgs) Handles HozonButton.Click

        Cursor.Current = Cursors.WaitCursor
        Me.MessageLabel.Text = ""

        'genban_book_irai_header(既にデータがある場合は登録しない)
        Dim Inputs As FS031_04Inputs = New FS031_04Inputs
        Inputs.nouhin_date = Me.NouhinDateTimePicker.Value.ToShortDateString()  '納品日
        Inputs.nouhin_cycle = Me.NouhinCycleComboBox.Text                       '納品日サイクル
        Inputs.shouzai_code = Me.ShouzaiComboBox.SelectedValue.ToString()       '商材
        Inputs.koutei_id = Me.KouteiComboBox.SelectedValue.ToString()           '工程ID
        Inputs.koutei_name = Me.KouteiComboBox.Text.Trim()                      '工程名称
        Inputs.user_id = Me.TerminalIdLabel.Text

        'genban_book_irai_headerの件数(登録済みかの判断に使用)
        Dim Lg As FS031_04Logic = New FS031_04Logic
        Dim GihCount As Integer = Lg.FS031_04GetGBIHCount(connection, Inputs)

        Try
            Lg.BeginTran(connection)

            'genban_book_irai_header(既にデータがある場合は登録しない)
            If GihCount <= 0 Then
                Lg.InsertGenbanBookIraiHeader(connection, Inputs)
            End If

            'genban_book_irai_meisai(DELETE)
            Lg.DeleteGenbanBookIraiMeisai(connection, Inputs)

            'genban_book_irai_meisai(INSERT)
            For i As Integer = 0 To Me.DataGridView1.Rows.Count - 1
                Dim Inputs2 As FS031_04Inputs2 = New FS031_04Inputs2
                Inputs2.item_no = Me.DataGridView1.Rows(i).Cells("ItemnoDataGridViewTextBoxColumn").Value.ToString
                Inputs2.item_name = Me.DataGridView1.Rows(i).Cells("ItemnameDataGridViewTextBoxColumn").Value.ToString
                Inputs2.qty = Me.DataGridView1.Rows(i).Cells("QtyDataGridViewTextBoxColumn").Value.ToString
                Lg.InsertGenbanBookIraiMeisai(connection, Inputs, Inputs2)
            Next
            Lg.CommitTran(connection)

            '選択済み商材一覧エリア内を一度クリア化する
            FS03104Ds.Tables("FS031_043Dt").Rows.Clear()
            '選択済み商材一覧エリア再取得
            '[一覧表示]原板マスタ一覧
            Lg.CreateFS031_04SentakuShozaiDataset(connection, FS03104Ds, Inputs)
            '結果をDataGridViewに設定
            Me.DataGridView3.DataSource = FS03104Ds.Tables("FS031_043Dt")

            '条件入力コントロールを全て使用可能に設定
            KouteiComboBox.Enabled = True
            ShouzaiComboBox.Enabled = True
            NouhinDateTimePicker.Enabled = True
            NouhinCycleComboBox.Enabled = True
            KetteiButton.Enabled = True

        Catch ex As Exception
            Lg.RollbackTran(connection)
            MessageBox.Show("データ登録にてエラーが発生しました。処理を終了します。" & ex.Message,
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "データ登録にてエラーが発生しました。処理を終了します。"

        Finally
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

        End Try

    End Sub

    ''' <summary>
    ''' 完了ボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub KanryoButton_Click(sender As Object, e As EventArgs) Handles KanryoButton.Click

        '保存ボタン処理を実行しデータを保存
        Me.HozonButton.PerformClick()

        Dim Lg As FS031_04Logic = New FS031_04Logic
        Try
            '-- 保存データから出庫依頼データを登録
            Dim ds As DataSet
            '元データの取得
            ds = Lg.GetIraiDataDt(connection, Me.NouhinDateTimePicker.Value.ToShortDateString(), Me.NouhinCycleComboBox.Text)

            Lg.BeginTran(connection)
            For i As Integer = 0 To ds.Tables(0).Rows.Count - 1
                Dim bookNum As Integer = CType(ds.Tables(0).Rows(i).Item("qty").ToString(), Integer)
                For bookNo As Integer = 1 To bookNum
                    '登録データの編集
                    Dim Inputs3 As FS031_04Inputs3 = New FS031_04Inputs3
                    Dim nounyuDate As String = ds.Tables(0).Rows(i).Item("nounyu_date").ToString()   '納入日(yyyymmdd)
                    Dim nounyuCycle As String = ds.Tables(0).Rows(i).Item("nounyu_cycle").ToString() '納入サイクル(AM / PM)
                    Dim sBookNo As String = bookNo.ToString("00")                                    '整形したブックNo
                    Dim sBookNum As String = bookNum.ToString("00")                                  '整形したブック数
                    Dim kouteiId As String = ds.Tables(0).Rows(i).Item("koutei_id").ToString()       '工程ID
                    Dim itemNo As String = ds.Tables(0).Rows(i).Item("item_no").ToString()           '品目コード
                    Inputs3.irai_id = nounyuDate & "_" & nounyuCycle & "_" & sBookNo & "/" & sBookNum & "_" & kouteiId & "_" & itemNo '依頼ID
                    Inputs3.koutei_id = kouteiId                                              '取得したSQL工程ID
                    Inputs3.koutei_name = ds.Tables(0).Rows(i).Item("koutei_name").ToString() '取得したSQL工程名
                    Inputs3.item_no = itemNo                                                  '取得したSQL品目コード
                    Inputs3.item_name = ds.Tables(0).Rows(i).Item("item_name").ToString()     '取得したSQL品目名
                    Inputs3.qty = ds.Tables(0).Rows(i).Item("qty").ToString()                 '取得したSQL数量
                    Inputs3.nounyu_date = nounyuDate                                          '取得したSQL 納入日
                    Inputs3.nounyu_cycle = nounyuCycle                                        '取得したSQL 納入サイクル
                    Inputs3.book_no = sBookNo                                                 '整形したブックNo
                    Inputs3.gokei_book_qty = sBookNum                                         '整形したブック数
                    Inputs3.user_id = Me.TerminalIdLabel.Text                                 '登録端末
                    't_genban_irai_csvの登録
                    Lg.InsertGenbanIraiCsv(connection, Inputs3)
                Next
            Next
            Lg.CommitTran(connection)

            '-- 保存した情報から帳票を出力する
            Dim Mc As MessageCommon = New MessageCommon
            '出力先パス取得
            Dim outputPath As String = ConfigurationManager.AppSettings("FS03104_Reports_FolderPath")
            If outputPath.Substring(outputPath.Length - 1, 1) <> "\" Then
                outputPath += "\"
            End If
            If Not System.IO.Directory.Exists(outputPath) Then
                System.IO.Directory.CreateDirectory(outputPath)
            End If

            '納品日･サイクルを取得
            Dim nouhinDate As String = Me.NouhinDateTimePicker.Value.ToShortDateString().Replace("/", "")
            Dim nouhinCycle As String = Me.NouhinCycleComboBox.Text

            'メール情報
            Dim maileinfo As LogicCommon.MailMessageInfo = New LogicCommon.MailMessageInfo
            maileinfo.ToAddressList = New List(Of String)
            maileinfo.CcAddressList = New List(Of String)
            '添付ファイル
            maileinfo.PdfFilePathList = New List(Of String)
            maileinfo.Subject = "原板ブックPDF"
            maileinfo.BodyText = "原板ブックPDFを送信します"

            '宛先設定
            maileinfo.ToAddressList.Add("hanazawaunyusoko@if-n.ne.jp")
            maileinfo.CcAddressList.Add("infkoubai@tjmdesign.com")
            maileinfo.CcAddressList.Add("fujiokakounaibutsuryu@tjmdesign.com")
            maileinfo.CcAddressList.Add("kitagawah@tjmdesign.com")
            maileinfo.CcAddressList.Add("tamurak@tjmdesign.com")

            '出庫依頼一覧
            Dim FR031rpt As New FR031()
            'データ取得
            Dim FR031Ds As FR031Ds = Lg.CreateFR031Dataset(connection, Me.NouhinDateTimePicker.Value.ToShortDateString(), nouhinCycle)
            '出力対象が0件の場合、印刷処理を止める
            If 0 < FR031Ds.Tables("FR031Dt").Rows.Count Then
                FR031rpt.SetDataSource(FR031Ds)
                Dim fileOption = New CrystalDecisions.Shared.DiskFileDestinationOptions()
                fileOption.DiskFileName = outputPath & "原板出庫依頼一覧_" & nouhinDate & "_" & nouhinCycle & ".PDF"
                maileinfo.PdfFilePathList.Add(fileOption.DiskFileName)

                Dim optionc As CrystalDecisions.Shared.ExportOptions
                optionc = FR031rpt.ExportOptions
                optionc.ExportDestinationType = CrystalDecisions.Shared.ExportDestinationType.DiskFile
                optionc.ExportFormatType = CrystalDecisions.Shared.ExportFormatType.PortableDocFormat
                optionc.FormatOptions = New CrystalDecisions.Shared.PdfRtfWordFormatOptions()
                optionc.DestinationOptions = fileOption
                FR031rpt.Export()
            Else
                MessageBox.Show(String.Format(Mc.Messages("FI00009"), "FR031_出庫依頼書"),
                                "情報",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR031_出庫依頼書")
            End If

            '現品票
            Dim FR032rpt As New FR032()
            'データ取得
            Dim FR032Ds As FR032Ds = Lg.CreateFR032Dataset(connection, nouhinDate, nouhinCycle)

            '出力対象が0件の場合、印刷処理を止める
            If 0 < FR032Ds.Tables("FR032Dt").Rows.Count Then
                FR032rpt.SetDataSource(FR032Ds)
                Dim fileOption = New CrystalDecisions.Shared.DiskFileDestinationOptions()
                fileOption.DiskFileName = outputPath & "原板現品票_" & nouhinDate & "_" & nouhinCycle & ".PDF"
                maileinfo.PdfFilePathList.Add(fileOption.DiskFileName)
                Dim optionc As CrystalDecisions.Shared.ExportOptions
                optionc = FR032rpt.ExportOptions
                optionc.ExportDestinationType = CrystalDecisions.Shared.ExportDestinationType.DiskFile
                optionc.ExportFormatType = CrystalDecisions.Shared.ExportFormatType.PortableDocFormat
                optionc.FormatOptions = New CrystalDecisions.Shared.PdfRtfWordFormatOptions()
                optionc.DestinationOptions = fileOption
                FR032rpt.Export()
            Else
                MessageBox.Show(String.Format(Mc.Messages("FI00009"), "FR032_現品票"),
                                "情報",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR032_現品票")
            End If



            'メール送信
            LogicCommon.SendMail(maileinfo)

        Catch ex As Exception
            Lg.RollbackTran(connection)
            MessageBox.Show("完了処理にてエラーが発生しました。処理を終了します。" & ex.Message,
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "完了処理にてエラーが発生しました。処理を終了します。"

        Finally

        End Try

    End Sub

    ''' <summary>
    ''' 選択ボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub SelButton_Click(sender As Object, e As EventArgs) Handles SelButton.Click

        '原板マスタが選択されていない場合、処理終了
        If IsNothing(Me.DataGridView2.CurrentCell) Then
            Exit Sub
        End If
        Dim idx = Me.DataGridView2.CurrentCell.RowIndex
        If idx < 0 Then
            Exit Sub
        End If

        '枚数入力画面を表示する
        Dim f As New FS031_04InputQty()
        f.ShowDialog()
        Dim qty As Integer = f.GenbanQty
        If qty < 0 Then
            '数量が０未満はキャンセル
            Exit Sub
        End If
        '原板マスタエリアで選択している原板を選択済み一覧へ追加する
        Dim dr As DataRow = FS03104Ds.Tables("FS031_041Dt").NewRow()
        dr("item_no") = Me.DataGridView2.Rows(idx).Cells("ItemnoDataGridViewTextBoxColumn1").Value
        dr("item_name") = Me.DataGridView2.Rows(idx).Cells("ItemnameDataGridViewTextBoxColumn1").Value
        dr("qty") = qty
        dr("tanni") = "ブック"
        'dr("yusenjun") = Me.DataGridView2.Rows(idx).Cells("Yusenjun1DataGridViewTextBoxColumn").Value
        Me.DataGridView1.DataSource = Nothing
        FS03104Ds.Tables("FS031_041Dt").Rows.InsertAt(dr, FS03104Ds.Tables("FS031_041Dt").Rows.Count)
        Me.DataGridView1.DataSource = FS03104Ds.Tables("FS031_041Dt")
        Me.DataGridView1.ScrollBars = IIf(FS03104Ds.Tables("FS031_041Dt").Rows.Count <= 17, ScrollBars.None, ScrollBars.Vertical)

        '挿入した行を選択
        Me.DataGridView1.Rows(Me.DataGridView1.Rows.Count - 1).Selected = True

    End Sub

    ''' <summary>
    ''' 削除ボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DelButton_Click(sender As Object, e As EventArgs) Handles DelButton.Click

        '選択済み一覧が選択されていない場合、処理終了
        If IsNothing(Me.DataGridView1.CurrentCell) Then
            Exit Sub
        End If
        Dim idx = Me.DataGridView1.CurrentCell.RowIndex
        If idx < 0 Then
            Exit Sub
        End If

        '選択済み一覧の選択している行を削除する
        Me.DataGridView1.DataSource = Nothing
        FS03104Ds.Tables("FS031_041Dt").Rows.RemoveAt(idx)
        Me.DataGridView1.DataSource = FS03104Ds.Tables("FS031_041Dt")
        Me.DataGridView1.ScrollBars = IIf(FS03104Ds.Tables("FS031_041Dt").Rows.Count <= 17, ScrollBars.None, ScrollBars.Vertical)

    End Sub

    ''' <summary>
    ''' 選択済み一覧の選択行位置を取得する
    ''' </summary>
    ''' <returns></returns>
    Private Function GetCurrentRow() As Integer
        Dim r As Integer = -1
        For i As Integer = 0 To Me.DataGridView1.Rows.Count
            If Me.DataGridView1.Rows(i).Selected Then
                r = i
                Exit For
            End If
        Next
        Return r
    End Function

#Region "データグリッドビュー共通制御"
    ''' <summary>
    ''' データグリッドビューデータエラー(エラーダイアログの上書き)
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles DataGridView1.DataError
        If Not (e.Exception Is Nothing) Then
            Dim colName As String = Me.DataGridView1.Columns(e.ColumnIndex).HeaderCell.Value.ToString()
            MessageBox.Show(String.Format("枚数({0}行目)の入力値が不正です" & vbCrLf & "{1}",
                            e.RowIndex + 1, e.Exception.Message),
                            "入力エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
        End If
    End Sub
    ''' <summary>
    ''' 一覧 入力不可項目の表示色制御
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellEnter(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEnter
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        Dim dgv As DataGridView = CType(sender, DataGridView)
        '文字色を変更する
        If dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "ItemnoDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("ItemnoDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.DimGray
        ElseIf dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "ItemnameDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("ItemnameDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.DimGray
        ElseIf dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "TanniDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("TanniDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.DimGray
        End If
    End Sub
    ''' <summary>
    ''' 一覧 入力不可項目の表示色制御
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellLeave(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellLeave
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        Dim dgv As DataGridView = CType(sender, DataGridView)
        '文字色を変更する
        If dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "ItemnoDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("ItemnoDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.Black
        ElseIf dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "ItemnameDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("ItemnameDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.Black
        ElseIf dgv.Columns(dgv.CurrentCell.ColumnIndex).Name = "TanniDataGridViewTextBoxColumn" Then
            dgv.Rows(dgv.CurrentCell.RowIndex).Cells("TanniDataGridViewTextBoxColumn").Style.SelectionForeColor = Color.Black
        End If
    End Sub

#End Region

End Class
