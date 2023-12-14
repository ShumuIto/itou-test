Public Class FS032_01Sql


    ''' <summary>
    ''' FS032用_WT着工順更新クエリ生成メソッド
    ''' </summary>
    ''' <returns>Text.StringBuilder</returns>
    Public Function CreateWTUpdateFS032Query() As Text.StringBuilder
        Dim query As New System.Text.StringBuilder()
        With query
            .AppendLine("UPDATE t_chakkoujun_data SET chakkoujun_no = '@REPLACE0' ")
            .AppendLine(" , last_update_time = '@REPLACE1'    --更新日時")
            .AppendLine(" , last_update_user_id = '@REPLACE2' --更新ユーザーID")
            .AppendLine("WHERE")
            .AppendLine(" order_no = '@REPLACE3'")

        End With

        Return query
    End Function


End Class
