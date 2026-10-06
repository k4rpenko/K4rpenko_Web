using Core.Models;
using Core.S3;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace TG.logic;

public class Handle : IHandle
{

    private readonly ICommands _commands;
    private readonly IButtons _buttons;
    private readonly ISelect _select;
    private readonly IFileStorage _fileStorage; 
    
    private readonly Dictionary<long, PostState> _postStates = new();
    private readonly Dictionary<long, ProjectState> _projectStates = new();
    private readonly Dictionary<long, List<int>> _ListMessages = new();
    

    public Handle(ICommands commands, IButtons buttons, ISelect select, IFileStorage fileStorage)
    {
        _commands = commands;
        _buttons = buttons;
        _select = select;
        _fileStorage = fileStorage;
    }
    
    public async Task HandleMessage(
        ITelegramBotClient bot, 
        Update update, 
        string text, 
        PhotoSize? image,
        CancellationToken cancellationToken)
    {
        var chatId = update.Message!.Chat.Id;

        if (_postStates.TryGetValue(chatId, out var state))
        {
            if (state.Type == PostType.create) await HandlePostCreation(bot, chatId, text, state, cancellationToken);
            else await HandlePostSettings(bot, chatId, text, state, cancellationToken);
            
            return;
        }
        else if (_projectStates.TryGetValue(chatId, out var data))
        {
            if (data.Type == ProjectType.create)
            {
                if (data.Step == ProjectStep.url)
                {
                    data.Url = text;

                    data.Step = ProjectStep.tools;
                    await ShowProjectTools(bot, chatId, data, cancellationToken);
                }
                else
                {
                    await HandleProjectCreation(
                        bot,
                        chatId,
                        text,
                        image,
                        data,
                        cancellationToken);
                }
            }
            else
            {
                await HandleProjectSettings(
                    bot,
                    chatId,
                    text,
                    image,
                    data,
                    cancellationToken);
            }

            return;
        }

        switch (text.Split(' ')[0].ToLower())
        {
            case "/start":
                await bot.SendMessage(
                    chatId,
                    "👋 Вітаю! Обери дію:",
                    cancellationToken: cancellationToken);
                break;

            case "/posts":
                _postStates.Remove(chatId);
                _projectStates.Remove(chatId);
                await _commands.ShowPostsMenu(
                    bot,
                    chatId,
                    cancellationToken);
                break;

            case "/projects":
                _postStates.Remove(chatId);
                _projectStates.Remove(chatId);
                await _commands.ShowProjectsMenu(
                    bot,
                    chatId,
                    cancellationToken);
                break;
        }
    }

    public async Task HandleCallback(
        ITelegramBotClient bot,
        CallbackQuery callback,
        CancellationToken cancellationToken)
    {
        await bot.AnswerCallbackQuery(
            callback.Id,
            cancellationToken: cancellationToken);

        var chatId = callback.Message!.Chat.Id;

        if (callback.Data!.StartsWith("post") || callback.Data == "posts")
        {
            await HandlePostCallback(
                bot,
                callback.Data,
                chatId,
                cancellationToken);

            return;
        }

        if (callback.Data.StartsWith("project") || callback.Data == "projects")
        {
            await HandleProjectCallback(
                bot,
                callback.Data,
                chatId,
                callback.Message.Id,
                cancellationToken);
        }
    }
    
    private async Task HandlePostCallback(
        ITelegramBotClient bot,
        string data,
        long chatId,
        CancellationToken cancellationToken)
    {
        switch (data)
        {
            case "post":
                await _commands.ShowPostsMenu(
                    bot,
                    chatId,
                    cancellationToken);
                break;

            case "post:add":
                _postStates[chatId] = new PostState
                {
                    Step = PostStep.title,
                    Type = PostType.create
                };

                await bot.SendMessage(
                    chatId,
                    "Напиши свій Title:",
                    cancellationToken: cancellationToken);

                break;

            case "post:skip:image":

                if (_postStates.TryGetValue(chatId, out var postState))
                {
                    postState.Image = null;
                    postState.Step = PostStep.social_network;

                    await bot.SendMessage(
                        chatId,
                        "Вибери соціальну мережу:",
                        replyMarkup: _buttons.GetSocialNetworkKeyboard(),
                        cancellationToken: cancellationToken);
                }

                break;

            case string value when value.StartsWith("post:social:"):
                
                var socialNetwork_data = value["post:social:".Length..];

                await AddPost(
                    bot,
                    chatId,
                    socialNetwork_data,
                    cancellationToken);

                break;
            
            case "post:list":

                await bot.SendMessage(
                    chatId,
                    "📋 Список постів",
                    cancellationToken: cancellationToken);

                var messageIds = await _commands.ShowPostList(
                    bot,
                    chatId,
                    _select,
                    cancellationToken);

                _ListMessages[chatId] = messageIds;

                break;
            
            case string value when value.StartsWith("post:delete:"):
            {
                await DeleteList(
                    bot,
                    chatId,
                    cancellationToken);
                
                var idPost = value["post:delete:".Length..];
                
                var res = await _select.DaletePostById(idPost);

                if (!res)
                {
                    await bot.SendMessage(
                        chatId,
                        "❌ Не вдалось видалити пост",
                        cancellationToken: cancellationToken);
                }
                else
                {
                    await bot.SendMessage(
                        chatId,
                        "✅ пост видаленно",
                        cancellationToken: cancellationToken);
                }
                
                break;
            }
                        
            case string value when value.StartsWith("post:edit:social:"):
            {
                var socialNetwork =
                    value["post:edit:social:".Length..];

                if (!_postStates.TryGetValue(chatId, out var state))
                    break;

                state.SocialNetwork = socialNetwork;
                state.EditStep = PostEditStep.SelectField;

                await ShowPostEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;
            }
            
            case string value when value.StartsWith("post:edit:") && value.EndsWith(":save"):
            {
                if (!_postStates.TryGetValue(chatId, out var state))
                    break;

                await _select.UpdatePost(
                    bot,
                    chatId,
                    state,
                    cancellationToken);

                _postStates.Remove(chatId);

                await bot.SendMessage(
                    chatId,
                    "✅ Пост збережено!",
                    cancellationToken: cancellationToken);

                break;
            }
            
            case string value when value.StartsWith("post:edit:") && value.EndsWith(":cancel"):
            {
                _postStates.Remove(chatId);

                await bot.SendMessage(
                    chatId,
                    "❌ Редагування скасовано.",
                    cancellationToken: cancellationToken);

                break;
            }
            
            case string value when value.StartsWith("post:edit:") && value.Contains(":field:"):
            {
                var parts = value.Split(':');

                var field = parts[3];

                if (!_postStates.TryGetValue(chatId, out var state))
                    break;

                state.EditStep = field switch
                {
                    "title" => PostEditStep.Title,
                    "content" => PostEditStep.Content,
                    "url" => PostEditStep.Url,
                    "image" => PostEditStep.Image,
                    "social" => PostEditStep.Platform,
                    _ => throw new ArgumentException($"Unknown edit field: {field}")
                };

                switch (state.EditStep)
                {
                    case PostEditStep.Title:
                        await bot.SendMessage(
                            chatId,
                            "Напиши новий Title:",
                            cancellationToken: cancellationToken);
                        break;

                    case PostEditStep.Content:
                        await bot.SendMessage(
                            chatId,
                            "Напиши новий Content:",
                            cancellationToken: cancellationToken);
                        break;
                    
                    case PostEditStep.Url:
                        await bot.SendMessage(
                            chatId,
                            "Напиши новий Url:",
                            cancellationToken: cancellationToken);
                        break;


                    case PostEditStep.Image:
                        await bot.SendMessage(
                            chatId,
                            "Надішли нове фото або URL:",
                            cancellationToken: cancellationToken);
                        break;

                    case PostEditStep.Platform:
                        await bot.SendMessage(
                            chatId,
                            "Вибери соціальну мережу:",
                            replyMarkup: _buttons.GetEditSocialNetworkKeyboard(),
                            cancellationToken: cancellationToken);
                        break;
                }

                break;
            }
            
            case string value when value.StartsWith("post:edit:"):
                
                await DeleteList(
                    bot,
                    chatId,
                    cancellationToken);
                
                var idString = value["post:edit:".Length..];

                var post = await _select.GetPostById(idString);

                post.Id = new Guid(idString);

                
                
                if (post == null)
                {
                    await bot.SendMessage(
                        chatId,
                        "❌ Пост не знайдено.",
                        cancellationToken: cancellationToken);

                    break;
                }

                _postStates[chatId] = new PostState
                {
                    PostId = post.Id,
                    Title = post.Title,
                    Content = post.Content,
                    Url = post.Url,
                    Image = post.Image,
                    SocialNetwork = post.Platform,

                    Type = PostType.settings,
                    EditStep = PostEditStep.SelectField
                };

                await ShowPostEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;

            
        }
    }
    
    private async Task HandleProjectCallback(
        ITelegramBotClient bot,
        string data,
        long chatId,
        int messageId,
        CancellationToken cancellationToken)
    {
        switch (data)
        {
            case "project:edit:field:tools":
            {
                if (!_projectStates.TryGetValue(chatId, out var state)
                    || state.Type != ProjectType.settings)
                    break;

                state.EditStep = ProjectEditStep.Tools;
                await ShowProjectTools(bot, chatId, state, cancellationToken);
                break;
            }

            case string value when value.StartsWith("project:tool:"):
            {
                if (!TryGetToolsState(chatId, messageId, out var state))
                    break;

                var toolId = value["project:tool:".Length..];
                var tool = ProjectToolCatalog.Items.FirstOrDefault(x => x.Id == toolId);
                if (tool.Name is null)
                    break;

                if (!state.Tools.Add(tool.Name))
                    state.Tools.Remove(tool.Name);

                await bot.EditMessageReplyMarkup(
                    chatId,
                    messageId,
                    replyMarkup: _buttons.GetProjectToolsKeyboard(state.Tools),
                    cancellationToken: cancellationToken);
                break;
            }

            case "project:tools:done":
            {
                if (!TryGetToolsState(chatId, messageId, out var state))
                    break;

                if (state.Type == ProjectType.create)
                {
                    await _select.AddProjectToBd(bot, chatId, state, cancellationToken);
                    _projectStates.Remove(chatId);
                }
                else
                {
                    state.EditStep = ProjectEditStep.SelectField;
                    state.ToolsMessageId = null;
                    await ShowProjectEditMenu(bot, chatId, cancellationToken);
                }

                await bot.EditMessageReplyMarkup(
                    chatId,
                    messageId,
                    replyMarkup: null,
                    cancellationToken: cancellationToken);
                break;
            }

            case "project":

                await _commands.ShowProjectsMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;


            case "project:add":

                _projectStates[chatId] = new ProjectState
                {
                    Step = ProjectStep.name,
                    Type = ProjectType.create
                };

                await bot.SendMessage(
                    chatId,
                    "Напиши свій Name:",
                    cancellationToken: cancellationToken);

                break;


            case "project:skip:image":

                if (_projectStates.TryGetValue(chatId, out var projectState))
                {
                    projectState.Images.Clear();
                    projectState.Step = ProjectStep.url;

                    await bot.SendMessage(
                        chatId,
                        "Вставте URL адресу вашого GitHub проекту:",
                        cancellationToken: cancellationToken);
                }

                break;
            
            case "project:image:add":
                await bot.SendMessage(
                    chatId,
                    "🖼 Надішли наступне зображення:",
                    cancellationToken: cancellationToken
                );
                
                break;
            
            case "project:image:edit:add":
                if (!_projectStates.TryGetValue(chatId, out var state_add))
                    break;

                state_add.EditStep = ProjectEditStep.Image;

                await bot.SendMessage(
                    chatId,
                    "🖼 Надішли фотографію:",
                    cancellationToken: cancellationToken);
                
                break;

            case "project:image:done":
                if (_projectStates.TryGetValue(chatId, out var projectState_done))
                {
                    projectState_done.Step = ProjectStep.url;

                    await bot.SendMessage(
                        chatId,
                        "🔗 Введи URL GitHub проєкту:",
                        cancellationToken: cancellationToken
                    );
                }
                break;
            
            case "project:image:delete":
                if (!_projectStates.TryGetValue(chatId, out var state_image_edit))
                    break;
                
                await bot.SendMessage(
                    chatId,
                    "🖼 Список фото",
                    cancellationToken: cancellationToken);

                var messageIds_image = await _commands.ShowProjectImageList(
                    bot,
                    chatId,
                    state_image_edit.ProjectId.ToString(),
                    _select,
                    cancellationToken);
                
                _ListMessages[chatId] = messageIds_image;
                
                
                break;
            
            case string value when value.StartsWith($"project:image:delete:"):
                await DeleteList(
                    bot,
                    chatId,
                    cancellationToken);
                
                var idImage = value["project:image:delete:".Length..];
                
                if (!_projectStates.TryGetValue(chatId, out var state_image_delete))
                    break;

                state_image_delete.EditStep = ProjectEditStep.SelectField;

                int img_id = Convert.ToInt32(idImage);

                _fileStorage.DeleteAsync(state_image_delete.Images[img_id]);
                
                state_image_delete.Images.RemoveAt(img_id);
                
                await _select.UpdateProject(
                    bot,
                    chatId,
                    state_image_delete,
                    cancellationToken);
                
                await bot.SendMessage(
                    chatId,
                    "✅ Фото видаленно",
                    cancellationToken: cancellationToken);
                
                await ShowProjectEditMenu(
                    bot,
                    chatId,
                    cancellationToken);
                
                break;

            case "project:image:exit":
                if (!_projectStates.TryGetValue(chatId, out var state_exit))
                    break;

                state_exit.EditStep = ProjectEditStep.SelectField;

                await ShowProjectEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;
            
            case "project:list":

                await bot.SendMessage(
                    chatId,
                    "📋 Список проектів",
                    cancellationToken: cancellationToken);

                var messageIds = await _commands.ShowProjectList(
                    bot,
                    chatId,
                    _select,
                    cancellationToken);
                
                _ListMessages[chatId] = messageIds;

                break;
            
            case string value when value.StartsWith("project:delete:"):
            {
                await DeleteList(
                    bot,
                    chatId,
                    cancellationToken);
                
                var idPost = value["project:delete:".Length..];
                
                var res = await _select.DaleteProjectById(idPost);

                if (!res)
                {
                    await bot.SendMessage(
                        chatId,
                        "❌ Не вдалось видалити проект",
                        cancellationToken: cancellationToken);
                }
                else
                {
                    await bot.SendMessage(
                        chatId,
                        "✅ проект видаленно",
                        cancellationToken: cancellationToken);
                }
                
                break;
            }

            case string value when
                value.StartsWith("project:edit:")
                && value.Contains(":field:"):
            {
                var field = value.Split(':').Last();

                if (!_projectStates.TryGetValue(chatId, out var state))
                    break;

                state.EditStep = field switch
                {
                    "name" => ProjectEditStep.Name,
                    "description" => ProjectEditStep.Description,
                    "service" => ProjectEditStep.Service,
                    "progress" => ProjectEditStep.Progress,
                    "image" => ProjectEditStep.Image,
                    
                    "url" => ProjectEditStep.Url,

                    _ => throw new ArgumentException(
                        $"Unknown edit field: {field}")
                };

                switch (state.EditStep)
                {
                    case ProjectEditStep.Name:

                        await bot.SendMessage(
                            chatId,
                            "Напиши новий Name:",
                            cancellationToken: cancellationToken);

                        break;


                    case ProjectEditStep.Description:

                        await bot.SendMessage(
                            chatId,
                            "Напиши новий Description:",
                            cancellationToken: cancellationToken);

                        break;


                    case ProjectEditStep.Image:

                        await bot.SendMessage(
                            chatId,
                            $"Виберіть опцію\n",
                            replyMarkup: _buttons.SettingsProjectImage(),
                            cancellationToken: cancellationToken
                        );

                        break;
                    
                    case ProjectEditStep.Progress:

                        await bot.SendMessage(
                            chatId,
                            "Надішли свій прогрес:",
                            cancellationToken: cancellationToken);

                        break;

                    case ProjectEditStep.Url:

                        await bot.SendMessage(
                            chatId,
                            "Напиши новий URL:",
                            cancellationToken: cancellationToken);

                        break;
                }

                break;
            }


            case string value when value.StartsWith("project:edit:") && value.EndsWith(":save"):
            {
                if (!_projectStates.TryGetValue(chatId, out var state))
                    break;

                await _select.UpdateProject(
                    bot,
                    chatId,
                    state,
                    cancellationToken);

                _projectStates.Remove(chatId);

                await bot.SendMessage(
                    chatId,
                    "✅ Проект збережено!",
                    cancellationToken: cancellationToken);

                break;
            }


            case string value when value.StartsWith("project:edit:") && value.EndsWith(":cancel"):
            {
                _projectStates.Remove(chatId);

                await bot.SendMessage(
                    chatId,
                    "❌ Редагування проекту скасовано.",
                    cancellationToken: cancellationToken);

                _projectStates.Remove(chatId);
                break;
            }


            case string value when value.StartsWith("project:edit:"):
            {
                await DeleteList(
                    bot,
                    chatId,
                    cancellationToken);
                
                var idString = value["project:edit:".Length..];

                var project = await _select.GetProjectById(idString);

                if (project == null)
                {
                    await bot.SendMessage(
                        chatId,
                        "❌ Проект не знайдено.",
                        cancellationToken: cancellationToken);

                    break;
                }

                _projectStates[chatId] = new ProjectState
                {
                    ProjectId = project.Id,

                    Name = project.Name,
                    Description = project.Description,
                    Images = project.Images,
                    Url = project.Url,
                    Progress = project.progress,
                    Tools = new HashSet<string>(project.Tools, StringComparer.Ordinal),

                    Type = ProjectType.settings,
                    EditStep = ProjectEditStep.SelectField
                };

                await ShowProjectEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;
            }
        }
    }
        

    public async Task HandlePostCreation(
        ITelegramBotClient bot, 
        long chatId, 
        string text, 
        PostState state,
        CancellationToken cancellationToken)
    {
        switch (state.Step)
        {
            case PostStep.title:

                state.Title = text;
                state.Step = PostStep.content;

                await bot.SendMessage(
                    chatId,
                    "Напиши Content:",
                    cancellationToken: cancellationToken);

                break;
            
            case PostStep.content:

                state.Content = text;
                state.Step = PostStep.url;

                await bot.SendMessage(
                    chatId,
                    "Напиши url посту:",
                    cancellationToken: cancellationToken);

                break;
            
            case PostStep.url:

                state.Url = text;
                state.Step = PostStep.image;

                await bot.SendMessage(
                    chatId,
                    "Маєте фотографію?",
                    replyMarkup: new InlineKeyboardMarkup(
                    [
                        [
                            InlineKeyboardButton.WithCallbackData(
                                "⏭ Пропустити",
                                "post:skip:image")
                        ]
                    ]),
                    cancellationToken: cancellationToken);

                break;

            case PostStep.image:

                state.Image = text;
                state.Step = PostStep.social_network;

                await bot.SendMessage(
                    chatId,
                    "Вибери соціальну мережу:",
                    replyMarkup: _buttons.GetSocialNetworkKeyboard(),
                    cancellationToken: cancellationToken);

                break;
        }
    }

    public async Task HandlePostSettings(
        ITelegramBotClient bot,
        long chatId,
        string text,
        PostState state,
        CancellationToken cancellationToken)
    {
        switch (state.EditStep)
        {
            case PostEditStep.Title:

                state.Title = text;
                state.EditStep = PostEditStep.SelectField;

                await ShowPostEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;

            case PostEditStep.Content:

                state.Content = text;
                state.EditStep = PostEditStep.SelectField;

                await ShowPostEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;
            
            case PostEditStep.Url:

                state.Url = text;
                state.EditStep = PostEditStep.SelectField;

                await ShowPostEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;

            case PostEditStep.Image:

                state.Image = text;
                state.EditStep = PostEditStep.SelectField;

                await ShowPostEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;
        }
    }
    private async Task ShowPostEditMenu(
        ITelegramBotClient bot,
        long chatId,
        CancellationToken cancellationToken)
    {
        await bot.SendMessage(
            chatId,
            "✏️ Що хочеш змінити?",
            replyMarkup: _buttons.GetTypeSettingActionsPost(),
            cancellationToken: cancellationToken);
    }
    
    private async Task AddPost(
        ITelegramBotClient bot,
        long chatId,
        string socialNetwork,
        CancellationToken cancellationToken)
    {
        if (!_postStates.TryGetValue(chatId, out var state))
            return;

        await _select.AddPostToBd(
            bot,
            chatId,
            socialNetwork,
            state,
            cancellationToken);

        _postStates.Remove(chatId);
    }
    
    private async Task DeleteList(
        ITelegramBotClient bot,
        long chatId,
        CancellationToken cancellationToken)
    {
        if (!_ListMessages.TryGetValue(chatId, out var messageIds))
            return;

        foreach (var messageId in messageIds)
        {
            try
            {
                await bot.DeleteMessage(
                    chatId,
                    messageId,
                    cancellationToken);
            }
            catch (ApiRequestException ex)
            {
                Console.WriteLine($"Не видалено повідомлення {messageId}: " + $"{ex.ErrorCode} — {ex.Message}");
            }
        }

        _ListMessages.Remove(chatId);
    }
    
    
    
    
    
    
    
    
    public async Task HandleProjectCreation(
        ITelegramBotClient bot, 
        long chatId, 
        string text, 
        PhotoSize? image,
        ProjectState state,
        CancellationToken cancellationToken)
    {
        switch (state.Step)
        {
            case ProjectStep.tools:
                await bot.SendMessage(
                    chatId,
                    "Обери інструменти кнопками та натисни «Готово».",
                    cancellationToken: cancellationToken);
                break;

            case ProjectStep.name:
 
                state.Name = text;
                state.Step = ProjectStep.description;

                await bot.SendMessage(
                    chatId,
                    "Напиши Content:",
                    cancellationToken: cancellationToken);

                break;
            
            case ProjectStep.description:

                state.Description = text;
                state.Step = ProjectStep.service;

                await bot.SendMessage(
                    chatId,
                    "Напиши Service:",
                    cancellationToken: cancellationToken);

                break;
            
            case ProjectStep.service:

                state.Service = text;
                state.Step = ProjectStep.image;

                await bot.SendMessage(
                    chatId,
                    "Маєте фотографію?",
                    replyMarkup: new InlineKeyboardMarkup(
                    [
                        [
                            InlineKeyboardButton.WithCallbackData(
                                "⏭ Пропустити",
                                "project:skip:image")
                        ]
                    ]),
                    cancellationToken: cancellationToken);

                break;


            case ProjectStep.image:

                if (image is null)
                {
                    await bot.SendMessage(
                        chatId,
                        "❌ Надішли фотографію або натисни «Пропустити».",
                        cancellationToken: cancellationToken);

                    break;
                }

                var imageUrl = await UploadPhoto(
                    bot,
                    image,
                    cancellationToken);

                if (imageUrl is null)
                {
                    await bot.SendMessage(
                        chatId,
                        "❌ Не вдалося завантажити фотографію.",
                        cancellationToken: cancellationToken);

                    break;
                }

                state.Images.Add(imageUrl);

                await bot.SendMessage(
                    chatId,
                    $"✅ Зображення додано.\n" +
                    $"Зараз зображень: {state.Images.Count}\n\n" +
                    $"Додати ще одне?",
                    replyMarkup: _buttons.AddOtherImage(),
                    cancellationToken: cancellationToken
                );
                
                break;

        }
    }
    

    public async Task HandleProjectSettings(
        ITelegramBotClient bot,
        long chatId,
        string text,
        PhotoSize? image,
        ProjectState state,
        CancellationToken cancellationToken)
    {
        switch (state.EditStep)
        {
            case ProjectEditStep.Tools:
                await bot.SendMessage(
                    chatId,
                    "Обери інструменти кнопками та натисни «Готово».",
                    cancellationToken: cancellationToken);
                break;

            case ProjectEditStep.Name:

                state.Name = text;
                state.EditStep = ProjectEditStep.SelectField;

                await ShowProjectEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;


            case ProjectEditStep.Description:

                state.Description = text;
                state.EditStep = ProjectEditStep.SelectField;

                await ShowProjectEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;
            
            case ProjectEditStep.Service:

                state.Service = text;
                state.EditStep = ProjectEditStep.SelectField;

                await ShowProjectEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;
            
            case ProjectEditStep.Progress:

                state.Progress = Convert.ToInt32(text);
                state.EditStep = ProjectEditStep.SelectField;

                await ShowProjectEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;


            case ProjectEditStep.Image:

                if (image is null)
                {
                    await bot.SendMessage(
                        chatId,
                        "❌ Надішли фотографію або натисни «Пропустити».",
                        cancellationToken: cancellationToken);

                    break;
                }

                var imageUrl = await UploadPhoto(
                    bot,
                    image,
                    cancellationToken);

                if (imageUrl is null)
                {
                    await bot.SendMessage(
                        chatId,
                        "❌ Не вдалося завантажити фотографію.",
                        cancellationToken: cancellationToken);

                    break;
                }

                state.Images.Add(imageUrl);

                await bot.SendMessage(
                    chatId,
                    $"✅ Зображення додано.\n",
                    cancellationToken: cancellationToken
                );

                state.EditStep = ProjectEditStep.SelectField;

                await ShowProjectEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;


            case ProjectEditStep.Url:

                state.Url = text;
                state.EditStep = ProjectEditStep.SelectField;

                await ShowProjectEditMenu(
                    bot,
                    chatId,
                    cancellationToken);

                break;
        }
    }
    
    private async Task ShowProjectEditMenu(
        ITelegramBotClient bot,
        long chatId,
        CancellationToken cancellationToken)
    {
        await bot.SendMessage(
            chatId,
            "✏️ Що хочеш змінити?",
            replyMarkup: _buttons.GetEditProjectMenu(),
            cancellationToken: cancellationToken);
    }
    

    private async Task ShowProjectTools(
        ITelegramBotClient bot,
        long chatId,
        ProjectState state,
        CancellationToken cancellationToken)
    {
        var message = await bot.SendMessage(
            chatId,
            "🧰 Обери інструменти проєкту.\n\n" +
            "Натисни, щоб вибрати або зняти вибір.\n" +
            "Потім натисни «Готово». Можна залишити список порожнім.",
            replyMarkup: _buttons.GetProjectToolsKeyboard(state.Tools),
            cancellationToken: cancellationToken);

        state.ToolsMessageId = message.Id;
    }

    private bool TryGetToolsState(long chatId, int messageId, out ProjectState state)
    {
        state = null!;
        if (!_projectStates.TryGetValue(chatId, out var current)
            || current.ToolsMessageId != messageId)
            return false;

        var isChoosingTools = current.Type == ProjectType.create
            ? current.Step == ProjectStep.tools
            : current.EditStep == ProjectEditStep.Tools;

        if (!isChoosingTools)
            return false;

        state = current;
        return true;
    }
    
    private async Task<string?> UploadPhoto(
        ITelegramBotClient bot,
        PhotoSize? image,
        CancellationToken cancellationToken)
    {
        if (image is null)
            return null;

        var telegramFile = await bot.GetFile(
            image.FileId,
            cancellationToken);

        if (string.IsNullOrWhiteSpace(telegramFile.FilePath))
            return null;

        await using var stream = new MemoryStream();

        await bot.DownloadFile(
            telegramFile.FilePath,
            stream,
            cancellationToken);

        stream.Position = 0;

        var imageUrl = await _fileStorage.UploadAsync(
            stream,
            $"{Guid.NewGuid()}.jpg",
            "image/jpeg",
            cancellationToken);

        return imageUrl;
    }
}
