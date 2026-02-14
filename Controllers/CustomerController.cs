using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TP1_2_3_4.Models;
using TP1_2_3_4.Services;

namespace TP1_2_3_4.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: Customer/Index
        public async Task<IActionResult> Index()
        {
            var customers = await _customerService.GetAllCustomersAsync();
            return View(customers);
        }

        // GET: Customer/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // GET: Customer/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.MembershipTypes = new SelectList(
                await _customerService.GetAllMembershipTypesAsync(), 
                "Id", 
                "Name"
            );
            return View();
        }

        // POST: Customer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                await _customerService.AddCustomerAsync(customer);
                TempData["SuccessMessage"] = "Client créé avec succès!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MembershipTypes = new SelectList(
                await _customerService.GetAllMembershipTypesAsync(), 
                "Id", 
                "Name",
                customer.MembershipTypeId
            );
            return View(customer);
        }

        // GET: Customer/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            
            if (customer == null)
            {
                return NotFound();
            }

            ViewBag.MembershipTypes = new SelectList(
                await _customerService.GetAllMembershipTypesAsync(), 
                "Id", 
                "Name",
                customer.MembershipTypeId
            );
            return View(customer);
        }

        // POST: Customer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {
            if (id != customer.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                await _customerService.UpdateCustomerAsync(customer);
                TempData["SuccessMessage"] = "Client modifié avec succès!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MembershipTypes = new SelectList(
                await _customerService.GetAllMembershipTypesAsync(), 
                "Id", 
                "Name",
                customer.MembershipTypeId
            );
            return View(customer);
        }

        // GET: Customer/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Customer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _customerService.DeleteCustomerAsync(id);
            TempData["SuccessMessage"] = "Client supprimé avec succès!";
            return RedirectToAction(nameof(Index));
        }

        // TP4 - LINQ Query 4: Clients abonnés newsletter avec remise > 10%
        public async Task<IActionResult> Newsletter()
        {
            var customers = await _customerService.GetSubscribedCustomersWithDiscountAsync();
            ViewBag.Title = "Clients Newsletter avec Remise > 10%";
            return View("Index", customers);
        }
    }
}
