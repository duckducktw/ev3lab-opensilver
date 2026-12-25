using System;
using System.Windows.Media;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class ToolBase : ITool
{
	public virtual Color? PreviewColor => null;

	public virtual void GridTapped(IToolContext context)
	{
	}

	public virtual void GridRightTapped(IToolContext context)
	{
	}

	public virtual void GridDraggedOver(IToolContext context)
	{
	}

	public virtual void GridHoveredOver(IToolContext context)
	{
	}

	public virtual void Aborted(IToolContext context)
	{
	}

	public virtual void KeyTyped(IToolContext context, string key)
	{
	}

	public virtual void GridDragEnded(IToolContext context)
	{
	}

	public virtual void GridDragStarted(IToolContext context)
	{
	}

	public virtual void SelectionChanged(IToolContext context)
	{
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		return (object)obj.GetType() == GetType();
	}

	public override int GetHashCode()
	{
		return GetType().GetHashCode();
	}
}
