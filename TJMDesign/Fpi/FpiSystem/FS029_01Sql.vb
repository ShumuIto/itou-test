Public Class FS029_01Sql

    ''' <summary>
    ''' FS029_01製品外注検討用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFS029_01Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT CAST(0 as bit) AS checkval")
            .AppendLine(",      MAX(SOM.gaichu_houshin) AS shorival")
            .AppendLine(",      SOH.sales_order_no")
            .AppendLine(",      SOH.tenpo_name")
            .AppendLine(",      SOH.order_subject")
            .AppendLine(",      SUM(SOM.order_qty) AS suryo")
            .AppendLine(",      SOH.shukka_date")
            .AppendLine("FROM dbo.t_sales_order_meisai SOM")
            .AppendLine("INNER JOIN dbo.t_sales_order_header SOH ON (SOM.sales_order_no = SOH.sales_order_no)")
            .AppendLine("WHERE 1=1")
            .AppendLine("@REPLACE01")
            .AppendLine("@REPLACE02")
            .AppendLine("GROUP BY SOH.sales_order_no")
            .AppendLine(",      SOH.tenpo_name")
            .AppendLine(",      SOH.order_subject")
            .AppendLine(",      SOH.shukka_date")
            .AppendLine("ORDER BY SOH.shukka_date, SOH.sales_order_no")
        End With

        Return query

    End Function

    ''' <summary>
    ''' 処理済みの件数を取得する
    ''' </summary>
    ''' <returns></returns>
    Public Function SelectFS029_01ShorisumiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ISNULL(SUM(SOM.order_qty),0) AS suryo")
            .AppendLine("FROM dbo.t_sales_order_meisai SOM")
            .AppendLine("INNER JOIN dbo.t_sales_order_header SOH ON (SOM.sales_order_no = SOH.sales_order_no)")
            .AppendLine("@REPLACE01")
            .AppendLine("And   SOM.gaichu_houshin = 1")
        End With

        Return query

    End Function

    ''' <summary>
    ''' 未処理の件数を取得する
    ''' </summary>
    ''' <returns></returns>
    Public Function SelectFS029_01MishoriQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("Select ISNULL(SUM(SOM.order_qty),0) As suryo")
            .AppendLine("FROM dbo.t_sales_order_meisai SOM")
            .AppendLine("INNER JOIN dbo.t_sales_order_header SOH On (SOM.sales_order_no = SOH.sales_order_no)")
            .AppendLine("@REPLACE01")
            .AppendLine("And   SOM.gaichu_houshin = 9")
        End With

        Return query

    End Function

    ''' <summary>
    ''' 受注残明細.外注方針の更新
    ''' </summary>
    ''' <returns></returns>
    Public Function UpdateFS029_01GaichuHoshinQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE dbo.t_sales_order_meisai")
            .AppendLine("Set gaichu_houshin      = '@REPLACE01'")
            .AppendLine(",   last_update_time    = '@REPLACE02'")
            .AppendLine(",   last_update_user_id = '@REPLACE03'")
            .AppendLine("WHERE gaichu_kubun IN (1,2)")
            .AppendLine("AND   sales_order_no = '@REPLACE00'")
        End With

        Return query

    End Function

End Class
