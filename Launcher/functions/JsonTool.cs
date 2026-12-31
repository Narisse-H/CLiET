using System;
using System.IO;
using System.Text.Json;
using Launcher.functions.tires;


namespace Launcher.functions;

public static class JsonTool
{
	private static readonly JsonSerializerOptions Options = new()
	{
		WriteIndented = true,
		PropertyNameCaseInsensitive = false,
	};

	public static string GetPath()
	{
		var dir = Path.Combine(AppContext.BaseDirectory, "config");
		Directory.CreateDirectory(dir);
		return Path.Combine(dir, "Options.json");
	}

	public static void SaveOptions<T>(T data_tires)
	{
		File.WriteAllText(
			GetPath(),
			JsonSerializer.Serialize(data_tires, Options));
	}

	public static Setting_File? LoadOptions()
	{
		var path = GetPath();

		if (!File.Exists(path))
		{
			return null;
		}

		try
		{
			return JsonSerializer.Deserialize<Setting_File>(
				File.ReadAllText(path));
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
