Public Class SqlCommon

    ''' <summary>
    ''' FS001_01端末・工程マスタ情報用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS001_01SelTerminalIdQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  mt.list_printer_name")
            .AppendLine("  ,mt.label_printer_name_1")
            .AppendLine("  ,mt.label_printer_name_2")
            .AppendLine("  ,mt.label_printer_name_3")
            .AppendLine("  ,mt.label_printer_name_4")
            .AppendLine("  ,mt.label_printer_name_5")
            .AppendLine("  ,mk.order_status")
            .AppendLine("  ,mk.location_no_type")
            .AppendLine("  ,mk.drawing_file_type")
            .AppendLine("  ,mk.print_report_type")
            .AppendLine("  ,mk.parts_no_label_flag")
            .AppendLine("  ,mk.print_order_type")
            .AppendLine("  ,mk.koutei_name")
            .AppendLine("  ,mk.door_sign_flag")
            .AppendLine("FROM ")
            .AppendLine("    (SELECT  ")
            .AppendLine("    koutei_id")
            .AppendLine("  ,list_printer_name")
            .AppendLine("  ,label_printer_name_1")
            .AppendLine("  ,label_printer_name_2")
            .AppendLine("  ,label_printer_name_3")
            .AppendLine("  ,label_printer_name_4")
            .AppendLine("  ,label_printer_name_5")
            .AppendLine("  FROM m_terminal")
            .AppendLine("  where  terminal_id = @REPLACE0) mt")
            .AppendLine("  CROSS JOIN m_koutei mk")
            .AppendLine("  where mk.koutei_id = @REPLACE1")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS001_01入力情報用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS001_01GetOrderNos() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  order_no ")
            .AppendLine("FROM t_seizo_order")
            .AppendLine("WHERE substring(order_no,1,9) = @REPLACE")
            .AppendLine("ORDER BY order_no desc")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS001_01入力情報用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS001_01GetOrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  order_no,")
            .AppendLine("  oya_order_no,")
            .AppendLine("  order_status,")
            .AppendLine("  last_update_time,")
            .AppendLine("  last_update_user_id")
            .AppendLine("FROM t_seizo_order")
            .AppendLine("WHERE order_no = @REPLACE")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS001_01詳細明細用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS001_01GetOrderNoMeisaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--FS001_01詳細明細")
            .AppendLine("SELECT")
            .AppendLine("  order_no,")
            .AppendLine("  item_no,")
            .AppendLine("  item_name,")
            .AppendLine("  sunpou_shiyou,")
            .AppendLine("  order_qty,")
            .AppendLine("  order_status,")
            .AppendLine("  location_no")
            .AppendLine("FROM t_seizo_order")
            .AppendLine("WHERE")
            .AppendLine("  order_no = @REPLACE")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 扉台車番号解放用オーダーNo情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS001_01Fc_OrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("   S.order_no    --S.オーダーNo（親、子オーダー取得）")
            .AppendLine(" , S.location_no --S.一時置場")
            .AppendLine(" , D.loc_no      --D.D番号")
            .AppendLine(" , D.ko_loc_no   --D.子番号")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order as S                            --S:製造オーダー")
            .AppendLine(" INNER JOIN t_loc_status_door as D             --D:扉台車番号ステータスマスタ")
            .AppendLine(" ON  SUBSTRING(S.location_no, 1,3) = D.loc_no      --D.D番号")
            .AppendLine(" AND SUBSTRING(S.location_no, 5,2) = D.ko_loc_no   --D.子番号")
            .AppendLine("WHERE")
            .AppendLine(" S.oya_order_no = @REPLACE0  --S.参照番号")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 扉台車番号ステータスマスタ削除クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS001_01Fc_DeleteDoorMasterQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("DELETE FROM t_loc_status_door ")
            .AppendLine("WHERE")
            .AppendLine("    loc_no = @REPLACE0 ")
            .AppendLine("AND ko_loc_no = @REPLACE1 ")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 製造オーダー.一時置場クリア更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS001_01Fc_UpdateLocationNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET ")
            .AppendLine(" location_no = ''                  --一時置場")
            .AppendLine(" , last_update_time = @REPLACE1    --更新日時")
            .AppendLine(" , last_update_user_id = @REPLACE2 --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine(" order_no in ( @REPLACE0 )         --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS002_01用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  COUNT(CASE WHEN pic_list_1 = '01' THEN pic_list_1 ELSE NULL END) AS C1")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_1 = '01' THEN pic_list_1 ELSE NULL END) AS C2")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_3 = '07' THEN pic_list_3 ELSE NULL END) AS C3")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_1 = '03' THEN pic_list_1 ELSE NULL END) AS C4")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_1 = '03' THEN pic_list_1 ELSE NULL END) AS C5")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_3 = '09' THEN pic_list_3 ELSE NULL END) AS C6")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_1 = '0A' THEN pic_list_1 ELSE NULL END) AS C7")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_1 = '0A' THEN pic_list_1 ELSE NULL END) AS C8")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_3 = '0C' THEN pic_list_3 ELSE NULL END) AS C9")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_1 = '11' THEN pic_list_1 ELSE NULL END) AS C10")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_1 = '11' THEN pic_list_1 ELSE NULL END) AS C11")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_3 = '17' THEN pic_list_3 ELSE NULL END) AS C12")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_1 = '12' THEN pic_list_1 ELSE NULL END) AS C13")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_1 = '12' THEN pic_list_1 ELSE NULL END) AS C14")
            .AppendLine("  ,COUNT(CASE WHEN pic_list_3 = '18' THEN pic_list_3 ELSE NULL END) AS C15")
            .AppendLine("FROM t_chakkoujun_data cd")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE0")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE1")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT")
            .AppendLine("  COUNT(CASE WHEN cd.pic_list_1 = '01' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C1")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '01' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C2")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '07' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C3")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '03' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C4")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '03' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C5")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '09' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C6")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '0A' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C7")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '0A' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C8")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '0C' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C9")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '11' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C10")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '11' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C11")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '17' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C12")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '12' THEN  CASE WHEN so.pic_print_flag_1 <> '' AND so.pic_print_flag_1 <> 'X' THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C13")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '12' THEN  CASE WHEN so.pic_print_flag_2 <> '' AND so.pic_print_flag_2 <> 'X' THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C14")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '18' THEN  CASE WHEN so.pic_print_flag_3 <> '' AND so.pic_print_flag_3 <> 'X' THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C15")
            .AppendLine("FROM t_chakkoujun_data cd")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE2")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE3")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT")
            .AppendLine("  COUNT(CASE WHEN cd.pic_list_1 = '01' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE4 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C1")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '01' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE5 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C2")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '07' THEN  CASE WHEN so.pic_print_flag_3 = @REPLACE6 THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C3")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '03' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE4 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C4")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '03' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE5 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C5")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '09' THEN  CASE WHEN so.pic_print_flag_3 = @REPLACE6 THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C6")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '0A' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE7 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C7")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '0A' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE8 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C8")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '0C' THEN  CASE WHEN so.pic_print_flag_3 = @REPLACE9 THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C9")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '11' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE7 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C10")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '11' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE8 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C11")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '17' THEN  CASE WHEN so.pic_print_flag_3 = @REPLACE9 THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C12")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '12' THEN  CASE WHEN so.pic_print_flag_1 = @REPLACE10 THEN cd.pic_list_1 ELSE NULL END ELSE NULL END) AS C13")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_1 = '12' THEN  CASE WHEN so.pic_print_flag_2 = @REPLACE11 THEN cd.pic_list_2 ELSE NULL END ELSE NULL END) AS C14")
            .AppendLine("  ,COUNT(CASE WHEN cd.pic_list_3 = '18' THEN  CASE WHEN so.pic_print_flag_3 = @REPLACE12 THEN cd.pic_list_3 ELSE NULL END ELSE NULL END) AS C15")
            .AppendLine("FROM t_chakkoujun_data cd")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE13")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE14")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS002_01担当者一覧用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>

    Public Function CreateFS002_01TantoshaQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT tanto_name FROM t_picking_tanto ORDER by tanto_name")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS002_01担当者一覧削除用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>

    Public Function CreateFS002_01DeleteTantosha() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("DELETE FROM t_picking_tanto")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS002_01担当者一覧追加用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01InsertTantosha() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO t_picking_tanto SELECT @REPLACE1")
        End With

        Return query
    End Function
    ''' <summary>
    ''' FS002_02担当者一覧用クエリ生成メソッド 空白付
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_02TantoshaQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT '' As tanto_name UNION ALL SELECT tanto_name FROM t_picking_tanto ORDER by tanto_name")
        End With

        Return query
    End Function

    Public Function GetPicListFlagQuery() As Text.StringBuilder

        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT pic_list_flag FROM m_koutei WHERE koutei_id = @REPLACE1")
        End With

        Return query

    End Function

    ''' <summary>
    ''' FS002_01 C1(組イ) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C1GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1)  AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '01' AND")
            .AppendLine("  (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C2(2F組イ) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C2GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '01' AND")
            .AppendLine("  (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C3(2F引イ) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C3GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_3) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_3 = '07' AND")
            .AppendLine("  (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C4(組GJ) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C4GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '03' AND")
            .AppendLine("  (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C5(2F組GJ) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C5GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '03' AND")
            .AppendLine("  (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C6(2F引GJ) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C6GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_3) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_3 = '09' AND")
            .AppendLine("  (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C7(組GX) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C7GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '0A' AND")
            .AppendLine("  (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C8(2F組GX) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C8GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '0A' AND")
            .AppendLine("  (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C9(2F引GX) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C9GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_3) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_3 = '0C' AND")
            .AppendLine("  (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C10(組LJ) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C10GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '11' AND")
            .AppendLine("  (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C11(2F組LJ) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C11GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '11' AND")
            .AppendLine("  (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C12(2F引LJ) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C12GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_3) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_3 = '17' AND")
            .AppendLine("  (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C13(組LX) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C13GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '12' AND")
            .AppendLine("  (so.pic_print_flag_1 = '' OR so.pic_print_flag_1 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C14(2F組LX) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C14GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_1) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_1 = '12' AND")
            .AppendLine("  (so.pic_print_flag_2 = '' OR so.pic_print_flag_2 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_01 C15(2F引LX) 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_01C15GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(cd.pic_list_3) AS CNT ")
            .AppendLine("FROM t_chakkoujun_data cd ")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no ")
            .AppendLine("WHERE")
            .AppendLine("  cd.pic_list_3 = '18' AND")
            .AppendLine("  (so.pic_print_flag_3 = '' OR so.pic_print_flag_3 = 'X') AND")
            .AppendLine("  @REPLACE1")
            .AppendLine(";")
        End With
        Return query
    End Function

    ''' <summary>
    ''' FS002_02用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_02Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("@REPLACE0")
            .AppendLine("FROM t_chakkoujun_data cd")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE1")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE2")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT")
            .AppendLine("@REPLACE3")
            .AppendLine("FROM t_chakkoujun_data cd")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE4")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE5")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT")
            .AppendLine("@REPLACE6")
            .AppendLine("FROM t_chakkoujun_data cd")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE7")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE8")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS002_02明細用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_02MeisaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  cd.chakkoujun_no")
            .AppendLine("  ,so.order_no")
            .AppendLine("  ,so.item_name")
            .AppendLine("  ,CASE WHEN cd.pic_list_3 <> '' THEN '有り' ELSE '' END AS pic_list_3")
            .AppendLine("  ,so.mikanryou_list_datetime")
            .AppendLine("  ,@REPLACE4 AS pic_print_flags")
            .AppendLine("FROM t_seizo_order so")
            .AppendLine("INNER JOIN t_chakkoujun_data cd")
            .AppendLine("  ON so.order_no = cd.order_no")
            .AppendLine("where")
            .AppendLine("  cd.seisan_date = @REPLACE0")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE1")
            .AppendLine("  @REPLACE2")
            .AppendLine("  @REPLACE3")
            .AppendLine("ORDER BY cd.chakkoujun_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS002_02未完了リスト印刷日時用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_02UpdateMikanryouListDatetimeQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order")
            .AppendLine("SET mikanryou_list_datetime = GETDATE()")
            .AppendLine(" , last_update_time = @REPLACE1    --更新日時")
            .AppendLine(" , last_update_user_id = @REPLACE2 --更新ユーザーID")
            .AppendLine(" , @REPLACE3 = 'X' --印刷済フラグ")
            .AppendLine("WHERE order_no = @REPLACE0")
        End With

        Return query
    End Function


    ''' <summary>
    ''' FS002_03用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_03Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("@REPLACE0")
            .AppendLine("FROM t_chakkoujun_data cd")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE1")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE2")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT")
            .AppendLine("@REPLACE3")
            .AppendLine("FROM t_chakkoujun_data cd")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE4")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE5")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT")
            .AppendLine("@REPLACE6")
            .AppendLine("FROM t_chakkoujun_data cd")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("  ON cd.order_no = so.order_no")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE7")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE8")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS002_03明細用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS002_03MeisaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  cd.chakkoujun_no")
            .AppendLine("  ,so.order_no")
            .AppendLine("  ,so.item_name")
            .AppendLine("  ,CASE WHEN cd.pic_list_3 <> '' THEN '有り'ELSE ''END AS pic_list_3")
            .AppendLine("  ,CASE WHEN so.order_status = '40' THEN '完了'")
            .AppendLine("    WHEN (@REPLACE0 <> '' AND @REPLACE0 <> 'X') THEN '済'")
            .AppendLine("  ELSE '' END AS status")
            .AppendLine("FROM t_seizo_order so")
            .AppendLine("INNER JOIN t_chakkoujun_data cd")
            .AppendLine("  ON so.order_no = cd.order_no")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE1")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE2")
            .AppendLine("  @REPLACE3")
            .AppendLine("ORDER BY cd.chakkoujun_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS003_01用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS003_01Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()

        With query
            .AppendLine("--FS003画面_製造オーダー照会検索")
            .AppendLine("SELECT")
            .AppendLine("  S.order_no                                      --S:製造オーダー.オーダーNo")
            .AppendLine("  , J.sf_order_no                                 --J:受注残データ見出し.注文番号")
            .AppendLine("  , S.sales_order_no                              --S:製造オーダー.受注番号")
            .AppendLine("  , CONVERT(varchar, J.shukka_date, 111) AS shukka_date --J:受注残データ見出し.出荷日")
            .AppendLine("  , S.order_qty                                   --S:製造オーダー.発注数量")
            .AppendLine("  , S.item_no                                     --S:製造オーダー.品目番号")
            .AppendLine("  , S.item_name                                   --S:製造オーダー.品名")
            .AppendLine("  , S.sunpou_shiyou                               --S:製造オーダー.寸法・仕様")
            .AppendLine("  , S.bumon_code                                  --S:製造オーダー.部門コード")
            .AppendLine("  , S.oya_order_no                                --S:製造オーダー.参照番号")
            .AppendLine("  , S.order_status                                --S:製造オーダー.オーダー状態")
            .AppendLine("  , S.location_no                                 --S:製造オーダー.一時置場")
            .AppendLine("  , S.ek_no                                       --S:製造オーダー.規格外番号")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order S                                 --S:製造オーダー")
            .AppendLine("  INNER JOIN t_sales_order_header J               --J:受注残データ見出し")
            .AppendLine("    ON S.sales_order_no = J.sales_order_no        --受注番号")
            .AppendLine("    -- --画面入力項目により、条件を追加する。")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS003_01 部門コード用クエリ生成メソッド
    ''' ・検索条件用の部門コードのデータセットを取得する。
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS003_01BumonCodeQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" bumon_code             --部門マスタ.部門コード")
            .AppendLine("FROM")
            .AppendLine(" m_bumon                --部門マスタ")
            .AppendLine("ORDER BY bumon_code ")
        End With

        Return query
    End Function


    ''' <summary>
    ''' FS003_01 ライン用クエリ生成メソッド
    ''' ・検索条件用のラインのデータセットを取得する。
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS003_01LineQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine(" (line_code + line_color_no) AS line_data ")
            .AppendLine(" , line_color_name ")
            .AppendLine("FROM")
            .AppendLine(" m_line_color")
            .AppendLine("ORDER BY line_code, line_color_no ")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS003_02用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS003_02Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  S.order_no                                                     --S.オーダーNo")
            .AppendLine("  , S.item_no                                                    --S.品目番号")
            .AppendLine("  , S.item_name                                                  --S.品名")
            .AppendLine("  , (S.bumon_code +' '+ isnull(B.bumon_name, ' ')) AS bumon_code --S.部門コード+B.部門名")
            .AppendLine("  , S.ek_no                                                      --S.規格外番号")
            .AppendLine("  , S.ek_no_2                                                    --S.規格外番号2")
            .AppendLine("  , S.location_no                                                --S.一時置場")
            .AppendLine("  , CONVERT(varchar, S.start_date, 111) AS start_date            --S.指示日付 ")
            .AppendLine("  , S.start_ws_id                                                --S.指示WS_ID")
            .AppendLine("  , CONVERT(varchar, S.finish_date, 111) AS finish_date          --S.完了日付")
            .AppendLine("  , S.finish_ws_id                                               --S.完了WS_ID")
            .AppendLine("  , CONVERT(varchar, S.last_update_time, 111) AS last_update_time --S.更新日時")
            .AppendLine("  , (S.menzai_color_code +' '+ isnull(K1.koguchi_color_name, ' ')) AS menzai_color_code  --S.カーケースカラーID+K1.木口カラー名")
            .AppendLine("  , S.order_memo_1                                               --S.注記1")
            .AppendLine("  , S.oya_order_no                                               --S.参照番号")
            .AppendLine("  , S.order_status                                               --S.オーダー状態")
            .AppendLine("  , S.sunpou_shiyou                                              --S.寸法・仕様")
            .AppendLine("  , S.order_qty                                                  --S.発注数量")
            .AppendLine("  , S.tani                                                       --S.単位")
            .AppendLine("  , S.parts_group_code                                           --S.分類コード")
            .AppendLine("  , S.cad_drawing_no                                             --S.CAD図面番号")
            .AppendLine("  , S.cad_drawing_no_sub                                         --S.CAD図面番号Sub")
            .AppendLine("  , S.cut_no                                                     --S.カット番号")
            .AppendLine("  , S.door_kako_code                                             --S.扉加工コード")
            .AppendLine("  , S.hosoku_sunpou                                              --S.補足寸法")
            .AppendLine("  , S.mokume_houkou                                              --S.木目方向")
            .AppendLine("  , (S.koguchi_color_code +' '+ isnull(K2.koguchi_color_name, ' ')) AS koguchi_color_code  --S.木口カラーID+K2.木口カラー名")
            .AppendLine("  , S.order_memo_2                                               --S.注記2")
            .AppendLine("  , M.comment_1                                                  --M.追記1")
            .AppendLine("  , M.comment_2                                                  --M.追記2")
            .AppendLine("  , S.sales_order_no                                             --S.受注番号")
            .AppendLine("  , H.tenpo_name                                                 --H.店舗名")
            .AppendLine("  , H.order_subject                                              --H.物件名")
            .AppendLine("  , CONVERT(varchar, H.order_date, 111) AS order_date             --H.受注日")
            .AppendLine("  , CONVERT(varchar, H.shukka_date, 111) AS shukka_date           --H.出荷日")
            .AppendLine("  , L.line_color_name                                            --L.名称")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order as S                                --S.製造オーダー")
            .AppendLine("  INNER JOIN t_sales_order_header as H              --H.受注残データ見出し")
            .AppendLine("    ON S.sales_order_no = H.sales_order_no            --受注番号")
            .AppendLine("  INNER JOIN t_sales_order_meisai as M              --M.受注残データ明細")
            .AppendLine("    ON H.sales_order_no = M.sales_order_no            --受注番号")
            .AppendLine("  LEFT JOIN m_line_color as L                       --L.ラインカラーマスタ")
            .AppendLine("    ON M.line_code = L.line_code                      --ラインコード")
            .AppendLine("    AND M.line_color_no = L.line_color_no             --ラインカラーNo")
            .AppendLine("  LEFT JOIN m_koguchi_color as K1                   --K1.木口カラーマスタ")
            .AppendLine("    ON S.menzai_color_code = K1.koguchi_color_code    --木口カラーID")
            .AppendLine("  LEFT JOIN m_koguchi_color as K2                   --K2.木口カラーマスタ")
            .AppendLine("    ON S.koguchi_color_code = K2.koguchi_color_code  --木口カラーID")
            .AppendLine("  LEFT JOIN m_bumon as B                            --B.部門コード")
            .AppendLine("    ON S.bumon_code = B.bumon_code                    --部門コード")
            .AppendLine("WHERE")
            .AppendLine("  S.sales_order_gyo = M.sales_order_gyo")
            .AppendLine("  AND  S.order_no = @REPLACE")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS003_02 部門コード用クエリ生成メソッド
    ''' ・検索条件用の部門コードのデータセットを取得する。
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS003_02BumonCodeQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("Select distinct")
            .AppendLine("(S.bumon_code +' '+ isnull(B.bumon_name, ' ')) AS bumon_code_con")
            .AppendLine(",S.bumon_code")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order as S                                --S.製造オーダー")
            .AppendLine("  INNER JOIN t_sales_order_header as H              --H.受注残データ見出し")
            .AppendLine("    ON S.sales_order_no = H.sales_order_no            --受注番号")
            .AppendLine("  LEFT JOIN m_bumon as B                            --B.部門コード")
            .AppendLine("    ON S.bumon_code = B.bumon_code                    --部門コード")
            .AppendLine("order by bumon_code")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS003_02カーケースカラー用クエリ生成メソッド
    ''' ・検索条件用のカーケースカラーのデータセットを取得する。
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS003_02MenzaiColorCodeQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("Select distinct")
            .AppendLine("(S.menzai_color_code +' '+ isnull(K1.koguchi_color_name, ' ') ) AS menzai_color_code_con")
            .AppendLine(",S.menzai_color_code")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order as S                                --S.製造オーダー")
            .AppendLine("  LEFT JOIN m_koguchi_color as K1                   --K1.木口カラーマスタ")
            .AppendLine("    ON S.menzai_color_code = K1.koguchi_color_code    --木口カラーID")
            .AppendLine("order by menzai_color_code")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS003_02木口カラー用クエリ生成メソッド
    ''' ・検索条件用の木口カラーのデータセットを取得する。
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS003_02KoguchiColorCodeQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("Select distinct")
            .AppendLine("(S.koguchi_color_code +' '+ isnull(K2.koguchi_color_name, ' ')) AS koguchi_color_code_con")
            .AppendLine(",S.koguchi_color_code")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order as S                                --S.製造オーダー")
            .AppendLine("  LEFT JOIN m_koguchi_color as K2                   --K2.木口カラーマスタ")
            .AppendLine("    ON S.koguchi_color_code = K2.koguchi_color_code  --木口カラーID")
            .AppendLine("order by koguchi_color_code")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FS003_02用更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS003_02UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order")
            .AppendLine("SET")
            .AppendLine("    item_name = @REPLACE0                       --品名")
            .AppendLine("  , bumon_code = @REPLACE1                      --部門コード")
            .AppendLine("  , ek_no = @REPLACE2                           --規格外番号")
            .AppendLine("  , ek_no_2 = @REPLACE3                         --規格外番号2")
            .AppendLine("  , location_no = @REPLACE4                     --一時置場")
            .AppendLine("  , menzai_color_code = @REPLACE5               --カーケースカラーID")
            .AppendLine("  , order_memo_1 = @REPLACE6                    --注記1")
            .AppendLine("  , sunpou_shiyou = @REPLACE7                   --寸法・仕様")
            .AppendLine("  , tani = @REPLACE8                            --単位")
            .AppendLine("  , parts_group_code = @REPLACE9                --分類コード")
            .AppendLine("  , cad_drawing_no = @REPLACE10                 --CAD図面番号")
            .AppendLine("  , cad_drawing_no_sub = @REPLACE11             --CAD図面番号Sub")
            .AppendLine("  , cut_no = @REPLACE12                         --カット番号")
            .AppendLine("  , door_kako_code = @REPLACE13                 --扉加工コード")
            .AppendLine("  , hosoku_sunpou = @REPLACE14                  --補足寸法")
            .AppendLine("  , mokume_houkou = @REPLACE15                  --木目方向")
            .AppendLine("  , koguchi_color_code = @REPLACE16             --木口カラーID")
            .AppendLine("  , order_memo_2 = @REPLACE17                   --注記2")
            .AppendLine("  , last_update_time = @REPLACE18               --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE19            --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine("  order_no = @REPLACE20                         --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS004_01受注番号用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS004_01_1Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--SQL1")
            .AppendLine("SELECT")
            .AppendLine("  soh.sales_order_no --受注残データ見出し．受注番号")
            .AppendLine("  ,soh.sf_order_no   --受注残データ見出し．注文番号")
            .AppendLine("  ,soh.tenpo_name    --受注残データ見出し．店舗名")
            .AppendLine("  ,CONVERT(varchar, soh.shukka_date, 111) AS shukka_date --受注残データ見出し．出荷日")
            .AppendLine("  ,soh.order_subject --受注残データ見出し．物件名")
            .AppendLine("  ,soh.cargo_no      --受注残データ見出し．カゴ車No")
            .AppendLine("  ,so.location_no    --サブクエリ.一時置場")
            .AppendLine("  ,so.order_status   --サブクエリ.オーダ状況")
            .AppendLine("FROM")
            .AppendLine("  t_sales_order_header soh")
            .AppendLine("INNER JOIN")
            .AppendLine("  (")
            .AppendLine("    SELECT sales_order_no , MAX(order_status) AS order_status, MAX(location_no) AS location_no")
            .AppendLine("    FROM t_seizo_order")
            .AppendLine("    @REPLACE")
            .AppendLine("    GROUP BY sales_order_no")
            .AppendLine("  ) so")
            .AppendLine("ON")
            .AppendLine("  so.sales_order_no = soh.sales_order_no")
            .AppendLine("INNER JOIN")
            .AppendLine("  m_line_color lc")
            .AppendLine("ON")
            .AppendLine("  soh.line_code = lc.line_code")
            .AppendLine("AND")
            .AppendLine("  soh.line_color_no = lc.line_color_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS004_01注文番号用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS004_01_2Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--SQL2")
            .AppendLine("SELECT")
            .AppendLine("  '' AS sales_order_no --(受注残データ見出し．受注番号)")
            .AppendLine("  ,soh.sf_order_no     --受注残データ見出し．注文番号")
            .AppendLine("  ,soh.tenpo_name      --受注残データ見出し．店舗名")
            .AppendLine("  ,'' AS shukka_date   --(受注残データ見出し．出荷日)")
            .AppendLine("  ,MAX(soh.order_subject) AS order_subject   --受注残データ見出し．物件名")
            .AppendLine("  ,MAX(soh.cargo_no) AS cargo_no --受注残データ見出し．カゴ車No")
            .AppendLine("  ,MAX(so.location_no) AS location_no--サブクエリ.一時置場")
            .AppendLine("  ,'' AS order_status  --(サブクエリ.オーダ状況)")
            .AppendLine("FROM")
            .AppendLine("  t_sales_order_header soh")
            .AppendLine("INNER JOIN")
            .AppendLine("  (")
            .AppendLine("    SELECT sales_order_no , MAX(order_status) AS order_status, MAX(location_no) AS location_no")
            .AppendLine("    FROM t_seizo_order")
            .AppendLine("    @REPLACE")
            .AppendLine("    GROUP BY sales_order_no")
            .AppendLine("  ) so")
            .AppendLine("ON")
            .AppendLine("  so.sales_order_no = soh.sales_order_no")
            .AppendLine("INNER JOIN")
            .AppendLine("  m_line_color lc")
            .AppendLine("ON")
            .AppendLine("  soh.line_code = lc.line_code")
            .AppendLine("AND")
            .AppendLine("  soh.line_color_no = lc.line_color_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS004_02用ヘッダクエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS004_02HeaderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  soh.sales_order_no     --受注残データ見出し．受注番号")
            .AppendLine("  ,soh.sf_order_no       --受注残データ見出し．注文番号")
            .AppendLine("  ,soh.tenpo_code        --受注残データ見出し．店舗ｺｰﾄﾞ")
            .AppendLine("  ,soh.tenpo_name        --受注残データ見出し．店舗名")
            .AppendLine("  ,so.order_status       --製造オーダー．ｵｰﾀﾞｰ状態")
            .AppendLine("  ,CONVERT(varchar, soh.order_date, 111) AS order_date   --受注残データ見出し．受注日")
            .AppendLine("  ,CONVERT(varchar, soh.shukka_date, 111) AS shukka_date --受注残データ見出し．出荷日")
            .AppendLine("  ,som.item_no           --受注残データ明細．商品ｺｰﾄﾞ")
            .AppendLine("  ,som.item_name         --受注残データ明細．品名")
            .AppendLine("  ,som.order_item_code   --受注残データ明細．品番")
            .AppendLine("  ,soh.line_code         --受注残データ見出し．ﾗｲﾝ")
            .AppendLine("  ,lc.line_color_name    --ラインカラーマスタ．名称")
            .AppendLine("  ,so.ek_no              --製造オーダ．規格外番号")
            .AppendLine("  ,so.location_no        --製造オーダ．一時置場")
            .AppendLine("  ,soh.delivery_note     --受注残データ見出し．出荷情報")
            .AppendLine("  ,soh.sales_tantou_code --受注残データ見出し．営業担当者コード")
            .AppendLine("  ,soh.sales_tantou_name --受注残データ見出し．営業担当者名")
            .AppendLine("  ,soh.cargo_no          --受注残データ見出し．ｶｺﾞ 車No")
            .AppendLine("  ,soh.order_subject     --受注残データ見出し．物件名")
            .AppendLine("FROM")
            .AppendLine("  t_sales_order_header soh")
            .AppendLine("INNER JOIN")
            .AppendLine("  (SELECT sales_order_no , MAX(order_status) AS order_status, MAX(location_no) AS location_no , MAX(ek_no) AS ek_no")
            .AppendLine("    FROM t_seizo_order")
            .AppendLine("    WHERE sales_order_no = @REPLACE")
            .AppendLine("    GROUP BY sales_order_no")
            .AppendLine("  ) so")
            .AppendLine("ON")
            .AppendLine("  so.sales_order_no = soh.sales_order_no")
            .AppendLine("INNER JOIN")
            .AppendLine("  m_line_color lc")
            .AppendLine("ON")
            .AppendLine("  soh.line_code = lc.line_code")
            .AppendLine("  AND soh.line_color_no = lc.line_color_no")
            .AppendLine("INNER JOIN")
            .AppendLine("  (SELECT TOP(1) sales_order_no , item_no, item_name , order_item_code")
            .AppendLine("    FROM t_sales_order_meisai")
            .AppendLine("    WHERE sales_order_no = @REPLACE")
            .AppendLine("    ORDER BY sales_order_no,line_code")
            .AppendLine("  ) som")
            .AppendLine("ON")
            .AppendLine("  som.sales_order_no = soh.sales_order_no")
            .AppendLine("WHERE")
            .AppendLine("  soh.sales_order_no = @REPLACE")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS004_02用明細クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS004_02MeisaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  som.sales_order_no   --受注残データ明細．受注番号")
            .AppendLine("  ,som.sales_order_gyo --受注残データ明細．行番号")
            .AppendLine("  ,som.line_code       --受注残データ明細．ﾗｲﾝ")
            .AppendLine("  ,lc.line_color_name  --ラインカラーマスタ．名称")
            .AppendLine("  ,som.item_no         --受注残データ明細．商品ｺｰﾄﾞ")
            .AppendLine("  ,som.item_name       --受注残データ明細．品名")
            .AppendLine("  ,som.order_qty       --受注残データ明細．受注数量")
            .AppendLine("  ,som.order_item_code --受注残データ明細．品番")
            .AppendLine("  ,som.ek_no           --受注残データ明細．規格外番号")
            .AppendLine("  ,som.sunpou_shiyou   --受注残データ明細．寸法・仕様")
            .AppendLine("  ,so.order_status     --製造オーダー．ｵｰﾀﾞｰ状態")
            .AppendLine("FROM")
            .AppendLine("  t_sales_order_meisai som")
            .AppendLine("INNER JOIN")
            .AppendLine("  (")
            .AppendLine("    SELECT sales_order_no , MAX(order_status) AS order_status")
            .AppendLine("    FROM t_seizo_order")
            .AppendLine("    WHERE sales_order_no = @REPLACE")
            .AppendLine("    GROUP BY sales_order_no")
            .AppendLine("  ) so")
            .AppendLine("ON")
            .AppendLine("  so.sales_order_no = som.sales_order_no")
            .AppendLine("INNER JOIN")
            .AppendLine("  m_line_color lc")
            .AppendLine("ON")
            .AppendLine("  som.line_code = lc.line_code")
            .AppendLine("  AND som.line_color_no = lc.line_color_no")
            .AppendLine("WHERE")
            .AppendLine("  som.sales_order_no = @REPLACE")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS004_03用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS004_03Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--FS004_03")
            .AppendLine("SELECT")
            .AppendLine("  som.sales_order_no      --受注残データ明細．受注番号")
            .AppendLine("  ,som.sales_order_gyo    --受注残データ明細．行番号")
            .AppendLine("  ,soh.tenpo_code         --受注残データ見出し．店舗ｺｰﾄﾞ")
            .AppendLine("  ,soh.tenpo_name         --受注残データ見出し．店舗名")
            .AppendLine("  ,soh.order_subject      --受注残データ見出し．物件名")
            .AppendLine("  ,soh.sf_order_no        --受注残データ見出し．注文番号")
            .AppendLine("  ,som.line_code          --受注残データ明細．ﾗｲﾝ")
            .AppendLine("  ,lc.line_color_name     --ラインカラーマスタ．名称")
            .AppendLine("  ,som.comment_1          --受注残データ明細．追記1")
            .AppendLine("  ,som.comment_2          --受注残データ明細．追記2")
            .AppendLine("  ,so.bumon_code          --製造オーダー．部門ｺｰﾄﾞ")
            .AppendLine("  ,som.item_no            --受注残データ明細．商品ｺｰﾄﾞ")
            .AppendLine("  ,som.item_name          --受注残データ明細．品名")
            .AppendLine("  ,som.order_qty          --受注残データ明細．受注数量")
            .AppendLine("  ,som.daiwa_code         --受注残データ明細．台輪")
            .AppendLine("  ,som.h_sunpou           --受注残データ明細．Ｈ寸法")
            .AppendLine("  ,som.w_sunpou           --受注残データ明細．Ｗ寸法")
            .AppendLine("  ,som.shiage_type        --受注残データ明細．仕上区分")
            .AppendLine("  ,som.mokume_houkou      --受注残データ明細．木目方向")
            .AppendLine("  ,som.ek_no              --受注残データ明細．規格外番号")
            .AppendLine("  ,som.ek_no_2            --受注残データ明細．規格外番号2")
            .AppendLine("  ,som.koubai_order_no    --受注残データ明細．購買オーダー番号")
            .AppendLine("  ,tko.option_name        --オプションマスタ．オプション名")
            .AppendLine("  ,kc1.koguchi_color_name AS koguchi_color_name --木口カラーマスタ（１）．木口カラー名")
            .AppendLine("  ,kc2.koguchi_color_name AS menzai_color_name  --木口カラーマスタ（２）．面材カラー名")
            .AppendLine("  ,som.order_item_code    --受注残データ明細．品番")
            .AppendLine("FROM")
            .AppendLine("  t_sales_order_meisai som")
            .AppendLine("INNER JOIN")
            .AppendLine("  t_sales_order_header soh")
            .AppendLine("  ON som.sales_order_no = soh.sales_order_no")
            .AppendLine("INNER JOIN")
            .AppendLine("  t_seizo_order so")
            .AppendLine("  ON som.sales_order_no = so.sales_order_no")
            .AppendLine("LEFT JOIN")
            .AppendLine("  m_koguchi_color kc1")
            .AppendLine("  ON so.koguchi_color_code = kc1.koguchi_color_code")
            .AppendLine("LEFT JOIN")
            .AppendLine("  m_koguchi_color kc2")
            .AppendLine("  ON so.menzai_color_code = kc2.koguchi_color_code")
            .AppendLine("INNER JOIN")
            .AppendLine("  m_line_color lc")
            .AppendLine("  ON som.line_code = lc.line_code")
            .AppendLine("  AND som.line_color_no = lc.line_color_no")
            .AppendLine("LEFT JOIN")
            .AppendLine("  m_item i")
            .AppendLine("  ON som.item_no = i.item_no")
            .AppendLine("LEFT JOIN")
            .AppendLine("  m_tsuiki_option tko")
            .AppendLine("  ON tko.option_type = i.option_type")
            .AppendLine("  AND tko.option_no = som.option_no")
            .AppendLine("WHERE")
            .AppendLine("  som.sales_order_no = @REPLACE0")
            .AppendLine("  AND som.sales_order_gyo = @REPLACE1")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS004_03ピッキングデータ用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS004_03PikkingQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  pld.seq                 --ピッキングデータ.ピッキングデータ番号")
            .AppendLine("  ,pld.order_no           --ピッキングデータ.オーダーNO.")
            .AppendLine("  ,pld.item_no            --ピッキングデータ.構成品目番号")
            .AppendLine("  ,pld.picking_qty        --ピッキングデータ.必要数量")
            .AppendLine("  ,pld.bumon_code         --ピッキングデータ.部門コード")
            .AppendLine("  ,pld.item_name          --ピッキングデータ.品名")
            .AppendLine("  ,pld.sunpou_shiyou      --ピッキングデータ.寸法・仕様")
            .AppendLine("  ,pld.tani               --ピッキングデータ.単位")
            .AppendLine("  ,pld.store_no           --ピッキングデータ.ストア番号")
            .AppendLine("  ,pld.tana_no            --ピッキングデータ.棚番号")
            .AppendLine("  ,so.cut_no              --製造オーダー.カット番号")
            .AppendLine("  ,pld.menzai_color_code  --ピッキングデータ.面材カラーID")
            .AppendLine("  ,pld.koguchi_color_code --ピッキングデータ.木口カラーID")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order so")
            .AppendLine("INNER JOIN")
            .AppendLine("  t_picking_list_data pld")
            .AppendLine("ON")
            .AppendLine("  so.order_no = pld.order_no")
            .AppendLine("WHERE")
            .AppendLine("  so.sales_order_no = @REPLACE0")
            .AppendLine("AND")
            .AppendLine("  so.sales_order_gyo = @REPLACE1")
            .AppendLine("ORDER BY")
            .AppendLine("  pld.seq")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS005_01 C1,C2出力用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS005_01_1Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--FS005_01 20181203,1,04")
            .AppendLine("SELECT")
            .AppendLine("   C1.C1count")
            .AppendLine("  ,C2.C2count")
            .AppendLine("  ,C3.C3count")
            .AppendLine("FROM")
            .AppendLine("  (SELECT")
            .AppendLine("    COUNT(*) as C1count")
            .AppendLine("   FROM (SELECT s2.door_list_print_dt")
            .AppendLine("    FROM t_seizo_order so  --親オーダー※親オーダーの数でカウントしなければならない")
            .AppendLine("    INNER JOIN t_chakkoujun_data cd")
            .AppendLine("      ON so.order_no = cd.order_no")
            .AppendLine("    INNER Join t_seizo_order s2 --子オーダー※日時は子オーダーに記録しなければならない")
            .AppendLine("    On s2.oya_order_no = so.order_no")
            .AppendLine("    Left Join t_seizo_order s3 --扉ASM")
            .AppendLine("    On s2.oya_order_no_2 = s3.order_no")
            .AppendLine("    WHERE")
            .AppendLine("      cd.seisan_date = @REPLACE0")
            .AppendLine("      AND cd.seisan_cycle = @REPLACE1")
            .AppendLine("      @REPLACE2")
            .AppendLine("      AND s2.door_list_print_dt > '1900-01-01'")
            .AppendLine("      And ( ")
            .AppendLine("           s3.bumon_code = @REPLACE12     ")
            .AppendLine("           And s2.bumon_code In (         ")
            .AppendLine("               '0022'                    ")
            .AppendLine("     	        	, '0023'                 ")
            .AppendLine("               )                         ")
            .AppendLine("     	        Or s3.bumon_code  <> @REPLACE12  ")
            .AppendLine("     	        And s2.bumon_code = @REPLACE6")
            .AppendLine("     	    )                            ")
            .AppendLine("    GROUP BY s2.door_list_print_dt) AS C")
            .AppendLine("  ) AS C1,")
            .AppendLine("  (SELECT")
            .AppendLine("    COUNT(*) as C2count")
            .AppendLine("  FROM t_seizo_order so --親オーダー※親オーダーの数でカウントしなければならない")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd")
            .AppendLine("    ON so.order_no = cd.order_no")
            .AppendLine("  WHERE")
            .AppendLine("    cd.seisan_date = @REPLACE3")
            .AppendLine("    And cd.seisan_cycle = @REPLACE4")
            .AppendLine("    @REPLACE5")
            .AppendLine("    And EXISTS (")
            .AppendLine("      Select *")
            .AppendLine("      FROM t_seizo_order s2 --子オーダー※日時は子オーダーに記録しなければならない")
            .AppendLine("      Left Join t_seizo_order s3 --扉ASM")
            .AppendLine("      On s2.oya_order_no_2 = s3.order_no")
            .AppendLine("      WHERE s2.oya_order_no = so.order_no")
            .AppendLine("      And ( ")
            .AppendLine("           s3.bumon_code = @REPLACE12     ")
            .AppendLine("           And s2.bumon_code In (         ")
            .AppendLine("               '0022'                    ")
            .AppendLine("     	        	, '0023'                 ")
            .AppendLine("               )                         ")
            .AppendLine("     	        Or s3.bumon_code  <> @REPLACE12  ")
            .AppendLine("     	        And s2.bumon_code = @REPLACE6")
            .AppendLine("     	    )                            ")
            .AppendLine("        And s2.door_list_kanryou_dt = '1900-01-01'")
            .AppendLine("    )")
            .AppendLine("  ) AS C2,")
            .AppendLine("  (SELECT")
            .AppendLine("     count(*) C3count")
            .AppendLine("  FROM t_seizo_order s1 --親オーダー※親オーダーの数でカウントしなければならない")
            .AppendLine("  INNER JOIN t_chakkoujun_data c")
            .AppendLine("    ON s1.order_no = c.order_no")
            .AppendLine("  WHERE c.seisan_date = @REPLACE7")
            .AppendLine("    AND c.seisan_cycle = @REPLACE8")
            .AppendLine("    @REPLACE9")
            .AppendLine("    AND EXISTS (")
            .AppendLine("      SELECT *")
            .AppendLine("      FROM t_seizo_order s2 --子オーダー※日時は子オーダーに記録しなければならない")
            .AppendLine("      Left Join t_seizo_order s3 --扉ASM")
            .AppendLine("      On s2.oya_order_no_2 = s3.order_no")
            .AppendLine("      WHERE s2.oya_order_no = s1.order_no")
            .AppendLine("      And ( ")
            .AppendLine("           s3.bumon_code = @REPLACE12     ")
            .AppendLine("           And s2.bumon_code In (         ")
            .AppendLine("               '0022'                    ")
            .AppendLine("     	        	, '0023'                 ")
            .AppendLine("               )                         ")
            .AppendLine("     	        Or s3.bumon_code  <> @REPLACE12  ")
            .AppendLine("     	        And s2.bumon_code = @REPLACE6")
            .AppendLine("     	    )                            ")
            .AppendLine("      And s2.door_list_kanryou_dt = '1900-01-01'")
            .AppendLine("    )")
            .AppendLine("    AND NOT EXISTS (")
            .AppendLine("      SELECT *")
            .AppendLine("      FROM t_seizo_order s2")
            .AppendLine("      Left Join t_seizo_order s3 --扉ASM")
            .AppendLine("      On s2.oya_order_no_2 = s3.order_no")
            .AppendLine("      WHERE s2.oya_order_no = s1.order_no")
            .AppendLine("      And ( ")
            .AppendLine("           s3.bumon_code = @REPLACE12     ")
            .AppendLine("           And s2.bumon_code In (         ")
            .AppendLine("               '0022'                    ")
            .AppendLine("     	        	, '0023'                 ")
            .AppendLine("               )                         ")
            .AppendLine("     	        Or s3.bumon_code  <> @REPLACE12  ")
            .AppendLine("     	        And s2.bumon_code = @REPLACE6")
            .AppendLine("     	    )                            ")
            .AppendLine("      AND s2.order_status < '40'")
            .AppendLine("    )")
            .AppendLine("  ) AS C3")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS005_01扉番地リスト完了日時用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>

    Public Function CreateFS005_01KanryouDtUpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE s1")
            .AppendLine("SET")
            .AppendLine(" s1.door_list_kanryou_dt =GETDATE()")
            .AppendLine(" , last_update_time = @REPLACE5    --更新日時")
            .AppendLine(" , last_update_user_id = @REPLACE6 --更新ユーザーID")
            .AppendLine("FROM t_seizo_order s1")
            .AppendLine("INNER JOIN t_chakkoujun_data c")
            .AppendLine("  ON s1.order_no = c.order_no")
            .AppendLine("WHERE c.seisan_date = @REPLACE0")
            .AppendLine("  AND c.seisan_cycle = @REPLACE1")
            .AppendLine("  @REPLACE2")
            .AppendLine("  AND s1.door_list_kanryou_dt = '1900-01-01'")
            .AppendLine("  AND EXISTS (")
            .AppendLine("    SELECT *")
            .AppendLine("    FROM t_seizo_order s2")
            .AppendLine("    WHERE s2.oya_order_no = s1.order_no")
            .AppendLine("    AND s2.bumon_code = @REPLACE3")
            .AppendLine("  )")
            .AppendLine("  AND NOT EXISTS (")
            .AppendLine("    SELECT *")
            .AppendLine("    FROM t_seizo_order s2")
            .AppendLine("    WHERE s2.oya_order_no = s1.order_no")
            .AppendLine("    AND s2.bumon_code = @REPLACE4")
            .AppendLine("    AND s2.order_status < '40'")
            .AppendLine("  )")
        End With

        Return query
    End Function
    ''' <summary>
    ''' FS005_01扉番地リスト印刷日時用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS005_01PrintDtUpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE so")
            .AppendLine("SET")
            .AppendLine(" so.door_list_print_dt = GETDATE()")
            .AppendLine(" , so.door_list_kanryou_dt = GETDATE()")
            .AppendLine("FROM t_seizo_order so")
            .AppendLine("WHERE order_no in ( SELECT ontt.order_no FROM @REPLACE ontt)")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS005_01ピッキングリスト印刷フラグ用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS005_01PicFlag1UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order")
            .AppendLine("SET")
            .AppendLine("  pic_print_flag_1 = @REPLACE0")
            .AppendLine(" , last_update_time = @REPLACE2    --更新日時")
            .AppendLine(" , last_update_user_id = @REPLACE3 --更新ユーザーID")
            .AppendLine("FROM t_seizo_order")
            .AppendLine("WHERE")
            .AppendLine("  order_no = @REPLACE1")
        End With

        Return query
    End Function

    Public Function CreateFS005_01PicFlagsUpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order")
            .AppendLine("SET")
            .AppendLine("  @REPLACE4 = @REPLACE0")
            .AppendLine(" , last_update_time = @REPLACE2    --更新日時")
            .AppendLine(" , last_update_user_id = @REPLACE3 --更新ユーザーID")
            .AppendLine("FROM t_seizo_order")
            .AppendLine("WHERE")
            .AppendLine("  order_no = @REPLACE1")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS005_01M番号用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS005_01LocStatusMUpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_loc_status_m")
            .AppendLine("SET")
            .AppendLine("  status = '0'")
            .AppendLine("  ,last_update_time = @REPLACE0")
            .AppendLine("  ,last_update_user_id = @REPLACE1")
            .AppendLine("WHERE")
            .AppendLine("  loc_no IN (")
            .AppendLine("    SELECT")
            .AppendLine("      location_no")
            .AppendLine("    FROM t_seizo_order")
            .AppendLine("    WHERE")
            .AppendLine("      oya_order_no = @REPLACE2")
            .AppendLine("  )")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS005_01CM番号用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS005_01LocStatusCMUpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_loc_status_cm")
            .AppendLine("SET")
            .AppendLine("  status = '0'")
            .AppendLine("  ,last_update_time = @REPLACE0")
            .AppendLine("  ,last_update_user_id = @REPLACE1")
            .AppendLine("WHERE")
            .AppendLine("  loc_no IN (")
            .AppendLine("    SELECT")
            .AppendLine("      location_no")
            .AppendLine("    FROM t_seizo_order")
            .AppendLine("    WHERE")
            .AppendLine("      oya_order_no = @REPLACE2")
            .AppendLine("  )")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS005_01一時置場用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS005_01LocationNoUpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order")
            .AppendLine("SET")
            .AppendLine("  location_no = ''")
            .AppendLine("  ,last_update_time = @REPLACE0")
            .AppendLine("  ,last_update_user_id = @REPLACE1")
            .AppendLine("WHERE")
            .AppendLine("  oya_order_no = @REPLACE2")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS011_01品揃検索用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS011_01SelOrderNoQuery(ByVal orderTypeFlg As Integer) As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT s.order_no")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_sales_order_header h")
            .AppendLine("  ON s.sales_order_no = h.sales_order_no")
            .AppendLine("INNER JOIN m_bumon b")
            .AppendLine("  ON s.bumon_code = b.bumon_code")
            .AppendLine("WHERE")
            .AppendLine("  h.shukka_date <= @REPLACE")
            .AppendLine("  AND s.order_status = '10'")
            .AppendLine("  AND b.shinazoroe_type = '1'")
            Select Case orderTypeFlg
                Case 1
                    .AppendLine("  AND h.order_type <> '2'")
                Case 2
                    .AppendLine("  AND h.order_type = '2'")
            End Select
        End With

        Return query
    End Function


    ''' <summary>
    ''' FS011_01Webオーダー品揃検索用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS011_01SelWebOrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT s.order_no")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN m_bumon b")
            .AppendLine("  ON b.bumon_code = s.bumon_code")
            .AppendLine("INNER JOIN t_picking_list_data pld")
            .AppendLine("  ON pld.order_no = s.order_no")
            .AppendLine("WHERE")
            .AppendLine("  s.sales_order_no = @REPLACE")
            .AppendLine("  AND s.order_status = '10'")
            .AppendLine("  AND b.shinazoroe_type = '2'")
            .AppendLine("  AND s.order_no = s.oya_order_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS011_01Web納品書対象注文番号検索用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS011_01SelSfOrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  sf_order_no          --注文番号")
            .AppendLine("FROM")
            .AppendLine("  t_sales_order_header --受注残データ見出し")
            .AppendLine("WHERE")
            .AppendLine("  sales_order_no = @REPLACE")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS011_01オーダーNo更新用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS011_01UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order")
            .AppendLine("SET order_status = '15'")
            .AppendLine(" , last_update_time = @REPLACE1    --更新日時")
            .AppendLine(" , last_update_user_id = @REPLACE2 --更新ユーザーID")
            .AppendLine("WHERE order_no in ( SELECT ontt.order_no FROM @REPLACE ontt)")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR001キャビネットピッキングリスト兼チェックシート_ヘッダ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR001HeaderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT C.konpou_keitai --C.梱包形態")
            .AppendLine("    --生産日文字列 = C.生産日(MM/DD 5文字) + C.生産サイクル文字変換 ")
            .AppendLine("    ,FORMAT(C.seisan_date, 'M/d') + CASE C.seisan_cycle")
            .AppendLine("        WHEN 0")
            .AppendLine("            THEN 'AM'")
            .AppendLine("        WHEN 1")
            .AppendLine("            THEN 'PM'")
            .AppendLine("        END AS seisan_date")
            .AppendLine("    ,S.order_no --S.オーダーNo")
            .AppendLine("    ,'' AS order_no_cd --オーダーNo(BCR)")
            .AppendLine("    ,S.item_name AS item_name_h --S.品名")
            .AppendLine("    ,S.sunpou_shiyou AS sunpou_shiyou_h --S.寸法・仕様")
            .AppendLine("    ,H.order_subject --H.物件名")
            .AppendLine("    ,S.ek_no --S.規格外No")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN D.daiwa_name IS NULL")
            .AppendLine("            THEN SUBSTRING(K2.koguchi_color_name, 1, 10) + '/' + SUBSTRING(K.koguchi_color_name, 1, 10)")
            .AppendLine("        ELSE SUBSTRING(K2.koguchi_color_name, 1, 10) + '/' + SUBSTRING(K.koguchi_color_name, 1, 10) + ' ' + SUBSTRING(D.daiwa_name, 1, 10)")
            .AppendLine("        END AS option_name --追記( 面材名/木口名 台輪名 )")
            .AppendLine("    ,LEFT(S.order_no,6) + '-' + RIGHT(S.order_no,4) AS sales_order_no --S.受注番号")
            .AppendLine("    ,CONVERT(VARCHAR, H.shukka_date, 111) AS shukka_date --H.出荷日")
            .AppendLine("    ,L.line_color_name --L.ラインカラー名")
            .AppendLine("    ,S.cad_drawing_no --S.CAD図面番号")
            .AppendLine("    ,'' AS cad_drawing_no_cd --CAD図面番号(BCR用)")
            .AppendLine("    ,S.cad_drawing_no_sub --S.CAD図面番号Sub")
            .AppendLine("    ,'' AS cad_drawing_no_sub_cd --CAD図面番号Sub(BCR用)")
            .AppendLine("    --着工順 = C.組立コース(1文字) + 着工順番号 as chakkoujun")
            .AppendLine("    ,CASE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("        WHEN 'D'")
            .AppendLine("            THEN CASE SUBSTRING(C.kumitate_course, 2, 1)")
            .AppendLine("                    WHEN '3'")
            .AppendLine("                        THEN 'GJ'")
            .AppendLine("                    WHEN '4'")
            .AppendLine("                        THEN 'GX'")
            .AppendLine("                    END")
            .AppendLine("        WHEN 'L'")
            .AppendLine("            THEN 'L' + SUBSTRING(C.kumitate_course, 5, 1)")
            .AppendLine("        ELSE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("        END + C.chakkoujun_no AS chakkoujun --着工順（ヘッダ：透かし文字）")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN I.seizo_no_print_flag = '1'")
            .AppendLine("            THEN 'S/R' --I.製造ナンバーラベル印字フラグ")
            .AppendLine("        ELSE ''")
            .AppendLine("        END AS seizo_no_label --製造ナンバーラベルマーク（明細：透かし文字）")
            .AppendLine("    ,'' AS touchup_pen_code --タッチアップペン品番（明細：透かし文字）")
            .AppendLine("    ,'' AS sukashi2F --2F（明細：透かし文字）")
            .AppendLine("    ,'' AS s_mark --S （明細：透かし文字）")
            .AppendLine("    ,'' AS tantosha --S （フッタ：担当者）")
            .AppendLine("FROM t_seizo_order AS S --S：製造オーダー")
            .AppendLine("INNER JOIN t_chakkoujun_data AS C --C：着工順データ")
            .AppendLine("    ON C.order_no = S.order_no --オーダーNo")
            .AppendLine("INNER JOIN t_sales_order_header AS H --H：受注残ヘッダー")
            .AppendLine("    ON S.sales_order_no = H.sales_order_no --受注番号")
            .AppendLine("INNER JOIN t_sales_order_meisai AS M --M：受注残明細")
            .AppendLine("    ON M.sales_order_no = S.sales_order_no --受注番号")
            .AppendLine("        AND M.sales_order_gyo = S.sales_order_gyo --行番号")
            .AppendLine("LEFT JOIN m_item AS I --I：品目マスタ")
            .AppendLine("    ON SUBSTRING(S.item_no, 1, 6) = I.item_no --品目番号")
            .AppendLine("LEFT JOIN m_tsuiki_option AS T --T：追記オプションマスタ")
            .AppendLine("    ON T.option_type = I.option_type --オプションタイプ")
            .AppendLine("        AND T.option_no = M.option_no --オプションNo")
            .AppendLine("LEFT JOIN m_koguchi_color AS K --K：木口カラーマスタ")
            .AppendLine("    ON K.koguchi_color_code = S.koguchi_color_code --木口カラーコード")
            .AppendLine("LEFT JOIN m_koguchi_color AS K2 --K2：木口カラーマスタ")
            .AppendLine("    ON K2.koguchi_color_code = S.menzai_color_code --面材カラーコード")
            .AppendLine("LEFT JOIN m_daiwa AS D --D：台輪マスタ")
            .AppendLine("    ON D.daiwa_code = M.daiwa_code --台輪コード")
            .AppendLine("LEFT JOIN m_line_color AS L --L：ラインカラーマスタ")
            .AppendLine("    ON L.line_code = M.line_code --ラインコード")
            .AppendLine("        AND L.line_color_no = M.line_color_no --カラー")
            .AppendLine("WHERE C.order_no = @REPLACE --【画面オーダーNo】")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FR001キャビネットピッキングリスト兼チェックシート_別DB用ヘッダ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR001HeaderQuery2() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" DrawingNo AS DrawingNo           --CAD図面番号")
            .AppendLine("FROM")
            .AppendLine(" INJECTION WHERE DrawingNo IN(@REPLACE1,@REPLACE2)")
        End With

        Return query
    End Function


    ''' <summary>
    ''' FR001キャビネットピッキングリスト兼チェックシート_Sマーク情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR001HeaderQuery3() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT p.item_no")
            .AppendLine("FROM t_picking_list_data AS P --P:ピッキングリスト ")
            .AppendLine("WHERE P.order_no = @REPLACE --【画面オーダーNo】 ")
            .AppendLine("    AND P.bumon_code NOT IN (")
            .AppendLine("        '0222'")
            .AppendLine("        ,'0022'")
            .AppendLine("        ,'0223'")
            .AppendLine("        ,'0023'")
            .AppendLine("        )")
            .AppendLine("    AND (")
            .AppendLine("        P.item_name LIKE '%ﾋｷﾀﾞｼﾖｳSUSｲﾀ%'")
            .AppendLine("        OR P.item_name LIKE '%ﾎﾞﾄﾙﾗｯｸﾖｳSUSｲﾀ%'")
            .AppendLine("        OR P.item_name LIKE '%ｽﾃﾝﾚｽｿｺｲﾀ%'")
            .AppendLine("        OR P.item_name LIKE '%ｽﾃﾚｽｿｺｲﾀ%'")
            .AppendLine("        OR P.item_name LIKE '%ｶﾞｲﾁｭｳSUSｿｺｲﾀ%'")
            .AppendLine("        )")
            .AppendLine("")
            .AppendLine("UNION ALL")
            .AppendLine("")
            .AppendLine("SELECT item_no")
            .AppendLine("FROM t_picking_list_data AS P --P:ピッキングリスト ")
            .AppendLine("WHERE P.order_no IN (")
            .AppendLine("        SELECT S2.order_no --S2.オーダーNo ")
            .AppendLine("        FROM t_seizo_order AS S2 --S2:製造オーダー ")
            .AppendLine("        WHERE S2.oya_order_no = @REPLACE --【画面オーダーNo】 ")
            .AppendLine("            AND S2.bumon_code = '0222'")
            .AppendLine("        )")
            .AppendLine("    AND (")
            .AppendLine("        P.item_name LIKE '%ﾋｷﾀﾞｼﾖｳSUSｲﾀ%'")
            .AppendLine("        OR P.item_name LIKE '%ﾎﾞﾄﾙﾗｯｸﾖｳSUSｲﾀ%'")
            .AppendLine("        OR P.item_name LIKE '%ｽﾃﾝﾚｽｿｺｲﾀ%'")
            .AppendLine("        OR P.item_name LIKE '%ｽﾃﾚｽｿｺｲﾀ%'")
            .AppendLine("        OR P.item_name LIKE '%ｶﾞｲﾁｭｳSUSｿｺｲﾀ%'")
            .AppendLine("        )")
        End With
        Return query
    End Function


    ''' <summary>
    ''' FR001キャビネットピッキングリスト兼チェックシート_領域Ａ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR001meisaiA_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("WITH u --#10442 引出M部材対応")
            .AppendLine("AS (")
            .AppendLine("    SELECT CASE ")
            .AppendLine("            --S.一時置場があればS.一時置場を取得")
            .AppendLine("            WHEN S.location_no <> ''")
            .AppendLine("                OR (")
            .AppendLine("                    b.pl_finish_chk_type = '1'")
            .AppendLine("                    AND b.fr001_store_clear = 0")
            .AppendLine("                    )")
            .AppendLine("                THEN S.location_no")
            .AppendLine("                    --S.一時置場が空")
            .AppendLine("            ELSE CASE ")
            .AppendLine("                    --B.透かし区分: '1'且つ、P.部門コードが'0011'以外なら、")
            .AppendLine("                    --C.組立コース(先頭) + C.着工順を取得（2桁）")
            .AppendLine("                    WHEN B.sukashi_type = '1'")
            .AppendLine("                        AND P.bumon_code <> '0011'")
            .AppendLine("                        THEN CASE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("                                WHEN 'D'")
            .AppendLine("                                    THEN CASE SUBSTRING(C.kumitate_course, 2, 1)")
            .AppendLine("                                            WHEN '3'")
            .AppendLine("                                                THEN 'GJ'")
            .AppendLine("                                            WHEN '4'")
            .AppendLine("                                                THEN 'GX'")
            .AppendLine("                                            END")
            .AppendLine("                                WHEN 'L'")
            .AppendLine("                                    THEN 'L' + SUBSTRING(C.kumitate_course, 5, 1)")
            .AppendLine("                                ELSE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("                                END + C.chakkoujun_no")
            .AppendLine("                            --それ以外")
            .AppendLine("                    ELSE CASE ")
            .AppendLine("                            --ストアNoが次の条件なら空白にする")
            .AppendLine("                            WHEN P.store_no LIKE 'AK%'")
            .AppendLine("                                OR P.store_no LIKE 'PF%'")
            .AppendLine("                                OR P.store_no LIKE 'PLS%'")
            .AppendLine("                                THEN ''")
            .AppendLine("                            WHEN C.pic_list_1 = '01'")
            .AppendLine("                                AND P.item_name LIKE '%ｾｲﾀ%'")
            .AppendLine("                                AND P.bumon_code IN (")
            .AppendLine("                                    '0218'")
            .AppendLine("                                    ,'0219'")
            .AppendLine("                                    )")
            .AppendLine("                                AND P.sunpou_shiyou LIKE '%35'")
            .AppendLine("                                THEN ''")
            .AppendLine("                            WHEN C.pic_list_1 = '01'")
            .AppendLine("                                AND P.item_name LIKE '%ｾｲﾀﾎｷｮｳ%'")
            .AppendLine("                                AND P.bumon_code = '1219'")
            .AppendLine("                                AND P.sunpou_shiyou LIKE '%16'")
            .AppendLine("                                THEN ''")
            .AppendLine("                                    --それ以外なら、P.ストアNoを取得")
            .AppendLine("                            ELSE P.store_no")
            .AppendLine("                            END")
            .AppendLine("                    END")
            .AppendLine("            END AS store_no --ストアNo")
            .AppendLine("        ,SUM(P.picking_qty) AS picking_qty --P.必要数量 --#9728")
            .AppendLine("        ,P.item_no --P.構成品目番号")
            .AppendLine("        ,P.item_name --P.品名")
            .AppendLine("        ,CASE ")
            .AppendLine("            WHEN P.menzai_color_code = ''")
            .AppendLine("                AND P.koguchi_color_code = ''")
            .AppendLine("                THEN ''")
            .AppendLine("            ELSE P.menzai_color_code + '/' + P.koguchi_color_code")
            .AppendLine("            END AS color --カラー")
            .AppendLine("        ,P.sunpou_shiyou --P.寸法仕様")
            .AppendLine("        ,CASE ")
            .AppendLine("            WHEN P.item_name LIKE '%ﾄﾞｱｼｰﾙ%'")
            .AppendLine("                THEN 1")
            .AppendLine("            WHEN P.item_name LIKE '%ﾀﾞｲﾜﾖｳ ｱﾀﾞﾌﾟﾀｰ%'")
            .AppendLine("                THEN 2")
            .AppendLine("            WHEN P.item_name LIKE '%ﾀﾞｲﾜﾖｳｱﾀﾞﾌﾟﾀｰ%'")
            .AppendLine("                THEN 3")
            .AppendLine("            WHEN P.item_name LIKE '%ﾗﾍﾞﾙ F4ｽﾀｰ%'")
            .AppendLine("                THEN 4")
            .AppendLine("            ELSE 5")
            .AppendLine("            END AS sort_key_1 --ソートキー1")
            .AppendLine("        ,P.item_no AS item_no_barcd --P.構成品目番号 barcode")
            .AppendLine("        ,p.bumon_code")
            .AppendLine("        ,CASE ")
            .AppendLine("            WHEN EXISTS (")
            .AppendLine("                    SELECT *")
            .AppendLine("                    FROM t_seizo_order")
            .AppendLine("                    WHERE oya_order_no = p.order_no")
            .AppendLine("                        AND item_no = p.item_no")
            .AppendLine("                    )")
            .AppendLine("                THEN 1")
            .AppendLine("            WHEN P.store_no LIKE 'AK%'")
            .AppendLine("                OR P.store_no LIKE 'PF%'")
            .AppendLine("                OR P.store_no LIKE 'PLS%'")
            .AppendLine("                THEN 2")
            .AppendLine("            WHEN P.store_no LIKE 'P[0-9][0-9][0-9]' --#9621")
            .AppendLine("                THEN 3")
            .AppendLine("            WHEN P.store_no LIKE 'X-%' --#9621")
            .AppendLine("                THEN 4")
            .AppendLine("                    --WHEN P.store_no LIKE '52_____P%' --#9690")
            .AppendLine("                    --    THEN 5 --#9690")
            .AppendLine("            ELSE 6")
            .AppendLine("            END AS sort_key_2")
            .AppendLine("        ,CASE --#10637")
            .AppendLine("            WHEN store_no LIKE '5____-_%'")
            .AppendLine("                THEN SUBSTRING(store_no, 1, 7)")
            .AppendLine("            ELSE store_no")
            .AppendLine("            END sort_key_3")
            .AppendLine("        ,CASE --#10637")
            .AppendLine("            WHEN store_no LIKE '5____-_P%'")
            .AppendLine("                THEN 1")
            .AppendLine("            ELSE 2")
            .AppendLine("            END sort_key_4")
            .AppendLine("        ,p.store_no AS pic_store_no")
            .AppendLine("    FROM t_picking_list_data AS P --P:ピッキングリスト")
            .AppendLine("    INNER JOIN t_chakkoujun_data AS C --C:着工順データ")
            .AppendLine("        ON C.order_no = P.order_no --オーダーNo")
            .AppendLine("    LEFT JOIN (")
            .AppendLine("        SELECT DISTINCT location_no")
            .AppendLine("            ,oya_order_no")
            .AppendLine("            ,item_no")
            .AppendLine("        FROM t_seizo_order")
            .AppendLine("        ) AS S --S:製造オーダー")
            .AppendLine("        ON P.order_no = S.oya_order_no --子オーダー = 親オーダー")
            .AppendLine("            AND P.item_no = S.item_no --品目番号")
            .AppendLine("    LEFT JOIN m_bumon AS B --B:部門マスタ")
            .AppendLine("        ON P.bumon_code = B.bumon_code --部門コード")
            .AppendLine("    WHERE P.order_no = @REPLACE --【画面オーダーNo】")
            .AppendLine("        AND P.bumon_code NOT IN (")
            .AppendLine("            '0222'")
            .AppendLine("            ,'0022'")
            .AppendLine("            ,'0223'")
            .AppendLine("            ,'0023'")
            .AppendLine("            )")
            .AppendLine("    GROUP BY p.order_no")
            .AppendLine("        ,location_no")
            .AppendLine("        ,store_no --ストアNo")
            .AppendLine("        ,B.sukashi_type")
            .AppendLine("        ,c.kumitate_course")
            .AppendLine("        ,c.chakkoujun_no")
            .AppendLine("        ,c.pic_list_1")
            .AppendLine("        ,P.item_no --P.構成品目番号")
            .AppendLine("        ,P.item_name --P.品名")
            .AppendLine("        ,P.menzai_color_code")
            .AppendLine("        ,P.koguchi_color_code")
            .AppendLine("        ,P.sunpou_shiyou --P.寸法仕様")
            .AppendLine("        ,P.bumon_code")
            .AppendLine("        ,B.pl_finish_chk_type")
            .AppendLine("        ,B.fr001_store_clear")
            .AppendLine("    ")
            .AppendLine("    UNION ALL")
            .AppendLine("    ")
            .AppendLine("    SELECT (")
            .AppendLine("            SELECT location_no")
            .AppendLine("            FROM t_seizo_order")
            .AppendLine("            WHERE order_no = @REPLACE")
            .AppendLine("            )")
            .AppendLine("        ,order_qty AS picking_qty --P.必要数量 --#9728")
            .AppendLine("        ,item_no --P.構成品目番号")
            .AppendLine("        ,item_name --P.品名")
            .AppendLine("        ,CASE ")
            .AppendLine("            WHEN s.menzai_color_code = ''")
            .AppendLine("                AND s.koguchi_color_code = ''")
            .AppendLine("                THEN ''")
            .AppendLine("            ELSE s.menzai_color_code + '/' + s.koguchi_color_code")
            .AppendLine("            END AS color --カラー")
            .AppendLine("        ,sunpou_shiyou --P.寸法仕様")
            .AppendLine("        ,5 AS sort_key_1 --ソートキー1")
            .AppendLine("        ,item_no AS item_no_barcd --P.構成品目番号 barcode")
            .AppendLine("        ,s.bumon_code")
            .AppendLine("        ,1")
            .AppendLine("        ,''")
            .AppendLine("		,''")
            .AppendLine("		,''")
            .AppendLine("    FROM t_seizo_order s")
            .AppendLine("    INNER JOIN m_bumon b")
            .AppendLine("        ON s.bumon_code = b.bumon_code")
            .AppendLine("    WHERE oya_order_no = @REPLACE --【画面オーダーNo】")
            .AppendLine("        AND order_no <> oya_order_no")
            .AppendLine("        AND item_no NOT IN (")
            .AppendLine("            SELECT item_no")
            .AppendLine("            FROM t_picking_list_data")
            .AppendLine("            WHERE order_no = @REPLACE")
            .AppendLine("            )")
            .AppendLine("        AND b.pl_finish_chk_type = '1'")
            .AppendLine("    )")
            .AppendLine("SELECT store_no")
            .AppendLine("    ,picking_qty")
            .AppendLine("    ,item_no")
            .AppendLine("    ,item_name")
            .AppendLine("    ,color")
            .AppendLine("    ,sunpou_shiyou")
            .AppendLine("    ,sort_key_1")
            .AppendLine("    ,item_no_barcd")
            .AppendLine("    ,bumon_code")
            .AppendLine("    ,sort_key_2")
            .AppendLine("    ,sort_key_3")
            .AppendLine("    ,sort_key_4")
            .AppendLine("FROM u")
            .AppendLine("ORDER BY sort_key_1")
            .AppendLine("    ,sort_key_2")
            .AppendLine("    ,sort_key_3")
            .AppendLine("    ,sort_key_4")
            .AppendLine("    ,pic_store_no")
            .AppendLine("    ,bumon_code")
            .AppendLine("    ,item_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR001キャビネットピッキングリスト兼チェックシート_領域Ｂ情報クエリ生成メソッド
    ''' ・詳細設計書では、製造オーダーで取得したオーダーNoごとに、ピッキングデータを取得しているが
    ''' 　都度、ピッキングデータ取得SQLを実行することになるため、
    ''' 　製造オーダーで取得するオーダーNoをサブクエリ化し、UNION ALLで一纏めに取得する。
    ''' ・レコード順を製造オーダー、ピッキングデータで交互にデータが並ぶよう
    ''' 　sort1とROW_NUMBER()でソート順を設け、
    ''' 　製造オーダーでは、オーダーNo、品目コード順に。
    ''' 　ピッキングデータでは、オーダーNo、ストアNo、品目コード順にしている
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR001meisaiB_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("    '' AS store_no  --ストアNo")
            .AppendLine("  , S.order_qty  AS qty    --S.発注数量")
            .AppendLine("  , S.item_no       --S.品目番号")
            .AppendLine("  , S.item_name     --S.品名")
            .AppendLine("  , '' AS color     --カラー")
            .AppendLine("  , S.sunpou_shiyou --S.寸法仕様")
            .AppendLine("  , S.order_no      --S.オーダーNo")
            .AppendLine("  , '1' as sort1")
            .AppendLine("  , S.item_no AS item_no_barcd --S.品目番号 barcode")
            .AppendLine("  , ROW_NUMBER() OVER (PARTITION BY 1 ORDER BY S.order_no, S.item_no) as add_no")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order AS S       --S:製造オーダー")
            .AppendLine("WHERE")
            .AppendLine("  S.oya_order_no = @REPLACE  --【画面オーダーNo】")
            .AppendLine("  AND S.bumon_code = '0222'")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT")
            .AppendLine("  CASE")
            .AppendLine("    --ストアNoが次の条件なら空白にする")
            .AppendLine("  WHEN P.store_no LIKE 'AK%'")
            .AppendLine("      OR P.store_no LIKE 'PF%'")
            .AppendLine("      OR P.store_no LIKE 'PLS%' THEN ''")
            .AppendLine("        --それ以外なら、P.ストアNoを取得")
            .AppendLine("  ELSE P.store_no      --P.ストアNo")
            .AppendLine("  END AS store_no   --ストアNo")
            .AppendLine("  , P.picking_qty AS qty   --P.必要数量")
            .AppendLine("  , P.item_no       --P.構成品目番号")
            .AppendLine("  , P.item_name     --P.品名")
            .AppendLine("  , '' AS color     --カラー")
            .AppendLine("  , P.sunpou_shiyou --P.寸法仕様")
            .AppendLine("  , P.order_no      --P.オーダーNo")
            .AppendLine("  , '2' as sort1")
            .AppendLine("  , P.item_no AS item_no_barcd --P.構成品目番号 barcode")
            .AppendLine("  , ROW_NUMBER() OVER (PARTITION BY 1 ORDER BY P.order_no, P.store_no, P.item_no) as add_no")
            .AppendLine("FROM")
            .AppendLine("  t_picking_list_data AS P  --P:ピッキングリスト")
            .AppendLine("WHERE")
            .AppendLine("  P.order_no IN (")
            .AppendLine("    SELECT S2.order_no               --S2.オーダーNo")
            .AppendLine("    FROM   t_seizo_order AS S2       --S2:製造オーダー")
            .AppendLine("    WHERE")
            .AppendLine("    S2.oya_order_no = @REPLACE  --【画面オーダーNo】")
            .AppendLine("    AND S2.bumon_code = '0222'")
            .AppendLine("  )")
            .AppendLine("  AND P.bumon_code <> '0022'")
            .AppendLine("")
            .AppendLine("ORDER BY")
            .AppendLine(" order_no, sort1, add_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR001キャビネットピッキングリスト兼チェックシート_領域Ｃ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR001meisaiC_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("    S.location_no AS store_no  --ストアNo")
            .AppendLine("  , S.order_qty  AS qty    --S.発注数量")
            .AppendLine("  , S.item_no       --S.品目番号")
            .AppendLine("  , S.item_name     --S.品名")
            .AppendLine("  , '' AS color     --カラー")
            .AppendLine("  , S.sunpou_shiyou --S.寸法仕様")
            .AppendLine("  , S.order_no      --S.オーダーNo")
            .AppendLine("  , S.item_no AS item_no_barcd --S.品目番号 barcode")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order AS S       --S:製造オーダー")
            .AppendLine("WHERE")
            .AppendLine("  S.oya_order_no = @REPLACE  --【画面オーダーNo】")
            .AppendLine("  AND S.bumon_code = '0022'")
            .AppendLine("ORDER BY")
            .AppendLine(" S.location_no, S.order_no, S.item_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR003扉引出ピッキングリスト(単品ASM用)_ヘッダ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR003HeaderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  S.order_no                                      --S.オーダーNo")
            .AppendLine("  , '' as order_no_cd                             --オーダーNo(BCR用)")
            .AppendLine("  , S.item_name as item_name_h                    --S.品名")
            .AppendLine("  , J.order_subject                               --J.お客様名（物件名）")
            .AppendLine("  , S.ek_no                                       --S.特注番号（規格外番号）")
            .AppendLine("  , S.cad_drawing_no                              --S.CAD図面番号")
            .AppendLine("  , '' as cad_drawing_no_cd                       --CAD図面番号(BCR用)")
            .AppendLine("  , S.sales_order_no                              --S.受注番号")
            .AppendLine("  , M.comment_1 + M.comment_2 as comment1_2       --M.追記1,S.追記2")
            .AppendLine("  , CONVERT(varchar, J.shukka_date, 11) AS shukka_date  --S.出荷日")
            .AppendLine("  , L.line_color_name                             --L.ラインカラー名")
            .AppendLine("  , S.order_memo_1 + S.order_memo_2 as memo1_2    --S.注記1,S.注記2")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order as S                              --S:製造オーダー")
            .AppendLine("  INNER JOIN t_sales_order_meisai as M            --M:受注残データ明細")
            .AppendLine("    ON  S.sales_order_no = M.sales_order_no          --受注番号")
            .AppendLine("    AND S.sales_order_gyo = M.sales_order_gyo        --行番号")
            .AppendLine("  INNER JOIN t_sales_order_header as J            --J:受注残データ見出し")
            .AppendLine("    ON M.sales_order_no = J.sales_order_no           --受注番号")
            .AppendLine("  INNER JOIN m_line_color as L                    --L:ラインカラーマスタ")
            .AppendLine("    ON  J.line_code = L.line_code                    --ラインコード")
            .AppendLine("    AND J.line_color_no = L.line_color_no            --ラインカラーコード")
            .AppendLine("WHERE ")
            .AppendLine("  S.order_no = @REPLACE                           --オーダーNo")
            .AppendLine("  AND S.oya_order_no = @REPLACE                   --親オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR003扉引出ピッキングリスト(単品ASM用)_領域Ａ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR003meisaiA_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  S.order_no                              --S.オーダーNo")
            .AppendLine("  , S.location_no as store_no             --S.一時置場")
            .AppendLine("  , CONVERT(varchar,FLOOR(S.order_qty)) as qty  --S.発注数量")
            .AppendLine("  , S.item_no                             --S.品目番号")
            .AppendLine("  , S.item_name                           --S.品名")
            .AppendLine("  , '' as color                           --カラー(空)")
            .AppendLine("  , S.sunpou_shiyou                       --S.寸法・仕様")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order as S                      --S:製造オーダー")
            .AppendLine("WHERE ")
            .AppendLine(" S.order_no <> @REPLACE                   --S.オーダーNo")
            .AppendLine(" AND S.oya_order_no = @REPLACE            --S.親オーダーNo")
            .AppendLine(" AND S.bumon_code in ('0022','0023')      --S.部門コード")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR003扉引出ピッキングリスト(単品ASM用)_領域Ｂ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR003meisaiB_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  P.store_no                                      --P.ストア番号")
            .AppendLine("  , CASE")
            .AppendLine("    WHEN SUBSTRING(P.store_no, 1, 1) = 'P'")
            .AppendLine("    OR P.item_name like '%ﾋｷﾀﾞｼﾖｳSUSｲﾀ%'")
            .AppendLine("      THEN '1'")
            .AppendLine("    WHEN P.item_name like '%ﾎﾞﾄﾙﾗｯｸﾖｳSUSｲﾀ%'")
            .AppendLine("    OR P.item_name like '%ｽﾃﾝﾚｽｿｺｲﾀ%'")
            .AppendLine("    OR P.item_name like '%ｽﾃﾚｽｿｺｲﾀ%'")
            .AppendLine("      THEN '2'")
            .AppendLine("    WHEN SUBSTRING(P.store_no, 1, 1) = 'Z'")
            .AppendLine("      THEN '3'")
            .AppendLine("    WHEN SUBSTRING(P.store_no, 1, 2) = 'PF'")
            .AppendLine("      THEN '4'")
            .AppendLine("    WHEN SUBSTRING(P.store_no, 1, 1) = 'A'")
            .AppendLine("      THEN '6'")
            .AppendLine("    ELSE '5'")
            .AppendLine("    END as sort_no                                --ソート番号を判定")
            .AppendLine("  , CONVERT(varchar,FLOOR(SUM(P.picking_qty))) as qty  --P.合計数量")
            .AppendLine("  , P.item_no                                     --P.構成品目番号")
            .AppendLine("  , P.item_name                                   --P.品名")
            .AppendLine("  , '' as color                                   --カラー(空)")
            .AppendLine("  , P.sunpou_shiyou                               --P.寸法・仕様")
            .AppendLine("FROM ")
            .AppendLine("  t_picking_list_data as P                        --P:ピッキングリストデータ")
            .AppendLine("WHERE ")
            .AppendLine("  P.bumon_code in ('0051', '0053')")
            .AppendLine("  AND P.order_no in ( ")
            .AppendLine("    SELECT S.order_no                             --S.オーダーNo")
            .AppendLine("    FROM t_seizo_order as S                       --S:製造オーダー")
            .AppendLine("    WHERE")
            .AppendLine("      S.order_no = @REPLACE                      --S.オーダーNo")
            .AppendLine("  )")
            .AppendLine("GROUP BY ")
            .AppendLine("  P.store_no            --P.ストア番号")
            .AppendLine("  , P.item_no           --P.構成品目番号")
            .AppendLine("  , P.item_name         --P.品名")
            .AppendLine("  , P.sunpou_shiyou     --P.寸法・仕様")
            .AppendLine("ORDER BY ")
            .AppendLine("  sort_no ASC")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR003扉引出ピッキングリスト(単品ASM用)_領域Ｃ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR003meisaiC_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  CASE")
            .AppendLine("  WHEN S.location_no = '' ")
            .AppendLine("    OR S.location_no IS NULL")
            .AppendLine("    THEN (")
            .AppendLine("           SELECT chakkoujun_no")
            .AppendLine("           FROM t_chakkoujun_data")
            .AppendLine("           WHERE order_no = @REPLACE ")
            .AppendLine("         )")
            .AppendLine("  ELSE S.location_no")
            .AppendLine("  END AS store_no                             --S.一時置場")
            .AppendLine("  , CONVERT(varchar,FLOOR(SUM(P.picking_qty))) as qty  --P.合計数量")
            .AppendLine("  , P.item_no                                 --P.構成品目番号")
            .AppendLine("  , P.item_name                               --P.品名")
            .AppendLine("  , CASE")
            .AppendLine("    WHEN (P.menzai_color_code = '' OR P.menzai_color_code IS NULL)")
            .AppendLine("         AND (P.koguchi_color_code = '' OR P.koguchi_color_code IS NULL)")
            .AppendLine("    THEN ''")
            .AppendLine("    ELSE P.menzai_color_code + '/' + P.koguchi_color_code --面材カラー/木口カラーID")
            .AppendLine("    END as color                              -- カラー")
            .AppendLine("  , P.sunpou_shiyou                           --P.寸法・仕様")
            .AppendLine("FROM ")
            .AppendLine("  t_picking_list_data as P                    --P:ピッキングリストデータ")
            .AppendLine("  INNER JOIN t_seizo_order as S               --S:製造オーダー")
            .AppendLine("  ON P.order_no = S.order_no                     --オーダーNo")
            .AppendLine("WHERE ")
            .AppendLine("   P.bumon_code NOT IN ('0051','0053','0023','0022')")
            .AppendLine("   AND")
            .AppendLine("   P.order_no in (")
            .AppendLine("     SELECT S.order_no                         --S.オーダーNo")
            .AppendLine("     FROM t_seizo_order as S                   --S:製造オーダー")
            .AppendLine("     WHERE")
            .AppendLine("       S.order_no = @REPLACE                  --オーダーNo")
            .AppendLine("   )")
            .AppendLine("GROUP BY ")
            .AppendLine("  S.location_no")
            .AppendLine("  , P.item_no              --構成品目番号")
            .AppendLine("  , P.item_name            --品名")
            .AppendLine("  , P.sunpou_shiyou        --寸法仕様")
            .AppendLine("  , P.menzai_color_code")
            .AppendLine("  , P.koguchi_color_code")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR004未完了リスト情報１クエリ生成メソッド
    ''' ・ヘッダ、明細（製造オーダー＋ピッキングリスト）
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR004_1Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("WITH ME AS (")
            .AppendLine("        SELECT --未完了明細①")
            .AppendLine("            @REPLACE AS order_no_para")
            .AppendLine("            ,'1' AS sort_no")
            .AppendLine("            ,S.order_no --S.オーダーNo")
            .AppendLine("            ,S.item_no --S.品目番号")
            .AppendLine("            ,S.item_name --S.品名")
            .AppendLine("            ,S.sunpou_shiyou --S.寸法・仕様")
            .AppendLine("            ,S.bumon_code --S.部門コード")
            .AppendLine("            ,CONVERT(VARCHAR, FLOOR(S.order_qty)) AS qty --S.発注数量")
            .AppendLine("        FROM t_seizo_order S --S:製造オーダー")
            .AppendLine("        WHERE S.order_status < '40' --S.オーダー状態")
            .AppendLine("            AND S.oya_order_no = (")
            .AppendLine("                --S.参照番号（親オーダー）")
            .AppendLine("                SELECT S2.order_no")
            .AppendLine("                FROM t_seizo_order AS S2")
            .AppendLine("                WHERE S2.order_no = @REPLACE --入力.オーダーNo 5061480010")
            .AppendLine("                )")
            .AppendLine("            AND S.bumon_code IN (")
            .AppendLine("                SELECT bumon_code")
            .AppendLine("                FROM m_bumon")
            .AppendLine("                WHERE pl_finish_chk_type = 1 --B.PL完了チェック部門1-3")
            .AppendLine("                )")
            .AppendLine("        ")
            .AppendLine("        UNION ALL")
            .AppendLine("        ")
            .AppendLine("        SELECT --未完了明細②")
            .AppendLine("            @REPLACE AS order_no_para")
            .AppendLine("            ,'2' AS sort_no")
            .AppendLine("            ,'' AS order_no --P.オーダーNo")
            .AppendLine("            ,P.item_no --P.構成品目番号")
            .AppendLine("            ,P.item_name --P.品名")
            .AppendLine("            ,P.sunpou_shiyou --P.寸法・仕様")
            .AppendLine("            ,P.bumon_code --P.部門コード")
            .AppendLine("            ,CONVERT(VARCHAR, FLOOR(P.picking_qty)) AS qty --P.ピッキング必要数量")
            .AppendLine("        FROM t_picking_list_data AS P --P:ピッキングリスト")
            .AppendLine("        WHERE (")
            .AppendLine("                P.item_no = '159999' --構成品目番号")
            .AppendLine("                OR LEFT(P.item_no, 5) = 'Q1599'")
            .AppendLine("                )")
            .AppendLine("            AND P.store_no = '' --P.ストア番号")
            .AppendLine("            AND P.order_no = (")
            .AppendLine("                SELECT S2.order_no")
            .AppendLine("                FROM t_seizo_order AS S2 --S2:製造オーダー")
            .AppendLine("                WHERE S2.order_no = @REPLACE --入力.オーダーNo")
            .AppendLine("                )")
            .AppendLine("        )")
            .AppendLine("")
            .AppendLine("Select")
            .AppendLine("    --ヘッダ部")
            .AppendLine("    J.tenpo_name --H.店舗名")
            .AppendLine("    ,J.order_subject --H.物件名")
            .AppendLine("    ,L.line_color_name --L.ラインカラー名称")
            .AppendLine("    ,CONVERT(VARCHAR, FLOOR(S.order_qty)) As order_qty_h --S.発注数量")
            .AppendLine("    ,CONVERT(VARCHAR, J.shukka_date, 111) As shukka_date --J.出荷日")
            .AppendLine("    ,S.order_no As order_no_h --S.オーダーNo")
            .AppendLine("    ,S.item_no As item_no_h --S.品目番号")
            .AppendLine("    ,S.item_name As item_name_h --S.品名")
            .AppendLine("    ,S.sunpou_shiyou As sunpou_shiyou_h --S.寸法・仕様")
            .AppendLine("    ,CONVERT(VARCHAR, C.seisan_date, 111) As seisan_date_h --C.生産日")
            .AppendLine("    ,Case ")
            .AppendLine("        When C.seisan_cycle = '0'")
            .AppendLine("            THEN 'AM'")
            .AppendLine("        ELSE 'PM'")
            .AppendLine("        END AS seisan_cycle --C.サイクル")
            .AppendLine("    --着工順 = C.組立コース(1文字) + 着工順番号 as chakkoujun")
            .AppendLine("    --,LEFT(c.kumitate_course, 1) + C.chakkoujun_no AS chakkoujun_h")
            .AppendLine("     ,Case SUBSTRING(c.kumitate_course, 1, 1)")
            .AppendLine("       When 'D'")
            .AppendLine("           THEN")
            .AppendLine("               CASE SUBSTRING(C.kumitate_course, 2, 1)")
            .AppendLine("                   WHEN '3'")
            .AppendLine("                       THEN 'GJ'")
            .AppendLine("                   WHEN '4'")
            .AppendLine("                       THEN 'GX'")
            .AppendLine("               END")
            .AppendLine("       WHEN 'L'")
            .AppendLine("           THEN 'L' + SUBSTRING(C.kumitate_course, 5, 1)")
            .AppendLine("       ELSE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("      END + C.chakkoujun_no AS chakkoujun_h")
            .AppendLine("    ,S.ek_no --S.規格外番号")
            .AppendLine("    --生産日出力文字列 = C.生産日(2文字) + C.生産サイクル文字変換")
            .AppendLine("    ,SUBSTRING(CONVERT(VARCHAR, C.seisan_date, 12), 5, 2) + CASE ")
            .AppendLine("        WHEN C.seisan_cycle = '0'")
            .AppendLine("            THEN 'AM'")
            .AppendLine("        ELSE 'PM'")
            .AppendLine("        END AS seisan_date")
            .AppendLine("    --明細部")
            .AppendLine("    ,ME.sort_no --ME.ソート用ナンバー")
            .AppendLine("    ,Me.order_no --Me.オーダーNo")
            .AppendLine("    ,Me.item_no --Me.構成品目番号")
            .AppendLine("    ,Me.item_name --Me.品名")
            .AppendLine("    ,Me.sunpou_shiyou --Me.寸法・仕様")
            .AppendLine("    ,Me.bumon_code --Me.部門コード")
            .AppendLine("    ,Me.qty --Me.ピッキング必要数量")
            .AppendLine("FROM t_seizo_order As S --S製造オーダー")
            .AppendLine("INNER JOIN t_sales_order_header AS J --J:受注残見出し")
            .AppendLine("    ON S.sales_order_no = J.sales_order_no --受注番号")
            .AppendLine("INNER JOIN m_line_color AS L --L:ラインカラーマスタ")
            .AppendLine("    ON J.line_code = L.line_code --ライン")
            .AppendLine("        AND J.line_color_no = L.line_color_no --カラー")
            .AppendLine("INNER JOIN t_chakkoujun_data C --C着工順データ")
            .AppendLine("    ON S.order_no = C.order_no --オーダーNo")
            .AppendLine("INNER JOIN ME")
            .AppendLine("    ON S.order_no = ME.order_no_para")
            .AppendLine("WHERE S.order_no = @REPLACE --入力.オーダーNo")
            .AppendLine("ORDER BY ME.sort_no")
            .AppendLine("    ,ME.order_no")
            .AppendLine("    ,ME.item_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR004未完了リスト情報２クエリ生成メソッド
    ''' ・ヘッダ、明細（ピッキングリストのみ）
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR004_2Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("--ヘッダ部")
            .AppendLine("   J.tenpo_name                       --H.店舗名")
            .AppendLine(" , J.order_subject                    --H.物件名")
            .AppendLine(" , L.line_color_name                  --L.ラインカラー名称")
            .AppendLine(" , CONVERT(varchar,FLOOR(S.order_qty)) as order_qty_h --S.発注数量")
            .AppendLine(" , CONVERT(varchar, J.shukka_date, 111) as shukka_date  --J.出荷日")
            .AppendLine(" , S.order_no as order_no_h           --S.オーダーNo")
            .AppendLine(" , S.item_no as item_no_h             --S.品目番号")
            .AppendLine(" , S.item_name as item_name_h         --S.品名")
            .AppendLine(" , S.sunpou_shiyou as sunpou_shiyou_h --S.寸法・仕様")
            .AppendLine(" , CONVERT(varchar, C.seisan_date, 111) as seisan_date_h --C.生産日")
            .AppendLine(" ,  CASE")
            .AppendLine("   WHEN C.seisan_cycle = '0' THEN 'AM'")
            .AppendLine("   ELSE 'PM' END as seisan_cycle      --C.サイクル")
            .AppendLine("   --着工順 = C.組立コース(1文字) + 着工順番号 as chakkoujun")
            .AppendLine("   --, LEFT(c.kumitate_course, 1) + C.chakkoujun_no as chakkoujun_h")
            .AppendLine("  ,Case SUBSTRING(c.kumitate_course, 1, 1)")
            .AppendLine("       When 'D'")
            .AppendLine("           THEN")
            .AppendLine("               CASE SUBSTRING(C.kumitate_course, 2, 1)")
            .AppendLine("                   WHEN '3'")
            .AppendLine("                       THEN 'GJ'")
            .AppendLine("                   WHEN '4'")
            .AppendLine("                       THEN 'GX'")
            .AppendLine("               END")
            .AppendLine("       WHEN 'L'")
            .AppendLine("           THEN 'L' + SUBSTRING(C.kumitate_course, 5, 1)")
            .AppendLine("       ELSE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("      END + C.chakkoujun_no AS chakkoujun_h")
            .AppendLine(" , S.ek_no                            --S.規格外番号")
            .AppendLine("   --生産日出力文字列 = C.生産日(2文字) + C.生産サイクル文字変換")
            .AppendLine(" , SUBSTRING(CONVERT(varchar, C.seisan_date, 12),5,2) +")
            .AppendLine("   CASE")
            .AppendLine("   WHEN C.seisan_cycle = '0' THEN 'AM'")
            .AppendLine("   ELSE 'PM' END as seisan_date")
            .AppendLine("--明細部")
            .AppendLine(" , ME.sort_no                         --ME.ソート用ナンバー")
            .AppendLine(" , ME.order_no                        --ME.オーダーNo")
            .AppendLine(" , ME.item_no                         --ME.構成品目番号")
            .AppendLine(" , ME.item_name                       --ME.品名")
            .AppendLine(" , ME.sunpou_shiyou                   --ME.寸法・仕様")
            .AppendLine(" , ME.bumon_code                      --ME.部門コード")
            .AppendLine(" , ME.qty                             --ME.ピッキング必要数量")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order as S                        --S:製造オーダー")
            .AppendLine(" INNER JOIN t_sales_order_header as J      --J:受注残見出し")
            .AppendLine(" ON S.sales_order_no = J.sales_order_no        --受注番号")
            .AppendLine(" INNER JOIN m_line_color as L              --L:ラインカラーマスタ")
            .AppendLine(" ON J.line_code = L.line_code                  --ライン")
            .AppendLine("    AND J.line_color_no = L.line_color_no      --カラー")
            .AppendLine(" INNER JOIN t_chakkoujun_data C            --C:着工順データ")
            .AppendLine(" ON S.order_no = C.order_no                    --オーダーNo")
            .AppendLine(" INNER JOIN (")
            .AppendLine("    SELECT --未完了明細②")
            .AppendLine("      @REPLACE as order_no_para")
            .AppendLine("     , '2' as sort_no")
            .AppendLine("     , '' as order_no             --P.オーダーNo")
            .AppendLine("     , P.item_no                  --P.構成品目番号")
            .AppendLine("     , P.item_name                --P.品名")
            .AppendLine("     , P.sunpou_shiyou            --P.寸法・仕様")
            .AppendLine("     , P.bumon_code               --P.部門コード")
            .AppendLine("     , CONVERT(varchar,FLOOR(P.picking_qty)) as qty  --P.ピッキング必要数量")
            .AppendLine("    FROM")
            .AppendLine("     t_picking_list_data as P     --P:ピッキングリスト")
            .AppendLine("    WHERE")
            .AppendLine("     (")
            .AppendLine("      P.item_no = '159999'        --構成品目番号")
            .AppendLine("        OR LEFT(P.item_no,5)='Q1599'")
            .AppendLine("      )")
            .AppendLine("     AND P.store_no = ''          --P.ストア番号")
            .AppendLine("     AND P.order_no = (")
            .AppendLine("        SELECT S2.order_no")
            .AppendLine("        FROM t_seizo_order as S2  --S2:製造オーダー")
            .AppendLine("        WHERE S2.order_no = @REPLACE      --入力.オーダーNo")
            .AppendLine("      )")
            .AppendLine(" ) as ME --明細②テーブル")
            .AppendLine(" ON S.order_no = ME.order_no_para")
            .AppendLine(" WHERE")
            .AppendLine("    S.order_no = @REPLACE                 --入力.オーダーNo")
            .AppendLine(" ORDER BY ME.sort_no, ME.order_no, ME.item_no")
        End With

        Return query
    End Function
    ''' <summary>
    ''' FR004未完了リスト情報３クエリ生成メソッド
    ''' ・ヘッダ、明細（ピッキングリストのみ　引出用）
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR004_3Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("--ヘッダ部")
            .AppendLine("   J.tenpo_name                       --H.店舗名")
            .AppendLine(" , J.order_subject                    --H.物件名")
            .AppendLine(" , L.line_color_name                  --L.ラインカラー名称")
            .AppendLine(" , CONVERT(varchar,FLOOR(S.order_qty)) as order_qty_h --S.発注数量")
            .AppendLine(" , CONVERT(varchar, J.shukka_date, 111) as shukka_date  --J.出荷日")
            .AppendLine(" , S.order_no as order_no_h           --S.オーダーNo")
            .AppendLine(" , S.item_no as item_no_h             --S.品目番号")
            .AppendLine(" , S.item_name as item_name_h         --S.品名")
            .AppendLine(" , S.sunpou_shiyou as sunpou_shiyou_h --S.寸法・仕様")
            .AppendLine(" , CONVERT(varchar, C.seisan_date, 111) as seisan_date_h --C.生産日")
            .AppendLine(" ,  CASE")
            .AppendLine("   WHEN C.seisan_cycle = '0' THEN 'AM'")
            .AppendLine("   ELSE 'PM' END as seisan_cycle      --C.サイクル")
            .AppendLine("   --着工順 = C.組立コース(1文字) + 着工順番号 as chakkoujun")
            .AppendLine(" , LEFT(c.kumitate_course, 1) + C.chakkoujun_no as chakkoujun_h")
            .AppendLine(" , S.ek_no                            --S.規格外番号")
            .AppendLine("   --生産日出力文字列 = C.生産日(2文字) + C.生産サイクル文字変換")
            .AppendLine(" , SUBSTRING(CONVERT(varchar, C.seisan_date, 12),5,2) +")
            .AppendLine("   CASE")
            .AppendLine("   WHEN C.seisan_cycle = '0' THEN 'AM'")
            .AppendLine("   ELSE 'PM' END as seisan_date")
            .AppendLine("--明細部")
            .AppendLine(" , ME.sort_no                         --ME.ソート用ナンバー")
            .AppendLine(" , ME.order_no                        --ME.オーダーNo")
            .AppendLine(" , ME.item_no                         --ME.構成品目番号")
            .AppendLine(" , ME.item_name                       --ME.品名")
            .AppendLine(" , ME.sunpou_shiyou                   --ME.寸法・仕様")
            .AppendLine(" , ME.bumon_code                      --ME.部門コード")
            .AppendLine(" , ME.qty                             --ME.ピッキング必要数量")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order as S                        --S:製造オーダー")
            .AppendLine(" INNER JOIN t_sales_order_header as J      --J:受注残見出し")
            .AppendLine(" ON S.sales_order_no = J.sales_order_no        --受注番号")
            .AppendLine(" INNER JOIN m_line_color as L              --L:ラインカラーマスタ")
            .AppendLine(" ON J.line_code = L.line_code                  --ライン")
            .AppendLine("    AND J.line_color_no = L.line_color_no      --カラー")
            .AppendLine(" INNER JOIN t_chakkoujun_data C            --C:着工順データ")
            .AppendLine(" ON S.order_no = C.order_no                    --オーダーNo")
            .AppendLine(" INNER JOIN (")
            .AppendLine("    SELECT --未完了明細②")
            .AppendLine("      @REPLACE as order_no_para")
            .AppendLine("     , '2' as sort_no")
            .AppendLine("     , '' as order_no             --P.オーダーNo")
            .AppendLine("     , P.item_no                  --P.構成品目番号")
            .AppendLine("     , P.item_name                --P.品名")
            .AppendLine("     , P.sunpou_shiyou            --P.寸法・仕様")
            .AppendLine("     , P.bumon_code               --P.部門コード")
            .AppendLine("     , CONVERT(varchar,FLOOR(P.picking_qty)) as qty  --P.ピッキング必要数量")
            .AppendLine("    FROM")
            .AppendLine("     t_picking_list_data as P     --P:ピッキングリスト")
            .AppendLine("    WHERE")
            .AppendLine("     (")
            .AppendLine("      P.item_no = '159999'        --構成品目番号")
            .AppendLine("        OR LEFT(P.item_no,5)='Q1599'")
            .AppendLine("      )")
            .AppendLine("     AND P.store_no = ''          --P.ストア番号")
            .AppendLine("     AND P.order_no IN (")
            .AppendLine("        SELECT S2.order_no")
            .AppendLine("        FROM t_seizo_order as S2  --S2:製造オーダー")
            .AppendLine("        WHERE S2.oya_order_no = @REPLACE      --入力.オーダーNo")
            .AppendLine("              and S2.bumon_code = '0223'")
            .AppendLine("      )")
            .AppendLine(" ) as ME --明細②テーブル")
            .AppendLine(" ON S.order_no = ME.order_no_para")
            .AppendLine(" WHERE")
            .AppendLine("    S.order_no = @REPLACE                 --入力.オーダーNo")
            .AppendLine(" ORDER BY ME.sort_no, ME.order_no, ME.item_no")
        End With

        Return query
    End Function
    ''' <summary>
    ''' FR005扉引出ピッキングリスト(単品ASM用)_ヘッダ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR005HeaderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT S.order_no --S.オーダーNo")
            .AppendLine("    ,'' AS order_no_cd --オーダーNo(BCR)")
            .AppendLine("    ,S.item_name --S.品名")
            .AppendLine("    ,J.order_subject --J.物件名")
            .AppendLine("    ,L.line_color_name --L.ラインカラー名称")
            .AppendLine("    ,S.ek_no --S.規格外番号（特注番号）")
            .AppendLine("    ,'' AS s_mark --Sマーク")
            .AppendLine("    --着工順 = C.組立コース(1文字) + 着工順番号 as chakkoujun")
            .AppendLine("    ,CASE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("        WHEN 'D'")
            .AppendLine("            THEN CASE SUBSTRING(C.kumitate_course, 2, 1)")
            .AppendLine("                    WHEN '3'")
            .AppendLine("                        THEN 'GJ'")
            .AppendLine("                    WHEN '4'")
            .AppendLine("                        THEN 'GX'")
            .AppendLine("                    END")
            .AppendLine("        WHEN 'L'")
            .AppendLine("            THEN 'L' + SUBSTRING(C.kumitate_course, 5, 1)")
            .AppendLine("        ELSE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("        END + C.chakkoujun_no AS chakkoujun --着工順")
            .AppendLine("    --,SUBSTRING(C.kumitate_course, 1, 1) + C.chakkoujun_no AS chakkoujun --着工順")
            .AppendLine("    --生産日文字列 = C.生産日(MM/DD 5文字) + C.生産サイクル文字変換 ")
            .AppendLine("    ,FORMAT(C.seisan_date, 'M/d') + CASE C.seisan_cycle")
            .AppendLine("        WHEN 0")
            .AppendLine("            THEN 'AM'")
            .AppendLine("        WHEN 1")
            .AppendLine("            THEN 'PM'")
            .AppendLine("        END AS seisan_date")
            .AppendLine("    ,'' AS tantosha  --フッタ：担当者")
            .AppendLine("    ,CASE M.seizo_no_print_flag ")
            .AppendLine("       WHEN '1' ")
            .AppendLine("         THEN '1' ")
            .AppendLine("    	 ELSE CASE SUBSTRING(S.item_name,1,8) ") 'item_nameが8文字未満でもエラーにならない
            .AppendLine("           WHEN 'ﾍﾞｰｽ IBC' ")
            .AppendLine("             THEN '1' ")
            .AppendLine("           ELSE '0' ")
            .AppendLine("           END ")
            .AppendLine("       END AS seizo_no_print_flag -- プリントフラグ。1なら△+!マークを印刷する。")
            .AppendLine("FROM t_seizo_order AS S --S:製造オーダー")
            .AppendLine("INNER JOIN t_sales_order_header AS J --J:受注残データ見出し")
            .AppendLine("    ON S.sales_order_no = J.sales_order_no --受注番号")
            .AppendLine("INNER JOIN t_chakkoujun_data AS C --C：着工順データ")
            .AppendLine("    ON C.order_no = S.order_no --オーダーNo")
            .AppendLine("LEFT OUTER JOIN dbo.m_item AS M --M:品名マスタ")
            .AppendLine("    ON left(S.item_no,6) = M.item_no --品名コード")
            .AppendLine("LEFT JOIN m_line_color L --L:ラインカラーマスタ")
            .AppendLine("    ON J.line_code = L.line_code --ラインコード")
            .AppendLine("        AND J.line_color_no = L.line_color_no --ラインカラー番号")
            .AppendLine("WHERE S.order_no = @REPLACE --入力オーダーNo")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FR005扉引出ピッキングリスト(単品ASM用)_領域Ａ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR005meisaiA_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("    S.location_no AS store_no                   --S.一時置場（ストアNo）")
            .AppendLine("  , CONVERT(varchar,FLOOR(S.order_qty)) AS qty  --S.発注数量（数量）")
            .AppendLine("  , S.item_no                                   --S.品目番号")
            .AppendLine("  , S.item_name                                 --S.品名")
            .AppendLine("  , '' AS color                                 --カラー(空)")
            .AppendLine("  , S.sunpou_shiyou                             --S.寸法・仕様")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order AS S                            --S:製造オーダー")
            .AppendLine("WHERE ")
            .AppendLine("     S.oya_order_no = @REPLACE              --親オーダーNo")
            .AppendLine(" AND S.bumon_code = '0023'")
            .AppendLine("ORDER BY ")
            .AppendLine(" S.location_no, S.item_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR005扉引出ピッキングリスト(単品ASM用)_領域Ｂ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR005meisaiB_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  P.store_no                                      --P.ストア番号")
            .AppendLine("  , CASE")
            .AppendLine("    WHEN SUBSTRING(P.store_no, 1, 1) = 'P'")
            .AppendLine("    OR P.item_name like '%ﾋｷﾀﾞｼﾖｳSUSｲﾀ%'")
            .AppendLine("      THEN '1'")
            .AppendLine("    WHEN P.item_name like '%ﾎﾞﾄﾙﾗｯｸﾖｳSUSｲﾀ%'")
            .AppendLine("    OR P.item_name like '%ｽﾃﾝﾚｽｿｺｲﾀ%'")
            .AppendLine("    OR P.item_name like '%ｽﾃﾚｽｿｺｲﾀ%'")
            .AppendLine("      THEN '2'")
            .AppendLine("    WHEN SUBSTRING(P.store_no, 1, 1) = 'Z'")
            .AppendLine("      THEN '3'")
            .AppendLine("    WHEN SUBSTRING(P.store_no, 1, 2) = 'PF'")
            .AppendLine("      THEN '4'")
            .AppendLine("    WHEN SUBSTRING(P.store_no, 1, 1) = 'A'")
            .AppendLine("      THEN '6'")
            .AppendLine("    ELSE '5'")
            .AppendLine("    END AS sort_no                                --ソート番号を判定")
            .AppendLine("  , CONVERT(varchar,FLOOR(SUM(P.picking_qty))) AS qty  --P.合計数量")
            .AppendLine("  , P.item_no                                     --P.構成品目番号")
            .AppendLine("  , P.item_name                                   --P.品名")
            .AppendLine("  , '' AS color                                   --カラー(空)")
            .AppendLine("  , P.sunpou_shiyou                               --P.寸法・仕様")
            .AppendLine("FROM ")
            .AppendLine("  t_picking_list_data AS P                        --P:ピッキングリストデータ")
            .AppendLine("WHERE ")
            .AppendLine("  P.bumon_code in ('0051', '0053')")
            .AppendLine("  AND P.order_no in (")
            .AppendLine("    SELECT S.order_no                             --S.オーダーNo")
            .AppendLine("    FROM t_seizo_order AS S                       --S:製造オーダー")
            .AppendLine("    WHERE")
            .AppendLine("      S.oya_order_no = @REPLACE                   --親オーダーNo")
            .AppendLine("      AND S.bumon_code = '0223'                      --部門コード")
            .AppendLine("  )")
            .AppendLine("GROUP BY ")
            .AppendLine("  P.store_no            --P.ストア番号")
            .AppendLine("  , P.item_no           --P.構成品目番号")
            .AppendLine("  , P.item_name         --P.品名")
            .AppendLine("  , P.sunpou_shiyou     --P.寸法・仕様")
            .AppendLine("ORDER BY ")
            .AppendLine("  sort_no, P.store_no ASC")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR005扉引出ピッキングリスト(単品ASM用)_領域Ｃ情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR005meisaiC_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  S.location_no AS store_no                   -- S.一時置場")
            .AppendLine("  , CONVERT(varchar,FLOOR(SUM(S.order_qty))) AS qty  --S.合計数量")
            .AppendLine("  , S.item_no                                 --S.品目番号")
            .AppendLine("  , S.item_name                               --S.品名")
            .AppendLine("  --S.カーケースカラーID（面材カラー）/ P.木口カラーID")
            .AppendLine("  , CASE")
            .AppendLine("    WHEN S.menzai_color_code = '' AND S.koguchi_color_code = '' THEN ''")
            .AppendLine("    ELSE S.menzai_color_code + '/' + S.koguchi_color_code")
            .AppendLine("    END AS color")
            .AppendLine("  , S.sunpou_shiyou                           --P.寸法・仕様")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order AS S                          --S:製造オーダー")
            .AppendLine("  INNER JOIN t_picking_list_data AS P         --P:ピッキングリストデータ")
            .AppendLine("  ON S.item_no = P.item_no                      --品目コード")
            .AppendLine("  INNER JOIN t_seizo_order AS S2")
            .AppendLine("  ON P.order_no = S2.order_no")
            .AppendLine("WHERE ")
            .AppendLine("  S2.oya_order_no = @REPLACE ")
            .AppendLine("  AND S2.bumon_code = '0223'")
            .AppendLine("  AND S.bumon_code <> '0023'")
            .AppendLine("  AND S.oya_order_no = S2.oya_order_no")
            .AppendLine("GROUP BY ")
            .AppendLine("    S.location_no")
            .AppendLine("  , S.item_no              --品目番号")
            .AppendLine("  , S.item_name            --品名")
            .AppendLine("  , CASE")
            .AppendLine("    WHEN S.menzai_color_code = '' AND S.koguchi_color_code = ''")
            .AppendLine("      THEN ''")
            .AppendLine("    ELSE S.menzai_color_code + '/' + S.koguchi_color_code")
            .AppendLine("    END")
            .AppendLine("  , S.sunpou_shiyou")
            .AppendLine("ORDER BY ")
            .AppendLine("  S.location_no, S.item_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR005扉引出ピッキングリスト(単品ASM用)_情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR005meisaiD_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("WITH u")
            .AppendLine("AS (")
            .AppendLine("    --構成部品")
            .AppendLine("    SELECT store_no")
            .AppendLine("        ,item_no")
            .AppendLine("        ,item_name")
            .AppendLine("        ,sunpou_shiyou")
            .AppendLine("        ,sum(picking_qty) AS picking_qty")
            .AppendLine("        ,1 AS sort_no")
            .AppendLine("        ,'0' AS order_no")
            .AppendLine("        ,item_no AS item_no_barcd")
            .AppendLine("        ,store_no AS store_no_barcd")
            .AppendLine("        ,bumon_code")
            .AppendLine("    FROM t_picking_list_data")
            .AppendLine("    WHERE order_no IN (")
            .AppendLine("            SELECT order_no")
            .AppendLine("            FROM t_seizo_order")
            .AppendLine("            WHERE oya_order_no = @REPLACE")
            .AppendLine("                AND bumon_code = '0223'")
            .AppendLine("            )")
            .AppendLine("        AND item_no NOT IN (")
            .AppendLine("            SELECT item_no")
            .AppendLine("            FROM t_seizo_order")
            .AppendLine("            WHERE oya_order_no = @REPLACE")
            .AppendLine("            )")
            .AppendLine("    GROUP BY store_no")
            .AppendLine("        ,item_no")
            .AppendLine("        ,item_name")
            .AppendLine("        ,sunpou_shiyou")
            .AppendLine("        ,bumon_code")
            .AppendLine("    ")
            .AppendLine("    UNION ALL")
            .AppendLine("    ")
            .AppendLine("    --引出ASM")
            .AppendLine("    SELECT '' AS store_no")
            .AppendLine("        ,item_no")
            .AppendLine("        ,item_name")
            .AppendLine("        ,sunpou_shiyou")
            .AppendLine("        ,order_qty")
            .AppendLine("        ,2")
            .AppendLine("        ,order_no")
            .AppendLine("        ,item_no AS item_no_barcd")
            .AppendLine("        ,'' AS store_no_barcd")
            .AppendLine("        ,bumon_code")
            .AppendLine("    FROM t_seizo_order s")
            .AppendLine("    WHERE oya_order_no = @REPLACE")
            .AppendLine("        AND bumon_code = '0223'")
            .AppendLine("    ")
            .AppendLine("    UNION ALL")
            .AppendLine("    ")
            .AppendLine("    --部材")
            .AppendLine("    SELECT CASE --#9671 ")
            .AppendLine("            --S.一時置場があればS.一時置場を取得")
            .AppendLine("            WHEN S.location_no <> ''")
            .AppendLine("                THEN S.location_no")
            .AppendLine("                    --S.一時置場が空")
            .AppendLine("                    --B.透かし区分:'1'且つ、P.部門コードが'0011'以外なら、")
            .AppendLine("                    --C.組立コース(先頭) + C.着工順を取得（2桁）")
            .AppendLine("            WHEN B.sukashi_type = '1'")
            .AppendLine("                AND p.bumon_code <> '0011'")
            .AppendLine("                THEN CASE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("                        WHEN 'D'")
            .AppendLine("                            THEN CASE SUBSTRING(C.kumitate_course, 2, 1)")
            .AppendLine("                                    WHEN '3'")
            .AppendLine("                                        THEN 'GJ'")
            .AppendLine("                                    WHEN '4'")
            .AppendLine("                                        THEN 'GX'")
            .AppendLine("                                    END")
            .AppendLine("                        WHEN 'L'")
            .AppendLine("                            THEN 'L' + SUBSTRING(C.kumitate_course, 5, 1)")
            .AppendLine("                        ELSE SUBSTRING(C.kumitate_course, 1, 1)")
            .AppendLine("                        END + C.chakkoujun_no")
            .AppendLine("                    --それ以外")
            .AppendLine("            ELSE ''")
            .AppendLine("            END")
            .AppendLine("        ,P.item_no")
            .AppendLine("        ,P.item_name")
            .AppendLine("        ,P.sunpou_shiyou")
            .AppendLine("        ,picking_qty")
            .AppendLine("        ,3 AS sort_no")
            .AppendLine("        ,P.order_no")
            .AppendLine("        ,P.item_no AS item_no_barcd")
            .AppendLine("        ,'' AS store_no_barcd")
            .AppendLine("        ,P.bumon_code")
            .AppendLine("    FROM t_picking_list_data p")
            .AppendLine("    LEFT JOIN t_chakkoujun_data AS C --C:着工順データ")
            .AppendLine("        ON C.order_no = @REPLACE")
            .AppendLine("    LEFT JOIN m_bumon AS B --B:部門マスタ")
            .AppendLine("        ON P.bumon_code = B.bumon_code --部門コード")
            .AppendLine("            --LEFT JOIN p2")
            .AppendLine("            --    ON p.order_no = p2.order_no")
            .AppendLine("    LEFT JOIN t_seizo_order S")
            .AppendLine("        ON S.item_no = P.item_no --品目番号")
            .AppendLine("            AND S.oya_order_no_2 = P.order_no")
            .AppendLine("    --AND S.rowno = p2.rowno")
            .AppendLine("    WHERE P.order_no IN (")
            .AppendLine("            SELECT order_no")
            .AppendLine("            FROM t_seizo_order")
            .AppendLine("            WHERE oya_order_no = @REPLACE")
            .AppendLine("                AND bumon_code = '0223'")
            .AppendLine("            )")
            .AppendLine("        AND P.item_no IN (")
            .AppendLine("            SELECT item_no")
            .AppendLine("            FROM t_seizo_order")
            .AppendLine("            WHERE oya_order_no = @REPLACE")
            .AppendLine("            )")
            .AppendLine("    ")
            .AppendLine("    UNION ALL")
            .AppendLine("    ")
            .AppendLine("    --スペース")
            .AppendLine("    SELECT '' AS store_no")
            .AppendLine("        ,'' AS item_no")
            .AppendLine("        ,'' AS item_name")
            .AppendLine("        ,'' AS sunpou_shiyou")
            .AppendLine("        ,NULL AS picking_qty")
            .AppendLine("        ,4 AS sort_no")
            .AppendLine("        ,order_no")
            .AppendLine("        ,'' AS item_no_barcd")
            .AppendLine("        ,'' AS store_no_barcd")
            .AppendLine("        ,''")
            .AppendLine("    FROM t_seizo_order")
            .AppendLine("    WHERE oya_order_no = @REPLACE")
            .AppendLine("        AND bumon_code = '0223'")
            .AppendLine("    )")
            .AppendLine("SELECT store_no")
            .AppendLine("    ,item_no")
            .AppendLine("    ,item_name")
            .AppendLine("    ,sunpou_shiyou")
            .AppendLine("    ,picking_qty AS qty")
            .AppendLine("    ,'' AS color --カラー(空)")
            .AppendLine("    ,item_no AS item_no_barcd")
            .AppendLine("    ,store_no_barcd AS store_no_barcd")
            .AppendLine("FROM u")
            .AppendLine("ORDER BY order_no")
            .AppendLine("    ,sort_no")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN left(store_no, 1) = 'P'")
            .AppendLine("            AND len(store_no) = 4")
            .AppendLine("            THEN 1")
            .AppendLine("        WHEN (")
            .AppendLine("                item_name LIKE '%ﾋｷﾀﾞｼﾖｳSUSｲﾀ%'")
            .AppendLine("                OR item_name LIKE '%ﾎﾞﾄﾙﾗｯｸﾖｳSUSｲﾀ%'")
            .AppendLine("                OR item_name LIKE '%ｽﾃﾝﾚｽｿｺｲﾀ%'")
            .AppendLine("                OR item_name LIKE '%ｽﾃﾚｽｿｺｲﾀ%'")
            .AppendLine("                )")
            .AppendLine("            THEN 2")
            .AppendLine("        --WHEN store_no LIKE '52_____P%' --#9690")
            .AppendLine("        --    THEN 3")
            .AppendLine("        WHEN bumon_code IN (")
            .AppendLine("                '0022'")
            .AppendLine("                ,'0023'")
            .AppendLine("                ) --#9731")
            .AppendLine("            THEN 4")
            .AppendLine("        WHEN store_no = ''")
            .AppendLine("            THEN 99 --#9730")
            .AppendLine("        ELSE 5")
            .AppendLine("        END")
            .AppendLine("    ,CASE  --#10637")
            .AppendLine("        WHEN store_no LIKE '5____-_%'")
            .AppendLine("            THEN SUBSTRING(store_no, 1, 7)")
            .AppendLine("        ELSE store_no")
            .AppendLine("        END")
            .AppendLine("    ,CASE  --#10637")
            .AppendLine("        WHEN store_no LIKE '5____-_P%'")
            .AppendLine("            THEN 1")
            .AppendLine("        ELSE 2")
            .AppendLine("        END")
            .AppendLine("    ,store_no")
            
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR005扉引出ピッキングリスト(単品ASM用)_Sマーク情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR005HeaderQuery2() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT item_no")
            .AppendLine("FROM t_picking_list_data")
            .AppendLine("WHERE (item_name LIKE '%ﾋｷﾀﾞｼﾖｳSUSｲﾀ%'")
            .AppendLine("    OR item_name LIKE '%ﾎﾞﾄﾙﾗｯｸﾖｳSUSｲﾀ%'")
            .AppendLine("    OR item_name LIKE '%ｽﾃﾝﾚｽｿｺｲﾀ%'")
            .AppendLine("    OR item_name LIKE '%ｽﾃﾚｽｿｺｲﾀ%'")
            .AppendLine("    OR item_name LIKE '%ｶﾞｲﾁｭｳSUSｿｺｲﾀ%')")
            .AppendLine("	 AND order_no IN (")
            .AppendLine("            SELECT order_no")
            .AppendLine("            FROM t_seizo_order")
            .AppendLine("            WHERE oya_order_no = @REPLACE")
            .AppendLine("                AND bumon_code = '0223')")
        End With

        Return query
    End Function


    ''' <summary>
    ''' FR006用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR006Query(ByVal shinazoroeType As Integer) As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  CASE j.order_type")
            .AppendLine("  WHEN 2 THEN 'MANONE'")
            .AppendLine("  ELSE 'KITCHENHOUSE' END AS order_type")
            .AppendLine("  ,'' AS eigyo_days")
            .AppendLine("  ,j.tenpo_name")
            .AppendLine("  ,j.order_subject")
            .AppendLine("  ,j.sales_order_no")
            .AppendLine("  ,'' AS sales_order_no_cd")
            .AppendLine("  ,CONVERT(varchar, j.shukka_date, 111) AS shukka_date")
            .AppendLine("  ,h.name")
            .AppendLine("  ,j.haisha_no")
            .AppendLine("FROM t_sales_order_header j")
            .AppendLine("LEFT JOIN m_haiso_keitai h")
            .AppendLine("  ON j.delivery_type = h.code")
            .AppendLine("  WHERE j.sales_order_no IN (")
            .AppendLine("  SELECT s.sales_order_no")
            .AppendLine("  FROM t_seizo_order s")
            .AppendLine("  WHERE order_no IN (")
            .AppendLine("SELECT s.order_no")
            .AppendLine("FROM @REPLACE s")
            .AppendLine("  )")
            '出力対象が0:品揃えの場合、抽出条件追加
            If shinazoroeType.Equals(0) Then
                .AppendLine("  AND s.item_no NOT IN (")
                .AppendLine("   SELECT ")
                .AppendLine("    item_no ")
                .AppendLine("   FROM m_item")
                .AppendLine("   WHERE storage_no IN ('48000', 'RANGE', '43000', '44000', '43100', '44100', '48100' )")
                .AppendLine("  )")
            End If
            .AppendLine(")")
            .AppendLine("ORDER BY h.fr006_sort_no ,j.sf_order_no")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FR007用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR007Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  J.sales_order_no         --受注番号")
            .AppendLine("  ,J.tenpo_name    --店舗名")
            .AppendLine("  ,J.order_subject          --物件名")
            .AppendLine("  ,C.ko_item_no    --子品目番号")
            .AppendLine("   ,'' AS ko_item_no_cd     --子品目番号（バーコード用）")
            .AppendLine("  ,C.ko_item_name           --子品名")
            .AppendLine("  ,C.ko_sunpou_shiyou       --子寸法仕様")
            .AppendLine("  ,sum(C.ko_qty) as ko_qty        --子数量")
            .AppendLine("  ,D.storage_no    --棚番")
            .AppendLine("  ,D.shelf_no      --棚区分")
            .AppendLine(" FROM  t_sales_order_header J   --受注残データ見出し")
            .AppendLine(" INNER JOIN t_betsukon_parts_data C      --別梱パーツ展開データ")
            .AppendLine(" ON J.sales_order_no = C.sales_order_no  --受注番号")
            .AppendLine("INNER JOIN t_seizo_order S      --製造オーダー")
            .AppendLine("ON J.sales_order_no = S.sales_order_no  --受注番号")
            .AppendLine(" LEFT JOIN m_item D             --品目マスタ")
            .AppendLine(" ON C.ko_item_no = D.item_no    --品目番号")
            .AppendLine(" WHERE")
            .AppendLine("  --J.sales_order_no IN @番号リスト")
            .AppendLine("  J.sales_order_no IN (@REPLACE)  --画面入力：受注番号　※複数指定可 ")
            .AppendLine("@REPLACE1")
            .AppendLine(" GROUP BY J.sales_order_no         --受注番号")
            .AppendLine("  ,J.tenpo_name    --店舗名")
            .AppendLine("  ,J.order_subject          --物件名")
            .AppendLine("  ,C.ko_item_no    --子品目番号")
            .AppendLine("  ,C.ko_item_name           --子品名")
            .AppendLine("  ,C.ko_sunpou_shiyou       --子寸法仕様")
            .AppendLine("  ,D.storage_no    --棚番")
            .AppendLine("  ,D.shelf_no      --棚区分")
            .AppendLine(" ORDER BY ")
            .AppendLine("  D.storage_no, D.shelf_no, C.ko_item_no, J.sales_order_no ")


        End With

        Return query
    End Function

    ''' <summary>
    ''' FR027用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR027Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" H.sf_order_no as sf_order_no")
            .AppendLine(" FROM")
            .AppendLine(" t_sales_order_meisai M")
            .AppendLine(" INNER JOIN m_item I")
            .AppendLine(" ON M.item_no = I.item_no")
            .AppendLine(" INNER JOIN t_sales_order_header H")
            .AppendLine(" ON M.sales_order_no = H.sales_order_no")
            .AppendLine(" WHERE")
            .AppendLine("  M.sales_order_no IN (@REPLACE)  --画面入力：受注番号　※複数指定可 ")
            .AppendLine("  AND I.seizo_no_print_flag = '1'")
            .AppendLine("  AND SUBSTRING(H.sf_order_no,5,1) NOT IN ('#','&')")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR008用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR008Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("WITH U")
            .AppendLine("AS (")
            .AppendLine("SELECT")
            .AppendLine("  B.order_no                                      --B:製造オーダー.オーダーNo")
            .AppendLine("  , '' AS order_no_cd                             --チェックデジット用")
            .AppendLine("  , B.oya_order_no                                --★B:製造オーダー.参照番号")
            .AppendLine("  , CASE WHEN B.order_no = B.oya_order_no")
            .AppendLine("    THEN CASE WHEN B.order_status < '20'")
            .AppendLine("      THEN 'T' ELSE 'F' END")
            .AppendLine("    ELSE 'F' END AS print_check                   --★出荷ラベル出力チェック")
            .AppendLine("  , CONVERT(varchar, J.shukka_date, 111) AS shukka_date   --J:受注残データ見出し.出荷日")
            .AppendLine("  , J.tenpo_name                                  --J:受注残データ見出し.店舗名（得意先名）")
            .AppendLine("  , J.order_subject                               --J:受注残データ見出し.物件名（お客様名）")
            .AppendLine("  , J.sales_order_no                              --J:受注残データ見出し.受注番号")
            .AppendLine("  , '' AS sales_order_no_cd                             --チェックデジット用")
            .AppendLine("  , J.sf_order_no                                 --J:受注残データ見出し.注文番号")
            .AppendLine("  , B.item_no AS B_item_no                        --B:製造オーダー.品目コード（親番号）")
            .AppendLine("  , B.item_name AS B_item_name                    --B:製造オーダー.品名")
            .AppendLine("  , B.order_qty                                   --B:製造オーダー.発注数量")
            .AppendLine("  , B.sunpou_shiyou  AS B_sunpou_shiyou           --B:製造オーダー寸法仕様")
            .AppendLine("	, ISNULL(G.item_no, D2.item_no) AS G_item_no --G:ピッキングリスト.構成品目番号")
            .AppendLine("  , '' AS G_item_no_cd                             --チェックデジット用")
            .AppendLine("	, ISNULL(G.item_name, D2.item_name) AS G_item_name --G:ピッキングリスト.品名")
            .AppendLine("	, ISNULL(G.sunpou_shiyou, D2.sunpou_shiyou) AS G_sunpou_shiyou --G:ピッキングリスト.寸法仕様")
            .AppendLine("	, ISNULL(G.picking_qty, B.order_qty) AS G_picking_qty --G:ピッキングリスト.必要数量")
            .AppendLine("	, ISNULL(D.storage_no, D2.storage_no)  AS storage_no--棚番")
            .AppendLine("	, ISNULL(D.shelf_no, D2.shelf_no) AS shelf_no--棚区分")
            .AppendLine("	, H.name                                      --H:名称")
            .AppendLine("	, HA.unsou_kaisha_name                        --HA:配車.運送会社名")
            .AppendLine("	, 0 As item_no_count --sales_order_noごとのG:ピッキングリスト.構成品目番号の種類数")
            .AppendLine("	, CASE WHEN UN.tsumikomi_sort_no IS NULL THEN '9999'ELSE UN.tsumikomi_sort_no END AS tsumikomi_sort_no --UN:運送会社マスタ.積込優先順位")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order B                                 --B:製造オーダー")
            .AppendLine("  INNER JOIN t_sales_order_header J               --J:受注残データ見出し")
            .AppendLine("    ON B.sales_order_no = J.sales_order_no        --受注番号")
            .AppendLine("  INNER JOIN m_haiso_keitai H                     --H:配送形態マスタ")
            .AppendLine("    ON J.delivery_type = H.code                   --配送形態")
            .AppendLine("  LEFT JOIN t_picking_list_data G                 --G:ピッキングリスト")
            .AppendLine("    ON B.order_no = G.order_no                    --オーダーNo")
            .AppendLine("  LEFT JOIN m_item D                              --D:品目マスタ")
            .AppendLine("    ON G.item_no = D.item_no                      --品目コード")
            .AppendLine("  LEFT JOIN m_item D2 --D2:品目マスタ")
            .AppendLine("	ON B.item_no = D2.item_no --品目コード")
            .AppendLine("  LEFT JOIN t_haisha HA                           --HA:配車")
            .AppendLine("    ON J.haisha_no = HA.haisha_no                 --配車No")
            .AppendLine("  LEFT JOIN m_unsou_kaisha UN                     --UN:運送会社")
            .AppendLine("    ON HA.unsou_kaisha_code = UN.unsou_kaisha_code   --運送会社コード")
            .AppendLine("WHERE")
            .AppendLine("  B.sales_order_no IN (@REPLACE)        --入力：受注番号　※複数指定可")
            .AppendLine("  AND B.bumon_code IN (")
            .AppendLine("    SELECT bumon_code")
            .AppendLine("    FROM  m_bumon H")
            .AppendLine("    WHERE H.shinazoroe_type <> ''                 --品揃区分")
            .AppendLine("    AND IsNull(D.storage_no,D2.storage_no) NOT IN ('48000', 'RANGE', '43000', '44000', '43100', '44100' ,'48100')")
            .AppendLine("  )")
            .AppendLine("@REPLACE1")
            .AppendLine("    )")
            .AppendLine("SELECT ")
            .AppendLine("U1.order_no,U1.order_no_cd,U1.oya_order_no,U1.print_check,U1.shukka_date,")
            .AppendLine("U1.tenpo_name,U1.order_subject,U1.sales_order_no,U1.sales_order_no_cd,U1.sf_order_no,")
            .AppendLine("U1.B_item_no,U1.B_item_name,U1.order_qty,U1.B_sunpou_shiyou,U1.G_item_no,U1.G_item_no_cd,")
            .AppendLine("U1.G_item_name,U1.G_sunpou_shiyou,U1.G_picking_qty,U1.storage_no,U1.shelf_no,")
            .AppendLine("U1.name,U1.unsou_kaisha_name,ISNULL(U2.item_no_count,U1.item_no_count) AS item_no_count,")
            .AppendLine("U1.tsumikomi_sort_no")
            .AppendLine("FROM U AS U1")
            .AppendLine("  LEFT JOIN(SELECT sales_order_no,COUNT(distinct G_item_no) AS item_no_count from U GROUP BY sales_order_no) As U2")
            .AppendLine("      ON U1.sales_order_no = U2.sales_order_no ")
            .AppendLine("ORDER BY U1.shukka_date,U1.tsumikomi_sort_no,U1.sales_order_no,U1.order_no,U1.B_item_no,U1.G_item_no --製造オーダー.品目コード,ピッキングリスト.品目コード")
        End With

        Return query
    End Function

    Public Function CreateFR008_FS016Query(ByVal orderTypeFlg As Integer) As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("WITH u")
            .AppendLine("AS (")
            .AppendLine("SELECT")
            .AppendLine("  B.order_no                                      --B:製造オーダー.オーダーNo")
            .AppendLine("  , '' AS order_no_cd                             --チェックデジット用")
            .AppendLine("  , B.oya_order_no                                --★B:製造オーダー.参照番号")
            .AppendLine("  , CASE WHEN B.order_no = B.oya_order_no")
            .AppendLine("    THEN CASE WHEN B.order_status < '20'")
            .AppendLine("      THEN 'T' ELSE 'F' END")
            .AppendLine("    ELSE 'F' END AS print_check                   --★出荷ラベル出力チェック")
            .AppendLine("  , CONVERT(varchar, J.shukka_date, 111) AS shukka_date   --J:受注残データ見出し.出荷日")
            .AppendLine("  , J.tenpo_name                                  --J:受注残データ見出し.店舗名（得意先名）")
            .AppendLine("  , J.order_subject                               --J:受注残データ見出し.物件名（お客様名）")
            .AppendLine("  , J.sales_order_no                              --J:受注残データ見出し.受注番号")
            .AppendLine("  , '' AS sales_order_no_cd                             --チェックデジット用")
            .AppendLine("  , J.sf_order_no                                 --J:受注残データ見出し.注文番号")
            .AppendLine("  , B.item_no AS B_item_no                        --B:製造オーダー.品目コード（親番号）")
            .AppendLine("  , B.item_name AS B_item_name                    --B:製造オーダー.品名")
            .AppendLine("  , B.order_qty                                   --B:製造オーダー.発注数量")
            .AppendLine("  , B.sunpou_shiyou  AS B_sunpou_shiyou           --B:製造オーダー寸法仕様")
            .AppendLine("	, ISNULL(G.item_no, D2.item_no) AS G_item_no --G:ピッキングリスト.構成品目番号")
            .AppendLine("  , '' AS G_item_no_cd                             --チェックデジット用")
            .AppendLine("	, ISNULL(G.item_name, D2.item_name) AS G_item_name --G:ピッキングリスト.品名")
            .AppendLine("	, ISNULL(G.sunpou_shiyou, D2.sunpou_shiyou) AS G_sunpou_shiyou --G:ピッキングリスト.寸法仕様")
            .AppendLine("	, ISNULL(G.picking_qty, B.order_qty) AS G_picking_qty --G:ピッキングリスト.必要数量")
            .AppendLine("	, ISNULL(D.storage_no, D2.storage_no)  AS storage_no--棚番")
            .AppendLine("	, ISNULL(D.shelf_no, D2.shelf_no) AS shelf_no--棚区分")
            .AppendLine("	, H.name                                      --H:名称")
            .AppendLine("	, HA.unsou_kaisha_name                        --HA:配車.運送会社名")
            .AppendLine("	, 0 As item_no_count --sales_order_noごとのG:ピッキングリスト.構成品目番号の種類数")
            .AppendLine("	, CASE WHEN UN.tsumikomi_sort_no IS NULL THEN '9999'ELSE UN.tsumikomi_sort_no END AS tsumikomi_sort_no --UN:運送会社マスタ.積込優先順位")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order B                                 --B:製造オーダー")
            .AppendLine("  INNER JOIN t_sales_order_header J               --J:受注残データ見出し")
            .AppendLine("    ON B.sales_order_no = J.sales_order_no        --受注番号")
            .AppendLine("  INNER JOIN m_haiso_keitai H                     --H:配送形態マスタ")
            .AppendLine("    ON J.delivery_type = H.code                   --配送形態")
            .AppendLine("  LEFT JOIN t_picking_list_data G                 --G:ピッキングリスト")
            .AppendLine("    ON B.order_no = G.order_no                    --オーダーNo")
            .AppendLine("  LEFT JOIN m_item D                              --D:品目マスタ")
            .AppendLine("    ON G.item_no = D.item_no                      --品目コード")
            .AppendLine("  LEFT JOIN m_item D2 --D2:品目マスタ")
            .AppendLine("	ON B.item_no = D2.item_no --品目コード")
            .AppendLine("  LEFT JOIN t_haisha HA                           --HA:配車")
            .AppendLine("    ON J.haisha_no = HA.haisha_no                 --配車No")
            .AppendLine("  LEFT JOIN m_unsou_kaisha UN                     --UN:運送会社")
            .AppendLine("    ON HA.unsou_kaisha_code = UN.unsou_kaisha_code   --運送会社コード")
            .AppendLine("WHERE")
            .AppendLine("  J.shukka_date <= @REPLACE  --入力：出荷日")
            .AppendLine("  And B.bumon_code In (")
            .AppendLine("    Select bumon_code")
            .AppendLine("    FROM  m_bumon H")
            .AppendLine("    WHERE H.shinazoroe_type <> ''                 --品揃区分")
            .AppendLine("    AND IsNull(D.storage_no,D2.storage_no) NOT IN ('48000', 'RANGE', '43000', '44000', '43100', '44100' ,'48100' )")
            .AppendLine("  )")
            .AppendLine("AND B.shukko_list_print_dt = '1900-01-01 00:00:00'")

            Select Case orderTypeFlg
                Case 1
                    .AppendLine("  AND J.order_type <> '2'")
                Case 2
                    .AppendLine("  AND J.order_type = '2'")
            End Select

            .AppendLine("    )")
            .AppendLine("SELECT ")
            .AppendLine("U1.order_no,U1.order_no_cd,U1.oya_order_no,U1.print_check,U1.shukka_date,")
            .AppendLine("U1.tenpo_name,U1.order_subject,U1.sales_order_no,U1.sales_order_no_cd,U1.sf_order_no,")
            .AppendLine("U1.B_item_no,U1.B_item_name,U1.order_qty,U1.B_sunpou_shiyou,U1.G_item_no,U1.G_item_no_cd,")
            .AppendLine("U1.G_item_name,U1.G_sunpou_shiyou,U1.G_picking_qty,U1.storage_no,U1.shelf_no,")
            .AppendLine("U1.name,U1.unsou_kaisha_name,ISNULL(U2.item_no_count,U1.item_no_count) AS item_no_count,")
            .AppendLine("U1.tsumikomi_sort_no")
            .AppendLine("FROM U AS U1")
            .AppendLine("  LEFT JOIN(SELECT sales_order_no,COUNT(distinct G_item_no) AS item_no_count from U GROUP BY sales_order_no) As U2")
            .AppendLine("      ON U1.sales_order_no = U2.sales_order_no ")
            .AppendLine("ORDER BY U1.shukka_date,U1.tsumikomi_sort_no,U1.sales_order_no,U1.B_item_no,U1.G_item_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS009_01 印刷日時用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS009_01PrintDtUpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE so")
            .AppendLine("SET")
            .AppendLine(" so.shukko_list_print_dt = @REPLACE1 --印刷日時")
            .AppendLine(" , so.last_update_time = @REPLACE2    　--更新日時")
            .AppendLine(" , so.last_update_user_id = @REPLACE3   --更新ユーザーID")
            .AppendLine("FROM t_seizo_order so")
            .AppendLine("WHERE order_no in (SELECT ontt.order_no FROM @REPLACE ontt)")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS009_01 OrderNo取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS009_01SelectOrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT s.order_no")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_sales_order_header h")
            .AppendLine("ON s.sales_order_no = h.sales_order_no")
            .AppendLine("WHERE s.sales_order_no in (SELECT ontt.order_no FROM @REPLACE ontt)")
        End With

        Return query
    End Function


    ''' <summary>
    ''' FS016_02 FR011用SalesOrderNo取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS016_02SelOrderNoQuery(ByVal orderTypeFlg As Integer) As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  DISTINCT J.sales_order_no")
            .AppendLine("FROM")
            .AppendLine("  t_sales_order_header J")
            .AppendLine("  LEFT JOIN m_line_color L")
            .AppendLine("    ON J.line_code = L.line_code")
            .AppendLine("    AND J.line_color_no = L.line_color_no")
            .AppendLine("  INNER JOIN t_betsukon_parts_data C")
            .AppendLine("    ON C.sales_order_no = J.sales_order_no")
            .AppendLine("INNER JOIN t_seizo_order S      --製造オーダー")
            .AppendLine("ON J.sales_order_no = S.sales_order_no  --受注番号")
            .AppendLine("WHERE")
            .AppendLine("J.shukka_date <= @REPLACE")
            .AppendLine("AND S.shukko_list_print_dt = '1900-01-01 00:00:00'")

            Select Case orderTypeFlg
                Case 1
                    .AppendLine("  AND J.order_type <> '2'")
                Case 2
                    .AppendLine("  AND J.order_type = '2'")
            End Select
            .AppendLine("ORDER BY")
            .AppendLine("　J.sales_order_no")

        End With

        Return query
    End Function


    ''' <summary>
    ''' FR009用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR009Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  D.item_no        --品目番号")
            .AppendLine(" ,'' AS item_no_cd --チェックデジット用")
            .AppendLine(" ,D.item_name      --品名")
            .AppendLine(" ,D.sunpou_shiyou  --寸法仕様")
            .AppendLine(" ,D.storage_no     --棚番")
            .AppendLine(" ,D.shelf_no       --棚区分")
            .AppendLine(" ,D.measure_memo   --計量メモ")
            .AppendLine(" ,D.hoju_lot       --補充ロット数")
            .AppendLine(" ,'' AS DeliveryComboBoxValue --ヘッダー項目用")
            .AppendLine("FROM m_item D")
            .AppendLine("WHERE D.item_no IN (@REPLACE) --番号リスト（グリッドコントロール） ")
            .AppendLine("ORDER BY")
            .AppendLine("　D.storage_no      --棚番 ")
            .AppendLine(" ,D.shelf_no        --棚区分 ")
            .AppendLine(" ,D.item_no         --品目番号 ")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR010用_帳票_着工順扉番地検索リストクエリ生成メソッド
    ''' ・帳票印刷時のソートは、SQL文のソートを摘要する
    ''' </summary>
    ''' <param name="picListNo">PicList用フィールド指定（2桁）</param>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR010Query(ByVal picListNo As String) As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("   '' as suuryo            --ヘッダ部：数量")
            .AppendLine(" , '' as taishou           --ヘッダ部：対象")
            .AppendLine(" , '' as kaisuu            --ヘッダ部：回数")
            .AppendLine("   --生産日出力文字列 = C.生産日(5文字) + C.生産サイクル文字変換 as seisan_date")
            .AppendLine(" , CONVERT(varchar, MONTH(C.seisan_date)) + '/' + CONVERT(varchar,DAY(C.seisan_date)) +")
            .AppendLine("   CASE")
            .AppendLine("   WHEN C.seisan_cycle = '0' THEN 'AM'")
            .AppendLine("   ELSE 'PM' END as seisan_date")
            .AppendLine("   --着工順 = C.組立コース(1文字) + 着工順番号 as chakkoujun")
            .AppendLine(" , C.chakkoujun_no")
            .AppendLine(" , CASE SUBSTRING(C.kumitate_course, 1, 1)                ")
            .AppendLine("     WHEN 'D'                                             ")
            .AppendLine("         THEN CASE SUBSTRING(C.kumitate_course, 2, 1)     ")
            .AppendLine("           WHEN '3'                                       ")
            .AppendLine("            THEN 'GJ'                                     ")
            .AppendLine("           WHEN '4'                                       ")
            .AppendLine("            THEN 'GX'                                     ")
            .AppendLine("           End                                            ")
            .AppendLine("     WHEN 'L'                                             ")
            .AppendLine("         THEN 'L' + SUBSTRING(C.kumitate_course, 5, 1)    ")
            .AppendLine("     Else SUBSTRING(C.kumitate_course, 1, 1)              ")
            .AppendLine("     End + C.chakkoujun_no As chakkoujun                  ")
            .AppendLine(" , S1.location_no          --S.一時置場")
            .AppendLine(" , S2.order_no             --S.オーダーNo")
            .AppendLine(" , S1.item_name            --S.品名")
            .AppendLine(" , L.line_color_name       --L.ラインカラー名称")
            .AppendLine(" , L.line_color_short_name --L.ラインカラーショート名称")
            .AppendLine(" , S1.sunpou_shiyou        --S.寸法仕様")
            .AppendLine(" , S1.order_no As ko_order_no --S.参照番号")
            .AppendLine(" , '' as oya_order_no_cd   --S.参照番号（バーコード）")
            .AppendLine(" , J.order_subject         --J.物件名")
            .AppendLine("FROM ")
            .AppendLine(" t_seizo_order as S1                     --S1:製造オーダー（子）")
            .AppendLine(" INNER JOIN t_seizo_order as S2          --S2:製造オーダー（親）")
            .AppendLine(" ON S2.order_no = S1.oya_order_no             --オーダーNo=参照番号")
            .AppendLine(" Left Join t_seizo_order AS S3 --S3: 製造オーダー（扉ASM）")
            .AppendLine(" On S3.order_no = S1.oya_order_no_2 --オーダーNo=参照番号2")
            .AppendLine(" INNER JOIN t_chakkoujun_data as C       --C:着工順データ")
            .AppendLine(" ON C.order_no = S2.order_no                  --オーダーNo")
            .AppendLine(" INNER JOIN t_sales_order_header as J    --J:受注残データ見出し")
            .AppendLine(" ON S2.sales_order_no = J.sales_order_no     --受注番号")
            .AppendLine(" INNER JOIN m_line_color L               --L:ラインカラーマスタ")
            .AppendLine(" ON  J.line_code = L.line_code               --ラインコード")
            .AppendLine(" AND J.line_color_no = L.line_color_no       --ラインカラー番号")
            .AppendLine("WHERE ")
            .AppendLine("     C.seisan_date = @REPLACE0            --画面入力：C.生産日")
            .AppendLine(" AND C.seisan_cycle = @REPLACE1           --画面入力：C.生産サイクル")
            .AppendLine(" AND S1.door_list_kanryou_dt = '1900-01-01' --'1900/01/01'指定はNULLの扱い")
            .AppendLine(" AND ( s3.bumon_code = @REPLACE3")
            .AppendLine("         And S1.bumon_code In (")
            .AppendLine("            '0022'")
            .AppendLine("          , '0023'")
            .AppendLine("          )")
            .AppendLine("       Or ((s3.bumon_code <>  @REPLACE3) ")
            .AppendLine("          Or s3.bumon_code Is Null")
            .AppendLine("          )")
            .AppendLine("       And S1.bumon_code = @REPLACE2")
            .AppendLine("     )")
            Select Case picListNo
                Case "01"
                    .AppendLine(" And C.pic_list_1 = '01'                   --C.PicList用フィールド2")
                Case "07"
                    .AppendLine(" AND C.pic_list_3 = '07'                   --C.PicList用フィールド2")
                Case "03"
                    .AppendLine(" AND C.pic_list_1 = '03'                   --C.PicList用フィールド2")
                Case "09"
                    .AppendLine(" AND C.pic_list_3 = '09'                   --C.PicList用フィールド3")
                Case "0A"
                    .AppendLine(" AND C.pic_list_1 = '0A'                   --C.PicList用フィールド3")
                Case "0C"
                    .AppendLine(" AND C.pic_list_3 = '0C'                   --C.PicList用フィールド3")
                Case "11"
                    .AppendLine(" AND C.pic_list_1 = '11'                   --C.PicList用フィールド3")
                Case "17"
                    .AppendLine(" AND C.pic_list_3 = '17'                   --C.PicList用フィールド3")
                Case "12"
                    .AppendLine(" AND C.pic_list_1 = '12'                   --C.PicList用フィールド3")
                Case "18"
                    .AppendLine(" AND C.pic_list_3 = '18'                   --C.PicList用フィールド3")
                Case Else
            End Select
            .AppendLine("ORDER BY")
            .AppendLine(" C.chakkoujun_no, S2.order_no, S1.item_name")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR012用_帳票_かご車積込リストクエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR012Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  J.sf_order_no                                 --J.注文番号")
            .AppendLine(", CONVERT(varchar, J.shukka_date, 11) AS shukka_date --J.出荷日")
            .AppendLine(", J.tenpo_name                                  --J.店舗名")
            .AppendLine(", J.order_subject                               --J.物件名")
            .AppendLine(", J.cargo_no                                    --J.カゴ車番号")
            .AppendLine(", M.sales_order_no                              --J.受注番号")
            .AppendLine(", FORMAT(M.sales_order_gyo,'000') as sales_order_gyo --M.行番号")
            .AppendLine(", M.order_qty                                   --M.発注数量")
            .AppendLine(", M.item_no                                     --M.商品コード")
            .AppendLine(", M.item_name                                   --M.品名")
            .AppendLine(", M.sunpou_shiyou                               --M.寸法仕様")
            .AppendLine(", M.ek_no                                       --M.規格外番号")
            .AppendLine(", M.h_sunpou                                    --M.H寸法")
            .AppendLine(", M.w_sunpou                                    --M.W寸法")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order as S                            --S:製造オーダー")
            .AppendLine("  INNER JOIN t_sales_order_header as J          --J:受注残データ見出し")
            .AppendLine("  ON S.sales_order_no = J.sales_order_no          --受注番号")
            .AppendLine("  INNER JOIN t_sales_order_meisai as M          --M:受注残データ明細")
            .AppendLine("  ON J.sales_order_no = M.sales_order_no          --受注番号")
            .AppendLine("  INNER JOIN m_bumon as B                       --B:部門マスタ")
            .AppendLine("  ON S.bumon_code = B.bumon_code                  --部門コード")
            .AppendLine("")
            .AppendLine("WHERE")
            .AppendLine("   S.order_no = @REPLACE                        --オーダーNo")
            .AppendLine("ORDER BY")
            .AppendLine("  J.sf_order_no                                 --J.注文番号")
            .AppendLine(", J.shukka_date                                 --J.出荷日")
            .AppendLine(", J.cargo_no                                    --J.カゴ車番号")
            .AppendLine(", M.sales_order_no                              --J.受注番号")
            .AppendLine(", M.sales_order_gyo                             --M.行番号")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR014用_帳票_着工作業指示書（品揃え）クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR014Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  CASE")
            .AppendLine("    WHEN I.storage_no = '48000'")
            .AppendLine("      THEN '棚番（48000）'")
            .AppendLine("    WHEN I.storage_no = '48100'")
            .AppendLine("      THEN '棚番（48100）'")
            .AppendLine("    WHEN I.storage_no = 'RANGE'")
            .AppendLine("      THEN '棚番（レンジフード）'")
            .AppendLine("    ELSE '棚番（43000 44000 43100 44100他）'")
            .AppendLine("  END AS storage_no")
            .AppendLine("  , '' AS eigyo_days                              --残日数用")
            .AppendLine("  , CONVERT(varchar, GETDATE(), 111) AS seisan_date --システム時間（生産指示日）")
            .AppendLine("  , J.tenpo_name                                  --J.店舗名")
            .AppendLine("  , J.order_subject                               --J.物件名(お客様名)")
            .AppendLine("  , S.item_no                                     --S.品目番号")
            .AppendLine("  , S.item_name                                   --S.品名")
            .AppendLine("  , S.order_qty                                   --S.発注数量")
            .AppendLine("  , S.order_no                                    --S.オーダーNo")
            .AppendLine("  , '' AS order_no_cd                             --オーダーNo_バーコード用")
            .AppendLine("  , CONVERT(varchar, J.shukka_date, 111) AS shukka_date --J.出荷日")
            .AppendLine("  , H.name                                        --H.配送形態")
            .AppendLine("  ,j.haisha_no")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order S                                 --S:製造オーダー")
            .AppendLine("  INNER JOIN t_sales_order_header J               --J: 受注残データ見出し")
            .AppendLine("    ON S.sales_order_no = J.sales_order_no        --受注番号")
            .AppendLine("  INNER JOIN m_item I                             --I:品目マスタ")
            .AppendLine("    ON S.item_no = I.item_no                      --品目番号")
            .AppendLine("  LEFT JOIN m_haiso_keitai H                      --H:配送形態マスタ")
            .AppendLine("    ON J.delivery_type = H.code                   --J.配送形態 = H.配送形態コード")
            .AppendLine("WHERE")
            .AppendLine(" S.order_no in ( --S.オーダーNo")
            .AppendLine(" SELECT ontt.order_no")
            .AppendLine(" FROM @REPLACE ontt")
            .AppendLine("   ) --S.オーダーNo")
            .AppendLine("AND S.item_no IN (")
            .AppendLine("  SELECT ")
            .AppendLine("    item_no ")
            .AppendLine("  FROM m_item")
            .AppendLine("  WHERE storage_no IN ('48000', 'RANGE', '43000', '44000', '43100', '44100','48100' )")
            .AppendLine("  )")
            .AppendLine("ORDER BY")
            .AppendLine("  h.fr006_sort_no ,j.sf_order_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FL001用クエリ生成メソッド
    ''' </summary>
    ''' 
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL001Query(Optional ByVal inFlg As Boolean = False) As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  tso.order_no,          --1_製造オーダー.オーダー番号")
            .AppendLine("  '' AS order_no_cd,     --＿チェックデジット用（バーコード用）")
            .AppendLine("  tsoh.tenpo_name,       --2_受注残データ見出し.店舗名（得意先）")
            .AppendLine("  tsoh.order_subject,    --3_受注残データ見出し.物件名（お客様名？）")
            .AppendLine("  tso.item_name,         --4_製造オーダー.品名")
            .AppendLine("  tso.cad_drawing_no,    --5_製造オーダー.CAD図面番号")
            .AppendLine("  tso.sunpou_shiyou,    --寸法・仕様")
            .AppendLine("  CASE WHEN (")
            .AppendLine("    SELECT location_no_type")
            .AppendLine("    FROM m_koutei")
            .AppendLine("    WHERE koutei_id = @REPLACE0")
            .AppendLine("    ) = '3'")
            .AppendLine("  THEN")
            .AppendLine("    tsoh.cargo_no")
            .AppendLine("  ELSE ''  ")
            .AppendLine("  END AS watermark, --＿透かし文字")
            .AppendLine("  @REPLACE1 AS reissue_mark,  --9_引数.再発行マーク(FS001のみ固定値)")
            .AppendLine("  CONVERT(varchar, tsoh.shukka_date, 111)")
            .AppendLine("   AS shukka_date,       --10_受注残データ見出し.出荷日")
            .AppendLine("  tso.order_qty,         --11_製造オーダー.発注数量")
            .AppendLine("  tso.tani,              --12_製造オーダー.単位")
            .AppendLine("  SUBSTRING(tso.oya_order_no,1,6) + '-' +  SUBSTRING(tso.oya_order_no,7,4) as sales_order_no,")
            .AppendLine("                         --13_製造オーダー.受注番号")
            .AppendLine("  tsoh.sf_order_no,      --14_受注残データ見出し.注文番号")
            .AppendLine("  tso.order_memo_1 + tso.order_memo_2 AS order_memo_1,")
            .AppendLine("                         --15_製造オーダー.注記１(台輪OP名)")
            .AppendLine("   CASE ")
            .AppendLine("       WHEN tsom.h_sunpou = 0.0 AND tsom.w_sunpou = 0.0 THEN ''")
            .AppendLine("       ELSE CONCAT(tsom.h_sunpou, 'X', tsom.w_sunpou) ")
            .AppendLine("   END as sunpou,")
            .AppendLine("                         --16_受注残データ明細.Ｈ寸法 + ""X"" + 受注残データ明細.Ｗ寸法")
            .AppendLine("  CASE WHEN mlc.mokume_flag = '1' THEN")
            .AppendLine("    CASE WHEN tso.mokume_houkou = '0' THEN 'ﾓｸﾒ'")
            .AppendLine("    WHEN tso.mokume_houkou = '1' THEN")
            .AppendLine("      CASE WHEN CHARINDEX('.',SUBSTRING(CONVERT(varchar,tsom.h_sunpou),1,LEN(tsom.h_sunpou))) > 0 THEN")
            .AppendLine("        SPACE(FLOOR((LEN(tsom.h_sunpou)-1)*1.75) + 4) + 'ﾓｸﾒ'")
            .AppendLine("      ELSE")
            .AppendLine("        SPACE(FLOOR(LEN(tsom.h_sunpou)*1.75) + 3) + 'ﾓｸﾒ' END")
            .AppendLine("    ELSE '' END")
            .AppendLine("  ELSE '' END AS mokume_houkou, --17_製造オーダー.木目方向")
            .AppendLine("  --18はイメージ図にはあるが除外っぽい")
            .AppendLine("  tsoh.line_code,        --19_受注残データ見出し.ライン")
            .AppendLine("  mlc.line_color_name,   --20_ラインカラーマスタ.ラインカラー名称No")
            .AppendLine("    CASE")
            .AppendLine("    WHEN tso.ek_no = '' THEN")
            .AppendLine("    '' ")
            .AppendLine("    ELSE 'EK-' + tso.ek_no END AS ek_no, --21_製造オーダー.規格外番号")
            .AppendLine("  tsom.comment_1,        --22_製造オーダー.追記1")
            .AppendLine("  tsom.comment_2,        --22_製造オーダー.追記2")
            .AppendLine("  tsom.koubai_order_no,  --23_受注残データ明細.購買オーダー番号")
            .AppendLine("  tsoh.sales_tantou_name,--24_受注残データ見出し.営業担当者名")
            .AppendLine("  tso.item_no,           --25_製造オーダー.品目番号")
            .AppendLine("  mbm.bumon_name,         --26_部門マスタ.部門名")
            .AppendLine("  '' AS cargo_no,         --27_受注残データ見出し.カゴ車番号(透かし)")
            .AppendLine("  '' AS sales_order_gyo,   --28_製造オーダー.行番号(透かし)")
            .AppendLine("  '' AS delivery_type,    --29_受注残データ見出し.配送形態(透かし)")
            .AppendLine("  '' as gateNo_123,         --30_.ゲート番号1&2&3(透かし)")
            .AppendLine("  '' as gateNo_1,         --31_.ゲート番号1(透かし)")
            .AppendLine("  '' as gateNo_2,         --32_.ゲート番号2(透かし)")
            .AppendLine("  '' as gateNo_3,         --33_.ゲート番号3(透かし)")
            .AppendLine("  CASE")
            .AppendLine("    WHEN mbm.cabinet_flag = '1' THEN ISNULL(tgc.group_no,-1)")
            .AppendLine("  ELSE -2")
            .AppendLine("  END As cabinet_group_no,")
            .AppendLine("  tsoh.sales_order_no As tsho_sales_order_no,")
            .AppendLine("  '' As cabinet_group_nos")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order AS tso                         --製造オーダー")
            .AppendLine("  LEFT JOIN")
            .AppendLine("  t_sales_order_header AS tsoh                 --受注残データ見出し")
            .AppendLine("  ON  tsoh.sales_order_no = tso.sales_order_no   --受注番号")
            .AppendLine("  LEFT JOIN")
            .AppendLine("  t_sales_order_meisai AS tsom                 --受注残データ明細")
            .AppendLine("  ON  tsom.sales_order_no = tso.sales_order_no   --受注番号")
            .AppendLine("  And tsom.sales_order_gyo = tso.sales_order_gyo")
            .AppendLine("  INNER JOIN")
            .AppendLine("  m_bumon AS mbm                               --部門マスタ")
            .AppendLine("  ON tso.bumon_code = mbm.bumon_code              --部門コード")
            .AppendLine("  LEFT JOIN")
            .AppendLine("  m_line_color AS mlc                          --ラインカラーマスタ")
            .AppendLine("  ON tsoh.line_code = mlc.line_code              --ラインコード")
            .AppendLine("  AND tsoh.line_color_no = mlc.line_color_no     --ラインカラーNo")
            .AppendLine("  LEFT OUTER JOIN")
            .AppendLine("  t_group_no_cabinet AS tgc")
            .AppendLine("  ON tgc.numbering_date = CONVERT(varchar,GETDATE(), 111)")
            .AppendLine("  AND tgc.sf_order_no = tsoh.sf_order_no")
            .AppendLine("  And tgc.shukka_date = tsoh.shukka_date")
            .AppendLine("WHERE")
            If (inFlg) Then
                .AppendLine("  tso.order_no In (@REPLACE2) --事前データ取得の、オーダー番号")
            Else
                .AppendLine("  tso.order_no = @REPLACE2 --事前データ取得の、オーダー番号　※単一")
            End If

        End With

        Return query
    End Function

    ''' <summary>
    ''' FL001用キャビネットグループ番号取得クエリ生成メソッド
    ''' </summary>
    ''' 
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL001_grpnocQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("Select ISNULL(MAX(group_no),0) As max_group_no ")
            .AppendLine("FROM t_group_no_cabinet As tgc ")
            .AppendLine("WHERE tgc.numbering_date = @REPLACE1")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FL001用キャビネットグループ番号Insert文生成メソッド
    ''' </summary>
    ''' 
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL001_grpnocInsertNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO t_group_no_cabinet(numbering_date,sf_order_no,shukka_date,group_no,creation_time,creation_user_id,last_update_time,last_update_user_id)")
            .AppendLine("SELECT @REPLACE1,")
            .AppendLine("  tsoh.sf_order_no,")
            .AppendLine("  tsoh.shukka_date,")
            .AppendLine("  @REPLACE2,")
            .AppendLine("  @REPLACE3,")
            .AppendLine("  @REPLACE4,")
            .AppendLine("  @REPLACE3,")
            .AppendLine("  @REPLACE4")
            .AppendLine("  FROM t_sales_order_header AS tsoh where tsoh.sales_order_no=@REPLACE5")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FL002用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL002Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--FL002")
            .AppendLine("SELECT")
            .AppendLine("  so.ek_no           --製造オーダー.規格外番号")
            .AppendLine("  ,so.order_no       --製造オーダー.オーダーNo")
            .AppendLine("  ,'' AS order_no_cd    --製造オーダー.オーダーNo（バーコード用）")
            .AppendLine("  ,soh.order_subject --受注残見出し.物件名")
            .AppendLine("  ,so.item_name      --製造オーダー.品名")
            .AppendLine("FROM t_seizo_order so")
            .AppendLine("INNER JOIN t_sales_order_header soh")
            .AppendLine("  ON so.sales_order_no = soh.sales_order_no")
            .AppendLine("WHERE")
            .AppendLine("  so.order_no = @REPLACE0")
            .AppendLine("  AND so.oya_order_no = @REPLACE1")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FL003用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL003Query(Optional ByVal inFlg As Boolean = False) As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--FL003")
            .AppendLine("SELECT CASE ")
            .AppendLine("        WHEN super_bumon_name IS NULL")
            .AppendLine("            THEN b.bumon_name")
            .AppendLine("        ELSE super_bumon_name")
            .AppendLine("        END AS bumon_name --1.部門マスター．部門名")
            .AppendLine("    ,so.item_name --2.製造オーダーデータ．品名")
            .AppendLine("    ,so.sunpou_shiyou AS sunpou --3.製造オーダー．寸法仕様")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN lc.mokume_flag = '1'")
            .AppendLine("            THEN CASE ")
            .AppendLine("                    WHEN so.mokume_houkou = '0'")
            .AppendLine("                        THEN 'ﾓｸﾒ'")
            .AppendLine("                    WHEN so.mokume_houkou = '1'")
            .AppendLine("                        THEN CASE ")
            .AppendLine("                                WHEN CHARINDEX('X', so.sunpou_shiyou) > 0")
            .AppendLine("                                    THEN CASE ")
            .AppendLine("                                            WHEN CHARINDEX('.', SUBSTRING(so.sunpou_shiyou, 1, CHARINDEX('X', so.sunpou_shiyou) - 1)) > 0")
            .AppendLine("                                                THEN SPACE(FLOOR((CHARINDEX('X', so.sunpou_shiyou) - 2) * 1.75) + 3) + 'ﾓｸﾒ'")
            .AppendLine("                                            ELSE SPACE(FLOOR((CHARINDEX('X', so.sunpou_shiyou) - 1) * 1.75) + 2) + 'ﾓｸﾒ'")
            .AppendLine("                                            END")
            .AppendLine("                                ELSE ''")
            .AppendLine("                                END")
            .AppendLine("                    ELSE ''")
            .AppendLine("                    END")
            .AppendLine("        ELSE ''")
            .AppendLine("        END AS mokume_houkou --4_製造オーダー.木目方向")
            .AppendLine("    ,so.order_no --5.製造オーダー．オーダーNo")
            .AppendLine("    ,'' AS order_no_cd --6.製造オーダー．オーダーNo バーコード")
            .AppendLine("    ,tcc.totte_variation AS sub6 --7.【追加説明6】")
            .AppendLine("    ,so.order_memo_1 + ISNULL(so.order_memo_2,'') AS order_memo_1 --8.製造オーダー．作業指示1 ＋ 製造オーダー．作業指示")
            .AppendLine("    ,so.location_no --9.製造オーダー．一時置場")
            .AppendLine("    ,som.comment_1 --10.１行目：受注残データ明細．追記1")
            .AppendLine("    ,som.comment_2 --10.２行目：受注残データ明細．追記2")
            .AppendLine("    ,CASE")
            .AppendLine("       WHEN (so.bumon_code = '0018'")
            .AppendLine("         OR so.bumon_code = '0022'")
            .AppendLine("         OR so.bumon_code = '0023')")
            .AppendLine("        AND ( SUBSTRING(so.cad_drawing_no,7,6)='000000'")
            .AppendLine("     	  OR SUBSTRING(so.cad_drawing_no,7,3)='FML'")
            .AppendLine("         OR SUBSTRING(so.cad_drawing_no,7,3)='FMH'")
            .AppendLine("     	  OR SUBSTRING(so.cad_drawing_no,7,3)='FMB'")
            .AppendLine("     	  OR SUBSTRING(so.cad_drawing_no,7,3)='FMP')")
            .AppendLine("     	 THEN so.cad_drawing_no + ISNULL(tcc.totte_variation,'')")
            .AppendLine("       ELSE ''")
            .AppendLine("     END AS door_kako_code     --扉加工コード")
            .AppendLine("    ,CASE")
            .AppendLine("       WHEN (so.bumon_code = '0018'")
            .AppendLine("         OR so.bumon_code = '0022'")
            .AppendLine("         OR so.bumon_code = '0023')")
            .AppendLine("        AND ( SUBSTRING(so.cad_drawing_no,7,6)='000000'")
            .AppendLine("     	  OR SUBSTRING(so.cad_drawing_no,7,3)='FML'")
            .AppendLine("         OR SUBSTRING(so.cad_drawing_no,7,3)='FMH'")
            .AppendLine("     	  OR SUBSTRING(so.cad_drawing_no,7,3)='FMB'")
            .AppendLine("     	  OR SUBSTRING(so.cad_drawing_no,7,3)='FMP')")
            .AppendLine("     	 THEN so.cad_drawing_no + ISNULL(tcc.totte_variation,'')")
            .AppendLine("       ELSE ''")
            .AppendLine("     END AS door_kako_code_cd     --扉加工コードのバーコード")
            .AppendLine("    ,CASE ")
            .AppendLine("       WHEN (so.bumon_code = '0022'")
            .AppendLine("         OR so.bumon_code = '0023')")
            .AppendLine("        AND cd.chakkoujun_no IS NULL")
            .AppendLine("        AND so2.bumon_code ='0004'")
            .AppendLine("         THEN 'DM'")
            .AppendLine("       WHEN (so.bumon_code = '0022'")
            .AppendLine("         OR so.bumon_code = '0023')")
            .AppendLine("        AND cd.chakkoujun_no IS NULL")
            .AppendLine("        AND( so2.bumon_code = '0005'")
            .AppendLine("         OR so2.bumon_code = '8001'")
            .AppendLine("         OR so2.bumon_code = '8002'")
            .AppendLine("         OR so2.bumon_code = '8003'")
            .AppendLine("         OR so2.bumon_code = '8201')")
            .AppendLine("         THEN 'EM'")
            .AppendLine("       ELSE ")
            .AppendLine("        CASE ")
            .AppendLine("        WHEN seisan_date IS NOT NULL")
            .AppendLine("            THEN convert(NVARCHAR(2), convert(INT, format(seisan_date, 'dd'))) + CASE seisan_cycle")
            .AppendLine("                    WHEN 0")
            .AppendLine("                        THEN 'AM'")
            .AppendLine("                    WHEN 1")
            .AppendLine("                        THEN 'PM'")
            .AppendLine("                    ELSE ''")
            .AppendLine("                    END")
            .AppendLine("        WHEN so.bumon_code = '2321'")
            .AppendLine("            OR so.bumon_code = '0018'")
            .AppendLine("            THEN 'M'")
            .AppendLine("        WHEN so.bumon_code = '0301'")
            .AppendLine("            THEN CASE ")
            .AppendLine("                    WHEN so2.bumon_code = '0120'")
            .AppendLine("                        THEN CASE ")
            .AppendLine("                                WHEN som.h_sunpou < 80")
            .AppendLine("                                    OR som.w_sunpou < 80")
            .AppendLine("                                    THEN '80'")
            .AppendLine("                                ELSE ''")
            .AppendLine("                                END")
            .AppendLine("                    ELSE ''")
            .AppendLine("                    END")
            .AppendLine("        ELSE ''")
            .AppendLine("        END")
            .AppendLine("     END AS sub1 --12.【追加説明1】")
            .AppendLine("    ,CONVERT(VARCHAR, soh.shukka_date, 11) AS shukka_date --13.受注残データ見出し．出荷日(YY/MM/DD)")
            .AppendLine("    ,CONVERT(VARCHAR, soh.shukka_date, 111) AS shukka_date_yyyymmdd --13.受注残データ見出し．出荷日(YYYY/MM/DD)")
            .AppendLine("    --14.木口カラー切替マーク表示 不要")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN EXISTS (")
            .AppendLine("                SELECT so.cad_drawing_no")
            .AppendLine("                FROM t_seizo_order so")
            .AppendLine("                INNER JOIN t_dabo_drawing_no ddn")
            .AppendLine("                    ON ddn.drawing_no = so.cad_drawing_no")
            .AppendLine("                WHERE so.order_no = @REPLACE0")
            .AppendLine("                )")
            .AppendLine("            THEN 'D'")
            .AppendLine("        ELSE ''")
            .AppendLine("        END AS sub2 --15.【追加説明2】")
            .AppendLine("    ,so.seizo_week --16.製造オーダー．製造週")
            .AppendLine("    ,t.option_name --17.追記オプションマスタ．オプション名")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN so2.bumon_code = '2217'")
            .AppendLine("            THEN 'KD'")
            .AppendLine("        WHEN b.sukashi_type = '1'")
            .AppendLine("            THEN b2.kumitate_course_prefix + cd.chakkoujun_no")
            .AppendLine("        WHEN b.sukashi_type = '2'")
            .AppendLine("            THEN cd.seisan_cycle")
            .AppendLine("        WHEN b.sukashi_type = '3'")
            .AppendLine("            THEN 'WEB'")
            .AppendLine("        ELSE ''")
            .AppendLine("        END AS sub3 --18.【追加説明3】")
            .AppendLine("    ,so.cad_drawing_no --19.製造オーダー．CAD図面番号")
            .AppendLine("    ,so.cad_drawing_no AS cad_drawing_no_cd --20.製造オーダー．CAD図面番号 バーコード")
            .AppendLine("    ,soh.order_subject --21.受注残データ見出し．Z1NOTE")
            .AppendLine("    ,so.ek_no --22.製造オーダー．規格外No．")
            .AppendLine("    ,lc.line_color_name --23.ラインカラーマスタ．名称")
            .AppendLine("    ,so2.item_name AS sub4 --24.【追加説明4】")
            .AppendLine("    ,CASE WHEN ISNULL(so.cut_no,'')='' THEN ''")
            .AppendLine("     ELSE ")
            .AppendLine("      convert(NVARCHAR(2), convert(TINYINT, left(so.cut_no, 2))) + CASE")
            .AppendLine("		WHEN substring(so.cut_no, 3, 2) <> '00'")
            .AppendLine("		  THEN '(' + convert(NVARCHAR(2), convert(TINYINT, substring(so.cut_no, 3, 2))) + ')' + CASE")
            .AppendLine("			WHEN substring(so.cut_no, 5, 2) <> '00'")
            .AppendLine("			  THEN convert(NVARCHAR(2), convert(TINYINT, substring(so.cut_no, 5, 2)))")
            .AppendLine("			ELSE ''")
            .AppendLine("			END")
            .AppendLine("		  ELSE ''")
            .AppendLine("		  END ")
            .AppendLine("      END AS cut_no    --25.製造オーダー．カット番号")
            .AppendLine("    ,kc1.koguchi_color_name --26.木口カラーマスタ（1）．木口カラー名")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN b.sukashi_type = '1'")
            .AppendLine("            THEN so.koguchi_color_code")
            .AppendLine("        ELSE ''")
            .AppendLine("        END AS sub5 --27.【追加説明5】木口カラーマスタ（1）．木口カラーID")
            .AppendLine("    ,kc2.koguchi_color_name AS menzai_color_name --28.木口カラーマスタ(2)．面材カラー名")
            .AppendLine("    ,@REPLACE1 AS reissue_mark --30.再発行マーク")
            .AppendLine("  ,(SELECT")
            .AppendLine("   CASE WHEN ck.bunbo <> '' THEN CONCAT(CONCAT(ck.bunshi,'/'),ck.bunbo)")
            .AppendLine("   ELSE ''")
            .AppendLine("   END")
            .AppendLine("   FROM t_seizo_order so")
            .AppendLine("   INNER JOIN t_chuban_kowari ck")
            .AppendLine("     ON so.order_no = ck.order_no")
            .AppendLine("   WHERE")
            .AppendLine("     so.order_no = @REPLACE0")
            .AppendLine("   ) AS bunbo         --31.中板分子/分母")
            .AppendLine("   ,'' AS TypeNo      --32.タイプNo")
            .AppendLine("   ,'' AS LowerSize   --33.LowerSize")
            .AppendLine("   ,'' AS marunaka    --33.マルナカ")
            .AppendLine("    ,SUBSTRING(so.oya_order_no, 1, 6) + '-' + SUBSTRING(so.oya_order_no, 7, 4) AS sales_order_no --31.製造オーダー.受注番号")
            .AppendLine("    ,cd.seisan_cycle AS kumitate_course --?M、CMｽﾄｱNo・着工順No ")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN bunshi = 0")
            .AppendLine("            THEN ''")
            .AppendLine("        ELSE convert(NVARCHAR(2), bunshi) + '/' + convert(NVARCHAR(2), bunbo)")
            .AppendLine("        END AS bunshi_bunbo")
            .AppendLine("	 ,CASE ")
            .AppendLine("		WHEN substring(so.cut_no, 3, 2) = '01'															")
            .AppendLine("		THEN '左' ")
            .AppendLine("		ELSE ''																							")
            .AppendLine("		END AS cut_no_left    --34.カットNo 左 ")
            .AppendLine("	 ,CASE ")
            .AppendLine("		WHEN substring(so.cut_no, 3, 2) = '02'															")
            .AppendLine("		THEN '右' ")
            .AppendLine("		ELSE ''																							")
            .AppendLine("		END AS cut_no_right    --35.カットNo 右 ")
            .AppendLine("   ,CASE")
            .AppendLine("      WHEN so.bumon_code = '0022'")
            .AppendLine("        OR so.bumon_code = '0023'")
            .AppendLine("        THEN ")
            .AppendLine("          CASE ")
            .AppendLine("            WHEN CHARINDEX('LT',so.item_name)>0")
            .AppendLine("              THEN 'LT'")
            .AppendLine("            WHEN CHARINDEX('AT',so.item_name)>0")
            .AppendLine("              THEN 'AT'")
            .AppendLine("            WHEN CHARINDEX('NT',so.item_name)>0")
            .AppendLine("              THEN 'NT'")
            .AppendLine("            WHEN CHARINDEX('UT',so.item_name)>0")
            .AppendLine("              THEN 'UT'")
            .AppendLine("            ELSE ''")
            .AppendLine("          END")
            .AppendLine("      ELSE ''")
            .AppendLine("    END AS hinmei_nt        --品名にL/A/N/U+T")
            .AppendLine("   ,CASE")
            .AppendLine("      WHEN soh.tenpo_code = '34007'")
            .AppendLine("        THEN 'CK'")
            .AppendLine("      ELSE ''")
            .AppendLine("    END AS tenpo_ck         --店舗コード34007")
            .AppendLine("   ,CASE")
            .AppendLine("      WHEN LEFT(so.ek_no_2,1)='T' THEN '積上'")
            .AppendLine("      ELSE ''")
            .AppendLine("    END AS bumon_tsumi     --k_no_2が'T'で始まる")
            .AppendLine("FROM t_seizo_order so --製造オーダー")
            .AppendLine("LEFT JOIN t_chakkoujun_data cd")
            .AppendLine("    ON so.order_no = cd.order_no")
            .AppendLine("INNER JOIN t_sales_order_meisai som --受注残データ明細")
            .AppendLine("    ON som.sales_order_no = so.sales_order_no")
            .AppendLine("        AND som.sales_order_gyo = so.sales_order_gyo")
            .AppendLine("INNER JOIN m_bumon b --部門マスタ")
            .AppendLine("    ON b.bumon_code = so.bumon_code")
            .AppendLine("INNER JOIN m_line_color lc --ラインカラーマスタ")
            .AppendLine("    ON som.line_code = lc.line_code")
            .AppendLine("        AND som.line_color_no = lc.line_color_no")
            .AppendLine("INNER JOIN t_sales_order_header soh --受注残データ見出し")
            .AppendLine("    ON so.sales_order_no = soh.sales_order_no")
            .AppendLine("LEFT JOIN m_item i --品目マスタ")
            .AppendLine("    ON som.item_no = i.item_no")
            .AppendLine("LEFT JOIN m_tsuiki_option t --追記オプションマスタ")
            .AppendLine("    ON t.option_type = i.option_type")
            .AppendLine("        AND t.option_no = som.option_no")
            .AppendLine("LEFT JOIN m_koguchi_color kc1 --木口カラーマスタ（1）")
            .AppendLine("    ON so.koguchi_color_code = kc1.koguchi_color_code")
            .AppendLine("LEFT JOIN m_koguchi_color kc2 --木口カラーマスタ(2)")
            .AppendLine("    ON so.menzai_color_code = kc2.koguchi_color_code")
            .AppendLine("INNER JOIN t_seizo_order so2")
            .AppendLine("    ON so.oya_order_no = so2.order_no")
            .AppendLine("INNER JOIN m_bumon b2")
            .AppendLine("    ON b2.bumon_code = so2.bumon_code")
            .AppendLine("LEFT JOIN m_totte_code_conv tcc")
            .AppendLine("    ON som.line_code = tcc.line_code")
            .AppendLine("        AND som.line_color_no = tcc.line_color_no")
            .AppendLine("        AND som.totte_order_code = tcc.totte_order_code")
            .AppendLine("LEFT JOIN m_super_bumon sb")
            .AppendLine("    ON so.bumon_code = sb.ko_bumon_code")
            .AppendLine("        AND so2.bumon_code = sb.oya_bumon_code")
            .AppendLine("LEFT JOIN t_chuban_kowari ck")
            .AppendLine("    ON ck.order_no = so.order_no")
            .AppendLine("WHERE ")
            If (inFlg) Then
                .AppendLine("  so.order_no IN (@REPLACE0)")
            Else
                .AppendLine("  so.order_no = @REPLACE0")
            End If
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR003 別DB情報クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL003Query2() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" Xsize ")
            .AppendLine(" ,Ysize ")
            .AppendLine("FROM")
            .AppendLine(" CUT WHERE DrawingNo = @REPLACE1")
        End With

        Return query
    End Function


    ''' <summary>
    ''' FS012用クエリ生成メソッド
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFL003QueryForFs012() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--FL003 ")
            .AppendLine("SELECT ")
            .AppendLine("  so1.order_no --5.製造オーダー．オーダーNo ")
            .AppendLine("  , ( ")
            .AppendLine("    SELECT ")
            .AppendLine("      CASE ")
            .AppendLine("        WHEN super_bumon_name IS NULL ")
            .AppendLine("          THEN b.bumon_name ")
            .AppendLine("        ELSE super_bumon_name ")
            .AppendLine("        END ")
            .AppendLine("    FROM ")
            .AppendLine("      ( ")
            .AppendLine("        SELECT ")
            .AppendLine("          so.bumon_code as ko_bumon ")
            .AppendLine("          , oya.bumon_code as oya_bumon ")
            .AppendLine("        FROM ")
            .AppendLine("          t_seizo_order so ")
            .AppendLine("          INNER JOIN t_seizo_order oya ")
            .AppendLine("            ON so.oya_order_no = oya.order_no ")
            .AppendLine("        WHERE ")
            .AppendLine("          so.order_no = so1.order_no ")
            .AppendLine("      ) AS oyako_bumon ")
            .AppendLine("      LEFT JOIN m_super_bumon ")
            .AppendLine("        ON oyako_bumon.ko_bumon = m_super_bumon.ko_bumon_code ")
            .AppendLine("        AND oyako_bumon.oya_bumon = m_super_bumon.oya_bumon_code ")
            .AppendLine("      INNER JOIN m_bumon b ")
            .AppendLine("        ON oyako_bumon.ko_bumon = b.bumon_code ")
            .AppendLine("  ) as bumon_name                                 --1.部門マスター．部門名 ")
            .AppendLine("  , so1.item_name                                 --2.製造オーダーデータ．品名 ")
            .AppendLine("  , so1.sunpou_shiyou AS sunpou                   --3.製造オーダー．寸法仕様 ")
            .AppendLine("  , so1.mokume_houkou                             --4_製造オーダー.木目方向 ")
            .AppendLine("  , '' AS order_no_cd                             --6.製造オーダー．オーダーNo バーコード ")
            .AppendLine("  , ( ")
            .AppendLine("    SELECT ")
            .AppendLine("      --個々が複数取れる。。。 ")
            .AppendLine("      tcc.totte_variation ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order so ")
            .AppendLine("      INNER JOIN t_sales_order_meisai som ")
            .AppendLine("        ON som.sales_order_no = so.sales_order_no ")
            .AppendLine("        AND som.sales_order_gyo = so.sales_order_gyo ")
            .AppendLine("      INNER JOIN m_totte_code_conv tcc ")
            .AppendLine("        ON som.line_code = tcc.line_code ")
            .AppendLine("        AND som.line_color_no = tcc.line_color_no ")
            .AppendLine("        AND som.totte_order_code = tcc.totte_order_code ")
            .AppendLine("    WHERE ")
            .AppendLine("      so.order_no = so1.order_no ")
            .AppendLine("  ) AS sub6                                       --7.【追加説明6】 ")
            .AppendLine("  , so1.order_memo_1 + so1.order_memo_2 AS order_memo_1 --8.製造オーダー．作業指示1 ＋ 製造オーダー．作業指示 ")
            .AppendLine("  , so1.location_no                               --9.製造オーダー．一時置場 ")
            .AppendLine("  , som.comment_1                                 --10.１行目：受注残データ明細．追記1 ")
            .AppendLine("  , som.comment_2                                 --10.２行目：受注残データ明細．追記2 ")
            .AppendLine("  , so1.door_kako_code                            --11.製造オーダー．扉加工コード ")
            .AppendLine("  , so1.door_kako_code AS door_kako_code_cd       --11.製造オーダー．扉加工コード バーコード ")
            .AppendLine("  , ( ")
            .AppendLine("    SELECT ")
            .AppendLine("      CASE ")
            .AppendLine("        WHEN so.bumon_code = '3219' ")
            .AppendLine("          THEN cd.seisan_cycle ")
            .AppendLine("        WHEN so.bumon_code = '2321' ")
            .AppendLine("        OR so.bumon_code = '0018' ")
            .AppendLine("          THEN 'M' ")
            .AppendLine("        WHEN so.bumon_code = '0301' ")
            .AppendLine("          THEN CASE ")
            .AppendLine("          WHEN ( ")
            .AppendLine("            SELECT ")
            .AppendLine("              so2.bumon_code ")
            .AppendLine("            FROM ")
            .AppendLine("              t_seizo_order so2 ")
            .AppendLine("            WHERE ")
            .AppendLine("              so2.order_no = so.oya_order_no ")
            .AppendLine("          ) = '0120' ")
            .AppendLine("            THEN CASE ")
            .AppendLine("            WHEN som.h_sunpou < 80 ")
            .AppendLine("            OR som.w_sunpou < 80 ")
            .AppendLine("              THEN '80' ")
            .AppendLine("            ELSE '' ")
            .AppendLine("            END ")
            .AppendLine("          ELSE '' ")
            .AppendLine("          END ")
            .AppendLine("        ELSE '' ")
            .AppendLine("        END ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order so ")
            .AppendLine("      INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("        ON so.order_no = cd.order_no ")
            .AppendLine("      INNER JOIN t_sales_order_meisai som ")
            .AppendLine("        ON som.sales_order_no = so.sales_order_no ")
            .AppendLine("        AND som.sales_order_gyo = so.sales_order_gyo ")
            .AppendLine("    WHERE ")
            .AppendLine("      so.order_no = so1.order_no ")
            .AppendLine("  ) AS sub1                                       --12.【追加説明1】 ")
            .AppendLine("  , CONVERT(varchar, soh.shukka_date, 11) AS shukka_date --13.受注残データ見出し．出荷日(YY/MM/DD) ")
            .AppendLine("  , CONVERT(varchar, soh.shukka_date, 111) AS shukka_date_yyyymmdd --13.受注残データ見出し．出荷日(YYYY/MM/DD) ")
            .AppendLine("  --14.木口カラー切替マーク表示 不要 ")
            .AppendLine("  , CASE ")
            .AppendLine("    WHEN EXISTS ( ")
            .AppendLine("      SELECT ")
            .AppendLine("        so.cad_drawing_no ")
            .AppendLine("      FROM ")
            .AppendLine("        t_seizo_order so ")
            .AppendLine("        INNER JOIN t_dabo_drawing_no ddn ")
            .AppendLine("          ON ddn.drawing_no = so.cad_drawing_no ")
            .AppendLine("      WHERE ")
            .AppendLine("        so.order_no = so1.order_no ")
            .AppendLine("    ) ")
            .AppendLine("      THEN 'D' ")
            .AppendLine("    ELSE '' ")
            .AppendLine("    END AS sub2                                   --15.【追加説明2】 ")
            .AppendLine("  , so1.seizo_week                                --16.製造オーダー．製造週 ")
            .AppendLine("  , t.option_name                                 --17.追記オプションマスタ．オプション名 ")
            .AppendLine("  , ( ")
            .AppendLine("    SELECT ")
            .AppendLine("      CASE ")
            .AppendLine("        WHEN ( ")
            .AppendLine("          SELECT ")
            .AppendLine("            so2.bumon_code ")
            .AppendLine("          FROM ")
            .AppendLine("            t_seizo_order so2 ")
            .AppendLine("          WHERE ")
            .AppendLine("            so2.order_no = so.oya_order_no ")
            .AppendLine("        ) = '2217' ")
            .AppendLine("          THEN 'KD' ")
            .AppendLine("        WHEN b.sukashi_type = '1' ")
            .AppendLine("          THEN cd.chakkoujun_no ")
            .AppendLine("        WHEN b.sukashi_type = '2' ")
            .AppendLine("          THEN cd.seisan_cycle ")
            .AppendLine("        WHEN b.sukashi_type = '3' ")
            .AppendLine("          THEN 'WEB' ")
            .AppendLine("        ELSE '' ")
            .AppendLine("        END ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order so ")
            .AppendLine("      INNER JOIN m_bumon b ")
            .AppendLine("        ON b.bumon_code = so.bumon_code ")
            .AppendLine("      INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("        ON so.order_no = cd.order_no ")
            .AppendLine("    WHERE ")
            .AppendLine("      so.order_no = so1.order_no ")
            .AppendLine("  ) AS sub3                                       --18.【追加説明3】 ")
            .AppendLine("  , so1.cad_drawing_no                            --19.製造オーダー．CAD図面番号 ")
            .AppendLine("  , so1.cad_drawing_no AS cad_drawing_no_cd       --20.製造オーダー．CAD図面番号 バーコード ")
            .AppendLine("  , soh.order_subject                             --21.受注残データ見出し．Z1NOTE ")
            .AppendLine("  , so1.ek_no                                     --22.製造オーダー．規格外No． ")
            .AppendLine("  , lc.line_color_name                            --23.ラインカラーマスタ．名称 ")
            .AppendLine("  , ( ")
            .AppendLine("    SELECT ")
            .AppendLine("      so2.item_name ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order so ")
            .AppendLine("      INNER JOIN t_seizo_order so2 ")
            .AppendLine("        ON so.oya_order_no = so2.order_no ")
            .AppendLine("    WHERE ")
            .AppendLine("      so.order_no = so1.order_no ")
            .AppendLine("  ) AS sub4                                       --24.【追加説明4】 ")
            .AppendLine("  , so1.cut_no                                    --25.製造オーダー．カット番号 ")
            .AppendLine("  , kc1.koguchi_color_name                        --26.木口カラーマスタ（1）．木口カラー名 ")
            .AppendLine("  , ( ")
            .AppendLine("    SELECT ")
            .AppendLine("      CASE ")
            .AppendLine("        WHEN b.sukashi_type = '1' ")
            .AppendLine("          THEN so.koguchi_color_code ")
            .AppendLine("        ELSE '' ")
            .AppendLine("        END ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order so ")
            .AppendLine("      INNER JOIN m_bumon b ")
            .AppendLine("        ON b.bumon_code = so.bumon_code ")
            .AppendLine("      INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("        ON so.order_no = cd.order_no ")
            .AppendLine("    WHERE ")
            .AppendLine("      so.order_no = so1.order_no ")
            .AppendLine("  ) AS sub5                                       --27.【追加説明5】木口カラーマスタ（1）．木口カラーID ")
            .AppendLine("  , kc2.koguchi_color_name AS menzai_color_name   --28.木口カラーマスタ(2)．面材カラー名 ")
            .AppendLine("  ,@REPLACE1 AS reissue_mark   --30.再発行マーク")
            .AppendLine("  , SUBSTRING(so1.oya_order_no, 1, 6) + '-' + SUBSTRING(so1.oya_order_no, 7, 4) as sales_order_no --31.製造オーダー.受注番号 ")
            .AppendLine("  , cd.kumitate_course AS kumitate_course            --•M、CMｽﾄｱNo・着工順No ")
            .AppendLine("  , cd.seisan_cycle AS seisan_cycle            --•生産サイクル ")
            .AppendLine("  , so1.bumon_code AS bumon_code            --•部門コード ")
            .AppendLine("  , CASE ")
            .AppendLine("    WHEN ddn.drawing_no IS NULL ")
            .AppendLine("      THEN '無' ")
            .AppendLine("    ELSE '有' ")
            .AppendLine("    END AS dabo_umu ")
            .AppendLine("  , so1.parts_group_code AS parts_group_code            --•分類コード ")
            .AppendLine("  , ( ")
            .AppendLine("    SELECT ")
            .AppendLine("      so.bumon_code ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order so ")
            .AppendLine("    WHERE ")
            .AppendLine("      so.order_no = so1.oya_order_no ")
            .AppendLine("  ) AS oya_bumon_code                                      --•親部門コード ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so1                               --製造オーダー ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so1.order_no = cd.order_no ")
            .AppendLine("  LEFT JOIN t_dabo_drawing_no ddn ")
            .AppendLine("    ON so1.cad_drawing_no = ddn.drawing_no ")
            .AppendLine("  INNER JOIN t_sales_order_meisai som             --受注残データ明細 ")
            .AppendLine("    ON som.sales_order_no = so1.sales_order_no ")
            .AppendLine("    AND som.sales_order_gyo = so1.sales_order_gyo ")
            .AppendLine("  INNER JOIN m_bumon b                            --部門マスタ ")
            .AppendLine("    ON b.bumon_code = so1.bumon_code ")
            .AppendLine("  INNER JOIN m_line_color lc                      --ラインカラーマスタ ")
            .AppendLine("    ON som.line_code = lc.line_code ")
            .AppendLine("    AND som.line_color_no = lc.line_color_no ")
            .AppendLine("  INNER JOIN t_sales_order_header soh             --受注残データ見出し ")
            .AppendLine("    ON so1.sales_order_no = soh.sales_order_no ")
            .AppendLine("  LEFT JOIN m_item i                              --品目マスタ ")
            .AppendLine("    ON som.item_no = i.item_no ")
            .AppendLine("  LEFT JOIN m_tsuiki_option t                     --追記オプションマスタ ")
            .AppendLine("    ON t.option_type = i.option_type ")
            .AppendLine("    AND t.option_no = som.option_no ")
            .AppendLine("  LEFT JOIN m_koguchi_color kc1                   --木口カラーマスタ（1） ")
            .AppendLine("    ON so1.koguchi_color_code = kc1.koguchi_color_code ")
            .AppendLine("  LEFT JOIN m_koguchi_color kc2                   --木口カラーマスタ(2) ")
            .AppendLine("    ON so1.menzai_color_code = kc2.koguchi_color_code ")
            .AppendLine("WHERE")
            .AppendLine("  so1.order_no IN (@REPLACE0)")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FL004用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL004Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  soh.sf_order_no,")
            .AppendLine("  CASE WHEN soh.shouhin_kubun = '10' THEN '1'")
            .AppendLine("       ELSE '0' END AS qr_print_flag ")
            .AppendLine("FROM t_sales_order_header soh ")
            .AppendLine("INNER JOIN t_seizo_order so ")
            .AppendLine("  ON so.sales_order_no = soh.sales_order_no ")
            .AppendLine("INNER JOIN m_item I")
            .AppendLine("ON left(so.item_no, 6) = I.item_no")
            .AppendLine("WHERE")
            .AppendLine("  so.order_no = @REPLACE")
            .AppendLine("  AND I.seizo_no_print_flag = '1'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FL005用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL005Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  so.item_no    --製造オーダー.品目番号")
            .AppendLine("  ,so.item_name --製造オーダー.品名")
            .AppendLine("  ,i.item_name as item_name2 --品目マスタ.品名")
            .AppendLine("  ,kc.mn_sunpou_label_color  --木口カラーマスタ. 寸法ラベル用木口カラー名")
            .AppendLine("  ,so.ek_no --製造オーダー.規格外番号")
            .AppendLine("FROM t_seizo_order so")
            .AppendLine("INNER JOIN m_koguchi_color kc")
            .AppendLine("  ON so.koguchi_color_code = kc.koguchi_color_code")
            .AppendLine("LEFT JOIN m_item i")
            .AppendLine("  ON LEFT(so.item_no,6) = i.item_no")
            .AppendLine("WHERE")
            .AppendLine("  so.order_no = @REPLACE")
            .AppendLine("  AND so.bumon_code = '0602'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FL006用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL006Query(Optional ByVal siiresaki As Boolean = False, Optional ByVal kouteiID As String = "") As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("--FL006")
            .AppendLine("SELECT")
            .AppendLine("   so.item_name as item_name")
            .AppendLine("   ,so.ek_no as ek_no")
            .AppendLine("   ,CASE ")
            .AppendLine("       WHEN som.h_sunpou = 0.0 AND som.w_sunpou = 0.0 THEN ''")
            .AppendLine("       ELSE CONCAT(som.h_sunpou, 'X', som.w_sunpou) ")
            .AppendLine("   END as sunpou")
            If siiresaki Then

            End If

            If kouteiID.Equals("00020") Then
                '工程IDが「ボーダー（00020）」の場合ラインカラーは非表示
                .AppendLine("   ,'' as line_color")
            Else
                'ラインカラー印刷
                .AppendLine("   ,CASE ")
                .AppendLine("       WHEN som.item_no IN ('590402 ','590404','590405') THEN ''")
                .AppendLine("       ELSE lc.line_color_name")
                .AppendLine("   END as line_color")

            End If

            .AppendLine("   ,som.comment_1 as tsuiki1")
            .AppendLine("   ,som.comment_2 as tsuiki2")
            .AppendLine("   ,so.order_no")
            .AppendLine("   --繰り返しの正規表現が使えないため、一文字ずつ確認する(最大５文字)")
            .AppendLine("   ,CASE ")
            .AppendLine("       WHEN LEFT(som.comment_1,1) = '(' THEN ")
            .AppendLine("           CASE ")
            .AppendLine("               WHEN substring(som.comment_1,2,1) LIKE '%[0-9]%' THEN")
            .AppendLine("                   CASE ")
            .AppendLine("                       WHEN substring(som.comment_1,3,1) LIKE '%[0-9]%' THEN ")
            .AppendLine("                           CASE ")
            .AppendLine("                               WHEN substring(som.comment_1,4,1) LIKE '%[0-9]%' THEN ")
            .AppendLine("                                   CASE ")
            .AppendLine("                                       WHEN substring(som.comment_1,5,1)  = ')' THEN som.comment_1")
            .AppendLine("                                       ELSE ''")
            .AppendLine("                                   END")
            .AppendLine("                               WHEN substring(som.comment_1,4,1) = ')' THEN som.comment_1")
            .AppendLine("                               ELSE ''")
            .AppendLine("                           END")
            .AppendLine("                       WHEN substring(som.comment_1,3,1) = ')' THEN som.comment_1")
            .AppendLine("                       ELSE ''")
            .AppendLine("                   END")
            .AppendLine("               ELSE ''")
            .AppendLine("           END")
            .AppendLine("       ELSE ''")
            .AppendLine("   END as buzai_no")
            .AppendLine("")
            .AppendLine("   ,'' AS order_no_cd      --バーコード（オーダー番号）")
            .AppendLine("   ,so.order_qty AS order_qty      --オーダー数量）")
            If siiresaki Then
                .AppendLine("    ,isnull(pto1.PSVNDN,pto2.PSVNDN) AS siiresaki_cd --仕入先コード")
                .AppendLine("    ,case when pto1.cpordn is null then")
                .AppendLine("	CONCAT (")
                .AppendLine("        pto2.CPORDN")
                .AppendLine("        ,'-'")
                .AppendLine("        ,pto2.CPGYNO_MIN")
                .AppendLine("        )  ")
                .AppendLine("	else ")
                .AppendLine("	CONCAT (")
                .AppendLine("        pto1.CPORDN")
                .AppendLine("        ,'-'")
                .AppendLine("        ,pto1.CPGYNO_MIN")
                .AppendLine("        ) end AS Koubai_order_no --購買オーダー番号-行番号")
            End If
            .AppendLine("FROM t_seizo_order so")
            .AppendLine("LEFT JOIN t_sales_order_meisai som")
            .AppendLine("ON so.sales_order_no = som.sales_order_no")
            .AppendLine("AND so.sales_order_gyo = som.sales_order_gyo")
            .AppendLine("LEFT Join m_line_color lc")
            .AppendLine("On som.line_color_no = lc.line_color_no")
            .AppendLine("And som.line_code = lc.line_code")

            If siiresaki Then
                .AppendLine("LEFT JOIN v_as_pursum_order_1 pto1")
                .AppendLine("    ON so.sales_order_no = pto1.PSJYUN")
                .AppendLine("        AND so.sales_order_gyo = pto1.PSGYON")
                .AppendLine("        AND CASE ")
                .AppendLine("            WHEN right(so.order_no, 1) = '0'")
                .AppendLine("                THEN '1'")
                .AppendLine("            ELSE Right(so.order_no, 1)")
                .AppendLine("            END = rown")
                .AppendLine("left JOIN v_as_pursum_order_2 pto2")
                .AppendLine("    ON so.sales_order_no = pto2.PSJYUN")
                .AppendLine("        AND so.sales_order_gyo = pto2.PSGYON")
                .AppendLine("INNER Join m_bumon mb")
                .AppendLine("On so.bumon_code = mb.bumon_code")
                .AppendLine("And mb.batch_parts_no_label_flag = '1'")

                .AppendLine("WHERE")
                .AppendLine("  so.batch_parts_no_print_flag <> '1'")
                .AppendLine("  And so.order_status < '40'")
                .AppendLine("  And isnull(pto1.PSVNDN, pto2.PSVNDN) Is Not NULL")
                .AppendLine("GROUP BY som.item_no")
                .AppendLine(",so.item_name")
                .AppendLine(",so.ek_no")
                .AppendLine(",som.h_sunpou")
                .AppendLine(",som.w_sunpou")
                .AppendLine(",som.comment_1")
                .AppendLine(",som.comment_2")
                .AppendLine(",order_no")
                .AppendLine("    ,pto2.PSVNDN")
                .AppendLine("	,pto1.PSVNDN")
                .AppendLine("    ,pto2.CPORDN")
                .AppendLine("	,pto1.CPORDN")
                .AppendLine("    ,pto2.CPGYNO_MIN")
                .AppendLine("	,pto1.CPGYNO_MIN")
                .AppendLine(",line_color_name")
                .AppendLine(",so.order_qty")
                .AppendLine("ORDER BY isnull(pto1.PSVNDN,pto2.PSVNDN) ASC")
                .AppendLine("    ,so.order_no DESC")

            Else
                .AppendLine("WHERE")
                If kouteiID.Equals("00020") Then
                    .AppendLine("  so.oya_order_no = @REPLACE0")
                Else
                    .AppendLine("  so.order_no = @REPLACE0")
                End If
            End If

        End With

        Return query
    End Function

    ''' <summary>
    ''' 部材番号ラベル出力フラグ更新
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS013_01UpdateBatchPrintFlagQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET ")
            .AppendLine(" batch_parts_no_print_flag = '1'                  --部材番号ラベル出力フラグ")
                .AppendLine(", last_update_time = @REPLACE1    --更新日時")
            .AppendLine(" , last_update_user_id = @REPLACE2 --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0        --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FpiLogin端末ID用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFpiLoginTerminalIdQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  terminal_id,koutei_id,authority_code,list_printer_name,label_printer_name_1,label_printer_name_2,label_printer_name_3,label_printer_name_4,label_printer_name_5,initial_menu")
            .AppendLine("FROM")
            .AppendLine("  m_terminal")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FpiLogin工程名用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFpiLoginKouteiIdQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  koutei_id,koutei_name")
            .AppendLine("FROM")
            .AppendLine("  m_koutei")
            .AppendLine("ORDER BY koutei_id")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS007_01ラベル出力オーダーNo取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS007_01GetOrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("   so.order_no")
            .AppendLine("   ,so.oya_order_no")
            .AppendLine("   ,b.bumon_code")
            .AppendLine("FROM")
            .AppendLine("   t_seizo_order so")
            .AppendLine("INNER JOIN")
            .AppendLine("   m_bumon b")
            .AppendLine("ON")
            .AppendLine("   so.bumon_code = b.bumon_code")
            .AppendLine("WHERE")
            .AppendLine("   so.order_status < 20")
            .AppendLine("AND")
            .AppendLine("   b.batch_print_flag = 1")
            .AppendLine("ORDER BY")
            .AppendLine("   b.bumon_code")
            .AppendLine("   ,so.oya_order_no")
            .AppendLine("   ,so.order_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' R013加工指示書（塗装加工検品）クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR013Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("   soh.sales_order_no,      --ヘッダ.受注番号")
            .AppendLine("   '' AS sales_order_no_cd, --ヘッダ.バーコード（受注番号）")
            .AppendLine("   lc.line_color_name,      --ラインカラー.名称")
            .AppendLine("   --ヘッダ.受注番号(前述にある為、省略)")
            .AppendLine("   soh.order_subject,       --ヘッダ.物件名")
            .AppendLine("   CONVERT(varchar, soh.shukka_date, 11) AS shukka_date,         --ヘッダ.出荷日")
            .AppendLine("   so.item_no,              --品目番号")
            .AppendLine("   so.item_name,            --品名")
            .AppendLine("   so.sunpou_shiyou,        --寸法・仕様")
            .AppendLine("   so.order_no,             --オーダー番号")
            .AppendLine("   '' AS order_no_cd,       --バーコード（オーダー番号）")
            .AppendLine("   so.oya_order_no,         --参照番号")
            .AppendLine("   CASE WHEN so.order_no = so.oya_order_no")
            .AppendLine("     THEN so.item_name")
            .AppendLine("     ELSE (")
            .AppendLine("       SELECT so2.item_name")
            .AppendLine("       FROM t_seizo_order so2")
            .AppendLine("       WHERE so2.order_no = so.oya_order_no")
            .AppendLine("     ) END")
            .AppendLine("   AS last_item_name,--品名（親オーダーの品名を優先）")
            .AppendLine("   so.ek_no                 --規格外番号")
            .AppendLine("FROM t_seizo_order so")
            .AppendLine("INNER JOIN m_bumon b")
            .AppendLine("   ON so.bumon_code = b.bumon_code")
            .AppendLine("INNER JOIN t_sales_order_header soh")
            .AppendLine("   ON so.sales_order_no = soh.sales_order_no")
            .AppendLine("INNER JOIN m_line_color lc")
            .AppendLine("   ON lc.line_code = soh.line_code")
            .AppendLine("   AND lc.line_color_no = soh.line_color_no")
            .AppendLine("WHERE")
            .AppendLine("   so.order_status = 10")
            .AppendLine("AND b.tosou_kenpin_flag = 1")
            .AppendLine("ORDER BY  ")
            .AppendLine("   so.sales_order_no,so.item_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01ダボオーダー数取得(高速)
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetDaboOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.bumon_code ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("  ,cd.seisan_cycle ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so.order_no = cd.order_no ")
            .AppendLine("  INNER JOIN m_bumon b ")
            .AppendLine("    ON so.bumon_code = b.bumon_code ")
            .AppendLine("    AND b.fh4_ko_bumon_1 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.parts_group_code NOT IN ('PHSE', 'PHSO','PHSI') ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("      order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code = '0004' ")
            .AppendLine("  ) ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01ダボオーダー数取得(多品種)
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetDaboOrderTaHinsyuQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.bumon_code ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("  ,cd.seisan_cycle ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so.order_no = cd.order_no ")
            .AppendLine("  INNER JOIN m_bumon b ")
            .AppendLine("    ON so.bumon_code = b.bumon_code ")
            .AppendLine("    AND b.fh4_ko_bumon_2 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.parts_group_code NOT IN ('PHSE', 'PHSO','PHSI') ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("      order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code = '0005' ")
            .AppendLine("  ) ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01引出オーダー数取得（高速・補助）
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetHikidashiOrderKosokuHojoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.bumon_code ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("  ,cd.seisan_cycle ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so.order_no = cd.order_no ")
            .AppendLine("  INNER JOIN m_bumon b ")
            .AppendLine("    ON so.bumon_code = b.bumon_code ")
            .AppendLine("    AND b.fh4_ko_bumon_3 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("     order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code IN ('0004') ")
            .AppendLine("  ) ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01引出オーダー数取得(高速)
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetHikidashiOrderKosokuQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.bumon_code ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("  ,cd.seisan_cycle ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so.order_no = cd.order_no ")
            .AppendLine("  INNER JOIN m_bumon b ")
            .AppendLine("    ON so.bumon_code = b.bumon_code ")
            .AppendLine("    AND b.fh4_ko_bumon_4 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.parts_group_code IN ('PHSE', 'PHSO','PHSI') ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("     order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code IN ('0004') ")
            .AppendLine("  ) ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01引出オーダー数取得(多品種)
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetHikidashiOrderTaHinsyuQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.bumon_code ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("  ,cd.seisan_cycle ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so.order_no = cd.order_no ")
            .AppendLine("  INNER JOIN m_bumon b ")
            .AppendLine("    ON so.bumon_code = b.bumon_code ")
            .AppendLine("    AND b.fh4_ko_bumon_5 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.parts_group_code IN ('PHSE', 'PHSO','PHSI') ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("     order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code IN ('0005') ")
            .AppendLine("  ) ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01引出オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetHikidashiOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.bumon_code ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("  ,cd.seisan_cycle ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so.order_no = cd.order_no ")
            .AppendLine("  INNER JOIN m_bumon b ")
            .AppendLine("    ON so.bumon_code = b.bumon_code ")
            .AppendLine("    AND b.fh4_ko_bumon_6 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("     order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            '.AppendLine("      bumon_code IN ('0010', '0013', '0223',0014) ")
            'レグラ多品種対応
            .AppendLine("      bumon_code IN ('8001', '8002', '8003') ")
            .AppendLine("  ) ")

        End With

        Return query
    End Function


    ''' <summary>
    ''' FS012_01⑦レグラ高速主材オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetRegraKousokuSyuzaiOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.bumon_code ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("  ,cd.seisan_cycle ")
            .AppendLine("  ,so.sunpou_shiyou ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so.order_no = cd.order_no ")
            .AppendLine("  INNER JOIN m_bumon b ")
            .AppendLine("    ON so.bumon_code = b.bumon_code ")
            .AppendLine("    AND b.fh4_ko_bumon_7 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("     order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code IN ('8201') ")
            .AppendLine("  ) ")
            .AppendLine("AND SUBSTRING(")
            .AppendLine("        so.sunpou_shiyou,   -- 寸法仕様 ○○X△△X□□　→　□□のみ取得する")
            .AppendLine("		CHARINDEX('X',so.sunpou_shiyou,CHARINDEX('X',so.sunpou_shiyou) + 1) + 1, 　-- 'X'が二つ目の開始位置を取得しその位置から１後ろ指定")
            .AppendLine("		LEN(so.sunpou_shiyou)- CHARINDEX('X',so.sunpou_shiyou,CHARINDEX('X',so.sunpou_shiyou) + 1)　-- 取得文字数（文字数-開始位置）")
            .AppendLine("	) = '16'　-- 16mmのみ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01⑧レグラ高速補助オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetRegraKousokuHojoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.bumon_code ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("  ,cd.seisan_cycle ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so.order_no = cd.order_no ")
            .AppendLine("  INNER JOIN m_bumon b ")
            .AppendLine("    ON so.bumon_code = b.bumon_code ")
            .AppendLine("    AND b.fh4_ko_bumon_8 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("     order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code IN ('8201') ")
            .AppendLine("  ) ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01⑨レグラ多工数補助オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetGftTakousuHojoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.bumon_code ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("  ,cd.seisan_cycle ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
            .AppendLine("    ON so.order_no = cd.order_no ")
            .AppendLine("  INNER JOIN m_bumon b ")
            .AppendLine("    ON so.bumon_code = b.bumon_code ")
            .AppendLine("    AND b.fh4_ko_bumon_9 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("     order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code IN ('0005') ")
            .AppendLine("  ) ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01引出オーダー数（手組）取得
    ''' </summary>
    ''' <returns></returns>
    'Public Function CreateFS012_01GetHikidashiOrderTekumiQuery() As Text.StringBuilder
    '    Dim query As New System.Text.StringBuilder()
    '    With query
    '        .AppendLine("SELECT ")
    '        .AppendLine("  so.order_no ")
    '        .AppendLine("  ,so.bumon_code ")
    '        .AppendLine("  ,so.order_status ")
    '        .AppendLine("  ,cd.seisan_cycle ")
    '        .AppendLine("FROM ")
    '        .AppendLine("  t_seizo_order so ")
    '        .AppendLine("  INNER JOIN t_chakkoujun_data cd ")
    '        .AppendLine("    ON so.order_no = cd.order_no ")
    '        .AppendLine("WHERE ")
    '        .AppendLine("  cd.seisan_date = @REPLACE ")
    '        .AppendLine("  AND so.order_no <> so.oya_order_no ")
    '        .AppendLine("  AND so.bumon_code IN ('0218', '1218') ")
    '        .AppendLine("  AND so.oya_order_no IN ( ")
    '        .AppendLine("    SELECT ")
    '        .AppendLine("     order_no ")
    '        .AppendLine("    FROM ")
    '        .AppendLine("      t_seizo_order ")
    '        .AppendLine("    WHERE ")
    '        .AppendLine("      bumon_code IN ('0014') ")
    '        .AppendLine("  ) ")

    '    End With

    '    Return query
    'End Function

    Public Function CreateFS012_01GetCutDataQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  DrawingNo ")
            .AppendLine("  ,Xsize ")
            .AppendLine("  ,Ysize ")
            .AppendLine("FROM ")
            .AppendLine("  CUT ")
            '.AppendLine("WHERE ")
            '.AppendLine("  DrawingNo IN (@REPLACE0)")

        End With

        Return query
    End Function

    Public Function CreateFS012_01GetDaboZumenDataQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  * ")
            .AppendLine("FROM ")
            .AppendLine("  t_dabo_drawing_no ")
            .AppendLine("WHERE ")
            .AppendLine("  drawing_no = @REPLACE ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' 製造オーダー.オーダーステータス更新(10→15)クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS012_01UpdateOrderStatusFor15Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET ")
            .AppendLine(" order_status = '15'                  --ステータス")
            .AppendLine(" , last_update_time = @REPLACE1    --更新日時")
            .AppendLine(" , last_update_user_id = @REPLACE2 --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine(" order_no in ( @REPLACE0 )         --オーダーNo")
            .AppendLine(" AND order_status = '10'         --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 設定値マスタ用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateM_SettingsQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  settings_value")
            .AppendLine("FROM m_settings")
            .AppendLine("WHERE id = @REPLACE")
        End With

        Return query
    End Function

   ''' <summary>
    ''' FS014_01用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS014_01Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  COUNT(CASE WHEN mb.FS014_kubun = '1' THEN mb.FS014_kubun ELSE NULL END) AS C1")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '2' THEN mb.FS014_kubun ELSE NULL END) AS C2")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '3' THEN mb.FS014_kubun ELSE NULL END) AS C3")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '4' THEN mb.FS014_kubun ELSE NULL END) AS C4")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '5' THEN mb.FS014_kubun ELSE NULL END) AS C5")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '6' THEN mb.FS014_kubun ELSE NULL END) AS C6")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '7' THEN (CASE WHEN mb.ko_bumon_code IN ('1819','0210') THEN mb.FS014_kubun ELSE (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN NULL ELSE mb.FS014_kubun END) END) ELSE NULL END) AS C7")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun2 = '8' THEN (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN mb.FS014_kubun ELSE NULL END) ELSE NULL END) AS C8")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_seizo_order os")
            .AppendLine("  ON s.oya_order_no = os.order_no")
            .AppendLine("INNER JOIN t_chakkoujun_data cd")
            .AppendLine("  ON s.order_no = cd.order_no")
            .AppendLine("INNER JOIN m_super_bumon mb")
            .AppendLine("  ON s.bumon_code = mb.ko_bumon_code")
            .AppendLine("  AND os.bumon_code = mb.oya_bumon_code")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE0")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE1")
            .AppendLine("  AND s.order_status  = 10")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT")
            .AppendLine("  COUNT(CASE WHEN mb.FS014_kubun = '1' THEN mb.FS014_kubun ELSE NULL END) AS C1")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '2' THEN mb.FS014_kubun ELSE NULL END) AS C2")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '3' THEN mb.FS014_kubun ELSE NULL END) AS C3")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '4' THEN mb.FS014_kubun ELSE NULL END) AS C4")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '5' THEN mb.FS014_kubun ELSE NULL END) AS C5")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '6' THEN mb.FS014_kubun ELSE NULL END) AS C6")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '7' THEN (CASE WHEN mb.ko_bumon_code IN ('1819','0210') THEN mb.FS014_kubun ELSE (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN NULL ELSE mb.FS014_kubun END) END) ELSE NULL END) AS C7")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun2 = '8' THEN (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN mb.FS014_kubun ELSE NULL END) ELSE NULL END) AS C8")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_seizo_order os")
            .AppendLine("  ON s.oya_order_no = os.order_no")
            .AppendLine("INNER JOIN t_chakkoujun_data cd")
            .AppendLine("  ON s.order_no = cd.order_no")
            .AppendLine("INNER JOIN m_super_bumon mb")
            .AppendLine("  ON s.bumon_code = mb.ko_bumon_code")
            .AppendLine("  AND os.bumon_code = mb.oya_bumon_code")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE0")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE1")
            .AppendLine("  AND s.order_status  > 10")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS014_02用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS014_02Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("@REPLACE0")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_seizo_order os")
            .AppendLine("  ON s.oya_order_no = os.order_no")
            .AppendLine("INNER JOIN t_chakkoujun_data cd")
            .AppendLine("  ON s.order_no = cd.order_no")
            .AppendLine("INNER JOIN m_super_bumon mb")
            .AppendLine("  ON s.bumon_code = mb.ko_bumon_code")
            .AppendLine("  AND os.bumon_code = mb.oya_bumon_code")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE1")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE2")
            .AppendLine("  AND s.order_status  = 10")
            .AppendLine("UNION ALL")
            .AppendLine("SELECT")
            .AppendLine("@REPLACE3")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_seizo_order os")
            .AppendLine("  ON s.oya_order_no = os.order_no")
            .AppendLine("INNER JOIN t_chakkoujun_data cd")
            .AppendLine("  ON s.order_no = cd.order_no")
            .AppendLine("INNER JOIN m_super_bumon mb")
            .AppendLine("  ON s.bumon_code = mb.ko_bumon_code")
            .AppendLine("  AND os.bumon_code = mb.oya_bumon_code")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE4")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE5")
            .AppendLine("  AND s.order_status  > 10")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS014_02明細用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS014_02MeisaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("   cd.chakkoujun_no AS chakkoujun_no")
            .AppendLine("  ,isnull(ck.ita_atsu,0) AS ita_atsu")
            .AppendLine("  ,ISNULL(ck.chuban_sunpou,0) AS chuban_sunpou")
            .AppendLine("  ,k1.koguchi_color_name AS menzai_color_name")
            .AppendLine("  ,k2.koguchi_color_name AS koguchi_color_name")
            .AppendLine("  ,s.order_no AS order_no")
            .AppendLine("  ,ck.chuban_hazai_flag AS chuban_hazai_flag")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_seizo_order os")
            .AppendLine("  ON s.oya_order_no = os.order_no")
            .AppendLine("INNER JOIN t_chakkoujun_data cd")
            .AppendLine("  ON s.order_no = cd.order_no")
            .AppendLine("LEFT JOIN t_chuban_kowari ck")
            .AppendLine("  ON s.order_no = ck.order_no")
            .AppendLine("LEFT JOIN m_koguchi_color k1")
            .AppendLine("  ON s.menzai_color_code = k1.koguchi_color_code")
            .AppendLine("LEFT JOIN m_koguchi_color k2")
            .AppendLine("  ON s.koguchi_color_code = k2.koguchi_color_code")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE0")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE1")
            .AppendLine("  AND EXISTS (")
            .AppendLine("      SELECT *")
            .AppendLine("      FROM m_super_bumon")
            .AppendLine("      WHERE ko_bumon_code = s.bumon_code")
            .AppendLine("      AND oya_bumon_code = os.bumon_code")
            .AppendLine("      @REPLACE2")
            .AppendLine("  ) ")
            .AppendLine("  @REPLACE3")
            .AppendLine("ORDER BY cd.chakkoujun_no, sort_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS014_02fs014_draw_flag用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS014_02drawflagQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" fs014_draw_flag")
            .AppendLine("FROM m_koutei")
            .AppendLine("WHERE")
            .AppendLine(" koutei_id = @REPLACE0")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS014_02CAD図面番号用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS014_02zumenNo() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" cad_drawing_no")
            .AppendLine("FROM t_seizo_order")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS014_03明細用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS014_03MeisaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("   cd.chakkoujun_no AS chakkoujun_no")
            .AppendLine("  ,ck.ita_atsu AS ita_atsu")
            .AppendLine("  ,ck.chuban_sunpou AS chuban_sunpou")
            .AppendLine("  ,ck.kowari_sunpou AS kowari_sunpou")
            .AppendLine("  ,s.item_name AS item_name")
            .AppendLine("  ,s.order_no AS order_no")
            .AppendLine("  ,CASE ")
            .AppendLine("     WHEN s.order_status > '10'")
            .AppendLine("     THEN '済'")
            .AppendLine("   ELSE ''")
            .AppendLine("   END AS status")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_seizo_order os")
            .AppendLine("  ON s.oya_order_no = os.order_no")
            .AppendLine("INNER JOIN t_chakkoujun_data cd")
            .AppendLine("  ON s.order_no = cd.order_no")
            .AppendLine("INNER JOIN t_chuban_kowari ck")
            .AppendLine("  ON s.order_no = ck.order_no")
            .AppendLine("WHERE")
            .AppendLine("  cd.seisan_date = @REPLACE0")
            .AppendLine("  AND cd.seisan_cycle = @REPLACE1")
            .AppendLine("  AND EXISTS ( ")
            .AppendLine("       SELECT * ")
            .AppendLine("       FROM m_super_bumon ")
            .AppendLine("      WHERE ko_bumon_code = s.bumon_code")
            .AppendLine("      AND oya_bumon_code = os.bumon_code")
            .AppendLine("       @REPLACE2")
            .AppendLine("  ) ")
            .AppendLine("  @REPLACE3")
            .AppendLine("ORDER BY cd.chakkoujun_no, sort_no")
        End With

        Return query
    End Function


    ''' <summary>
    ''' FS015_01品揃検索用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS015_01SelOrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT s.order_no")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_sales_order_header h")
            .AppendLine("  ON s.sales_order_no = h.sales_order_no")
            .AppendLine("INNER JOIN m_bumon b")
            .AppendLine("  ON s.bumon_code = b.bumon_code")
            .AppendLine("WHERE")
            .AppendLine("  h.shukka_date <= @REPLACE")
            .AppendLine("  AND s.order_status = '10'")
            .AppendLine("  AND b.shinazoroe_type = '1'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS015_01Webオーダー品揃検索用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS015_01SelWebOrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT s.order_no")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN m_bumon b")
            .AppendLine("  ON b.bumon_code = s.bumon_code")
            .AppendLine("INNER JOIN t_picking_list_data pld")
            .AppendLine("  ON pld.order_no = s.order_no")
            .AppendLine("WHERE")
            .AppendLine("  s.sales_order_no = @REPLACE")
            .AppendLine("  AND s.order_status = '10'")
            .AppendLine("  AND b.shinazoroe_type = '2'")
            .AppendLine("  AND s.order_no = s.oya_order_no")
        End With

        Return query
    End Function



    ''' <summary>
    ''' FR020用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR020Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT format(h.shukka_date,'yyyy/MM/dd') as shukka_date")
            .AppendLine("    , h.haisha_no")
            .AppendLine("    , h.delivery_type")
            .AppendLine("    , hk.name")
            .AppendLine("    , h.unsou_kaisha_name")
            .AppendLine("    , h.truck_class")
            .AppendLine("    , h.haisha_info")
            .AppendLine("    , hs.haisha_gyo_no")
            .AppendLine("    , hs.shukkasaki_code")
            .AppendLine("    , hs.shukkasaki_name")
            .AppendLine("    , hs.shukkasaki_todoufuken + hs.shukkasaki_shikuchouson + hs.shukkasaki_address_1 + hs.shukkasaki_address_2 AS shukkasaki_todoufuken")
            .AppendLine("    , format(NULLIF(hs.nounyu_dt,''),'yyyy/MM/dd HH:mm') as nounyu_dt")
            .AppendLine("    , hs.shukkasaki_tel_no")
            .AppendLine("    , sh.sales_order_no")
            .AppendLine("    ,left((")
            .AppendLine("                    SELECT ")
            .AppendLine("                        h2.sales_order_no + '   '")
            .AppendLine("                    FROM")
            .AppendLine("                        dbo.t_sales_order_header h2")
            .AppendLine("                    WHERE")
            .AppendLine("                        h2.sf_order_no = sh.sf_order_no")
            .AppendLine("	          			 And h2.haisha_no = h.haisha_no")
            .AppendLine("                    FOR XML PATH('')")
            .AppendLine("                ), 63) AS sales_order_no_yoko")
            .AppendLine("	, substring((")
            .AppendLine("          Select h2.sales_order_no + '   '")
            .AppendLine("           From dbo.t_sales_order_header h2")
            .AppendLine("           Where h2.sf_order_no = sh.sf_order_no")
            .AppendLine("           And h2.haisha_no = h.haisha_no")
            .AppendLine("           For Xml PATH('')")
            .AppendLine("       ), 64, 144) AS sales_order_no_yoko2")
            .AppendLine("	, substring((")
            .AppendLine("          Select h2.sales_order_no + '   '")
            .AppendLine("           From dbo.t_sales_order_header h2")
            .AppendLine("           Where h2.sf_order_no = sh.sf_order_no")
            .AppendLine("           And h2.haisha_no = h.haisha_no")
            .AppendLine("           For Xml PATH('')")
            .AppendLine("       ), 208, 144) AS sales_order_no_yoko3")
            .AppendLine("   , (")
            .AppendLine("                    SELECT ")
            .AppendLine("                        COUNT(h2.sales_order_no)")
            .AppendLine("                    FROM")
            .AppendLine("                        dbo.t_sales_order_header h2")
            .AppendLine("                    WHERE")
            .AppendLine("                        h2.sf_order_no = sh.sf_order_no")
            .AppendLine("                        And h2.haisha_no = h.haisha_no")
            .AppendLine("                ) As count_so")
            .AppendLine("    , sh.tenpo_name")
            .AppendLine("    , sh.sf_order_no")
            .AppendLine("    , sh.order_subject")
            .AppendLine("    , lc.line_color_name")
            .AppendLine("    , sh.tsumikomi_unit_count")
            .AppendLine("    , sh.tenban_zumen_no")
            .AppendLine("    , sum(tsumikomi_unit_count) OVER (")
            .AppendLine("        PARTITION BY hs.haisha_no")
            .AppendLine("        , hs.haisha_gyo_no")
            .AppendLine("        ) As unit_count_haisha_gyo_sum")
            .AppendLine("	 , (")
            .AppendLine("         Select count(*)")
            .AppendLine("         From t_seizo_order so")
            .AppendLine("         WHERE so.sales_order_no IN (")
            .AppendLine("               SELECT sales_order_no")
            .AppendLine("               FROM t_sales_order_header sh2")
            .AppendLine("               WHERE sh2.sf_order_no = sh.sf_order_no")
            .AppendLine("           )")
            .AppendLine("         And gate_no <> ''")
            .AppendLine("		  And gate_no Not Like 'S%'")
            .AppendLine("         And gate_no Not Like 'F%'")
            .AppendLine("         And gate_no Not Like 'WT%'")
            .AppendLine("      ) AS gate_no_count")
            .AppendLine("     , CASE  ")
            .AppendLine("           WHEN unsou_kaisha_code = '' then '99' ")
            .AppendLine("           Else unsou_kaisha_code  ")
            .AppendLine("       END AS unsou_kaisha_code  ")
            .AppendLine("FROM dbo.t_haisha h")
            .AppendLine("INNER JOIN t_haisha_sub hs")
            .AppendLine("    On hs.haisha_no = h.haisha_no")
            .AppendLine("INNER JOIN dbo.m_haiso_keitai hk")
            .AppendLine("    On hk.code = h.delivery_type")
            .AppendLine("INNER JOIN dbo.t_sales_order_header sh")
            .AppendLine("    On hs.haisha_no = sh.haisha_no")
            .AppendLine("        And hs.haisha_gyo_no = sh.haisha_gyo_no")
            .AppendLine("LEFT OUTER JOIN dbo.m_line_color lc")
            .AppendLine("    On sh.line_color_no = lc.line_color_no")
            .AppendLine("        And sh.line_code = lc.line_code")
            .AppendLine("WHERE h.shukka_date BETWEEN CONVERT(DATETIME, @REPLACE0, 102)")
            .AppendLine("        And CONVERT(DATETIME, @REPLACE1, 102)")

        End With

        Return query
    End Function



    ''' <summary>
    ''' FR016用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR016Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("Select dbo.t_haisha_sub.shukkasaki_name")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_todoufuken + ' ' + dbo.t_haisha_sub.shukkasaki_shikuchouson as shukkasaki_shikuchouson")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_address_1")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_tel_no")
            .AppendLine(",dbo.t_sales_order_meisai.item_name")
            .AppendLine(",dbo.t_sales_order_meisai.order_qty")
            .AppendLine(",dbo.t_sales_order_header.order_subject")
            .AppendLine(",dbo.t_sales_order_header.tenpo_name")
            .AppendLine(",dbo.t_sales_order_header.sf_order_no")
            .AppendLine("FROM dbo.t_haisha")
            .AppendLine("INNER JOIN dbo.t_haisha_sub ON dbo.t_haisha.haisha_no = dbo.t_haisha_sub.haisha_no")
            .AppendLine("INNER JOIN dbo.t_sales_order_header ON dbo.t_haisha.haisha_no = dbo.t_sales_order_header.haisha_no")
            .AppendLine("AND dbo.t_haisha_sub.haisha_gyo_no = dbo.t_sales_order_header.haisha_gyo_no")
            .AppendLine("INNER JOIN dbo.t_sales_order_meisai ON dbo.t_sales_order_header.sales_order_no = dbo.t_sales_order_meisai.sales_order_no")
            .AppendLine("WHERE (dbo.t_sales_order_header.sf_order_no = N'117-W3355')")



        End With

        Return query
    End Function



    ''' <summary>
    ''' FR017用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR017Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("DECLARE @REPLACE NVARCHAR(10) = '5732060141'")
            .AppendLine("")
            .AppendLine("SELECT sh.sf_order_no --注文NO")
            .AppendLine("    ,sh.shukka_date --出荷日")
            .AppendLine("    ,sh.tenpo_name --得意先名 （店舗名に変更）")
            .AppendLine("    ,sh.order_subject --摘要　（物件名に変更）")
            .AppendLine("    ,sh.sales_order_no --注文NO")
            .AppendLine("    ,Format(sm.sales_order_gyo,'000')as sales_order_gyo --行NO")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN so.order_status = '40'")
            .AppendLine("            THEN '完了'")
            .AppendLine("        ELSE ''")
            .AppendLine("        END AS joukyou --状況")
            .AppendLine("    ,so.order_qty --数量")
            .AppendLine("    ,so.item_no --コード（品目コードに変更）")
            .AppendLine("    ,so.item_name --商品名（品名に変更）")
            .AppendLine("    ,so.sunpou_shiyou --仕様")
            .AppendLine("    ,so.ek_no --規格外（EKNoに変更）")
            .AppendLine("    ,sm.comment_1 + sm.comment_2 as comment_add -- 明細2行目+3行目※値がなければ空欄")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN sm.h_sunpou = 0")
            .AppendLine("            THEN ''")
            .AppendLine("        ELSE convert(NVARCHAR(8), sm.h_sunpou) + 'X' + convert(NVARCHAR(8), sm.w_sunpou)")
            .AppendLine("        END AS sunpou --明細3行目※値がなければ空欄")
            .AppendLine("    ,isnull((")
            .AppendLine("            SELECT max(gate_no)")
            .AppendLine("            FROM t_seizo_order so2")
            .AppendLine("            WHERE so2.order_no = so.order_no")
            .AppendLine("                AND gate_no <> ''")
            .AppendLine("            ), sh.cargo_no) AS okiba_no --グル－プ番号（またはゲート番号）")
            .AppendLine("    ,CASE ")
            .AppendLine("      WHEN (")
            .AppendLine("       SELECT max(gate_no)")
            .AppendLine("       FROM t_seizo_order so2")
            .AppendLine("       WHERE so2.order_no = so.order_no")
            .AppendLine("        AND gate_no <> ''")
            .AppendLine("       ) IS NULL")
            .AppendLine("      THEN 'グループNo'")
            .AppendLine("     ELSE 'ゲートNo'")
            .AppendLine("     END AS okiba_title")
            .AppendLine("FROM t_sales_order_header sh")
            .AppendLine("INNER JOIN t_sales_order_meisai sm")
            .AppendLine("    ON sh.sales_order_no = sm.sales_order_no")
            .AppendLine("INNER JOIN t_seizo_order so")
            .AppendLine("    ON so.sales_order_no = sm.sales_order_no")
            .AppendLine("        AND so.sales_order_gyo = sm.sales_order_gyo")
            .AppendLine("WHERE EXISTS (")
            .AppendLine("        SELECT sales_order_no")
            .AppendLine("        FROM t_sales_order_header sh2")
            .AppendLine("        WHERE sh2.sf_order_no = sh.sf_order_no")
            .AppendLine("            AND sh2.shukka_date = sh.shukka_date")
            .AppendLine("            AND sh2.sales_order_no IN (")
            .AppendLine("                SELECT sales_order_no")
            .AppendLine("                FROM t_seizo_order so3")
            .AppendLine("                WHERE so3.order_no = @REPLACE")
            .AppendLine("                )")
            .AppendLine("        )")
            .AppendLine("    AND so.bumon_code IN (")
            .AppendLine("        SELECT bumon_code")
            .AppendLine("        FROM m_bumon")
            .AppendLine("        WHERE panel_group_list_flag = 1")
            .AppendLine("        )")


        End With

        Return query
    End Function




    ''' <summary>
    ''' FR018用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR018Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            '.AppendLine("DECLARE @REPLACE NVARCHAR(6) = '572745'")
            '.AppendLine("DECLARE @REPLACE NVARCHAR(6) = '575602'")
            .AppendLine("")
            .AppendLine("SELECT left(hs.shukkasaki_yubin_no,3) + '-' + right(hs.shukkasaki_yubin_no,4) as shukkasaki_yubin_no --郵便番号")
            .AppendLine("    ,hs.shukkasaki_todoufuken　 --出荷先都道府県")
            .AppendLine("    ,hs.shukkasaki_shikuchouson --出荷先市区町村")
            .AppendLine("    ,hs.shukkasaki_address_1 --出荷先住所1")
            .AppendLine("    ,hs.shukkasaki_address_2　 --出荷先住所2")
            .AppendLine("    ,h.haisha_no --配車No")
            .AppendLine("    ,getdate() as print_date--印刷日時")
            .AppendLine("    ,sh.sales_order_no --伝票番号")
            .AppendLine("    ,hs.shukkasaki_name --出荷先名、およびMEMO欄上段")
            .AppendLine("    ,sh.tenpo_name --")
            .AppendLine("    ,sh.tenpo_code --得意先番号（店舗番号に変更)")
            .AppendLine("    ,sh.sf_order_no --貴注文番号")
            .AppendLine("    --,sh.sales_order_no --受注番号")
            .AppendLine("    --取引区分はなしでいいです。項目ごと削除してください。")
            .AppendLine("    ,h.shukka_date 　 --出荷倉庫はなしでいいです。項目ごと削除してください。")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN sm.order_item_code <> ''")
            .AppendLine("            THEN sm.order_item_code")
            .AppendLine("        ELSE sm.item_no")
            .AppendLine("        END AS item_code_item_no --商品コード （品番に変更、枠を15文字収まる程度に拡張）")
            .AppendLine("    ,sm.item_name --商品名 （枠拡張）")
            .AppendLine("    ,sm.sunpou_shiyou --商品名")
            .AppendLine("    ,CASE ")
            .AppendLine("        WHEN sm.h_sunpou = 0")
            .AppendLine("            THEN ''")
            .AppendLine("        ELSE convert(NVARCHAR(8), sm.h_sunpou) + 'X' + convert(NVARCHAR(8), sm.w_sunpou)")
            .AppendLine("        END AS sunpou")
            .AppendLine("    --上代単価、上代金額は削除")
            .AppendLine("    ,sm.order_qty --数量")
            .AppendLine("    ,'' AS tekiyou --摘要　場合によって 直送 と記載する。条件は調査中")
            .AppendLine("    ,comment_1 + comment_2 AS tsuiki --追記　（商品名下段）")
            .AppendLine("    ,sh.sales_tantou_name --担当者名")
            .AppendLine("FROM t_sales_order_header sh")
            .AppendLine("INNER JOIN t_sales_order_meisai sm")
            .AppendLine("    ON sh.sales_order_no = sm.sales_order_no")
            .AppendLine("INNER JOIN t_haisha_sub hs")
            .AppendLine("    ON sh.haisha_no = hs.haisha_no")
            .AppendLine("        AND sh.haisha_gyo_no = hs.haisha_gyo_no")
            .AppendLine("INNER JOIN t_haisha h")
            .AppendLine("    ON hs.haisha_no = h.haisha_no")
            .AppendLine("WHERE (h.shukka_date BETWEEN CONVERT(DATETIME, @REPLACE0, 102) AND CONVERT(DATETIME, @REPLACE1, 102))")
            .AppendLine("ORDER BY h.shukka_date,sh.sales_order_no")
            '.AppendLine("WHERE sh.sales_order_no = @REPLACE")


        End With

        Return query
    End Function

    ''' <summary>
    ''' FR019用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR019Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT h.shukka_date")
            .AppendLine("    , sh.sales_order_no")
            .AppendLine("    , sh.tenpo_name")
            .AppendLine("    , sh.order_subject")
            .AppendLine("    , hs.shukkasaki_name")
            .AppendLine("    , hs.haisha_no")
            .AppendLine("    , sm.sales_order_gyo")
            .AppendLine("    , sm.item_no")
            .AppendLine("    , sm.item_name")
            .AppendLine("    , sm.sunpou_shiyou")
            .AppendLine("    , sm.order_qty")
            .AppendLine("    , s.gate_no")
            .AppendLine("    , sh.tenban_zumen_no")
            .AppendLine("    , left(sm.comment_1 + sm.comment_2, 30) AS comment")
            .AppendLine("FROM t_haisha h")
            .AppendLine("INNER JOIN t_haisha_sub hs")
            .AppendLine("    ON h.haisha_no = hs.haisha_no")
            .AppendLine("INNER JOIN t_sales_order_header sh")
            .AppendLine("    ON h.haisha_no = sh.haisha_no")
            .AppendLine("        AND hs.haisha_gyo_no = sh.haisha_gyo_no")
            .AppendLine("INNER JOIN t_sales_order_meisai sm")
            .AppendLine("    ON sh.sales_order_no = sm.sales_order_no")
            .AppendLine("INNER JOIN t_seizo_order s")
            .AppendLine("    ON sm.sales_order_no = s.sales_order_no")
            .AppendLine("        AND sm.sales_order_gyo = s.sales_order_gyo")
            .AppendLine("INNER JOIN m_item i")
            .AppendLine("    ON sm.item_no = i.item_no")
            .AppendLine("WHERE i.bumon_code IN (")
            .AppendLine("        '0031'")
            .AppendLine("        , '0036'")
            .AppendLine("        , '0035'")
            .AppendLine("        , '0635'")
            .AppendLine("        , '0131'")
            .AppendLine("        , '0132'")
            .AppendLine("        , '0133'")
            .AppendLine("        , '0134'")
            .AppendLine("        , '0135'")
            .AppendLine("        , '0136'")
            .AppendLine("        , '0137'")
            .AppendLine("        )")
            .AppendLine("    AND (")
            .AppendLine("        h.shukka_date BETWEEN CONVERT(DATETIME, @REPLACE0, 102)")
            .AppendLine("            AND CONVERT(DATETIME, @REPLACE1, 102)")
            .AppendLine("        )")
            .AppendLine("    AND s.oya_order_no = s.order_no")
            .AppendLine("ORDER BY sh.sales_order_no")
            .AppendLine("    , sm.sales_order_gyo")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FR020sub用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR020subQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT DISTINCT h.haisha_no,")
            .AppendLine("h.haisha_gyo_no,")
            .AppendLine("h.sf_order_no")
            .AppendLine(", (")
            .AppendLine("       SELECT ss.gate_no + ' '")
            .AppendLine("       FROM (")
            .AppendLine("           SELECT gate_no")
            .AppendLine("           FROM t_seizo_order s")
            .AppendLine("           INNER JOIN t_sales_order_header h2")
            .AppendLine("           ON s.sales_order_no = h2.sales_order_no")
            .AppendLine("           WHERE h2.sf_order_no = h.sf_order_no")
            .AppendLine("               AND h2.haisha_no = h.haisha_no")
            .AppendLine("               And [gate_no] <> ''")
            .AppendLine("               AND [gate_no] NOT LIKE 'S%'")
            .AppendLine("               AND [gate_no] NOT LIKE 'F%'")
            .AppendLine("               AND [gate_no] NOT LIKE 'WT%'")
            .AppendLine("           ) ss")
            .AppendLine("       GROUP BY ss.gate_no")
            .AppendLine("       For XML PATH('')")
            .AppendLine(") AS gate_no")
            .AppendLine("FROM　t_sales_order_header h")
            .AppendLine("INNER JOIN t_haisha hs")
            .AppendLine("On hs.haisha_no = h.haisha_no")
            .AppendLine("INNER JOIN t_seizo_order s")
            .AppendLine("On s.sales_order_no = h.sales_order_no")
            .AppendLine("WHERE hs.shukka_date BETWEEN CONVERT(DATETIME, @REPLACE0, 102)")
            .AppendLine("And CONVERT(DATETIME, @REPLACE1, 102)")
            .AppendLine("And s.gate_no <> ''")

        End With

        Return query
    End Function



    ''' <summary>
    ''' FR021用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR021Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT format(dbo.t_haisha.shukka_date,'yy/MM/dd') as shukka_date ,")
            .AppendLine("dbo.t_haisha.haisha_no, ")
            .AppendLine("dbo.m_haiso_keitai.name, ")
            .AppendLine("dbo.t_sales_order_header.sales_order_no, ")
            .AppendLine("dbo.t_sales_order_header.tenpo_name, ")
            .AppendLine("dbo.t_sales_order_header.order_subject, ")
            .AppendLine("dbo.t_sales_order_meisai.item_no, ")
            .AppendLine("dbo.t_sales_order_meisai.item_name, ")
            .AppendLine("dbo.t_sales_order_meisai.order_qty")
            .AppendLine("FROM dbo.m_haiso_keitai INNER JOIN")
            .AppendLine("dbo.t_haisha ")
            .AppendLine("ON dbo.m_haiso_keitai.code = dbo.t_haisha.delivery_type LEFT OUTER JOIN")
            .AppendLine("dbo.t_haisha_sub LEFT OUTER JOIN")
            .AppendLine("dbo.t_sales_order_meisai RIGHT OUTER JOIN dbo.t_sales_order_header ")
            .AppendLine("ON dbo.t_sales_order_meisai.sales_order_no = dbo.t_sales_order_header.sales_order_no ")
            .AppendLine("ON dbo.t_haisha_sub.haisha_no = dbo.t_sales_order_header.haisha_no ")
            .AppendLine("AND dbo.t_haisha_sub.haisha_gyo_no = dbo.t_sales_order_header.haisha_gyo_no ")
            .AppendLine("ON dbo.t_haisha.haisha_no = dbo.t_haisha_sub.haisha_no")
            .AppendLine("WHERE dbo.t_haisha.haisha_no = '59MK'")


        End With

        Return query
    End Function


    ''' <summary>
    ''' FR022用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR022Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT dbo.t_sales_order_header.sales_order_no")
            .AppendLine(",dbo.t_sales_order_meisai.sales_order_gyo")
            .AppendLine(",dbo.t_sales_order_header.tenpo_name")
            .AppendLine(",dbo.t_sales_order_header.order_subject")
            .AppendLine(",dbo.t_sales_order_meisai.item_no")
            .AppendLine(",dbo.t_sales_order_meisai.item_name")
            .AppendLine(",dbo.t_sales_order_meisai.order_qty")
            .AppendLine(",dbo.t_haisha.haisha_no")
            .AppendLine(",format(dbo.t_haisha.shukka_date, 'yy/MM/dd') AS shukka_date")
            .AppendLine("FROM dbo.m_haiso_keitai")
            .AppendLine("INNER JOIN dbo.t_haisha ON dbo.m_haiso_keitai.code = dbo.t_haisha.delivery_type")
            .AppendLine("LEFT OUTER JOIN dbo.t_haisha_sub")
            .AppendLine("LEFT OUTER JOIN dbo.t_sales_order_meisai")
            .AppendLine("RIGHT OUTER JOIN dbo.t_sales_order_header ")
            .AppendLine("ON dbo.t_sales_order_meisai.sales_order_no = dbo.t_sales_order_header.sales_order_no ")
            .AppendLine("ON dbo.t_haisha_sub.haisha_no = dbo.t_sales_order_header.haisha_no")
            .AppendLine("AND dbo.t_haisha_sub.haisha_gyo_no = dbo.t_sales_order_header.haisha_gyo_no ")
            .AppendLine("ON dbo.t_haisha.haisha_no = dbo.t_haisha_sub.haisha_no ")
            .AppendLine("WHERE (dbo.t_haisha.haisha_no = '59MK')")



        End With

        Return query
    End Function



    ''' <summary>
    ''' FR023用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR023Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT dbo.t_sales_order_header.sales_order_no")
            .AppendLine(",dbo.t_sales_order_meisai.sales_order_gyo")
            .AppendLine(",dbo.t_sales_order_header.tenpo_name")
            .AppendLine(",dbo.t_sales_order_header.order_subject")
            .AppendLine(",dbo.t_sales_order_meisai.item_no")
            .AppendLine(",dbo.t_sales_order_meisai.item_name")
            .AppendLine(",dbo.t_sales_order_meisai.order_qty")
            .AppendLine(",format(dbo.t_haisha.shukka_date, 'yy/MM/dd') AS shukka_date")
            .AppendLine(",dbo.t_sales_order_meisai.ek_no")
            .AppendLine(",m_haiso_keitai_1.name")
            .AppendLine(",dbo.m_line_color.line_color_name")
            .AppendLine("FROM dbo.t_sales_order_header")
            .AppendLine("LEFT OUTER JOIN dbo.m_line_color")
            .AppendLine("INNER JOIN dbo.t_sales_order_meisai ")
            .AppendLine("ON dbo.m_line_color.line_code = dbo.t_sales_order_meisai.line_code")
            .AppendLine("AND dbo.m_line_color.line_color_no = dbo.t_sales_order_meisai.line_color_no ")
            .AppendLine("ON dbo.t_sales_order_header.sales_order_no = dbo.t_sales_order_meisai.sales_order_no ")
            .AppendLine("RIGHT OUTER JOIN dbo.t_haisha_sub ")
            .AppendLine("ON dbo.t_sales_order_header.haisha_no = dbo.t_haisha_sub.haisha_no")
            .AppendLine("AND dbo.t_sales_order_header.haisha_gyo_no = dbo.t_haisha_sub.haisha_gyo_no ")
            .AppendLine("RIGHT OUTER JOIN dbo.m_haiso_keitai")
            .AppendLine("INNER JOIN dbo.t_haisha ")
            .AppendLine("ON dbo.m_haiso_keitai.code = dbo.t_haisha.delivery_type")
            .AppendLine("INNER JOIN dbo.m_haiso_keitai AS m_haiso_keitai_1 ")
            .AppendLine("ON dbo.m_haiso_keitai.code = m_haiso_keitai_1.code ")
            .AppendLine("ON dbo.t_haisha_sub.haisha_no = dbo.t_haisha.haisha_no ")
            .AppendLine("WHERE (dbo.t_haisha.haisha_no = '59MK')")



        End With

        Return query
    End Function


    ''' <summary>
    ''' FR024用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR024Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT distinct format(dbo.t_haisha.shukka_date, 'yyyy/MM/dd') AS shukka_date")
            .AppendLine(",dbo.t_haisha.unsou_kaisha_name")
            .AppendLine(",dbo.t_haisha.haisha_no")
            .AppendLine(",dbo.m_haiso_keitai.name")
            .AppendLine(",dbo.t_haisha.truck_class")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_todoufuken + dbo.t_haisha_sub.shukkasaki_shikuchouson + dbo.t_haisha_sub.shukkasaki_address_1 AS shukkasaki_address_1")
            .AppendLine(",case when dbo.t_haisha_sub.shukkasaki_address_2 = '' ")
            .AppendLine("then dbo.t_haisha_sub.shukkasaki_tel_no ")
            .AppendLine("else case when dbo.t_haisha_sub.shukkasaki_tel_no = '' ")
            .AppendLine("then dbo.t_haisha_sub.shukkasaki_address_2")
            .AppendLine("else dbo.t_haisha_sub.shukkasaki_address_2 + '/' + dbo.t_haisha_sub.shukkasaki_tel_no end")
            .AppendLine("end AS shukkasaki_address_2 ")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_name")
            .AppendLine(",dbo.t_haisha_sub.shukka_info")
            .AppendLine(",Format(dbo.t_haisha_sub.nounyu_dt, 'M/d') AS nounyu_dt")
            .AppendLine(",Format(dbo.t_haisha_sub.nounyu_dt, 'H:mm') AS nounyu_dt2")
            .AppendLine(",dbo.t_haisha.haisha_info")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_tel_no")
            .AppendLine(",dbo.t_haisha_sub.haisha_gyo_no")
            .AppendLine(",dbo.t_sales_order_header.order_subject")
            .AppendLine(",replace(replace(dbo.t_sales_order_header.tenpo_name,'TJM',''),'ﾃﾞｻﾞｲﾝ','') as tenpo_name")
            .AppendLine(",dbo.t_sales_order_header.sf_order_no")
            .AppendLine(",dbo.t_haisha.shukka_info AS shukka_info2")
            .AppendLine("FROM dbo.t_haisha_sub")
            .AppendLine("LEFT OUTER JOIN dbo.t_sales_order_header ON dbo.t_haisha_sub.haisha_no = dbo.t_sales_order_header.haisha_no")
            .AppendLine("AND dbo.t_haisha_sub.haisha_gyo_no = dbo.t_sales_order_header.haisha_gyo_no")
            .AppendLine("RIGHT OUTER JOIN dbo.t_haisha")
            .AppendLine("LEFT OUTER JOIN dbo.m_haiso_keitai ON dbo.t_haisha.delivery_type = dbo.m_haiso_keitai.code ")
            .AppendLine("ON dbo.t_haisha_sub.haisha_no = dbo.t_haisha.haisha_no ")
            .AppendLine("WHERE (dbo.t_haisha.shukka_date BETWEEN CONVERT(DATETIME, @REPLACE0, 102) AND CONVERT(DATETIME, @REPLACE1, 102))")
            .AppendLine("ORDER BY shukka_date,t_haisha.unsou_kaisha_name,haisha_no")

        End With

        Return query
    End Function


    ''' <summary>
    ''' FR025用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR025Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT *")
            .AppendLine("FROM (")
            .AppendLine("	SELECT h.haisha_no")
            .AppendLine("		, row_number() OVER (")
            .AppendLine("			PARTITION BY h.haisha_no ORDER BY h.haisha_no DESC")
            .AppendLine("			) num")
            .AppendLine("		, hs.haisha_gyo_no")
            .AppendLine("		, sh.order_subject")
            .AppendLine("		, hs.shukkasaki_name")
            .AppendLine("		, h.shukka_date")
            .AppendLine("		, (")
            .AppendLine("			SELECT DISTINCT SUBSTRING(sh.sf_order_no, 5, 6) + '      '")
            .AppendLine("			FROM dbo.t_sales_order_header sh")
            .AppendLine("			WHERE h.haisha_no = sh.haisha_no")
            .AppendLine("			FOR XML PATH('')")
            .AppendLine("			) AS sf_order_no")
            .AppendLine("	FROM dbo.t_haisha h")
            .AppendLine("	INNER JOIN dbo.t_haisha_sub hs")
            .AppendLine("		ON h.haisha_no = hs.haisha_no")
            .AppendLine("	INNER JOIN dbo.t_sales_order_header sh")
            .AppendLine("		ON h.haisha_no = sh.haisha_no")
            .AppendLine("	WHERE h.shukka_date =  CONVERT(DATETIME, @REPLACE0, 102)")
            .AppendLine("		AND (")
            .AppendLine("			hs.shukkasaki_name LIKE '%ｾﾝｺ%'")
            .AppendLine("			OR hs.shukkasaki_name LIKE '%センコ%'")
            .AppendLine("			OR hs.shukkasaki_name LIKE '%翔和%'")
            .AppendLine("			OR hs.shukkasaki_name LIKE '%ｴｺﾈｸﾄ%'")
            .AppendLine("			) AND　not(hs.shukkasaki_name LIKE '%阪神ｾﾝｺ%'")
            .AppendLine("			OR hs.shukkasaki_name LIKE '%阪神センコ%'")
            .AppendLine("			OR (hs.shukkasaki_name LIKE '%ｾﾝｺ%' 　and hs.shukkasaki_name LIKE '%岡山%')")
            .AppendLine("			OR (hs.shukkasaki_name LIKE '%センコ%' 　and hs.shukkasaki_name LIKE '%岡山%')")
            .AppendLine("			OR (hs.shukkasaki_name LIKE '%ｾﾝｺ%' 　and hs.shukkasaki_name LIKE '%西大寺%')")
            .AppendLine("			OR (hs.shukkasaki_name LIKE '%センコ%' 　and hs.shukkasaki_name LIKE '%西大寺%'))")
            .AppendLine("	GROUP BY h.haisha_no")
            .AppendLine("		, hs.haisha_gyo_no")
            .AppendLine("		, sh.order_subject")
            .AppendLine("		, hs.shukkasaki_name")
            .AppendLine("		, h.shukka_date")
            .AppendLine("	")
            .AppendLine("	UNION ALL")
            .AppendLine("	")
            .AppendLine("	SELECT h.haisha_no")
            .AppendLine("		, row_number() OVER (")
            .AppendLine("			PARTITION BY h.haisha_no ORDER BY h.haisha_no DESC")
            .AppendLine("			) num")
            .AppendLine("		, hs.haisha_gyo_no")
            .AppendLine("		, sh.order_subject")
            .AppendLine("		, hs.shukkasaki_name")
            .AppendLine("		, h.shukka_date")
            .AppendLine("		, (")
            .AppendLine("			SELECT DISTINCT SUBSTRING(sh.sf_order_no, 5, 6) + '      '")
            .AppendLine("			FROM dbo.t_sales_order_header sh")
            .AppendLine("			WHERE h.haisha_no = sh.haisha_no")
            .AppendLine("			FOR XML PATH('')")
            .AppendLine("			) AS sf_order_no")
            .AppendLine("	FROM dbo.t_haisha h")
            .AppendLine("	INNER JOIN dbo.t_haisha_sub hs")
            .AppendLine("		ON h.haisha_no = hs.haisha_no")
            .AppendLine("	INNER JOIN dbo.t_sales_order_header sh")
            .AppendLine("		ON h.haisha_no = sh.haisha_no")
            .AppendLine("	WHERE h.shukka_date = CONVERT(DATETIME,  @REPLACE1, 102)")
            .AppendLine("		AND (")
            .AppendLine("			hs.shukkasaki_name LIKE '%阪神ｾﾝｺ%'")
            .AppendLine("			OR hs.shukkasaki_name LIKE '%阪神センコ%'")
            .AppendLine("			OR (hs.shukkasaki_name LIKE '%ｾﾝｺ%' 　and hs.shukkasaki_name LIKE '%岡山%')")
            .AppendLine("			OR (hs.shukkasaki_name LIKE '%センコ%' 　and hs.shukkasaki_name LIKE '%岡山%')")
            .AppendLine("			OR (hs.shukkasaki_name LIKE '%ｾﾝｺ%' 　and hs.shukkasaki_name LIKE '%西大寺%')")
            .AppendLine("			OR (hs.shukkasaki_name LIKE '%センコ%' 　and hs.shukkasaki_name LIKE '%西大寺%')")
            .AppendLine("			)")
            .AppendLine("	GROUP BY h.haisha_no")
            .AppendLine("		, hs.haisha_gyo_no")
            .AppendLine("		, sh.order_subject")
            .AppendLine("		, hs.shukkasaki_name")
            .AppendLine("		, h.shukka_date")
            .AppendLine("	) AS T")
            .AppendLine("WHERE num = 1")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR026用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR026Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT *")
            .AppendLine("FROM (")
            .AppendLine("	SELECT h.haisha_no")
            .AppendLine("		, row_number() OVER (")
            .AppendLine("			PARTITION BY h.haisha_no ORDER BY h.haisha_no DESC")
            .AppendLine("			) num")
            .AppendLine("		, hs.haisha_gyo_no")
            .AppendLine("		, sh.order_subject")
            .AppendLine("		, hs.shukkasaki_name")
            .AppendLine("		, h.shukka_date")
            .AppendLine("		, (")
            .AppendLine("			SELECT DISTINCT SUBSTRING(dbo.t_sales_order_header.sf_order_no, 5, 6) + '      '")
            .AppendLine("			FROM dbo.t_sales_order_header")
            .AppendLine("			WHERE h.haisha_no = dbo.t_sales_order_header.haisha_no")
            .AppendLine("			FOR XML PATH('')")
            .AppendLine("			) AS sf_order_no")
            .AppendLine("	FROM dbo.t_haisha h")
            .AppendLine("	INNER JOIN dbo.t_haisha_sub hs")
            .AppendLine("		ON h.haisha_no = hs.haisha_no")
            .AppendLine("	INNER JOIN dbo.t_sales_order_header sh")
            .AppendLine("		ON h.haisha_no = sh.haisha_no")
            .AppendLine("	WHERE h.shukka_date =CONVERT(DATETIME, @REPLACE0, 102)")
            .AppendLine("		AND (")
            .AppendLine("			NOT hs.shukkasaki_name LIKE '%ｾﾝｺ%'")
            .AppendLine("			AND NOT hs.shukkasaki_name LIKE '%センコ%'")
            .AppendLine("			AND NOT hs.shukkasaki_name LIKE '%翔和%'")
            .AppendLine("			AND NOT hs.shukkasaki_name LIKE '%ｴｺﾈｸﾄ%'")
            .AppendLine("			)")
            .AppendLine("   AND EXISTS (")
            .AppendLine("               SELECT *")
            .AppendLine("               FROM t_haisou_irai hi")
            .AppendLine("               INNER Join t_haisou_irai_sub his")
            .AppendLine("               On hi.tenpo_code = his.tenpo_code")
            .AppendLine("               And hi.irai_no = his.irai_no")
            .AppendLine("               WHERE his.sales_order_no = sh.sales_order_no")
            .AppendLine("               AND hi.tenpo_code <> '132'")
            .AppendLine("   )")
            .AppendLine("	GROUP BY h.haisha_no")
            .AppendLine("		, hs.haisha_gyo_no")
            .AppendLine("		, sh.order_subject")
            .AppendLine("		, hs.shukkasaki_name")
            .AppendLine("		, h.shukka_date")
            .AppendLine("	) AS T")
            .AppendLine("WHERE num = 1")

        End With

        Return query
    End Function


    ''' <summary>
    ''' FL007用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL007Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("Select distinct dbo.t_haisha.haisha_no")
            .AppendLine(",format(dbo.t_haisha.shukka_date,'yy/MM/dd') AS shukka_date")
            .AppendLine(",dbo.m_haiso_keitai.name")
            .AppendLine(",dbo.t_haisha.unsou_kaisha_name")
            .AppendLine(",dbo.t_haisha.truck_class")
            .AppendLine(",FORMAT(dbo.t_haisha_sub.haisha_gyo_no, '00') AS haisha_gyo_no")
            .AppendLine(",Format(dbo.t_haisha_sub.nounyu_dt, 'M/d') AS nounyu_dt")
            .AppendLine(",Format(dbo.t_haisha_sub.nounyu_dt, 'H:mm') AS nounyu_dt2")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_name")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_todoufuken+' '+dbo.t_haisha_sub.shukkasaki_shikuchouson AS shukkasaki_shikuchouson")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_address_1")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_address_2")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_tel_no")
            .AppendLine(",dbo.t_haisha_sub.shukka_info")
            .AppendLine("FROM dbo.m_haiso_keitai")
            .AppendLine("INNER JOIN dbo.t_haisha ON dbo.m_haiso_keitai.code = dbo.t_haisha.delivery_type")
            .AppendLine("LEFT OUTER JOIN dbo.t_haisha_sub")
            .AppendLine("LEFT OUTER JOIN dbo.t_sales_order_meisai")
            .AppendLine("RIGHT OUTER JOIN dbo.t_sales_order_header ")
            .AppendLine("ON dbo.t_sales_order_meisai.sales_order_no = dbo.t_sales_order_header.sales_order_no ")
            .AppendLine("ON dbo.t_haisha_sub.haisha_no = dbo.t_sales_order_header.haisha_no")
            .AppendLine("AND dbo.t_haisha_sub.haisha_gyo_no = dbo.t_sales_order_header.haisha_gyo_no LEFT OUTER JOIN dbo.m_line_color ")
            .AppendLine("ON dbo.t_sales_order_meisai.line_color_no = dbo.m_line_color.line_color_no")
            .AppendLine("AND dbo.t_sales_order_meisai.line_code = dbo.m_line_color.line_code ")
            .AppendLine("ON dbo.t_haisha.haisha_no = dbo.t_haisha_sub.haisha_no ")
            .AppendLine("WHERE --(dbo.t_sales_order_meisai.sales_order_gyo = '1')")
            .AppendLine(" (dbo.t_sales_order_header.shukka_date = '2021-05-25 00:00:00.000')")
            '.AppendLine("AND dbo.t_haisha.haisha_no = '26MG'")
            .AppendLine("AND dbo.t_haisha.haisha_no = '27MG'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FL008用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL008Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT item_no")
            .AppendLine(",item_name")
            .AppendLine(",sunpou_shiyou")
            .AppendLine(",storage_no")
            .AppendLine(",shelf_no")
            .AppendLine(",item_name as item_no_cd")
            .AppendLine("FROM dbo.m_item")
            .AppendLine("WHERE (item_no = N'236575')")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FL009用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL009Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT dbo.t_haisha_sub.shukkasaki_tel_no")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_todoufuken + ' ' + dbo.t_haisha_sub.shukkasaki_shikuchouson AS shukkasaki_shikuchouson")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_address_1")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_address_2")
            .AppendLine(",dbo.t_sales_order_header.sales_order_no")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_name")
            .AppendLine(",dbo.t_haisha_sub.shukka_info")
            .AppendLine("FROM dbo.t_haisha")
            .AppendLine("INNER JOIN dbo.t_haisha_sub ON dbo.t_haisha.haisha_no = dbo.t_haisha_sub.haisha_no")
            .AppendLine("INNER JOIN dbo.t_sales_order_header ON dbo.t_haisha.haisha_no = dbo.t_sales_order_header.haisha_no")
            .AppendLine("WHERE (dbo.t_haisha.delivery_type = N'2')")
            .AppendLine("AND (dbo.t_haisha.unsou_kaisha_code = N'15')")
            .AppendLine("AND (dbo.t_haisha.shukka_date = CONVERT(DATETIME, '2021-03-12 00:00:00', 102))")
            .AppendLine(" AND (dbo.t_sales_order_header.sales_order_no = N'574739')")


        End With

        Return query
    End Function



    ''' <summary>
    ''' FL010用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL010Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT dbo.t_haisha_sub.shukkasaki_tel_no")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_todoufuken + ' ' + dbo.t_haisha_sub.shukkasaki_shikuchouson AS shukkasaki_shikuchouson")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_address_1")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_address_2")
            .AppendLine(",dbo.t_sales_order_header.sales_order_no")
            .AppendLine(",dbo.t_haisha_sub.shukkasaki_name")
            .AppendLine("FROM dbo.t_haisha")
            .AppendLine("INNER JOIN dbo.t_haisha_sub ON dbo.t_haisha.haisha_no = dbo.t_haisha_sub.haisha_no")
            .AppendLine("INNER JOIN dbo.t_sales_order_header ON dbo.t_haisha.haisha_no = dbo.t_sales_order_header.haisha_no")
            .AppendLine("WHERE (dbo.t_haisha.delivery_type = N'2')")
            .AppendLine("AND (dbo.t_haisha.unsou_kaisha_code = N'18')")
            .AppendLine("AND (dbo.t_haisha.shukka_date = CONVERT(DATETIME, '2021-03-17 00:00:00', 102))")


        End With

        Return query
    End Function



    ''' <summary>
    ''' FL011用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL011Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT dbo.t_seizo_order.order_no")
            .AppendLine(",dbo.m_bumon.bumon_name")
            .AppendLine(",dbo.t_sales_order_header.tenpo_name")
            .AppendLine(",dbo.t_sales_order_header.order_subject")
            .AppendLine(",dbo.t_sales_order_header.sf_order_no")
            .AppendLine(",dbo.t_seizo_order.item_no AS item_no1")
            .AppendLine(",dbo.t_seizo_order.item_name AS item_name1")
            .AppendLine(",dbo.m_line_color.line_color_name")
            .AppendLine(",dbo.t_seizo_order.tani")
            .AppendLine(",dbo.t_seizo_order.order_qty")
            .AppendLine(",dbo.t_sales_order_header.line_code")
            .AppendLine(",right(dbo.t_seizo_order.seizo_week,3) AS seizo_week")
            .AppendLine(",'EK-' + dbo.t_sales_order_meisai.ek_no AS ek_no")
            .AppendLine(",dbo.t_sales_order_meisai.comment_1")
            .AppendLine(",dbo.t_sales_order_meisai.comment_2")
            .AppendLine(",dbo.t_sales_order_meisai.item_no AS item_no2")
            .AppendLine(",dbo.t_sales_order_meisai.item_name AS item_name2")
            .AppendLine(",LEFT(dbo.t_seizo_order.order_no, 6) + '-' + RIGHT(dbo.t_seizo_order.order_no, 4) AS order_no6and4")
            .AppendLine(",format(dbo.t_sales_order_header.shukka_date,'yy/MM/dd') AS shukka_date")
            .AppendLine(",dbo.t_seizo_order.sunpou_shiyou as sunpou_shiyou1")
            .AppendLine(",dbo.t_sales_order_meisai.sunpou_shiyou AS sunpou_shiyou2")
            .AppendLine("FROM dbo.t_seizo_order")
            .AppendLine("INNER JOIN dbo.t_sales_order_header ON dbo.t_seizo_order.sales_order_no = dbo.t_sales_order_header.sales_order_no")
            .AppendLine("INNER JOIN dbo.t_sales_order_meisai ON dbo.t_seizo_order.sales_order_gyo = dbo.t_sales_order_meisai.sales_order_gyo")
            .AppendLine("AND dbo.t_seizo_order.sales_order_no = dbo.t_sales_order_meisai.sales_order_no")
            .AppendLine("INNER JOIN dbo.m_bumon ON dbo.t_seizo_order.bumon_code = dbo.m_bumon.bumon_code")
            .AppendLine("INNER JOIN dbo.m_line_color ON dbo.t_sales_order_header.line_code = dbo.m_line_color.line_code")
            .AppendLine("WHERE (dbo.t_seizo_order.order_no = N'5807410180')")
            .AppendLine("AND (dbo.t_sales_order_meisai.item_no = N'590402')")
            .AppendLine("AND (dbo.m_line_color.line_color_no = '02')")





        End With

        Return query
    End Function



    ''' <summary>
    ''' FL012用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL012Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT dbo.t_seizo_order.order_no")
            .AppendLine(",dbo.m_bumon.bumon_name")
            .AppendLine(",dbo.t_seizo_order.item_no AS item_no1")
            .AppendLine(",dbo.t_seizo_order.item_name AS item_name1")
            .AppendLine(",dbo.t_seizo_order.sunpou_shiyou AS sunpou_shiyou1")
            .AppendLine(",dbo.m_line_color.line_color_name")
            .AppendLine(",dbo.t_seizo_order.tani")
            .AppendLine(",dbo.t_seizo_order.order_qty")
            .AppendLine(",LEFT(dbo.t_seizo_order.oya_order_no, 6) + '-' + RIGHT(dbo.t_seizo_order.oya_order_no, 4) AS oya_order_no")
            .AppendLine(",dbo.t_sales_order_header.tenpo_name")
            .AppendLine(",dbo.t_sales_order_header.order_subject")
            .AppendLine(",dbo.t_sales_order_meisai.item_no AS item_no2")
            .AppendLine(",dbo.t_sales_order_meisai.item_name AS item_name2")
            .AppendLine(",dbo.t_sales_order_meisai.sunpou_shiyou AS sunpou_shiyou2")
            .AppendLine(",dbo.t_sales_order_header.line_code")
            .AppendLine(",RIGHT(dbo.t_seizo_order.seizo_week, 3) AS seizo_week")
            .AppendLine(",dbo.t_sales_order_meisai.comment_1")
            .AppendLine(",dbo.t_sales_order_meisai.comment_2")
            .AppendLine(",'EK-' + dbo.t_sales_order_meisai.ek_no AS ek_no")
            .AppendLine(",format(dbo.t_sales_order_header.shukka_date, 'yy/MM/dd') AS shukka_date")
            .AppendLine("FROM dbo.t_seizo_order")
            .AppendLine("INNER JOIN dbo.t_sales_order_header ON dbo.t_seizo_order.sales_order_no = dbo.t_sales_order_header.sales_order_no")
            .AppendLine("INNER JOIN dbo.t_sales_order_meisai ON dbo.t_seizo_order.sales_order_gyo = dbo.t_sales_order_meisai.sales_order_gyo")
            .AppendLine("AND dbo.t_seizo_order.sales_order_no = dbo.t_sales_order_meisai.sales_order_no")
            .AppendLine("INNER JOIN dbo.m_bumon ON dbo.t_seizo_order.bumon_code = dbo.m_bumon.bumon_code")
            .AppendLine("INNER JOIN dbo.m_line_color ON dbo.t_sales_order_header.line_code = dbo.m_line_color.line_code")
            .AppendLine("WHERE (dbo.t_seizo_order.order_no = N'E094741850')")
            .AppendLine("AND (dbo.m_line_color.line_color_no = '06')")

        End With

        Return query
    End Function


End Class
