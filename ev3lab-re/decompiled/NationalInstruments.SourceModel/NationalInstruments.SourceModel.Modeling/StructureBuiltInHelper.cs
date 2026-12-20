using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class StructureBuiltInHelper
{
	private Node _node;

	public Structure Structure => (Structure)_node.Parent.Parent;

	public NestedDiagram NestedDiagram => (NestedDiagram)_node.Parent;

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public bool CanDelete => false;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparentable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public bool Reparentable => false;

	public StructureBuiltInHelper(Node node)
	{
		_node = node;
	}

	public void EnsureView()
	{
		EnsureViewHorizontal();
		EnsureViewVertical();
	}

	public void EnsureViewVertical()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		double width = Structure.Width;
		Size minimumSize = Structure.MinimumSize;
		if (width < minimumSize.Width)
		{
			return;
		}
		double height = Structure.Height;
		Size minimumSize2 = Structure.MinimumSize;
		if (!(height < minimumSize2.Height))
		{
			if (_node.Top < 0.0)
			{
				_node.Top = 0.0;
			}
			double height2 = Structure.Height;
			Thickness outerBorderThickness = Structure.OuterBorderThickness;
			double num = height2 - outerBorderThickness.Bottom;
			Thickness outerBorderThickness2 = Structure.OuterBorderThickness;
			double num2 = num - outerBorderThickness2.Top - _node.Height;
			if (_node.Top > num2)
			{
				_node.Top = num2;
			}
		}
	}

	public void EnsureViewHorizontal()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		double width = Structure.Width;
		Size minimumSize = Structure.MinimumSize;
		if (width < minimumSize.Width)
		{
			return;
		}
		double height = Structure.Height;
		Size minimumSize2 = Structure.MinimumSize;
		if (!(height < minimumSize2.Height))
		{
			if (_node.Left < 0.0)
			{
				_node.Left = 0.0;
			}
			double width2 = Structure.Width;
			Thickness outerBorderThickness = Structure.OuterBorderThickness;
			double num = width2 - outerBorderThickness.Right;
			Thickness outerBorderThickness2 = Structure.OuterBorderThickness;
			double num2 = num - outerBorderThickness2.Left - _node.Width;
			if (_node.Left > num2)
			{
				_node.Left = num2;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static bool SkipVerticalAdjustmentForStructureResize(object targetElement)
	{
		if (targetElement is IStructureBuiltIn && !((IStructureBuiltIn)targetElement).DoVerticalAdjustmentForStructureResize)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static bool SkipHorizontalAdjustmentForStructureResize(object targetElement)
	{
		if (targetElement is IStructureBuiltIn && !((IStructureBuiltIn)targetElement).DoHorizontalAdjustmentForStructureResize)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static bool SkipHandleOverlappingStructures(object targetElement)
	{
		if (targetElement is IStructureBuiltIn && !((IStructureBuiltIn)targetElement).DoHandleOverlappingStructures)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static bool SkipHandleViewElement(object targetElement)
	{
		if (targetElement is IStructureBuiltIn && !((IStructureBuiltIn)targetElement).DoHandleViewElement)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static bool SkipHandleNestedDiagramBoundsChangeVertical(object targetElement)
	{
		if (targetElement is IStructureBuiltIn && !((IStructureBuiltIn)targetElement).DoHandleNestedDiagramBoundsChangeVertical)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static bool SkipHandleNestedDiagramBoundsChangeHorizontal(object targetElement)
	{
		if (targetElement is IStructureBuiltIn && !((IStructureBuiltIn)targetElement).DoHandleNestedDiagramBoundsChangeHorizontal)
		{
			return true;
		}
		return false;
	}
}
