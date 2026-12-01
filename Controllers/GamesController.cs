using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoGameStore.Data;

namespace VideoGameStore.Controllers
{
    public class GamesController : Controller
    {
        private GameContext? context { get; set; }

        public GamesController(GameContext ctx)
        {
            context = ctx;
        }

        // // Displays all games
        public IActionResult Index()
        {
            var games = context?.Games.Include(m => m.Title)
               .OrderBy(m => m.Title).ToList();
            return View(games);
        }

        // Displays PlayStation games
        public IActionResult PlayStation()
        {
            return View();
        }

        //Display Xbox games
        public IActionResult Xbox()
        {
            return View();
        }


        //Displays Nintendo games
        public IActionResult Nintendo()
        {
            return View();
        }

    }

}