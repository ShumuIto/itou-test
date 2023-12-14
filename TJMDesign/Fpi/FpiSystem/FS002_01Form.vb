Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon

Public Class FS002_01Form
#Region "固定値、クラス内ローカル関数"
    'フォームで扱うDataTable
    Dim seisanCycleComboBoxDatatable As New FS002_01Ds.SeisanCycleComboBoxDataTable

    Dim connection As New SqlClient.SqlConnection

    Dim ec As EnumCommon = New EnumCommon

    'コンボボックス変更処理用フラグ
    Dim initialFlg As Boolean

    '生産日が設定済なら真
    Dim initialFlg2 As Boolean

    '「メニューへ戻る」を押下したかどうかの判断用
    Public backMenuFlg As Boolean

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS002_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'フォーム最大化
        'WindowState = FormWindowState.Maximized

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS002_01"
        '画面名の設定
        Me.Text = "ピッキングリスト印刷"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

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

        'コンボボックス値格納ラベルを非表示にする
        Me.SeisanCycleLabel.Visible = False
        'コンボボックス値が引き継がれている場合は設定する
        If (Me.SeisanCycleLabel.Text.Equals("0") Or Me.SeisanCycleLabel.Text.Equals("1")) Then
            Me.SeisanCycleComboBox.SelectedValue = Me.SeisanCycleLabel.Text
        End If


        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '表の編集
        setDefaultValue()

        '生産日が設定済か否かを判断
        initialFlg2 = Me.seisanDateTimePicker.CustomFormat <> " " And Me.SeisanCycleComboBox.SelectedValue <> Nothing


        If initialFlg2 Then
            'フォームロード時にデフォルト値で検索実行
            Try
                ExecSearch()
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

        'タイルボタン文字表示
        setFunctionButton()

        'フォーム全体でキー入力をキャッチできるよう設定
        Me.KeyPreview = True

        '初期表示以降は入力フォーム変更時に再検索実行
        initialFlg = True

    End Sub

    ''' <summary>
    ''' 検索実行
    ''' </summary>
    Private Sub ExecSearch()
        '入力フォームの値を取得
        Dim seisanDate As String = Me.seisanDateTimePicker.Value.ToShortDateString
        Dim seisanCycle As String = Me.SeisanCycleComboBox.SelectedItem("ID").ToString

        Try
            '---検索処理---
            Dim Lg As FS002_01Logic = New FS002_01Logic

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

            Dim FS0020101Ds As DataSet = Lg.CreateFS002_01Dataset(connection, seisanDate, seisanCycle, Me.TerminalIdLabel.Text)

            If (FS0020101Ds.Tables(0).Rows.Count > 0) Then
                Me.C1C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C1")
                Me.C2C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C2")
                Me.C3C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C3")
                Me.C4C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C4")
                Me.C5C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C5")
                Me.C6C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C6")
                Me.C7C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C7")
                Me.C8C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C8")
                Me.C9C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C9")
                Me.C10C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C10")
                Me.C11C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C11")
                Me.C12C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C12")
                Me.C13C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C13")
                Me.C14C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C14")
                Me.C15C0Label.Text = FS0020101Ds.Tables(0).Rows(0).Field(Of Integer)("C15")

                Me.C1C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C1")
                Me.C2C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C2")
                Me.C3C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C3")
                Me.C4C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C4")
                Me.C5C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C5")
                Me.C6C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C6")
                Me.C7C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C7")
                Me.C8C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C8")
                Me.C9C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C9")
                Me.C10C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C10")
                Me.C11C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C11")
                Me.C12C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C12")
                Me.C13C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C13")
                Me.C14C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C14")
                Me.C15C1Label.Text = FS0020101Ds.Tables(0).Rows(1).Field(Of Integer)("C15")

                Me.C1C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C1")
                Me.C2C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C2")
                Me.C3C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C3")
                Me.C4C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C4")
                Me.C5C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C5")
                Me.C6C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C6")
                Me.C7C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C7")
                Me.C8C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C8")
                Me.C9C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C9")
                Me.C10C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C10")
                Me.C11C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C11")
                Me.C12C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C12")
                Me.C13C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C13")
                Me.C14C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C14")
                Me.C15C2Label.Text = FS0020101Ds.Tables(0).Rows(2).Field(Of Integer)("C15")
            End If
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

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

            '検索実行
            If Not initialFlg2 Then
                Me.seisanDateTimePicker.Format = DateTimePickerFormat.Long
                Me.seisanDateTimePicker.CustomFormat = ""
                initialFlg2 = Me.SeisanCycleComboBox.SelectedValue <> Nothing
            End If
            If initialFlg2 Then
                Try
                    ExecSearch()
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

            Cursor.Current = tmpCursor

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

            Dim tmpCursor As Cursor
            tmpCursor = Cursor.Current
            Cursor.Current = Cursors.WaitCursor

            If Not initialFlg2 Then
                initialFlg2 = Me.seisanDateTimePicker.CustomFormat <> " "
            End If
            If initialFlg2 Then
                '検索実行
                Try
                    ExecSearch()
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

            Cursor.Current = tmpCursor

        End If
    End Sub

    ''' <summary>
    ''' フォーム内でキーが押された場合の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS002_01Form_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown

        If initialFlg2 Then
            'Shift+F1同時押しの場合、実績チェックボックスを切り替える
            If e.Shift = True Then
                If e.KeyCode = Keys.F1 Then
                    If (Me.ResultCheckBox.Checked) Then
                        Me.ResultCheckBox.Checked = False
                    Else
                        Me.ResultCheckBox.Checked = True
                    End If
                    e.Handled = True
                    'イベント処理を抜ける
                    Exit Sub
                End If
            End If

        End If
    End Sub

    ''' <summary>
    ''' 子画面呼び出し
    ''' </summary>
    ''' <param name="kubun">区分値</param>
    ''' <param name="flg">実績か否か</param>
    Private Sub execMoveWindow(ByVal kubun As EnumCommon.FS002KUBUN, ByVal flg As Boolean)
        If initialFlg2 Then

            '子画面の戻り値を定義
            Dim info As FS002Info = New FS002Info

            '実績有無で呼び出す子画面を切り替える
            If (flg) Then
                'FS002_03呼び出し
                Dim f As New FS002_03Form()

                Select Case kubun
                    Case EnumCommon.FS002KUBUN.F1
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F2
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F3
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F4
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F5
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F6
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F7
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F8
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F9
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F10
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F11
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F12
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F13
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F14
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F15
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                End Select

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

                '01画面非表示
                Me.Hide()

                '子画面を表示
                f.ShowDialog(Me)

                'closeイベントかボタンorショトカのイベントから、子画面の戻り値を受ける
                info = f.GetReturnInfo

                '子画面インスタンスを開放する
                f.Dispose()

            Else
                'FS002_02呼び出し
                Dim f As New FS002_02Form()

                Select Case kubun
                    Case EnumCommon.FS002KUBUN.F1
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F2
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F3
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F4
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F5
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F6
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F7
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F8
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F9
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F10
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F11
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F12
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F13
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F14
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                    Case EnumCommon.FS002KUBUN.F15
                        f.KubunLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)
                        f.seisanDateTimePicker.Value = Me.seisanDateTimePicker.Value
                        f.SeisanCycleLabel.Text = Me.SeisanCycleComboBox.SelectedItem("ID").ToString
                End Select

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

                '01画面非表示
                Me.Hide()

                '子画面を表示
                f.ShowDialog(Me)

                'closeイベントかボタンorショトカのイベントから、子画面の戻り値を受ける
                info = f.GetReturnInfo

                '子画面インスタンスを開放する
                f.Dispose()
            End If

            '別の画面を呼び出すかどうかを戻り値から判定
            If (info.nextWindowFlg) Then

                '01非表示を解除
                Me.Show()

                '子画面の入力フォーム情報を反映
                Me.seisanDateTimePicker.Value = info.seisanDate
                Me.SeisanCycleComboBox.SelectedValue = info.seisanCycle
                If (info.nextWindowType.Equals("02")) Then
                    '別画面を表示（生産日、サイクル、02/03、区分から判断）
                    execMoveWindow(info.nextWindowKubun, False)
                End If
                If (info.nextWindowType.Equals("03")) Then
                    '別画面を表示（生産日、サイクル、02/03、区分から判断）
                    execMoveWindow(info.nextWindowKubun, True)
                End If
            Else

                '01画面閉じる
                Me.Close()

                ''子画面の入力フォーム情報を反映
                'Me.seisanDateTimePicker.Value = info.seisanDate
                'Me.SeisanCycleComboBox.SelectedValue = info.seisanCycle
                ''再検索実行
                'Try
                '    ExecSearch()
                'Catch ex As Exception
                '    MessageBox.Show(
                '    "再検索処理でエラーが発生しました。",
                '    "エラー",
                '    MessageBoxButtons.OK,
                '    MessageBoxIcon.Error)

                '    'メッセージを画面に出力する
                '    Me.MessageLabel.Text = "再検索処理でエラーが発生しました。"

                'End Try
            End If
        End If
    End Sub

    ''' <summary>
    ''' 初期設定
    ''' </summary>
    Private Sub setDefaultValue()

        '行名称
        Me.C1NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F1)
        Me.C2NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F2)
        Me.C3NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F3)
        Me.C4NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F4)
        Me.C5NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F5)
        Me.C6NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F6)
        Me.C7NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F7)
        Me.C8NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F8)
        Me.C9NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F9)
        Me.C10NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F10)
        Me.C11NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F11)
        Me.C12NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F12)
        Me.C13NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F13)
        Me.C14NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F14)
        Me.C15NameLabel.Text = ec.returnFS002KubunToName(EnumCommon.FS002KUBUN.F15)
        '明細部
        Me.C1C0Label.Text = 0
        Me.C2C0Label.Text = 0
        Me.C3C0Label.Text = 0
        Me.C4C0Label.Text = 0
        Me.C5C0Label.Text = 0
        Me.C6C0Label.Text = 0
        Me.C7C0Label.Text = 0
        Me.C8C0Label.Text = 0
        Me.C9C0Label.Text = 0
        Me.C10C0Label.Text = 0
        Me.C11C0Label.Text = 0
        Me.C12C0Label.Text = 0
        Me.C13C0Label.Text = 0
        Me.C14C0Label.Text = 0
        Me.C15C0Label.Text = 0

        Me.C1C1Label.Text = 0
        Me.C2C1Label.Text = 0
        Me.C3C1Label.Text = 0
        Me.C4C1Label.Text = 0
        Me.C5C1Label.Text = 0
        Me.C6C1Label.Text = 0
        Me.C7C1Label.Text = 0
        Me.C8C1Label.Text = 0
        Me.C9C1Label.Text = 0
        Me.C10C1Label.Text = 0
        Me.C11C1Label.Text = 0
        Me.C12C1Label.Text = 0
        Me.C13C1Label.Text = 0
        Me.C14C1Label.Text = 0
        Me.C15C1Label.Text = 0

        Me.C1C2Label.Text = 0
        Me.C2C2Label.Text = 0
        Me.C3C2Label.Text = 0
        Me.C4C2Label.Text = 0
        Me.C5C2Label.Text = 0
        Me.C6C2Label.Text = 0
        Me.C7C2Label.Text = 0
        Me.C8C2Label.Text = 0
        Me.C9C2Label.Text = 0
        Me.C10C2Label.Text = 0
        Me.C11C2Label.Text = 0
        Me.C12C2Label.Text = 0
        Me.C13C2Label.Text = 0
        Me.C14C2Label.Text = 0
        Me.C15C2Label.Text = 0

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
    ''' Tile1ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile1_Click(sender As Object, e As EventArgs) Handles MetroTile1.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F1) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F1, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile2ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile2_Click(sender As Object, e As EventArgs) Handles MetroTile2.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F2) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F2, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile3ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile3_Click(sender As Object, e As EventArgs) Handles MetroTile3.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F3) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F3, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile4ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile4_Click(sender As Object, e As EventArgs) Handles MetroTile4.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F4) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F4, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile5ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile5_Click(sender As Object, e As EventArgs) Handles MetroTile5.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F5) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F5, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile6ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile6_Click(sender As Object, e As EventArgs) Handles MetroTile6.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F6) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F6, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile7ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile7_Click(sender As Object, e As EventArgs) Handles MetroTile7.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F7) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F7, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile8ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile8_Click(sender As Object, e As EventArgs) Handles MetroTile8.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F8) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F8, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile9ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile9_Click(sender As Object, e As EventArgs) Handles MetroTile9.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F9) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F9, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile10ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile10_Click(sender As Object, e As EventArgs) Handles MetroTile10.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F10) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F10, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile11ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile11_Click(sender As Object, e As EventArgs) Handles MetroTile11.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F11) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F11, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile12ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile12_Click(sender As Object, e As EventArgs) Handles MetroTile12.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F12) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F12, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile13ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile13_Click(sender As Object, e As EventArgs) Handles MetroTile13.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F13) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F13, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile14ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile14_Click(sender As Object, e As EventArgs) Handles MetroTile14.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F14) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F14, Me.ResultCheckBox.Checked)
        End If
    End Sub

    ''' <summary>
    ''' Tile15ボタン押下時イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MetroTile15_Click(sender As Object, e As EventArgs) Handles MetroTile15.Click
        If checkGamenseni(EnumCommon.FS002KUBUN.F15) Then
            execMoveWindow(EnumCommon.FS002KUBUN.F15, Me.ResultCheckBox.Checked)
        End If
    End Sub


    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS002_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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
        ''情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' タイルボタン設定
    ''' </summary>
    Private Sub setFunctionButton()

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

    End Sub

    ''' <summary>
    ''' 「担当者変更画面」ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub TantoshaButton_Click(sender As Object, e As EventArgs) Handles TantoshaButton.Click
        Dim f As New FS002_01TantoshaForm()
        f.ShowDialog()

        f.Dispose()
    End Sub

    ''' <summary>
    ''' タイルボタン押下時 画面遷移確認
    ''' </summary>
    ''' <param name="kubun">区分</param>
    Public Function checkGamenseni(ByVal kubun As EnumCommon.FS002KUBUN) As Boolean
        Dim seisanDate As String = Me.seisanDateTimePicker.Value.ToShortDateString
        Dim seisanCycle As String = 0
        Dim blRtn As Boolean = False


        If initialFlg2 Then

            seisanCycle = Me.SeisanCycleComboBox.SelectedItem("ID").ToString

            Try
                '---検索処理---
                Dim Lg As FS002_01Logic = New FS002_01Logic
                Dim Mikanryosu As String = "" '得られる数値の最大数が分からないので文字型で受ける
                Mikanryosu = Lg.GetMikanryosuFS002(connection, seisanDate, seisanCycle, kubun)
                If Mikanryosu = "0" Then
                    blRtn = True
                Else
                    Dim msgrslt As DialogResult = MessageBox.Show(
                    "以前のサイクルに未完了が合計" & Mikanryosu & "本あります。" & vbCrLf & "このまま処理を進めますか？",
                    "未完了あり確認",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2)
                    If msgrslt = DialogResult.Yes Then
                        blRtn = True
                    Else
                        blRtn = False
                    End If
                End If
                Lg = Nothing
            Catch ex As Exception
                Throw ex
            End Try

        End If

        '正常終了した場合は、true画面を遷移する/false画面を遷移しない、の判断を返す
        Return blRtn

    End Function

End Class
