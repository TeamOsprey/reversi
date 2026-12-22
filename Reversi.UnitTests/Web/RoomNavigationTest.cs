using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using Reversi.WebApp;

namespace Reversi.UnitTests.Web
{
    [TestFixture]
    public class RoomNavigationTest
    {
        private const string PlayerCookie = "ReversiPlayerCookie";

        private WebApplicationFactory<Startup> _factory;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            _factory = new WebApplicationFactory<Startup>();
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            _factory.Dispose();
        }

        private HttpClient CreateClient() =>
            _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false,
                HandleCookies = false,
                BaseAddress = new Uri("https://localhost")
            });

        [Test]
        public async Task HomeOffersSingleSameTabGoToRoomLink()
        {
            var html = await CreateClient().GetStringAsync("/");

            var controls = Regex.Matches(html, @"<(\w+)([^>]*)>\s*Go to Room[^<]*</\1>");

            Assert.AreEqual(1, controls.Count, "Expected exactly one Go to Room control");
            var control = controls[0];
            Assert.AreEqual("a", control.Groups[1].Value);
            StringAssert.Contains("href=\"/room\"", control.Groups[2].Value);
            StringAssert.DoesNotContain("target=", control.Groups[2].Value);
        }

        [Test]
        public async Task DirectRoomRequestWithoutCookieServesRoomPage()
        {
            var response = await CreateClient().GetAsync("/room");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            StringAssert.Contains("<title>Room - Reversi.Web</title>", await response.Content.ReadAsStringAsync());
        }

        [Test]
        public async Task DirectRoomRequestWithoutCookieIssuesPlayerCookie()
        {
            var response = await CreateClient().GetAsync("/room");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.IsTrue(SetsPlayerCookie(response), "Expected a player cookie to be issued");
        }

        [Test]
        public async Task RoomRequestWithCookieKeepsExistingPlayerCookie()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "/room");
            request.Headers.Add("Cookie", $"{PlayerCookie}=existing_player");

            var response = await CreateClient().SendAsync(request);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.IsFalse(SetsPlayerCookie(response), "Existing player cookie must not be replaced");
        }

        private static bool SetsPlayerCookie(HttpResponseMessage response) =>
            response.Headers.TryGetValues("Set-Cookie", out var cookies)
            && cookies.Any(c => c.StartsWith(PlayerCookie + "="));
    }
}
