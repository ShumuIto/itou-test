Public Class FS002_01Sql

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



End Class
