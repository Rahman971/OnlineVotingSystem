using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystem.Data;
using OnlineVotingSystem.Models;
using System.Linq;

namespace OnlineVotingSystem.Controllers
{
    public class CandidateController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CandidateController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all candidates
        public IActionResult Index()
        {
            var candidates = _context.Candidates.ToList();
            return View(candidates);
        }

        // Add Candidate Page
        public IActionResult Create()
        {
            return View();
        }

        // Save Candidate
        [HttpPost]
        public IActionResult Create(Candidate candidate)
        {
            if (ModelState.IsValid)
            {
                _context.Candidates.Add(candidate);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(candidate);
        }

        // Edit Candidate Page
        public IActionResult Edit(int id)
        {
            var candidate = _context.Candidates.FirstOrDefault(c => c.CandidateId == id);

            if (candidate == null)
            {
                return NotFound();
            }

            return View(candidate);
        }

        // Update Candidate
        [HttpPost]
        public IActionResult Edit(Candidate candidate)
        {
            if (ModelState.IsValid)
            {
                _context.Candidates.Update(candidate);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(candidate);
        }

        // Delete Candidate
        public IActionResult Delete(int id)
        {
            var candidate = _context.Candidates.FirstOrDefault(c => c.CandidateId == id);

            if (candidate != null)
            {
                _context.Candidates.Remove(candidate);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}