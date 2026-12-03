using static Nivaes.Serializer.UnitTest.SimplePackUnitTest;

namespace Nivaes.Serializer.UnitTest;

public class SimplePackGeneratorUnitTest
{
    private readonly ITestOutputHelper _output;

    public SimplePackGeneratorUnitTest(ITestOutputHelper output)
    {
        _output = output;
    }

    [SerializeModel]
    public class SimpleModel
    {
        public required string String1 { get; set; }
        public required string String2 { get; set; }

        [SerializeIgnore]
        public string? String3 { get; set; }
    }

    [Fact]   
    public void SerializerDataTest()
    {
        var model = new SimpleModel()
        {
            String1 = "String1",
            String2 = "String2",
            String3 = "String3"
        };

        var cache = SerializerModel.Serialize(model);
        cache.ToArray().ShouldNotBeNull().ShouldNotBeEmpty();

        _output.WriteLine(
            string.Join(" ", cache.ToArray().Select((b, i) => $"{i}:{b}"))
        );

        var copyModel = SerializerModel.Deserialize<SimpleModel>(cache);

        copyModel.ShouldNotBeNull();
        copyModel.String1.ShouldBe(model.String1);
        copyModel.String2.ShouldBe(model.String2);
        copyModel.String3.ShouldNotBe(model.String3);
    }


    [Fact]
    public void SerializerVoidDataTest()
    {
        var model = new SimpleModel()
        {
            String1 = null!,
            String2 = null!,
            String3 = "String3"
        };

        var cache = SerializerModel.Serialize(model);
        cache.ToArray().ShouldNotBeNull().ShouldNotBeEmpty();

        _output.WriteLine(
            string.Join(" ", cache.ToArray().Select((b, i) => $"{i}:{b}"))
        );

        var copyModel = SerializerModel.Deserialize<SimpleModel>(cache);

        copyModel.ShouldNotBeNull();
        copyModel.String1.ShouldBe(model.String1);
        copyModel.String2.ShouldBe(model.String2);
    }

    [Fact]
    public void SerializerEmptyDataTest()
    {
        var model = new SimpleModel()
        {
            String1 = string.Empty,
            String2 = string.Empty,
            String3 = "String3"
        };

        var cache = SerializerModel.Serialize(model);
        cache.ToArray().ShouldNotBeNull().ShouldNotBeEmpty();

        _output.WriteLine(
            string.Join(" ", cache.ToArray().Select((b, i) => $"{i}:{b}"))
        );

        var copyModel = SerializerModel.Deserialize<SimpleModel>(cache);

        copyModel.ShouldNotBeNull();
        copyModel.String1.ShouldBe(model.String1);
        copyModel.String2.ShouldBe(model.String2);
    }

    [Theory, AutoData]
    public void SerializerAutoDataTest1(string test1, string test2)
    {
        var model = new SimpleModel
        {
            String1 = test1,
            String2 = test2,
            String3 = "String3"
        };

        var cache = SerializerModel.Serialize(model);
        cache.ToArray().ShouldNotBeNull().ShouldNotBeEmpty();

        var copyModel = SerializerModel.Deserialize<SimpleModel>(cache);

        copyModel.ShouldNotBeNull();
        copyModel.String1.ShouldBe(model.String1);
        copyModel.String2.ShouldBe(model.String2);
    }

    [Theory, AutoData]
    public void SerializerAutoDataTest2(SimpleModel model)
    {
        var cache = SerializerModel.Serialize(model);
        cache.ToArray().ShouldNotBeNull().ShouldNotBeEmpty();

        _output.WriteLine(
            string.Join(" ", cache.ToArray().Select((b, i) => $"{i}:{b}"))
        );

        var copyModel = SerializerModel.Deserialize<SimpleModel>(cache);

        copyModel.ShouldNotBeNull();
        copyModel.String1.ShouldBe(model.String1);
        copyModel.String2.ShouldBe(model.String2);
    }

    [Fact]
    public void CloneDataTest()
    {
        var model = new SimpleModel()
        {
            String1 = "String1",
            String2 = "String2",
            String3 = "String3"
        };

        var copyModel = SerializerModel.Clone(model);

        copyModel.ShouldNotBeNull();
        copyModel.String1.ShouldBe(model.String1);
        copyModel.String2.ShouldBe(model.String2);
    }

    [Fact]
    public void SerializerCollectionsTest()
    {
        var idClass = SerializerModel.GetIdClass<SimpleModel>();

        SerializerModel.Register<SimpleModel>();

        var model = new SimpleModel()
        {
            String1 = "String1",
            String2 = "String2",
        };
        object objectModel = model;

        var cache = SerializerModel.Serialize(idClass, objectModel);
        cache.ToArray().ShouldNotBeNull().ShouldNotBeEmpty();

        _output.WriteLine(
            string.Join(" ", cache.ToArray().Select((b, i) => $"{i}:{b}"))
        );

        var copyModel = (SimpleModel?)SerializerModel.Deserialize(idClass, cache);

        copyModel.ShouldNotBeNull();
        copyModel.String1.ShouldBe(model.String1);
        copyModel.String2.ShouldBe(model.String2);
    }

    [Fact]
    public void SerializerCollectionsTypeTest()
    {
        var idClass = SerializerModel.GetIdClass(typeof(SimpleModel));

        SerializerModel.Register<SimpleModel>();

        var model = new SimpleModel()
        {
            String1 = "String1",
            String2 = "String2",
        };
        object objectModel = model;

        var cache = SerializerModel.Serialize(idClass, objectModel);
        cache.ToArray().ShouldNotBeNull().ShouldNotBeEmpty();

        _output.WriteLine(
            string.Join(" ", cache.ToArray().Select((b, i) => $"{i}:{b}"))
        );

        var copyModel = (SimpleModel?)SerializerModel.Deserialize(idClass, cache);

        copyModel.ShouldNotBeNull();
        copyModel.String1.ShouldBe(model.String1);
        copyModel.String2.ShouldBe(model.String2);
    }

    [Fact]
    public void SerializerCollectionsType2Test()
    {
        SerializerModel.Register<SimpleModel>();
        Type type = typeof(SimpleModel);

        var idClass = SerializerModel.GetIdClass(type);

        var model = new SimpleModel()
        {
            String1 = "String1",
            String2 = "String2",
        };
        object objectModel = model;

        var cache = SerializerModel.Serialize(idClass, objectModel);
        cache.ToArray().ShouldNotBeNull().ShouldNotBeEmpty();

        _output.WriteLine(
            string.Join(" ", cache.ToArray().Select((b, i) => $"{i}:{b}"))
        );

        var copyModel = (SimpleModel?)SerializerModel.Deserialize(idClass, cache);

        copyModel.ShouldNotBeNull();
        copyModel.String1.ShouldBe(model.String1);
        copyModel.String2.ShouldBe(model.String2);
    }
}
