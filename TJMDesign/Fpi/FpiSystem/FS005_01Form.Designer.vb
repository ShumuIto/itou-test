<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS005_01Form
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
        Me.Label1 = New MetroFramework.Controls.MetroLabel()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.seisanDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.SeisanCycleComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.PrintButton = New MetroFramework.Controls.MetroButton()
        Me.UpdateButton = New MetroFramework.Controls.MetroButton()
        Me.DataGridView1 = New MetroFramework.Controls.MetroGrid()
        Me.HozonButton = New MetroFramework.Controls.MetroButton()
        Me.FS00501DsBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.FS005_01Ds = New TJMDesign.Fpi.FpiSystem.FS005_01Ds()
        Me.PicListIDDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PicListValueDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PicListBumonCode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.C1countDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.C2countDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.C3countDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.taishou = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PicListBumonCodeAsm = New System.Windows.Forms.DataGridViewTextBoxColumn()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS00501DsBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FS005_01Ds, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'LabelPrinterNameLabel2
        '
        Me.LabelPrinterNameLabel2.Location = New System.Drawing.Point(614, 37)
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(28, 83)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 19)
        Me.Label1.TabIndex = 1008
        Me.Label1.Text = "入力"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(26, 109)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 19)
        Me.Label2.TabIndex = 1009
        Me.Label2.Text = "生産日"
        '
        'seisanDateTimePicker
        '
        Me.seisanDateTimePicker.Location = New System.Drawing.Point(98, 104)
        Me.seisanDateTimePicker.MinimumSize = New System.Drawing.Size(0, 29)
        Me.seisanDateTimePicker.Name = "seisanDateTimePicker"
        Me.seisanDateTimePicker.Size = New System.Drawing.Size(128, 29)
        Me.seisanDateTimePicker.TabIndex = 1010
        '
        'SeisanCycleComboBox
        '
        Me.SeisanCycleComboBox.FormattingEnabled = True
        Me.SeisanCycleComboBox.ItemHeight = 23
        Me.SeisanCycleComboBox.Location = New System.Drawing.Point(260, 103)
        Me.SeisanCycleComboBox.Name = "SeisanCycleComboBox"
        Me.SeisanCycleComboBox.Size = New System.Drawing.Size(121, 29)
        Me.SeisanCycleComboBox.TabIndex = 1011
        Me.SeisanCycleComboBox.UseSelectable = True
        '
        'PrintButton
        '
        Me.PrintButton.Location = New System.Drawing.Point(467, 149)
        Me.PrintButton.Name = "PrintButton"
        Me.PrintButton.Size = New System.Drawing.Size(75, 23)
        Me.PrintButton.TabIndex = 1014
        Me.PrintButton.Text = "印刷"
        Me.PrintButton.UseSelectable = True
        '
        'UpdateButton
        '
        Me.UpdateButton.Location = New System.Drawing.Point(23, 149)
        Me.UpdateButton.Name = "UpdateButton"
        Me.UpdateButton.Size = New System.Drawing.Size(121, 23)
        Me.UpdateButton.TabIndex = 1015
        Me.UpdateButton.Text = "最新の情報に更新"
        Me.UpdateButton.UseSelectable = True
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
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(136, Byte), Integer))
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.PicListIDDataGridViewTextBoxColumn, Me.PicListValueDataGridViewTextBoxColumn, Me.PicListBumonCode, Me.C1countDataGridViewTextBoxColumn, Me.C2countDataGridViewTextBoxColumn, Me.C3countDataGridViewTextBoxColumn, Me.taishou, Me.PicListBumonCodeAsm})
        Me.DataGridView1.DataSource = Me.FS00501DsBindingSource
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.PaleTurquoise
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DataGridView1.DefaultCellStyle = DataGridViewCellStyle2
        Me.DataGridView1.EnableHeadersVisualStyles = False
        Me.DataGridView1.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel)
        Me.DataGridView1.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.DataGridView1.Location = New System.Drawing.Point(23, 186)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(219, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(198, Byte), Integer), CType(CType(247, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DataGridView1.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.DataGridView1.RowHeadersWidth = 60
        Me.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing
        Me.DataGridView1.RowTemplate.Height = 38
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(1017, 437)
        Me.DataGridView1.TabIndex = 1084
        '
        'HozonButton
        '
        Me.HozonButton.Location = New System.Drawing.Point(561, 149)
        Me.HozonButton.Name = "HozonButton"
        Me.HozonButton.Size = New System.Drawing.Size(110, 23)
        Me.HozonButton.TabIndex = 1085
        Me.HozonButton.Text = "帳票保存フォルダ"
        Me.HozonButton.UseSelectable = True
        '
        'FS00501DsBindingSource
        '
        Me.FS00501DsBindingSource.DataMember = "FS005_01Dt"
        Me.FS00501DsBindingSource.DataSource = Me.FS005_01Ds
        '
        'FS005_01Ds
        '
        Me.FS005_01Ds.DataSetName = "FS005_01Ds"
        Me.FS005_01Ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'PicListIDDataGridViewTextBoxColumn
        '
        Me.PicListIDDataGridViewTextBoxColumn.DataPropertyName = "PicListID"
        Me.PicListIDDataGridViewTextBoxColumn.HeaderText = "PicListID"
        Me.PicListIDDataGridViewTextBoxColumn.Name = "PicListIDDataGridViewTextBoxColumn"
        Me.PicListIDDataGridViewTextBoxColumn.Visible = False
        '
        'PicListValueDataGridViewTextBoxColumn
        '
        Me.PicListValueDataGridViewTextBoxColumn.DataPropertyName = "PicListValue"
        Me.PicListValueDataGridViewTextBoxColumn.HeaderText = "PicListValue"
        Me.PicListValueDataGridViewTextBoxColumn.Name = "PicListValueDataGridViewTextBoxColumn"
        '
        'PicListBumonCode
        '
        Me.PicListBumonCode.DataPropertyName = "PicListBumonCode"
        Me.PicListBumonCode.HeaderText = "PicListBumonCode"
        Me.PicListBumonCode.Name = "PicListBumonCode"
        Me.PicListBumonCode.Visible = False
        '
        'C1countDataGridViewTextBoxColumn
        '
        Me.C1countDataGridViewTextBoxColumn.DataPropertyName = "C1count"
        Me.C1countDataGridViewTextBoxColumn.HeaderText = "C1count"
        Me.C1countDataGridViewTextBoxColumn.Name = "C1countDataGridViewTextBoxColumn"
        '
        'C2countDataGridViewTextBoxColumn
        '
        Me.C2countDataGridViewTextBoxColumn.DataPropertyName = "C2count"
        Me.C2countDataGridViewTextBoxColumn.HeaderText = "C2count"
        Me.C2countDataGridViewTextBoxColumn.Name = "C2countDataGridViewTextBoxColumn"
        '
        'C3countDataGridViewTextBoxColumn
        '
        Me.C3countDataGridViewTextBoxColumn.DataPropertyName = "C3count"
        Me.C3countDataGridViewTextBoxColumn.HeaderText = "C3count"
        Me.C3countDataGridViewTextBoxColumn.Name = "C3countDataGridViewTextBoxColumn"
        '
        'taishou
        '
        Me.taishou.DataPropertyName = "taishou"
        Me.taishou.HeaderText = "taishou"
        Me.taishou.Name = "taishou"
        Me.taishou.Visible = False
        '
        'PicListBumonCodeAsm
        '
        Me.PicListBumonCodeAsm.DataPropertyName = "PicListBumonCodeAsm"
        Me.PicListBumonCodeAsm.HeaderText = "PicListBumonCodeAsm"
        Me.PicListBumonCodeAsm.Name = "PicListBumonCodeAsm"
        Me.PicListBumonCodeAsm.Visible = False
        '
        'FS005_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.HozonButton)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.UpdateButton)
        Me.Controls.Add(Me.PrintButton)
        Me.Controls.Add(Me.SeisanCycleComboBox)
        Me.Controls.Add(Me.seisanDateTimePicker)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS005_01Form"
        Me.Controls.SetChildIndex(Me.MessageLabel, 0)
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
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.seisanDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.SeisanCycleComboBox, 0)
        Me.Controls.SetChildIndex(Me.PrintButton, 0)
        Me.Controls.SetChildIndex(Me.UpdateButton, 0)
        Me.Controls.SetChildIndex(Me.DataGridView1, 0)
        Me.Controls.SetChildIndex(Me.HozonButton, 0)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS00501DsBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FS005_01Ds, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents seisanDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents SeisanCycleComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents PrintButton As MetroFramework.Controls.MetroButton
    Friend WithEvents UpdateButton As MetroFramework.Controls.MetroButton
    Friend WithEvents FS00501DsBindingSource As BindingSource
    Friend WithEvents FS005_01Ds As FS005_01Ds
    Friend WithEvents DataGridView1 As MetroFramework.Controls.MetroGrid
    Friend WithEvents HozonButton As MetroFramework.Controls.MetroButton
    Friend WithEvents PicListIDDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PicListValueDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents PicListBumonCode As DataGridViewTextBoxColumn
    Friend WithEvents C1countDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents C2countDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents C3countDataGridViewTextBoxColumn As DataGridViewTextBoxColumn
    Friend WithEvents taishou As DataGridViewTextBoxColumn
    Friend WithEvents PicListBumonCodeAsm As DataGridViewTextBoxColumn
    'Friend WithEvents Label1 As Label
    'Friend WithEvents Label2 As Label
    'Friend WithEvents seisanDateTimePicker As DateTimePicker
    'Friend WithEvents SeisanCycleComboBox As ComboBox
    'Friend WithEvents Label3 As Label
    'Friend WithEvents PicList1ComboBox As ComboBox
    'Friend WithEvents PrintButton As Button
    'Friend WithEvents UpdateButton As Button
    'Friend WithEvents Label4 As Label
    'Friend WithEvents C1Label As Label
    'Friend WithEvents Label6 As Label
    'Friend WithEvents C2Label As Label
    'Friend WithEvents Label8 As Label
    'Friend WithEvents C3Label As Label
End Class
