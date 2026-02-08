namespace Project.Code.Utils
{
    using System;
    using System.Collections.Generic;

    public sealed class Pool<T> where T : class
    {
        private readonly Stack<T> _stack;
        private readonly Func<T> _create;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onRelease;

        public int CountInactive => _stack.Count;

        public Pool(
            Func<T> create,
            Action<T> onGet = null,
            Action<T> onRelease = null)
        {
            _create = create;
            _onGet = onGet;
            _onRelease = onRelease;
            _stack = new Stack<T>();
        }

        public T Get()
        {
            var obj = _stack.Count > 0 ? _stack.Pop() : _create();
            _onGet?.Invoke(obj);
            return obj;
        }

        public void Release(T obj)
        {
            if (obj == null) return;

            _onRelease?.Invoke(obj);

            _stack.Push(obj);
        }
    }
}