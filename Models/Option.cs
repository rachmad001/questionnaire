using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace QuestionnaireApi.Models
{
    public class Option
    {
        [Key]
        public int Id { get; set; }

        public string Label { get; set; } = string.Empty;

        public bool IsTrue { get; set; }

        [ForeignKey("Question")]
        public int Id_Question { get; set; }

        [JsonIgnore]
        public Question? Question { get; set; }
    }
}
