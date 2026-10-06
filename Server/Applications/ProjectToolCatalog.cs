namespace Applications;

public static class ProjectToolCatalog
{
    public static IReadOnlyList<(string Id, string Name)> Items { get; } =
        Array.AsReadOnly(new (string Id, string Name)[]
        {
            ("csharp", "C#"),
            ("dotnet", ".NET"),
            ("dotnet-framework", ".NET Framework"),
            ("aspnet", "ASP.NET"),
            ("aspnet-core", "ASP.NET Core"),
            ("ef-core", "Entity Framework Core"),
            ("ef", "Entity Framework"),
            ("postgresql", "PostgreSQL"),
            ("mssql", "Microsoft SQL Server"),
            ("mysql", "MySQL"),
            ("mongodb", "MongoDB"),
            ("redis", "Redis"),
            ("kafka", "Apache Kafka"),
            ("docker", "Docker"),
            ("typescript", "TypeScript"),
            ("angular", "Angular"),
            ("angularjs", "AngularJS"),
            ("react", "React.js"),
            ("nextjs", "Next.js"),
            ("nodejs", "Node.js"),
            ("python", "Python"),
            ("cpp", "C++")
        });
}