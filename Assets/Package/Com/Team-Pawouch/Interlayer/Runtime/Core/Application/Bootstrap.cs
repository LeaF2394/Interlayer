// (c)2024-2026 Team Pawouch
// Bootstrap.cs - 2026-11-26 02:11:44

#nullable enable
using System;
using System.Collections.Generic;
using Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Addon;
using Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Addon.Api;
using Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Api;
using Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Bridge.Api;
using Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Kernel;
using UnityEngine;
using Debug = System.Diagnostics.Debug;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Package.Com.Team_Pawouch.Interlayer.Runtime.Core.App;

internal static class Bootstrap {
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void Subsystem() {
		string[] commands = Environment.GetCommandLineArgs();
		Class.Install();
		Singleton.Install();

		Class<AppPath>.SetConstructor(AppPath.GetConstructor());
		Class<CSharpCLR>.SetConstructor(CSharpCLR.GetConstructor());
		Class<IModLoader>.SetConstructor(ModLoader.GetConstructor());
		Class<IRuntime>.SetConstructor(Bridge.Runtime.GetConstructor());

		Singleton<AppPath>.Construct();
		DisposeHelper<AppPath>();

		Debug.Assert(Singleton<AppPath>.ClassInstance != null, "Singleton<AppPath>.ClassInstance != null");

		App.Install(commands, Singleton<AppPath>.ClassInstance, set => {
			DisposeHelper<CSharpCLR>();
			DisposeHelper<IModLoader>();
			DisposeHelper<IRuntime>();

			Singleton<CSharpCLR>.Construct();
			Singleton<IModLoader>.Construct();
			Singleton<IRuntime>.Construct();
		});
	}

	private static void DisposeHelper<T>() where T : class, ISingleton {
		Application.quitting -= Singleton<T>.Dispose;
		Application.quitting += Singleton<T>.Dispose;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Boot() {
		Debug.Assert(Singleton<IModLoader>.ClassInstance != null, "Singleton<IModLoader>.ClassInstance != null");
		Debug.Assert(Singleton<AppPath>.ClassInstance    != null, "Singleton<AppPath>.ClassInstance != null");

		Singleton<IModLoader>.ClassInstance.LoadAll(Singleton<AppPath>.ClassInstance.ModsPath);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Run() {
		Debug.Assert(Singleton<IRuntime>.ClassInstance   != null, "Singleton<IRuntime>.ClassInstance != null");
		Debug.Assert(Singleton<IModLoader>.ClassInstance != null, "Singleton<IModLoader>.ClassInstance != null");

		Singleton<IRuntime>.ClassInstance.Install();
		Singleton<IModLoader>.ClassInstance.Run(Singleton<IModLoader>.ClassInstance.LoadedMods, Singleton<IRuntime>.ClassInstance);
	}
}

// END FILE
