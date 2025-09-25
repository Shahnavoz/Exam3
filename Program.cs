//TASK5

// Student student = new Student("Ali", "Dushanbe", "Big Programm", 2025, 120);
// System.Console.WriteLine(student);

// Staff staff = new Staff("Galina", "Khujand", "Special scholl", 5500);
// System.Console.WriteLine(staff);

//TASK6
// Cat cat = new Cat("Moshon");
// cat.Greets();
// Dog dog = new Dog("Reks");
// dog.Greets();
// dog.Greets("Barsik");
// BigDog bigDog = new BigDog("BigDog");
// bigDog.Greets();
// bigDog.Greets(dog);
// bigDog.Greets(bigDog);

//TASK6
List<int> list = new List<int>() { 1, 0, 5, -4, 5, 10, -80, 24, 0, -4, 100, 24, 45, 6, -1 };
//1 Displays the largest number from a list.
// System.Console.WriteLine(list.Max());
// int max = list[0];
// for (int i = 0; i < list.Count; i++)
// {
//     if (list[i] > max)
//     {
//         max = list[i];
//     }
// }
// System.Console.WriteLine("Max:"+max);
//2 Remove all duplicate elements from the list.
// foreach (var item in list.ToHashSet())
// {
//     System.Console.Write(item+" ");
// }

// List<int> list1 = new List<int> { };
// for (int i = 0; i < list.Count; i++)
// {
//     if (!list1.Contains(list[i]))
//     {
//         list1.Add(list[i]);
//     }
// }

// foreach (var item in list1)
// {
//     System.Console.Write(item+" ");
// }


//3  Sort it in ascending order.
list.Sort();
foreach (var item in list)
{
    System.Console.Write(item+" ");
}

//4 Замените все отрицательные числа на 0.
// foreach (var item in list)
// {
//     if (item < 0)
//     {
//         System.Console.Write(0 + " ");
//     }
//     else
//     {
//         System.Console.Write(item +" ");
//     }
// }



//QUESTIONS
//TASK1
/*
 Array -massive ki razmeri muayan dorad,boyad vaqti sokhtan razmerashro dihem.
 List boshad razmerash dinamicheski az ruyi miqdori elementho razmerashro megirad.
*/

//TASK2
/*
Inheritance-in istifoda burdani metodu propertihoi yak classro dar classi digar meboshad.
Ba du namud judo meshavad:Base-class(parent class) va derived class(child).
Derived class hamai non-private azohoi parent classro inherit karda metavonad.
*/
//TASK3
/*
Polymorphism in bisyorshakli yane yak method metavonad chand korro ijro kunad.
Yane dar base class vaqte ki metodro dar peshash kalimai virtual menavisem onro dar yak classi digar override karda istofoda barem.
*/

//TASK4
/*
Abstract class-classe meboshad ki dar on metavonem fieldho va metodhoi obshiro navisem.
Az abstract class object sokhtan nameshavad.Abstract methodho dar dokhili classhoi abstract sokhta meshavand,be realizatsiya navishta meshavad.
Classhoe ki az abstract class inherit mekunand boyad obizatelno abstract metodhoro override kunand.
*/
