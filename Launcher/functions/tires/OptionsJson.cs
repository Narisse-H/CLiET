using System;

namespace Launcher.functions.tires;

public sealed class OptionsJson
{
	public Basic_Setting BasicPage { get; set; } = new();
	public Game_Setting GamePage { get; set; } = new();
	public Java_Setting JavaPage { get; set; } = new();
}

public sealed class Basic_Setting
{
	public string OptionsPath { get; set; } = string.Empty;
	public bool LauncherVisible { get; set; } = false;
	public bool VersionIsolation { get; set; } = false;
}

public sealed class Game_Setting
{
	public string GameDirectory { get; set; } = string.Empty;
	public int MemoryMb { get; set; } = 4096;
}

public sealed class Java_Setting
{
	public string JavaPath { get; set; } = string.Empty;
}
