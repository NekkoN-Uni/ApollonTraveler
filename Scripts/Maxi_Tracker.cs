using System;
using System.Collections.Generic;
using UnityEngine;

public class Maxi_Tracker
{
    private List<Vector3> list;

    private ushort _maxSize;
    public ushort MaxSize
    {
        get => _maxSize;
        set
        {
            List<Vector3> newList = new(value);
            if (_maxSize < value)
                newList.AddRange(list);
            else if (_maxSize > value)
                newList.AddRange(list.GetRange(list.Count - value, value));
            list = newList;
            _maxSize = value;
        }
    }

    public float threshold;

    private ushort _thresholdDiffFrames;
    public ushort ThresholdDiffFrames
    {
        get => _thresholdDiffFrames;
        set
        {
            if (value > _maxSize)
                throw new ArgumentException("Threshold must be smaller than or equal to maxSize");
            else
                _thresholdDiffFrames = value;
        }
    }

    public Maxi_Tracker(ushort maxSize, float threshold = 0f, ushort thresholdDiffFrames = 1)
    {
        list = new List<Vector3>(maxSize);
        _maxSize = maxSize;
        this.threshold = threshold;
        this.ThresholdDiffFrames = thresholdDiffFrames;
    }

    public void Add(Vector3 value)
    {
        if (list.Count >= _maxSize)
            list.RemoveRange(0, list.Count - _maxSize);
        list.Add(value);
    }

    public void Clear()
    {
        list.Clear();
    }

    public bool Contains(Vector3 value)
    {
        return list.Contains(value);
    }

    public int IndexOf(Vector3 value)
    {
        return list.IndexOf(value);
    }

    public void Remove(int index)
    {
        list.RemoveAt(index);
    }

    public Vector3 GetDiff()
    {
        return list.Count > 2 && (list[^1] - list[_thresholdDiffFrames < list.Count ? ^(_thresholdDiffFrames + 1) : 0]).magnitude > threshold ?
                (list[^1] - list[0]) : Vector3.zero;
    }

    public Vector3 GetDiff(float threshold)
    {
        return list.Count > 2 && (list[^1] - list[_thresholdDiffFrames < list.Count ? ^(_thresholdDiffFrames + 1) : 0]).magnitude > threshold ?
                (list[^1] - list[0]) : Vector3.zero;
    }
}
