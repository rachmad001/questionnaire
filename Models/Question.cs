using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuestionnaireApi.Models
{
    public class Question
    {
        [Key]
        public int Id { get; set; }

        public string QuestionText { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        public ICollection<Option>? Options { get; set; }
    }
}
