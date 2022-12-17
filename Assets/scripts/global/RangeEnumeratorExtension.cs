using System;

public static class RangeEnumeratorExtensions
{
    public static RangeEnumerator GetEnumerator(this Range range)
    {
        if (range.End.IsFromEnd)
            throw new InvalidOperationException("tried to iterate over endless range");

        return new RangeEnumerator(range);
    }

    public ref struct RangeEnumerator
    {
        private int _current, _end;

        public RangeEnumerator(Range r)
        {
            _current = r.Start.Value -1;
            _end = r.End.IsFromEnd? -r.End.Value : r.End.Value;
        }
        
        public int Current => _current;

        public bool MoveNext()
        {
            _current ++;
            return _current != _end;
        }
    }


    public static RangeEnumeratorWithStep GetEnumerator(this (Range r, int step) range)
    {
        if (range.r.End.IsFromEnd && range.r.End.Value == 0)
            throw new InvalidOperationException("tried to iterate over endless range");
            
        return new RangeEnumeratorWithStep(range.r, range.step);
    }

    public ref struct RangeEnumeratorWithStep
    {
        private int _current, _end, _step;

        public RangeEnumeratorWithStep(Range r, int step)
        {
            _current = r.Start.Value -step;
            _step = step;
            
            _end = r.End.IsFromEnd? -r.End.Value : r.End.Value;
        }
        
        public int Current => _current;

        public bool MoveNext()
        {
            _current += _step;
            return Math.Abs(_current) < Math.Abs(_end);
        }
    }
}