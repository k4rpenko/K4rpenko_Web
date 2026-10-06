using Core.Models;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace TG.logic;

public interface IHandle
{
    Task HandleMessage(
        ITelegramBotClient bot,
        Update update,
        string text,
        PhotoSize? image,
        CancellationToken cancellationToken);

    Task HandleCallback(
        ITelegramBotClient bot,
        CallbackQuery callback,
        CancellationToken cancellationToken);
}