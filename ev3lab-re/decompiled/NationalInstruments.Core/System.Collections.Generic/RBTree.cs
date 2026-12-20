namespace System.Collections.Generic;

internal class RBTree : IEnumerable<RBTree.Node>, IEnumerable
{
	public interface INodeHelper<T>
	{
		int Compare(T key, Node node);

		Node CreateNode(T key);
	}

	public abstract class Node
	{
		private const uint BlackMask = 1u;

		private const int BlackShift = 1;

		public Node Left;

		public Node Right;

		private uint _sizeBlack;

		public bool IsBlack
		{
			get
			{
				return (_sizeBlack & 1) == 1;
			}
			set
			{
				_sizeBlack = (value ? (_sizeBlack | 1) : (_sizeBlack & 0xFFFFFFFEu));
			}
		}

		public uint Size
		{
			get
			{
				return _sizeBlack >> 1;
			}
			set
			{
				_sizeBlack = (value << 1) | (_sizeBlack & 1);
			}
		}

		public uint FixSize()
		{
			Size = 1u;
			if (Left != null)
			{
				Size += Left.Size;
			}
			if (Right != null)
			{
				Size += Right.Size;
			}
			return Size;
		}

		public Node()
		{
			_sizeBlack = 2u;
		}

		public abstract void SwapValue(Node other);
	}

	public struct NodeEnumerator : IEnumerator<Node>, IDisposable, IEnumerator
	{
		private RBTree _tree;

		private uint _version;

		private Stack<Node> _pennants;

		private Stack<Node> _initPennants;

		public Node Current => _pennants.Peek();

		object IEnumerator.Current
		{
			get
			{
				CheckCurrent();
				return Current;
			}
		}

		internal NodeEnumerator(RBTree tree)
		{
			this = default;
			_tree = tree;
			_version = tree._version;
		}

		internal NodeEnumerator(RBTree tree, Stack<Node> init_pennants)
			: this(tree)
		{
			_initPennants = init_pennants;
		}

		public void Reset()
		{
			CheckVersion();
			_pennants = null;
		}

		public bool MoveNext()
		{
			CheckVersion();
			Node node;
			if (_pennants == null)
			{
				if (_tree._root == null)
				{
					return false;
				}
				if (_initPennants != null)
				{
					_pennants = _initPennants;
					_initPennants = null;
					return _pennants.Count != 0;
				}
				_pennants = new Stack<Node>();
				node = _tree._root;
			}
			else
			{
				if (_pennants.Count == 0)
				{
					return false;
				}
				Node node2 = _pennants.Pop();
				node = node2.Right;
			}
			while (node != null)
			{
				_pennants.Push(node);
				node = node.Left;
			}
			return _pennants.Count != 0;
		}

		public void Dispose()
		{
			_tree = null;
			_pennants = null;
		}

		private void CheckVersion()
		{
			if (_tree == null)
			{
				throw new ObjectDisposedException("enumerator");
			}
			if (_version != _tree._version)
			{
				throw new InvalidOperationException("tree modified");
			}
		}

		internal void CheckCurrent()
		{
			CheckVersion();
			if (_pennants == null)
			{
				throw new InvalidOperationException("state invalid before the first MoveNext()");
			}
		}
	}

	private Node _root;

	private object _hlp;

	private uint _version;

	[ThreadStatic]
	private static List<Node> _cachedPath;

	public int Count
	{
		get
		{
			if (_root != null)
			{
				return (int)_root.Size;
			}
			return 0;
		}
	}

	public Node this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			Node node = _root;
			while (node != null)
			{
				int num = (int)((node.Left != null) ? node.Left.Size : 0);
				if (index == num)
				{
					return node;
				}
				if (index < num)
				{
					node = node.Left;
					continue;
				}
				index -= num + 1;
				node = node.Right;
			}
			throw new InvalidOperationException("Internal Error: index calculation");
		}
	}

	private static List<Node> AllocPath()
	{
		if (_cachedPath == null)
		{
			return new List<Node>();
		}
		List<Node> cachedPath = _cachedPath;
		_cachedPath = null;
		return cachedPath;
	}

	private static void ReleasePath(List<Node> path)
	{
		if (_cachedPath == null || _cachedPath.Capacity < path.Capacity)
		{
			path.Clear();
			_cachedPath = path;
		}
	}

	public RBTree(object hlp)
	{
		_hlp = hlp;
	}

	public void Clear()
	{
		_root = null;
		_version++;
	}

	public Node Intern<T>(T key, Node new_node)
	{
		if (_root == null)
		{
			if (new_node == null)
			{
				new_node = ((INodeHelper<T>)_hlp).CreateNode(key);
			}
			_root = new_node;
			_root.IsBlack = true;
			_version++;
			return _root;
		}
		List<Node> list = AllocPath();
		int in_tree_cmp = FindKey(key, list);
		Node node = list[list.Count - 1];
		if (node == null)
		{
			if (new_node == null)
			{
				new_node = ((INodeHelper<T>)_hlp).CreateNode(key);
			}
			node = DoInsert(in_tree_cmp, new_node, list);
		}
		ReleasePath(list);
		return node;
	}

	public Node Remove<T>(T key)
	{
		if (_root == null)
		{
			return null;
		}
		List<Node> path = AllocPath();
		int num = FindKey(key, path);
		Node result = null;
		if (num == 0)
		{
			result = DoRemove(path);
		}
		ReleasePath(path);
		return result;
	}

	public Node Lookup<T>(T key)
	{
		INodeHelper<T> nodeHelper = (INodeHelper<T>)_hlp;
		Node node = _root;
		while (node != null)
		{
			int num = nodeHelper.Compare(key, node);
			if (num == 0)
			{
				break;
			}
			node = ((num < 0) ? node.Left : node.Right);
		}
		return node;
	}

	public void Bound<T>(T key, ref Node lower, ref Node upper)
	{
		INodeHelper<T> nodeHelper = (INodeHelper<T>)_hlp;
		Node node = _root;
		while (node != null)
		{
			int num = nodeHelper.Compare(key, node);
			if (num <= 0)
			{
				upper = node;
			}
			if (num >= 0)
			{
				lower = node;
			}
			if (num == 0)
			{
				break;
			}
			node = ((num < 0) ? node.Left : node.Right);
		}
	}

	public NodeEnumerator GetEnumerator()
	{
		return new NodeEnumerator(this);
	}

	public NodeEnumerator GetSuffixEnumerator<T>(T key)
	{
		Stack<Node> stack = new Stack<Node>();
		INodeHelper<T> nodeHelper = (INodeHelper<T>)_hlp;
		Node node = _root;
		while (node != null)
		{
			int num = nodeHelper.Compare(key, node);
			if (num <= 0)
			{
				stack.Push(node);
			}
			if (num == 0)
			{
				break;
			}
			node = ((num < 0) ? node.Left : node.Right);
		}
		return new NodeEnumerator(this, stack);
	}

	IEnumerator<Node> IEnumerable<Node>.GetEnumerator()
	{
		return GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private int FindKey<T>(T key, List<Node> path)
	{
		INodeHelper<T> nodeHelper = (INodeHelper<T>)_hlp;
		int num = 0;
		Node node = null;
		Node node2 = _root;
		path?.Add(_root);
		while (node2 != null)
		{
			num = nodeHelper.Compare(key, node2);
			if (num == 0)
			{
				return num;
			}
			if (num < 0)
			{
				node = node2.Right;
				node2 = node2.Left;
			}
			else
			{
				node = node2.Left;
				node2 = node2.Right;
			}
			if (path != null)
			{
				path.Add(node);
				path.Add(node2);
			}
		}
		return num;
	}

	private Node DoInsert(int in_tree_cmp, Node current, List<Node> path)
	{
		path[path.Count - 1] = current;
		Node node = path[path.Count - 3];
		if (in_tree_cmp < 0)
		{
			node.Left = current;
		}
		else
		{
			node.Right = current;
		}
		for (int i = 0; i < path.Count - 2; i += 2)
		{
			path[i].Size++;
		}
		if (!node.IsBlack)
		{
			RebalanceInsert(path);
		}
		if (!_root.IsBlack)
		{
			throw new InvalidOperationException("Internal error: root is not black");
		}
		_version++;
		return current;
	}

	private Node DoRemove(List<Node> path)
	{
		Node node = path[^1];
		if (node.Left != null)
		{
			Node node2 = RightMost(node.Left, node.Right, path);
			node.SwapValue(node2);
			if (node2.Left != null)
			{
				Node left = node2.Left;
				path.Add(null);
				path.Add(left);
				node2.SwapValue(left);
			}
		}
		else if (node.Right != null)
		{
			Node right = node.Right;
			path.Add(null);
			path.Add(right);
			node.SwapValue(right);
		}
		int num = path.Count - 1;
		node = path[num];
		if (node.Size != 1)
		{
			throw new InvalidOperationException("Internal Error: red-black violation somewhere");
		}
		path[num] = null;
		NodeReparent((num == 0) ? null : path[num - 2], node, 0u, null);
		for (int i = 0; i < path.Count - 2; i += 2)
		{
			path[i].Size--;
		}
		if (node.IsBlack)
		{
			node.IsBlack = false;
			if (num != 0)
			{
				RebalanceDelete(path);
			}
		}
		if (_root != null && !_root.IsBlack)
		{
			throw new InvalidOperationException("Internal Error: root is not black");
		}
		_version++;
		return node;
	}

	private void RebalanceInsert(List<Node> path)
	{
		int num = path.Count - 1;
		do
		{
			if (path[num - 3] == null || path[num - 3].IsBlack)
			{
				RebalanceInsertRotateFinal(num, path);
				break;
			}
			Node node = path[num - 2];
			bool isBlack = (path[num - 3].IsBlack = true);
			node.IsBlack = isBlack;
			num -= 4;
			if (num == 0)
			{
				break;
			}
			path[num].IsBlack = false;
		}
		while (!path[num - 2].IsBlack);
	}

	private void RebalanceDelete(List<Node> path)
	{
		int num = path.Count - 1;
		do
		{
			Node node = path[num - 1];
			if (!node.IsBlack)
			{
				num = EnsureSiblingBlack(num, path);
				node = path[num - 1];
			}
			if ((node.Left != null && !node.Left.IsBlack) || (node.Right != null && !node.Right.IsBlack))
			{
				RebalanceDeleteRotateFinal(num, path);
				return;
			}
			node.IsBlack = false;
			num -= 2;
			if (num == 0)
			{
				return;
			}
		}
		while (path[num].IsBlack);
		path[num].IsBlack = true;
	}

	private void RebalanceInsertRotateFinal(int curpos, List<Node> path)
	{
		Node node = path[curpos];
		Node node2 = path[curpos - 2];
		Node node3 = path[curpos - 4];
		uint size = node3.Size;
		bool flag = node2 == node3.Left;
		bool flag2 = node == node2.Left;
		Node node4;
		if (flag && flag2)
		{
			node3.Left = node2.Right;
			node2.Right = node3;
			node4 = node2;
		}
		else if (flag && !flag2)
		{
			node3.Left = node.Right;
			node.Right = node3;
			node2.Right = node.Left;
			node.Left = node2;
			node4 = node;
		}
		else if (!flag && flag2)
		{
			node3.Right = node.Left;
			node.Left = node3;
			node2.Left = node.Right;
			node.Right = node2;
			node4 = node;
		}
		else
		{
			node3.Right = node2.Left;
			node2.Left = node3;
			node4 = node2;
		}
		node3.FixSize();
		node3.IsBlack = false;
		if (node4 != node2)
		{
			node2.FixSize();
		}
		node4.IsBlack = true;
		NodeReparent((curpos == 4) ? null : path[curpos - 6], node3, size, node4);
	}

	private void RebalanceDeleteRotateFinal(int curpos, List<Node> path)
	{
		Node node = path[curpos - 1];
		Node node2 = path[curpos - 2];
		uint size = node2.Size;
		bool isBlack = node2.IsBlack;
		Node node3;
		if (node2.Right == node)
		{
			if (node.Right == null || node.Right.IsBlack)
			{
				Node left = node.Left;
				node2.Right = left.Left;
				left.Left = node2;
				node.Left = left.Right;
				left.Right = node;
				node3 = left;
			}
			else
			{
				node2.Right = node.Left;
				node.Left = node2;
				node.Right.IsBlack = true;
				node3 = node;
			}
		}
		else if (node.Left == null || node.Left.IsBlack)
		{
			Node right = node.Right;
			node2.Left = right.Right;
			right.Right = node2;
			node.Right = right.Left;
			right.Left = node;
			node3 = right;
		}
		else
		{
			node2.Left = node.Right;
			node.Right = node2;
			node.Left.IsBlack = true;
			node3 = node;
		}
		node2.FixSize();
		node2.IsBlack = true;
		if (node3 != node)
		{
			node.FixSize();
		}
		node3.IsBlack = isBlack;
		NodeReparent((curpos == 2) ? null : path[curpos - 4], node2, size, node3);
	}

	private int EnsureSiblingBlack(int curpos, List<Node> path)
	{
		Node value = path[curpos];
		Node node = path[curpos - 1];
		Node node2 = path[curpos - 2];
		uint size = node2.Size;
		bool flag;
		if (node2.Right == node)
		{
			node2.Right = node.Left;
			node.Left = node2;
			flag = true;
		}
		else
		{
			node2.Left = node.Right;
			node.Right = node2;
			flag = false;
		}
		node2.FixSize();
		node2.IsBlack = false;
		node.IsBlack = true;
		NodeReparent((curpos == 2) ? null : path[curpos - 4], node2, size, node);
		if (curpos + 1 == path.Count)
		{
			path.Add(null);
			path.Add(null);
		}
		path[curpos - 2] = node;
		path[curpos - 1] = (flag ? node.Right : node.Left);
		path[curpos] = node2;
		path[curpos + 1] = (flag ? node2.Right : node2.Left);
		path[curpos + 2] = value;
		return curpos + 2;
	}

	private void NodeReparent(Node orig_parent, Node orig, uint orig_size, Node updated)
	{
		if (updated != null && updated.FixSize() != orig_size)
		{
			throw new InvalidOperationException("Internal error: rotation");
		}
		if (orig == _root)
		{
			_root = updated;
			return;
		}
		if (orig == orig_parent.Left)
		{
			orig_parent.Left = updated;
			return;
		}
		if (orig == orig_parent.Right)
		{
			orig_parent.Right = updated;
			return;
		}
		throw new InvalidOperationException("Internal error: path error");
	}

	private static Node RightMost(Node current, Node sibling, List<Node> path)
	{
		while (true)
		{
			path.Add(sibling);
			path.Add(current);
			if (current.Right == null)
			{
				break;
			}
			sibling = current.Left;
			current = current.Right;
		}
		return current;
	}
}
