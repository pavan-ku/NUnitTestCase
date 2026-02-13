namespace ApplicationTests.MockServices
{
    public class MockAcknowledgementServices : Base_Mock_Services
    {
        public Mock<IRepository<AcknowledgeDocuments>>? _repository;
        public Mock<ILogger<AcknowledgeDocumentsService>>? _logger;
        public Mock<ITenantService>? _tenantService;
        private const string ExitStr = "Document already exists";
        private const string DoesNotExistStr = "Document does not exist";
        
        private int pageSize = 10;
        private int pageNumber = 1;
        public new void InitServices()
        {
            base.InitServices();
            _tenantService = new Mock<ITenantService>();
            _repository = new Mock<IRepository<AcknowledgeDocuments>>();
            _logger = new Mock<ILogger<AcknowledgeDocumentsService>>();

            _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(0));
            _repositoryFactory?.Setup(x => x.GetRepository<AcknowledgeDocuments>()).Returns(_repository.Object);

        }
    }
}
