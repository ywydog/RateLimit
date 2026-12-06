namespace ClassIsland.RateLimit.Icons;

/// <summary>
/// 本插件使用的 Fluent System Icons 字形常量。
/// ClassIsland 2.0 的插件 SDK（2.0.0.x）尚未公开 <c>ClassIsland.Core.Icons.FluentIcons</c> 常量池，
/// 因此在这里按相同的常量名镜像本插件所需的图标，供 C# 与 XAML 统一引用，
/// 避免在调用处散落硬编码字形。2.2 分支直接使用宿主提供的 FluentIcons 常量。
/// </summary>
public static class FluentIcons
{
    /// <summary>ic_fluent_settings_20_regular</summary>
    public const string SettingsRegular = "\uEF27";

    /// <summary>ic_fluent_timer_20_regular</summary>
    public const string TimerRegular = "\uF361";

    /// <summary>ic_fluent_clock_alarm_20_regular</summary>
    public const string ClockAlarmRegular = "\uE4C6";

    /// <summary>ic_fluent_calendar_clock_20_regular</summary>
    public const string CalendarClockRegular = "\uE31C";

    /// <summary>ic_fluent_calendar_20_regular</summary>
    public const string CalendarRegular = "\uE304";

    /// <summary>ic_fluent_shield_checkmark_20_regular</summary>
    public const string ShieldCheckmarkRegular = "\uEF57";

    /// <summary>ic_fluent_record_20_regular</summary>
    public const string RecordRegular = "\uEE65";

    /// <summary>ic_fluent_arrow_repeat_all_20_regular</summary>
    public const string ArrowRepeatAllRegular = "\uE125";

    /// <summary>ic_fluent_text_bullet_list_20_regular</summary>
    public const string TextBulletListRegular = "\uF1F6";

    /// <summary>ic_fluent_arrow_import_20_regular</summary>
    public const string ArrowImportRegular = "\uE105";

    /// <summary>ic_fluent_edit_20_regular</summary>
    public const string EditRegular = "\uE7C9";
}
