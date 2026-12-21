using Microsoft.AspNetCore.Html;

namespace TOEIC.Web.Models.Ui;

/// <summary>Icon nét (24x24, stroke currentColor) dùng cho giao diện giảng viên.</summary>
public static class TIcons
{
    public static HtmlString Svg(string name)
    {
        var inner = name switch
        {
            "search" => "<circle cx='11' cy='11' r='8'/><path d='m21 21-4.3-4.3'/>",
            "chev" => "<path d='m6 9 6 6 6-6'/>",
            "up" => "<path d='m18 15-6-6-6 6'/>",
            "eye" => "<path d='M2 12s3-7 10-7 10 7 10 7-3 7-10 7-10-7-10-7z'/><circle cx='12' cy='12' r='3'/>",
            "file" => "<path d='M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z'/><path d='M14 2v6h6M8 13h8M8 17h8'/>",
            "upload" => "<path d='M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4M17 8l-5-5-5 5M12 3v12'/>",
            "calendar" => "<rect x='3' y='4' width='18' height='18' rx='2'/><path d='M16 2v4M8 2v4M3 10h18'/>",
            "clock" => "<circle cx='12' cy='12' r='10'/><path d='M12 6v6l4 2'/>",
            "info" => "<circle cx='12' cy='12' r='10'/><path d='M12 16v-4M12 8h.01'/>",
            "check" => "<path d='M20 6 9 17l-5-5'/>",
            "warn" => "<path d='M10.29 3.86 1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z'/><path d='M12 9v4M12 17h.01'/>",
            "users" => "<path d='M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2'/><circle cx='9' cy='7' r='4'/><path d='M23 21v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75'/>",
            "trend" => "<path d='M3 3v18h18'/><path d='m19 9-5 5-4-4-3 3'/>",
            _ => "",
        };
        return new HtmlString($"<svg viewBox='0 0 24 24' fill='none' stroke='currentColor' stroke-width='2' stroke-linecap='round' stroke-linejoin='round' aria-hidden='true'>{inner}</svg>");
    }
}
