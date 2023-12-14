Public Class FS018_01Sql

    ''' <summary>
    ''' FS018_01品揃検索用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS018_01SelOrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT s.order_no")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_sales_order_header h")
            .AppendLine("  ON s.sales_order_no = h.sales_order_no")
            .AppendLine("INNER JOIN m_bumon b")
            .AppendLine("  ON s.bumon_code = b.bumon_code")
            .AppendLine("LEFT JOIN t_haisha ha")
            .AppendLine("  ON h.haisha_no = ha.haisha_no")
            .AppendLine("WHERE")
            .AppendLine("  ISNULL(ha.shukka_date,h.shukka_date) <= @REPLACE0")
            .AppendLine("  AND s.order_status = '10'")
            .AppendLine("  @REPLACE1")
            .AppendLine("  AND b.shinazoroe_type = '1'")
            .AppendLine("  AND s.item_no IN (")
            .AppendLine("     SELECT ")
            .AppendLine("       item_no ")
            .AppendLine("     FROM m_item")
            .AppendLine("     @REPLACE2")
            .AppendLine("     )")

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
            .AppendLine("  , CASE")
            .AppendLine("   WHEN SUBSTRING(J.tenpo_name,1,9)='TJMデザイン' ")
            .AppendLine("   THEN SUBSTRING(j.tenpo_name,10,LEN(j.tenpo_name)-9) ")
            .AppendLine("   WHEN SUBSTRING(j.tenpo_name,1,3)='TJM' ")
            .AppendLine("   THEN SUBSTRING(j.tenpo_name,5,LEN(j.tenpo_name)-4) ")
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
            .AppendLine("@REPLACE1")
            .AppendLine("  )")
            .AppendLine("ORDER BY")
            .AppendLine("  h.fr006_sort_no ,j.sf_order_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS018_01オーダーNo更新用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS018_01UpdateQuery() As Text.StringBuilder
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


End Class
