using System.Collections;

namespace ConsoleApp246
{
    internal class Program
    {
        static void Main()
        {
            MyList list = new MyList();

            list.Add("Euripide");
            list.Add("Sophocle");
            list.Add("Molière");
            list.Add("Shakespeare");
            list.Add("Eschyle");

            list.Insert(1, "Aristophane");
            list.Insert(3, "Homer");

            list[2] = "Jumberi";

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }

            Console.WriteLine("\n");
            Console.WriteLine("GetElementAt(2): " + list.GetElementAt(2));

            Console.WriteLine("\n");
            Console.WriteLine("Contains 'Jumberi': " + list.Contains("Jumberi"));

            Console.WriteLine("IndexOf 'Jumberi': " + list.IndexOf("Jumberi"));

            Console.WriteLine("IndexOf 'Jumberi' from index 3: " + list.IndexOf("Jumberi", 3));

            list.Remove("Jumberi");

            Console.WriteLine("\n");
            Console.WriteLine("After Remove('Jumberi'):");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }

            list.RemoveAt(0);

            Console.WriteLine("\n");
            Console.WriteLine("After RemoveAt(0):");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }

            object[] arr = new object[20];
            list.CopyTo(arr, 5);

            Console.WriteLine("\n");
            Console.WriteLine("CopyTo at index 5:");
            for (int i = 0; i < 10; i++)
            {
                if (arr[i] != null)
                    Console.WriteLine($"arr[{i}] = {arr[i]}");
            }

            list.Clear();
            Console.WriteLine("\n");
            Console.WriteLine("After Clear, Count = " + list.Count);
        }
    }

    class MyList : IList
    {
        private object?[] _items = new object?[50];
        private int _count = 0;
        public int Count { get { return _count; } }

        // Temporary implementation before we implement the indexer.

        public object? GetElementAt(int index)
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            return _items[index];
        }

        public int Add(object? value)
        {
            if (_count == _items.Length)
            {
                Resize();
            }
            _items[_count] = value;
            return _count++;
        }

        public void Insert(int index, object? value)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            if (index > _count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            if (_count == _items.Length)
            {
                Resize();
            }

            for (int i = _count; i > index; i--)
            {
                _items[i] = _items[i - 1];
            }
            _items[index] = value;
            _count++;
        }

        public void Remove(object? value)
        {
            int index = IndexOf(value);
            if (index != -1) RemoveAt(index);

        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index));

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _items[_count - 1] = null;
            _count--;
        }

        public void Clear()
        {
            for (int i = 0; i < _count; i++)
            {
                _items[i] = null;
            }
            _count = 0;
        }

        public bool Contains(object? value)
        {
            return IndexOf(value) != -1; //დააბრუნე true თუ IndexOf(value) არ არის -1
        }

        public int IndexOf(object? value)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            for (int i = 0; i < _count; i++)
            {
                if (value == _items[i])
                {
                    return i;
                }
            }
            return -1;
        }

        public int IndexOf(object? value, int startIndex)
        {
            if (startIndex < 0 || startIndex > _count)
            {
                throw new ArgumentOutOfRangeException(nameof(startIndex));
            }

            for (int i = startIndex; i < _count; i++)
            {
                if (value == _items[i])
                {
                    return i;
                }
            }
            return -1;
        }

        public void CopyTo(Array array, int index)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));

            for (int i = 0; i < _count; i++)
            {
                array.SetValue(_items[i], index + i);
            }
        }

        private void Resize()
        {
            object?[] newArrayItems = new object?[_items.Length * 2];

            for (int i = 0; i < _count; i++)
            {
                newArrayItems[i] = _items[i];
            }
            _items = newArrayItems;
        }

        // ------------------------------------

        public IEnumerator GetEnumerator()
        {
            throw new NotImplementedException();
        }

        public bool IsSynchronized { get; }
        public object SyncRoot { get; }

        public bool IsFixedSize { get; }
        public bool IsReadOnly { get; }

        public object? this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException(nameof(index));

                _items[index] = value;
            } // ეს შესაცვლელი იყო, რადგან ინდექსი არ მუშაობდა (indexer)
        }
    }
}