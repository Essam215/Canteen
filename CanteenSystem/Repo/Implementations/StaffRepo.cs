using CanteenSystem.Context;
using CanteenSystem.Models;
using CanteenSystem.Repo.Interfaces;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization.Metadata;

namespace CanteenSystem.Repo.Implementations
{
    public class StaffRepo : IGenericRepo<Staff>
    {
        private readonly MyDbContext _context;
        public StaffRepo(MyDbContext context) { _context = context; }

        public void Add(Staff item)
        {
            _context.Staffs.Add(item);
        }

        public void Delete(Staff item)
        {
            _context.Staffs.Remove(item);
        }

        public List<Staff> GetAll()
        {
            return _context.Staffs.Include(s => s.User).ToList();
        }

        public Staff GetById(int id)
        {
            return _context.Staffs.Include(s => s.User).Where(s => s.StaffId == id).FirstOrDefault();
            //return _context.Staffs.Where(s => s.StaffId == id).FirstOrDefault();
            //return _context.Staffs.FirstOrDefault(s => s.StaffId == id);
        }

        public void Save()
        {
            _context.SaveChanges();        
        }

        public void Update(Staff item)
        {
            _context.Staffs.Update(item);   
        }
    }
}
