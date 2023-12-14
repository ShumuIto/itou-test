<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS020_01Form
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.OrderNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.filename = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.OrderNoTextBoxPre = New System.Windows.Forms.TextBox()
        Me.CloseButton = New MetroFramework.Controls.MetroButton()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.MessageLabel.Location = New System.Drawing.Point(3, 641)
        Me.MessageLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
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
        Me.OrderNoTextBox.TabIndex = 1
        Me.OrderNoTextBox.UseSelectable = True
        Me.OrderNoTextBox.Visible = False
        Me.OrderNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.OrderNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToResizeRows = False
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
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.filename})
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
        Me.DataGridView1.Location = New System.Drawing.Point(29, 190)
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
        Me.DataGridView1.TabIndex = 3
        '
        'filename
        '
        Me.filename.HeaderText = "ファイル名"
        Me.filename.Name = "filename"
        Me.filename.Width = 800
        '
        'OrderNoTextBoxPre
        '
        Me.OrderNoTextBoxPre.Font = New System.Drawing.Font("MS UI Gothic", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.OrderNoTextBoxPre.Location = New System.Drawing.Point(29, 145)
        Me.OrderNoTextBoxPre.Name = "OrderNoTextBoxPre"
        Me.OrderNoTextBoxPre.Size = New System.Drawing.Size(116, 26)
        Me.OrderNoTextBoxPre.TabIndex = 2
        '
        'CloseButton
        '
        Me.CloseButton.Location = New System.Drawing.Point(902, 107)
        Me.CloseButton.Name = "CloseButton"
        Me.CloseButton.Size = New System.Drawing.Size(105, 23)
        Me.CloseButton.TabIndex = 4
        Me.CloseButton.Text = "閉じる"
        Me.CloseButton.UseSelectable = True
        '
        'FS020_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.CloseButton)
        Me.Controls.Add(Me.OrderNoTextBoxPre)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.OrderNoTextBox)
        Me.Controls.Add(Me.Label2)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FS020_01Form"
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
        Me.Controls.SetChildIndex(Me.OrderNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        Me.Controls.SetChildIndex(Me.OrderNoTextBoxPre, 0)
        Me.Controls.SetChildIndex(Me.CloseButton, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OrderNoTextBox As MetroFramework.Controls.MetroTextBox
    'Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents OrderNoTextBoxPre As TextBox
    Friend WithEvents filename As DataGridViewTextBoxColumn
    Friend WithEvents CloseButton As MetroFramework.Controls.MetroButton
End Class
