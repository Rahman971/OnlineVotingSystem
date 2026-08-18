using Microsoft.AspNetCore.Mvc;
using OnlineVotingSystem.Data;
using System.Linq;

namespace OnlineVotingSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }


        // =========================
        // ADMIN LOGIN
        // =========================

        // GET: Admin/Login
        public IActionResult Login()
        {
            return View();
        }


        // POST: Admin/Login
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var admin = _context.Admins.FirstOrDefault(a =>
                a.Username == username &&
                a.Password == password);

            if (admin != null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Invalid Username or Password";

            return View();
        }


        // =========================
        // ADMIN DASHBOARD
        // =========================

        // GET: Admin/Index
        public IActionResult Index()
        {
            // Total Students
            ViewBag.TotalStudents = _context.Students.Count();

            // Total Candidates
            ViewBag.TotalCandidates = _context.Candidates.Count();

            // Total Votes
            ViewBag.TotalVotes = _context.Candidates
                .Sum(c => c.VoteCount);

            // Winner
            var winner = _context.Candidates
                .OrderByDescending(c => c.VoteCount)
                .FirstOrDefault();

            ViewBag.Winner = winner;

            // Candidate Results
            var candidates = _context.Candidates
                .OrderByDescending(c => c.VoteCount)
                .ToList();

            return View(candidates);
        }
    }
}