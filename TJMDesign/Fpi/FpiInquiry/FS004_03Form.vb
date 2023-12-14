Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon

Public Class FS004_03Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Dim connection As New SqlClient.SqlConnection

    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "ピッキングデータ番号,オーダーNo.,構成品目番号,必要数量,部門コード,品名,寸法・仕様,単位,ストア番号,棚番号,カット番号,面材カラーID,木口カラーID"

    '複数のメソッドで同じDataSetを使用する
    Dim FS00403Ds As DataSet = New DataSet("FS004_03Ds")

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS004_03Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS004_03"
        '画面名の設定
        Me.Text = "受注残 明細詳細"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '---画面初期表示---
        Try
            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor

            '---検索処理---
            SearchAndOutput(Me.SalesOrderNoTextBox.Text, Me.SalesOrderGyoTextBox.Text)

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

        '---DataGridViewの設定を変更---
        'デフォルトのカラム横幅100では、ピッキングデータ番号のカラム名でカラム内改行が発生する為、先に横幅を広げる
        DataGridView1.Columns("SeqDataGridViewTextBoxColumn").Width = 200
        DataGridView1.Columns("ItemnoDataGridViewTextBoxColumn").Width = 120

        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
        For i = 0 To DataGridView1.Columns.Count - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i

        'DataGridViewの横幅を自動調整（処理が重くなる要因）
        'Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        Me.DataGridView1.ScrollBars = ScrollBars.Horizontal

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
        Me.DataGridView1.DataSource = FS00403Ds.Tables("FS004_03pDt")

        'DataGridViewのフォーカスを外す
        DataGridView1.CurrentCell = Nothing

        '---レコード件数を更新する---
        Me.RecordCountLabel.Text = CreateCountRecords()

        '---ヘッダーの「メニューへ」・「ログオフ」ボタンを非活性にする---
        Me.MenuButton.Enabled = False

    End Sub


    ''' <summary>
    ''' FS004_03フォーム表示用処理
    ''' </summary>
    ''' <param name="salesOrderNo">表示対象の受注番号</param>
    ''' <param name="salesOrderGyo">表示対象の行番号</param>
    Private Sub SearchAndOutput(ByVal salesOrderNo As String, ByVal salesOrderGyo As String)
        Dim Lg As FS004_03Logic = New FS004_03Logic

        FS00403Ds = Lg.CreateFS004_03Dataset(connection, FS00403Ds, Me.SalesOrderNoTextBox.Text, Me.SalesOrderGyoTextBox.Text)
        FS00403Ds = Lg.CreateFS004_03PikkingDataset(connection, FS00403Ds, Me.SalesOrderNoTextBox.Text, Me.SalesOrderGyoTextBox.Text)

        '結果をフォームに設定
        Me.SalesOrderNoTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("sales_order_no")
        Me.SalesOrderNoTextBox.ReadOnly = True
        Me.SalesOrderNoTextBox.TabStop = False
        Me.SalesOrderGyoTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of Decimal)("sales_order_gyo")
        Me.SalesOrderGyoTextBox.ReadOnly = True
        Me.SalesOrderGyoTextBox.TabStop = False
        Me.TenpoCodeTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("tenpo_code")
        Me.TenpoCodeTextBox.ReadOnly = True
        Me.TenpoCodeTextBox.TabStop = False
        Me.TenpoNameTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("tenpo_name")
        Me.TenpoNameTextBox.ReadOnly = True
        Me.TenpoNameTextBox.TabStop = False
        Me.OrderSubjectTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("order_subject")
        Me.OrderSubjectTextBox.ReadOnly = True
        Me.OrderSubjectTextBox.TabStop = False
        Me.SfOrderNoTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("sf_order_no")
        Me.SfOrderNoTextBox.ReadOnly = True
        Me.SfOrderNoTextBox.TabStop = False
        Me.LineCodeTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("line_code")
        Me.LineCodeTextBox.ReadOnly = True
        Me.LineCodeTextBox.TabStop = False
        Me.LineColorNameTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("line_color_name")
        Me.LineColorNameTextBox.ReadOnly = True
        Me.LineColorNameTextBox.TabStop = False
        Me.Comment1TextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("comment_1")
        Me.Comment1TextBox.ReadOnly = True
        Me.Comment1TextBox.TabStop = False
        Me.Comment2TextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("comment_2")
        Me.Comment2TextBox.ReadOnly = True
        Me.Comment2TextBox.TabStop = False
        Me.BumonCodeTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("bumon_code")
        Me.BumonCodeTextBox.ReadOnly = True
        Me.BumonCodeTextBox.TabStop = False
        Me.ItemNoTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("item_no")
        Me.ItemNoTextBox.ReadOnly = True
        Me.ItemNoTextBox.TabStop = False
        Me.ItemNameTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("item_name")
        Me.ItemNameTextBox.ReadOnly = True
        Me.ItemNameTextBox.TabStop = False
        Me.OrderQtyTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of Decimal)("order_qty")
        Me.OrderQtyTextBox.ReadOnly = True
        Me.OrderQtyTextBox.TabStop = False
        Me.DaiwaCodeTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("daiwa_code")
        Me.DaiwaCodeTextBox.ReadOnly = True
        Me.DaiwaCodeTextBox.TabStop = False
        Me.HSunpouTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of Decimal)("h_sunpou")
        Me.HSunpouTextBox.ReadOnly = True
        Me.HSunpouTextBox.TabStop = False
        Me.WSunpouTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of Decimal)("w_sunpou")
        Me.WSunpouTextBox.ReadOnly = True
        Me.WSunpouTextBox.TabStop = False
        Me.ShiageTypeTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("shiage_type")
        Me.ShiageTypeTextBox.ReadOnly = True
        Me.ShiageTypeTextBox.TabStop = False
        Me.MokumeHoukouTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("mokume_houkou")
        Me.MokumeHoukouTextBox.ReadOnly = True
        Me.MokumeHoukouTextBox.TabStop = False
        Me.EkNoTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("ek_no")
        Me.EkNoTextBox.ReadOnly = True
        Me.EkNoTextBox.TabStop = False
        Me.EkNo2TextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("ek_no_2")
        Me.EkNo2TextBox.ReadOnly = True
        Me.EkNo2TextBox.TabStop = False
        Me.KoubaiOrderNoTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("koubai_order_no")
        Me.KoubaiOrderNoTextBox.ReadOnly = True
        Me.KoubaiOrderNoTextBox.TabStop = False
        Me.OptionNameTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("option_name")
        Me.OptionNameTextBox.ReadOnly = True
        Me.OptionNameTextBox.TabStop = False
        Me.KoguchiColorNameTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("koguchi_color_name")
        Me.KoguchiColorNameTextBox.ReadOnly = True
        Me.KoguchiColorNameTextBox.TabStop = False
        Me.MenzaiColorNameTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("menzai_color_name")
        Me.MenzaiColorNameTextBox.ReadOnly = True
        Me.MenzaiColorNameTextBox.TabStop = False
        Me.OrderItemCodeTextBox.Text = FS00403Ds.Tables("FS004_03Dt").Rows(0).Field(Of String)("order_item_code")
        Me.OrderItemCodeTextBox.ReadOnly = True
        Me.OrderItemCodeTextBox.TabStop = False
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
        If Not (FS00403Ds.Tables("FS004_03pDt") Is Nothing) Then
            If Not (FS00403Ds.Tables("FS004_03pDt").Rows.Count = 0) Then
                str = String.Format(str, FS00403Ds.Tables("FS004_03pDt").Rows.Count)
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
    Private Sub FS004_03Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        '【App.Config】からのコネクションを閉じる
        connection.Dispose()
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

End Class
