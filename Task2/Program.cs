namespace Task2
{
    /*
Задание 2.1  Напишите асинхронный метод для отображения текущего времени и даты.(async await) Метод не должен блокировать основной поток  Task

Задание 2.2  Напишите асинхронный метод для возврата текущего времени и даты.(async await) Метод не должен блокировать основной поток  Task<>
*/
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await TimeDisplayer.DisplayCurrentTimeAsync();
            DateTime currentTime = await TimeDisplayer.GetCurrentTimeAsync();
            Console.WriteLine($"Текущее время из GetCurrentTimeAsync: {currentTime}");
            Console.ReadKey();

        }
    }
}
