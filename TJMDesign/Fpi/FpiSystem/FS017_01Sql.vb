Public Class FS017_01Sql

    ''' <summary>
    ''' FR030用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR030Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

            .AppendLine("SELECT H.unsou_kaisha_code")
            .AppendLine(",H.unsou_kaisha_name")
            .AppendLine(",H.haisha_no")
            .AppendLine(",format(H.shukka_date,'yyyy/MM/dd') AS shukka_date")
            .AppendLine(",HS.shukkasaki_name")
            .AppendLine(",H.delivery_type")
            .AppendLine(",HK.name")
            .AppendLine(",CASE WHEN delivery_type='P' THEN")
            .AppendLine("   H.haisha_no")
            .AppendLine("ELSE")
            .AppendLine("	''")
            .AppendLine("END aspapanets_haisha_no")
            .AppendLine(",'' as qr_haisha_no  --QRコード用")
            .AppendLine(",'' as qr_papanets_haisha_no  --QRコード用(パパネッツ)")
            .AppendLine("FROM t_haisha H")
            .AppendLine("LEFT JOIN t_haisha_sub HS ON H.haisha_no = HS.haisha_no")
            .AppendLine("INNER JOIN m_haiso_keitai HK ON H.delivery_type = HK.code")
            .AppendLine("WHERE(H.shukka_date BETWEEN CONVERT(DATETIME,@REPLACE0,102) AND CONVERT(DATETIME,@REPLACE1,102))")
            .AppendLine("AND unsou_kaisha_code='15'")
            .AppendLine("ORDER BY  H.shukka_date,H.delivery_type, H.haisha_no")

        End With

        Return query
    End Function

End Class
