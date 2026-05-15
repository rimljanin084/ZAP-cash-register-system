using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAP
{
    internal class CartService
    {
        public static List<CartItem> Items { get; set; } = new List<CartItem>();

        public static void Add(CartItem item)
        {
            var existing = Items.FirstOrDefault(i =>
                i.ConsoleId == item.ConsoleId &&
                i.MenuItemId == item.MenuItemId);

            if (existing != null)
            {
                if (item.ConsoleId != null)
                    existing.Hours++;
                else
                    existing.Count++;
            }
            else
            {
                Items.Add(item);
            }
        }

        public static void Remove(CartItem item)
        {
            Items.Remove(item);
        }

        public static decimal GetTotal()
        {
            return Items.Sum(i => i.Total);
        }
    }
}
