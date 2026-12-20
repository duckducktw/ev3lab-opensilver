using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal abstract class RegionGeometryBase : RegionGeometry
{
	private List<RegionGeometryBase> _children;

	internal static readonly DependencyProperty OriginalMatrixProperty;

	protected IList<RegionGeometryBase> Children => _children;

	public int LayoutFlags { get; protected set; }

	protected abstract bool IsDesiredCalculationDirty { get; }

	private new RegionGeometryBase Parent => base.Parent.AssertTypeOrNull<RegionGeometryBase>(new string[0]);

	private bool IsRoot => object.ReferenceEquals(base.Parent, null);

	protected RegionGeometryBase(RegionGeometryBase parent, IRegionLayoutSettingsProvider layoutSettings)
		: base(parent, layoutSettings)
	{
		parent?.AddChild(this);
	}

	public sealed override Transform UpdateElementTransform(Transform existingTransform)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		MatrixTransform val = (MatrixTransform)(object)((existingTransform is MatrixTransform) ? existingTransform : null);
		if (object.ReferenceEquals(val, null) || val.SafeIsFrozen<MatrixTransform>())
		{
			val = new MatrixTransform();
		}
		Matrix matrix;
		if (Visibility != RegionGeometryVisibility.Visible)
		{
			matrix = MathUtility.ZeroMatrix;
		}
		else
		{
			RegionGeometryBase regionGeometryBase = InitializeBounds(out var rootOffset, out var rootHeight, out var baseAngle);
			matrix = regionGeometryBase.GetTransformMatrix(this, rootOffset, rootHeight, baseAngle);
		}
		SetMatrix(val, matrix);
		return (Transform)(object)val;
	}

	public sealed override Point RelativeToScreen(Point point)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		RegionGeometryBase regionGeometryBase = InitializeBounds(out var rootOffset, out var rootHeight, out var baseAngle);
		return regionGeometryBase.RelativeToScreenCore(this, point, rootOffset, rootHeight, baseAngle);
	}

	public sealed override Point ScreenToRelative(Point point)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		RegionGeometryBase regionGeometryBase = InitializeBounds(out var rootOffset, out var rootHeight, out var baseAngle);
		return regionGeometryBase.ScreenToRelativeCore(this, point, rootOffset, rootHeight, baseAngle);
	}

	protected sealed override bool InvalidateLayoutSettingsCore(RegionLayoutInvalidatedEventArgs e)
	{
		int dirtyFlags = Dirty(e.Settings);
		for (RegionGeometryBase parent = Parent; parent != null; parent = parent.Parent)
		{
			parent.Dirty(dirtyFlags);
		}
		if (Children == null)
		{
			return IsDesiredCalculationDirty;
		}
		return true;
	}

	protected RegionGeometryBase GetRoot()
	{
		RegionGeometryBase regionGeometryBase = this;
		while (!regionGeometryBase.IsRoot)
		{
			regionGeometryBase = regionGeometryBase.Parent.AssertType<RegionGeometryBase>(new string[0]);
		}
		return regionGeometryBase;
	}

	protected RegionGeometryBase InitializeBounds(out Point rootOffset, out double rootHeight)
	{
		double baseAngle;
		return InitializeBounds(out rootOffset, out rootHeight, out baseAngle);
	}

	protected RegionGeometryBase InitializeBounds(out Point rootOffset, out double rootHeight, out double baseAngle)
	{
		RegionGeometryBase root = GetRoot();
		root.InitializeBoundsCore(this, out rootOffset, out rootHeight, out baseAngle);
		return root;
	}

	protected abstract void InitializeBoundsCore(RegionGeometryBase geometry, out Point rootOffset, out double rootHeight, out double baseAngle);

	protected abstract Matrix GetTransformMatrix(RegionGeometryBase geometry, Point rootOffset, double rootHeight, double baseAngle);

	protected abstract Point RelativeToScreenCore(RegionGeometryBase geometry, Point relative, Point rootOffset, double rootHeight, double baseAngle);

	protected abstract Point ScreenToRelativeCore(RegionGeometryBase geometry, Point relative, Point rootOffset, double rootHeight, double baseAngle);

	protected abstract int Dirty(RegionLayoutSettings settings);

	protected abstract void Dirty(int dirtyFlags);

	private void AddChild(RegionGeometryBase child)
	{
		if (_children == null)
		{
			_children = new List<RegionGeometryBase>();
		}
		_children.Add(child);
		InvalidateLayoutSettingsCore(RegionGeometry.SizeEventArgs);
	}

	private static void SetMatrix(MatrixTransform transform, Matrix matrix)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		transform.Matrix = matrix;
		SetOriginalMatrix((Transform)(object)transform, matrix);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RegionGeometryBase()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		OriginalMatrixProperty = DependencyProperty.RegisterAttached("OriginalMatrix", typeof(Matrix?), typeof(RegionGeometryBase), new PropertyMetadata((object)(Matrix?)null));
	}

	internal static Matrix? GetOriginalMatrix(Transform element)
	{
		element.GuardParam<Transform>("element").NotNull();
		return (Matrix?)((DependencyObject)element).GetValue(OriginalMatrixProperty);
	}

	internal static void SetOriginalMatrix(Transform element, Matrix? value)
	{
		element.GuardParam<Transform>("element").NotNull();
		((DependencyObject)element).SetValue(OriginalMatrixProperty, (object)value);
	}
}
