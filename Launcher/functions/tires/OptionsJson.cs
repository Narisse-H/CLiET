using System;

namespace Launcher.functions.tires;

public sealed class Java_Setting
{
	public string JavaPath { get; set; } = string.Empty;
}

public sealed class Basic_Setting
{
	public string OptionsPath { get; set; } = string.Empty;
}

public sealed class Setting_File
{
	public string JavaPath { get; set; } = string.Empty;
	public string GameDirectory { get; set; } = string.Empty;
	public int MemoryMb { get; set; } = 4096;
	public string LastVersionId { get; set; } = string.Empty;
}
