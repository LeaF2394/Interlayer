// (c)2024-2026 Team Pawouch
// AppPath.cs - 2026-11-27 04:11:55

#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Api;
using UnityEngine;

namespace Package.Com.Team_Pawouch.Interlayer.Runtime.Core.App;

public sealed class AppPath : ISingleton {
	public Guid GUID { get; }

	public string InstanceName { get; set; }
	public int    InstanceId   { get; }

	public string BasePath    { get; }
	public string GamePath    { get; }
	public string PackagePath { get; }
	public string ModsPath    { get; }

	public string DBPath       { get; }
	public string SavesPath    { get; }
	public string SettingsFile { get; }

	private readonly Dictionary<string, string> Paths = new();

	public static Func<int, string, AppPath> GetConstructor() => (id, name) => new AppPath(id, name);

	private AppPath(int id, string name) {
		GUID         = Guid.NewGuid();
		InstanceName = name;
		InstanceId   = id;

		BasePath    = Path.GetFullPath(Path.Combine(Application.dataPath, "..")).Replace('\\', '/');
		GamePath    = Path.Combine(BasePath, $".{Application.productName.ToLower()}").Replace('\\', '/');
		PackagePath = Path.Combine(GamePath, "Packages").Replace('\\', '/');
		ModsPath    = Path.Combine(GamePath, "Mods").Replace('\\', '/');

		DBPath       = Application.persistentDataPath.Replace('\\', '/');
		SavesPath    = Path.Combine(DBPath, "Saves");
		SettingsFile = Path.Combine(DBPath, "Settings.json");
	}

	public void Construct(object[] args) {
		Directory.CreateDirectory(BasePath);
		Directory.CreateDirectory(GamePath);
		Directory.CreateDirectory(PackagePath);
		Directory.CreateDirectory(ModsPath);
		Directory.CreateDirectory(DBPath);
		Directory.CreateDirectory(SavesPath);

		if(!File.Exists(SettingsFile)) AppSettings.Write(SettingsFile, AppSettings.Default);
	}

	public void Deconstruct() {
		Paths.Clear();
	}

	public void AddPath(string path) {
		if(!Paths.TryAdd(path, path)) throw new ArgumentException($"Path {path} already exists");
		Directory.CreateDirectory(path);
	}
}

// END FILE
