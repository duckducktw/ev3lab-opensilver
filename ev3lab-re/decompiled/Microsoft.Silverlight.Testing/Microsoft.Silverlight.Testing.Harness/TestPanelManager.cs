using System.Windows;
using System.Windows.Controls;

namespace Microsoft.Silverlight.Testing.Harness;

public class TestPanelManager
{
	private ITestPage _testPage;

	private bool _dirty;

	internal ITestPage TestPage
	{
		get
		{
			return _testPage;
		}
		set
		{
			_testPage = value;
		}
	}

	public Panel TestPanel
	{
		get
		{
			_dirty = true;
			return _testPage.TestPanel;
		}
	}

	public void ClearUsedChildren()
	{
		if (_dirty)
		{
			ClearChildren();
		}
	}

	public void ClearChildren()
	{
		if (_testPage != null && _testPage.TestPanel != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)_testPage.TestPanel.Children).Clear();
		}
		_dirty = false;
	}
}
