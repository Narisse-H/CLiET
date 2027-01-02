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

	//GetPath: return file path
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

	//JSON Functions: input file path
	public static void SaveOptions<T>(T data_tires, string file_path)
	{
		File.WriteAllText(
		file_path,
		JsonSerializer.Serialize(data_tires, Options));
	}

	public static T? Load<T>(string file_path) where T : class
	{
		if (!File.Exists(file_path))
		{
			return null;
		}

		try
		{
			return JsonSerializer.Deserialize<T>(
				File.ReadAllText(file_path),
				Options);
		}
		catch (JsonException)
		{
			return null;
		}
	}
}
