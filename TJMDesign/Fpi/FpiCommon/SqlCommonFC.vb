Public Class SqlCommonFC

    '共通部品SQLクラス

    ''' <summary>
    ''' FC018　稼働日数取得処理用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC018Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT --FC018営業日付取得")
            .AppendLine(" COUNT(*) AS SalesDayCount")
            .AppendLine("FROM")
            .AppendLine(" m_calendar")
            .AppendLine("WHERE")
            .AppendLine(" holiday_flag = 0")
            .AppendLine("AND calendar_date  > CONVERT(DATETIME,@REPLACE1, 111)")
            .AppendLine("AND calendar_date <= CONVERT(DATETIME,@REPLACE2, 111)")
        End With

        Return query
    End Function
    ''' <summary>
    ''' FC018用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC018_IsEigyoDay_Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT --FC018営業日付取得")
            .AppendLine("holiday_flag")
            .AppendLine("FROM")
            .AppendLine(" m_calendar")
            .AppendLine("WHERE calendar_date = CONVERT(DATE,@REPLACE1)")
        End With

        Return query
    End Function


    ''' <summary>
    '''  FC002_020用更新クエリ生成メソッド
    '''  オーダー状況ステータス=20
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC002_020_UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("    order_status = @REPLACE1            --オーダー状態")
            .AppendLine("  , start_date = @REPLACE2              --指示日付")
            .AppendLine("  , start_ws_id= @REPLACE3              --指示WSID（端末ID）")
            .AppendLine("  , last_update_time = @REPLACE4        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE5     --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0               　  --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC002_020用更新クエリ生成メソッド（FS014更新）
    '''  オーダー状況ステータス=20
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    'Public Function CreateFC002_020_UpdateQueryFS014() As Text.StringBuilder
    '    Dim query As New System.Text.StringBuilder()
    '    With query
    '        .AppendLine("UPDATE t_seizo_order ")
    '        .AppendLine("SET")
    '        .AppendLine("    order_status = @REPLACE1            --オーダー状態")
    '        .AppendLine("  , last_update_time = @REPLACE2        --更新日時")
    '        .AppendLine("  , last_update_user_id = @REPLACE3     --更新ユーザーID")
    '        .AppendLine("WHERE")
    '        .AppendLine(" order_no = @REPLACE0               　  --オーダーNo")
    '    End With

    '    Return query
    'End Function



    ''' <summary>
    '''  FC002_040用更新クエリ生成メソッド
    '''  オーダー状況ステータス=40
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC002_040_UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("    order_status = @REPLACE1            --オーダー状態")
            .AppendLine("  , finish_date = @REPLACE2             --完了日付")
            .AppendLine("  , finish_ws_id= @REPLACE3             --完了WSID（端末ID）")
            .AppendLine("  , last_update_time = @REPLACE4        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE5     --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0                   --オーダーNo")
        End With

        Return query
    End Function


    ''' <summary>
    '''  FC002_042用更新クエリ生成メソッド
    '''  オーダー状況ステータス=40 指示日付と完了日付を同時に更新する（FS014用）
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC002_042_UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("    order_status = @REPLACE1            --オーダー状態")
            .AppendLine("  , start_date = @REPLACE2              --指示日付")
            .AppendLine("  , start_ws_id= @REPLACE3              --指示WSID（端末ID）")
            .AppendLine("  , finish_date = @REPLACE2             --完了日付")
            .AppendLine("  , finish_ws_id= @REPLACE3             --完了WSID（端末ID）")
            .AppendLine("  , last_update_time = @REPLACE4        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE5     --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0                   --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC002_021用更新クエリ生成メソッド
    '''  'WT加工ラベル、木口ラベル専用処理
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC002_021_UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("   last_update_time = @REPLACE4        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE5     --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0                   --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC002_他のステータス用更新クエリ生成メソッド
    '''  オーダー状況ステータス=20,40以外
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC002_Other_Status_UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("    order_status = @REPLACE1            --オーダー状態")
            .AppendLine("  , last_update_time = @REPLACE4        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE5     --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0                   --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC002_子オーダーのステータス用更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC002_koOrder_Status_UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order")
            .AppendLine("SET order_status = @REPLACE2     　--オーダー状態")
            .AppendLine(" , last_update_time = @REPLACE3    --更新日時")
            .AppendLine(" , last_update_user_id = @REPLACE4 --更新ユーザーID")
            .AppendLine("WHERE order_no in ( SELECT ontt.order_no FROM @REPLACE ontt)")
        End With
        Return query
    End Function

    ''' <summary>
    '''  FC002_テーブルt_user_transaction_log更新用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC002_User_Transaction_Log_UpdateQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO t_user_transaction_log ")
            .AppendLine("(update_time , terminal_id ,table_name, key_value , field_name , field_value ) ")
            .AppendLine(" VALUES(@REPLACE2, @REPLACE3, @REPLACE4, @REPLACE1,@REPLACE5,@REPLACE6) ")
        End With
        Return query
    End Function


    ''' <summary>
    '''  FC002_製造オーダー情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC002_SeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct")
            .AppendLine(" order_no, oya_order_no --製造オーダーに紐づくオーダーNo, 参照番号を取得する")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC004_オーダーNo情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC004_SeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct")
            .AppendLine(" CASE WHEN order_no = oya_order_no ")
            .AppendLine(" THEN 'T' ELSE 'F' END AS order_no_check --オーダーNoと参照番号のチェック")
            .AppendLine(" , oya_order_no  --参照番号")
            .AppendLine(" , location_no   --一時置場")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order ")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0 ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC004_親オーダーの一時置場情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC004_OyaSeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct")
            .AppendLine(" location_no   --一時置場")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order ")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0 ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC004_製造オーダー.一時置場更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC004_UpdateLocationNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("    location_no = @REPLACE1             --一時置場")
            .AppendLine("  , last_update_time = @REPLACE2        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE3     --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" order_no = @REPLACE0                   --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC004_M番号ステータスマスタのM番号取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC004_GetLocStatusMQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine(" MIN(loc_no) as loc_no  --最小M番号")
            .AppendLine("FROM")
            .AppendLine(" t_loc_status_m ")
            .AppendLine("WHERE")
            .AppendLine(" status = '0' ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC004_製造オーダー.一時置場更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC004_UpdateLocStatusMQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_loc_status_m ")
            .AppendLine("SET")
            .AppendLine("    status = '1'                       --ステータス 1：使用済み")
            .AppendLine("  , last_update_time = @REPLACE1       --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE2    --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" loc_no = @REPLACE0                    --取得したM番号")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC005_オーダーNo情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC005_SeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct")
            .AppendLine(" CASE WHEN order_no = oya_order_no ")
            .AppendLine(" THEN 'T' ELSE 'F' END AS order_no_check --オーダーNoと参照番号のチェック")
            .AppendLine(" , oya_order_no  --参照番号")
            .AppendLine(" , location_no   --一時置場")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order ")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0 ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC005_親オーダーの一時置場情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC005_OyaSeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT distinct")
            .AppendLine(" location_no   --一時置場")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order ")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0 ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC005_製造オーダー.一時置場更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC005_UpdateLocationNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("    location_no = @REPLACE1             --一時置場")
            .AppendLine("  , last_update_time = @REPLACE2        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE3     --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" order_no = @REPLACE0                   --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC005_CM番号ステータスマスタのM番号取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC005_GetLocStatusCMQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine(" MIN(loc_no) as loc_no  --最小CM番号")
            .AppendLine("FROM")
            .AppendLine(" t_loc_status_cm ")
            .AppendLine("WHERE")
            .AppendLine(" status = '0' ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC005_製造オーダー.一時置場更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC005_UpdateLocStatusCMQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_loc_status_cm ")
            .AppendLine("SET")
            .AppendLine("    status = '1'                       --ステータス 1：使用済み")
            .AppendLine("  , last_update_time = @REPLACE1       --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE2    --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" loc_no = @REPLACE0                    --取得したM番号")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_オーダーNo情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_SeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  S.sales_order_no                            --S.受注番号")
            .AppendLine("  , S.bumon_code                              --S.部門コード")
            .AppendLine("  , J.sf_order_no                             --J.注文番号")
            .AppendLine("  , J.cargo_no                                --J.カゴ車番号")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order as S                          --S.製造オーダー")
            .AppendLine("  INNER JOIN t_sales_order_header as J        --J.受注残データ見出し")
            .AppendLine("    ON S.sales_order_no = J.sales_order_no    --受注番号")
            .AppendLine("WHERE")
            .AppendLine(" S.order_no = @REPLACE0 ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_注文番号による、受注残データ明細の件数を取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_SalesOrderMeisaiCountQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  COUNT(*) as meisai_count                    --注文番号に紐付く受注残データ明細件数")
            .AppendLine("FROM")
            .AppendLine("  t_sales_order_meisai as M                   --M.受注残データ明細")
            .AppendLine("  INNER JOIN t_sales_order_header as J")
            .AppendLine("    ON M.sales_order_no = J.sales_order_no")
            .AppendLine("WHERE")
            .AppendLine("  J.sf_order_no = @REPLACE0                   --受注残データ見出し.注文番号")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_製造オーダー.一時置場更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_UpdateLocationNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("    location_no = @REPLACE1             --一時置場")
            .AppendLine("  , last_update_time = @REPLACE2        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE3     --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" order_no = @REPLACE0                   --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_T番号ステータスマスタのT番号取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_GetLocStatusTQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine(" MIN(loc_no) as loc_no  --最小T番号")
            .AppendLine("FROM")
            .AppendLine(" t_loc_status_t ")
            .AppendLine("WHERE")
            .AppendLine(" status = '0' ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_O番号ステータスマスタのO番号取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_GetLocStatusOQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine(" MIN(loc_no) as loc_no  --最小O番号")
            .AppendLine("FROM")
            .AppendLine(" t_loc_status_o ")
            .AppendLine("WHERE")
            .AppendLine(" status = '0' ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_K番号ステータスマスタのK番号取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_GetLocStatusKQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine(" MIN(loc_no) as loc_no  --最小K番号")
            .AppendLine("FROM")
            .AppendLine(" t_loc_status_k ")
            .AppendLine("WHERE")
            .AppendLine(" status = '0' ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_部門マスタキャビネット利用検索クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_BumonCabinetQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" COUNT(*) as cabinet_count ")
            .AppendLine("FROM")
            .AppendLine(" m_bumon")
            .AppendLine("WHERE")
            .AppendLine(" bumon_code = @REPLACE0 ")
            .AppendLine(" AND cabinet_flag = '1' --キャビネットフラグ:1")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_T番号ステータスマスタ使用済み更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_UpdateLocStatusTQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_loc_status_t ")
            .AppendLine("SET")
            .AppendLine("    status = '1'                       --ステータス 1：使用済み")
            .AppendLine("  , last_update_time = @REPLACE1       --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE2    --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" loc_no = @REPLACE0                    --取得したT番号")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_O番号ステータスマスタ使用済み更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_UpdateLocStatusOQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_loc_status_o ")
            .AppendLine("SET")
            .AppendLine("    status = '1'                       --ステータス 1：使用済み")
            .AppendLine("  , last_update_time = @REPLACE1       --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE2    --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" loc_no = @REPLACE0                    --取得したO番号")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_K番号ステータスマスタ使用済み更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_UpdateLocStatusKQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_loc_status_k ")
            .AppendLine("SET")
            .AppendLine("    status = '1'                       --ステータス 1：使用済み")
            .AppendLine("  , last_update_time = @REPLACE1       --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE2    --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" loc_no = @REPLACE0                    --取得したK番号")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC006_受注残データ見出し.カゴ車No更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC006_UpdateSalesHeaderCargoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_sales_order_header ")
            .AppendLine("SET")
            .AppendLine("    cargo_no = @REPLACE1                --カゴ車No")
            .AppendLine("  , last_update_time = @REPLACE2        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE3     --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" sales_order_no = @REPLACE0             --受注番号")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC007_扉台車番号ステータスマスタ取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC007_GetStatusDoorQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT ")
            .AppendLine("  ko_loc_no               --子番号")
            .AppendLine("FROM ")
            .AppendLine("  t_loc_status_door ")
            .AppendLine("WHERE")
            .AppendLine("  loc_no = @REPLACE0      --入力D番号")
            .AppendLine("AND ko_loc_no >= '01' ")
            .AppendLine("AND ko_loc_no <= '99' ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC007_扉台車番号ステータスマスタ取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC007_InsertStatusDoorQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("INSERT INTO t_loc_status_door ")
            .AppendLine("(loc_no, ko_loc_no, last_update_time, last_update_user_id) ")
            .AppendLine(" VALUES(@REPLACE0, @REPLACE1, @REPLACE2, @REPLACE3) ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC007_製造オーダー.一時置場更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC007_UpdateLocationNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("    location_no = @REPLACE1             --一時置場")
            .AppendLine("  , last_update_time = @REPLACE2        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE3     --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" order_no = @REPLACE0                   --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC008_オーダーNo情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC008_SeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine("  S.order_no ")
            .AppendLine("FROM")
            .AppendLine("  t_seizo_order as S                          --S.製造オーダー")
            .AppendLine("WHERE")
            .AppendLine(" S.order_no = @REPLACE0 ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC008_製造オーダー.一時置場更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC008_UpdateLocationNoQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_seizo_order ")
            .AppendLine("SET")
            .AppendLine("    location_no = @REPLACE1             --一時置場")
            .AppendLine("  , last_update_time = @REPLACE2        --更新日時")
            .AppendLine("  , last_update_user_id = @REPLACE3     --更新ユーザーID")
            .AppendLine("WHERE ")
            .AppendLine(" order_no = @REPLACE0                   --オーダーNo")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC010_オーダーNo情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC010_SeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" cad_drawing_no        --CAD図面番号 ")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order         --製造オーダー ")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0 ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC011_オーダーNo情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC011_SeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" cad_drawing_no        --CAD図面番号 ")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order         --製造オーダー ")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0 ")
        End With

        Return query
    End Function

    ''' <summary>
    '''  FC012_オーダーNo情報取得クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateFC012_SeizoOrderQuery() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("SELECT")
            .AppendLine(" ek_no                 --規格外番号 ")
            .AppendLine("FROM")
            .AppendLine(" t_seizo_order         --製造オーダー ")
            .AppendLine("WHERE")
            .AppendLine(" order_no = @REPLACE0 ")
        End With

        Return query
    End Function

    ''' <summary>
    ''' XXXXX用クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateXX001Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query

        End With

        Return query
    End Function

End Class
