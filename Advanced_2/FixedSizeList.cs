namespace Advanced_2
{
    class FixedSizeList<T>
    {
        int capacity;
        int current;
        T[] list;

        public FixedSizeList(int capacity)
        {
            this.capacity = capacity;
            list = new T[capacity];
        }

        public void Add(T item)
        {
            if(current == capacity)
            {
                throw new ArgumentException("The list is already is full");
            }
            list[current++] = item;
        }

        public T Get(int index)
        {
            if (index >= current || index < 0)
            {
                throw new IndexOutOfRangeException("You can't Access this index");
            }
            return list[index];
        }
    }
}
