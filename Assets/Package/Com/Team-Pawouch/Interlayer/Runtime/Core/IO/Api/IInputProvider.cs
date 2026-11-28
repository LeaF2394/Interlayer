// (c)2024-2026 Team Pawouch
// IInputProvider.cs - 2026-11-28 17:11:44

#nullable enable
using System;
using Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Api;

namespace Package.Com.Team_Pawouch.Interlayer.Runtime.Core.IO.Api;

public interface IInputProvider : IClass {
	void Subscribe(string   action, Action<IInputValue>? started = null, Action<IInputValue>? performed = null, Action<IInputValue>? canceled = null);
	void Unsubscribe(string action, Action<IInputValue>? started = null, Action<IInputValue>? performed = null, Action<IInputValue>? canceled = null);
}
