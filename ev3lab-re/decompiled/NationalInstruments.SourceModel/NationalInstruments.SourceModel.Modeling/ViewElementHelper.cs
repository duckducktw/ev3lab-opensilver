using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Modeling;

public class ViewElementHelper<T> where T : Element, IViewElement
{
	private T _outerElement;

	private Rect _bounds = default;

	private double _angle;

	private double _scale = 1.0;

	private Size _minimumSize = default;

	public double Left
	{
		get
		{
			return _bounds.X;
		}
		set
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (_bounds.X != value)
			{
				Rect bounds = _bounds;
				_bounds.X = value;
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "Bounds", bounds, _bounds, (Rect b, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_bounds = b;
				}, TransactionHints.Visual);
			}
		}
	}

	public double Top
	{
		get
		{
			return _bounds.Y;
		}
		set
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (_bounds.Y != value)
			{
				Rect bounds = _bounds;
				_bounds.Y = value;
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "Bounds", bounds, _bounds, (Rect b, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_bounds = b;
				}, TransactionHints.Visual);
			}
		}
	}

	public double Width
	{
		get
		{
			return _bounds.Width;
		}
		set
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (_bounds.Width != value)
			{
				Rect bounds = _bounds;
				_bounds.Width = value;
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "Bounds", bounds, _bounds, (Rect b, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_bounds = b;
				}, TransactionHints.Visual);
			}
		}
	}

	public double Height
	{
		get
		{
			return _bounds.Height;
		}
		set
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (_bounds.Height != value)
			{
				Rect bounds = _bounds;
				_bounds.Height = value;
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "Bounds", bounds, _bounds, (Rect b, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_bounds = b;
				}, TransactionHints.Visual);
			}
		}
	}

	public Rect Bounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _bounds;
		}
		set
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			if (_bounds != value)
			{
				Rect bounds = _bounds;
				_bounds = value;
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "Bounds", bounds, _bounds, (Rect b, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_bounds = b;
				}, TransactionHints.Visual);
			}
		}
	}

	public Size MinimumSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _minimumSize;
		}
		set
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			if (_minimumSize != value)
			{
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "MinimumSize", _minimumSize, value, (Size a, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_minimumSize = a;
				}, TransactionHints.Visual);
				_minimumSize = value;
			}
		}
	}

	public double Angle
	{
		get
		{
			return _angle;
		}
		set
		{
			if (_angle != value)
			{
				double angle = _angle;
				_angle = value;
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "Angle", angle, _angle, (double a, TransactionItemCallbackReason _) =>
				{
					_angle = a;
				}, TransactionHints.Visual);
			}
		}
	}

	public double Scale
	{
		get
		{
			return _scale;
		}
		set
		{
			if (_scale != value)
			{
				double scale = _scale;
				_scale = value;
				_outerElement.TransactionRecruiter.EnlistPropertyItem(_outerElement, "Scale", scale, _scale, (double s, TransactionItemCallbackReason _) =>
				{
					_scale = s;
				}, TransactionHints.Visual);
			}
		}
	}

	public Transform Transform
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			MatrixTransform val = new MatrixTransform();
			val.Matrix = _outerElement.GetMatrix();
			return (Transform)(object)val;
		}
	}

	public ViewElementHelper()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		_outerElement = null;
	}

	public ViewElementHelper(T outerElement)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		_outerElement = outerElement;
	}

	public bool CheckView(ValidationContext context)
	{
		return context.IsValid;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	public void EnsureView(ValidationContext context)
	{
	}

	public void EnsureView()
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "r", Justification = "TODO")]
	public IEnumerable<IViewElement> HitTest(Rect r)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return from _003C_003Eh__TransparentIdentifier12 in _outerElement.Children.OfType<IViewElement>().Select((IViewElement element) =>
			{
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				return new
				{
					element = element,
					r2 = element.TransformRect(new Rect(0.0, 0.0, element.Width, element.Height), _outerElement)
				};
			}).Select(_003C_003Eh__TransparentIdentifier11 =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return new
				{
					_003C_003Eh__TransparentIdentifier11 = _003C_003Eh__TransparentIdentifier11,
					distance = HitTestDistance(r, _003C_003Eh__TransparentIdentifier11.r2)
				};
			})
				.Where(_003C_003Eh__TransparentIdentifier12 =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					return r.IntersectsWith(_003C_003Eh__TransparentIdentifier12._003C_003Eh__TransparentIdentifier11.r2);
				})
			orderby _003C_003Eh__TransparentIdentifier12.distance
			select _003C_003Eh__TransparentIdentifier12._003C_003Eh__TransparentIdentifier11.element;
	}

	private static double HitTestDistance(Rect a, Rect b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (a.IntersectsWith(b))
		{
			double num = a.Left + a.Width / 2.0;
			double num2 = a.Top + a.Height / 2.0;
			double val = Math.Abs(num - b.Left);
			val = Math.Min(val, Math.Abs(num - b.Right));
			val = Math.Min(val, Math.Abs(num2 - b.Top));
			return Math.Min(val, Math.Abs(num2 - b.Bottom));
		}
		return double.PositiveInfinity;
	}

	public void OnPropertyChanged(string propertyName)
	{
		if (propertyName.Equals("Bounds"))
		{
			_outerElement.OnPropertyChanged("Top");
			_outerElement.OnPropertyChanged("Left");
			_outerElement.OnPropertyChanged("Width");
			_outerElement.OnPropertyChanged("Height");
			_outerElement.OnPropertyChanged("Size");
			_outerElement.OnPropertyChanged("TopLeft");
		}
		else if (propertyName.Equals("Scale") || propertyName.Equals("Angle"))
		{
			OnPropertyChanged("Bounds");
			_outerElement.OnPropertyChanged("Transform");
		}
	}

	internal void EnsureMinimumSize()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		double width = Width;
		Size minimumSize = MinimumSize;
		if (width < minimumSize.Width)
		{
			Size minimumSize2 = MinimumSize;
			Width = minimumSize2.Width;
		}
		double height = Height;
		Size minimumSize3 = MinimumSize;
		if (height < minimumSize3.Height)
		{
			Size minimumSize4 = MinimumSize;
			Height = minimumSize4.Height;
		}
	}
}
