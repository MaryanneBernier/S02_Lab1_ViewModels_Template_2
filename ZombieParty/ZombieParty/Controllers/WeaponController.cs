using Microsoft.AspNetCore.Mvc;
using ZombieParty.Models;

namespace ZombieParty.Controllers
{
    public class WeaponController : Controller
    {
        private readonly BaseDonnees _baseDonnees;

        public WeaponController(BaseDonnees baseDonnees)
        {
            _baseDonnees = baseDonnees;
        }

        public IActionResult Index()
        {
            return View(_baseDonnees.Weapons);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Weapon weapon)
        {
            if (ModelState.IsValid)
            {
                _baseDonnees.Weapons.Add(weapon);
                return RedirectToAction("Index");
            }

            return View(weapon);
        }

    }
}
