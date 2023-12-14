<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS002_02Form
    Inherits TJMDesign.Fpi.FpiBase.MainBaseForm

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.SeisanCycleLabel = New MetroFramework.Controls.MetroLabel()
        Me.KubunLabel = New MetroFramework.Controls.MetroLabel()
        Me.FS00202DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS002_02Ds = New TJMDesign.Fpi.FpiSystem.FS002_02Ds()
        Me.RecordCountLabel = New MetroFramework.Controls.MetroLabel()
        Me.C1Label = New MetroFramework.Controls.MetroLabel()
        Me.Label6 = New MetroFramework.Controls.MetroLabel()
        Me.C0Label = New MetroFramework.Controls.MetroLabel()
        Me.Label4 = New MetroFramework.Controls.MetroLabel()
        Me.SeisanCycleComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.seisanDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.Label3 = New MetroFramework.Controls.MetroLabel()
        Me.C2Label = New MetroFramework.Controls.MetroLabel()
        Me.Label1 = New MetroFramework.Controls.MetroLabel()
        Me.ExecuteButton = New MetroFramework.Controls.MetroButton()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.printChk = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ChakkoujunnoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrdernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemnameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Piclist3DataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pic_print_flags = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.mikanList = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.JissekiButton = New MetroFramework.Controls.MetroButton()
        Me.ResultCheckBox = New MetroFramework.Controls.MetroCheckBox()
        Me.HtmlPanel1 = New MetroFramework.Drawing.Html.HtmlPanel()
        Me.MetroTile13 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile14 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile15 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile7 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile8 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile9 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile10 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile11 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile12 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile6 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile5 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile4 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile3 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile2 = New MetroFramework.Controls.MetroTile()
        Me.MetroTile1 = New MetroFramework.Controls.MetroTile()
        Me.TantoshaComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.Label7 = New MetroFramework.Controls.MetroLabel()
        Me.YoteiJissekiButton = New MetroFramework.Controls.MetroButton()
        CType(Me.FS00202DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS002_02Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HtmlPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'MessageLabel
        '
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
        'FS00202DtBindingSource
        '
        Me.FS00202DtBindingSource.DataMember = "FS002_02Dt"
        Me.FS00202DtBindingSource.DataSource = Me.FS002_02Ds
        '
        'FS002_02Ds
        '
        Me.FS002_02Ds.DataSetName = "FS002_02Ds"
        Me.FS002_02Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'RecordCountLabel
        '
        Me.RecordCountLabel.AutoSize = True
        Me.RecordCountLabel.BackColor = System.Drawing.Color.Transparent
        Me.RecordCountLabel.Location = New System.Drawing.Point(109, 179)
        Me.RecordCountLabel.Name = "RecordCountLabel"
        Me.RecordCountLabel.Size = New System.Drawing.Size(37, 19)
        Me.RecordCountLabel.TabIndex = 1077
        Me.RecordCountLabel.Text = "件数"
        '
        'C1Label
        '
        Me.C1Label.AutoSize = True
        Me.C1Label.Location = New System.Drawing.Point(730, 132)
        Me.C1Label.Name = "C1Label"
        Me.C1Label.Size = New System.Drawing.Size(47, 19)
        Me.C1Label.TabIndex = 1063
        Me.C1Label.Text = "Label7"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(683, 131)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(51, 19)
        Me.Label6.TabIndex = 1062
        Me.Label6.Text = "実績数"
        '
        'C0Label
        '
        Me.C0Label.AutoSize = True
        Me.C0Label.Location = New System.Drawing.Point(730, 110)
        Me.C0Label.Name = "C0Label"
        Me.C0Label.Size = New System.Drawing.Size(47, 19)
        Me.C0Label.TabIndex = 1061
        Me.C0Label.Text = "Label5"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(683, 110)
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
        'C2Label
        '
        Me.C2Label.AutoSize = True
        Me.C2Label.Location = New System.Drawing.Point(128, 90)
        Me.C2Label.Name = "C2Label"
        Me.C2Label.Size = New System.Drawing.Size(47, 19)
        Me.C2Label.TabIndex = 1056
        Me.C2Label.Text = "Label2"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(29, 90)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 19)
        Me.Label1.TabIndex = 1055
        Me.Label1.Text = "端末完了数計"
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
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer))
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.printChk, Me.ChakkoujunnoDataGridViewTextBoxColumn, Me.OrdernoDataGridViewTextBoxColumn, Me.ItemnameDataGridViewTextBoxColumn, Me.Piclist3DataGridViewTextBoxColumn, Me.pic_print_flags, Me.mikanList})
        Me.DataGridView1.DataSource = Me.FS00202DtBindingSource
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle5
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(29, 201)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.DataGridView1.RowHeadersWidth = 60
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridView1.RowTemplate.Height = 21
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(692, 434)
        Me.DataGridView1.TabIndex = 1083
        '
        'printChk
        '
        Me.printChk.HeaderText = "print_chk"
        Me.printChk.Name = "printChk"
        Me.printChk.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.printChk.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'ChakkoujunnoDataGridViewTextBoxColumn
        '
        Me.ChakkoujunnoDataGridViewTextBoxColumn.DataPropertyName = "chakkoujun_no"
        Me.ChakkoujunnoDataGridViewTextBoxColumn.HeaderText = "chakkoujun_no"
        Me.ChakkoujunnoDataGridViewTextBoxColumn.Name = "ChakkoujunnoDataGridViewTextBoxColumn"
        '
        'OrdernoDataGridViewTextBoxColumn
        '
        Me.OrdernoDataGridViewTextBoxColumn.DataPropertyName = "order_no"
        Me.OrdernoDataGridViewTextBoxColumn.HeaderText = "order_no"
        Me.OrdernoDataGridViewTextBoxColumn.Name = "OrdernoDataGridViewTextBoxColumn"
        Me.OrdernoDataGridViewTextBoxColumn.Width = 120
        '
        'ItemnameDataGridViewTextBoxColumn
        '
        Me.ItemnameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells
        Me.ItemnameDataGridViewTextBoxColumn.DataPropertyName = "item_name"
        Me.ItemnameDataGridViewTextBoxColumn.HeaderText = "item_name"
        Me.ItemnameDataGridViewTextBoxColumn.MinimumWidth = 200
        Me.ItemnameDataGridViewTextBoxColumn.Name = "ItemnameDataGridViewTextBoxColumn"
        Me.ItemnameDataGridViewTextBoxColumn.Width = 200
        '
        'Piclist3DataGridViewTextBoxColumn
        '
        Me.Piclist3DataGridViewTextBoxColumn.DataPropertyName = "pic_list_3"
        Me.Piclist3DataGridViewTextBoxColumn.HeaderText = "pic_list_3"
        Me.Piclist3DataGridViewTextBoxColumn.Name = "Piclist3DataGridViewTextBoxColumn"
        '
        'pic_print_flags
        '
        Me.pic_print_flags.DataPropertyName = "pic_print_flags"
        Me.pic_print_flags.HeaderText = "pic_print_flags"
        Me.pic_print_flags.MaxInputLength = 100
        Me.pic_print_flags.Name = "pic_print_flags"
        Me.pic_print_flags.Visible = False
        '
        'mikanList
        '
        Me.mikanList.HeaderText = "mikanList"
        Me.mikanList.Name = "mikanList"
        Me.mikanList.Visible = False
        '
        'JissekiButton
        '
        Me.JissekiButton.Location = New System.Drawing.Point(498, 157)
        Me.JissekiButton.Name = "JissekiButton"
        Me.JissekiButton.Size = New System.Drawing.Size(112, 23)
        Me.JissekiButton.TabIndex = 1084
        Me.JissekiButton.Text = "再発行画面へ"
        Me.JissekiButton.UseSelectable = True
        '
        'ResultCheckBox
        '
        Me.ResultCheckBox.AutoSize = True
        Me.ResultCheckBox.Location = New System.Drawing.Point(29, 183)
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
        Me.HtmlPanel1.AutoScrollMinSize = New System.Drawing.Size(518, 0)
        Me.HtmlPanel1.BackColor = System.Drawing.SystemColors.Window
        Me.HtmlPanel1.Controls.Add(Me.MetroTile13)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile14)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile15)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile7)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile8)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile9)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile10)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile11)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile12)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile6)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile5)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile4)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile3)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile2)
        Me.HtmlPanel1.Controls.Add(Me.MetroTile1)
        Me.HtmlPanel1.Location = New System.Drawing.Point(727, 189)
        Me.HtmlPanel1.Name = "HtmlPanel1"
        Me.HtmlPanel1.Size = New System.Drawing.Size(518, 382)
        Me.HtmlPanel1.TabIndex = 1087
        '
        'MetroTile13
        '
        Me.MetroTile13.ActiveControl = Nothing
        Me.MetroTile13.Location = New System.Drawing.Point(3, 215)
        Me.MetroTile13.Name = "MetroTile13"
        Me.MetroTile13.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile13.TabIndex = 1091
        Me.MetroTile13.Text = "組LX"
        Me.MetroTile13.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile13.UseSelectable = True
        '
        'MetroTile14
        '
        Me.MetroTile14.ActiveControl = Nothing
        Me.MetroTile14.Location = New System.Drawing.Point(163, 215)
        Me.MetroTile14.Name = "MetroTile14"
        Me.MetroTile14.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile14.TabIndex = 1090
        Me.MetroTile14.Text = "2F 組LX"
        Me.MetroTile14.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile14.UseSelectable = True
        '
        'MetroTile15
        '
        Me.MetroTile15.ActiveControl = Nothing
        Me.MetroTile15.Location = New System.Drawing.Point(323, 215)
        Me.MetroTile15.Name = "MetroTile15"
        Me.MetroTile15.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile15.TabIndex = 1089
        Me.MetroTile15.Text = "2F 引LX"
        Me.MetroTile15.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile15.UseSelectable = True
        '
        'MetroTile7
        '
        Me.MetroTile7.ActiveControl = Nothing
        Me.MetroTile7.Location = New System.Drawing.Point(3, 113)
        Me.MetroTile7.Name = "MetroTile7"
        Me.MetroTile7.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile7.TabIndex = 1085
        Me.MetroTile7.Text = "組GX"
        Me.MetroTile7.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile7.UseSelectable = True
        '
        'MetroTile8
        '
        Me.MetroTile8.ActiveControl = Nothing
        Me.MetroTile8.Location = New System.Drawing.Point(163, 113)
        Me.MetroTile8.Name = "MetroTile8"
        Me.MetroTile8.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile8.TabIndex = 1084
        Me.MetroTile8.Text = "2F 組GX"
        Me.MetroTile8.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile8.UseSelectable = True
        '
        'MetroTile9
        '
        Me.MetroTile9.ActiveControl = Nothing
        Me.MetroTile9.Location = New System.Drawing.Point(323, 113)
        Me.MetroTile9.Name = "MetroTile9"
        Me.MetroTile9.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile9.TabIndex = 1083
        Me.MetroTile9.Text = "2F 引GX"
        Me.MetroTile9.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile9.UseSelectable = True
        '
        'MetroTile10
        '
        Me.MetroTile10.ActiveControl = Nothing
        Me.MetroTile10.Location = New System.Drawing.Point(3, 164)
        Me.MetroTile10.Name = "MetroTile10"
        Me.MetroTile10.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile10.TabIndex = 1082
        Me.MetroTile10.Text = "組LJ"
        Me.MetroTile10.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile10.UseSelectable = True
        '
        'MetroTile11
        '
        Me.MetroTile11.ActiveControl = Nothing
        Me.MetroTile11.Location = New System.Drawing.Point(163, 164)
        Me.MetroTile11.Name = "MetroTile11"
        Me.MetroTile11.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile11.TabIndex = 1081
        Me.MetroTile11.Text = "2F 組LJ"
        Me.MetroTile11.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile11.UseSelectable = True
        '
        'MetroTile12
        '
        Me.MetroTile12.ActiveControl = Nothing
        Me.MetroTile12.Location = New System.Drawing.Point(323, 164)
        Me.MetroTile12.Name = "MetroTile12"
        Me.MetroTile12.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile12.TabIndex = 1080
        Me.MetroTile12.Text = "2F 引LJ"
        Me.MetroTile12.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile12.UseSelectable = True
        '
        'MetroTile6
        '
        Me.MetroTile6.ActiveControl = Nothing
        Me.MetroTile6.Location = New System.Drawing.Point(323, 64)
        Me.MetroTile6.Name = "MetroTile6"
        Me.MetroTile6.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile6.TabIndex = 1079
        Me.MetroTile6.Text = "2F 引GJ"
        Me.MetroTile6.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile6.UseSelectable = True
        '
        'MetroTile5
        '
        Me.MetroTile5.ActiveControl = Nothing
        Me.MetroTile5.Location = New System.Drawing.Point(163, 64)
        Me.MetroTile5.Name = "MetroTile5"
        Me.MetroTile5.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile5.TabIndex = 1078
        Me.MetroTile5.Text = "2F 組GJ"
        Me.MetroTile5.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile5.UseSelectable = True
        '
        'MetroTile4
        '
        Me.MetroTile4.ActiveControl = Nothing
        Me.MetroTile4.Location = New System.Drawing.Point(3, 64)
        Me.MetroTile4.Name = "MetroTile4"
        Me.MetroTile4.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile4.TabIndex = 1077
        Me.MetroTile4.Text = "組GJ"
        Me.MetroTile4.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile4.UseSelectable = True
        '
        'MetroTile3
        '
        Me.MetroTile3.ActiveControl = Nothing
        Me.MetroTile3.Location = New System.Drawing.Point(323, 13)
        Me.MetroTile3.Name = "MetroTile3"
        Me.MetroTile3.Size = New System.Drawing.Size(154, 45)
        Me.MetroTile3.TabIndex = 1076
        Me.MetroTile3.Text = "2F 引イ"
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
        Me.MetroTile2.Text = "2F 組イ"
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
        Me.MetroTile1.Text = "組イ"
        Me.MetroTile1.TileTextFontSize = MetroFramework.MetroTileTextSize.Tall
        Me.MetroTile1.UseSelectable = True
        '
        'TantoshaComboBox
        '
        Me.TantoshaComboBox.FormattingEnabled = True
        Me.TantoshaComboBox.ItemHeight = 23
        Me.TantoshaComboBox.Location = New System.Drawing.Point(185, 155)
        Me.TantoshaComboBox.Name = "TantoshaComboBox"
        Me.TantoshaComboBox.Size = New System.Drawing.Size(138, 29)
        Me.TantoshaComboBox.TabIndex = 1092
        Me.TantoshaComboBox.UseSelectable = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(126, 162)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(51, 19)
        Me.Label7.TabIndex = 1091
        Me.Label7.Text = "担当者"
        '
        'YoteiJissekiButton
        '
        Me.YoteiJissekiButton.Location = New System.Drawing.Point(627, 157)
        Me.YoteiJissekiButton.Name = "YoteiJissekiButton"
        Me.YoteiJissekiButton.Size = New System.Drawing.Size(150, 23)
        Me.YoteiJissekiButton.TabIndex = 1084
        Me.YoteiJissekiButton.Text = "区分ごとの予定実績"
        Me.YoteiJissekiButton.UseSelectable = True
        '
        'FS002_02Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.TantoshaComboBox)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.HtmlPanel1)
        Me.Controls.Add(Me.ResultCheckBox)
        Me.Controls.Add(Me.YoteiJissekiButton)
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
        Me.Controls.Add(Me.C2Label)
        Me.Controls.Add(Me.Label1)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "FS002_02Form"
        Me.Padding = New System.Windows.Forms.Padding(33, 90, 33, 30)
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
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.C2Label, 0)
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
        Me.Controls.SetChildIndex(Me.YoteiJissekiButton, 0)
        Me.Controls.SetChildIndex(Me.ResultCheckBox, 0)
        Me.Controls.SetChildIndex(Me.HtmlPanel1, 0)
        Me.Controls.SetChildIndex(Me.Label7, 0)
        Me.Controls.SetChildIndex(Me.TantoshaComboBox, 0)
        CType(Me.FS00202DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS002_02Ds, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents C2Label As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ExecuteButton As MetroFramework.Controls.MetroButton
    Friend WithEvents FS00202DtBindingSource As BindingSource
    Friend WithEvents FS002_02Ds As FS002_02Ds
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents JissekiButton As MetroFramework.Controls.MetroButton
    Friend WithEvents ResultCheckBox As MetroFramework.Controls.MetroCheckBox
    Friend WithEvents printChk As DataGridViewCheckBoxColumn
    Friend WithEvents ChakkoujunnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrdernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ItemnameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents Piclist3DataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents pic_print_flags As DataGridViewTextBoxColumn
    Friend WithEvents mikanList As DataGridViewCheckBoxColumn
    Friend WithEvents HtmlPanel1 As MetroFramework.Drawing.Html.HtmlPanel
    Friend WithEvents MetroTile13 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile14 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile15 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile7 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile8 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile9 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile10 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile11 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile12 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile6 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile5 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile4 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile3 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile2 As MetroFramework.Controls.MetroTile
    Friend WithEvents MetroTile1 As MetroFramework.Controls.MetroTile
    Friend WithEvents TantoshaComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents Label7 As MetroFramework.Controls.MetroLabel
    Friend WithEvents YoteiJissekiButton As MetroFramework.Controls.MetroButton
End Class
