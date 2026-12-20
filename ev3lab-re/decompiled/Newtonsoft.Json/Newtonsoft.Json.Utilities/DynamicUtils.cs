using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities;

internal static class DynamicUtils
{
	internal static class BinderWrapper
	{
		public const string CSharpAssemblyName = "Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		private const string BinderTypeName = "Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		private const string CSharpArgumentInfoTypeName = "Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		private const string CSharpArgumentInfoFlagsTypeName = "Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfoFlags, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		private const string CSharpBinderFlagsTypeName = "Microsoft.CSharp.RuntimeBinder.CSharpBinderFlags, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		private static object _getCSharpArgumentInfoArray;

		private static object _setCSharpArgumentInfoArray;

		private static MethodCall<object, object> _getMemberCall;

		private static MethodCall<object, object> _setMemberCall;

		private static bool _init;

		private static void Init()
		{
			if (!_init)
			{
				Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", throwOnError: false);
				if ((object)type == null)
				{
					throw new InvalidOperationException("Could not resolve type '{0}'. You may need to add a reference to Microsoft.CSharp.dll to work with dynamic types.".FormatWith(CultureInfo.InvariantCulture, "Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"));
				}
				int[] values = new int[1];
				_getCSharpArgumentInfoArray = CreateSharpArgumentInfoArray(values);
				_setCSharpArgumentInfoArray = CreateSharpArgumentInfoArray(0, 3);
				CreateMemberCalls();
				_init = true;
			}
		}

		private static object CreateSharpArgumentInfoArray(params int[] values)
		{
			Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
			Type type2 = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfoFlags, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
			Array array = Array.CreateInstance(type, values.Length);
			for (int i = 0; i < values.Length; i++)
			{
				MethodInfo method = type.GetMethod("Create", BindingFlags.Static | BindingFlags.Public, null, new Type[2]
				{
					type2,
					typeof(string)
				}, null);
				object value = method.Invoke(null, new object[2] { 0, null });
				array.SetValue(value, i);
			}
			return array;
		}

		private static void CreateMemberCalls()
		{
			Type type = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpArgumentInfo, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
			Type type2 = Type.GetType("Microsoft.CSharp.RuntimeBinder.CSharpBinderFlags, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
			Type type3 = Type.GetType("Microsoft.CSharp.RuntimeBinder.Binder, Microsoft.CSharp, Version=2.0.5.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
			Type type4 = typeof(IEnumerable<>).MakeGenericType(type);
			MethodInfo method = type3.GetMethod("GetMember", BindingFlags.Static | BindingFlags.Public, null, new Type[4]
			{
				type2,
				typeof(string),
				typeof(Type),
				type4
			}, null);
			_getMemberCall = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(method);
			MethodInfo method2 = type3.GetMethod("SetMember", BindingFlags.Static | BindingFlags.Public, null, new Type[4]
			{
				type2,
				typeof(string),
				typeof(Type),
				type4
			}, null);
			_setMemberCall = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(method2);
		}

		public static CallSiteBinder GetMember(string name, Type context)
		{
			Init();
			return (CallSiteBinder)_getMemberCall(null, 0, name, context, _getCSharpArgumentInfoArray);
		}

		public static CallSiteBinder SetMember(string name, Type context)
		{
			Init();
			return (CallSiteBinder)_setMemberCall(null, 0, name, context, _setCSharpArgumentInfoArray);
		}
	}

	internal class NoThrowGetBinderMember : GetMemberBinder
	{
		private readonly GetMemberBinder _innerBinder;

		public NoThrowGetBinderMember(GetMemberBinder innerBinder)
			: base(innerBinder.Name, innerBinder.IgnoreCase)
		{
			_innerBinder = innerBinder;
		}

		public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
		{
			DynamicMetaObject dynamicMetaObject = _innerBinder.Bind(target, new DynamicMetaObject[0]);
			NoThrowExpressionVisitor noThrowExpressionVisitor = new NoThrowExpressionVisitor();
			Expression expression = noThrowExpressionVisitor.Visit(dynamicMetaObject.Expression);
			return new DynamicMetaObject(expression, dynamicMetaObject.Restrictions);
		}
	}

	internal class NoThrowSetBinderMember : SetMemberBinder
	{
		private readonly SetMemberBinder _innerBinder;

		public NoThrowSetBinderMember(SetMemberBinder innerBinder)
			: base(innerBinder.Name, innerBinder.IgnoreCase)
		{
			_innerBinder = innerBinder;
		}

		public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
		{
			DynamicMetaObject dynamicMetaObject = _innerBinder.Bind(target, new DynamicMetaObject[1] { value });
			NoThrowExpressionVisitor noThrowExpressionVisitor = new NoThrowExpressionVisitor();
			Expression expression = noThrowExpressionVisitor.Visit(dynamicMetaObject.Expression);
			return new DynamicMetaObject(expression, dynamicMetaObject.Restrictions);
		}
	}

	internal class NoThrowExpressionVisitor : ExpressionVisitor
	{
		internal static readonly object ErrorResult = new object();

		protected override Expression VisitConditional(ConditionalExpression node)
		{
			if (node.IfFalse.NodeType == ExpressionType.Throw)
			{
				return Expression.Condition(node.Test, node.IfTrue, Expression.Constant(ErrorResult));
			}
			return base.VisitConditional(node);
		}
	}

	public static bool TryGetMember(this IDynamicMetaObjectProvider dynamicProvider, string name, out object value)
	{
		ValidationUtils.ArgumentNotNull(dynamicProvider, "dynamicProvider");
		GetMemberBinder innerBinder = (GetMemberBinder)BinderWrapper.GetMember(name, typeof(DynamicUtils));
		CallSite<Func<CallSite, object, object>> callSite = CallSite<Func<CallSite, object, object>>.Create(new NoThrowGetBinderMember(innerBinder));
		object obj = callSite.Target(callSite, dynamicProvider);
		if (!object.ReferenceEquals(obj, NoThrowExpressionVisitor.ErrorResult))
		{
			value = obj;
			return true;
		}
		value = null;
		return false;
	}

	public static bool TrySetMember(this IDynamicMetaObjectProvider dynamicProvider, string name, object value)
	{
		ValidationUtils.ArgumentNotNull(dynamicProvider, "dynamicProvider");
		SetMemberBinder innerBinder = (SetMemberBinder)BinderWrapper.SetMember(name, typeof(DynamicUtils));
		CallSite<Func<CallSite, object, object, object>> callSite = CallSite<Func<CallSite, object, object, object>>.Create(new NoThrowSetBinderMember(innerBinder));
		object objA = callSite.Target(callSite, dynamicProvider, value);
		return !object.ReferenceEquals(objA, NoThrowExpressionVisitor.ErrorResult);
	}

	public static IEnumerable<string> GetDynamicMemberNames(this IDynamicMetaObjectProvider dynamicProvider)
	{
		DynamicMetaObject metaObject = dynamicProvider.GetMetaObject(Expression.Constant(dynamicProvider));
		return metaObject.GetDynamicMemberNames();
	}
}
