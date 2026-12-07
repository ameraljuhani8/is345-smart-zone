using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using IS345Store.Data;
using IS345Store.Models;

namespace IS345Store.Controllers
{
    public class usersaccountsController : Controller
    {
        private readonly ApplicationContext _context;
        private readonly IConfiguration _config;

        public usersaccountsController(ApplicationContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        private bool IsAdmin => HttpContext.Session.GetString("Role") == "admin";

        // Password encryption: SHA-256 then Base64 (always 44 characters, fits VARCHAR(50)).
        // Used by login, registration, Add Admin and Edit (reset password).
        private static string Hash(string text)
        {
            byte[] bytes = System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(text));
            return Convert.ToBase64String(bytes);
        }

        // ===================================================================
        //  Student 1: login / admin_home / logout
        //  (only change: the typed password is encrypted before it is compared)
        // ===================================================================

        // GET: usersaccounts/login
        public IActionResult login()
        {
            if (Request.Cookies["Name"] != null && Request.Cookies["Role"] != null)
            {
                HttpContext.Session.SetString("username", Request.Cookies["Name"]!);
                HttpContext.Session.SetString("Role", Request.Cookies["Role"]!);

                if (Request.Cookies["Role"] == "admin")
                    return RedirectToAction("admin_home", "usersaccounts");
                else
                    return RedirectToAction("customer_home", "usersaccounts");
            }
            return View();
        }

        // POST: usersaccounts/login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> login(string na, string pa, bool auto)
        {
            string hashed = Hash(pa ?? "");
            var user = await _context.usersaccounts
                .FirstOrDefaultAsync(u => u.name == na && u.pass == hashed);

            if (user != null)
            {
                HttpContext.Session.SetString("username", user.name!);
                HttpContext.Session.SetString("Role", user.role!);
                HttpContext.Session.SetString("userid", user.Id.ToString());

                if (auto)
                {
                    CookieOptions option = new CookieOptions();
                    option.Expires = DateTime.Now.AddDays(7);
                    Response.Cookies.Append("Name", user.name!, option);
                    Response.Cookies.Append("Role", user.role!, option);
                }

                if (user.role == "admin")
                    return RedirectToAction("admin_home", "usersaccounts");
                else
                    return RedirectToAction("customer_home", "usersaccounts");
            }

            ViewData["Message"] = "Wrong username or password";
            return View();
        }

        // GET: usersaccounts/admin_home
        public IActionResult admin_home()
        {
            if (HttpContext.Session.GetString("Role") != "admin")
            {
                return RedirectToAction("login", "usersaccounts");
            }

            ViewData["username"] = HttpContext.Session.GetString("username");
            return View();
        }

        // GET: usersaccounts/customer_home  (Student 4: the discount items)
        public async Task<IActionResult> customer_home()
        {
            if (HttpContext.Session.GetString("Role") != "customer")
                return RedirectToAction("login", "usersaccounts");
            return View(await _context.items.Where(i => i.discount == "Yes").ToListAsync());
        }

        // GET: usersaccounts/logout
        public IActionResult logout()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete("Name");
            Response.Cookies.Delete("Role");
            return RedirectToAction("login", "usersaccounts");
        }

        // ===================================================================
        //  Student 3: Registration, Add Admin, Users Management,
        //             Users Search, Send Email
        // ===================================================================

        // ---------- Registration (a visitor registers himself as a customer) ----------

        // GET: usersaccounts/registration
        public IActionResult registration()
        {
            return View(new customer());
        }

        // POST: usersaccounts/registration
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> registration(customer model)
        {
            if (!ModelState.IsValid) return View(model);

            string uname = model.name!.Trim();

            // the user name must not exist in the database
            if (await _context.usersaccounts.AnyAsync(u => u.name == uname))
            {
                ModelState.AddModelError("name", "This user name already exists, please choose another one");
                return View(model);
            }

            var account = new usersaccounts
            {
                name = uname,
                pass = Hash(model.pass!),   // password is encrypted
                role = "customer"
            };

            var cust = new customer
            {
                name = uname,
                email = model.email,
                job = model.job,
                married = model.married,
                gender = model.gender,
                location = model.location ?? ""
            };

            // one SaveChanges: both rows are saved together or none of them
            _context.usersaccounts.Add(account);
            _context.customer.Add(cust);
            await _context.SaveChangesAsync();

            // save customer name, id and role in the session
            HttpContext.Session.SetString("username", account.name!);
            HttpContext.Session.SetString("Role", "customer");
            HttpContext.Session.SetString("userid", account.Id.ToString());
            HttpContext.Session.SetString("customerid", cust.Id.ToString());

            return RedirectToAction("customer_home", "usersaccounts");
        }

        // ---------- Add Admin ----------

        // GET: usersaccounts/create
        [HttpGet]
        public IActionResult create()
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");
            return View(new usersaccounts());
        }

        // POST: usersaccounts/create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> create(usersaccounts model)
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");

            if (string.IsNullOrWhiteSpace(model.pass))
                ModelState.AddModelError("pass", "Password is required");
            else if (model.pass.Length < 4)
                ModelState.AddModelError("pass", "Password must be at least 4 characters");

            string uname = (model.name ?? "").Trim();

            // the user name must not exist in the database
            if (uname != "" && await _context.usersaccounts.AnyAsync(u => u.name == uname))
                ModelState.AddModelError("name", "This user name already exists");

            if (!ModelState.IsValid) return View(model);

            var admin = new usersaccounts
            {
                name = uname,
                pass = Hash(model.pass!),   // password is encrypted
                role = "admin"              // role is always admin here
            };

            _context.usersaccounts.Add(admin);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // ---------- Users Management (Index / Details / Edit / Delete) ----------

        // GET: usersaccounts
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");

            var users = await _context.usersaccounts
                .OrderBy(u => u.role)
                .ThenBy(u => u.name)
                .ToListAsync();
            return View(users);
        }

        // GET: usersaccounts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");
            if (id == null) return NotFound();

            var user = await _context.usersaccounts.FindAsync(id.Value);
            if (user == null) return NotFound();

            // customer information (only exists for customers)
            ViewBag.Customer = await _context.customer.FirstOrDefaultAsync(c => c.name == user.name);
            return View(user);
        }

        // GET: usersaccounts/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");
            if (id == null) return NotFound();

            var user = await _context.usersaccounts.FindAsync(id.Value);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: usersaccounts/Edit/5
        // The name is not editable because orders are linked to the customer by name.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string? role, string? newpass)
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");

            var user = await _context.usersaccounts.FindAsync(id);
            if (user == null) return NotFound();

            if (role != "admin" && role != "customer")
            {
                ModelState.AddModelError("role", "Choose a valid role");
            }
            else if (user.name == HttpContext.Session.GetString("username") && role != user.role)
            {
                ModelState.AddModelError("role", "You cannot change the role of the account you are logged in with");
            }

            if (!string.IsNullOrWhiteSpace(newpass) && newpass.Length < 4)
                ModelState.AddModelError("newpass", "The new password must be at least 4 characters");

            if (!ModelState.IsValid) return View(user);

            user.role = role;
            if (!string.IsNullOrWhiteSpace(newpass))
                user.pass = Hash(newpass);   // password is encrypted

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: usersaccounts/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");
            if (id == null) return NotFound();

            var user = await _context.usersaccounts.FindAsync(id.Value);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: usersaccounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");

            var user = await _context.usersaccounts.FindAsync(id);
            if (user != null)
            {
                if (user.name == HttpContext.Session.GetString("username"))
                {
                    TempData["Error"] = "You cannot delete the account you are logged in with";
                    return RedirectToAction("Index");
                }

                // remove the customer information of this user too (if any)
                var customerRows = await _context.customer
                    .Where(c => c.name == user.name)
                    .ToListAsync();
                _context.customer.RemoveRange(customerRows);

                _context.usersaccounts.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // ---------- Users Search (role list, then name list, then details) ----------

        // GET: usersaccounts/searchall
        public IActionResult searchall()
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");
            return View();
        }

        // POST: usersaccounts/searchall
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> searchall(string cat, string uname)
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");

            ViewBag.SelectedRole = cat;
            ViewBag.SelectedName = uname;

            if (string.IsNullOrEmpty(cat) || cat == "0" || string.IsNullOrEmpty(uname))
            {
                ViewBag.Message = "Please select a role and a user name";
                return View();
            }

            var user = await _context.usersaccounts
                .FirstOrDefaultAsync(u => u.role == cat && u.name == uname);

            if (user == null)
            {
                ViewBag.Message = "User not found";
                return View();
            }

            ViewBag.Found = user;
            if (user.role == "customer")
            {
                ViewBag.Customer = await _context.customer
                    .FirstOrDefaultAsync(c => c.name == user.name);
            }
            return View();
        }

        // ---------- Send Email (welcome email to a customer) ----------

        // GET: usersaccounts/email
        public IActionResult email()
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");
            return View();
        }

        // POST: usersaccounts/email
        // SMTP settings are read from the "Email" section of appsettings.json
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> email(string? to, string? message)
        {
            if (!IsAdmin) return RedirectToAction("login", "usersaccounts");

            ViewBag.To = to;
            ViewBag.Body = message;

            if (string.IsNullOrWhiteSpace(to) || string.IsNullOrWhiteSpace(message))
            {
                ViewBag.Error = "Please enter the customer email and the message";
                return View();
            }

            string host = _config["Email:Host"] ?? "";
            string smtpUser = _config["Email:User"] ?? "";
            string smtpPass = _config["Email:Password"] ?? "";
            string from = _config["Email:From"] ?? "";
            if (from == "") from = smtpUser;

            if (host == "" || smtpUser == "" || smtpPass == "")
            {
                ViewBag.Error = "Email settings are missing. Fill the Email section in appsettings.json first.";
                return View();
            }

            int port;
            if (!int.TryParse(_config["Email:Port"], out port)) port = 587;
            bool ssl = !string.Equals(_config["Email:EnableSsl"], "false", StringComparison.OrdinalIgnoreCase);

            try
            {
                using var client = new System.Net.Mail.SmtpClient(host, port);
                client.EnableSsl = ssl;
                client.Credentials = new System.Net.NetworkCredential(smtpUser, smtpPass);

                using var mail = new System.Net.Mail.MailMessage(from, to.Trim(), "Welcome to IS345 Store", message);
                await client.SendMailAsync(mail);

                ViewBag.Success = "The email was sent to " + to.Trim();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "The email could not be sent: " + ex.Message;
            }

            return View();
        }
    }
}
