Public Class FS024_01Sql


    ''' <summary>
    ''' FR028用_帳票_シンクピッキングリスト クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFR028Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("    CONVERT(varchar, CD.seisan_date, 111) AS seisan_date           --生産日")
            .AppendLine("  , CD.wt_daisha_no + '-' + CD.[chakkoujun_no] AS chakkoujun_no   -- 着工順")
            .AppendLine("  , PLD.store_no                                  -- ストアNo")
            .AppendLine("  , S.item_no                                     -- 品目コード")
            .AppendLine("  , S.sink_no as item_name                        -- 品名")
            .AppendLine("  , WIO.order_no                                  -- ワークトップオーダーNo")
            .AppendLine("  , '' AS order_no_cd                             --オーダーNo_バーコード用")
            .AppendLine("  ,SOH.tenban_zumen_no as cad_drawing_no          -- 天板図面番号")
            .AppendLine("  , CONVERT(varchar,FLOOR(PLD.picking_qty)) as picking_qty ")
            .AppendLine("  ,'' as sink_order_no                            -- シンクオーダーNo ")
            .AppendLine("  ,'' as sink_order_no_cd                         -- シンクオーダーNo バーコード")
            .AppendLine("  ,SO.ek_no as sink_EKNo                                -- EKNo ")
            .AppendLine("  ,'' as sink_item_no                             -- シンク品目コード ")
            .AppendLine("  ,SOH.order_subject as  sink_item_name                           -- シンク品名 ")
            .AppendLine("FROM")
            .AppendLine("  t_chakkoujun_data CD ")
            .AppendLine(" INNER JOIN t_worktop_info_ko WIK ")
            .AppendLine("   ON CD.order_no = WIK.order_no")
            .AppendLine(" INNER JOIN t_seizo_order SO ")
            .AppendLine("   ON SO.order_no = WIK.order_no")
            .AppendLine(" INNER JOIN t_worktop_info_oya WIO ")
            .AppendLine("   ON SO.oya_order_no = WIO.order_no")
            .AppendLine(" LEFT JOIN t_picking_list_data PLD ")
            .AppendLine("   ON CD.order_no = PLD.order_no")
            .AppendLine(" INNER JOIN m_sink S ")
            .AppendLine("   ON WIO.sink_1 = S.sink_no")
            .AppendLine(" INNER Join t_sales_order_header SOH ")
            .AppendLine("   On SOH.sales_order_no = SO.sales_order_no ")
            .AppendLine("WHERE")
            .AppendLine(" CD.seisan_date = @REPLACE")
            .AppendLine(" order by CD.[chakkoujun_no] ")
        End With

        Return query
    End Function


End Class
