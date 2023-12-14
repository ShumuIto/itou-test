<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS001_01Form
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.DNoTextBoxLabel = New MetroFramework.Controls.MetroLabel()
        Me.LocationNoTextBoxLabel = New MetroFramework.Controls.MetroLabel()
        Me.Label5 = New MetroFramework.Controls.MetroLabel()
        Me.KouteiNameLabel = New MetroFramework.Controls.MetroLabel()
        Me.Label8 = New MetroFramework.Controls.MetroLabel()
        Me.Label9 = New MetroFramework.Controls.MetroLabel()
        Me.Label10 = New MetroFramework.Controls.MetroLabel()
        Me.Label11 = New MetroFramework.Controls.MetroLabel()
        Me.OrderStatusLabel = New MetroFramework.Controls.MetroLabel()
        Me.LocationNoTypeLabel = New MetroFramework.Controls.MetroLabel()
        Me.DrawingFileTypeLabel = New MetroFramework.Controls.MetroLabel()
        Me.PrintReportTypeLabel = New MetroFramework.Controls.MetroLabel()
        Me.PrintOrderTypeLabel = New MetroFramework.Controls.MetroLabel()
        Me.OrderNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.ReprintCheckBox = New MetroFramework.Controls.MetroCheckBox()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.OrdernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemnoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemnameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SunpoushiyouDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrderqtyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrderstatusDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LocationnoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FS00101DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS001_01Ds = New TJMDesign.Fpi.FpiSystem.FS001_01Ds()
        Me.OrderNoTextBoxPre = New System.Windows.Forms.TextBox()
        Me.DNoTextBox = New System.Windows.Forms.TextBox()
        Me.LocationNoTextBox = New System.Windows.Forms.TextBox()
        Me.MetroLabel1 = New MetroFramework.Controls.MetroLabel()
        Me.TranCountTextBox = New System.Windows.Forms.TextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS00101DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS001_01Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        Me.MenuButton.Location = New System.Drawing.Point(1065, 34)
        Me.MenuButton.Margin = New System.Windows.Forms.Padding(4)
        '
        'TerminalIdLabel
        '
        Me.TerminalIdLabel.Location = New System.Drawing.Point(1165, 9)
        Me.TerminalIdLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'AuthorityCodeLabel
        '
        Me.AuthorityCodeLabel.Location = New System.Drawing.Point(662, 9)
        Me.AuthorityCodeLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'ListPrinterNameLabel
        '
        Me.ListPrinterNameLabel.Location = New System.Drawing.Point(740, 9)
        Me.ListPrinterNameLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'LabelPrinterNameLabel1
        '
        Me.LabelPrinterNameLabel1.Location = New System.Drawing.Point(832, 9)
        Me.LabelPrinterNameLabel1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'KouteiIdLabel
        '
        Me.KouteiIdLabel.Location = New System.Drawing.Point(596, 9)
        Me.KouteiIdLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'LabelPrinterNameLabel2
        '
        Me.LabelPrinterNameLabel2.Location = New System.Drawing.Point(596, 37)
        Me.LabelPrinterNameLabel2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'LabelPrinterNameLabel3
        '
        Me.LabelPrinterNameLabel3.Location = New System.Drawing.Point(662, 37)
        Me.LabelPrinterNameLabel3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'LabelPrinterNameLabel4
        '
        Me.LabelPrinterNameLabel4.Location = New System.Drawing.Point(740, 37)
        Me.LabelPrinterNameLabel4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'LabelPrinterNameLabel5
        '
        Me.LabelPrinterNameLabel5.Location = New System.Drawing.Point(832, 37)
        Me.LabelPrinterNameLabel5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'MessageLabel
        '
        Me.MessageLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.MessageLabel.UseCustomBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(49, 120)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(73, 19)
        Me.Label2.TabIndex = 1005
        Me.Label2.Text = "オーダーNo."
        '
        'DNoTextBoxLabel
        '
        Me.DNoTextBoxLabel.AutoSize = True
        Me.DNoTextBoxLabel.Location = New System.Drawing.Point(162, 120)
        Me.DNoTextBoxLabel.Name = "DNoTextBoxLabel"
        Me.DNoTextBoxLabel.Size = New System.Drawing.Size(79, 19)
        Me.DNoTextBoxLabel.TabIndex = 1006
        Me.DNoTextBoxLabel.Text = "扉台車番号"
        '
        'LocationNoTextBoxLabel
        '
        Me.LocationNoTextBoxLabel.AutoSize = True
        Me.LocationNoTextBoxLabel.Location = New System.Drawing.Point(255, 120)
        Me.LocationNoTextBoxLabel.Name = "LocationNoTextBoxLabel"
        Me.LocationNoTextBoxLabel.Size = New System.Drawing.Size(121, 19)
        Me.LocationNoTextBoxLabel.TabIndex = 1007
        Me.LocationNoTextBoxLabel.Text = "一時置場手動採番"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(411, 120)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(51, 19)
        Me.Label5.TabIndex = 1008
        Me.Label5.Text = "再印刷"
        '
        'KouteiNameLabel
        '
        Me.KouteiNameLabel.AutoSize = True
        Me.KouteiNameLabel.Location = New System.Drawing.Point(25, 82)
        Me.KouteiNameLabel.Name = "KouteiNameLabel"
        Me.KouteiNameLabel.Size = New System.Drawing.Size(69, 19)
        Me.KouteiNameLabel.TabIndex = 1010
        Me.KouteiNameLabel.Text = "工程　　："
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(1007, 148)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(105, 19)
        Me.Label8.TabIndex = 1011
        Me.Label8.Text = "実行後ステータス"
        Me.Label8.Visible = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(1007, 176)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(37, 19)
        Me.Label9.TabIndex = 1012
        Me.Label9.Text = "採番"
        Me.Label9.Visible = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(1007, 204)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(97, 19)
        Me.Label10.TabIndex = 1013
        Me.Label10.Text = "図面ポップアップ"
        Me.Label10.Visible = False
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(1007, 232)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(102, 19)
        Me.Label11.TabIndex = 1014
        Me.Label11.Text = "出力帳票/ラベル"
        Me.Label11.Visible = False
        '
        'OrderStatusLabel
        '
        Me.OrderStatusLabel.AutoSize = True
        Me.OrderStatusLabel.BackColor = System.Drawing.Color.White
        Me.OrderStatusLabel.Location = New System.Drawing.Point(105, 82)
        Me.OrderStatusLabel.Name = "OrderStatusLabel"
        Me.OrderStatusLabel.Size = New System.Drawing.Size(37, 19)
        Me.OrderStatusLabel.TabIndex = 1015
        Me.OrderStatusLabel.Text = "〇〇"
        Me.OrderStatusLabel.UseCustomBackColor = True
        '
        'LocationNoTypeLabel
        '
        Me.LocationNoTypeLabel.AutoSize = True
        Me.LocationNoTypeLabel.Location = New System.Drawing.Point(1142, 148)
        Me.LocationNoTypeLabel.Name = "LocationNoTypeLabel"
        Me.LocationNoTypeLabel.Size = New System.Drawing.Size(37, 19)
        Me.LocationNoTypeLabel.TabIndex = 1016
        Me.LocationNoTypeLabel.Text = "〇〇"
        Me.LocationNoTypeLabel.Visible = False
        '
        'DrawingFileTypeLabel
        '
        Me.DrawingFileTypeLabel.AutoSize = True
        Me.DrawingFileTypeLabel.Location = New System.Drawing.Point(1142, 176)
        Me.DrawingFileTypeLabel.Name = "DrawingFileTypeLabel"
        Me.DrawingFileTypeLabel.Size = New System.Drawing.Size(37, 19)
        Me.DrawingFileTypeLabel.TabIndex = 1017
        Me.DrawingFileTypeLabel.Text = "〇〇"
        Me.DrawingFileTypeLabel.Visible = False
        '
        'PrintReportTypeLabel
        '
        Me.PrintReportTypeLabel.AutoSize = True
        Me.PrintReportTypeLabel.Location = New System.Drawing.Point(1142, 204)
        Me.PrintReportTypeLabel.Name = "PrintReportTypeLabel"
        Me.PrintReportTypeLabel.Size = New System.Drawing.Size(37, 19)
        Me.PrintReportTypeLabel.TabIndex = 1018
        Me.PrintReportTypeLabel.Text = "〇〇"
        Me.PrintReportTypeLabel.Visible = False
        '
        'PrintOrderTypeLabel
        '
        Me.PrintOrderTypeLabel.AutoSize = True
        Me.PrintOrderTypeLabel.Location = New System.Drawing.Point(1142, 232)
        Me.PrintOrderTypeLabel.Name = "PrintOrderTypeLabel"
        Me.PrintOrderTypeLabel.Size = New System.Drawing.Size(37, 19)
        Me.PrintOrderTypeLabel.TabIndex = 1019
        Me.PrintOrderTypeLabel.Text = "〇〇"
        Me.PrintOrderTypeLabel.Visible = False
        '
        'OrderNoTextBox
        '
        '
        '
        '
        Me.OrderNoTextBox.CustomButton.Image = Nothing
        Me.OrderNoTextBox.CustomButton.Location = New System.Drawing.Point(89, 2)
        Me.OrderNoTextBox.CustomButton.Name = ""
        Me.OrderNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.OrderNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.OrderNoTextBox.CustomButton.TabIndex = 1
        Me.OrderNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.OrderNoTextBox.CustomButton.UseSelectable = True
        Me.OrderNoTextBox.CustomButton.Visible = False
        Me.OrderNoTextBox.Lines = New String(-1) {}
        Me.OrderNoTextBox.Location = New System.Drawing.Point(533, 148)
        Me.OrderNoTextBox.MaxLength = 32767
        Me.OrderNoTextBox.Name = "OrderNoTextBox"
        Me.OrderNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.OrderNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.OrderNoTextBox.SelectedText = ""
        Me.OrderNoTextBox.SelectionLength = 0
        Me.OrderNoTextBox.SelectionStart = 0
        Me.OrderNoTextBox.ShortcutsEnabled = True
        Me.OrderNoTextBox.Size = New System.Drawing.Size(107, 20)
        Me.OrderNoTextBox.TabIndex = 1020
        Me.OrderNoTextBox.UseSelectable = True
        Me.OrderNoTextBox.Visible = False
        Me.OrderNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.OrderNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'ReprintCheckBox
        '
        Me.ReprintCheckBox.AutoSize = True
        Me.ReprintCheckBox.Location = New System.Drawing.Point(430, 153)
        Me.ReprintCheckBox.MinimumSize = New System.Drawing.Size(16, 16)
        Me.ReprintCheckBox.Name = "ReprintCheckBox"
        Me.ReprintCheckBox.Size = New System.Drawing.Size(16, 16)
        Me.ReprintCheckBox.TabIndex = 1023
        Me.ReprintCheckBox.UseSelectable = True
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToResizeRows = False
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.DataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.OrdernoDataGridViewTextBoxColumn, Me.ItemnoDataGridViewTextBoxColumn, Me.ItemnameDataGridViewTextBoxColumn, Me.SunpoushiyouDataGridViewTextBoxColumn, Me.OrderqtyDataGridViewTextBoxColumn, Me.OrderstatusDataGridViewTextBoxColumn, Me.LocationnoDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS00101DtBindingSource
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle9
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(28, 186)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridView1.RowTemplate.Height = 21
        Me.DataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(978, 445)
        Me.DataGridView1.TabIndex = 1024
        '
        'OrdernoDataGridViewTextBoxColumn
        '
        Me.OrdernoDataGridViewTextBoxColumn.DataPropertyName = "order_no"
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.Font = New System.Drawing.Font("MS UI Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.OrdernoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle2
        Me.OrdernoDataGridViewTextBoxColumn.HeaderText = "order_no"
        Me.OrdernoDataGridViewTextBoxColumn.Name = "OrdernoDataGridViewTextBoxColumn"
        Me.OrdernoDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.OrdernoDataGridViewTextBoxColumn.Width = 160
        '
        'ItemnoDataGridViewTextBoxColumn
        '
        Me.ItemnoDataGridViewTextBoxColumn.DataPropertyName = "item_no"
        DataGridViewCellStyle3.Font = New System.Drawing.Font("MS UI Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.ItemnoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle3
        Me.ItemnoDataGridViewTextBoxColumn.HeaderText = "item_no"
        Me.ItemnoDataGridViewTextBoxColumn.Name = "ItemnoDataGridViewTextBoxColumn"
        Me.ItemnoDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.ItemnoDataGridViewTextBoxColumn.Width = 160
        '
        'ItemnameDataGridViewTextBoxColumn
        '
        Me.ItemnameDataGridViewTextBoxColumn.DataPropertyName = "item_name"
        DataGridViewCellStyle4.Font = New System.Drawing.Font("MS UI Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.ItemnameDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle4
        Me.ItemnameDataGridViewTextBoxColumn.HeaderText = "item_name"
        Me.ItemnameDataGridViewTextBoxColumn.Name = "ItemnameDataGridViewTextBoxColumn"
        Me.ItemnameDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.ItemnameDataGridViewTextBoxColumn.Width = 250
        '
        'SunpoushiyouDataGridViewTextBoxColumn
        '
        Me.SunpoushiyouDataGridViewTextBoxColumn.DataPropertyName = "sunpou_shiyou"
        DataGridViewCellStyle5.Font = New System.Drawing.Font("MS UI Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.SunpoushiyouDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle5
        Me.SunpoushiyouDataGridViewTextBoxColumn.HeaderText = "sunpou_shiyou"
        Me.SunpoushiyouDataGridViewTextBoxColumn.Name = "SunpoushiyouDataGridViewTextBoxColumn"
        Me.SunpoushiyouDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.SunpoushiyouDataGridViewTextBoxColumn.Width = 180
        '
        'OrderqtyDataGridViewTextBoxColumn
        '
        Me.OrderqtyDataGridViewTextBoxColumn.DataPropertyName = "order_qty"
        DataGridViewCellStyle6.Font = New System.Drawing.Font("MS UI Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.OrderqtyDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle6
        Me.OrderqtyDataGridViewTextBoxColumn.HeaderText = "order_qty"
        Me.OrderqtyDataGridViewTextBoxColumn.Name = "OrderqtyDataGridViewTextBoxColumn"
        Me.OrderqtyDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.OrderqtyDataGridViewTextBoxColumn.Width = 50
        '
        'OrderstatusDataGridViewTextBoxColumn
        '
        Me.OrderstatusDataGridViewTextBoxColumn.DataPropertyName = "order_status"
        DataGridViewCellStyle7.Font = New System.Drawing.Font("MS UI Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.OrderstatusDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle7
        Me.OrderstatusDataGridViewTextBoxColumn.HeaderText = "order_status"
        Me.OrderstatusDataGridViewTextBoxColumn.Name = "OrderstatusDataGridViewTextBoxColumn"
        Me.OrderstatusDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.OrderstatusDataGridViewTextBoxColumn.Width = 50
        '
        'LocationnoDataGridViewTextBoxColumn
        '
        Me.LocationnoDataGridViewTextBoxColumn.DataPropertyName = "location_no"
        DataGridViewCellStyle8.Font = New System.Drawing.Font("MS UI Gothic", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LocationnoDataGridViewTextBoxColumn.DefaultCellStyle = DataGridViewCellStyle8
        Me.LocationnoDataGridViewTextBoxColumn.HeaderText = "location_no"
        Me.LocationnoDataGridViewTextBoxColumn.Name = "LocationnoDataGridViewTextBoxColumn"
        Me.LocationnoDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.LocationnoDataGridViewTextBoxColumn.Width = 90
        '
        'FS00101DtBindingSource
        '
        Me.FS00101DtBindingSource.DataMember = "FS001_01Dt"
        Me.FS00101DtBindingSource.DataSource = Me.FS001_01Ds
        '
        'FS001_01Ds
        '
        Me.FS001_01Ds.DataSetName = "FS001_01Ds"
        Me.FS001_01Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'OrderNoTextBoxPre
        '
        Me.OrderNoTextBoxPre.Font = New System.Drawing.Font("MS UI Gothic", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.OrderNoTextBoxPre.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.OrderNoTextBoxPre.Location = New System.Drawing.Point(29, 145)
        Me.OrderNoTextBoxPre.Name = "OrderNoTextBoxPre"
        Me.OrderNoTextBoxPre.Size = New System.Drawing.Size(116, 26)
        Me.OrderNoTextBoxPre.TabIndex = 1025
        '
        'DNoTextBox
        '
        Me.DNoTextBox.Font = New System.Drawing.Font("MS UI Gothic", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.DNoTextBox.Location = New System.Drawing.Point(151, 145)
        Me.DNoTextBox.Name = "DNoTextBox"
        Me.DNoTextBox.Size = New System.Drawing.Size(100, 26)
        Me.DNoTextBox.TabIndex = 1026
        '
        'LocationNoTextBox
        '
        Me.LocationNoTextBox.Font = New System.Drawing.Font("MS UI Gothic", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.LocationNoTextBox.Location = New System.Drawing.Point(266, 145)
        Me.LocationNoTextBox.Name = "LocationNoTextBox"
        Me.LocationNoTextBox.Size = New System.Drawing.Size(100, 26)
        Me.LocationNoTextBox.TabIndex = 1027
        '
        'MetroLabel1
        '
        Me.MetroLabel1.AutoSize = True
        Me.MetroLabel1.Location = New System.Drawing.Point(880, 120)
        Me.MetroLabel1.Name = "MetroLabel1"
        Me.MetroLabel1.Size = New System.Drawing.Size(90, 19)
        Me.MetroLabel1.TabIndex = 1028
        Me.MetroLabel1.Text = "本日の処理数"
        '
        'TranCountTextBox
        '
        Me.TranCountTextBox.BackColor = System.Drawing.Color.White
        Me.TranCountTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TranCountTextBox.Font = New System.Drawing.Font("MS UI Gothic", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.TranCountTextBox.Location = New System.Drawing.Point(880, 143)
        Me.TranCountTextBox.Name = "TranCountTextBox"
        Me.TranCountTextBox.Size = New System.Drawing.Size(90, 19)
        Me.TranCountTextBox.TabIndex = 1029
        Me.TranCountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'FS001_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.TranCountTextBox)
        Me.Controls.Add(Me.MetroLabel1)
        Me.Controls.Add(Me.LocationNoTextBox)
        Me.Controls.Add(Me.DNoTextBox)
        Me.Controls.Add(Me.OrderNoTextBoxPre)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.ReprintCheckBox)
        Me.Controls.Add(Me.OrderNoTextBox)
        Me.Controls.Add(Me.PrintOrderTypeLabel)
        Me.Controls.Add(Me.PrintReportTypeLabel)
        Me.Controls.Add(Me.DrawingFileTypeLabel)
        Me.Controls.Add(Me.LocationNoTypeLabel)
        Me.Controls.Add(Me.OrderStatusLabel)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.KouteiNameLabel)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.LocationNoTextBoxLabel)
        Me.Controls.Add(Me.DNoTextBoxLabel)
        Me.Controls.Add(Me.Label2)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FS001_01Form"
        Me.Padding = New System.Windows.Forms.Padding(27, 75, 27, 25)
        Me.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Controls.SetChildIndex(Me.LabelConseptMessage, 0)
        Me.Controls.SetChildIndex(Me.MessageLabel, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel2, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel3, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel4, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel5, 0)
        Me.Controls.SetChildIndex(Me.MenuButton, 0)
        Me.Controls.SetChildIndex(Me.TerminalIdLabel, 0)
        Me.Controls.SetChildIndex(Me.WindowName, 0)
        Me.Controls.SetChildIndex(Me.KouteiIdLabel, 0)
        Me.Controls.SetChildIndex(Me.AuthorityCodeLabel, 0)
        Me.Controls.SetChildIndex(Me.ListPrinterNameLabel, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel1, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.DNoTextBoxLabel, 0)
        Me.Controls.SetChildIndex(Me.LocationNoTextBoxLabel, 0)
        Me.Controls.SetChildIndex(Me.Label5, 0)
        Me.Controls.SetChildIndex(Me.KouteiNameLabel, 0)
        Me.Controls.SetChildIndex(Me.Label8, 0)
        Me.Controls.SetChildIndex(Me.Label9, 0)
        Me.Controls.SetChildIndex(Me.Label10, 0)
        Me.Controls.SetChildIndex(Me.Label11, 0)
        Me.Controls.SetChildIndex(Me.OrderStatusLabel, 0)
        Me.Controls.SetChildIndex(Me.LocationNoTypeLabel, 0)
        Me.Controls.SetChildIndex(Me.DrawingFileTypeLabel, 0)
        Me.Controls.SetChildIndex(Me.PrintReportTypeLabel, 0)
        Me.Controls.SetChildIndex(Me.PrintOrderTypeLabel, 0)
        Me.Controls.SetChildIndex(Me.OrderNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.ReprintCheckBox, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        Me.Controls.SetChildIndex(Me.OrderNoTextBoxPre, 0)
        Me.Controls.SetChildIndex(Me.DNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.LocationNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel1, 0)
        Me.Controls.SetChildIndex(Me.TranCountTextBox, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS00101DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS001_01Ds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents DNoTextBoxLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents LocationNoTextBoxLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label5 As MetroFramework.Controls.MetroLabel
    Friend WithEvents KouteiNameLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label8 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label9 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label10 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label11 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OrderStatusLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents LocationNoTypeLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents DrawingFileTypeLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents PrintReportTypeLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents PrintOrderTypeLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents OrderNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents ReprintCheckBox As MetroFramework.Controls.MetroCheckBox
    'Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents FS00101DtBindingSource As BindingSource
    Friend WithEvents FS001_01Ds As FS001_01Ds
    Friend WithEvents OrderNoTextBoxPre As TextBox
    Friend WithEvents DNoTextBox As TextBox
    Friend WithEvents LocationNoTextBox As TextBox
    Friend WithEvents OrdernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ItemnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ItemnameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SunpoushiyouDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrderqtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrderstatusDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LocationnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents MetroLabel1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents TranCountTextBox As TextBox
End Class
