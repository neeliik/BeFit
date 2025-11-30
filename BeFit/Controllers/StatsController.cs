using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BeFit.Data;
using BeFit.Models;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var fourWeeksAgo = DateTime.Now.AddDays(-28);

            var stats = await _context.PerformedExercises
                .Include(pe => pe.ExerciseType)
                .Include(pe => pe.TrainingSession)
                .Where(pe => pe.TrainingSession.UserId == userId &&
                             pe.TrainingSession.StartTime >= fourWeeksAgo)
                .GroupBy(pe => pe.ExerciseType.Name)
                .Select(g => new ExerciseStatsViewModel
                {
                    ExerciseName = g.Key,
                    TimesPerformed = g.Count(),
                    TotalReps = g.Sum(x => x.Sets * x.Reps),
                    AverageWeight = g.Average(x => x.Weight),
                    MaxWeight = g.Max(x => x.Weight)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}