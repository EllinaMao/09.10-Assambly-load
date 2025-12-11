using System;
using System.Threading;
using System.Threading.Tasks;
namespace Task1
{

    internal class Program
    {
        /*     Задание 1 Создайте приложение, использующее TPL. Приложение должно отображать текущее время и дату. Запустите задачу три способами: 
■ Через метод Start класса Task; 
■ Через метод Task.Factory.StartNew; 
■ Через метод Task.Run 

 На лямбда выражении*/
        static void Main(string[] args)
        {
            Action showTime = () =>
            {
                Console.WriteLine($"Время: {DateTime.Now:T}, Поток: {Thread.CurrentThread.ManagedThreadId}");
            };

            // Запуск задачи через метод Start класса Task
            Task task1 = new Task(showTime);
            task1.Start();

            //2 Запуск задачи через метод Task.Factory.StartNew
            Task task2 = Task.Factory.StartNew(showTime);

            //3 Запуск задачи через метод Task.Run
            Task task3 = Task.Run(showTime);

            Task.WaitAll(task1, task2, task3);
            Console.ReadKey();
        }
    }
}
