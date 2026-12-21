using BasicSchoolSystem.Infrastructure.Persistence;

namespace BasicSchoolSystem.Infrastructure.Tests.Persistence;

[TestFixture]
[Category("SchemaScripts")]
public class SchemaScriptsTests
{
    private const string ScriptsNamespace = "BasicSchoolSystem.Infrastructure.Persistence.Scripts.";

    [TestCase("001_create_lookup_tables.sql", Category = "SchemaScripts")]
    [TestCase("002_seed_lookup_tables.sql", Category = "SchemaScripts")]
    [TestCase("003_create_course.sql", Category = "SchemaScripts")]
    public void InfrastructureAssembly_EmbedsSchemaScript(string scriptFileName)
    {
        // Arrange
        var infrastructureAssembly = typeof(SqliteConnectionFactory).Assembly;

        // Act
        var resourceNames = infrastructureAssembly.GetManifestResourceNames();

        // Assert
        Assert.That(resourceNames, Does.Contain(ScriptsNamespace + scriptFileName));
    }
}
