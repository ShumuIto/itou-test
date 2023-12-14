<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS003_01Form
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
        Me.Label1 = New MetroFramework.Controls.MetroLabel()
        Me.OrderNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.TyuumonNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.Label3 = New MetroFramework.Controls.MetroLabel()
        Me.SalesOrderNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label4 = New MetroFramework.Controls.MetroLabel()
        Me.ItemNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label5 = New MetroFramework.Controls.MetroLabel()
        Me.ItemNameTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label6 = New MetroFramework.Controls.MetroLabel()
        Me.LocationNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label7 = New MetroFramework.Controls.MetroLabel()
        Me.OrderStatusTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label8 = New MetroFramework.Controls.MetroLabel()
        Me.Label9 = New MetroFramework.Controls.MetroLabel()
        Me.OyaOrderNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label10 = New MetroFramework.Controls.MetroLabel()
        Me.EkNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.Label11 = New MetroFramework.Controls.MetroLabel()
        Me.Label12 = New MetroFramework.Controls.MetroLabel()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.OrdernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SfordernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesordernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShukkadateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrderqtyDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemnoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemnameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.sunpou_shiyou = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BumoncodeDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OyaordernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrderstatusDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LocationnoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.EknoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FS00301DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS003_01Ds = New TJMDesign.Fpi.FpiInquiry.FS003_01Ds()
        Me.SearchButton = New MetroFramework.Controls.MetroButton()
        Me.CsvDownloadButton = New MetroFramework.Controls.MetroButton()
        Me.BumonCodeComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.LineColorComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.ShukkaDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.ShukkaDateCheckBox = New MetroFramework.Controls.MetroCheckBox()
        Me.ClearButton = New MetroFramework.Controls.MetroButton()
        Me.RecordCountLabel = New MetroFramework.Controls.MetroLabel()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS00301DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS003_01Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(25, 127)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(73, 19)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "オーダーNo."
        '
        'OrderNoTextBox
        '
        '
        '
        '
        Me.OrderNoTextBox.CustomButton.Image = Nothing
        Me.OrderNoTextBox.CustomButton.Location = New System.Drawing.Point(82, 2)
        Me.OrderNoTextBox.CustomButton.Name = ""
        Me.OrderNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.OrderNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.OrderNoTextBox.CustomButton.TabIndex = 1
        Me.OrderNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.OrderNoTextBox.CustomButton.UseSelectable = True
        Me.OrderNoTextBox.CustomButton.Visible = False
        Me.OrderNoTextBox.Lines = New String(-1) {}
        Me.OrderNoTextBox.Location = New System.Drawing.Point(105, 123)
        Me.OrderNoTextBox.MaxLength = 32767
        Me.OrderNoTextBox.Name = "OrderNoTextBox"
        Me.OrderNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.OrderNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.OrderNoTextBox.SelectedText = ""
        Me.OrderNoTextBox.SelectionLength = 0
        Me.OrderNoTextBox.SelectionStart = 0
        Me.OrderNoTextBox.ShortcutsEnabled = True
        Me.OrderNoTextBox.Size = New System.Drawing.Size(100, 20)
        Me.OrderNoTextBox.TabIndex = 1
        Me.OrderNoTextBox.UseSelectable = True
        Me.OrderNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.OrderNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'TyuumonNoTextBox
        '
        '
        '
        '
        Me.TyuumonNoTextBox.CustomButton.Image = Nothing
        Me.TyuumonNoTextBox.CustomButton.Location = New System.Drawing.Point(82, 2)
        Me.TyuumonNoTextBox.CustomButton.Name = ""
        Me.TyuumonNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.TyuumonNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.TyuumonNoTextBox.CustomButton.TabIndex = 1
        Me.TyuumonNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.TyuumonNoTextBox.CustomButton.UseSelectable = True
        Me.TyuumonNoTextBox.CustomButton.Visible = False
        Me.TyuumonNoTextBox.Lines = New String(-1) {}
        Me.TyuumonNoTextBox.Location = New System.Drawing.Point(105, 156)
        Me.TyuumonNoTextBox.MaxLength = 32767
        Me.TyuumonNoTextBox.Name = "TyuumonNoTextBox"
        Me.TyuumonNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.TyuumonNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.TyuumonNoTextBox.SelectedText = ""
        Me.TyuumonNoTextBox.SelectionLength = 0
        Me.TyuumonNoTextBox.SelectionStart = 0
        Me.TyuumonNoTextBox.ShortcutsEnabled = True
        Me.TyuumonNoTextBox.Size = New System.Drawing.Size(100, 20)
        Me.TyuumonNoTextBox.TabIndex = 2
        Me.TyuumonNoTextBox.UseSelectable = True
        Me.TyuumonNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.TyuumonNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(25, 160)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(65, 19)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "注文番号"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(25, 193)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(51, 19)
        Me.Label3.TabIndex = 16
        Me.Label3.Text = "出荷日"
        '
        'SalesOrderNoTextBox
        '
        '
        '
        '
        Me.SalesOrderNoTextBox.CustomButton.Image = Nothing
        Me.SalesOrderNoTextBox.CustomButton.Location = New System.Drawing.Point(82, 2)
        Me.SalesOrderNoTextBox.CustomButton.Name = ""
        Me.SalesOrderNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.SalesOrderNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.SalesOrderNoTextBox.CustomButton.TabIndex = 1
        Me.SalesOrderNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.SalesOrderNoTextBox.CustomButton.UseSelectable = True
        Me.SalesOrderNoTextBox.CustomButton.Visible = False
        Me.SalesOrderNoTextBox.Lines = New String(-1) {}
        Me.SalesOrderNoTextBox.Location = New System.Drawing.Point(105, 226)
        Me.SalesOrderNoTextBox.MaxLength = 32767
        Me.SalesOrderNoTextBox.Name = "SalesOrderNoTextBox"
        Me.SalesOrderNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SalesOrderNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.SalesOrderNoTextBox.SelectedText = ""
        Me.SalesOrderNoTextBox.SelectionLength = 0
        Me.SalesOrderNoTextBox.SelectionStart = 0
        Me.SalesOrderNoTextBox.ShortcutsEnabled = True
        Me.SalesOrderNoTextBox.Size = New System.Drawing.Size(100, 20)
        Me.SalesOrderNoTextBox.TabIndex = 5
        Me.SalesOrderNoTextBox.UseSelectable = True
        Me.SalesOrderNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.SalesOrderNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(25, 226)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(65, 19)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "受注番号"
        '
        'ItemNoTextBox
        '
        '
        '
        '
        Me.ItemNoTextBox.CustomButton.Image = Nothing
        Me.ItemNoTextBox.CustomButton.Location = New System.Drawing.Point(82, 2)
        Me.ItemNoTextBox.CustomButton.Name = ""
        Me.ItemNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.ItemNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.ItemNoTextBox.CustomButton.TabIndex = 1
        Me.ItemNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.ItemNoTextBox.CustomButton.UseSelectable = True
        Me.ItemNoTextBox.CustomButton.Visible = False
        Me.ItemNoTextBox.Lines = New String(-1) {}
        Me.ItemNoTextBox.Location = New System.Drawing.Point(351, 123)
        Me.ItemNoTextBox.MaxLength = 32767
        Me.ItemNoTextBox.Name = "ItemNoTextBox"
        Me.ItemNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.ItemNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.ItemNoTextBox.SelectedText = ""
        Me.ItemNoTextBox.SelectionLength = 0
        Me.ItemNoTextBox.SelectionStart = 0
        Me.ItemNoTextBox.ShortcutsEnabled = True
        Me.ItemNoTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ItemNoTextBox.TabIndex = 6
        Me.ItemNoTextBox.UseSelectable = True
        Me.ItemNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.ItemNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(266, 127)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 19)
        Me.Label5.TabIndex = 20
        Me.Label5.Text = "品目番号"
        '
        'ItemNameTextBox
        '
        '
        '
        '
        Me.ItemNameTextBox.CustomButton.Image = Nothing
        Me.ItemNameTextBox.CustomButton.Location = New System.Drawing.Point(82, 2)
        Me.ItemNameTextBox.CustomButton.Name = ""
        Me.ItemNameTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.ItemNameTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.ItemNameTextBox.CustomButton.TabIndex = 1
        Me.ItemNameTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.ItemNameTextBox.CustomButton.UseSelectable = True
        Me.ItemNameTextBox.CustomButton.Visible = False
        Me.ItemNameTextBox.Lines = New String(-1) {}
        Me.ItemNameTextBox.Location = New System.Drawing.Point(351, 156)
        Me.ItemNameTextBox.MaxLength = 32767
        Me.ItemNameTextBox.Name = "ItemNameTextBox"
        Me.ItemNameTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.ItemNameTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.ItemNameTextBox.SelectedText = ""
        Me.ItemNameTextBox.SelectionLength = 0
        Me.ItemNameTextBox.SelectionStart = 0
        Me.ItemNameTextBox.ShortcutsEnabled = True
        Me.ItemNameTextBox.Size = New System.Drawing.Size(100, 20)
        Me.ItemNameTextBox.TabIndex = 7
        Me.ItemNameTextBox.UseSelectable = True
        Me.ItemNameTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.ItemNameTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(266, 160)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(37, 19)
        Me.Label6.TabIndex = 22
        Me.Label6.Text = "品名"
        '
        'LocationNoTextBox
        '
        '
        '
        '
        Me.LocationNoTextBox.CustomButton.Image = Nothing
        Me.LocationNoTextBox.CustomButton.Location = New System.Drawing.Point(82, 2)
        Me.LocationNoTextBox.CustomButton.Name = ""
        Me.LocationNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.LocationNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.LocationNoTextBox.CustomButton.TabIndex = 1
        Me.LocationNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.LocationNoTextBox.CustomButton.UseSelectable = True
        Me.LocationNoTextBox.CustomButton.Visible = False
        Me.LocationNoTextBox.Lines = New String(-1) {}
        Me.LocationNoTextBox.Location = New System.Drawing.Point(351, 189)
        Me.LocationNoTextBox.MaxLength = 32767
        Me.LocationNoTextBox.Name = "LocationNoTextBox"
        Me.LocationNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.LocationNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.LocationNoTextBox.SelectedText = ""
        Me.LocationNoTextBox.SelectionLength = 0
        Me.LocationNoTextBox.SelectionStart = 0
        Me.LocationNoTextBox.ShortcutsEnabled = True
        Me.LocationNoTextBox.Size = New System.Drawing.Size(100, 20)
        Me.LocationNoTextBox.TabIndex = 8
        Me.LocationNoTextBox.UseSelectable = True
        Me.LocationNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.LocationNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(266, 193)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(65, 19)
        Me.Label7.TabIndex = 24
        Me.Label7.Text = "一時置場"
        '
        'OrderStatusTextBox
        '
        '
        '
        '
        Me.OrderStatusTextBox.CustomButton.Image = Nothing
        Me.OrderStatusTextBox.CustomButton.Location = New System.Drawing.Point(82, 2)
        Me.OrderStatusTextBox.CustomButton.Name = ""
        Me.OrderStatusTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.OrderStatusTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.OrderStatusTextBox.CustomButton.TabIndex = 1
        Me.OrderStatusTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.OrderStatusTextBox.CustomButton.UseSelectable = True
        Me.OrderStatusTextBox.CustomButton.Visible = False
        Me.OrderStatusTextBox.Lines = New String(-1) {}
        Me.OrderStatusTextBox.Location = New System.Drawing.Point(351, 226)
        Me.OrderStatusTextBox.MaxLength = 32767
        Me.OrderStatusTextBox.Name = "OrderStatusTextBox"
        Me.OrderStatusTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.OrderStatusTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.OrderStatusTextBox.SelectedText = ""
        Me.OrderStatusTextBox.SelectionLength = 0
        Me.OrderStatusTextBox.SelectionStart = 0
        Me.OrderStatusTextBox.ShortcutsEnabled = True
        Me.OrderStatusTextBox.Size = New System.Drawing.Size(100, 20)
        Me.OrderStatusTextBox.TabIndex = 9
        Me.OrderStatusTextBox.UseSelectable = True
        Me.OrderStatusTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.OrderStatusTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(266, 226)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(80, 19)
        Me.Label8.TabIndex = 26
        Me.Label8.Text = "オーダー状態"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(477, 127)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(68, 19)
        Me.Label9.TabIndex = 28
        Me.Label9.Text = "部門コード"
        '
        'OyaOrderNoTextBox
        '
        '
        '
        '
        Me.OyaOrderNoTextBox.CustomButton.Image = Nothing
        Me.OyaOrderNoTextBox.CustomButton.Location = New System.Drawing.Point(82, 2)
        Me.OyaOrderNoTextBox.CustomButton.Name = ""
        Me.OyaOrderNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.OyaOrderNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.OyaOrderNoTextBox.CustomButton.TabIndex = 1
        Me.OyaOrderNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.OyaOrderNoTextBox.CustomButton.UseSelectable = True
        Me.OyaOrderNoTextBox.CustomButton.Visible = False
        Me.OyaOrderNoTextBox.Lines = New String(-1) {}
        Me.OyaOrderNoTextBox.Location = New System.Drawing.Point(557, 156)
        Me.OyaOrderNoTextBox.MaxLength = 32767
        Me.OyaOrderNoTextBox.Name = "OyaOrderNoTextBox"
        Me.OyaOrderNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.OyaOrderNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.OyaOrderNoTextBox.SelectedText = ""
        Me.OyaOrderNoTextBox.SelectionLength = 0
        Me.OyaOrderNoTextBox.SelectionStart = 0
        Me.OyaOrderNoTextBox.ShortcutsEnabled = True
        Me.OyaOrderNoTextBox.Size = New System.Drawing.Size(100, 20)
        Me.OyaOrderNoTextBox.TabIndex = 11
        Me.OyaOrderNoTextBox.UseSelectable = True
        Me.OyaOrderNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.OyaOrderNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(477, 160)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(65, 19)
        Me.Label10.TabIndex = 30
        Me.Label10.Text = "参照番号"
        '
        'EkNoTextBox
        '
        '
        '
        '
        Me.EkNoTextBox.CustomButton.Image = Nothing
        Me.EkNoTextBox.CustomButton.Location = New System.Drawing.Point(82, 2)
        Me.EkNoTextBox.CustomButton.Name = ""
        Me.EkNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.EkNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.EkNoTextBox.CustomButton.TabIndex = 1
        Me.EkNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.EkNoTextBox.CustomButton.UseSelectable = True
        Me.EkNoTextBox.CustomButton.Visible = False
        Me.EkNoTextBox.Lines = New String(-1) {}
        Me.EkNoTextBox.Location = New System.Drawing.Point(557, 189)
        Me.EkNoTextBox.MaxLength = 32767
        Me.EkNoTextBox.Name = "EkNoTextBox"
        Me.EkNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.EkNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.EkNoTextBox.SelectedText = ""
        Me.EkNoTextBox.SelectionLength = 0
        Me.EkNoTextBox.SelectionStart = 0
        Me.EkNoTextBox.ShortcutsEnabled = True
        Me.EkNoTextBox.Size = New System.Drawing.Size(100, 20)
        Me.EkNoTextBox.TabIndex = 12
        Me.EkNoTextBox.UseSelectable = True
        Me.EkNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.EkNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(477, 193)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(79, 19)
        Me.Label11.TabIndex = 32
        Me.Label11.Text = "規格外番号"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(477, 226)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(70, 19)
        Me.Label12.TabIndex = 34
        Me.Label12.Text = "ラインカラー"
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
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.OrdernoDataGridViewTextBoxColumn, Me.SfordernoDataGridViewTextBoxColumn, Me.SalesordernoDataGridViewTextBoxColumn, Me.ShukkadateDataGridViewTextBoxColumn, Me.OrderqtyDataGridViewTextBoxColumn, Me.ItemnoDataGridViewTextBoxColumn, Me.ItemnameDataGridViewTextBoxColumn, Me.sunpou_shiyou, Me.BumoncodeDataGridViewTextBoxColumn, Me.OyaordernoDataGridViewTextBoxColumn, Me.OrderstatusDataGridViewTextBoxColumn, Me.LocationnoDataGridViewTextBoxColumn, Me.EknoDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS00301DtBindingSource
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
        Me.DataGridView1.TabIndex = 36
        Me.DataGridView1.TabStop = False
        '
        'OrdernoDataGridViewTextBoxColumn
        '
        Me.OrdernoDataGridViewTextBoxColumn.DataPropertyName = "order_no"
        Me.OrdernoDataGridViewTextBoxColumn.HeaderText = "order_no"
        Me.OrdernoDataGridViewTextBoxColumn.Name = "OrdernoDataGridViewTextBoxColumn"
        '
        'SfordernoDataGridViewTextBoxColumn
        '
        Me.SfordernoDataGridViewTextBoxColumn.DataPropertyName = "sf_order_no"
        Me.SfordernoDataGridViewTextBoxColumn.HeaderText = "sf_order_no"
        Me.SfordernoDataGridViewTextBoxColumn.Name = "SfordernoDataGridViewTextBoxColumn"
        '
        'SalesordernoDataGridViewTextBoxColumn
        '
        Me.SalesordernoDataGridViewTextBoxColumn.DataPropertyName = "sales_order_no"
        Me.SalesordernoDataGridViewTextBoxColumn.HeaderText = "sales_order_no"
        Me.SalesordernoDataGridViewTextBoxColumn.Name = "SalesordernoDataGridViewTextBoxColumn"
        '
        'ShukkadateDataGridViewTextBoxColumn
        '
        Me.ShukkadateDataGridViewTextBoxColumn.DataPropertyName = "shukka_date"
        Me.ShukkadateDataGridViewTextBoxColumn.HeaderText = "shukka_date"
        Me.ShukkadateDataGridViewTextBoxColumn.Name = "ShukkadateDataGridViewTextBoxColumn"
        '
        'OrderqtyDataGridViewTextBoxColumn
        '
        Me.OrderqtyDataGridViewTextBoxColumn.DataPropertyName = "order_qty"
        Me.OrderqtyDataGridViewTextBoxColumn.HeaderText = "order_qty"
        Me.OrderqtyDataGridViewTextBoxColumn.Name = "OrderqtyDataGridViewTextBoxColumn"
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
        'sunpou_shiyou
        '
        Me.sunpou_shiyou.DataPropertyName = "sunpou_shiyou"
        Me.sunpou_shiyou.HeaderText = "sunpou_shiyou"
        Me.sunpou_shiyou.Name = "sunpou_shiyou"
        '
        'BumoncodeDataGridViewTextBoxColumn
        '
        Me.BumoncodeDataGridViewTextBoxColumn.DataPropertyName = "bumon_code"
        Me.BumoncodeDataGridViewTextBoxColumn.HeaderText = "bumon_code"
        Me.BumoncodeDataGridViewTextBoxColumn.Name = "BumoncodeDataGridViewTextBoxColumn"
        '
        'OyaordernoDataGridViewTextBoxColumn
        '
        Me.OyaordernoDataGridViewTextBoxColumn.DataPropertyName = "oya_order_no"
        Me.OyaordernoDataGridViewTextBoxColumn.HeaderText = "oya_order_no"
        Me.OyaordernoDataGridViewTextBoxColumn.Name = "OyaordernoDataGridViewTextBoxColumn"
        '
        'OrderstatusDataGridViewTextBoxColumn
        '
        Me.OrderstatusDataGridViewTextBoxColumn.DataPropertyName = "order_status"
        Me.OrderstatusDataGridViewTextBoxColumn.HeaderText = "order_status"
        Me.OrderstatusDataGridViewTextBoxColumn.Name = "OrderstatusDataGridViewTextBoxColumn"
        '
        'LocationnoDataGridViewTextBoxColumn
        '
        Me.LocationnoDataGridViewTextBoxColumn.DataPropertyName = "location_no"
        Me.LocationnoDataGridViewTextBoxColumn.HeaderText = "location_no"
        Me.LocationnoDataGridViewTextBoxColumn.Name = "LocationnoDataGridViewTextBoxColumn"
        '
        'EknoDataGridViewTextBoxColumn
        '
        Me.EknoDataGridViewTextBoxColumn.DataPropertyName = "ek_no"
        Me.EknoDataGridViewTextBoxColumn.HeaderText = "ek_no"
        Me.EknoDataGridViewTextBoxColumn.Name = "EknoDataGridViewTextBoxColumn"
        '
        'FS00301DtBindingSource
        '
        Me.FS00301DtBindingSource.DataMember = "FS003_01Dt"
        Me.FS00301DtBindingSource.DataSource = Me.FS003_01Ds
        '
        'FS003_01Ds
        '
        Me.FS003_01Ds.DataSetName = "FS003_01Ds"
        Me.FS003_01Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'SearchButton
        '
        Me.SearchButton.Location = New System.Drawing.Point(28, 86)
        Me.SearchButton.Name = "SearchButton"
        Me.SearchButton.Size = New System.Drawing.Size(75, 23)
        Me.SearchButton.TabIndex = 14
        Me.SearchButton.Text = "検索"
        Me.SearchButton.UseSelectable = True
        '
        'CsvDownloadButton
        '
        Me.CsvDownloadButton.Location = New System.Drawing.Point(130, 86)
        Me.CsvDownloadButton.Name = "CsvDownloadButton"
        Me.CsvDownloadButton.Size = New System.Drawing.Size(109, 23)
        Me.CsvDownloadButton.TabIndex = 15
        Me.CsvDownloadButton.Text = "CSVダウンロード"
        Me.CsvDownloadButton.UseSelectable = True
        '
        'BumonCodeComboBox
        '
        Me.BumonCodeComboBox.FontSize = MetroFramework.MetroComboBoxSize.Small
        Me.BumonCodeComboBox.FormattingEnabled = True
        Me.BumonCodeComboBox.ItemHeight = 19
        Me.BumonCodeComboBox.Location = New System.Drawing.Point(557, 122)
        Me.BumonCodeComboBox.Name = "BumonCodeComboBox"
        Me.BumonCodeComboBox.Size = New System.Drawing.Size(100, 25)
        Me.BumonCodeComboBox.TabIndex = 10
        Me.BumonCodeComboBox.UseSelectable = True
        '
        'LineColorComboBox
        '
        Me.LineColorComboBox.FontSize = MetroFramework.MetroComboBoxSize.Small
        Me.LineColorComboBox.FormattingEnabled = True
        Me.LineColorComboBox.ItemHeight = 19
        Me.LineColorComboBox.Location = New System.Drawing.Point(557, 226)
        Me.LineColorComboBox.Name = "LineColorComboBox"
        Me.LineColorComboBox.Size = New System.Drawing.Size(184, 25)
        Me.LineColorComboBox.TabIndex = 13
        Me.LineColorComboBox.UseSelectable = True
        '
        'ShukkaDateTimePicker
        '
        Me.ShukkaDateTimePicker.CustomFormat = ""
        Me.ShukkaDateTimePicker.FontSize = MetroFramework.MetroDateTimeSize.Small
        Me.ShukkaDateTimePicker.Location = New System.Drawing.Point(105, 191)
        Me.ShukkaDateTimePicker.MinimumSize = New System.Drawing.Size(0, 25)
        Me.ShukkaDateTimePicker.Name = "ShukkaDateTimePicker"
        Me.ShukkaDateTimePicker.Size = New System.Drawing.Size(124, 25)
        Me.ShukkaDateTimePicker.TabIndex = 4
        '
        'ShukkaDateCheckBox
        '
        Me.ShukkaDateCheckBox.AutoSize = True
        Me.ShukkaDateCheckBox.Location = New System.Drawing.Point(84, 194)
        Me.ShukkaDateCheckBox.MinimumSize = New System.Drawing.Size(16, 16)
        Me.ShukkaDateCheckBox.Name = "ShukkaDateCheckBox"
        Me.ShukkaDateCheckBox.Size = New System.Drawing.Size(16, 16)
        Me.ShukkaDateCheckBox.TabIndex = 3
        Me.ShukkaDateCheckBox.UseSelectable = True
        '
        'ClearButton
        '
        Me.ClearButton.Location = New System.Drawing.Point(258, 86)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(75, 23)
        Me.ClearButton.TabIndex = 16
        Me.ClearButton.Text = "クリア"
        Me.ClearButton.UseSelectable = True
        '
        'RecordCountLabel
        '
        Me.RecordCountLabel.AutoSize = True
        Me.RecordCountLabel.Location = New System.Drawing.Point(25, 254)
        Me.RecordCountLabel.Name = "RecordCountLabel"
        Me.RecordCountLabel.Size = New System.Drawing.Size(37, 19)
        Me.RecordCountLabel.TabIndex = 44
        Me.RecordCountLabel.Text = "件数"
        '
        'FS003_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.RecordCountLabel)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.ShukkaDateCheckBox)
        Me.Controls.Add(Me.ShukkaDateTimePicker)
        Me.Controls.Add(Me.LineColorComboBox)
        Me.Controls.Add(Me.BumonCodeComboBox)
        Me.Controls.Add(Me.CsvDownloadButton)
        Me.Controls.Add(Me.SearchButton)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.EkNoTextBox)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.OyaOrderNoTextBox)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.OrderStatusTextBox)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.LocationNoTextBox)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.ItemNameTextBox)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.ItemNoTextBox)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.SalesOrderNoTextBox)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.TyuumonNoTextBox)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.OrderNoTextBox)
        Me.Controls.Add(Me.Label1)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS003_01Form"
        Me.Controls.SetChildIndex(Me.KouteiIdLabel, 0)
        Me.Controls.SetChildIndex(Me.AuthorityCodeLabel, 0)
        Me.Controls.SetChildIndex(Me.ListPrinterNameLabel, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel1, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel2, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel3, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel4, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel5, 0)
        Me.Controls.SetChildIndex(Me.MessageLabel, 0)
        Me.Controls.SetChildIndex(Me.MenuButton, 0)
        Me.Controls.SetChildIndex(Me.TerminalIdLabel, 0)
        Me.Controls.SetChildIndex(Me.WindowName, 0)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.OrderNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.TyuumonNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.Label4, 0)
        Me.Controls.SetChildIndex(Me.SalesOrderNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label5, 0)
        Me.Controls.SetChildIndex(Me.ItemNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label6, 0)
        Me.Controls.SetChildIndex(Me.ItemNameTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label7, 0)
        Me.Controls.SetChildIndex(Me.LocationNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label8, 0)
        Me.Controls.SetChildIndex(Me.OrderStatusTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label9, 0)
        Me.Controls.SetChildIndex(Me.Label10, 0)
        Me.Controls.SetChildIndex(Me.OyaOrderNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label11, 0)
        Me.Controls.SetChildIndex(Me.EkNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.Label12, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        Me.Controls.SetChildIndex(Me.SearchButton, 0)
        Me.Controls.SetChildIndex(Me.CsvDownloadButton, 0)
        Me.Controls.SetChildIndex(Me.BumonCodeComboBox, 0)
        Me.Controls.SetChildIndex(Me.LineColorComboBox, 0)
        Me.Controls.SetChildIndex(Me.ShukkaDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.ShukkaDateCheckBox, 0)
        Me.Controls.SetChildIndex(Me.ClearButton, 0)
        Me.Controls.SetChildIndex(Me.RecordCountLabel, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS00301DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS003_01Ds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OrderNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents TyuumonNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents SalesOrderNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label4 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ItemNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label5 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ItemNameTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label6 As MetroFramework.Controls.MetroLabel
    Friend WithEvents LocationNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label7 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OrderStatusTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label8 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label9 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OyaOrderNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label10 As MetroFramework.Controls.MetroLabel
    Friend WithEvents EkNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents Label11 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label12 As MetroFramework.Controls.MetroLabel
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents CsvDownloadButton As MetroFramework.Controls.MetroButton
    Friend WithEvents FS00301DtBindingSource As BindingSource
    Friend WithEvents FS003_01Ds As FS003_01Ds
    Friend WithEvents BumonCodeComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents LineColorComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents OrdernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SfordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SalesordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkadateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrderqtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ItemnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ItemnameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents sunpou_shiyou As DataGridViewTextBoxColumn
    Friend WithEvents BumoncodeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OyaordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrderstatusDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LocationnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents EknoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkaDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents ShukkaDateCheckBox As MetroFramework.Controls.MetroCheckBox
    Friend WithEvents ClearButton As MetroFramework.Controls.MetroButton
    Friend WithEvents RecordCountLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents SearchButton As MetroFramework.Controls.MetroButton
    'Friend WithEvents Label1 As Label
    'Friend WithEvents OrderNoTextBox As TextBox
    'Friend WithEvents TyuumonNoTextBox As TextBox
    'Friend WithEvents Label2 As Label
    'Friend WithEvents Label3 As Label
    'Friend WithEvents SalesOrderNoTextBox As TextBox
    'Friend WithEvents Label4 As Label
    'Friend WithEvents ItemNoTextBox As TextBox
    'Friend WithEvents Label5 As Label
    'Friend WithEvents ItemNameTextBox As TextBox
    'Friend WithEvents Label6 As Label
    'Friend WithEvents LocationNoTextBox As TextBox
    'Friend WithEvents Label7 As Label
    'Friend WithEvents OrderStatusTextBox As TextBox
    'Friend WithEvents Label8 As Label
    'Friend WithEvents Label9 As Label
    'Friend WithEvents OyaOrderNoTextBox As TextBox
    'Friend WithEvents Label10 As Label
    'Friend WithEvents EkNoTextBox As TextBox
    'Friend WithEvents Label11 As Label
    'Friend WithEvents Label12 As Label
    'Friend WithEvents DataGridView1 As DataGridView
    'Friend WithEvents SearchButton As Button
    'Friend WithEvents CsvDownloadButton As Button
    'Friend WithEvents FS00301DtBindingSource As BindingSource
    'Friend WithEvents FS003_01Ds As FS003_01Ds
    'Friend WithEvents BumonCodeComboBox As ComboBox
    'Friend WithEvents LineColorComboBox As ComboBox
    'Friend WithEvents OrdernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents SfordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents SalesordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents ShukkadateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents OrderqtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents ItemnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents ItemnameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents sunpou_shiyou As DataGridViewTextBoxColumn
    'Friend WithEvents BumoncodeDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents OyaordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents OrderstatusDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents LocationnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents EknoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    'Friend WithEvents ShukkaDateTimePicker As DateTimePicker
    'Friend WithEvents ShukkaDateCheckBox As CheckBox
    'Friend WithEvents ClearButton As Button
    'Friend WithEvents RecordCountLabel As Label
End Class
