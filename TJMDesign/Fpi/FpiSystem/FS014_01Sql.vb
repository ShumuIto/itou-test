Public Class FS014_01Sql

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
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '4' AND NOT (fs014_kubun3 = '9' AND s.parts_group_code = 'PSEH') THEN mb.FS014_kubun ELSE NULL END) AS C4")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '5' THEN mb.FS014_kubun ELSE NULL END) AS C5")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '6' THEN mb.FS014_kubun ELSE NULL END) AS C6")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '7' AND NOT(fs014_kubun3 = '10' AND s.parts_group_code = 'PSEH') THEN (CASE WHEN mb.ko_bumon_code IN ('1819','0210') THEN mb.FS014_kubun ELSE (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN NULL ELSE mb.FS014_kubun END) END) ELSE NULL END) AS C7")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun2 = '8' AND mb.FS014_kubun3 <> '10' THEN (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN mb.FS014_kubun ELSE NULL END) ELSE NULL END) AS C8")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '4' AND mb.FS014_kubun3 = '9' AND s.parts_group_code = 'PSEH' THEN mb.FS014_kubun ELSE NULL END) AS C9")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '7' AND mb.FS014_kubun2 = '8' AND mb.FS014_kubun3 = '10' AND s.parts_group_code = 'PSEH' THEN mb.FS014_kubun ELSE NULL END) AS C10")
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
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '4' AND NOT (fs014_kubun3 = '9' AND s.parts_group_code = 'PSEH') THEN mb.FS014_kubun ELSE NULL END) AS C4")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '5' THEN mb.FS014_kubun ELSE NULL END) AS C5")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '6' THEN mb.FS014_kubun ELSE NULL END) AS C6")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '7' AND NOT(fs014_kubun3 = '10' AND s.parts_group_code = 'PSEH') THEN (CASE WHEN mb.ko_bumon_code IN ('1819','0210') THEN mb.FS014_kubun ELSE (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN NULL ELSE mb.FS014_kubun END) END) ELSE NULL END) AS C7")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun2 = '8'AND mb.FS014_kubun3 <> '10' THEN (CASE WHEN RIGHT(s.sunpou_shiyou,3) = 'X16' THEN mb.FS014_kubun ELSE NULL END) ELSE NULL END) AS C8")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '4' AND mb.FS014_kubun3 = '9' AND s.parts_group_code = 'PSEH' THEN mb.FS014_kubun ELSE NULL END) AS C9")
            .AppendLine("  ,COUNT(CASE WHEN mb.FS014_kubun = '7' AND mb.FS014_kubun2 = '8' AND mb.FS014_kubun3 = '10' AND s.parts_group_code = 'PSEH' THEN mb.FS014_kubun ELSE NULL END) AS C10")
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
    ''' FS014_01 画面遷移判断用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS014_01GamenQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  COUNT(*) AS CNT")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_seizo_order os")
            .AppendLine("  ON s.oya_order_no = os.order_no")
            .AppendLine("INNER JOIN t_chakkoujun_data cd")
            .AppendLine("  ON s.order_no = cd.order_no")
            .AppendLine("INNER JOIN m_super_bumon mb")
            .AppendLine("  ON s.bumon_code = mb.ko_bumon_code")
            .AppendLine("  AND os.bumon_code = mb.oya_bumon_code")
            .AppendLine("WHERE")
            .AppendLine("  @REPLACE0")
            .AppendLine("  AND s.order_status  = 10")
            .AppendLine("  @REPLACE1")
        End With
        Return query
    End Function


End Class
