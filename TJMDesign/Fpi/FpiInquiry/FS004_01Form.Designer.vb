<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS004_01Form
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.RecordCountLabel = New MetroFramework.Controls.MetroLabel()
        Me.ClearButton = New MetroFramework.Controls.MetroButton()
        Me.ShukkaDateCheckBox = New MetroFramework.Controls.MetroCheckBox()
        Me.ShukkaDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.CsvDownloadButton = New MetroFramework.Controls.MetroButton()
        Me.SearchButton = New MetroFramework.Controls.MetroButton()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.SalesordernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SfordernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TenponameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShukkadateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrdersubjectDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CargonoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LocationnoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrderstatusDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FS00401DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS004_01Ds = New TJMDesign.Fpi.FpiInquiry.FS004_01Ds()
        Me.Label12 = New MetroFramework.Controls.MetroLabel()
        Me.EkNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label11 = New MetroFramework.Controls.MetroLabel()
        Me.SalesTantouCodeTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label10 = New MetroFramework.Controls.MetroLabel()
        Me.Label9 = New MetroFramework.Controls.MetroLabel()
        Me.TenpoCodeTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label8 = New MetroFramework.Controls.MetroLabel()
        Me.LocationNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label7 = New MetroFramework.Controls.MetroLabel()
        Me.ItemNameTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label6 = New MetroFramework.Controls.MetroLabel()
        Me.OrderItemCodeTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label5 = New MetroFramework.Controls.MetroLabel()
        Me.SalesOrderNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label4 = New MetroFramework.Controls.MetroLabel()
        Me.Label3 = New MetroFramework.Controls.MetroLabel()
        Me.TyuumonNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.OrderDateCheckBox = New MetroFramework.Controls.MetroCheckBox()
        Me.OrderDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.Label1 = New MetroFramework.Controls.MetroLabel()
        Me.TenpoNameTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label13 = New MetroFramework.Controls.MetroLabel()
        Me.OrderStatusTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label14 = New MetroFramework.Controls.MetroLabel()
        Me.Label15 = New MetroFramework.Controls.MetroLabel()
        Me.LineCodeTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label16 = New MetroFramework.Controls.MetroLabel()
        Me.LineColorNameTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.OrderSubjectTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label17 = New MetroFramework.Controls.MetroLabel()
        Me.DeliveryNoteTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.SalesTantouNameTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label18 = New MetroFramework.Controls.MetroLabel()
        Me.CargoNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label19 = New MetroFramework.Controls.MetroLabel()
        Me.ItemNoTextBox = New MetroFramework.Controls.MetroTextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS00401DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS004_01Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'RecordCountLabel
        '
        Me.RecordCountLabel.AutoSize = True
        Me.RecordCountLabel.Location = New System.Drawing.Point(28, 254)
        Me.RecordCountLabel.Name = "RecordCountLabel"
        Me.RecordCountLabel.Size = New System.Drawing.Size(37, 19)
        Me.RecordCountLabel.TabIndex = 1029
        Me.RecordCountLabel.Text = "件数"
        '
        'ClearButton
        '
        Me.ClearButton.Location = New System.Drawing.Point(260, 80)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(75, 23)
        Me.ClearButton.TabIndex = 24
        Me.ClearButton.Text = "クリア"
        Me.ClearButton.UseSelectable = True
        '
        'ShukkaDateCheckBox
        '
        Me.ShukkaDateCheckBox.AutoSize = True
        Me.ShukkaDateCheckBox.Location = New System.Drawing.Point(342, 147)
        Me.ShukkaDateCheckBox.MinimumSize = New System.Drawing.Size(16, 16)
        Me.ShukkaDateCheckBox.Name = "ShukkaDateCheckBox"
        Me.ShukkaDateCheckBox.Size = New System.Drawing.Size(16, 16)
        Me.ShukkaDateCheckBox.TabIndex = 8
        Me.ShukkaDateCheckBox.UseSelectable = True
        '
        'ShukkaDateTimePicker
        '
        Me.ShukkaDateTimePicker.CustomFormat = ""
        Me.ShukkaDateTimePicker.FontSize = MetroFramework.MetroDateTimeSize.Small
        Me.ShukkaDateTimePicker.Location = New System.Drawing.Point(363, 144)
        Me.ShukkaDateTimePicker.MinimumSize = New System.Drawing.Size(4, 25)
        Me.ShukkaDateTimePicker.Name = "ShukkaDateTimePicker"
        Me.ShukkaDateTimePicker.Size = New System.Drawing.Size(130, 25)
        Me.ShukkaDateTimePicker.TabIndex = 9
        '
        'CsvDownloadButton
        '
        Me.CsvDownloadButton.Location = New System.Drawing.Point(132, 80)
        Me.CsvDownloadButton.Name = "CsvDownloadButton"
        Me.CsvDownloadButton.Size = New System.Drawing.Size(109, 23)
        Me.CsvDownloadButton.TabIndex = 23
        Me.CsvDownloadButton.Text = "CSVダウンロード"
        Me.CsvDownloadButton.UseSelectable = True
        '
        'SearchButton
        '
        Me.SearchButton.Location = New System.Drawing.Point(28, 80)
        Me.SearchButton.Name = "SearchButton"
        Me.SearchButton.Size = New System.Drawing.Size(75, 23)
        Me.SearchButton.TabIndex = 22
        Me.SearchButton.Text = "検索"
        Me.SearchButton.UseSelectable = True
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
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.SalesordernoDataGridViewTextBoxColumn, Me.SfordernoDataGridViewTextBoxColumn, Me.TenponameDataGridViewTextBoxColumn, Me.ShukkadateDataGridViewTextBoxColumn, Me.OrdersubjectDataGridViewTextBoxColumn, Me.CargonoDataGridViewTextBoxColumn, Me.LocationnoDataGridViewTextBoxColumn, Me.OrderstatusDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS00401DtBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(28, 276)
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
        Me.DataGridView1.Size = New System.Drawing.Size(1247, 402)
        Me.DataGridView1.TabIndex = 1028
        Me.DataGridView1.TabStop = False
        '
        'SalesordernoDataGridViewTextBoxColumn
        '
        Me.SalesordernoDataGridViewTextBoxColumn.DataPropertyName = "sales_order_no"
        Me.SalesordernoDataGridViewTextBoxColumn.HeaderText = "sales_order_no"
        Me.SalesordernoDataGridViewTextBoxColumn.Name = "SalesordernoDataGridViewTextBoxColumn"
        '
        'SfordernoDataGridViewTextBoxColumn
        '
        Me.SfordernoDataGridViewTextBoxColumn.DataPropertyName = "sf_order_no"
        Me.SfordernoDataGridViewTextBoxColumn.HeaderText = "sf_order_no"
        Me.SfordernoDataGridViewTextBoxColumn.Name = "SfordernoDataGridViewTextBoxColumn"
        '
        'TenponameDataGridViewTextBoxColumn
        '
        Me.TenponameDataGridViewTextBoxColumn.DataPropertyName = "tenpo_name"
        Me.TenponameDataGridViewTextBoxColumn.HeaderText = "tenpo_name"
        Me.TenponameDataGridViewTextBoxColumn.Name = "TenponameDataGridViewTextBoxColumn"
        '
        'ShukkadateDataGridViewTextBoxColumn
        '
        Me.ShukkadateDataGridViewTextBoxColumn.DataPropertyName = "shukka_date"
        Me.ShukkadateDataGridViewTextBoxColumn.HeaderText = "shukka_date"
        Me.ShukkadateDataGridViewTextBoxColumn.Name = "ShukkadateDataGridViewTextBoxColumn"
        '
        'OrdersubjectDataGridViewTextBoxColumn
        '
        Me.OrdersubjectDataGridViewTextBoxColumn.DataPropertyName = "order_subject"
        Me.OrdersubjectDataGridViewTextBoxColumn.HeaderText = "order_subject"
        Me.OrdersubjectDataGridViewTextBoxColumn.Name = "OrdersubjectDataGridViewTextBoxColumn"
        '
        'CargonoDataGridViewTextBoxColumn
        '
        Me.CargonoDataGridViewTextBoxColumn.DataPropertyName = "cargo_no"
        Me.CargonoDataGridViewTextBoxColumn.HeaderText = "cargo_no"
        Me.CargonoDataGridViewTextBoxColumn.Name = "CargonoDataGridViewTextBoxColumn"
        '
        'LocationnoDataGridViewTextBoxColumn
        '
        Me.LocationnoDataGridViewTextBoxColumn.DataPropertyName = "location_no"
        Me.LocationnoDataGridViewTextBoxColumn.HeaderText = "location_no"
        Me.LocationnoDataGridViewTextBoxColumn.Name = "LocationnoDataGridViewTextBoxColumn"
        '
        'OrderstatusDataGridViewTextBoxColumn
        '
        Me.OrderstatusDataGridViewTextBoxColumn.DataPropertyName = "order_status"
        Me.OrderstatusDataGridViewTextBoxColumn.HeaderText = "order_status"
        Me.OrderstatusDataGridViewTextBoxColumn.Name = "OrderstatusDataGridViewTextBoxColumn"
        '
        'FS00401DtBindingSource
        '
        Me.FS00401DtBindingSource.DataMember = "FS004_01Dt"
        Me.FS00401DtBindingSource.DataSource = Me.FS004_01Ds
        '
        'FS004_01Ds
        '
        Me.FS004_01Ds.DataSetName = "FS004_01Ds"
        Me.FS004_01Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(534, 145)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(98, 19)
        Me.Label12.TabIndex = 1027
        Me.Label12.Text = "ラインカラー名称"
        '
        'EkNoTextBox
        '
        '
        '
        '
        Me.EkNoTextBox.CustomButton.Image = Nothing
        Me.EkNoTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.EkNoTextBox.CustomButton.Name = ""
        Me.EkNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.EkNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.EkNoTextBox.CustomButton.TabIndex = 1
        Me.EkNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.EkNoTextBox.CustomButton.UseSelectable = True
        Me.EkNoTextBox.CustomButton.Visible = False
        Me.EkNoTextBox.Lines = New String(-1) {}
        Me.EkNoTextBox.Location = New System.Drawing.Point(640, 170)
        Me.EkNoTextBox.MaxLength = 32767
        Me.EkNoTextBox.Name = "EkNoTextBox"
        Me.EkNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.EkNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.EkNoTextBox.SelectedText = ""
        Me.EkNoTextBox.SelectionLength = 0
        Me.EkNoTextBox.SelectionStart = 0
        Me.EkNoTextBox.ShortcutsEnabled = True
        Me.EkNoTextBox.Size = New System.Drawing.Size(130, 20)
        Me.EkNoTextBox.TabIndex = 15
        Me.EkNoTextBox.UseSelectable = True
        Me.EkNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.EkNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(534, 174)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(79, 19)
        Me.Label11.TabIndex = 1026
        Me.Label11.Text = "規格外番号"
        '
        'SalesTantouCodeTextBox
        '
        '
        '
        '
        Me.SalesTantouCodeTextBox.CustomButton.Image = Nothing
        Me.SalesTantouCodeTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.SalesTantouCodeTextBox.CustomButton.Name = ""
        Me.SalesTantouCodeTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.SalesTantouCodeTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.SalesTantouCodeTextBox.CustomButton.TabIndex = 1
        Me.SalesTantouCodeTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.SalesTantouCodeTextBox.CustomButton.UseSelectable = True
        Me.SalesTantouCodeTextBox.CustomButton.Visible = False
        Me.SalesTantouCodeTextBox.Lines = New String(-1) {}
        Me.SalesTantouCodeTextBox.Location = New System.Drawing.Point(913, 144)
        Me.SalesTantouCodeTextBox.MaxLength = 32767
        Me.SalesTantouCodeTextBox.Name = "SalesTantouCodeTextBox"
        Me.SalesTantouCodeTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SalesTantouCodeTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.SalesTantouCodeTextBox.SelectedText = ""
        Me.SalesTantouCodeTextBox.SelectionLength = 0
        Me.SalesTantouCodeTextBox.SelectionStart = 0
        Me.SalesTantouCodeTextBox.ShortcutsEnabled = True
        Me.SalesTantouCodeTextBox.Size = New System.Drawing.Size(130, 20)
        Me.SalesTantouCodeTextBox.TabIndex = 19
        Me.SalesTantouCodeTextBox.UseSelectable = True
        Me.SalesTantouCodeTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.SalesTantouCodeTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(829, 148)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(82, 19)
        Me.Label10.TabIndex = 1025
        Me.Label10.Text = "担当者コード"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(829, 118)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(65, 19)
        Me.Label9.TabIndex = 1024
        Me.Label9.Text = "出荷情報"
        '
        'TenpoCodeTextBox
        '
        '
        '
        '
        Me.TenpoCodeTextBox.CustomButton.Image = Nothing
        Me.TenpoCodeTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.TenpoCodeTextBox.CustomButton.Name = ""
        Me.TenpoCodeTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.TenpoCodeTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.TenpoCodeTextBox.CustomButton.TabIndex = 1
        Me.TenpoCodeTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.TenpoCodeTextBox.CustomButton.UseSelectable = True
        Me.TenpoCodeTextBox.CustomButton.Visible = False
        Me.TenpoCodeTextBox.Lines = New String(-1) {}
        Me.TenpoCodeTextBox.Location = New System.Drawing.Point(118, 170)
        Me.TenpoCodeTextBox.MaxLength = 32767
        Me.TenpoCodeTextBox.Name = "TenpoCodeTextBox"
        Me.TenpoCodeTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.TenpoCodeTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.TenpoCodeTextBox.SelectedText = ""
        Me.TenpoCodeTextBox.SelectionLength = 0
        Me.TenpoCodeTextBox.SelectionStart = 0
        Me.TenpoCodeTextBox.ShortcutsEnabled = True
        Me.TenpoCodeTextBox.Size = New System.Drawing.Size(130, 20)
        Me.TenpoCodeTextBox.TabIndex = 3
        Me.TenpoCodeTextBox.UseSelectable = True
        Me.TenpoCodeTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.TenpoCodeTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(36, 173)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(68, 19)
        Me.Label8.TabIndex = 1023
        Me.Label8.Text = "店舗コード"
        '
        'LocationNoTextBox
        '
        '
        '
        '
        Me.LocationNoTextBox.CustomButton.Image = Nothing
        Me.LocationNoTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.LocationNoTextBox.CustomButton.Name = ""
        Me.LocationNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.LocationNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.LocationNoTextBox.CustomButton.TabIndex = 1
        Me.LocationNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.LocationNoTextBox.CustomButton.UseSelectable = True
        Me.LocationNoTextBox.CustomButton.Visible = False
        Me.LocationNoTextBox.Lines = New String(-1) {}
        Me.LocationNoTextBox.Location = New System.Drawing.Point(640, 195)
        Me.LocationNoTextBox.MaxLength = 32767
        Me.LocationNoTextBox.Name = "LocationNoTextBox"
        Me.LocationNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.LocationNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.LocationNoTextBox.SelectedText = ""
        Me.LocationNoTextBox.SelectionLength = 0
        Me.LocationNoTextBox.SelectionStart = 0
        Me.LocationNoTextBox.ShortcutsEnabled = True
        Me.LocationNoTextBox.Size = New System.Drawing.Size(130, 20)
        Me.LocationNoTextBox.TabIndex = 16
        Me.LocationNoTextBox.UseSelectable = True
        Me.LocationNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.LocationNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(534, 199)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(65, 19)
        Me.Label7.TabIndex = 1022
        Me.Label7.Text = "一時置場"
        '
        'ItemNameTextBox
        '
        '
        '
        '
        Me.ItemNameTextBox.CustomButton.Image = Nothing
        Me.ItemNameTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.ItemNameTextBox.CustomButton.Name = ""
        Me.ItemNameTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.ItemNameTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.ItemNameTextBox.CustomButton.TabIndex = 1
        Me.ItemNameTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.ItemNameTextBox.CustomButton.UseSelectable = True
        Me.ItemNameTextBox.CustomButton.Visible = False
        Me.ItemNameTextBox.Lines = New String(-1) {}
        Me.ItemNameTextBox.Location = New System.Drawing.Point(363, 221)
        Me.ItemNameTextBox.MaxLength = 32767
        Me.ItemNameTextBox.Name = "ItemNameTextBox"
        Me.ItemNameTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.ItemNameTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.ItemNameTextBox.SelectedText = ""
        Me.ItemNameTextBox.SelectionLength = 0
        Me.ItemNameTextBox.SelectionStart = 0
        Me.ItemNameTextBox.ShortcutsEnabled = True
        Me.ItemNameTextBox.Size = New System.Drawing.Size(130, 20)
        Me.ItemNameTextBox.TabIndex = 12
        Me.ItemNameTextBox.UseSelectable = True
        Me.ItemNameTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.ItemNameTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(281, 223)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(37, 19)
        Me.Label6.TabIndex = 1021
        Me.Label6.Text = "品名"
        '
        'OrderItemCodeTextBox
        '
        '
        '
        '
        Me.OrderItemCodeTextBox.CustomButton.Image = Nothing
        Me.OrderItemCodeTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.OrderItemCodeTextBox.CustomButton.Name = ""
        Me.OrderItemCodeTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.OrderItemCodeTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.OrderItemCodeTextBox.CustomButton.TabIndex = 1
        Me.OrderItemCodeTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.OrderItemCodeTextBox.CustomButton.UseSelectable = True
        Me.OrderItemCodeTextBox.CustomButton.Visible = False
        Me.OrderItemCodeTextBox.Lines = New String(-1) {}
        Me.OrderItemCodeTextBox.Location = New System.Drawing.Point(363, 196)
        Me.OrderItemCodeTextBox.MaxLength = 32767
        Me.OrderItemCodeTextBox.Name = "OrderItemCodeTextBox"
        Me.OrderItemCodeTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.OrderItemCodeTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.OrderItemCodeTextBox.SelectedText = ""
        Me.OrderItemCodeTextBox.SelectionLength = 0
        Me.OrderItemCodeTextBox.SelectionStart = 0
        Me.OrderItemCodeTextBox.ShortcutsEnabled = True
        Me.OrderItemCodeTextBox.Size = New System.Drawing.Size(130, 20)
        Me.OrderItemCodeTextBox.TabIndex = 11
        Me.OrderItemCodeTextBox.UseSelectable = True
        Me.OrderItemCodeTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.OrderItemCodeTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(281, 200)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(37, 19)
        Me.Label5.TabIndex = 1020
        Me.Label5.Text = "品番"
        '
        'SalesOrderNoTextBox
        '
        '
        '
        '
        Me.SalesOrderNoTextBox.CustomButton.Image = Nothing
        Me.SalesOrderNoTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.SalesOrderNoTextBox.CustomButton.Name = ""
        Me.SalesOrderNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.SalesOrderNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.SalesOrderNoTextBox.CustomButton.TabIndex = 1
        Me.SalesOrderNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.SalesOrderNoTextBox.CustomButton.UseSelectable = True
        Me.SalesOrderNoTextBox.CustomButton.Visible = False
        Me.SalesOrderNoTextBox.Lines = New String(-1) {}
        Me.SalesOrderNoTextBox.Location = New System.Drawing.Point(118, 117)
        Me.SalesOrderNoTextBox.MaxLength = 32767
        Me.SalesOrderNoTextBox.Name = "SalesOrderNoTextBox"
        Me.SalesOrderNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SalesOrderNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.SalesOrderNoTextBox.SelectedText = ""
        Me.SalesOrderNoTextBox.SelectionLength = 0
        Me.SalesOrderNoTextBox.SelectionStart = 0
        Me.SalesOrderNoTextBox.ShortcutsEnabled = True
        Me.SalesOrderNoTextBox.Size = New System.Drawing.Size(130, 20)
        Me.SalesOrderNoTextBox.TabIndex = 1
        Me.SalesOrderNoTextBox.UseSelectable = True
        Me.SalesOrderNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.SalesOrderNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(36, 118)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(65, 19)
        Me.Label4.TabIndex = 1019
        Me.Label4.Text = "受注番号"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(281, 147)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(51, 19)
        Me.Label3.TabIndex = 1018
        Me.Label3.Text = "出荷日"
        '
        'TyuumonNoTextBox
        '
        '
        '
        '
        Me.TyuumonNoTextBox.CustomButton.Image = Nothing
        Me.TyuumonNoTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.TyuumonNoTextBox.CustomButton.Name = ""
        Me.TyuumonNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.TyuumonNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.TyuumonNoTextBox.CustomButton.TabIndex = 1
        Me.TyuumonNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.TyuumonNoTextBox.CustomButton.UseSelectable = True
        Me.TyuumonNoTextBox.CustomButton.Visible = False
        Me.TyuumonNoTextBox.Lines = New String(-1) {}
        Me.TyuumonNoTextBox.Location = New System.Drawing.Point(118, 144)
        Me.TyuumonNoTextBox.MaxLength = 32767
        Me.TyuumonNoTextBox.Name = "TyuumonNoTextBox"
        Me.TyuumonNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.TyuumonNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.TyuumonNoTextBox.SelectedText = ""
        Me.TyuumonNoTextBox.SelectionLength = 0
        Me.TyuumonNoTextBox.SelectionStart = 0
        Me.TyuumonNoTextBox.ShortcutsEnabled = True
        Me.TyuumonNoTextBox.Size = New System.Drawing.Size(130, 20)
        Me.TyuumonNoTextBox.TabIndex = 2
        Me.TyuumonNoTextBox.UseSelectable = True
        Me.TyuumonNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.TyuumonNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(36, 146)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 19)
        Me.Label2.TabIndex = 1014
        Me.Label2.Text = "注文番号"
        '
        'OrderDateCheckBox
        '
        Me.OrderDateCheckBox.AutoSize = True
        Me.OrderDateCheckBox.Location = New System.Drawing.Point(342, 117)
        Me.OrderDateCheckBox.MinimumSize = New System.Drawing.Size(16, 16)
        Me.OrderDateCheckBox.Name = "OrderDateCheckBox"
        Me.OrderDateCheckBox.Size = New System.Drawing.Size(16, 16)
        Me.OrderDateCheckBox.TabIndex = 6
        Me.OrderDateCheckBox.UseSelectable = True
        '
        'OrderDateTimePicker
        '
        Me.OrderDateTimePicker.CustomFormat = ""
        Me.OrderDateTimePicker.FontSize = MetroFramework.MetroDateTimeSize.Small
        Me.OrderDateTimePicker.Location = New System.Drawing.Point(363, 115)
        Me.OrderDateTimePicker.MinimumSize = New System.Drawing.Size(4, 25)
        Me.OrderDateTimePicker.Name = "OrderDateTimePicker"
        Me.OrderDateTimePicker.Size = New System.Drawing.Size(130, 25)
        Me.OrderDateTimePicker.TabIndex = 7
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(281, 118)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(51, 19)
        Me.Label1.TabIndex = 1032
        Me.Label1.Text = "受注日"
        '
        'TenpoNameTextBox
        '
        '
        '
        '
        Me.TenpoNameTextBox.CustomButton.Image = Nothing
        Me.TenpoNameTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.TenpoNameTextBox.CustomButton.Name = ""
        Me.TenpoNameTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.TenpoNameTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.TenpoNameTextBox.CustomButton.TabIndex = 1
        Me.TenpoNameTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.TenpoNameTextBox.CustomButton.UseSelectable = True
        Me.TenpoNameTextBox.CustomButton.Visible = False
        Me.TenpoNameTextBox.Lines = New String(-1) {}
        Me.TenpoNameTextBox.Location = New System.Drawing.Point(118, 195)
        Me.TenpoNameTextBox.MaxLength = 32767
        Me.TenpoNameTextBox.Name = "TenpoNameTextBox"
        Me.TenpoNameTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.TenpoNameTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.TenpoNameTextBox.SelectedText = ""
        Me.TenpoNameTextBox.SelectionLength = 0
        Me.TenpoNameTextBox.SelectionStart = 0
        Me.TenpoNameTextBox.ShortcutsEnabled = True
        Me.TenpoNameTextBox.Size = New System.Drawing.Size(130, 20)
        Me.TenpoNameTextBox.TabIndex = 4
        Me.TenpoNameTextBox.UseSelectable = True
        Me.TenpoNameTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.TenpoNameTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(36, 198)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(51, 19)
        Me.Label13.TabIndex = 1034
        Me.Label13.Text = "店舗名"
        '
        'OrderStatusTextBox
        '
        '
        '
        '
        Me.OrderStatusTextBox.CustomButton.Image = Nothing
        Me.OrderStatusTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.OrderStatusTextBox.CustomButton.Name = ""
        Me.OrderStatusTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.OrderStatusTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.OrderStatusTextBox.CustomButton.TabIndex = 1
        Me.OrderStatusTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.OrderStatusTextBox.CustomButton.UseSelectable = True
        Me.OrderStatusTextBox.CustomButton.Visible = False
        Me.OrderStatusTextBox.Lines = New String(-1) {}
        Me.OrderStatusTextBox.Location = New System.Drawing.Point(118, 220)
        Me.OrderStatusTextBox.MaxLength = 32767
        Me.OrderStatusTextBox.Name = "OrderStatusTextBox"
        Me.OrderStatusTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.OrderStatusTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.OrderStatusTextBox.SelectedText = ""
        Me.OrderStatusTextBox.SelectionLength = 0
        Me.OrderStatusTextBox.SelectionStart = 0
        Me.OrderStatusTextBox.ShortcutsEnabled = True
        Me.OrderStatusTextBox.Size = New System.Drawing.Size(130, 20)
        Me.OrderStatusTextBox.TabIndex = 5
        Me.OrderStatusTextBox.UseSelectable = True
        Me.OrderStatusTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.OrderStatusTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(36, 222)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(80, 19)
        Me.Label14.TabIndex = 1036
        Me.Label14.Text = "オーダー状況"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(281, 176)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(68, 19)
        Me.Label15.TabIndex = 1038
        Me.Label15.Text = "商品コード"
        '
        'LineCodeTextBox
        '
        '
        '
        '
        Me.LineCodeTextBox.CustomButton.Image = Nothing
        Me.LineCodeTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.LineCodeTextBox.CustomButton.Name = ""
        Me.LineCodeTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.LineCodeTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.LineCodeTextBox.CustomButton.TabIndex = 1
        Me.LineCodeTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.LineCodeTextBox.CustomButton.UseSelectable = True
        Me.LineCodeTextBox.CustomButton.Visible = False
        Me.LineCodeTextBox.Lines = New String(-1) {}
        Me.LineCodeTextBox.Location = New System.Drawing.Point(640, 116)
        Me.LineCodeTextBox.MaxLength = 32767
        Me.LineCodeTextBox.Name = "LineCodeTextBox"
        Me.LineCodeTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.LineCodeTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.LineCodeTextBox.SelectedText = ""
        Me.LineCodeTextBox.SelectionLength = 0
        Me.LineCodeTextBox.SelectionStart = 0
        Me.LineCodeTextBox.ShortcutsEnabled = True
        Me.LineCodeTextBox.Size = New System.Drawing.Size(130, 20)
        Me.LineCodeTextBox.TabIndex = 13
        Me.LineCodeTextBox.UseSelectable = True
        Me.LineCodeTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.LineCodeTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(534, 118)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(39, 19)
        Me.Label16.TabIndex = 1040
        Me.Label16.Text = "ライン"
        '
        'LineColorNameTextBox
        '
        '
        '
        '
        Me.LineColorNameTextBox.CustomButton.Image = Nothing
        Me.LineColorNameTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.LineColorNameTextBox.CustomButton.Name = ""
        Me.LineColorNameTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.LineColorNameTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.LineColorNameTextBox.CustomButton.TabIndex = 1
        Me.LineColorNameTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.LineColorNameTextBox.CustomButton.UseSelectable = True
        Me.LineColorNameTextBox.CustomButton.Visible = False
        Me.LineColorNameTextBox.Lines = New String(-1) {}
        Me.LineColorNameTextBox.Location = New System.Drawing.Point(640, 144)
        Me.LineColorNameTextBox.MaxLength = 32767
        Me.LineColorNameTextBox.Name = "LineColorNameTextBox"
        Me.LineColorNameTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.LineColorNameTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.LineColorNameTextBox.SelectedText = ""
        Me.LineColorNameTextBox.SelectionLength = 0
        Me.LineColorNameTextBox.SelectionStart = 0
        Me.LineColorNameTextBox.ShortcutsEnabled = True
        Me.LineColorNameTextBox.Size = New System.Drawing.Size(130, 20)
        Me.LineColorNameTextBox.TabIndex = 14
        Me.LineColorNameTextBox.UseSelectable = True
        Me.LineColorNameTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.LineColorNameTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'OrderSubjectTextBox
        '
        '
        '
        '
        Me.OrderSubjectTextBox.CustomButton.Image = Nothing
        Me.OrderSubjectTextBox.CustomButton.Location = New System.Drawing.Point(385, 2)
        Me.OrderSubjectTextBox.CustomButton.Name = ""
        Me.OrderSubjectTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.OrderSubjectTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.OrderSubjectTextBox.CustomButton.TabIndex = 1
        Me.OrderSubjectTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.OrderSubjectTextBox.CustomButton.UseSelectable = True
        Me.OrderSubjectTextBox.CustomButton.Visible = False
        Me.OrderSubjectTextBox.Lines = New String(-1) {}
        Me.OrderSubjectTextBox.Location = New System.Drawing.Point(640, 220)
        Me.OrderSubjectTextBox.MaxLength = 32767
        Me.OrderSubjectTextBox.Name = "OrderSubjectTextBox"
        Me.OrderSubjectTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.OrderSubjectTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.OrderSubjectTextBox.SelectedText = ""
        Me.OrderSubjectTextBox.SelectionLength = 0
        Me.OrderSubjectTextBox.SelectionStart = 0
        Me.OrderSubjectTextBox.ShortcutsEnabled = True
        Me.OrderSubjectTextBox.Size = New System.Drawing.Size(403, 20)
        Me.OrderSubjectTextBox.TabIndex = 17
        Me.OrderSubjectTextBox.UseSelectable = True
        Me.OrderSubjectTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.OrderSubjectTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(534, 222)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(51, 19)
        Me.Label17.TabIndex = 1043
        Me.Label17.Text = "物件名"
        '
        'DeliveryNoteTextBox
        '
        '
        '
        '
        Me.DeliveryNoteTextBox.CustomButton.Image = Nothing
        Me.DeliveryNoteTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.DeliveryNoteTextBox.CustomButton.Name = ""
        Me.DeliveryNoteTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.DeliveryNoteTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.DeliveryNoteTextBox.CustomButton.TabIndex = 1
        Me.DeliveryNoteTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.DeliveryNoteTextBox.CustomButton.UseSelectable = True
        Me.DeliveryNoteTextBox.CustomButton.Visible = False
        Me.DeliveryNoteTextBox.Lines = New String(-1) {}
        Me.DeliveryNoteTextBox.Location = New System.Drawing.Point(913, 117)
        Me.DeliveryNoteTextBox.MaxLength = 32767
        Me.DeliveryNoteTextBox.Name = "DeliveryNoteTextBox"
        Me.DeliveryNoteTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.DeliveryNoteTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.DeliveryNoteTextBox.SelectedText = ""
        Me.DeliveryNoteTextBox.SelectionLength = 0
        Me.DeliveryNoteTextBox.SelectionStart = 0
        Me.DeliveryNoteTextBox.ShortcutsEnabled = True
        Me.DeliveryNoteTextBox.Size = New System.Drawing.Size(130, 20)
        Me.DeliveryNoteTextBox.TabIndex = 18
        Me.DeliveryNoteTextBox.UseSelectable = True
        Me.DeliveryNoteTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.DeliveryNoteTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'SalesTantouNameTextBox
        '
        '
        '
        '
        Me.SalesTantouNameTextBox.CustomButton.Image = Nothing
        Me.SalesTantouNameTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.SalesTantouNameTextBox.CustomButton.Name = ""
        Me.SalesTantouNameTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.SalesTantouNameTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.SalesTantouNameTextBox.CustomButton.TabIndex = 1
        Me.SalesTantouNameTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.SalesTantouNameTextBox.CustomButton.UseSelectable = True
        Me.SalesTantouNameTextBox.CustomButton.Visible = False
        Me.SalesTantouNameTextBox.Lines = New String(-1) {}
        Me.SalesTantouNameTextBox.Location = New System.Drawing.Point(913, 170)
        Me.SalesTantouNameTextBox.MaxLength = 32767
        Me.SalesTantouNameTextBox.Name = "SalesTantouNameTextBox"
        Me.SalesTantouNameTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SalesTantouNameTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.SalesTantouNameTextBox.SelectedText = ""
        Me.SalesTantouNameTextBox.SelectionLength = 0
        Me.SalesTantouNameTextBox.SelectionStart = 0
        Me.SalesTantouNameTextBox.ShortcutsEnabled = True
        Me.SalesTantouNameTextBox.Size = New System.Drawing.Size(130, 20)
        Me.SalesTantouNameTextBox.TabIndex = 20
        Me.SalesTantouNameTextBox.UseSelectable = True
        Me.SalesTantouNameTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.SalesTantouNameTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(829, 174)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(65, 19)
        Me.Label18.TabIndex = 1046
        Me.Label18.Text = "担当者名"
        '
        'CargoNoTextBox
        '
        '
        '
        '
        Me.CargoNoTextBox.CustomButton.Image = Nothing
        Me.CargoNoTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.CargoNoTextBox.CustomButton.Name = ""
        Me.CargoNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.CargoNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.CargoNoTextBox.CustomButton.TabIndex = 1
        Me.CargoNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.CargoNoTextBox.CustomButton.UseSelectable = True
        Me.CargoNoTextBox.CustomButton.Visible = False
        Me.CargoNoTextBox.Lines = New String(-1) {}
        Me.CargoNoTextBox.Location = New System.Drawing.Point(913, 195)
        Me.CargoNoTextBox.MaxLength = 32767
        Me.CargoNoTextBox.Name = "CargoNoTextBox"
        Me.CargoNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.CargoNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.CargoNoTextBox.SelectedText = ""
        Me.CargoNoTextBox.SelectionLength = 0
        Me.CargoNoTextBox.SelectionStart = 0
        Me.CargoNoTextBox.ShortcutsEnabled = True
        Me.CargoNoTextBox.Size = New System.Drawing.Size(130, 20)
        Me.CargoNoTextBox.TabIndex = 21
        Me.CargoNoTextBox.UseSelectable = True
        Me.CargoNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.CargoNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(829, 199)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(65, 19)
        Me.Label19.TabIndex = 1048
        Me.Label19.Text = "ｶｺﾞ車No."
        '
        'ItemNoTextBox
        '
        '
        '
        '
        Me.ItemNoTextBox.CustomButton.Image = Nothing
        Me.ItemNoTextBox.CustomButton.Location = New System.Drawing.Point(112, 2)
        Me.ItemNoTextBox.CustomButton.Name = ""
        Me.ItemNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.ItemNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.ItemNoTextBox.CustomButton.TabIndex = 1
        Me.ItemNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.ItemNoTextBox.CustomButton.UseSelectable = True
        Me.ItemNoTextBox.CustomButton.Visible = False
        Me.ItemNoTextBox.Lines = New String(-1) {}
        Me.ItemNoTextBox.Location = New System.Drawing.Point(363, 172)
        Me.ItemNoTextBox.MaxLength = 32767
        Me.ItemNoTextBox.Name = "ItemNoTextBox"
        Me.ItemNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.ItemNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.ItemNoTextBox.SelectedText = ""
        Me.ItemNoTextBox.SelectionLength = 0
        Me.ItemNoTextBox.SelectionStart = 0
        Me.ItemNoTextBox.ShortcutsEnabled = True
        Me.ItemNoTextBox.Size = New System.Drawing.Size(130, 20)
        Me.ItemNoTextBox.TabIndex = 10
        Me.ItemNoTextBox.UseSelectable = True
        Me.ItemNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.ItemNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'FS004_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.ItemNoTextBox)
        Me.Controls.Add(Me.CargoNoTextBox)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.SalesTantouNameTextBox)
        Me.Controls.Add(Me.Label18)
        Me.Controls.Add(Me.DeliveryNoteTextBox)
        Me.Controls.Add(Me.OrderSubjectTextBox)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.LineColorNameTextBox)
        Me.Controls.Add(Me.LineCodeTextBox)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.OrderStatusTextBox)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.TenpoNameTextBox)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.OrderDateCheckBox)
        Me.Controls.Add(Me.OrderDateTimePicker)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.RecordCountLabel)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.ShukkaDateCheckBox)
        Me.Controls.Add(Me.ShukkaDateTimePicker)
        Me.Controls.Add(Me.CsvDownloadButton)
        Me.Controls.Add(Me.SearchButton)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.EkNoTextBox)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.SalesTantouCodeTextBox)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.TenpoCodeTextBox)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.LocationNoTextBox)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.ItemNameTextBox)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.OrderItemCodeTextBox)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.SalesOrderNoTextBox)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TyuumonNoTextBox)
        Me.Controls.Add(Me.Label2)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS004_01Form"
        Me.Controls.SetChildIndex(Me.KouteiIdLabel, 0)
        Me.Controls.SetChildIndex(Me.AuthorityCodeLabel, 0)
        Me.Controls.SetChildIndex(Me.ListPrinterNameLabel, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel1, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel2, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel3, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel4, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel5, 0)
        Me.Controls.SetChildIndex(Me.MessageLabel, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.TyuumonNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.Label4, 0)
        Me.Controls.SetChildIndex(Me.SalesOrderNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label5, 0)
        Me.Controls.SetChildIndex(Me.OrderItemCodeTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label6, 0)
        Me.Controls.SetChildIndex(Me.ItemNameTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label7, 0)
        Me.Controls.SetChildIndex(Me.LocationNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label8, 0)
        Me.Controls.SetChildIndex(Me.TenpoCodeTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label9, 0)
        Me.Controls.SetChildIndex(Me.Label10, 0)
        Me.Controls.SetChildIndex(Me.SalesTantouCodeTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label11, 0)
        Me.Controls.SetChildIndex(Me.EkNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label12, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        Me.Controls.SetChildIndex(Me.SearchButton, 0)
        Me.Controls.SetChildIndex(Me.CsvDownloadButton, 0)
        Me.Controls.SetChildIndex(Me.ShukkaDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.ShukkaDateCheckBox, 0)
        Me.Controls.SetChildIndex(Me.ClearButton, 0)
        Me.Controls.SetChildIndex(Me.RecordCountLabel, 0)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.OrderDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.OrderDateCheckBox, 0)
        Me.Controls.SetChildIndex(Me.Label13, 0)
        Me.Controls.SetChildIndex(Me.TenpoNameTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label14, 0)
        Me.Controls.SetChildIndex(Me.OrderStatusTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label15, 0)
        Me.Controls.SetChildIndex(Me.MenuButton, 0)
        Me.Controls.SetChildIndex(Me.TerminalIdLabel, 0)
        Me.Controls.SetChildIndex(Me.WindowName, 0)
        Me.Controls.SetChildIndex(Me.Label16, 0)
        Me.Controls.SetChildIndex(Me.LineCodeTextBox, 0)
        Me.Controls.SetChildIndex(Me.LineColorNameTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label17, 0)
        Me.Controls.SetChildIndex(Me.OrderSubjectTextBox, 0)
        Me.Controls.SetChildIndex(Me.DeliveryNoteTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label18, 0)
        Me.Controls.SetChildIndex(Me.SalesTantouNameTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label19, 0)
        Me.Controls.SetChildIndex(Me.CargoNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.ItemNoTextBox, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS00401DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS004_01Ds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RecordCountLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents ClearButton As MetroFramework.Controls.MetroButton
    Friend WithEvents ShukkaDateCheckBox As MetroFramework.Controls.MetroCheckBox
    Friend WithEvents ShukkaDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents CsvDownloadButton As MetroFramework.Controls.MetroButton
    Friend WithEvents SearchButton As MetroFramework.Controls.MetroButton
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents Label12 As MetroFramework.Controls.MetroLabel
    Friend WithEvents EkNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label11 As MetroFramework.Controls.MetroLabel
    Friend WithEvents SalesTantouCodeTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label10 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label9 As MetroFramework.Controls.MetroLabel
    Friend WithEvents TenpoCodeTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label8 As MetroFramework.Controls.MetroLabel
    Friend WithEvents LocationNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label7 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ItemNameTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label6 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OrderItemCodeTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label5 As MetroFramework.Controls.MetroLabel
    Friend WithEvents SalesOrderNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label4 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents TyuumonNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OrderDateCheckBox As MetroFramework.Controls.MetroCheckBox
    Friend WithEvents OrderDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents Label1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents TenpoNameTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label13 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OrderStatusTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label14 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label15 As MetroFramework.Controls.MetroLabel
    Friend WithEvents LineCodeTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label16 As MetroFramework.Controls.MetroLabel
    Friend WithEvents LineColorNameTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents OrderSubjectTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label17 As MetroFramework.Controls.MetroLabel
    Friend WithEvents DeliveryNoteTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents SalesTantouNameTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label18 As MetroFramework.Controls.MetroLabel
    Friend WithEvents CargoNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label19 As MetroFramework.Controls.MetroLabel
    Friend WithEvents FS00401DtBindingSource As BindingSource
    Friend WithEvents FS004_01Ds As FS004_01Ds
    Friend WithEvents SalesordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SfordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents TenponameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkadateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrdersubjectDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents CargonoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LocationnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrderstatusDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ItemNoTextBox As MetroFramework.Controls.MetroTextBox
    'Friend WithEvents RecordCountLabel As Label
    'Friend WithEvents ClearButton As Button
    'Friend WithEvents ShukkaDateCheckBox As CheckBox
    'Friend WithEvents ShukkaDateTimePicker As DateTimePicker
    'Friend WithEvents CsvDownloadButton As Button
    'Friend WithEvents SearchButton As Button
    'Friend WithEvents DataGridView1 As DataGridView
    'Friend WithEvents Label12 As Label
    'Friend WithEvents EkNoTextBox As TextBox
    'Friend WithEvents Label11 As Label
    'Friend WithEvents SalesTantouCodeTextBox As TextBox
    'Friend WithEvents Label10 As Label
    'Friend WithEvents Label9 As Label
    'Friend WithEvents TenpoCodeTextBox As TextBox
    'Friend WithEvents Label8 As Label
    'Friend WithEvents LocationNoTextBox As TextBox
    'Friend WithEvents Label7 As Label
    'Friend WithEvents ItemNameTextBox As TextBox
    'Friend WithEvents Label6 As Label
    'Friend WithEvents OrderItemCodeTextBox As TextBox
    'Friend WithEvents Label5 As Label
    'Friend WithEvents SalesOrderNoTextBox As TextBox
    'Friend WithEvents Label4 As Label
    'Friend WithEvents Label3 As Label
    'Friend WithEvents TyuumonNoTextBox As TextBox
    'Friend WithEvents Label2 As Label
    'Friend WithEvents OrderDateCheckBox As CheckBox
    'Friend WithEvents OrderDateTimePicker As DateTimePicker
    'Friend WithEvents Label1 As Label
    'Friend WithEvents TenpoNameTextBox As TextBox
    'Friend WithEvents Label13 As Label
    'Friend WithEvents OrderStatusTextBox As TextBox
    'Friend WithEvents Label14 As Label
    'Friend WithEvents Label15 As Label
    'Friend WithEvents LineCodeTextBox As TextBox
    'Friend WithEvents Label16 As Label
    'Friend WithEvents LineColorNameTextBox As TextBox
    'Friend WithEvents OrderSubjectTextBox As TextBox
    'Friend WithEvents Label17 As Label
    'Friend WithEvents DeliveryNoteTextBox As TextBox
    'Friend WithEvents SalesTantouNameTextBox As TextBox
    'Friend WithEvents Label18 As Label
    'Friend WithEvents CargoNoTextBox As TextBox
    'Friend WithEvents Label19 As Label
    'Friend WithEvents FS00401DtBindingSource As BindingSource
    'Friend WithEvents FS004_01Ds As FS004_01Ds
    'Friend WithEvents SalesordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents SfordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents TenponameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents ShukkadateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents OrdersubjectDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents CargonoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents LocationnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents OrderstatusDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents ItemNoTextBox As TextBox
End Class
