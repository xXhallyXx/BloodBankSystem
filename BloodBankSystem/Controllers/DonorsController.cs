using BloodBankSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BloodBankSystem.Controllers
{
    public class DonorsController : Controller
    {
        BloodBankDbContext db;
        public DonorsController(BloodBankDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            var data = db.Donors.ToList();
            return View(data);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Donor d)
        {
            if (ModelState.IsValid)
            {
                db.Donors.Add(d);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(d);
        }

        public IActionResult Edit(int id)
        {
            var data = db.Donors.Find(id);
            return View(data);
        }
        [HttpPost]
        public IActionResult Edit(Donor d)
        {
            if (ModelState.IsValid)
            {
                db.Donors.Update(d);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
 return View(d);
        }
        public IActionResult Delete(int id)
        {
            var data = db.Donors.Find(id);

            if (data != null)
            { db.Donors.Remove(data);
                db.SaveChanges();
            }
return RedirectToAction("Index");
        }

        public IActionResult BloodGroup(string bloodGroup)
        {
            var data = db.Donors .Where(d => d.BloodGroup == bloodGroup).ToList();
            return View(data);
        }public IActionResult SortByDonationDate()
        {
            var data = db.Donors.OrderByDescending(d => d.LastDonationDate).ToList();

            return View(data);
        }

        public IActionResult DonationCount()
        {
            var data = db.Donors
                .Include(d => d.Donations)
                .ToList();

            return View(data);
        }
        public IActionResult TotalVolume()
        {
            var data = db.Donations.Sum(d => d.VolumeMl);
            ViewBag.TotalVolume = data;
            return View();
        }
    }
}