Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports TJMDesign.Fpi.FpiInquiry

Public Class FS023_02Form
#Region "固定値、クラス内ローカル関数"

    '固定値
    Dim connection As New SqlClient.SqlConnection

    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "オーダー番号,品目番号,品目名,図面番号,,,,Y,数量,ゲート番号,,,,状況コード"

    '複数のメソッドで同じDataSetを使用する
    Dim FS02302Ds As DataSet = New DataSet("FS023_02Ds")

    'ヘッダ項目用データセット
    Dim HeaderDs As DataSet = New DataSet

    'FS004受注残検索画面
    Dim fs004 As FS004_01Form

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS023_02Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS023_02"
        '画面名の設定
        Me.Text = "出荷積込チェック(詳細)"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '---各Label枠の設定---
        Me.HaishaNoLabel.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.None
        Me.ShukkasakiLabel.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.None
        Me.ShukkabiLabel.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.None
        Me.TsumiGyosuLabel.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.None
        Me.SoGyosuLabel.BorderStyle = MetroFramework.Forms.MetroFormBorderStyle.None

        'メニューボタンは非表示
        Me.MenuButton.Visible = False

        '---オーダーNoテキストボックスの設定---
        Me.OrderNoTextBox.Visible = False
        Me.OrderNoTextBox.ImeMode = ImeMode.Disable
        Me.OrderNoTextBoxPre.ImeMode = ImeMode.Disable

        Dim Lg As FS023_02Logic = New FS023_02Logic
        '---画面初期表示---
        Try
            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor
            '---ヘッダ検索処理---
            HeaderDs = Lg.CreateFS023_02HeaderDataset(connection, Me.HaishaNoLabel.Text)

            '---明細検索処理---
            FS02302Ds = Lg.CreateFS023_02MeisaiDataset(connection, Me.HaishaNoLabel.Text)

        Catch ex As Exception
            MessageBox.Show("検索時にエラーが発生しました。検索処理を中断します。",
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
        Dim dataNotFound As Boolean = False
        If 1 <= HeaderDs.Tables(0).Rows.Count Then
            Me.HaishaNoLabel.Text = HeaderDs.Tables(0).Rows(0).Field(Of String)("haisha_no")
            Me.ShukkasakiLabel.Text = HeaderDs.Tables(0).Rows(0).Field(Of String)("shukkasaki_name")
            Me.ShukkabiLabel.Text = HeaderDs.Tables(0).Rows(0).Field(Of String)("shukka_date2")
            HeaderDs.Tables(0).DefaultView.RowFilter = "tsumikomi_kanryo_flag = 1"
            Me.TsumiGyosuLabel.Text = HeaderDs.Tables(0).DefaultView.Count.ToString("#,0")
            Me.SoGyosuLabel.Text = HeaderDs.Tables(0).Rows.Count.ToString("#,0")
        Else
            Me.ShukkasakiLabel.Text = String.Empty
            Me.ShukkabiLabel.Text = String.Empty
            Me.TsumiGyosuLabel.Text = HeaderDs.Tables(0).DefaultView.Count.ToString("#,0")
            Me.SoGyosuLabel.Text = HeaderDs.Tables(0).Rows.Count.ToString("#,0")
            dataNotFound = True
        End If

        '---DataGridViewの設定を変更---
        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
        For i = 0 To Me.DataGridView1.Columns.Count - 1
            Me.DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i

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
        Me.DataGridView1.AllowUserToResizeColumns = True
        '行の幅の変更不可
        Me.DataGridView1.AllowUserToResizeRows = False

        '結果をDataGridViewに設定
        Me.DataGridView1.DataSource = FS02302Ds.Tables("FS023_02Dt")

        '非表示列の設定
        DataGridView1.Columns("HaishanoDataGridViewTextBoxColumn").Visible = False
        DataGridView1.Columns("HaishagyonoDataGridViewTextBoxColumn").Visible = False
        DataGridView1.Columns("ShukkasakinameDataGridViewTextBoxColumn").Visible = False
        DataGridView1.Columns("ShukkadateDataGridViewTextBoxColumn").Visible = False
        DataGridView1.Columns("TsumikomikanryoflagDataGridViewTextBoxColumn").Visible = False
        DataGridView1.Columns("LabelmaisuflagDataGridViewTextBoxColumn").Visible = False
        DataGridView1.Columns("YDataGridViewTextBoxColumn").Visible = False
        'セルの罫線
        Me.DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        Me.DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        Me.DataGridView1.GridColor = Color.Silver

        If dataNotFound Then
            MessageBox.Show("明細データが存在しない配車です",
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)
        End If

        'オーダーNoにフォーカスを設定する
        Me.OrderNoTextBoxPre.Focus()

        '品名と図面番号が見切れてしまう場合があるので列幅を再設定する
        Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        Me.DataGridView1.Columns("ItemnameDataGridViewTextBoxColumn").Width = Me.DataGridView1.Columns("ItemnameDataGridViewTextBoxColumn").Width + 300
        Me.DataGridView1.Columns("SunpoushiyouDataGridViewTextBoxColumn").Width = Me.DataGridView1.Columns("SunpoushiyouDataGridViewTextBoxColumn").Width + 300
        Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells

    End Sub

    ''' <summary>
    ''' オーダーNoの入力時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub OrderNoTextBoxPre_TextChanged(sender As Object, e As EventArgs) Handles OrderNoTextBoxPre.TextChanged
        OrderNoTextBox.Text = OrderNoTextBoxPre.Text.Trim()
    End Sub

    ''' <summary>
    ''' オーダーNoテキストボックスENTER時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub OrderNoTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles OrderNoTextBox.KeyPress
        If (e.KeyChar = Chr(13)) Then
            'エンターキー押下時、積込完了フラグを更新する
            InputOrderNo(Me.OrderNoTextBox.Text)
            '非表示のオーダーNoをクリア&フォーカスを移動する
            Me.OrderNoTextBoxPre.Text = String.Empty
            'Me.OrderNoTextBox.Text = String.Empty
            Me.OrderNoTextBoxPre.Focus()
        End If
    End Sub

    ''' <summary>
    ''' オーダーNoテキストボックステキストチェンジ処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub OrderNoTextBox_TextChanged(sender As Object, e As EventArgs) Handles OrderNoTextBox.TextChanged
        If Me.OrderNoTextBox.Text.Length = 10 Then
            '積込完了フラグを更新する
            InputOrderNo(Me.OrderNoTextBox.Text)
            '非表示のオーダーNoをクリア&フォーカスを移動する
            Me.OrderNoTextBoxPre.Text = String.Empty
            'Me.OrderNoTextBox.Text = String.Empty
            Me.OrderNoTextBoxPre.Focus()
        End If
    End Sub

    ''' <summary>
    ''' 一覧.オーダー番号リンククリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex < 0 Then Exit Sub
        Dim dgv As DataGridView = CType(sender, DataGridView)
        If dgv.Columns(e.ColumnIndex).Name = "OrdernoDataGridViewTextBoxColumn" Then
            If fs004 IsNot Nothing Then
                '既に受注残検索(FS004)が開かれている場合、一旦閉じる
                fs004.Close()
                fs004 = Nothing
            End If
            '遷移先にログイン情報を引き渡し
            fs004 = New FS004_01Form
            fs004.TerminalIdLabel.Text = Me.TerminalIdLabel.Text
            fs004.KouteiIdLabel.Text = Me.KouteiIdLabel.Text
            fs004.AuthorityCodeLabel.Text = Me.AuthorityCodeLabel.Text
            fs004.ListPrinterNameLabel.Text = Me.ListPrinterNameLabel.Text
            fs004.LabelPrinterNameLabel1.Text = Me.LabelPrinterNameLabel1.Text
            fs004.LabelPrinterNameLabel2.Text = Me.LabelPrinterNameLabel2.Text
            fs004.LabelPrinterNameLabel3.Text = Me.LabelPrinterNameLabel3.Text
            fs004.LabelPrinterNameLabel4.Text = Me.LabelPrinterNameLabel4.Text
            fs004.LabelPrinterNameLabel5.Text = Me.LabelPrinterNameLabel5.Text
            '受注残検索(FS004)に受注番号を引き渡す
            fs004.Referrer = "FS023"
            fs004.salesOrderNo = Strings.Left(dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value.ToString(), 6)
            '受注残検索(FS004)を表示
            fs004.Show()
        End If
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
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS023_02Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        '受注残検索画面を閉じる
        If fs004 IsNot Nothing Then
            fs004.Close()
        End If
        '【App.Config】からのコネクションを閉じる
        connection.Dispose()
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' オーダーNo入力処理
    '''   読み込んだオーダーNoの積込完了フラグ(t_tsumikomi_meisai.tsumikomi_kanryo_flag)を１に更新する
    ''' </summary>
    Private Sub InputOrderNo(ByVal orderNo As String)

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor
        'メッセージをクリアする
        Me.MessageLabel.Text = String.Empty

        Dim Lg As FS023_02Logic = New FS023_02Logic

        '読み込み済みオーダーチェック
        If 0 < Lg.GetLoadedOrderCount(connection, Me.HaishaNoLabel.Text, orderNo) Then
            Cursor.Current = Cursors.Default
            MessageBox.Show("既に読み込んだオーダーです", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.MessageLabel.Text = "既に読み込んだオーダーです"
            Exit Sub
        End If

        '入力のオーダーNoが一覧に存在するか？
        Dim findFlg As Boolean = False
        Dim haishaNo As String = String.Empty
        Dim haishaGyoNo As String = String.Empty
        Dim orderQty As Long = 0
        Dim labelMaisuFlag As String = String.Empty
        For i As Long = 0 To Me.DataGridView1.Rows.Count - 1
            If Me.DataGridView1.Rows(i).Cells("OrdernoDataGridViewTextBoxColumn").Value.ToString().Equals(orderNo) Then
                findFlg = True
                orderQty = Me.DataGridView1.Rows(i).Cells("OrderqtyDataGridViewTextBoxColumn").Value
                haishaNo = Me.DataGridView1.Rows(i).Cells("HaishanoDataGridViewTextBoxColumn").Value.ToString()
                haishaGyoNo = Me.DataGridView1.Rows(i).Cells("HaishagyonoDataGridViewTextBoxColumn").Value.ToString()
                labelMaisuFlag = Me.DataGridView1.Rows(i).Cells("LabelmaisuflagDataGridViewTextBoxColumn").Value.ToString()
                Exit For
            End If
        Next
        If findFlg = False Then
            Cursor.Current = Cursors.Default
            MessageBox.Show("一覧にないオーダーです", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Me.MessageLabel.Text = "一覧にないオーダーです"
            Exit Sub
        End If

        If labelMaisuFlag = "True" And orderQty > 1 Then
            '数入力画面を表示する
            Dim f As New FS023_02InputQty()
            f.ShowDialog()
            Dim qty As Integer = f.GenbanQty
            If qty <> orderQty Then
                '数量が一致しない場合はエラーメッセージ
                Cursor.Current = Cursors.Default
                MessageBox.Show("入力した数が一致しません", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.MessageLabel.Text = "入力した数が一致しません"
                Exit Sub
            End If
        End If


        '更新処理
        Dim ds As New DataSet
        Try
            '製造オーダー更新
            Lg.UpdateTsumikomiKanryoFlag(connection, Me.TerminalIdLabel.Text, haishaNo, haishaGyoNo, orderNo)
            'ヘッダの積込済行数の再表示(再検索)を行う
            ds = Lg.CreateFS023_02HeaderDataset(connection, Me.HaishaNoLabel.Text)
            ds.Tables(0).DefaultView.RowFilter = "tsumikomi_kanryo_flag = 1"
            Me.TsumiGyosuLabel.Text = ds.Tables(0).DefaultView.Count.ToString("#,0")
            '明細の再表示(再検索)を行う
            FS02302Ds = Lg.CreateFS023_02MeisaiDataset(connection, Me.HaishaNoLabel.Text)
            Me.DataGridView1.DataSource = FS02302Ds.Tables("FS023_02Dt")

        Catch ex As Exception
            MessageBox.Show("更新時または再表示時にエラーが発生しました。更新処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "更新時または再表示時にエラーが発生しました。更新処理を中断します。"

        Finally
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

        End Try

        '帳表出力処理
        If Me.DataGridView1.Rows.Count <= 0 Then
            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor
            '一覧のデータ件数が０になった場合、帳表出力を行う
            PrintReport()
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default
        End If

    End Sub

    ''' <summary>
    ''' 帳表出力処理
    ''' </summary>
    Private Sub PrintReport()

        Dim Mc As MessageCommon = New MessageCommon()
        Dim Lg As FS023_02Logic = New FS023_02Logic()
        Dim sfOrderNo As New List(Of String) '印刷する地図ファイルのID(sf_order_no)


        '-----------------------------------------------------------------------------
        ' 配送表(FL007)
        '-----------------------------------------------------------------------------
        Try
            Dim FL007rpt As New FL007()
            '出力対象が0件の場合、印刷処理を止める
            If 0 < HeaderDs.Tables(0).Rows.Count Then
                'クリスタルレポートのデータソースにデータセット
                FL007rpt.SetDataSource(HeaderDs)
                '出力先プリンタ名を指定
                FL007rpt.PrintOptions.PrinterName = Me.LabelPrinterNameLabel1.Text
                'クリスタルレポートをプリンタに出力する
                FL007rpt.PrintToPrinter(1, False, 1, 1)

                ''クリスタルレポートオプション:プリンター名用（共通）
                'Dim printerOptions As CrystalDecisions.ReportAppServer.Controllers.PrintReportOptions = New CrystalDecisions.ReportAppServer.Controllers.PrintReportOptions

                ''出力先プリンタ名を指定
                'printerOptions.PrinterName = Me.LabelPrinterNameLabel1.Text

                ''クリスタルレポートをプリンタに出力する
                'FL007rpt.ReportClientDocument.PrintOutputController.PrintReport(printerOptions)

            Else
                MessageBox.Show(String.Format(Mc.Messages("FI00009"), "FL007_配送票"),
                                "情報",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FL007_配送票")
            End If

        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL007_配送票"),
                               ex,
                               Me.[GetType]().Name)
            MessageBox.Show(String.Format(Mc.Messages("FE00029"), "FL007_配送票"),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL007_配送票")
            'エラーが発生した為、イベント処理を中断する
            Exit Sub

        End Try

        '-----------------------------------------------------------------------------
        ' 納品書(FR018)
        '-----------------------------------------------------------------------------
        Try
            Dim FR018rpt As New FR018()
            'データ取得
            Dim FR018Ds = Lg.CreateFR018Dataset(connection, Me.HaishaNoLabel.Text)
            '出力対象が0件の場合、印刷処理を止める
            If 0 < FR018Ds.Tables("FR018Dt").Rows.Count Then
                'クリスタルレポートのデータソースにデータセット
                FR018rpt.SetDataSource(FR018Ds)
                '出力先プリンタ名を指定
                FR018rpt.PrintOptions.PrinterName = Me.ListPrinterNameLabel.Text
                'クリスタルレポートをプリンタに出力する
                FR018rpt.PrintToPrinter(1, False, 0, 0)
                '地図印刷用に注文番号を保存する
                Dim wk As String = ""
                For i As Integer = 0 To FR018Ds.Tables("FR018Dt").Rows.Count - 1
                    wk = Strings.Right(FR018Ds.Tables("FR018Dt").Rows(i).Item("sf_order_no").ToString(), 5)
                    If sfOrderNo.IndexOf(wk) < 0 Then
                        sfOrderNo.Add(wk)
                    End If
                Next
            Else
                MessageBox.Show(String.Format(Mc.Messages("FI00009"), "FR018_納品書"),
                                "情報",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)
                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR018_納品書")
            End If

        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR018_納品書"),
                               ex,
                               Me.[GetType]().Name)
            MessageBox.Show(String.Format(Mc.Messages("FE00029"), "FR018_納品書"),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR018_納品書")
            'エラーが発生した為、イベント処理を中断する
            Exit Sub

        End Try

        '-----------------------------------------------------------------------------
        ' 地図
        '-----------------------------------------------------------------------------
        If sfOrderNo.Count <= 0 Then Exit Sub
        Dim Lc As LogicCommon = New LogicCommon
        Dim pdfViewer As String = String.Empty
        Try
            '設定値マスタからビューワのパスを取得する
            pdfViewer = Lc.GetSettingsValue(connection, 2).Replace("""", "")

        Catch ex As Exception
            LogCommon.LogError("設定値マスタからの値取得でエラーが発生しました",
                               ex,
                               Me.[GetType]().Name)
            MessageBox.Show("設定値マスタからの値取得でエラーが発生しました",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "設定値マスタからの値取得でエラーが発生しました"
            'エラーが発生した為、処理を終了する
            Exit Sub

        End Try

        'PDFビューアの存在チェック
        If Not System.IO.File.Exists(pdfViewer) Then
            MessageBox.Show(String.Format(Mc.Messages("FE00026"), "PDF-XChange Viewer"),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00026"), "PDF-XChange Viewer")
            'exeが存在していない場合は処理を終了する
            Exit Sub
        End If

        Dim mapDir As String = String.Empty
        Dim mapFile As String = String.Empty
        Dim DQ As String = Chr(34)
        For i As Integer = 0 To sfOrderNo.Count - 1
            '地図ファイル名を生成する
            mapDir = ConfigurationManager.AppSettings("FS023_MapFilePass")
            If Not mapDir.Substring(mapDir.Length - 1, 1).Equals("\") Then mapDir = mapDir & "\"
            Dim mapId As String = Replace(Replace(sfOrderNo(i).Substring(sfOrderNo(i).Length - 5), "#", ""), "&", "")
            mapFile = mapDir & mapId & "_map.pdf"
            '地図ファイルを印刷する
            If System.IO.File.Exists(mapFile) Then
                'exe実行
                Dim p As System.Diagnostics.Process = System.Diagnostics.Process.Start(pdfViewer, "/printto " & DQ & Me.ListPrinterNameLabel.Text & DQ & " " & DQ & mapFile & DQ)
                'exeが終了するまで待機
                p.WaitForExit()
            Else
                'ファイルが存在しない場合
                'MessageBox.Show("地図ファイル(" & mapFile & ")の読み込みに失敗しました",
                '                "エラー",
                '                MessageBoxButtons.OK,
                '                MessageBoxIcon.Error)
                'メッセージを画面に出力する
                Me.MessageLabel.Text = "地図ファイル(" & mapFile & ")はありませんでした"
            End If
        Next

    End Sub

End Class
