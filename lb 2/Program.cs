using System;
using System.Collections.Generic;

namespace lb_2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Пример: построение таблицы для выражения (A AND B) OR NOT A
            string expression = "(A && B) || !A";
            BuildTruthTable(expression, 2); // 2 переменные
        }

        /// <summary>
        /// Строит таблицу истинности для логического выражения
        /// </summary>
        /// <param name="expression">Логическое выражение в виде строки</param>
        /// <param name="variableCount">Количество переменных (A, B, C, ...)</param>
        static void BuildTruthTable(string expression, int variableCount)
        {
            Console.WriteLine($"Таблица истинности для выражения: {expression}\n");

            // Заголовок таблицы
            for (int i = 0; i < variableCount; i++)
            {
                Console.Write($"{(char)('A' + i)}\t");
            }
            Console.WriteLine("Result");
            Console.WriteLine(new string('-', 30));

            // Генерация всех возможных комбинаций значений
            int totalCombinations = (int)Math.Pow(2, variableCount);

            for (int i = 0; i < totalCombinations; i++)
            {
                // Создаем словарь значений переменных
                Dictionary<char, bool> variables = new Dictionary<char, bool>();

                // Устанавливаем значения переменных на основе битов числа i
                for (int j = 0; j < variableCount; j++)
                {
                    bool value = ((i >> (variableCount - j - 1)) & 1) == 1;
                    variables[(char)('A' + j)] = value;
                    Console.Write($"{value}\t");
                }

                // Вычисляем значение выражения
                bool result = EvaluateExpression(expression, variables);
                Console.WriteLine($"{result}");
            }
        }

        /// <summary>
        /// Вычисляет значение логического выражения
        /// </summary>
        static bool EvaluateExpression(string expression, Dictionary<char, bool> variables)
        {
            // Заменяем символы переменных на их значения
            string processedExpr = expression;
            foreach (var kvp in variables)
            {
                processedExpr = processedExpr.Replace(kvp.Key.ToString(), kvp.Value.ToString());
            }

            // Заменяем логические операторы на C# операторы
            processedExpr = processedExpr
                .Replace("&&", "&")
                .Replace("||", "|")
                .Replace("!", "!");

            try
            {
                // Используем DataTable для вычисления выражения
                var table = new System.Data.DataTable();
                table.Columns.Add("result", typeof(bool));
                table.Columns["result"].Expression = processedExpr;

                var row = table.NewRow();
                table.Rows.Add(row);

                return (bool)row["result"];
            }
            catch
            {
                Console.WriteLine($"Ошибка при вычислении выражения: {expression}");
                return false;
            }
        }
    }
}