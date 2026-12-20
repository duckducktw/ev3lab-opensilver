using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public static class Test
{
	private static readonly MethodInfo IsNotNull = typeof(Assert).GetMethod("IsNotNull", new Type[2]
	{
		typeof(object),
		typeof(string)
	});

	private static readonly MethodInfo AreNotSame = typeof(Assert).GetMethod("AreNotSame", new Type[3]
	{
		typeof(object),
		typeof(object),
		typeof(string)
	});

	private static readonly MethodInfo AreNotEqual = typeof(Assert).GetMethod("AreNotEqual", new Type[3]
	{
		typeof(object),
		typeof(object),
		typeof(string)
	});

	private static readonly MethodInfo AreSame = typeof(Assert).GetMethod("AreSame", new Type[3]
	{
		typeof(object),
		typeof(object),
		typeof(string)
	});

	private static readonly MethodInfo AreEqual = typeof(Assert).GetMethod("AreEqual", new Type[3]
	{
		typeof(object),
		typeof(object),
		typeof(string)
	});

	private static readonly MethodInfo IsNull = typeof(Assert).GetMethod("IsNull", new Type[2]
	{
		typeof(object),
		typeof(string)
	});

	private static readonly MethodInfo IsFalse = typeof(Assert).GetMethod("IsFalse", new Type[2]
	{
		typeof(bool),
		typeof(string)
	});

	private static readonly MethodInfo IsTrue = typeof(Assert).GetMethod("IsTrue", new Type[2]
	{
		typeof(bool),
		typeof(string)
	});

	private static readonly Regex FindAnonymousTypeExpressionInString = new Regex("value\\([^\\+\\)]+[^\\)]+\\).", RegexOptions.None);

	private static readonly Regex FindTransparentIdentifier = new Regex("\\<\\>h__TransparentIdentifier[^\\.]+\\.", RegexOptions.None);

	public static void Assert(Expression<Func<bool>> predicate)
	{
		AssertExpression<object>(predicate, null);
	}

	public static void Assert(Expression<Func<bool>> predicate, string message)
	{
		AssertExpression<object>(predicate, message);
	}

	private static string GetMessageExpression(System.Linq.Expressions.Expression expression, string message)
	{
		if (message != null)
		{
			return message;
		}
		string input = expression.ToString();
		input = FindAnonymousTypeExpressionInString.Replace(input, "");
		return FindTransparentIdentifier.Replace(input, "");
	}

	private static Action CreateAssertExpressionAction(System.Linq.Expressions.Expression expression, string message)
	{
		Action result = null;
		if (expression is MethodCallExpression && (object)expression.Type == typeof(bool))
		{
			expression = System.Linq.Expressions.Expression.Equal(expression, System.Linq.Expressions.Expression.Constant(true));
		}
		if (expression is BinaryExpression binaryExpression)
		{
			result = CreateBinaryExpressionAction(binaryExpression, message);
		}
		TypeBinaryExpression typeBinaryExpression = expression as TypeBinaryExpression;
		if (typeBinaryExpression != null)
		{
			result = () =>
			{
				object value = System.Linq.Expressions.Expression.Lambda<Func<object>>(typeBinaryExpression.Expression, new ParameterExpression[0]).Compile()();
				Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsInstanceOfType(value, typeBinaryExpression.TypeOperand, GetMessageExpression(typeBinaryExpression, message));
			};
		}
		if (expression is UnaryExpression { NodeType: ExpressionType.Not } unaryExpression)
		{
			TypeBinaryExpression typeBinaryExpression2 = unaryExpression.Operand as TypeBinaryExpression;
			result = ((typeBinaryExpression2 == null) ? System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(IsFalse, unaryExpression.Operand, System.Linq.Expressions.Expression.Constant(GetMessageExpression(unaryExpression, message))), new ParameterExpression[0]).Compile() : ((Action)(() =>
			{
				object value = System.Linq.Expressions.Expression.Lambda<Func<object>>(typeBinaryExpression2.Expression, new ParameterExpression[0]).Compile()();
				Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsNotInstanceOfType(value, typeBinaryExpression2.TypeOperand, GetMessageExpression(typeBinaryExpression2, message));
			})));
		}
		return result;
	}

	private static void AssertExpression<T>(Expression<Func<bool>> predicate, string message)
	{
		System.Linq.Expressions.Expression body = predicate.Body;
		Action action = CreateAssertExpressionAction(body, message);
		if (action != null)
		{
			action();
		}
		else
		{
			Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(predicate.Compile()(), GetMessageExpression(body, message));
		}
	}

	private static Action CreateBinaryExpressionAction(BinaryExpression binaryExpression, string message)
	{
		ConstantExpression constantExpression = System.Linq.Expressions.Expression.Constant(GetMessageExpression(binaryExpression, message));
		Action action = null;
		if (binaryExpression != null)
		{
			if (binaryExpression.NodeType == ExpressionType.NotEqual)
			{
				ConstantExpression constantExpression2 = binaryExpression.Left as ConstantExpression;
				ConstantExpression constantExpression3 = binaryExpression.Right as ConstantExpression;
				if (constantExpression2 != null && constantExpression2.Value == null)
				{
					action = System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(IsNotNull, binaryExpression.Right, constantExpression), new ParameterExpression[0]).Compile();
				}
				else if (constantExpression3 != null && constantExpression3.Value == null)
				{
					action = System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(IsNotNull, binaryExpression.Left, constantExpression), new ParameterExpression[0]).Compile();
				}
				else
				{
					action = ((!binaryExpression.Left.Type.IsValueType || !binaryExpression.Right.Type.IsValueType) ? System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(AreNotSame, binaryExpression.Left, binaryExpression.Right, constantExpression), new ParameterExpression[0]).Compile() : System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(AreNotEqual, System.Linq.Expressions.Expression.Convert(binaryExpression.Left, typeof(object)), System.Linq.Expressions.Expression.Convert(binaryExpression.Right, typeof(object)), constantExpression), new ParameterExpression[0]).Compile());
				}
			}
			else if (binaryExpression.NodeType == ExpressionType.Equal)
			{
				ConstantExpression constantExpression4 = binaryExpression.Left as ConstantExpression;
				ConstantExpression constantExpression5 = binaryExpression.Right as ConstantExpression;
				if (constantExpression4 != null)
				{
					if (constantExpression4.Value == null)
					{
						action = System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(IsNull, binaryExpression.Right, constantExpression), new ParameterExpression[0]).Compile();
					}
					else if (constantExpression4.Value is bool)
					{
						action = ((!(bool)constantExpression4.Value) ? System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(IsFalse, binaryExpression.Right, constantExpression), new ParameterExpression[0]).Compile() : System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(IsTrue, binaryExpression.Right, constantExpression), new ParameterExpression[0]).Compile());
					}
				}
				else if (constantExpression5 != null)
				{
					if (constantExpression5.Value == null)
					{
						action = System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(IsNull, binaryExpression.Left, constantExpression), new ParameterExpression[0]).Compile();
					}
					else if (constantExpression5.Value is bool)
					{
						action = ((!(bool)constantExpression5.Value) ? System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(IsFalse, binaryExpression.Left, constantExpression), new ParameterExpression[0]).Compile() : System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(IsTrue, binaryExpression.Left, constantExpression), new ParameterExpression[0]).Compile());
					}
				}
				if (action == null)
				{
					action = ((!binaryExpression.Left.Type.IsValueType || !binaryExpression.Right.Type.IsValueType) ? System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(AreSame, binaryExpression.Left, binaryExpression.Right, constantExpression), new ParameterExpression[0]).Compile() : System.Linq.Expressions.Expression.Lambda<Action>(System.Linq.Expressions.Expression.Call(AreEqual, System.Linq.Expressions.Expression.Convert(binaryExpression.Left, typeof(object)), System.Linq.Expressions.Expression.Convert(binaryExpression.Right, typeof(object)), constantExpression), new ParameterExpression[0]).Compile());
				}
			}
			else if (binaryExpression.NodeType == ExpressionType.And || binaryExpression.NodeType == ExpressionType.AndAlso)
			{
				Action firstAction = CreateAssertExpressionAction(binaryExpression.Left, message);
				Action secondAction = CreateAssertExpressionAction(binaryExpression.Right, message);
				return () =>
				{
					firstAction();
					secondAction();
				};
			}
		}
		return action;
	}
}
