Public Class FS026_02Sql

    ''' <summary>
    ''' FS026_02 購買オーダー修正 受注番号一覧用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_02_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT k.sales_order_no  AS sales_order_no")
            .AppendLine("    , tenpo_name         AS tenpo_name")
            .AppendLine("    , sf_order_no        AS sf_order_no")
            .AppendLine("    , shiiresaki_code    AS shiiresaki_code")
            .AppendLine("    , name               AS name")
            .AppendLine("    , datepart(week, shukka_date) AS shukka_week --ISO式にする時はweekをiso_weekに変更する --出荷週")
            .AppendLine("    , shukka_date        AS shukka_date")
            .AppendLine("    , order_subject      AS order_subject")
            .AppendLine("    , line_color_name    AS line_color_name")
            .AppendLine("    , nounyu_date        AS nounyu_date")
            .AppendLine("    , header_bikou       AS header_bikou")
            .AppendLine("    , koutei_bunrui_code AS koutei_bunrui_code")
            .AppendLine("    , CASE ")
            .AppendLine("        WHEN STATUS = 0")
            .AppendLine("            THEN '未'")
            .AppendLine("        ELSE '済'")
            .AppendLine("        END              AS jokyo")
            .AppendLine("    , k.sales_order_gyo  AS sales_order_gyo")
            .AppendLine("    , k.item_no          AS item_no")
            .AppendLine("    , k.item_name        AS item_name")
            .AppendLine("    , k.sunpou_shiyou    AS sunpou_shiyou")
            .AppendLine("    , k.order_qty        AS order_qty")
            .AppendLine("    , meisai_bikou       AS meisai_bikou")
            .AppendLine("    , unit_price         AS unit_price")
            .AppendLine("    , rtrim(comment_1) + comment_2 AS comment")
            .AppendLine("    , ek_no              AS ek_no")
            .AppendLine("    , k.seq              AS seq")
            .AppendLine("    , k.r3_koubai_order_no              AS r3_koubai_order_no")
            .AppendLine("    , k.r3_koubai_order_gyo              AS r3_koubai_order_gyo")
            .AppendLine("FROM t_koubai_order_modify k")
            .AppendLine("LEFT JOIN t_sales_order_header s")
            .AppendLine("    ON k.sales_order_no = s.sales_order_no")
            .AppendLine("LEFT JOIN t_sales_order_meisai sm")
            .AppendLine("    ON k.sales_order_no = sm.sales_order_no")
            .AppendLine("        AND k.sales_order_gyo = sm.sales_order_gyo")
            .AppendLine("LEFT JOIN m_shiiresaki")
            .AppendLine("    ON shiiresaki_code = code")
            .AppendLine("LEFT JOIN m_line_color c")
            .AppendLine("    ON s.line_code = c.line_code")
            .AppendLine("        AND s.line_color_no = c.line_color_no")
            .AppendLine("@REPLACE")
            .AppendLine("ORDER BY k.sales_order_no")
            .AppendLine("    , k.sales_order_gyo")
            .AppendLine("    , k.order_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS026_02 受注残データ明細の存在チェック用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_02_SalesOrderMeisaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT Count(*) AS rec_num")
            .AppendLine("FROM dbo.t_sales_order_meisai")
            .AppendLine("WHERE sales_order_no = '@REPLACE1'")
            .AppendLine("AND   sales_order_gyo = @REPLACE2")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS026_02 品目コードの存在チェック用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_02_ItemQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT item_name")
            .AppendLine(",      sunpou_shiyou")
            .AppendLine(",      item_type")
            .AppendLine("FROM dbo.m_item")
            .AppendLine("WHERE item_no = '@REPLACE1'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' コメント･EK番号取得(新規行の行番号入力時)
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_02_CommentQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT rtrim(comment_1) + comment_2 AS comment")
            .AppendLine(",      ek_no")
            .AppendLine("FROM dbo.t_sales_order_meisai")
            .AppendLine("WHERE sales_order_no  = '@REPLACE1'")
            .AppendLine("AND   sales_order_gyo = @REPLACE2")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS026_02 最期のINSERTで作成された購買オーダー修正レコードのseqを取得する
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_02_LastIdentityQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT @@IDENTITY AS last_identity")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 購買オーダー修正データ作成
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_02_InsKoubaiOrderModifyQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO t_koubai_order_modify (")
            .AppendLine("    order_no")
            .AppendLine(",   sales_order_no")
            .AppendLine(",   sales_order_gyo")
            .AppendLine(",   item_no")
            .AppendLine(",   item_name")
            .AppendLine(",   sunpou_shiyou")
            .AppendLine("@REPLACE07_1")
            .AppendLine(",   shiiresaki_code")
            .AppendLine(",   order_qty")
            .AppendLine(",   nounyu_date")
            .AppendLine(",   unit_price")
            .AppendLine(",   meisai_bikou")
            .AppendLine(",   header_bikou")
            .AppendLine(",   koutei_bunrui_code")
            .AppendLine(",   creation_time")
            .AppendLine(",   creation_user_id")
            .AppendLine(",   last_update_time")
            .AppendLine(",   last_update_user_id")
            .AppendLine(") VALUES (")
            .AppendLine("    '@REPLACE01'")
            .AppendLine(",   '@REPLACE02'")
            .AppendLine(",    @REPLACE03")
            .AppendLine(",   '@REPLACE04'")
            .AppendLine(",   '@REPLACE05'")
            .AppendLine(",   '@REPLACE06'")
            .AppendLine("@REPLACE07_2")
            .AppendLine(",   '@REPLACE08'")
            .AppendLine(",    @REPLACE09")
            .AppendLine(",   '@REPLACE10'")
            .AppendLine(",    @REPLACE11")
            .AppendLine(",   '@REPLACE12'")
            .AppendLine(",   '@REPLACE13'")
            .AppendLine(",   '@REPLACE14'")
            .AppendLine(",   '@REPLACE15'")
            .AppendLine(",   '@REPLACE16'")
            .AppendLine(",   '1900-01-01 00:00:00'")
            .AppendLine(",   ''")
            .AppendLine(")")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 購買オーダー修正データ更新
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_02_UpdKoubaiOrderModifyQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_koubai_order_modify")
            .AppendLine("   SET @REPLACE01          = @REPLACE02")
            .AppendLine("      ,last_update_time    = '@REPLACE03'")
            .AppendLine("      ,last_update_user_id = '@REPLACE04'")
            .AppendLine("WHERE seq = @REPLACE00")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 購買オーダー修正データ削除
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS026_02_DelKoubaiOrderModifyQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("DELETE FROM t_koubai_order_modify")
            .AppendLine("WHERE seq = @REPLACE0")
        End With

        Return query
    End Function
End Class
