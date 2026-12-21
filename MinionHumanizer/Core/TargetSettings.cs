using System;
using System.Collections.Generic;

namespace MinionHumanizer.Core;

/// <summary>
/// 一类"可拟人化目标"的配置基类。
///
/// <para>
/// 为什么抽成基类：每类目标（宠物 / 陆行鸟搭档）需要的东西几乎一样
/// —— 启用、设计、待机、视觉修正、名字关键字。<b>差异只在"怎么确认归属"</b>，
/// 而那部分放在各自的识别逻辑里（见 <see cref="CompanionFinder"/> 与 <see cref="SafetyGuard"/>）。
/// </para>
///
/// <para>
/// ⚠️ <b>per-kind 的值只能通过 <c>Configuration</c> 的 6 个 Get* 入口拿</b>，
/// 其它模块不要直接读字段。这样新增一类目标 = 加一个实例 + 入口加一个分支 + UI 加一个页面。
/// </para>
/// </summary>
[Serializable]
public abstract class TargetSettings
{
    /// <summary>是否拟人化这一类。</summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// 名字关键字（逗号分隔，任一命中即算这一类）。
    /// 默认已含中英文，改客户端语言也不用动。
    /// </summary>
    public string NameKeywordList { get; set; } = string.Empty;

    // ── 外观 ──────────────────────────────────────────────

    /// <summary>是否用<b>自己的</b> Glamourer 设计（关闭时跟随宠物当前选中的设计）。</summary>
    public bool UseOwnDesign { get; set; }

    public Guid DesignId { get; set; }

    public string DesignName { get; set; } = string.Empty;

    // ── 待机动作 ──────────────────────────────────────────

    /// <summary>是否用<b>自己的</b>待机动作（关闭时跟随宠物的待机设置）。</summary>
    public bool UseOwnIdle { get; set; }

    public IdleMode IdleMode { get; set; } = IdleMode.Off;

    public int IdleTimelineId { get; set; }

    // ── 视觉修正 ──────────────────────────────────────────

    /// <summary>是否做视觉修正（贴地 / 缩放）。</summary>
    public bool UseVisual { get; set; }

    public float GroundOffsetY { get; set; }

    public float VisualScale { get; set; } = 1f;

    /// <summary>解析后的关键字列表（每次访问重新解析，改配置后立即生效）。</summary>
    public List<string> Keywords
    {
        get
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(NameKeywordList))
                return result;

            foreach (var part in NameKeywordList.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                result.Add(part);

            return result;
        }
    }

    /// <summary>名字是否命中任一关键字。</summary>
    public bool Matches(string objectName)
    {
        foreach (var keyword in Keywords)
        {
            if (objectName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    /// <summary>老配置升级 / 补默认值。</summary>
    public virtual void Sanitize()
    {
        DesignName      ??= string.Empty;
        NameKeywordList ??= string.Empty;

        if (IdleTimelineId is < 0 or > ushort.MaxValue)
            IdleTimelineId = 0;

        if (VisualScale <= 0f)
            VisualScale = 1f;
    }

    /// <summary>仅在用户没填过关键字时填入默认值（不要覆盖用户输入）。</summary>
    protected void FillKeywords(params string[] defaults)
    {
        if (string.IsNullOrWhiteSpace(NameKeywordList))
            NameKeywordList = string.Join(",", defaults);
    }
}

/// <summary>
/// 陆行鸟搭档。
///
/// <para>
/// ⚠️ 它<b>没有</b>可硬校验的归属字段：既是 BattleNpc，<c>OwnerId</c> 里也不是主人 ContentId。
/// 所以只能用"特征匹配（名字 / 数据 ID）+ 距离"。多人场景下这会碰到别人的陆行鸟——
/// 这是<b>已知且当前接受的取舍</b>（用户明确要求不做归属校验）。
/// </para>
/// </summary>
[Serializable]
public sealed class ChocoboSettings : TargetSettings
{
    /// <summary>目标数据 ID（BattleNpc 的 DataId，即 NPC 行号）。0 = 不按 ID 匹配。</summary>
    public uint TargetDataId { get; set; }

    /// <summary>允许处理的最大距离（yalm）。搭档必须紧跟着你，超出就不碰。</summary>
    public float MaxDistance { get; set; } = 12f;

    public static ChocoboSettings Default()
    {
        var s = new ChocoboSettings();
        s.FillKeywords("陆行鸟", "Chocobo");
        // 陆行鸟搭档也要做视觉修正（变成人形后同样需要贴地 / 缩放），
        // 默认开启——它本来就该有<b>属于自己</b>的一栏，而不是被误判成宠物借宠物的字段。
        s.UseVisual = true;
        return s;
    }

    public override void Sanitize()
    {
        base.Sanitize();

        if (MaxDistance is < 3f or > 60f)
            MaxDistance = 12f;
    }
}
