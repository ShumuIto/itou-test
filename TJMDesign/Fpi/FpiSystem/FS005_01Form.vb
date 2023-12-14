Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon

Public Class FS005_01Form
#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String
    Dim LabelPrinterName1 As String
    Dim targetRow As Integer = 0

    '複数のメソッドで同じDataSetを使用する
    Dim FR010Ds As DataSet = New DataSet("FR010Ds")

    'DataGridViewのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "ID,区分,部門,印刷累計回数,キャビネット対象数,扉完了ｷｬﾋﾞ数,対象,部門ASM"

    '生産日が設定済なら真
    Dim initialFlg2 As Boolean


    'フォームで扱うDataTable
    Dim seisanCycleComboBoxDatatable As New FS005_01Ds.SeisanCycleComboBoxDataTable
    Dim PicList1ComboBoxDatatable As New FS005_01Ds.PicList1ComboBoxDataTable

    'コンボボックス変更処理用フラグ
    Dim initialFlg As Boolean

    Dim Mc As MessageCommon = New MessageCommon

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

    'FS005 着工順扉番地検索リストPDFパス 
    Dim chakojunPDFPath As String

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS005_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS005_01"
        '画面名の設定
        Me.Text = "着工順-扉番地検索リスト発行"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)
        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text
        LabelPrinterName1 = Me.LabelPrinterNameLabel1.Text

        '初期表示中に入力フォーム変更時処理が実行されないようフラグで避ける
        initialFlg = False

        Me.seisanDateTimePicker.Format = DateTimePickerFormat.Custom
        Me.seisanDateTimePicker.CustomFormat = " "

        'サイクルコンボボックスの初期設定
        Dim DataRow = seisanCycleComboBoxDatatable.NewRow()
        DataRow("ID") = 0
        DataRow("Value") = "AM"
        seisanCycleComboBoxDatatable.Rows.Add(DataRow)
        Dim DataRow1 = seisanCycleComboBoxDatatable.NewRow()
        DataRow1("ID") = 1
        DataRow1("Value") = "PM"
        seisanCycleComboBoxDatatable.Rows.Add(DataRow1)
        '追加分を反映する
        seisanCycleComboBoxDatatable.AcceptChanges()
        '表示される値はDataTableのValue列
        Me.SeisanCycleComboBox.DisplayMember = "Value"
        '対応する値はDataTableのID列
        Me.SeisanCycleComboBox.ValueMember = "ID"
        'コンボボックスのDataSourceにDataTableを割り当てる
        Me.SeisanCycleComboBox.DataSource = seisanCycleComboBoxDatatable
        'コンボボックスの入力を不可とする
        Me.SeisanCycleComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        Me.SeisanCycleComboBox.SelectedIndex = -1
        Me.SeisanCycleComboBox.SelectedValue = ""

        '帳票保存ボタンはAM/PMが選択されているときのみ有効となる
        HozonButton.Enabled = False

        'ユーザーからのデータ追加を不可にしておく
        Me.DataGridView1.AllowUserToAddRows = False
        '---DataGridViewの設定を変更---
        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)

        For i = 0 To DataGridView1.Columns.Count - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)

            'If i = 0 Then
            '    DataGridView1.Columns(i).Width = 250 
            'Else
            '    DataGridView1.Columns(i).Width = 100 
            'End If
        Next i
        DataGridView1.Columns(1).Width = 150
        DataGridView1.Columns(3).Width = 210
        DataGridView1.Columns(4).Width = 250
        DataGridView1.Columns(5).Width = 210

        'DataGridViewの横幅を自動調整（処理が重くなる要因）
        'Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        '行ヘッダ（左端）を非表示
        Me.DataGridView1.RowHeadersVisible = False
        '行追加・削除・編集不可
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False

        Me.DataGridView1.Columns(0).ReadOnly = False
        For i = 1 To DataGridView1.Columns.Count - 1
            Me.DataGridView1.Columns(i).ReadOnly = True
        Next i


        '列の幅の変更不可
        Me.DataGridView1.AllowUserToResizeColumns = False
        '行の幅の変更不可
        Me.DataGridView1.AllowUserToResizeRows = False

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        'FS005 着工順扉番地検索リストPDFパス 11145
        chakojunPDFPath = ConfigurationManager.AppSettings("FS005_PDF_FolderPass")
        If Strings.Right(chakojunPDFPath, 1) <> "\" Then
            chakojunPDFPath = chakojunPDFPath & "\"
        End If

        '生産日が設定済か否かを判断
        initialFlg2 = Me.seisanDateTimePicker.CustomFormat <> " " And Me.SeisanCycleComboBox.SelectedValue <> Nothing


        '初期表示以降は入力フォーム変更時に再検索実行
        initialFlg = True

        'フォームロード時にデフォルト値で検索実行
        Try

            'Me.Cursor = Cursors.WaitCursor
            'ExecSearch()
            'Me.Cursor = Cursors.Default

            'GridView初期地設定
            Dim FS005_01Dt As DataTable = New DataTable("FS005_01Dt")

            FS005_01Dt.Columns.Add("PicListID")
            FS005_01Dt.Columns.Add("PicListValue")
            FS005_01Dt.Columns.Add("PicListBumonCode")
            FS005_01Dt.Columns.Add("C1count")
            FS005_01Dt.Columns.Add("C2count")
            FS005_01Dt.Columns.Add("C3count")
            FS005_01Dt.Columns.Add("taishou")
            FS005_01Dt.Columns.Add("PicListBumonCodeAsm")

            FS005_01Dt.Rows.Add(New [Object]() {"01", "組イ", "0022", "0", "0", "0", "組イ", "0222"}) '"(1)組イ"
            FS005_01Dt.Rows.Add(New [Object]() {"07", "引イ", "0023", "0", "0", "0", "引イ", "0223"}) '"(2)引イ"
            FS005_01Dt.Rows.Add(New [Object]() {"03", "組GJ", "0022", "0", "0", "0", "組GJ", "0222"}) '"(3)組GJ"
            FS005_01Dt.Rows.Add(New [Object]() {"09", "引GJ", "0023", "0", "0", "0", "引GJ", "0223"}) '"(4)引GJ"
            FS005_01Dt.Rows.Add(New [Object]() {"0A", "組GX", "0022", "0", "0", "0", "組GX", "0222"}) '"(5)組GX"
            FS005_01Dt.Rows.Add(New [Object]() {"0C", "引GX", "0023", "0", "0", "0", "引GX", "0223"}) '"(6)引GX"
            FS005_01Dt.Rows.Add(New [Object]() {"11", "組LS", "0022", "0", "0", "0", "組LS", "0222"}) '"(7)組LS"
            FS005_01Dt.Rows.Add(New [Object]() {"17", "引LS", "0023", "0", "0", "0", "引LS", "0223"}) '"(8)引LS"
            FS005_01Dt.Rows.Add(New [Object]() {"12", "組LX", "0022", "0", "0", "0", "組LX", "0222"}) '"(9)組LX"
            FS005_01Dt.Rows.Add(New [Object]() {"18", "引LX", "0023", "0", "0", "0", "引LX", "0223"}) '"(10F引LX"

            Me.DataGridView1.DataSource = FS005_01Dt

            FS005_01Dt.Dispose()
            FS005_01Dt = Nothing


        Catch ex As Exception
            MessageBox.Show(
                "検索処理でエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "検索処理でエラーが発生しました。"
            'カーソルを通常状態とする
            Me.Cursor = Cursors.Default
        End Try

    End Sub

    ''' <summary>
    ''' 印刷ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub PrintButton_Click(sender As Object, e As EventArgs) Handles PrintButton.Click

        If Not initialFlg2 Then
            Exit Sub
        End If

        '入力フォームの値を取得
        Dim seisanDate As String = Me.seisanDateTimePicker.Value.ToShortDateString
        Dim seisanCycle As String = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
        Dim picList1 As String = Me.DataGridView1.Rows(targetRow).Cells(0).Value

        Dim Lg As FS005_01Logic = New FS005_01Logic

        '---FR010出力処理---
        Dim seisanDate_Dg As String = Me.seisanDateTimePicker.Value.ToShortDateString
        Dim seisanCycle_Dg As String = Me.SeisanCycleComboBox.SelectedItem("ID").ToString

        Dim picListNo As String = Me.DataGridView1.Rows(targetRow).Cells(0).Value
        Dim picListValue As String = Me.DataGridView1.Rows(targetRow).Cells(1).Value
        Dim bumonCode As String = Me.DataGridView1.Rows(targetRow).Cells(2).Value
        Dim zanCount As String = Me.DataGridView1.Rows(targetRow).Cells(4).Value
        Dim printCount As String = Me.DataGridView1.Rows(targetRow).Cells(3).Value
        Dim taishou As String = Me.DataGridView1.Rows(targetRow).Cells(6).Value
        Dim bumonCodeAsm As String = Me.DataGridView1.Rows(targetRow).Cells(7).Value

        'FS005 着工順扉番地検索リストPDFパス Sub 
        Dim chakojunPDFPathSub As String

        Try
            Dim FR010rpt As New FR010

            Me.Cursor = Cursors.WaitCursor

            'データ取得
            FR010Ds = Lg.CreateFR010Dataset(
                                connection,
                                seisanDate_Dg,     '生産日
                                seisanCycle_Dg,    '生産サイクル
                                picListNo,      'PicList用フィールド（2桁）
                                bumonCode,      '部門コード
                                zanCount,　　   '数量
                                printCount,　　 '印刷回数
                                taishou,        '対象項目
                                bumonCodeAsm) '部門コード（扉ASM）

            '出力対象が0件の場合、印刷処理を止める
            If (FR010Ds.Tables("FR010Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR010rpt.SetDataSource(FR010Ds)
                '出力先プリンタ名を指定
                FR010rpt.PrintOptions.PrinterName = A4PrinterName
                '片面印刷指定（※現場のプリンタCanon LBP6230/6240のデフォルト値が両面となっており、指定しないと両面になる（現場は片面希望）ため
                FR010rpt.PrintOptions.PrinterDuplex = CrystalDecisions.Shared.PrinterDuplex.Simplex
                'クリスタルレポートをプリンタに出力する
                FR010rpt.PrintToPrinter(1, False, 0, 0)

                ' PDF形式でファイル出力
                ' 出力先ファイル名を指定
                Dim fileOption As CrystalDecisions.Shared.DiskFileDestinationOptions
                fileOption = New CrystalDecisions.Shared.DiskFileDestinationOptions()
                Dim filenm As String = ""
                'CreateFR010Dataset で　printCount + 1　を回数に設定しているので合わせる
                filenm = (printCount + 1).ToString & "_" & DateTime.Now.ToString("yyyyMMdd-HHmmss") & ".pdf"

                chakojunPDFPathSub = seisanDate_Dg.Replace("/", "-")
                If seisanCycle_Dg = "0" Then
                    chakojunPDFPathSub = chakojunPDFPathSub & "\AM\" & picListValue & "\"
                Else
                    chakojunPDFPathSub = chakojunPDFPathSub & "\PM\" & picListValue & "\"
                End If

                fileOption.DiskFileName = System.IO.Path.Combine(chakojunPDFPath & chakojunPDFPathSub, filenm)
                If Not System.IO.Directory.Exists(chakojunPDFPath & chakojunPDFPathSub) Then
                    ' フォルダ  を作成する
                    System.IO.Directory.CreateDirectory(chakojunPDFPath & chakojunPDFPathSub)
                End If
                ' 外部ファイル出力をPDF出力として定義する
                Dim optionc As CrystalDecisions.Shared.ExportOptions
                optionc = FR010rpt.ExportOptions
                optionc.ExportDestinationType = CrystalDecisions.Shared.ExportDestinationType.DiskFile
                optionc.ExportFormatType = CrystalDecisions.Shared.ExportFormatType.PortableDocFormat
                optionc.FormatOptions = New CrystalDecisions.Shared.PdfRtfWordFormatOptions()
                optionc.DestinationOptions = fileOption
                ' pdfとして外部ファイル出力を行う
                FR010rpt.Export()

            Else
                MessageBox.Show(
                            String.Format(Mc.Messages("FI00009"), "FR010_着工順扉番地検索リスト"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR010_着工順扉番地検索リスト")

                'カーソルを通常状態とする
                Me.Cursor = Cursors.Default
                If targetRow > 0 And targetRow < DataGridView1.RowCount Then
                    '選択行をtargetRowにする
                    DataGridView1.Rows(0).Selected = False
                    DataGridView1.Rows(targetRow).Selected = True
                End If
                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If

            FR010rpt.Close()
            FR010rpt.Dispose()
            GC.Collect()

        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR010_着工順扉番地検索リスト"),
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                            String.Format(Mc.Messages("FE00029"), "FR010_着工順扉番地検索リスト"),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR010_着工順扉番地検索リスト")

            'カーソルを通常状態とする
            Me.Cursor = Cursors.Default

            If targetRow > 0 And targetRow < DataGridView1.RowCount Then
                '選択行をtargetRowにする
                DataGridView1.Rows(0).Selected = False
                DataGridView1.Rows(targetRow).Selected = True
            End If

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        '製造オーダー更新処理
        Try

            '印刷日時、完了日時更新
            'UpdateDateTime()

            '子オーダー更新
            UpdateKoOrder()

        Catch ex As Exception
            MessageBox.Show(
                "製造オーダー更新処理でエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "製造オーダー更新処理でエラーが発生しました。"
            'カーソルを通常状態とする
            Me.Cursor = Cursors.Default

            If targetRow > 0 And targetRow < DataGridView1.RowCount Then
                '選択行をtargetRowにする
                DataGridView1.Rows(0).Selected = False
                DataGridView1.Rows(targetRow).Selected = True
            End If

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try

        'メッセージを画面に出力する
        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00007"), "FR010着工順扉番地検索リスト")
        'カーソルを通常状態とする
        Me.Cursor = Cursors.Default


        Try
            '再検索実行
            ExecSearch()

            If targetRow > 0 And targetRow < DataGridView1.RowCount Then
                '選択行をtargetRowにする
                DataGridView1.Rows(0).Selected = False
                DataGridView1.Rows(targetRow).Selected = True
            End If

        Catch ex As Exception
            MessageBox.Show(
                "検索処理でエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "検索処理でエラーが発生しました。"
            'カーソルを通常状態とする
            Me.Cursor = Cursors.Default

            If targetRow > 0 And targetRow < DataGridView1.RowCount Then
                '選択行をtargetRowにする
                DataGridView1.Rows(0).Selected = False
                DataGridView1.Rows(targetRow).Selected = True
            End If
            Exit Sub
        End Try


    End Sub

    ''' <summary>
    ''' 製造オーダー更新（印刷日時、完了日時更新）
    ''' </summary>
    Private Sub UpdateDateTime()
        '入力フォームの値を取得
        Dim seisanDate As String = Me.seisanDateTimePicker.Value.ToShortDateString
        Dim seisanCycle As String = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
        'Dim picList1 As String = Me.PicList1ComboBox.SelectedItem("ID").ToString
        Dim picList1 As String = Me.DataGridView1.Rows(targetRow).Cells(0).Value

        'データセットからレコードを取り出す
        Dim orderNoList As EnumerableRowCollection
        orderNoList = From en In FR010Ds.Tables("FR010Dt").AsEnumerable()
                      Select en

        Try
            Dim Lg As FS005_01Logic = New FS005_01Logic

            '扉番地リスト印刷日時の更新
            Lg.UpdateFS005_01_PrintDt(connection, orderNoList, Me.TerminalIdLabel.Text)
            '扉番地リスト完了日時の更新
            Lg.UpdateFS005_01_KanryouDt(connection, seisanDate, seisanCycle, picList1, Me.TerminalIdLabel.Text)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    ''' <summary>
    ''' 製造オーダー更新（子オーダー）
    ''' </summary>
    Private Sub UpdateKoOrder()

        'FC002_オーダー状況ステータス変更クラスを呼び出す
        Dim fc002 As FC002 = New FC002

        Dim ds As DataSet = New DataSet
        Dim KoDt As DataTable = New DataTable("order_no_tt")
        KoDt.Columns.Add("order_no")

        Dim Lg As FS005_01Logic = New FS005_01Logic

        'データセットからレコードを取り出す
        Dim KoOrderNoList As EnumerableRowCollection
        KoOrderNoList = From en In FR010Ds.Tables("FR010Dt").AsEnumerable() Where en.Field（Of String）（"location_no"） <> ""
                        Select en

        For Each row As DataRow In KoOrderNoList
            KoDt.Rows.Add(row("ko_order_no"))
        Next
        ds.Tables.Add(KoDt)

        Try
            '子オーダーの更新
            fc002.UpdateKoOrderDtStatus(connection, "45", Me.TerminalIdLabel.Text, ds.Tables(0))
        Catch ex As Exception
            Throw ex
        End Try

        Try
            '子オーダーの更新 （印刷日時・完了日時）
            Lg.UpdateKoOrderPrintDt(connection, ds.Tables(0))
        Catch ex As Exception
            Throw ex
        End Try

        Try
            't_user_taransaction_logの更新
            fc002.UpdateUserTransactionLogStatus(connection, Me.TerminalIdLabel.Text, "t_seizo_order", "order_status", "45", ds.Tables(0))
        Catch ex As Exception
            Throw ex
        End Try

        Try
            'AS400データ更新処理
            fc002.UpdateAs400Data(connection, Me.TerminalIdLabel.Text, ds.Tables(0), "usp_as_fs005_update")
        Catch ex As Exception
            Throw ex
        End Try

    End Sub


    ''' <summary>
    ''' 更新ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub UpdateButton_Click(sender As Object, e As EventArgs) Handles UpdateButton.Click
        '検索実行
        Try
            Me.Cursor = Cursors.WaitCursor

            If initialFlg2 Then
                ExecSearch()

                If targetRow > 0 And targetRow < DataGridView1.RowCount Then
                    '選択行をtargetRowにする
                    DataGridView1.Rows(0).Selected = False
                    DataGridView1.Rows(targetRow).Selected = True
                End If
            End If

            Me.Cursor = Cursors.Default

        Catch ex As Exception
            MessageBox.Show(
                "検索処理でエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "検索処理でエラーが発生しました。"
        End Try
    End Sub

    ''' <summary>
    ''' 検索実行
    ''' </summary>
    Private Sub ExecSearch()
        '入力フォームの値を取得
        Dim seisanDate As String = Me.seisanDateTimePicker.Value.ToShortDateString
        Dim seisanCycle As String = Me.SeisanCycleComboBox.SelectedItem("ID").ToString

        Try

            'GridView初期地設定
            Dim FS005_01Dt As DataTable = New DataTable("FS005_01Dt")

            FS005_01Dt.Columns.Add("PicListID")
            FS005_01Dt.Columns.Add("PicListValue")
            FS005_01Dt.Columns.Add("PicListBumonCode")
            FS005_01Dt.Columns.Add("C1count")
            FS005_01Dt.Columns.Add("C2count")
            FS005_01Dt.Columns.Add("C3count")
            FS005_01Dt.Columns.Add("taishou")
            FS005_01Dt.Columns.Add("PicListBumonCodeAsm")

            FS005_01Dt.Rows.Add(New [Object]() {"01", "組イ", "0022", "0", "0", "0", "組イ", "0222"}) '"(1)組イ"
            FS005_01Dt.Rows.Add(New [Object]() {"07", "引イ", "0023", "0", "0", "0", "引イ", "0223"}) '"(2)引イ"
            FS005_01Dt.Rows.Add(New [Object]() {"03", "組GJ", "0022", "0", "0", "0", "組GJ", "0222"}) '"(3)組GJ"
            FS005_01Dt.Rows.Add(New [Object]() {"09", "引GJ", "0023", "0", "0", "0", "引GJ", "0223"}) '"(4)引GJ"
            FS005_01Dt.Rows.Add(New [Object]() {"0A", "組GX", "0022", "0", "0", "0", "組GX", "0222"}) '"(5)組GX"
            FS005_01Dt.Rows.Add(New [Object]() {"0C", "引GX", "0023", "0", "0", "0", "引GX", "0223"}) '"(6)引GX"
            FS005_01Dt.Rows.Add(New [Object]() {"11", "組LS", "0022", "0", "0", "0", "組LS", "0222"}) '"(7)組LS"
            FS005_01Dt.Rows.Add(New [Object]() {"17", "引LS", "0023", "0", "0", "0", "引LS", "0223"}) '"(8)引LS"
            FS005_01Dt.Rows.Add(New [Object]() {"12", "組LX", "0022", "0", "0", "0", "組LX", "0222"}) '"(9)組LX"
            FS005_01Dt.Rows.Add(New [Object]() {"18", "引LX", "0023", "0", "0", "0", "引LX", "0223"}) '"(10)引LX"

            '---検索処理---
            Dim Lg As FS005_01Logic = New FS005_01Logic


            For Each row As DataRow In FS005_01Dt.Rows

                Dim FS0050101Ds As DataSet = Lg.CreateFS005_01_1Dataset(connection, seisanDate, seisanCycle, row("PicListID"))

                If (FS0050101Ds.Tables(0).Rows.Count > 0) Then
                    row("C1count") = FS0050101Ds.Tables(0).Rows(0).Field(Of Integer)("C1count")
                    row("C2count") = FS0050101Ds.Tables(0).Rows(0).Field(Of Integer)("C2count")
                    row("C3count") = FS0050101Ds.Tables(0).Rows(0).Field(Of Integer)("C3count")
                End If

            Next

            Me.DataGridView1.DataSource = FS005_01Dt

            FS005_01Dt.Dispose()
            FS005_01Dt = Nothing

        Catch ex As Exception
            Throw ex
        End Try

    End Sub


    '''' <summary>
    '''' DateTimePicker_変更時（イベント処理
    '''' </summary>
    '''' <param name="sender"></param>
    '''' <param name="e"></param>
    'Private Sub seisanDateTimePicker_TextChanged(sender As Object, e As EventArgs) Handles seisanDateTimePicker.TextChanged
    '    '初期表示以降は検索を実行
    '    If (initialFlg) Then
    '        '検索実行
    '        Try
    '            'ExecSearch()
    '        Catch ex As Exception
    '            MessageBox.Show(
    '                "検索処理でエラーが発生しました。",
    '                "エラー",
    '                MessageBoxButtons.OK,
    '                MessageBoxIcon.Error)

    '            'メッセージを画面に出力する
    '            Me.MessageLabel.Text = "検索処理でエラーが発生しました。"
    '        End Try
    '    End If
    'End Sub

    ''' <summary>
    ''' DateTimePicker_変更時（イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub seisanDateTimePicker_CloseUp(sender As Object, e As EventArgs) Handles seisanDateTimePicker.CloseUp
        '初期表示以降は検索を実行
        If (initialFlg) Then

            Dim tmpCursor As Cursor
            tmpCursor = Cursor.Current
            Cursor.Current = Cursors.WaitCursor

            Try

                If Not initialFlg2 Then
                    Me.seisanDateTimePicker.Format = DateTimePickerFormat.Long
                    Me.seisanDateTimePicker.CustomFormat = ""
                    initialFlg2 = Me.SeisanCycleComboBox.SelectedValue <> Nothing
                End If

                Dim seisanDate As String = Me.seisanDateTimePicker.Value.ToShortDateString
                Dim seisanCycle As String = Me.SeisanCycleComboBox.Text
                If seisanCycle <> "" And IsDate(seisanDate) Then
                    '帳票保存ボタンは生産日とAM/PMが選択されているときのみ有効となる
                    HozonButton.Enabled = True
                Else
                    HozonButton.Enabled = False
                End If

                If Me.SeisanCycleComboBox.SelectedValue <> Nothing Then
                    '検索実行
                    ExecSearch()
                End If

            Catch ex As Exception
                MessageBox.Show(
                    "検索処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "検索処理でエラーが発生しました。"
            End Try
            Cursor.Current = tmpCursor

        End If

    End Sub


    ''' <summary>
    ''' AMPM_変更時（イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub SeisanCycleComboBox_TextChanged(sender As Object, e As EventArgs) Handles SeisanCycleComboBox.TextChanged

        '初期表示以降は検索を実行
        If (initialFlg) Then

            Dim tmpCursor As Cursor
            tmpCursor = Cursor.Current
            Cursor.Current = Cursors.WaitCursor

            Try
                If Not initialFlg2 Then
                    initialFlg2 = Me.seisanDateTimePicker.CustomFormat <> " "
                End If

                Dim seisanDate As String = Me.seisanDateTimePicker.Value.ToShortDateString
                Dim seisanCycle As String = Me.SeisanCycleComboBox.Text.ToString
                If seisanCycle <> "" And IsDate(seisanDate) Then
                    '帳票保存ボタンは生産日とAM/PMが選択されているときのみ有効となる
                    HozonButton.Enabled = True
                Else
                    HozonButton.Enabled = False
                End If

                If Me.seisanDateTimePicker.CustomFormat <> " " Then
                    '検索実行
                    ExecSearch()
                End If

            Catch ex As Exception
                MessageBox.Show(
                    "検索処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "検索処理でエラーが発生しました。"
            End Try
            Cursor.Current = tmpCursor

        End If
    End Sub


    ''' <summary>
    ''' コンボボックスに対し、マウスホイールで発生するイベント
    ''' </summary>
    Private Sub SeisanCycleComboBox_MouseWheel(ByVal sender As Object, ByVal e As Windows.Forms.MouseEventArgs) Handles SeisanCycleComboBox.MouseWheel
        '値切り替え時にイベントを発生させる為、マウスホイールによる動きを止める
        Dim eventArgs As HandledMouseEventArgs = DirectCast(e, HandledMouseEventArgs)
        eventArgs.Handled = True
    End Sub

    ''' <summary>
    ''' コンボボックスに対し、マウスホイールで発生するイベント
    ''' </summary>
    Private Sub PicList1ComboBox_MouseWheel(ByVal sender As Object, ByVal e As Windows.Forms.MouseEventArgs)
        '値切り替え時にイベントを発生させる為、マウスホイールによる動きを止める
        Dim eventArgs As HandledMouseEventArgs = DirectCast(e, HandledMouseEventArgs)
        eventArgs.Handled = True
    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS005_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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
    ''' DataGridViewのカレント行取得
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CurrentCellChanged(sender As Object, e As EventArgs) Handles DataGridView1.CurrentCellChanged
        Dim dgv As DataGridView = CType(sender, DataGridView)
        If Not IsNothing(dgv) Then
            If Not IsNothing(dgv.CurrentCell) Then
                If dgv.SelectedRows.Count > 0 Then
                    targetRow = dgv.CurrentCell.RowIndex '列はColumnIndex
                End If
            End If
        End If
    End Sub

    ''' <summary>
    ''' 帳票保存ボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub HozonButton_Click(sender As Object, e As EventArgs) Handles HozonButton.Click

        Dim seisanCycleid As String = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
        Dim chakojunPDFPathSub As String
        If targetRow > 0 And targetRow < DataGridView1.RowCount Then
            Dim picListValue As String = Me.DataGridView1.Rows(targetRow).Cells(1).Value
            If seisanCycleid = "0" Then
                chakojunPDFPathSub = seisanDateTimePicker.Value.ToString("yyyy-MM-dd") & "\AM\" & picListValue & "\"
            Else
                chakojunPDFPathSub = seisanDateTimePicker.Value.ToString("yyyy-MM-dd") & "\PM\" & picListValue & "\"
            End If
        Else
            If seisanCycleid = "0" Then
                chakojunPDFPathSub = seisanDateTimePicker.Value.ToString("yyyy-MM-dd") & "\AM\"
            Else
                chakojunPDFPathSub = seisanDateTimePicker.Value.ToString("yyyy-MM-dd") & "\PM\"
            End If
        End If

        'PDFが保存されているフォルダをエクスプローラで起動する
        Process.Start("EXPLORER.EXE", chakojunPDFPath & chakojunPDFPathSub)
    End Sub

End Class