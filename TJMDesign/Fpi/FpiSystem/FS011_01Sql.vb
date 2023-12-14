Public Class FS011_01Sql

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
            .AppendLine("  , CASE")
            .AppendLine("   WHEN SUBSTRING(J.tenpo_name,1,9)='TJMデザイン' ")
            .AppendLine("   THEN SUBSTRING(j.tenpo_name,10,LEN(j.tenpo_name)-9) ")
            .AppendLine("   WHEN SUBSTRING(j.tenpo_name,1,3)='TJM' ")
            .AppendLine("   THEN SUBSTRING(j.tenpo_name,4,LEN(j.tenpo_name)-3) ")
            .AppendLine("   ELSE j.tenpo_name END AS tenpo_name  --J.店舗名 ")
            .AppendLine("  , J.order_subject                               --J.物件名(お客様名)")
            .AppendLine("  , I.shelf_no                                    --I.棚区分")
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
            .AppendLine("    I2.item_no ")
            .AppendLine("  FROM m_item I2")
            .AppendLine("  WHERE EXISTS (SELECT TC.tanaban  FROM m_tanaban_control TC where TC.tanaban = I2.storage_no and TC.list_kubun = '1')")
            .AppendLine("  )")
            .AppendLine("ORDER BY")
            .AppendLine("  h.fr006_sort_no ,j.sf_order_no")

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
                .AppendLine("   FROM m_item")
                .AppendLine("   WHERE storage_no IN ('48000', 'RANGE', '43000', '44000', '43100', '44100', '48100' )")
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
            .AppendLine("AND s.item_no IN (")
            .AppendLine("  SELECT ")
            .AppendLine("    i.item_no ")
            .AppendLine("  FROM m_item I")
            .AppendLine("  WHERE EXISTS (SELECT TC.tanaban  FROM m_tanaban_control TC where TC.tanaban = i.storage_no and TC.list_kubun = '1')")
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
