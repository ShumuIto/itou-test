<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS031_03Form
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.FS03103DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS031_03Ds = New TJMDesign.Fpi.FpiSystem.FS031_03Ds()
        Me.MetroLabel1 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel3 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel4 = New MetroFramework.Controls.MetroLabel()
        Me.CutDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.CutCycleComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.KensakuButton = New MetroFramework.Controls.MetroButton()
        Me.CsvButton = New MetroFramework.Controls.MetroButton()
        Me.MetroLabel2 = New MetroFramework.Controls.MetroLabel()
        Me.JokyoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.KouteinameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShouzainameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.QtyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        Me.DataGridViewTextBoxColumn13 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn14 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.FS03103DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS031_03Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        Me.MenuButton.TabIndex = 17
        '
        'FS03103DtBindingSource
        '
        Me.FS03103DtBindingSource.DataMember = "FS031_03Dt"
        Me.FS03103DtBindingSource.DataSource = Me.FS031_03Ds
        '
        'FS031_03Ds
        '
        Me.FS031_03Ds.DataSetName = "FS031_03Ds"
        Me.FS031_03Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'MetroLabel1
        '
        Me.MetroLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel1.Location = New System.Drawing.Point(25, 88)
        Me.MetroLabel1.Name = "MetroLabel1"
        Me.MetroLabel1.Size = New System.Drawing.Size(178, 23)
        Me.MetroLabel1.TabIndex = 1041
        Me.MetroLabel1.Text = "カット日"
        Me.MetroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel3
        '
        Me.MetroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel3.Location = New System.Drawing.Point(25, 113)
        Me.MetroLabel3.Name = "MetroLabel3"
        Me.MetroLabel3.Size = New System.Drawing.Size(66, 25)
        Me.MetroLabel3.TabIndex = 1043
        Me.MetroLabel3.Text = "日付"
        Me.MetroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel4
        '
        Me.MetroLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel4.Location = New System.Drawing.Point(25, 141)
        Me.MetroLabel4.Name = "MetroLabel4"
        Me.MetroLabel4.Size = New System.Drawing.Size(66, 25)
        Me.MetroLabel4.TabIndex = 1044
        Me.MetroLabel4.Text = "AM/PM"
        Me.MetroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'CutDateTimePicker
        '
        Me.CutDateTimePicker.CustomFormat = ""
        Me.CutDateTimePicker.FontSize = MetroFramework.MetroDateTimeSize.Small
        Me.CutDateTimePicker.Location = New System.Drawing.Point(94, 113)
        Me.CutDateTimePicker.MinimumSize = New System.Drawing.Size(0, 25)
        Me.CutDateTimePicker.Name = "CutDateTimePicker"
        Me.CutDateTimePicker.Size = New System.Drawing.Size(109, 25)
        Me.CutDateTimePicker.TabIndex = 1
        Me.CutDateTimePicker.UseCustomBackColor = True
        '
        'CutCycleComboBox
        '
        Me.CutCycleComboBox.BackColor = System.Drawing.SystemColors.Window
        Me.CutCycleComboBox.FontSize = MetroFramework.MetroComboBoxSize.Small
        Me.CutCycleComboBox.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CutCycleComboBox.ItemHeight = 19
        Me.CutCycleComboBox.Location = New System.Drawing.Point(94, 141)
        Me.CutCycleComboBox.Name = "CutCycleComboBox"
        Me.CutCycleComboBox.Size = New System.Drawing.Size(109, 25)
        Me.CutCycleComboBox.TabIndex = 2
        Me.CutCycleComboBox.UseSelectable = True
        '
        'KensakuButton
        '
        Me.KensakuButton.Location = New System.Drawing.Point(391, 152)
        Me.KensakuButton.Name = "KensakuButton"
        Me.KensakuButton.Size = New System.Drawing.Size(94, 25)
        Me.KensakuButton.TabIndex = 9
        Me.KensakuButton.Text = "検索"
        Me.KensakuButton.UseSelectable = True
        '
        'CsvButton
        '
        Me.CsvButton.Location = New System.Drawing.Point(491, 152)
        Me.CsvButton.Name = "CsvButton"
        Me.CsvButton.Size = New System.Drawing.Size(94, 25)
        Me.CsvButton.TabIndex = 10
        Me.CsvButton.Text = "CSV出力"
        Me.CsvButton.UseSelectable = True
        '
        'MetroLabel2
        '
        Me.MetroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel2.Location = New System.Drawing.Point(221, 88)
        Me.MetroLabel2.Name = "MetroLabel2"
        Me.MetroLabel2.Size = New System.Drawing.Size(178, 23)
        Me.MetroLabel2.TabIndex = 1062
        Me.MetroLabel2.Text = "CSV出力状況"
        Me.MetroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'JokyoTextBox
        '
        '
        '
        '
        Me.JokyoTextBox.CustomButton.Image = Nothing
        Me.JokyoTextBox.CustomButton.Location = New System.Drawing.Point(155, 1)
        Me.JokyoTextBox.CustomButton.Name = ""
        Me.JokyoTextBox.CustomButton.Size = New System.Drawing.Size(23, 23)
        Me.JokyoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.JokyoTextBox.CustomButton.TabIndex = 1
        Me.JokyoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.JokyoTextBox.CustomButton.UseSelectable = True
        Me.JokyoTextBox.CustomButton.Visible = False
        Me.JokyoTextBox.FontSize = MetroFramework.MetroTextBoxSize.Medium
        Me.JokyoTextBox.Lines = New String(-1) {}
        Me.JokyoTextBox.Location = New System.Drawing.Point(221, 113)
        Me.JokyoTextBox.MaxLength = 32767
        Me.JokyoTextBox.Name = "JokyoTextBox"
        Me.JokyoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.JokyoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.JokyoTextBox.SelectedText = ""
        Me.JokyoTextBox.SelectionLength = 0
        Me.JokyoTextBox.SelectionStart = 0
        Me.JokyoTextBox.ShortcutsEnabled = True
        Me.JokyoTextBox.Size = New System.Drawing.Size(179, 25)
        Me.JokyoTextBox.TabIndex = 1063
        Me.JokyoTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.JokyoTextBox.UseCustomBackColor = True
        Me.JokyoTextBox.UseSelectable = True
        Me.JokyoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.JokyoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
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
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.KouteinameDataGridViewTextBoxColumn, Me.ShouzainameDataGridViewTextBoxColumn, Me.QtyDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS03103DtBindingSource
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.LightCyan
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(25, 183)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridView1.RowTemplate.Height = 21
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(669, 373)
        Me.DataGridView1.TabIndex = 1145
        Me.DataGridView1.TabStop = False
        '
        'KouteinameDataGridViewTextBoxColumn
        '
        Me.KouteinameDataGridViewTextBoxColumn.DataPropertyName = "koutei_name"
        Me.KouteinameDataGridViewTextBoxColumn.HeaderText = "koutei_name"
        Me.KouteinameDataGridViewTextBoxColumn.Name = "KouteinameDataGridViewTextBoxColumn"
        '
        'ShouzainameDataGridViewTextBoxColumn
        '
        Me.ShouzainameDataGridViewTextBoxColumn.DataPropertyName = "shouzai_name"
        Me.ShouzainameDataGridViewTextBoxColumn.HeaderText = "shouzai_name"
        Me.ShouzainameDataGridViewTextBoxColumn.Name = "ShouzainameDataGridViewTextBoxColumn"
        '
        'QtyDataGridViewTextBoxColumn
        '
        Me.QtyDataGridViewTextBoxColumn.DataPropertyName = "qty"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.QtyDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle2
        Me.QtyDataGridViewTextBoxColumn.HeaderText = "qty"
        Me.QtyDataGridViewTextBoxColumn.Name = "QtyDataGridViewTextBoxColumn"
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "item_no"
        Me.DataGridViewTextBoxColumn1.HeaderText = "原板"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = True
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "item_name"
        Me.DataGridViewTextBoxColumn2.HeaderText = "枚数"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        Me.DataGridViewTextBoxColumn2.ReadOnly = True
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "qty"
        Me.DataGridViewTextBoxColumn3.HeaderText = "単位"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        Me.DataGridViewTextBoxColumn3.ReadOnly = True
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "qty_palette"
        Me.DataGridViewTextBoxColumn4.HeaderText = "qty_palette"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "shouzai_code"
        Me.DataGridViewTextBoxColumn5.HeaderText = "選択済み商材一覧"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        Me.DataGridViewTextBoxColumn5.Width = 200
        '
        'DataGridViewTextBoxColumn6
        '
        Me.DataGridViewTextBoxColumn6.DataPropertyName = "yusenjun"
        Me.DataGridViewTextBoxColumn6.HeaderText = "yusenjun"
        Me.DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6"
        '
        'DataGridViewTextBoxColumn7
        '
        Me.DataGridViewTextBoxColumn7.DataPropertyName = "yusenjun_1"
        Me.DataGridViewTextBoxColumn7.HeaderText = "選択済み商材一覧"
        Me.DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7"
        Me.DataGridViewTextBoxColumn7.Width = 200
        '
        'DataGridViewTextBoxColumn8
        '
        Me.DataGridViewTextBoxColumn8.DataPropertyName = "shouzai_name"
        Me.DataGridViewTextBoxColumn8.HeaderText = "shouzai_name"
        Me.DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8"
        '
        'DataGridViewTextBoxColumn9
        '
        Me.DataGridViewTextBoxColumn9.DataPropertyName = "qty"
        Me.DataGridViewTextBoxColumn9.HeaderText = "qty"
        Me.DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9"
        '
        'DataGridViewTextBoxColumn10
        '
        Me.DataGridViewTextBoxColumn10.DataPropertyName = "yusenjun"
        Me.DataGridViewTextBoxColumn10.HeaderText = "yusenjun"
        Me.DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10"
        '
        'DataGridViewTextBoxColumn11
        '
        Me.DataGridViewTextBoxColumn11.DataPropertyName = "yusenjun_1"
        Me.DataGridViewTextBoxColumn11.HeaderText = "yusenjun_1"
        Me.DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11"
        '
        'DataGridViewTextBoxColumn12
        '
        Me.DataGridViewTextBoxColumn12.DataPropertyName = "shouzai_name"
        Me.DataGridViewTextBoxColumn12.HeaderText = "shouzai_name"
        Me.DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12"
        '
        'DataGridViewTextBoxColumn13
        '
        Me.DataGridViewTextBoxColumn13.DataPropertyName = "qty"
        Me.DataGridViewTextBoxColumn13.HeaderText = "qty"
        Me.DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13"
        '
        'DataGridViewTextBoxColumn14
        '
        Me.DataGridViewTextBoxColumn14.DataPropertyName = "yusenjun_1"
        Me.DataGridViewTextBoxColumn14.HeaderText = "yusenjun_1"
        Me.DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14"
        '
        'FS031_03Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.JokyoTextBox)
        Me.Controls.Add(Me.MetroLabel2)
        Me.Controls.Add(Me.CsvButton)
        Me.Controls.Add(Me.KensakuButton)
        Me.Controls.Add(Me.CutCycleComboBox)
        Me.Controls.Add(Me.CutDateTimePicker)
        Me.Controls.Add(Me.MetroLabel4)
        Me.Controls.Add(Me.MetroLabel3)
        Me.Controls.Add(Me.MetroLabel1)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS031_03Form"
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
        Me.Controls.SetChildIndex(Me.MetroLabel1, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel3, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel4, 0)
        Me.Controls.SetChildIndex(Me.CutDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.CutCycleComboBox, 0)
        Me.Controls.SetChildIndex(Me.KensakuButton, 0)
        Me.Controls.SetChildIndex(Me.CsvButton, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel2, 0)
        Me.Controls.SetChildIndex(Me.JokyoTextBox, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        CType(Me.FS03103DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS031_03Ds, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents FS03103DtBindingSource As BindingSource
    Friend WithEvents FS031_03Ds As FS031_03Ds
    Friend WithEvents MetroLabel1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel4 As MetroFramework.Controls.MetroLabel
    Friend WithEvents CutDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn7 As DataGridViewTextBoxColumn
    Friend WithEvents CutCycleComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents KensakuButton As MetroFramework.Controls.MetroButton
    Friend WithEvents CsvButton As MetroFramework.Controls.MetroButton
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn6 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn8 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn9 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn10 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn11 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn12 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn13 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn14 As DataGridViewTextBoxColumn
    Friend WithEvents MetroLabel2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents JokyoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents KouteinameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShouzainameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents QtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn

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
