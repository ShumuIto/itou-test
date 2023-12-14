Public Class FS031_04Sql

    ''' <summary>
    ''' FS031_04 出庫依頼画面 工程コンボボックス用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04KouteiQuery() As Text.StringBuilder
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
    ''' FS031_04 出庫依頼画面 商材コンボボックス用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04ShouzaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT shouzai_code")
            .AppendLine(",      shouzai_name")
            .AppendLine("FROM dbo.m_genban_shouzai")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_04 出庫依頼画面 選択済み表示エリア取得SQL
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04SentakuSumiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT GBIM.item_no      -- 品目コード")
            .AppendLine(",      GBIM.item_name    -- 品目名")
            .AppendLine(",      GBIM.qty          -- 数量")
            .AppendLine(",      'ブック' AS tanni -- 単位")
            .AppendLine("FROM dbo.t_genban_book_irai_header GBIH")
            .AppendLine("INNER JOIN dbo.t_genban_book_irai_meisai GBIM ON GBIH.nounyu_date = GBIM.nounyu_date")
            .AppendLine("                                             AND GBIH.nounyu_cycle = GBIM.nounyu_cycle")
            .AppendLine("WHERE GBIH.nounyu_date  = '@REPLACE01'")
            .AppendLine("AND   GBIH.nounyu_cycle = '@REPLACE02'")
            .AppendLine("AND   GBIM.shouzai_code = '@REPLACE03'")
            .AppendLine("AND   GBIM.koutei_id    = '@REPLACE04'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_04 出庫依頼画面 原板マスタ取得SQL
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04GenbanMasterQuery() As Text.StringBuilder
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
            .AppendLine("AND   G.shouzai_code = '@REPLACE03'")
            .AppendLine("ORDER BY G.item_name")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_04 出庫依頼画面 選択済み商材取得SQL
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04SentakuShozaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT GS.shouzai_name")
            .AppendLine(",      CAST(SUM(ISNULL(GBIM.qty,0)) AS VARCHAR)+'ブック' AS qty")
            .AppendLine("FROM dbo.m_genban_shouzai GS")
            .AppendLine("LEFT JOIN (select GBIM2.* from dbo.t_genban_book_irai_meisai GBIM2")
            .AppendLine("           INNER JOIN dbo.t_genban_book_irai_header GBIH ON GBIH.nounyu_date  = GBIM2.nounyu_date")
            .AppendLine("                                                        AND GBIH.nounyu_cycle = GBIM2.nounyu_cycle")
            .AppendLine("                                                        AND GBIH.nounyu_date  = '@REPLACE01'")
            .AppendLine("                                                        AND GBIH.nounyu_cycle = '@REPLACE02'")
            .AppendLine("                                                        AND GBIM2.koutei_id   = '@REPLACE03') GBIM ON GS.shouzai_code = GBIM.shouzai_code")
            .AppendLine("GROUP BY GS.shouzai_name")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_04 出庫依頼画面 原板ブック依頼ヘッダ登録確認SQL
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04GetGBIHCountQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT count(*) AS cnt")
            .AppendLine("FROM dbo.t_genban_book_irai_header")
            .AppendLine("WHERE nounyu_date  = '@REPLACE01'")
            .AppendLine("AND   nounyu_cycle = '@REPLACE02'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 原板ブック依頼ヘッダーのINSERT文
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04InsertGBIHQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO dbo.t_genban_book_irai_header (")
            .AppendLine("    nounyu_date")
            .AppendLine(",   nounyu_cycle")
            .AppendLine(",   kanryo_flag")
            .AppendLine(",   csv_output_flag")
            .AppendLine(",   creation_time")
            .AppendLine(",   creation_user_id")
            .AppendLine(") VALUES (")
            .AppendLine("    '@REPLACE01'")
            .AppendLine(",   '@REPLACE02'")
            .AppendLine(",   '0'")
            .AppendLine(",   '0'")
            .AppendLine(",   '@REPLACE03'")
            .AppendLine(",   '@REPLACE04'")
            .AppendLine(")")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 原板ブック依頼明細のDELETE文
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04DeleteGBIMQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("DELETE FROM dbo.t_genban_book_irai_meisai")
            .AppendLine("WHERE nounyu_date  = '@REPLACE01'")
            .AppendLine("AND   nounyu_cycle = '@REPLACE02'")
            .AppendLine("AND   shouzai_code = '@REPLACE03'")
            .AppendLine("AND   koutei_id    = '@REPLACE04'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 原板ブック依頼明細のINSERT文
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04InsertGBIMQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO dbo.t_genban_book_irai_meisai (")
            .AppendLine("    nounyu_date")
            .AppendLine(",   nounyu_cycle")
            .AppendLine(",   shouzai_code")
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
            .AppendLine(",   '@REPLACE05'")
            .AppendLine(",   '@REPLACE06'")
            .AppendLine(",   '@REPLACE07'")
            .AppendLine(",    @REPLACE08")
            .AppendLine(",   '@REPLACE09'")
            .AppendLine(",   '@REPLACE10'")
            .AppendLine(")")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 出庫依頼データ(原板依頼CSV登録用)の取得クエリ
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04ShukkoDataQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT CONVERT(nvarchar,GBIH.nounyu_date,112) AS nounyu_date  -- 納入日")
            .AppendLine(",      GBIH.nounyu_cycle  -- 納入サイクル")
            .AppendLine(",      GBIM.koutei_id     -- 工程ID")
            .AppendLine(",      GBIM.koutei_name   -- 工程名")
            .AppendLine(",      GBIM.item_no       -- 品目コード")
            .AppendLine(",      GBIM.item_name     -- 品目名")
            .AppendLine(",      GBIM.qty           -- 数量")
            .AppendLine(",      M.zumen_no         -- 寸法")
            .AppendLine("FROM dbo.t_genban_book_irai_meisai GBIM")
            .AppendLine("INNER JOIN dbo.t_genban_book_irai_header GBIH ON GBIM.nounyu_date = GBIH.nounyu_date")
            .AppendLine("                                                 AND GBIM.nounyu_cycle = GBIH.nounyu_cycle")
            .AppendLine("INNER JOIN dbo.m_genban M ON GBIM.item_no = M.item_no")
            .AppendLine("WHERE GBIH.nounyu_date  = '@REPLACE01'")
            .AppendLine("AND   GBIH.nounyu_cycle = '@REPLACE02'")
            .AppendLine("ORDER BY GBIM.item_no")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 原板依頼CSVのINSERT文
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_04InsertGenbanIraiCSVQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO dbo.t_genban_irai_csv (")
            .AppendLine("    irai_id,")
            .AppendLine("    kinkyu_shukko_flag,")
            .AppendLine("    kinkyu_shukko_yusenjun,")
            .AppendLine("    yusenjun,")
            .AppendLine("    koutei_id,")
            .AppendLine("    koutei_name,")
            .AppendLine("    item_no,")
            .AppendLine("    item_name,")
            .AppendLine("    qty,")
            .AppendLine("    cut_date,")
            .AppendLine("    cut_cycle,")
            .AppendLine("    nounyu_date,")
            .AppendLine("    nounyu_cycle,")
            .AppendLine("    book_no,")
            .AppendLine("    gokei_book_qty,")
            .AppendLine("    tsumikomi_jun,")
            .AppendLine("    cut_jun,")
            .AppendLine("    creation_time,")
            .AppendLine("    creation_user_id")
            .AppendLine(") VALUES (")
            .AppendLine("    '@REPLACE01',")
            .AppendLine("    null,")
            .AppendLine("    null,")
            .AppendLine("    0,")
            .AppendLine("    '@REPLACE02',")
            .AppendLine("    '@REPLACE03',")
            .AppendLine("    '@REPLACE04',")
            .AppendLine("    '@REPLACE05',")
            .AppendLine("     @REPLACE06,")
            .AppendLine("    '',")
            .AppendLine("    '',")
            .AppendLine("    '@REPLACE07',")
            .AppendLine("    '@REPLACE08',")
            .AppendLine("    '@REPLACE09',")
            .AppendLine("    '@REPLACE10',")
            .AppendLine("    0,")
            .AppendLine("    0,")
            .AppendLine("    GETDATE(),")
            .AppendLine("    '@REPLACE11'")
            .AppendLine(")")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 出庫依頼書用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFR031Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT CONVERT(nvarchar,GBIH.nounyu_date,111) AS nounyu_date -- 納入日")
            .AppendLine(",      GBIH.nounyu_cycle                 -- 納入サイクル")
            .AppendLine(",      GBIM.item_no                      -- 品目コード")
            .AppendLine(",      GBIM.item_name                    -- 品目名")
            .AppendLine(",      M.zumen_no                        -- 図面番号")
            .AppendLine(",      GBIM.qty * M.qty_palette AS maisu -- 枚数")
            .AppendLine(",      GBIM.qty                          -- 出庫数")
            .AppendLine("FROM dbo.t_genban_book_irai_meisai GBIM")
            .AppendLine("INNER JOIN dbo.t_genban_book_irai_header GBIH ON GBIM.nounyu_date = GBIH.nounyu_date")
            .AppendLine("                                             AND GBIM.nounyu_cycle = GBIH.nounyu_cycle")
            .AppendLine("INNER JOIN dbo.m_genban M ON GBIM.item_no = M.item_no")
            .AppendLine("WHERE GBIH.nounyu_date  = '@REPLACE01'")
            .AppendLine("  AND GBIH.nounyu_cycle = '@REPLACE02'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 現品票帳票仕様書用
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFR032Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT irai_id")
            .AppendLine(",      K.koutei_id")
            .AppendLine(",      CONVERT(NVARCHAR, CONVERT(DATE,nounyu_date), 111) AS nounyu_date -- ①納入日")
            .AppendLine(",      nounyu_cycle     -- ②納入サイクル")
            .AppendLine(",      K.building       -- ③棟名")
            .AppendLine(",      K.koutei_name    -- ④工程名")
            .AppendLine(",      M.item_name      -- ⑤品名")
            .AppendLine(",      M.zumen_no       -- ⑥図面番号")
            .AppendLine(",      M.item_no        -- ⑦品番")
            .AppendLine(",      '' as item_no_BC -- ⑧品番バーコード用")
            .AppendLine(",      book_no          -- ⑨ブックNo")
            .AppendLine(",      gokei_book_qty   -- ⑩合計ブック数")
            .AppendLine(",      '' as irai_id_QR -- ⑪合計ブック数")
            .AppendLine("FROM dbo.t_genban_irai_csv GIC")
            .AppendLine("INNER JOIN dbo.m_genban M ON GIC.item_no = M.item_no")
            .AppendLine("INNER JOIN dbo.m_koutei K ON GIC.koutei_id = K.koutei_id")
            .AppendLine("WHERE GIC.nounyu_date = '@REPLACE01'")
            .AppendLine("AND   GIC.nounyu_cycle = '@REPLACE02'")
            .AppendLine("ORDER BY irai_id")
        End With

        Return query
    End Function

End Class
