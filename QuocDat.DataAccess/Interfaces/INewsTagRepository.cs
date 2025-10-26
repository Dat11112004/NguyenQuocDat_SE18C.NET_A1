using System.Collections.Generic;
using QuocDat.DataAccess.Models;

namespace QuocDat.DataAccess.Interfaces
{
    public interface INewsTagRepository
    {
        IEnumerable<NewsTag> GetByNewsId(int newsId);
        IEnumerable<NewsTag> GetByTagId(int tagId);
        void Add(NewsTag newsTag);
        void DeleteByNewsId(int newsId);
        void DeleteByTagId(int tagId);
        void SaveChanges();
    }
}
