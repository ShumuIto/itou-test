Imports System.Configuration
Imports System.Windows
Imports TJMDesign.Fpi.FpiCommon
Imports TJMDesign.Fpi.FpiInquiry

Public Class FS031_03Form
#Region "固定値、クラス内ローカル関数"
    'ＤＢコネクション
    Dim connection As New SqlClient.SqlConnection

    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "工程,商材,枚数"

    '複数のメソッドで同じDataSetを使用する
    Dim FS03103Ds As DataSet = New DataSet("FS031_03Ds")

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
    Private Sub FS031_03Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS031_03"
        '画面名の設定
        Me.Text = "出庫依頼データ送信"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        'カット日DatetimePickerの設定(初期値：空白)
        Me.CutDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.CutDateTimePicker.CustomFormat = " "

        'カット日AM/PMコンボボックスの初期設定
        Dim CutAmPmDt As New FS031_03Ds.MeridianDtDataTable
        Dim dr = CutAmPmDt.NewRow()
        dr("ID") = -1
        dr("Value") = ""
        CutAmPmDt.Rows.Add(dr)
        dr = CutAmPmDt.NewRow()
        dr("ID") = 0
        dr("Value") = "AM"
        CutAmPmDt.Rows.Add(dr)
        dr = CutAmPmDt.NewRow()
        dr("ID") = 1
        dr("Value") = "PM"
        CutAmPmDt.Rows.Add(dr)
        Me.CutCycleComboBox.ValueMember = "ID"
        Me.CutCycleComboBox.DisplayMember = "Value"
        Me.CutCycleComboBox.DataSource = CutAmPmDt
        Me.CutCycleComboBox.DropDownStyle = ComboBoxStyle.DropDownList
        Me.CutCycleComboBox.SelectedValue = -1

        '-- DataGridViewの設定
        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
        For i = 0 To DataGridView1.Columns.Count - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i
        'DataGridViewの横幅を自動調整（処理が重くなる要因）
        Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        ''列ヘッダを非表示
        'Me.DataGridView1.ColumnHeadersVisible = False
        '行ヘッダ（左端）を非表示
        Me.DataGridView1.RowHeadersVisible = False
        '行追加・削除・編集不可
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.ReadOnly = True
        '列の幅の変更不可
        Me.DataGridView1.AllowUserToResizeColumns = True
        '行の高さの変更不可
        Me.DataGridView1.AllowUserToResizeRows = False
        'セルの罫線
        Me.DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        Me.DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        Me.DataGridView1.GridColor = Color.Silver

        '---画面表示の完了---
        displayFlg = True

    End Sub

    ''' <summary>
    ''' カット日DateTimePickerの選択時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CutDateTimePicker_CloseUp(sender As Object, e As EventArgs) Handles CutDateTimePicker.CloseUp
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        Me.CutDateTimePicker.Format = DateTimePickerFormat.Long
        Me.CutDateTimePicker.CustomFormat = ""
        '一覧とメッセージをクリア(CSV出力時の矛盾を回避する為)
        If Not FS03103Ds.Tables("FS031_03Dt") Is Nothing Then FS03103Ds.Tables("FS031_03Dt").Rows.Clear()
        Me.MessageLabel.Text = ""
    End Sub

    ''' <summary>
    ''' カット日サイクル変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CutCycleComboBox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CutCycleComboBox.SelectedIndexChanged
        '一覧とメッセージをクリア(CSV出力時の矛盾を回避する為)
        If Not FS03103Ds.Tables("FS031_03Dt") Is Nothing Then FS03103Ds.Tables("FS031_03Dt").Rows.Clear()
        Me.MessageLabel.Text = ""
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
    Private Sub FS031_03Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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
    ''' 検索ボタン
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub KensakuButton_Click(sender As Object, e As EventArgs) Handles KensakuButton.Click

        Me.MessageLabel.Text = ""

        '[入力チェック]１つでも条件指定がされていない場合は処理を行わない
        If Me.CutDateTimePicker.CustomFormat.Equals(" ") OrElse
           Me.CutCycleComboBox.SelectedValue = -1 Then
            MessageBox.Show("未入力の項目があります。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        Try

            '入力フォームの値を格納
            Dim Inputs As FS031_03Inputs = New FS031_03Inputs
            Inputs.cut_date = Me.CutDateTimePicker.Value.ToShortDateString()        'カット日
            Inputs.cut_cycle = Me.CutCycleComboBox.SelectedValue.ToString()         'カット日サイクル

            If Not FS03103Ds.Tables("FS031_03Dt") Is Nothing Then FS03103Ds.Tables("FS031_03Dt").Rows.Clear()

            Dim Lg As FS031_03Logic = New FS031_03Logic

            'CSV出力状況
            Me.JokyoTextBox.Text = Lg.FS031_03GetShutsuryokuJokyo(connection, Inputs)

            '一覧表示
            Lg.CreateFS031_03IchiranDataset(connection, FS03103Ds, Inputs)
            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = FS03103Ds.Tables("FS031_03Dt")

            '出力データ無しのアラートを出力する
            If Me.JokyoTextBox.Text.Trim().Equals(String.Empty) Then
                Dim Mc As MessageCommon = New MessageCommon
                MessageBox.Show(String.Format(Mc.Messages("FE00015")),
                                "エラー",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error)
                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FE00015"))
            End If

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
    ''' CSV出力ボタン
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CsvButton_Click(sender As Object, e As EventArgs) Handles CsvButton.Click

        Me.MessageLabel.Text = ""

        '[入力チェック]１つでも条件指定がされていない場合は処理を行わない
        If Me.DataGridView1.Rows.Count <= 0 Then
            MessageBox.Show("処理対象データがありません", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS031_03Logic = New FS031_03Logic
        Dim cutDate As String = Me.CutDateTimePicker.Value.ToShortDateString() 'カット日
        Dim cutCycle As String = Me.CutCycleComboBox.SelectedValue.ToString()  'カット日サイクル
        Try
            '工程ごとにデータを取得
            Dim dsKoutei = New DataSet()
            dsKoutei = Lg.CreateFS031_03TaishoKouteiDataset(connection)

            'トランザクションの開始
            Lg.BeginTran(connection)
            't_genban_irai_csvのクリア
            Lg.DelGenbanIraiCsv(connection, cutDate, cutCycle)

            '取得した工程ID毎に処理を行う(工程ID分ループ)
            For i As Integer = 0 To dsKoutei.Tables(0).Rows.Count - 1
                '工程ごとの出力依頼データを取得
                Dim dsIraiData = New DataSet()
                dsIraiData = Lg.CreateFS031_03ShutsuryokuIraiDataset(connection, cutDate, cutCycle, dsKoutei.Tables(0).Rows(i).Item("koutei_id").ToString())
                '全体のブック数を計算する
                Dim totalThickness As Double = 0
                totalThickness = dsIraiData.Tables(0).Rows.Cast(Of DataRow).Sum(Function(row) CDbl(row("qty")) * CDbl(row("T")))
                Dim bookNum As Integer = CType(Math.Ceiling(totalThickness / 456), Integer)
                't_genban_irai_csvの登録データを編集する(依頼ID･ブック数･ブックNo･積み込み順･カット順)
                Dim torokuData = New List(Of FS031_03TorokuData)
                Dim bookNo As Integer = 1
                Dim cutJun As Integer = 1
                Dim tPerBook As Double = 0
                For j As Integer = 0 To dsIraiData.Tables(0).Rows.Count - 1
                    '当該ブックに積み込む枚数を取得する
                    Dim itemThick As Double = CType(dsIraiData.Tables(0).Rows(j).Item("T").ToString(), Double)
                    Dim itemNum As Integer = CType(dsIraiData.Tables(0).Rows(j).Item("qty").ToString(), Integer)
                    Dim tsumikomiQty As Integer = GetTsumikomiQty(itemNum, itemThick, tPerBook)
                    '田村追加　次の１枚で456を超えていしまう場合、Do While 0 < tsumikomiQtyに該当しなくなり、次の工程に進んで住まうため、判別追加
                    If (0 < itemNum And tsumikomiQty = 0) OrElse (456 <= tPerBook + itemThick) Then
                        '(残りが１以上 かつ 積込数が０) または 当該ブックの積載量が456mm以上は次のブックへ繰り越し
                        tPerBook = 0
                        bookNo += 1
                        cutJun = 1
                        tsumikomiQty = GetTsumikomiQty(itemNum, itemThick, tPerBook)
                    End If

                    Do While 0 < tsumikomiQty
                        Dim wk = New FS031_03TorokuData()
                        Dim cCycle As String = IIf(dsIraiData.Tables(0).Rows(j).Item("cut_cycle").ToString().Equals("0"), "AM", "PM")
                        Dim nCycle As String = IIf(dsIraiData.Tables(0).Rows(j).Item("nounyu_cycle").ToString().Equals("0"), "AM", "PM")
                        't_genban_irai_csvの登録データを編集し、リストに格納する
                        wk.irai_id = dsIraiData.Tables(0).Rows(j).Item("cut_date").ToString() & "_" &  '依頼ID
                                     cCycle & "_" &
                                     bookNo.ToString("00") & "/" & bookNum.ToString("00") & "_" &
                                     dsIraiData.Tables(0).Rows(j).Item("koutei_id").ToString()
                        wk.kinkyu_shukko_flag = dsIraiData.Tables(0).Rows(j).Item("kinkyu_shukko_flag").ToString()         '緊急出庫フラグ
                        wk.kinkyu_shukko_yusenjun = dsIraiData.Tables(0).Rows(j).Item("kinkyu_shukko_yusenjun").ToString() '緊急出庫優先順
                        wk.yusenjun = dsIraiData.Tables(0).Rows(j).Item("yusenjun").ToString()         '優先順
                        wk.koutei_id = dsIraiData.Tables(0).Rows(j).Item("koutei_id").ToString()       '工程ID
                        wk.koutei_name = dsIraiData.Tables(0).Rows(j).Item("koutei_name").ToString()   '工程名
                        wk.item_no = dsIraiData.Tables(0).Rows(j).Item("item_no").ToString()           '品番
                        wk.item_name = dsIraiData.Tables(0).Rows(j).Item("item_name").ToString()       '品名
                        wk.qty = tsumikomiQty.ToString()                                               '数量
                        wk.cut_date = dsIraiData.Tables(0).Rows(j).Item("cut_date").ToString()         'カット日
                        wk.cut_cycle = cCycle                                                          'カット日サイクル
                        wk.nounyu_date = dsIraiData.Tables(0).Rows(j).Item("nounyu_date").ToString()   '納品日
                        wk.nounyu_cycle = nCycle                                                       '納品日サイクル
                        wk.book_no = bookNo.ToString("00")                                             'ブックNo
                        wk.gokei_book_qty = bookNum.ToString("00")                                     'ブック数
                        wk.cut_jun = cutJun.ToString()                                                 'カット順
                        wk.syouzai_yusenjun = dsIraiData.Tables(0).Rows(j).Item("syouzai_yusenjun").ToString()   '商材優先順　田村追加
                        wk.item_T = itemThick                                                         '原板厚さ　　田村追加
                        '編集したデータをリストに追加する
                        torokuData.Add(wk)
                        cutJun += 1
                        tPerBook += CType(dsIraiData.Tables(0).Rows(j).Item("T").ToString(), Double) * tsumikomiQty
                        itemNum -= tsumikomiQty
                        tsumikomiQty = GetTsumikomiQty(itemNum, itemThick, tPerBook)
                        If (0 < itemNum And tsumikomiQty = 0) OrElse (456 <= tPerBook) Then
                            '(残りが１以上 かつ 積込数が０) または 当該ブックの積載量が456mm以上は次のブックへ繰り越し
                            tPerBook = 0
                            bookNo += 1
                            cutJun = 1
                            tsumikomiQty = GetTsumikomiQty(itemNum, itemThick, tPerBook)
                        End If
                    Loop
                Next

                '積み込み順を設定する
                For j As Integer = 0 To torokuData.Count - 1
                    torokuData(j).tsumikomi_jun = GetTsumikomiJun(torokuData, torokuData(j).book_no, torokuData(j).cut_jun)
                Next

                't_genban_irai_csvに登録する
                For j As Integer = 0 To torokuData.Count - 1
                    Lg.InsertGenbanIraiCsv(connection, torokuData(j), Me.TerminalIdLabel.Text)
                Next

            Next

            'CSVを出力する
            Dim dsCsvData = New DataSet()
            Dim dsCsvKubunData = New DataSet()
            dsCsvKubunData = Lg.CreateFS031_03CsvKubunDataset(connection) 'CSVの出力区分取得
            Dim drKubun As DataRow
            For Each drKubun In dsCsvKubunData.Tables(0).Rows
                Dim kubun As String = drKubun.Item("genban_shukko_flag").ToString()

                dsCsvData = Lg.CreateFS031_03CsvDataset(connection, cutDate, cutCycle, kubun) 't_genban_irai_csvのデータを取得
                If dsCsvData.Tables(0).Rows.Count > 0 Then
                    Dim Lc As LogicCommon = New LogicCommon
                    Dim path As String = ConfigurationManager.AppSettings("FS031_GenbanIraiCSV_FolderPath")
                    Dim fName As String = cutDate.Replace("/", "") & "_" & IIf(cutCycle.Equals("0"), "AM", "PM") & "_" & kubun & ".csv"
                    'エンコーディング
                    Dim enc As System.Text.Encoding = System.Text.Encoding.GetEncoding("Shift_JIS")
                    '書き込むファイルを開く
                    Dim sw As New System.IO.StreamWriter(path & fName, False, enc)
                    sw.WriteLine("依頼ID	納品日	納入AM/PM	生産日	生産AM/PM	工程	工程ID	品目コード	品名	数量	ブックno	カット順	積込順	厚み")
                    Dim dr As DataRow
                    For Each dr In dsCsvData.Tables(0).Rows
                        Dim buff As String = ""
                        buff += dr.Item("irai_id").ToString() & vbTab      '依頼ID
                        buff += dr.Item("nounyu_date").ToString() & vbTab  '納品日
                        buff += dr.Item("nounyu_cycle").ToString() & vbTab '納入AM/PM
                        buff += dr.Item("cut_date").ToString() & vbTab     '生産日
                        buff += dr.Item("cut_cycle").ToString() & vbTab    '生産AM/PM
                        buff += dr.Item("koutei_name").ToString() & vbTab  '工程
                        buff += dr.Item("koutei_id").ToString() & vbTab   '工程ID
                        buff += dr.Item("item_no").ToString() & vbTab      '品目コード
                        buff += dr.Item("item_name").ToString() & vbTab    '品名
                        buff += dr.Item("qty").ToString() & vbTab          '数量
                        buff += dr.Item("book_no").ToString() & vbTab      'ブックNo
                        buff += dr.Item("cut_jun").ToString() & vbTab      'カット順
                        buff += dr.Item("tsumikomi_jun").ToString() & vbTab '積込順
                        buff += dr.Item("item_T").ToString()               '厚み　'田村追加
                        sw.WriteLine(buff)
                    Next
                    sw.Close()
                End If
            Next

            'genban_irai_headerの出力フラグ更新
            Lg.UpdGenbanIraiHeader(connection, cutDate, cutCycle)

            'トランザクションの終了
            Lg.CommitTran(connection)

            '終了メッセージ
            Me.MessageLabel.Text = "CSV出力処理が完了しました。"

        Catch ex As Exception
            Lg.RollbackTran(connection)
            MessageBox.Show("CSV出力処理にてエラーが発生しました。検索処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "CSV出力処理にてエラーが発生しました。検索処理を中断します。"

        Finally
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

        End Try

    End Sub

    ''' <summary>
    ''' 当該のブックへ積み込む枚数を求める
    ''' </summary>
    ''' <param name="pQty"></param>
    ''' <param name="pThick"></param>
    ''' <param name="totalThickness"></param>
    ''' <returns></returns>
    Private Function GetTsumikomiQty(ByVal pQty As Integer, ByVal pThick As Double, ByVal totalThickness As Double) As Integer
        Dim qty As Integer = pQty            '当該原板の枚数
        Dim t As Double = pThick             '当該原板の１枚の厚さ
        Dim total As Double = totalThickness '積込原板の厚さ合計
        Dim TsumikomiQty As Integer = 0

        For i As Integer = 1 To qty
            total += t
            If 456 < total Then
                Exit For
            End If
            TsumikomiQty = i
        Next

        Return TsumikomiQty

    End Function

    ''' <summary>
    ''' 積込順の算出
    ''' </summary>
    ''' <param name="torokuData"></param>
    ''' <param name="bookNo"></param>
    ''' <param name="cutJun"></param>
    ''' <returns></returns>
    Private Function GetTsumikomiJun(ByVal torokuData As List(Of FS031_03TorokuData), ByVal bookNo As String, ByVal cutJun As String) As String
        Dim itemNum As Integer = 0 '当該ブックのアイテム数
        itemNum = torokuData.FindAll(Function(s) s.book_no = bookNo).Count
        Return itemNum - CType(cutJun, Integer) + 1
    End Function

End Class
