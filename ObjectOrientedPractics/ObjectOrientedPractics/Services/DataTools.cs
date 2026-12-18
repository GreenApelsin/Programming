using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace ObjectOrientedPractics.Services
{
    /// <summary>
    /// Сервисный класс для фильтрации и сортировки данных.
    /// </summary>
    public static class DataTools
    {
        /// <summary>
        /// Фильтрует список товаров по заданному критерию.
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <param name="predicate">Критерий фильтрации.</param>
        /// <returns>Новый список товаров, подходящих под критерий.</returns>
        public static List<Item> Filter(List<Item> items, Func<Item, bool> predicate)
        {
            var result = new List<Item>();
            foreach (var item in items)
            {
                if (predicate(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }

        /// <summary>
        /// Критерий: стоимость товара больше 5000.
        /// </summary>
        /// <param name="item">Товар.</param>
        /// <returns>true, если стоимость больше 5000.</returns>
        public static bool IsCostMoreThan5000(Item item)
        {
            return item.Cost > 5000;
        }

        /// <summary>
        /// Критерий: товар относится к первой категории перечисления.
        /// </summary>
        /// <param name="item">Товар.</param>
        /// <returns>true, если категория совпадает с первой категорией.</returns>
        public static bool IsCategoryFirst(Item item)
        {
            // Замени Category.Clothes на первое значение твоего перечисления Category
            return item.Category == Category.Electronics;
        }

        /// <summary>
        /// Сортирует список товаров с помощью переданной функции сортировки.
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <param name="sortFunc">Функция, возвращающая новый упорядоченный список.</param>
        /// <returns>Упорядоченный список товаров.</returns>
        public static List<Item> Sort(List<Item> items, Func<List<Item>, List<Item>> sortFunc)
        {
            return sortFunc(items);
        }

        /// <summary>
        /// Сортирует товары по имени.
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <returns>Новый список, отсортированный по имени.</returns>
        public static List<Item> SortByName(List<Item> items)
        {
            var result = new List<Item>(items);
            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = i + 1; j < result.Count; j++)
                {
                    if (string.Compare(result[i].Name, result[j].Name, StringComparison.Ordinal) > 0)
                    {
                        var temp = result[i];
                        result[i] = result[j];
                        result[j] = temp;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Сортирует товары по возрастанию стоимости.
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <returns>Новый список, отсортированный по возрастанию стоимости.</returns>
        public static List<Item> SortByCostAscending(List<Item> items)
        {
            var result = new List<Item>(items);
            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = i + 1; j < result.Count; j++)
                {
                    if (result[i].Cost > result[j].Cost)
                    {
                        var temp = result[i];
                        result[i] = result[j];
                        result[j] = temp;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Сортирует товары по убыванию стоимости.
        /// </summary>
        /// <param name="items">Исходный список товаров.</param>
        /// <returns>Новый список, отсортированный по убыванию стоимости.</returns>
        public static List<Item> SortByCostDescending(List<Item> items)
        {
            var result = new List<Item>(items);
            for (int i = 0; i < result.Count - 1; i++)
            {
                for (int j = i + 1; j < result.Count; j++)
                {
                    if (result[i].Cost < result[j].Cost)
                    {
                        var temp = result[i];
                        result[i] = result[j];
                        result[j] = temp;
                    }
                }
            }
            return result;
        }
    }
}

