

Partial Public Class FS021_03Ds
    Partial Public Class FS021_03HomagCsvDtDataTable
        Private Sub FS021_03HomagCsvDtDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.tsuika_para3Column.ColumnName) Then
                'ユーザー コードをここに追加してください
            End If

        End Sub

    End Class
End Class


