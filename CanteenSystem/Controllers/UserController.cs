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

namespace CanteenSystem.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepo _context;

        public UserController(IUserRepo context)
        {
            _context = context;
        }

        public IActionResult Index(int ? id, string ? name)
        {
            var users = _context.GetAll();
            if (id.HasValue)
            {
                users = _context.Filter(id);
            }
            if (!string.IsNullOrEmpty(name)) users = _context.Search(name);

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
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            _context.Add(user);
            _context.Save();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var user = _context.GetById(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        
        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (!ModelState.IsValid) return NotFound();
            _context.Update(user);
            _context.Save();

            return RedirectToAction("Index");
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
            var user =  _context.GetById(id);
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
