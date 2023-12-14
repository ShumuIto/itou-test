Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.ComponentModel

Public Class FS003_02Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Dim connection As New SqlClient.SqlConnection

    '複数のメソッドで同じDataSetを使用する
    Dim FS00302Ds As DataSet = New DataSet("FS003_02Ds")

    '入力チェック出力対象文言
    Dim inputsMessage As New System.Text.StringBuilder()

    Dim Mc As MessageCommon = New MessageCommon

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS003_02Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS003_02"
        '画面名の設定
        Me.Text = "製造オーダー　照会メンテナンス 明細詳細"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '---入力桁数制限---
        '品名　20文字
        Me.ItemNameTextBox.MaxLength = 20
        '規格外番号　6文字
        Me.EkNoTextBox.MaxLength = 6
        '規格外番号2　6文字
        Me.EkNo2TextBox.MaxLength = 6
        '一時置場　10文字
        Me.LocationNoTextBox.MaxLength = 10
        '注記1　10文字
        Me.OrderMemo1TextBox.MaxLength = 10
        '寸法・仕様　15文字
        Me.SunpouShiyouTextBox.MaxLength = 15
        '単位　4文字
        Me.TaniTextBox.MaxLength = 4
        '分類コード　12文字
        Me.PartsGroupCodeTextBox.MaxLength = 12
        'CAD図面番号　12文字
        Me.CadDrawingNoTextBox.MaxLength = 12
        'CAD図面番号Sub　12文字
        Me.CadDrawingNoSubTextBox.MaxLength = 12
        'カット番号　6文字
        Me.CutNoTextBox.MaxLength = 6
        '扉加工コード　9文字
        Me.DoorKakoCodeTextBox.MaxLength = 9
        '補足寸法　20文字
        Me.HosokuSunpouTextBox.MaxLength = 20
        '注記2　20文字
        Me.OrderMemo2TextBox.MaxLength = 20

        '---IMEモードを禁止する---
        '規格外番号
        Me.EkNoTextBox.ImeMode = ImeMode.Disable
        '規格外番号2
        Me.EkNo2TextBox.ImeMode = ImeMode.Disable
        '寸法・仕様
        Me.SunpouShiyouTextBox.ImeMode = ImeMode.Disable
        '分類コード
        Me.PartsGroupCodeTextBox.ImeMode = ImeMode.Disable
        'CAD図面番号
        Me.CadDrawingNoTextBox.ImeMode = ImeMode.Disable
        'CAD図面番号Sub
        Me.CadDrawingNoSubTextBox.ImeMode = ImeMode.Disable
        'カット番号
        Me.CutNoTextBox.ImeMode = ImeMode.Disable
        '扉加工コード
        Me.DoorKakoCodeTextBox.ImeMode = ImeMode.Disable
        '補足寸法
        Me.HosokuSunpouTextBox.ImeMode = ImeMode.Disable

        '---Comboboxに初期値を設定？---
        Dim ds As DataSet = New DataSet("FS003_02Ds")
        Dim Lg As FS003_02Logic = New FS003_02Logic

        Try
            '--検索条件：部門コード--
            ds = Lg.ReturnBumonCode(connection, ds)
            BumonCodeComboBox.DataSource = ds.Tables("FS003_02BumonDt")
            BumonCodeComboBox.DisplayMember = "bumon_code_con"
            BumonCodeComboBox.ValueMember = "bumon_code"
            'テキスト編集不可とする
            BumonCodeComboBox.DropDownStyle = ComboBoxStyle.DropDownList

            '--検索条件：カーケースカラー--
            ds = Lg.ReturnMenzaiColorCode(connection, ds)
            MenzaiColorCodeComboBox.DataSource = ds.Tables("FS003_02MenzaiColorDt")
            MenzaiColorCodeComboBox.DisplayMember = "menzai_color_code_con"
            MenzaiColorCodeComboBox.ValueMember = "menzai_color_code"
            'テキスト編集不可とする
            MenzaiColorCodeComboBox.DropDownStyle = ComboBoxStyle.DropDownList

            '--検索条件：木口カラー--
            ds = Lg.ReturnKoguchiColorCode(connection, ds)
            KoguchiColorCodeComboBox.DataSource = ds.Tables("FS003_02KoguchiColorDt")
            KoguchiColorCodeComboBox.DisplayMember = "koguchi_color_code_con"
            KoguchiColorCodeComboBox.ValueMember = "koguchi_color_code"
            'テキスト編集不可とする
            KoguchiColorCodeComboBox.DropDownStyle = ComboBoxStyle.DropDownList
        Catch ex As Exception
            MessageBox.Show(
                "コンボボックス生成時にエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "コンボボックス生成時にエラーが発生しました。"
        End Try

        '--検索条件：木目方向--
        Dim MokumeHoukouComboBoxDataTable As New FS003_02Ds.MokumeHoukouComboBoxDataTable
        Dim DataRow = MokumeHoukouComboBoxDataTable.NewRow()
        DataRow("mokume_houkou") = ""
        MokumeHoukouComboBoxDataTable.Rows.Add(DataRow)
        Dim DataRow1 = MokumeHoukouComboBoxDataTable.NewRow()
        DataRow1("mokume_houkou") = 0
        MokumeHoukouComboBoxDataTable.Rows.Add(DataRow1)
        Dim DataRow2 = MokumeHoukouComboBoxDataTable.NewRow()
        DataRow2("mokume_houkou") = 1
        MokumeHoukouComboBoxDataTable.Rows.Add(DataRow2)
        '追加分を反映する
        MokumeHoukouComboBoxDataTable.AcceptChanges()
        '表示される値はDataTableのValue列
        Me.MokumeHoukouComboBox.DisplayMember = "mokume_houkou"
        '対応する値はDataTableのID列
        Me.MokumeHoukouComboBox.ValueMember = "mokume_houkou"
        'コンボボックスのDataSourceにDataTableを割り当てる
        Me.MokumeHoukouComboBox.DataSource = MokumeHoukouComboBoxDataTable
        'コンボボックスの入力を不可とする
        Me.MokumeHoukouComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        '---画面初期表示---
        Try
            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor
            '---検索処理---
            SearchAndOutput(Me.OrderNoTextBox.Text)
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
        End Try

        '---入力を禁止する---
        Me.OrderNoTextBox.ReadOnly = True
        Me.OrderNoTextBox.TabStop = False
        Me.ItemNoTextBox.ReadOnly = True
        Me.ItemNoTextBox.TabStop = False
        Me.ItemNameTextBox.ReadOnly = True
        Me.ItemNameTextBox.TabStop = False
        Me.BumonCodeComboBox.Enabled = False
        Me.EkNoTextBox.ReadOnly = True
        Me.EkNoTextBox.TabStop = False
        Me.EkNo2TextBox.ReadOnly = True
        Me.EkNo2TextBox.TabStop = False
        Me.LocationNoTextBox.ReadOnly = True
        Me.LocationNoTextBox.TabStop = False
        Me.StartDateTextBox.ReadOnly = True
        Me.StartDateTextBox.TabStop = False
        Me.StartWsIdTextBox.ReadOnly = True
        Me.StartWsIdTextBox.TabStop = False
        Me.FinishDateTextBox.ReadOnly = True
        Me.FinishDateTextBox.TabStop = False
        Me.FinishWsIdTextBox.ReadOnly = True
        Me.FinishWsIdTextBox.TabStop = False
        Me.LastUpdateTimeTextBox.ReadOnly = True
        Me.LastUpdateTimeTextBox.TabStop = False
        Me.MenzaiColorCodeComboBox.Enabled = False
        Me.OrderMemo1TextBox.ReadOnly = True
        Me.OrderMemo1TextBox.TabStop = False
        Me.OyaOrderNoTextBox.ReadOnly = True
        Me.OyaOrderNoTextBox.TabStop = False
        Me.OrderStatusTextBox.ReadOnly = True
        Me.OrderStatusTextBox.TabStop = False
        Me.SunpouShiyouTextBox.ReadOnly = True
        Me.SunpouShiyouTextBox.TabStop = False
        Me.OrderQtyTextBox.ReadOnly = True
        Me.OrderQtyTextBox.TabStop = False
        Me.TaniTextBox.ReadOnly = True
        Me.TaniTextBox.TabStop = False
        Me.PartsGroupCodeTextBox.ReadOnly = True
        Me.PartsGroupCodeTextBox.TabStop = False
        Me.CadDrawingNoTextBox.ReadOnly = True
        Me.CadDrawingNoTextBox.TabStop = False
        Me.CadDrawingNoSubTextBox.ReadOnly = True
        Me.CadDrawingNoSubTextBox.TabStop = False
        Me.CutNoTextBox.ReadOnly = True
        Me.CutNoTextBox.TabStop = False
        Me.DoorKakoCodeTextBox.ReadOnly = True
        Me.DoorKakoCodeTextBox.TabStop = False
        Me.HosokuSunpouTextBox.ReadOnly = True
        Me.HosokuSunpouTextBox.TabStop = False
        Me.MokumeHoukouComboBox.Enabled = False
        Me.KoguchiColorCodeComboBox.Enabled = False
        Me.OrderMemo2TextBox.ReadOnly = True
        Me.OrderMemo2TextBox.TabStop = False
        Me.Comment1TextBox.ReadOnly = True
        Me.Comment1TextBox.TabStop = False
        Me.Comment2TextBox.ReadOnly = True
        Me.Comment2TextBox.TabStop = False
        Me.SalesOrderNoTextBox.ReadOnly = True
        Me.SalesOrderNoTextBox.TabStop = False
        Me.TenpoNameTextBox.ReadOnly = True
        Me.TenpoNameTextBox.TabStop = False
        Me.OrderSubjectTextBox.ReadOnly = True
        Me.OrderSubjectTextBox.TabStop = False
        Me.OrderDateTextBox.ReadOnly = True
        Me.OrderDateTextBox.TabStop = False
        Me.ShukkaDateTextBox.ReadOnly = True
        Me.ShukkaDateTextBox.TabStop = False
        Me.LineColorNameTextBox.ReadOnly = True
        Me.LineColorNameTextBox.TabStop = False

        '---管理者権限を持つユーザのみ、「編集」・「保存」ボタンを表示する---
        If (Me.AuthorityCodeLabel.Text = "0") Then
            Me.EditButton.Visible = False
            Me.SaveButton.Visible = False
        End If

        '---保存ボタンを無効にする---
        Me.SaveButton.Enabled = False

        '---ヘッダーの「メニューへ」ボタンを非活性にする---
        Me.MenuButton.Enabled = False

    End Sub

    ''' <summary>
    ''' 編集ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub EditButton_Click(sender As Object, e As EventArgs) Handles EditButton.Click
        '---入力フォームを編集可能にする---
        ChangeInputFormEnable()

        '---編集ボタンを無効にする---
        Me.EditButton.Enabled = False
        '---保存ボタンを有効にする---
        Me.SaveButton.Enabled = True
    End Sub

    ''' <summary>
    ''' 保存ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub SaveButton_Click(sender As Object, e As EventArgs) Handles SaveButton.Click
        '情報ログ出力
        LogCommon.LogInfo("保存ボタンを押下しました。",
                          Me.[GetType]().Name)

        '---入力チェック---
        Dim checkFlg As Boolean = False
        '入力チェック出力対象文言を初期化する
        inputsMessage.Clear()

        '規格外番号
        If Not (IsCheckTextboxHalfWidthAlphanumeric(Me.EkNoTextBox, "規格外番号")) Then
            checkFlg = True
        End If
        '規格外番号2
        If Not (IsCheckTextboxHalfWidthAlphanumeric(Me.EkNo2TextBox, "規格外番号2")) Then
            checkFlg = True
        End If
        '一時置場
        If Not (IsCheckTextboxHalfWidthAlphanumeric(Me.LocationNoTextBox, "一時置場")) Then
            checkFlg = True
        End If
        '分類コード
        If Not (IsCheckTextboxHalfWidthAlphanumeric(Me.PartsGroupCodeTextBox, "分類コード")) Then
            checkFlg = True
        End If
        'CAD図面番号
        If Not (IsCheckTextboxHalfWidthAlphanumeric(Me.CadDrawingNoTextBox, "CAD図面番号")) Then
            checkFlg = True
        End If
        'CAD図面番号Sub
        If Not (IsCheckTextboxHalfWidthAlphanumeric(Me.CadDrawingNoSubTextBox, "CAD図面番号Sub")) Then
            checkFlg = True
        End If
        'カット番号
        If Not (IsCheckTextboxHalfWidthAlphanumeric(Me.CutNoTextBox, "カット番号")) Then
            checkFlg = True
        End If
        '扉加工コード
        If Not (IsCheckTextboxHalfWidthAlphanumeric(Me.DoorKakoCodeTextBox, "扉加工コード")) Then
            checkFlg = True
        End If

        '---入力チェックでNGがあった場合は処理を中断する---
        If (checkFlg) Then
            MessageBox.Show(
                String.Format(Mc.Messages("ZE00021"), inputsMessage.ToString),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00021"), inputsMessage.ToString)

            Exit Sub
        End If

        '---入力フォームの値を格納---
        Dim Inputs As FS003_02Inputs = New FS003_02Inputs
        '品名
        Inputs.item_name = Me.ItemNameTextBox.Text
        '部門コード
        Inputs.bumon_code = Me.BumonCodeComboBox.SelectedItem("bumon_code").ToString
        '規格外番号
        Inputs.ek_no = Me.EkNoTextBox.Text
        '規格外番号2
        Inputs.ek_no_2 = Me.EkNo2TextBox.Text
        '一時置場
        Inputs.location_no = Me.LocationNoTextBox.Text
        'カーケースカラー
        Inputs.menzai_color_code = Me.MenzaiColorCodeComboBox.SelectedItem("menzai_color_code").ToString
        '注記1
        Inputs.order_memo_1 = Me.OrderMemo1TextBox.Text
        '寸法・仕様
        Inputs.sunpou_shiyou = Me.SunpouShiyouTextBox.Text
        '単位
        Inputs.tani = Me.TaniTextBox.Text
        '分類コード
        Inputs.parts_group_code = Me.PartsGroupCodeTextBox.Text
        'CAD図面番号
        Inputs.cad_drawing_no = Me.CadDrawingNoTextBox.Text
        'CAD図面番号Sub
        Inputs.cad_drawing_no_sub = Me.CadDrawingNoSubTextBox.Text
        'カット番号
        Inputs.cut_no = Me.CutNoTextBox.Text
        '扉加工コード
        Inputs.door_kako_code = Me.DoorKakoCodeTextBox.Text
        '補足寸法
        Inputs.hosoku_sunpou = Me.HosokuSunpouTextBox.Text
        '木目方向
        Inputs.mokume_houkou = Me.MokumeHoukouComboBox.SelectedItem("mokume_houkou").ToString
        '木口カラー
        Inputs.koguchi_color_code = Me.KoguchiColorCodeComboBox.SelectedItem("koguchi_color_code").ToString
        '注記2
        Inputs.order_memo_2 = Me.OrderMemo2TextBox.Text
        '更新ユーザーID
        Inputs.last_update_user_id = Me.TerminalIdLabel.Text

        Try
            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor
            '---更新処理---
            Dim Lg As FS003_02Logic = New FS003_02Logic
            Lg.UpdateFS003_02(connection, Inputs, Me.OrderNoTextBox.Text)
            '---再検索処理---
            SearchAndOutput(Me.OrderNoTextBox.Text)
        Catch ex As Exception
            MessageBox.Show(
                "更新時または再表示時にエラーが発生しました。更新処理を中断します。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "更新時または再表示時にエラーが発生しました。更新処理を中断します。"

        Finally
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default
        End Try

        '---入力フォームを編集不可にする---
        ChangeInputFormDisable()

        '---編集ボタンを無効にする---
        Me.EditButton.Enabled = True
        '---保存ボタンを有効にする---
        Me.SaveButton.Enabled = False
    End Sub


    ''' <summary>
    ''' FS003_02フォーム表示用処理
    ''' </summary>
    ''' <param name="orderNo">表示対象のオーダーNo</param>
    Private Sub SearchAndOutput(ByVal orderNo As String)
        '検索処理
        Dim Lg As FS003_02Logic = New FS003_02Logic
        FS00302Ds = Lg.CreateFS003_02Dataset(connection, orderNo)

        '結果をフォームに設定
        Me.OrderNoTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("order_no")
        Me.ItemNoTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("item_no")
        Me.ItemNameTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("item_name")
        Me.BumonCodeComboBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("bumon_code")
        Me.EkNoTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("ek_no")
        Me.EkNo2TextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("ek_no_2")
        Me.LocationNoTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("location_no")
        Me.StartDateTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("start_date")
        Me.StartWsIdTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("start_ws_id")
        Me.FinishDateTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("finish_date")
        Me.FinishWsIdTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("finish_ws_id")
        Me.LastUpdateTimeTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("last_update_time")
        Me.MenzaiColorCodeComboBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("menzai_color_code")
        Me.OrderMemo1TextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("order_memo_1")
        Me.OyaOrderNoTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("oya_order_no")
        Me.OrderStatusTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("order_status")
        Me.SunpouShiyouTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("sunpou_shiyou")
        Me.OrderQtyTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of Decimal)("order_qty")
        Me.TaniTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("tani")
        Me.PartsGroupCodeTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("parts_group_code")
        Me.CadDrawingNoTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("cad_drawing_no")
        Me.CadDrawingNoSubTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("cad_drawing_no_sub")
        Me.CutNoTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("cut_no")
        Me.DoorKakoCodeTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("door_kako_code")
        Me.HosokuSunpouTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("hosoku_sunpou")
        Me.MokumeHoukouComboBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("mokume_houkou")
        Me.KoguchiColorCodeComboBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("koguchi_color_code")
        Me.OrderMemo2TextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("order_memo_2")
        Me.Comment1TextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("comment_1")
        Me.Comment2TextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("comment_2")
        Me.SalesOrderNoTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("sales_order_no")
        Me.TenpoNameTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("tenpo_name")
        Me.OrderSubjectTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("order_subject")
        Me.OrderDateTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("order_date")
        Me.ShukkaDateTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("shukka_date")
        Me.LineColorNameTextBox.Text = FS00302Ds.Tables("FS003_02Dt").Rows(0).Field(Of String)("line_color_name")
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
    ''' クロージングイベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS003_02Form_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing
        'メッセージボックスを表示する 
        Dim isResurch As DialogResult = MessageBox.Show("再検索しますか？",
                                                     "",
                                                     MessageBoxButtons.OKCancel,
                                                     MessageBoxIcon.Information,
                                                     MessageBoxDefaultButton.Button1)
        If isResurch = DialogResult.OK Then
            Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Else
            Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        End If

        '【App.Config】からのコネクションを閉じる
        connection.Dispose()
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub


    ''' <summary>
    ''' 編集ボタン押下時に入力フォームの一部を有効にする
    ''' </summary>
    Private Sub ChangeInputFormEnable()
        '---入力を許可する---
        '品名
        Me.ItemNameTextBox.ReadOnly = False
        Me.ItemNameTextBox.TabStop = True
        '部門コード
        Me.BumonCodeComboBox.Enabled = True
        '規格外番号
        Me.EkNoTextBox.ReadOnly = False
        Me.EkNoTextBox.TabStop = True
        '規格外番号2
        Me.EkNo2TextBox.ReadOnly = False
        Me.EkNo2TextBox.TabStop = True
        '一時置場
        Me.LocationNoTextBox.ReadOnly = False
        Me.LocationNoTextBox.TabStop = True
        'カーケースカラー
        Me.MenzaiColorCodeComboBox.Enabled = True
        '注記1
        Me.OrderMemo1TextBox.ReadOnly = False
        Me.OrderMemo1TextBox.TabStop = True
        '寸法・仕様
        Me.SunpouShiyouTextBox.ReadOnly = False
        Me.SunpouShiyouTextBox.TabStop = True
        '単位
        Me.TaniTextBox.ReadOnly = False
        Me.TaniTextBox.TabStop = True
        '分類コード
        Me.PartsGroupCodeTextBox.ReadOnly = False
        Me.PartsGroupCodeTextBox.TabStop = True
        'CAD図面番号
        Me.CadDrawingNoTextBox.ReadOnly = False
        Me.CadDrawingNoTextBox.TabStop = True
        'CAD図面番号Sub
        Me.CadDrawingNoSubTextBox.ReadOnly = False
        Me.CadDrawingNoSubTextBox.TabStop = True
        'カット番号
        Me.CutNoTextBox.ReadOnly = False
        Me.CutNoTextBox.TabStop = True
        '扉加工コード
        Me.DoorKakoCodeTextBox.ReadOnly = False
        Me.DoorKakoCodeTextBox.TabStop = True
        '補足寸法
        Me.HosokuSunpouTextBox.ReadOnly = False
        Me.HosokuSunpouTextBox.TabStop = True
        '木口方向
        Me.MokumeHoukouComboBox.Enabled = True
        '木口カラー
        Me.KoguchiColorCodeComboBox.Enabled = True
        '注記2
        Me.OrderMemo2TextBox.ReadOnly = False
        Me.OrderMemo2TextBox.TabStop = True
    End Sub

    ''' <summary>
    ''' 保存ボタン押下時に入力フォームの一部を無効にする
    ''' </summary>
    Private Sub ChangeInputFormDisable()
        '---入力を禁止する---
        '品名
        Me.ItemNameTextBox.ReadOnly = True
        Me.ItemNameTextBox.TabStop = False
        '部門コード
        Me.BumonCodeComboBox.Enabled = False
        '規格外番号
        Me.EkNoTextBox.ReadOnly = True
        Me.EkNoTextBox.TabStop = False
        '規格外番号2
        Me.EkNo2TextBox.ReadOnly = True
        Me.EkNo2TextBox.TabStop = False
        '一時置場
        Me.LocationNoTextBox.ReadOnly = True
        Me.LocationNoTextBox.TabStop = False
        'カーケースカラー
        Me.MenzaiColorCodeComboBox.Enabled = False
        '注記1
        Me.OrderMemo1TextBox.ReadOnly = True
        Me.OrderMemo1TextBox.TabStop = False
        '寸法・仕様
        Me.SunpouShiyouTextBox.ReadOnly = True
        Me.SunpouShiyouTextBox.TabStop = False
        '単位
        Me.TaniTextBox.ReadOnly = True
        Me.TaniTextBox.TabStop = False
        '分類コード
        Me.PartsGroupCodeTextBox.ReadOnly = True
        Me.PartsGroupCodeTextBox.TabStop = False
        'CAD図面番号
        Me.CadDrawingNoTextBox.ReadOnly = True
        Me.CadDrawingNoTextBox.TabStop = False
        'CAD図面番号Sub
        Me.CadDrawingNoSubTextBox.ReadOnly = True
        Me.CadDrawingNoSubTextBox.TabStop = False
        'カット番号
        Me.CutNoTextBox.ReadOnly = True
        Me.CutNoTextBox.TabStop = False
        '扉加工コード
        Me.DoorKakoCodeTextBox.ReadOnly = True
        Me.DoorKakoCodeTextBox.TabStop = False
        '補足寸法
        Me.HosokuSunpouTextBox.ReadOnly = True
        Me.HosokuSunpouTextBox.TabStop = False
        '木口方向
        Me.MokumeHoukouComboBox.Enabled = False
        '木口カラー
        Me.KoguchiColorCodeComboBox.Enabled = False
        '注記2
        Me.OrderMemo2TextBox.ReadOnly = True
        Me.OrderMemo2TextBox.TabStop = False
    End Sub

    ''' <summary>
    ''' チェック処理　半角英数字
    ''' </summary>
    ''' <param name="textbox">チェック対象テキストボックス</param>
    ''' <param name="columName">メッセージに表示するカラム名</param>
    ''' <returns></returns>
    Private Function IsCheckTextboxHalfWidthAlphanumeric(textbox As MetroFramework.Controls.MetroTextBox, columName As String) As Boolean

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        '半角英数字チェック
        If (Lc.IsHalfWidthAlphanumeric(textbox.Text)) Then
            '文字色を黒にする
            textbox.ForeColor = Color.Black
            Return True
        Else
            '対象の文言を貯める
            inputsMessage.AppendLine(columName)

            '文字色を赤にした上で処理を中断する
            textbox.ForeColor = Color.Red
            Return False
        End If

    End Function

End Class
