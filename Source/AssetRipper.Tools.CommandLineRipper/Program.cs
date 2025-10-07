using AssetRipper.Export.Configuration;
using AssetRipper.Export.UnityProjects;
using AssetRipper.Import.Logging;
using AssetRipper.IO.Files;
using AssetRipper.Processing;

namespace AssetRipper.Tools.CommandLineRipper;

static class Program
{
	static void Main(string[] args)
	{
		if (args.Length == 0)
		{
			Console.WriteLine("No arguments provided.");
		}
		else
		{
			string settingsPath = args[0];
			string outputPath = args[1];
			string[] inputPaths = args.Skip(2).ToArray();
			Console.WriteLine("Ripping...");
			Console.WriteLine($"- settings: {settingsPath}");
			Console.WriteLine($"- output: {outputPath}");
			Console.WriteLine($"- input: {string.Join(", ", inputPaths)}");
			Rip(inputPaths, outputPath, settingsPath);
		}
	}

	private static void Rip(string[] inputPaths, string outputPath, string settingsPath)
	{
		Logger.Clear();
		Logger.Add(new ConsoleLogger(false));

		FullConfiguration settings = new();
		SerializedSettings loadedSettings = SerializedSettings.Load(settingsPath);
		settings.ImportSettings = loadedSettings.Import;
		settings.ProcessingSettings = loadedSettings.Processing;
		settings.ExportSettings = loadedSettings.Export;
		settings.LogConfigurationValues();

		ExportHandler exportHandler = new(settings);
		GameData gameData = exportHandler.LoadAndProcess(inputPaths, LocalFileSystem.Instance);
		PrepareExportDirectory(outputPath);
		exportHandler.Export(gameData, outputPath, LocalFileSystem.Instance);
	}

	private static void PrepareExportDirectory(string path)
	{
		if (Directory.Exists(path))
		{
			Logger.Info(LogCategory.Export, "Clearing export directory...");
			Directory.Delete(path, true);
		}
	}
}
