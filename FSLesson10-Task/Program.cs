
using FSLesson10_Task.Exceptions;
using FSLesson10_Task.Models;

//Task 1

//Human human =  new Human();

//try
//{
//    Console.WriteLine("Yasinizi daxil edin");
//    int age = int.Parse(Console.ReadLine());
//    human.WrongAge(age);
//    Console.WriteLine("Yasiniz ugurla elave edildi");
//}
//catch (AgeException ex)
//{
//    Console.WriteLine("Yas Xetasi: " + ex.Message);
//}
//catch(Exception e)
//{
//    Console.WriteLine("Xeta: " + e.Message);
//}



//Task 2

//MyList<int> Numbers = new MyList<int>;

//Numbers.Add(1); Numbers.Add(2);
//Numbers.Add(3);

//foreach (int i in Numbers.values)
//{
//    Console.WriteLine(i);
//}



//Task 3

//MyList<int> mylist = new MyList<int>();

//try
//{
//    mylist.Add(1); mylist.Add(2); mylist.Add(3); mylist.Add(4);
//    mylist.Remove(1);
//    foreach (var item in mylist.values)
//    {
//        Console.WriteLine(item);
//    }
//}
//catch (NotFoundException e)
//{
//    Console.WriteLine(e.Message);

//}



//Task 4

//MyList<int> mylist = new MyList<int>();

//mylist.Add(1); mylist.Add(2); mylist.Add(3); mylist.Add(4);

////foreach (int i in mylist.values)
////{
////    Console.WriteLine(i);
////}

//mylist.Clear();

//foreach (int index in mylist.values)
//{
//    Console.WriteLine(index);
//}



//Task 5

//MyList<int> mylist = new MyList<int>();
//mylist.Add(1); mylist.Add(2); mylist.Add(3); mylist.Add(4);

//try
//{
//    mylist.Contains(9);

//    foreach (var item in mylist.values)
//    {
//        Console.WriteLine(item);
//    }
//}
//catch (NotFoundException e)
//{
//    Console.WriteLine(e.Message);
//}



//Task 6

//MyList<int> mylist = new MyList<int>();
//mylist.Add(1); mylist.Add(2); mylist.Add(3); mylist.Add(4); mylist.Add(5);

//Console.WriteLine(mylist.Count());

