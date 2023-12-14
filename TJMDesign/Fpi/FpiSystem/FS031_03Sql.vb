Public Class FS031_03Sql

    ''' <summary>
    ''' FS031_03 出庫依頼データ送信画面 出力状況確認
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_03ShutsuryokuKakuninQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT csv_output_flag")
            .AppendLine("FROM dbo.t_genban_irai_header")
            .AppendLine("WHERE cut_date  = '@REPLACE01'")
            .AppendLine("AND   cut_cycle = '@REPLACE02'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_03 出庫依頼データ送信画面 一覧データ
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_03IchiranQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            If True Then
                '設計書に記載のクエリ
                .AppendLine("SELECT GIM.koutei_name -- 工程名")
                .AppendLine(",      GS.shouzai_name -- 商材名")
                .AppendLine(",      sum(isnull(GIM.qty,0)) AS qty -- 枚数")
                .AppendLine("FROM dbo.m_genban_shouzai GS")
                .AppendLine("Left Join(select GIM2.* from dbo.t_genban_irai_meisai GIM2")
                .AppendLine("INNER Join dbo.t_genban_irai_header GIH ON GIH.cut_date  = GIM2.cut_date")
                .AppendLine("                                       And GIH.cut_cycle = GIM2.cut_cycle")
                .AppendLine("                                       And GIH.cut_date       ='@REPLACE01'")
                .AppendLine("                                       And GIH.cut_cycle      ='@REPLACE02') GIM")
                .AppendLine("On GS.shouzai_code = GIM.shouzai_code	")
                .AppendLine("GROUP BY GS.shouzai_name, GIM.koutei_name")
                .AppendLine("ORDER BY GIM.koutei_name")
            Else
                'カット日毎に出力したいのであれば↓
                .AppendLine("SELECT GI.koutei_name               -- 工程名")
                .AppendLine(",      GS.shouzai_name              -- 商材名")
                .AppendLine(",      sum(isnull(GI.qty,0)) AS qty -- 枚数")
                .AppendLine("FROM dbo.m_genban_shouzai GS")
                .AppendLine("LEFT JOIN (SELECT GIM.qty")
                .AppendLine("           ,      GIM.cut_date")
                .AppendLine("           ,      GIM.cut_cycle")
                .AppendLine("           ,      GIM.koutei_name")
                .AppendLine("           ,      GIM.shouzai_code")
                .AppendLine("           FROM dbo.t_genban_irai_meisai GIM")
                .AppendLine("           LEFT JOIN dbo.t_genban_irai_header GIH ON GIH.cut_date  = GIM.cut_date")
                .AppendLine("                                                 AND GIH.cut_cycle = GIM.cut_cycle")
                .AppendLine("           WHERE GIH.cut_date  = '@REPLACE01'")
                .AppendLine("           AND   GIH.cut_cycle = '@REPLACE02') GI ON GS.shouzai_code = GI.shouzai_code")
                .AppendLine("GROUP BY GS.shouzai_name, GI.koutei_name")
                .AppendLine("ORDER BY GS.shouzai_name")
            End If
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_03 出庫依頼データ送信画面 原板JIT対象工程の取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_03TaishoKouteiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT koutei_id")
            .AppendLine("FROM dbo.m_koutei")
            .AppendLine("WHERE genban_shukko_flag <> 0")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_03 出庫依頼データ送信画面 工程毎の出力依頼データを取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_03ShutsuryokuIraiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT CONVERT(nvarchar,GIH.cut_date,112) AS cut_date       -- カット日")
            .AppendLine(",      GIH.cut_cycle                                        -- カットサイクル")
            .AppendLine(",      CONVERT(nvarchar,GIH.nounyu_date,112) AS nounyu_date -- 納入日")
            .AppendLine(",      GIH.nounyu_cycle                                     -- 納入サイクル")
            .AppendLine(",      GIM.kinkyu_shukko_flag                               -- 緊急出庫フラグ")
            .AppendLine(",      GIM.kinkyu_shukko_yusenjun                           -- 緊急出庫優先順")
            .AppendLine(",      GIM.yusenjun                                         -- 優先順")
            .AppendLine(",      GIM.koutei_id                                        -- 工程ID")
            .AppendLine(",      GIM.koutei_name                                      -- 工程名")
            .AppendLine(",      GIM.item_no                                          -- 品目番号")
            .AppendLine(",      GIM.item_name                                        -- 品目名")
            .AppendLine(",      GIM.qty                                              -- 数量")
            .AppendLine(",      ISNULL(M.T,0) AS T                                   -- 1枚の厚さ")
            .AppendLine(",      MGS.yusenjun AS syouzai_yusenjun                     -- 商材優先順") '田村追加
            .AppendLine("FROM dbo.t_genban_irai_meisai GIM")
            .AppendLine("INNER JOIN dbo.t_genban_irai_header GIH ON GIM.cut_date = GIH.cut_date")
            .AppendLine("                                       AND GIM.cut_cycle = GIH.cut_cycle")
            .AppendLine("INNER JOIN dbo.m_genban M ON GIM.item_no = M.item_no")
            .AppendLine("INNER JOIN dbo.m_genban_shouzai MGS ON MGS.shouzai_code = M.shouzai_code")　'田村追加
            .AppendLine("WHERE GIH.cut_date  = '@REPLACE01'")
            .AppendLine("AND   GIH.cut_cycle = '@REPLACE02'")
            .AppendLine("AND   GIM.koutei_id = '@REPLACE03'")
            .AppendLine("ORDER BY GIM.kinkyu_shukko_flag desc, GIM.kinkyu_shukko_yusenjun asc, MGS.yusenjun , GIM.yusenjun asc")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_03 出庫依頼データ送信画面 t_genban_irai_csvのクリア
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_03DelGenbanIraiCsvQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("DELETE FROM dbo.t_genban_irai_csv")
            .AppendLine("WHERE cut_date  = '@REPLACE01'")
            .AppendLine("AND   cut_cycle = '@REPLACE02'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_03 出庫依頼データ送信画面 t_genban_irai_csvのINSERT
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_03InsGenbanIraiCsvQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO dbo.t_genban_irai_csv (")
            .AppendLine("    irai_id")
            .AppendLine(",   kinkyu_shukko_flag")
            .AppendLine(",   kinkyu_shukko_yusenjun")
            .AppendLine(",   syouzai_yusenjun") ' 田村追加 商材優先順
            .AppendLine(",   yusenjun")
            .AppendLine(",   koutei_id")
            .AppendLine(",   koutei_name")
            .AppendLine(",   item_no")
            .AppendLine(",   item_name")
            .AppendLine(",   item_T")　 ' 田村追加　厚さ
            .AppendLine(",   qty")
            .AppendLine(",   cut_date")
            .AppendLine(",   cut_cycle")
            .AppendLine(",   nounyu_date")
            .AppendLine(",   nounyu_cycle")
            .AppendLine(",   book_no")
            .AppendLine(",   gokei_book_qty")
            .AppendLine(",   tsumikomi_jun")
            .AppendLine(",   cut_jun")
            .AppendLine(",   creation_time")
            .AppendLine(",   creation_user_id")
            .AppendLine(") VALUES (")
            .AppendLine("    '@REPLACE01'") 'irai_id
            .AppendLine(",   '@REPLACE02'") 'kinkyu_shukko_flag
            .AppendLine(",    @REPLACE03")  'kinkyu_shukko_yusenjun
            .AppendLine(",    @REPLACE20")  'syouzai_yusenjun ' 田村追加
            .AppendLine(",    @REPLACE04")  'yusenjun
            .AppendLine(",   '@REPLACE05'") 'koutei_id
            .AppendLine(",   '@REPLACE06'") 'koutei_name
            .AppendLine(",   '@REPLACE07'") 'item_no
            .AppendLine(",   '@REPLACE08'") 'item_name
            .AppendLine(",    @REPLACE21") 'item_T  ' 田村追加
            .AppendLine(",    @REPLACE09")　'qty
            .AppendLine(",   '@REPLACE10'") 'cut_date
            .AppendLine(",   '@REPLACE11'") 'cut_cycle
            .AppendLine(",   '@REPLACE12'") 'nounyu_date
            .AppendLine(",   '@REPLACE13'") 'nounyu_cycle
            .AppendLine(",   '@REPLACE14'") 'book_no
            .AppendLine(",   '@REPLACE15'") 'gokei_book_qty
            .AppendLine(",    @REPLACE16") 'tsumikomi_jun
            .AppendLine(",    @REPLACE17") 'cut_jun
            .AppendLine(",   '@REPLACE18'") 'creation_time
            .AppendLine(",   '@REPLACE19'") 'creation_user_id
            .AppendLine(")")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_03 出庫依頼データ送信画面 CSV出力データを取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_03CsvDataQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT irai_id       -- 依頼ID")
            .AppendLine(",      nounyu_date   -- 納品日")
            .AppendLine(",      nounyu_cycle  -- 納入AM/PM")
            .AppendLine(",      cut_date      -- 生産日")
            .AppendLine(",      cut_cycle     -- 生産AM/PM")
            .AppendLine(",      t_genban_irai_csv.koutei_id     -- 工程")
            .AppendLine(",      t_genban_irai_csv.koutei_name   -- 工程ID")
            .AppendLine(",      t_genban_irai_csv.item_no       -- 品目コード")
            .AppendLine(",      t_genban_irai_csv.item_name     -- 品名")
            .AppendLine(",      qty           -- 数量")
            .AppendLine(",      book_no + '/' + gokei_book_qty as book_no -- ブックNo")
            .AppendLine(",      cut_jun       -- カット順")
            .AppendLine(",      tsumikomi_jun -- 積込順")
            .AppendLine(",      item_T　　　　 -- 厚み")
            .AppendLine(",      MK.genban_shukko_flag  -- 原板出庫フラグ")
            '.AppendLine("       -- 後ろから順にCSVに書き込みたいため、ここで連番を振ってソートさせる")
            '.AppendLine(",      ROW_NUMBER() OVER (ORDER BY kinkyu_shukko_flag desc , kinkyu_shukko_yusenjun asc , yusenjun asc , koutei_id asc) as sort -- ソート順")
            .AppendLine("FROM dbo.t_genban_irai_csv")
            .AppendLine("INNER Join dbo.m_genban M ON t_genban_irai_csv.item_no = M.item_no")
            .AppendLine("INNER Join dbo.m_genban_shouzai MGS ON MGS.shouzai_code = M.shouzai_code")
            .AppendLine("INNER Join dbo.m_koutei MK ON MK.koutei_id = t_genban_irai_csv.koutei_id")
            .AppendLine("WHERE cut_date  = '@REPLACE01'")
            .AppendLine("AND   cut_cycle = '@REPLACE02'")
            .AppendLine("AND   MK.genban_shukko_flag = '@REPLACE03'")
            .AppendLine("ORDER BY  [kinkyu_shukko_flag] ASC ,[kinkyu_shukko_yusenjun] DESC , MGS.yusenjun DESC,t_genban_irai_csv.[yusenjun] DESC , koutei_id DESC, book_no desc")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_03 出庫依頼データ送信画面 CSV出力データを取得
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_03CsvKubunDataQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct genban_shukko_flag")
            .AppendLine("FROM dbo.m_koutei")
            .AppendLine("WHERE genban_shukko_flag <> 0")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS031_03 出庫依頼データ送信画面 t_genban_irai_header(完了フラグ)のUPDATE
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS031_03UpdGenbanIraiHeaderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE dbo.t_genban_irai_header")
            '.AppendLine("SET kanryo_flag = '1'") '恐らくcsv_output_flagの間違い
            .AppendLine("SET csv_output_flag = '1'")
            .AppendLine("WHERE cut_date  = '@REPLACE01'")
            .AppendLine("AND   cut_cycle = '@REPLACE02'")
        End With

        Return query
    End Function

End Class
