Public Class EnumCommon

    ''' <summary>
    ''' FS002_用区分＞名称
    ''' </summary>
    ''' <param name="kubun"></param>
    ''' <returns></returns>
    Public Function returnFS002KubunToName(ByVal kubun As FS002KUBUN)
        Return FS002KubunToNames(kubun)
    End Function

    'FS002用文字列
    Public Enum FS002KUBUN
        F0
        F1
        F2
        F3
        F4
        F5
        F6
        F7
        F8
        F9
        F10
        F11
        F12
        F13
        F14
        F15
    End Enum

    Private FS002KubunToNames As New Dictionary(Of FS002KUBUN, String) _
      From
      {
        {FS002KUBUN.F0, "その他"},
        {FS002KUBUN.F1, "組イ"},
        {FS002KUBUN.F2, "2F組イ"},
        {FS002KUBUN.F3, "2F引イ"},
        {FS002KUBUN.F4, "組GJ"},
        {FS002KUBUN.F5, "2F組GJ"},
        {FS002KUBUN.F6, "2F引GJ"},
        {FS002KUBUN.F7, "組GX"},
        {FS002KUBUN.F8, "2F組GX"},
        {FS002KUBUN.F9, "2F引GX"},
        {FS002KUBUN.F10, "組LS"},
        {FS002KUBUN.F11, "2F組LS"},
        {FS002KUBUN.F12, "2F引LS"},
        {FS002KUBUN.F13, "組LX"},
        {FS002KUBUN.F14, "2F組LX"},
        {FS002KUBUN.F15, "2F引LX"}
      }


    ''' <summary>
    ''' FS014_用区分＞名称
    ''' </summary>
    ''' <param name="kubun"></param>
    ''' <returns></returns>
    Public Function returnFS014KubunToName(ByVal kubun As FS014KUBUN)
        Return FS014KubunToNames(kubun)
    End Function

    'FS014用文字列
    Public Enum FS014KUBUN
        F0
        F1
        F2
        F3
        F4
        F5
        F6
        F7
        F8
        F9
        F10
    End Enum

    Private FS014KubunToNames As New Dictionary(Of FS014KUBUN, String) _
      From
      {
        {FS014KUBUN.F0, "その他"},
        {FS014KUBUN.F1, "主イ"},
        {FS014KUBUN.F2, "主LX"},
        {FS014KUBUN.F3, "補イ"},
        {FS014KUBUN.F4, "補LX"},
        {FS014KUBUN.F5, "引LS"},
        {FS014KUBUN.F6, "引LX"},
        {FS014KUBUN.F7, "補LS"},
        {FS014KUBUN.F8, "主LS"},
        {FS014KUBUN.F9, "セLX"},
        {FS014KUBUN.F10, "セLS"}
      }


End Class
