<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS023_01Form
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
        Me.FS023_01Ds = New TJMDesign.Fpi.FpiSystem.FS023_01Ds()
        Me.FS02301DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label1 = New MetroFramework.Controls.MetroLabel()
        Me.ShukkaDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.HaishanoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UnsoukaishanameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TruckclassDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.HaishainfoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.StDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BlankLabel = New System.Windows.Forms.Label()
        Me.MetroLabel1 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel2 = New MetroFramework.Controls.MetroLabel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.shukkabasyoRadioButton2 = New MetroFramework.Controls.MetroRadioButton()
        Me.shukkabasyoRadioButton1 = New MetroFramework.Controls.MetroRadioButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.CycleRadioButton2 = New MetroFramework.Controls.MetroRadioButton()
        Me.CycleRadioButton1 = New MetroFramework.Controls.MetroRadioButton()
        CType(Me.FS023_01Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS02301DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        Me.MenuButton.TabIndex = 1
        '
        'FS023_01Ds
        '
        Me.FS023_01Ds.DataSetName = "FS023_01Ds"
        Me.FS023_01Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'FS02301DtBindingSource
        '
        Me.FS02301DtBindingSource.DataMember = "FS023_01Dt"
        Me.FS02301DtBindingSource.DataSource = Me.FS023_01Ds
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(27, 79)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 19)
        Me.Label1.TabIndex = 1037
        Me.Label1.Text = "検索条件"
        '
        'ShukkaDateTimePicker
        '
        Me.ShukkaDateTimePicker.CustomFormat = ""
        Me.ShukkaDateTimePicker.FontSize = MetroFramework.MetroDateTimeSize.Small
        Me.ShukkaDateTimePicker.Location = New System.Drawing.Point(121, 99)
        Me.ShukkaDateTimePicker.MinimumSize = New System.Drawing.Size(0, 25)
        Me.ShukkaDateTimePicker.Name = "ShukkaDateTimePicker"
        Me.ShukkaDateTimePicker.Size = New System.Drawing.Size(151, 25)
        Me.ShukkaDateTimePicker.TabIndex = 0
        Me.ShukkaDateTimePicker.Value = New Date(1900, 1, 1, 0, 0, 0, 0)
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(41, 102)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 19)
        Me.Label2.TabIndex = 1036
        Me.Label2.Text = "出荷日"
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
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.HaishanoDataGridViewTextBoxColumn, Me.UnsoukaishanameDataGridViewTextBoxColumn, Me.TruckclassDataGridViewTextBoxColumn, Me.NameDataGridViewTextBoxColumn, Me.HaishainfoDataGridViewTextBoxColumn, Me.StDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS02301DtBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightCyan
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(25, 154)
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
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridView1.RowTemplate.Height = 21
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(1260, 465)
        Me.DataGridView1.TabIndex = 1035
        Me.DataGridView1.TabStop = False
        '
        'HaishanoDataGridViewTextBoxColumn
        '
        Me.HaishanoDataGridViewTextBoxColumn.DataPropertyName = "haisha_no"
        Me.HaishanoDataGridViewTextBoxColumn.HeaderText = "haisha_no"
        Me.HaishanoDataGridViewTextBoxColumn.Name = "HaishanoDataGridViewTextBoxColumn"
        '
        'UnsoukaishanameDataGridViewTextBoxColumn
        '
        Me.UnsoukaishanameDataGridViewTextBoxColumn.DataPropertyName = "unsou_kaisha_name"
        Me.UnsoukaishanameDataGridViewTextBoxColumn.HeaderText = "unsou_kaisha_name"
        Me.UnsoukaishanameDataGridViewTextBoxColumn.Name = "UnsoukaishanameDataGridViewTextBoxColumn"
        '
        'TruckclassDataGridViewTextBoxColumn
        '
        Me.TruckclassDataGridViewTextBoxColumn.DataPropertyName = "truck_class"
        Me.TruckclassDataGridViewTextBoxColumn.HeaderText = "truck_class"
        Me.TruckclassDataGridViewTextBoxColumn.Name = "TruckclassDataGridViewTextBoxColumn"
        '
        'NameDataGridViewTextBoxColumn
        '
        Me.NameDataGridViewTextBoxColumn.DataPropertyName = "name"
        Me.NameDataGridViewTextBoxColumn.HeaderText = "name"
        Me.NameDataGridViewTextBoxColumn.Name = "NameDataGridViewTextBoxColumn"
        '
        'HaishainfoDataGridViewTextBoxColumn
        '
        Me.HaishainfoDataGridViewTextBoxColumn.DataPropertyName = "haisha_info"
        Me.HaishainfoDataGridViewTextBoxColumn.HeaderText = "haisha_info"
        Me.HaishainfoDataGridViewTextBoxColumn.Name = "HaishainfoDataGridViewTextBoxColumn"
        '
        'StDataGridViewTextBoxColumn
        '
        Me.StDataGridViewTextBoxColumn.DataPropertyName = "st"
        Me.StDataGridViewTextBoxColumn.HeaderText = "st"
        Me.StDataGridViewTextBoxColumn.Name = "StDataGridViewTextBoxColumn"
        '
        'BlankLabel
        '
        Me.BlankLabel.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BlankLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.BlankLabel.Location = New System.Drawing.Point(123, 101)
        Me.BlankLabel.Name = "BlankLabel"
        Me.BlankLabel.Size = New System.Drawing.Size(121, 21)
        Me.BlankLabel.TabIndex = 1038
        '
        'MetroLabel1
        '
        Me.MetroLabel1.AutoSize = True
        Me.MetroLabel1.Location = New System.Drawing.Point(316, 98)
        Me.MetroLabel1.Name = "MetroLabel1"
        Me.MetroLabel1.Size = New System.Drawing.Size(65, 19)
        Me.MetroLabel1.TabIndex = 1036
        Me.MetroLabel1.Text = "出荷場所"
        '
        'MetroLabel2
        '
        Me.MetroLabel2.AutoSize = True
        Me.MetroLabel2.Location = New System.Drawing.Point(316, 126)
        Me.MetroLabel2.Name = "MetroLabel2"
        Me.MetroLabel2.Size = New System.Drawing.Size(65, 19)
        Me.MetroLabel2.TabIndex = 1036
        Me.MetroLabel2.Text = "出荷ｻｲｸﾙ"
        Me.MetroLabel2.Visible = False
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.shukkabasyoRadioButton2)
        Me.Panel2.Controls.Add(Me.shukkabasyoRadioButton1)
        Me.Panel2.Location = New System.Drawing.Point(387, 94)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(127, 23)
        Me.Panel2.TabIndex = 1040
        '
        'shukkabasyoRadioButton2
        '
        Me.shukkabasyoRadioButton2.AutoSize = True
        Me.shukkabasyoRadioButton2.Location = New System.Drawing.Point(70, 4)
        Me.shukkabasyoRadioButton2.Name = "shukkabasyoRadioButton2"
        Me.shukkabasyoRadioButton2.Size = New System.Drawing.Size(49, 15)
        Me.shukkabasyoRadioButton2.TabIndex = 1019
        Me.shukkabasyoRadioButton2.Text = "藤岡"
        Me.shukkabasyoRadioButton2.UseSelectable = True
        '
        'shukkabasyoRadioButton1
        '
        Me.shukkabasyoRadioButton1.AutoSize = True
        Me.shukkabasyoRadioButton1.Checked = True
        Me.shukkabasyoRadioButton1.Location = New System.Drawing.Point(3, 4)
        Me.shukkabasyoRadioButton1.Name = "shukkabasyoRadioButton1"
        Me.shukkabasyoRadioButton1.Size = New System.Drawing.Size(49, 15)
        Me.shukkabasyoRadioButton1.TabIndex = 1018
        Me.shukkabasyoRadioButton1.TabStop = True
        Me.shukkabasyoRadioButton1.Text = "高崎"
        Me.shukkabasyoRadioButton1.UseSelectable = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.CycleRadioButton2)
        Me.Panel1.Controls.Add(Me.CycleRadioButton1)
        Me.Panel1.Location = New System.Drawing.Point(387, 125)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(127, 23)
        Me.Panel1.TabIndex = 1039
        Me.Panel1.Visible = False
        '
        'CycleRadioButton2
        '
        Me.CycleRadioButton2.AutoSize = True
        Me.CycleRadioButton2.Location = New System.Drawing.Point(71, 5)
        Me.CycleRadioButton2.Name = "CycleRadioButton2"
        Me.CycleRadioButton2.Size = New System.Drawing.Size(41, 15)
        Me.CycleRadioButton2.TabIndex = 1014
        Me.CycleRadioButton2.Text = "PM"
        Me.CycleRadioButton2.UseSelectable = True
        Me.CycleRadioButton2.Visible = False
        '
        'CycleRadioButton1
        '
        Me.CycleRadioButton1.AutoSize = True
        Me.CycleRadioButton1.Checked = True
        Me.CycleRadioButton1.Location = New System.Drawing.Point(3, 5)
        Me.CycleRadioButton1.Name = "CycleRadioButton1"
        Me.CycleRadioButton1.Size = New System.Drawing.Size(42, 15)
        Me.CycleRadioButton1.TabIndex = 1014
        Me.CycleRadioButton1.TabStop = True
        Me.CycleRadioButton1.Text = "AM"
        Me.CycleRadioButton1.UseSelectable = True
        Me.CycleRadioButton1.Visible = False
        '
        'FS023_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.BlankLabel)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ShukkaDateTimePicker)
        Me.Controls.Add(Me.MetroLabel2)
        Me.Controls.Add(Me.MetroLabel1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.DataGridView1)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS023_01Form"
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel1, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel2, 0)
        Me.Controls.SetChildIndex(Me.ShukkaDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.BlankLabel, 0)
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
        Me.Controls.SetChildIndex(Me.Panel1, 0)
        Me.Controls.SetChildIndex(Me.Panel2, 0)
        CType(Me.FS023_01Ds, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS02301DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents FS023_01Ds As FS023_01Ds
    Friend WithEvents FS02301DtBindingSource As BindingSource
    Friend WithEvents Label1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ShukkaDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents HaishanoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents UnsoukaishanameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents TruckclassDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents HaishainfoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents StDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents BlankLabel As Label
    Friend WithEvents MetroLabel1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents shukkabasyoRadioButton2 As MetroFramework.Controls.MetroRadioButton
    Friend WithEvents shukkabasyoRadioButton1 As MetroFramework.Controls.MetroRadioButton
    Friend WithEvents Panel1 As Panel
    Friend WithEvents CycleRadioButton2 As MetroFramework.Controls.MetroRadioButton
    Friend WithEvents CycleRadioButton1 As MetroFramework.Controls.MetroRadioButton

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
