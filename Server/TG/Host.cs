using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using TG.logic;

namespace TG;

public class TelegramBotService : BackgroundService
{
    private readonly TelegramBotClient _bot;
    private readonly HashSet<string> _botIds = new();
    private readonly IHandle _handle;

    public TelegramBotService(
        IConfiguration configuration,
        IServiceScopeFactory scopeFactory,
        IHandle handle)
    {
        _handle = handle;
        
        var token = configuration["TG:Key"]
                    ?? throw new InvalidOperationException(
                        "Telegram bot token is not configured.");

        var ids = configuration["Tg:WhiteKey"]
                  ?? throw new InvalidOperationException(
                      "Telegram bot id is not configured.");

        _bot = new TelegramBotClient(token);

        _botIds.Add(ids);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await _bot.SetMyCommands(
            [
                new BotCommand
                {
                    Command = "start",
                    Description = "Запустити бота"
                },
                new BotCommand
                {
                    Command = "statistic",
                    Description = "Статистика"
                },
                new BotCommand
                {
                    Command = "posts",
                    Description = "Пости"
                },
                new BotCommand
                {
                    Command = "projects",
                    Description = "Проекти"
                }
            ],
            cancellationToken: stoppingToken);

        _bot.StartReceiving(
            UpdateHandler,
            ErrorHandler,
            cancellationToken: stoppingToken);
    }

    private async Task UpdateHandler( ITelegramBotClient bot, Update update, CancellationToken cancellationToken)
    {
        
        if (update.CallbackQuery is { } callback)
        {
            var userId = callback.From.Id.ToString();

            if (!_botIds.Contains(userId)) return;
            
            var message = callback.Message;

            if (message is null) return;
        

            
            await _handle.HandleCallback( bot, callback, cancellationToken);
            
            return;
        }
        
        if (update.Message is { } data)
        {
            var userId = data.From?.Id.ToString();

            if (userId is null || !_botIds.Contains(userId)) return;
            
            var text = data.Text ?? data.Caption ?? string.Empty;
            var image = data.Photo?.LastOrDefault();

            await _handle.HandleMessage(bot, update, text, image, cancellationToken);
        }
    }

    private Task ErrorHandler( ITelegramBotClient bot, Exception error, CancellationToken cancellationToken)
    {
        Console.WriteLine($"Telegram error: {error}");

        return Task.CompletedTask;
    }



}