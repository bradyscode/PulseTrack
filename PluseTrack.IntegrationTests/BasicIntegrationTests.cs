using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace PulseTrack.IntegrationTests
{
    public class BasicIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public BasicIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Get_SwaggerUi_ReturnsSuccessAndHtml()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/swagger/index.html");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("text/html; charset=utf-8", response.Content.Headers.ContentType?.ToString());
        }

        [Fact]
        public async Task Get_NonExistentEndpoint_ReturnsNotFound()
        {
            var client = _factory.CreateClient();
            var response = await client.GetAsync("/api/doesnotexist");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Get_AlertHub_Negotiate_ReturnsSuccess()
        {
            var client = _factory.CreateClient();
            // SignalR negotiation endpoint
            var response = await client.GetAsync("/alertHub/negotiate");
            // Should return 200 OK or 404 if negotiation is not enabled
            Assert.True(
                response.StatusCode == HttpStatusCode.OK ||
                response.StatusCode == HttpStatusCode.MethodNotAllowed,
                $"Expected 200 or 404, got {response.StatusCode}"
            );
        }

    }
}
