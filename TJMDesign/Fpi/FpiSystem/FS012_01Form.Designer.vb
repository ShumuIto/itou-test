<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS012_01Form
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
        Me.KumitateDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.MetroLabel1 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel2 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel3 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel4 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel5 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel6 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel7 = New MetroFramework.Controls.MetroLabel()
        Me.DaboKosokuSyorizumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.DaboKosokuMisyoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.DaboKosokuGokeiLabel = New MetroFramework.Controls.MetroLabel()
        Me.DaboTahinsyuSyorizumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.DaboTahinsyuMisyoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.DaboTahinsyuGokeiLabel = New MetroFramework.Controls.MetroLabel()
        Me.TokuCheckBox = New MetroFramework.Controls.MetroCheckBox()
        Me.SyoriTaisyoRadioButton1 = New MetroFramework.Controls.MetroRadioButton()
        Me.SyoriTaisyoRadioButton2 = New MetroFramework.Controls.MetroRadioButton()
        Me.ExecuteButton = New MetroFramework.Controls.MetroButton()
        Me.MetroLabel8 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel9 = New MetroFramework.Controls.MetroLabel()
        Me.HikidashiKosokuGokeiLabel = New MetroFramework.Controls.MetroLabel()
        Me.HikidashiKosokuMisyoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.HojoGokeiLabel = New MetroFramework.Controls.MetroLabel()
        Me.HojoMisyoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.HikidashiKosokuSyorizumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.HojoSyorizumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel17 = New MetroFramework.Controls.MetroLabel()
        Me.HikidashiTahinsyuGokeiLabel = New MetroFramework.Controls.MetroLabel()
        Me.HikidashiTahinsyuMisyoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.HikidashiTahinsyuSyorizumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel10 = New MetroFramework.Controls.MetroLabel()
        Me.RegraKousokuSyuzaiGokeiLabel = New MetroFramework.Controls.MetroLabel()
        Me.RegraKousokuSyuzaiMisyoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.RegraKousokuSyuzaiSyorizumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.GftTakousuHojoSyorizumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.GftTakousuHojoMisyoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.GftTakousuHojoGokeiLabel = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel22 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel11 = New MetroFramework.Controls.MetroLabel()
        Me.RegraTaKousuSyuzaiSyorizumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.RegraTakousuSyuzaiMisyoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.RegraTakousuSyuzaiGokeiLabel = New MetroFramework.Controls.MetroLabel()
        Me.RegraTaKousuHojoSyorizumiLabel = New MetroFramework.Controls.MetroLabel()
        Me.RegraTaKousuHojoMisyoriLabel = New MetroFramework.Controls.MetroLabel()
        Me.RegraTaKousuHojoGokeiLabel = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel15 = New MetroFramework.Controls.MetroLabel()
        Me.SuspendLayout()
        '
        'MessageLabel
        '
        Me.MessageLabel.Location = New System.Drawing.Point(25, 642)
        '
        'WindowName
        '
        Me.WindowName.Location = New System.Drawing.Point(3, 686)
        Me.WindowName.Size = New System.Drawing.Size(140, 15)
        '
        'LabelConseptMessage
        '
        Me.LabelConseptMessage.Location = New System.Drawing.Point(1033, 686)
        '
        'KumitateDateTimePicker
        '
        Me.KumitateDateTimePicker.Location = New System.Drawing.Point(137, 121)
        Me.KumitateDateTimePicker.MinimumSize = New System.Drawing.Size(0, 29)
        Me.KumitateDateTimePicker.Name = "KumitateDateTimePicker"
        Me.KumitateDateTimePicker.Size = New System.Drawing.Size(200, 29)
        Me.KumitateDateTimePicker.TabIndex = 1010
        '
        'MetroLabel1
        '
        Me.MetroLabel1.AutoSize = True
        Me.MetroLabel1.Location = New System.Drawing.Point(51, 125)
        Me.MetroLabel1.Name = "MetroLabel1"
        Me.MetroLabel1.Size = New System.Drawing.Size(51, 19)
        Me.MetroLabel1.TabIndex = 1011
        Me.MetroLabel1.Text = "組立日"
        '
        'MetroLabel2
        '
        Me.MetroLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel2.Location = New System.Drawing.Point(201, 166)
        Me.MetroLabel2.Name = "MetroLabel2"
        Me.MetroLabel2.Size = New System.Drawing.Size(110, 30)
        Me.MetroLabel2.TabIndex = 1012
        Me.MetroLabel2.Text = "処理済み"
        Me.MetroLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel3
        '
        Me.MetroLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel3.Location = New System.Drawing.Point(51, 195)
        Me.MetroLabel3.Name = "MetroLabel3"
        Me.MetroLabel3.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel3.TabIndex = 1012
        Me.MetroLabel3.Text = "①GFT高速キャビ"
        Me.MetroLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'MetroLabel4
        '
        Me.MetroLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel4.Location = New System.Drawing.Point(51, 224)
        Me.MetroLabel4.Name = "MetroLabel4"
        Me.MetroLabel4.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel4.TabIndex = 1012
        Me.MetroLabel4.Text = "②GFT多品種キャビ"
        Me.MetroLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'MetroLabel5
        '
        Me.MetroLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel5.Location = New System.Drawing.Point(310, 166)
        Me.MetroLabel5.Name = "MetroLabel5"
        Me.MetroLabel5.Size = New System.Drawing.Size(110, 30)
        Me.MetroLabel5.TabIndex = 1012
        Me.MetroLabel5.Text = "未処理"
        Me.MetroLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel6
        '
        Me.MetroLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel6.Location = New System.Drawing.Point(419, 166)
        Me.MetroLabel6.Name = "MetroLabel6"
        Me.MetroLabel6.Size = New System.Drawing.Size(110, 30)
        Me.MetroLabel6.TabIndex = 1012
        Me.MetroLabel6.Text = "合計"
        Me.MetroLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel7
        '
        Me.MetroLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel7.Location = New System.Drawing.Point(51, 166)
        Me.MetroLabel7.Name = "MetroLabel7"
        Me.MetroLabel7.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel7.TabIndex = 1012
        Me.MetroLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'DaboKosokuSyorizumiLabel
        '
        Me.DaboKosokuSyorizumiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DaboKosokuSyorizumiLabel.Location = New System.Drawing.Point(201, 195)
        Me.DaboKosokuSyorizumiLabel.Name = "DaboKosokuSyorizumiLabel"
        Me.DaboKosokuSyorizumiLabel.Size = New System.Drawing.Size(110, 30)
        Me.DaboKosokuSyorizumiLabel.TabIndex = 1012
        Me.DaboKosokuSyorizumiLabel.Text = "0"
        Me.DaboKosokuSyorizumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DaboKosokuMisyoriLabel
        '
        Me.DaboKosokuMisyoriLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DaboKosokuMisyoriLabel.Location = New System.Drawing.Point(310, 195)
        Me.DaboKosokuMisyoriLabel.Name = "DaboKosokuMisyoriLabel"
        Me.DaboKosokuMisyoriLabel.Size = New System.Drawing.Size(110, 30)
        Me.DaboKosokuMisyoriLabel.TabIndex = 1012
        Me.DaboKosokuMisyoriLabel.Text = "0"
        Me.DaboKosokuMisyoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DaboKosokuGokeiLabel
        '
        Me.DaboKosokuGokeiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DaboKosokuGokeiLabel.Location = New System.Drawing.Point(419, 195)
        Me.DaboKosokuGokeiLabel.Name = "DaboKosokuGokeiLabel"
        Me.DaboKosokuGokeiLabel.Size = New System.Drawing.Size(110, 30)
        Me.DaboKosokuGokeiLabel.TabIndex = 1012
        Me.DaboKosokuGokeiLabel.Text = "0"
        Me.DaboKosokuGokeiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DaboTahinsyuSyorizumiLabel
        '
        Me.DaboTahinsyuSyorizumiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DaboTahinsyuSyorizumiLabel.Location = New System.Drawing.Point(201, 224)
        Me.DaboTahinsyuSyorizumiLabel.Name = "DaboTahinsyuSyorizumiLabel"
        Me.DaboTahinsyuSyorizumiLabel.Size = New System.Drawing.Size(110, 30)
        Me.DaboTahinsyuSyorizumiLabel.TabIndex = 1012
        Me.DaboTahinsyuSyorizumiLabel.Text = "0"
        Me.DaboTahinsyuSyorizumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DaboTahinsyuMisyoriLabel
        '
        Me.DaboTahinsyuMisyoriLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DaboTahinsyuMisyoriLabel.Location = New System.Drawing.Point(310, 224)
        Me.DaboTahinsyuMisyoriLabel.Name = "DaboTahinsyuMisyoriLabel"
        Me.DaboTahinsyuMisyoriLabel.Size = New System.Drawing.Size(110, 30)
        Me.DaboTahinsyuMisyoriLabel.TabIndex = 1012
        Me.DaboTahinsyuMisyoriLabel.Text = "0"
        Me.DaboTahinsyuMisyoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DaboTahinsyuGokeiLabel
        '
        Me.DaboTahinsyuGokeiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.DaboTahinsyuGokeiLabel.Location = New System.Drawing.Point(419, 224)
        Me.DaboTahinsyuGokeiLabel.Name = "DaboTahinsyuGokeiLabel"
        Me.DaboTahinsyuGokeiLabel.Size = New System.Drawing.Size(110, 30)
        Me.DaboTahinsyuGokeiLabel.TabIndex = 1012
        Me.DaboTahinsyuGokeiLabel.Text = "0"
        Me.DaboTahinsyuGokeiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TokuCheckBox
        '
        Me.TokuCheckBox.AutoSize = True
        Me.TokuCheckBox.Location = New System.Drawing.Point(51, 480)
        Me.TokuCheckBox.Name = "TokuCheckBox"
        Me.TokuCheckBox.Size = New System.Drawing.Size(208, 15)
        Me.TokuCheckBox.TabIndex = 1013
        Me.TokuCheckBox.Text = "特急（ファイル名にTOKUを付ける）"
        Me.TokuCheckBox.UseSelectable = True
        '
        'SyoriTaisyoRadioButton1
        '
        Me.SyoriTaisyoRadioButton1.AutoSize = True
        Me.SyoriTaisyoRadioButton1.Checked = True
        Me.SyoriTaisyoRadioButton1.Location = New System.Drawing.Point(51, 511)
        Me.SyoriTaisyoRadioButton1.Name = "SyoriTaisyoRadioButton1"
        Me.SyoriTaisyoRadioButton1.Size = New System.Drawing.Size(85, 15)
        Me.SyoriTaisyoRadioButton1.TabIndex = 1014
        Me.SyoriTaisyoRadioButton1.TabStop = True
        Me.SyoriTaisyoRadioButton1.Text = "未処理のみ"
        Me.SyoriTaisyoRadioButton1.UseSelectable = True
        '
        'SyoriTaisyoRadioButton2
        '
        Me.SyoriTaisyoRadioButton2.AutoSize = True
        Me.SyoriTaisyoRadioButton2.Location = New System.Drawing.Point(142, 511)
        Me.SyoriTaisyoRadioButton2.Name = "SyoriTaisyoRadioButton2"
        Me.SyoriTaisyoRadioButton2.Size = New System.Drawing.Size(144, 15)
        Me.SyoriTaisyoRadioButton2.TabIndex = 1014
        Me.SyoriTaisyoRadioButton2.Text = "処理済みを含めて全部"
        Me.SyoriTaisyoRadioButton2.UseSelectable = True
        '
        'ExecuteButton
        '
        Me.ExecuteButton.Location = New System.Drawing.Point(51, 554)
        Me.ExecuteButton.Name = "ExecuteButton"
        Me.ExecuteButton.Size = New System.Drawing.Size(75, 23)
        Me.ExecuteButton.TabIndex = 1015
        Me.ExecuteButton.Text = "実行"
        Me.ExecuteButton.UseSelectable = True
        '
        'MetroLabel8
        '
        Me.MetroLabel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel8.Location = New System.Drawing.Point(51, 282)
        Me.MetroLabel8.Name = "MetroLabel8"
        Me.MetroLabel8.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel8.TabIndex = 1016
        Me.MetroLabel8.Text = "④GFT高速引出"
        Me.MetroLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'MetroLabel9
        '
        Me.MetroLabel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel9.Location = New System.Drawing.Point(51, 253)
        Me.MetroLabel9.Name = "MetroLabel9"
        Me.MetroLabel9.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel9.TabIndex = 1017
        Me.MetroLabel9.Text = "③GFT高速補助"
        Me.MetroLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'HikidashiKosokuGokeiLabel
        '
        Me.HikidashiKosokuGokeiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HikidashiKosokuGokeiLabel.Location = New System.Drawing.Point(419, 282)
        Me.HikidashiKosokuGokeiLabel.Name = "HikidashiKosokuGokeiLabel"
        Me.HikidashiKosokuGokeiLabel.Size = New System.Drawing.Size(110, 30)
        Me.HikidashiKosokuGokeiLabel.TabIndex = 1018
        Me.HikidashiKosokuGokeiLabel.Text = "0"
        Me.HikidashiKosokuGokeiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'HikidashiKosokuMisyoriLabel
        '
        Me.HikidashiKosokuMisyoriLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HikidashiKosokuMisyoriLabel.Location = New System.Drawing.Point(310, 282)
        Me.HikidashiKosokuMisyoriLabel.Name = "HikidashiKosokuMisyoriLabel"
        Me.HikidashiKosokuMisyoriLabel.Size = New System.Drawing.Size(110, 30)
        Me.HikidashiKosokuMisyoriLabel.TabIndex = 1019
        Me.HikidashiKosokuMisyoriLabel.Text = "0"
        Me.HikidashiKosokuMisyoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'HojoGokeiLabel
        '
        Me.HojoGokeiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HojoGokeiLabel.Location = New System.Drawing.Point(419, 253)
        Me.HojoGokeiLabel.Name = "HojoGokeiLabel"
        Me.HojoGokeiLabel.Size = New System.Drawing.Size(110, 30)
        Me.HojoGokeiLabel.TabIndex = 1020
        Me.HojoGokeiLabel.Text = "0"
        Me.HojoGokeiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'HojoMisyoriLabel
        '
        Me.HojoMisyoriLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HojoMisyoriLabel.Location = New System.Drawing.Point(310, 253)
        Me.HojoMisyoriLabel.Name = "HojoMisyoriLabel"
        Me.HojoMisyoriLabel.Size = New System.Drawing.Size(110, 30)
        Me.HojoMisyoriLabel.TabIndex = 1021
        Me.HojoMisyoriLabel.Text = "0"
        Me.HojoMisyoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'HikidashiKosokuSyorizumiLabel
        '
        Me.HikidashiKosokuSyorizumiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HikidashiKosokuSyorizumiLabel.Location = New System.Drawing.Point(201, 282)
        Me.HikidashiKosokuSyorizumiLabel.Name = "HikidashiKosokuSyorizumiLabel"
        Me.HikidashiKosokuSyorizumiLabel.Size = New System.Drawing.Size(110, 30)
        Me.HikidashiKosokuSyorizumiLabel.TabIndex = 1022
        Me.HikidashiKosokuSyorizumiLabel.Text = "0"
        Me.HikidashiKosokuSyorizumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'HojoSyorizumiLabel
        '
        Me.HojoSyorizumiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HojoSyorizumiLabel.Location = New System.Drawing.Point(201, 253)
        Me.HojoSyorizumiLabel.Name = "HojoSyorizumiLabel"
        Me.HojoSyorizumiLabel.Size = New System.Drawing.Size(110, 30)
        Me.HojoSyorizumiLabel.TabIndex = 1023
        Me.HojoSyorizumiLabel.Text = "0"
        Me.HojoSyorizumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel17
        '
        Me.MetroLabel17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel17.Location = New System.Drawing.Point(51, 311)
        Me.MetroLabel17.Name = "MetroLabel17"
        Me.MetroLabel17.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel17.TabIndex = 1025
        Me.MetroLabel17.Text = "⑤GFT多品種引出"
        Me.MetroLabel17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'HikidashiTahinsyuGokeiLabel
        '
        Me.HikidashiTahinsyuGokeiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HikidashiTahinsyuGokeiLabel.Location = New System.Drawing.Point(419, 311)
        Me.HikidashiTahinsyuGokeiLabel.Name = "HikidashiTahinsyuGokeiLabel"
        Me.HikidashiTahinsyuGokeiLabel.Size = New System.Drawing.Size(110, 30)
        Me.HikidashiTahinsyuGokeiLabel.TabIndex = 1028
        Me.HikidashiTahinsyuGokeiLabel.Text = "0"
        Me.HikidashiTahinsyuGokeiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'HikidashiTahinsyuMisyoriLabel
        '
        Me.HikidashiTahinsyuMisyoriLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HikidashiTahinsyuMisyoriLabel.Location = New System.Drawing.Point(310, 311)
        Me.HikidashiTahinsyuMisyoriLabel.Name = "HikidashiTahinsyuMisyoriLabel"
        Me.HikidashiTahinsyuMisyoriLabel.Size = New System.Drawing.Size(110, 30)
        Me.HikidashiTahinsyuMisyoriLabel.TabIndex = 1029
        Me.HikidashiTahinsyuMisyoriLabel.Text = "0"
        Me.HikidashiTahinsyuMisyoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'HikidashiTahinsyuSyorizumiLabel
        '
        Me.HikidashiTahinsyuSyorizumiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.HikidashiTahinsyuSyorizumiLabel.Location = New System.Drawing.Point(201, 311)
        Me.HikidashiTahinsyuSyorizumiLabel.Name = "HikidashiTahinsyuSyorizumiLabel"
        Me.HikidashiTahinsyuSyorizumiLabel.Size = New System.Drawing.Size(110, 30)
        Me.HikidashiTahinsyuSyorizumiLabel.TabIndex = 1031
        Me.HikidashiTahinsyuSyorizumiLabel.Text = "0"
        Me.HikidashiTahinsyuSyorizumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel10
        '
        Me.MetroLabel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel10.Location = New System.Drawing.Point(51, 340)
        Me.MetroLabel10.Name = "MetroLabel10"
        Me.MetroLabel10.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel10.TabIndex = 1032
        Me.MetroLabel10.Text = "⑦レグラ高速主材"
        Me.MetroLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'RegraKousokuSyuzaiGokeiLabel
        '
        Me.RegraKousokuSyuzaiGokeiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RegraKousokuSyuzaiGokeiLabel.Location = New System.Drawing.Point(419, 340)
        Me.RegraKousokuSyuzaiGokeiLabel.Name = "RegraKousokuSyuzaiGokeiLabel"
        Me.RegraKousokuSyuzaiGokeiLabel.Size = New System.Drawing.Size(110, 30)
        Me.RegraKousokuSyuzaiGokeiLabel.TabIndex = 1033
        Me.RegraKousokuSyuzaiGokeiLabel.Text = "0"
        Me.RegraKousokuSyuzaiGokeiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'RegraKousokuSyuzaiMisyoriLabel
        '
        Me.RegraKousokuSyuzaiMisyoriLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RegraKousokuSyuzaiMisyoriLabel.Location = New System.Drawing.Point(310, 340)
        Me.RegraKousokuSyuzaiMisyoriLabel.Name = "RegraKousokuSyuzaiMisyoriLabel"
        Me.RegraKousokuSyuzaiMisyoriLabel.Size = New System.Drawing.Size(110, 30)
        Me.RegraKousokuSyuzaiMisyoriLabel.TabIndex = 1034
        Me.RegraKousokuSyuzaiMisyoriLabel.Text = "0"
        Me.RegraKousokuSyuzaiMisyoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'RegraKousokuSyuzaiSyorizumiLabel
        '
        Me.RegraKousokuSyuzaiSyorizumiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RegraKousokuSyuzaiSyorizumiLabel.Location = New System.Drawing.Point(201, 340)
        Me.RegraKousokuSyuzaiSyorizumiLabel.Name = "RegraKousokuSyuzaiSyorizumiLabel"
        Me.RegraKousokuSyuzaiSyorizumiLabel.Size = New System.Drawing.Size(110, 30)
        Me.RegraKousokuSyuzaiSyorizumiLabel.TabIndex = 1035
        Me.RegraKousokuSyuzaiSyorizumiLabel.Text = "0"
        Me.RegraKousokuSyuzaiSyorizumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GftTakousuHojoSyorizumiLabel
        '
        Me.GftTakousuHojoSyorizumiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.GftTakousuHojoSyorizumiLabel.Location = New System.Drawing.Point(201, 369)
        Me.GftTakousuHojoSyorizumiLabel.Name = "GftTakousuHojoSyorizumiLabel"
        Me.GftTakousuHojoSyorizumiLabel.Size = New System.Drawing.Size(110, 30)
        Me.GftTakousuHojoSyorizumiLabel.TabIndex = 1035
        Me.GftTakousuHojoSyorizumiLabel.Text = "0"
        Me.GftTakousuHojoSyorizumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GftTakousuHojoMisyoriLabel
        '
        Me.GftTakousuHojoMisyoriLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.GftTakousuHojoMisyoriLabel.Location = New System.Drawing.Point(310, 369)
        Me.GftTakousuHojoMisyoriLabel.Name = "GftTakousuHojoMisyoriLabel"
        Me.GftTakousuHojoMisyoriLabel.Size = New System.Drawing.Size(110, 30)
        Me.GftTakousuHojoMisyoriLabel.TabIndex = 1034
        Me.GftTakousuHojoMisyoriLabel.Text = "0"
        Me.GftTakousuHojoMisyoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GftTakousuHojoGokeiLabel
        '
        Me.GftTakousuHojoGokeiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.GftTakousuHojoGokeiLabel.Location = New System.Drawing.Point(419, 369)
        Me.GftTakousuHojoGokeiLabel.Name = "GftTakousuHojoGokeiLabel"
        Me.GftTakousuHojoGokeiLabel.Size = New System.Drawing.Size(110, 30)
        Me.GftTakousuHojoGokeiLabel.TabIndex = 1033
        Me.GftTakousuHojoGokeiLabel.Text = "0"
        Me.GftTakousuHojoGokeiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel22
        '
        Me.MetroLabel22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel22.Location = New System.Drawing.Point(51, 369)
        Me.MetroLabel22.Name = "MetroLabel22"
        Me.MetroLabel22.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel22.TabIndex = 1032
        Me.MetroLabel22.Text = "⑨GFT多工数補助"
        Me.MetroLabel22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'MetroLabel11
        '
        Me.MetroLabel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel11.Location = New System.Drawing.Point(51, 398)
        Me.MetroLabel11.Name = "MetroLabel11"
        Me.MetroLabel11.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel11.TabIndex = 1032
        Me.MetroLabel11.Text = "⑩レグラ多工数主材"
        Me.MetroLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'RegraTaKousuSyuzaiSyorizumiLabel
        '
        Me.RegraTaKousuSyuzaiSyorizumiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RegraTaKousuSyuzaiSyorizumiLabel.Location = New System.Drawing.Point(201, 398)
        Me.RegraTaKousuSyuzaiSyorizumiLabel.Name = "RegraTaKousuSyuzaiSyorizumiLabel"
        Me.RegraTaKousuSyuzaiSyorizumiLabel.Size = New System.Drawing.Size(110, 30)
        Me.RegraTaKousuSyuzaiSyorizumiLabel.TabIndex = 1035
        Me.RegraTaKousuSyuzaiSyorizumiLabel.Text = "0"
        Me.RegraTaKousuSyuzaiSyorizumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'RegraTakousuSyuzaiMisyoriLabel
        '
        Me.RegraTakousuSyuzaiMisyoriLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RegraTakousuSyuzaiMisyoriLabel.Location = New System.Drawing.Point(310, 398)
        Me.RegraTakousuSyuzaiMisyoriLabel.Name = "RegraTakousuSyuzaiMisyoriLabel"
        Me.RegraTakousuSyuzaiMisyoriLabel.Size = New System.Drawing.Size(110, 30)
        Me.RegraTakousuSyuzaiMisyoriLabel.TabIndex = 1034
        Me.RegraTakousuSyuzaiMisyoriLabel.Text = "0"
        Me.RegraTakousuSyuzaiMisyoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'RegraTakousuSyuzaiGokeiLabel
        '
        Me.RegraTakousuSyuzaiGokeiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RegraTakousuSyuzaiGokeiLabel.Location = New System.Drawing.Point(419, 398)
        Me.RegraTakousuSyuzaiGokeiLabel.Name = "RegraTakousuSyuzaiGokeiLabel"
        Me.RegraTakousuSyuzaiGokeiLabel.Size = New System.Drawing.Size(110, 30)
        Me.RegraTakousuSyuzaiGokeiLabel.TabIndex = 1033
        Me.RegraTakousuSyuzaiGokeiLabel.Text = "0"
        Me.RegraTakousuSyuzaiGokeiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'RegraTaKousuHojoSyorizumiLabel
        '
        Me.RegraTaKousuHojoSyorizumiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RegraTaKousuHojoSyorizumiLabel.Location = New System.Drawing.Point(201, 427)
        Me.RegraTaKousuHojoSyorizumiLabel.Name = "RegraTaKousuHojoSyorizumiLabel"
        Me.RegraTaKousuHojoSyorizumiLabel.Size = New System.Drawing.Size(110, 30)
        Me.RegraTaKousuHojoSyorizumiLabel.TabIndex = 1035
        Me.RegraTaKousuHojoSyorizumiLabel.Text = "0"
        Me.RegraTaKousuHojoSyorizumiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'RegraTaKousuHojoMisyoriLabel
        '
        Me.RegraTaKousuHojoMisyoriLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RegraTaKousuHojoMisyoriLabel.Location = New System.Drawing.Point(310, 427)
        Me.RegraTaKousuHojoMisyoriLabel.Name = "RegraTaKousuHojoMisyoriLabel"
        Me.RegraTaKousuHojoMisyoriLabel.Size = New System.Drawing.Size(110, 30)
        Me.RegraTaKousuHojoMisyoriLabel.TabIndex = 1034
        Me.RegraTaKousuHojoMisyoriLabel.Text = "0"
        Me.RegraTaKousuHojoMisyoriLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'RegraTaKousuHojoGokeiLabel
        '
        Me.RegraTaKousuHojoGokeiLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.RegraTaKousuHojoGokeiLabel.Location = New System.Drawing.Point(419, 427)
        Me.RegraTaKousuHojoGokeiLabel.Name = "RegraTaKousuHojoGokeiLabel"
        Me.RegraTaKousuHojoGokeiLabel.Size = New System.Drawing.Size(110, 30)
        Me.RegraTaKousuHojoGokeiLabel.TabIndex = 1033
        Me.RegraTaKousuHojoGokeiLabel.Text = "0"
        Me.RegraTaKousuHojoGokeiLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'MetroLabel15
        '
        Me.MetroLabel15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.MetroLabel15.Location = New System.Drawing.Point(51, 427)
        Me.MetroLabel15.Name = "MetroLabel15"
        Me.MetroLabel15.Size = New System.Drawing.Size(151, 30)
        Me.MetroLabel15.TabIndex = 1032
        Me.MetroLabel15.Text = "⑪レグラ多工数補助"
        Me.MetroLabel15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FS012_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 707)
        Me.Controls.Add(Me.MetroLabel15)
        Me.Controls.Add(Me.MetroLabel11)
        Me.Controls.Add(Me.RegraTaKousuHojoGokeiLabel)
        Me.Controls.Add(Me.MetroLabel22)
        Me.Controls.Add(Me.RegraTakousuSyuzaiGokeiLabel)
        Me.Controls.Add(Me.RegraTaKousuHojoMisyoriLabel)
        Me.Controls.Add(Me.GftTakousuHojoGokeiLabel)
        Me.Controls.Add(Me.RegraTakousuSyuzaiMisyoriLabel)
        Me.Controls.Add(Me.GftTakousuHojoMisyoriLabel)
        Me.Controls.Add(Me.MetroLabel10)
        Me.Controls.Add(Me.GftTakousuHojoSyorizumiLabel)
        Me.Controls.Add(Me.RegraKousokuSyuzaiGokeiLabel)
        Me.Controls.Add(Me.RegraTaKousuHojoSyorizumiLabel)
        Me.Controls.Add(Me.RegraKousokuSyuzaiMisyoriLabel)
        Me.Controls.Add(Me.RegraTaKousuSyuzaiSyorizumiLabel)
        Me.Controls.Add(Me.RegraKousokuSyuzaiSyorizumiLabel)
        Me.Controls.Add(Me.MetroLabel17)
        Me.Controls.Add(Me.HikidashiTahinsyuGokeiLabel)
        Me.Controls.Add(Me.HikidashiTahinsyuMisyoriLabel)
        Me.Controls.Add(Me.HikidashiTahinsyuSyorizumiLabel)
        Me.Controls.Add(Me.MetroLabel8)
        Me.Controls.Add(Me.MetroLabel9)
        Me.Controls.Add(Me.HikidashiKosokuGokeiLabel)
        Me.Controls.Add(Me.HikidashiKosokuMisyoriLabel)
        Me.Controls.Add(Me.HojoGokeiLabel)
        Me.Controls.Add(Me.HojoMisyoriLabel)
        Me.Controls.Add(Me.HikidashiKosokuSyorizumiLabel)
        Me.Controls.Add(Me.HojoSyorizumiLabel)
        Me.Controls.Add(Me.ExecuteButton)
        Me.Controls.Add(Me.SyoriTaisyoRadioButton2)
        Me.Controls.Add(Me.SyoriTaisyoRadioButton1)
        Me.Controls.Add(Me.TokuCheckBox)
        Me.Controls.Add(Me.MetroLabel4)
        Me.Controls.Add(Me.MetroLabel7)
        Me.Controls.Add(Me.MetroLabel3)
        Me.Controls.Add(Me.DaboTahinsyuGokeiLabel)
        Me.Controls.Add(Me.DaboTahinsyuMisyoriLabel)
        Me.Controls.Add(Me.DaboKosokuGokeiLabel)
        Me.Controls.Add(Me.DaboKosokuMisyoriLabel)
        Me.Controls.Add(Me.DaboTahinsyuSyorizumiLabel)
        Me.Controls.Add(Me.MetroLabel6)
        Me.Controls.Add(Me.DaboKosokuSyorizumiLabel)
        Me.Controls.Add(Me.MetroLabel5)
        Me.Controls.Add(Me.MetroLabel2)
        Me.Controls.Add(Me.MetroLabel1)
        Me.Controls.Add(Me.KumitateDateTimePicker)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS012_01Form"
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
        Me.Controls.SetChildIndex(Me.KumitateDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel1, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel2, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel5, 0)
        Me.Controls.SetChildIndex(Me.DaboKosokuSyorizumiLabel, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel6, 0)
        Me.Controls.SetChildIndex(Me.DaboTahinsyuSyorizumiLabel, 0)
        Me.Controls.SetChildIndex(Me.DaboKosokuMisyoriLabel, 0)
        Me.Controls.SetChildIndex(Me.DaboKosokuGokeiLabel, 0)
        Me.Controls.SetChildIndex(Me.DaboTahinsyuMisyoriLabel, 0)
        Me.Controls.SetChildIndex(Me.DaboTahinsyuGokeiLabel, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel3, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel7, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel4, 0)
        Me.Controls.SetChildIndex(Me.TokuCheckBox, 0)
        Me.Controls.SetChildIndex(Me.SyoriTaisyoRadioButton1, 0)
        Me.Controls.SetChildIndex(Me.SyoriTaisyoRadioButton2, 0)
        Me.Controls.SetChildIndex(Me.ExecuteButton, 0)
        Me.Controls.SetChildIndex(Me.HojoSyorizumiLabel, 0)
        Me.Controls.SetChildIndex(Me.HikidashiKosokuSyorizumiLabel, 0)
        Me.Controls.SetChildIndex(Me.HojoMisyoriLabel, 0)
        Me.Controls.SetChildIndex(Me.HojoGokeiLabel, 0)
        Me.Controls.SetChildIndex(Me.HikidashiKosokuMisyoriLabel, 0)
        Me.Controls.SetChildIndex(Me.HikidashiKosokuGokeiLabel, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel9, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel8, 0)
        Me.Controls.SetChildIndex(Me.HikidashiTahinsyuSyorizumiLabel, 0)
        Me.Controls.SetChildIndex(Me.HikidashiTahinsyuMisyoriLabel, 0)
        Me.Controls.SetChildIndex(Me.HikidashiTahinsyuGokeiLabel, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel17, 0)
        Me.Controls.SetChildIndex(Me.RegraKousokuSyuzaiSyorizumiLabel, 0)
        Me.Controls.SetChildIndex(Me.RegraTaKousuSyuzaiSyorizumiLabel, 0)
        Me.Controls.SetChildIndex(Me.RegraKousokuSyuzaiMisyoriLabel, 0)
        Me.Controls.SetChildIndex(Me.RegraTaKousuHojoSyorizumiLabel, 0)
        Me.Controls.SetChildIndex(Me.RegraKousokuSyuzaiGokeiLabel, 0)
        Me.Controls.SetChildIndex(Me.GftTakousuHojoSyorizumiLabel, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel10, 0)
        Me.Controls.SetChildIndex(Me.GftTakousuHojoMisyoriLabel, 0)
        Me.Controls.SetChildIndex(Me.RegraTakousuSyuzaiMisyoriLabel, 0)
        Me.Controls.SetChildIndex(Me.GftTakousuHojoGokeiLabel, 0)
        Me.Controls.SetChildIndex(Me.RegraTaKousuHojoMisyoriLabel, 0)
        Me.Controls.SetChildIndex(Me.RegraTakousuSyuzaiGokeiLabel, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel22, 0)
        Me.Controls.SetChildIndex(Me.RegraTaKousuHojoGokeiLabel, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel11, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel15, 0)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents KumitateDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents MetroLabel1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel4 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel5 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel6 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel7 As MetroFramework.Controls.MetroLabel
    Friend WithEvents DaboKosokuSyorizumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents DaboKosokuMisyoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents DaboKosokuGokeiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents DaboTahinsyuSyorizumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents DaboTahinsyuMisyoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents DaboTahinsyuGokeiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents TokuCheckBox As MetroFramework.Controls.MetroCheckBox
    Friend WithEvents SyoriTaisyoRadioButton1 As MetroFramework.Controls.MetroRadioButton
    Friend WithEvents SyoriTaisyoRadioButton2 As MetroFramework.Controls.MetroRadioButton
    Friend WithEvents ExecuteButton As MetroFramework.Controls.MetroButton
    Friend WithEvents MetroLabel8 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel9 As MetroFramework.Controls.MetroLabel
    Friend WithEvents HikidashiKosokuGokeiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents HikidashiKosokuMisyoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents HojoGokeiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents HojoMisyoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents HikidashiKosokuSyorizumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents HojoSyorizumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel17 As MetroFramework.Controls.MetroLabel
    Friend WithEvents HikidashiTahinsyuGokeiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents HikidashiTahinsyuMisyoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents HikidashiTahinsyuSyorizumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel10 As MetroFramework.Controls.MetroLabel
    Friend WithEvents RegraKousokuSyuzaiGokeiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents RegraKousokuSyuzaiMisyoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents RegraKousokuSyuzaiSyorizumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents GftTakousuHojoSyorizumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents GftTakousuHojoMisyoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents GftTakousuHojoGokeiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel22 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel11 As MetroFramework.Controls.MetroLabel
    Friend WithEvents RegraTaKousuSyuzaiSyorizumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents RegraTakousuSyuzaiMisyoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents RegraTakousuSyuzaiGokeiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents RegraTaKousuHojoSyorizumiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents RegraTaKousuHojoMisyoriLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents RegraTaKousuHojoGokeiLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel15 As MetroFramework.Controls.MetroLabel
End Class
