using System.ComponentModel.DataAnnotations;

namespace JL.IotEdge.DataDictionaries.Dtos
{
    public class SetDataDictinaryDetailInput
    {
        public Guid DataDictionaryId { get; set; }


        public Guid DataDictionayDetailId { get; set; }

        [Required]
        public bool IsEnabled { get; set; }
    }
}