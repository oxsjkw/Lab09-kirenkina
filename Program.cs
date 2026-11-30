//Шаг1.
// Console.Write("Введите слово: ");
// string word = Console.ReadLine();
// Console.WriteLine($"Длина: {word.Length}");
// Console.WriteLine($"Первый символ: {word[0]}");
// Console.WriteLine($"Последний символ: {word[word.Length - 1]}");

//Задание 1.
// Console.Write("Введите слово: ");
// string word = Console.ReadLine();
// int count = 0;
// foreach (char w in word.ToLower())
// {
//     if (w == 'а')
//     {
//         count++;
//     }
// }
// Console.WriteLine($"'а' встречается раз: {count}");

//Задание 2. 
// Console.Write("Имя файла: ");
// string fileName = Console.ReadLine();
// if (fileName.EndsWith(".cs"))
// {
//     Console.WriteLine("Это файл С#");
// }
// else if (fileName.EndsWith(".png") || fileName.EndsWith(".jpg"))
// {
//     Console.WriteLine("Это изображение");
// }
// else
// {
//     Console.WriteLine("неизвестный тип");
// }
// if (fileName.StartsWith("Lab"))
// {
//     Console.WriteLine("Это лабораторная работа");
// }
// if (fileName.ToLower().Contains("test"))
// {
//     Console.WriteLine("Тестовый файл");
// }

//Задание 3.
// Console.Write("Введите фразу: ");
// string message  = Console.ReadLine();
// Console.WriteLine($"{message.ToUpper()}");
// Console.WriteLine($"{message.Replace(' ', '_')}");
// if (message.ToLower().Contains("стоп"))
// {
//     Console.WriteLine("Стоп-слово найдено!");
// }

//Задание 4.
// Console.Write("Введите дату: ");
// string date = Console.ReadLine();
// Console.WriteLine($"{date.Substring(8)}.{date.Substring(5, 2)}.{date.Substring(0, 4)}");
// Console.Write("Введите номер: ");
// string number = Console.ReadLine();
// Console.WriteLine($"+7 ({number.Substring(1, 3)}) {number.Substring(4, 3)}-{number.Substring(7, 2)}-{number.Substring(9)}");

//Задание 5. Анализ текста. 
// Console.Write("Введите строку: ");
// string message = Console.ReadLine();
// Console.WriteLine($"Количество символов: {message.Length}");
// int count_repl = 0;
// int count_glas = 0;
// string glas = "аеёиоуыэюя";
// foreach (char m in message.ToLower()) 
// {
//     if (glas.Contains(m)) 
//     {
//         count_glas++;
//     }
//     if (m == ' ') 
//     {
//         count_repl++;
//     }
// }
// Console.WriteLine($"Количество пробелов: {count_repl}");
// Console.WriteLine($"Количество гласных: {count_glas}");

//Задание 6. Перевёртыш.
// Console.Write("Введите слово: ");
// string message = Console.ReadLine();
// string update_message = "";
// for (int i = message.Length - 1; i >= 0; i--)
// {
//     update_message += message[i];
// }
// Console.WriteLine(update_message.ToLower());
// Console.WriteLine((message.ToLower() == update_message.ToLower()) ? "слово палиндром" : "слово не палиндром");

//Итоговая задача. «Проверка email»
Console.Write("Введите email: ");
string email = Console.ReadLine();
int count_sobaki = 0;
int count_space = 0;

for (int i = 0; i < email.Length; i++) {
    if (email[i] == '@') {
        count_sobaki++;
    }
    if (email[i] == ' ') {
        count_space++;
    }
}
if (email.Length < 5) {
    Console.WriteLine("Адрес некорректен: длина меньше 5 символов");
}
else if (count_sobaki != 1) {
    Console.WriteLine("Адрес некорректен: символ @ должен быть ровно один");
}
else if (email.StartsWith("@") || email.EndsWith("@")) {
    Console.WriteLine("Адрес некорректен: не может начинаться или заканчиваться на @");
}
else if (count_space > 0) {
    Console.WriteLine("Адрес некорректен: содержит пробелы");
}
else if (!email.ToLower().EndsWith(".ru") && !email.ToLower().EndsWith(".com")) {
    Console.WriteLine("Адрес некорректен: должен заканчиваться на .ru или .com");
}
else {
    Console.WriteLine("Адрес корректен");
    Console.WriteLine(email.ToLower());
}