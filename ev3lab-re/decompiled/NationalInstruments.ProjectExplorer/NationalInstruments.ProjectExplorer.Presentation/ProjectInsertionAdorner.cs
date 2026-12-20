using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace NationalInstruments.ProjectExplorer.Presentation;

public partial class ProjectInsertionAdorner : UserControl
{
	private ProjectItemControl _adornedItem;



	public ProjectInsertionAdorner(ProjectItemControl adornedItem)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		_adornedItem = adornedItem;
		Rectangle line = Line;
		Size renderSize = ((UIElement)_adornedItem).RenderSize;
		((FrameworkElement)line).Width = renderSize.Width;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_adornedItem.StackPanel).Children).Insert(0, (UIElement)(object)this);
	}

	public void Detach()
	{
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_adornedItem.StackPanel).Children).Remove((UIElement)(object)this);
	}

}
