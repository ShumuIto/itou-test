<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS029_01Form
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.KakuteiButton = New MetroFramework.Controls.MetroButton()
        Me.HenkoButton = New MetroFramework.Controls.MetroButton()
        Me.MetroLabel1 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel2 = New MetroFramework.Controls.MetroLabel()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.CheckvalDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.ShorivalDataGridViewTextBoxColumn = New TJMDesign.Fpi.FpiSystem.FS029RegMethodSelecterColumn()
        Me.SalesordernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TenponameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrdersubjectDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuryoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShukkadateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FS02901BindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS029_01Ds = New TJMDesign.Fpi.FpiSystem.FS029_01Ds()
        Me.GaichusakiComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.MetroLabel4 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel3 = New MetroFramework.Controls.MetroLabel()
        Me.ShoriComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.MetroLabel5 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel6 = New MetroFramework.Controls.MetroLabel()
        Me.ShorisumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.MishoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.FS029RegMethodSelecterColumn1 = New TJMDesign.Fpi.FpiSystem.FS029RegMethodSelecterColumn()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn4 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DataGridViewTextBoxColumn5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MetroLabel7 = New MetroFramework.Controls.MetroLabel()
        Me.ShoriKbnComboBox = New MetroFramework.Controls.MetroComboBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS02901BindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS029_01Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        Me.MenuButton.TabIndex = 5
        '
        'KakuteiButton
        '
        Me.KakuteiButton.Location = New System.Drawing.Point(358, 126)
        Me.KakuteiButton.Name = "KakuteiButton"
        Me.KakuteiButton.Size = New System.Drawing.Size(75, 25)
        Me.KakuteiButton.TabIndex = 4
        Me.KakuteiButton.Text = "確定"
        Me.KakuteiButton.UseSelectable = True
        '
        'HenkoButton
        '
        Me.HenkoButton.Location = New System.Drawing.Point(246, 126)
        Me.HenkoButton.Name = "HenkoButton"
        Me.HenkoButton.Size = New System.Drawing.Size(75, 25)
        Me.HenkoButton.TabIndex = 3
        Me.HenkoButton.Text = "変更"
        Me.HenkoButton.UseSelectable = True
        '
        'MetroLabel1
        '
        Me.MetroLabel1.BackColor = System.Drawing.SystemColors.Window
        Me.MetroLabel1.Location = New System.Drawing.Point(36, 82)
        Me.MetroLabel1.Name = "MetroLabel1"
        Me.MetroLabel1.Size = New System.Drawing.Size(70, 25)
        Me.MetroLabel1.TabIndex = 1019
        Me.MetroLabel1.Text = "外注先"
        Me.MetroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel2
        '
        Me.MetroLabel2.Location = New System.Drawing.Point(36, 126)
        Me.MetroLabel2.Name = "MetroLabel2"
        Me.MetroLabel2.Size = New System.Drawing.Size(83, 25)
        Me.MetroLabel2.TabIndex = 1014
        Me.MetroLabel2.Text = "選択した行を"
        Me.MetroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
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
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CheckvalDataGridViewTextBoxColumn, Me.ShorivalDataGridViewTextBoxColumn, Me.SalesordernoDataGridViewTextBoxColumn, Me.TenponameDataGridViewTextBoxColumn, Me.OrdersubjectDataGridViewTextBoxColumn, Me.SuryoDataGridViewTextBoxColumn, Me.ShukkadateDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS02901BindingSource
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle4
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(38, 170)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridView1.RowTemplate.Height = 21
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(1247, 442)
        Me.DataGridView1.TabIndex = 1040
        Me.DataGridView1.TabStop = False
        Me.DataGridView1.UseCustomForeColor = True
        '
        'CheckvalDataGridViewTextBoxColumn
        '
        Me.CheckvalDataGridViewTextBoxColumn.DataPropertyName = "checkval"
        Me.CheckvalDataGridViewTextBoxColumn.HeaderText = "checkval"
        Me.CheckvalDataGridViewTextBoxColumn.Name = "CheckvalDataGridViewTextBoxColumn"
        Me.CheckvalDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.CheckvalDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'ShorivalDataGridViewTextBoxColumn
        '
        Me.ShorivalDataGridViewTextBoxColumn.DataPropertyName = "shorival"
        Me.ShorivalDataGridViewTextBoxColumn.HeaderText = "shorival"
        Me.ShorivalDataGridViewTextBoxColumn.Name = "ShorivalDataGridViewTextBoxColumn"
        Me.ShorivalDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ShorivalDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'SalesordernoDataGridViewTextBoxColumn
        '
        Me.SalesordernoDataGridViewTextBoxColumn.DataPropertyName = "sales_order_no"
        Me.SalesordernoDataGridViewTextBoxColumn.HeaderText = "sales_order_no"
        Me.SalesordernoDataGridViewTextBoxColumn.Name = "SalesordernoDataGridViewTextBoxColumn"
        '
        'TenponameDataGridViewTextBoxColumn
        '
        Me.TenponameDataGridViewTextBoxColumn.DataPropertyName = "tenpo_name"
        Me.TenponameDataGridViewTextBoxColumn.HeaderText = "tenpo_name"
        Me.TenponameDataGridViewTextBoxColumn.Name = "TenponameDataGridViewTextBoxColumn"
        '
        'OrdersubjectDataGridViewTextBoxColumn
        '
        Me.OrdersubjectDataGridViewTextBoxColumn.DataPropertyName = "order_subject"
        Me.OrdersubjectDataGridViewTextBoxColumn.HeaderText = "order_subject"
        Me.OrdersubjectDataGridViewTextBoxColumn.Name = "OrdersubjectDataGridViewTextBoxColumn"
        '
        'SuryoDataGridViewTextBoxColumn
        '
        Me.SuryoDataGridViewTextBoxColumn.DataPropertyName = "suryo"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle2.NullValue = Nothing
        Me.SuryoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle2
        Me.SuryoDataGridViewTextBoxColumn.HeaderText = "suryo"
        Me.SuryoDataGridViewTextBoxColumn.Name = "SuryoDataGridViewTextBoxColumn"
        '
        'ShukkadateDataGridViewTextBoxColumn
        '
        Me.ShukkadateDataGridViewTextBoxColumn.DataPropertyName = "shukka_date"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.ShukkadateDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle3
        Me.ShukkadateDataGridViewTextBoxColumn.HeaderText = "shukka_date"
        Me.ShukkadateDataGridViewTextBoxColumn.Name = "ShukkadateDataGridViewTextBoxColumn"
        '
        'FS02901BindingSource
        '
        Me.FS02901BindingSource.DataMember = "FS029_01Dt"
        Me.FS02901BindingSource.DataSource = Me.FS029_01Ds
        '
        'FS029_01Ds
        '
        Me.FS029_01Ds.DataSetName = "FS029_01Ds"
        Me.FS029_01Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'GaichusakiComboBox
        '
        Me.GaichusakiComboBox.BackColor = System.Drawing.SystemColors.Window
        Me.GaichusakiComboBox.FontSize = MetroFramework.MetroComboBoxSize.Small
        Me.GaichusakiComboBox.ForeColor = System.Drawing.SystemColors.WindowText
        Me.GaichusakiComboBox.ItemHeight = 19
        Me.GaichusakiComboBox.Location = New System.Drawing.Point(105, 82)
        Me.GaichusakiComboBox.Name = "GaichusakiComboBox"
        Me.GaichusakiComboBox.Size = New System.Drawing.Size(135, 25)
        Me.GaichusakiComboBox.TabIndex = 0
        Me.GaichusakiComboBox.UseSelectable = True
        '
        'MetroLabel4
        '
        Me.MetroLabel4.Location = New System.Drawing.Point(327, 126)
        Me.MetroLabel4.Name = "MetroLabel4"
        Me.MetroLabel4.Size = New System.Drawing.Size(25, 25)
        Me.MetroLabel4.TabIndex = 1042
        Me.MetroLabel4.Text = "⇒"
        Me.MetroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel3
        '
        Me.MetroLabel3.Location = New System.Drawing.Point(219, 126)
        Me.MetroLabel3.Name = "MetroLabel3"
        Me.MetroLabel3.Size = New System.Drawing.Size(21, 25)
        Me.MetroLabel3.TabIndex = 1043
        Me.MetroLabel3.Text = "に"
        Me.MetroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ShoriComboBox
        '
        Me.ShoriComboBox.BackColor = System.Drawing.SystemColors.Window
        Me.ShoriComboBox.FontSize = MetroFramework.MetroComboBoxSize.Small
        Me.ShoriComboBox.FormattingEnabled = True
        Me.ShoriComboBox.ItemHeight = 19
        Me.ShoriComboBox.Location = New System.Drawing.Point(125, 126)
        Me.ShoriComboBox.Name = "ShoriComboBox"
        Me.ShoriComboBox.Size = New System.Drawing.Size(88, 25)
        Me.ShoriComboBox.TabIndex = 2
        Me.ShoriComboBox.UseSelectable = True
        '
        'MetroLabel5
        '
        Me.MetroLabel5.AutoSize = True
        Me.MetroLabel5.Location = New System.Drawing.Point(635, 113)
        Me.MetroLabel5.Name = "MetroLabel5"
        Me.MetroLabel5.Size = New System.Drawing.Size(51, 19)
        Me.MetroLabel5.TabIndex = 1045
        Me.MetroLabel5.Text = "処理済"
        Me.MetroLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'MetroLabel6
        '
        Me.MetroLabel6.AutoSize = True
        Me.MetroLabel6.Location = New System.Drawing.Point(635, 135)
        Me.MetroLabel6.Name = "MetroLabel6"
        Me.MetroLabel6.Size = New System.Drawing.Size(51, 19)
        Me.MetroLabel6.TabIndex = 1046
        Me.MetroLabel6.Text = "未処理"
        Me.MetroLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ShorisumiLabel
        '
        Me.ShorisumiLabel.Location = New System.Drawing.Point(705, 113)
        Me.ShorisumiLabel.Name = "ShorisumiLabel"
        Me.ShorisumiLabel.Size = New System.Drawing.Size(64, 19)
        Me.ShorisumiLabel.TabIndex = 1047
        Me.ShorisumiLabel.Text = "9,999,999"
        Me.ShorisumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'MishoriLabel
        '
        Me.MishoriLabel.Location = New System.Drawing.Point(705, 135)
        Me.MishoriLabel.Name = "MishoriLabel"
        Me.MishoriLabel.Size = New System.Drawing.Size(64, 19)
        Me.MishoriLabel.TabIndex = 1048
        Me.MishoriLabel.Text = "9,999,999"
        Me.MishoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'FS029RegMethodSelecterColumn1
        '
        Me.FS029RegMethodSelecterColumn1.DataPropertyName = "shorival"
        Me.FS029RegMethodSelecterColumn1.HeaderText = "shorival"
        Me.FS029RegMethodSelecterColumn1.Name = "FS029RegMethodSelecterColumn1"
        Me.FS029RegMethodSelecterColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.FS029RegMethodSelecterColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.DataPropertyName = "sales_order_no"
        Me.DataGridViewTextBoxColumn1.HeaderText = "sales_order_no"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        '
        'DataGridViewTextBoxColumn2
        '
        Me.DataGridViewTextBoxColumn2.DataPropertyName = "tenpo_name"
        Me.DataGridViewTextBoxColumn2.HeaderText = "tenpo_name"
        Me.DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2"
        '
        'DataGridViewTextBoxColumn3
        '
        Me.DataGridViewTextBoxColumn3.DataPropertyName = "order_subject"
        Me.DataGridViewTextBoxColumn3.HeaderText = "order_subject"
        Me.DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3"
        '
        'DataGridViewTextBoxColumn4
        '
        Me.DataGridViewTextBoxColumn4.DataPropertyName = "suryo"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.DataGridViewTextBoxColumn4.DefaultCellStyle = DataGridViewCellStyle6
        Me.DataGridViewTextBoxColumn4.HeaderText = "suryo"
        Me.DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4"
        '
        'DataGridViewTextBoxColumn5
        '
        Me.DataGridViewTextBoxColumn5.DataPropertyName = "shukka_date"
        Me.DataGridViewTextBoxColumn5.HeaderText = "shukka_date"
        Me.DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5"
        '
        'MetroLabel7
        '
        Me.MetroLabel7.AutoSize = True
        Me.MetroLabel7.BackColor = System.Drawing.SystemColors.Window
        Me.MetroLabel7.Location = New System.Drawing.Point(261, 85)
        Me.MetroLabel7.Name = "MetroLabel7"
        Me.MetroLabel7.Size = New System.Drawing.Size(42, 19)
        Me.MetroLabel7.TabIndex = 1049
        Me.MetroLabel7.Text = "未/済"
        Me.MetroLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ShoriKbnComboBox
        '
        Me.ShoriKbnComboBox.BackColor = System.Drawing.SystemColors.Window
        Me.ShoriKbnComboBox.FontSize = MetroFramework.MetroComboBoxSize.Small
        Me.ShoriKbnComboBox.FormattingEnabled = True
        Me.ShoriKbnComboBox.ItemHeight = 19
        Me.ShoriKbnComboBox.Location = New System.Drawing.Point(309, 82)
        Me.ShoriKbnComboBox.Name = "ShoriKbnComboBox"
        Me.ShoriKbnComboBox.Size = New System.Drawing.Size(88, 25)
        Me.ShoriKbnComboBox.TabIndex = 1
        Me.ShoriKbnComboBox.UseSelectable = True
        '
        'FS029_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.ShoriKbnComboBox)
        Me.Controls.Add(Me.MetroLabel7)
        Me.Controls.Add(Me.MishoriLabel)
        Me.Controls.Add(Me.ShorisumiLabel)
        Me.Controls.Add(Me.MetroLabel6)
        Me.Controls.Add(Me.MetroLabel5)
        Me.Controls.Add(Me.ShoriComboBox)
        Me.Controls.Add(Me.MetroLabel3)
        Me.Controls.Add(Me.MetroLabel4)
        Me.Controls.Add(Me.GaichusakiComboBox)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.KakuteiButton)
        Me.Controls.Add(Me.HenkoButton)
        Me.Controls.Add(Me.MetroLabel1)
        Me.Controls.Add(Me.MetroLabel2)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS029_01Form"
        Me.Controls.SetChildIndex(Me.LabelConseptMessage, 0)
        Me.Controls.SetChildIndex(Me.KouteiIdLabel, 0)
        Me.Controls.SetChildIndex(Me.AuthorityCodeLabel, 0)
        Me.Controls.SetChildIndex(Me.ListPrinterNameLabel, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel1, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel2, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel3, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel4, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel5, 0)
        Me.Controls.SetChildIndex(Me.MessageLabel, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel2, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel1, 0)
        Me.Controls.SetChildIndex(Me.HenkoButton, 0)
        Me.Controls.SetChildIndex(Me.KakuteiButton, 0)
        Me.Controls.SetChildIndex(Me.MenuButton, 0)
        Me.Controls.SetChildIndex(Me.TerminalIdLabel, 0)
        Me.Controls.SetChildIndex(Me.WindowName, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        Me.Controls.SetChildIndex(Me.GaichusakiComboBox, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel4, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel3, 0)
        Me.Controls.SetChildIndex(Me.ShoriComboBox, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel5, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel6, 0)
        Me.Controls.SetChildIndex(Me.ShorisumiLabel, 0)
        Me.Controls.SetChildIndex(Me.MishoriLabel, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel7, 0)
        Me.Controls.SetChildIndex(Me.ShoriKbnComboBox, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS02901BindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS029_01Ds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents KakuteiButton As MetroFramework.Controls.MetroButton
    Friend WithEvents HenkoButton As MetroFramework.Controls.MetroButton
    Friend WithEvents MetroLabel1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents shukka_date As DataGridViewTextBoxColumn
    Friend WithEvents sf_order_no As DataGridViewTextBoxColumn
    Friend WithEvents order_subject As DataGridViewTextBoxColumn
    Friend WithEvents sales_order_no As DataGridViewTextBoxColumn
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents GaichusakiComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents MetroLabel4 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ShoriComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents MetroLabel5 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel6 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ShorisumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents MishoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents FS029_01Ds As FS029_01Ds
    Friend WithEvents FS02901BindingSource As BindingSource
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn2 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn3 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn4 As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewTextBoxColumn5 As DataGridViewTextBoxColumn
    Friend WithEvents FS029RegMethodSelecterColumn1 As FS029RegMethodSelecterColumn
    Friend WithEvents CheckvalDataGridViewTextBoxColumn As DataGridViewCheckBoxColumn
    Friend WithEvents ShorivalDataGridViewTextBoxColumn As FS029RegMethodSelecterColumn
    Friend WithEvents SalesordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents TenponameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrdersubjectDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SuryoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkadateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MetroLabel7 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ShoriKbnComboBox As MetroFramework.Controls.MetroComboBox
End Class
