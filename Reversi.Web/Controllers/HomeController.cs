using Microsoft.AspNetCore.Http;
﻿using Microsoft.AspNetCore.Mvc;
using Reversi.WebApp.Models;
using System;
using System.Diagnostics;

namespace Reversi.WebApp.Controllers
{
    public class HomeController : Controller
    {
        public const string RoomRouteName = "Room";
        private const string PlayerCookie = "ReversiPlayerCookie";

        public IActionResult Index()
        {
            return View((object)ResolvePlayerId());
        }

        [HttpGet("/room", Name = RoomRouteName)]
        public IActionResult Room()
        {
            return View((object)ResolvePlayerId());
        }

        // Returns the newly issued ID directly, since the response cookie is not readable on the same request.
        private string ResolvePlayerId()
        {
            if (Request.Cookies.TryGetValue(PlayerCookie, out var existingId))
            {
                return existingId;
            }

            var userId = CreatePlayerId();
            Response.Cookies.Append(PlayerCookie, userId, new CookieOptions { Expires = DateTimeOffset.Now.AddDays(1) });
            return userId;
        }

        private static string CreatePlayerId() =>
            DateTime.Now.TimeOfDay.ToString().Replace(':', '_').Replace(' ', '_').Replace('.', '_');
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
