Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.ComponentModel

Public Class FS021_03Form
#Region "固定値、クラス内ローカル関数"
    'CSVのヘッダーに用いる列名（カンマ区切り）
    Const FILE_NAME_FORMAT = "{0}.csv"
    Public HEADERNAMESTRcsv As String

    'CSVのヘッダーに用いる列名（カンマ区切り）縁張CSV
    Const FILE_NAME_FORMAT_HOMAG = "{0}_{1}_{2}.csv"

    '固定値
    Dim connection As New SqlClient.SqlConnection

    '入力チェック出力対象文言
    Dim inputsMessage As New System.Text.StringBuilder()

    Dim Mc As MessageCommon = New MessageCommon

    '親加工情報の有無
    Dim oyaInfoExistsflg As Boolean = False
    '子加工情報の有無
    Dim koInfoExistsflg As Boolean = False

    'メニューへボタン
    Dim MyOwner As TJMDesign.Fpi.FpiSystem.FS021_01Form

    '親品目コード
    Public oyaItemno As String = ""

    '初期設定時
    Dim initSettei1 As Boolean = True

    'CSV出力パス（シンクCSV）
    Dim FS021_CSV_Export_FolderPass As String = ""

    'CSV出力パス（縁張CSV）
    Dim FS021_Homag_CSV_Export_FolderPass As String = ""
    
    '「メニューへ戻る」を押下したかどうかの判断用
    Public backMenuFlg As Boolean = False

    ' 別画面呼び出し有無
    Public nextWindowFlg As Boolean

    'SINKcsv出力バッチファイル
    Dim SINKcsvBatchFile As String = ""

#End Region

    ''' <summary>
    ''' ShowDialogで渡された親を取得する
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Public Overloads Function ShowDialog(owner As IWin32Window) As DialogResult
        MyOwner = CType(owner, TJMDesign.Fpi.FpiSystem.FS021_01Form)
        Return Me.ShowDialog()
    End Function

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS021_03Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        '初期表示開始
        initSettei1 = True
        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS021_03"
        '画面名の設定
        Me.Text = "ワークトップ 親-子 加工情報修正" '（画面ID：FS021_03）"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '【App.Config】からCSV出力パスを取得する。
        FS021_CSV_Export_FolderPass = ConfigurationManager.AppSettings("FS021_CSV_Export_FolderPass")
        FS021_Homag_CSV_Export_FolderPass = ConfigurationManager.AppSettings("FS021_Homag_CSV_Export_FolderPass")

        '---Comboboxに初期値を設定---
        '複数のメソッドで同じDataSetを使用する
        Dim FS02103Ds As DataSet = New DataSet("FS021_03Ds")
        Dim Lg As FS021_03Logic = New FS021_03Logic

        'カーソルを待機状態とする
        Cursor.Current = Cursors.WaitCursor
        Try
            '--選択肢：シンク型番--
            FS02103Ds = Lg.GetSinkmstdt(connection, FS02103Ds)
            Sink1ComboBox.DataSource = FS02103Ds.Tables("FS021_03SinkDt")
            Sink1ComboBox.DisplayMember = "sink_no"
            Sink1ComboBox.ValueMember = "sink_no"
            Sink2ComboBox.DataSource = FS02103Ds.Tables("FS021_03Sink2Dt")
            Sink2ComboBox.DisplayMember = "sink_no"
            Sink2ComboBox.ValueMember = "sink_no"

            '--選択肢：仕上げカラー--
            FS02103Ds = Lg.GetShiagecolorDt(connection, FS02103Ds)
            FrontcolorComboBox.DataSource = FS02103Ds.Tables("FS021_03ShiageColorDt")
            FrontcolorComboBox.DisplayMember = "shiage_color_name"
            FrontcolorComboBox.ValueMember = "shiage_color_no"
            BackcolorComboBox.DataSource = FS02103Ds.Tables("FS021_03ShiageColor2Dt")
            BackcolorComboBox.DisplayMember = "shiage_color_name"
            BackcolorComboBox.ValueMember = "shiage_color_no"
            LeftcolorComboBox.DataSource = FS02103Ds.Tables("FS021_03ShiageColor3Dt")
            LeftcolorComboBox.DisplayMember = "shiage_color_name"
            LeftcolorComboBox.ValueMember = "shiage_color_no"
            RightcolorComboBox.DataSource = FS02103Ds.Tables("FS021_03ShiageColor4Dt")
            RightcolorComboBox.DisplayMember = "shiage_color_name"
            RightcolorComboBox.ValueMember = "shiage_color_no"

            OmotecolorComboBox.DataSource = FS02103Ds.Tables("FS021_03ShiageColor5Dt")
            OmotecolorComboBox.DisplayMember = "shiage_color_name"
            OmotecolorComboBox.ValueMember = "shiage_color_no"
            UracolorComboBox.DataSource = FS02103Ds.Tables("FS021_03ShiageColor6Dt")
            UracolorComboBox.DisplayMember = "shiage_color_name"
            UracolorComboBox.ValueMember = "shiage_color_no"

            '--選択肢：基材種ー--
            FS02103Ds = Lg.GetKizaisyumDt(connection, FS02103Ds)
            KizaisyuComboBox.DataSource = FS02103Ds.Tables("FS021_03KizaisyumDt")
            KizaisyuComboBox.DisplayMember = "kizai_syu"
            KizaisyuComboBox.ValueMember = "kizai_syu"
            KizaisyuCheckBox.Checked = False
            KizaisyuComboBox.Enabled = False

            '--選択肢：ABS属性ー--
            FS02103Ds = Lg.GetABSZokuseiDt(connection, FS02103Ds)
            Me.ABSComboBox.DataSource = FS02103Ds.Tables("FS021_03ABSZokuseiDt")
            Me.ABSComboBox.DisplayMember = "abs_zokusei"
            Me.ABSComboBox.ValueMember = "abs_zokusei"

        Catch ex As Exception
            MessageBox.Show(
                "コンボボックス生成時にエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "コンボボックス生成時にエラーが発生しました。"
        End Try

        '--選択肢：木目方向--
        Dim MokumeComboBoxDataTable As New FS021_03Ds.FS021_03MokumeDtDataTable
        Dim DataRow1 = MokumeComboBoxDataTable.NewRow()
        DataRow1("mokume_houkou_no") = 0
        DataRow1("mokume_houkou_name") = "タテ（無地）"
        MokumeComboBoxDataTable.Rows.Add(DataRow1)
        Dim DataRow2 = MokumeComboBoxDataTable.NewRow()
        DataRow2("mokume_houkou_no") = 1
        DataRow2("mokume_houkou_name") = "ヨコ"
        MokumeComboBoxDataTable.Rows.Add(DataRow2)
        '追加分を反映する
        MokumeComboBoxDataTable.AcceptChanges()

        '表示される値はDataTableのValue列
        Me.MokumeComboBox.DisplayMember = "mokume_houkou_name"
        '対応する値はDataTableのID列
        Me.MokumeComboBox.ValueMember = "mokume_houkou_no"
        'コンボボックスのDataSourceにDataTableを割り当てる
        Me.MokumeComboBox.DataSource = MokumeComboBoxDataTable

        '入力コントロールのプロパティを設定する
        setControlprop()

        MyOwner.nextWindowFlg = False

        '---修正前の親加工情報を表示する---
        oyaInfoExistsflg = False
        setOyaworktopDt(Lg, FS02103Ds)
        If oyaInfoExistsflg Then
            '---修正前の子加工情報を表示する---　
            koInfoExistsflg = False
            setKoworktopDt(Lg, FS02103Ds)
            If koInfoExistsflg Then

                'Sink1を最初にフォーカスする
                Me.Sink1ComboBox.Focus()
            End If
        End If

        'Sink1を最初にフォーカスする
        Me.Activate()
        Me.Sink1ComboBox.Focus()

        'カーソルを通常状態とする
        Cursor.Current = Cursors.Default
        '初期表示終了
        initSettei1 = False
    End Sub

    ''' <summary>
    ''' 親オーダー情報を画面表示する（初期表示）
    ''' </summary>
    ''' <param name="lg">FS021_03Logic</param>
    ''' <param name="ds">select結果が格納されたデータセット</param>
    Private Sub setOyaworktopDt(ByVal Lg As FS021_03Logic, ByVal ds As DataSet)
        Try
            '--親加工情報--
            ds = Lg.GetOyaworktopDt(connection, ds, OyaOrderNoTextBox.Text)
            If (ds.Tables("FS021_03OyaworktopDt").Rows.Count > 0) Then
                oyaInfoExistsflg = True
                Me.Sink1lwTextBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Decimal)("sink_1_lw").ToString()
                Me.Sink1rwTextBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Decimal)("sink_1_rw").ToString()
                Me.Sink1fdTextBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Decimal)("sink_1_fd").ToString()
                Me.Sink2lwTextBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Decimal)("sink_2_lw").ToString()
                Me.Sink2rwTextBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Decimal)("sink_2_rw").ToString()
                Me.Sink2fdTextBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Decimal)("sink_2_fd").ToString()

                Me.Sink1ComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of String)("sink_1")
                Me.Sink2ComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of String)("sink_2")
                Me.CooktopComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("cooktop").ToString()
                Me.JosuComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("j_osu").ToString()
                Me.JmesuComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("j_mesu").ToString()
                Me.BjosuComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("bj_osu").ToString()
                Me.BjmesuComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("bj_mesu").ToString()
                Me.SjComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("sj").ToString()
                Me.TomeCodeComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("tome").ToString()
                Me.KirikakiComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("kirikaki").ToString()
                Me.HokaanaComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("hoka_ana").ToString()
                Me.DaenComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("daen").ToString()
                Me.TebariComboBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("tebari").ToString()
                Me.CutzokuseiTextBox.Text = ds.Tables("FS021_03OyaworktopDt").Rows(0).Field(Of Byte)("cut_zokusei").ToString()
            Else
                MessageBox.Show(
                "親加工情報を取得できませんでした。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
                'メッセージを画面に出力する
                Me.MessageLabel.Text = "親加工情報を取得できませんでした。"
            End If
        Catch ex As Exception
            MessageBox.Show(
                "親加工情報取得時にエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "親加工情報取得時にエラーが発生しました。"
        End Try

    End Sub

    ''' <summary>
    ''' 子オーダー情報を画面表示する（初期表示）
    ''' </summary>
    ''' <param name="lg">FS021_03Logic</param>
    ''' <param name="ds">select結果が格納されたデータセット</param>
    Private Sub setKoworktopDt(ByVal Lg As FS021_03Logic, ByVal ds As DataSet)
        Try
            '--子加工情報--
            ds = Lg.GetKoworktopDt(connection, ds, KoOrderNoTextBox.Text)
            If (ds.Tables("FS021_03KoworktopDt").Rows.Count > 0) Then
                koInfoExistsflg = True
                Me.MainlTextBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of Decimal)("main_l").ToString()
                Me.MaindTextBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of Decimal)("main_d").ToString()
                Me.MaintTextBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of Decimal)("main_t").ToString()
                Me.MokumeComboBox.SelectedValue = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of Byte)("mokume").ToString()
                Me.MokumeComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("mokume_name")
                Me.FrontbackerComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of Byte)("front_backer").ToString()
                Me.BackbackerComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of Byte)("back_backer").ToString()
                Me.LeftbackerComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of Byte)("left_backer").ToString()
                Me.RightbackerComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of Byte)("right_backer").ToString()
                Me.FrontcolorComboBox.SelectedValue = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("front_color")
                Me.FrontcolorComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("front_color_name")
                Me.BackcolorComboBox.SelectedValue = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("back_color")
                Me.BackcolorComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("back_color_name")
                Me.LeftcolorComboBox.SelectedValue = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("left_color")
                Me.LeftcolorComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("left_color_name")
                Me.RightcolorComboBox.SelectedValue = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("right_color")
                Me.RightcolorComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("right_color_name")
                Me.OmotecolorComboBox.SelectedValue = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("omote_color")
                Me.OmotecolorComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("omote_color_name")
                Me.UracolorComboBox.SelectedValue = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("ura_color")
                Me.UracolorComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("ura_color_name")
                Me.KizaisyuComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("kizai_syu")

                'ABS属性
                Me.ABSComboBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("abs_zokusei")
                Me.ABSFrontTextBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("abs_front_color")
                Me.ABSBackTextBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("abs_back_color")
                Me.ABSLeftTextBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("abs_left_color")
                Me.ABSRightTextBox.Text = ds.Tables("FS021_03KoworktopDt").Rows(0).Field(Of String)("abs_right_color")
            Else
                MessageBox.Show(
                "子加工情報を取得できませんでした。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
                'メッセージを画面に出力する
                Me.MessageLabel.Text = "子加工情報を取得できませんでした。"
            End If
        Catch ex As Exception
            MessageBox.Show(
                "子加工情報取得時にエラーが発生しました。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "子加工情報取得時にエラーが発生しました。"
        End Try

    End Sub

    ''' <summary>
    ''' 入力コントロールのプロパティを設定する
    ''' </summary>
    Private Sub setControlprop()

        'テキスト編集可とする
        Me.MokumeComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.MokumeComboBox.SelectedIndex = 0
        Me.MokumeComboBox.ForeColor = Color.Black
        Me.FrontbackerComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.BackbackerComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.LeftbackerComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.RightbackerComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.FrontbackerComboBox.SelectedIndex = 2
        Me.BackbackerComboBox.SelectedIndex = 2
        Me.LeftbackerComboBox.SelectedIndex = 2
        Me.RightbackerComboBox.SelectedIndex = 2
        Me.FrontbackerComboBox.ForeColor = Color.Black
        Me.BackbackerComboBox.ForeColor = Color.Black
        Me.LeftbackerComboBox.ForeColor = Color.Black
        Me.RightbackerComboBox.ForeColor = Color.Black

        Me.JosuComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.JosuComboBox.SelectedIndex = 0
        Me.JmesuComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.JmesuComboBox.SelectedIndex = 0
        Me.BjosuComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.BjosuComboBox.SelectedIndex = 0
        Me.BjmesuComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.BjmesuComboBox.SelectedIndex = 0
        Me.CooktopComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.CooktopComboBox.SelectedIndex = 0
        Me.SjComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.SjComboBox.SelectedIndex = 0
        Me.TomeCodeComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.TomeCodeComboBox.SelectedIndex = 0
        Me.KirikakiComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.KirikakiComboBox.SelectedIndex = 0
        Me.HokaanaComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.HokaanaComboBox.SelectedIndex = 0
        Me.DaenComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.DaenComboBox.SelectedIndex = 0
        Me.TebariComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.TebariComboBox.SelectedIndex = 0

        Me.JosuComboBox.ForeColor = Color.Black
        Me.JmesuComboBox.ForeColor = Color.Black
        Me.BjosuComboBox.ForeColor = Color.Black
        Me.BjmesuComboBox.ForeColor = Color.Black
        Me.CooktopComboBox.ForeColor = Color.Black
        Me.SjComboBox.ForeColor = Color.Black
        Me.TomeCodeComboBox.ForeColor = Color.Black
        Me.KirikakiComboBox.ForeColor = Color.Black
        Me.HokaanaComboBox.ForeColor = Color.Black
        Me.DaenComboBox.ForeColor = Color.Black
        Me.TebariComboBox.ForeColor = Color.Black

        Me.FrontcolorComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.FrontcolorComboBox.SelectedIndex = -1
        Me.FrontcolorComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
        Me.FrontcolorComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        Me.FrontcolorComboBox.ForeColor = Color.Black

        Me.BackcolorComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.BackcolorComboBox.SelectedIndex = -1
        Me.BackcolorComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
        Me.BackcolorComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        Me.BackcolorComboBox.ForeColor = Color.Black

        Me.LeftcolorComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.LeftcolorComboBox.SelectedIndex = -1
        Me.LeftcolorComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
        Me.LeftcolorComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        Me.LeftcolorComboBox.ForeColor = Color.Black

        Me.RightcolorComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.RightcolorComboBox.SelectedIndex = -1
        Me.RightcolorComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
        Me.RightcolorComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        Me.RightcolorComboBox.ForeColor = Color.Black

        Me.OmotecolorComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.OmotecolorComboBox.SelectedIndex = -1
        Me.OmotecolorComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
        Me.OmotecolorComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        Me.OmotecolorComboBox.ForeColor = Color.Black

        Me.UracolorComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.UracolorComboBox.SelectedIndex = -1
        Me.UracolorComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
        Me.UracolorComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        Me.UracolorComboBox.ForeColor = Color.Black

        Me.Sink1ComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.Sink1ComboBox.SelectedIndex = -1
        Me.Sink1ComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
        Me.Sink1ComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        Me.Sink1ComboBox.ForeColor = Color.Black

        Me.Sink2ComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.Sink2ComboBox.SelectedIndex = -1
        Me.Sink2ComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
        Me.Sink2ComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        Me.Sink2ComboBox.ForeColor = Color.Black

        Me.KizaisyuComboBox.DropDownStyle = ComboBoxStyle.DropDown
        Me.KizaisyuComboBox.SelectedIndex = -1
        Me.KizaisyuComboBox.AutoCompleteSource = AutoCompleteSource.ListItems
        Me.KizaisyuComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        Me.KizaisyuComboBox.ForeColor = Color.Black

        '---入力桁数制限---
        '---IMEモードを禁止する---
        'メインL,Ⅾ,Ｔ decimal(5,1)(5,1)(4,1) (5,1)--1234.5
        Me.MainlTextBox.MaxLength = 6
        Me.MaindTextBox.MaxLength = 6
        Me.MaintTextBox.MaxLength = 5
        Me.MainlTextBox.ImeMode = ImeMode.Disable
        Me.MaindTextBox.ImeMode = ImeMode.Disable
        Me.MaintTextBox.ImeMode = ImeMode.Disable
        Me.MainlTextBox.UseCustomForeColor = True
        Me.MaindTextBox.UseCustomForeColor = True
        Me.MaintTextBox.UseCustomForeColor = True
        Me.MainlTextBox.ForeColor = Color.Black
        Me.MaindTextBox.ForeColor = Color.Black
        Me.MaintTextBox.ForeColor = Color.Black

        'シンク位置 decimal(6,1) 12345.6 old:DBが4桁なので画面では3桁まで
        Me.Sink1lwTextBox.MaxLength = 7
        Me.Sink1rwTextBox.MaxLength = 7
        Me.Sink1fdTextBox.MaxLength = 7
        Me.Sink2lwTextBox.MaxLength = 7
        Me.Sink2rwTextBox.MaxLength = 7
        Me.Sink2fdTextBox.MaxLength = 7
        Me.Sink1lwTextBox.ImeMode = ImeMode.Disable
        Me.Sink1rwTextBox.ImeMode = ImeMode.Disable
        Me.Sink1fdTextBox.ImeMode = ImeMode.Disable
        Me.Sink2lwTextBox.ImeMode = ImeMode.Disable
        Me.Sink2rwTextBox.ImeMode = ImeMode.Disable
        Me.Sink2fdTextBox.ImeMode = ImeMode.Disable

        Me.Sink1lwTextBox.UseCustomForeColor = True
        Me.Sink1rwTextBox.UseCustomForeColor = True
        Me.Sink1fdTextBox.UseCustomForeColor = True
        Me.Sink2lwTextBox.UseCustomForeColor = True
        Me.Sink2rwTextBox.UseCustomForeColor = True
        Me.Sink2fdTextBox.UseCustomForeColor = True
        Me.Sink1lwTextBox.ForeColor = Color.Black
        Me.Sink1rwTextBox.ForeColor = Color.Black
        Me.Sink1fdTextBox.ForeColor = Color.Black
        Me.Sink2lwTextBox.ForeColor = Color.Black
        Me.Sink2rwTextBox.ForeColor = Color.Black
        Me.Sink2fdTextBox.ForeColor = Color.Black

        'SW図面番号(親)
        Me.OyaZumennoTextBox.MaxLength = 12
        Me.OyaZumennoTextBox.ImeMode = ImeMode.Disable
        Me.OyaZumennoTextBox.UseCustomForeColor = True
        Me.OyaZumennoTextBox.ForeColor = Color.Black

        'SW図面番号(子)
        Me.KoDrawingnoTextBox.MaxLength = 12
        Me.KoDrawingnoTextBox.ImeMode = ImeMode.Disable
        Me.KoDrawingnoTextBox.UseCustomForeColor = True
        Me.KoDrawingnoTextBox.ForeColor = Color.Black

        '---入力を禁止する---
        Me.SalesOrderNoTextBox.ReadOnly = True
        Me.SalesOrderNoTextBox.TabStop = False
        Me.SfOrderNoTextBox.ReadOnly = True
        Me.SfOrderNoTextBox.TabStop = False
        Me.OyaOrderNoTextBox.ReadOnly = True
        Me.OyaOrderNoTextBox.TabStop = False
        Me.CutzokuseiTextBox.ReadOnly = True
        Me.CutzokuseiTextBox.TabStop = False
        Me.OyaQtyTextBox.ReadOnly = True
        Me.OyaQtyTextBox.TabStop = False
        Me.OyaEknoTextBox.ReadOnly = True
        Me.OyaEknoTextBox.TabStop = False

        Me.KoOrderNoTextBox.ReadOnly = True
        Me.KoOrderNoTextBox.TabStop = False
        Me.KoItemNoTextBox.ReadOnly = True
        Me.KoItemNoTextBox.TabStop = False
        Me.KoItemnameTextBox.ReadOnly = True
        Me.KoItemnameTextBox.TabStop = False
        Me.KoBumoncodeTextBox.ReadOnly = True
        Me.KoBumoncodeTextBox.TabStop = False

        '---入力を許可する---
        Me.Sink1lwTextBox.ReadOnly = False
        Me.Sink1lwTextBox.TabStop = True
        Me.Sink1rwTextBox.ReadOnly = False
        Me.Sink1rwTextBox.TabStop = True
        Me.Sink1fdTextBox.ReadOnly = False
        Me.Sink1fdTextBox.TabStop = True
        Me.Sink2lwTextBox.ReadOnly = False
        Me.Sink2lwTextBox.TabStop = True
        Me.Sink2rwTextBox.ReadOnly = False
        Me.Sink2rwTextBox.TabStop = True
        Me.Sink2fdTextBox.ReadOnly = False
        Me.Sink2fdTextBox.TabStop = True

        Me.MainlTextBox.ReadOnly = False
        Me.MainlTextBox.TabStop = True
        Me.MaindTextBox.ReadOnly = False
        Me.MaindTextBox.TabStop = True
        Me.MaintTextBox.ReadOnly = False
        Me.MaintTextBox.TabStop = True

        Me.OyaZumennoTextBox.ReadOnly = False
        Me.OyaZumennoTextBox.TabStop = True
        Me.KoDrawingnoTextBox.ReadOnly = False
        Me.KoDrawingnoTextBox.TabStop = True

    End Sub

    ''' <summary>
    ''' 修正ボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub TorokuButton_Click(sender As Object, e As EventArgs) Handles TorokuButton.Click
        If Me.oyaInfoExistsflg And Me.koInfoExistsflg Then
            '---修正ボタンを無効にする---
            Me.TorokuButton.Enabled = False
            '---文字色を黒に戻す
            Me.MokumeComboBox.ForeColor = Color.Black
            Me.FrontbackerComboBox.ForeColor = Color.Black
            Me.BackbackerComboBox.ForeColor = Color.Black
            Me.LeftbackerComboBox.ForeColor = Color.Black
            Me.RightbackerComboBox.ForeColor = Color.Black
            Me.JosuComboBox.ForeColor = Color.Black
            Me.JmesuComboBox.ForeColor = Color.Black
            Me.BjosuComboBox.ForeColor = Color.Black
            Me.CooktopComboBox.ForeColor = Color.Black
            Me.SjComboBox.ForeColor = Color.Black
            Me.TomeCodeComboBox.ForeColor = Color.Black
            Me.KirikakiComboBox.ForeColor = Color.Black
            Me.DaenComboBox.ForeColor = Color.Black
            Me.TebariComboBox.ForeColor = Color.Black
            Me.FrontcolorComboBox.ForeColor = Color.Black
            Me.BackcolorComboBox.ForeColor = Color.Black
            Me.LeftcolorComboBox.ForeColor = Color.Black
            Me.RightcolorComboBox.ForeColor = Color.Black
            Me.OmotecolorComboBox.ForeColor = Color.Black
            Me.UracolorComboBox.ForeColor = Color.Black
            Me.Sink1ComboBox.ForeColor = Color.Black
            Me.Sink2ComboBox.ForeColor = Color.Black
            Me.KizaisyuComboBox.ForeColor = Color.Black
            Me.MainlTextBox.ForeColor = Color.Black
            Me.MaindTextBox.ForeColor = Color.Black
            Me.MaintTextBox.ForeColor = Color.Black
            Me.Sink1lwTextBox.ForeColor = Color.Black
            Me.Sink1rwTextBox.ForeColor = Color.Black
            Me.Sink1fdTextBox.ForeColor = Color.Black
            Me.Sink2lwTextBox.ForeColor = Color.Black
            Me.Sink2rwTextBox.ForeColor = Color.Black
            Me.Sink2fdTextBox.ForeColor = Color.Black
            Me.OyaZumennoTextBox.ForeColor = Color.Black
            Me.KoDrawingnoTextBox.ForeColor = Color.Black
            Try
                If updategameninfo() Then
                    MyOwner.nextWindowFlg = True
                    MyOwner.backMenuFlg = False
                    Me.Close()
                End If
            Finally
                '---修正ボタンを有効にする---
                Me.TorokuButton.Enabled = True
            End Try
        End If
    End Sub

    ''' <summary>
    ''' 更新処理
    ''' </summary>
    Private Function updategameninfo() As Boolean
        '情報ログ出力
        LogCommon.LogInfo("修正ボタンを押下しました。",
                          Me.[GetType]().Name)

        Dim Lg As FS021_03Logic = New FS021_03Logic

        '---入力チェック---
        Dim checkFlg As Boolean = False
        '入力チェック出力対象文言を初期化する
        inputsMessage.Clear()
        If Not (IsCheckComboboxVal2(Me.CooktopComboBox, 1, 1, "クックトップ")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.JosuComboBox, 1, 1, "Jオス")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.JmesuComboBox, 1, 1, "Jメス")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.BjosuComboBox, 1, 1, "BJオス")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.BjmesuComboBox, 1, 1, "BJメス")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.SjComboBox, 1, 1, "SJ")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.TomeCodeComboBox, 1, 1, "トメ")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.KirikakiComboBox, 1, 1, "切欠")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.HokaanaComboBox, 1, 1, "他穴")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.DaenComboBox, 1, 1, "楕円")) Then
            checkFlg = True
        End If
        If Not (IsCheckTextboxDecimal(Me.MainlTextBox, 1, 5, "メインL")) Then
            checkFlg = True
        End If
        If Not (IsCheckTextboxDecimal(Me.MaindTextBox, 1, 5, "メインD")) Then
            checkFlg = True
        End If
        If Not (IsCheckTextboxDecimal(Me.MaintTextBox, 1, 4, "メインT")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.FrontbackerComboBox, 1, 1, "フロントバッカー")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.BackbackerComboBox, 1, 1, "バックバッカー")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.LeftbackerComboBox, 1, 1, "レフトバッカー")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.RightbackerComboBox, 1, 1, "ライトバッカー")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal1(Me.FrontcolorComboBox, 1, 2, "前仕上")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal1(Me.BackcolorComboBox, 1, 2, "後仕上")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal1(Me.LeftcolorComboBox, 1, 2, "左仕上")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal1(Me.RightcolorComboBox, 1, 2, "右仕上")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal1(Me.OmotecolorComboBox, 1, 2, "オモテ面")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal1(Me.UracolorComboBox, 1, 2, "ウラ面")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal1(Me.MokumeComboBox, 1, 1, "モクメ")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.KizaisyuComboBox, 1, 5, "基材種")) Then
            checkFlg = True
        End If
        '---入力チェックでNGがあった場合は処理を中断する---
        If (checkFlg) Then
            MessageBox.Show(
                    String.Format("{0}は必須です。正しく入力してください。", inputsMessage.ToString),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            'Me.MessageLabel.Text = String.Format(Mc.Messages("ZE00021"), inputsMessage.ToString)
            Me.MessageLabel.Text = String.Format("必須項目を正しく入力してください。")
            Return False
        End If

        If Not (IsCheckTextboxLen3(Me.OyaZumennoTextBox, 12, 12, "SW図面番号(親)")) Then
            checkFlg = True
        End If
        If (checkFlg) Then
            MessageBox.Show(
                    String.Format("SW図面番号(親)を正しく入力してください。"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("SW図面番号(親)を正しく入力してください。")
            Return False
        End If

        If Not (IsCheckTextboxLen3(Me.KoDrawingnoTextBox, 12, 12, "SW図面番号(子)")) Then
            checkFlg = True
        End If
        If (checkFlg) Then
            MessageBox.Show(
                    String.Format("SW図面番号(子)を正しく入力してください。"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("SW図面番号(子)を正しく入力してください。")
            Return False
        End If

        'シンク1
        If Not (IsCheckComboboxVal2(Me.Sink1ComboBox, 0, 30, "シンク1")) Then
            checkFlg = True
        End If
        'シンク1位置
        If Not (IsCheckTextboxDecimal(Me.Sink1lwTextBox, 0, 6, "シンク1位置LW")) Then
            checkFlg = True
        End If
        If Not (IsCheckTextboxDecimal(Me.Sink1rwTextBox, 0, 6, "シンク1位置RW")) Then
            checkFlg = True
        End If
        If Not (IsCheckTextboxDecimal(Me.Sink1fdTextBox, 0, 6, "シンク1位置FD")) Then
            checkFlg = True
        End If
        'シンク2
        If Not (IsCheckComboboxVal2(Me.Sink2ComboBox, 0, 30, "シンク2")) Then
            checkFlg = True
        End If
        'シンク2位置
        If Not (IsCheckTextboxDecimal(Me.Sink2lwTextBox, 0, 6, "シンク2位置LW")) Then
            checkFlg = True
        End If
        If Not (IsCheckTextboxDecimal(Me.Sink2rwTextBox, 0, 6, "シンク2位置RW")) Then
            checkFlg = True
        End If
        If Not (IsCheckTextboxDecimal(Me.Sink2fdTextBox, 0, 6, "シンク2位置FD")) Then
            checkFlg = True
        End If
        If Not (IsCheckComboboxVal2(Me.TebariComboBox, 0, 1, "手貼り")) Then
            checkFlg = True
        End If
        If (checkFlg) Then
            MessageBox.Show(
            String.Format("{0}が不正です。正しく入力してください。", inputsMessage.ToString),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("正しく入力してください。")
            Return False
        End If

        If FS021_CSV_Export_FolderPass <> "" And FS021_Homag_CSV_Export_FolderPass <> "" Then
        Else
            MessageBox.Show(
                "CSV出力フォルダが不正です。CSVを出力できません。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "CSV出力フォルダが不正です。CSVを出力できません。"
            Return False
        End If

        '---入力フォームの値を格納---
        Dim Inputs As FS021_03Inputs = New FS021_03Inputs

        '--親情報
        Inputs.oya_order_no = Me.OyaOrderNoTextBox.Text
        If Me.CutzokuseiTextBox.Text = "" Then
            Inputs.cut_zokusei = 0 'not null
        Else
            Inputs.cut_zokusei = Me.CutzokuseiTextBox.Text
        End If
        'シンク1、2ともに任意
        If Me.Sink1ComboBox.Text > "" Then
            Inputs.sink_1 = Me.Sink1ComboBox.SelectedValue.ToString()
        Else
            Inputs.sink_1 = ""
        End If
        If Me.Sink1lwTextBox.Text > "" Then
            Inputs.sink_1_lw = Me.Sink1lwTextBox.Text
        Else
            Inputs.sink_1_lw = "0"
        End If
        If Me.Sink1rwTextBox.Text > "" Then
            Inputs.sink_1_rw = Me.Sink1rwTextBox.Text
        Else
            Inputs.sink_1_rw = "0"
        End If
        If Me.Sink1fdTextBox.Text > "" Then
            Inputs.sink_1_fd = Me.Sink1fdTextBox.Text
        Else
            Inputs.sink_1_fd = "0"
        End If
        If Me.Sink2ComboBox.Text > "" Then
            Inputs.sink_2 = Me.Sink2ComboBox.SelectedValue.ToString()
        Else
            Inputs.sink_2 = ""
        End If
        If Me.Sink2lwTextBox.Text > "" Then
            Inputs.sink_2_lw = Me.Sink2lwTextBox.Text
        Else
            Inputs.sink_2_lw = "0"
        End If
        If Me.Sink2rwTextBox.Text > "" Then
            Inputs.sink_2_rw = Me.Sink2rwTextBox.Text
        Else
            Inputs.sink_2_rw = "0"
        End If
        If Me.Sink2fdTextBox.Text > "" Then
            Inputs.sink_2_fd = Me.Sink2fdTextBox.Text
        Else
            Inputs.sink_2_fd = "0"
        End If
        Inputs.cooktop = Me.CooktopComboBox.Text
        Inputs.j_osu = Me.JosuComboBox.Text
        Inputs.j_mesu = Me.JmesuComboBox.Text
        Inputs.bj_osu = Me.BjosuComboBox.Text
        Inputs.bj_mesu = Me.BjmesuComboBox.Text
        Inputs.sj = Me.SjComboBox.Text
        Inputs.tome = Me.TomeCodeComboBox.Text
        Inputs.kirikaki = Me.KirikakiComboBox.Text
        Inputs.hoka_ana = Me.HokaanaComboBox.Text
        Inputs.daen = Me.DaenComboBox.Text
        If Me.TebariComboBox.Text = "" Then '任意
            Inputs.tebari = 0
        Else
            Inputs.tebari = Me.TebariComboBox.Text
        End If
        Inputs.swzumenno = Me.OyaZumennoTextBox.Text

        '--子情報
        Inputs.ko_swzumenno = Me.KoDrawingnoTextBox.Text

        Inputs.ko_order_no = Me.KoOrderNoTextBox.Text
        Inputs.main_l = Me.MainlTextBox.Text
        Inputs.main_d = Me.MaindTextBox.Text
        Inputs.main_t = Me.MaintTextBox.Text
        Inputs.kizai_syu = Me.KizaisyuComboBox.Text
        Inputs.front_backer = Me.FrontbackerComboBox.Text
        Inputs.back_backer = Me.BackbackerComboBox.Text
        Inputs.left_backer = Me.LeftbackerComboBox.Text
        Inputs.right_backer = Me.RightbackerComboBox.Text
        Inputs.front_color = Me.FrontcolorComboBox.SelectedValue.ToString()
        Inputs.back_color = Me.BackcolorComboBox.SelectedValue.ToString()
        Inputs.left_color = Me.LeftcolorComboBox.SelectedValue.ToString()
        Inputs.right_color = Me.RightcolorComboBox.SelectedValue.ToString()
        Inputs.mokume = Me.MokumeComboBox.SelectedValue.ToString()
        Inputs.omote_color = Me.OmotecolorComboBox.SelectedValue.ToString()
        Inputs.ura_color = Me.UracolorComboBox.SelectedValue.ToString()

        '--ABS属性

        If Inputs.front_color = "00" And Me.ABSFrontTextBox.Text = "1" Then
            checkFlg = True
        End If
        If Inputs.back_color = "00" And Me.ABSBackTextBox.Text = "1" Then
            checkFlg = True
        End If
        If Inputs.left_color = "00" And Me.ABSLeftTextBox.Text = "1" Then
            checkFlg = True
        End If
        If Inputs.right_color = "00" And Me.ABSLeftTextBox.Text = "1" Then
            checkFlg = True
        End If
        If (checkFlg) Then
            MessageBox.Show(
                "前仕上ｰ右仕上にﾅｼが設定されてる場合、ABSﾌﾗｸﾞに1は入力できません。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "前仕上ｰ右仕上に00:ﾅｼが設定されてる場合、ABSﾌﾗｸﾞに1は入力できません。"
            Return False
        End If

        Inputs.abs_zokusei = Me.ABSComboBox.SelectedValue.ToString()
        Inputs.abs_front_color = Me.ABSFrontTextBox.Text
        Inputs.abs_back_color = Me.ABSBackTextBox.Text
        Inputs.abs_left_color = Me.ABSLeftTextBox.Text
        Inputs.abs_right_color = Me.ABSRightTextBox.Text

        Dim absFrontFlg As String = If(String.IsNullOrWhiteSpace(Me.ABSFrontTextBox.Text), "0", "1")
        Dim absBackFlg As String = If(String.IsNullOrWhiteSpace(Me.ABSBackTextBox.Text), "0", "1")
        Dim absLeftFlg As String = If(String.IsNullOrWhiteSpace(Me.ABSLeftTextBox.Text), "0", "1")
        Dim absRightFlg As String = If(String.IsNullOrWhiteSpace(Me.ABSRightTextBox.Text), "0", "1")

        'ABSマスターチェック
        checkFlg = Lg.CheckFuchiatsuAbs(connection, Inputs.kizai_syu, Inputs.front_color, Inputs.front_backer, absFrontFlg)
        checkFlg = Lg.CheckFuchiatsuAbs(connection, Inputs.kizai_syu, Inputs.back_color, Inputs.back_backer, absBackFlg)
        checkFlg = Lg.CheckFuchiatsuAbs(connection, Inputs.kizai_syu, Inputs.left_color, Inputs.left_backer, absLeftFlg)
        checkFlg = Lg.CheckFuchiatsuAbs(connection, Inputs.kizai_syu, Inputs.right_color, Inputs.right_backer, absRightFlg)
        If (checkFlg) Then
            MessageBox.Show(
            "ABS用の厚さがマスターに登録されてません。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("ABS用の厚さがマスターに登録されてません。")
            Return False
        End If


        '縁の厚み(前後と左右)を求める
        Dim wkFuchi1 As Decimal
        Dim wkFuchi2 As Decimal
        wkFuchi1 = Lg.GetFuchiatsu(connection, Inputs.kizai_syu, Inputs.front_color, Inputs.back_color, Inputs.front_backer, Inputs.back_backer, absFrontFlg, absBackFlg)
        wkFuchi2 = Lg.GetFuchiatsu(connection, Inputs.kizai_syu, Inputs.left_color, Inputs.right_color, Inputs.left_backer, Inputs.right_backer, absLeftFlg, absRightFlg)
        '仕上り寸法から縁の厚みを引く
        Inputs.calc_h = (Decimal.Parse(Inputs.main_l) - Math.Round(wkFuchi2, 1, MidpointRounding.AwayFromZero) + (Int16.Parse(Inputs.j_osu) * 10)).ToString("0.0") 'main_l高さ
        Inputs.calc_w = (Decimal.Parse(Inputs.main_d) - Math.Round(wkFuchi1, 1, MidpointRounding.AwayFromZero)).ToString("0.0")  'main_d幅

        '--共通
        Inputs.update_user_id = Strings.Left(Me.TerminalIdLabel.Text, 10)
        Inputs.update_time = DateTime.Now.ToString()

        '--オーダーステータス取得
        '親オーダー番号のオーダーステータス
        Inputs.oya_order_status = Lg.GetOrderStatus(connection, Inputs.oya_order_no)
        '子オーダー番号のオーダーステータス
        Inputs.ko_order_status = Lg.GetOrderStatus(connection, Inputs.ko_order_no)

        Try
            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor

            '---更新処理---
            Lg.UpdateFS021_03(connection, Inputs, oyaInfoExistsflg, koInfoExistsflg)

            Try
                'CSV出力（シンクCSV）
                ExporCSV(Inputs.oya_order_no, Inputs.oya_order_status)

            Catch ex As Exception
                LogCommon.LogError("DB登録後、シンクCSV出力時にエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
                MessageBox.Show(
                    "DB登録後、シンクCSV出力時にエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "DB登録後、シンクCSV 出力時にエラーが発生しました。"
            :Finally
                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default
            End Try

            Try

                'CSV出力（縁張CSV）
                'ExporHomagCSV()

            Catch ex As Exception
                LogCommon.LogError("DB登録後、縁張CSV出力時にエラーが発生しました。",
                                   ex,
                                   Me.[GetType]().Name)
                MessageBox.Show(
                    "DB登録後、縁張CSV出力時にエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "DB登録後、縁張CSV 出力時にエラーが発生しました。"
            Finally
                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default
            End Try

        Catch ex As Exception
            MessageBox.Show(
                "修正時にエラーが発生しました。修正処理を中断します。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "修正時にエラーが発生しました。修正処理を中断します。"
            Return False
        Finally
            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default
        End Try
        Return True
    End Function

    ''' <summary>
    ''' キャンセルボタン押下時イベント
    ''' 　本画面を閉じ、受注残リスト画面へ遷移する
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        MyOwner.nextWindowFlg = True
        Me.Close()
    End Sub

    ''' <summary>
    ''' クロージングイベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS021_03Form_Closing(sender As Object, e As CancelEventArgs) Handles Me.Closing

        '【App.Config】からのコネクションを閉じる
        connection.Dispose()
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' チェック処理　半角英数字
    ''' </summary>
    ''' <param name="txtbox">チェック対象テキストボックス</param>
    ''' <param name="columName">メッセージに表示するカラム名</param>
    ''' <returns></returns>
    Private Function IsCheckTextboxHalfWidthAlphanumeric(txtbox As MetroFramework.Controls.MetroTextBox, columName As String) As Boolean

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        '半角英数字チェック
        If (Lc.IsHalfWidthAlphanumeric(txtbox.Text)) Then
            '文字色を黒にする
            txtbox.ForeColor = Color.Black
            Return True
        Else
            '対象の文言を貯める
            inputsMessage.AppendLine(columName)

            '文字色を赤にした上で処理を中断する
            txtbox.ForeColor = Color.Red
            Return False
        End If

    End Function

    ''' <summary>
    ''' テキストボックスチェック処理　半角
    ''' </summary>
    ''' <param name="textbox">チェック対象テキストボックス</param>
    ''' <param name="minlen">最小の文字数</param>
    ''' <param name="maxlen">最大の文字数</param>
    ''' <param name="columName">メッセージに表示するカラム名</param>
    ''' <returns></returns>
    Private Function IsCheckTextboxLen1(txtbox As MetroFramework.Controls.MetroTextBox, ByVal minLen As Integer, ByVal maxLen As Integer, ByVal columName As String) As Boolean
        '半角英数字
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '半角英数字チェック
        If (Lc.IsHalfWidthAlphanumeric(txtbox.Text)) Then
            If Len(txtbox.Text) <= maxLen And Len(txtbox.Text) >= minLen Then
                '文字色を黒にする
                txtbox.ForeColor = Color.Black
                Return True
            Else
                '対象の文言を貯める
                inputsMessage.AppendLine(columName)

                '文字色を赤にした上で処理を中断する
                txtbox.ForeColor = Color.Red
                Return False
            End If
        Else
            '対象の文言を貯める
            inputsMessage.AppendLine(columName)

            '文字色を赤にした上で処理を中断する
            txtbox.ForeColor = Color.Red
            Return False
        End If

    End Function

    Private Function IsCheckTextboxLen2(txtbox As MetroFramework.Controls.MetroTextBox, ByVal maxLen As Integer, ByVal columName As String) As Boolean
        '文字数チェック
        If Len(txtbox.Text) <= maxLen Then
            '文字色を黒にする
            txtbox.ForeColor = Color.Black
            Return True
        Else
            '対象の文言を貯める
            inputsMessage.AppendLine(columName)

            '文字色を赤にした上で処理を中断する
            txtbox.ForeColor = Color.Red
            Return False
        End If

    End Function

    Private Function IsCheckTextboxLen3(txtbox As MetroFramework.Controls.MetroTextBox, ByVal minLen As Integer, ByVal maxLen As Integer, ByVal columName As String) As Boolean
        '半角英数字
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '英大文字と数字
        'Dim r As New System.Text.RegularExpressions.Regex(“^[a-zA-Z0-9]+$”)
        Dim regcheck As New System.Text.RegularExpressions.Regex(“^[A-Z0-9]+$”)
        '半角英数字に一致しているかチェック
        If regcheck.IsMatch(txtbox.Text) = False Then
            '対象の文言を貯める
            inputsMessage.AppendLine(columName)
            '文字色を赤にした上で処理を中断する
            txtbox.ForeColor = Color.Red
            Return False
        End If

        '半角英数字チェック済、文字数チェック
        If Len(txtbox.Text) <= maxLen And Len(txtbox.Text) >= minLen Then
            '文字色を黒にする
            txtbox.ForeColor = Color.Black
            Return True
        Else
            '対象の文言を貯める
            inputsMessage.AppendLine(columName)

            '文字色を赤にした上で処理を中断する
            txtbox.ForeColor = Color.Red
            Return False
        End If

    End Function

    ''' <summary>
    ''' テキストボックスチェック処理　Decimal半角英数字
    ''' </summary>
    ''' <param name="textbox">チェック対象テキストボックス</param>
    ''' <param name="minlen">最小の桁数</param>
    ''' <param name="maxlen">最大の桁数</param>
    ''' <param name="columName">メッセージに表示するカラム名</param>
    ''' <returns></returns>
    Private Function IsCheckTextboxDecimal(txtbox As MetroFramework.Controls.MetroTextBox, ByVal minlen As Integer, ByVal maxlen As Integer, ByVal columName As String) As Boolean
        Dim rtnVal As Boolean = True
        Dim dcNum As Decimal = 0.0
        Try
            If txtbox.Text > "" Then '必須
                dcNum = Decimal.Parse(txtbox.Text)
                If Decimal.TryParse(txtbox.Text, dcNum) Then
                    '小数点以下1桁 xxxxx.x でサイズ6,xxxx.x でサイズ5 
                    If maxlen = 6 And dcNum >= 0 And dcNum < 100000 Then
                        '文字色を黒にする
                        txtbox.ForeColor = Color.Black
                    ElseIf maxlen = 5 And dcNum >= 0 And dcNum < 10000 Then
                        '文字色を黒にする
                        txtbox.ForeColor = Color.Black
                    ElseIf maxlen = 4 And dcNum >= 0 And dcNum < 1000 Then
                        '文字色を黒にする
                        txtbox.ForeColor = Color.Black
                    Else
                        '文字色を赤にする
                        txtbox.ForeColor = Color.Red
                        rtnVal = False
                        '対象の文言を貯める
                        inputsMessage.AppendLine(columName)
                    End If
                Else
                    '文字色を赤にする
                    txtbox.ForeColor = Color.Red
                    rtnVal = False
                    '対象の文言を貯める
                    inputsMessage.AppendLine(columName)
                End If
            Else
                If minlen > 0 Then
                    '文字色を赤にする
                    txtbox.ForeColor = Color.Red
                    rtnVal = False
                    '対象の文言を貯める
                    inputsMessage.AppendLine(columName)
                Else
                    '文字色を黒にする
                    txtbox.ForeColor = Color.Black
                End If
            End If
        Catch ex As Exception
            '文字色を赤にする
            txtbox.ForeColor = Color.Red
            rtnVal = False
            '対象の文言を貯める
            inputsMessage.AppendLine(columName)
        End Try
        Return rtnVal

    End Function

    ''' <summary>
    ''' テキストボックスチェック処理　Decimal半角英数字
    ''' </summary>
    ''' <param name="textbox">チェック対象テキストボックス</param>
    ''' <param name="minlen">最小の桁数</param>
    ''' <param name="maxlen">最大の桁数</param>
    ''' <param name="columName">メッセージに表示するカラム名</param>
    ''' <returns></returns>
    Private Function IsCheckTextboxInt(txtbox As MetroFramework.Controls.MetroTextBox, ByVal minlen As Integer, ByVal maxlen As Integer, ByVal columName As String) As Boolean
        Dim rtnVal As Boolean = True
        Dim intNum As Integer
        Try
            If txtbox.Text > "" Then '必須
                intNum = Integer.Parse(txtbox.Text)
                If maxlen = 2 And intNum >= 0 And intNum < 100 Then
                    '文字色を黒にする
                    txtbox.ForeColor = Color.Black
                ElseIf maxlen = 3 And intNum >= 0 And intNum < 1000 Then
                    '文字色を黒にする
                    txtbox.ForeColor = Color.Black
                Else
                    '文字色を赤にする
                    txtbox.ForeColor = Color.Red
                    rtnVal = False
                    '対象の文言を貯める
                    inputsMessage.AppendLine(columName)
                End If
            Else
                If minlen > 0 Then
                    '文字色を赤にする
                    txtbox.ForeColor = Color.Red
                    rtnVal = False
                    '対象の文言を貯める
                    inputsMessage.AppendLine(columName)
                Else
                    '文字色を黒にする
                    txtbox.ForeColor = Color.Black
                End If
            End If

        Catch ex As Exception
            '文字色を赤にする
            txtbox.ForeColor = Color.Red
            rtnVal = False
            '対象の文言を貯める
            inputsMessage.AppendLine(columName)
        End Try
        Return rtnVal

    End Function

    ''' <summary>
    ''' コンボボックスチェック処理　半角
    ''' </summary>
    ''' <param name="cmbbox">チェック対象コンボボックス</param>
    ''' <param name="minlen">最小の文字数</param>
    ''' <param name="maxlen">最大の文字数</param>
    ''' <param name="columName">メッセージに表示するカラム名</param>
    ''' <returns></returns>
    Private Function IsCheckComboboxVal1(cmbbox As ComboBox, ByVal minlen As Integer, ByVal maxlen As Integer, ByVal columName As String) As Boolean
        Dim rtnVal As Boolean = True
        If cmbbox.SelectedValue IsNot Nothing Then
            If cmbbox.SelectedValue.ToString() <> "" Then
                If Len(cmbbox.SelectedValue.ToString()) <= maxlen And Len(cmbbox.SelectedValue.ToString()) >= minlen Then
                    '文字色を黒にする
                    cmbbox.ForeColor = Color.Black
                Else
                    '対象の文言を貯める
                    inputsMessage.AppendLine(columName)

                    '文字色を赤にした上で処理を中断する
                    cmbbox.ForeColor = Color.Red
                    rtnVal = False
                End If
            Else
                If minlen > 0 Then
                    '対象の文言を貯める
                    inputsMessage.AppendLine(columName)

                    '文字色を赤にした上で処理を中断する
                    cmbbox.ForeColor = Color.Red
                    rtnVal = False
                Else
                    '文字色を黒にする
                    cmbbox.ForeColor = Color.Black
                End If

            End If
        Else
            If minlen > 0 Then
                '対象の文言を貯める
                inputsMessage.AppendLine(columName)

                '文字色を赤にした上で処理を中断する
                cmbbox.ForeColor = Color.Red
                rtnVal = False
            Else
                '文字色を黒にする
                cmbbox.ForeColor = Color.Black
            End If
        End If
        Return rtnVal
    End Function

    ''' <summary>
    ''' コンボボックスチェック処理　半角
    ''' </summary>
    ''' <param name="ombbox">チェック対象コンボボックス</param>
    ''' <param name="minlen">最小の文字数</param>
    ''' <param name="maxlen">最大の文字数</param>
    ''' <param name="columName">メッセージに表示するカラム名</param>
    ''' <returns></returns>
    Private Function IsCheckComboboxVal2(cmbbox As ComboBox, ByVal minlen As Integer, ByVal maxlen As Integer, ByVal columName As String) As Boolean
        Dim rtnVal As Boolean = True
        If cmbbox.Text <> "" Then
            If Len(cmbbox.Text) <= maxlen And Len(cmbbox.Text) >= minlen Then
                If cmbbox.FindStringExact(cmbbox.Text) < 0 Then 'プルダウンリストにない場合、エラーとする
                    '対象の文言を貯める
                    inputsMessage.AppendLine(columName)

                    '文字色を赤にした上で処理を中断する
                    cmbbox.ForeColor = Color.Red
                    rtnVal = False
                Else
                    '文字色を黒にする
                    cmbbox.ForeColor = Color.Black
                End If
            Else
                '対象の文言を貯める
                inputsMessage.AppendLine(columName)

                '文字色を赤にした上で処理を中断する
                cmbbox.ForeColor = Color.Red
                rtnVal = False
            End If
        Else
            If minlen > 0 Then
                '対象の文言を貯める
                inputsMessage.AppendLine(columName)
                '文字色を赤にした上で処理を中断する
                cmbbox.ForeColor = Color.Red
                rtnVal = False
            Else
                '文字色を黒にする
                cmbbox.ForeColor = Color.Black
            End If
        End If
        Return rtnVal
    End Function

    ''' <summary>
    ''' 「メニューへ戻る」ボタン押下時処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MenuButton_Click(sender As Object, e As EventArgs) Handles MenuButton.Click

        MyOwner.backMenuFlg = True

    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS021_03Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        '【App.Config】からのコネクションを閉じる
        'connection.Dispose()
        If Not MyOwner.backMenuFlg And Not MyOwner.nextWindowFlg Then
            'メニューへ戻る場合、前画面に戻る場合はアプリケーションを終了しない
            Application.Exit()
        End If

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' 前仕上げコンボボックス選択値変更時処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FrontcolorComboBox_SelectedValueChanged(sender As Object, e As EventArgs) Handles FrontcolorComboBox.SelectedValueChanged
        If Not initSettei1 Then
            '前仕上を入力で、後仕上～右仕上まで同じ値がセットされる
            BackcolorComboBox.Text = FrontcolorComboBox.Text
            BackcolorComboBox.SelectedValue = FrontcolorComboBox.SelectedValue
            BackcolorComboBox.SelectedIndex = FrontcolorComboBox.SelectedIndex
            LeftcolorComboBox.Text = FrontcolorComboBox.Text
            LeftcolorComboBox.SelectedValue = FrontcolorComboBox.SelectedValue
            LeftcolorComboBox.SelectedIndex = FrontcolorComboBox.SelectedIndex
            RightcolorComboBox.Text = FrontcolorComboBox.Text
            RightcolorComboBox.SelectedValue = FrontcolorComboBox.SelectedValue
            RightcolorComboBox.SelectedIndex = FrontcolorComboBox.SelectedIndex
        End If
    End Sub

    Private Sub FrontbackerComboBox_SelectedValueChanged(sender As Object, e As EventArgs) Handles FrontbackerComboBox.SelectedValueChanged
        If Not initSettei1 Then
            'フロントバッカーを入力で、バック、レフト、ライトの各バッカーに同じ値がセットされる
            BackbackerComboBox.Text = FrontbackerComboBox.Text
            BackbackerComboBox.SelectedValue = FrontbackerComboBox.SelectedValue
            BackbackerComboBox.SelectedIndex = FrontbackerComboBox.SelectedIndex
            LeftbackerComboBox.Text = FrontbackerComboBox.Text
            LeftbackerComboBox.SelectedValue = FrontbackerComboBox.SelectedValue
            LeftbackerComboBox.SelectedIndex = FrontbackerComboBox.SelectedIndex
            RightbackerComboBox.Text = FrontbackerComboBox.Text
            RightbackerComboBox.SelectedValue = FrontbackerComboBox.SelectedValue
            RightbackerComboBox.SelectedIndex = FrontbackerComboBox.SelectedIndex
        End If
    End Sub

    Private Sub OmotecolorComboBox_SelectedValueChanged(sender As Object, e As EventArgs) Handles OmotecolorComboBox.SelectedValueChanged
        If Not initSettei1 Then
            'オモテ面を入力で、ウラ面に同じ値がセットされる
            UracolorComboBox.Text = OmotecolorComboBox.Text
            UracolorComboBox.SelectedValue = OmotecolorComboBox.SelectedValue
            UracolorComboBox.SelectedIndex = OmotecolorComboBox.SelectedIndex
        End If
    End Sub

    Private Sub KizaisyuCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles KizaisyuCheckBox.CheckedChanged
        If (KizaisyuCheckBox.Checked) Then
            'チェックがある場合、基材種コンボボックスを有効にする
            KizaisyuComboBox.Enabled = True
        Else
            'チェックが無い場合、基材種コンボボックスを無効にする
            KizaisyuComboBox.Enabled = False
        End If

    End Sub
    
    
    Private Sub GamenButton_Click(sender As Object, e As EventArgs) Handles GamenButton.Click
        'FS020_01Form画面(子画面)を表示する
        'インスタンスを作成する
        Dim f2 As New FS020_01Form()
        f2.TerminalIdLabel.Text = Me.TerminalIdLabel.Text
        f2.KouteiIdLabel.Text = Me.KouteiIdLabel.Text
        f2.AuthorityCodeLabel.Text = Me.AuthorityCodeLabel.Text
        f2.ListPrinterNameLabel.Text = Me.ListPrinterNameLabel.Text
        f2.LabelPrinterNameLabel1.Text = Me.LabelPrinterNameLabel1.Text
        f2.LabelPrinterNameLabel2.Text = Me.LabelPrinterNameLabel2.Text
        f2.LabelPrinterNameLabel3.Text = Me.LabelPrinterNameLabel3.Text
        f2.LabelPrinterNameLabel4.Text = Me.LabelPrinterNameLabel4.Text
        f2.LabelPrinterNameLabel5.Text = Me.LabelPrinterNameLabel5.Text
        'FS021_02画面非表示
        Me.Hide()
        '子画面を表示
        f2.ShowDialog(Me, Me.OyaOrderNoTextBox.Text, 2)
        '子画面インスタンスを開放する
        f2.Dispose()
        If Me.backMenuFlg Or Not Me.nextWindowFlg Then
            'メニューへボタン押下時
            MyOwner.backMenuFlg = True
        Else
            'FS021_02非表示を解除
            Me.Show()
        End If

    End Sub

    ''' <summary>
    ''' CSV出力処理（シンクCSV）
    ''' </summary>
    Private Sub ExporCSV(ByVal oyaOrderNo As String, ByVal orderStatus As String)
        Dim fs021_03Logic As FS021_03Logic = New FS021_03Logic
        Dim FS021_03Ds As DataSet = New DataSet("FS021_03Ds")
        Dim Mc As MessageCommon = New MessageCommon
        Dim Lc As LogicCommon = New LogicCommon
        Dim exportFlg As Boolean = False
        Dim exportSuccessFile As String = String.Empty

        Try

            '出力フラグをTRUEに
            exportFlg = True

            'CSV出力データテーブル作成
            Dim csvExportInfoDt = CreateCsvExportInfoDt()

            FS021_03Ds = fs021_03Logic.CreateSINK_CSVDataset(connection, oyaOrderNo, orderStatus)

            If (FS021_03Ds.Tables(0).Rows.Count = 0) Then
                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "シンクCSV出力")
                Exit Sub
            End If

            Dim csvInfo = From en In FS021_03Ds.Tables("FS021_03CsvDt").AsEnumerable()
                          Select New CsvInfo() With
                                {.order_no = en.Field(Of String)("order_no").ToString(),
                                 .hinban = en.Field(Of String)("hinban").ToString(),
                                 .main_l = en.Field(Of Decimal)("main_l").ToString(),
                                 .main_d = en.Field(Of Decimal)("main_d").ToString(),
                                 .main_t1 = en.Field(Of Decimal)("main_t1").ToString(),
                                 .main_t2 = en.Field(Of Decimal)("main_t2").ToString(),
                                 .kizai_syu_1 = en.Field(Of String)("kizai_syu_1"),
                                 .kizai_syu_2 = en.Field(Of String)("kizai_syu_2"),
                                 .omote_color = en.Field(Of String)("omote_color"),
                                 .ura_color = en.Field(Of String)("ura_color"),
                                 .sink_1 = en.Field(Of String)("sink_1"),
                                 .sink_1_lw = en.Field(Of String)("sink_1_lw"),
                                 .sink_1_rw = en.Field(Of String)("sink_1_rw"),
                                 .sink_1_fd = en.Field(Of String)("sink_1_fd"),
                                 .sink_2 = en.Field(Of String)("sink_2"),
                                 .sink_2_lw = en.Field(Of String)("sink_2_lw"),
                                 .sink_2_rw = en.Field(Of String)("sink_2_rw"),
                                 .sink_2_fd = en.Field(Of String)("sink_2_fd")
                              }


            For Each csvData As CsvInfo In csvInfo
                csvExportInfoDt.Rows.Add(SetCsvExportInfoDt(csvData, csvExportInfoDt))
            Next

            'ファイル名設定
            Dim fileName As String

            fileName = String.Format(FILE_NAME_FORMAT,
                                         Me.OyaOrderNoTextBox.Text)
            exportSuccessFile = fileName

            'CSV出力
            'チェックデジットのカラムをCSV出力対象外とする
            Dim excludedList As Integer() = New Integer() {}
            Lc.ConvertDataTableToCsv(csvExportInfoDt,
                                            ConfigurationManager.AppSettings("FS021_CSV_Export_FolderPass") + fileName,
                                            HEADERNAMESTRcsv,
                                            excludedList,
                                            True)


            If Not exportFlg Then
                MessageBox.Show(
                Mc.Messages("ZE00004"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = Mc.Messages("ZE00004")
            Else

            End If

        Catch ex As Exception
            LogCommon.LogError(Mc.Messages("ZE00038"),
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                Mc.Messages("ZE00038"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = Mc.Messages("ZE00038")
        End Try

    End Sub


    ''' <summary>
    ''' CSV出力処理（縁張CSV）
    ''' </summary>
    Private Sub ExporHomagCSV()
        Dim fs021_03Logic As FS021_03Logic = New FS021_03Logic
        Dim FS021_03Ds As DataSet = New DataSet("FS021_03Ds")
        Dim Mc As MessageCommon = New MessageCommon
        Dim Lc As LogicCommon = New LogicCommon
        Dim exportFlg As Boolean = False
        Dim exportSuccessFile As String = String.Empty

        Try

            '出力フラグをTRUEに
            exportFlg = True

            'CSV出力データテーブル作成
            Dim csvExportInfoDt = CreateHomagCsvExportInfoDt()

            FS021_03Ds = fs021_03Logic.CreateHOMAG_CSVDataset(connection, Me.KoOrderNoTextBox.Text)

            If (FS021_03Ds.Tables(0).Rows.Count = 0) Then
                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "縁張CSV出力")
                Exit Sub
            End If

            Dim csvInfo = From en In FS021_03Ds.Tables("FS021_03HomagCsvDt").AsEnumerable()
                          Select New HomagCsvInfo() With
                                {.order_no = en.Field(Of String)("order_no").ToString(),
                                 .kizai_syu = en.Field(Of String)("kizai_syu").ToString(),
                                 .tsuika_para2 = en.Field(Of String)("tsuika_para2").ToString(),
                                 .tsuika_para3 = en.Field(Of String)("tsuika_para3").ToString(),
                                 .main_L = en.Field(Of Decimal)("main_L"),
                                 .main_D = en.Field(Of Decimal)("main_D"),
                                 .main_T = en.Field(Of Decimal)("main_T"),
                                 .maisu = en.Field(Of Int32)("maisu"),
                                 .data_hozon_kikan = en.Field(Of Int32)("data_hozon_kikan"),
                                 .pass = en.Field(Of Int32)("pass"),
                                 .okuri_sokudo = en.Field(Of Int32)("okuri_sokudo"),
                                 .orientation1 = en.Field(Of Int32)("orientation1"),
                                 .offset = en.Field(Of Int32)("offset"),
                                 .edgemacro = en.Field(Of String)("edgemacro"),
                                 .machine_P = en.Field(Of String)("machine_P")
                              }

            For Each csvData As HomagCsvInfo In csvInfo
                csvExportInfoDt.Rows.Add(SetHomagCsvExportInfoDt(csvData, csvExportInfoDt))
            Next

            'ファイル名設定
            Dim fileName As String

            fileName = String.Format(FILE_NAME_FORMAT_HOMAG,
                                         DateTime.Now.ToString("yyyyMMdd"),
                                         DateTime.Now.ToString("HHmm"),
                                         "HOMAG4backer")
            'exportSuccessFile += String.Format(vbCrLf & "[{0}]", fileName)
            exportSuccessFile = fileName

            'CSV出力
            'チェックデジットのカラムをCSV出力対象外とする
            Dim excludedList As Integer() = New Integer() {}
            Lc.ConvertDataTableToCsv(csvExportInfoDt,
                                            FS021_Homag_CSV_Export_FolderPass + fileName,
                                            "",
                                            excludedList, False)


            If Not exportFlg Then
                MessageBox.Show(
                Mc.Messages("ZE00004"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = Mc.Messages("ZE00004")
            Else

            End If

        Catch ex As Exception
            LogCommon.LogError(Mc.Messages("ZE00038"),
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                Mc.Messages("ZE00038"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = Mc.Messages("ZE00038")
        End Try

    End Sub


    ''' <summary>
    ''' CSV出力用データテーブル作成（シンクCSV）
    ''' </summary>
    ''' <returns></returns>
    Private Function CreateCsvExportInfoDt() As DataTable
        Dim csvExportInfoDt As DataTable = New DataTable

        csvExportInfoDt.Columns.Add("order_no", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("hinban", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("main_l", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("main_d", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("main_t1", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("main_t2", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("kizai_syu_1", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("kizai_syu_2", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("omote_color", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("ura_color", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sink_1", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sink_1_lw", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sink_1_rw", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sink_1_fd", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sink_2", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sink_2_lw", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sink_2_rw", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sink_2_fd", Type.GetType("System.String"))

        Return csvExportInfoDt

    End Function


    ''' <summary>
    ''' CSV出力用データテーブル作成（縁張CSV）
    ''' </summary>
    ''' <returns></returns>
    Private Function CreateHomagCsvExportInfoDt() As DataTable
        Dim csvExportInfoDt As DataTable = New DataTable

        csvExportInfoDt.Columns.Add("order_no", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("kizai_syu", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("tsuika_para2", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("tsuika_para3", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("main_L", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("main_D", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("main_T", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("maisu", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("data_hozon_kikan", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("pass", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("okuri_sokudo", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("orientation1", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("offset", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("edgemacro", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("machine_P", Type.GetType("System.String"))

        Return csvExportInfoDt

    End Function


    ''' <summary>
    ''' CSV出力用データテーブル値セット（シンクCSV）
    ''' </summary>
    ''' <param name="csvData"></param>
    ''' <param name="dataTable"></param>
    ''' <returns></returns>
    Private Function SetCsvExportInfoDt(ByVal csvData As CsvInfo,
                                        ByVal dataTable As DataTable) As DataRow
        Dim row As DataRow = dataTable.NewRow

        row("order_no") = csvData.order_no
        row("hinban") = csvData.hinban
        row("main_l") = csvData.main_l
        row("main_d") = csvData.main_d
        row("main_t1") = csvData.main_t1
        row("main_t2") = csvData.main_t2
        row("kizai_syu_1") = csvData.kizai_syu_1
        row("kizai_syu_2") = csvData.kizai_syu_2
        row("omote_color") = csvData.omote_color
        row("ura_color") = csvData.ura_color
        row("sink_1") = csvData.sink_1
        row("sink_1_lw") = csvData.sink_1_lw
        row("sink_1_rw") = csvData.sink_1_rw
        row("sink_1_fd") = csvData.sink_1_fd
        row("sink_2") = csvData.sink_2
        row("sink_2_lw") = csvData.sink_2_lw
        row("sink_2_rw") = csvData.sink_2_rw
        row("sink_2_fd") = csvData.sink_2_fd

        Return row

    End Function

    ''' <summary>
    ''' CSV出力用データテーブル値セット（縁張CSV）
    ''' </summary>
    ''' <param name="csvData"></param>
    ''' <param name="dataTable"></param>
    ''' <returns></returns>
    Private Function SetHomagCsvExportInfoDt(ByVal csvData As HomagCsvInfo,
                                        ByVal dataTable As DataTable) As DataRow
        Dim row As DataRow = dataTable.NewRow

        row("order_no") = csvData.order_no
        row("kizai_syu") = csvData.kizai_syu
        row("tsuika_para2") = csvData.tsuika_para2
        row("tsuika_para3") = csvData.tsuika_para3
        row("main_L") = csvData.main_L
        row("main_D") = csvData.main_D
        row("main_T") = csvData.main_T
        row("maisu") = csvData.maisu
        row("data_hozon_kikan") = csvData.data_hozon_kikan
        row("pass") = csvData.pass
        row("okuri_sokudo") = csvData.okuri_sokudo
        row("orientation1") = csvData.orientation1
        row("offset") = csvData.offset
        row("edgemacro") = csvData.edgemacro
        row("machine_P") = csvData.machine_P

        Return row

    End Function



    Private Class CsvInfo

        Public Property order_no As String
        Public Property hinban As String
        Public Property main_l As String
        Public Property main_d As String
        Public Property main_t1 As String
        Public Property main_t2 As String
        Public Property kizai_syu_1 As String
        Public Property kizai_syu_2 As String
        Public Property omote_color As String
        Public Property ura_color As String
        Public Property sink_1 As String
        Public Property sink_1_lw As String
        Public Property sink_1_rw As String
        Public Property sink_1_fd As String
        Public Property sink_2 As String
        Public Property sink_2_lw As String
        Public Property sink_2_rw As String
        Public Property sink_2_fd As String

    End Class

    Private Class HomagCsvInfo

        Public Property order_no As String
        Public Property kizai_syu As String
        Public Property tsuika_para2 As String
        Public Property tsuika_para3 As String
        Public Property main_L As String
        Public Property main_D As String
        Public Property main_T As String
        Public Property maisu As String
        Public Property data_hozon_kikan As String
        Public Property pass As String
        Public Property okuri_sokudo As String
        Public Property orientation1 As String
        Public Property offset As String
        Public Property edgemacro As String
        Public Property machine_P As String

    End Class

    Private Sub ABSComboBox_SelectedValueChanged(sender As Object, e As EventArgs) Handles ABSComboBox.SelectedValueChanged
        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
        Dim ds As DataSet = New DataSet("FS021_03Ds")
        Dim Lg As FS021_03Logic = New FS021_03Logic

        If Not initSettei1 Then
            If ABSComboBox.SelectedValue.ToString() <> "" Then
                '--選択肢：ABS属性値を取得し設定する--
                ds = Lg.GetABSZokuseiGetDt(connection, ds, ABSComboBox.SelectedValue.ToString())

                If (ds.Tables("FS021_03ABSZokuseiGetDt").Rows.Count > 0) Then

                    Me.ABSFrontTextBox.Text = ds.Tables("FS021_03ABSZokuseiGetDt").Rows(0).Field(Of String)("abs_front_color")
                    Me.ABSBackTextBox.Text = ds.Tables("FS021_03ABSZokuseiGetDt").Rows(0).Field(Of String)("abs_back_color")
                    Me.ABSLeftTextBox.Text = ds.Tables("FS021_03ABSZokuseiGetDt").Rows(0).Field(Of String)("abs_left_color")
                    Me.ABSRightTextBox.Text = ds.Tables("FS021_03ABSZokuseiGetDt").Rows(0).Field(Of String)("abs_right_color")

                End If
            End If

        End If
    End Sub
End Class
