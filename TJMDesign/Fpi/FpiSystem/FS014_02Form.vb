Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.IO
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices

Public Class FS014_02Form
#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String
    Dim LabelPrinterName3 As String

    '外部DB用コネクション
    Dim connectionInfoForCamDB As New SqlClient.SqlConnection

    'FL003 マルナカボーリングCSVパス
    Dim marunakaCSVPath1 As String = ""
    Dim marunakaCSVPath2 As String = ""

    'FS014 図面待機秒数
    Dim ZumenWait As Integer = 0
    'FS014 図面PDFフォルダパス（標準ST）
    Dim ZumenPDFPathST As String = ""
    'FS014 図面PDFフォルダパス（特注EK）
    Dim ZumenPDFPathEK As String = ""
    'FS014 図面PDFフォルダパス（DEF）
    Dim ZumenPDFPathDEF As String = ""

    'DataGridViewのヘッダーに用いる列名（カンマ区切り）
    '明細にチェックボックス
    Const HEADERNAMESTR = "発行対象,着工順,板厚,中板・端材,画材カラー,木口カラー,オーダー番号,中板端材フラグ"

    '複数のメソッドで同じDataSetを使用する
    Dim FS01402Ds As DataSet = New DataSet("FS014_02Ds")

    'フォームで扱うDataTable
    Dim seisanCycleComboBoxDatatable As New FS014_02Ds.SeisanCycleComboBoxDataTable

    Dim ec As EnumCommon = New EnumCommon

    'コンボボックス変更処理用フラグ
    Dim initialFlg As Boolean

    'FS014_02に返す画面遷移用情報
    Dim info As FS014Info = New FS014Info

    '印刷処理用の処理対象行
    Dim targetRow As Integer

    Dim MyOwner As TJMDesign.Fpi.FpiSystem.FS014_01Form

    'FormActivate時にバッチ実行を行うか否か
    Dim FormActivateBat As Boolean = False

    '印刷制御(印刷終了まで次の印刷指示を受けない)
    Dim printCntFlg As Boolean = True
#End Region

    ''' <summary>
    ''' ShowDialogで渡された親を取得する
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Public Overloads Function ShowDialog(owner As IWin32Window) As DialogResult
        MyOwner = CType(owner, TJMDesign.Fpi.FpiSystem.FS014_01Form)
        Return Me.ShowDialog()
    End Function

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS014_02Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        'フォーム最大化
        'WindowState = FormWindowState.Maximized

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS014_02"
        '画面名の設定
        Me.Text = "部材個割加工指示ラベル印刷"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text
        LabelPrinterName3 = Me.LabelPrinterNameLabel3.Text


        '初期表示中に入力フォーム変更時処理が実行されないようフラグで避ける
        initialFlg = False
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

        'コンボボックス値格納ラベルを非表示にする
        Me.SeisanCycleLabel.Visible = False
        'コンボボックス値が引き継がれている場合は設定する
        If (Me.SeisanCycleLabel.Text.Equals("0") Or Me.SeisanCycleLabel.Text.Equals("1")) Then
            Me.SeisanCycleComboBox.SelectedValue = Me.SeisanCycleLabel.Text
        End If

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
        connectionInfoForCamDB = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfoForCAMDatabase").ConnectionString)

        '【App.Config】からマルナカボーリングCSVフォルダパスを取得する。
        marunakaCSVPath1 = ConfigurationManager.AppSettings("FL003_01_CSV_FolderPass1")
        marunakaCSVPath2 = ConfigurationManager.AppSettings("FL003_01_CSV_FolderPass2")

        'FS014 図面待機秒数 x 1000
        ZumenWait = ConfigurationManager.AppSettings("Zumen_Wait") * 1000
        'FS014 図面PDFフォルダパス（標準）
        ZumenPDFPathST = ConfigurationManager.AppSettings("Zumen_PDF_FolderPass_ST")
        'FS014 図面PDFフォルダパス（特注）
        ZumenPDFPathEK = ConfigurationManager.AppSettings("Zumen_PDF_FolderPass_EK")
        'FS014 図面PDFフォルダパス（DEF）
        ZumenPDFPathDEF = ConfigurationManager.AppSettings("Zumen_PDF_FolderPass_DEF")

        'FormActivate時にバッチ実行を行うか否か
        Dim FormActivateBatStr = ConfigurationManager.AppSettings("FormActivate_BAT")
        FormActivateBat = (Strings.UCase(FormActivateBatStr) = "YES")

        '---DataGridViewの設定を変更---
        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
        For i = 0 To DataGridView1.Columns.Count - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i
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

        ResultCheckBox.Checked = False

        '列の幅の変更不可
        Me.DataGridView1.AllowUserToResizeColumns = False
        '行の幅の変更不可
        Me.DataGridView1.AllowUserToResizeRows = False

        '初期表示以降は入力フォーム変更時に再検索実行
        initialFlg = True

        '印刷処理対象行を初期設定
        targetRow = 0

        'フォームロード時に明細部検索実行
        Try
            '初期表示
            ExecSearch()
        Catch ex As Exception
            MessageBox.Show(
                "明細部検索処理でエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "明細部検索処理でエラーが発生しました。"

        End Try

        'フォームロード時に予定数・実績数・端末完了数計処理検索実行
        Try
            '入力フォームの値を取得
            Dim seisanDate As String = Me.seisanDateTimePicker.Value.ToShortDateString
            Dim seisanCycle As String = Me.SeisanCycleComboBox.SelectedItem("ID").ToString

            '---検索処理---
            Dim Lg As FS014_02Logic = New FS014_02Logic
            Dim ds As DataSet = Lg.CreateFS014_02CountDataset(connection, seisanDate, seisanCycle, Me.TerminalIdLabel.Text, Me.KubunLabel.Text)

            If (ds.Tables(0).Rows.Count > 0) Then
                Me.C0Label.Text = ds.Tables(0).Rows(0).Field(Of Integer)("C")
                Me.C1Label.Text = ds.Tables(0).Rows(1).Field(Of Integer)("C")
            End If

        Catch ex As Exception
            MessageBox.Show(
            "検索処理でエラーが発生しました。",
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            Me.MessageLabel.Text = "検索処理でエラーが発生しました。"

        End Try

        'タイル文字表示
        setFunctionButton(Me.KubunLabel.Text)

        'フォーム全体でキー入力をキャッチできるよう設定
        Me.KeyPreview = True

        '---ヘッダーの「メニューへ」ボタンを非活性にする---
        'Me.MenuButton.Enabled = False

        '---レコード件数を更新する---
        Me.RecordCountLabel.Text = CreateCountRecords()

    End Sub

    ''' <summary>
    ''' 検索実行
    ''' </summary>
    Private Sub ExecSearch()
        '入力フォームの値を取得
        Dim seisanDate As String = Me.seisanDateTimePicker.Value.ToShortDateString
        Dim seisanCycle As String = Me.SeisanCycleComboBox.SelectedItem("ID").ToString

        Try
            Dim Lg As FS014_02Logic = New FS014_02Logic
            '---検索処理---
            '予定数・実績数・端末完了数計更新
            Dim ds As DataSet = Lg.CreateFS014_02CountDataset(connection, seisanDate, seisanCycle, Me.TerminalIdLabel.Text, Me.KubunLabel.Text)

            If (ds.Tables(0).Rows.Count > 0) Then
                Me.C0Label.Text = ds.Tables(0).Rows(0).Field(Of Integer)("C")
                Me.C1Label.Text = ds.Tables(0).Rows(1).Field(Of Integer)("C")
            End If

            '明細部更新
            FS01402Ds = Lg.CreateFS014_02Dataset(connection, seisanDate, seisanCycle, Me.KubunLabel.Text)

            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = FS01402Ds.Tables("FS014_02Dt")

            Me.DataGridView1.CurrentCell = Nothing
            '未完了リスト印刷済の場合、背景色を変える
            'あわせて、印刷処理対象行を得る
            'Dim targetRowNow As Integer = targetRow
            Dim targetRowNow As Integer = FS01402Ds.Tables("FS014_02Dt").Rows.Count + 1
            Dim rowCount As Integer = 0
            Dim firstRow As Boolean = True '先頭行

            For Each row As DataRow In FS01402Ds.Tables("FS014_02Dt").Rows

                If row("ita_atsu") <> 16 Then
                    '板厚が16以外の場合、セルの背景色を変更する
                    Me.DataGridView1(2, rowCount).Style.BackColor = Color.LightBlue
                End If

                rowCount = rowCount + 1


            Next

            '---レコード件数を更新する---
            Me.RecordCountLabel.Text = CreateCountRecords()

            Me.FocusMe()

            If rowCount > 0 Then
                '先頭行のチェックボックスにチェックをする
                Me.DataGridView1(0, 0).Value = True
            End If
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    ''' <summary>
    ''' 印刷実行
    ''' </summary>
    Private Sub ExecPrint()
        Dim start2 As DateTime = Now
        Dim start5 As DateTime = Now
        Dim start7 As DateTime = Now

        'メッセージ域をクリアする
        Me.MessageLabel.Text = ""

        If targetRow < 0 Then
            'MessageBox.Show("印刷対象がありません。",
            '                "情報",
            '                MessageBoxButtons.OK,
            '                MessageBoxIcon.Information)

            ''メッセージを画面に出力する
            'Me.MessageLabel.Text = String.Format("印刷対象がありません。")
            Exit Sub
        End If
        'targetRowの上限を確認する
        If targetRow >= FS01402Ds.Tables("FS014_02Dt").Rows.Count Then
            Exit Sub
        End If

        Dim Lg As FS014_02Logic = New FS014_02Logic
        Dim Mc As MessageCommon = New MessageCommon


        '処理対象のオーダーNoを取得
        '入力フォームから値を受ける
        Dim Inputs = From en In FS01402Ds.Tables("FS014_02Dt").AsEnumerable()
                     Select en
        '処理対象のオーダーNoを取得
        Dim orderNo = Inputs.ElementAt(targetRow)("order_no").ToString()

        '---FL003出力処理---
        Dim FL003rpt As FL003 = New FL003
        Dim reprintCheck As Int32 = 0

        '画面の明細部に複数のオーダーNoが表示されていることを想定。
        '実行ボタンを押下する毎に、明細の行の先頭から１つずつ処理を行う

        '区分1～10の場合
        If ((Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F1))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F2))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F3))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F4))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F5))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F6))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F7))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F8))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F9))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F10)))) Then

            '---FL003出力処理---
            '帳票データの取得
            Try
                'データ取得
                Dim FL003Ds = Lg.CreateFL003Dataset(connection, orderNo, connectionInfoForCamDB, reprintCheck, marunakaCSVPath1, marunakaCSVPath2)

                '出力対象が0件の場合、印刷処理を止める
                If (FL003Ds.Tables("FL003Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    FL003rpt.SetDataSource(FL003Ds)
                    '出力先プリンタ名を指定
                    FL003rpt.PrintOptions.PrinterName = LabelPrinterName3

                    Dim span As TimeSpan = Now - start2
                    LogCommon.LogDebug(String.Format("[FS014] 「Private Sub ExecPrint()開始　＞　プリントアウト実行　直前まで」 は{0}秒です。", span.TotalSeconds))

                    start7 = Now
                    'クリスタルレポートをプリンタに出力する
                    FL003rpt.PrintToPrinter(1, False, 0, 0)

                    Dim span4 As TimeSpan = Now - start7
                    LogCommon.LogDebug(String.Format("[FS014] 「プリントアウト処理（バッファーへの送信処理）」 は{0}秒です。", span4.TotalSeconds))

                    start5 = Now

                    '完了文言を設定
                    '                completeMessage = "加工ラベル"
                Else
                    MessageBox.Show(
                        "FL003の帳票出力でエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "FL003の帳票出力でエラーが発生しました。"
                    targetRow = targetRow + 1
                    FL003rpt.Close()
                    FL003rpt.Dispose()
                    GC.Collect()
                    Try
                        LogCommon.LogError("FL003の帳票出力でエラーが発生しました。対象データがゼロ件です。(オーダー番号" + orderNo + ")",
                                       New Exception(),
                                       Me.[GetType]().Name)
                    Catch ex As Exception
                    End Try

                    Exit Sub
                End If

                Dim start10 As DateTime = Now
                '図面起動処理
                zumenKidoshori(Lg, orderNo)
                Dim span10 As TimeSpan = Now - start10
                LogCommon.LogDebug(String.Format("[FS014] 「・内訳　図面起動処理zumenKidoshori(Lg, orderNo)所要時間」 は{0}秒です。", span10.TotalSeconds))

                Dim start11 As DateTime = Now
                '更新処理
                'FC002_オーダー状況ステータス変更クラスを呼び出す
                Dim fc002 As FC002 = New FC002
                '--FPIの更新、およびASの更新
                Dim result = fc002.UpdateStatus(connection, Me.TerminalIdLabel.Text, orderNo, "42", "42", 0, True)
                If Not (result.Equals("ZC00001")) Then
                    Throw New Exception("FL003_部材個割加工指示ラベル印刷の更新処理でエラーが発生しました。" & ":" & Mc.Messages(result))
                End If
                Dim span11 As TimeSpan = Now - start11
                LogCommon.LogDebug(String.Format("[FS014] 「・内訳　更新処理 所要時間」 は{0}秒です。", span11.TotalSeconds))

                Dim start12 As DateTime = Now
                '処理済み行番号を更新する
                targetRow = targetRow + 1

                FL003rpt.Close()
                FL003rpt.Dispose()
                GC.Collect()

                Dim span12 As TimeSpan = Now - start12
                LogCommon.LogDebug(String.Format("[FS014] 「・内訳　処理済み行番号を更新する 所要時間」 は{0}秒です。", span12.TotalSeconds))

                Dim start13 As DateTime = Now
                '先頭行のチェックボックスにチェックをする
                Me.DataGridView1(0, 0).Value = True

                Dim span13 As TimeSpan = Now - start13
                LogCommon.LogDebug(String.Format("[FS014] 「・内訳　先頭行のチェックボックスにチェックをする 所要時間」 は{0}秒です。", span13.TotalSeconds))

            Catch ex As Exception
                'エラーが発生した為、イベント処理を中断する
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL003_部材個割加工指示ラベル"),
                               ex,
                               Me.[GetType]().Name)
                Throw ex
            End Try

        End If

        Dim span3 As TimeSpan = Now - start5
        LogCommon.LogDebug(String.Format("[FS014] 「プリントアウト処理後　＞　Private Sub ExecPrint()終了まで」 は{0}秒です。", span3.TotalSeconds))

    End Sub

    ''' <summary>
    ''' 図面起動処理
    ''' </summary>
    Private Sub zumenKidoshori(Lg As FS014_02Logic, orderNo As String)

        'ログイン時の工程でm_kouteiを参照してfs014_draw_flagを得る
        Dim drawFlag As Integer
        Dim tmpCursor As Cursor
        tmpCursor = Cursor.Current

        drawFlag = Lg.CreateFS014_02drawflag(connection, Me.KouteiIdLabel.Text)
        If drawFlag = 1 Then
            '処理を続行する
            'CAD図面番号
            Dim zumenNo As String
            'パス(settings_value)
            Dim pathName As String
            'm_settingsのid
            Dim wkId As Integer
            '部材図STパス/部材図EKパスに所定のPDFファイルがあったか
            Dim blCadzumen As Boolean
            zumenNo = Lg.CreateFS014_02zumenNo(connection, orderNo)
            If (Strings.Len(zumenNo) > 5 And Strings.Right(zumenNo, 6) = "000000") Then
                '<標準品>
                'app.config(【部材図STパス】)
                wkId = 5
                pathName = ZumenPDFPathST
            Else
                '<特注品>
                'app.config (【部材図EKパス】)
                wkId = 6
                pathName = ZumenPDFPathEK
            End If
            blCadzumen = False
            Dim cadZumenfl As String
            cadZumenfl = Dir(Path.Combine(pathName, zumenNo & "*.pdf"))

            Cursor.Current = Cursors.WaitCursor
            'Dir エラー対応
            'Do While cadZumenfl <> ""
            '    blCadzumen = True
            '    viewPdf(Path.Combine(pathName, cadZumenfl))
            '    cadZumenfl = Dir()
            'Loop
            If cadZumenfl <> "" Then
                blCadzumen = True
                viewPdf(Path.Combine(pathName, cadZumenfl))
            End If
            Cursor.Current = tmpCursor

            If Not blCadzumen Then
                'app.config【部材図DEFパス】
                wkId = 7
                'pathName = ZumenPDFPathDEF

                'cadZumenfl = Dir(Path.Combine(pathName, zumenNo & "*.pdf"))

                Cursor.Current = Cursors.WaitCursor
                viewPdf(ZumenPDFPathDEF)
                'Do While cadZumenfl <> ""
                '    viewPdf(Path.Combine(pathName, cadZumenfl))
                '    cadZumenfl = Dir()
                'Loop
                Cursor.Current = tmpCursor

            End If
            'app.config指定秒数を待機する
            Cursor.Current = Cursors.WaitCursor
            System.Threading.Thread.Sleep(ZumenWait)
            Cursor.Current = tmpCursor
            'FPIメニューをアクティブにする
            ForceActiveWindow()

        End If
    End Sub

    ''' <summary>
    ''' pdfファイルを開く
    ''' </summary>
    Private Sub viewPdf(pdfFlname As String)
        Dim oProcInfo As New ProcessStartInfo
        Dim oProc As New Process

        With oProcInfo
            .FileName = pdfFlname
            .CreateNoWindow = False
            .WindowStyle = ProcessWindowStyle.Normal
        End With
        oProc.StartInfo = oProcInfo
        If oProc.Start() = True Then
            '処理後、プログラムからプロセスを終了させる場合にはKill
            'oProc.Kill()
            'ユーザがAcrobat Reader等を終了させるまで待つ場合は、WaitForExit
            'oProc.WaitForExit()
        Else
            MessageBox.Show(
                        "FL003 CAD図面番号で始まるpdfファイルを開く際にエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End If

    End Sub
    ''' <summary>
    ''' DateTimePicker_変更時（イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub seisanDateTimePicker_TextChanged(sender As Object, e As EventArgs) Handles seisanDateTimePicker.TextChanged
        '初期表示以降は検索を実行
        If (initialFlg) Then
            '検索実行
            Try
                Dim tmpCursor As Cursor
                tmpCursor = Cursor.Current
                Cursor.Current = Cursors.WaitCursor

                ResultCheckBox.Checked = False
                ExecSearch()

                Cursor.Current = tmpCursor

            Catch ex As Exception
                MessageBox.Show(
                    "検索処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "検索処理でエラーが発生しました。"

            End Try
        End If
    End Sub

    ''' <summary>
    ''' サイクル_変更時（イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub SeisanCycleComboBox_TextChanged(sender As Object, e As EventArgs) Handles SeisanCycleComboBox.TextChanged
        '初期表示以降は検索を実行
        If (initialFlg) Then
            '検索実行
            Try

                Dim tmpCursor As Cursor
                tmpCursor = Cursor.Current
                Cursor.Current = Cursors.WaitCursor

                ResultCheckBox.Checked = False
                ExecSearch()

                Cursor.Current = tmpCursor

            Catch ex As Exception
                MessageBox.Show(
                "検索処理でエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "検索処理でエラーが発生しました。"

            End Try
        End If
    End Sub

    ''' <summary>
    ''' プリプロセスにおける処理をカスタマイズ
    ''' </summary>
    ''' <param name="keyData"></param>
    ''' <returns></returns>
    Protected Overrides Function ProcessDialogKey(ByVal keyData As Keys) As Boolean
        Select Case keyData
            Case Keys.Enter
                'エンターキー押下時のみ、プリプロセスと異なり、特定の処理をさせる
                Try
                    '印刷可能か否かを調べる
                    If Not printCntFlg Then
                        Return True
                    End If
                    printCntFlg = False

                    Dim tmpCursor As Cursor
                    tmpCursor = Cursor.Current
                    Cursor.Current = Cursors.WaitCursor

                    Dim prtLoop As Boolean = True

                    Do While prtLoop
                        prtLoop = False
                        If targetRow < Me.DataGridView1.RowCount Then
                            For i As Integer = targetRow To Me.DataGridView1.RowCount - 1
                                '印刷チェックボックスON
                                If Me.DataGridView1(0, i).Value Then
                                    '印刷可
                                    prtLoop = True
                                    targetRow = i
                                    Exit For
                                End If
                            Next i
                        End If
                        If prtLoop Then
                            ' DataGridViewの行数文チェックボックスのチェックを行う
                            '印刷実行
                            ExecPrint()
                        End If
                    Loop
                    targetRow = 0

                    Cursor.Current = tmpCursor
                    Try
                        '再表示実行
                        ExecSearch()
                    Catch ex As Exception
                        MessageBox.Show(
                    "印刷後の再表示でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = "印刷後の再表示でエラーが発生しました。"
                    End Try
                Catch ex As Exception
                    MessageBox.Show(
                        "印刷処理でエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "印刷処理でエラーが発生しました。"
                End Try
                printCntFlg = True
            Case Else
                'プリプロセス通りの動作を継続させる
                Return MyBase.ProcessDialogKey(keyData)
        End Select
        Return True
    End Function

    ''' <summary>
    ''' フォーム内でキーが押された場合の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS014_02Form_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown

        Select Case e.KeyCode
            Case Keys.F5
                MetroTile5.PerformClick()
            Case Keys.F6
                MetroTile6.PerformClick()
        End Select
    End Sub

    ''' <summary>
    ''' タイルボタン設定
    ''' </summary>
    ''' <param name="kubun">区分</param>
    Private Sub setFunctionButton(ByVal kubun As String)

        'Me.F1Button.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1) + "(F1)"
        Me.MetroTile1.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F1)
        Me.MetroTile2.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F2)
        Me.MetroTile3.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F3)
        Me.MetroTile4.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F4)
        Me.MetroTile5.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F5)
        Me.MetroTile6.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F6)
        Me.MetroTile7.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F7)
        Me.MetroTile8.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F8)
        Me.MetroTile9.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F9)
        Me.MetroTile10.Text = ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F10)

        Me.MetroTile1.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile2.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile3.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile4.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile5.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile6.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile7.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile8.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile9.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile10.Style = MetroFramework.MetroColorStyle.Default

        Select Case kubun
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F1)
                'Me.F1Button.Text = kubun + "(F1)" + Environment.NewLine + "実績"
                Me.MetroTile1.Text = kubun
                Me.MetroTile1.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F2)
                Me.MetroTile2.Text = kubun
                Me.MetroTile2.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F3)
                Me.MetroTile3.Text = kubun
                Me.MetroTile3.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F4)
                Me.MetroTile4.Text = kubun
                Me.MetroTile4.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F5)
                Me.MetroTile5.Text = kubun
                Me.MetroTile5.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F6)
                Me.MetroTile6.Text = kubun
                Me.MetroTile6.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F7)
                Me.MetroTile7.Text = kubun
                Me.MetroTile7.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F8)
                Me.MetroTile8.Text = kubun
                Me.MetroTile8.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F9)
                Me.MetroTile9.Text = kubun
                Me.MetroTile9.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F10)
                Me.MetroTile10.Text = kubun
                Me.MetroTile10.Style = MetroFramework.MetroColorStyle.Purple
        End Select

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
    ''' 画面を終了時直前イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS014_02Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed

        'MsgBox(Me.Owner.Name)
        If (info.nextWindowFlg) Then
            '画面呼び出し有りの場合は、上書きを避け設定しない
        Else
            '画面呼び出し無しの場合
            '画面遷移用情報に【画面を閉じた時点の】値を設定する
            SetReturnInfo(False, "00", EnumCommon.FS014KUBUN.F0)
        End If

        '【App.Config】からのコネクションを閉じる
        connection.Dispose()
        connectionInfoForCamDB.Dispose()

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' FS002_01への画面遷移用情報の生成
    ''' </summary>
    ''' <param name="nextWindowFlg">FS002_02,03の画面を呼び出す場合はTrue、01に戻る場合はFalse</param>
    ''' <param name="nextWindowType">FS002_02又は03の画面を呼び出す場合に"02"or"03"を設定</param>
    ''' <param name="nextWindowKubun">FS002_02又は03の画面を呼び出す場合に「EnumCommon.FS002KUBUN」を設定</param>
    Public Sub SetReturnInfo(ByVal nextWindowFlg As Boolean, ByVal nextWindowType As String, ByVal nextWindowKubun As EnumCommon.FS002KUBUN)
        '画面入力フォームに関する情報
        info.seisanDate = Me.seisanDateTimePicker.Value
        info.seisanCycle = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
        '画面遷移に関する情報
        info.nextWindowFlg = nextWindowFlg
        info.nextWindowType = nextWindowType
        info.nextWindowKubun = nextWindowKubun
    End Sub


    ''' <summary>
    ''' FS002_01へ画面遷移用情報の引き渡し
    ''' </summary>
    ''' <returns></returns>
    Public Function GetReturnInfo() As FS014Info
        Return info
    End Function


    ''' <summary>
    ''' レコード件数文字列を返す
    ''' </summary>
    ''' <returns></returns>
    Private Function CreateCountRecords() As String
        Dim str As String = "(全{0}件)"
        If Not (FS01402Ds.Tables("FS014_02Dt") Is Nothing) Then
            If Not (FS01402Ds.Tables("FS014_02Dt").Rows.Count = 0) Then
                str = String.Format(str, FS01402Ds.Tables("FS014_02Dt").Rows.Count)
                Return str
            End If
        End If
        str = String.Format(str, 0)
        Return str
    End Function

    ''' <summary>
    ''' Tile1ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile1_Click(sender As Object, e As EventArgs) Handles MetroTile1.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F1)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile2ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile2_Click(sender As Object, e As EventArgs) Handles MetroTile2.Click
        '実績無し
        '01を経由してFS014_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F2)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile3ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile3_Click(sender As Object, e As EventArgs) Handles MetroTile3.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F3)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile4ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile4_Click(sender As Object, e As EventArgs) Handles MetroTile4.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F4)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile5ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile5_Click(sender As Object, e As EventArgs) Handles MetroTile5.Click
        '実績無し
        '01を経由してFS014_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F5)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile6ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile6_Click(sender As Object, e As EventArgs) Handles MetroTile6.Click
        '実績無し
        '01を経由してFS014_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F6)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile7ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile7_Click(sender As Object, e As EventArgs) Handles MetroTile7.Click
        '実績無し
        '01を経由してFS014_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F7)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile8ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile8_Click(sender As Object, e As EventArgs) Handles MetroTile8.Click
        '実績無し
        '01を経由してFS014_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F8)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile9ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile9_Click(sender As Object, e As EventArgs) Handles MetroTile9.Click
        '実績無し
        '01を経由してFS014_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F9)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile10ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile10_Click(sender As Object, e As EventArgs) Handles MetroTile10.Click
        '実績無し
        '01を経由してFS014_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS014KUBUN.F10)
        Me.Close()
    End Sub


    ''' <summary>
    ''' 「実行ボタン」押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ExecuteButton_Click(sender As Object, e As EventArgs) Handles ExecuteButton.Click
        Dim start As DateTime = Now
        Dim start4 As DateTime = Now
        Dim start6 As DateTime = Now
        Try
            '印刷可能か否かを調べる
            If Not printCntFlg Then
                Exit Sub
            End If
            printCntFlg = False

            Dim tmpCursor As Cursor
            tmpCursor = Cursor.Current
            Cursor.Current = Cursors.WaitCursor

            Dim prtLoop As Boolean = True
            Do While prtLoop
                prtLoop = False
                If targetRow < Me.DataGridView1.RowCount Then
                    For i As Integer = targetRow To Me.DataGridView1.RowCount - 1
                        '印刷チェックボックスON
                        If Me.DataGridView1(0, i).Value Then
                            '印刷可
                            prtLoop = True
                            targetRow = i
                            Exit For
                        End If
                    Next i
                End If
                If prtLoop Then
                    ' DataGridViewの行数文チェックボックスのチェックを行う
                    '印刷実行
                    Dim span2 As TimeSpan = Now - start4
                    LogCommon.LogDebug(String.Format("[FS014] 「ExecuteButton_Click開始（印刷ボタン押下）　＞　Private Sub ExecPrint()開始前まで」 は{0}秒です。", span2.TotalSeconds))

                    ExecPrint()
                    start6 = Now
                End If
            Loop
            targetRow = 0

            Cursor.Current = tmpCursor
            Try
                '再表示実行
                ExecSearch()
            Catch ex As Exception
                MessageBox.Show(
                    "印刷後の再表示でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "印刷後の再表示でエラーが発生しました。"
            End Try
        Catch ex As Exception
            MessageBox.Show(
                "印刷処理でエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "印刷処理でエラーが発生しました。"
        End Try
        printCntFlg = True

        Dim span4 As TimeSpan = Now - start6
        LogCommon.LogDebug(String.Format("[FS014] 「Private Sub ExecPrint()終了　＞　ExecuteButton_Click終了まで」　は{0}秒です。", span4.TotalSeconds))

        Dim span As TimeSpan = Now - start
        LogCommon.LogDebug(String.Format("[FS014] 「全処理時間：印刷ボタン押下　＞　ExecuteButton_Click終了（最終終了）まで」　は{0}秒です。", span.TotalSeconds))



    End Sub

    ''' <summary>
    ''' 明細表示部キーダウン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        If e.KeyCode = Keys.Enter Then

            Try
                '印刷可能か否かを調べる
                If Not printCntFlg Then
                    Exit Sub
                End If
                printCntFlg = False

                Dim tmpCursor As Cursor
                tmpCursor = Cursor.Current
                Cursor.Current = Cursors.WaitCursor

                Dim prtLoop As Boolean = True
                Do While prtLoop
                    prtLoop = False
                    If targetRow < Me.DataGridView1.RowCount Then
                        For i As Integer = targetRow To Me.DataGridView1.RowCount - 1
                            '印刷チェックボックスON
                            If Me.DataGridView1(0, i).Value Then
                                '印刷可
                                prtLoop = True
                                targetRow = i
                                Exit For
                            End If
                        Next i
                    End If
                    If prtLoop Then
                        ' DataGridViewの行数文チェックボックスのチェックを行う
                        '印刷実行
                        ExecPrint()
                    End If
                Loop
                targetRow = 0

                Cursor.Current = tmpCursor
                Try
                    '再表示実行
                    ExecSearch()
                Catch ex As Exception
                    MessageBox.Show(
                    "印刷後の再表示でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = "印刷後の再表示でエラーが発生しました。"
                End Try
            Catch ex As Exception
                MessageBox.Show(
                    "印刷処理でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "印刷処理でエラーが発生しました。"
            End Try
            e.Handled = True
            printCntFlg = True

        End If

    End Sub

    ''' <summary>
    ''' 明細表示部選択行変更時イベント処理
    ''' 選択できなくすることで背景色が変わるのを防ぐ
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If (initialFlg) Then
            DataGridView1.ClearSelection()
        End If
    End Sub

    ''' <summary>
    ''' 実績画面へボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub JissekiButton_Click(sender As Object, e As EventArgs) Handles JissekiButton.Click
        Select Case Me.KubunLabel.Text
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F1)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F1)
                Me.Close()
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F2)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F2)
                Me.Close()
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F3)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F3)
                Me.Close()
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F4)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F4)
                Me.Close()
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F5)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F5)
                Me.Close()
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F6)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F6)
                Me.Close()
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F7)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F7)
                Me.Close()
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F8)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F8)
                Me.Close()
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F9)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F9)
                Me.Close()
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F10)
                '01を経由してFS014_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS014KUBUN.F10)
                Me.Close()
        End Select

    End Sub

#Region "[全選択]チェックボックス 押下"
    Private Sub ResultCheckBox_Click(sender As Object, e As EventArgs) Handles ResultCheckBox.Click

        Dim Lg As FS014_02Logic = New FS014_02Logic
        Dim firstRow As Boolean = True '先頭行

        If ResultCheckBox.Checked Then
            ' DataGridViewの行数文チェックボックスのチェックを行う
            For i As Integer = 0 To Me.DataGridView1.RowCount - 1
                Me.DataGridView1(0, i).Value = True
            Next
        Else
            ' 画面ロード時のチェック状態に戻す
            For i As Integer = 0 To Me.DataGridView1.RowCount - 1
                If i = 0 Then
                    Me.DataGridView1(0, i).Value = True
                Else
                    Me.DataGridView1(0, i).Value = False
                End If
            Next

        End If

    End Sub


#End Region


    ''' <summary>
    ''' 「メニューへ戻る」ボタン押下時処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MenuButton_Click(sender As Object, e As EventArgs) Handles MenuButton.Click

        MyOwner.backMenuFlg = True

    End Sub

    ''' <summary>
    ''' 「区分ごとの予定実績」ボタン押下時処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub YoteiJissekiButton_Click(sender As Object, e As EventArgs) Handles YoteiJissekiButton.Click
        SetReturnInfo(True, "00", EnumCommon.FS014KUBUN.F0)
        Me.Close()
    End Sub

    Declare Auto Function GetForegroundWindow Lib "user32.dll" () As IntPtr
    Declare Auto Function GetWindowThreadProcessId Lib "user32.dll" (hWnd As IntPtr, lpdwProcessId As Int32) As IntPtr
    Declare Auto Function AttachThreadInput Lib "user32.dll" (idAttach As Int32, idAttachTo As Int32, fAttach As Boolean) As Boolean
    Declare Auto Function SetForegroundWindow Lib "user32.dll" (hWnd As IntPtr) As Boolean
    Declare Auto Function SetWindowPos Lib "user32.dll" (hWnd As IntPtr, hWndInsertAfter As Integer, x As Integer, y As Integer, cx As Integer, cy As Integer, uFlags As Integer) As Boolean
    Declare Auto Function BringWindowToTop Lib "user32.dll" (hWnd As IntPtr) As Boolean
    Declare Auto Function SetFocus Lib "user32.dll" (hWnd As IntPtr) As IntPtr
    Declare Auto Function ShowWindowAsync Lib "user32.dll" (hWnd As IntPtr, nCmdShow As Integer) As Boolean

    <DllImport("user32.dll", EntryPoint:="SystemParametersInfo", SetLastError:=True)>
    Private Shared Function SystemParametersInfoGet(action As UInteger, param As UInteger, ByRef vparam As UInteger, init As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("user32.dll", EntryPoint:="SystemParametersInfo", SetLastError:=True)>
    Private Shared Function SystemParametersInfoSet(action As UInteger, param As UInteger, vparam As UInteger, init As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    Private Const SWP_NOSIZE As Integer = &H1
    Private Const SWP_NOMOVE As Integer = &H2
    Private Const SWP_SHOWWINDOW As Integer = &H40
    Private Const SWP_ASYNCWINDOWPOS As Integer = &H4000
    Private Const HWND_TOP As Integer = 0
    Private Const SW_SHOW As Integer = 5
    Private Const SPI_GETFOREGROUNDLOCKTIMEOUT As UInteger = &H2000
    Private Const SPI_SETFOREGROUNDLOCKTIMEOUT As UInteger = &H2001
    Private Const HWND_TOPMOST As Integer = -1
    Private Const HWND_NOTOPMOST As Integer = -2

    ''' <summary>
    ''' Windowフォームアクティブ化処理
    ''' </summary>
    Private Sub ForceActiveWindow()
        If FormActivateBat Then
            '実行しているファイルのパス を取得する。ファイル名は固定
            Dim executionAsm As Reflection.Assembly = Reflection.Assembly.GetExecutingAssembly
            Dim executingPath As String = IO.Path.GetDirectoryName(New Uri(executionAsm.CodeBase).LocalPath)
            'バッチファイルを実行する。終了を待たない
            Shell(executingPath & "\ActivateMe.bat """ & Me.Text & """", AppWinStyle.Hide)
        Else
            AppActivate(Me.Text) 'Me.Activate()ではなく、batchに合わせた
            'フォアグラウンドウィンドウを作成したスレッドのIDを取得
            Dim forePid As Int32 = GetWindowThreadProcessId(GetForegroundWindow(), IntPtr.Zero.ToInt32)
            '目的のウィンドウを作成したスレッドのIDを取得
            Dim targetPid As Int32 = GetWindowThreadProcessId(Me.Handle, 0&)
            If forePid = targetPid Then Exit Sub
            Dim timeout As UInteger = 200000
            'ForegroundLockTimeoutの現在の設定を取得
            SystemParametersInfoGet(SPI_GETFOREGROUNDLOCKTIMEOUT, 0, timeout, 0)
            'ForegroundLockTimeoutの値を0にする
            SystemParametersInfoSet(SPI_SETFOREGROUNDLOCKTIMEOUT, 0, 0, 0)
            '入力処理機構にアタッチする
            AttachThreadInput(targetPid, forePid, True)
            'ウィンドウをフォアグラウンドに持ってくる
            SetForegroundWindow(Me.Handle)
            SetWindowPos(Me.Handle, HWND_TOP, 0, 0, 0, 0, SWP_NOMOVE Or SWP_NOSIZE Or SWP_SHOWWINDOW Or SWP_ASYNCWINDOWPOS)
            BringWindowToTop(Me.Handle)
            ShowWindowAsync(Me.Handle, SW_SHOW)
            SetFocus(Me.Handle)
            'ForegroundLockTimeoutの値を元に戻す
            SystemParametersInfoSet(SPI_SETFOREGROUNDLOCKTIMEOUT, 0, timeout, 0)
            'デタッチ
            AttachThreadInput(targetPid, forePid, False)
        End If
    End Sub
End Class