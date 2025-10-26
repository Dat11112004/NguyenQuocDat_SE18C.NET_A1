using System.Collections.Generic;
using QuocDat.BusinessLogic.DTOs;

namespace QuocDat.BusinessLogic.Interfaces
{
    public interface ITagService
    {
        IEnumerable<TagDto> GetAllTags();
        TagDto GetTagById(int id);
        void CreateTag(TagCreateDto dto);
        void UpdateTag(TagUpdateDto dto);
        void DeleteTag(int id);
        bool CanDeleteTag(int id);
    }
}
