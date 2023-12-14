Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.Drawing
Imports System.IO
Imports System.Reflection

Public Class FS029_01Form
#Region "固定値、クラス内ローカル関数"
    '固定値
    Dim connection As New SqlClient.SqlConnection

    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "ﾁｪｯｸ,処理,受注番号,店舗名,物件名,数量,工場出荷日"

    '複数のメソッドで同じDataSetを使用する
    Dim FS02901Ds As DataSet = New DataSet("FS029_01Ds")

    '「メニューへ戻る」を押下したかどうかの判断用
    Public backMenuFlg As Boolean
    '画面表示が完了したかの判断用
    Dim displayFlg As Boolean
    '検索処理中かの判断用
    Dim nowSearching As Boolean

    '一覧 店舗名･物件名 の列幅
    Dim w1 As Integer = 0
    Dim w2 As Integer = 0

#End Region

    ''' <summary>
    ''' 初期表示
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS029_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS029_01"
        '画面名の設定
        Me.Text = "製品外注検討"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '外注先コンボボックスの初期設定
        Dim gaichuSakiDt As New FS029_01Ds.ComboBoxDtDataTable
        Dim dr = gaichuSakiDt.NewRow()
        dr("code") = 999
        dr("name") = ""
        gaichuSakiDt.Rows.Add(dr)
        dr = gaichuSakiDt.NewRow()
        dr("code") = 1
        dr("name") = "カスタマー建材工業"
        gaichuSakiDt.Rows.Add(dr)
        dr = gaichuSakiDt.NewRow()
        dr("code") = 2
        dr("name") = "蛭間木工所"
        gaichuSakiDt.Rows.Add(dr)
        Me.GaichusakiComboBox.ValueMember = "code"
        Me.GaichusakiComboBox.DisplayMember = "name"
        Me.GaichusakiComboBox.DataSource = gaichuSakiDt
        Me.GaichusakiComboBox.DropDownStyle = ComboBoxStyle.DropDownList
        Me.GaichusakiComboBox.SelectedValue = 999

        '処理コンボボックスの初期設定
        Dim shoriDt As New FS029_01Ds.ComboBoxDtDataTable
        dr = shoriDt.NewRow()
        dr("code") = 0
        dr("name") = "内製"
        shoriDt.Rows.Add(dr)
        dr = shoriDt.NewRow()
        dr("code") = 9
        dr("name") = "未処理"
        shoriDt.Rows.Add(dr)
        dr = shoriDt.NewRow()
        dr("code") = 1
        dr("name") = "外注"
        shoriDt.Rows.Add(dr)
        Me.ShoriComboBox.ValueMember = "code"
        Me.ShoriComboBox.DisplayMember = "name"
        Me.ShoriComboBox.DataSource = shoriDt
        Me.ShoriComboBox.DropDownStyle = ComboBoxStyle.DropDownList
        Me.ShoriComboBox.SelectedValue = 9

        '処理区分コンボボックスの初期設定
        Dim shoriKbnDt As New FS029_01Ds.ComboBoxDtDataTable
        dr = shoriKbnDt.NewRow()
        dr("code") = 9
        dr("name") = "未処理"
        shoriKbnDt.Rows.Add(dr)
        dr = shoriKbnDt.NewRow()
        dr("code") = 1
        dr("name") = "処理済"
        shoriKbnDt.Rows.Add(dr)
        Me.ShoriKbnComboBox.ValueMember = "code"
        Me.ShoriKbnComboBox.DisplayMember = "name"
        Me.ShoriKbnComboBox.DataSource = shoriKbnDt
        Me.ShoriKbnComboBox.DropDownStyle = ComboBoxStyle.DropDownList
        Me.ShoriKbnComboBox.SelectedValue = 9

        '---DataGridViewの設定を変更---
        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
        For i = 0 To DataGridView1.Columns.Count - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i
        'DataGridViewの横幅を自動調整（処理が重くなる要因）
        Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        '行ヘッダ（左端）の設定
        Me.DataGridView1.RowHeadersVisible = True 'False
        Me.DataGridView1.RowHeadersWidth = 20
        Me.DataGridView1.RowHeadersDefaultCellStyle.BackColor = SystemColors.Control
        '行追加・削除・編集不可
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        '｢ﾁｪｯｸ｣･｢処理｣以外は編集不可
        Me.DataGridView1.ReadOnly = False
        CType(Me.DataGridView1.Columns("SalesordernoDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).ReadOnly = True
        CType(Me.DataGridView1.Columns("TenponameDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).ReadOnly = True
        CType(Me.DataGridView1.Columns("OrdersubjectDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).ReadOnly = True
        CType(Me.DataGridView1.Columns("SuryoDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).ReadOnly = True
        CType(Me.DataGridView1.Columns("ShukkadateDataGridViewTextBoxColumn"), DataGridViewTextBoxColumn).ReadOnly = True
        '列の幅の変更不可
        Me.DataGridView1.AllowUserToResizeColumns = False
        '行の幅の変更不可
        Me.DataGridView1.AllowUserToResizeRows = False
        'ヘッダの改行なし
        Me.DataGridView1.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False
        'セルの書式
        Me.DataGridView1.Columns("SuryoDataGridViewTextBoxColumn").DefaultCellStyle.Format = "N0"
        'セルの罫線
        Me.DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        Me.DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        Me.DataGridView1.GridColor = Color.Silver

        '処理済・未処理件数の取得
        Dim Lg As FS029_01Logic = New FS029_01Logic
        Me.ShorisumiLabel.Text = Lg.SelectFS029_01ShoriNum(connection, "済", Me.GaichusakiComboBox.SelectedValue.ToString())
        Me.MishoriLabel.Text = Lg.SelectFS029_01ShoriNum(connection, "未", Me.GaichusakiComboBox.SelectedValue.ToString())

        '---画面表示の完了---
        displayFlg = True

    End Sub

    ''' <summary>
    ''' 外注先コンボボックス変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub GaichusakiComboBox_SelectedValueChanged(sender As Object, e As EventArgs) Handles GaichusakiComboBox.SelectedValueChanged
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ
        '一覧を再表示する
        Call DispIchiran()
        SetColumnWidth()
        SetKensuLabelPos()
    End Sub

    ''' <summary>
    ''' 未/済コンボボックス変更時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ShoriKbnComboBox_SelectedValueChanged(sender As Object, e As EventArgs) Handles ShoriKbnComboBox.SelectedValueChanged
        If displayFlg = False Then Exit Sub '画面初期表示中の場合は処理をスキップ

        '一覧を再表示する
        Call DispIchiran()
        SetColumnWidth()
        SetKensuLabelPos()

        '「処理済」選択時、一覧のラジオボタン･チェックボックス及び変更ボタン･確定ボタンを無効化する
        Dim enbl As Boolean = False
        If Me.ShoriKbnComboBox.SelectedValue <> 9 Then
            enbl = True
        End If
        CType(Me.DataGridView1.Columns("CheckvalDataGridViewTextBoxColumn"), DataGridViewCheckBoxColumn).ReadOnly = enbl
        CType(Me.DataGridView1.Columns("ShorivalDataGridViewTextBoxColumn"), FS029RegMethodSelecterColumn).ReadOnly = enbl
        Me.HenkoButton.Enabled = Not enbl
        Me.KakuteiButton.Enabled = Not enbl

    End Sub

    ''' <summary>
    ''' 変更ボタンクリック時
    ''' 　選択された行の｢処理｣の値を変更する
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub HenkoButton_Click(sender As Object, e As EventArgs) Handles HenkoButton.Click

        '一覧表示件数＝０の場合、処理しない
        If Me.DataGridView1.Rows.Count <= 0 Then Exit Sub

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        Dim shoriKbn As String = Me.ShoriComboBox.SelectedValue.ToString()
        'チェックボックスによる選択行を処理
        For i As Integer = 0 To Me.DataGridView1.Rows.Count - 1
            If Me.DataGridView1.Rows(i).Cells.Item("CheckvalDataGridViewTextBoxColumn").Value = True Then
                Me.DataGridView1.Rows(i).Cells.Item("ShorivalDataGridViewTextBoxColumn").Value = shoriKbn
            End If
        Next
        '行選択よる選択行を処理
        For Each r As DataGridViewRow In Me.DataGridView1.SelectedRows
            r.Cells.Item("ShorivalDataGridViewTextBoxColumn").Value = shoriKbn
        Next

        'カーソルを通常状態とする
        Cursor.Current = Cursors.Default

    End Sub

    ''' <summary>
    ''' 確定ボタンクリック時
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub KakuteiButton_Click(sender As Object, e As EventArgs) Handles KakuteiButton.Click

        '一覧表示件数＝０の場合、処理しない
        If Me.DataGridView1.Rows.Count <= 0 Then Exit Sub

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        Dim Lg As FS029_01Logic = New FS029_01Logic
        Try
            Dim inputs As FS029_01Inputs = New FS029_01Inputs(Me.TerminalIdLabel.Text)
            '更新対象の受注番号を取得する
            For i As Integer = 0 To Me.DataGridView1.Rows.Count - 1
                If Not Me.DataGridView1.Rows(i).Cells("ShorivalDataGridViewTextBoxColumn").Value.ToString().Equals("9") Then
                    inputs.Add(Me.DataGridView1.Rows(i).Cells("SalesordernoDataGridViewTextBoxColumn").Value.ToString(),
                               Me.DataGridView1.Rows(i).Cells("ShorivalDataGridViewTextBoxColumn").Value.ToString())
                End If
            Next
            '受注残明細.外注方針の更新
            If 0 <= inputs.Count Then
                Lg.UpdateGaichuHoshin(connection, inputs)
            End If

        Catch ex As Exception
            MessageBox.Show("更新時にエラーが発生しました。処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "更新時にエラーが発生しました。処理を中断します。"

        Finally
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default
        End Try

        '一覧を再表示する
        Call DispIchiran()
        SetColumnWidth()
        SetKensuLabelPos()

    End Sub

    ''' <summary>
    ''' 絞り込み条件に合致するデータを検索し、一覧に表示する
    ''' </summary>
    Private Sub DispIchiran()

        If nowSearching Then Exit Sub
        nowSearching = True

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor

        '絞り込み条件を格納
        Dim Gaichusaki As String = Me.GaichusakiComboBox.SelectedValue.ToString() '外注先コード
        Dim shoriKbn As String = Me.ShoriKbnComboBox.SelectedValue.ToString()     '処理区分(未/済)

        Dim Lg As FS029_01Logic = New FS029_01Logic
        Try
            '---検索処理---
            FS02901Ds = Lg.CreateFS029_01Dataset(connection, Gaichusaki, shoriKbn)

            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = FS02901Ds.Tables("FS029_01Dt")

            '処理済・未処理件数の取得
            Me.ShorisumiLabel.Text = Lg.SelectFS029_01ShoriNum(connection, "済", Me.GaichusakiComboBox.SelectedValue.ToString())
            Me.MishoriLabel.Text = Lg.SelectFS029_01ShoriNum(connection, "未", Me.GaichusakiComboBox.SelectedValue.ToString())

            '列幅再調整
            Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            w1 = Me.DataGridView1.Columns(3).Width
            w2 = Me.DataGridView1.Columns(4).Width
            '初期状態で行選択しない
            If 0 < Me.DataGridView1.Rows.Count Then Me.DataGridView1.Rows(0).Selected = False

        Catch ex As Exception
            MessageBox.Show("検索時にエラーが発生しました。処理を中断します。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "検索時にエラーが発生しました。処理を中断します。"

        Finally
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default
            nowSearching = False

        End Try

    End Sub

    ''' <summary>
    ''' 一覧列幅の再設定
    ''' </summary>
    Private Sub SetColumnWidth()
        '列幅再調整
        Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None
        Me.DataGridView1.Columns(0).Width = 45  'チェックボックス列
        Me.DataGridView1.Columns(0).Resizable = DataGridViewTriState.False
        Me.DataGridView1.Columns(1).Width = 168 'ラジオボタン列
        Me.DataGridView1.Columns(1).Resizable = DataGridViewTriState.False
        Me.DataGridView1.Columns(3).Width = w1 '店舗名列
        Me.DataGridView1.Columns(3).Resizable = DataGridViewTriState.False
        Me.DataGridView1.Columns(4).Width = w2 '物件名列
        Me.DataGridView1.Columns(4).Resizable = DataGridViewTriState.False
    End Sub

    ''' <summary>
    ''' 処理済･未処理件数の表示位置を設定する
    ''' </summary>
    Private Sub SetKensuLabelPos()
        Dim w As Integer = Me.DataGridView1.RowHeadersWidth
        For i As Integer = 0 To 6
            w = w + Me.DataGridView1.Columns(i).Width
        Next
        Me.ShorisumiLabel.Left = Me.DataGridView1.Left + w - Me.ShorisumiLabel.Width
        Me.MetroLabel5.Left = Me.ShorisumiLabel.Left - 70
        Me.MishoriLabel.Left = Me.DataGridView1.Left + w - Me.MishoriLabel.Width
        Me.MetroLabel6.Left = Me.MishoriLabel.Left - 70
    End Sub

    ''' <summary>
    ''' 一覧「処理」ラジオボタン関連処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        '行･列ヘッダは処理しない
        If e.RowIndex < 0 Or e.ColumnIndex < 0 Then
            Return
        End If
        Me.DataGridView1.Rows(e.RowIndex).Cells(1).Selected = True
        Me.DataGridView1.BeginEdit(False)
        SendKeys.Send("{F2}")
    End Sub
    Private Sub DataGridView1_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit
        '行･列ヘッダは処理しない
        If e.RowIndex < 0 Or e.ColumnIndex < 0 Then
            Return
        End If
        'ラジオボタン列の選択値を保存する
        If e.ColumnIndex = 1 Then
            Dim dv As DataGridView = CType(sender, DataGridView)
            dv.Rows(e.RowIndex).Cells(1).Value = DirectCast(dv.Rows(e.RowIndex).Cells.Item("ShorivalDataGridViewTextBoxColumn"), RegMethodSelecterCell).CurrentValue
        End If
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
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS029_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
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

End Class

'カスタム列クラス
Public Class FS029RegMethodSelecterColumn
    Inherits DataGridViewColumn

    Public Sub New()
        MyBase.New(New RegMethodSelecterCell())
    End Sub

    Public Overrides Function Clone() As Object
        Dim col As FS029RegMethodSelecterColumn = DirectCast(MyBase.Clone(), FS029RegMethodSelecterColumn)
        Return col
    End Function

    Public Overrides Property CellTemplate() As DataGridViewCell
        Get
            Return MyBase.CellTemplate
        End Get
        Set(ByVal value As DataGridViewCell)

            ' Ensure that the cell used for the template is a CalendarCell.
            If (value IsNot Nothing) AndAlso
                Not value.GetType().IsAssignableFrom(GetType(RegMethodSelecterCell)) _
                Then
                Throw New InvalidCastException("RegMethodSelecterCellオブジェクトを指定してください。")
            End If
            MyBase.CellTemplate = value

        End Set
    End Property

End Class

'カスタムセルクラス
Public Class RegMethodSelecterCell
    Inherits DataGridViewTextBoxCell

    Private SelImg00 As Image
    Private SelImg09 As Image
    Private SelImg01 As Image
    Private SelImg88 As Image
    Private rms As RegMethodSelecterEditingControl

    Public Sub New()

        '現在実行中のアセンブリを取得
        Dim assm As System.Reflection.Assembly = Assembly.GetExecutingAssembly()
        Dim stream As System.IO.Stream = Nothing
        Dim length As Integer = 0
        Dim reader As BinaryReader = Nothing
        Dim memoryStream As MemoryStream = Nothing

        'アセンブリから「◎内製 ○未処理 ○外注」の画像イメージを取得
        stream = assm.GetManifestResourceStream("TJMDesign.Fpi.FpiSystem.FS029_sel00.bmp")
        With stream
            length = CInt(stream.Length)
            reader = New BinaryReader(stream)
            memoryStream = New MemoryStream(length)
            memoryStream.Write(reader.ReadBytes(length), 0, length)
            SelImg00 = Bitmap.FromStream(memoryStream)
        End With

        'アセンブリから「○内製 ◎未処理 ○外注」の画像イメージを取得
        stream = assm.GetManifestResourceStream("TJMDesign.Fpi.FpiSystem.FS029_sel09.bmp")
        With stream
            length = CInt(stream.Length)
            reader = New BinaryReader(stream)
            memoryStream = New MemoryStream(length)
            memoryStream.Write(reader.ReadBytes(length), 0, length)
            SelImg09 = Bitmap.FromStream(memoryStream)
        End With

        'アセンブリから「○内製 ○未処理 ◎外注」の画像イメージを取得
        stream = assm.GetManifestResourceStream("TJMDesign.Fpi.FpiSystem.FS029_sel01.bmp")
        With stream
            length = CInt(stream.Length)
            reader = New BinaryReader(stream)
            memoryStream = New MemoryStream(length)
            memoryStream.Write(reader.ReadBytes(length), 0, length)
            SelImg01 = Bitmap.FromStream(memoryStream)
        End With

        'アセンブリから「○内製 ○未処理 ○外注」の画像イメージを取得
        stream = assm.GetManifestResourceStream("TJMDesign.Fpi.FpiSystem.FS029_sel88.bmp")
        With stream
            length = CInt(stream.Length)
            reader = New BinaryReader(stream)
            memoryStream = New MemoryStream(length)
            memoryStream.Write(reader.ReadBytes(length), 0, length)
            SelImg88 = Bitmap.FromStream(memoryStream)
        End With

    End Sub

    Public Overrides Sub InitializeEditingControl(ByVal rowIndex As Integer,
                                                  ByVal initialFormattedValue As Object,
                                                  ByVal dataGridViewCellStyle As DataGridViewCellStyle)

        ' Set the value of the editing control to the current cell value.
        MyBase.InitializeEditingControl(rowIndex,
                                        initialFormattedValue,
                                        dataGridViewCellStyle)

        Dim ctl As RegMethodSelecterEditingControl =
            TryCast(DataGridView.EditingControl, RegMethodSelecterEditingControl)
        ' Use the default row value when Value property is null.
        Try
            If ctl IsNot Nothing Then
                If (Me.Value Is Nothing) Then
                    ctl.value = CType(Me.DefaultNewRowValue, Integer)
                Else
                    ctl.value = CType(Me.Value, Integer)
                End If
                rms = ctl
            End If

        Catch ex As Exception

        End Try

    End Sub

    Public ReadOnly Property CurrentValue() As Integer
        Get
            If Not IsNothing(rms) Then
                Return rms.value
            Else
                Return 0
            End If
        End Get
    End Property

    Public Overrides ReadOnly Property EditType() As Type
        Get
            ' Return the type of the editing control that CalendarCell uses.
            Return GetType(RegMethodSelecterEditingControl)
        End Get
    End Property

    Public Overrides ReadOnly Property ValueType() As Type
        Get
            ' Return the type of the value that CalendarCell contains.
            Return GetType(Integer)
        End Get
    End Property

    Public Overrides ReadOnly Property DefaultNewRowValue() As Object
        Get
            ' Use the current date and time as the default value.
            Return 0
        End Get
    End Property

    Protected Overrides Sub Paint(ByVal graphics As Graphics,
                                  ByVal clipBounds As Rectangle,
                                  ByVal cellBounds As Rectangle,
                                  ByVal rowIndex As Integer,
                                  ByVal cellState As DataGridViewElementStates,
                                  ByVal value As Object,
                                  ByVal formattedValue As Object,
                                  ByVal errorText As String,
                                  ByVal cellStyle As DataGridViewCellStyle,
                                  ByVal advancedBorderStyle As DataGridViewAdvancedBorderStyle,
                                  ByVal paintParts As DataGridViewPaintParts)

        MyBase.Paint(graphics, clipBounds, cellBounds,
                     rowIndex, cellState, value,
                     "", errorText, cellStyle,
                     advancedBorderStyle, paintParts)

        Dim currentImage As Image = Nothing
        Try
            If formattedValue = 0 Then
                currentImage = SelImg00
            ElseIf formattedValue = 9 Then
                currentImage = SelImg09
            Else
                currentImage = SelImg01
            End If
            If Not (currentImage Is Nothing) Then
                '非エディットモード時のラジオボタンを描画する
                graphics.DrawImage(currentImage, cellBounds.Left + 2, cellBounds.Top + 2, currentImage.Width, currentImage.Height)
            End If

        Catch ex As Exception
            currentImage = SelImg88
            graphics.DrawImage(currentImage, cellBounds.Left + 2, cellBounds.Top + 2, currentImage.Width, currentImage.Height)

        End Try

    End Sub

End Class

'編集に使用するコントロールのインターフェイス
Class RegMethodSelecterEditingControl
    Inherits FS029MethodSelecter
    Implements IDataGridViewEditingControl

    Private dataGridViewControl As DataGridView
    Private valueIsChanged As Boolean = False
    Private rowIndexNum As Integer

    Public Sub New()
        Me.value = 0
    End Sub

    Public Property EditingControlFormattedValue() As Object _
        Implements IDataGridViewEditingControl.EditingControlFormattedValue
        Get
            Return Me.value
        End Get
        Set(ByVal value As Object)
            Try
                ' This will throw an exception of the string is 
                ' null, empty, or not in the format of a date.
                Me.value = CInt(value)
            Catch
                ' In the case of an exception, just use the default
                ' value so we're not left with a null value.
                Me.value = 0
            End Try
        End Set
    End Property

    Public Function GetEditingControlFormattedValue(ByVal context As DataGridViewDataErrorContexts) As Object _
        Implements IDataGridViewEditingControl.GetEditingControlFormattedValue
        'Return Me.Value.ToShortDateString()
        Return Me.value
    End Function

    Public Sub ApplyCellStyleToEditingControl(ByVal dataGridViewCellStyle As DataGridViewCellStyle) _
        Implements IDataGridViewEditingControl.ApplyCellStyleToEditingControl
        Me.Font = dataGridViewCellStyle.Font
        Me.ForeColor = dataGridViewCellStyle.ForeColor
        Me.BackColor = dataGridViewCellStyle.BackColor
    End Sub

    Public Property EditingControlRowIndex() As Integer _
        Implements IDataGridViewEditingControl.EditingControlRowIndex
        Get
            Return rowIndexNum
        End Get
        Set(ByVal value As Integer)
            rowIndexNum = value
        End Set
    End Property

    Public Function EditingControlWantsInputKey(ByVal key As Keys, ByVal dataGridViewWantsInputKey As Boolean) As Boolean _
        Implements IDataGridViewEditingControl.EditingControlWantsInputKey
        '' Let the RegMethodSelecter handle the keys listed.
        'Select Case key And Keys.KeyCode
        '    Case Keys.Left, Keys.Right
        '        Return True
        '    Case Else
        '        Return Not dataGridViewWantsInputKey
        'End Select
        Return Not dataGridViewWantsInputKey
    End Function

    Public Sub PrepareEditingControlForEdit(ByVal selectAll As Boolean) _
        Implements IDataGridViewEditingControl.PrepareEditingControlForEdit
        ' No preparation needs to be done.
    End Sub

    Public ReadOnly Property RepositionEditingControlOnValueChange() As Boolean _
        Implements IDataGridViewEditingControl.RepositionEditingControlOnValueChange
        Get
            Return False
        End Get
    End Property

    Public Property EditingControlDataGridView() As DataGridView _
        Implements IDataGridViewEditingControl.EditingControlDataGridView
        Get
            Return dataGridViewControl
        End Get
        Set(ByVal value As DataGridView)
            dataGridViewControl = value
        End Set
    End Property

    Public Property EditingControlValueChanged() As Boolean _
        Implements IDataGridViewEditingControl.EditingControlValueChanged
        Get
            Return valueIsChanged
        End Get
        Set(ByVal value As Boolean)
            valueIsChanged = value
        End Set
    End Property

    Public ReadOnly Property EditingControlCursor() As Cursor _
        Implements IDataGridViewEditingControl.EditingPanelCursor

        Get
            Return MyBase.Cursor
        End Get
    End Property

    Protected Overrides Sub OnValueChanged(ByVal eventargs As EventArgs)
        ' Notify the DataGridView that the contents of the cell have changed.
        valueIsChanged = True
        Me.EditingControlDataGridView.NotifyCurrentCellDirty(True)
        MyBase.OnValueChanged(eventargs)
    End Sub

End Class
