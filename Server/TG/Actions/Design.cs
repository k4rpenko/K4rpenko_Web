using Core.Models;
using TG.logic;
using System.Net;

namespace TG.Actions;

public class Design : IDesign
{
    public Task<string> ShowPost(Post post)
    {
        var image = string.IsNullOrWhiteSpace(post.Image)
            ? "🖼 Немає"
            : post.Image;

        var status = post.IsActive
            ? "🟢 Активний"
            : "🔴 Неактивний";

        var text =
            $"📱 <b>POST</b>\n\n" +
            $"📝 <b>{post.Title}</b>\n\n" +
            $"💬 {post.Content}\n\n" +
            $"🌐 <b>Platform:</b> {post.Platform}\n" +
            $"🔗 <b>Link:</b> {post.Url}\n" +
            $"📅 <b>Created:</b> {post.CreatedAt:dd.MM.yyyy HH:mm}\n" +
            $"📊 <b>Status:</b> {status}\n" +
            $"🆔 <code>{post.Id}</code>\n\n" +
            $"🖼 <b>Image:</b>\n{image}";

        return Task.FromResult(text);
    }

    public Task<string> ShowProject(Projects project)
    {
        var image = project.Images?.FirstOrDefault();

        var imageText = string.IsNullOrWhiteSpace(image)
            ? "🖼 <b>Image:</b> Немає"
            : $"🖼 <b>Image:</b> <a href=\"{image}\">Відкрити зображення</a>";

        var status = project.IsActive
            ? "🟢 Активний"
            : "🔴 Неактивний";

        var deleted = project.IsDeleted
            ? "🗑 Видалений"
            : "📁 Не видалений";

        var progress = Math.Clamp(project.progress, 0, 100);

        var progressBar = CreateProgressBar(progress);

        var tools = project.Tools == null || project.Tools.Count == 0
            ? "Не вибрано"
            : string.Join(", ", project.Tools);

        var text =
            $"💻 <b>PROJECT</b>\n\n" +
            $"🚀 <b>{WebUtility.HtmlEncode(project.Name)}</b>\n\n" +
            $"📖 {WebUtility.HtmlEncode(project.Description)}\n\n" +
            $"📈 <b>Progress:</b> {progress}%\n" +
            $"{progressBar}\n\n" +
            $"🧰 <b>Інструменти:</b> {WebUtility.HtmlEncode(tools)}\n" +
            $"🔗 <b>GitHub:</b> {project.Url}\n" +
            $"📅 <b>Created:</b> {project.CreatedAt:dd.MM.yyyy HH:mm}\n" +
            $"📊 <b>Status:</b> {status}\n" +
            $"{deleted}\n" +
            $"🆔 <code>{project.Id}</code>\n\n" +
            $"{imageText}";

        return Task.FromResult(text);
    }
    
    public Task<string> ShowImagesProject(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return Task.FromResult("🖼 <b>Фото відсутнє</b>");

        var text =
            $"🔗 <a href=\"{imageUrl}\">Відкрити зображення</a>";

        return Task.FromResult(text);
    }
    
    private static string CreateProgressBar(int progress)
    {
        const int total = 10;

        var filled = progress * total / 100;
        var empty = total - filled;
        
        return $"<code>[{new string('█', filled)}{new string('░', empty)}]</code>";
    }
}