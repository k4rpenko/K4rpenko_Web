using Applications;
using Telegram.Bot.Types.ReplyMarkups;
using TG.logic;

namespace TG.Actions;

public class Buttons : IButtons
{
    public InlineKeyboardMarkup GetSocialNetworkKeyboard()
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "LinkedIn",
                    "post:social:linkedin"),

                InlineKeyboardButton.WithCallbackData(
                    "DOU",
                    "post:social:dou")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "Threads",
                    "post:social:threads")
            ]
        ]);
    }
    
    public InlineKeyboardMarkup GetEditSocialNetworkKeyboard()
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "LinkedIn",
                    "post:edit:social:linkedin"),

                InlineKeyboardButton.WithCallbackData(
                    "DOU",
                    "post:edit:social:dou")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "Threads",
                    "post:edit:social:threads")
            ]
        ]);
    }
    
    public InlineKeyboardMarkup GetTipeActionsProject()
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "➕ Додати",
                    "project:add")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "📋 Переглянути",
                    "project:list")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🔙 Назад",
                    "main")
            ]
        ]);
    }

    public InlineKeyboardMarkup GetSettingActionsPost(string postId)
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "✏️ Редагувати",
                    $"post:edit:{postId}")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🗑 Видалити",
                    $"post:delete:{postId}")
            ]
        ]);
    }
    
    public InlineKeyboardMarkup GetTypeSettingActionsPost()
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "📝 Title",
                    $"post:edit:field:title")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "📄 Content",
                    $"post:edit:field:content")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🖼 Image",
                    $"post:edit:field:image")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🌐 Social Network",
                    $"post:edit:field:social")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🔗 URL",
                    "post:edit:field:url")
            ],
            [ 
                InlineKeyboardButton.WithCallbackData(
                    "💾 Зберегти",
                    $"post:edit:save")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "❌ Вийти",
                    "post:edit:cancel")
            ]
        ]);
    }

    public InlineKeyboardMarkup GetSettingActionsProject(string projectId)
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "✏️ Редагувати",
                    $"project:edit:{projectId}")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🗑 Видалити",
                    $"project:delete:{projectId}")
            ]
        ]);
    }

    public InlineKeyboardMarkup GetTipeActionsPost()
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "➕ Додати",
                    "post:add")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "📋 Переглянути",
                    "post:list")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🔙 Назад",
                    "main")
            ]
        ]);
    }
    
    public InlineKeyboardMarkup GetEditProjectMenu()
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "📝 Name",
                    "project:edit:field:name")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "📄 Description",
                    "project:edit:field:description")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "📊 Progress",
                    "project:edit:field:progress")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🖼 Image",
                    "project:edit:field:image")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🔗 URL",
                    "project:edit:field:url")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🧰 Інструменти",
                    "project:edit:field:tools")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "💾 Зберегти",
                    "project:edit:save")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "❌ Вийти",
                    "project:edit:cancel")
            ]
        ]);
    }
    
    public InlineKeyboardMarkup AddOtherImage()
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "➕ Так, додати ще",
                    "project:image:add")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "✅ Ні, продовжити",
                    "project:image:done")
            ]
        ]);
    }
    
    public InlineKeyboardMarkup SettingsProjectImage()
    {
        return new InlineKeyboardMarkup(
        [
            [
                InlineKeyboardButton.WithCallbackData(
                    "➕ Додати фото",
                    "project:image:edit:add")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "🗑 Видалити фото",
                    "project:image:delete")
            ],
            [
                InlineKeyboardButton.WithCallbackData(
                    "⬅️ Вийти",
                    "project:image:exit")
            ]
        ]);
    }

    public InlineKeyboardMarkup GetProjectToolsKeyboard(IReadOnlySet<string> selectedTools)
    {
        var rows = new List<InlineKeyboardButton[]>();

        foreach (var pair in ProjectToolCatalog.Items.Chunk(2))
        {
            rows.Add(pair.Select(tool => InlineKeyboardButton.WithCallbackData(
                $"{(selectedTools.Contains(tool.Name) ? "✅" : "▫️")} {tool.Name}",
                $"project:tool:{tool.Id}")).ToArray());
        }

        rows.Add([
            InlineKeyboardButton.WithCallbackData("✔️ Готово", "project:tools:done")
        ]);

        return new InlineKeyboardMarkup(rows);
    }
}
