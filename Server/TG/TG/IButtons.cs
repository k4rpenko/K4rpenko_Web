using Telegram.Bot.Types.ReplyMarkups;

namespace TG.logic;

public interface IButtons
{
    InlineKeyboardMarkup GetSocialNetworkKeyboard();
    InlineKeyboardMarkup GetEditSocialNetworkKeyboard();

    InlineKeyboardMarkup GetTipeActionsPost();
    InlineKeyboardMarkup GetTipeActionsProject();
    
    InlineKeyboardMarkup GetSettingActionsPost(string postId);
    InlineKeyboardMarkup GetTypeSettingActionsPost();
    
    InlineKeyboardMarkup GetSettingActionsProject(string s);
    InlineKeyboardMarkup AddOtherImage();
    InlineKeyboardMarkup SettingsProjectImage();
    InlineKeyboardMarkup GetEditProjectMenu();
    InlineKeyboardMarkup GetProjectToolsKeyboard(IReadOnlySet<string> selectedTools);
}