Public Class FS026_01Sql


    ''' <summary>
    ''' FS026_01 購買オーダー修正 受注番号一覧用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_01_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("    --同じ受注番号、同じ仕入先で未が残っていたら未、残っていなかったら済")
            .AppendLine("    CASE ")
            .AppendLine("        WHEN (")
            .AppendLine("                SELECT count(*)")
            .AppendLine("                FROM t_koubai_order_modify k2")
            .AppendLine("                WHERE k2.sales_order_no = k.sales_order_no")
            .AppendLine("                    AND k2.shiiresaki_code = k.shiiresaki_code")
            .AppendLine("                    AND STATUS = 0")
            .AppendLine("                ) = 0")
            .AppendLine("            THEN '済'")
            .AppendLine("        ELSE '未'")
            .AppendLine("        END                       AS jokyo")
            .AppendLine("    , k.sales_order_no            AS sales_order_no")
            .AppendLine("    , tenpo_name                  AS tenpo_name")
            .AppendLine("    , sf_order_no                 AS sf_order_no")
            .AppendLine("    , name                        AS name")
            .AppendLine("    , datepart(week, shukka_date) AS shukka_week --ISO式にする時はweekをiso_weekに変更する")
            .AppendLine("    , shukka_date                 AS shukka_date")
            .AppendLine("    , order_subject               AS order_subject")
            .AppendLine("    , line_color_name             AS line_color_name")
            .AppendLine("FROM t_koubai_order_modify k")
            .AppendLine("LEFT JOIN t_sales_order_header s")
            .AppendLine("    ON k.sales_order_no = s.sales_order_no")
            .AppendLine("LEFT JOIN m_shiiresaki")
            .AppendLine("    ON shiiresaki_code = code")
            .AppendLine("LEFT JOIN m_line_color c")
            .AppendLine("    ON s.line_code = c.line_code")
            .AppendLine("        AND s.line_color_no = c.line_color_no")
            .AppendLine("@REPLACE")
            .AppendLine("GROUP BY STATUS")
            .AppendLine("    , k.sales_order_no")
            .AppendLine("    , k.shiiresaki_code")
            .AppendLine("    , tenpo_name")
            .AppendLine("    , sf_order_no")
            .AppendLine("    , name")
            .AppendLine("    , datepart(week, shukka_date)")
            .AppendLine("    , shukka_date")
            .AppendLine("    , order_subject")
            .AppendLine("    , line_color_name")
            .AppendLine("ORDER BY k.sales_order_no")
            .AppendLine("    , k.shiiresaki_code")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS026_01 購買オーダー修正 受注番号一覧画面 仕入先コンボボックス用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_01ShiiresakiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct")
            .AppendLine("       KOM.shiiresaki_code as code")
            .AppendLine(",      KOM.shiiresaki_code + ' ' + S.name as code_name")
            .AppendLine("FROM dbo.t_koubai_order_modify KOM")
            .AppendLine("LEFT JOIN m_shiiresaki S ON (KOM.shiiresaki_code = S.code)")
            .AppendLine("ORDER BY KOM.shiiresaki_code")
        End With

        Return query
    End Function

End Class
