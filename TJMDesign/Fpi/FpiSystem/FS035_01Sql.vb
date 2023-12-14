Public Class FS035_01Sql

    ''' <summary>
    ''' FS035_01端末・工程マスタ情報用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS035_01SelTerminalIdQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  mt.list_printer_name")
            .AppendLine("  ,mt.label_printer_name_1")
            .AppendLine("  ,mt.label_printer_name_2")
            .AppendLine("  ,mt.label_printer_name_3")
            .AppendLine("  ,mt.label_printer_name_4")
            .AppendLine("  ,mt.label_printer_name_5")
            .AppendLine("  ,mk.order_status")
            .AppendLine("  ,mk.oya_order_status")
            .AppendLine("  ,mk.location_no_type")
            .AppendLine("  ,mk.drawing_file_type")
            .AppendLine("  ,mk.print_report_type")
            .AppendLine("  ,mk.parts_no_label_flag")
            .AppendLine("  ,mk.print_order_type")
            .AppendLine("  ,mk.koutei_name")
            .AppendLine("  ,mk.door_sign_flag")
            .AppendLine("  ,convert(varchar,mk.count_reset_time) as count_reset_time")
            .AppendLine("FROM ")
            .AppendLine("    (SELECT  ")
            .AppendLine("    koutei_id")
            .AppendLine("  ,list_printer_name")
            .AppendLine("  ,label_printer_name_1")
            .AppendLine("  ,label_printer_name_2")
            .AppendLine("  ,label_printer_name_3")
            .AppendLine("  ,label_printer_name_4")
            .AppendLine("  ,label_printer_name_5")
            .AppendLine("  FROM m_terminal")
            .AppendLine("  where  terminal_id = @REPLACE0) mt")
            .AppendLine("  CROSS JOIN m_koutei mk")
            .AppendLine("  where mk.koutei_id = @REPLACE1")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FL015用_帳票_パパネッツ用ラベルクエリ生成メソッド
    ''' ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS035_01GetOrderNoMeisaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct")
            .AppendLine("  CONVERT(nvarchar,SOH.shukka_date,111) as shukka_date")
            .AppendLine(", SOH.shukkasaki_name	")
            .AppendLine(", CASE")
            .AppendLine("      WHEN SOM.order_item_code LIKE('%XT%') THEN 5")
            .AppendLine("      WHEN SOM.order_item_code LIKE('%VT%') THEN 5")
            .AppendLine("      WHEN SOM.order_item_code LIKE('%BL%') THEN 4")
            .AppendLine("  ELSE 0")
            .AppendLine("  END as koguchi_su	")
            .AppendLine("FROM [dbo].[t_sales_order_header] SOH")
            .AppendLine("INNER JOIN (SELECT [SF_ID]")
            .AppendLine("  ,[name]")
            .AppendLine("  ,[bumon_code]")
            .AppendLine("  ,[zumen_no]")
            .AppendLine("  ,[jyucyu_no]")
            .AppendLine("  ,[bumon_code] +'-'+ [jyucyu_no] as sf_order_no")
            .AppendLine("  ,account_name")
            .AppendLine("FROM [FPI_Works].[dbo].[tbl_t_ex_bukken_copy]) W_EBC ")
            .AppendLine("ON SOH.sf_order_no = W_EBC.sf_order_no ")
            .AppendLine("INNER JOIN [t_sales_order_meisai] SOM ON SOH.sales_order_no = SOM.sales_order_no")
            .AppendLine("INNER JOIN t_haisha H ON SOH.haisha_no = H.haisha_no")
            .AppendLine("WHERE H.delivery_type = 'P' -- パパネッツのみ")
            .AppendLine("AND RTRIM(LTRIM(SOM.order_item_code)) <> ''	")
            .AppendLine("AND  H.haisha_no = @REPLACE    --画面入力.配車No")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FL015用_帳票_パパネッツ用ラベルクエリ生成メソッド
    ''' ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFL015Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct")
            .AppendLine("  SOH.sf_order_no")
            .AppendLine(", SOH.shukkasaki_name	")
            .AppendLine(", CONVERT(nvarchar,SOH.shukka_date,111) as shukka_date")
            .AppendLine(", W_EBC.name")
            .AppendLine(", W_EBC.jyucyu_no")
            .AppendLine(", W_EBC.[bumon_code]")
            .AppendLine(", W_EBC.account_name")
            .AppendLine(", CASE")
            .AppendLine("      WHEN SOM.order_item_code LIKE('%XT%') THEN 5")
            .AppendLine("      WHEN SOM.order_item_code LIKE('%VT%') THEN 5")
            .AppendLine("      WHEN SOM.order_item_code LIKE('%BL%') THEN 4")
            .AppendLine("  ELSE 0")
            .AppendLine("  END as koguchi_su	")
            .AppendLine("FROM [dbo].[t_sales_order_header] SOH")
            .AppendLine("INNER JOIN (SELECT [SF_ID]")
            .AppendLine("  ,[name]")
            .AppendLine("  ,[bumon_code]")
            .AppendLine("  ,[zumen_no]")
            .AppendLine("  ,[jyucyu_no]")
            .AppendLine("  ,[bumon_code] +'-'+ [jyucyu_no] as sf_order_no")
            .AppendLine("  ,account_name")
            .AppendLine("FROM [FPI_Works].[dbo].[tbl_t_ex_bukken_copy]) W_EBC ")
            .AppendLine("ON SOH.sf_order_no = W_EBC.sf_order_no ")
            .AppendLine("INNER JOIN [t_sales_order_meisai] SOM ON SOH.sales_order_no = SOM.sales_order_no")
            .AppendLine("INNER JOIN t_haisha H ON SOH.haisha_no = H.haisha_no")
            .AppendLine("WHERE H.delivery_type = 'P' -- パパネッツのみ")
            .AppendLine("AND RTRIM(LTRIM(SOM.order_item_code)) <> ''	")
            .AppendLine("AND  H.haisha_no = @REPLACE    --画面入力.配車No")
        End With

        Return query
    End Function

End Class
