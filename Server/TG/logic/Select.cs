using Applications;
using Core.Models;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Types;
using TG.logic;
using System.Net;
using Telegram.Bot.Types.Enums;

namespace TG.Actions;

public class Select : ISelect
{
    private readonly IServiceScopeFactory _scopeFactory;

    public Select(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    
    
    
    ////////////////// Post //////////////////
    
    public async Task AddPostToBd(
        ITelegramBotClient bot,
        long chatId,
        string socialNetwork,
        PostState state,
        CancellationToken cancellationToken)
    {
        state.SocialNetwork = socialNetwork;

        var newPost = new Post
        {
            Title = state.Title,
            Content = state.Content,
            Url = state.Url,
            Image = state.Image,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            Platform = state.SocialNetwork
        };

        await WithScope(async services =>
        {
            var postService = services.GetRequiredService<IPostService>();

            await postService.Add(newPost);

            return true;
        });

        var image = string.IsNullOrWhiteSpace(state.Image)
            ? "Пропущено"
            : state.Image;

        await bot.SendMessage(
            chatId,
            $"✅ <b>Пост успішно додано!</b>\n\n" +
            $"📝 <b>{WebUtility.HtmlEncode(state.Title)}</b>\n\n" +
            $"💬 {WebUtility.HtmlEncode(state.Content)}\n\n" +
            $"🌐 <b>Платформа:</b> {WebUtility.HtmlEncode(state.SocialNetwork)}\n" +
            $"🖼 <b>Зображення:</b> {WebUtility.HtmlEncode(image)}",
            parseMode: ParseMode.Html,
            cancellationToken: cancellationToken);
    }

    public async Task UpdatePost(ITelegramBotClient bot, long chatId, PostState state, CancellationToken cancellationToken)
    {
        var updatePost = new Post
        {
            Id = (Guid)state.PostId,
            Title = state.Title,
            Content = state.Content,
            Url = state.Url,
            Image = state.Image,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            Platform = state.SocialNetwork
        };
        
        await WithScope(async services =>
        {
            var postService = services.GetRequiredService<IPostService>();

            await postService.Update(updatePost);

            return true;
        });

    }

    public async Task<List<Post>> GetPostFromBd()
    {
        return await WithScope(async services =>
        {
            var postService = services.GetRequiredService<IPostService>();

            return await postService.Get();
        });
    }

    public async Task<Post> GetPostById(string postId)
    {
        return await WithScope(async services =>
        {
            var postService = services.GetRequiredService<IPostService>();

            return await postService.GetById(postId);
        });
    }
    
    public async Task<bool> DaletePostById(string postId)
    {
        return await WithScope(async services =>
        {
            var postService = services.GetRequiredService<IPostService>();

            return await postService.Delete(postId);
        });
    }

    
    
    
    ////////////////// Project //////////////////

    public async Task<List<Projects>> GetProjectFromBd()
    {
        return await WithScope(async services =>
        {
            var projectsService = services.GetRequiredService<IProjectsService>();

            return await projectsService.Get();
        });
    }
    
    public async Task AddProjectToBd(
        ITelegramBotClient bot,
        long chatId,
        ProjectState state,
        CancellationToken cancellationToken)
    {
        var newProject = new Projects
        {
            Name = state.Name,
            Description = state.Description,
            Images = state.Images,
            Url = state.Url,
            Tools = state.Tools.ToList(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            progress = 0
        };

        await WithScope(async services =>
        {
            var Service = services.GetRequiredService<IProjectsService>();

            await Service.Add(newProject);

            return true;
        });
        

        var image = state.Images.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(image))
        {
            image = "Пропущено";
        }

        await bot.SendMessage(
            chatId,
            $"✅ <b>Проєкт успішно додано!</b>\n\n" +
            $"🚀 <b>{WebUtility.HtmlEncode(state.Name)}</b>\n\n" +
            $"📖 {WebUtility.HtmlEncode(state.Description)}\n\n" +
            $"🔗 <b>GitHub:</b> {WebUtility.HtmlEncode(state.Url)}\n" +
            $"🧰 <b>Інструменти:</b> {WebUtility.HtmlEncode(state.Tools.Count == 0 ? "Не вибрано" : string.Join(", ", state.Tools.OrderBy(x => x)))}\n" +
            $"🖼 <b>Зображення:</b> {WebUtility.HtmlEncode(image)}",
            parseMode: ParseMode.Html,
            cancellationToken: cancellationToken);
    }
    
    public async Task UpdateProject(ITelegramBotClient bot, long chatId, ProjectState state, CancellationToken cancellationToken)
    {
        var newProject = new Projects
        {
            Id = state.ProjectId,
            Name = state.Name,
            Description = state.Description,
            Images = state.Images,
            Url = state.Url,
            Tools = state.Tools.ToList(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            progress = state.Progress
        };
        
        await WithScope(async services =>
        {
            var postService = services.GetRequiredService<IProjectsService>();

            await postService.Update(newProject);

            return true;
        });
    }

    public async Task<Projects> GetProjectById(string postId)
    {
        return await WithScope(async services =>
        {
            var Service = services.GetRequiredService<IProjectsService>();

            return await Service.GetById(postId);
        });
    }
    
    public async Task<bool> DaleteProjectById(string postId)
    {
        return await WithScope(async services =>
        {
            var postService = services.GetRequiredService<IProjectsService>();

            return await postService.Delete(postId);
        });
    }


    private async Task<T> WithScope<T>(Func<IServiceProvider, Task<T>> action)
    {
        using var scope = _scopeFactory.CreateScope();

        return await action(scope.ServiceProvider);
    }
}