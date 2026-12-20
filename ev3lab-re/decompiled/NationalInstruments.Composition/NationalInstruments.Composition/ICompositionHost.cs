using System;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Primitives;
using System.Reflection;
using System.Windows.Threading;

namespace NationalInstruments.Composition;

public interface ICompositionHost : IDisposable
{
	CompositionContainer CompositionContainer { get; }

	Dispatcher Dispatcher { get; }

	string ComponentDirectory { get; }

	bool IsDisposed { get; }

	T CreateInstance<T>() where T : class, new();

	T GetExportedValue<T>();

	T GetExportedValueOrDefault<T>();

	void AddToComposition(Assembly assembly);

	void AddToComposition(ComposablePartCatalog composablePartCatalog);

	bool CheckAccess();
}
