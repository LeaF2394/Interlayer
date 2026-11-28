// (c)2024-2026 Team Pawouch
// CSharpEnvironment.cs - 2026-11-27 18:11:44

#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Package.Com.Team_Pawouch.Interlayer.Runtime.Core.Kernel;

internal sealed class CSharpEnvironment : MarshalByRefObject {
	private readonly List<Assembly?> _assembly;
	private          Assembly?       _latest;

	internal CSharpEnvironment() {
		_assembly = [];

		AppDomain.CurrentDomain.AssemblyResolve += (_, e) => {
			string name = new AssemblyName(e.Name).Name;

			return UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies().FirstOrDefault(assembly => string.Equals(assembly.GetName().Name, name, StringComparison.OrdinalIgnoreCase));
		};
	}

	internal void Load(byte[] bin) {
		_latest = null;
		Assembly? asm = UnityEngine.Assemblies.CurrentAssemblies.LoadFromBytes(bin);
		_assembly.Add(asm);
		_latest = asm;
	}

	internal object? InvokeStatic(string typeFullName, string methodName, object?[] args) {
		Type?       type   = _assembly.FirstOrDefault(asm => asm?.GetType(typeFullName) != null)?.GetType(typeFullName);
		MethodInfo? method = type?.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);
		return method?.Invoke(null, args);
	}

	internal object? Invoke(string typeFullName, string methodName, object?[] args) {
		Type? type = _assembly.FirstOrDefault(asm => asm?.GetType(typeFullName) != null)?.GetType(typeFullName);
		if(type == null) return null;
		object      instance = Activator.CreateInstance(type);
		MethodInfo? method   = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Instance);
		return method?.Invoke(instance, args);
	}

	internal object? ResolveEntry(Type attributeType, out string? error) {
		error = null;
		if(_latest == null) {
			error = "Assembly not loaded";
			return null;
		}

		Type[] types;
		try {
			types = _latest.GetTypes();
		}
		catch(ReflectionTypeLoadException ex) {
			error = "Type scan failed: " + string.Join(" | ", ex.LoaderExceptions.Select(e => e?.Message ?? "unknown"));
			return null;
		}

		List<Type> candidates = [
			.. types
				.Where(t => t.GetCustomAttributesData().Any(a => a.AttributeType == attributeType))
		];

		if(candidates.Count == 0) {
			error = "No [ModEntry] class found";
			return null;
		}

		if(candidates.Count > 1) {
			error = "Multiple [ModEntry] classes: " + string.Join(", ", candidates.Select(t => t.FullName));
			return null;
		}

		Type t = candidates[0];
		if(t.IsAbstract || t.ContainsGenericParameters || t.GetConstructor(Type.EmptyTypes) == null) {
			error = $"'{t.FullName}' must be concrete with a public parameterless constructor";
			return null;
		}

		try {
			return Activator.CreateInstance(t);
		}
		catch(Exception ex) {
			error = $"Cannot instantiate '{t.FullName}': {ex.Message}";
			return null;
		}
	}
}
