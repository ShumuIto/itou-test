<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS035_01Form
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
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
        Me.HaishaNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.ShukkadateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShukkasakinameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.KoguchisuDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FS03501DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS035_01Ds = New TJMDesign.Fpi.FpiSystem.FS035_01Ds()
        Me.HaishaNoTextBoxPre = New System.Windows.Forms.TextBox()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS03501DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS035_01Ds, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.Label2.Size = New System.Drawing.Size(55, 19)
        Me.Label2.TabIndex = 1005
        Me.Label2.Text = "配車No"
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
        'HaishaNoTextBox
        '
        '
        '
        '
        Me.HaishaNoTextBox.CustomButton.Image = Nothing
        Me.HaishaNoTextBox.CustomButton.Location = New System.Drawing.Point(89, 2)
        Me.HaishaNoTextBox.CustomButton.Name = ""
        Me.HaishaNoTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.HaishaNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.HaishaNoTextBox.CustomButton.TabIndex = 1
        Me.HaishaNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.HaishaNoTextBox.CustomButton.UseSelectable = True
        Me.HaishaNoTextBox.CustomButton.Visible = False
        Me.HaishaNoTextBox.Lines = New String(-1) {}
        Me.HaishaNoTextBox.Location = New System.Drawing.Point(533, 148)
        Me.HaishaNoTextBox.MaxLength = 32767
        Me.HaishaNoTextBox.Name = "HaishaNoTextBox"
        Me.HaishaNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.HaishaNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.HaishaNoTextBox.SelectedText = ""
        Me.HaishaNoTextBox.SelectionLength = 0
        Me.HaishaNoTextBox.SelectionStart = 0
        Me.HaishaNoTextBox.ShortcutsEnabled = True
        Me.HaishaNoTextBox.Size = New System.Drawing.Size(107, 20)
        Me.HaishaNoTextBox.TabIndex = 1020
        Me.HaishaNoTextBox.UseSelectable = True
        Me.HaishaNoTextBox.Visible = False
        Me.HaishaNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.HaishaNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ShukkadateDataGridViewTextBoxColumn, Me.ShukkasakinameDataGridViewTextBoxColumn, Me.KoguchisuDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS03501DtBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(28, 186)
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
        Me.DataGridView1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(978, 445)
        Me.DataGridView1.TabIndex = 1024
        '
        'ShukkadateDataGridViewTextBoxColumn
        '
        Me.ShukkadateDataGridViewTextBoxColumn.DataPropertyName = "shukka_date"
        Me.ShukkadateDataGridViewTextBoxColumn.HeaderText = "shukka_date"
        Me.ShukkadateDataGridViewTextBoxColumn.Name = "ShukkadateDataGridViewTextBoxColumn"
        Me.ShukkadateDataGridViewTextBoxColumn.Width = 180
        '
        'ShukkasakinameDataGridViewTextBoxColumn
        '
        Me.ShukkasakinameDataGridViewTextBoxColumn.DataPropertyName = "shukkasaki_name"
        Me.ShukkasakinameDataGridViewTextBoxColumn.HeaderText = "shukkasaki_name"
        Me.ShukkasakinameDataGridViewTextBoxColumn.Name = "ShukkasakinameDataGridViewTextBoxColumn"
        Me.ShukkasakinameDataGridViewTextBoxColumn.Width = 300
        '
        'KoguchisuDataGridViewTextBoxColumn
        '
        Me.KoguchisuDataGridViewTextBoxColumn.DataPropertyName = "koguchi_su"
        Me.KoguchisuDataGridViewTextBoxColumn.HeaderText = "koguchi_su"
        Me.KoguchisuDataGridViewTextBoxColumn.Name = "KoguchisuDataGridViewTextBoxColumn"
        '
        'FS03501DtBindingSource
        '
        Me.FS03501DtBindingSource.DataMember = "FS035_01Dt"
        Me.FS03501DtBindingSource.DataSource = Me.FS035_01Ds
        '
        'FS035_01Ds
        '
        Me.FS035_01Ds.DataSetName = "FS035_01Ds"
        Me.FS035_01Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'HaishaNoTextBoxPre
        '
        Me.HaishaNoTextBoxPre.Font = New System.Drawing.Font("MS UI Gothic", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.HaishaNoTextBoxPre.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.HaishaNoTextBoxPre.Location = New System.Drawing.Point(29, 145)
        Me.HaishaNoTextBoxPre.Name = "HaishaNoTextBoxPre"
        Me.HaishaNoTextBoxPre.Size = New System.Drawing.Size(116, 26)
        Me.HaishaNoTextBoxPre.TabIndex = 1025
        '
        'FS035_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.HaishaNoTextBoxPre)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.HaishaNoTextBox)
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
        Me.Controls.Add(Me.Label2)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FS035_01Form"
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
        Me.Controls.SetChildIndex(Me.HaishaNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        Me.Controls.SetChildIndex(Me.HaishaNoTextBoxPre, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS03501DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS035_01Ds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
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
    Friend WithEvents HaishaNoTextBox As MetroFramework.Controls.MetroTextBox
    'Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents FS03501DtBindingSource As BindingSource
    Friend WithEvents FS035_01Ds As FS035_01Ds
    Friend WithEvents HaishaNoTextBoxPre As TextBox
    Friend WithEvents OrdernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ItemnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ItemnameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SunpoushiyouDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrderqtyDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrderstatusDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LocationnoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkadateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkasakinameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents KoguchisuDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
