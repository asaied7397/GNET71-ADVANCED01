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
    }
}
