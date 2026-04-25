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
    public class FoodItemController : Controller
    {
        private readonly IGenericRepo<FoodItem> _context;
        private readonly IGenericRepo<User> _userRepo;

        public FoodItemController(IGenericRepo<FoodItem> context, IGenericRepo<User> userRepo)
        {
            _context = context;
            _userRepo = userRepo;
        }

        public IActionResult Index()
        {
            return View(_context.GetAll());
        }

        public IActionResult Details(int id)
        {
           var foodItem = _context.GetById(id);
            if (foodItem == null) return NotFound();
            return View(foodItem);
        }

        public IActionResult Create()
        {
            var vm = new FoodItemVM()
            {
                users = _userRepo.GetAll().Where(s => s.Role == "Admin").ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(FoodItemVM vm)
        {
            var foodItem = new FoodItem()
            {
                FoodItemId = vm.Id,
                Name = vm.Name,
                Price = vm.Price,
                Category = vm.Category,
                CreatedByUserId = vm.CreatedByUserId,
            };
            
                _context.Add(foodItem);
                 _context.Save();
                return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {

            var foodItem = _context.GetById(id);

            var vm = new FoodItemVM()
            {
                Id = foodItem.FoodItemId,
                Name = foodItem.Name,
                Price = foodItem.Price,
                Category = foodItem.Category,
                CreatedByUserId = foodItem.CreatedByUserId,
                users = _userRepo.GetAll().Where(s => s.Role == "Admin").ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(FoodItemVM vm)
        {
            var foodItem = new FoodItem()
            {
                FoodItemId = vm.Id,
                Name = vm.Name,
                Price = vm.Price,
                Category = vm.Category,
                CreatedByUserId = vm.CreatedByUserId
            };
            _context.Update(foodItem);
            _context.Save();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var foodItem =_context.GetById(id);
            if (foodItem == null)
            {
                return NotFound();
            }

            return View(foodItem);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var foodItem =  _context.GetById(id);
            if (foodItem == null)
            {
                return NotFound();
            }
            _context.Delete(foodItem);
            _context.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}
