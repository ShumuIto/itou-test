Public Class FS023_01Sql


    ''' <summary>
    ''' FS023_01(出荷積込チェック)用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS023_01_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct")
            .AppendLine("  H.haisha_no          -- 配車No")
            .AppendLine("  ,H.unsou_kaisha_name -- 運送会社")
            .AppendLine("  ,H.truck_class       -- 車型")
            .AppendLine("  ,HK.name             -- 配送形態")
            .AppendLine("  ,H.haisha_info       -- 配車情報")
            .AppendLine("  , case when")
            .AppendLine("       EXISTS(SELECT * FROM dbo.t_tsumikomi_meisai where haisha_no =  H.haisha_no")
            .AppendLine("       AND (tsumikomi_kanryo_flag is null OR tsumikomi_kanryo_flag <> 1))")
            .AppendLine("    then '有' else '無' end as ST -- 未積み込み存在ステータス")
            .AppendLine("  FROM dbo.t_sales_order_header SOH")
            .AppendLine("  LEFT JOIN dbo.t_haisha_sub HS ON soh.haisha_no = hs.haisha_no AND soh.haisha_gyo_no = hs.haisha_gyo_no")
            .AppendLine("  INNER JOIN dbo.t_haisha H ON hs.haisha_no = h.haisha_no")
            .AppendLine("  INNER JOIN m_haiso_keitai HK ON SOH.delivery_type = HK.code")
        End With

        Return query
    End Function

End Class
