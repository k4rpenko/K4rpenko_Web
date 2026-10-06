using Core.Models;
using Telegram.Bot;

namespace TG.logic;

public interface ISelect
{ 
    
    
    ////////////////// Post //////////////////

    Task AddPostToBd(
            ITelegramBotClient bot,
            long chatId,
            string socialNetwork,
            PostState state,
            CancellationToken cancellationToken);

    Task UpdatePost(ITelegramBotClient bot, long chatId, PostState state,
        CancellationToken cancellationToken);

    Task<List<Post>> GetPostFromBd();

    Task<Post> GetPostById(string postId);

    Task<bool> DaletePostById(string postId);

    
    ////////////////// Project //////////////////

    Task<List<Projects>> GetProjectFromBd();

    Task AddProjectToBd(
        ITelegramBotClient bot,
        long chatId,
        ProjectState state,
        CancellationToken cancellationToken);

    Task UpdateProject(ITelegramBotClient bot, long chatId, ProjectState state,
        CancellationToken cancellationToken);

    Task<Projects> GetProjectById(string postId);

    Task<bool> DaleteProjectById(string postId);

}