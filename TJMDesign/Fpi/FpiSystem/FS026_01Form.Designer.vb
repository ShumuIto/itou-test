<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS026_01Form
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
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.JokyoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SalesordernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TenponameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SfordernoDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.NameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShukkaweekDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ShukkadateDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrdersubjectDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.LinecolornameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FS02601DtBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS026_01Ds = New TJMDesign.Fpi.FpiSystem.FS026_01Ds()
        Me.Label4 = New MetroFramework.Controls.MetroLabel()
        Me.ShiiresakiComboBox = New System.Windows.Forms.ComboBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS02601DtBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS026_01Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        Me.MenuButton.TabIndex = 1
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
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.JokyoDataGridViewTextBoxColumn, Me.SalesordernoDataGridViewTextBoxColumn, Me.TenponameDataGridViewTextBoxColumn, Me.SfordernoDataGridViewTextBoxColumn, Me.NameDataGridViewTextBoxColumn, Me.ShukkaweekDataGridViewTextBoxColumn, Me.ShukkadateDataGridViewTextBoxColumn, Me.OrdersubjectDataGridViewTextBoxColumn, Me.LinecolornameDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.FS02601DtBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightCyan
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(10, 124)
        Me.DataGridView1.MultiSelect = False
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
        Me.DataGridView1.RowTemplate.Height = 25
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(1278, 507)
        Me.DataGridView1.TabIndex = 1039
        Me.DataGridView1.TabStop = False
        '
        'JokyoDataGridViewTextBoxColumn
        '
        Me.JokyoDataGridViewTextBoxColumn.DataPropertyName = "jokyo"
        Me.JokyoDataGridViewTextBoxColumn.HeaderText = "jokyo"
        Me.JokyoDataGridViewTextBoxColumn.Name = "JokyoDataGridViewTextBoxColumn"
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
        'SfordernoDataGridViewTextBoxColumn
        '
        Me.SfordernoDataGridViewTextBoxColumn.DataPropertyName = "sf_order_no"
        Me.SfordernoDataGridViewTextBoxColumn.HeaderText = "sf_order_no"
        Me.SfordernoDataGridViewTextBoxColumn.Name = "SfordernoDataGridViewTextBoxColumn"
        '
        'NameDataGridViewTextBoxColumn
        '
        Me.NameDataGridViewTextBoxColumn.DataPropertyName = "name"
        Me.NameDataGridViewTextBoxColumn.HeaderText = "name"
        Me.NameDataGridViewTextBoxColumn.Name = "NameDataGridViewTextBoxColumn"
        '
        'ShukkaweekDataGridViewTextBoxColumn
        '
        Me.ShukkaweekDataGridViewTextBoxColumn.DataPropertyName = "shukka_week"
        Me.ShukkaweekDataGridViewTextBoxColumn.HeaderText = "shukka_week"
        Me.ShukkaweekDataGridViewTextBoxColumn.Name = "ShukkaweekDataGridViewTextBoxColumn"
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
        'LinecolornameDataGridViewTextBoxColumn
        '
        Me.LinecolornameDataGridViewTextBoxColumn.DataPropertyName = "line_color_name"
        Me.LinecolornameDataGridViewTextBoxColumn.HeaderText = "line_color_name"
        Me.LinecolornameDataGridViewTextBoxColumn.Name = "LinecolornameDataGridViewTextBoxColumn"
        '
        'FS02601DtBindingSource
        '
        Me.FS02601DtBindingSource.DataMember = "FS026_01Dt"
        Me.FS02601DtBindingSource.DataSource = Me.FS026_01Ds
        '
        'FS026_01Ds
        '
        Me.FS026_01Ds.DataSetName = "FS026_01Ds"
        Me.FS026_01Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(31, 87)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(51, 19)
        Me.Label4.TabIndex = 1038
        Me.Label4.Text = "仕入先"
        '
        'ShiiresakiComboBox
        '
        Me.ShiiresakiComboBox.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.ShiiresakiComboBox.FormattingEnabled = True
        Me.ShiiresakiComboBox.Location = New System.Drawing.Point(111, 85)
        Me.ShiiresakiComboBox.Name = "ShiiresakiComboBox"
        Me.ShiiresakiComboBox.Size = New System.Drawing.Size(228, 24)
        Me.ShiiresakiComboBox.TabIndex = 1040
        '
        'FS026_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.ShiiresakiComboBox)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label4)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS026_01Form"
        Me.Controls.SetChildIndex(Me.Label4, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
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
        Me.Controls.SetChildIndex(Me.ShiiresakiComboBox, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS02601DtBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS026_01Ds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents Label4 As MetroFramework.Controls.MetroLabel
    Friend WithEvents FS026_01Ds As FS026_01Ds
    Friend WithEvents FS02601DtBindingSource As BindingSource
    Friend WithEvents JokyoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SalesordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents TenponameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents SfordernoDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents NameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkaweekDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShukkadateDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents OrdersubjectDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents LinecolornameDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ShiiresakiComboBox As ComboBox
    Friend WithEvents Timer1 As Timer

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
