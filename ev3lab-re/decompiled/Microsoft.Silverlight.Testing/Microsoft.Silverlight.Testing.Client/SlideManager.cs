using System.Collections.Generic;

namespace Microsoft.Silverlight.Testing.Client;

public class SlideManager
{
	private LinkedListNode<Slide> _current;

	private LinkedList<Slide> _slides;

	public Slide Current
	{
		get
		{
			if (_current == null)
			{
				return null;
			}
			return _current.Value;
		}
	}

	public SlideManager()
	{
		_slides = new LinkedList<Slide>();
	}

	public void Add(params Slide[] slides)
	{
		if (slides != null && slides.Length > 0)
		{
			LinkedListNode<Slide> first = _slides.First;
			foreach (Slide slide in slides)
			{
				slide.SlideManager = this;
				InsertAfter(first, slide);
			}
		}
	}

	private void InitializePosition(Slide slide, bool isFirst)
	{
		SlidePosition position = slide.Position;
		SlidePosition slidePosition = ((!isFirst) ? SlidePosition.Right : SlidePosition.Normal);
		if (position != slidePosition)
		{
			slide.Position = slidePosition;
		}
		if (_slides.First != null && _slides.First.Value == slide)
		{
			_current = _slides.First;
		}
	}

	public LinkedListNode<Slide> InsertAfter(Slide before, Slide newSlide)
	{
		if (before == null)
		{
			return InsertFirst(newSlide);
		}
		LinkedListNode<Slide> before2 = _slides.Find(before);
		return InsertAfter(before2, newSlide);
	}

	public LinkedListNode<Slide> InsertFirst(Slide newSlide)
	{
		LinkedListNode<Slide> result = _slides.AddFirst(newSlide);
		InitializePosition(newSlide, isFirst: true);
		return result;
	}

	public LinkedListNode<Slide> InsertAfter(LinkedListNode<Slide> before, Slide newSlide)
	{
		LinkedListNode<Slide> result = ((before != null) ? _slides.AddAfter(before, newSlide) : _slides.AddFirst(newSlide));
		InitializePosition(newSlide, before == null);
		return result;
	}

	public void Remove(Slide slide)
	{
		_slides.Remove(slide);
	}

	public void Previous()
	{
		Move(forward: false);
	}

	public void Next()
	{
		Move(forward: true);
	}

	public void MoveTo(Slide slide)
	{
		LinkedListNode<Slide> linkedListNode = _slides.Find(slide);
		if (linkedListNode != null)
		{
			for (LinkedListNode<Slide> previous = linkedListNode.Previous; previous != null; previous = previous.Previous)
			{
				previous.Value.Position = SlidePosition.Right;
			}
			slide.Position = SlidePosition.Normal;
			_current = linkedListNode;
			for (LinkedListNode<Slide> previous = linkedListNode.Next; previous != null; previous = previous.Next)
			{
				previous.Value.Position = SlidePosition.Left;
			}
		}
	}

	private void Move(bool forward)
	{
		LinkedListNode<Slide> current = _current;
		Slide value = current.Value;
		SlidePosition position = SlidePosition.Normal;
		if (forward && current.Next != null)
		{
			_current = current.Next;
			position = SlidePosition.Left;
		}
		else if (!forward && current.Previous != null)
		{
			_current = current.Previous;
			position = SlidePosition.Right;
		}
		if (current != _current)
		{
			_current.Value.Position = SlidePosition.Normal;
			value.Position = position;
		}
	}
}
