using System.Reflection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ProjetoAcademiaAPI.Infra.Identity;

namespace ProjetoAcademiaAPI.IntegrationTest.Infrastructure
{
    [Collection(ApiCollection.Name)]
    public sealed class IdentityErrorDescriberTests(ApiFixture fixture)
    {
        [Fact]
        public void UserManager_ShouldUseTheTranslatedDescriber()
        {
            using var scope = fixture.Factory.Services.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser<Guid>>>();

            Assert.IsType<AppUserManager>(users);
            Assert.IsType<AppIdentityErrorDescriber>(users.ErrorDescriber);
        }

        /// <summary>Por reflexão: um erro novo em outra versão do Identity faz o teste acusar a falta.</summary>
        [Fact]
        public void EveryError_ShouldKeepCodeAndTranslateDescription()
        {
            var methods = typeof(IdentityErrorDescriber).GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.ReturnType == typeof(IdentityError)).ToArray();

            Assert.NotEmpty(methods);
            Assert.All(methods, method =>
            {
                object[] args = [.. method.GetParameters().Select(p => p.ParameterType == typeof(int) ? (object)8 : "valor")];
                var original = (IdentityError)method.Invoke(new IdentityErrorDescriber(), args)!;
                var translated = (IdentityError)method.Invoke(new AppIdentityErrorDescriber(), args)!;

                Assert.Equal(original.Code, translated.Code);
                Assert.NotEqual(original.Description, translated.Description);
            });
        }
    }
}
