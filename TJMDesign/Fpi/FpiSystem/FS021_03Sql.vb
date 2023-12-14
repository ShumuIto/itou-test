Public Class FS021_03Sql

    ''' <summary>
    ''' FS021_03シンク品番用クエリ生成メソッド
    ''' 選択用のデータセットを取得する。
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03SinkmstQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT '' AS sink_no")
            .AppendLine("UNION ")
            .AppendLine("SELECT DISTINCT sink_no ")
            .AppendLine("FROM m_sink")
            .AppendLine("ORDER BY sink_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS021_03仕上げカラー用クエリ生成メソッド
    ''' 選択用のデータセットを取得する。
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03ShiageColorQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT C.color_no AS shiage_color_no")
            .AppendLine(",C.color_name AS shiage_color_name")
            .AppendLine("FROM")
            .AppendLine("m_shiage_color as C   --C.仕上げ用カラーマスタ")
            .AppendLine("WHERE chushi_flag<>'1'")
            .AppendLine("ORDER BY C.color_name")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS021_03基材種クエリ生成メソッド
    ''' 選択用のデータセットを取得する。
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03KizaisyumQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT kizai_syu")
            .AppendLine("FROM ")
            .AppendLine("m_kizai_syu    --基材種カラーマスタ")
            .AppendLine("ORDER BY kizai_syu")
        End With

        Return query
    End Function

    Public Function CreateFS021_03ABSZokuseiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT '' AS abs_zokusei")
            .AppendLine("UNION ")
            .AppendLine("SELECT DISTINCT abs_zokusei")
            .AppendLine("FROM ")
            .AppendLine("m_abs_zokusei    --ABS属性マスタ")
            .AppendLine("ORDER BY abs_zokusei")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS021_02基材種クエリ生成メソッド
    ''' 選択用のデータセットを取得する。
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03ABSZokuseiGetQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT abs_front_color,abs_back_color,abs_left_color,abs_right_color")
            .AppendLine("FROM ")
            .AppendLine("m_abs_zokusei    --ABS属性マスタ")
            .AppendLine("WHERE abs_zokusei = @REPLACE1")
            .AppendLine("ORDER BY abs_zokusei")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS021_03オーダーステータスクエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03OrderStatusQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT order_status")
            .AppendLine("FROM t_seizo_order")
            .AppendLine("WHERE order_no=@REPLACE1")
        End With

        Return query
    End Function


    ''' <summary>
    ''' FS021_03基材種用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03KizaisyuQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT kizai_syu")
            .AppendLine("FROM m_item")
            .AppendLine("WHERE item_no=@REPLACE1")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS021_03 m_item情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03IteminfoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT kizai_syu, main_t")
            .AppendLine("FROM m_item")
            .AppendLine("WHERE item_no=@REPLACE1")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS021_03カット属性用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03CutzokuseiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT cut_zokusei")
            .AppendLine("FROM m_item")
            .AppendLine("WHERE item_no=@REPLACE1")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS021_03縁厚用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03FuchiatsuQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ISNULL(SUM(sashihiki_value),0) sumSashihiki FROM (")
            .AppendLine("SELECT TOP 1 sashihiki_value")
            .AppendLine("FROM v_kizai_fuchi_atsu_sashihiki_value")
            .AppendLine("WHERE line_color_no=@REPLACE2")
            .AppendLine("AND kizai_shubetsu=@REPLACE1")
            .AppendLine("AND backer=@REPLACE3")
            .AppendLine("AND ABS_flg=@REPLACE6")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT TOP 1 sashihiki_value")
            .AppendLine("FROM v_kizai_fuchi_atsu_sashihiki_value")
            .AppendLine("WHERE line_color_no=@REPLACE4")
            .AppendLine("AND kizai_shubetsu=@REPLACE1")
            .AppendLine("AND backer=@REPLACE5")
            .AppendLine("AND ABS_flg=@REPLACE7")
            .AppendLine(") AS vKizai")
        End With

        Return query
    End Function


    ''' <summary>
    ''' FS021_03縁厚用ABSチェッククエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03FuchiatsuAbsCheckQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT sashihiki_value")
            .AppendLine("FROM v_kizai_fuchi_atsu_sashihiki_value")
            .AppendLine("WHERE line_color_no=@REPLACE2")
            .AppendLine("AND kizai_shubetsu=@REPLACE1")
            .AppendLine("AND backer=@REPLACE3")
            .AppendLine("AND ABS_flg=@REPLACE4")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS021_03親ワークトップ加工情報用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03OyaWorktopQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" O.sink_1")
            .AppendLine(",O.sink_1_lw")
            .AppendLine(",O.sink_1_rw")
            .AppendLine(",O.sink_1_fd")
            .AppendLine(",O.sink_2")
            .AppendLine(",O.sink_2_lw")
            .AppendLine(",O.sink_2_rw")
            .AppendLine(",O.sink_2_fd")
            .AppendLine(",O.cooktop")
            .AppendLine(",O.j_osu")
            .AppendLine(",O.j_mesu")
            .AppendLine(",O.bj_osu")
            .AppendLine(",O.bj_mesu")
            .AppendLine(",O.sj")
            .AppendLine(",O.tome")
            .AppendLine(",O.kirikaki")
            .AppendLine(",O.hoka_ana")
            .AppendLine(",O.daen")
            .AppendLine(",O.tebari")
            .AppendLine(",O.cut_zokusei")
            .AppendLine("FROM t_worktop_info_oya AS O")
            .AppendLine("WHERE O.order_no=@REPLACE1")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS021_03子ワークトップ加工情報用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03KoaWorktopQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" K.kizai_syu")
            .AppendLine(",K.main_l")
            .AppendLine(",K.main_d")
            .AppendLine(",K.main_t")
            .AppendLine(",K.omote_color")
            .AppendLine(",K.ura_color")
            .AppendLine(",K.mokume")
            .AppendLine(",CASE WHEN K.mokume=0 THEN 'タテ（無地）' ELSE 'ヨコ' END AS mokume_name")
            .AppendLine(",K.front_backer")
            .AppendLine(",K.back_backer")
            .AppendLine(",K.left_backer")
            .AppendLine(",K.right_backer")
            .AppendLine(",K.front_color")
            .AppendLine(",K.back_color")
            .AppendLine(",K.left_color")
            .AppendLine(",K.right_color")
            .AppendLine(",ISNULL(C1.color_name,'') AS front_color_name")
            .AppendLine(",ISNULL(C2.color_name,'') AS back_color_name")
            .AppendLine(",ISNULL(C3.color_name,'') AS left_color_name")
            .AppendLine(",ISNULL(C4.color_name,'') AS right_color_name")
            .AppendLine(",ISNULL(C5.color_name,'') AS omote_color_name")
            .AppendLine(",ISNULL(C6.color_name,'') AS ura_color_name")

            'ABS属性
            .AppendLine(",K.abs_zokusei")
            .AppendLine(",K.abs_front_color")
            .AppendLine(",K.abs_back_color")
            .AppendLine(",K.abs_left_color")
            .AppendLine(",K.abs_right_color")

            .AppendLine("FROM t_worktop_info_ko K")
            .AppendLine("LEFT OUTER JOIN m_shiage_color as C1 ")
            .AppendLine("ON K.front_color=C1.color_no")
            .AppendLine("LEFT OUTER JOIN m_shiage_color as C2 ")
            .AppendLine("ON K.back_color=C2.color_no")
            .AppendLine("LEFT OUTER JOIN m_shiage_color as C3 ")
            .AppendLine("ON K.left_color=C3.color_no")
            .AppendLine("LEFT OUTER JOIN m_shiage_color as C4 ")
            .AppendLine("ON K.right_color=C4.color_no")
            .AppendLine("LEFT OUTER JOIN m_shiage_color as C5 ")
            .AppendLine("ON K.omote_color=C5.color_no")
            .AppendLine("LEFT OUTER JOIN m_shiage_color as C6 ")
            .AppendLine("ON K.ura_color=C6.color_no")
            .AppendLine("WHERE K.order_no=@REPLACE1")
        End With
        Return query
    End Function

    ''' <summary>
    '''  FS021_03用子orderno 製造オーダー更新sql生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03UpdateSeizoorderNonQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order")
            .AppendLine("SET ")
            .AppendLine("  @REPLACE4              --オーダー状況")
            .AppendLine("  @REPLACE5            --SW図面番号(子)")
            .AppendLine("  , start_date = @REPLACE1          --指示日付")
            .AppendLine("  , last_update_time = @REPLACE1    --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE2 --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine("  order_no = @REPLACE3              --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FS021_03用親Orderno 製造オーダー更新sql生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03UpdateSeizoorderOyaNonQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order")
            .AppendLine("SET  ")
            .AppendLine("  @REPLACE4            --オーダー状況")
            .AppendLine("  @REPLACE5            --SW図面番号(親)")
            .AppendLine("  , start_date = @REPLACE1          --指示日付")
            .AppendLine("  , last_update_time = @REPLACE1    --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE2 --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine("  order_no = @REPLACE3              --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FS021_03用親ワークトップ加工情報更新sql生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03UpdateOyaworktopNonQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_worktop_info_oya")
            .AppendLine("SET sink_1 = @REPLACE02 --'KHB800HL-10'")
            .AppendLine(" ,sink_1_lw = @REPLACE03 --'542.0'")
            .AppendLine(" ,sink_1_rw = @REPLACE04 --'542.0'")
            .AppendLine(" ,sink_1_fd = @REPLACE05 --'83.0'")
            .AppendLine(" ,sink_2  = @REPLACE06 --''")
            .AppendLine(" ,sink_2_lw = @REPLACE07 --'0.0'")
            .AppendLine(" ,sink_2_rw = @REPLACE08 --'0.0'")
            .AppendLine(" ,sink_2_fd = @REPLACE09 --'0.0'")
            .AppendLine(" ,cooktop=@REPLACE10 --0")
            .AppendLine(" ,j_osu=@REPLACE11 --0")
            .AppendLine(" ,j_mesu=@REPLACE12 --0")
            .AppendLine(" ,bj_osu=@REPLACE13 --0")
            .AppendLine(" ,bj_mesu=@REPLACE14 --0")
            .AppendLine(" ,sj=@REPLACE15 --0")
            .AppendLine(" ,tome=@REPLACE16 --0")
            .AppendLine(" ,kirikaki=@REPLACE17 --0")
            .AppendLine(" ,hoka_ana=@REPLACE18 --0")
            .AppendLine(" ,daen=@REPLACE19 --0")
            .AppendLine(" ,tebari=@REPLACE20 --0")
            .AppendLine(" ,cut_zokusei=@REPLACE21 --0")
            .AppendLine(" ,last_update_time=@REPLACE22 --更新日時")
            .AppendLine(" ,last_update_user_id=@REPLACE23 --更新ユーザーID")
            .AppendLine(" WHERE order_no=@REPLACE01 --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FS021_03用子ワークトップ加工情報更新sql生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03UpdateKoworktopNonQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_worktop_info_ko")
            .AppendLine("SET kizai_syu=@REPLACE02 --'NPB38'")
            .AppendLine(",main_l=@REPLACE03 --1500.0")
            .AppendLine(",main_d=@REPLACE04 --900.0")
            .AppendLine(",main_t=@REPLACE05 --39.6")
            .AppendLine(",omote_color=@REPLACE06 --'15'")
            .AppendLine(",ura_color=@REPLACE07 --'15'")
            .AppendLine(",front_backer=@REPLACE08 --2")
            .AppendLine(",back_backer=@REPLACE09 --2")
            .AppendLine(",left_backer=@REPLACE10 --2")
            .AppendLine(",right_backer=@REPLACE11 --2")
            .AppendLine(",front_color=@REPLACE12 --'5G'")
            .AppendLine(",back_color=@REPLACE13 --'5G'")
            .AppendLine(",left_color=@REPLACE14 --'5G'")
            .AppendLine(",right_color=@REPLACE15 --'5G'")
            .AppendLine(",mokume=@REPLACE16 --0")
            .AppendLine(",calc_h=@REPLACE17 --0.000")
            .AppendLine(",calc_w=@REPLACE18 --0.000")
            .AppendLine(",input_status=1")
            .AppendLine(",last_update_time=@REPLACE19")
            .AppendLine(",last_update_user_id=@REPLACE20")
            'ABS属性
            .AppendLine(",abs_zokusei=@REPLACE21")
            .AppendLine(",abs_front_color=@REPLACE22")
            .AppendLine(",abs_back_color=@REPLACE23")
            .AppendLine(",abs_left_color=@REPLACE24")
            .AppendLine(",abs_right_color=@REPLACE25")
            .AppendLine("WHERE order_no=@REPLACE01 --'E103664960'")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FS021_03用親ワークトップ加工情報作成sql生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03InsertOyaworktopNonQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO  t_worktop_info_oya(")
            .AppendLine(" order_no,sink_1,sink_1_lw,sink_1_rw,sink_1_fd,sink_2,sink_2_lw,sink_2_rw,sink_2_fd")
            .AppendLine(" ,cooktop,j_osu,j_mesu,bj_osu,bj_mesu,sj,tome,kirikaki,hoka_ana,daen,tebari,cut_zokusei")
            .AppendLine(" ,calc_shinx,calc_0m,calc_11m,creation_time,creation_user_id,last_update_time,last_update_user_id)")
            .AppendLine(" VALUES(@REPLACE01")
            .AppendLine(" ,@REPLACE02")
            .AppendLine(" ,@REPLACE03")
            .AppendLine(" ,@REPLACE04")
            .AppendLine(" ,@REPLACE05")
            .AppendLine(" ,@REPLACE06")
            .AppendLine(" ,@REPLACE07")
            .AppendLine(" ,@REPLACE08")
            .AppendLine(" ,@REPLACE09")
            .AppendLine(" ,@REPLACE10")
            .AppendLine(" ,@REPLACE11")
            .AppendLine(" ,@REPLACE12")
            .AppendLine(" ,@REPLACE13")
            .AppendLine(" ,@REPLACE14")
            .AppendLine(" ,@REPLACE15")
            .AppendLine(" ,@REPLACE16")
            .AppendLine(" ,@REPLACE17")
            .AppendLine(" ,@REPLACE18")
            .AppendLine(" ,@REPLACE19")
            .AppendLine(" ,@REPLACE20")
            .AppendLine(" ,@REPLACE21")
            .AppendLine(" ,0,0,0.0")
            .AppendLine(" ,@REPLACE22")
            .AppendLine(" ,@REPLACE23")
            .AppendLine(" ,@REPLACE22")
            .AppendLine(" ,@REPLACE23)")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FS021_03用子ワークトップ加工情報作成sql生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS021_03InsertKoworktopNonQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine(" INSERT INTO t_worktop_info_ko(")
            .AppendLine(" order_no,kizai_syu,main_l,main_d,main_t,omote_color,ura_color")
            .AppendLine(",front_backer,back_backer,left_backer,right_backer")
            .AppendLine(",front_color,back_color,left_color,right_color,mokume,calc_h,calc_w,input_status")
            .AppendLine(",creation_time,creation_user_id,last_update_time,last_update_user_id)")
            .AppendLine(" VALUES(@REPLACE01 --'E103664960'")
            .AppendLine(",@REPLACE02 --'NPB38'")
            .AppendLine(",@REPLACE03 --1500.0")
            .AppendLine(",@REPLACE04 --900.0")
            .AppendLine(",@REPLACE05 --39.6")
            .AppendLine(",@REPLACE06 --'5G'")
            .AppendLine(",@REPLACE07 --'5G'")
            .AppendLine(",@REPLACE08 --2")
            .AppendLine(",@REPLACE09 --2")
            .AppendLine(",@REPLACE10 --2")
            .AppendLine(",@REPLACE11 --2")
            .AppendLine(",@REPLACE12 --'5G'")
            .AppendLine(",@REPLACE13 --'5G'")
            .AppendLine(",@REPLACE14 --'5G'")
            .AppendLine(",@REPLACE15 --'5G'")
            .AppendLine(",@REPLACE16 --0")
            .AppendLine(",@REPLACE17 --0.000")
            .AppendLine(",@REPLACE18 --0.000")
            .AppendLine(",1")
            .AppendLine(",@REPLACE19 --作成日時")
            .AppendLine(",@REPLACE20 --作成ユーザーID")
            .AppendLine(",@REPLACE19 --更新日時")
            .AppendLine(",@REPLACE20) --更新ユーザーID")
        End With

        Return query
    End Function

    ''' <summary>
    ''' SINK_CSV用クエリ生成メソッド
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS021CSVQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine(" --一時テーブル作成 #SINK_COUNT")
            .AppendLine("CREATE TABLE #SINK_COUNT (")
            .AppendLine("  oya_order_no   VARCHAR(10) ")
            .AppendLine("  ,COUNTRY INT")
            .AppendLine("  )")
            .AppendLine(" ")
            .AppendLine(" --一時テーブル作成 #SHINK_MAIN_L")
            .AppendLine("CREATE TABLE #SINK_MAIN_L (")
            .AppendLine("  oya_order_no VARCHAR(10) ")
            .AppendLine("  ,order_item_code  VARCHAR(18) ")
            .AppendLine("  ,main_l DECIMAL(5, 1) ")
            .AppendLine("  ,main_d DECIMAL(5, 1) ")
            .AppendLine("  ,main_t DECIMAL(4, 1) ")
            .AppendLine("  ,kizai_syu NVARCHAR(5) ")
            .AppendLine("  ,omote_color_name NVARCHAR(50) ")
            .AppendLine("  ,ura_color_name NVARCHAR(50) ")
            .AppendLine("  )")
            .AppendLine(" ")
            .AppendLine(" --一時テーブルにデータ挿入")
            .AppendLine(" --データカウント用")
            .AppendLine("INSERT INTO #SINK_COUNT")
            .AppendLine("SELECT twio.order_no AS oya_order_no")
            .AppendLine("   ,COUNT(twio.order_no) AS 件数")
            .AppendLine("FROM t_worktop_info_oya twio")
            .AppendLine("INNER JOIN t_seizo_order tso")
            .AppendLine("   ON tso.oya_order_no = twio.order_no")
            .AppendLine("INNER JOIN t_worktop_info_ko twik")
            .AppendLine("   ON twik.order_no = tso.order_no")
            .AppendLine("WHERE tso.order_status = @REPLACE2")
            .AppendLine("GROUP BY twio.order_no")
            .AppendLine("ORDER BY twio.order_no")
            .AppendLine(" ")
            .AppendLine(" --主要データ用")
            .AppendLine("INSERT INTO #SINK_MAIN_L")
            .AppendLine("SELECT twio.order_no")
            .AppendLine("   ,som.order_item_code")
            .AppendLine("   ,twik.main_l")
            .AppendLine("   ,twik.main_d")
            .AppendLine("   ,twik.main_t")
            .AppendLine("   ,twik.kizai_syu")
            .AppendLine("   ,msco.color_name")
            .AppendLine("   ,mscu.color_name")
            .AppendLine("FROM t_worktop_info_oya twio")
            .AppendLine("INNER JOIN t_seizo_order tso")
            .AppendLine("   ON twio.order_no = tso.oya_order_no")
            .AppendLine("INNER JOIN t_worktop_info_ko twik")
            .AppendLine("   ON tso.order_no = twik.order_no")
            .AppendLine("INNER JOIN m_shiage_color msco")
            .AppendLine("   ON twik.omote_color = msco.color_no")
            .AppendLine("INNER JOIN m_shiage_color mscu")
            .AppendLine("   ON twik.ura_color = mscu.color_no")
            .AppendLine("INNER JOIN t_sales_order_meisai  som")
            .AppendLine("   ON som.sales_order_no = tso.sales_order_no")
            .AppendLine("   AND som.sales_order_gyo=tso.sales_order_gyo")
            .AppendLine("WHERE twio.order_no = @REPLACE1")
            .AppendLine("ORDER BY twio.order_no")
            .AppendLine(" ")
            .AppendLine(" --データ抽出")
            .AppendLine("SELECT sc.oya_order_no as order_no")
            .AppendLine(",(")
            .AppendLine("SELECT TOP (1) order_item_code")
            .AppendLine("FROM #SINK_MAIN_L")
            .AppendLine("WHERE oya_order_no = sc.oya_order_no")
            .AppendLine("ORDER BY main_l DESC")
            .AppendLine(") AS hinban")
            .AppendLine(",(")
            .AppendLine("SELECT TOP (1) main_l")
            .AppendLine("FROM #SINK_MAIN_L")
            .AppendLine("WHERE oya_order_no = sc.oya_order_no")
            .AppendLine("ORDER BY main_l DESC")
            .AppendLine(") AS main_l")
            .AppendLine(",(")
            .AppendLine("SELECT TOP (1) main_d")
            .AppendLine("FROM #SINK_MAIN_L")
            .AppendLine("WHERE oya_order_no = sc.oya_order_no")
            .AppendLine("ORDER BY main_d DESC")
            .AppendLine(") AS main_d")
            .AppendLine(",(")
            .AppendLine("SELECT TOP (1) main_t")
            .AppendLine("FROM #SINK_MAIN_L")
            .AppendLine("WHERE oya_order_no = sc.oya_order_no")
            .AppendLine("ORDER BY main_l DESC")
            .AppendLine(") AS main_t1")
            .AppendLine(",(")
            .AppendLine(" CASE")
            .AppendLine(" WHEN sc.COUNTRY = '1'")
            .AppendLine("    THEN '0'")
            .AppendLine(" ELSE (")
            .AppendLine(" SELECT TOP (1) main_t")
            .AppendLine(" FROM #SINK_MAIN_L")
            .AppendLine(" WHERE oya_order_no = sc.oya_order_no")
            .AppendLine(" ORDER BY main_l ASC")
            .AppendLine(" )")
            .AppendLine(" END")
            .AppendLine(" ) AS main_t2")
            .AppendLine(",(")
            .AppendLine(" CASE")
            .AppendLine(" WHEN sc.COUNTRY = '1'")
            .AppendLine(" THEN (")
            .AppendLine("    SELECT kizai_syu")
            .AppendLine("    FROM #SINK_MAIN_L")
            .AppendLine("    WHERE oya_order_no = sc.oya_order_no")
            .AppendLine("    )")
            .AppendLine(" ELSE (")
            .AppendLine("    SELECT TOP (1) kizai_syu")
            .AppendLine("    FROM #SINK_MAIN_L")
            .AppendLine("    WHERE oya_order_no = sc.oya_order_no")
            .AppendLine("    ORDER BY main_l DESC")
            .AppendLine("    )")
            .AppendLine(" END")
            .AppendLine(" ) AS kizai_syu_1")
            .AppendLine(",(")
            .AppendLine(" CASE")
            .AppendLine(" WHEN sc.COUNTRY = '1'")
            .AppendLine(" THEN ''")
            .AppendLine(" ELSE (")
            .AppendLine("    SELECT TOP (1) kizai_syu")
            .AppendLine("    FROM #SINK_MAIN_L")
            .AppendLine("    WHERE oya_order_no = sc.oya_order_no")
            .AppendLine("    ORDER BY main_l ASC")
            .AppendLine("    )")
            .AppendLine(" END")
            .AppendLine(" ) AS kizai_syu_2")
            .AppendLine(",(")
            .AppendLine(" SELECT TOP (1) omote_color_name")
            .AppendLine(" FROM #SINK_MAIN_L")
            .AppendLine(" WHERE oya_order_no = sc.oya_order_no")
            .AppendLine(" ORDER BY main_l DESC")
            .AppendLine(" ) AS omote_color")
            .AppendLine(",(")
            .AppendLine(" SELECT TOP (1) ura_color_name")
            .AppendLine(" FROM #SINK_MAIN_L")
            .AppendLine(" WHERE oya_order_no = sc.oya_order_no")
            .AppendLine(" ORDER BY main_l DESC")
            .AppendLine(" ) AS ura_color")
            .AppendLine(",twio.sink_1")
            .AppendLine(",CONVERT(NVARCHAR(10), twio.sink_1_lw) AS sink_1_lw")
            .AppendLine(",CONVERT(NVARCHAR(10), twio.sink_1_rw) AS sink_1_rw")
            .AppendLine(",CONVERT(NVARCHAR(10), twio.sink_1_fd) AS sink_1_fd")
            .AppendLine(",twio.sink_2")
            .AppendLine(",CONVERT(NVARCHAR(10), twio.sink_2_lw) AS sink_2_lw")
            .AppendLine(",CONVERT(NVARCHAR(10), twio.sink_2_rw) AS sink_2_rw")
            .AppendLine(",CONVERT(NVARCHAR(10), twio.sink_2_fd) AS sink_2_fd")
            .AppendLine("FROM #SINK_COUNT sc")
            .AppendLine("INNER JOIN t_worktop_info_oya twio")
            .AppendLine("   ON sc.oya_order_no = twio.order_no")
            .AppendLine("WHERE sc.oya_order_no = @REPLACE1")
            .AppendLine("ORDER BY sc.oya_order_no")

        End With
        Return query
    End Function

    ''' <summary>
    ''' HOMAG_CSV用クエリ生成メソッド
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS021HomagCSVQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--変数宣言  ")
            .AppendLine("DECLARE @index INTEGER")
            .AppendLine("--一時テーブル")
            .AppendLine("CREATE TABLE [dbo].[#t_worktop_for_csv] (")
            .AppendLine("[order_no] [nvarchar](10) NOT NULL")
            .AppendLine(",[kizai_syu] [nvarchar](5) NULL")
            .AppendLine(",[tsuika_para2] [nvarchar](50) NULL")
            .AppendLine(",[tsuika_para3] [nvarchar](50) NULL")
            .AppendLine(",[main_L] [decimal](5, 1) NULL")
            .AppendLine(",[main_D] [decimal](5, 1) NULL")
            .AppendLine(",[main_T] [decimal](4, 1) NULL")
            .AppendLine(",[maisu] [int] NULL")
            .AppendLine(",[data_hozon_kikan] [int] NULL")
            .AppendLine(",[pass] [int] NOT NULL")
            .AppendLine(",[okuri_sokudo] [int] NULL")
            .AppendLine(",[orientation1] [int] NULL")
            .AppendLine(",[offset] [int] NULL")
            .AppendLine(",[edgemacro] [nvarchar](14) NULL")
            .AppendLine(",[machine_P] [nvarchar](7) NULL")
            .AppendLine(") ON [PRIMARY]")
            .AppendLine("--ループ用変数を初期化  ")
            .AppendLine("SET @index = 1 ")
            .AppendLine("WHILE @index < 9 ")
            .AppendLine("BEGIN")
            .AppendLine("    INSERT INTO #t_worktop_for_csv")
            .AppendLine("    SELECT twik.[order_no]")
            .AppendLine("      ,twik.[kizai_syu] AS 追加パラメータ１")
            .AppendLine("      ,''")
            .AppendLine("      ,''")
            .AppendLine("      ,twik.[main_l] AS 部材仕上がり長さ")
            .AppendLine("      ,twik.[main_d] AS 部材仕上がり巾")
            .AppendLine("      ,mf.main_t AS 部材厚み")
            .AppendLine("      ,'1'")
            .AppendLine("      ,'5'")
            .AppendLine("      ,@index AS パス")
            .AppendLine("      ,'18'")
            .AppendLine("      ,CASE ")
            .AppendLine("          WHEN @index IN (")
            .AppendLine("                '1'")
            .AppendLine("               ,'5'")
            .AppendLine("                )")
            .AppendLine("               THEN '90'")
            .AppendLine("          WHEN @index IN (")
            .AppendLine("                '2'")
            .AppendLine("               ,'6'")
            .AppendLine("                )")
            .AppendLine("               THEN '270'")
            .AppendLine("          WHEN @index IN (")
            .AppendLine("                '3'")
            .AppendLine("               ,'7'")
            .AppendLine("                )")
            .AppendLine("               THEN '0'")
            .AppendLine("          WHEN @index IN (")
            .AppendLine("                '4'")
            .AppendLine("               ,'8'")
            .AppendLine("                )")
            .AppendLine("               THEN '180'")
            .AppendLine("          END")
            .AppendLine("      ,'2'")
            .AppendLine("      ,''")
            .AppendLine("      ,''")
            .AppendLine("    FROM [t_worktop_info_ko] twik")
            .AppendLine("    INNER JOIN t_seizo_order tso")
            .AppendLine("        ON twik.order_no = tso.order_no")
            .AppendLine("    INNER JOIN m_fuchi mf")
            .AppendLine("        ON twik.kizai_syu = mf.kizai_syu")
            .AppendLine("    WHERE (twik.front_backer <> 0")
            .AppendLine("        OR twik.back_backer <> 0")
            .AppendLine("        OR twik.left_backer <> 0")
            .AppendLine("        OR twik.right_backer <> 0)")
            .AppendLine("        AND tso.order_no = @REPLACE")
            .AppendLine("    SET @index = @index + 1")
            .AppendLine("END")
            .AppendLine(" ")
            .AppendLine("UPDATE [#t_worktop_for_csv]")
            .AppendLine("SET edgemacro = mf.eggi_macro")
            .AppendLine("    ,machine_P = CASE ")
            .AppendLine("        --左側")
            .AppendLine("        WHEN twik.left_backer >= 1")
            .AppendLine("            AND pass IN (")
            .AppendLine("                '1'")
            .AppendLine("               ,'5'")
            .AppendLine("               ) --連番が1か5で１周以上")
            .AppendLine("            THEN CASE")
            .AppendLine("                WHEN pass = '1'")
            .AppendLine("                    OR (")
            .AppendLine("                        twik.left_backer = 2")
            .AppendLine("                        AND pass = '5'")
            .AppendLine("                        ) --連番が1か、連番が5かつ２周の場合")
            .AppendLine("                    THEN mf.machine_program_ari")
            .AppendLine("                WHEN twik.left_backer = '1'")
            .AppendLine("                    AND pass = '5'")
            .AppendLine("                    THEN mf.machine_program_nasi --連番が5で１周の場合")
            .AppendLine("                END")
            .AppendLine("        WHEN twik.left_backer = 0")
            .AppendLine("            AND pass IN (")
            .AppendLine("                '1'")
            .AppendLine("                ,'5'")
            .AppendLine("                )")
            .AppendLine("            THEN mf.machine_program_nasi --連番が1か5で０周の場合")
            .AppendLine("                --右側")
            .AppendLine("        WHEN twik.right_backer >= 1")
            .AppendLine("            AND pass IN (")
            .AppendLine("                '2'")
            .AppendLine("                ,'6'")
            .AppendLine("                ) --連番が2か6で１周以上")
            .AppendLine("        THEN CASE")
            .AppendLine("            WHEN pass = '2'")
            .AppendLine("                OR (twik.right_backer = 2 　AND pass = '6') --連番が2か,連番が6かつ２周の場合")
            .AppendLine("                THEN mf.machine_program_ari")
            .AppendLine("            WHEN twik.right_backer = '1'")
            .AppendLine("                AND pass = '6'")
            .AppendLine("                THEN mf.machine_program_nasi --連番が6で１周の場合")
            .AppendLine("            END")
            .AppendLine("        WHEN twik.right_backer = 0")
            .AppendLine("            AND pass IN (")
            .AppendLine("                '2'")
            .AppendLine("                ,'6'")
            .AppendLine("                )")
            .AppendLine("        THEN mf.machine_program_nasi --連番が2か6で０周の場合")
            .AppendLine("            --前側")
            .AppendLine("        WHEN twik.front_backer >= 1")
            .AppendLine("            AND pass IN (")
            .AppendLine("            '3'")
            .AppendLine("            ,'7'")
            .AppendLine("            ) --連番が3か7で１周以上")
            .AppendLine("        THEN CASE")
            .AppendLine("            WHEN pass = '3'")
            .AppendLine("                OR (twik.front_backer = 2 　AND pass = '7') --連番が3か、連番が7かつ２周の場合")
            .AppendLine("                THEN mf.machine_program_ari")
            .AppendLine("            WHEN twik.front_backer = '1'")
            .AppendLine("                AND pass = '7'")
            .AppendLine("                THEN mf.machine_program_nasi --連番が6で１周の場合")
            .AppendLine("            END")
            .AppendLine("        WHEN twik.front_backer = 0")
            .AppendLine("        AND pass IN (")
            .AppendLine("            '3'")
            .AppendLine("            ,'7'")
            .AppendLine("            )")
            .AppendLine("        THEN mf.machine_program_nasi --連番が3か7で０周の場合")
            .AppendLine("            --奥側")
            .AppendLine("        WHEN twik.back_backer >= 1")
            .AppendLine("            AND pass IN (")
            .AppendLine("                '4'")
            .AppendLine("                ,'8'")
            .AppendLine("                ) --連番が3か7で１周以上")
            .AppendLine("            THEN CASE")
            .AppendLine("                WHEN pass = '4'")
            .AppendLine("                    OR (twik.back_backer = 2 　AND pass = '8') --連番が4か、連番が8かつ２周の場合")
            .AppendLine("                    THEN mf.machine_program_ari")
            .AppendLine("                WHEN twik.back_backer = '1'")
            .AppendLine("                    AND pass = '8'")
            .AppendLine("                    THEN mf.machine_program_nasi --連番が8で１周の場合")
            .AppendLine("                END")
            .AppendLine("        WHEN twik.back_backer = 0")
            .AppendLine("            AND pass IN (")
            .AppendLine("                '4'")
            .AppendLine("                ,'8'")
            .AppendLine("                )")
            .AppendLine("            THEN mf.machine_program_nasi --連番が4か8で０周の場合")
            .AppendLine("        END")
            .AppendLine("FROM #t_worktop_for_csv twfc")
            .AppendLine("INNER JOIN t_worktop_info_ko twik")
            .AppendLine("    ON twik.order_no = twfc.order_no")
            .AppendLine("INNER JOIN m_fuchi mf")
            .AppendLine("    ON twfc.kizai_syu = mf.kizai_syu")
            .AppendLine("        AND twfc.main_T = mf.main_t")
            .AppendLine(" ")
            .AppendLine("SELECT * ")
            .AppendLine("FROM #t_worktop_for_csv")
        End With
        Return query
    End Function

End Class
