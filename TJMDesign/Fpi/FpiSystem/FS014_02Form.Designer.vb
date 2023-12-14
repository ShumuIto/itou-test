<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS014_02Form
    Inherits TJMDesign.Fpi.FpiBase.MainBaseForm

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.SeisanCycleLabel = New MetroFramework.Controls.MetroLabel()
        Me.KubunLabel = New MetroFramework.Controls.MetroLabel()
        Me.RecordCountLabel = New MetroFramework.Controls.MetroLabel()
        Me.C1Label = New MetroFramework.Controls.MetroLabel()
        Me.Label6 = New MetroFramework.Controls.MetroLabel()
        Me.C0Label = New MetroFramework.Controls.MetroLabel()
        Me.Label4 = New MetroFramework.Controls.MetroLabel()
        Me.SeisanCycleComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.seisanDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.Label3 = New MetroFramework.Controls.MetroLabel()
        Me.ExecuteButton = New MetroFramework.Controls.MetroButton()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.printChk = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ita_atsu = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.chuban_sunpou = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.menzai_color_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.koguchi_color_name = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrdernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FS01402DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS014_02Ds1 = New TJMDesign.Fpi.FpiSystem.FS014_02Ds()
        Me.JissekiButton = New MetroFramework.Controls.MetroButton()
        Me.ResultCheckBox = New MetroFramework.Controls.MetroCheckBox()
        Me.HtmlPanel1 = New MetroFramework.Drawing.Html.HtmlPanel()
        Me.MetroTile8 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile7 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile6 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile5 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile4 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile3 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile2 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile1 = New MetroFramework.Controls.MetroTile()
        Me.YoteiJissekiButton = New MetroFramework.Controls.MetroButton()
        Me.MetroTile9 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile10 = New MetroFramework.Controls.MetroTile()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS01402DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS014_02Ds1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HtmlPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'MessageLabel
        '
        Me.MessageLabel.Location = New System.Drawing.Point(10, 650)
        Me.MessageLabel.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        '
        'SeisanCycleLabel
        '
        Me.SeisanCycleLabel.AutoSize = True
        Me.SeisanCycleLabel.Location = New System.Drawing.Point(335, 106)
        Me.SeisanCycleLabel.Name = "SeisanCycleLabel"
        Me.SeisanCycleLabel.Size = New System.Drawing.Size(55, 19)
        Me.SeisanCycleLabel.TabIndex = 1080
        Me.SeisanCycleLabel.Text = "AM/PM"
        '
        'KubunLabel
        '
        Me.KubunLabel.AutoSize = True
        Me.KubunLabel.FontSize = MetroFramework.MetroLabelSize.Tall
        Me.KubunLabel.Location = New System.Drawing.Point(396, 84)
        Me.KubunLabel.Name = "KubunLabel"
        Me.KubunLabel.Size = New System.Drawing.Size(61, 25)
        Me.KubunLabel.TabIndex = 1079
        Me.KubunLabel.Text = "Label2"
        '
        'RecordCountLabel
        '
        Me.RecordCountLabel.AutoSize = True
        Me.RecordCountLabel.Location = New System.Drawing.Point(109, 182)
        Me.RecordCountLabel.Name = "RecordCountLabel"
        Me.RecordCountLabel.Size = New System.Drawing.Size(37, 19)
        Me.RecordCountLabel.TabIndex = 1077
        Me.RecordCountLabel.Text = "件数"
        '
        'C1Label
        '
        Me.C1Label.AutoSize = True
        Me.C1Label.Location = New System.Drawing.Point(1039, 132)
        Me.C1Label.Name = "C1Label"
        Me.C1Label.Size = New System.Drawing.Size(47, 19)
        Me.C1Label.TabIndex = 1063
        Me.C1Label.Text = "Label7"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(992, 132)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(51, 19)
        Me.Label6.TabIndex = 1062
        Me.Label6.Text = "実績数"
        '
        'C0Label
        '
        Me.C0Label.AutoSize = True
        Me.C0Label.Location = New System.Drawing.Point(1039, 110)
        Me.C0Label.Name = "C0Label"
        Me.C0Label.Size = New System.Drawing.Size(47, 19)
        Me.C0Label.TabIndex = 1061
        Me.C0Label.Text = "Label5"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(992, 110)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(51, 19)
        Me.Label4.TabIndex = 1060
        Me.Label4.Text = "予定数"
        '
        'SeisanCycleComboBox
        '
        Me.SeisanCycleComboBox.FormattingEnabled = True
        Me.SeisanCycleComboBox.ItemHeight = 23
        Me.SeisanCycleComboBox.Location = New System.Drawing.Point(341, 122)
        Me.SeisanCycleComboBox.Name = "SeisanCycleComboBox"
        Me.SeisanCycleComboBox.Size = New System.Drawing.Size(51, 29)
        Me.SeisanCycleComboBox.TabIndex = 2
        Me.SeisanCycleComboBox.UseSelectable = True
        '
        'seisanDateTimePicker
        '
        Me.seisanDateTimePicker.CustomFormat = ""
        Me.seisanDateTimePicker.Location = New System.Drawing.Point(185, 122)
        Me.seisanDateTimePicker.MinimumSize = New System.Drawing.Size(0, 29)
        Me.seisanDateTimePicker.Name = "seisanDateTimePicker"
        Me.seisanDateTimePicker.Size = New System.Drawing.Size(138, 29)
        Me.seisanDateTimePicker.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(125, 130)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(51, 19)
        Me.Label3.TabIndex = 1057
        Me.Label3.Text = "生産日"
        '
        'ExecuteButton
        '
        Me.ExecuteButton.Location = New System.Drawing.Point(28, 157)
        Me.ExecuteButton.Name = "ExecuteButton"
        Me.ExecuteButton.Size = New System.Drawing.Size(75, 23)
        Me.ExecuteButton.TabIndex = 3
        Me.ExecuteButton.Text = "印刷"
        Me.ExecuteButton.UseSelectable = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToResizeRows = False
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.printChk, Me.DataGridViewTextBoxColumn1, Me.ita_atsu, Me.chuban_sunpou, Me.menzai_color_name, Me.koguchi_color_name, Me.OrdernoDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS01402DtBindingSource
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle8
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.Silver
        Me.DataGridView1.Location = New System.Drawing.Point(29, 201)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.DataGridView1.RowHeadersWidth = 60
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridView1.RowTemplate.Height = 40
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(741, 434)
        Me.DataGridView1.TabIndex = 1083
        '
        'printChk
        '
        Me.printChk.HeaderText = "print_chk"
        Me.printChk.Name = "printChk"
        Me.printChk.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.printChk.Width = 88
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "chakkoujun_no"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.DataGridViewTextBoxColumn1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridViewTextBoxColumn1.HeaderText = "chakkoujun_no"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.DataGridViewTextBoxColumn1.Width = 124
        '
        'ita_atsu
        '
        Me.ita_atsu.DataPropertyName = "ita_atsu"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.ita_atsu.DefaultCellStyle = DataGridViewCellStyle3
        Me.ita_atsu.HeaderText = "ita_atsu"
        Me.ita_atsu.Name = "ita_atsu"
        Me.ita_atsu.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ita_atsu.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.ita_atsu.Width = 79
        '
        'chuban_sunpou
        '
        Me.chuban_sunpou.DataPropertyName = "chuban_sunpou"
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.chuban_sunpou.DefaultCellStyle = DataGridViewCellStyle4
        Me.chuban_sunpou.HeaderText = "chuban_sunpou"
        Me.chuban_sunpou.Name = "chuban_sunpou"
        Me.chuban_sunpou.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.chuban_sunpou.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.chuban_sunpou.Width = 129
        '
        'menzai_color_name
        '
        Me.menzai_color_name.DataPropertyName = "menzai_color_name"
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.menzai_color_name.DefaultCellStyle = DataGridViewCellStyle5
        Me.menzai_color_name.HeaderText = "menzai_color_name"
        Me.menzai_color_name.Name = "menzai_color_name"
        Me.menzai_color_name.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.menzai_color_name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.menzai_color_name.Width = 151
        '
        'koguchi_color_name
        '
        Me.koguchi_color_name.DataPropertyName = "koguchi_color_name"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.koguchi_color_name.DefaultCellStyle = DataGridViewCellStyle6
        Me.koguchi_color_name.HeaderText = "koguchi_color_name"
        Me.koguchi_color_name.Name = "koguchi_color_name"
        Me.koguchi_color_name.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.koguchi_color_name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.koguchi_color_name.Width = 156
        '
        'OrdernoDataGridViewTextBoxColumn
        '
        Me.OrdernoDataGridViewTextBoxColumn.DataPropertyName = "order_no"
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.OrdernoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle7
        Me.OrdernoDataGridViewTextBoxColumn.HeaderText = "order_no"
        Me.OrdernoDataGridViewTextBoxColumn.Name = "OrdernoDataGridViewTextBoxColumn"
        Me.OrdernoDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OrdernoDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.OrdernoDataGridViewTextBoxColumn.Width = 160
        '
        'FS01402DtBindingSource
        '
        Me.FS01402DtBindingSource.DataMember = "FS014_02Dt"
        Me.FS01402DtBindingSource.DataSource = Me.FS014_02Ds1
        '
        'FS014_02Ds1
        '
        Me.FS014_02Ds1.DataSetName = "FS014_02Ds"
        Me.FS014_02Ds1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'JissekiButton
        '
        Me.JissekiButton.Location = New System.Drawing.Point(809, 157)
        Me.JissekiButton.Name = "JissekiButton"
        Me.JissekiButton.Size = New System.Drawing.Size(112, 23)
        Me.JissekiButton.TabIndex = 1084
        Me.JissekiButton.Text = "再発行画面へ"
        Me.JissekiButton.UseSelectable = True
        '
        'ResultCheckBox
        '
        Me.ResultCheckBox.AutoSize = True
        Me.ResultCheckBox.Location = New System.Drawing.Point(30, 186)
        Me.ResultCheckBox.Name = "ResultCheckBox"
        Me.ResultCheckBox.Size = New System.Drawing.Size(62, 15)
        Me.ResultCheckBox.TabIndex = 1086
        Me.ResultCheckBox.Text = "全選択"
        Me.ResultCheckBox.UseSelectable = True
        '
        'HtmlPanel1
        '
        Me.HtmlPanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HtmlPanel1.AutoScroll = True
        Me.HtmlPanel1.AutoScrollMinSize = New System.Drawing.Size(485, 0)
        Me.HtmlPanel1.BackColor = System.Drawing.SystemColors.Window
        Me.HtmlPanel1.Controls.Add(Me.MetroTile10)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile9)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile8)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile7)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile6)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile5)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile4)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile3)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile2)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile1)
        Me.HtmlPanel1.Location = New System.Drawing.Point(806, 189)
        Me.HtmlPanel1.Name = "HtmlPanel1"
        Me.HtmlPanel1.Size = New System.Drawing.Size(485, 446)
        Me.HtmlPanel1.TabIndex = 1087
        '
        'MetroTile8
        '
        Me.MetroTile8.ActiveControl = Nothing
        Me.MetroTile8.Location = New System.Drawing.Point(323, 13)
        Me.MetroTile8.Name = "MetroTile8"
        Me.MetroTile8.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile8.TabIndex = 1081
        Me.MetroTile8.Text = "主LJ"
        Me.MetroTile8.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile8.UseSelectable = True
        '
        'MetroTile7
        '
        Me.MetroTile7.ActiveControl = Nothing
        Me.MetroTile7.Location = New System.Drawing.Point(323, 64)
        Me.MetroTile7.Name = "MetroTile7"
        Me.MetroTile7.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile7.TabIndex = 1080
        Me.MetroTile7.Text = "補LJ"
        Me.MetroTile7.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile7.UseSelectable = True
        '
        'MetroTile6
        '
        Me.MetroTile6.ActiveControl = Nothing
        Me.MetroTile6.Location = New System.Drawing.Point(164, 115)
        Me.MetroTile6.Name = "MetroTile6"
        Me.MetroTile6.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile6.TabIndex = 1079
        Me.MetroTile6.Text = "引LX"
        Me.MetroTile6.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile6.UseSelectable = True
        '
        'MetroTile5
        '
        Me.MetroTile5.ActiveControl = Nothing
        Me.MetroTile5.Location = New System.Drawing.Point(323, 115)
        Me.MetroTile5.Name = "MetroTile5"
        Me.MetroTile5.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile5.TabIndex = 1078
        Me.MetroTile5.Text = "引LJ"
        Me.MetroTile5.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile5.UseSelectable = True
        '
        'MetroTile4
        '
        Me.MetroTile4.ActiveControl = Nothing
        Me.MetroTile4.Location = New System.Drawing.Point(163, 64)
        Me.MetroTile4.Name = "MetroTile4"
        Me.MetroTile4.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile4.TabIndex = 1077
        Me.MetroTile4.Text = "補LX"
        Me.MetroTile4.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile4.UseSelectable = True
        '
        'MetroTile3
        '
        Me.MetroTile3.ActiveControl = Nothing
        Me.MetroTile3.Location = New System.Drawing.Point(3, 64)
        Me.MetroTile3.Name = "MetroTile3"
        Me.MetroTile3.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile3.TabIndex = 1076
        Me.MetroTile3.Text = "補イ"
        Me.MetroTile3.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile3.UseSelectable = True
        '
        'MetroTile2
        '
        Me.MetroTile2.ActiveControl = Nothing
        Me.MetroTile2.Location = New System.Drawing.Point(163, 13)
        Me.MetroTile2.Name = "MetroTile2"
        Me.MetroTile2.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile2.TabIndex = 1075
        Me.MetroTile2.Text = "主LX"
        Me.MetroTile2.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile2.UseSelectable = True
        '
        'MetroTile1
        '
        Me.MetroTile1.ActiveControl = Nothing
        Me.MetroTile1.Location = New System.Drawing.Point(3, 13)
        Me.MetroTile1.Name = "MetroTile1"
        Me.MetroTile1.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile1.TabIndex = 1074
        Me.MetroTile1.Text = "主イ"
        Me.MetroTile1.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile1.UseSelectable = True
        '
        'YoteiJissekiButton
        '
        Me.YoteiJissekiButton.Location = New System.Drawing.Point(937, 157)
        Me.YoteiJissekiButton.Name = "YoteiJissekiButton"
        Me.YoteiJissekiButton.Size = New System.Drawing.Size(150, 23)
        Me.YoteiJissekiButton.TabIndex = 1088
        Me.YoteiJissekiButton.Text = "区分ごとの予定実績"
        Me.YoteiJissekiButton.UseSelectable = True
        '
        'MetroTile9
        '
        Me.MetroTile9.ActiveControl = Nothing
        Me.MetroTile9.Location = New System.Drawing.Point(164, 166)
        Me.MetroTile9.Name = "MetroTile9"
        Me.MetroTile9.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile9.TabIndex = 1082
        Me.MetroTile9.Text = "セLX"
        Me.MetroTile9.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile9.UseSelectable = True
        '
        'MetroTile10
        '
        Me.MetroTile10.ActiveControl = Nothing
        Me.MetroTile10.Location = New System.Drawing.Point(323, 166)
        Me.MetroTile10.Name = "MetroTile10"
        Me.MetroTile10.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile10.TabIndex = 1083
        Me.MetroTile10.Text = "セLS"
        Me.MetroTile10.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile10.UseSelectable = True
        '
        'FS014_02Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.YoteiJissekiButton)
        Me.Controls.Add(Me.HtmlPanel1)
        Me.Controls.Add(Me.ResultCheckBox)
        Me.Controls.Add(Me.JissekiButton)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.ExecuteButton)
        Me.Controls.Add(Me.SeisanCycleLabel)
        Me.Controls.Add(Me.KubunLabel)
        Me.Controls.Add(Me.RecordCountLabel)
        Me.Controls.Add(Me.C1Label)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.C0Label)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.SeisanCycleComboBox)
        Me.Controls.Add(Me.seisanDateTimePicker)
        Me.Controls.Add(Me.Label3)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "FS014_02Form"
        Me.Padding = New System.Windows.Forms.Padding(33, 90, 33, 30)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.seisanDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.SeisanCycleComboBox, 0)
        Me.Controls.SetChildIndex(Me.Label4, 0)
        Me.Controls.SetChildIndex(Me.C0Label, 0)
        Me.Controls.SetChildIndex(Me.Label6, 0)
        Me.Controls.SetChildIndex(Me.C1Label, 0)
        Me.Controls.SetChildIndex(Me.RecordCountLabel, 0)
        Me.Controls.SetChildIndex(Me.KubunLabel, 0)
        Me.Controls.SetChildIndex(Me.SeisanCycleLabel, 0)
        Me.Controls.SetChildIndex(Me.ExecuteButton, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        Me.Controls.SetChildIndex(Me.JissekiButton, 0)
        Me.Controls.SetChildIndex(Me.ResultCheckBox, 0)
        Me.Controls.SetChildIndex(Me.HtmlPanel1, 0)
        Me.Controls.SetChildIndex(Me.YoteiJissekiButton, 0)
        Me.Controls.SetChildIndex(Me.LabelConseptMessage, 0)
        Me.Controls.SetChildIndex(Me.MenuButton, 0)
        Me.Controls.SetChildIndex(Me.TerminalIdLabel, 0)
        Me.Controls.SetChildIndex(Me.WindowName, 0)
        Me.Controls.SetChildIndex(Me.KouteiIdLabel, 0)
        Me.Controls.SetChildIndex(Me.AuthorityCodeLabel, 0)
        Me.Controls.SetChildIndex(Me.ListPrinterNameLabel, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel1, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel2, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel3, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel4, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel5, 0)
        Me.Controls.SetChildIndex(Me.MessageLabel, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS01402DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS014_02Ds1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HtmlPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents SeisanCycleLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents KubunLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents RecordCountLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents C1Label As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label6 As MetroFramework.Controls.MetroLabel
    Friend WithEvents C0Label As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label4 As MetroFramework.Controls.MetroLabel
    Friend WithEvents SeisanCycleComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents seisanDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents Label3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ExecuteButton As MetroFramework.Controls.MetroButton
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents JissekiButton As MetroFramework.Controls.MetroButton
    Friend WithEvents ResultCheckBox As MetroFramework.Controls.MetroCheckBox
    Friend WithEvents HtmlPanel1 As MetroFramework.Drawing.Html.HtmlPanel
    Friend WithEvents MetroTile6 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile5 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile4 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile3 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile2 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile1 As MetroFramework.Controls.MetroTile
    Friend WithEvents FS014_02Ds1 As FS014_02Ds
    Friend WithEvents FS01402DtBindingSource As BindingSource
    Friend WithEvents YoteiJissekiButton As MetroFramework.Controls.MetroButton
    Friend WithEvents printChk As DataGridViewCheckBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents ita_atsu As DataGridViewTextBoxColumn
    Friend WithEvents chuban_sunpou As DataGridViewTextBoxColumn
    Friend WithEvents menzai_color_name As DataGridViewTextBoxColumn
    Friend WithEvents koguchi_color_name As DataGridViewTextBoxColumn
    Friend WithEvents OrdernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MetroTile7 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile8 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile10 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile9 As MetroFramework.Controls.MetroTile
End Class
