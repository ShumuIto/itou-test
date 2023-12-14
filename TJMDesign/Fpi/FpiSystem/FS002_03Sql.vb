Public Class FS002_03Sql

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


End Class
