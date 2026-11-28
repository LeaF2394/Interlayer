// (c)2024-2026 Team Pawouch
// App.cs - 2026-11-28 22:11:46

#nullable enable
using System;
using UnityEngine;

namespace Package.Com.Team_Pawouch.Interlayer.Runtime.Core.App;

public static class App {
	public static AppSettings Settings { get; private set; } = AppSettings.Default;

	public static void Install(string[] command, AppPath path, Action<AppSettings> callback) {
		LoadProfile();
		callback(Settings);
		return;

		void LoadProfile() {
			Settings = AppSettings.Default;
			AppSettings? settings = AppSettings.Resolve(path.SettingsFile);

			if(settings != null) {
				Settings = settings;
				AppSettings.Write(path.SettingsFile, settings);
			}

			Debug.Log($"App: Loaded {path.SettingsFile}");
		}
	}

	public static void Shutdown() {
#if (UNITY_EDITOR)
		UnityEditor.EditorApplication.ExitPlaymode();
		return;
#endif

		Application.Quit();
	}
}
