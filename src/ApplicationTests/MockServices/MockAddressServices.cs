namespace ApplicationTests.MockServices
{
    public class MockAddressServices : Base_Mock_Services
    {
        protected Mock<ILogger<Address>>? _logger;
        protected Mock<IRepository<Address>>? _repository;
        protected internal IAddressService _addressService;
        protected internal IUserAddressService _userAddressService;
        private const string deviceAlreadyExistsStr = "Address  already exists";
        private const string deviceDoesNotExistStr = "Address  does not exist";
        
        private int pageSize = 10;
        private int pageNumber = 0;
        protected new void InitServices()
        {
            _logger = new Mock<ILogger<Address>>();
            _repository = new Mock<IRepository<Address>>();
            _repositoryFactory = new Mock<IRepositoryFactory>();
            _httpContextAccessor = new Mock<IHttpContextAccessor>();
            _userAddressService = new Mock<IUserAddressService>().Object;
            _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(0));
            _repositoryFactory.Setup(x => x.GetRepository<Address>()).Returns(_repository.Object);
        }
    }

}
