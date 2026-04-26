using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Timers;
using System.Linq;

namespace WarmupControl;

public class WarmupControl : BasePlugin
{
    public override string ModuleName => "Warmup Control";
    public override string ModuleVersion => "1.0.0";

    private int lastPlayerCount = 0;

    public override void Load(bool hotReload)
    {
        AddTimer(5.0f, CheckPlayers, TimerFlags.REPEAT);
    }

    private void CheckPlayers()
    {
        var players = Utilities.GetPlayers().Where(p => p != null && p.IsValid && !p.IsBot).ToList();
        int count = players.Count();

        if (count != lastPlayerCount)
        {
            lastPlayerCount = count;
            
            if (count >= 2)
            {
                Server.ExecuteCommand("mp_warmup_end");
            }
            else if (count == 1)
            {
                Server.ExecuteCommand("mp_warmup_start");
            }
        }
    }
}
