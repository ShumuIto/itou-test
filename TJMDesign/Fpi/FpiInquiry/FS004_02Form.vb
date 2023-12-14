Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon

Public Class FS004_02Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Dim connection As New SqlClient.SqlConnection

    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "受注番号,行番号,ライン,ラインカラー名称,商品コード,品名,受注数量,品番,規格外番号,寸法・仕様,オーダー状況"

    '複数のメソッドで同じDataSetを使用する
    Dim FS00402Ds As DataSet = New DataSet("FS004_02Ds")

    Dim Mc As MessageCommon = New MessageCommon
#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS004_02Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS004_02"
        '画面名の設定
        Me.Text = "受注残 ヘッダ詳細"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        Dim Lg As FS004_02Logic = New FS004_02Logic
        '---画面初期表示---
        Dim ds As DataSet = New DataSet
        Try
            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor
            '---ヘッダ検索処理---
            ds = Lg.CreateFS004_02HeaderDataset(connection, Me.SalesOrderNoTextBox.Text)

            '---明細検索処理---
            FS00402Ds = Lg.CreateFS004_02MeisaiDataset(connection, Me.SalesOrderNoTextBox.Text)

        Catch ex As Exception
            MessageBox.Show(
                "検索時にエラーが発生しました。検索処理を中断します。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "検索時にエラーが発生しました。検索処理を中断します。"

            '処理を中断する
            Exit Sub
        Finally
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default
        End Try

        '結果をフォームに設定
        Me.SalesOrderNoTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("sales_order_no")
        Me.SalesOrderNoTextBox.ReadOnly = True
        Me.SalesOrderNoTextBox.TabStop = False
        Me.TyuumonNoTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("sf_order_no")
        Me.TyuumonNoTextBox.ReadOnly = True
        Me.TyuumonNoTextBox.TabStop = False
        Me.TenpoCodeTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("tenpo_code")
        Me.TenpoCodeTextBox.ReadOnly = True
        Me.TenpoCodeTextBox.TabStop = False
        Me.TenpoNameTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("tenpo_name")
        Me.TenpoNameTextBox.ReadOnly = True
        Me.TenpoNameTextBox.TabStop = False
        Me.OrderStatusTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("order_status")
        Me.OrderStatusTextBox.ReadOnly = True
        Me.OrderStatusTextBox.TabStop = False
        Me.OrderDateTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("order_date")
        Me.OrderDateTextBox.ReadOnly = True
        Me.OrderDateTextBox.TabStop = False
        Me.ShukkaDateTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("shukka_date")
        Me.ShukkaDateTextBox.ReadOnly = True
        Me.ShukkaDateTextBox.TabStop = False
        Me.ItemNoTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("item_no")
        Me.ItemNoTextBox.ReadOnly = True
        Me.ItemNoTextBox.TabStop = False
        Me.OrderItemCodeTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("order_item_code")
        Me.OrderItemCodeTextBox.ReadOnly = True
        Me.OrderItemCodeTextBox.TabStop = False
        Me.ItemNameTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("item_name")
        Me.ItemNameTextBox.ReadOnly = True
        Me.ItemNameTextBox.TabStop = False
        Me.LineCodeTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("line_code")
        Me.LineCodeTextBox.ReadOnly = True
        Me.LineCodeTextBox.TabStop = False
        Me.LineColorNameTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("line_color_name")
        Me.LineColorNameTextBox.ReadOnly = True
        Me.LineColorNameTextBox.TabStop = False
        Me.EkNoTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("ek_no")
        Me.EkNoTextBox.ReadOnly = True
        Me.EkNoTextBox.TabStop = False
        Me.LocationNoTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("location_no")
        Me.LocationNoTextBox.ReadOnly = True
        Me.LocationNoTextBox.TabStop = False
        Me.DeliveryNoteTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("delivery_note")
        Me.DeliveryNoteTextBox.ReadOnly = True
        Me.DeliveryNoteTextBox.TabStop = False
        Me.SalesTantouCodeTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("sales_tantou_code")
        Me.SalesTantouCodeTextBox.ReadOnly = True
        Me.SalesTantouCodeTextBox.TabStop = False
        Me.SalesTantouNameTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("sales_tantou_name")
        Me.SalesTantouNameTextBox.ReadOnly = True
        Me.SalesTantouNameTextBox.TabStop = False
        Me.CargoNoTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("cargo_no")
        Me.CargoNoTextBox.ReadOnly = True
        Me.CargoNoTextBox.TabStop = False
        Me.OrderSubjectTextBox.Text = ds.Tables(0).Rows(0).Field(Of String)("order_subject")
        Me.OrderSubjectTextBox.ReadOnly = True
        Me.OrderSubjectTextBox.TabStop = False
        '---DataGridViewの設定を変更---
        'デフォルトのカラム横幅100では、ラインカラー名称のカラム名でカラム内改行が発生する為、先に横幅を広げる
        DataGridView1.Columns("LinecolornameDataGridViewTextBoxColumn").Width = 200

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
        Me.DataGridView1.AllowUserToResizeColumns = True
        '行の幅の変更不可
        Me.DataGridView1.AllowUserToResizeRows = False

        '結果をDataGridViewに設定
        Me.DataGridView1.DataSource = FS00402Ds.Tables("FS004_02Dt")

        'DataGridViewのフォーカスを外す
        DataGridView1.CurrentCell = Nothing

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

        '---ヘッダーの「メニューへ」ボタンを非活性にする---
        Me.MenuButton.Enabled = False

    End Sub

    ''' <summary>
    ''' DataGridView押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellContentClick(ByVal sender As Object,
        ByVal e As DataGridViewCellEventArgs) _
        Handles DataGridView1.CellContentClick
        Dim dgv As DataGridView = CType(sender, DataGridView)
        '規格外番号カラムを押下した場合
        If dgv.Columns(e.ColumnIndex).Name = "EknoDataGridViewTextBoxColumn" Then
            '情報ログ出力
            LogCommon.LogInfo("規格外番号リンクを押下しました。",
                          Me.[GetType]().Name)

            'PDF印刷用のexe存在チェック実行済みフラグ
            Dim pdfxcvCheckFlg As Boolean = False
            Dim filePass As String

            '共通処理を使用する
            Dim Lc As LogicCommon = New LogicCommon
            Dim fileDirPass As String = ""
            Dim viewerPass As String = ""

            Try
                fileDirPass = Lc.GetSettingsValue(connection, 11)
                '設定値マスタからビューワのパスを取得する
                viewerPass = Lc.GetSettingsValue(connection, 2).Replace("""", "")
            Catch ex As Exception
                LogCommon.LogError("設定値マスタからの値取得でエラーが発生しました。",
                   ex,
                   Me.[GetType]().Name)
                MessageBox.Show(
                    "設定値マスタからの値取得でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "設定値マスタからの値取得でエラーが発生しました。"

                'エラーが発生した為、イベント処理を中断する
                Exit Sub
            End Try

            'PDFファイルを開くツールの存在チェック
            If Not (pdfxcvCheckFlg) Then
                If Not System.IO.File.Exists(viewerPass) Then
                    MessageBox.Show(
                        String.Format(Mc.Messages("FE00026"), "PDF-XChange Viewer"),
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FE00026"), "PDF-XChange Viewer")

                    'exeが存在していない場合は処理を終了する
                    Exit Sub
                End If
                pdfxcvCheckFlg = True
            End If

            '押下された行のファイルパスを取得
            filePass = fileDirPass &
                    DataGridView1.Rows(e.RowIndex).Cells("EknoDataGridViewTextBoxColumn").Value &
                    "-" &
                    DataGridView1.Rows(e.RowIndex).Cells("SalesordernoDataGridViewTextBoxColumn").Value &
                    ".pdf"

            'EK番号-受注番号でPDFファイルの存在チェック
            If System.IO.File.Exists(filePass) Then
                'exe実行
                Dim p As System.Diagnostics.Process =
                                System.Diagnostics.Process.Start(
                                viewerPass,
                                " /A " & """" & filePass & """")
                'exeが終了するまで待機
                p.WaitForExit()
            Else
                'ファイルがなければEK番号で再検索
                filePass = fileDirPass &
                    DataGridView1.Rows(e.RowIndex).Cells("EknoDataGridViewTextBoxColumn").Value &
                    ".pdf"
                'PDFファイルの存在チェック
                If System.IO.File.Exists(filePass) Then
                    'exe実行
                    Dim p As System.Diagnostics.Process =
                                System.Diagnostics.Process.Start(
                                viewerPass,
                                " /A " & """" & filePass & """")
                    'exeが終了するまで待機
                    p.WaitForExit()
                Else
                    'ファイルが存在しない場合
                    MessageBox.Show(
                        String.Format(Mc.Messages("ZE00056")),
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00056"))

                End If
            End If
        ElseIf dgv.Columns(e.ColumnIndex).Name = "detail" Then
            '情報ログ出力
            LogCommon.LogInfo("照会ボタンを押下しました。",
                          Me.[GetType]().Name)

            '---画面遷移---
            'columnNameはFormデザイナのDataGridViewの列の編集から対象列のデザイン＞(Name)で確認できる
            'インスタンスを作成する
            Dim f As New FS004_03Form()

            '遷移先に受注番号・行番号を反映する
            f.SalesOrderNoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("SalesordernoDataGridViewTextBoxColumn").Value
            f.SalesOrderGyoTextBox.Text = DataGridView1.Rows(e.RowIndex).Cells("SalesordergyoDataGridViewTextBoxColumn").Value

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
    ''' CSVダウンロードボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CsvDownloadButton_Click(sender As Object, e As EventArgs) Handles CsvDownloadButton.Click

        If Not (FS00402Ds.Tables("FS004_02Dt") Is Nothing) Then
            If Not (FS00402Ds.Tables("FS004_02Dt").Rows.Count = 0) Then
                Try
                    '共通処理を使用する
                    Dim Lc As LogicCommon = New LogicCommon
                    'チェックデジットのカラムをCSV出力対象外とする
                    Dim excludedList As Integer() = New Integer() {}
                    '出力先はファイルダイアログで選択可能とする
                    Dim sfd = Lc.createSaveFileDialog()

                    '「保存する」を押下した場合のみ、CSV出力する
                    If sfd.ShowDialog() = DialogResult.OK Then
                        Lc.ConvertDataTableToCsv(FS00402Ds.Tables("FS004_02Dt"),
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
    ''' 閉じるボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        Me.Close()
    End Sub

    ''' <summary>
    ''' レコード件数文字列を返す
    ''' </summary>
    ''' <returns></returns>
    Private Function CreateCountRecords() As String
        Dim str As String = "(全{0}件)"
        If Not (FS00402Ds.Tables("FS004_02Dt") Is Nothing) Then
            If Not (FS00402Ds.Tables("FS004_02Dt").Rows.Count = 0) Then
                str = String.Format(str, FS00402Ds.Tables("FS004_02Dt").Rows.Count)
                Return str
            End If
        End If
        str = String.Format(str, 0)
        Return str
    End Function

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS004_02Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        '【App.Config】からのコネクションを閉じる
        connection.Dispose()
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

End Class
