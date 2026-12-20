using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public class TreeBookmark
{
	private string _name;

	private TreeBookmarkVisualAccessorFunc _visualAccessor;

	private TreeBookmarkElementAccessorFunc _elementAccessor;

	private ITreeElementViewModel _treeElement;

	public string Name => _name;

	public TreeBookmark(string name, TreeBookmarkVisualAccessorFunc visualAccessor, ITreeElementViewModel treeElement)
	{
		_name = name;
		_visualAccessor = visualAccessor;
		_elementAccessor = null;
		_treeElement = treeElement;
	}

	public TreeBookmark(string name, TreeBookmarkVisualAccessorFunc visualAccessor, TreeBookmarkElementAccessorFunc elementAccessor)
	{
		_name = name;
		_visualAccessor = visualAccessor;
		_treeElement = elementAccessor();
		_elementAccessor = elementAccessor;
	}

	private DependencyObject GetVisual(bool useCached)
	{
		if (!useCached && _visualAccessor != null)
		{
			return _visualAccessor();
		}
		return (DependencyObject)(object)_treeElement.Visual;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public DependencyObject GetCachedVisual()
	{
		return GetVisual(useCached: true);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public DependencyObject GetCurrentVisual()
	{
		return GetVisual(useCached: false);
	}

	public ITreeElementViewModel GetElement(bool useCached)
	{
		if (!useCached && _elementAccessor != null)
		{
			_treeElement = _elementAccessor();
		}
		return _treeElement;
	}
}
