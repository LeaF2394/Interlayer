// (c)2024-2026 Team Pawouch
// AppSettings.cs - 2026-11-28 18:11:51

#nullable enable
using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Package.Com.Team_Pawouch.Interlayer.Runtime.Core.App;

[Serializable, JsonObject]
public record struct AppSettings(string PackageName, string Version, string Language) {
	[JsonProperty("package")]  public string PackageName { get; init; } = PackageName;
	[JsonProperty("version")]  public string Version     { get; init; } = Version;
	[JsonProperty("language")] public string Language    { get; init; } = Language;

	public static AppSettings Default => new(Application.productName, Application.version, Application.systemLanguage switch {
		SystemLanguage.ChineseSimplified  => "zh-CN",
		SystemLanguage.ChineseTraditional => "zh-TW",
		_                                 => "en-US"
	});

	public static AppSettings Resolve(string file)                  => JsonConvert.DeserializeObject<AppSettings>(File.ReadAllText(file));
	public static void        Write(string   file, AppSettings set) => File.WriteAllText(file, JsonConvert.SerializeObject(set, Formatting.Indented));
}
