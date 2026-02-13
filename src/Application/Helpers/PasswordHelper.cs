using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Naava.Core.Entities;
using Naava.Infrastructure.Helpers;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

public static class PasswordHasher
{
    public static string HashPassword(string password)
    {
        using (var sha512 = SHA512.Create())
        {
            byte[] hashedBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    public static bool VerifyPassword(string password, string hashedPassword)
    {
        string hashedInput = HashPassword(password);
        return hashedInput.Equals(hashedPassword);
    }
}

public class JWTHelper
{
    private readonly IConfiguration _configuration;
    private readonly IRepositoryFactory _repositoryFactory;
    public JWTHelper(IConfiguration configuration, IRepositoryFactory repositoryFactory)
    {
        _configuration = configuration;
        _repositoryFactory = repositoryFactory;
    }
    public string GenerateTokenString(User user, Tenant tenant)
    {
        var options = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.Preserve,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
        var serializedTenant = JsonSerializer.Serialize(tenant, options).ToString();
        var mongoConnectionString = new ShardingConnectionStringHelper(_configuration).SetMongoDatabaseInConnectionString(tenant);
        List<string> roles = new List<string>();
        if (user.UserRoles != null)
            foreach (var item in user.UserRoles)
            {
                var role = item.Role;
                roles.Add(item.Role.Name);
            }
        var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email,user.Email),
            new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
            new Claim("userId",user.Id.ToString()),
                new Claim("roles", string.Join(",",roles)),
                new Claim("connectionString", string.Join(",",tenant.ConnectionString)),
                new Claim("mongoConnectionString", string.Join(",",mongoConnectionString)),
                new Claim("database", string.Join(",",tenant.Database)),
                new Claim("tenantId", string.Join(",",tenant.TenantId)),
            };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("JwtData:SigningKey").Value));

        var signingCred = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512Signature);

        var securityToken = new JwtSecurityToken(
        claims: claims,
            expires: DateTime.UtcNow.AddMinutes(60),
            issuer: _configuration.GetSection("JwtData:Issuer").Value,
            audience: _configuration.GetSection("JwtData:Audience").Value,
            signingCredentials: signingCred);

        string tokenString = new JwtSecurityTokenHandler().WriteToken(securityToken);
        return tokenString;
    }

    public List<Claim> GetClaimsFromToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = (JwtSecurityToken)tokenHandler.ReadToken(token);
        var claimValue = securityToken.Claims.ToList();
        return claimValue;
    }

    public async Task<IHttpContextAccessor> GetHttpContextAccessor(IHttpContextAccessor httpContextAccessor, Guid userId, Guid? tenantId)
    {
        Expression<Func<UserTenant, bool>> expression = v => v.IsDeleted != true;
        BaseSpecification<UserTenant> specification = new BaseSpecification<UserTenant>(expression);

        var userTenant = _repositoryFactory.GetRepository<UserTenant>().Find(specification).Where(x => x.UserId == userId).FirstOrDefault();
        Tenant tenant = new Tenant();
        Expression<Func<User, bool>> userExpression = v => v.IsDeleted != true;
        BaseSpecification<User> userSpecification = new BaseSpecification<User>(userExpression);
        User user = _repositoryFactory.GetRepository<User>().Find(userSpecification).Where(x => x.Id == userId).FirstOrDefault();
        Expression<Func<Tenant, bool>> tenantExpression = v => v.IsDeleted != true;
        BaseSpecification<Tenant> tenantSpecification = new BaseSpecification<Tenant>(tenantExpression);
        if (userTenant != null)
        {
            tenant = _repositoryFactory.GetRepository<Tenant>().Find(tenantSpecification).Where(x => x.TenantId == userTenant.TenantId).FirstOrDefault();
        }
        else
        {
            tenant = _repositoryFactory.GetRepository<Tenant>().Find(tenantSpecification).Where(x => x.TenantId == tenantId).FirstOrDefault();
        }

        #region Resetting Claims
        var claimsList = httpContextAccessor.HttpContext?.User.Identities?.FirstOrDefault().Claims.ToList();
        foreach (var item in claimsList)
        {
            httpContextAccessor.HttpContext?.User?.Identities?.FirstOrDefault().RemoveClaim(item);
        }
        #endregion
        httpContextAccessor.HttpContext.User.Identities.FirstOrDefault().AddClaims(GetClaimsFromToken(GenerateTokenString(user, tenant)));
        return httpContextAccessor;
    }

}
