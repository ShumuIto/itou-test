<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS023_02Form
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.OrderNoTextBoxPre = New System.Windows.Forms.TextBox()
        Me.SoGyosuLabel = New MetroFramework.Controls.MetroLabel()
        Me.TsumiGyosuLabel = New MetroFramework.Controls.MetroLabel()
        Me.ShukkabiLabel = New MetroFramework.Controls.MetroLabel()
        Me.ShukkasakiLabel = New MetroFramework.Controls.MetroLabel()
        Me.HaishaNoLabel = New MetroFramework.Controls.MetroLabel()
        Me.Label7 = New MetroFramework.Controls.MetroLabel()
        Me.Label6 = New MetroFramework.Controls.MetroLabel()
        Me.OrderNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label5 = New MetroFramework.Controls.MetroLabel()
        Me.Label4 = New MetroFramework.Controls.MetroLabel()
        Me.Label3 = New MetroFramework.Controls.MetroLabel()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.CloseButton = New MetroFramework.Controls.MetroButton()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn6 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn7 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn8 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn9 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn10 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn11 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn12 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FS02302DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS023_02Ds = New TJMDesign.Fpi.FpiSystem.FS023_02Ds()
        Me.OrdernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewLinkColumn()
        Me.ItemnoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemnameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SunpoushiyouDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.HaishanoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.HaishagyonoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShukkasakinameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.YDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrderqtyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GatenoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShukkadateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TsumikomikanryoflagDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LabelmaisuflagDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrderstatusDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS02302DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS023_02Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'OrderNoTextBoxPre
        '
        Me.OrderNoTextBoxPre.Font = New System.Drawing.Font("MS UI Gothic", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.OrderNoTextBoxPre.Location = New System.Drawing.Point(127, 155)
        Me.OrderNoTextBoxPre.Name = "OrderNoTextBoxPre"
        Me.OrderNoTextBoxPre.Size = New System.Drawing.Size(153, 26)
        Me.OrderNoTextBoxPre.TabIndex = 0
        '
        'SoGyosuLabel
        '
        Me.SoGyosuLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SoGyosuLabel.Location = New System.Drawing.Point(669, 119)
        Me.SoGyosuLabel.Name = "SoGyosuLabel"
        Me.SoGyosuLabel.Size = New System.Drawing.Size(79, 19)
        Me.SoGyosuLabel.TabIndex = 1141
        Me.SoGyosuLabel.Text = "9,999"
        Me.SoGyosuLabel.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'TsumiGyosuLabel
        '
        Me.TsumiGyosuLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TsumiGyosuLabel.Location = New System.Drawing.Point(571, 119)
        Me.TsumiGyosuLabel.Name = "TsumiGyosuLabel"
        Me.TsumiGyosuLabel.Size = New System.Drawing.Size(79, 19)
        Me.TsumiGyosuLabel.TabIndex = 1140
        Me.TsumiGyosuLabel.Text = "9,999"
        Me.TsumiGyosuLabel.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'ShukkabiLabel
        '
        Me.ShukkabiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ShukkabiLabel.Location = New System.Drawing.Point(127, 128)
        Me.ShukkabiLabel.Name = "ShukkabiLabel"
        Me.ShukkabiLabel.Size = New System.Drawing.Size(101, 19)
        Me.ShukkabiLabel.TabIndex = 1139
        Me.ShukkabiLabel.Text = "8888/88/88"
        '
        'ShukkasakiLabel
        '
        Me.ShukkasakiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ShukkasakiLabel.Location = New System.Drawing.Point(302, 98)
        Me.ShukkasakiLabel.Name = "ShukkasakiLabel"
        Me.ShukkasakiLabel.Size = New System.Drawing.Size(256, 19)
        Me.ShukkasakiLabel.TabIndex = 1138
        Me.ShukkasakiLabel.Text = "＊＊＊様"
        '
        'HaishaNoLabel
        '
        Me.HaishaNoLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HaishaNoLabel.Location = New System.Drawing.Point(127, 98)
        Me.HaishaNoLabel.Name = "HaishaNoLabel"
        Me.HaishaNoLabel.Size = New System.Drawing.Size(101, 19)
        Me.HaishaNoLabel.TabIndex = 1137
        Me.HaishaNoLabel.Text = "WWWWWW"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(41, 159)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(70, 19)
        Me.Label7.TabIndex = 1136
        Me.Label7.Text = "オーダーNo"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(41, 128)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(51, 19)
        Me.Label6.TabIndex = 1135
        Me.Label6.Text = "出荷日"
        '
        'OrderNoTextBox
        '
        '
        '
        '
        Me.OrderNoTextBox.CustomButton.Image = Nothing
        Me.OrderNoTextBox.CustomButton.Location = New System.Drawing.Point(151, 1)
        Me.OrderNoTextBox.CustomButton.Name = ""
        Me.OrderNoTextBox.CustomButton.Size = New System.Drawing.Size(23, 23)
        Me.OrderNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.OrderNoTextBox.CustomButton.TabIndex = 1
        Me.OrderNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.OrderNoTextBox.CustomButton.UseSelectable = True
        Me.OrderNoTextBox.CustomButton.Visible = False
        Me.OrderNoTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium
        Me.OrderNoTextBox.Lines = New String(-1) {}
        Me.OrderNoTextBox.Location = New System.Drawing.Point(302, 155)
        Me.OrderNoTextBox.Margin = New System.Windows.Forms.Padding(3, 0, 3, 3)
        Me.OrderNoTextBox.MaxLength = 10
        Me.OrderNoTextBox.Name = "OrderNoTextBox"
        Me.OrderNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.OrderNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.OrderNoTextBox.SelectedText = ""
        Me.OrderNoTextBox.SelectionLength = 0
        Me.OrderNoTextBox.SelectionStart = 0
        Me.OrderNoTextBox.ShortcutsEnabled = True
        Me.OrderNoTextBox.Size = New System.Drawing.Size(175, 25)
        Me.OrderNoTextBox.TabIndex = 1130
        Me.OrderNoTextBox.UseSelectable = True
        Me.OrderNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.OrderNoTextBox.WaterMarkFont = New System.Drawing.Font("MS UI Gothic", 14.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(700, 98)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(51, 19)
        Me.Label5.TabIndex = 1134
        Me.Label5.Text = "総行数"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(574, 98)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(79, 19)
        Me.Label4.TabIndex = 1133
        Me.Label4.Text = "積込済行数"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(251, 98)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(51, 19)
        Me.Label3.TabIndex = 1132
        Me.Label3.Text = "出荷先"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(41, 98)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 19)
        Me.Label2.TabIndex = 1131
        Me.Label2.Text = "配車No"
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(970, 94)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(75, 23)
        Me.CloseButton.TabIndex = 1
        Me.CloseButton.Text = "閉じる"
        Me.CloseButton.UseSelectable = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToResizeRows = False
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.DataGridView1.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable
        Me.DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.OrdernoDataGridViewTextBoxColumn, Me.ItemnoDataGridViewTextBoxColumn, Me.ItemnameDataGridViewTextBoxColumn, Me.SunpoushiyouDataGridViewTextBoxColumn, Me.HaishanoDataGridViewTextBoxColumn, Me.HaishagyonoDataGridViewTextBoxColumn, Me.ShukkasakinameDataGridViewTextBoxColumn, Me.YDataGridViewTextBoxColumn, Me.OrderqtyDataGridViewTextBoxColumn, Me.GatenoDataGridViewTextBoxColumn, Me.ShukkadateDataGridViewTextBoxColumn, Me.TsumikomikanryoflagDataGridViewTextBoxColumn, Me.LabelmaisuflagDataGridViewTextBoxColumn, Me.OrderstatusDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS02302DtBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightCyan
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(25, 186)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridView1.RowTemplate.Height = 21
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(1073, 443)
        Me.DataGridView1.TabIndex = 1146
        Me.DataGridView1.TabStop = False
        Me.DataGridView1.UseCustomBackColor = True
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "item_no"
        Me.DataGridViewTextBoxColumn1.HeaderText = "item_no"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "item_name"
        Me.DataGridViewTextBoxColumn2.HeaderText = "item_name"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "sunpou_shiyou"
        Me.DataGridViewTextBoxColumn3.HeaderText = "sunpou_shiyou"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "haisha_no"
        Me.DataGridViewTextBoxColumn4.HeaderText = "haisha_no"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "haisha_gyo_no"
        Me.DataGridViewTextBoxColumn5.HeaderText = "haisha_gyo_no"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "shukkasaki_name"
        Me.DataGridViewTextBoxColumn6.HeaderText = "shukkasaki_name"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "y"
        Me.DataGridViewTextBoxColumn7.HeaderText = "y"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "order_qty"
        Me.DataGridViewTextBoxColumn8.HeaderText = "order_qty"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "gate_no"
        Me.DataGridViewTextBoxColumn9.HeaderText = "gate_no"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "shukka_date"
        Me.DataGridViewTextBoxColumn10.HeaderText = "shukka_date"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "tsumikomi_kanryo_flag"
        Me.DataGridViewTextBoxColumn11.HeaderText = "tsumikomi_kanryo_flag"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "label_maisu_flag"
        Me.DataGridViewTextBoxColumn12.HeaderText = "label_maisu_flag"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'FS02302DtBindingSource
        '
        Me.FS02302DtBindingSource.DataMember = "FS023_02Dt"
        Me.FS02302DtBindingSource.DataSource = Me.FS023_02Ds
        '
        'FS023_02Ds
        '
        Me.FS023_02Ds.DataSetName = "FS023_02Ds"
        Me.FS023_02Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'OrdernoDataGridViewTextBoxColumn
        '
        Me.OrdernoDataGridViewTextBoxColumn.DataPropertyName = "order_no"
        Me.OrdernoDataGridViewTextBoxColumn.HeaderText = "order_no"
        Me.OrdernoDataGridViewTextBoxColumn.Name = "OrdernoDataGridViewTextBoxColumn"
        Me.OrdernoDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.OrdernoDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'ItemnoDataGridViewTextBoxColumn
        '
        Me.ItemnoDataGridViewTextBoxColumn.DataPropertyName = "item_no"
        Me.ItemnoDataGridViewTextBoxColumn.HeaderText = "item_no"
        Me.ItemnoDataGridViewTextBoxColumn.Name = "ItemnoDataGridViewTextBoxColumn"
        '
        'ItemnameDataGridViewTextBoxColumn
        '
        Me.ItemnameDataGridViewTextBoxColumn.DataPropertyName = "item_name"
        Me.ItemnameDataGridViewTextBoxColumn.HeaderText = "item_name"
        Me.ItemnameDataGridViewTextBoxColumn.Name = "ItemnameDataGridViewTextBoxColumn"
        '
        'SunpoushiyouDataGridViewTextBoxColumn
        '
        Me.SunpoushiyouDataGridViewTextBoxColumn.DataPropertyName = "sunpou_shiyou"
        Me.SunpoushiyouDataGridViewTextBoxColumn.HeaderText = "sunpou_shiyou"
        Me.SunpoushiyouDataGridViewTextBoxColumn.Name = "SunpoushiyouDataGridViewTextBoxColumn"
        '
        'HaishanoDataGridViewTextBoxColumn
        '
        Me.HaishanoDataGridViewTextBoxColumn.DataPropertyName = "haisha_no"
        Me.HaishanoDataGridViewTextBoxColumn.HeaderText = "haisha_no"
        Me.HaishanoDataGridViewTextBoxColumn.Name = "HaishanoDataGridViewTextBoxColumn"
        '
        'HaishagyonoDataGridViewTextBoxColumn
        '
        Me.HaishagyonoDataGridViewTextBoxColumn.DataPropertyName = "haisha_gyo_no"
        Me.HaishagyonoDataGridViewTextBoxColumn.HeaderText = "haisha_gyo_no"
        Me.HaishagyonoDataGridViewTextBoxColumn.Name = "HaishagyonoDataGridViewTextBoxColumn"
        '
        'ShukkasakinameDataGridViewTextBoxColumn
        '
        Me.ShukkasakinameDataGridViewTextBoxColumn.DataPropertyName = "shukkasaki_name"
        Me.ShukkasakinameDataGridViewTextBoxColumn.HeaderText = "shukkasaki_name"
        Me.ShukkasakinameDataGridViewTextBoxColumn.Name = "ShukkasakinameDataGridViewTextBoxColumn"
        '
        'YDataGridViewTextBoxColumn
        '
        Me.YDataGridViewTextBoxColumn.DataPropertyName = "y"
        Me.YDataGridViewTextBoxColumn.HeaderText = "y"
        Me.YDataGridViewTextBoxColumn.Name = "YDataGridViewTextBoxColumn"
        '
        'OrderqtyDataGridViewTextBoxColumn
        '
        Me.OrderqtyDataGridViewTextBoxColumn.DataPropertyName = "order_qty"
        Me.OrderqtyDataGridViewTextBoxColumn.HeaderText = "order_qty"
        Me.OrderqtyDataGridViewTextBoxColumn.Name = "OrderqtyDataGridViewTextBoxColumn"
        '
        'GatenoDataGridViewTextBoxColumn
        '
        Me.GatenoDataGridViewTextBoxColumn.DataPropertyName = "gate_no"
        Me.GatenoDataGridViewTextBoxColumn.HeaderText = "gate_no"
        Me.GatenoDataGridViewTextBoxColumn.Name = "GatenoDataGridViewTextBoxColumn"
        '
        'ShukkadateDataGridViewTextBoxColumn
        '
        Me.ShukkadateDataGridViewTextBoxColumn.DataPropertyName = "shukka_date"
        Me.ShukkadateDataGridViewTextBoxColumn.HeaderText = "shukka_date"
        Me.ShukkadateDataGridViewTextBoxColumn.Name = "ShukkadateDataGridViewTextBoxColumn"
        '
        'TsumikomikanryoflagDataGridViewTextBoxColumn
        '
        Me.TsumikomikanryoflagDataGridViewTextBoxColumn.DataPropertyName = "tsumikomi_kanryo_flag"
        Me.TsumikomikanryoflagDataGridViewTextBoxColumn.HeaderText = "tsumikomi_kanryo_flag"
        Me.TsumikomikanryoflagDataGridViewTextBoxColumn.Name = "TsumikomikanryoflagDataGridViewTextBoxColumn"
        '
        'LabelmaisuflagDataGridViewTextBoxColumn
        '
        Me.LabelmaisuflagDataGridViewTextBoxColumn.DataPropertyName = "label_maisu_flag"
        Me.LabelmaisuflagDataGridViewTextBoxColumn.HeaderText = "label_maisu_flag"
        Me.LabelmaisuflagDataGridViewTextBoxColumn.Name = "LabelmaisuflagDataGridViewTextBoxColumn"
        '
        'OrderstatusDataGridViewTextBoxColumn
        '
        Me.OrderstatusDataGridViewTextBoxColumn.DataPropertyName = "order_status"
        Me.OrderstatusDataGridViewTextBoxColumn.HeaderText = "order_status"
        Me.OrderstatusDataGridViewTextBoxColumn.Name = "OrderstatusDataGridViewTextBoxColumn"
        '
        'FS023_02Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.OrderNoTextBoxPre)
        Me.Controls.Add(Me.SoGyosuLabel)
        Me.Controls.Add(Me.TsumiGyosuLabel)
        Me.Controls.Add(Me.ShukkabiLabel)
        Me.Controls.Add(Me.ShukkasakiLabel)
        Me.Controls.Add(Me.HaishaNoLabel)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.OrderNoTextBox)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.CloseButton)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS023_02Form"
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
        Me.Controls.SetChildIndex(Me.CloseButton, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.Label4, 0)
        Me.Controls.SetChildIndex(Me.Label5, 0)
        Me.Controls.SetChildIndex(Me.OrderNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label6, 0)
        Me.Controls.SetChildIndex(Me.Label7, 0)
        Me.Controls.SetChildIndex(Me.HaishaNoLabel, 0)
        Me.Controls.SetChildIndex(Me.ShukkasakiLabel, 0)
        Me.Controls.SetChildIndex(Me.ShukkabiLabel, 0)
        Me.Controls.SetChildIndex(Me.TsumiGyosuLabel, 0)
        Me.Controls.SetChildIndex(Me.SoGyosuLabel, 0)
        Me.Controls.SetChildIndex(Me.OrderNoTextBoxPre, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS02302DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS023_02Ds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents FS023_02Ds As FS023_02Ds
    Friend WithEvents FS02302DtBindingSource As BindingSource
    Friend WithEvents OrderNoTextBoxPre As TextBox
    Friend WithEvents SoGyosuLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents TsumiGyosuLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents ShukkabiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents ShukkasakiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents HaishaNoLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label7 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label6 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OrderNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label5 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label4 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents CloseButton As MetroFramework.Controls.MetroButton
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents CaddrawingnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents OrdernoDataGridViewTextBoxColumn As DataGridViewLinkColumn
    Friend WithEvents ItemnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ItemnameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SunpoushiyouDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents HaishanoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents HaishagyonoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkasakinameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents YDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrderqtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents GatenoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkadateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents TsumikomikanryoflagDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LabelmaisuflagDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrderstatusDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn

    'Friend WithEvents SeisanCycleComboBox As ComboBox
    'Friend WithEvents seisanDateTimePicker As DateTimePicker
    'Friend WithEvents Label1 As Label
    'Friend WithEvents ResultCheckBox As CheckBox
    'Friend WithEvents Label2 As Label
    'Friend WithEvents F1Button As Button
    'Friend WithEvents F2Button As Button
    'Friend WithEvents F3Button As Button
    'Friend WithEvents F4Button As Button
    'Friend WithEvents F5Button As Button
    'Friend WithEvents F7Button As Button
    'Friend WithEvents F6Button As Button
    'Friend WithEvents F8Button As Button
    'Friend WithEvents F9Button As Button
    'Friend WithEvents F11Button As Button
    'Friend WithEvents F12Button As Button
    'Friend WithEvents F10Button As Button
    'Friend WithEvents C1NameLabel As Label
    'Friend WithEvents C2NameLabel As Label
    'Friend WithEvents C3NameLabel As Label
    'Friend WithEvents C4NameLabel As Label
    'Friend WithEvents C5NameLabel As Label
    'Friend WithEvents C6NameLabel As Label
    'Friend WithEvents C7NameLabel As Label
    'Friend WithEvents C8NameLabel As Label
    'Friend WithEvents C9NameLabel As Label
    'Friend WithEvents C10NameLabel As Label
    'Friend WithEvents C11NameLabel As Label
    'Friend WithEvents C12NameLabel As Label
    'Friend WithEvents C2C0Label As Label
    'Friend WithEvents C3C0Label As Label
    'Friend WithEvents C4C0Label As Label
    'Friend WithEvents C5C0Label As Label
    'Friend WithEvents C6C0Label As Label
    'Friend WithEvents C7C0Label As Label
    'Friend WithEvents C8C0Label As Label
    'Friend WithEvents C9C0Label As Label
    'Friend WithEvents C10C0Label As Label
    'Friend WithEvents C11C0Label As Label
    'Friend WithEvents C12C0Label As Label
    'Friend WithEvents C1C1Label As Label
    'Friend WithEvents C2C1Label As Label
    'Friend WithEvents C3C1Label As Label
    'Friend WithEvents C4C1Label As Label
    'Friend WithEvents C5C1Label As Label
    'Friend WithEvents C6C1Label As Label
    'Friend WithEvents C7C1Label As Label
    'Friend WithEvents C8C1Label As Label
    'Friend WithEvents C9C1Label As Label
    'Friend WithEvents C10C1Label As Label
    'Friend WithEvents C11C1Label As Label
    'Friend WithEvents C12C1Label As Label
    'Friend WithEvents C1C2Label As Label
    'Friend WithEvents C2C2Label As Label
    'Friend WithEvents C3C2Label As Label
    'Friend WithEvents C4C2Label As Label
    'Friend WithEvents C5C2Label As Label
    'Friend WithEvents C6C2Label As Label
    'Friend WithEvents C7C2Label As Label
    'Friend WithEvents C8C2Label As Label
    'Friend WithEvents C9C2Label As Label
    'Friend WithEvents C10C2Label As Label
    'Friend WithEvents C11C2Label As Label
    'Friend WithEvents C12C2Label As Label
    'Friend WithEvents C1C0Label As Label
    'Friend WithEvents NameLabel As Label
    'Friend WithEvents C0Label As Label
    'Friend WithEvents C1Label As Label
    'Friend WithEvents C2Label As Label
    'Friend WithEvents SeisanCycleLabel As Label
End Class
