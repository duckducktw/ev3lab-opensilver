using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Primitives;
using System.Reflection;
using System.Windows;
using System.Windows.Resources;

namespace NationalInstruments.Composition;

public class CompositionSet : IDisposable
{
	public const string DisposeLeafPartAfterEverythingElse = "DisposeLeafPartAfterEverythingElse";

	public const string ForRootCatalog = "ForRootCatalog";

	private static List<CompositionSet> _compositionSets = new List<CompositionSet>();

	private CompositionContainer _rootContainer;

	private HashSet<Assembly> _rootAssemblies = new HashSet<Assembly>();

	private ComposablePartCatalog _rootCatalog;

	private HashSet<Assembly> _leafAssemblies = new HashSet<Assembly>();

	private ComposablePartCatalog _leafCatalog;

	private List<CompositionContainer> _activeLeftContainers = new List<CompositionContainer>();

	private int _lockCount;

	private bool _disposed;

	internal HashSet<Assembly> LeafAssemblies => _leafAssemblies;

	internal string ComponentPath { get; private set; }

	internal CompositionSet(ComposablePartCatalog rootCatalog, ComposablePartCatalog leafCatalog, string componentPath)
		: this(rootCatalog, leafCatalog)
	{
		ComponentPath = componentPath;
	}

	internal CompositionSet(IEnumerable<Assembly> assemblies, string componentPath)
		: this(assemblies)
	{
		ComponentPath = componentPath;
	}

	internal CompositionSet(ComposablePartCatalog rootCatalog, ComposablePartCatalog leafCatalog)
	{
		_compositionSets.Add(this);
		_rootCatalog = rootCatalog;
		_leafCatalog = leafCatalog;
		if (_rootCatalog != null)
		{
			_rootContainer = new CompositionContainer(_rootCatalog, isThreadSafe: true, new ExportProvider[0]);
		}
	}

	private CompositionSet(IEnumerable<Assembly> assemblies)
	{
		_compositionSets.Add(this);
		AggregateCatalog aggregateCatalog = new AggregateCatalog();
		AggregateCatalog aggregateCatalog2 = new AggregateCatalog();
		_rootCatalog = aggregateCatalog;
		_leafCatalog = aggregateCatalog2;
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				if (Attribute.GetCustomAttribute(assembly, typeof(ParticipatesInCompositionAttribute)) is ParticipatesInCompositionAttribute participatesInCompositionAttribute)
				{
					if (participatesInCompositionAttribute.RootCatalog)
					{
						_rootAssemblies.Add(assembly);
						AssemblyCatalog item = new AssemblyCatalog(assembly);
						aggregateCatalog.Catalogs.Add(item);
					}
					else
					{
						_leafAssemblies.Add(assembly);
						AssemblyCatalog item2 = new AssemblyCatalog(assembly);
						aggregateCatalog2.Catalogs.Add(item2);
					}
				}
			}
			catch (Exception)
			{
			}
		}
		if (_rootAssemblies.Count != 0)
		{
			_rootContainer = new CompositionContainer(_rootCatalog, isThreadSafe: true, new ExportProvider[0]);
		}
	}

	internal void Lock()
	{
		_lockCount++;
	}

	internal void Unlock()
	{
		_lockCount--;
		DisposeIfReady();
	}

	internal CompositionHost CreateHost()
	{
		AggregateCatalog aggregateCatalog = new AggregateCatalog(_leafCatalog);
		Func<ComposablePartDefinition, bool> disposeAtTheEnd = (ComposablePartDefinition part) => part.Metadata.ContainsKey("DisposeLeafPartAfterEverythingElse");
		ComposablePartCatalog catalog = new FilteredCatalog(aggregateCatalog, (ComposablePartDefinition part) => !disposeAtTheEnd(part));
		ComposablePartCatalog catalog2 = new FilteredCatalog(aggregateCatalog, disposeAtTheEnd);
		ExportProvider[] providers = null;
		if (_rootContainer != null)
		{
			providers = new ExportProvider[1] { _rootContainer };
		}
		CompositionContainer compositionContainer = new CompositionContainer(catalog2, isThreadSafe: true, providers);
		providers = new ExportProvider[1] { compositionContainer };
		CompositionContainer compositionContainer2 = new CompositionContainer(catalog, isThreadSafe: true, providers);
		_activeLeftContainers.Add(compositionContainer2);
		CompositionHost compositionHost = (CompositionHost)compositionContainer2.GetExportedValue<ICompositionHost>();
		compositionHost.Initialize(this, compositionContainer2, compositionContainer, aggregateCatalog);
		return compositionHost;
	}

	internal void RemoveFromSet(CompositionContainer container)
	{
		if (_activeLeftContainers.Contains(container))
		{
			_activeLeftContainers.Remove(container);
		}
		DisposeIfReady();
	}

	internal void DisposeIfReady()
	{
		if (_activeLeftContainers.Count == 0 && _lockCount == 0)
		{
			Dispose();
		}
	}

	internal static CompositionSet FindCompositionSet(ComposablePartCatalog rootCatalog, ComposablePartCatalog leafCatalog)
	{
		foreach (CompositionSet compositionSet in _compositionSets)
		{
			if (compositionSet._rootCatalog == rootCatalog && compositionSet._leafCatalog == leafCatalog)
			{
				return compositionSet;
			}
		}
		return null;
	}

	internal static CompositionSet FindCompositionSet(string componentPath)
	{
		foreach (CompositionSet compositionSet in _compositionSets)
		{
			if (compositionSet.ComponentPath == componentPath)
			{
				return compositionSet;
			}
		}
		return null;
	}

	public void Dispose()
	{
		Dispose(freeManagedObjectsAlso: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool freeManagedObjectsAlso)
	{
		if (_disposed)
		{
			return;
		}
		if (freeManagedObjectsAlso)
		{
			if (_compositionSets.Contains(this))
			{
				_compositionSets.Remove(this);
			}
			CompositionContainer rootContainer = _rootContainer;
			if (rootContainer != null)
			{
				rootContainer.Dispose();
				_rootContainer = null;
			}
		}
		_disposed = true;
	}

	public static IDisposable InitCompositionSet()
	{
		return InitCompositionSet(string.Empty);
	}

	public static IDisposable InitCompositionSet(string componentPath)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		CompositionSetLock compositionSetLock = null;
		List<Assembly> list = new List<Assembly>();
		foreach (AssemblyPart item in (PresentationFrameworkCollection<AssemblyPart>)(object)Deployment.Current.Parts)
		{
			StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(item.Source, UriKind.Relative)).Result;
			Assembly assembly = new AssemblyPart().Load(resourceStream.Stream);
			if (Attribute.GetCustomAttribute(assembly, typeof(ParticipatesInCompositionAttribute)) is ParticipatesInCompositionAttribute)
			{
				list.Add(assembly);
			}
		}
		CompositionSet set = new CompositionSet(list, componentPath);
		return new CompositionSetLock(set);
	}
}
