using System;
using System.Collections.Generic;
using System.Text;
using Launcher.functions.tires;

namespace Launcher.functions;

public static class OptionsTool
{
	public static OptionsJson Load()
	{
		var options = JsonTool.LoadOptions<OptionsJson>() ?? new OptionsJson();
		ApplyDefaults(options);
		return options;
	}

	public static void Save(OptionsJson options)
	{
		JsonTool.SaveOptions(options);
	}

	private static void ApplyDefaults(OptionsJson options)
	{
		if (string.IsNullOrWhiteSpace(options.BasicPage.OptionsPath))
		{
			options.BasicPage.OptionsPath = JsonTool.GetPath();
		}
	}
}
