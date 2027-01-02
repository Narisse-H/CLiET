using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

using Launcher.functions.tires;

namespace Launcher.functions;

public static class OptionsTool
{
	public static InitJson LoadInit()
	{
		var init_json = JsonTool.Load<InitJson>(JsonTool.GetPath()) ?? new InitJson();
		ApplyDefaults(init_json);
		return init_json;
	}

	public static OptionsJson LoadOptions(string path)
	{
		var options = JsonTool.Load<OptionsJson>(JsonTool.GetPath(path)) ?? new OptionsJson();
		return options;
	}

	public static void SaveOptions(InitJson init_options, OptionsJson options)
	{
		var directory = Path.GetDirectoryName(JsonTool.GetPath(init_options.OptionsPath));
		if (!string.IsNullOrEmpty(directory))
		{
			Directory.CreateDirectory(directory);
		}
		JsonTool.SaveOptions(options, JsonTool.GetPath(init_options.OptionsPath));
	}

	public static void SaveInitJson(InitJson init_options)
	{
		JsonTool.SaveOptions(init_options, JsonTool.GetPath());
	}

	private static void ApplyDefaults(InitJson options)
	{
		if (string.IsNullOrWhiteSpace(options.OptionsPath))
		{
			options.OptionsPath = GetConfigDirectory();
		}
	}

	private static string GetConfigDirectory()
	{
		var dir = Path.Combine(AppContext.BaseDirectory, "options");
		Directory.CreateDirectory(dir);
		return dir;
	}
}
