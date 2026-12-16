using System.Text.Json.Serialization;

namespace LifeDeadlineBoard.Models;

public sealed class DeadlineItem
{
    public const string RepeatNone = "none";
    public const string RepeatWeekly = "weekly";
    public const string RepeatMonthlyCycle = "monthly";
    public const string RepeatYearly = "yearly";

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "支払い";
    public DateOnly DueDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public decimal? Amount { get; set; }
    public string Memo { get; set; } = string.Empty;
    public bool IsDone { get; set; }

    /// <summary>
    /// 繰り返しの種類。"none" / "weekly" / "monthly" / "yearly"。
    /// 旧データにはこの項目がないため、読み込み時は空文字になる。
    /// </summary>
    public string RepeatCycle { get; set; } = string.Empty;

    /// <summary>
    /// 旧バージョンとの互換用。旧データの「毎月繰り返す」はここに入っている。
    /// 新しい保存でも monthly のときだけ true にしておき、旧バージョンで開いても壊れないようにする。
    /// </summary>
    public bool RepeatMonthly { get; set; }

    /// <summary>実際に使う繰り返しの種類。旧データは RepeatMonthly から復元する。</summary>
    [JsonIgnore]
    public string EffectiveRepeatCycle => NormalizeRepeatCycle(RepeatCycle, RepeatMonthly);

    [JsonIgnore]
    public bool HasRepeat => EffectiveRepeatCycle != RepeatNone;

    [JsonIgnore]
    public string RepeatLabel => EffectiveRepeatCycle switch
    {
        RepeatWeekly => "毎週",
        RepeatMonthlyCycle => "毎月",
        RepeatYearly => "毎年",
        _ => string.Empty
    };

    /// <summary>
    /// 読み込み直後に呼ぶ。nullや未知の値を安全な値へ寄せ、
    /// 旧データ（RepeatMonthlyのみ）を新しい形式へ移行する。
    /// </summary>
    public void Normalize()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.NewGuid();
        }

        Title = (Title ?? string.Empty).Trim();
        Category = string.IsNullOrWhiteSpace(Category) ? "その他" : Category.Trim();
        Memo = (Memo ?? string.Empty).Trim();
        RepeatCycle = EffectiveRepeatCycle;
        RepeatMonthly = RepeatCycle == RepeatMonthlyCycle;

        if (Amount is < 0)
        {
            Amount = null;
        }
    }

    /// <summary>繰り返し1回分だけ期限を進めた日付。繰り返しなしなら同じ日付。</summary>
    public DateOnly AddOneCycle(DateOnly date) => EffectiveRepeatCycle switch
    {
        RepeatWeekly => date.AddDays(7),
        RepeatMonthlyCycle => date.AddMonths(1),
        RepeatYearly => date.AddYears(1),
        _ => date
    };

    /// <summary>
    /// 完了したときに次回の期限を求める。
    /// 期限を大きく過ぎてから完了しても、次回が過去の日付にならないよう未来まで進める。
    /// </summary>
    public DateOnly NextDueDate(DateOnly today)
    {
        var next = AddOneCycle(DueDate);
        var guard = 0;
        while (next <= today && guard < 1000)
        {
            next = AddOneCycle(next);
            guard++;
        }

        return next;
    }

    public static string NormalizeRepeatCycle(string? cycle, bool legacyRepeatMonthly)
    {
        return cycle?.Trim().ToLowerInvariant() switch
        {
            RepeatWeekly => RepeatWeekly,
            RepeatMonthlyCycle => RepeatMonthlyCycle,
            RepeatYearly => RepeatYearly,
            RepeatNone => RepeatNone,
            // 旧データ（項目なし・空文字）は RepeatMonthly から判定する
            _ => legacyRepeatMonthly ? RepeatMonthlyCycle : RepeatNone
        };
    }
}
