using System;
using System.Collections.Generic;
using System.Text;

namespace Task2
{
    internal static class TimeDisplayer
    {
        //
        public static async Task DisplayCurrentTimeAsync()
        {
            await Task.Run(() =>
            {
                Console.WriteLine($"Текущее время из DisplayCurrentTimeAsync: {DateTime.Now}");
            });
        }
        public static async Task<DateTime> GetCurrentTimeAsync()
        {
            return await Task.Run(() =>
            {
                return DateTime.Now;
            });
        }
    }
}
