Public Class FS023_02Sql

    ''' <summary>
    ''' FS023_02(出荷積込チェック)ヘッダ用クエリ生成メソッド
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS023_02HeaderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  TM.haisha_no                                        -- 配車No")
            .AppendLine("  ,HS.shukkasaki_name                                 -- 出荷先")
            .AppendLine("  ,FORMAT(H.shukka_date,'yy/MM/dd') as shukka_date    -- 出荷日(配送表用)")
            .AppendLine("  ,FORMAT(H.shukka_date,'yyyy/MM/dd') as shukka_date2 -- 出荷日(画面表示用)")
            .AppendLine("  ,TM.tsumikomi_kanryo_flag                           -- 積込済みフラグ")
            .AppendLine(",H.unsou_kaisha_name                                                         -- 運送会社")                     'ADD_#12080
            .AppendLine(",HK.name                                                                     -- 配送形態")                     'ADD_#12080
            .AppendLine(",H.truck_class                                                               -- 車型")                         'ADD_#12080
            .AppendLine(",FORMAT(TM.haisha_gyo_no, '00') AS haisha_gyo_no                             -- 配車行番号")                   'ADD_#12080
            .AppendLine(",FORMAT(nounyu_dt,'M/dd')  as nounyu_dt                                      -- 納入日付")                     'ADD_#12080
            .AppendLine(",FORMAT(nounyu_dt,'h:ss')  as nounyu_dt2                                     -- 納入時刻")                     'ADD_#12080
            .AppendLine(",shukkasaki_todoufuken + shukkasaki_shikuchouson  as shukkasaki_shikuchouson -- 納入先住所：都道府県市区町村") 'ADD_#12080
            .AppendLine(",HS.shukkasaki_address_1                                                     -- 納入先住所：番地")             'ADD_#12080
            .AppendLine(",HS.shukkasaki_address_2                                                     -- 納入先住所：建物名")           'ADD_#12080
            .AppendLine(",HS.shukkasaki_tel_no                                                        -- 納入先電話番号")               'ADD_#12080
            .AppendLine(",HS.shukka_info                                                              -- 連絡文書")                     'ADD_#12080
            .AppendLine("FROM dbo.t_tsumikomi_meisai TM")
            .AppendLine("INNER JOIN dbo.t_haisha H ON H.haisha_no = TM.haisha_no")
            .AppendLine("INNER JOIN dbo.t_haisha_sub HS ON TM.haisha_no = HS.haisha_no AND TM.haisha_gyo_no = HS.haisha_gyo_no")
            .AppendLine("INNER JOIN m_haiso_keitai HK ON H.delivery_type = HK.code") 'ADD_#12080
            .AppendLine("WHERE TM.haisha_no = '@REPLACE01'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS023_02(出荷積込チェック)明細用クエリ生成メソッド
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS023_02MeisaiQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  SO.order_no         -- オーダー番号")
            .AppendLine("  ,SO.item_no        -- 品目番号")
            .AppendLine("  ,SO.item_name      -- 品目名")
            .AppendLine("  ,SO.sunpou_shiyou  -- 図面番号")
            .AppendLine("  ,TM.haisha_no       -- 配車No")
            .AppendLine("  ,TM.haisha_gyo_no   -- 配車行No ※設計書に記載は無いがt_tsumikomi_meisaiの更新に必用なはず。為念取得する")
            .AppendLine("  ,HS.shukkasaki_name -- 出荷先")
            .AppendLine("  ,'' as Y            -- (受注に紐付く購買情報が仕入れ先ヤスモクの場合表示だが、購買情報は現FPIのデータにないため保留。枠のみ用意)")
            .AppendLine("  ,SOM.order_qty      -- 数量")
            .AppendLine("  ,SO.gate_no         -- ゲート番号") 'ADD_#12080
            .AppendLine("  ,FORMAT(H.shukka_date,'yyyy/MM/dd') as shukka_date -- 出荷日")
            .AppendLine("  ,TM.tsumikomi_kanryo_flag                          -- 積込完了フラグ")
            .AppendLine("  ,I.label_maisu_flag                          -- ラベル複数発行フラグ")
            .AppendLine("  ,SO.order_status                          -- 状況コード")
            .AppendLine("FROM dbo.t_tsumikomi_meisai TM")
            .AppendLine("INNER JOIN dbo.t_seizo_order SO ON TM.order_no = SO.order_no")
            .AppendLine("INNER JOIN dbo.t_sales_order_meisai SOM ON SO.sales_order_no = SOM.sales_order_no AND SO.sales_order_gyo = SOM.sales_order_gyo")
            .AppendLine("INNER JOIN dbo.t_haisha H ON H.haisha_no = TM.haisha_no")
            .AppendLine("INNER JOIN dbo.t_haisha_sub HS ON TM.haisha_no = HS.haisha_no AND TM.haisha_gyo_no = HS.haisha_gyo_no")
            .AppendLine("LEFT  JOIN dbo.m_item I ON SO.item_no = I.item_no")
            .AppendLine("WHERE TM.haisha_no = '@REPLACE01' AND (TM.tsumikomi_kanryo_flag is null OR tsumikomi_kanryo_flag <> 1)")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS023_02(出荷積込チェック)読み込み済みオーダーチェッククエリ生成メソッド
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS023_02_GetKanryoRecQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT TM.order_no")
            .AppendLine("FROM t_tsumikomi_meisai TM")
            .AppendLine("INNER JOIN t_seizo_order SO ON TM.order_no = SO.order_no")
            .AppendLine("INNER JOIN t_sales_order_meisai SOM ON SO.sales_order_no = SOM.sales_order_no AND SO.sales_order_gyo = SOM.sales_order_gyo")
            .AppendLine("INNER JOIN t_haisha H ON H.haisha_no = TM.haisha_no")
            .AppendLine("INNER JOIN t_haisha_sub HS ON TM.haisha_no = HS.haisha_no AND TM.haisha_gyo_no = HS.haisha_gyo_no")
            .AppendLine("WHERE TM.haisha_no = '@REPLACE01'")
            .AppendLine("AND   TM.order_no = '@REPLACE02'")
            .AppendLine("AND   TM.tsumikomi_kanryo_flag = 1")
        End With

        Return query
    End Function

    ''' <summary>
    ''' FS023_02(出荷積込チェック)積込完了フラグ更新クエリ生成メソッド
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFS023_02_UpdateTsumikomiKanryoFlagQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE dbo.t_tsumikomi_meisai")
            .AppendLine("   SET tsumikomi_kanryo_flag = 1           -- 積込完了フラグ")
            .AppendLine("      ,last_update_time      = '@REPLACE4' -- 更新日時")
            .AppendLine("      ,last_update_user_id   = '@REPLACE5' -- 更新ユーザID")
            .AppendLine("WHERE haisha_no     = '@REPLACE1'")
            .AppendLine("AND   haisha_gyo_no = @REPLACE2")
            .AppendLine("AND   order_no      = '@REPLACE3'")
        End With

        Return query
    End Function

    ''' <summary>
    ''' 納品書(FR018)データ取得クエリ生成メソッド
    ''' </summary>
    ''' <returns></returns>
    Public Function CreateFR018Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT left(HS.shukkasaki_yubin_no,3) + '-' + right(HS.shukkasaki_yubin_no,4) as shukkasaki_yubin_no --郵便番号")
            .AppendLine(",      HS.shukkasaki_todoufuken   -- 出荷先都道府県")
            .AppendLine(",      HS.shukkasaki_shikuchouson -- 出荷先市区町村")
            .AppendLine(",      HS.shukkasaki_address_1    -- 出荷先住所1")
            .AppendLine(",      HS.shukkasaki_address_2    -- 出荷先住所2")
            .AppendLine(",      H.haisha_no                -- 配車No")
            .AppendLine(",      getdate() as print_date    -- 印刷日時")
            .AppendLine(",      SH.sales_order_no          -- 伝票番号")
            .AppendLine(",      HS.shukkasaki_name         -- 出荷先名、およびMEMO欄上段")
            .AppendLine(",      SH.tenpo_name              --")
            .AppendLine(",      SH.tenpo_code              -- 得意先番号（店舗番号に変更)")
            .AppendLine(",      SH.sf_order_no             -- 注文番号")
            .AppendLine(",      H.shukka_date")
            .AppendLine(",     CASE")
            .AppendLine("         WHEN SM.order_item_code <> ''")
            .AppendLine("             THEN SM.order_item_code")
            .AppendLine("         ELSE SM.item_no")
            .AppendLine("      END AS item_code_item_no    -- 商品コード （品番に変更、枠を15文字収まる程度に拡張）")
            .AppendLine(",     SM.item_name                -- 商品名 （枠拡張）")
            .AppendLine(",     SM.sunpou_shiyou            -- 商品名")
            .AppendLine(",     CASE")
            .AppendLine("         WHEN SM.h_sunpou = 0")
            .AppendLine("             THEN ''")
            .AppendLine("         ELSE convert(NVARCHAR(8), sm.h_sunpou) + 'X' + convert(NVARCHAR(8), SM.w_sunpou)")
            .AppendLine("      END AS sunpou")
            .AppendLine(",     SM.order_qty                    -- 数量")
            .AppendLine(",     case when SM.[chokusou_flag]  = 1 then ")
            .AppendLine("CONCAT('直送  ', LEFT(khdm.koubai_haccyu_no,6)) else '' end AS tekiyou -- 摘要　場合によって 直送 と記載する。")
            .AppendLine(",     comment_1 + comment_2 AS tsuiki -- 追記　（商品名下段）")
            .AppendLine(",     SH.sales_tantou_name            -- 担当者名")
            .AppendLine("FROM t_sales_order_header SH")
            .AppendLine("INNER JOIN t_sales_order_meisai SM ON sh.sales_order_no = sm.sales_order_no")
            .AppendLine("INNER JOIN t_haisha_sub HS On sh.haisha_no = hs.haisha_no And sh.haisha_gyo_no = hs.haisha_gyo_no")
            .AppendLine("INNER JOIN t_haisha H On hs.haisha_no = h.haisha_no")
            .AppendLine("Left Join t_koubai_haccyu_denpyo_meisai khdm ")
            .AppendLine("On khdm.sales_order_no = SM.sales_order_no And khdm.sales_order_gyo = SM.sales_order_gyo ")
            .AppendLine("WHERE H.haisha_no = '@REPLACE01'")
            .AppendLine("ORDER BY H.shukka_date, SH.sales_order_no")
        End With

        Return query
    End Function

End Class
