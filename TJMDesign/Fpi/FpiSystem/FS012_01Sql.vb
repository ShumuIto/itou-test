Public Class FS012_01Sql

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
            .AppendLine("  AND so.parts_group_code <> 'PSEH' ")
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
            .AppendLine("	) <> '8'　-- 8mm以外")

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
    ''' FS012_01⑩レグラ多工数主材オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetRegraTakousuSyuzaiOrderQuery() As Text.StringBuilder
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
            .AppendLine("    AND b.fh4_ko_bumon_10 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("     order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code IN ('8001','8002','8003') ")
            .AppendLine("  ) ")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS012_01⑩レグラ多工数主材オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS012_01GetRegraTakousuHojoOrderQuery() As Text.StringBuilder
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
            .AppendLine("    AND b.fh4_ko_bumon_11 = '1' ")
            .AppendLine("WHERE ")
            .AppendLine("  cd.seisan_date = @REPLACE ")
            .AppendLine("  AND so.order_no <> so.oya_order_no ")
            .AppendLine("  AND NOT(so.parts_group_code = 'PSEH' AND so.bumon_code = '1219') ")
            .AppendLine("  AND so.oya_order_no IN ( ")
            .AppendLine("    SELECT ")
            .AppendLine("     order_no ")
            .AppendLine("    FROM ")
            .AppendLine("      t_seizo_order ")
            .AppendLine("    WHERE ")
            .AppendLine("      bumon_code IN ('8001','8002','8003') ")
            .AppendLine("  ) ")
            .AppendLine("AND SUBSTRING(")
            .AppendLine("        so.sunpou_shiyou,   -- 寸法仕様 ○○X△△X□□　→　□□のみ取得する")
            .AppendLine("		CHARINDEX('X',so.sunpou_shiyou,CHARINDEX('X',so.sunpou_shiyou) + 1) + 1, 　-- 'X'が二つ目の開始位置を取得しその位置から１後ろ指定")
            .AppendLine("		LEN(so.sunpou_shiyou)- CHARINDEX('X',so.sunpou_shiyou,CHARINDEX('X',so.sunpou_shiyou) + 1)　-- 取得文字数（文字数-開始位置）")
            .AppendLine("	) = '16'　-- 16mmのみ")

        End With

        Return query
    End Function


End Class
