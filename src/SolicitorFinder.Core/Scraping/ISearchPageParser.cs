namespace SolicitorFinder.Core.Scraping;

public interface ISearchPageParser
{
    SearchPage Parse(string html);
}
