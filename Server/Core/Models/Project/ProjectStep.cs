namespace Core.Models;

public enum ProjectStep
{
    name,
    description,
    image,
    service,
    url,
    tools
}

public enum ProjectEditStep
{
    SelectField,
    Name,
    Description,
    Progress,
    Service,
    Image,
    Url,
    Tools
}

public enum ProjectType
{
    create,
    settings
}