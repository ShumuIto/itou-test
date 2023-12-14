Public Class FS016_01Sql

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
            .AppendLine("  LEFT JOIN(SELECT sales_order_no,COUNT(G_item_no) AS item_no_count from U GROUP BY sales_order_no) As U2")
            .AppendLine("      ON U1.sales_order_no = U2.sales_order_no ")
            .AppendLine("ORDER BY U1.shukka_date,U1.tsumikomi_sort_no,U1.sales_order_no,U1.order_no,U1.B_item_no,U1.G_item_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR011用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR011Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("WITH C")
            .AppendLine("AS (")
            .AppendLine("	SELECT DISTINCT bp.[sales_order_no]")
            .AppendLine("		,bp.[oya_item_no]")
            .AppendLine("		,[oya_item_name]")
            .AppendLine("		,[oya_sunpou_shiyou]")
            .AppendLine("		,[oya_tani]")
            .AppendLine("		,[oya_qty] AS oya_qty")
            .AppendLine("	FROM [t_betsukon_parts_data] bp")
            .AppendLine("	WHERE gyo_no < 100")
            .AppendLine("	GROUP BY bp.[sales_order_no]")
            .AppendLine("		,bp.[oya_item_no]")
            .AppendLine("		,[oya_item_name]")
            .AppendLine("		,[oya_sunpou_shiyou]")
            .AppendLine("		,[oya_qty]")
            .AppendLine("		,[oya_tani]")
            .AppendLine("	")
            .AppendLine("	UNION ALL")
            .AppendLine("	")
            .AppendLine("	SELECT DISTINCT bp.[sales_order_no]")
            .AppendLine("		,bp.[oya_item_no]")
            .AppendLine("		,[oya_item_name]")
            .AppendLine("		,[oya_sunpou_shiyou]")
            .AppendLine("		,[oya_tani]")
            .AppendLine("		,[oya_qty] AS oya_qty")
            .AppendLine("	FROM [t_betsukon_parts_data] bp")
            .AppendLine("	WHERE gyo_no >= 100")
            .AppendLine("	GROUP BY bp.[sales_order_no]")
            .AppendLine("		,bp.[oya_item_no]")
            .AppendLine("		,[oya_item_name]")
            .AppendLine("		,[oya_sunpou_shiyou]")
            .AppendLine("		,[oya_qty]")
            .AppendLine("		,[oya_tani]")
            .AppendLine("	)")
            .AppendLine("SELECT J.sales_order_no")
            .AppendLine("	, '' AS sales_order_no_cd --チェックデジット用")
            .AppendLine("	, J.sales_order_no + '9999' AS sales_order_no9999 --sales_order_no + '9999'")
            .AppendLine("	, L.line_color_name")
            .AppendLine("	, ISNULL(HA.shukka_date, J.shukka_date) AS shukka_date")
            .AppendLine("	, J.tenpo_name")
            .AppendLine("	, J.order_subject")
            .AppendLine("	, J.sf_order_no")
            .AppendLine("	, C.oya_item_no")
            .AppendLine("	, C.oya_item_name")
            .AppendLine("	, C.oya_tani")
            .AppendLine("	, SUM(C.oya_qty) AS oya_qty")
            .AppendLine("	, ISNULL(UN.tsumikomi_sort_no, '9999') AS tsumikomi_sort_no --UN:運送会社マスタ.積込優先順位")
            .AppendLine("	, ISNULL('運送会社 : ' + UN.unsou_kaisha_name,'') AS unsou_kaisha_name")
            .AppendLine("	@REPLACE2")
            .AppendLine("FROM t_sales_order_header J")
            .AppendLine("LEFT JOIN m_line_color L")
            .AppendLine("	ON J.line_code = L.line_code")
            .AppendLine("		AND J.line_color_no = L.line_color_no")
            .AppendLine("INNER JOIN C")
            .AppendLine("	ON C.sales_order_no = J.sales_order_no")
            .AppendLine("LEFT JOIN t_haisha HA --HA:配車")
            .AppendLine("	ON J.haisha_no = HA.haisha_no --配車No")
            .AppendLine("LEFT JOIN m_unsou_kaisha UN --UN:運送会社")
            .AppendLine("	ON HA.unsou_kaisha_code = UN.unsou_kaisha_code --運送会社コード")
            .AppendLine("WHERE J.sales_order_no IN (@REPLACE) --入力:受注番号")
            .AppendLine("  	AND EXISTS (")
            .AppendLine("  		SELECT order_no")
            .AppendLine("  		FROM t_seizo_order s")
            .AppendLine("  		WHERE s.sales_order_no = @REPLACE")
            .AppendLine("	@REPLACE1")
            .AppendLine("	)")
            .AppendLine("GROUP BY J.sales_order_no")
            .AppendLine("	, L.line_color_name")
            .AppendLine("	, HA.shukka_date")
            .AppendLine("	, J.shukka_date")
            .AppendLine("	, J.tenpo_name")
            .AppendLine("	, J.order_subject")
            .AppendLine("	, J.sf_order_no")
            .AppendLine("	, C.oya_item_no")
            .AppendLine("	, C.oya_item_name")
            .AppendLine("	, C.oya_tani")
            '.AppendLine("	, C.oya_qty")
            .AppendLine("	, UN.tsumikomi_sort_no")
            .AppendLine("	, UN.unsou_kaisha_name")
            .AppendLine("ORDER BY shukka_date")
            .AppendLine("	, tsumikomi_sort_no")
            .AppendLine("	, sf_order_no")
            .AppendLine("	, sales_order_no")
            .AppendLine("	, oya_item_no")

        End With

        Return query
    End Function



    ''' <summary>
    ''' FS016_01 印刷日時用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS016_01PrintDtUpdateQuery(ByVal orderStatusUpdate As Boolean) As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE so")
            .AppendLine("SET")
            .AppendLine(" so.shukko_list_print_dt = @REPLACE1 --印刷日時")
            .AppendLine(" , so.last_update_time = @REPLACE2    　--更新日時")
            .AppendLine(" , so.last_update_user_id = @REPLACE3   --更新ユーザーID")
            If orderStatusUpdate Then
                .AppendLine("  , so.order_status = '20'")
                .AppendLine("  , so.start_date =  @REPLACE2")
                .AppendLine("  , so.start_ws_id =  @REPLACE3")
            End If
            .AppendLine("FROM t_seizo_order so")
            .AppendLine("WHERE order_no = @REPLACE ")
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
            .AppendLine("SELECT J.sales_order_no")
            .AppendLine("	, ISNULL(HA.shukka_date, J.shukka_date) AS shukka_date")
            .AppendLine("	, ISNULL(UN.tsumikomi_sort_no, '9999') AS tsumikomi_sort_no --UN:運送会社マスタ.積込優先順位")
            .AppendLine("FROM t_sales_order_header J")
            .AppendLine("LEFT JOIN m_line_color L")
            .AppendLine("	ON J.line_code = L.line_code")
            .AppendLine("		AND J.line_color_no = L.line_color_no")
            .AppendLine("LEFT JOIN t_haisha HA --HA:配車")
            .AppendLine("	ON J.haisha_no = HA.haisha_no --配車No")
            .AppendLine("LEFT JOIN m_unsou_kaisha UN --UN:運送会社")
            .AppendLine("	ON HA.unsou_kaisha_code = UN.unsou_kaisha_code --運送会社コード")
            .AppendLine("WHERE ISNULL(HA.shukka_date, J.shukka_date)  <= @REPLACE")
            .AppendLine("	AND EXISTS (")
            .AppendLine("		SELECT *")
            .AppendLine("		FROM t_seizo_order")
            .AppendLine("		WHERE sales_order_no = j.sales_order_no")
            .AppendLine("			AND item_name LIKE '%別梱パーツセット%'")
            .AppendLine("			AND order_no LIKE '%99_9'")
            .AppendLine("			AND order_no NOT LIKE 'E%'")
            .AppendLine("			AND shukko_list_print_dt = '1900-01-01 00:00:00'")
            .AppendLine("		)")
            .AppendLine("	AND EXISTS (")
            .AppendLine("		SELECT *")
            .AppendLine("		FROM t_betsukon_parts_data")
            .AppendLine("		WHERE sales_order_no = J.sales_order_no")
            .AppendLine("		)")
            Select Case orderTypeFlg
                Case 1
                    .AppendLine("  AND J.order_type <> '2'")
                Case 2
                    .AppendLine("  AND J.order_type = '2'")
            End Select
            .AppendLine("ORDER BY shukka_date")
            .AppendLine("	, tsumikomi_sort_no")
            .AppendLine("	, sf_order_no")
            .AppendLine("	, sales_order_no")

            '.AppendLine("WITH U")
            '.AppendLine("AS (")
            '.AppendLine("SELECT")
            '.AppendLine("  J.sales_order_no")
            '.AppendLine("  , C.oya_item_no")
            '.AppendLine("  , ISNULL(HA.shukka_date,J.shukka_date) AS shukka_date")
            '.AppendLine("  , ISNULL(UN.tsumikomi_sort_no,'9999') AS tsumikomi_sort_no --UN:運送会社マスタ.積込優先順位")
            '.AppendLine("  , 0 AS item_no_count")
            '.AppendLine("FROM")
            '.AppendLine("  t_sales_order_header J")
            '.AppendLine("  LEFT JOIN m_line_color L")
            '.AppendLine("    ON J.line_code = L.line_code")
            '.AppendLine("    AND J.line_color_no = L.line_color_no")
            '.AppendLine("  INNER JOIN t_betsukon_parts_data C")
            '.AppendLine("    ON C.sales_order_no = J.sales_order_no")
            '.AppendLine("  INNER JOIN t_seizo_order S      --製造オーダー")
            '.AppendLine("    ON J.sales_order_no = S.sales_order_no  --受注番号")
            '.AppendLine("    AND S.order_no = J.sales_order_no + '9999' --受注番号9999")
            '.AppendLine("  LEFT JOIN t_haisha HA             --HA:配車")
            '.AppendLine("    ON J.haisha_no = HA.haisha_no   --配車No")
            '.AppendLine("  LEFT JOIN m_unsou_kaisha UN       --UN:運送会社")
            '.AppendLine("    ON HA.unsou_kaisha_code = UN.unsou_kaisha_code   --運送会社コード")
            '.AppendLine("WHERE")
            '.AppendLine("ISNULL(HA.shukka_date,J.shukka_date) <= @REPLACE")
            '.AppendLine("AND S.shukko_list_print_dt = '1900-01-01 00:00:00'")
            'Select Case orderTypeFlg
            '    Case 1
            '        .AppendLine("  AND J.order_type <> '2'")
            '    Case 2
            '        .AppendLine("  AND J.order_type = '2'")
            'End Select
            '.AppendLine(") ")
            '.AppendLine("SELECT DISTINCT")
            '.AppendLine("U1.sales_order_no,U1.shukka_date,")
            '.AppendLine("U1.tsumikomi_sort_no,ISNULL(U2.item_no_count,U1.item_no_count) as item_no_count")
            '.AppendLine("FROM U AS U1")
            '.AppendLine("  LEFT JOIN (SELECT sales_order_no,COUNT(oya_item_no) AS item_no_count FROM U GROUP BY sales_order_no) AS U2")
            '.AppendLine("  ON U1.sales_order_no = U2.sales_order_no")
            '.AppendLine("ORDER BY U1.shukka_date,U1.tsumikomi_sort_no,item_no_count,U1.sales_order_no ")

        End With

        Return query
    End Function


    ''' <summary>
    ''' FS016_03オーダーステータス取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS016_03GetOrderStatus() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  so.order_no ")
            .AppendLine("  ,so.order_status ")
            .AppendLine("FROM ")
            .AppendLine("  t_seizo_order so ")
            .AppendLine("WHERE ")
            .AppendLine("  so.order_no = @REPLACE ")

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
            .AppendLine(" J.sf_order_no as sf_order_no")
            .AppendLine(" FROM")
            .AppendLine(" t_seizo_order S")
            .AppendLine(" INNER JOIN m_item I")
            .AppendLine(" ON Left(S.item_no,6) = I.item_no")
            .AppendLine(" INNER JOIN t_sales_order_header J")
            .AppendLine(" ON S.sales_order_no = J.sales_order_no")
            .AppendLine(" WHERE")
            .AppendLine("  S.sales_order_no = @REPLACE  --受注番号")
            .AppendLine("  AND I.seizo_no_print_flag = '1'")
            .AppendLine("  AND J.shouhin_kubun = '10'")
        End With

        Return query
    End Function

    ''' FR006用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR006Query(ByVal shinazoroeType As Integer) As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("WITH U")
            .AppendLine("AS(")
            .AppendLine("SELECT")
            .AppendLine("  CASE j.order_type")
            .AppendLine("  WHEN 2 THEN 'MANONE'")
            .AppendLine("  ELSE 'KITCHENHOUSE' END AS order_type")
            .AppendLine("  ,'' AS eigyo_days")
            .AppendLine("  ,j.tenpo_name")
            .AppendLine("  ,j.order_subject")
            .AppendLine("  ,j.sales_order_no")
            .AppendLine("  ,'' AS sales_order_no_cd")
            .AppendLine("  ,CONVERT(varchar, ISNULL(HA.shukka_date,j.shukka_date), 111) AS shukka_date")
            .AppendLine("  ,h.name")
            .AppendLine("  ,j.haisha_no")
            .AppendLine("  ,ISNULL(HA.unsou_kaisha_code,'AA') AS unsou_kaisha_code")
            .AppendLine("  ,ISNULL(HA.unsou_kaisha_name,'') AS unsou_kaisha_name")
            .AppendLine("  , CASE WHEN UN.tsumikomi_sort_no IS NULL THEN '99999' ELSE FORMAT(UN.tsumikomi_sort_no,'00000') END AS tsumikomi_sort_no --UN:運送会社マスタ.積込優先順位")
            .AppendLine("  ,h.fr006_sort_no")
            .AppendLine("  ,j.sf_order_no")
            .AppendLine("  ,s.order_no")
            .AppendLine("  ,s.item_no")
            .AppendLine("  ,s.order_qty")
            .AppendLine("FROM t_sales_order_header j")
            .AppendLine("LEFT JOIN m_haiso_keitai h                       --H:配送形態マスタ")
            .AppendLine("  ON j.delivery_type = h.code                    --配送形態")
            .AppendLine("LEFT JOIN t_haisha HA                            --HA:配車")
            .AppendLine("  ON J.haisha_no = HA.haisha_no                  --配車No")
            .AppendLine("LEFT JOIN m_unsou_kaisha UN                      --UN:運送会社")
            .AppendLine("  ON HA.unsou_kaisha_code = UN.unsou_kaisha_code --運送会社コード")
            .AppendLine("LEFT JOIN t_seizo_order s")
            .AppendLine("  ON j.sales_order_no = s.sales_order_no")
            .AppendLine("  WHERE s.order_no IN (")
            .AppendLine("SELECT ss.order_no")
            .AppendLine("FROM @REPLACE ss")
            .AppendLine("  )")
            '出力対象が0:品揃えの場合、抽出条件追加
            If shinazoroeType.Equals(0) Then
                .AppendLine("  AND s.item_no NOT IN (")
                .AppendLine("   SELECT ")
                .AppendLine("    item_no ")
                .AppendLine("   FROM m_item I2")
                .AppendLine("   WHERE EXISTS (SELECT tanaban  FROM m_tanaban_control TC where TC.tanaban = I2.storage_no ) ")
                .AppendLine("  )")
            End If
            .AppendLine(")")
            .AppendLine("SELECT U2.order_type")
            .AppendLine("  ,U2.shukka_date + U2.tsumikomi_sort_no + U2.unsou_kaisha_code AS eigyo_days")
            .AppendLine("  , CASE")
            .AppendLine("   WHEN SUBSTRING(U2.tenpo_name,1,9)='TJMﾃﾞｻﾞｲﾝ' ")
            .AppendLine("   THEN LTRIM(SUBSTRING(U2.tenpo_name,10,LEN(U2.tenpo_name)-9)) ")
            .AppendLine("   WHEN SUBSTRING(U2.tenpo_name,1,3)='TJM' ")
            .AppendLine("   THEN LTRIM(SUBSTRING(U2.tenpo_name,5,LEN(U2.tenpo_name)-4)) ")
            .AppendLine("   ELSE U2.tenpo_name END AS tenpo_name  --J.店舗名 ")
            .AppendLine("  ,U2.order_subject")
            .AppendLine("  ,U2.sales_order_no")
            .AppendLine("  ,U2.sales_order_no_cd")
            .AppendLine("  ,U2.shukka_date")
            .AppendLine("  ,U2.name")
            .AppendLine("  ,U2.haisha_no")
            .AppendLine("  ,U2.tsumikomi_sort_no")
            .AppendLine("  ,U2.unsou_kaisha_name")
            .AppendLine("  ,U4.item_no_count")
            .AppendLine("  ,U4.qty_sum")
            .AppendLine("  ,U3.order_no_count")
            .AppendLine("  ,'' AS eigyo_days_dsp")
            .AppendLine("FROM (SELECT DISTINCT U1.order_type, U1.eigyo_days, U1.tenpo_name, U1.order_subject, U1.sales_order_no, U1.sales_order_no_cd")
            .AppendLine("  ,U1.shukka_date,U1.name,U1.tsumikomi_sort_no,U1.unsou_kaisha_code,U1.unsou_kaisha_name,U1.haisha_no FROM U AS U1) AS U2 ")
            .AppendLine("LEFT JOIN  (SELECT sales_order_no, COUNT(U.order_no) AS order_no_count FROM U GROUP BY sales_order_no) As U3")
            .AppendLine("  ON U2.sales_order_no = U3.sales_order_no")
            .AppendLine("LEFT JOIN (SELECT U.sales_order_no,COUNT(ISNULL(G.item_no,U.item_no)) AS item_no_count, SUM(ISNULL(G.picking_qty,U.order_qty)) AS qty_sum FROM U")
            .AppendLine("            LEFT JOIN t_picking_list_data G ON U.order_no = G.order_no ")
            .AppendLine("            GROUP BY U.sales_order_no ) AS U4")
            .AppendLine(" ON U2.sales_order_no = U4.sales_order_no")
            .AppendLine("ORDER BY U2.shukka_date,U2.tsumikomi_sort_no,U4.item_no_count DESC, U2.sales_order_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FR011_01品揃検索用クエリ生成メソッド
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
            .AppendLine("AND s.item_no NOT IN (")
            .AppendLine("  SELECT ")
            .AppendLine("    i.item_no ")
            .AppendLine("  FROM m_item I")
            .AppendLine("  WHERE EXISTS (SELECT TC.tanaban  FROM m_tanaban_control TC where TC.tanaban = i.storage_no)")
            .AppendLine("  )")
            Select Case orderTypeFlg
                Case 1
                    .AppendLine("  AND h.order_type <> '2'")
                Case 2
                    .AppendLine("  AND h.order_type = '2'")
            End Select

        End With

        Return query
    End Function

End Class
