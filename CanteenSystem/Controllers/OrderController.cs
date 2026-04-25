using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CanteenSystem.Context;
using CanteenSystem.Models;
using CanteenSystem.Repo.Interfaces;
using CanteenSystem.ViewModels;

namespace CanteenSystem.Controllers
{
    public class OrderController : Controller
    {
        private readonly IGenericRepo<Order> _context;
        private readonly IGenericRepo<Staff> _staffRepo;
        private readonly IGenericRepo<FoodItem> _foodItemRepo;
        private readonly IGenericRepo<User> _userRepo;

        public OrderController(IGenericRepo<Order> context, IGenericRepo<Staff> staffRepo, IGenericRepo<FoodItem> foodItemRepo
            ,IGenericRepo<User> userRepo)
        {
            _context = context;
            _staffRepo = staffRepo;
            _userRepo = userRepo;
            _foodItemRepo = foodItemRepo;
        }

        public IActionResult Index()
        {
            var order = _context.GetAll();
            return View(order);
        }

        public IActionResult Details(int id)
        {
            var order = _context.GetById(id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }
        public IActionResult Create()
        {
            var vm = new OrderVM()
            {
                Users = _userRepo.GetAll().Where(s => s.Role == "Customer").ToList(),
                FoodItems = _foodItemRepo.GetAll(),
                Staffs = _staffRepo.GetAll().Where(s => s.Status == "Available").ToList(),
            };
            return View(vm);
        }

        [HttpPost]

        public IActionResult Create(OrderVM vm)
        {
            var order = new Order()
            {
                OrderId = vm.Id,
                OrderDateTime = vm.OrderDate,
                TotalPrice = vm.TotalPrice,
                FoodItemId = vm.FoodItemId,
                StaffId = vm.StaffId,
                UserId = vm.UserId
            };
            _context.Add(order);
            _context.Save();
            return RedirectToAction("Index");
        }
    
        public IActionResult Edit(int id)
        {
            var order = _context.GetById(id);

            var vm = new OrderVM()
            {
                Id = order.OrderId,
                OrderDate = order.OrderDateTime,
                TotalPrice = order.TotalPrice,
                FoodItemId = order.FoodItemId,
                StaffId = order.StaffId,
                UserId = order.UserId,
                FoodItems = _foodItemRepo.GetAll(),
                Staffs = _staffRepo.GetAll().Where(s => s.Status == "Available").ToList(),
                Users = _userRepo.GetAll().Where(s => s.Role == "Customer").ToList()
            };
            return View(vm);
        }

      
        [HttpPost]
        public IActionResult Edit(OrderVM vm)
        {
            var order = new Order()
            {
                OrderId = vm.Id,
                OrderDateTime = vm.OrderDate,
                TotalPrice = vm.TotalPrice,
                FoodItemId = vm.FoodItemId,
                StaffId = vm.StaffId,
                UserId = vm.UserId
            };
            _context.Update(order);
            _context.Save();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var order = _context.GetById(id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var order = _context.GetById(id);
            if (order == null)
            {
                return NotFound();
            }
            _context.Delete(order);
            _context.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}