using System;
using System.IO;
using System.Text.Json;

//namespace: need to change if the projects changed.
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

	public static string GetPath(string path)
	{
		return Path.Combine(path, "Options.json");
	}

	public static void SaveOptions<T>(T data_tires, string path)
	{
		File.WriteAllText(
		path,
		JsonSerializer.Serialize(data_tires, Options));
	}

	public static T? Load<T>(string load_path) where T : class
	{
		var path = GetPath(load_path);

		if (!File.Exists(path))
		{
			return null;
		}

		try
		{
			return JsonSerializer.Deserialize<T>(
				File.ReadAllText(path),
				Options);
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
