using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace Task_3
{
    internal class Program
    {
       // public class company
       // {
       //     public List<department> departments {  get; set; } = new List<department>();
       // }
       // public class department
       // {
       //     public string name { get; set; }
       //     public List <Employee> Employees { get; set; }
       // }
       // public class Employee
       // {
       //     public int Id { get; set; }
       //     public string Name { get; set; }
       //     public int Age { get; set; }
       //     public courses course= new courses();
       // }
       // public class courses
       // {
       //     public string Title { get; set; }
       //     public string Description { get; set; }
       //     public Employee E=new Employee();
       //     public void to_string()
       //     {
       //         Console.WriteLine($"Title => {Title} , Description:  {Description}");
       //     }
       // }
       //public class Engine
       // {
       //     public string Model { get; set; }
       //     public int HorsePower { get; set; }
       //     public void Start()
       //     {
       //         Console.WriteLine("Engine started");
       //     }
       // }
       // public class Car
       // {
       //     public string Make { get; set; }
       //     public string Model { get; set; }

       //     public Engine Engine = new Engine();
       //     public void Start()
       //     {
       //         Engine.Start();
       //     }
       // }

        // 2)

        //public class person
        //{
        //    public int id;
        //    public person(int i)
        //    {
        //        id = i;
        //    }
        //    public virtual void  introduce()
        //    {
        //        Console.WriteLine("Name: {Name} , Age: {Age}");
        //    }
        //}
        //public class instructor :person
        //{
        //    public string Name;
        //    public int Age;


        //    public instructor(int id, string n,int A): base(id)
        //    {
        //        Name = n;
        //        Age = A;
        //    }
            
               
            
        //    public void teach_course()
        //    {
        //        Console.WriteLine($"Age of instructor :{Age} ,His Name: {Name}");
        //    }
        //    public override void introduce()
        //    {
        //        Console.WriteLine("Hi , Iam Here as a Teacher...");
        //    }

        //}
        //public class student :person
        //{
        //    string name {  get; set; }
        //    public student(int id,string n) : base(id)
        //    {
        //        this.name = n;
        //    }
        //    public override void introduce()
        //    {
        //        Console.WriteLine("Hi , Iam Here as a Learner...");
        //    }
        //    public void register_course()
        //    {

        //    }
        //}
        //public class Course : instructor
        //{
        //    public string Name_of_course { get; set; }
        //    public Course(int id, string n, int A,string n_c) : base (id,n,A)
        //    {
        //        Name_of_course = n_c;

        //    }

        //    public void show()
        //    {
        //        Console.Write($"Name of course: {Name_of_course} , ");
        //        teach_course();
        //    }
        //}

        // 2)

        public abstract class shape:IDrawable
        {

            public  abstract  double Area();
            public abstract void draw();
            public abstract void toString();


        }
        public class circle : shape
        {
            public circle(double rad)
            {
                this.rad = rad;
            }

            public double rad { get; set; }
            public override double Area()
            {
                return Math.PI * rad * rad;
            }
            public override void draw()
            {
                Console.WriteLine(" *** ");
                Console.WriteLine("*   * ");
                Console.WriteLine(" *** ");
            }
            public override void toString()
            {
                Console.WriteLine($"Area : {Area} , Draw of shape : {draw}");
            }

        }
        public class rectangle : shape
        {

            public double x {  get; set; }
            public double y {  get; set; }
            public rectangle(double z , double a)
            {
                this.x = z;
                this.y = a;
            }
            public override double Area()
            {
                return x * y;
            }
            public override void draw()
            {
                Console.WriteLine("* * * ");
                Console.WriteLine("*   * ");
                Console.WriteLine("*   * ");
                Console.WriteLine("* * * ");
            }
            public override void toString()
            {
                Console.WriteLine($"Area : {Area} , Draw of shape : {draw}");
            }
        }
        public interface IDrawable
        {
            public void draw();
        }
        static void Main(string[] args)
        {
            //// Q1)

            //Employee E=new Employee();
            //department d=new department();
            //courses course=new courses();
            //Console.WriteLine($"Name of Employee : {E.Name} ,Name of Department: {d.name} , courses:{course.to_string} ");

            //Console.WriteLine("------------------------------");

            //// Q2)
            
            //student s = new student(20,"mai");
            //s.introduce();
            //instructor inst = new instructor(210,"khaled",35);
            //inst.introduce();

            //Console.WriteLine("------------------------------");

            //// Q3)

            List <shape> shapes = new List <shape> { new circle(2.0),new rectangle(12,2)};
            foreach(shape shape in shapes)
            {
                Console.WriteLine($"Area : {shape.Area()} , Draw of shape : ");
                shape.draw();

                Console.WriteLine("------------------------------");
            }

        }
    }
}
