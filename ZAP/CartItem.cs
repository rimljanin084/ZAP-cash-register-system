using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZAP
{
    internal class CartItem
    {
        public int? ConsoleId { get; set; }
        public int? MenuItemId { get; set; }

        public string Name { get; set; }
        public decimal Price { get; set; }

        public int Hours { get; set; } = 1;
        public int Count { get; set; } = 1;

        public decimal Total =>
            ConsoleId != null ? Price * Hours : Price * Count;
        public bool IsConsole => ConsoleId > 0;
        public bool IsMenu => MenuItemId > 0;
    }
}
