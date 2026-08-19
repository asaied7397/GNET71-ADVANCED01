namespace GNET71_ADVANCED01;

class Program
{
    static void Main(string[] args)
    {
        #region Question01
        // A generic class is a class that uses one or more type parameters, such as T, so it can work with different data types.
        // Generics are used to improve code reusability, provide type safety, reduce casting, and allow the same code to work 
        // with different types.
        #endregion

        #region Question02
        // class Container<T>
        // {
        //     private T item;
        //     public void Add(T value)
        //     {
        //         item = value;
        //     }
        //     public T Get()
        //     {
        //         return item;
        //     }
        // }
        #endregion

        #region Question03
        // Multiple type parameters allow a generic type to work with more than one data type at the same time.
        // class Pair<TKey, TValue>
        // {
        //     public TKey Key { get; set; }
        //     public TValue Value { get; set; }
        //     public Pair(
        //         TKey key,
        //         TValue value
        //     )
        //     {
        //         Key = key;
        //         Value = value;
        //     }
        // }
        #endregion

        #region Question04
        // A generic method is a method that declares one or more type parameters and can work with different data types.
        // static void Swap<T>(
        //     ref T first,
        //     ref T second
        // )
        // {
        //     T temp = first;
        //     first = second;
        //     second = temp;
        // }
        #endregion

        #region Question05
        // static T FindMax<T>(T[] values)
        // where T : IComparable<T>
        // {
        // if (values.Length == 0)
        // {
        //     throw new ArgumentException(
        //         "Array cannot be empty."
        //     );
        // }
        // T max = values[0];
        // for (int i = 1; i < values.Length; i++)
        // {
        //     if (
        //         values[i].CompareTo(max) > 0
        //     )
        //     {
        //         max = values[i];
        //     }
        // }
        //             return max;
        //         }

        // int[] numbers =
        // {
        //     10,
        //     50,
        //     30,
        //     90,
        //     20
        // };

        // Console.WriteLine(FindMax(numbers));
        #endregion

        #region Question06
        // A generic interface is an interface that uses a type parameter so the same contract can work with different data types.
        // interface IRepository<T>
        // {
        // void Add(T item);
        // T GetById(int id);
        // void Remove(T item);
        // IEnumerable<T> GetAll();
        // }
        #endregion

        #region Question07
        // The struct constraint requires the generic type T to be a non-nullable value type.
        // class ValueContainer<T>
        // where T : struct
        // {
        // public T Value { get; set; }
        // public ValueContainer(T value)
        // {
        //     Value = value;
        // }
        // }
        #endregion

        #region Question08
        // The class constraint requires the generic type T to be a reference type.
        // class ReferenceContainer<T>
        // where T : class
        // {
        //     public T Value { get; set; }

        //     public ReferenceContainer(T value)
        //     {
        //         Value = value;
        //     }
        // }
        #endregion

        #region Question09
        // class Factory<T>
        // where T : new()
        // {
        //     public T Create()
        //     {
        //         return new T();
        //     }
        // }
        #endregion

        #region Question10
        // interface IPrintable
        // {
        //     void Print();
        // }

        // class Printer<T>
        // where T : IPrintable
        // {
        //     public void PrintItem(T item)
        //     {
        //         item.Print();
        //     }
        // }
        #endregion

        #region Question11
        // A base class constraint requires T to be a specific class or a class derived from it.
        // class Animal
        // {
        //     public string Name { get; set; }
        // }

        // class Dog : Animal
        // {
        // }
        // class AnimalManager<T>
        // where T : Animal
        // {
        //     public void PrintName(T animal)
        //     {
        //         Console.WriteLine(
        //             animal.Name
        //         );
        //     }
        // }
        #endregion

        #region Question12
        // Multiple constraints are applied by separating them with commas after the where keyword.
        // Example:
        // where T: class, IPrintable, new ()
        #endregion

        #region Question13
        // The default keyword returns the default value for a type. For example, int returns 0, bool returns false, and reference types return null.
        #endregion

        #region Question14
        // class SafeList<T>
        // {
        //     private List<T> items =
        //         new List<T>();

        //     public void Add(T item)
        //     {
        //         items.Add(item);
        //     }

        //     public T? Get(int index)
        //     {
        //         if (
        //             index >= 0 &&
        //             index < items.Count
        //         )
        //         {
        //             return items[index];
        //         }

        //         return default;
        //     }
        // }
        #endregion

        #region Question15
        // Covariance allows a generic type using a more derived type to be assigned to the same generic type using a more general type.
        // The out keyword is used for covariance and means that T is used as an output type.
        #endregion

        #region Question16
        // Contravariance allows a generic type using a more general type to be assigned to the same generic type using a more derived type.
        // The in keyword is used for contravariance and means that T is used as an input type.
        #endregion

        #region Question17
        // Covariance uses the out keyword and allows conversion from a more derived generic type to a more general generic type.
        // Contravariance uses the in keyword and allows conversion from a more general generic type to a more derived generic type.
        // Covariance is mainly used for output values, while contravariance is mainly used for input values.
        #endregion

        #region Question18
        // Static members in generic types are separate for each closed generic type.
        // For example, Counter< int > and Counter<string> each have their own independent static fields.
        #endregion

        #region Question19
        // A class can inherit from a generic class by either keeping the type parameter or specifying a concrete type.
        // Example:
        // class AdvancedRepository<T> : Repository<T>
        // or:
        // class StringRepository : Repository<string>
        #endregion

        #region Question20
        Cache<string, string> cache = new Cache<string, string>();
        cache.Add(
            "user",
            "Ahmed",
            TimeSpan.FromSeconds(3)
        );
        Console.WriteLine($"Value: {cache.Get("user")}");
        Console.WriteLine($"Exists: {cache.Contains("user")}");
        Console.WriteLine("Waiting for expiration...");
        Thread.Sleep(4000);
        Console.WriteLine($"Exists after expiration: " + $"{cache.Contains("user")}");
        #endregion

    }

    class CacheItem<TValue>
    {
        public TValue Value { get; set; }
        public DateTime ExpirationTime
        {
            get;
            set;
        }

        public CacheItem(
            TValue value,
            DateTime expirationTime
        )
        {
            Value = value;
            ExpirationTime =
                expirationTime;
        }

        public bool IsExpired
        {
            get
            {
                return DateTime.Now > ExpirationTime;
            }
        }
    }

    class Cache<TKey, TValue>
    where TKey : notnull
    {
        private Dictionary<TKey, CacheItem<TValue>> items = new Dictionary<TKey, CacheItem<TValue>>();
        public void Add(
            TKey key,
            TValue value,
            TimeSpan expiration
        )
        {
            DateTime expirationTime = DateTime.Now.Add(expiration);
            CacheItem<TValue> item = new CacheItem<TValue>(value, expirationTime);
            items[key] = item;
        }

        public TValue? Get(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem<TValue>? item))
            {
                return default;
            }
            if (item.IsExpired)
            {
                items.Remove(key);
                return default;
            }
            return item.Value;
        }

        public bool Contains(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem<TValue>? item))
            {
                return false;
            }
            if (item.IsExpired)
            {
                items.Remove(key);
                return false;
            }
            return true;
        }

        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }
    }
}


