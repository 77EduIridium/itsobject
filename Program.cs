object name = "Artyom"; // строка, у неё есть свойство Length
object heigth = 1.88;   // число хранится как object, но его можно вывести

string nameString = (string)name; // ЯВНОЕ ПРИВЕДЕНИЕ \ ПРЕОБРАЗОВАНИЕ.

Console.WriteLine(name);        // выводим объект "Artyom"
Console.WriteLine(nameString.Length); // выводим длину строки (6 символов)
Console.WriteLine(heigth);      // выводим значение переменной heigth (1.88)
