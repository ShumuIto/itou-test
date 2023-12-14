Public Class FS014_03Sql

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
            .AppendLine("LEFT JOIN t_chuban_kowari ck")
            .AppendLine("  ON s.order_no = ck.order_no")
            .AppendLine("LEFT JOIN m_koguchi_color k1")
            .AppendLine("  ON s.menzai_color_code = k1.koguchi_color_code")
            .AppendLine("LEFT JOIN m_koguchi_color k2")
            .AppendLine("  ON s.koguchi_color_code = k2.koguchi_color_code")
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





End Class
