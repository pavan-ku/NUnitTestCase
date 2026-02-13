using Microsoft.AspNetCore.Http;
using Moq;
using Naava.Infrastructure.Repository.Interfaces;
using System.Security.Claims;

namespace BaseMockServices
{
    public class Base_Mock_Services
    {
        protected Mock<IRepositoryFactory> _repositoryFactory;
        protected Mock<IHttpContextAccessor>? _httpContextAccessor;
        protected int SuccessStatusCode = 200;
        protected Guid guid = new Guid();
        protected void InitServices()
        {
            _repositoryFactory = new Mock<IRepositoryFactory>();
            _httpContextAccessor = new Mock<IHttpContextAccessor>();
            List<Claim> claim = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, "test") };
            var claimsPrincipal = new ClaimsPrincipal(new List<ClaimsIdentity>() { new ClaimsIdentity(claim) });
            _httpContextAccessor?.SetupGet(x => x.HttpContext).Returns(It.IsAny<HttpContext>());
            _httpContextAccessor?.SetupGet(x => x.HttpContext.User).Returns(claimsPrincipal);
        }
    }

}