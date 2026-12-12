namespace OmniAgent.Orchestrator.HttpClients
{
    public class DomainClientFactory: IDomainClientFactory
    {
        private readonly IHttpClientFactory _factory;

        public DomainClientFactory(IHttpClientFactory factory)
        {
            _factory = factory;
        }

        public HttpClient CreateClient(string domain) =>
            domain switch
            {
                "RH" => _factory.CreateClient("RH"),
                //"Finance" => _factory.CreateClient("Finance"),
                //"IT" => _factory.CreateClient("IT"),
                _ => _factory.CreateClient("RH")
            };
    }
}
