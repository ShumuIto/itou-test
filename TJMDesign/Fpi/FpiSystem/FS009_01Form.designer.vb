<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS009_01Form
    Inherits TJMDesign.Fpi.FpiBase.MainBaseForm

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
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
        Me.OutputComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.PrintButton = New MetroFramework.Controls.MetroButton()
        Me.Label3 = New MetroFramework.Controls.MetroLabel()
        Me.DeliveryComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.InputNumberType = New MetroFramework.Controls.MetroLabel()
        Me.NumberDataGrid = New MetroFramework.Controls.MetroGrid()
        Me.NumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.InputNumberBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS009_01Ds = New TJMDesign.Fpi.FpiSystem.FS009_01Ds()
        Me.ClearButton = New MetroFramework.Controls.MetroButton()
        Me.MessageTextBox = New System.Windows.Forms.TextBox()
        Me.rePrintCheckBox = New MetroFramework.Controls.MetroCheckBox()
        CType(Me.NumberDataGrid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.InputNumberBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS009_01Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(35, 76)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 19)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "出力対象"
        '
        'OutputComboBox
        '
        Me.OutputComboBox.FormattingEnabled = True
        Me.OutputComboBox.ItemHeight = 23
        Me.OutputComboBox.Location = New System.Drawing.Point(38, 98)
        Me.OutputComboBox.Name = "OutputComboBox"
        Me.OutputComboBox.Size = New System.Drawing.Size(204, 29)
        Me.OutputComboBox.TabIndex = 1
        Me.OutputComboBox.UseSelectable = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(267, 76)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 19)
        Me.Label2.TabIndex = 11
        Me.Label2.Text = "配達先"
        '
        'PrintButton
        '
        Me.PrintButton.Location = New System.Drawing.Point(38, 142)
        Me.PrintButton.Name = "PrintButton"
        Me.PrintButton.Size = New System.Drawing.Size(75, 23)
        Me.PrintButton.TabIndex = 4
        Me.PrintButton.Text = "印刷"
        Me.PrintButton.UseSelectable = True
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(38, 168)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(135, 19)
        Me.Label3.TabIndex = 26
        Me.Label3.Text = "入力"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'DeliveryComboBox
        '
        Me.DeliveryComboBox.FormattingEnabled = True
        Me.DeliveryComboBox.ItemHeight = 23
        Me.DeliveryComboBox.Location = New System.Drawing.Point(270, 98)
        Me.DeliveryComboBox.Name = "DeliveryComboBox"
        Me.DeliveryComboBox.Size = New System.Drawing.Size(204, 29)
        Me.DeliveryComboBox.TabIndex = 2
        Me.DeliveryComboBox.UseSelectable = True
        '
        'InputNumberType
        '
        Me.InputNumberType.AutoSize = True
        Me.InputNumberType.Location = New System.Drawing.Point(93, 168)
        Me.InputNumberType.Name = "InputNumberType"
        Me.InputNumberType.Size = New System.Drawing.Size(51, 19)
        Me.InputNumberType.TabIndex = 28
        Me.InputNumberType.Text = "※〇〇"
        '
        'NumberDataGrid
        '
        Me.NumberDataGrid.AllowUserToResizeRows = False
        Me.NumberDataGrid.AutoGenerateColumns = False
        Me.NumberDataGrid.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.NumberDataGrid.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.NumberDataGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None
        Me.NumberDataGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.NumberDataGrid.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.NumberDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.NumberDataGrid.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.NumberDataGridViewTextBoxColumn})
        Me.NumberDataGrid.DataSource = Me.InputNumberBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.NumberDataGrid.DefaultCellStyle = DataGridViewCellStyle2
        Me.NumberDataGrid.EnableHeadersVisualStyles = False
        Me.NumberDataGrid.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.NumberDataGrid.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.NumberDataGrid.Location = New System.Drawing.Point(38, 190)
        Me.NumberDataGrid.Name = "NumberDataGrid"
        Me.NumberDataGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.NumberDataGrid.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.NumberDataGrid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.NumberDataGrid.RowTemplate.Height = 21
        Me.NumberDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.NumberDataGrid.Size = New System.Drawing.Size(193, 445)
        Me.NumberDataGrid.TabIndex = 3
        '
        'NumberDataGridViewTextBoxColumn
        '
        Me.NumberDataGridViewTextBoxColumn.DataPropertyName = "Number"
        Me.NumberDataGridViewTextBoxColumn.HeaderText = ""
        Me.NumberDataGridViewTextBoxColumn.Name = "NumberDataGridViewTextBoxColumn"
        Me.NumberDataGridViewTextBoxColumn.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        '
        'InputNumberBindingSource
        '
        Me.InputNumberBindingSource.DataMember = "InputNumber"
        Me.InputNumberBindingSource.DataSource = Me.FS009_01Ds
        '
        'FS009_01Ds
        '
        Me.FS009_01Ds.DataSetName = "FS009_01Ds"
        Me.FS009_01Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'ClearButton
        '
        Me.ClearButton.Location = New System.Drawing.Point(270, 456)
        Me.ClearButton.Name = "ClearButton"
        Me.ClearButton.Size = New System.Drawing.Size(75, 23)
        Me.ClearButton.TabIndex = 5
        Me.ClearButton.Text = "クリア"
        Me.ClearButton.UseSelectable = True
        Me.ClearButton.Visible = False
        '
        'MessageTextBox
        '
        Me.MessageTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.MessageTextBox.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MessageTextBox.Location = New System.Drawing.Point(27, 654)
        Me.MessageTextBox.Name = "MessageTextBox"
        Me.MessageTextBox.Size = New System.Drawing.Size(930, 16)
        Me.MessageTextBox.TabIndex = 1011
        '
        'rePrintCheckBox
        '
        Me.rePrintCheckBox.AutoSize = True
        Me.rePrintCheckBox.Location = New System.Drawing.Point(270, 150)
        Me.rePrintCheckBox.Name = "rePrintCheckBox"
        Me.rePrintCheckBox.Size = New System.Drawing.Size(62, 15)
        Me.rePrintCheckBox.TabIndex = 1026
        Me.rePrintCheckBox.Text = "再印刷"
        Me.rePrintCheckBox.UseSelectable = True
        '
        'FS009_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.rePrintCheckBox)
        Me.Controls.Add(Me.MessageTextBox)
        Me.Controls.Add(Me.NumberDataGrid)
        Me.Controls.Add(Me.InputNumberType)
        Me.Controls.Add(Me.DeliveryComboBox)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ClearButton)
        Me.Controls.Add(Me.PrintButton)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.OutputComboBox)
        Me.Controls.Add(Me.Label1)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS009_01Form"
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.OutputComboBox, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.PrintButton, 0)
        Me.Controls.SetChildIndex(Me.ClearButton, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.DeliveryComboBox, 0)
        Me.Controls.SetChildIndex(Me.InputNumberType, 0)
        Me.Controls.SetChildIndex(Me.NumberDataGrid, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel2, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel3, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel4, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel5, 0)
        Me.Controls.SetChildIndex(Me.MessageLabel, 0)
        Me.Controls.SetChildIndex(Me.KouteiIdLabel, 0)
        Me.Controls.SetChildIndex(Me.AuthorityCodeLabel, 0)
        Me.Controls.SetChildIndex(Me.ListPrinterNameLabel, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel1, 0)
        Me.Controls.SetChildIndex(Me.MenuButton, 0)
        Me.Controls.SetChildIndex(Me.TerminalIdLabel, 0)
        Me.Controls.SetChildIndex(Me.WindowName, 0)
        Me.Controls.SetChildIndex(Me.MessageTextBox, 0)
        Me.Controls.SetChildIndex(Me.rePrintCheckBox, 0)
        CType(Me.NumberDataGrid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.InputNumberBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS009_01Ds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OutputComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents PrintButton As MetroFramework.Controls.MetroButton
    Friend WithEvents Label3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents DeliveryComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents InputNumberType As MetroFramework.Controls.MetroLabel
    Friend WithEvents NumberDataGrid As MetroFramework.Controls.MetroGrid
    Friend WithEvents InputNumberBindingSource As BindingSource
    Friend WithEvents FS009_01Ds As FS009_01Ds
    Friend WithEvents NumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents ClearButton As MetroFramework.Controls.MetroButton
    Friend WithEvents MessageTextBox As TextBox
    Friend WithEvents rePrintCheckBox As MetroFramework.Controls.MetroCheckBox
    'Friend WithEvents Label1 As Label
    'Friend WithEvents OutputComboBox As ComboBox
    'Friend WithEvents Label2 As Label
    'Friend WithEvents PrintButton As Button
    'Friend WithEvents ClearButton As Button
    'Friend WithEvents Label3 As Label
    'Friend WithEvents DeliveryComboBox As ComboBox
    'Friend WithEvents InputNumberType As Label
    'Friend WithEvents MessageTextBox As TextBox
    'Friend WithEvents NumberDataGrid As DataGridView
    'Friend WithEvents InputNumberBindingSource As BindingSource
    'Friend WithEvents FS009_01Ds As FS009_01Ds
    'Friend WithEvents NumberDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
End Class
