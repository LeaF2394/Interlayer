// (c)2024-2026 Team Pawouch
// IModEntry.cs - 2026-11-28 22:11:06

#nullable enable
using Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Bridge.Api;

namespace Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Addon.Api;

public interface IModEntry {
	void OnLoad(IRuntime   runtime);
	void OnUnload(IRuntime runtime);
}
