using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestuarantApp.Models;
using System.Net.Sockets;

namespace RestuarantApp.Controllers
{
    public class SoccerTeamsController : Controller
    {
        // GET: SoccerTeamsControllerController
        public ActionResult Index()
        {
            var soccerTeams = SoccerTeam.soccerTeams.ToList();
            return View(soccerTeams);
        }

        // GET: SoccerTeamsControllerController/Details/5
        public ActionResult Details(int id)
        {
            var soccerTeam = SoccerTeam.soccerTeams.SingleOrDefault(x => x.Id == id);
            return View(soccerTeam);
        }

        // GET: SoccerTeamsControllerController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SoccerTeamsControllerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SoccerTeam soccerTeam)
        {
            try
            {
                soccerTeam.Id = SoccerTeam.soccerTeams.Count + 1;
                SoccerTeam.soccerTeams.Add(soccerTeam);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: SoccerTeamsControllerController/Edit/5
        public ActionResult Edit(int id)
        {
            var soccerTeam = SoccerTeam.soccerTeams.SingleOrDefault(x => x.Id == id);
            return View(soccerTeam);
        }

        // POST: SoccerTeamsControllerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, SoccerTeam soccerTeam)
        {
            try
            {
                var team = SoccerTeam.soccerTeams.SingleOrDefault(x => x.Id == id);
                team.Name = soccerTeam.Name;
                team.StadiumName = soccerTeam.StadiumName;
                team.City = soccerTeam.City;
                team.Country = soccerTeam.Country;
                team.League = soccerTeam.League;
                team.FoundedYear = soccerTeam.FoundedYear;
                team.HeadCoach = soccerTeam.HeadCoach;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: SoccerTeamsControllerController/Delete/5
        public ActionResult Delete(int id)
        {
            var soccerTeam = SoccerTeam.soccerTeams.SingleOrDefault(x => x.Id == id);
            return View(soccerTeam);
        }

        // POST: SoccerTeamsControllerController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, SoccerTeam soccerTeam)
        {
            try
            {
                var team = SoccerTeam.soccerTeams.SingleOrDefault(x => x.Id == id);
                SoccerTeam.soccerTeams.Remove(team);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
