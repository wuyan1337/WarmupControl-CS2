# WarmupControl for CS2

A CounterStrikeSharp plugin that automatically manages warmup based on player count.

## Features

- **1 player**: Automatically starts and maintains warmup indefinitely
- **2+ players**: Automatically ends warmup and starts the match
- **Player leaves**: If players drop back to 1, warmup restarts automatically

## Requirements

- Counter-Strike 2 Dedicated Server
- [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) v1.0.367 or later
- .NET 8.0 SDK (for building from source)

## Installation

### Option 1: Pre-compiled DLL

1. Download `WarmupControl.dll` from releases
2. Copy to `csgo/addons/counterstrikesharp/plugins/WarmupControl/`
3. Restart your server

### Option 2: Build from Source

1. Install .NET 8.0 SDK:
```bash
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 8.0
```

2. Clone this repository:
```bash
git clone https://github.com/YOUR_USERNAME/WarmupControl-CS2.git
cd WarmupControl-CS2
```

3. Build the plugin:
```bash
dotnet build -c Release
```

4. Copy the compiled DLL:
```bash
cp bin/Release/net8.0/WarmupControl.dll /path/to/csgo/addons/counterstrikesharp/plugins/WarmupControl/
```

## Configuration

Add these settings to your `server.cfg`:

```
// Enable warmup
mp_do_warmup_period 1
mp_warmuptime 999999
mp_warmup_pausetimer 1

// Disable bots
bot_quota 0
bot_join_after_player 0
```

Also update `gamemode_competitive.cfg`:

```
mp_warmuptime 999999
bot_quota 0
```

## How It Works

The plugin checks player count every 5 seconds:
- When player count changes from 1 to 2+: executes `mp_warmup_end`
- When player count drops to 1: executes `mp_warmup_start`

## Compatibility

- Tested on CS2 dedicated servers (Linux)
- CounterStrikeSharp v1.0.367
- .NET 8.0

## License

MIT License

## Credits

Created for Shinori HvH servers
