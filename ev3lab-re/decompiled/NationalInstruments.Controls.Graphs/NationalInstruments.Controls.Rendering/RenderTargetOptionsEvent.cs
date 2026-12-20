using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Shapes;
using NationalInstruments.Controls.Converters;

namespace NationalInstruments.Controls.Rendering;

[TypeConverter(typeof(EnumObjectConverter<RenderTargetOptionsEvent>))]
public abstract class RenderTargetOptionsEvent : EnumObject
{
	private sealed class LostMouseCaptureImplementation : RenderTargetOptionsEvent
	{
		internal static readonly RenderTargetOptionsEvent Instance = new LostMouseCaptureImplementation();

		public sealed override string Name => "LostMouseCapture";

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "This event is unregistered by the UnregisterEventHandler method.")]
		public sealed override void RegisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).LostMouseCapture += handler.Invoke;
		}

		public override void UnregisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).LostMouseCapture -= handler.Invoke;
		}
	}

	private sealed class MouseEnterImplementation : RenderTargetOptionsEvent
	{
		internal static readonly RenderTargetOptionsEvent Instance = new MouseEnterImplementation();

		public sealed override string Name => "MouseEnter";

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "This event is unregistered by the UnregisterEventHandler method.")]
		public sealed override void RegisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseEnter += handler.Invoke;
		}

		public override void UnregisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseEnter -= handler.Invoke;
		}
	}

	private sealed class MouseLeaveImplementation : RenderTargetOptionsEvent
	{
		internal static readonly RenderTargetOptionsEvent Instance = new MouseLeaveImplementation();

		public sealed override string Name => "MouseLeave";

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "This event is unregistered by the UnregisterEventHandler method.")]
		public sealed override void RegisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseLeave += handler.Invoke;
		}

		public override void UnregisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseLeave -= handler.Invoke;
		}
	}

	private sealed class MouseLeftButtonDownImplementation : RenderTargetOptionsEvent
	{
		internal static readonly RenderTargetOptionsEvent Instance = new MouseLeftButtonDownImplementation();

		public sealed override string Name => "MouseLeftButtonDown";

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "This event is unregistered by the UnregisterEventHandler method.")]
		public sealed override void RegisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseLeftButtonDown += handler.Invoke;
		}

		public override void UnregisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseLeftButtonDown -= handler.Invoke;
		}
	}

	private sealed class MouseLeftButtonUpImplementation : RenderTargetOptionsEvent
	{
		internal static readonly RenderTargetOptionsEvent Instance = new MouseLeftButtonUpImplementation();

		public sealed override string Name => "MouseLeftButtonUp";

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "This event is unregistered by the UnregisterEventHandler method.")]
		public sealed override void RegisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseLeftButtonUp += handler.Invoke;
		}

		public override void UnregisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseLeftButtonUp -= handler.Invoke;
		}
	}

	private sealed class MouseMoveImplementation : RenderTargetOptionsEvent
	{
		internal static readonly RenderTargetOptionsEvent Instance = new MouseMoveImplementation();

		public sealed override string Name => "MouseMove";

		[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "This event is unregistered by the UnregisterEventHandler method.")]
		public sealed override void RegisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseMove += handler.Invoke;
		}

		public override void UnregisterEventHandler(Shape shape, EventHandler handler)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			((UIElement)shape).MouseMove -= handler.Invoke;
		}
	}

	public static RenderTargetOptionsEvent LostMouseCapture => LostMouseCaptureImplementation.Instance;

	public static RenderTargetOptionsEvent MouseEnter => MouseEnterImplementation.Instance;

	public static RenderTargetOptionsEvent MouseLeave => MouseLeaveImplementation.Instance;

	public static RenderTargetOptionsEvent MouseLeftButtonDown => MouseLeftButtonDownImplementation.Instance;

	public static RenderTargetOptionsEvent MouseLeftButtonUp => MouseLeftButtonUpImplementation.Instance;

	public static RenderTargetOptionsEvent MouseMove => MouseMoveImplementation.Instance;

	public sealed override Type UnderlyingType => typeof(RenderTargetOptionsEvent);

	public abstract void RegisterEventHandler(Shape shape, EventHandler handler);

	public abstract void UnregisterEventHandler(Shape shape, EventHandler handler);
}
