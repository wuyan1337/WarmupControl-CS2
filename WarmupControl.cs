using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Timers;
using System.Linq;

namespace WarmupControl;

public class WarmupControl : BasePlugin
{
    public override string ModuleName => "Warmup Control";
    public override string ModuleVersion => "1.1.0";

    public override void Load(bool hotReload)
    {
        AddTimer(3.0f, CheckPlayers, TimerFlags.REPEAT);
    }

    private void CheckPlayers()
    {
        var players = Utilities.GetPlayers()
            .Where(p => p != null && p.IsValid && !p.IsBot)
            .ToList();
        int count = players.Count;

        var rules = Utilities.FindAllEntitiesByDesignerName<CCSGameRulesProxy>("cs_gamerules").FirstOrDefault()?.GameRules;
        bool isWarmup = rules?.WarmupPeriod ?? false;

        if (isWarmup && count >= 2)
        {
            Server.ExecuteCommand("mp_warmup_end");
        }
        else if (!isWarmup && count < 2)
        {
            Server.ExecuteCommand("mp_warmup_start");
        }
    }
}
