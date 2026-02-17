using Microsoft.AspNetCore.Mvc;

namespace ChatRoom.Controllers
{
    public class ChatController : Controller
    {
        public static Dictionary<int, String> Rooms=new Dictionary<int, String>()
        {
            { 1,"Cervezas"},
            {2,"Moda"},
            {3,"Programacion"}
        };
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Room(int room)
        {
            return View("Room", room);
        }
    }
}
