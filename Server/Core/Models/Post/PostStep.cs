namespace Core.Models;

public enum PostStep
{
    title,
    content,
    image,
    social_network,
    url
}

public enum PostEditStep
{
    SelectField,
    Title,
    Content,
    Image,
    Platform,
    Confirm,
    Url
}

public enum PostType
{
    create,
    settings
}
