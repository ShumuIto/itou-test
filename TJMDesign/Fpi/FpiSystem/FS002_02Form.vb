Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon

Public Class FS002_02Form
#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String

    '外部DB用コネクション
    Dim connectionInfoForCamDB As New SqlClient.SqlConnection

    'DataGridViewのヘッダーに用いる列名（カンマ区切り）
    'Const HEADERNAMESTR = "着工順,オーダー番号,品名,引出有無,印刷フラグ"
    '明細にチェックボックス
    Const HEADERNAMESTR = "発行対象,着工順,オーダー番号,品名,引出有無,印刷フラグ,未完了"

    '複数のメソッドで同じDataSetを使用する
    Dim FS00202Ds As DataSet = New DataSet("FS002_02Ds")

    'フォームで扱うDataTable
    Dim seisanCycleComboBoxDatatable As New FS002_02Ds.SeisanCycleComboBoxDataTable

    Dim ec As EnumCommon = New EnumCommon

    'コンボボックス変更処理用フラグ
    Dim initialFlg As Boolean

    'FS002_02に返す画面遷移用情報
    Dim info As FS002Info = New FS002Info

    '印刷処理用の処理対象行
    Dim targetRow As Integer

    'FR004のSQL切り替え
    Dim dataKind As String

    Dim MyOwner As TJMDesign.Fpi.FpiSystem.FS002_01Form

#End Region

    ''' <summary>
    ''' ShowDialogで渡された親を取得する
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Public Overloads Function ShowDialog(owner As IWin32Window) As DialogResult
        MyOwner = CType(owner, TJMDesign.Fpi.FpiSystem.FS002_01Form)
        Return Me.ShowDialog()
    End Function

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS002_02Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        'フォーム最大化
        'WindowState = FormWindowState.Maximized

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS002_02"
        '画面名の設定
        Me.Text = "ピッキングリスト印刷（発行）"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text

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

        '---DataGridViewの設定を変更---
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

        Me.DataGridView1.Columns(0).ReadOnly = False
        For i = 1 To DataGridView1.Columns.Count - 1
            Me.DataGridView1.Columns(i).ReadOnly = True
        Next i

        ResultCheckBox.Checked = False

        Try
            Dim Lg As FS002_02Logic = New FS002_02Logic
            '---担当者検索処理---
            FS00202Ds = Lg.CreateFS002_02TantoshaDataset(connection)

            '結果を担当者コンボボックスに設定
            Me.TantoshaComboBox.DataSource = FS00202Ds.Tables("TantoshaComboBox")
            'FS00202Ds.Tables("TantoshaComboBox").Rows.Count.ToString()

            'コンボボックスの入力を不可とする
            Me.TantoshaComboBox.DropDownStyle = ComboBoxStyle.DropDownList
            '表示される値はDataTableのValue列
            Me.TantoshaComboBox.DisplayMember = "tanto_name"
        Catch ex As Exception
            MessageBox.Show(
            "ピッキング担当者一覧取得処理でエラーが発生しました。",
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            Me.MessageLabel.Text = "ピッキング担当者一覧取得処理でエラーが発生しました。"
        End Try

        Me.TantoshaComboBox.SelectedIndex = -1
        'Me.TantoshaComboBox.SelectedValue = ""
        Me.TantoshaComboBox.SelectedText = ""

        'コンボボックスの入力を不可とする
        Me.TantoshaComboBox.DropDownStyle = ComboBoxStyle.DropDownList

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
            Dim Lg As FS002_02Logic = New FS002_02Logic
            Dim ds As DataSet = Lg.CreateFS002_02CountDataset(connection, seisanDate, seisanCycle, Me.TerminalIdLabel.Text, Me.KubunLabel.Text)

            If (ds.Tables(0).Rows.Count > 0) Then
                Me.C0Label.Text = ds.Tables(0).Rows(0).Field(Of Integer)("C")
                Me.C1Label.Text = ds.Tables(0).Rows(1).Field(Of Integer)("C")
                Me.C2Label.Text = ds.Tables(0).Rows(2).Field(Of Integer)("C")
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
            Dim Lg As FS002_02Logic = New FS002_02Logic

            '工程IDより画面制御
            Dim picListFlag As String = Lg.GetPicListFlag(connection, Me.KouteiIdLabel.Text)

            Select Case picListFlag
                Case "0"
                    Me.MetroTile1.Enabled = False
                    Me.MetroTile2.Enabled = False
                    Me.MetroTile3.Enabled = False
                    Me.MetroTile4.Enabled = False
                    Me.MetroTile5.Enabled = False
                    Me.MetroTile6.Enabled = False
                    Me.MetroTile7.Enabled = False
                    Me.MetroTile8.Enabled = False
                    Me.MetroTile9.Enabled = False
                    Me.MetroTile10.Enabled = False
                    Me.MetroTile11.Enabled = False
                    Me.MetroTile12.Enabled = False
                    Me.MetroTile13.Enabled = False
                    Me.MetroTile14.Enabled = False
                    Me.MetroTile15.Enabled = False

                Case "1"
                    Me.MetroTile1.Enabled = True
                    Me.MetroTile2.Enabled = False
                    Me.MetroTile3.Enabled = False
                    Me.MetroTile4.Enabled = True
                    Me.MetroTile5.Enabled = False
                    Me.MetroTile6.Enabled = False
                    Me.MetroTile7.Enabled = True
                    Me.MetroTile8.Enabled = False
                    Me.MetroTile9.Enabled = False
                    Me.MetroTile10.Enabled = True
                    Me.MetroTile11.Enabled = False
                    Me.MetroTile12.Enabled = False
                    Me.MetroTile13.Enabled = True
                    Me.MetroTile14.Enabled = False
                    Me.MetroTile15.Enabled = False

                Case "2"
                    Me.MetroTile1.Enabled = False
                    Me.MetroTile2.Enabled = True
                    Me.MetroTile3.Enabled = True
                    Me.MetroTile4.Enabled = False
                    Me.MetroTile5.Enabled = True
                    Me.MetroTile6.Enabled = True
                    Me.MetroTile7.Enabled = False
                    Me.MetroTile8.Enabled = True
                    Me.MetroTile9.Enabled = True
                    Me.MetroTile10.Enabled = False
                    Me.MetroTile11.Enabled = True
                    Me.MetroTile12.Enabled = True
                    Me.MetroTile13.Enabled = False
                    Me.MetroTile14.Enabled = True
                    Me.MetroTile15.Enabled = True

            End Select

            '---検索処理---
            '予定数・実績数・端末完了数計更新
            Dim ds As DataSet = Lg.CreateFS002_02CountDataset(connection, seisanDate, seisanCycle, Me.TerminalIdLabel.Text, Me.KubunLabel.Text)

            If (ds.Tables(0).Rows.Count > 0) Then
                Me.C0Label.Text = ds.Tables(0).Rows(0).Field(Of Integer)("C")
                Me.C1Label.Text = ds.Tables(0).Rows(1).Field(Of Integer)("C")
                Me.C2Label.Text = ds.Tables(0).Rows(2).Field(Of Integer)("C")
            End If

            '明細部更新
            FS00202Ds = Lg.CreateFS002_02Dataset(connection, seisanDate, seisanCycle, Me.KubunLabel.Text)

            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = FS00202Ds.Tables("FS002_02Dt")

            Me.DataGridView1.CurrentCell = Nothing
            '未完了リスト印刷済の場合、背景色を変える
            'あわせて、印刷処理対象行を得る
            'Dim targetRowNow As Integer = targetRow
            Dim targetRowNow As Integer = FS00202Ds.Tables("FS002_02Dt").Rows.Count + 1
            Dim rowCount As Integer = 0
            Dim firstRow As Boolean = True '先頭行

            'FR004のSQLは区分1,4,7,10,13と、ほかの２パターンに分岐する
            If ((Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1))) Or
                        (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4))) Or
                        (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7))) Or
                        (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10))) Or
                        (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)))
                        ) Then
                '区分1,4,7,10,13の場合は明細製造オーダーを含む
                dataKind = 1
            Else
                'その他の区分の場合は明細ピッキングリストのみ
                dataKind = 2
            End If

            For Each row As DataRow In FS00202Ds.Tables("FS002_02Dt").Rows
                ''Me.DataGridView1(0, rowCount).Value = False
                If row("pic_print_flags").ToString.Equals("X") Then
                    '明細行の未完了の出力済行の背景色を変更する
                    Me.DataGridView1.Rows(rowCount).DefaultCellStyle.BackColor = Color.LightBlue
                    '印刷対象チェックボックスON
                    Me.DataGridView1(0, rowCount).Value = True

                Else
                    Me.DataGridView1.Rows(rowCount).DefaultCellStyle.BackColor = Color.White

                    '未完了リスト対象取得
                    Dim FR004Ds = Lg.CreateFR004Dataset(connection, row("order_no").ToString, dataKind)

                    If (FR004Ds.Tables("FR004Dt").Rows.Count > 0) Then
                        '未完了リスト出力対象の場合、未完了対象チェックボックスON
                        Me.DataGridView1(6, rowCount).Value = True
                        ''Else
                        '未完了リスト出力対象外の場合、未完了対象チェックボックスOFF
                        ''    Me.DataGridView1(6, rowCount).Value = False
                    End If

                    If firstRow Then
                        '先頭行のチェックボックスON
                        Me.DataGridView1(0, rowCount).Value = True
                        firstRow = False
                    End If


                End If

                rowCount = rowCount + 1
            Next

            Me.ResultCheckBox.Checked = False

            '---レコード件数を更新する---
            Me.RecordCountLabel.Text = CreateCountRecords()

            Me.FocusMe()
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    ''' <summary>
    ''' 印刷実行
    ''' </summary>
    Private Sub ExecPrint()
        If targetRow < 0 Then
            'MessageBox.Show("印刷対象がありません。",
            '                "情報",
            '                MessageBoxButtons.OK,
            '                MessageBoxIcon.Information)

            ''メッセージを画面に出力する
            'Me.MessageLabel.Text = String.Format("印刷対象がありません。")
            Exit Sub
        End If

        Dim Lg As FS002_02Logic = New FS002_02Logic
        Dim Mc As MessageCommon = New MessageCommon

        Dim picFlagNm As String = ""
        Dim tantosha As String = ""
        Dim seizonoPrintFlag As Integer

        tantosha = Me.TantoshaComboBox.Text

        '処理対象のオーダーNoを取得
        '入力フォームから値を受ける
        Dim Inputs = From en In FS00202Ds.Tables("FS002_02Dt").AsEnumerable()
                     Select en
        '処理対象のオーダーNoを取得
        Dim orderNo = Inputs.ElementAt(targetRow)("order_no").ToString()

        '着工順カード出力情報
        Dim chakkoujuncard() As String = {"0", "", ""}

        '固有ストアフラグ（1FのGXとLXはE、それ以外の1FはD）
        Dim koyuStoreFlag As String = ""

        '画面の明細部に複数のオーダーNoが表示されていることを想定。
        '実行ボタンを押下する毎に、明細の行の先頭から１つずつ処理を行う

        '区分1～15の場合
        If ((Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14))) Or
            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)))
            ) Then

            'FR004のSQLは区分1,4,7,10,13と、ほかの２パターンに分岐する
            Dim orderStatus As String
            'If ((Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1))) Or
            '(Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4))) Or
            '(Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7))) Or
            '(Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10))) Or
            '(Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)))
            ') Then
            '    '区分1,4,7,10,13の場合は明細製造オーダーを含む
            '    dataKind = 1
            '    '1Fはオーダーステータスを更新する
            '    orderStatus = "20"
            'Else
            '    'その他の区分の場合は明細ピッキングリストのみ
            '    dataKind = 2
            '    '2Fはオーダーステータスを更新しない
            '    orderStatus = "10"
            'End If

            If ((Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1))) Or
                            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4))) Or
                            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7))) Or
                            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10))) Or
                            (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)))) Then
                picFlagNm = "pic_print_flag_1"
                If (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13))) Then
                    koyuStoreFlag = "E"
                Else
                    koyuStoreFlag = "D"
                End If
                '区分1,4,7,10,13の場合は明細製造オーダーを含む
                dataKind = 1
                '1Fはオーダーステータスを更新する
                orderStatus = "20"
            ElseIf ((Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2))) Or
                                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5))) Or
                                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8))) Or
                                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11))) Or
                                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)))) Then
                picFlagNm = "pic_print_flag_2"
                'その他の区分の場合は明細ピッキングリストのみ
                dataKind = 2
                '2Fはオーダーステータスを更新しない
                orderStatus = "10"
            Else
                picFlagNm = "pic_print_flag_3"
                'その他の区分の場合は明細ピッキングリストのみ
                dataKind = 3
                '2Fはオーダーステータスを更新しない
                orderStatus = "10"
            End If


            '---FR004出力処理---

            '帳票データの取得
            Try
                'データ取得
                Dim FR004Ds = Lg.CreateFR004Dataset(connection, orderNo, dataKind)

                '出力対象が1件以上の場合、印刷処理を進める
                If (FR004Ds.Tables("FR004Dt").Rows.Count > 0) Then

                    If Inputs.ElementAt(targetRow)("pic_print_flags").ToString().Equals("X") Then
                    Else
                        Dim FR004rpt As FR004 = New FR004
                        'クリスタルレポートのデータソースにデータセット
                        FR004rpt.SetDataSource(FR004Ds)
                        '出力先プリンタ名を指定
                        FR004rpt.PrintOptions.PrinterName = A4PrinterName
                        'クリスタルレポートをプリンタに出力する
                        FR004rpt.PrintToPrinter(1, False, 0, 0)
                        '製造オーダー更新
                        Lg.UpdateMikanryouListDatetime(connection, Me.TerminalIdLabel.Text, orderNo, picFlagNm)

                        FR004rpt.Close()
                        FR004rpt.Dispose()
                        GC.Collect()
                    End If

                    '明細行の対象行の背景色を変更する
                    Me.DataGridView1.Rows(targetRow).DefaultCellStyle.BackColor = Color.LightBlue
                    Me.DataGridView1(0, targetRow).Value = False
                    '処理済み行番号を更新する
                    targetRow = targetRow + 1


                    'FR004を出力する場合は後述処理に続かず、処理完了とする
                    Exit Sub
                End If
            Catch ex As Exception
                'エラーが発生した為、イベント処理を中断する
                LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR004_未完了リスト"),
                                   ex,
                                   Me.[GetType]().Name)
                Throw ex
            End Try

            '以下、FR004対象がない場合
            '区分3,6,9,12,15以外の場合
            If Not ((Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)))
                ) Then

                '区分が1,4,7,10,13の場合は1、2,5,8,11,14の場合は2を設定する
                Dim floorNo As String = ""
                If ((Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)))
                ) Then
                    floorNo = "1"
                Else
                    floorNo = "2"
                End If

                Try
                    '---FR001出力処理---

                    'データ取得
                    Dim FR001Ds = Lg.CreateFR001Dataset(connection, orderNo, floorNo, tantosha, connectionInfoForCamDB, chakkoujuncard)

                    '出力対象が0件の場合、印刷処理を止める
                    If (FR001Ds.Tables("FR001Dt").Rows.Count = 0) Then
                        MessageBox.Show(
                           String.Format(Mc.Messages("FI00009"), "FR001_キャビネットピッキングリスト兼チェックシート"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR001_キャビネットピッキングリスト兼チェックシート")

                        Me.DataGridView1(0, targetRow).Value = False
                        '処理済み行番号を更新する
                        targetRow = targetRow + 1
                        '戻り値が0件の為、処理を中断する
                        Exit Sub
                    End If

                    Dim FR001rpt As FR001 = New FR001
                    'クリスタルレポートのデータソースにデータセット
                    FR001rpt.SetDataSource(FR001Ds)
                    '出力先プリンタ名を指定
                    FR001rpt.PrintOptions.PrinterName = A4PrinterName
                    'クリスタルレポートをプリンタに出力する
                    FR001rpt.PrintToPrinter(1, False, 0, 0)

                    FR001rpt.Close()
                    FR001rpt.Dispose()
                    GC.Collect()
                    '着工順カード出力
                    If chakkoujuncard(0) = "1" Then
                        '---FR015出力処理---
                        Dim FR015rpt As FR015 = New FR015
                        'データ取得
                        Dim FR015Ds = Lg.CreateFR015Dataset(chakkoujuncard)

                        'クリスタルレポートのデータソースにデータセット
                        FR015rpt.SetDataSource(FR015Ds)
                        '出力先プリンタ名を指定
                        FR015rpt.PrintOptions.PrinterName = A4PrinterName
                        'クリスタルレポートをプリンタに出力する
                        FR015rpt.PrintToPrinter(1, False, 0, 0)

                        FR015rpt.Close()
                        FR015rpt.Dispose()
                        GC.Collect()
                    End If

                    '更新処理
                    Dim result = Lg.UpdatePickingList(connection, Me.TerminalIdLabel.Text, orderNo, orderStatus, "0", picFlagNm, koyuStoreFlag)
                    If Not (result.Equals("ZC00001")) Then
                        Throw New Exception("FR001_キャビネットピッキングリスト兼チェックシートの更新処理でエラーが発生しました。" & ":" & Mc.Messages(result))
                    End If

                    'FR004対象がない場合の処理の最後に、明細行から対象行を削除する（明細の再検索はしない）
                    '（処理済み行番号を更新しない）
                    FS00202Ds.Tables("FS002_02Dt").Rows.RemoveAt(targetRow)

                    '処理を終了する
                    Exit Sub
                Catch ex As Exception
                    'エラーが発生した為、イベント処理を中断する
                    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR001_キャビネットピッキングリスト兼チェックシート"),
                                       ex,
                                       Me.[GetType]().Name)
                    Throw ex
                End Try

            End If

            '区分3,6,9,12,15の場合
            If ((Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12))) Or
                (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)))
                ) Then
                Try
                    '区分12,15の場合
                    If (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12))) Or
                        (Me.KubunLabel.Text.Equals(ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15))) Then
                        seizonoPrintFlag = 1
                    End If

                    '---FR005出力処理---

                    'データ取得
                    Dim FR005Ds = Lg.CreateFR005Dataset(connection, orderNo, tantosha, chakkoujuncard, seizonoPrintFlag)

                    '出力対象が0件の場合、印刷処理を止める
                    If (FR005Ds.Tables("FR005Dt").Rows.Count = 0) Then
                        MessageBox.Show(
                        String.Format(Mc.Messages("FI00009"), "FR005_扉引出ピッキングリスト(ライン組立用)"),
                        "情報",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information)

                        'メッセージを画面に出力する
                        Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR005_扉引出ピッキングリスト(ライン組立用)")

                        '処理済み行番号を更新する
                        targetRow = targetRow + 1
                        '戻り値が0件の為、処理を中断する
                        Exit Sub
                    End If

                    Dim FR005rpt As FR005 = New FR005
                    'クリスタルレポートのデータソースにデータセット
                    FR005rpt.SetDataSource(FR005Ds)
                    '出力先プリンタ名を指定
                    FR005rpt.PrintOptions.PrinterName = A4PrinterName
                    'クリスタルレポートをプリンタに出力する
                    FR005rpt.PrintToPrinter(1, False, 0, 0)

                    FR005rpt.Close()
                    FR005rpt.Dispose()
                    GC.Collect()
                    '更新処理
                    Dim result = Lg.UpdatePickingList(connection, Me.TerminalIdLabel.Text, orderNo, orderStatus, "0", picFlagNm, koyuStoreFlag)
                    If Not (result.Equals("ZC00001")) Then
                        Throw New Exception("FR005_扉引出ピッキングリスト(ライン組立用)" & ":" & Mc.Messages(result))
                    End If

                    'FR004対象がない場合の処理の最後に、明細行から対象行を削除する（明細の再検索はしない）
                    '（処理済み行番号を更新しない）
                    FS00202Ds.Tables("FS002_02Dt").Rows.RemoveAt(targetRow)

                    '着工順カード出力
                    If chakkoujuncard(0) = "1" Then
                        '---FR015出力処理---
                        Dim FR015rpt As FR015 = New FR015
                        'データ取得
                        Dim FR015Ds = Lg.CreateFR015Dataset(chakkoujuncard)

                        'クリスタルレポートのデータソースにデータセット
                        FR015rpt.SetDataSource(FR015Ds)
                        '出力先プリンタ名を指定
                        FR015rpt.PrintOptions.PrinterName = A4PrinterName
                        'クリスタルレポートをプリンタに出力する
                        FR015rpt.PrintToPrinter(1, False, 0, 0)

                        FR015rpt.Close()
                        FR015rpt.Dispose()
                        GC.Collect()
                    End If

                Catch ex As Exception
                    'エラーが発生した為、イベント処理を中断する
                    LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR005_扉引出ピッキングリスト(ライン組立用)"),
                                   ex,
                                   Me.[GetType]().Name)
                    Throw ex
                End Try

            End If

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
                                    '未完了リスト印刷済
                                    If Me.DataGridView1(5, i).Value = "X" Then
                                        '未完了リスト対象
                                        If Me.DataGridView1(6, i).Value Then
                                            '未完了対象で印刷済の場合は印刷不可
                                            prtLoop = False
                                            targetRow = i
                                            Exit For
                                        End If
                                    End If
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
    Private Sub FS002_02Form_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown

    End Sub

    ''' <summary>
    ''' タイルボタン設定
    ''' </summary>
    ''' <param name="kubun">区分</param>
    Private Sub setFunctionButton(ByVal kubun As String)

        'Me.F1Button.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1) + "(F1)"
        Me.MetroTile1.Text = "1.   " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1)
        Me.MetroTile2.Text = "2.   " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2)
        Me.MetroTile3.Text = "3.   " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3)
        Me.MetroTile4.Text = "4.   " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4)
        Me.MetroTile5.Text = "5.   " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5)
        Me.MetroTile6.Text = "6.   " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6)
        Me.MetroTile7.Text = "7.   " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7)
        Me.MetroTile8.Text = "8.   " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8)
        Me.MetroTile9.Text = "9.   " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9)
        Me.MetroTile10.Text = "10.  " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10)
        Me.MetroTile11.Text = "11.  " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11)
        Me.MetroTile12.Text = "12.  " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12)
        Me.MetroTile13.Text = "13.  " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)
        Me.MetroTile14.Text = "14.  " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)
        Me.MetroTile15.Text = "15.  " + ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)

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
        Me.MetroTile11.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile12.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile13.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile14.Style = MetroFramework.MetroColorStyle.Default
        Me.MetroTile15.Style = MetroFramework.MetroColorStyle.Default

        Select Case kubun
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1)
                'Me.F1Button.Text = kubun + "(F1)" + Environment.NewLine + "実績"
                Me.MetroTile1.Text = "1.   " + kubun
                Me.MetroTile1.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2)
                Me.MetroTile2.Text = "2.   " + kubun
                Me.MetroTile2.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3)
                Me.MetroTile3.Text = "3.   " + kubun
                Me.MetroTile3.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4)
                Me.MetroTile4.Text = "4.   " + kubun
                Me.MetroTile4.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5)
                Me.MetroTile5.Text = "5.   " + kubun
                Me.MetroTile5.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6)
                Me.MetroTile6.Text = "6.   " + kubun
                Me.MetroTile6.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7)
                Me.MetroTile7.Text = "7.   " + kubun
                Me.MetroTile7.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8)
                Me.MetroTile8.Text = "8.   " + kubun
                Me.MetroTile8.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9)
                Me.MetroTile9.Text = "9.   " + kubun
                Me.MetroTile9.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10)
                Me.MetroTile10.Text = "10.  " + kubun
                Me.MetroTile10.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11)
                Me.MetroTile11.Text = "11.  " + kubun
                Me.MetroTile11.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12)
                Me.MetroTile12.Text = "12.  " + kubun
                Me.MetroTile12.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)
                Me.MetroTile13.Text = "13.  " + kubun
                Me.MetroTile13.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)
                Me.MetroTile14.Text = "14.  " + kubun
                Me.MetroTile14.Style = MetroFramework.MetroColorStyle.Purple
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)
                Me.MetroTile15.Text = "15.  " + kubun
                Me.MetroTile15.Style = MetroFramework.MetroColorStyle.Purple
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
    Private Sub FS002_02Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed

        'MsgBox(Me.Owner.Name)
        If (info.nextWindowFlg) Then
            '画面呼び出し有りの場合は、上書きを避け設定しない
        Else
            '画面呼び出し無しの場合
            '画面遷移用情報に【画面を閉じた時点の】値を設定する
            SetReturnInfo(False, "00", EnumCommon.FS002KUBUN.F0)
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
    Public Function GetReturnInfo() As FS002Info
        Return info
    End Function


    ''' <summary>
    ''' レコード件数文字列を返す
    ''' </summary>
    ''' <returns></returns>
    Private Function CreateCountRecords() As String
        Dim str As String = "(全{0}件)"
        If Not (FS00202Ds.Tables("FS002_02Dt") Is Nothing) Then
            If Not (FS00202Ds.Tables("FS002_02Dt").Rows.Count = 0) Then
                str = String.Format(str, FS00202Ds.Tables("FS002_02Dt").Rows.Count)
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
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F1)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile2ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile2_Click(sender As Object, e As EventArgs) Handles MetroTile2.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F2)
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
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F3)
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
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F4)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile5ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile5_Click(sender As Object, e As EventArgs) Handles MetroTile5.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F5)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile6ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile6_Click(sender As Object, e As EventArgs) Handles MetroTile6.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F6)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile7ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile7_Click(sender As Object, e As EventArgs) Handles MetroTile7.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F7)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile8ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile8_Click(sender As Object, e As EventArgs) Handles MetroTile8.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F8)
        Me.Close()
    End Sub

    ''' <summary>
    ''' Tile9ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile9_Click(sender As Object, e As EventArgs) Handles MetroTile9.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F9)
        Me.Close()
    End Sub

    ''' <summary>
    ''' MetroTile10ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile10_Click(sender As Object, e As EventArgs) Handles MetroTile10.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F10)
        Me.Close()
    End Sub

    ''' <summary>
    ''' MetroTile4ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile11_Click(sender As Object, e As EventArgs) Handles MetroTile11.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F11)
        Me.Close()
    End Sub

    ''' <summary>
    ''' MetroTile12ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile12_Click(sender As Object, e As EventArgs) Handles MetroTile12.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F12)
        Me.Close()
    End Sub

    ''' <summary>
    ''' MetroTile13ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile13_Click(sender As Object, e As EventArgs) Handles MetroTile13.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F13)
        Me.Close()
    End Sub

    ''' <summary>
    ''' MetroTile14ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile14_Click(sender As Object, e As EventArgs) Handles MetroTile14.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F14)
        Me.Close()
    End Sub

    ''' <summary>
    ''' MetroTile15ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile15_Click(sender As Object, e As EventArgs) Handles MetroTile15.Click
        '実績無し
        '01を経由してFS002_02呼び出し
        SetReturnInfo(True, "02", EnumCommon.FS002KUBUN.F15)
        Me.Close()
    End Sub


    ''' <summary>
    ''' 「実行ボタン」押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ExecuteButton_Click(sender As Object, e As EventArgs) Handles ExecuteButton.Click
        Try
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
                            '未完了リスト印刷済
                            If Me.DataGridView1(5, i).Value = "X" Then
                                '未完了リスト対象
                                If Me.DataGridView1(6, i).Value Then
                                    '未完了対象で印刷済の場合は印刷不可
                                    prtLoop = False
                                    targetRow = i
                                    Exit For
                                End If
                            End If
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

    End Sub

    ''' <summary>
    ''' 明細表示部キーダウン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        If e.KeyCode = Keys.Enter Then

            Try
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
                                '未完了リスト印刷済
                                If Me.DataGridView1(5, i).Value = "X" Then
                                    '未完了リスト対象
                                    If Me.DataGridView1(6, i).Value Then
                                        '未完了対象で印刷済の場合は印刷不可
                                        prtLoop = False
                                        targetRow = i
                                        Exit For
                                    End If
                                End If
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
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F1)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F2)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F3)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F4)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F5)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F6)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F7)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F8)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F9)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F10)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F11)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F12)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F13)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F14)
                Me.Close()
            Case ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)
                '01を経由してFS002_03呼び出し
                SetReturnInfo(True, "03", EnumCommon.FS002KUBUN.F15)
                Me.Close()
        End Select

    End Sub

#Region "[全選択]チェックボックス 押下"
    Private Sub ResultCheckBox_Click(sender As Object, e As EventArgs) Handles ResultCheckBox.Click

        Dim Lg As FS002_02Logic = New FS002_02Logic
        Dim firstRow As Boolean = True '先頭行

        If ResultCheckBox.Checked Then
            ' DataGridViewの行数文チェックボックスのチェックを行う
            For i As Integer = 0 To Me.DataGridView1.RowCount - 1
                Me.DataGridView1(0, i).Value = True
            Next
        Else
            ' 画面ロード時のチェック状態に戻す
            For i As Integer = 0 To Me.DataGridView1.RowCount - 1
                Me.DataGridView1(0, i).Value = False

                '未完了リスト出力済の場合にチェックボックスON
                If Me.DataGridView1(5, i).Value = "X" Then
                    Me.DataGridView1(0, i).Value = True
                Else
                    If firstRow = True Then
                        '先頭行をON
                        Me.DataGridView1(0, i).Value = True
                        firstRow = False
                    End If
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
        SetReturnInfo(True, "00", EnumCommon.FS002KUBUN.F0)
        Me.Close()
    End Sub
End Class