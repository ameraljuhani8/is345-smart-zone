using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IS345Store.Data;
using IS345Store.Models;

namespace IS345Store.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApplicationContext _context;

        public OrdersController(ApplicationContext context)
        {
            _context = context;
        }

        private bool IsCustomer => HttpContext.Session.GetString("Role") == "customer";
        private bool IsAdmin => HttpContext.Session.GetString("Role") == "admin";

        // ===================================================================
        //  Student 3: Purchase Report
        // ===================================================================

        // GET: Orders  -> total purchase amount of every customer
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");

            var orItems = await _context.report
                .FromSqlRaw("SELECT custname, ISNULL(SUM(total), 0) AS total FROM orders GROUP BY custname")
                .OrderBy(r => r.custname)
                .ToListAsync();

            return View(orItems);
        }

        // GET: Orders/ordersdetail?custname=ali -> orders of one customer, newest first
        public async Task<IActionResult> ordersdetail(string? custname)
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");
            if (string.IsNullOrEmpty(custname)) return NotFound();

            var orItems = await _context.orders
                .Where(o => o.custname == custname)
                .OrderByDescending(o => o.orderdate)
                .ThenByDescending(o => o.Id)
                .ToListAsync();

            ViewBag.CustName = custname;
            return View(orItems);
        }

        // ===================================================================
        //  Student 4: Customer Store & Shopping Cart
        // ===================================================================

        // The cart is a list of buyitems saved in the session as JSON
        private List<buyitems> GetCart()
        {
            var json = HttpContext.Session.GetString("cart");
            if (json == null) return new List<buyitems>();
            return JsonSerializer.Deserialize<List<buyitems>>(json)!;
        }

        private void SaveCart(List<buyitems> cart)
        {
            HttpContext.Session.SetString("cart", JsonSerializer.Serialize(cart));
        }

        // GET: Orders/CatalogueBuy
        public async Task<IActionResult> CatalogueBuy()
        {
            if (!IsCustomer) return RedirectToAction("login", "usersaccounts");
            return View(await _context.items.ToListAsync());
        }

        // GET: Orders/ItemBuyDetail/5
        public async Task<IActionResult> ItemBuyDetail(int id)
        {
            if (!IsCustomer) return RedirectToAction("login", "usersaccounts");
            var item = await _context.items.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Orders/cartadd
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> cartadd(int id, int quant)
        {
            if (!IsCustomer) return RedirectToAction("login", "usersaccounts");
            var item = await _context.items.FindAsync(id);
            if (item == null) return NotFound();

            var cart = GetCart();
            var line = cart.FirstOrDefault(c => c.Name == item.name);
            int inCart = line == null ? 0 : line.quant;

            if (quant < 1 || quant + inCart > (item.quantity ?? 0))
            {
                ViewData["Message"] = "Sorry, the quantity in store is not enough";
                return View("ItemBuyDetail", item);
            }

            if (line == null)
                cart.Add(new buyitems { Name = item.name, Price = item.price ?? 0, quant = quant });
            else
                line.quant += quant;

            SaveCart(cart);
            return RedirectToAction("CartBuy");
        }

        // GET: Orders/CartBuy
        public IActionResult CartBuy()
        {
            if (!IsCustomer) return RedirectToAction("login", "usersaccounts");
            return View(GetCart());
        }

        // POST: Orders/Buy
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Buy()
        {
            if (!IsCustomer) return RedirectToAction("login", "usersaccounts");
            var cart = GetCart();
            if (cart.Count == 0) return RedirectToAction("CartBuy");

            // check the store again, then take the quantity out of it
            foreach (var c in cart)
            {
                var item = await _context.items.FirstOrDefaultAsync(i => i.name == c.Name);
                if (item == null || (item.quantity ?? 0) < c.quant)
                {
                    TempData["Message"] = "Sorry, the quantity of " + c.Name + " is not enough";
                    return RedirectToAction("CartBuy");
                }
                item.quantity -= c.quant;
            }

            var order = new orders
            {
                custname = HttpContext.Session.GetString("username"),
                orderdate = DateTime.Now,
                total = (int)cart.Sum(c => c.Price * c.quant)
            };
            _context.orders.Add(order);
            await _context.SaveChangesAsync();   // order.Id is filled here

            foreach (var c in cart)
            {
                _context.orderline.Add(new orderline
                {
                    itemname = c.Name,
                    itemquant = c.quant,
                    itemprice = c.Price,
                    orderid = order.Id
                });
            }
            await _context.SaveChangesAsync();

            HttpContext.Session.Remove("cart");
            return RedirectToAction("MyOrder");
        }

        // GET: Orders/MyOrder
        public async Task<IActionResult> MyOrder()
        {
            if (!IsCustomer) return RedirectToAction("login", "usersaccounts");
            string? myname = HttpContext.Session.GetString("username");
            var orItems = await _context.orders
                .Where(o => o.custname == myname)
                .OrderByDescending(o => o.Id)
                .ToListAsync();
            return View(orItems);
        }

        // GET: Orders/Orderline?orderid=5
        public async Task<IActionResult> Orderline(int orderid)
        {
            string? role = HttpContext.Session.GetString("Role");
            if (role == null) return RedirectToAction("login", "usersaccounts");

            // the admin report can open any order, a customer only his own orders
            if (role == "customer")
            {
                string? myname = HttpContext.Session.GetString("username");
                var order = await _context.orders.FirstOrDefaultAsync(o => o.Id == orderid && o.custname == myname);
                if (order == null) return NotFound();
            }

            return View(await _context.orderline.Where(l => l.orderid == orderid).ToListAsync());
        }
    }
}
