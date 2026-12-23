        namespace AdvancedC_1Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //class blueprint that uses type parameters like t and helps logic stays the same,
            //but the data payload adapts to whatever you pass in.
            #endregion
            #region Q2
            Container<string> item = new Container<string>();
            item.add("Hello");
            Console.WriteLine(item.getItem());
            #endregion
            #region Q3
            //Multiple type parameters allow a single generic class, struct, interface,
            //or method to accept two or more independent data types;

            Pair<string, int> pair = new Pair<string, int>("mohamed", 80990);
            Console.WriteLine(pair);
            #endregion
            #region Q4
            int x = 10, y = 5;
            Console.WriteLine("Before Swap:");
            Console.WriteLine($"X:{x} , Y:{y}");
            Swap(ref x, ref y);
            Console.WriteLine("Before Swap:");
            Console.WriteLine($"X:{x} , Y:{y}");
            #endregion
            #region Q5

            Console.WriteLine($"Maximum value:{FindMax(x, y)}");
            #endregion
            #region Q6
            EmployeeRepository repo = new EmployeeRepository();
            Employee e=repo.getItemById(3);

            #endregion
            #region Q7
            //The where T : struct constraint restricts a generic type parameter T to non-nullable value types—such as int, double,custom struct
            //while rejecting reference types (like string or classes)

            printNumbers(70000);
            //printNumbers("hfaf");//Invaild cause string is reference type;


            #endregion
            #region Q8
            //The where T: class constraint restricts a generic type parameter T to reference types—including any class, interface
            //or array—while rejecting value types like int, double,custom struct types.
            //printNames(8743);//invaild Invaild cause int is value type;
            printNames("Jone Doe");
            #endregion
            #region Q9
            //The where T: new() constraint requires that any type argument passed for T must have a public parameterless constructor
            EmployeeRepository repo2 = new EmployeeRepository();// Class Employee has parameterless constructor
            Employee e2 = repo.getItemById(3);
            #endregion
            #region Q10
            //interface constraint(where T : IEntity) restricts a generic type parameter T to types that implement a specific interface (or multiple interfaces)
            Employee emp = new Employee("Ahamed", 80000);
            Container<int> con1 = new Container<int>();
            printEmpolyeedata(emp);
            //printEmpolyeedata(con1);//invaild cause Container dosn't implement IEntity
            #endregion
            #region Q11
            //base class constraint(where T : BaseClassName) restricts a generic type parameter T to a specific base class or any class that inherits from it
            printContainerData(con1);
            //printContainerData(emp);// Error cause Class Employee doesn't inherit from class BaseContainer.

            #endregion
            #region Q12
            //To apply multiple constraints in C#, separate multiple rules for the same type parameter with commas inside a single where clause 
            printEmpolyeedata(emp);
            #endregion
            #region Q13
            //default(T)(or simply default) returns the default value of type T without knowing ahead of time whether T is a reference type or a value type

            #endregion
            #region Q14
            var names = new SafeList<string>();
            string? missingName = names.GetOrDefault(5); // null

            var numbers = new SafeList<int>();
            int missingNumber = numbers.GetOrDefault(5);  // 0

            var flags = new SafeList<bool>();
            bool missingFlag = flags.GetOrDefault(5);     // false
            #endregion
            #region Q15
            //Covariance in C# generics allows you to use a more derived type than originally specified—for example,
            //assigning an IEnumerable<Dog> to a variable of type IEnumerable<Animal>.

            #endregion
            #region Q16 
            //Contravariance is the exact opposite of covariance: it allows you to use a less derived(base) type where a more derived type is expected—for example,
            //assigning an Action < Animal > to a variable of type Action<Dog>.
            #endregion
            #region Q17
            //Covariance(out T)                                       Contravariance (in T)

            //out                                                           in
            //More derived to Less derived(Derived to Base)          Base)	Less derived → More derived(Base to Derived)


            #endregion
            #region Q18
            //each closed generic type gets its own completely separate copy of all static fields
            //For example, Container< int >.Count and Container<string>.Count are stored in two independent memory locations and never overwrite each other.
            #endregion
            #region Q19
            //You can inherit from a generic base class in C# in three main ways
            //1- Close the Type Parameter(Non - Generic Derived Class)
            //2- Keep the Derived Class Generic(Open Type Parameter)

            #endregion
            #region Q20
            var cache = new Cache<string, int>();

            cache.Add("user_1", 100, TimeSpan.FromMinutes(5));

            if (cache.Contains("user_1"))
            {
                int score = cache.Get("user_1"); // 100
                Console.WriteLine(score);
            }

            cache.Remove("user_1");

            
            #endregion

        }

        public static void Swap<T>( ref T First,ref T Second)
        {
            T temp = First;
            First = Second;
            Second = temp;
        }
        public static T? FindMax<T>(T? a, T? b) where T : IComparable<T>
        {
            if (a is null) return b;
            if (b is null) return a;
            return a.CompareTo(b) >= 0 ? a : b;
        }
        public static void printNumbers<T>(T number)where T : struct
        {
            Console.WriteLine($"Salary: {number}");
        }
        public static void printNames<T>(T number) where T : class
        {
            Console.WriteLine($"Salary: {number}");

        }
        public static void printEmpolyeedata<T>(T em)where T :IEntity,new() {
            Console.WriteLine(em);
        }

        public static void printContainerData<T>(T em) where T : BaseContainer
        {
            Console.WriteLine(em);
        }


    }
}
