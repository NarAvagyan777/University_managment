using System;

class Course {
    public string CourseName { get; protected set; }
    public int MonthSalary { get; protected set; }
    public Module[] Modules { get; protected set; }


    public Course (string CourseName, int MonthSalary, Module[] Modules) {
        this.CourseName = CourseName;
        this.MonthSalary = MonthSalary;
        this.Modules = Modules;
    }
}

class Group {
    public string GroupName { get; private set; }
    public int StudentCount { get; private set; }
    public Course course { get; private set; }

    public Group (string GroupName, int StudentCount, Course course) {
        this.GroupName = GroupName;
        this.StudentCount = StudentCount;
        this.course = course;
    } 
}

class Module {
    public string Title { get; private set; }
    public int Time   { get; private set; }

    public Module (string title, int time) {
        Title = title;
        Time = time;
    }

}

class Web : Course {
    public string Type { get; private set; }

    public Web(string CourseName, int MonthSalary , string type, Module[] modules) : base(CourseName,MonthSalary, modules)  
    {
        Type = type;
    }
    public static void WebCount (Group[] groups) {
        int count = 0;
        for (int i = 0; i < groups.Length; ++i) {
               if (groups[i].course is Web) {
                count += groups[i].StudentCount;
            }
        } 
        Console.WriteLine($"count is : {count}");
        

    }
}
 class Game : Course {
    public string Engine { get; private set; }

    public Game(string CourseName, int MonthSalary,  string engine,Module[] Modules) : base(CourseName, MonthSalary, Modules) {
        Engine = engine;
    }
      public static void Amount(Group[] groups) {
        int amount = 0;
        for (int i = 0; i < groups.Length; ++i) {
            if (groups[i].course is Game game && game.Engine == "Unreal") {
                amount += game.MonthSalary * groups[i].StudentCount;
            }
        }
        Console.WriteLine($"amount is {amount}");
    }
 }
 class AI : Course {
      public AI(string CourseName, int MonthSalary, Module[] Modules) 
        : base(CourseName, MonthSalary, Modules) { }
   
 }

class Program {
    public static void Main(string[] args) {
        Course[] courses = new Course[]
{
    new Web("Frontend Development", 500000, "frontend", new Module[] 
    { 
        new Module("HTML & CSS", 2), new Module("JavaScript", 3) 
    }),
    new Web("Fullstack Development", 60000, "fullstack", new Module[] 
    { 
        new Module("Node.js", 4), new Module("React", 5) 
    }),
    new AI("Machine Learning", 80000, new Module[] 
    { 
        new Module("Python for AI", 6), new Module("Deep Learning", 8) 
    }),
    new Game("Game Development", 72000, "Unity", new Module[] 
    { 
        new Module("C# for Unity", 5), new Module("Physics in Games", 4) 
    }),
    new Game("Game Dev Advanced", 42000, "Unreal", new Module[] 
    { 
        new Module("Blueprints", 6), new Module("C++ for Unreal", 7) 
    })
};
Group[] groups = new Group[]
{
    new Group("Frontend Group 1", 15, courses[0]),   
    new Group("Fullstack Group 1", 12, courses[1]),  
    new Group("AI Group 1", 10, courses[2]),         
    new Group("Game Dev Group 1", 20, courses[3]),   
    new Group("Game Dev Group 2", 18, courses[4])   
};

    Web.WebCount(groups);
    Game.Amount(groups);
    Group MostCourseCount = groups[0];
    for (int i = 0; i < groups.Length; ++i) {
        if (MostCourseCount.StudentCount < groups[i].StudentCount) {
            MostCourseCount = groups[i];
        }
    }
    Console.WriteLine($" Groupe Name is:  {MostCourseCount.GroupName} and the most count is {MostCourseCount.StudentCount}");
    }
}
