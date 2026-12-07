using System.IO;
using UnityEngine;

namespace MOP.Common
{
internal class Paths
{
	public const string LogFolderName = "MOP_Logs";

	public const string DefaultErrorLogName = "MOP_Crash";

	public const string DefaultReportLogName = "MOP_Report";

	public const string BugReportFileName = "MOP Bug Report";

	public const string SaveFileBugsReport = "SaveFileBugsReport";

	public static string MopSettingsFile = Path.Combine(MOP.ModConfigPath, "settings.json");

	public static string LogFolder
	{
		get
		{
			string text = Path.Combine(RootPath, "MOP_Logs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
	}

	public static bool LogDirectoryExists => Directory.Exists(LogFolder);

	public static string RootPath => Application.dataPath.Replace("/mysummercar_Data", "");

	public static string OutputLogPath => RootPath + "/output_log.txt";

	public static string BugReportPath => RootPath + "/MOP_bugreport";
}
}
