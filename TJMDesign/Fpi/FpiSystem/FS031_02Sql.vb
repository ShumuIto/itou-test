Public Class FS031_02Sql

    ''' <summary>
    ''' FS031_02 出庫依頼画面 工程コンボボックス用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_02KouteiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT koutei_id")
            .AppendLine(",      koutei_name")
            .AppendLine("FROM dbo.m_koutei")
            .AppendLine("WHERE genban_shukko_flag <> 0")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_02 出庫依頼画面 商材コンボボックス用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_02ShouzaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT shouzai_code")
            .AppendLine(",      shouzai_name")
            .AppendLine("FROM dbo.m_genban_shouzai")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_02 出庫依頼画面 選択済み表示エリア取得SQL
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_02SentakuSumiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT GIM.item_no    -- 品目コード")
            .AppendLine(",      GIM.item_name  -- 品目名")
            .AppendLine(",      GIM.qty        -- 数量")
            .AppendLine(",      '枚' AS tanni  -- 単位")
            .AppendLine(",      GIM.yusenjun   -- 優先順")
            .AppendLine("FROM dbo.t_genban_irai_header GIH")
            .AppendLine("INNER JOIN dbo.t_genban_irai_meisai GIM ON GIH.cut_date = GIM.cut_date")
            .AppendLine("                                       AND GIH.cut_cycle = GIM.cut_cycle")
            .AppendLine("WHERE GIH.cut_date     = '@REPLACE01'")
            .AppendLine("AND   GIH.cut_cycle    = '@REPLACE02'")
            .AppendLine("AND   GIH.nounyu_date  = '@REPLACE03'")
            .AppendLine("AND   GIH.nounyu_cycle = '@REPLACE04'")
            .AppendLine("AND   GIM.shouzai_code = '@REPLACE05'")
            .AppendLine("AND   GIM.koutei_id    = '@REPLACE06'")
            .AppendLine("AND   GIM.kinkyu_shukko_flag @REPLACE07 '1'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_02 出庫依頼画面 原板マスタ取得SQL
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_02GenbanMasterQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT G.item_no       -- 品目コード")
            .AppendLine(",      item_name       -- 品名")
            .AppendLine(",      T               -- 厚さ")
            .AppendLine(",      qty_palette     -- ブック単位")
            .AppendLine(",      G.shouzai_code  -- 商材")
            .AppendLine(",      GS.yusenjun     -- 商材 優先順")
            .AppendLine(",      yusenjun_1      -- 優先順_1")
            .AppendLine("FROM dbo.m_genban G")
            .AppendLine("INNER JOIN dbo.m_genban_disp_koutei GDK ON GDK.item_no = G.item_no")
            .AppendLine("                                       AND GDK.koutei_id = '@REPLACE01'")
            .AppendLine("INNER JOIN dbo.m_genban_shouzai GS ON G.shouzai_code = GS.shouzai_code")
            .AppendLine("WHERE GDK.disp_kbn @REPLACE02")

            '20230323 修正依頼対応　条件を追加しました。
            .AppendLine("AND G.shouzai_code = '@REPLACE03'")
            .AppendLine("ORDER BY G.item_name")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_02 出庫依頼画面 選択済み商材取得SQL
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_02SentakuShozaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            '.AppendLine("SELECT GS.shouzai_name")
            '.AppendLine(",      CAST(SUM(ISNULL(GIM.qty,0)) AS VARCHAR)+'枚' AS qty")
            '.AppendLine("FROM dbo.m_genban_shouzai GS")
            '.AppendLine("LEFT JOIN dbo.t_genban_irai_meisai GIM ON GS.shouzai_code = GIM.shouzai_code")
            '.AppendLine("LEFT JOIN dbo.t_genban_irai_header GIH ON GIH.cut_date  = GIM.cut_date")
            '.AppendLine("                                      AND GIH.cut_cycle = GIM.cut_cycle")
            '.AppendLine("                                      AND GIH.cut_date     = '@REPLACE01'")
            '.AppendLine("                                      AND GIH.cut_cycle    = '@REPLACE02'")
            '.AppendLine("                                      AND GIH.nounyu_date  = '@REPLACE03'")
            '.AppendLine("                                      AND GIH.nounyu_cycle = '@REPLACE04'")
            '.AppendLine("                                      AND GIM.koutei_id    = '@REPLACE05'")
            '.AppendLine("GROUP BY GS.shouzai_name")

            '20230323 修正依頼対応　SQL文を指定されたものに変更しました。
            .AppendLine("SELECT GS.shouzai_name,")
            .AppendLine("CAST(SUM(ISNULL(GIM.qty, 0)) As VARCHAR)+'枚' AS qty")
            .AppendLine("From dbo.m_genban_shouzai GS")
            .AppendLine("Left Join(select GIM2.* from dbo.t_genban_irai_meisai GIM2")
            .AppendLine("INNER Join dbo.t_genban_irai_header GIH ON GIH.cut_date  = GIM2.cut_date")
            .AppendLine("                                       And GIH.cut_cycle = GIM2.cut_cycle")
            .AppendLine("                                       And GIH.cut_date       ='@REPLACE01'")
            .AppendLine("                                       And GIH.cut_cycle      ='@REPLACE02'")
            .AppendLine("                                       And GIH.nounyu_date    ='@REPLACE03'")
            .AppendLine("                                       And GIH.nounyu_cycle   ='@REPLACE04'")
            .AppendLine("                                       And GIM2.koutei_id     ='@REPLACE05') GIM")
            .AppendLine("On GS.shouzai_code = GIM.shouzai_code	")
            .AppendLine("GROUP BY GS.shouzai_name 			")

        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_02 出庫依頼画面 原板依頼ヘッダ登録確認SQL
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_02GetGIHCountQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT count(*) AS cnt")
            .AppendLine("FROM dbo.t_genban_irai_header")
            .AppendLine("WHERE cut_date  = '@REPLACE01'")
            .AppendLine("AND   cut_cycle = '@REPLACE02'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 原板依頼ヘッダーのINSERT文
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_02InsertGIHQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO dbo.t_genban_irai_header (")
            .AppendLine("    cut_date")
            .AppendLine(",   cut_cycle")
            .AppendLine(",   nounyu_date")
            .AppendLine(",   nounyu_cycle")
            .AppendLine(",   kanryo_flag")
            .AppendLine(",   csv_output_flag")
            .AppendLine(",   creation_time")
            .AppendLine(",   creation_user_id")
            .AppendLine(") VALUES (")
            .AppendLine("    '@REPLACE01'")
            .AppendLine(",   '@REPLACE02'")
            .AppendLine(",   '@REPLACE03'")
            .AppendLine(",   '@REPLACE04'")
            .AppendLine(",   '0'")
            .AppendLine(",   '0'")
            .AppendLine(",   '@REPLACE05'")
            .AppendLine(",   '@REPLACE06'")
            .AppendLine(")")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 原板依頼明細のDELETE文
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_02DeleteGIMQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("DELETE FROM dbo.t_genban_irai_meisai")
            .AppendLine("WHERE cut_date     = '@REPLACE01'")
            .AppendLine("AND   cut_cycle    = '@REPLACE02'")
            .AppendLine("AND   shouzai_code = '@REPLACE03'")
            .AppendLine("AND   koutei_id    = '@REPLACE04'")
            .AppendLine("AND   kinkyu_shukko_flag = '@REPLACE05'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 原板依頼明細のINSERT文
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_02InsertGIMQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO dbo.t_genban_irai_meisai (")
            .AppendLine("    cut_date")
            .AppendLine(",   cut_cycle")
            .AppendLine(",   shouzai_code")
            .AppendLine(",   kinkyu_shukko_flag")
            .AppendLine(",   kinkyu_shukko_yusenjun")
            .AppendLine(",   yusenjun")
            .AppendLine(",   koutei_id")
            .AppendLine(",   koutei_name")
            .AppendLine(",   item_no")
            .AppendLine(",   item_name")
            .AppendLine(",   qty")
            .AppendLine(",   creation_time")
            .AppendLine(",   creation_user_id")
            .AppendLine(") VALUES (")
            .AppendLine("    '@REPLACE01'")
            .AppendLine(",   '@REPLACE02'")
            .AppendLine(",   '@REPLACE03'")
            .AppendLine(",   '@REPLACE04'")
            .AppendLine(",    @REPLACE05")
            .AppendLine(",    @REPLACE06")
            .AppendLine(",   '@REPLACE07'")
            .AppendLine(",   '@REPLACE08'")
            .AppendLine(",   '@REPLACE09'")
            .AppendLine(",   '@REPLACE10'")
            .AppendLine(",    @REPLACE11")
            .AppendLine(",   '@REPLACE12'")
            .AppendLine(",   '@REPLACE13'")
            .AppendLine(")")
        End With

        Return query
    End Function

End Class
