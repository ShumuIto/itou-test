Public Class FS009_01Sql

    ''' <summary>
    ''' FR008用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR008_FS009Query() As Text.StringBuilder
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
            .AppendLine("  LEFT JOIN(SELECT sales_order_no,COUNT(G_item_no) AS item_no_count from U GROUP BY sales_order_no) As U2")
            .AppendLine("      ON U1.sales_order_no = U2.sales_order_no ")
            .AppendLine("ORDER BY U1.shukka_date,U1.tsumikomi_sort_no,U1.sales_order_no,U1.order_no,U1.B_item_no,U1.G_item_no --製造オーダー.品目コード,ピッキングリスト.品目コード")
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
            .AppendLine("SELECT")
            .AppendLine("  J.sales_order_no")
            .AppendLine("  ,'' AS sales_order_no_cd     --チェックデジット用")
            .AppendLine("  , J.sales_order_no + '9999' AS sales_order_no9999  --sales_order_no + '9999'")
            .AppendLine("  , L.line_color_name")
            .AppendLine("  , J.shukka_date")
            .AppendLine("  , J.tenpo_name")
            .AppendLine("  , J.order_subject")
            .AppendLine("  , J.sf_order_no")
            .AppendLine("  , C.oya_item_no")
            .AppendLine("  , C.oya_item_name")
            .AppendLine("  , C.oya_tani")
            .AppendLine("  , SUM(C.oya_qty) AS oya_qty")
            .AppendLine(" , '9999' AS tsumikomi_sort_no ")
            .AppendLine(" , '' AS unsou_kaisha_name")
            .AppendLine("@REPLACE2")
            .AppendLine("FROM")
            .AppendLine("  t_sales_order_header J")
            .AppendLine("  LEFT JOIN m_line_color L")
            .AppendLine("    ON J.line_code = L.line_code")
            .AppendLine("    AND J.line_color_no = L.line_color_no")
            .AppendLine("  INNER JOIN C")
            .AppendLine("    ON C.sales_order_no = J.sales_order_no")
            '.AppendLine("INNER JOIN t_seizo_order S      --製造オーダー")
            '.AppendLine("ON J.sales_order_no + '99_9' LIKE S.order_no  --受注番号+9999")
            .AppendLine("WHERE")
            .AppendLine("  J.sales_order_no IN (@REPLACE)")
            .AppendLine("  	AND EXISTS (")
            .AppendLine("  		SELECT order_no")
            .AppendLine("  		FROM t_seizo_order s")
            .AppendLine("  		WHERE s.sales_order_no IN (@REPLACE)")
            .AppendLine("@REPLACE1")
            .AppendLine("	)")
            .AppendLine("GROUP BY")
            .AppendLine("  J.sales_order_no")
            .AppendLine("  , L.line_color_name")
            .AppendLine("  , J.shukka_date")
            .AppendLine("  , J.tenpo_name")
            .AppendLine("  , J.order_subject")
            .AppendLine("  , J.sf_order_no")
            .AppendLine("  , C.oya_item_no")
            .AppendLine("  , C.oya_item_name")
            .AppendLine("  , C.oya_tani")
            '.AppendLine("  , C.oya_qty")
            .AppendLine("ORDER BY ")
            .AppendLine("  J.sales_order_no,C.oya_item_no")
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
    ''' FS009_01 印刷日時更新用クエリ生成メソッド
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
            .AppendLine("WHERE so.order_no in (SELECT ontt.order_no FROM @REPLACE ontt)")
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
            .AppendLine(" ON left(S.item_no,6) = I.item_no")
            .AppendLine(" INNER JOIN t_sales_order_header J")
            .AppendLine(" ON S.sales_order_no = J.sales_order_no")
            .AppendLine(" WHERE")
            .AppendLine("  S.sales_order_no IN (@REPLACE)  --受注番号")
            .AppendLine("  AND I.seizo_no_print_flag = '1'")
            .AppendLine("  AND J.shouhin_kubun = '10'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS009_01 印刷日時用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS009_01PrintDtUpdateQuery(ByVal orderStatusUpdate As Boolean) As Text.StringBuilder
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
            .AppendLine("       ELSE CONCAT(CAST(tsom.h_sunpou AS float), 'X', CAST(tsom.w_sunpou AS float)) ")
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


End Class
