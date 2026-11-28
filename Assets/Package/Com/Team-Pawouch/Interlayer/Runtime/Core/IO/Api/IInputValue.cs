// (c)2024-2026 Team Pawouch
// IInputValue.cs - 2026-11-28 21:11:09

#nullable enable
namespace Package.Com.Team_Pawouch.Interlayer.Runtime.Core.IO.Api;

public interface IInputValue {
	T ReadValue<T>();

	bool Pressed();
	bool Held();
	bool Released();
}
