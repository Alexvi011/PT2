// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.DataStructures;

public class LimitedQueue(int length)
{
    private readonly int[] _items = new int[length];

    private int _frontIndex;

    private int _rearIndex;

    public bool IsEmpty => Size == 0;

    public bool IsFull => Size == length;

    public int Size { get; private set; }

    public void Enqueue(int item)
    {
        if (IsFull)
            return;

        _items[_rearIndex] = item;

        _rearIndex = (_rearIndex + 1) % length;

        Size++;
    }

    public int Dequeue()
    {
        if (IsEmpty)
            return -1;

        int firstItem = Peek();

        _items[_frontIndex] = 0;

        _frontIndex = (_frontIndex + 1) % length;

        Size--;

        return firstItem;
    }

    public int Peek()
    {
        if (IsEmpty)
            return -1;

        return _items[_frontIndex];
    }

    public List<int> ToList() => _items.Where(x => x != 0).ToList();
}
