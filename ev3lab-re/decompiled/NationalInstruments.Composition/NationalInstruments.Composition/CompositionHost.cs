using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Primitives;
using System.Reflection;
using System.Windows;
using System.Windows.Resources;
using System.Windows.Threading;

namespace NationalInstruments.Composition;

[Export(typeof(ICompositionHost))]
public sealed class CompositionHost : DependencyObject, ICompositionHost, IDisposable
{
	private bool _disposed;

	private CompositionContainer _container;

	private CompositionContainer _containerDisposeAtTheEnd;

	private HashSet<Assembly> _composedAssemblies;

	private CompositionSet _compositionSet;

	private AggregateCatalog _catalog;

	public CompositionContainer CompositionContainer
	{
		get
		{
			ThrowIfDisposed();
			return _container;
		}
	}

	CompositionContainer ICompositionHost.CompositionContainer => CompositionContainer;

	string ICompositionHost.ComponentDirectory
	{
		get
		{
			ThrowIfDisposed();
			return string.Empty;
		}
	}

	public bool IsDisposed => _disposed;

	Dispatcher ICompositionHost.Dispatcher
	{
		get
		{
			ThrowIfDisposed();
			return ((DependencyObject)this).Dispatcher;
		}
	}

	public CompositionHost()
	{
		_composedAssemblies = new HashSet<Assembly>();
	}

	public CompositionHost CreateDuplicateHost()
	{
		ThrowIfDisposed();
		return _compositionSet.CreateHost();
	}

	internal void Initialize(CompositionSet set, CompositionContainer container, CompositionContainer containerDisposeAtTheEnd, AggregateCatalog catalog)
	{
		ThrowIfDisposed();
		_compositionSet = set;
		_container = container;
		_containerDisposeAtTheEnd = containerDisposeAtTheEnd;
		_catalog = catalog;
	}

	public static ICompositionHost InitializeWithCatalog(ComposablePartCatalog catalog, string componentDirectory)
	{
		return InitializeWithCatalog(null, catalog, componentDirectory);
	}

	public static ICompositionHost InitializeWithCatalog(ComposablePartCatalog rootCatalog, ComposablePartCatalog leafCatalog, string componentDirectory)
	{
		CompositionSet compositionSet = CompositionSet.FindCompositionSet(rootCatalog, leafCatalog);
		if (compositionSet == null)
		{
			compositionSet = new CompositionSet(rootCatalog, leafCatalog, componentDirectory);
		}
		return compositionSet.CreateHost();
	}

	T ICompositionHost.CreateInstance<T>()
	{
		ThrowIfDisposed();
		return _container.CreateInstance<T>();
	}

	T ICompositionHost.GetExportedValue<T>()
	{
		ThrowIfDisposed();
		return _container.GetExportedValue<T>();
	}

	T ICompositionHost.GetExportedValueOrDefault<T>()
	{
		ThrowIfDisposed();
		return _container.GetExportedValueOrDefault<T>();
	}

	void ICompositionHost.AddToComposition(Assembly assembly)
	{
		ThrowIfDisposed();
		if (!_composedAssemblies.Contains(assembly) && !_compositionSet.LeafAssemblies.Contains(assembly))
		{
			Attribute customAttribute = Attribute.GetCustomAttribute(assembly, typeof(ParticipatesInCompositionAttribute));
			if (customAttribute != null)
			{
				_composedAssemblies.Add(assembly);
				_catalog.Catalogs.Add(new AssemblyCatalog(assembly));
			}
		}
	}

	void ICompositionHost.AddToComposition(ComposablePartCatalog composablePartCatalog)
	{
		ThrowIfDisposed();
		_catalog.Catalogs.Add(composablePartCatalog);
	}

	private void ThrowIfDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException(((object)this).GetType().ToString());
		}
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			_compositionSet.RemoveFromSet(_container);
			_container.Dispose();
			if (_containerDisposeAtTheEnd != null)
			{
				_containerDisposeAtTheEnd.Dispose();
			}
		}
	}

	public static CompositionHost InitializeNew(ComposablePartCatalog catalog)
	{
		if (catalog == null)
		{
			catalog = CreateCatalog();
		}
		return InitializeNew(null, catalog);
	}

	public static CompositionHost InitializeNewRespectingForRootCatalog(ComposablePartCatalog catalog)
	{
		if (catalog == null)
		{
			catalog = CreateCatalog();
		}
		ComposablePartCatalog rootCatalog = new FilteredCatalog(catalog, (ComposablePartDefinition t) => t.Metadata.ContainsKey("ForRootCatalog"));
		ComposablePartCatalog leafCatalog = new FilteredCatalog(catalog, (ComposablePartDefinition t) => !t.Metadata.ContainsKey("ForRootCatalog"));
		return InitializeNew(rootCatalog, leafCatalog);
	}

	public static ComposablePartCatalog CreateCatalog()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		AggregateCatalog aggregateCatalog = new AggregateCatalog();
		foreach (AssemblyPart item in (PresentationFrameworkCollection<AssemblyPart>)(object)Deployment.Current.Parts)
		{
			StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(item.Source, UriKind.Relative)).Result;
			Assembly assembly = new AssemblyPart().Load(resourceStream.Stream);
			if (Attribute.GetCustomAttribute(assembly, typeof(ParticipatesInCompositionAttribute)) is ParticipatesInCompositionAttribute)
			{
				aggregateCatalog.Catalogs.Add(new AssemblyCatalog(assembly));
			}
		}
		return aggregateCatalog;
	}

	public static CompositionHost InitializeNew(ComposablePartCatalog rootCatalog, ComposablePartCatalog leafCatalog)
	{
		CompositionSet compositionSet = CompositionSet.FindCompositionSet(rootCatalog, leafCatalog);
		if (compositionSet == null)
		{
			compositionSet = new CompositionSet(rootCatalog, leafCatalog);
		}
		return compositionSet.CreateHost();
	}

	public static ICompositionHost InitializeWithCatalog(ComposablePartCatalog catalog)
	{
		return InitializeNew(catalog);
	}

	public static ICompositionHost InitializeWithCatalog(ComposablePartCatalog rootCatalog, ComposablePartCatalog leafCatalog)
	{
		return InitializeNew(rootCatalog, leafCatalog);
	}

	bool ICompositionHost.CheckAccess()
	{
		ThrowIfDisposed();
		return ((DependencyObject)this).CheckAccess();
	}
}
