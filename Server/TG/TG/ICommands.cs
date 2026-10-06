using Telegram.Bot;

namespace TG.logic;

public interface ICommands
{
    Task ShowPostsMenu(ITelegramBotClient bot, long chatId, CancellationToken cancellationToken);
    Task ShowProjectsMenu(ITelegramBotClient bot, long chatId, CancellationToken cancellationToken);
    
    Task<List<int>> ShowProjectList(
        ITelegramBotClient bot,
        long chatId,
        ISelect select,
        CancellationToken cancellationToken);
    
    Task<List<int>> ShowProjectImageList(
        ITelegramBotClient bot,
        long chatId,
        string projectId,
        ISelect select,
        CancellationToken cancellationToken);

    Task<List<int>> ShowPostList(
        ITelegramBotClient bot,
        long chatId,
        ISelect select,
        CancellationToken cancellationToken);
}