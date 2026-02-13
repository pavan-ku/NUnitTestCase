namespace ApplicationTests.ServicesTests;

public class AcknowledgeDocumentServiceTest : MockAcknowledgementServices

{
    IAcknowledgeDocumentsService _acknowledgeDocumentsService;
    IMapper _mapper;
    [SetUp]
    public void Setup()
    {
        InitServices();
        _mapper = new MapperConfiguration(x =>
        {
            x.AddProfile(new AuditableMapperProfile());
        }).CreateMapper();
        _acknowledgeDocumentsService = new AcknowledgeDocumentsService(_repositoryFactory.Object,
                                                                        _mapper
                                                                        );
    }
    [Test]
    public async Task GetAsyncFilterConditionIsNullTest()
    {
        //Arrange
        FilterCondition? f = null;

        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(f);

        //Assert
        Assert.AreEqual(SuccessStatusCode, output.APIResponse.statusCode);
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsyncFilterConditionRoleIdIsGuidTest()
    {
        //Arrange
        Guid guid = Guid.NewGuid();
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "RoleId" }, new string[] { guid.ToString() }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsNotNull(output.Entity);
        Assert.IsNotNull(output.EntityResponse);
    }
    [Test]
    public async Task GetAsyncFilterConditionRoleIdIsStringTest()
    {
        //Arrange
        Guid guid = Guid.NewGuid();
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "RoleId" }, new string[] { "test1" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);

        //Assert
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsNotNull(output.Entity);
        Assert.IsNotNull(output.EntityResponse);
    }
    [Test]
    public async Task GetAsync_FilterCondition_RoleId_IsEmpty_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "RoleId" }, new string[] { "" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_FilterCondition_RoleId_IsNull_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "RoleId" }, new string[] { null }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_FilterCondition_RoleId_Is_AlphaNumeric_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "RoleId" }, new string[] { "test@1" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsyncFilterConditionRoleIdSingleDocIsGuidTest()
    {
        //Arrange
        Guid guid = new Guid();
        _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(1));
        List<AcknowledgeDocuments> acknowledgeDocuments = new List<AcknowledgeDocuments>();
        acknowledgeDocuments.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            UpdatedBy = guid,
            DeletedBy = guid,
            CreatedBy = guid,
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now,
            IsDeleted = true,
            IsActive = true,
            RoleId = guid
        });
        List<AcknowledgeDocumentsResponse> response = new List<AcknowledgeDocumentsResponse>();
        response.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            updatedBy = guid,
            createdBy = guid,
            createdDate = DateTime.Now,
            updatedDate = DateTime.Now,
            isDeleted = true,
            isActive = true,
            RoleId = guid
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(acknowledgeDocuments.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "RoleId" }, new string[] { guid.ToString() }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.AreEqual(1, (output.Entity as List<AcknowledgeDocuments>).FirstOrDefault().Id);
        Assert.AreEqual(1, (output.EntityResponse as List<AcknowledgeDocumentsResponse>).FirstOrDefault().id);
        Assert.IsTrue((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsTrue((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());

    }
    [Test]
    public async Task GetAsyncFilterConditionRoleIdIsIntTest()
    {
        //Arrange
        var num = 1;
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "RoleId" }, new string[] { Convert.ToString(num) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsNotNull(output.EntityResponse);
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsyncFilterConditionRoleIdIsDoubleTest()
    {
        //Arrange
        double num = 1.12;
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "RoleId" }, new string[] { Convert.ToString(num) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsNotNull(output.Entity);
        Assert.IsNotNull(output.EntityResponse);
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    //-------------------------------UserId Unit Tests-------------------------------------
    [Test]
    public async Task GetAsync_UserId_IsInt_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { Convert.ToString(1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsNotNull(output.Entity);
        Assert.IsNotNull(output.EntityResponse);
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsyncFilterConditionUserIdIsGuidTest()
    {
        //Arrange
        Guid guid = Guid.NewGuid();
        _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(0));

        List<AcknowledgeDocuments> acknowledgeDocuments = new List<AcknowledgeDocuments>();

        acknowledgeDocuments.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            UpdatedBy = guid,
            DeletedBy = guid,
            CreatedBy = guid,
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now,
            IsDeleted = true,
            IsActive = true,
            UserId = guid

        });
        List<AcknowledgeDocumentsResponse> response = new List<AcknowledgeDocumentsResponse>();
        response.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            updatedBy = guid,
            createdBy = guid,
            createdDate = DateTime.Now,
            updatedDate = DateTime.Now,
            isDeleted = true,
            isActive = true,
            UserId = guid
        });
        //_mapper.Setup(m => m.Map<List<AcknowledgeDocuments>, List<AcknowledgeDocumentsResponse>>(It.IsAny<List<AcknowledgeDocuments>>())).Returns(response); // mapping data
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(acknowledgeDocuments.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { guid.ToString() }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsNotNull(output.Entity);
        Assert.IsNotNull(output.EntityResponse);
    }
    [Test]
    public async Task GetAsyncFilterConditionUserIdSingleDocIsGuidTest()
    {
        //Arrange
        Guid guid = new Guid();
        _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(1));
        List<AcknowledgeDocuments> acknowledgeDocuments = new List<AcknowledgeDocuments>();
        acknowledgeDocuments.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            UpdatedBy = guid,
            DeletedBy = guid,
            CreatedBy = guid,
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now,
            IsDeleted = true,
            IsActive = true,
            UserId = guid
        });
        List<AcknowledgeDocumentsResponse> response = new List<AcknowledgeDocumentsResponse>();
        response.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            updatedBy = guid,
            createdBy = guid,
            createdDate = DateTime.Now,
            updatedDate = DateTime.Now,
            isDeleted = true,
            isActive = true,
            UserId = guid
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(acknowledgeDocuments.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { guid.ToString() }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(1, (output.Entity as List<AcknowledgeDocuments>).FirstOrDefault().Id);
        Assert.AreEqual(guid, (output.Entity as List<AcknowledgeDocuments>).FirstOrDefault().UserId);
        Assert.AreEqual(guid, (output.EntityResponse as List<AcknowledgeDocumentsResponse>).FirstOrDefault().UserId);
        Assert.IsTrue((output.Entity as List<AcknowledgeDocuments>).IsNullOrAny());
        Assert.IsTrue((output.EntityResponse as List<AcknowledgeDocumentsResponse>).IsNullOrAny());
    }
    [Test]
    public async Task GetAsyncFilterConditionUserIdIsStringTest()
    {
        //Arrange
        Guid guid = Guid.NewGuid();
        List<AcknowledgeDocuments> acknowledgeDocuments = new List<AcknowledgeDocuments>();
        acknowledgeDocuments.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            UserId = guid

        }); ;
        List<AcknowledgeDocumentsResponse> response = new List<AcknowledgeDocumentsResponse>();
        response.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            UserId = guid
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(acknowledgeDocuments.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { "test" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsNotNull(output.EntityResponse);
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_FilterCondition_UserId_IsEmpty_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { "" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_FilterCondition_UserId_IsNull_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { null }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.That(output.APIResponse.statusCode, Is.EqualTo(SuccessStatusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_FilterCondition_UserId_Is_AlphaNumeric_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "UserId" }, new string[] { "test@1" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());

    }
    //-------------------------------Id Unit Tests----------------------------------------
    [Test]
    public async Task GetAsyncFilterConditionIdIsGuidTest()
    {
        //Arrange
        Guid guid = Guid.NewGuid();
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "Id" }, new string[] { guid.ToString() }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsyncFilterConditionIdIsStringTest()
    {
        //Arrange
        Guid guid = Guid.NewGuid();
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "Id" }, new string[] { "test" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsyncFilterConditionIdIsIntTest()
    {
        //Arrange
        Guid guid = Guid.NewGuid();
        _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(0));
        List<AcknowledgeDocuments> acknowledgeDocuments = new List<AcknowledgeDocuments>();
        acknowledgeDocuments.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            UpdatedBy = guid,
            DeletedBy = guid,
            CreatedBy = guid,
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now,
            IsDeleted = true,
            IsActive = true,
            RoleId = guid
        }); ;
        List<AcknowledgeDocumentsResponse> response = new List<AcknowledgeDocumentsResponse>();
        response.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            updatedBy = guid,
            createdBy = guid,
            createdDate = DateTime.Now,
            updatedDate = DateTime.Now,
            isDeleted = true,
            isActive = true,
            RoleId = guid
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(acknowledgeDocuments.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "Id" }, new string[] { Convert.ToString(1) }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);

        //Assert
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsNotNull(output.Entity);
        Assert.IsNotNull(output.EntityResponse);
    }

    //-------------------------SpecificDocumentsId Unit Tests---------------------------------
    [Test]
    public async Task GetAsync_SpecificDocId_IsInt_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "SpecificDocuments" }, new string[] { "1" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.That(output.APIResponse.statusCode, Is.EqualTo(SuccessStatusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_SpecificDocId_SingleDoc_IsString_Test()
    {
        _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(1));
        List<AcknowledgeDocuments> acknowledgeDocuments = new List<AcknowledgeDocuments>();
        acknowledgeDocuments.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            SpecificDocuments = "1"
        });
        List<AcknowledgeDocumentsResponse> response = new List<AcknowledgeDocumentsResponse>();
        response.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            SpecificDocuments = "1"
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(acknowledgeDocuments.AsEnumerable()));
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "SpecificDocumentsId" }, new string[] { "1" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.That(output.APIResponse.statusCode, Is.EqualTo(SuccessStatusCode));
        Assert.AreEqual(1, (output.Entity as List<AcknowledgeDocuments>).FirstOrDefault().Id);
        Assert.IsTrue((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsTrue((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_SpecificDocId_IsStringTest()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "SpecificDocumentsId" }, new string[] { "test" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        int? expectedCount = 0;
        Assert.IsFalse((output?.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.That((output?.Entity as List<AcknowledgeDocuments>)?.Count, Is.EqualTo(expectedCount));
        Assert.IsFalse((output?.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
    }
    [Test]
    public async Task GetAsync_FilterCondition_SpecificDocId_Is_AlphaNumeric_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "SpecificDocuments" }, new string[] { "test@1" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsyncFilterConditionSpecificDocIsDoubleTest()
    {
        //Arrange

        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "SpecificDocuments" }, new string[] { "1.12" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());

    }
    [Test]
    public async Task GetAsync_FilterCondition_SpecificDocId_IsEmpty_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "SpecificDocuments" }, new string[] { "" }, new string[] { "e" }, new int[] { 1 });
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    //-------------------------------------------- IsChecked and DateTime -------------------------------------------
    [Test]
    public async Task GetAsync_IsChecked_DateTime_Test()
    {
        //Arrange
        Guid guid = new Guid();
        _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(1));
        List<AcknowledgeDocuments> ackDoc = new List<AcknowledgeDocuments>();
        ackDoc.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            UpdatedBy = guid,
            DeletedBy = guid,
            CreatedBy = guid,
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now,
            IsActive = true,
            UserId = guid,
            TimeStamp = DateTime.Now
        });
        List<AcknowledgeDocumentsResponse> ackDocResponse = new List<AcknowledgeDocumentsResponse>();
        ackDocResponse.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            updatedBy = guid,
            createdBy = guid,
            createdDate = DateTime.Now,
            updatedDate = DateTime.Now,
            isDeleted = true,
            isActive = true,
            UserId = guid,
            TimeStamp = DateTime.Now
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(ackDoc.AsEnumerable()));

        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "IsChecked" }, new string[] { Convert.ToString(true) }, new string[] { "e" }, new int[] { 1 });

        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsTrue((output.Entity as List<AcknowledgeDocuments>).IsNullOrAny());
        Assert.IsTrue((output.EntityResponse as List<AcknowledgeDocumentsResponse>).IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_IsChecked_String_Test()
    {
        //Arrange
        Guid guid = new Guid();
        List<AcknowledgeDocuments> ackDoc = new List<AcknowledgeDocuments>();
        ackDoc.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            UpdatedBy = guid,
            DeletedBy = guid,
            CreatedBy = guid,
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now,
            IsActive = true,
            UserId = guid,
            TimeStamp = DateTime.Now
        }
            );
        List<AcknowledgeDocumentsResponse> ackDocResponse = new List<AcknowledgeDocumentsResponse>();
        ackDocResponse.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            updatedBy = guid,
            createdBy = guid,
            createdDate = DateTime.Now,
            updatedDate = DateTime.Now,
            isDeleted = true,
            isActive = true,
            UserId = guid,
            TimeStamp = DateTime.Now
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(ackDoc.AsEnumerable()));

        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "IsChecked" }, new string[] { "test" }, new string[] { "e" }, new int[] { 1 });

        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_IsChecked_Int_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "IsChecked" }, new string[] { Convert.ToString(12) }, new string[] { "e" }, new int[] { 1 });

        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_IsChecked_Null_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "IsChecked" }, new string[] { null }, new string[] { "e" }, new int[] { 1 });

        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_IsChecked_Empty_Test()
    {
        //Arrange
        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "IsChecked" }, new string[] { "" }, new string[] { "e" }, new int[] { 1 });

        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>)?.IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_FC_Double()
    {
        //Arrange
        FilterCondition f = new FilterCondition();
        {
            f.SortOrder = Convert.ToInt32(1.1);
            f.PageSize = Convert.ToInt32(6.1);
            f.PageNumber = Convert.ToInt32(5.1);
            f.SortField = "none";
        }
        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(f);

        //Assert
        Assert.AreEqual(f.SortOrder = Convert.ToInt32(1.1), f.PageNumber = Convert.ToInt32(5.1), f.PageSize = Convert.ToInt32(6.1), f.SortField = "none");
    }
    [Test]
    public async Task GetAsync_DateTime_String_Test()
    {
        //Arrange
        Guid guid = new Guid();
        List<AcknowledgeDocuments> ackDoc = new List<AcknowledgeDocuments>();
        ackDoc.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            UpdatedBy = guid,
            DeletedBy = guid,
            CreatedBy = guid,
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now,
            IsActive = true,
            UserId = guid
        });
        List<AcknowledgeDocumentsResponse> ackDocResponse = new List<AcknowledgeDocumentsResponse>();
        ackDocResponse.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            updatedBy = guid,
            createdBy = guid,
            createdDate = DateTime.Now,
            updatedDate = DateTime.Now,
            isDeleted = true,
            isActive = true,
            UserId = guid
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(ackDoc.AsEnumerable()));

        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "TimeStamp" }, new string[] { "test" }, new string[] { "e" }, new int[] { 1 });

        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>).IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>).IsNullOrAny());
    }
    [Test]
    public async Task GetAsync_DateTime_Int_Test()
    {
        //Arrange
        Guid guid = new Guid();
        List<AcknowledgeDocuments> ackDoc = new List<AcknowledgeDocuments>();
        ackDoc.Add(new AcknowledgeDocuments()
        {
            Id = 1,
            UpdatedBy = guid,
            DeletedBy = guid,
            CreatedBy = guid,
            CreatedDate = DateTime.Now,
            UpdatedDate = DateTime.Now,
            DeletedDate = DateTime.Now,
            IsActive = true,
            UserId = guid,
            TimeStamp = DateTime.Now
        });
        List<AcknowledgeDocumentsResponse> ackDocResponse = new List<AcknowledgeDocumentsResponse>();
        ackDocResponse.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            updatedBy = guid,
            createdBy = guid,
            createdDate = DateTime.Now,
            updatedDate = DateTime.Now,
            isDeleted = true,
            isActive = true,
            UserId = guid,
            TimeStamp = DateTime.Now
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(ackDoc.AsEnumerable()));

        var filter = FilterConditionHelper.GetInstance().GetFilterCondition(new string[] { "TimeStamp" }, new string[] { Convert.ToString(1) }, new string[] { "e" }, new int[] { 1 });

        //Act
        var output = await _acknowledgeDocumentsService.GetAsync(filter);
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.IsFalse((output.Entity as List<AcknowledgeDocuments>).IsNullOrAny());
        Assert.IsFalse((output.EntityResponse as List<AcknowledgeDocumentsResponse>).IsNullOrAny());
    }

    #region ---------------------------------------------UpdateAsync Test cases-------------------------------------
    [Test]
    public async Task UpdateAsyncSingleDocTest()
    {
        #region Arrange
        _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(1));

        var models = new UpdateAcknowledgeDocumentsRequest[]
        {
        new UpdateAcknowledgeDocumentsRequest
            {
                id = 1,
                IsChecked = true,
                isActive = true,
                TimeStamp = DateTime.UtcNow
            }
        };
        var existingAckDocuments = new List<AcknowledgeDocuments>
        {
        new AcknowledgeDocuments
            {
                Id = 1,
                IsChecked = true,
                IsActive = true,
                TimeStamp = DateTime.UtcNow
            }
        };
        var existingAckDocumentResponses = new AcknowledgeDocumentsResponse
        {
            IsChecked = true,
            TimeStamp = DateTime.UtcNow
        };
        List<AcknowledgeDocumentsResponse> response = new List<AcknowledgeDocumentsResponse>();
        response.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            IsChecked = true,
            isActive = true,
            TimeStamp = DateTime.UtcNow
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(existingAckDocuments.AsEnumerable()));
        #endregion
        #region Act
        var output = await _acknowledgeDocumentsService.UpdateAsync(models);
        #endregion
        #region Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.That(SuccessStatusCode, Is.EqualTo(output.APIResponse.statusCode));
        Assert.IsNotNull(output.Entity);
        Assert.IsTrue((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
        Assert.IsInstanceOf<EntityResponseModel>(output);
        Assert.IsNotNull(output.APIResponse);
        Assert.IsNotNull(output.EntityResponse);
        #endregion
    }
    [Test]
    public async Task UpdateAsyncSingleDocIsActiveTest()
    {
        #region Arrange
        _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(1));

        var models = new UpdateAcknowledgeDocumentsRequest[]
        {
        new UpdateAcknowledgeDocumentsRequest
            {
                id = 1,
                IsChecked = true,
                isActive = false,
                TimeStamp = DateTime.UtcNow
            }
        };
        var existingAckDocuments = new List<AcknowledgeDocuments>
        {
        new AcknowledgeDocuments
            {
                Id = 1,
                IsChecked = true,
                IsActive = false,
                TimeStamp = DateTime.UtcNow
            }
        };
        var existingAckDocumentResponses = new AcknowledgeDocumentsResponse
        {
            id = 1,
            IsChecked = true,
            TimeStamp = DateTime.UtcNow,
            isActive = false

        };
        List<AcknowledgeDocumentsResponse> response = new List<AcknowledgeDocumentsResponse>();
        response.Add(new AcknowledgeDocumentsResponse()
        {
            id = 1,
            IsChecked = true,
            isActive = false,
            TimeStamp = DateTime.UtcNow
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(existingAckDocuments.AsEnumerable()));
        #endregion
        #region Act
        var output = await _acknowledgeDocumentsService.UpdateAsync(models);
        #endregion
        #region Assert
        //Assert
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.That(SuccessStatusCode, Is.EqualTo(output.APIResponse.statusCode));
        Assert.IsNotNull(output.EntityResponse);
        Assert.IsTrue((output.EntityResponse as List<AcknowledgeDocumentsResponse>).IsNullOrAny());
        Assert.IsTrue((output.Entity as List<AcknowledgeDocuments>).IsNullOrAny());
        Assert.IsInstanceOf<EntityResponseModel>(output);
        Assert.That(1, Is.EqualTo((output.Entity as List<AcknowledgeDocuments>).FirstOrDefault().Id));
        #endregion
    }
    [Test]
    public async Task UpdateAsyncIdIsStringTest()
    {
        //Arrange
        var models = new IAuditableRequest[]
        {
            new UpdateAcknowledgeDocumentsRequest
            {
                id = Convert.ToInt32("1"),
                IsChecked = true,
                isActive = true,
                TimeStamp = DateTime.UtcNow
            }
        };
        var existingAckDocuments = new List<AcknowledgeDocuments>
        {
        new AcknowledgeDocuments
            {
                Id = Convert.ToInt32("1"),
                IsChecked = false,
                IsActive = false,
                TimeStamp = DateTime.UtcNow
            }
        };
        var existingAckDocumentResponses = new AcknowledgeDocumentsResponse
        {
            id = Convert.ToInt32("1"),
            IsChecked = false,
            TimeStamp = DateTime.UtcNow,
            isActive = false
        };
        List<AcknowledgeDocumentsResponse> response = new List<AcknowledgeDocumentsResponse>();
        response.Add(new AcknowledgeDocumentsResponse()
        {
            id = Convert.ToInt32("1"),
            IsChecked = false,
            isActive = false,
            TimeStamp = DateTime.UtcNow
        });
        _repository.Setup(x => x.Find(It.IsAny<ISpecification<AcknowledgeDocuments>>())).Returns((IQueryable<AcknowledgeDocuments>)Task.FromResult(existingAckDocuments.AsEnumerable()));
        //Act
        var output = await _acknowledgeDocumentsService.UpdateAsync(models);

        //Arrange
        Assert.AreEqual(SuccessStatusCode, output.APIResponse.statusCode);
        Assert.IsNotNull(output.EntityResponse);
    }
    [Test]
    public async Task UpdateAsyncIdIsDoubleTest()
    {
        //Arrange
        var models = new IAuditableRequest[]
        {
            new UpdateAcknowledgeDocumentsRequest
            {
                id = Convert.ToInt32(1.2),
                IsChecked = true,
                isActive = true,
                TimeStamp = DateTime.UtcNow
            }
        };
        //Act
        var output = await _acknowledgeDocumentsService.UpdateAsync(models);

        //Arrange
        Assert.AreEqual(SuccessStatusCode, output.APIResponse.statusCode);
        Assert.IsNotNull(output.Entity);
        Assert.IsNotNull(output.EntityResponse);
    }
    [Test]
    public async Task UpdateAsyncNoExistingDocTest()
    {
        #region Arrange
        var models = new UpdateAcknowledgeDocumentsRequest[]
        {
        new UpdateAcknowledgeDocumentsRequest
            {
                id = 1,
                IsChecked = true,
                isActive = true,
                TimeStamp = DateTime.UtcNow
            }
        };
        #endregion
        #region Act
        var output = await _acknowledgeDocumentsService.UpdateAsync(models);
        #endregion
        #region Assert
        //Assert
        Assert.AreEqual("Document does not exist", output.APIResponse.message);
        Assert.AreEqual(SuccessStatusCode, (output.APIResponse.statusCode));
        Assert.That(SuccessStatusCode, Is.EqualTo(output.APIResponse.statusCode));
        Assert.IsInstanceOf<EntityResponseModel>(output);
        Assert.IsNotNull(output.EntityResponse);
        Assert.IsNotNull(output.Entity);
        #endregion
    }
    #endregion

    #region ------------------------------------------CreateAsync Test Cases-----------------------------------------
    [Test]
    public async Task CreateAsyncTest()
    {
        //Arrange
        var models = new AcknowledgeDocumentsRequest[]
        {
            new AcknowledgeDocumentsRequest
            {
            id = 1,
            IsChecked = true,
            isActive = true
            }
        };
        var documents = new AcknowledgeDocuments
        {
            Id = 1,
            IsChecked = true,
            IsActive = true
        };
        //Act
        var output = await _acknowledgeDocumentsService.CreateAsync(models);

        //Arrange
        Assert.AreEqual(SuccessStatusCode, output.APIResponse.statusCode);
        Assert.IsTrue((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
        Assert.IsNotNull(output.Entity);

    }
    [Test]
    public async Task CreateAsyncSingleDocTest()
    {
        //Arrange
        Guid guid = Guid.NewGuid();
        _repository.Setup(x => x.CountAsync(It.IsAny<Expression<Func<AcknowledgeDocuments, bool>>>())).Returns(Task.FromResult(2));
        var models = new AcknowledgeDocumentsRequest[]
        {
            new AcknowledgeDocumentsRequest
            {
            id = 1,
            UserId = guid,
            RoleId = guid,
            SpecificDocuments = "test",
            IsChecked = false,
            isActive = true,
            TimeStamp = DateTime.UtcNow
            }
        };
        var documents = new AcknowledgeDocuments
        {
            Id = 1,
            UserId = guid,
            RoleId = guid,
            SpecificDocuments = "test",
            IsChecked = false,
            IsActive = true,
            TimeStamp = DateTime.UtcNow
        };
        //Act
        var output = await _acknowledgeDocumentsService.CreateAsync(models);
        //Arrange
        Assert.AreEqual(SuccessStatusCode, output.APIResponse.statusCode);
        Assert.IsNotNull(output.Entity);
        Assert.IsTrue((output.EntityResponse as List<AcknowledgeDocumentsResponse>)?.IsNullOrAny());
    }
    #endregion
}
