using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
namespace TG.logic;
public class Сommands : ICommands
{
    private readonly IDesign _design;
    private readonly IButtons _buttons;
    public Сommands(IDesign design,  IButtons buttons)
    {
        _design = design;
        _buttons = buttons;
    }

    public async Task ShowPostsMenu(ITelegramBotClient bot, long chatId, CancellationToken cancellationToken)
    {
        var keyboard = _buttons.GetTipeActionsPost();

        await bot.SendMessage(
            chatId,
            "📝 Керування постами:",
            replyMarkup: keyboard,
            cancellationToken: cancellationToken);
    }

    public async Task ShowProjectsMenu(ITelegramBotClient bot, long chatId, CancellationToken cancellationToken)
    {
        var keyboard = _buttons.GetTipeActionsProject();

        await bot.SendMessage(
            chatId,
            "📝 Керування проектами:",
            replyMarkup: keyboard,
            cancellationToken: cancellationToken);
    }

    public async Task<List<int>> ShowPostList(
        ITelegramBotClient bot,
        long chatId,
        ISelect select,
        CancellationToken cancellationToken)
    {
        var messageIds = new List<int>();

        var posts = await select.GetPostFromBd();

        if (posts.Count == 0) await bot.SendMessage(chatId, "😞 У вас немає постів", cancellationToken: cancellationToken);

        foreach (var post in posts)
        {
            var text = await _design.ShowPost(post);

            var keyboard = _buttons.GetSettingActionsPost(
                post.Id.ToString());

            var message = await bot.SendMessage(
                chatId,
                text,
                parseMode: ParseMode.Html,
                replyMarkup: keyboard,
                cancellationToken: cancellationToken);

            messageIds.Add(message.Id);
        }

        return messageIds;
    }

    public async Task<List<int>> ShowProjectList(
        ITelegramBotClient bot,
        long chatId,
        ISelect select,
        CancellationToken cancellationToken)
    {
        var messageIds = new List<int>();
        
        var projects = await select.GetProjectFromBd();
        
        if (projects.Count == 0) await bot.SendMessage(chatId, "😞 У вас немає проектів", cancellationToken: cancellationToken);

        foreach (var data in projects)
        {
            var text = await _design.ShowProject(data);

            var keyboard = _buttons.GetSettingActionsProject(
                data.Id.ToString());

            var message = await bot.SendMessage(
                chatId,
                text,
                parseMode: ParseMode.Html,
                replyMarkup: keyboard,
                cancellationToken: cancellationToken);
            
            messageIds.Add(message.Id);
        }
        
        return messageIds;
    }

    public async Task<List<int>> ShowProjectImageList(
        ITelegramBotClient bot,
        long chatId,
        string projectId,
        ISelect select,
        CancellationToken cancellationToken)
    {
        var messageIds = new List<int>();

        var project = await select.GetProjectById(projectId);

        if (project == null)
        {
            await bot.SendMessage(
                chatId,
                "😞 Не вдалося знайти проєкт",
                cancellationToken: cancellationToken);

            return messageIds;
        }

        if (project.Images == null || project.Images.Count == 0)
        {
            await bot.SendMessage(
                chatId,
                "😞 У проєкті немає фотографій",
                cancellationToken: cancellationToken);

            return messageIds;
        }

        for (var i = 0; i < project.Images.Count; i++)
        {
            var imageUrl = project.Images[i];

            var keyboard = new InlineKeyboardMarkup(
            [
                [
                    InlineKeyboardButton.WithCallbackData(
                        "🗑 Видалити фото",
                        $"project:image:delete:{i}")
                ]
            ]);

            var message = await bot.SendMessage(
                chatId,
                $"🖼 <b>Фото #{i + 1}</b>\n\n" +
                $"🔗 <a href=\"{imageUrl}\">Відкрити зображення</a>",
                parseMode: ParseMode.Html,
                replyMarkup: keyboard,
                cancellationToken: cancellationToken);

            messageIds.Add(message.Id);
        }

        return messageIds;
    }
}