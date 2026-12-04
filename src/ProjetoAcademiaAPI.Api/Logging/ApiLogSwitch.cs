using ProjetoAcademiaAPI.Application.Interfaces;

namespace ProjetoAcademiaAPI.Api.Logging
{
    /// <summary>
    /// Liga e desliga o log detalhado de requisições, com o estado guardado em memória.
    /// </summary>
    /// <remarks>
    /// Registrado como singleton: o estado vale para a instância inteira da API e volta a
    /// desligado ao reiniciar. O campo é <c>volatile</c> porque é lido pelo middleware em várias
    /// threads ao mesmo tempo e alterado pelo endpoint de configurações; sem isso, uma thread
    /// poderia continuar lendo um valor antigo em cache.
    /// </remarks>
    public sealed class ApiLogSwitch : IApiLogSwitch
    {
        private volatile bool _enabled;

        public bool IsEnabled => _enabled;

        public void Set(bool enabled) => _enabled = enabled;
    }
}
