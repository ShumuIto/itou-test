Public Class FS020_01Sql
    ''' <summary>
    ''' FS020_01入力情報用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS020_01GetOrderNo() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT DISTINCT ")
            .AppendLine("  h.sales_order_no ")
            .AppendLine(" ,h.sf_order_no ")
            .AppendLine(" ,m.order_item_code ")
            .AppendLine(" ,s.ek_no ")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_sales_order_header h")
            .AppendLine("  ON s.sales_order_no = h.sales_order_no")
            .AppendLine("INNER JOIN t_sales_order_meisai m")
            .AppendLine("  ON s.sales_order_no = m.sales_order_no")
            .AppendLine("WHERE s.order_no = @REPLACE")
            .AppendLine("AND m.order_item_code<>''")
            .AppendLine("ORDER BY m.order_item_code")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS001_01入力情報用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS001_01GetTranCount() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  terminal_id,field_name,field_value ")
            .AppendLine("FROM t_user_transaction_log")
            .AppendLine("WHERE terminal_id = @REPLACE0")
            .AppendLine("AND field_name = 'order_status'")
            .AppendLine("AND field_value = @REPLACE1")
            .AppendLine("AND update_time BETWEEN @REPLACE2 AND @REPLACE3")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS001_01入力情報用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS001_01GetOrderNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  order_no,")
            .AppendLine("  oya_order_no,")
            .AppendLine("  order_status,")
            .AppendLine("  last_update_time,")
            .AppendLine("  last_update_user_id,")
            .AppendLine("  sales_order_no")
            .AppendLine("FROM t_seizo_order")
            .AppendLine("WHERE order_no = @REPLACE")
        End With

        Return query
    End Function

    Public Function CreateFS001_01GetCCBexQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT TOP 1 * ")
            .AppendLine("FROM t_seizo_order s")
            .AppendLine("INNER JOIN t_user_transaction_log ut")
            .AppendLine("  ON s.order_no = ut.key_value")
            .AppendLine("WHERE sales_order_no IN (")
            .AppendLine("  SELECT sales_order_no")
            .AppendLine("    FROM t_seizo_order s2")
            .AppendLine("   WHERE s2.order_no = @REPLACE1")
            .AppendLine("   )")
            .AppendLine("  AND s.bumon_code IN (")
            .AppendLine("    '0022'")
            .AppendLine("   ,'0023'")
            .AppendLine("        )")
            .AppendLine(" AND ut.field_name = 'order_status'")
            .AppendLine(" AND ut.field_value = '20'")
            .AppendLine(" AND ut.terminal_id = @REPLACE2")
            .AppendLine(" AND s.order_no <> @REPLACE1")
            .AppendLine(" AND CONVERT(DATE, ut.update_time) = CONVERT(DATE, GETDATE())")
        End With

        Return query
    End Function

End Class
