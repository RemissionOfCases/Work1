


using System.Text;
Console.OutputEncoding = Encoding.UTF8; //русс яз

int[] temps = { -5, 0, 12, 26, 18, -1, 31};

foreach (int temp in temps)
{
    if (temp < 0){
        Console.WriteLine("Холодно, наденьте пуховик " + temp);
    }else if (temp <= 15){
        Console.WriteLine("Прохладно, нужна куртка " + temp);
    }else if (temp <= 25){
        Console.WriteLine("Тепло, хватит кофты " + temp);
    }else{
        Console.WriteLine("Ты горишь " + temp);
    }
}


for (int i = 1; i <= 30; i++){
    if (i % 3 == 0 && i % 5 == 0){
        Console.WriteLine("FizzBuzz");
    }else if (i % 3 == 0){
        Console.WriteLine("Fizz");
    }else if (i % 5 == 0){
        Console.WriteLine("Buzz");
    }else{
        Console.WriteLine(i);
    }
}

//string secret = "csharp123";
//for (int i = 1; i <= 3; i++){
//    if (Console.ReadLine() == secret){
//        Console.WriteLine("Вы угадали пароль");
//        return;
//    }
//    else if (i == 3){
//        Console.WriteLine("Аккаунт заблокирован");
//    }
//}

string secret = "csharp123";
int hod = 0;
int maxHod = 3;
bool proshlo = false;
do{
    hod++;
    if (Console.ReadLine() == secret){
        Console.WriteLine("Доступ разрешён");
        proshlo = true;
        return;
    }else{
        Console.WriteLine("Неверный пароль.");
    }
} while (hod < maxHod);
if (!proshlo)
{
    Console.WriteLine("Аккаунт заблокирован");
}



int[] numbers = { 14, 7, 22, 3, 45, 18, 9, 30 };
int max = 0;
int sumChoto = 0;
int colichestvo = 0;

foreach (int number in numbers)
{
    if (number > max){
        max = number;
    }
    if (number % 2 == 0){
        sumChoto += number;
    }
    if (number > 10 && number < 25){
        colichestvo++;
    }
}
Console.WriteLine($"Макс {max}");
Console.WriteLine($"Сумма {sumChoto}");
Console.WriteLine($"Количество чисел: {colichestvo}");




int balance = 1000;

while (true)
{
    Console.WriteLine("\nМеню банкомата");
    Console.WriteLine("1 - Показать баланс");
    Console.WriteLine("2 — Пополнить счёт");
    Console.WriteLine("3 — Снять наличные");
    Console.WriteLine("4 — Выход из программы");
    Console.Write("Выберите действие: ");
    switch (Console.ReadLine()){
        case "1":
            Console.WriteLine($"Ваш текущий баланс: {balance}");
            break;
        case "2":
            Console.Write("Введите сумму для пополнения: ");
            if (int.TryParse(Console.ReadLine(), out int deposit) && deposit > 0){
                balance += deposit;
                Console.WriteLine($"Счёт пополнен. Новый баланс: {balance}");
            }else{
                Console.WriteLine("Ошибка: введите корректную положительную сумму.");
            }
            break;
        case "3":
            Console.Write("Введите сумму для снятия: ");
            if (int.TryParse(Console.ReadLine(), out int withdraw) && withdraw > 0){
                if (withdraw <= balance){
                    balance -= withdraw;
                    Console.WriteLine($"Выдано {withdraw}. Остаток на счёте: {balance}");}else{
                    Console.WriteLine("Недостаточно средств");
                }
            }else{
                Console.WriteLine("Ошибка: введите корректную положительную сумму.");
            }
            break;
        case "4":
            Console.WriteLine("Спасибо за использование банкомата. До свидания!");
            return;
    }
}