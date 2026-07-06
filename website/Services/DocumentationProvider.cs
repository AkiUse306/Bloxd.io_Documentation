using Markdig;
using System.Globalization;
using System.Text.RegularExpressions;

namespace website.Services;

public record DocPage(string Slug, string Title, string Url, string FilePath, string SectionName, string RelativePath);
public record DocSection(string Name, IReadOnlyList<DocPage> Pages);

public class DocumentationProvider
{
    private readonly string _docsRoot;
    private readonly IReadOnlyList<DocPage> _pages;
    private readonly IReadOnlyList<DocSection> _sections;
    private readonly string? _rootIndexPath;

    public DocumentationProvider(IWebHostEnvironment env)
    {
        _docsRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "docs"));
        if (!Directory.Exists(_docsRoot))
        {
            throw new DirectoryNotFoundException($"Could not find docs folder at {_docsRoot}");
        }

        var markdownFiles = Directory.GetFiles(_docsRoot, "*.md", SearchOption.AllDirectories);
        var pages = new List<DocPage>();
        string? rootIndexPath = null;

        foreach (var filePath in markdownFiles)
        {
            var relativePath = Path.GetRelativePath(_docsRoot, filePath).Replace(Path.DirectorySeparatorChar, '/');
            if (relativePath.Equals("index.md", StringComparison.OrdinalIgnoreCase))
            {
                rootIndexPath = filePath;
                continue;
            }

            var slug = relativePath.EndsWith("/index.md", StringComparison.OrdinalIgnoreCase)
                ? Path.GetDirectoryName(relativePath)?.Replace('\\', '/') ?? string.Empty
                : relativePath[..^3];

            if (string.IsNullOrWhiteSpace(slug))
            {
                continue;
            }

            var sectionName = relativePath.Contains('/')
                ? relativePath.Split('/')[0]
                : "General";

            var title = GetTitleFromMarkdown(filePath);
            var url = $"/Docs/{slug}";
            pages.Add(new DocPage(slug, title, url, filePath, sectionName, relativePath));
        }

        _rootIndexPath = rootIndexPath;
        _pages = pages.OrderBy(page => page.SectionName)
            .ThenBy(page => page.Slug)
            .ToList();

        _sections = _pages
            .GroupBy(page => page.SectionName, StringComparer.OrdinalIgnoreCase)
            .Select(group => new DocSection(
                Name: ToDisplayName(group.Key),
                Pages: group.OrderBy(page => page.Slug).ToList()))
            .ToList();
    }

    public IReadOnlyList<DocSection> GetSections() => _sections;
    public DocPage? GetPageBySlug(string slug) => _pages.FirstOrDefault(p => string.Equals(p.Slug, slug.Trim('/'), StringComparison.OrdinalIgnoreCase));
    public string? GetRootIndexHtml()
    {
        if (_rootIndexPath == null)
        {
            return null;
        }

        return Markdown.ToHtml(File.ReadAllText(_rootIndexPath));
    }

    public string ToHtml(string markdown) => Markdown.ToHtml(markdown);

    private static string GetTitleFromMarkdown(string filePath)
    {
        foreach (var rawLine in File.ReadLines(filePath))
        {
            var line = rawLine.Trim();
            if (line.StartsWith("#"))
            {
                return Regex.Replace(line, "^#+\\s*", "");
            }
        }

        return Path.GetFileNameWithoutExtension(filePath);
    }

    private static string ToDisplayName(string section)
    {
        if (string.IsNullOrWhiteSpace(section))
        {
            return "General";
        }

        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(section.Replace('-', ' ').Replace('_', ' '));
    }
}
