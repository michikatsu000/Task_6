using System;
using System.Collections.Generic;

// Делегат для компаратора
public delegate int PriorityQueueComparer<T>(T x, T y);

public class MyPriorityQueue<T>
{
    private T[] queue; // массив для хранения элементов
    private int size; // количество элементов
    private PriorityQueueComparer<T> comparator; // компаратор для сравнения

    // 1) Конструктор по умолчанию
    public MyPriorityQueue()
    {
        queue = new T[11];
        size = 0;
        comparator = DefaultComparer;
    }

    // 2) Конструктор с массивом
    public MyPriorityQueue(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        queue = new T[a.Length];
        size = a.Length;
        comparator = DefaultComparer;

        Array.Copy(a, queue, a.Length);
        BuildHeap();
    }

    // 3) Конструктор с начальной ёмкостью
    public MyPriorityQueue(int initialCapacity)
    {
        if (initialCapacity < 1) throw new ArgumentException("Ёмкость должна быть положительной");

        queue = new T[initialCapacity];
        size = 0;
        comparator = DefaultComparer;
    }

    // 4) Конструктор с ёмкостью и компаратором
    public MyPriorityQueue(int initialCapacity, PriorityQueueComparer<T> comparer)
    {
        if (initialCapacity < 1) throw new ArgumentException("Ёмкость должна быть положительной");

        queue = new T[initialCapacity];
        size = 0;
        comparator = comparer ?? DefaultComparer;
    }

    // 5) Конструктор копирования
    public MyPriorityQueue(MyPriorityQueue<T> other)
    {
        if (other == null) throw new ArgumentNullException("Очередь не может быть null");

        queue = new T[other.queue.Length];
        size = other.size;
        comparator = other.comparator;

        Array.Copy(other.queue, queue, size);
    }

    // 6) Добавление элемента
    public void Add(T e)
    {
        if (size == queue.Length)
        {
            ResizeArray();
        }

        queue[size] = e;
        size++;
        HeapifyUp(size - 1);
    }

    // 7) Добавление массива элементов
    public void AddAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        foreach (T item in a)
        {
            Add(item);
        }
    }

    // 8) Очистка очереди
    public void Clear()
    {
        Array.Clear(queue, 0, size);
        size = 0;
    }

    // 9) Проверка наличия элемента
    public bool Contains(object o)
    {
        if (o == null) return false;

        for (int i = 0; i < size; i++)
        {
            if (queue[i].Equals((T)o))
            {
                return true;
            }
        }
        return false;
    }

    // 10) Проверка наличия всех элементов массива
    public bool ContainsAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        foreach (T item in a)
        {
            if (!Contains(item))
            {
                return false;
            }
        }
        return true;
    }

    // 11) Проверка пустоты очереди
    public bool IsEmpty()
    {
        return size == 0;
    }

    // 12) Удаление элемента
    public bool Remove(object o)
    {
        if (o == null) return false;

        for (int i = 0; i < size; i++)
        {
            if (queue[i].Equals((T)o))
            {
                RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    // 13) Удаление всех элементов массива
    public bool RemoveAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        bool modified = false;
        foreach (T item in a)
        {
            if (Remove(item))
            {
                modified = true;
            }
        }
        return modified;
    }

    // 14) Оставить только указанные элементы
    public bool RetainAll(T[] a)
    {
        if (a == null) throw new ArgumentNullException("Массив не может быть null");

        bool modified = false;
        List<T> toRemove = new List<T>();

        // Находим элементы для удаления
        for (int i = 0; i < size; i++)
        {
            bool found = false;
            foreach (T item in a)
            {
                if (queue[i].Equals(item))
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                toRemove.Add(queue[i]);
                modified = true;
            }
        }

        // Удаляем элементы
        foreach (T item in toRemove)
        {
            Remove(item);
        }

        return modified;
    }

    // 15) Получение размера
    public int Size()
    {
        return size;
    }

    // 16) Преобразование в массив
    public T[] ToArray()
    {
        T[] result = new T[size];
        Array.Copy(queue, result, size);
        return result;
    }

    // 17) Преобразование в массив с указанным массивом
    public T[] ToArray(T[] a)
    {
        if (a == null)
        {
            return ToArray();
        }

        if (a.Length < size)
        {
            return ToArray();
        }

        Array.Copy(queue, a, size);
        if (a.Length > size)
        {
            a[size] = default(T);
        }

        return a;
    }

    // 18) Получение элемента из головы без удаления
    public T Element()
    {
        if (size == 0) throw new InvalidOperationException("Очередь пуста");
        return queue[0];
    }

    // 19) Попытка добавления элемента
    public bool Offer(T obj)
    {
        try
        {
            Add(obj);
            return true;
        }
        catch
        {
            return false;
        }
    }

    // 20) Безопасное получение элемента из головы
    public T Peek()
    {
        if (size == 0) return default(T);
        return queue[0];
    }

    // 21) Безопасное удаление и получение элемента из головы
    public T Poll()
    {
        if (size == 0) return default(T);

        T result = queue[0];
        RemoveAt(0);
        return result;
    }

    // Вспомогательные методы

    // Увеличение массива при необходимости
    private void ResizeArray()
    {
        int newCapacity;
        if (queue.Length < 64)
        {
            newCapacity = queue.Length * 2;
        }
        else
        {
            newCapacity = queue.Length + (queue.Length / 2);
        }

        T[] newQueue = new T[newCapacity];
        Array.Copy(queue, newQueue, size);
        queue = newQueue;
    }

    // Просеивание вверх
    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            if (comparator(queue[index], queue[parentIndex]) > 0)
            {
                Swap(index, parentIndex);
                index = parentIndex;
            }
            else
            {
                break;
            }
        }
    }

    // Просеивание вниз
    private void HeapifyDown(int index)
    {
        while (true)
        {
            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;
            int largest = index;

            if (leftChild < size && comparator(queue[leftChild], queue[largest]) > 0)
            {
                largest = leftChild;
            }

            if (rightChild < size && comparator(queue[rightChild], queue[largest]) > 0)
            {
                largest = rightChild;
            }

            if (largest != index)
            {
                Swap(index, largest);
                index = largest;
            }
            else
            {
                break;
            }
        }
    }

    // Построение кучи
    private void BuildHeap()
    {
        for (int i = size / 2 - 1; i >= 0; i--)
        {
            HeapifyDown(i);
        }
    }

    // Удаление элемента по индексу
    private void RemoveAt(int index)
    {
        if (index < 0 || index >= size) return;

        queue[index] = queue[size - 1];
        size--;
        HeapifyDown(index);
    }

    // Обмен элементов
    private void Swap(int i, int j)
    {
        T temp = queue[i];
        queue[i] = queue[j];
        queue[j] = temp;
    }

    // Компаратор по умолчанию
    private int DefaultComparer(T x, T y)
    {
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        return Comparer<T>.Default.Compare(x, y);
    }

    
    public void Print()
    {
        Console.Write("Очередь с приоритетами: ");
        for (int i = 0; i < size; i++)
        {
            Console.Write(queue[i] + " ");
        }
        Console.WriteLine();
    }
}
class Program
{
    static void Main()
    {
     
        MyPriorityQueue<int> queue = new MyPriorityQueue<int>();

    
        queue.Add(5);
        queue.Add(3);
        queue.Add(8);
        queue.Add(1);

        queue.Print(); 

        
        Console.WriteLine("Максимум: " + queue.Peek()); 

        // Удаление максимального элемента
        Console.WriteLine("Удалён: " + queue.Poll()); 
        queue.Print(); 

        queue.AddAll(new int[] { 10, 2 });
        queue.Print();

        
        Console.WriteLine("Содержит 3: " + queue.Contains(3)); 

       
        Console.WriteLine("Размер: " + queue.Size());
    }
}