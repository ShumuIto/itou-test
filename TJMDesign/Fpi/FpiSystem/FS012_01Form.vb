Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.Data.SqlClient

Public Class FS012_01Form
    'DataGridView、CSVのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "ｶｯﾄ寸法X,ｶｯﾄ寸法Y,図面番号,木目,キャビカラー元データ,ｵｰﾀﾞ番号BAR,品名,加工BARｺｰﾄﾞ,VARｶｯﾄ番号,ﾗｲﾝｶﾗｰ,キャビネット品番,特注書番号,受注番号,出荷日,客先名,追記,個部門,部門名,木口カラー,CAM用ホルダ,小口カラーコード,着工順,ダボ有無,・M、CMｽﾄｱNo・着工順No,分類コード,親部門コード"
    Const FILE_NAME_FORMAT = "{0}_{1}-{2}.csv"

    Dim connection As New SqlClient.SqlConnection
    Dim connectionInfoForCamDB As New SqlClient.SqlConnection

    Dim orderNoList As List(Of OrderListExportInfo) = New List(Of OrderListExportInfo)


#Region "画面イベント"

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS012_01Form_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI Ver." & My.Application.Info.Version.ToString()

        '画面名の設定
        Me.Text = "部材カットデータ出力"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
        connectionInfoForCamDB = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfoForCAMDatabase").ConnectionString)

        '画面初期化
        Me.Init()
    End Sub

    ''' <summary>
    ''' 組立日変更イベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub KumitateDateTimePicker_ValueChanged(sender As Object, e As EventArgs) Handles KumitateDateTimePicker.ValueChanged
        Try
            Dim Lg As FS012_01Logic = New FS012_01Logic
            Dim Mc As MessageCommon = New MessageCommon
            Dim daboKosokuDataset As DataSet = New DataSet
            Dim daboTahinsyuDataset As DataSet = New DataSet
            Dim hojoDataset As DataSet = New DataSet
            Dim hikidashiKosokuDataset As DataSet = New DataSet
            Dim hikidashiTahinsyuDataset As DataSet = New DataSet
            Dim hikidashiDataset As DataSet = New DataSet
            Dim regraKousokuSyuzaiDataset As DataSet = New DataSet
            Dim regraKousokuHojoDataset As DataSet = New DataSet
            Dim gftTakousuHojoDataset As DataSet = New DataSet
            Dim regraTakousuSyuzaiDataset As DataSet = New DataSet
            Dim regraTakousuHojoDataset As DataSet = New DataSet
            'Dim hikidashiTekumiDataset As DataSet = New DataSet

            Dim daboOrderNoKosokuList As EnumerableRowCollection
            Dim daboOrderNoTahinsyuList As EnumerableRowCollection
            Dim hojoOrderNoList As EnumerableRowCollection
            Dim hikidashiOrderNoKosokuList As EnumerableRowCollection
            Dim hikidashiOrderNoTahinsyuList As EnumerableRowCollection
            Dim hikidashiOrderNoReguraTahinsyuList As EnumerableRowCollection
            Dim regraKousokuSyuzaiOrderList As EnumerableRowCollection
            Dim regraKousokuHojoOrderList As EnumerableRowCollection
            Dim gftTakousuHojoOrderList As EnumerableRowCollection
            Dim regraTakousuSyuzaiOrderList As EnumerableRowCollection
            Dim regraTakousuHojoOrderList As EnumerableRowCollection
            'Dim hikidashiOrderNoTekumiList As EnumerableRowCollection
            orderNoList = New List(Of OrderListExportInfo)

            'カーソルを待機状態とする
            Cursor.Current = Cursors.WaitCursor

            '画面情報取得
            Dim kumitateDate As String = Me.KumitateDateTimePicker.Value.ToString("yyyy-MM-dd")

            'ダボオーダー数(キャビ高速)取得
            daboKosokuDataset = Lg.GetDaboOrder(connection, kumitateDate)

            'ダボオーダー数(キャビ多品種)取得
            daboTahinsyuDataset = Lg.GetDaboOrderTaHinsyu(connection, kumitateDate)

            '補助オーダー数取得
            hojoDataset = Lg.GetHikidashiOrderKosokuHojo(connection, kumitateDate)

            '引出オーダー(高速)数取得
            hikidashiKosokuDataset = Lg.GetHikidashiOrderKosoku(connection, kumitateDate)

            '引出オーダー数（多品種）取得
            hikidashiTahinsyuDataset = Lg.GetHikidashiOrderTaHinsyu(connection, kumitateDate)

            '引出（レグラ多品種）オーダー数取得
            hikidashiDataset = Lg.GetHikidashiOrder(connection, kumitateDate)

            '⑦レグラ高速主材オーダー数取得
            regraKousokuSyuzaiDataset = Lg.GetRegraKousokuSyuzaiOrder(connection, kumitateDate)

            '⑧レグラ高速補助オーダー数取得
            regraKousokuHojoDataset = Lg.GetRegraKousokuHojoOrder(connection, kumitateDate)

            '⑨レグラ多工数補助オーダー数取得
            gftTakousuHojoDataset = Lg.GetGftTakousuHojoOrder(connection, kumitateDate)

            '⑩レグラ多工数主材オーダー数取得
            regraTakousuSyuzaiDataset = Lg.GetRegraTakousuSyuzaiOrder(connection, kumitateDate)

            '⑪レグラ多工数補助オーダー数取得
            regraTakousuHojoDataset = Lg.GetRegraTakousuHojoOrder(connection, kumitateDate)


            ''引出オーダー数(手組)取得
            'hikidashiTekumiDataset = Lg.GetHikidashiTekumiOrder(connection, kumitateDate)

            'オーダーリスト取得
            'ダボ(キャビ高速)
            daboOrderNoKosokuList = From en In daboKosokuDataset.Tables(0).AsEnumerable() Select en
            'ダボ(キャビ多品種)
            daboOrderNoTahinsyuList = From en In daboTahinsyuDataset.Tables(0).AsEnumerable() Select en
            '補助
            hojoOrderNoList = From en In hojoDataset.Tables(0).AsEnumerable() Select en
            '引出(高速)
            hikidashiOrderNoKosokuList = From en In hikidashiKosokuDataset.Tables(0).AsEnumerable() Select en
            '引出(多品種)
            hikidashiOrderNoTahinsyuList = From en In hikidashiTahinsyuDataset.Tables(0).AsEnumerable() Select en
            ''引出
            'hikidashiOrderNoList = From en In hikidashiDataset.Tables(0).AsEnumerable() Select en
            '引出（レグラ多品種）
            hikidashiOrderNoReguraTahinsyuList = From en In hikidashiDataset.Tables(0).AsEnumerable() Select en
            '⑦レグラ高速主材
            regraKousokuSyuzaiOrderList = From en In regraKousokuSyuzaiDataset.Tables(0).AsEnumerable() Select en
            '⑧レグラ高速補助
            regraKousokuHojoOrderList = From en In regraKousokuHojoDataset.Tables(0).AsEnumerable() Select en
            '⑨レグラ多工数補助
            gftTakousuHojoOrderList = From en In gftTakousuHojoDataset.Tables(0).AsEnumerable() Select en
            '⑩レグラ多工数主材
            regraTakousuSyuzaiOrderList = From en In regraTakousuSyuzaiDataset.Tables(0).AsEnumerable() Select en

            '⑪レグラ多工数主材
            regraTakousuHojoOrderList = From en In regraTakousuHojoDataset.Tables(0).AsEnumerable() Select en

            ''引出(手組)
            'hikidashiOrderNoTekumiList = From en In hikidashiTekumiDataset.Tables(0).AsEnumerable() Select en

            '画面に情報反映
            SetOrderList(daboOrderNoKosokuList, daboOrderNoTahinsyuList,
                         hojoOrderNoList, hikidashiOrderNoKosokuList,
                         hikidashiOrderNoTahinsyuList, hikidashiOrderNoReguraTahinsyuList,
                         regraKousokuSyuzaiOrderList, regraKousokuHojoOrderList, gftTakousuHojoOrderList, regraTakousuSyuzaiOrderList,
                         regraTakousuHojoOrderList)

            '取得情報保持
            SetOrderExportInfo(daboOrderNoKosokuList, daboOrderNoTahinsyuList,
                         hojoOrderNoList, hikidashiOrderNoKosokuList,
                         hikidashiOrderNoTahinsyuList, hikidashiOrderNoReguraTahinsyuList,
                         regraKousokuSyuzaiOrderList, regraKousokuHojoOrderList, gftTakousuHojoOrderList, regraTakousuSyuzaiOrderList,
                         regraTakousuHojoOrderList)

            Return

        Catch ex As Exception
            MessageBox.Show(
            "オーダー数取得処理でエラーが発生しました。",
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "オーダー数取得処理でエラーが発生しました。"
        Finally
            Me.Cursor = Cursors.Default
        End Try

    End Sub

    ''' <summary>
    ''' 実行ボタン押下処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ExecuteButton_Click(sender As Object, e As EventArgs) Handles ExecuteButton.Click

        Try
            '印刷実行
            Me.Cursor = Cursors.WaitCursor
            ExporCSV()
        Catch ex As Exception
            MessageBox.Show(
            "CSV出力処理でエラーが発生しました。",
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "CSV出力処理でエラーが発生しました。"
        Finally
            Me.Cursor = Cursors.Default
        End Try
    End Sub



#End Region
    ''' <summary>
    ''' 画面初期化処理
    ''' </summary>
    Private Sub Init()
        '組立日
        Me.KumitateDateTimePicker.Value = Date.Now

        '特急
        Me.TokuCheckBox.Checked = False

        '出力対象
        Me.SyoriTaisyoRadioButton1.Checked = True
        Me.SyoriTaisyoRadioButton2.Checked = False

    End Sub

    ''' <summary>
    ''' CSV出力処理
    ''' </summary>
    Private Sub ExporCSV()
        Dim fs001_01Logic As FS001_01Logic = New FS001_01Logic
        Dim fs012_01Logic As FS012_01Logic = New FS012_01Logic
        Dim fs003_01Ds As DataSet = New DataSet("FL003Ds")
        Dim cutDataDs As DataSet = New DataSet
        Dim daboZumenDataDs As DataSet = New DataSet
        Dim fl003Data As EnumerableRowCollection
        Dim Mc As MessageCommon = New MessageCommon
        Dim Lc As LogicCommon = New LogicCommon
        Dim exportFlg As Boolean = False
        Dim exportSuccessFile As String = String.Empty
        Dim dateTime As String = Date.Now.ToString("yyyyMMddHHmmss")

        Try
            For Each orderListExportInfo As OrderListExportInfo In orderNoList
                Dim exportorderListInfo As EnumerableRowCollection

                If Me.SyoriTaisyoRadioButton1.Checked Then
                    exportorderListInfo = orderListExportInfo.order_list.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10")
                Else

                    exportorderListInfo = orderListExportInfo.order_list
                End If

                '出力件数確認
                If exportorderListInfo.OfType(Of DataRow).Count() = 0 Then
                    Continue For
                End If

                '出力フラグをTRUEに
                exportFlg = True

                'CSV出力データテーブル作成
                Dim csvExportInfoDt = CreateCsvExportInfoDt()

                fs003_01Ds = fs012_01Logic.CreateFL003Dataset(connection, exportorderListInfo, Me.SyoriTaisyoRadioButton1.Checked, False)
                fl003Data = From en In fs003_01Ds.Tables("FL003Dt").AsEnumerable()
                'カットデータ取得
                cutDataDs = fs012_01Logic.GetCutData(connectionInfoForCamDB, fl003Data)

                Dim csvInfo = From en In fs003_01Ds.Tables("FL003Dt").AsEnumerable()
                              Join en2 In cutDataDs.Tables(0).AsEnumerable() On en2.Field(Of String)("DrawingNo") Equals en.Field(Of String)("cad_drawing_no")
                              Select New CsvInfo() With
                                 {.Xsize = en2.Field(Of Decimal)("Xsize").ToString(),
                                  .Ysize = en2.Field(Of Decimal)("Ysize").ToString(),
                                  .sunpou = en.Field(Of String)("sunpou"),
                                  .mokume_houkou = en.Field(Of String)("mokume_houkou"),
                                  .cab_color_name = en.Field(Of String)("menzai_color_name"),
                                  .order_no = en.Field(Of String)("order_no"),
                                  .item_name = en.Field(Of String)("item_name"),
                                  .cad_drawing_no = en.Field(Of String)("cad_drawing_no"),
                                  .totteVariationNo = en.Field(Of String)("sub6"),
                                  .line_color_name = en.Field(Of String)("line_color_name"),
                                  .cab_item_No = en.Field(Of String)("sub4"),
                                  .ek_no = en.Field(Of String)("ek_no"),
                                  .sales_order_no = en.Field(Of String)("sales_order_no"),
                                  .shukka_date = en.Field(Of String)("shukka_date_yyyymmdd"),
                                  .order_subject = en.Field(Of String)("order_subject"),
                                  .comment = en.Field(Of String)("comment_1").Trim() + en.Field(Of String)("comment_2").Trim(),
                                  .koBumon = en.Field(Of String)("bumon_code"),
                                  .bumon_name = en.Field(Of String)("bumon_name"),
                                  .koguchi_color_name = en.Field(Of String)("koguchi_color_name"),
                                  .seizo_week = en.Field(Of String)("seizo_week"),
                                  .koguchi_color_code = en.Field(Of String)("sub5"),
                                  .chakkoujun = If(en.Field(Of String)("seisan_cycle") = "0", "AM-", "PM-") + en.Field(Of String)("sub3"),
                                  .dabo_umu = en.Field(Of String)("dabo_umu"),
                                  .location_no = If(Not String.IsNullOrWhiteSpace(en.Field(Of String)("kumitate_course")), en.Field(Of String)("kumitate_course").Substring(0, 1), ""),
                                  .parts_group_code = en.Field(Of String)("parts_group_code"),
                                  .oya_bumon_code = en.Field(Of String)("oya_bumon_code")
                                  }


                For Each csvData As CsvInfo In csvInfo
                    csvExportInfoDt.Rows.Add(SetCsvExportInfoDt(csvData, csvExportInfoDt))
                Next

                'ファイル名設定
                Dim fileName As String

                '特急チェックありの場合ファイル名にTOKUをつける
                If Me.TokuCheckBox.Checked Then
                    fileName = String.Format(FILE_NAME_FORMAT,
                                             Me.KumitateDateTimePicker.Value.ToString("yyyyMMdd"),
                                             "A" + orderListExportInfo.order_type + orderListExportInfo.order_line,
                                             dateTime)
                Else
                    fileName = String.Format(FILE_NAME_FORMAT,
                                             Me.KumitateDateTimePicker.Value.ToString("yyyyMMdd"),
                                             orderListExportInfo.order_priority_symbol + orderListExportInfo.order_type + orderListExportInfo.order_line,
                                             dateTime)
                End If
                exportSuccessFile += String.Format(vbCrLf & "[{0}]", fileName)

                'CSV出力
                'チェックデジットのカラムをCSV出力対象外とする
                Dim excludedList As Integer() = New Integer() {}
                Lc.ConvertDataTableToCsv(csvExportInfoDt,
                                             ConfigurationManager.AppSettings("FS012_01_CSV_Export_FolderPass") + fileName,
                                             HEADERNAMESTR,
                                             excludedList,
                                             True, True)

                ' 3-5.5 オーダーステータス更新 
                fs012_01Logic.UpdateFS012_01UpdateOrderStatusFor15(connection, exportorderListInfo, Me.TerminalIdLabel.Text)

            Next

            If Not exportFlg Then
                MessageBox.Show(
                Mc.Messages("ZE00004"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = Mc.Messages("ZE00004")
            Else
                MessageBox.Show(
                    String.Format(Mc.Messages("FI00008"), exportSuccessFile),
                    "情報",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00008"), exportSuccessFile.Replace(vbCrLf, ""))

                Me.Init()
            End If

        Catch ex As Exception
            LogCommon.LogError(Mc.Messages("ZE00038"),
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                Mc.Messages("ZE00038"),
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = Mc.Messages("ZE00038")
        End Try

    End Sub

    ''' <summary>
    ''' 画面情報設定
    ''' </summary>
    ''' <param name="daboOrderList"></param>
    ''' <param name="hikidashiOrderList"></param>
    Private Sub SetOrderList(ByVal daboOrderKosokuList As EnumerableRowCollection,
                             ByVal daboOrderTahunsyuList As EnumerableRowCollection,
                             ByVal hojoOrderList As EnumerableRowCollection,
                             ByVal hikidashiOrderKosokuList As EnumerableRowCollection,
                             ByVal hikidashiOrderTahinsyuList As EnumerableRowCollection,
                             ByVal hikidashiOrderList As EnumerableRowCollection,
                             ByVal regraKousokuSyuzaiOrderList As EnumerableRowCollection,
                             ByVal regraKousokuHojoOrderList As EnumerableRowCollection,
                             ByVal gftTakousuHojoOrderList As EnumerableRowCollection,
                             ByVal regraTakousuSyuzaiOrderList As EnumerableRowCollection,
                             ByVal regraTakousuHojoOrderList As EnumerableRowCollection
                             )


        'ダボ(キャビ高速)
        Me.DaboKosokuSyorizumiLabel.Text = daboOrderKosokuList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        Me.DaboKosokuMisyoriLabel.Text = daboOrderKosokuList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        Me.DaboKosokuGokeiLabel.Text = daboOrderKosokuList.Cast(Of DataRow).Count()
        'ダボ(キャビ多品種)
        Me.DaboTahinsyuSyorizumiLabel.Text = daboOrderTahunsyuList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        Me.DaboTahinsyuMisyoriLabel.Text = daboOrderTahunsyuList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        Me.DaboTahinsyuGokeiLabel.Text = daboOrderTahunsyuList.Cast(Of DataRow).Count()
        '補助
        Me.HojoSyorizumiLabel.Text = hojoOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        Me.HojoMisyoriLabel.Text = hojoOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        Me.HojoGokeiLabel.Text = hojoOrderList.Cast(Of DataRow).Count()
        '引出(高速)
        Me.HikidashiKosokuSyorizumiLabel.Text = hikidashiOrderKosokuList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        Me.HikidashiKosokuMisyoriLabel.Text = hikidashiOrderKosokuList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        Me.HikidashiKosokuGokeiLabel.Text = hikidashiOrderKosokuList.Cast(Of DataRow).Count()
        '引出(多品種)
        Me.HikidashiTahinsyuSyorizumiLabel.Text = hikidashiOrderTahinsyuList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        Me.HikidashiTahinsyuMisyoriLabel.Text = hikidashiOrderTahinsyuList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        Me.HikidashiTahinsyuGokeiLabel.Text = hikidashiOrderTahinsyuList.Cast(Of DataRow).Count()
        '⑦レグラ高速主材
        Me.RegraKousokuSyuzaiSyorizumiLabel.Text = regraKousokuSyuzaiOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        Me.RegraKousokuSyuzaiMisyoriLabel.Text = regraKousokuSyuzaiOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        Me.RegraKousokuSyuzaiGokeiLabel.Text = regraKousokuSyuzaiOrderList.Cast(Of DataRow).Count()
        '⑧レグラ高速補助　未使用
        'Me.RegraKousokuHojoSyorizumiLabel.Text = regraKousokuHojoOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        'Me.RegraKousokuHojoMisyoriLabel.Text = regraKousokuHojoOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        'Me.RegraKousokuHojoGokeiLabel.Text = regraKousokuHojoOrderList.Cast(Of DataRow).Count()
        '⑨レグラ多工数補助
        Me.GftTakousuHojoSyorizumiLabel.Text = gftTakousuHojoOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        Me.GftTakousuHojoMisyoriLabel.Text = gftTakousuHojoOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        Me.GftTakousuHojoGokeiLabel.Text = gftTakousuHojoOrderList.Cast(Of DataRow).Count()
        '⑩レグラ多工数主材
        Me.RegraTaKousuSyuzaiSyorizumiLabel.Text = regraTakousuSyuzaiOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        Me.RegraTakousuSyuzaiMisyoriLabel.Text = regraTakousuSyuzaiOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        Me.RegraTakousuSyuzaiGokeiLabel.Text = regraTakousuSyuzaiOrderList.Cast(Of DataRow).Count()
        '⑪レグラ多工数主材
        Me.RegraTaKousuHojoSyorizumiLabel.Text = regraTakousuHojoOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        Me.RegraTaKousuHojoMisyoriLabel.Text = regraTakousuHojoOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        Me.RegraTaKousuHojoGokeiLabel.Text = regraTakousuHojoOrderList.Cast(Of DataRow).Count()
        '引出
        'Me.HikidashiSyorizumiLabel.Text = hikidashiOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        'Me.HikidashiMisyoriLabel.Text = hikidashiOrderList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        'Me.HikidashiGokeiLabel.Text = hikidashiOrderList.Cast(Of DataRow).Count()
        ''引出(手組)
        'Me.HikidashiTekumiSyorizumiLabel.Text = hikidashiOrderTekumiList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") <> "10").Count()
        'Me.HikidashiTekumiMisyoriLabel.Text = hikidashiOrderTekumiList.Cast(Of DataRow).Where(Function(x) x.Field(Of String)("order_status") = "10").Count()
        'Me.HikidashiTekumiGokeiLabel.Text = hikidashiOrderTekumiList.Cast(Of DataRow).Count()

    End Sub

    ''' <summary>
    ''' CSV出力情報格納クラスにデータ格納
    ''' </summary>
    ''' <param name="daboOrderList"></param>
    ''' <param name="hikidashiOrderList"></param>
    Private Sub SetOrderExportInfo(ByVal daboOrderKosokuList As EnumerableRowCollection,
                             ByVal daboOrderTahunsyuList As EnumerableRowCollection,
                             ByVal hojoOrderList As EnumerableRowCollection,
                             ByVal hikidashiOrderKosokuList As EnumerableRowCollection,
                             ByVal hikidashiOrderTahinsyuList As EnumerableRowCollection,
                             ByVal hikidashiOrderList As EnumerableRowCollection,
                             ByVal regraKousokuSyuzaiOrderList As EnumerableRowCollection,
                             ByVal regraKousokuHojoOrderList As EnumerableRowCollection,
                             ByVal gftTakousuHojoOrderList As EnumerableRowCollection,
                             ByVal regraTakousuSyuzaiOrderList As EnumerableRowCollection,
                             ByVal regraTakousuHojoOrderList As EnumerableRowCollection
                             )

        Dim orderListExportInfo As OrderListExportInfo = New OrderListExportInfo

        'ダボ(キャビ高速)
        orderListExportInfo.order_list = daboOrderKosokuList
        orderListExportInfo.order_priority_symbol = "B"
        orderListExportInfo.order_type = "主"
        orderListExportInfo.order_line = "GJ"
        orderNoList.Add(orderListExportInfo)

        orderListExportInfo = New OrderListExportInfo

        'ダボ(キャビ多品種)
        orderListExportInfo.order_list = daboOrderTahunsyuList
        orderListExportInfo.order_priority_symbol = "D"
        orderListExportInfo.order_type = "主"
        orderListExportInfo.order_line = "GX"
        orderNoList.Add(orderListExportInfo)

        orderListExportInfo = New OrderListExportInfo

        '補助
        orderListExportInfo.order_list = hojoOrderList
        orderListExportInfo.order_priority_symbol = "D"
        orderListExportInfo.order_type = "補"
        orderListExportInfo.order_line = "GJ"
        orderNoList.Add(orderListExportInfo)

        orderListExportInfo = New OrderListExportInfo

        '引出(高速)
        orderListExportInfo.order_list = hikidashiOrderKosokuList
        orderListExportInfo.order_priority_symbol = "C"
        orderListExportInfo.order_type = "引"
        orderListExportInfo.order_line = "GJ"
        orderNoList.Add(orderListExportInfo)

        orderListExportInfo = New OrderListExportInfo

        '引出(多品種)
        orderListExportInfo.order_list = hikidashiOrderTahinsyuList
        orderListExportInfo.order_priority_symbol = "C"
        orderListExportInfo.order_type = "引"
        orderListExportInfo.order_line = "GX"
        orderNoList.Add(orderListExportInfo)

        orderListExportInfo = New OrderListExportInfo

        '⑦レグラ高速主材
        orderListExportInfo.order_list = regraKousokuSyuzaiOrderList
        orderListExportInfo.order_priority_symbol = "B"
        orderListExportInfo.order_type = "主"
        orderListExportInfo.order_line = "LS"
        orderNoList.Add(orderListExportInfo)

        orderListExportInfo = New OrderListExportInfo

        '⑧レグラ高速補助　未使用
        'orderListExportInfo.order_list = regraKousokuHojoOrderList
        'orderListExportInfo.order_priority_symbol = "D"
        'orderListExportInfo.order_type = "補"
        'orderListExportInfo.order_line = "LJ"
        'orderNoList.Add(orderListExportInfo)

        'orderListExportInfo = New OrderListExportInfo

        '⑨レグラ多工数補助
        orderListExportInfo.order_list = gftTakousuHojoOrderList
        orderListExportInfo.order_priority_symbol = "D"
        orderListExportInfo.order_type = "補"
        orderListExportInfo.order_line = "GX"
        orderNoList.Add(orderListExportInfo)
        'orderListExportInfo = New OrderListExportInfo

        orderListExportInfo = New OrderListExportInfo

        '⑩(レグラ多工数主材)
        orderListExportInfo.order_list = regraTakousuSyuzaiOrderList
        orderListExportInfo.order_priority_symbol = "B"
        orderListExportInfo.order_type = "主"
        orderListExportInfo.order_line = "LX"
        orderNoList.Add(orderListExportInfo)

        orderListExportInfo = New OrderListExportInfo
        '⑪(レグラ多工数主材)
        orderListExportInfo.order_list = regraTakousuHojoOrderList
        orderListExportInfo.order_priority_symbol = "B"
        orderListExportInfo.order_type = "ホ"
        orderListExportInfo.order_line = "LX"
        orderNoList.Add(orderListExportInfo)

        '引出(レグラ多品種)
        'orderListExportInfo.order_list = hikidashiOrderList
        'orderListExportInfo.order_priority_symbol = "C"
        'orderListExportInfo.order_type = "引"
        'orderListExportInfo.order_line = "LX"
        'orderNoList.Add(orderListExportInfo)

        ''引出
        'orderListExportInfo.order_list = hikidashiOrderList
        'orderListExportInfo.order_priority_symbol = "C"
        'orderListExportInfo.order_type = "引"
        'orderListExportInfo.order_line = "KH"
        'orderNoList.Add(orderListExportInfo)

        'orderListExportInfo = New OrderListExportInfo

        ''引出(手組)
        'orderListExportInfo.order_list = hikidashiOrderTekumiList
        'orderListExportInfo.order_priority_symbol = "C"
        'orderListExportInfo.order_type = "引"
        'orderListExportInfo.order_line = "KT"
        'orderNoList.Add(orderListExportInfo)

    End Sub

    ''' <summary>
    ''' CSV出力用データテーブル作成
    ''' </summary>
    ''' <returns></returns>
    Private Function CreateCsvExportInfoDt() As DataTable
        Dim csvExportInfoDt As DataTable = New DataTable

        csvExportInfoDt.Columns.Add("Xsize", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("Ysize", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sunpou", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("mokume_houkou", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("cab_color_name", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("order_no", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("item_name", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("cad_drawing_no", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("totteVariationNo", Type.GetType("System.String")) 'sub6
        csvExportInfoDt.Columns.Add("line_color_name", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("cab_item_No", Type.GetType("System.String")) 'sub4
        csvExportInfoDt.Columns.Add("ek_no", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("sales_order_no", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("shukka_date", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("order_subject", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("comment", Type.GetType("System.String")) 'comment_1,comment_2
        csvExportInfoDt.Columns.Add("koBumon", Type.GetType("System.String")) '製造オーダー．部門コード
        csvExportInfoDt.Columns.Add("bumon_name", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("koguchi_color_name", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("seizo_week", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("koguchi_color_code", Type.GetType("System.String")) 'sub5
        csvExportInfoDt.Columns.Add("chakkoujun", Type.GetType("System.String")) 'sub3
        csvExportInfoDt.Columns.Add("dabo_umu", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("location_no", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("parts_group_code", Type.GetType("System.String"))
        csvExportInfoDt.Columns.Add("oya_bumon_code", Type.GetType("System.String"))

        Return csvExportInfoDt

    End Function

    ''' <summary>
    ''' CSV出力用データテーブル値セット
    ''' </summary>
    ''' <param name="fl003Data"></param>
    ''' <param name="cutDataDs"></param>
    ''' <param name="daboZumenDataDs"></param>
    ''' <param name="dataTable"></param>
    ''' <param name="bumonCd"></param>
    ''' <returns></returns>
    Private Function SetCsvExportInfoDt(ByVal csvData As CsvInfo,
                                        ByVal dataTable As DataTable) As DataRow
        Dim row As DataRow = dataTable.NewRow

        row("Xsize") = csvData.Xsize
        row("Ysize") = csvData.Ysize
        row("sunpou") = csvData.sunpou
        row("mokume_houkou") = csvData.mokume_houkou
        row("cab_color_name") = csvData.cab_color_name
        row("order_no") = csvData.order_no
        row("item_name") = csvData.item_name
        row("cad_drawing_no") = csvData.cad_drawing_no
        row("totteVariationNo") = csvData.totteVariationNo
        row("line_color_name") = csvData.line_color_name
        row("cab_item_No") = csvData.cab_item_No
        row("ek_no") = csvData.ek_no
        row("sales_order_no") = csvData.sales_order_no
        row("shukka_date") = csvData.shukka_date
        row("order_subject") = csvData.order_subject
        row("comment") = csvData.comment
        row("koBumon") = csvData.koBumon
        row("bumon_name") = csvData.bumon_name
        row("koguchi_color_name") = csvData.koguchi_color_name
        row("seizo_week") = csvData.seizo_week
        row("koguchi_color_code") = csvData.koguchi_color_code
        row("chakkoujun") = csvData.chakkoujun
        row("dabo_umu") = csvData.dabo_umu
        row("location_no") = csvData.location_no
        row("parts_group_code") = csvData.parts_group_code
        row("oya_bumon_code") = csvData.oya_bumon_code

        Return row

    End Function

    ''' <summary>
    ''' CSV出力情報格納クラス
    ''' </summary>
    Private Class OrderListExportInfo

        ''' <summary>
        ''' オーダー情報
        ''' </summary>
        ''' <returns></returns>
        Public Property order_list As EnumerableRowCollection

        ''' <summary>
        ''' ファイル名用オーダー種別名称(主:主材  補:補助部材  引:引出部材)
        ''' </summary>
        ''' <returns></returns>
        Public Property order_type As String

        ''' <summary>
        ''' ファイル名用オーダー優先度記号(A:特急　通常は使用しない  B:主材(GFTダボA)  C:引出部材(ダボ・カスタム)  D:補助部材・主材(GFTダボB))
        ''' </summary>
        ''' <returns></returns>
        Public Property order_priority_symbol As String

        ''' <summary>
        ''' ファイル名用オーダーライン(GJ:GFTダボA  GX:GFTダボB  KH:カスタム（インジェクション・ダボ）  KT:カスタム（手組）)
        ''' </summary>
        ''' <returns></returns>
        Public Property order_line As String

    End Class

    Private Class CsvInfo

        Public Property Xsize As String
        Public Property Ysize As String
        Public Property sunpou As String
        Public Property mokume_houkou As String
        Public Property cab_color_name As String
        Public Property order_no As String
        Public Property item_name As String
        Public Property cad_drawing_no As String
        Public Property totteVariationNo As String
        Public Property line_color_name As String
        Public Property cab_item_No As String
        Public Property ek_no As String
        Public Property sales_order_no As String
        Public Property shukka_date As String
        Public Property order_subject As String
        Public Property comment As String
        Public Property koBumon As String
        Public Property bumon_name As String
        Public Property koguchi_color_name As String
        Public Property seizo_week As String
        Public Property koguchi_color_code As String
        Public Property chakkoujun As String
        Public Property dabo_umu As String
        Public Property location_no As String
        Public Property parts_group_code As String
        Public Property oya_bumon_code As String
    End Class


End Class
