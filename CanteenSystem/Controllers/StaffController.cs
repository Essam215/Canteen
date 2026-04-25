using CanteenSystem.Context;
using CanteenSystem.Models;
using CanteenSystem.Repo.Interfaces;
using CanteenSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CanteenSystem.Controllers
{
    public class StaffController : Controller
    {
        private readonly IGenericRepo<Staff> _context;
        private readonly IGenericRepo<User> _userrRepo;

        public StaffController(IGenericRepo<Staff> context, IGenericRepo<User> userrRepo)
        {
            _context = context;
            _userrRepo = userrRepo;
        }

        public IActionResult Index()
        {
            var users = _context.GetAll();
            return View(users);
        }

        public IActionResult Details(int id)
        {
            var user = _context.GetById(id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        public IActionResult Create()
        {
            var vm = new StaffVM()
            {
                users = _userrRepo.GetAll().Where(s => s.Role == "Admin").ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(StaffVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var user = new Staff()
            {
                StaffId = vm.Id,
                Name = vm.Name,
                Phone = vm.Phone,
                JobTitle = vm.JobTitle,
                CreatedByUserId = vm.CreatedByUserId,
                Status = vm.Status
            };
            _context.Add(user);
            _context.Save();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var staff = _context.GetById(id);
            if (staff == null)
            {
                return NotFound();
            }

            var vm = new StaffVM()
            {
                Id = staff.StaffId,
                Name = staff.Name,
                Phone = staff.Phone,
                JobTitle = staff.JobTitle,
                Status = staff.Status,
                CreatedByUserId = staff.CreatedByUserId,
                users = _userrRepo.GetAll().Where(s => s.Role == "Admin").ToList()
            };
            return View(vm);
        }


        [HttpPost]
        public IActionResult Edit(StaffVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var staff = new Staff()
            {
                StaffId = vm.Id,
                Name = vm.Name,
                Phone = vm.Phone,
                JobTitle = vm.JobTitle,
                CreatedByUserId = vm.CreatedByUserId,
                Status = vm.Status
            };
            _context.Update(staff);
            _context.Save();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var user = _context.GetById(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: User/Delete/5
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = _context.GetById(id);
            if (user == null)
            {
                return NotFound();
            }
            _context.Delete(user);
            _context.Save();
            return RedirectToAction(nameof(Index));
        }
    }
}
