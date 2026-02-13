namespace ApplicationTests.ServicesTests;

public class AddressServiceTests : MockAddressServices
{

    IMapper _mapper;
    [SetUp]
    public void Setup()
    {
        InitServices();
        _mapper = new MapperConfiguration(x =>
        {
            x.AddProfile(new AddressMapperProfile());
        }).CreateMapper();
        _addressService = new AddressService(_repositoryFactory.Object,
                                             _mapper,
                                             _userAddressService);
    }
    [Test]
    public async Task GetAsyncStreetIsInt()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "street" }, new string[] { Convert.ToString(1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncStreetIsNull()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "street" }, new string[] { null }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncStreetIsDouble()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "street" }, new string[] { Convert.ToString(1.1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncStreetIsString()
    {
        //Arrange
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        List<Address> addresses = new List<Address>();
        addresses.Add(new Address()
        {
            Street = "test street, test",
            City = "test City.",
            Zip = " 580024",
            StateId = 1,
            UserId = guid
        });
        List<AddressResponse> addressResponses = new List<AddressResponse>();
        addressResponses.Add(new AddressResponse()
        {
            Street = "test street, test",
            City = "Test City",
            Zip = "580024",
            StateId = 1,
            UserId = guid
        });
        _repository?.Setup(x => x.Find(It.IsAny<ISpecification<Address>>())).Returns((IQueryable<Address>)Task.FromResult(addresses.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "street" }, new string[] { "test street, test" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsTrue((output.Entity as List<Address>).Any());
        Assert.IsTrue((output.EntityResponse as List<AddressResponse>).Any());
        Assert.AreEqual("test street, test", (output.Entity as List<Address>).FirstOrDefault().Street);
    }
    [Test]
    public async Task GetAsyncCityIsInt()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "City" }, new string[] { Convert.ToString(1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncCityIsDouble()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "City" }, new string[] { Convert.ToString(1.1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncCityIsNull()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "City" }, new string[] { null }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncCityIsString()
    {
        //Arrange
        Guid guid = new Guid();
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        List<Address> addresses = new List<Address>();
        addresses.Add(new Address()
        {
            Street = "test street, test",
            City = "test City",
            Zip = " 580024",
            StateId = 1,
            UserId = guid
        });
        List<AddressResponse> addressResponses = new List<AddressResponse>();
        addressResponses.Add(new AddressResponse()
        {
            Street = "test street, test",
            City = "test City",
            Zip = "580024",
            StateId = 1,
            UserId = guid

        });
        _repository?.Setup(x => x.Find(It.IsAny<ISpecification<Address>>())).Returns((IQueryable<Address>)Task.FromResult(addresses.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "City" }, new string[] { "test City" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsTrue((output.Entity as List<Address>).Any());
        Assert.IsTrue((output.EntityResponse as List<AddressResponse>).Any());
        Assert.AreEqual("test City", (output.Entity as List<Address>).FirstOrDefault().City);
    }
    [Test]
    public async Task GetAsyncZipIsInt()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "Zip" }, new string[] { Convert.ToString(1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncZipIsDouble()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "Zip" }, new string[] { Convert.ToString(1.1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncZipIsNull()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "Zip" }, new string[] { null }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncZipIsString()
    {
        //Arrange
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        List<Address> addresses = new List<Address>();
        addresses.Add(new Address()
        {
            Street = "test street, test",
            City = "test City",
            Zip = "580024",
            StateId = 1,
            UserId = guid
        });
        List<AddressResponse> addressResponses = new List<AddressResponse>();
        addressResponses.Add(new AddressResponse()
        {
            Street = "test street, test",
            City = "test City",
            Zip = "580024",
            StateId = 1,
            UserId = guid
        });
        _repository?.Setup(x => x.Find(It.IsAny<ISpecification<Address>>())).Returns((IQueryable<Address>)Task.FromResult(addresses.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "Zip" }, new string[] { "580024" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsTrue((output.Entity as List<Address>)?.Any());
        Assert.IsTrue((output.EntityResponse as List<AddressResponse>)?.Any());
        Assert.AreEqual("580024", (output.Entity as List<Address>).FirstOrDefault().Zip);
    }
    [Test]
    public async Task GetAsyncStateIdIsString()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "StateId" }, new string[] { "test" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncStateIdIsDouble()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "StateId" }, new string[] { Convert.ToString(1.1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncStateIdIsNull()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "StateId" }, new string[] { null }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncStateIdIsInt()
    {
        //Arrange
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        List<Address> addresses = new List<Address>();
        addresses.Add(new Address()
        {
            Street = "test street, test",
            City = "test City",
            Zip = " 580024",
            StateId = 1,
            UserId = guid
        });
        List<AddressResponse> addressResponses = new List<AddressResponse>();
        addressResponses.Add(new AddressResponse()
        {
            Street = "test street, test",
            City = "test City",
            Zip = "580024",
            StateId = 1,
            UserId = guid
        });
        _repository?.Setup(x => x.Find(It.IsAny<ISpecification<Address>>())).Returns((IQueryable<Address>)Task.FromResult(addresses.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "Zip" }, new string[] { Convert.ToString(1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsTrue((output.Entity as List<Address>)?.Any());
        Assert.IsTrue((output.EntityResponse as List<AddressResponse>)?.Any());
        Assert.That((output.Entity as List<Address>).FirstOrDefault().StateId, Is.EqualTo(1));
    }
    [Test]
    public async Task GetAsyncUserIdIsGuid()
    {
        //Arrange
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        List<Address> addresses = new List<Address>();
        addresses.Add(new Address()
        {
            Street = "test street, test",
            City = "test City",
            Zip = " 580024",
            StateId = 1,
            UserId = guid
        });
        List<AddressResponse> addressResponses = new List<AddressResponse>();
        addressResponses.Add(new AddressResponse()
        {
            Street = "test street, test",
            City = "test City",
            Zip = " 580024",
            StateId = 1,
            UserId = guid
        });
        _repository?.Setup(x => x.Find(It.IsAny<ISpecification<Address>>())).Returns((IQueryable<Address>)Task.FromResult(addresses.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { Convert.ToString(guid) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(output.APIResponse.statusCode, Is.EqualTo(SuccessStatusCode));
        Assert.IsTrue((output.Entity as List<Address>)?.Any());
        Assert.IsTrue((output.EntityResponse as List<AddressResponse>)?.Any());
        Assert.That((output.EntityResponse as List<AddressResponse>)?.FirstOrDefault()?.UserId, Is.EqualTo(guid));
    }
    [Test]
    public async Task GetAsyncUserIdIsDouble()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { Convert.ToString(1.1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncUserIdIsNull()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { null }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncUserIdIsString()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { "test" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncUserIdIsInt()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { Convert.ToString(1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsFalse((output.Entity as List<Address>)?.Any());
        Assert.IsFalse((output.EntityResponse as List<AddressResponse>)?.Any());
    }
    [Test]
    public async Task GetAsyncDeletedDateIsString()
    {
        //Arrange
        DateTime dt = new DateTime();
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        List<Address> addresses = new List<Address>();
        addresses.Add(new Address()
        {
            Street = "test street, test",
            City = "test City",
            Zip = " 580024",
            StateId = 1,
            DeletedDate = dt,
            UserId = guid
        });
        List<AddressResponse> addressResponses = new List<AddressResponse>();
        addressResponses.Add(new AddressResponse()
        {
            Street = "test street, test",
            City = "test City",
            Zip = "580024",
            StateId = 1,
            UserId = guid
        });
        _repository?.Setup(x => x.Find(It.IsAny<ISpecification<Address>>())).Returns((IQueryable<Address>)Task.FromResult(addresses.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "DeletedDate" }, new string[] { Convert.ToString(dt) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _addressService.GetAsync(filter);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsTrue((output.Entity as List<Address>).Any());
        Assert.IsTrue((output.EntityResponse as List<AddressResponse>).Any());
        Assert.AreEqual(dt, (output.Entity as List<Address>).FirstOrDefault().DeletedDate);
    }
    #region -----------------------------------------------UpdateAsync TestCases----------------------------------------------
    [Test]
    public async Task UpdateAsyncSingleDoc()
    {
        //Arrange
        Guid guid = new Guid();
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        var model = new AddressRequest
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            isActive = false,
            UserId = guid
        };
        List<AddressResponse> response = new List<AddressResponse>();
        response.Add(new AddressResponse()
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            isActive = false,
            UserId = guid
        });
        List<Address> addresses = new List<Address>();
        addresses.Add(new Address()
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            IsActive = false,
            UserId = guid
        });
        var request = new AddressRequest
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            isActive = false,
            UserId = guid
        };
        _repository?.Setup(x => x.Find(It.IsAny<ISpecification<Address>>())).Returns((IQueryable<Address>)Task.FromResult(addresses.AsEnumerable()));
        var output = await _addressService.UpdateAsync(model);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsNotNull(output.Entity); Assert.IsNotNull(output.EntityResponse);
        Assert.That("Test City", Is.EqualTo((output.Entity as Address)?.City));
        Assert.That(guid, Is.EqualTo((output.EntityResponse as AddressResponse)?.UserId));
        Assert.That(1, Is.EqualTo((output.Entity as Address)?.StateId));
        Assert.That("53675378", Is.EqualTo((output.Entity as Address)?.Zip));
        Assert.That("Test street", Is.EqualTo((output.Entity as Address)?.Street));
        Assert.That(1, Is.EqualTo((output.EntityResponse as AddressResponse)?.StateId));
        Assert.That("53675378", Is.EqualTo((output.EntityResponse as AddressResponse)?.Zip));
        Assert.That("Test street", Is.EqualTo((output.EntityResponse as AddressResponse)?.Street));
    }
    [Test]
    public async Task UpdateAsyncNoDoc()
    {
        //Arrange
        var model = new AddressRequest
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            UserId = guid
        };
        //Act
        var output = await _addressService.UpdateAsync(model);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsNotNull(output.Entity); Assert.IsNotNull(output.EntityResponse);
        Assert.That("Address  does not exist", Is.EqualTo(output.APIResponse?.message));
    }
    [Test]
    public async Task UpdateAsyncIsActiveSingleDoc()
    {
        //Arrange
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        var model = new AddressRequest
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            isActive = true,
            UserId = guid
        };
        List<AddressResponse> response = new List<AddressResponse>();
        response.Add(new AddressResponse()
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            isActive = true,
            UserId = guid
        });
        List<Address> addresses = new List<Address>();
        addresses.Add(new Address()
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            IsActive = true,
            UserId = guid
        });
        var request = new AddressRequest
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            isActive = true,
            UserId = guid
        };
        _repository?.Setup(x => x.Find(It.IsAny<ISpecification<Address>>())).Returns((IQueryable<Address>)Task.FromResult(addresses.AsEnumerable()));
        //Act
        var output = await _addressService.UpdateAsync(model);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsNotNull(output.Entity); Assert.IsNotNull(output.EntityResponse);
        Assert.AreEqual("Test City", (output.Entity as Address).City);
        Assert.That("Test City", Is.EqualTo((output.Entity as Address)?.City));
        Assert.That(guid, Is.EqualTo((output.EntityResponse as AddressResponse)?.UserId));
        Assert.That(1, Is.EqualTo((output.Entity as Address)?.StateId));
        Assert.That("53675378", Is.EqualTo((output.Entity as Address)?.Zip));
        Assert.That("Test street", Is.EqualTo((output.Entity as Address)?.Street));
        Assert.That(1, Is.EqualTo((output.EntityResponse as AddressResponse)?.StateId));
        Assert.That("53675378", Is.EqualTo((output.EntityResponse as AddressResponse)?.Zip));
        Assert.That("Test street", Is.EqualTo((output.EntityResponse as AddressResponse)?.Street));
    }
    #endregion
    #region --------------------------------------------------CreateAsync TestCases--------------------------------------------------
    [Test]
    public async Task CreateAsyncNoDocTest()
    {
        //Arrange
        var models = new AddressRequest
        {
            id = 1,
            isActive = true,
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            UserId = guid
        };
        //Act
        var output = await _addressService.CreateAsync(models);

        //Arrange
        Assert.AreEqual(SuccessStatusCode, output.APIResponse.statusCode);
        Assert.IsNotNull(output.Entity);
        Assert.IsNotNull(output.EntityResponse);
    }
    [Test]
    public async Task CreateAsyncSingleDoc()
    {
        //Arrange
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        var model = new AddressRequest
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            isActive = true,
            UserId = guid
        };
        var address = new Address
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            IsActive = true,
            UserId = guid
        };
        //Act
        var output = await _addressService.CreateAsync(model);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.IsNotNull(output.Entity); Assert.IsNotNull(output.EntityResponse);
        Assert.AreEqual("Test City", (output.Entity as Address)?.City);
        Assert.That(guid, Is.EqualTo((output.EntityResponse as AddressResponse)?.UserId));
        Assert.That(1, Is.EqualTo((output.Entity as Address)?.StateId));
        Assert.That("53675378", Is.EqualTo((output.Entity as Address)?.Zip));
        Assert.That("Test street", Is.EqualTo((output.Entity as Address)?.Street));
        Assert.That(1, Is.EqualTo((output.EntityResponse as AddressResponse)?.StateId));
        Assert.That("53675378", Is.EqualTo((output.EntityResponse as AddressResponse)?.Zip));
        Assert.That("Test street", Is.EqualTo((output.EntityResponse as AddressResponse)?.Street));
    }
    [Test]
    public async Task CreateAsyncDocAlreadyExist()
    {
        //Arrange
        _repository?.Setup(x => x.CountAsync(It.IsAny<Expression<Func<Address, bool>>>())).Returns(Task.FromResult(1));
        var model = new AddressRequest
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            isActive = true,
            UserId = guid
        };
        var address = new Address
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            IsActive = true,
            UserId = guid
        };
        List<Address> existingDevice = new List<Address>();
        existingDevice.Add(new Address
        {
            Street = "Test street",
            City = "Test City",
            Zip = "53675378",
            StateId = 1,
            IsActive = true,
            UserId = guid
        });
        _repository?.Setup(x => x.Find(It.IsAny<ISpecification<Address>>())).Returns((IQueryable<Address>)Task.FromResult(existingDevice.AsEnumerable()));
        //Act
        var output = await _addressService.CreateAsync(model);
        //Assert
        Assert.That(SuccessStatusCode, Is.EqualTo(output?.APIResponse?.statusCode));
        Assert.That("Address  already exists", Is.EqualTo(output.APIResponse.message));
    }
    #endregion
}

