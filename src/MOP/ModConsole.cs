using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MSCLoader;

namespace MOP
{
internal sealed class ModConsole : MSCLoader.ModConsole
{
	private static readonly List<string> messages = new List<string>();

	public static void Log(string message)
	{
		Add(message);
		MSCLoader.ModConsole.Log(message);
	}

	public static void LogError(string message)
	{
		Add("[ERROR] " + message);
		MSCLoader.ModConsole.LogError(message);
	}

	public static void LogWarning(string message)
	{
		Add("[WARNING] " + message);
		MSCLoader.ModConsole.LogWarning(message);
	}

	public static void LogSilentError(string message)
	{
		Add("[SILENT_ERROR] " + message);
		MSCLoader.ModConsole.Log("<color=red>" + message + "</color>");
	}

	private static void Add(string message)
	{
		message = message.Replace("[MOP] ", "");
		message = message.Replace("<color=yellow>", "[WARNING] ");
		message = message.Replace("<color=green>", "[SYSTEM] ");
		message = message.Replace("<color=red>", "[ERROR] ");
		message = message.Trim();
		message = $"{DateTime.Now:HH:mm:ss.fff}: {message}";
		string[] array = message.Split(new char[1] { '\n' });
		for (int i = 0; i < array.Length; i++)
		{
			if (i >= 1)
			{
				array[i] = new string(' ', 10) + array[i];
			}
			array[i] = Regex.Replace(array[i], "<(.*?)>", "");
		}
		messages.Add(string.Join("\n", array));
	}

	public static List<string> GetMessages()
	{
		return messages;
	}
}
}
